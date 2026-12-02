using JavaScriptRuntime.Modules.CommonJS;
using JavaScriptRuntime.Modules.Shared;
using Jroc.Runtime;

namespace JavaScriptRuntime;

internal sealed class ShadowRealm : JsObject
{
    private readonly RuntimeExecutionContext _context;
    private readonly IJsDynamicCodeCompiler _compiler;

    private ShadowRealm(RuntimeExecutionContext context, IJsDynamicCodeCompiler compiler, object prototype)
    {
        _context = context;
        _compiler = compiler;
        PrototypeChain.InitializePrototype(this, prototype);
    }

    internal static JsFunctionObject Constructor => GetConstructor(RuntimeIntrinsics.Current);

    private static ShadowRealmConstructor GetConstructor(RuntimeIntrinsics intrinsics)
        => intrinsics.GetOrCreate(
            RuntimeIntrinsicSlot.ShadowRealmConstructor,
            static () => new ShadowRealmConstructor(),
            constructor =>
            {
                using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                Function.InitializeFunctionInstance(constructor, 0, nameof(ShadowRealm), false);
                PropertyDescriptorStore.DefineOrUpdate(constructor, "prototype", new JsPropertyDescriptor
                {
                    Kind = JsPropertyDescriptorKind.Data,
                    Value = GetPrototype(intrinsics),
                    Writable = false,
                    Enumerable = false,
                    Configurable = false
                });
            });

    private static JsObject GetPrototype(RuntimeIntrinsics intrinsics)
        => intrinsics.GetOrCreate(
            RuntimeIntrinsicSlot.ShadowRealmPrototype,
            static () => new JsObject(),
            prototype =>
            {
                using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                PrototypeChain.SetPrototype(prototype, intrinsics.ObjectPrototype);
                GlobalThis.DefineIntrinsicDataProperty(prototype, "constructor", GetConstructor(intrinsics));
                GlobalThis.DefineBuiltinFunctionProperty(prototype, "evaluate", (BuiltinFunction1)Evaluate, 1);
                GlobalThis.DefineBuiltinFunctionProperty(prototype, "importValue", (BuiltinFunction2)ImportValue, 2);
                Function.DefineMetadataProperty(prototype, Symbol.toStringTag.DebugId, nameof(ShadowRealm));
            });

    private static object? Evaluate(object? receiver, object? source)
    {
        var realm = RequireRealm(receiver);
        if (source is not string sourceText)
            throw new TypeError("ShadowRealm.prototype.evaluate requires a string");

        Func<object?> evaluate;
        try
        {
            evaluate = realm._compiler.CompileScript(sourceText, isRealmEvaluation: true);
        }
        catch (SyntaxError error)
        {
            throw new SyntaxError(error.Message);
        }

        object? value;
        try
        {
            using var scope = realm._context.Enter();
            value = evaluate();
        }
        catch (Exception error) when (IsScriptException(error))
        {
            throw new TypeError("ShadowRealm script evaluation threw an exception");
        }

        return Wrap(value);
    }

    private static object? ImportValue(object? receiver, object? specifier, object? exportName)
    {
        var realm = RequireRealm(receiver);
        var specifierText = DotNet2JSConversions.ToStringRejectingSymbols(specifier);
        if (exportName is not string name)
            throw new TypeError("ShadowRealm.prototype.importValue requires a string export name");

        var caller = RuntimeExecutionContext.Current!;
        var parent = caller.GetCurrentParentModule()?.id ?? caller.GetModuleLocation().Filename;
        return ((Promise)Promise.resolve(null)!).then(new BuiltinFunction1((_, _) =>
        {
            object? module;
            Promise? evaluation;
            try
            {
                using var scope = realm._context.Enter();
                var require = realm._context.Services.Resolve<Require>();
                module = require.ImportShadowRealmModule(parent, specifierText);
                evaluation = require.GetModuleEvaluationPromise(parent, specifierText);
            }
            catch (Exception error) when (IsScriptException(error))
            {
                throw new TypeError("ShadowRealm module import failed");
            }

            return evaluation is null
                ? ReadExport(realm, module, name)
                : evaluation.then(
                    new BuiltinFunction1((_, _) => ReadExport(realm, module, name)),
                    new BuiltinFunction1((_, _) => throw new TypeError("ShadowRealm module evaluation failed")));
        }));
    }

