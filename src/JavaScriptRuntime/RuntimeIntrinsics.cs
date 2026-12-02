using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading;

namespace JavaScriptRuntime;

/// <summary>
/// Identifies a well-known intrinsic object slot inside a realm's
/// <see cref="RuntimeIntrinsics"/> graph (ECMA-262 Realm Record [[Intrinsics]]).
/// </summary>
internal enum RuntimeIntrinsicSlot
{
    /// <summary>
    /// Pseudo-slot for the realm's one-time global bootstrap (see
    /// <see cref="RuntimeIntrinsics.EnsureBootstrapped"/>). Modelling the bootstrap as a
    /// slot keeps it inside the same publication/waiting protocol as every other
    /// intrinsic, so it can never invert the lock order against a lazily materialized
    /// prototype.
    /// </summary>
    RealmBootstrap,
    ObjectPrototype,
    FunctionPrototype,
    FunctionRestrictedPropertiesPrototype,
    ThrowTypeError,
    ArrayImmutablePrototype,
    ArrayPrototype,
    ArrayIteratorPrototype,
    StringPrototype,
    StringIteratorPrototype,
    NumberPrototype,
    BooleanPrototype,
    BigIntPrototype,
    SymbolPrototype,
    ErrorPrototype,
    EvalErrorPrototype,
    RangeErrorPrototype,
    ReferenceErrorPrototype,
    SyntaxErrorPrototype,
    TypeErrorPrototype,
    URIErrorPrototype,
    AggregateErrorPrototype,
    SuppressedErrorPrototype,
    DisposableStackPrototype,
    AsyncDisposableStackPrototype,
    Json,
    Intl,
    IntlSegmentsPrototype,
    IntlSegmentIteratorPrototype,
    Performance,
    Atomics,
    GlobalPromisePrototype,
    PromisePrototype,
    ArrayBufferPrototype,
    SharedArrayBufferPrototype,
    TypedArrayPrototype,
    Float64ArrayPrototype,
    Float32ArrayPrototype,
    Int32ArrayPrototype,
    Int16ArrayPrototype,
    Int8ArrayPrototype,
    Uint32ArrayPrototype,
    Uint16ArrayPrototype,
    Uint8ArrayPrototype,
    Uint8ClampedArrayPrototype,
    BigInt64ArrayPrototype,
    BigUint64ArrayPrototype,
    MapPrototype,
    MapIteratorPrototype,
    SetPrototype,
    SetIteratorPrototype,
    WeakMapPrototype,
    WeakSetPrototype,
    WeakRefPrototype,
    FinalizationRegistryPrototype,
    DataViewPrototype,
    DatePrototype,
    Temporal,
    TemporalInstantConstructor,
    TemporalInstantPrototype,
    TemporalPlainTimeConstructor,
    TemporalPlainTimePrototype,
    TemporalDurationConstructor,
    TemporalDurationPrototype,
    TemporalPlainDateConstructor,
    TemporalPlainDatePrototype,
    TemporalPlainDateTimeConstructor,
    TemporalPlainDateTimePrototype,
    TemporalPlainMonthDayConstructor,
    TemporalPlainMonthDayPrototype,
    TemporalPlainYearMonthConstructor,
    TemporalPlainYearMonthPrototype,
    TemporalZonedDateTimeConstructor,
    TemporalZonedDateTimePrototype,
    RegExpPrototype,
    RegExpLegacyMatchState,
    RegExpStringIteratorPrototype,
    IteratorPrototype,
    IteratorAdapterPrototype,
    IteratorWrapperPrototype,
    IteratorHelperPrototype,
    AsyncIteratorPrototype,
    GeneratorPrototype,
    GeneratorFunctionPrototype,
    AsyncGeneratorPrototype,
    AsyncGeneratorFunctionPrototype,
    AsyncFunctionPrototype,
    UrlPrototype,
    UrlSearchParamsPrototype,
    UrlSearchParamsIteratorPrototype,
    AbortControllerPrototype,
    AbortSignalPrototype,
    AbstractModuleSourceConstructor,
    AbstractModuleSourcePrototype,
    ShadowRealmConstructor,
    ShadowRealmPrototype,

