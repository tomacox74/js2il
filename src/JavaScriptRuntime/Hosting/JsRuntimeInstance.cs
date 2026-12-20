using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using JavaScriptRuntime;
using JavaScriptRuntime.Modules.CommonJS;
using JavaScriptRuntime.Node;

namespace Jroc.Runtime;

/// <summary>
/// Hosts a single JROC "runtime instance" on a dedicated thread.
/// All JS execution (module load + subsequent invocations) is serialized onto that thread.
/// </summary>
internal sealed class JsRuntimeInstance : IDisposable
{
    private static readonly TimeSpan DisposeJoinTimeout = TimeSpan.FromSeconds(10);

    internal string ModuleId { get; }
    internal string? CompiledAssemblyName { get; }

    // Signals when the script thread has fully exited (ThreadMain finally block).
    // Using a TaskCompletionSource avoids allocating/disposal of an underlying WaitHandle.
    private readonly TaskCompletionSource _terminated = new(TaskCreationOptions.RunContinuationsAsynchronously);

    // Cross-thread work queue used to marshal calls onto the dedicated script thread.
    private readonly BlockingCollection<IWorkItem> _queue = new();
    private readonly ConcurrentDictionary<IWorkItem, byte> _pendingWorkItems = new();
    private readonly ConcurrentDictionary<IRuntimeDependentOperation, byte> _runtimeDependentOperations = new();
    // Active iterators must close before runtime shutdown so iterator return(), generator
    // finally blocks, and async cleanup can run. Registration and completion occur on host
    // and continuation threads while root disposal may race from another thread.
    private readonly ConcurrentDictionary<IRuntimeDisposalParticipant, byte> _runtimeDisposalParticipants = new();

    // Dedicated thread that owns the engine, synchronization context, and event loop.
    private readonly Thread _thread;

    // Completed once initial module load has either succeeded or failed (exception is propagated).
    // This is awaited synchronously in the ctor to surface module-load errors immediately.
    private readonly TaskCompletionSource _initialized = new(TaskCreationOptions.RunContinuationsAsynchronously);

    // The runtime agent is created on the script thread before initialization completes.
    private RuntimeAgent? _agent;

    // Exports returned by CommonJS module evaluation (require(...) result).
    private object? _exports;

    // 0 -> not disposed, 1 -> dispose requested (used to guard multiple Dispose calls).
    private int _disposeSignaled;
    private readonly JsModuleLoadOptions? _options;
    private readonly ConditionalWeakTable<object, JsCallable> _callableWrappers = new();
    private readonly ConditionalWeakTable<MethodInfo, ConcurrentDictionary<Type, HostedDelegateFunctionObject>> _hostStaticDelegateAdapters = new();
    private readonly ConditionalWeakTable<object, ConcurrentDictionary<(MethodInfo Method, Type DelegateType), HostedDelegateFunctionObject>> _hostInstanceDelegateAdapters = new();
    private readonly ConditionalWeakTable<JsHostFunction, HostedCallbackFunctionObject> _hostFunctionAdapters = new();
    private readonly ConditionalWeakTable<object, ConcurrentDictionary<MethodInfo, HostedMethodFunctionObject>> _hostMethodAdapters = new();
    private readonly ConditionalWeakTable<object, ConcurrentDictionary<Type, object>> _handleProxies = new();
    private readonly ConditionalWeakTable<object, ConcurrentDictionary<Type, object>> _constructorProxies = new();
    private readonly ConditionalWeakTable<object, JsDynamicValueProxy> _dynamicValueProxies = new();
    private readonly ConditionalWeakTable<object, ConcurrentDictionary<IterableAdapterKey, object>> _iterableAdapters = new();

    public JsRuntimeInstance(Assembly compiledAssembly, string moduleId, JsModuleLoadOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(compiledAssembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleId);

        ModuleId = moduleId.Trim();
        CompiledAssemblyName = compiledAssembly.GetName().Name;
        _options = options;

        // Treat bare specifiers as local modules by default ("foo" -> "./foo").
        var normalized = NormalizeLocalModuleSpecifier(ModuleId);

        _thread = new Thread(() => ThreadMain(compiledAssembly, normalized))
        {
            // Background thread so the host process can exit naturally if it forgets to Dispose.
            // This does not affect scheduling/priority; it only affects process shutdown semantics.
            // We may make this configurable in the future.
            IsBackground = true,
            Name = $"Jroc.ScriptThread[{CompiledAssemblyName}:{normalized}]"
        };

        _thread.Start();

        // Block until initialization finishes so callers see module-load errors immediately.
        // This makes construction "fail fast" if the module throws during evaluation.
        _initialized.Task.GetAwaiter().GetResult();
    }