    private static object? ReadExport(ShadowRealm realm, object? module, string name)
    {
        object? value;
        try
        {
            using var scope = realm._context.Enter();
            var ns = EsModuleInterop.ToDynamicImportResult(module);
            if (!ObjectRuntime.hasOwn(ns, name))
                throw new TypeError("The module does not provide the requested export");
            value = ObjectRuntime.GetItem(ns, name);
        }
        catch (Exception error) when (IsScriptException(error))
        {
            throw new TypeError("Cannot read the requested ShadowRealm module export");
        }
        return Wrap(value);
    }

    private static ShadowRealm RequireRealm(object? receiver)
        => receiver as ShadowRealm ?? throw new TypeError("Receiver is not a ShadowRealm object");

    private static bool IsScriptException(Exception error)
        => error is Error or JsThrownValueException;

    private static object? Wrap(object? value)
    {
        if (TypeUtilities.IsPrimitive(value))
            return value;
        if (!CallableOperations.IsCallable(value))
            throw new TypeError("Only primitives and callable values can cross a ShadowRealm boundary");

        RuntimeIntrinsics targetRealm;
        double length;
        string name;
        try
        {
            targetRealm = RuntimeIntrinsics.GetFunctionRealm(value);
            length = Function.ComputeCopiedFunctionLength(value!);
            name = ObjectRuntime.GetItem(value!, "name") as string ?? string.Empty;
        }
        catch (Exception error) when (IsScriptException(error))
        {
            throw new TypeError("Cannot create a wrapper for this ShadowRealm function");
        }

        var wrapped = new WrappedFunction(value!, targetRealm);
        Function.InitializeFunctionInstance(wrapped, length, name, false);
        return wrapped;
    }

    private sealed class WrappedFunction(object target, RuntimeIntrinsics targetRealm) : JsFunctionObject
    {
        public override bool RequiresInvocationContext => false;

        protected override object? CallCore(object? thisArgument, in JsCallArguments arguments)
        {
            object? result;
            try
            {
                using var scope = targetRealm.ExecutionContext?.Enter();
                var wrappedThis = Wrap(thisArgument);
                var wrappedArguments = new object?[arguments.Count];
                for (var i = 0; i < wrappedArguments.Length; i++)
                    wrappedArguments[i] = Wrap(arguments.GetArgument(i));
                result = CallableOperations.Call(target, wrappedThis, wrappedArguments);
            }
            catch (Exception error) when (IsScriptException(error))
            {
                throw new TypeError("ShadowRealm function call failed");
            }

            return Wrap(result);
        }
    }

    private sealed class ShadowRealmConstructor : JsFunctionObject
    {
        public override bool IsConstructor => true;
        internal override bool SelectsConstructedPrototype => true;

        protected override object? CallCore(object? thisArgument, in JsCallArguments arguments)
            => throw new TypeError("ShadowRealm must be called with new");

        protected override object? ConstructCore(in JsCallArguments arguments, object? newTarget)
        {
            var caller = RuntimeExecutionContext.Current!;
            var compiler = caller.Services.Resolve<IJsDynamicCodeCompiler>();
            var prototype = ObjectRuntime.GetItem(newTarget ?? this, "prototype");
            if (TypeUtilities.IsPrimitive(prototype))
                prototype = GetPrototype(RuntimeIntrinsics.GetFunctionRealm(newTarget ?? this));
            var realm = caller.Agent.CreateRealm();
            try
            {
                RuntimeServices.ConfigureServiceProvider(realm.Services);
                realm.ModuleState.ModulesAssembly = caller.Realm.ModuleState.ModulesAssembly;
                realm.Services.RegisterInstance(compiler);
                realm.Services.RegisterInstance(new GlobalThisOptions { IsShadowRealm = true });
                var context = RuntimeExecutionContext.GetOrCreate(realm.Services);
                return new ShadowRealm(context, compiler, prototype!);
            }
            catch
            {
                realm.Dispose();
                throw;
            }
        }
    }
}