    Count
}

/// <summary>
/// Realm-owned graph of well-known intrinsic objects. Mirrors the ECMA-262 Realm
/// Record's [[Intrinsics]] slot: every <see cref="RuntimeRealm"/> owns exactly one
/// <see cref="RuntimeIntrinsics"/> instance, and every JavaScript object reachable
/// from it (<c>Object.prototype</c>, every other built-in prototype, every built-in
/// function object, and every intrinsic property descriptor whose value is one of
/// those objects) is created for that realm alone.
/// </summary>
/// <remarks>
/// <para>
/// Slot creation is coordinated per slot. The thread that wins a slot runs the factory
/// and the initializer while every other thread waits for the fully initialized object,
/// so a half-wired intrinsic is never handed to a second thread. The winning thread
/// itself resolves the slot reentrantly to the object under construction, because the
/// mutually recursive intrinsic bootstrap cycles that ECMA-262 requires (for example
/// <c>Function.prototype.apply</c> being a function object whose own [[Prototype]] is
/// <c>Function.prototype</c>) must resolve against the partially wired object instead of
/// recursing forever. A failed initializer leaves the slot empty, so the next resolution
/// retries from scratch instead of publishing a permanently half-built object.
/// </para>
/// <para>
/// Lock order for the whole runtime (acquire left to right, never right to left):
/// <c>intrinsic slot gate</c> → <see cref="BuiltinDelegateFunctionAdapter.InitializationLock"/>.
/// The adapter lock is a leaf: any intrinsic an adapter-lock scope needs must be
/// materialized before the lock is taken (see <see cref="Function.InitializeFunctionInstance{T}(T)"/>).
/// The realm bootstrap is itself a slot (<see cref="RuntimeIntrinsicSlot.RealmBootstrap"/>),
/// so bootstrap and lazy slot creation share one protocol rather than two nested locks.
/// </para>
/// <para>
/// Besides the object slots this type owns the three realm-scoped side tables that
/// used to be process-wide and therefore leaked realm-created JavaScript objects
/// across realms:
/// <list type="bullet">
/// <item><description><see cref="BuiltinAdapters"/> — the stable
/// <see cref="BuiltinDelegateFunctionAdapter"/> identity for each runtime-owned
/// built-in delegate. The delegates themselves are immutable CLR metadata and stay
/// static; only the JavaScript-visible wrapper is realm-owned.</description></item>
/// <item><description><see cref="PrototypeSlots"/> — [[Prototype]] links for
/// JavaScript values that are not <see cref="JsObject"/> instances (for example
/// <c>Map</c>, <c>Set</c>, <c>RegExp</c>, <c>Date</c>, <c>Promise</c> and the
/// <see cref="System.Type"/> objects used as constructor identities).</description></item>
/// <item><description><see cref="IntrinsicDescriptors"/> — the intrinsic descriptor
/// baseline for those same non-<see cref="JsObject"/> targets.</description></item>
/// </list>
/// </para>
/// <para>
/// <see cref="Current"/> always resolves the ambient realm through
/// <see cref="RuntimeExecutionContext"/>; the ambient realm wins even when other realms
/// exist, so repeated resolutions inside one operation can never switch graphs. Only a
/// context-less caller (runtime unit tests that poke intrinsics directly) falls back to
/// a single deterministic process-default graph.
/// </para>
/// </remarks>
internal sealed class RuntimeIntrinsics
{
    private const int MaxWaitChainLength = 64;
    private const int PrototypeFamilyCount = 4;

    private static readonly TimeSpan WaitSlice = TimeSpan.FromMilliseconds(20);