    /// <summary>
    /// The CommonJS exports of the loaded module.
    /// The reference is produced during initialization, but the exports object itself may be mutable.
    /// Treat it as thread-affine: if you need to interact with it directly, marshal onto the script thread.
    /// </summary>
    public object? Exports
    {
        get
        {
            EnsureNotDisposed();
            return _exports;
        }
    }

    /// <summary>
    /// Invoke a function on the dedicated script thread and return its result.
    /// Exceptions thrown by the invocation are propagated to the caller.
    /// </summary>
    public TResult Invoke<TResult>(Func<TResult> func)
    {
        EnsureNotDisposed();
        ArgumentNullException.ThrowIfNull(func);

        // If already on the script thread, execute directly to avoid deadlock and extra scheduling.
        if (Thread.CurrentThread.ManagedThreadId == _thread.ManagedThreadId)
        {
            return func();
        }

        // Marshal onto the script thread; the worker completes the TCS when done.
        var tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var item = new WorkItem<TResult>(func, tcs);
        RegisterWorkItem(item);
        try
        {
            _queue.Add(item, GetShutdownToken());
        }
        catch (OperationCanceledException)
        {
            FailWorkItem(item);
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }
        catch (ObjectDisposedException)
        {
            FailWorkItem(item);
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }
        catch (InvalidOperationException)
        {
            FailWorkItem(item);
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }
        return tcs.Task.GetAwaiter().GetResult();
    }

    /// <summary>
    /// Invoke an action on the dedicated script thread.
    /// Exceptions thrown by the invocation are propagated to the caller.
    /// </summary>
    public void Invoke(Action action)
    {
        EnsureNotDisposed();
        ArgumentNullException.ThrowIfNull(action);

        // If already on the script thread, execute directly to avoid deadlock and extra scheduling.
        if (Thread.CurrentThread.ManagedThreadId == _thread.ManagedThreadId)
        {
            action();
            return;
        }

        var tcs = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var item = new WorkItem<object?>(() =>
        {
            action();
            return null;
        }, tcs);
        RegisterWorkItem(item);
        try
        {
            _queue.Add(item, GetShutdownToken());
        }
        catch (OperationCanceledException)
        {
            FailWorkItem(item);
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }
        catch (ObjectDisposedException)
        {
            FailWorkItem(item);
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }
        catch (InvalidOperationException)
        {
            FailWorkItem(item);
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }

        // Sync wait to preserve a simple synchronous API surface for callers.
        _ = tcs.Task.GetAwaiter().GetResult();
    }

    public void Dispose()
    {
        // Ensure Dispose is idempotent and safe from multiple callers.
        if (Interlocked.Exchange(ref _disposeSignaled, 1) != 0)
        {
            return;
        }

        var enumerationCleanupTasks = new List<Task>();
        foreach (var participant in _runtimeDisposalParticipants.Keys)
        {
            if (!_runtimeDisposalParticipants.TryRemove(participant, out _))
            {
                continue;
            }

            enumerationCleanupTasks.Add(participant.DisposeForRuntimeShutdownAsync());
        }

        var enumerationCleanup = Task.WhenAll(enumerationCleanupTasks);
        if (IsRuntimeThread && !enumerationCleanup.IsCompleted)
        {
            _ = FinishRuntimeThreadDisposalAsync(enumerationCleanup);
            GC.SuppressFinalize(this);
            return;
        }

        Exception? enumerationCleanupFailure = null;
        try
        {
            // Bound the wait like the thread join below: a JavaScript finally block
            // awaiting a never-settling promise must not hang host Dispose forever.
            if (!enumerationCleanup.Wait(DisposeJoinTimeout))
            {
                enumerationCleanupFailure = new TimeoutException(
                    "Timed out waiting for JavaScript iterator cleanup during disposal.");
            }
        }
        catch (AggregateException exception)
        {
            enumerationCleanupFailure = exception.InnerExceptions.Count == 1
                ? exception.InnerException
                : exception;
        }

        FinishShutdown();

        // Avoid self-join if Dispose is called from within the script thread.
        if (!IsRuntimeThread)
        {
            if (!_thread.Join(DisposeJoinTimeout))
            {
                throw new TimeoutException(
                    "Timed out waiting for the JavaScript runtime thread to stop.");
            }

            _terminated.Task.GetAwaiter().GetResult();
        }

        // This type intentionally has no finalizer (it would be unsafe to block/join on the finalizer thread).
        // Ensure we don't ever pay finalization costs if one is added later.
        GC.SuppressFinalize(this);

        if (enumerationCleanupFailure != null)
        {
            ExceptionDispatchInfo.Capture(enumerationCleanupFailure).Throw();
        }
    }