    private static readonly object _processDefaultGate = new();
    /// <summary>
    /// Wait-for graph used to detect intrinsic initialization cycles that span threads.
    /// Maps a blocked thread to the slot it is blocked on.
    /// </summary>
    private static readonly ConcurrentDictionary<int, SlotEntry> _blockedThreads = new();

    private static RuntimeIntrinsics? _processDefault;
    private static long _nextId;

    [ThreadStatic]
    private static int _initializationDepth;

    private readonly object _slotTableGate = new();
    private readonly SlotEntry?[] _slots = new SlotEntry?[(int)RuntimeIntrinsicSlot.Count];
    private readonly long[] _prototypeMutationEpochs =
        new long[PrototypeFamilyCount];
    private long _numberStaticMutationEpoch;

    /// <summary>
    /// Fully initialized slot values. Only written after the slot's initializer has
    /// completed, so the lock-free read path can never observe a half-built object.
    /// </summary>
    private readonly object?[] _published = new object?[(int)RuntimeIntrinsicSlot.Count];

    internal RuntimeIntrinsics()
    {
        Id = Interlocked.Increment(ref _nextId);
    }

    /// <summary>
    /// Process-unique identifier, usable as a realm-change marker by callers that must
    /// not keep the intrinsic graph alive (see <c>Array</c>'s cached prototype-chain state).
    /// </summary>
    internal long Id { get; }

    internal RuntimeExecutionContext? ExecutionContext { get; set; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal long ReadPrototypeMutationEpoch(
        IntrinsicPrototypeFamily family)
    {
        var index = (int)family;
        if ((uint)index >= PrototypeFamilyCount)
        {
            throw new ArgumentOutOfRangeException(nameof(family));
        }

        return Volatile.Read(ref _prototypeMutationEpochs[index]);
    }

    internal long ReadNumberStaticMutationEpoch()
        => Volatile.Read(ref _numberStaticMutationEpoch);

    internal static void NotifyPrototypeMutation(object target)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (PropertyDescriptorStore.IsIntrinsicInitialization
            || IsInitializingOnCurrentThread)
        {
            return;
        }

        var intrinsics = RuntimeExecutionContext.Current?.Realm.Intrinsics
            ?? Volatile.Read(ref _processDefault);
        intrinsics?.NotifyOwnedPrototypeMutation(
            BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(target));
    }

    private void NotifyOwnedPrototypeMutation(object target)
    {
        var objectPrototype = Volatile.Read(
            ref _published[
                (int)RuntimeIntrinsicSlot.ObjectPrototype]);
        if (ReferenceEquals(
                target,
                Volatile.Read(
                    ref _published[
                        (int)RuntimeIntrinsicSlot.StringPrototype]))
            || ReferenceEquals(target, objectPrototype))
        {
            Interlocked.Increment(
                ref _prototypeMutationEpochs[
                    (int)IntrinsicPrototypeFamily.String]);
        }

        if (ReferenceEquals(
                target,
                Volatile.Read(
                    ref _published[
                        (int)RuntimeIntrinsicSlot.ArrayPrototype]))
            || ReferenceEquals(target, objectPrototype))
        {
            Interlocked.Increment(
                ref _prototypeMutationEpochs[
                    (int)IntrinsicPrototypeFamily.Array]);
        }

        if (ReferenceEquals(target, objectPrototype)
            || IsTypedArrayPrototype(target))
        {
            Interlocked.Increment(
                ref _prototypeMutationEpochs[
                    (int)IntrinsicPrototypeFamily.TypedArray]);
        }

        if (ReferenceEquals(
                target,
                Volatile.Read(
                    ref _published[
                        (int)RuntimeIntrinsicSlot.RegExpPrototype]))
            || ReferenceEquals(target, objectPrototype))
        {
            Interlocked.Increment(
                ref _prototypeMutationEpochs[
                    (int)IntrinsicPrototypeFamily.RegExp]);
        }

        if (target is GlobalThis
            || target is BuiltinDelegateFunctionAdapter numberAdapter
                && GlobalThis.IsNumberConstructorTarget(numberAdapter.Target))
        {
            Interlocked.Increment(
                ref _numberStaticMutationEpoch);
        }
    }

    private bool IsTypedArrayPrototype(object target)
    {
        for (var slot = RuntimeIntrinsicSlot.TypedArrayPrototype;
             slot <= RuntimeIntrinsicSlot.BigUint64ArrayPrototype;
             slot++)
        {
            if (ReferenceEquals(
                    target,
                    Volatile.Read(ref _published[(int)slot])))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Per-realm stable adapter identities for runtime-owned built-in delegates.
    /// </summary>
    internal BuiltinAdapterCache BuiltinAdapters { get; } = new();

    /// <summary>
    /// Per-realm [[Prototype]] storage for values that are not <see cref="JsObject"/>
    /// instances (<see cref="JsObject"/> stores its own prototype inline).
    /// </summary>
    internal RealmObjectTable<PrototypeSlot> PrototypeSlots { get; } = new();

    /// <summary>
    /// Per-realm intrinsic descriptor baseline for non-<see cref="JsObject"/> targets.
    /// </summary>
    internal PropertyDescriptorStore.IntrinsicPropertyDescriptorStore IntrinsicDescriptors { get; } = new();

    /// <summary>
    /// Per-realm built-in function values exposed by <see cref="GlobalThis"/>
    /// (<c>setTimeout</c>, <c>parseInt</c>, ...).
    /// </summary>
    internal ConcurrentDictionary<string, JsFunctionObject> GlobalFunctionValues { get; } =
        new(StringComparer.Ordinal);

    /// <summary>
    /// The intrinsic graph for the ambient realm, or the process default graph when
    /// no realm is active (runtime unit tests that poke intrinsics directly).
    /// </summary>
    /// <remarks>
    /// The ambient realm always wins: there is no "only one realm exists" shortcut,
    /// because such a shortcut changes answer the moment a second realm appears and can
    /// therefore hand two different graphs to one logical operation.
    /// </remarks>
    internal static RuntimeIntrinsics Current
    {
        get
        {
            // Cheap ambient fast path: one AsyncLocal read.
            var context = RuntimeExecutionContext.Current;
            return context != null
                ? context.Realm.Intrinsics
                : ResolveWithoutAmbientFrame();
        }
    }

    internal static void AssociateFunction(
        object functionObject,
        RuntimeIntrinsics? intrinsics = null)
    {
        ArgumentNullException.ThrowIfNull(functionObject);
        if (functionObject is JsFunctionObject jsFunctionObject
            && !ReferenceEquals(
                jsFunctionObject.OwningIntrinsics,
                intrinsics ?? Current))
        {
            throw new InvalidOperationException(
                "A function cannot be associated with a different realm.");
        }
    }

    internal static RuntimeIntrinsics GetFunctionRealm(object? functionObject)
    {
        if (functionObject is Proxy proxy)
        {
            return GetFunctionRealm(proxy.GetTarget("GetFunctionRealm"));
        }

        if (functionObject is BoundFunctionObject boundFunction)
        {
            return GetFunctionRealm(boundFunction.Target);
        }

        if (functionObject is JsFunctionObject jsFunctionObject)
        {
            return jsFunctionObject.OwningIntrinsics;
        }

        return Current;
    }

    /// <summary>
    /// True when this realm's global bootstrap has completed, or is running on the
    /// calling thread (the bootstrapping thread must observe the graph under
    /// construction instead of waiting for itself).
    /// </summary>
    internal bool IsBootstrapped
        => Volatile.Read(ref _published[(int)RuntimeIntrinsicSlot.RealmBootstrap]) != null
            || IsInitializingSlotOnCurrentThread(RuntimeIntrinsicSlot.RealmBootstrap);

    internal bool IsPublishedForTests(RuntimeIntrinsicSlot slot)
        => Volatile.Read(ref _published[(int)slot]) is not null;

    /// <summary>
    /// True while the calling thread is inside an intrinsic factory/initializer. Such a
    /// thread must never block on a bootstrap gate: it is already part of the graph
    /// being built and has to keep making progress.
    /// </summary>
    internal static bool IsInitializingOnCurrentThread => _initializationDepth > 0;

    internal object ObjectPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.ObjectPrototype, static () => new JsObject());

    internal object ArrayPrototype
        => JavaScriptRuntime.Array.GetPrototype(this);

    internal object ErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.ErrorPrototype, static () => new JsObject());