    internal bool IsShutdown => _terminated.Task.IsCompleted;
    internal bool IsRuntimeThread
        => Thread.CurrentThread.ManagedThreadId == _thread.ManagedThreadId;

    internal int PendingWorkItemCount => _pendingWorkItems.Count;

    internal bool WaitForShutdown(TimeSpan timeout)
    {
        // Never block waiting for ourselves.
        if (Thread.CurrentThread.ManagedThreadId == _thread.ManagedThreadId)
        {
            return false;
        }

        return _terminated.Task.Wait(timeout);
    }

    internal JsCallable GetOrCreateCallableWrapper(object callable)
    {
        ArgumentNullException.ThrowIfNull(callable);
        return _callableWrappers.GetValue(
            callable,
            target => new JsCallable(this, target));
    }

    internal object GetOrCreateHandleProxy(Type interfaceType, object target)
    {
        ArgumentNullException.ThrowIfNull(interfaceType);
        ArgumentNullException.ThrowIfNull(target);

        return _handleProxies
            .GetOrCreateValue(target)
            .GetOrAdd(interfaceType, type =>
            {
                var proxy = JsProxyFactory.CreateProxy(type, typeof(JsHandleProxy));
                ((JsHandleProxy)proxy).Initialize(this, target, type);
                return proxy;
            });
    }

    internal bool TryGetExistingHandleProxy(
        object target,
        Type? preferredContract,
        out object proxy)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (_handleProxies.TryGetValue(target, out var proxies))
        {
            // Selection must be deterministic so repeated object-typed reads of the
            // same JS value keep returning a reference-identical proxy even after
            // additional contract projections are cached for the target.
            if (preferredContract != null
                && proxies.TryGetValue(preferredContract, out var preferred))
            {
                proxy = preferred;
                return true;
            }

            var existing = proxies
                .OrderBy(pair => pair.Key.FullName, StringComparer.Ordinal)
                .Select(pair => pair.Value)
                .FirstOrDefault();
            if (existing != null)
            {
                proxy = existing;
                return true;
            }
        }