    internal object EvalErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.EvalErrorPrototype, static () => new JsObject());

    internal object RangeErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.RangeErrorPrototype, static () => new JsObject());

    internal object ReferenceErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.ReferenceErrorPrototype, static () => new JsObject());

    internal object SyntaxErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.SyntaxErrorPrototype, static () => new JsObject());

    internal object TypeErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.TypeErrorPrototype, static () => new JsObject());

    internal object URIErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.URIErrorPrototype, static () => new JsObject());

    internal object AggregateErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.AggregateErrorPrototype, static () => new JsObject());

    internal object SuppressedErrorPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.SuppressedErrorPrototype, static () => new JsObject());

    internal object Json
        => GetOrCreate(RuntimeIntrinsicSlot.Json, static () => new JsObject());

    internal object Intl
        => GetOrCreate(RuntimeIntrinsicSlot.Intl, static () => new JsObject());

    internal Node.PerfHooks.Performance Performance
        => GetOrCreate(
            RuntimeIntrinsicSlot.Performance,
            static () => new Node.PerfHooks.Performance());

    internal object Atomics
        => GetOrCreate(RuntimeIntrinsicSlot.Atomics, static () => new JsObject());

    internal object NumberPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.NumberPrototype, static () => new JsObject());

    internal object BooleanPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.BooleanPrototype, static () => new JsObject());

    internal object BigIntPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.BigIntPrototype, static () => new JsObject());

    internal object SymbolPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.SymbolPrototype, static () => new JsObject());

    internal object GlobalPromisePrototype
        => GetOrCreate(RuntimeIntrinsicSlot.GlobalPromisePrototype, static () => new JsObject());

    internal object ArrayBufferPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.ArrayBufferPrototype, static () => new JsObject());

    internal object SharedArrayBufferPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.SharedArrayBufferPrototype, static () => new JsObject());

    internal object TypedArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.TypedArrayPrototype, static () => new JsObject());

    internal object Float64ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Float64ArrayPrototype, static () => new JsObject());

    internal object Float32ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Float32ArrayPrototype, static () => new JsObject());

    internal object Int32ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Int32ArrayPrototype, static () => new JsObject());

    internal object Int16ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Int16ArrayPrototype, static () => new JsObject());

    internal object Int8ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Int8ArrayPrototype, static () => new JsObject());

    internal object Uint32ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Uint32ArrayPrototype, static () => new JsObject());

    internal object Uint16ArrayPrototype
        => GetOrCreate(RuntimeIntrinsicSlot.Uint16ArrayPrototype, static () => new JsObject());

    internal object? GetConstructorPrototype(Type type)
        => type == typeof(JavaScriptRuntime.Array) ? ArrayPrototype
            : type == typeof(JavaScriptRuntime.Promise) ? Promise.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.AggregateError) ? AggregateErrorPrototype
            : type == typeof(JavaScriptRuntime.SuppressedError) ? SuppressedErrorPrototype
            : type == typeof(JavaScriptRuntime.Error) ? ErrorPrototype
            : type == typeof(JavaScriptRuntime.EvalError) ? EvalErrorPrototype
            : type == typeof(JavaScriptRuntime.RangeError) ? RangeErrorPrototype
            : type == typeof(JavaScriptRuntime.ReferenceError) ? ReferenceErrorPrototype
            : type == typeof(JavaScriptRuntime.SyntaxError) ? SyntaxErrorPrototype
            : type == typeof(JavaScriptRuntime.TypeError) ? TypeErrorPrototype
            : type == typeof(JavaScriptRuntime.URIError) ? URIErrorPrototype
            : type == typeof(JavaScriptRuntime.Boolean) ? BooleanPrototype
            : type == typeof(JavaScriptRuntime.Number) ? NumberPrototype
            : type == typeof(JavaScriptRuntime.String) ? String.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.ArrayBuffer) ? ArrayBufferPrototype
            : type == typeof(JavaScriptRuntime.SharedArrayBuffer) ? SharedArrayBufferPrototype
            : type == typeof(JavaScriptRuntime.DataView) ? DataView.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.Map) ? Map.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.Set) ? Set.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.WeakMap) ? WeakMap.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.WeakSet) ? WeakSet.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.WeakRef) ? WeakRef.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.FinalizationRegistry) ? FinalizationRegistry.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.RegExp) ? RegExp.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.Float64Array) ? Float64ArrayPrototype
            : type == typeof(JavaScriptRuntime.Float32Array) ? Float32ArrayPrototype
            : type == typeof(JavaScriptRuntime.Int32Array) ? Int32ArrayPrototype
            : type == typeof(JavaScriptRuntime.Int16Array) ? Int16ArrayPrototype
            : type == typeof(JavaScriptRuntime.Int8Array) ? Int8ArrayPrototype
            : type == typeof(JavaScriptRuntime.Uint32Array) ? Uint32ArrayPrototype
            : type == typeof(JavaScriptRuntime.Uint16Array) ? Uint16ArrayPrototype
            : type == typeof(JavaScriptRuntime.Uint8Array) ? Uint8Array.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.Uint8ClampedArray) ? Uint8ClampedArray.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.BigInt64Array) ? BigInt64Array.GetPrototype(this)
            : type == typeof(JavaScriptRuntime.BigUint64Array) ? BigUint64Array.GetPrototype(this)
            : null;

    /// <summary>
    /// Returns the intrinsic in <paramref name="slot"/>, creating it on first use.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <paramref name="create"/> must only allocate the bare object and must not resolve
    /// other intrinsics: the result is published to the owning thread before
    /// <paramref name="initialize"/> runs, so nested lookups of the same slot from within
    /// <paramref name="initialize"/> observe the object under construction instead of
    /// recursing.
    /// </para>
    /// <para>
    /// Other threads block until <paramref name="initialize"/> has completed and never
    /// observe the object under construction. If <paramref name="initialize"/> throws,
    /// the slot is reset to empty so the next resolution retries instead of publishing a
    /// permanently half-built intrinsic.
    /// </para>
    /// </remarks>
    internal T GetOrCreate<T>(
        RuntimeIntrinsicSlot slot,
        Func<T> create,
        Action<T>? initialize = null)
        where T : class
    {
        var index = (int)slot;
        if (Volatile.Read(ref _published[index]) is T ready)
        {
            return ready;
        }

        var entry = GetOrAddEntry(index);
        var threadId = Environment.CurrentManagedThreadId;

        lock (entry.Gate)
        {
            while (true)
            {
                if (entry.Status == SlotStatus.Initialized)
                {
                    return (T)entry.Value!;
                }

                if (entry.Status == SlotStatus.Empty)
                {
                    entry.Status = SlotStatus.Initializing;
                    entry.OwnerThreadId = threadId;
                    break;
                }

                // The owning thread resolves reentrantly; that is how the ECMA-262
                // intrinsic bootstrap cycles terminate without exposing the object under
                // construction to another thread.
                if (entry.OwnerThreadId == threadId)
                {
                    if (entry.Value is T underConstruction)
                    {
                        return underConstruction;
                    }

                    throw new InvalidOperationException(
                        $"Intrinsic slot '{slot}' was resolved reentrantly from its own factory. "
                        + "Factories must only allocate the bare object; move dependent work into the initializer.");
                }

                if (WouldDeadlock(entry, threadId))
                {
                    throw new InvalidOperationException(
                        $"Cross-thread intrinsic initialization cycle detected while resolving slot '{slot}'.");
                }

                Wait(entry, threadId);
            }
        }

        return RunInitializer(entry, index, create, initialize);
    }

    /// <summary>
    /// Runs this realm's one-time global bootstrap, blocking concurrent callers until it
    /// has completed. Reentrant calls from the bootstrapping thread are no-ops.
    /// </summary>
    internal void EnsureBootstrapped(Action bootstrap)
    {
        ArgumentNullException.ThrowIfNull(bootstrap);
        if (IsBootstrapped)
        {
            return;
        }

        GetOrCreate(
            RuntimeIntrinsicSlot.RealmBootstrap,
            static () => new object(),
            _ => bootstrap());
    }

    /// <summary>
    /// True while <paramref name="slot"/> is being initialized by the calling thread.
    /// </summary>
    internal bool IsInitializingSlotOnCurrentThread(RuntimeIntrinsicSlot slot)
    {
        var entry = Volatile.Read(ref _slots[(int)slot]);
        return entry != null
            && Volatile.Read(ref entry.OwnerThreadId) == Environment.CurrentManagedThreadId;
    }

    /// <summary>
    /// Releases the realm's intrinsic object graph (ECMA-262 realms are dropped whole).
    /// </summary>
    internal void Dispose()
    {
        lock (_slotTableGate)
        {
            System.Array.Clear(_slots);
            System.Array.Clear(_published);
        }

        BuiltinAdapters.Clear();
        GlobalFunctionValues.Clear();
        PrototypeSlots.Clear();
        IntrinsicDescriptors.Clear();
    }

    private SlotEntry GetOrAddEntry(int index)
    {
        var existing = Volatile.Read(ref _slots[index]);
        if (existing != null)
        {
            return existing;
        }

        var candidate = new SlotEntry();
        return Interlocked.CompareExchange(ref _slots[index], candidate, null) ?? candidate;
    }

    private T RunInitializer<T>(
        SlotEntry entry,
        int index,
        Func<T> create,
        Action<T>? initialize)
        where T : class
    {
        T value;
        _initializationDepth++;
        try
        {
            value = create();

            lock (entry.Gate)
            {
                entry.Value = value;
                Monitor.PulseAll(entry.Gate);
            }

            initialize?.Invoke(value);
        }
        catch
        {
            lock (entry.Gate)
            {
                entry.Value = null;
                entry.Status = SlotStatus.Empty;
                entry.OwnerThreadId = 0;
                Monitor.PulseAll(entry.Gate);
            }

            throw;
        }
        finally
        {
            _initializationDepth--;
        }

        lock (entry.Gate)
        {
            entry.Status = SlotStatus.Initialized;
            entry.OwnerThreadId = 0;
            Monitor.PulseAll(entry.Gate);
        }

        // Only published once the initializer completed, and only while this entry is
        // still the realm's live entry for the slot (a realm disposed mid-initialization
        // must stay dropped).
        lock (_slotTableGate)
        {
            if (ReferenceEquals(_slots[index], entry))
            {
                Volatile.Write(ref _published[index], value);
            }
        }

        return value;
    }

    private static void Wait(SlotEntry entry, int threadId)
    {
        _blockedThreads[threadId] = entry;
        try
        {
            // Bounded so the cycle check above is re-evaluated periodically: a wait-for
            // edge that only appears after this thread blocked is then still noticed.
            Monitor.Wait(entry.Gate, WaitSlice);
        }
        finally
        {
            _blockedThreads.TryRemove(threadId, out _);
        }
    }

    /// <summary>
    /// Walks the wait-for graph from <paramref name="target"/>'s owner and reports
    /// whether blocking on it would close a cycle back to <paramref name="threadId"/>.
    /// </summary>
    private static bool WouldDeadlock(SlotEntry target, int threadId)
    {
        var current = target;
        for (var hop = 0; hop < MaxWaitChainLength; hop++)
        {
            var owner = Volatile.Read(ref current.OwnerThreadId);
            if (owner == 0)
            {
                return false;
            }

            if (owner == threadId)
            {
                return true;
            }

            if (!_blockedThreads.TryGetValue(owner, out var next))
            {
                return false;
            }

            current = next;
        }

        // Pathologically long chain: treat as a cycle rather than risk blocking forever.
        return true;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static RuntimeIntrinsics ResolveWithoutAmbientFrame()
    {
        var context = RuntimeExecutionContext.CurrentOrOverride;
        if (context != null)
        {
            return context.Realm.Intrinsics;
        }

        var processDefault = Volatile.Read(ref _processDefault);
        if (processDefault != null)
        {
            return processDefault;
        }

        lock (_processDefaultGate)
        {
            processDefault = _processDefault;
            if (processDefault == null)
            {
                processDefault = new RuntimeIntrinsics();
                Volatile.Write(ref _processDefault, processDefault);
            }

            return processDefault;
        }
    }

    private enum SlotStatus
    {
        Empty,
        Initializing,
        Initialized
    }

    /// <summary>
    /// Coordination state for a single intrinsic slot.
    /// </summary>
    private sealed class SlotEntry
    {
        internal readonly object Gate = new();

        /// <summary>
        /// The slot's object. Visible to other threads only once
        /// <see cref="Status"/> is <see cref="SlotStatus.Initialized"/>, except for a
        /// thread whose wait would close an initialization cycle.
        /// </summary>
        internal object? Value;

        internal SlotStatus Status;

        internal int OwnerThreadId;
    }

    /// <summary>
    /// [[Prototype]] storage for a single non-<see cref="JsObject"/> target.
    /// </summary>
    internal sealed class PrototypeSlot
    {
        internal object? Prototype;
    }

    /// <summary>
    /// Realm-owned stable adapter identities for runtime-owned built-in delegates.
    /// Keyed by immutable CLR metadata (declaring type / delegate target instance plus
    /// method handle and delegate type); only the produced adapter is realm-created.
    /// </summary>
    internal sealed class BuiltinAdapterCache
    {
        private sealed class Entries
        {
            internal ConcurrentDictionary<
                (RuntimeMethodHandle Method, Type DelegateType),
                BuiltinDelegateFunctionAdapter> Adapters { get; } = new();
        }

        private readonly ConcurrentDictionary<object, Entries> _adapters =
            new(ReferenceEqualityComparer.Instance);

        internal BuiltinDelegateFunctionAdapter GetOrAdd(
            Delegate target,
            Func<Delegate, BuiltinDelegateFunctionAdapter> factory)
        {
            var owner = target.Target
                ?? (object?)target.Method.DeclaringType
                ?? throw new InvalidOperationException(
                    "Runtime-owned static delegates require a declaring type.");
            var entries = _adapters.GetOrAdd(owner, static _ => new Entries());

            return entries.Adapters.GetOrAdd(
                (target.Method.MethodHandle, target.GetType()),
                _ => factory(target));
        }

        internal bool Contains(Delegate target)
        {
            var owner = target.Target ?? (object?)target.Method.DeclaringType;
            return owner is not null
                && _adapters.TryGetValue(owner, out var entries)
                && entries.Adapters.ContainsKey(
                    (target.Method.MethodHandle, target.GetType()));
        }

        internal void Clear()
        {
            _adapters.Clear();
        }
    }
}