        proxy = null!;
        return false;
    }

    internal object GetOrCreateConstructorProxy(Type interfaceType, object constructor)
    {
        ArgumentNullException.ThrowIfNull(interfaceType);
        ArgumentNullException.ThrowIfNull(constructor);

        return _constructorProxies
            .GetOrCreateValue(constructor)
            .GetOrAdd(interfaceType, type =>
            {
                var proxy = JsProxyFactory.CreateProxy(type, typeof(JsConstructorProxy));
                ((JsConstructorProxy)proxy).Initialize(this, constructor, type);
                return proxy;
            });
    }

    internal JsDynamicValueProxy GetOrCreateDynamicValueProxy(object target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return _dynamicValueProxies.GetValue(
            target,
            value => new JsDynamicValueProxy(this, value));
    }

    internal object GetOrCreateIterableAdapter(
        object target,
        Type elementType,
        bool isAsync,
        string? memberName,
        Type? contractType)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(elementType);

        var key = new IterableAdapterKey(
            elementType,
            isAsync,
            memberName,
            contractType);
        return _iterableAdapters
            .GetOrCreateValue(target)
            .GetOrAdd(
                key,
                _ => isAsync
                    ? JsIterableAdapterFactory.CreateAsyncEnumerable(
                        this,
                        target,
                        elementType,
                        memberName,
                        contractType)
                    : JsIterableAdapterFactory.CreateEnumerable(
                        this,
                        target,
                        elementType,
                        memberName,
                        contractType));
    }

    internal void RegisterRuntimeDisposalParticipant(
        IRuntimeDisposalParticipant participant)
    {
        ArgumentNullException.ThrowIfNull(participant);
        if (Volatile.Read(ref _disposeSignaled) != 0)
        {
            throw CreateDisposedException();
        }

        if (!_runtimeDisposalParticipants.TryAdd(participant, 0))
        {
            throw new InvalidOperationException(
                "The runtime disposal participant is already registered.");
        }

        if (Volatile.Read(ref _disposeSignaled) != 0
            && _runtimeDisposalParticipants.TryRemove(participant, out _))
        {
            var cleanup = participant.DisposeForRuntimeShutdownAsync();
            if (!IsRuntimeThread || cleanup.IsCompleted)
            {
                cleanup.GetAwaiter().GetResult();
            }
            throw CreateDisposedException();
        }
    }

    internal void UnregisterRuntimeDisposalParticipant(
        IRuntimeDisposalParticipant participant)
        => _runtimeDisposalParticipants.TryRemove(participant, out _);

    internal TResult InvokeDuringDisposal<TResult>(Func<TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        if (_terminated.Task.IsCompleted)
        {
            throw CreateDisposedException();
        }

        if (Thread.CurrentThread.ManagedThreadId == _thread.ManagedThreadId)
        {
            return func();
        }

        var completion = new TaskCompletionSource<TResult>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var item = new WorkItem<TResult>(func, completion);
        if (!_pendingWorkItems.TryAdd(item, 0))
        {
            throw new InvalidOperationException("Failed to register disposal work.");
        }

        try
        {
            _queue.Add(item);
        }
        catch (Exception exception)
            when (exception is ObjectDisposedException or InvalidOperationException)
        {
            FailWorkItem(item);
            throw CreateDisposedException();
        }

        // The script thread fails pending items before disposing the queue and only
        // then completes _terminated; an item enqueued inside that window would
        // otherwise never execute, so fail it once termination is observed.
        _ = Task.WhenAny(completion.Task, _terminated.Task).GetAwaiter().GetResult();
        if (!completion.Task.IsCompleted)
        {
            FailWorkItem(item);
        }

        return completion.Task.GetAwaiter().GetResult();
    }

    internal void InvokeDuringDisposal(Action action)
        => InvokeDuringDisposal(() =>
        {
            action();
            return (object?)null;
        });

    internal HostedMethodFunctionObject GetOrCreateHostMethodAdapter(
        object target,
        MethodInfo method)
    {
        var methods = _hostMethodAdapters.GetOrCreateValue(target);
        return methods.GetOrAdd(
            method,
            candidate => new HostedMethodFunctionObject(this, target, candidate));
    }

    internal bool TryPost(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (Volatile.Read(ref _disposeSignaled) != 0)
        {
            return false;
        }

        if (Thread.CurrentThread.ManagedThreadId == _thread.ManagedThreadId)
        {
            action();
            return true;
        }

        var item = new PostedWorkItem(action);
        if (!TryRegisterWorkItem(item))
        {
            return false;
        }

        try
        {
            _queue.Add(item, GetShutdownToken());
            return true;
        }
        catch (Exception exception)
            when (exception is OperationCanceledException
                or ObjectDisposedException
                or InvalidOperationException)
        {
            FailWorkItem(item);
            return false;
        }
    }

    internal bool TryRegisterRuntimeDependentOperation(
        IRuntimeDependentOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        if (Volatile.Read(ref _disposeSignaled) != 0)
        {
            operation.OnRuntimeDisposed(CreateDisposedException());
            return false;
        }

        if (!_runtimeDependentOperations.TryAdd(operation, 0))
        {
            throw new InvalidOperationException("The runtime-dependent operation is already registered.");
        }

        if (Volatile.Read(ref _disposeSignaled) == 0)
        {
            return true;
        }

        if (_runtimeDependentOperations.TryRemove(operation, out _))
        {
            operation.OnRuntimeDisposed(CreateDisposedException());
        }

        return false;
    }

    internal void UnregisterRuntimeDependentOperation(
        IRuntimeDependentOperation operation)
        => _runtimeDependentOperations.TryRemove(operation, out _);

    private HostedDelegateFunctionObject GetOrCreateHostedDelegateAdapter(
        Delegate callback)
    {
        if (callback.GetInvocationList().Length != 1)
        {
            return new HostedDelegateFunctionObject(this, callback);
        }

        if (callback.Target == null)
        {
            return _hostStaticDelegateAdapters
                .GetOrCreateValue(callback.Method)
                .GetOrAdd(
                    callback.GetType(),
                    _ => new HostedDelegateFunctionObject(this, callback));
        }

        return _hostInstanceDelegateAdapters
            .GetOrCreateValue(callback.Target)
            .GetOrAdd(
                (callback.Method, callback.GetType()),
                _ => new HostedDelegateFunctionObject(this, callback));
    }

    internal object? NormalizeHostValue(object? value)
    {
        Dictionary<IDictionary<string, object?>, JavaScriptRuntime.JsObject>? dictionaries = null;
        return NormalizeHostValue(value, ref dictionaries);
    }

    private object? NormalizeHostValue(
        object? value,
        ref Dictionary<IDictionary<string, object?>, JavaScriptRuntime.JsObject>? dictionaries)
    {
        if (value is null)
        {
            return null;
        }

        if (value is IDictionary<string, object?> dictionary && value is not JavaScriptRuntime.JsObject)
        {
            dictionaries ??= new(ReferenceEqualityComparer.Instance);
            if (dictionaries.TryGetValue(dictionary, out var existing))
            {
                return existing;
            }

            var options = JavaScriptRuntime.ObjectRuntime.CreateOrdinaryObject();
            dictionaries.Add(dictionary, options);
            foreach (var (key, entry) in dictionary)
            {
                options.SetOwnPropertyValue(key, NormalizeHostValue(entry, ref dictionaries));
            }

            return options;
        }

        value = value switch
        {
            JsCallable callable => callable.Unwrap(this),
            JsDynamicValueProxy proxy => proxy.Unwrap(this),
            JsDynamicExports exports => exports.UnwrapExports(this),
            JsHandleProxy handleProxy => handleProxy.UnwrapTarget(this),
            JsConstructorProxy ctorProxy => ctorProxy.UnwrapConstructor(this),
            Task task => JsTaskPromiseInterop.ToPromise(this, task),
            JsHostFunction hostFunction => _hostFunctionAdapters.GetValue(
                hostFunction,
                descriptor => new HostedCallbackFunctionObject(this, descriptor)),
            Delegate callback => GetOrCreateHostedDelegateAdapter(callback),
            _ => value,
        };

        return value switch
        {
            double => value,
            float single => (double)single,
            decimal number => (double)number,
            sbyte or byte or short or ushort or int or uint or long or ulong
                => Convert.ToDouble(value, CultureInfo.InvariantCulture),
            char character => character.ToString(),
            _ => value,
        };
    }

    internal object[] NormalizeHostArguments(object?[]? arguments)
    {
        if (arguments == null || arguments.Length == 0)
        {
            return System.Array.Empty<object>();
        }

        var normalized = new object[arguments.Length];
        Dictionary<IDictionary<string, object?>, JavaScriptRuntime.JsObject>? dictionaries = null;
        for (var index = 0; index < arguments.Length; index++)
        {
            normalized[index] = NormalizeHostValue(arguments[index], ref dictionaries)!;
        }

        return normalized;
    }

    internal object? ProjectHostValue(object? value)
        => JsDynamicValueProxy.Wrap(this, value);

    internal object?[] ProjectHostArguments(object?[] arguments)
    {
        if (arguments.Length == 0)
        {
            return System.Array.Empty<object?>();
        }

        var projected = new object?[arguments.Length];
        for (var index = 0; index < arguments.Length; index++)
        {
            projected[index] = ProjectHostValue(arguments[index]);
        }

        return projected;
    }

    private void ThreadMain(Assembly compiledAssembly, string moduleSpecifier)
    {
        RuntimeLifecycle? lifecycle = null;
        IDisposable? executionScope = null;
        Exception? initializationFailure = null;
        var initializationCancelled = false;
        try
        {
            // Extremely defensive: under normal usage, Dispose cannot be called until after the ctor returns
            // (which waits for initialization). This guard prevents configuring thread-affine runtime state
            // if cancellation/disposal is somehow signaled early.
            if (Volatile.Read(ref _disposeSignaled) != 0)
            {
                _initialized.TrySetResult();
                return;
            }

            lifecycle = RuntimeLifecycle.Create(
                compiledAssembly,
                isHostedExecution: true,
                compiledAssemblyPath: _options?.CompiledAssemblyPath,
                cluster: _options?.AgentCluster,
                configureServices: serviceProvider =>
                {
                    if (_options?.HostRuntimeIntrinsics != null)
                    {
                        serviceProvider.Replace(_options.HostRuntimeIntrinsics);
                    }

                    if (_options?.ChildProcessLauncher != null)
                    {
                        serviceProvider.RegisterInstance<IChildProcessLauncher>(
                            _options.ChildProcessLauncher);
                    }

                    if (_options?.DynamicCodeCompiler is { } dynamicCodeCompiler)
                    {
                        serviceProvider.RegisterInstance<IJsDynamicCodeCompiler>(dynamicCodeCompiler);
                    }
                },
                suppressInheritedExecutionContext: true);
            _agent = lifecycle.Agent;
            executionScope = lifecycle.EnterAsRoot();
            var eventLoop = lifecycle.EventLoop;

            // Load/evaluate the entry module (CommonJS require) and capture its exports.
            var require = lifecycle.Services.Resolve<Require>();
            _exports = require.RequireModule(moduleSpecifier);

            // Drain microtasks/queued work produced during module evaluation.
            // Timers are intentionally not awaited during initialization.
            Engine.RunEventLoopUntilIdle(eventLoop, waitForTimers: false);

            // Signal successful initialization after module evaluation completes.
            _initialized.TrySetResult();

            // Process cross-thread invocations serially, while also pumping the JS event loop
            // (including timers) even when the host is idle. This avoids deadlocks where a
            // Promise resolves via setTimeout/setInterval but no new host invocations arrive.
            var shutdownToken = lifecycle.Agent.ShutdownToken;
            while (!shutdownToken.IsCancellationRequested)
            {
                int waitMs = eventLoop.GetWaitForWorkOrNextTimerMilliseconds(maxWaitMs: 50);

                if (_queue.TryTake(out var item, waitMs, shutdownToken))
                {
                    try
                    {
                        item.Execute();
                    }
                    finally
                    {
                        _pendingWorkItems.TryRemove(item, out _);
                    }
                    Engine.RunEventLoopUntilIdle(eventLoop, waitForTimers: false);
                    continue;
                }

                // Timeout: give the event loop a chance to run due timers/microtasks.
                Engine.RunEventLoopUntilIdle(eventLoop, waitForTimers: false);
            }
        }
        catch (OperationCanceledException)
        {
            initializationCancelled = !_initialized.Task.IsCompleted;
        }
        catch (Exception ex)
        {
            if (!_initialized.Task.IsCompleted)
            {
                initializationFailure = ex;
            }
        }
        finally
        {
            Exception? cleanupFailure = null;

            try
            {
                FailPendingOperations();
            }
            catch (Exception exception)
            {
                cleanupFailure = exception;
            }

            try
            {
                executionScope?.Dispose();
            }
            catch (Exception exception)
            {
                cleanupFailure ??= exception;
            }

            try
            {
                lifecycle?.Dispose();
            }
            catch (Exception exception)
            {
                cleanupFailure ??= exception;
            }

            _exports = null;
            _agent = null;

            try
            {
                _queue.Dispose();
            }
            catch (Exception exception)
            {
                cleanupFailure ??= exception;
            }
            finally
            {
                if (cleanupFailure != null)
                {
                    _terminated.TrySetException(cleanupFailure);
                }
                else
                {
                    _terminated.TrySetResult();
                }

                var startupFailure = initializationFailure ?? cleanupFailure;
                if (startupFailure != null && !_initialized.Task.IsCompleted)
                {
                    _initialized.TrySetException(startupFailure);
                }
                else if (initializationCancelled)
                {
                    _initialized.TrySetResult();
                }
            }
        }
    }

    private CancellationToken GetShutdownToken()
        => Volatile.Read(ref _agent)?.ShutdownToken
            ?? new CancellationToken(canceled: true);

    private void EnsureNotDisposed()
    {
        if (Volatile.Read(ref _disposeSignaled) != 0)
        {
            throw new ObjectDisposedException(nameof(JsRuntimeInstance));
        }
    }

    private void RegisterWorkItem(IWorkItem item)
    {
        if (!TryRegisterWorkItem(item))
        {
            throw CreateDisposedException();
        }
    }

    private bool TryRegisterWorkItem(IWorkItem item)
    {
        if (Volatile.Read(ref _disposeSignaled) != 0)
        {
            item.FailIfNotStarted(CreateDisposedException());
            return false;
        }

        if (!_pendingWorkItems.TryAdd(item, 0))
        {
            throw new InvalidOperationException("The work item is already registered.");
        }

        if (Volatile.Read(ref _disposeSignaled) == 0)
        {
            return true;
        }

        FailWorkItem(item);
        return false;
    }

    private void FailWorkItem(IWorkItem item)
    {
        if (_pendingWorkItems.TryRemove(item, out _))
        {
            item.FailIfNotStarted(CreateDisposedException());
        }
    }

    private void FailPendingOperations()
    {
        foreach (var item in _pendingWorkItems.Keys)
        {
            FailWorkItem(item);
        }

        foreach (var operation in _runtimeDependentOperations.Keys)
        {
            if (_runtimeDependentOperations.TryRemove(operation, out _))
            {
                operation.OnRuntimeDisposed(CreateDisposedException());
            }
        }
    }

    private static ObjectDisposedException CreateDisposedException()
        => new(nameof(JsRuntimeInstance));

    private async Task FinishRuntimeThreadDisposalAsync(Task enumerationCleanup)
    {
        try
        {
            await enumerationCleanup.ConfigureAwait(false);
        }
        catch
        {
            // Disposal is already in progress and cannot synchronously report an
            // asynchronous cleanup failure back through a runtime-thread callback.
        }
        finally
        {
            FinishShutdown();
        }
    }

    private void FinishShutdown()
    {
        FailPendingOperations();
        _agent?.RequestShutdown();

        try
        {
            _queue.CompleteAdding();
        }
        catch (Exception exception)
            when (exception is ObjectDisposedException or InvalidOperationException)
        {
        }
    }

    private readonly record struct IterableAdapterKey(
        Type ElementType,
        bool IsAsync,
        string? MemberName,
        Type? ContractType);

    private static string NormalizeLocalModuleSpecifier(string moduleId)
    {
        var trimmed = moduleId.Trim();

        // Preserve explicit relative/absolute specifiers; otherwise treat as local ("./").
        if (trimmed.StartsWith("./", StringComparison.Ordinal) ||
            trimmed.StartsWith("../", StringComparison.Ordinal) ||
            trimmed.StartsWith("/", StringComparison.Ordinal))
        {
            return trimmed;
        }

        return "./" + trimmed;
    }

    private interface IWorkItem
    {
        void Execute();
        void FailIfNotStarted(Exception exception);
    }

    private sealed class WorkItem<TResult> : IWorkItem
    {
        private readonly Func<TResult> _func;
        private readonly TaskCompletionSource<TResult> _tcs;
        private int _state;

        public WorkItem(Func<TResult> func, TaskCompletionSource<TResult> tcs)
        {
            _func = func;
            _tcs = tcs;
        }

        public void Execute()
        {
            if (Interlocked.CompareExchange(ref _state, 1, 0) != 0)
            {
                return;
            }

            try
            {
                var result = _func();
                _tcs.TrySetResult(result);
            }
            catch (TargetInvocationException tie) when (tie.InnerException != null)
            {
                // Unwrap reflection invocation exceptions so callers see the underlying JS/runtime error.
                _tcs.TrySetException(tie.InnerException);
            }
            catch (Exception ex)
            {
                _tcs.TrySetException(ex);
            }
            finally
            {
                Volatile.Write(ref _state, 2);
            }
        }

        public void FailIfNotStarted(Exception exception)
        {
            if (Interlocked.CompareExchange(ref _state, 2, 0) == 0)
            {
                _tcs.TrySetException(exception);
            }
        }
    }

    private sealed class PostedWorkItem : IWorkItem
    {
        private readonly Action _action;
        private int _state;

        public PostedWorkItem(Action action)
        {
            _action = action;
        }

        public void Execute()
        {
            if (Interlocked.CompareExchange(ref _state, 1, 0) != 0)
            {
                return;
            }

            try
            {
                _action();
            }
            finally
            {
                Volatile.Write(ref _state, 2);
            }
        }

        public void FailIfNotStarted(Exception exception)
            => Interlocked.CompareExchange(ref _state, 2, 0);
    }
}

internal interface IRuntimeDependentOperation
{
    void OnRuntimeDisposed(ObjectDisposedException exception);
}

internal interface IRuntimeDisposalParticipant
{
    Task DisposeForRuntimeShutdownAsync();
}
