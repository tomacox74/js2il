using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Jroc.Runtime;

namespace JavaScriptRuntime
{
    /// <summary>
    /// ECMAScript Function helpers shared by generated function objects and explicit
    /// runtime-owned built-in delegate adapters.
    /// </summary>
[IntrinsicObject("Function")]
public static class Function
{
        [ThreadStatic]
        private static Stack<object>? _generatedConstructionReceivers;

    private static readonly BuiltinFunction0 _restrictedPropertyThrower =
        static _ => throw new TypeError("Cannot access restricted function property");

    internal static JsFunctionObject RestrictedPropertyThrower
    {
        get
        {
            var prototype = Prototype;
            return RuntimeIntrinsics.Current.GetOrCreate(
                RuntimeIntrinsicSlot.ThrowTypeError,
                static () => new BuiltinDelegateFunctionAdapter(_restrictedPropertyThrower),
                thrower =>
                {
                    using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                    PrototypeChain.InitializePrototype(thrower, prototype);
                    DefineMetadataProperty(thrower, "length", 0d);
                    DefineMetadataProperty(thrower, "name", string.Empty);
                    ObjectRuntime.freeze(thrower);
                });
        }
    }

    /// <summary>
    /// This realm's <c>%Function.prototype%</c>. Realm-owned (issue #1824): the object
    /// is published into the realm's intrinsic slot before its own methods are wired,
    /// because <c>Function.prototype.apply</c> and friends are themselves function
    /// objects whose [[Prototype]] is <c>%Function.prototype%</c>.
    /// </summary>
    internal static JsObject Prototype
        => GetPrototype(RuntimeIntrinsics.Current);

    internal static JsObject GetPrototype(RuntimeIntrinsics intrinsics)
        => intrinsics.GetOrCreate(
            RuntimeIntrinsicSlot.FunctionPrototype,
            static () => new JsObject(),
            static prototype => InitializePrototypeSurface(prototype));

    internal static JsObject RestrictedPropertiesPrototype
        => RuntimeIntrinsics.Current.GetOrCreate(
            RuntimeIntrinsicSlot.FunctionRestrictedPropertiesPrototype,
            static () => new JsObject(),
            static prototype => InitializeRestrictedPropertiesPrototype(prototype));

    internal static void ConfigureIntrinsicSurface(object constructorValue)
    {
        using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

        PrototypeChain.SetPrototype(Prototype, GlobalThis.ObjectPrototypeValue);
        PrototypeChain.SetPrototype(RestrictedPropertiesPrototype, Prototype);
        GlobalThis.ConfigureBuiltinFunctionObject(constructorValue);
        DefineMetadataProperty(constructorValue, "length", 1d);
        MarkConstructible(constructorValue);
        PropertyDescriptorStore.DefineOrUpdate(constructorValue, "prototype", new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = false,
            Writable = false,
            Value = Prototype
        });
        PropertyDescriptorStore.DefineOrUpdate(Prototype, "constructor", new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = true,
            Writable = true,
            Value = constructorValue
        });
    }

    private static void InitializePrototypeSurface(JsObject prototype)
    {
        prototype.MarkFunctionPrototype();
        using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

        PrototypeChain.SetPrototype(prototype, GlobalThis.ObjectPrototypeValue);
        PropertyDescriptorStore.DefineOrUpdate(prototype, "length", new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = true,
            Writable = false,
            Value = 0d
        });
        DefineMetadataProperty(prototype, "name", string.Empty);
        DefinePrototypeMethod(prototype, "apply", (BuiltinFunction2)PrototypeApply, 2);
        DefinePrototypeMethod(prototype, "call", (BuiltinFunctionVariadic)PrototypeCall, 1);
        DefinePrototypeMethod(prototype, "bind", (BuiltinFunctionVariadic)PrototypeBind, 1);
        DefinePrototypeMethod(prototype, "toString", (BuiltinFunction0)PrototypeToString, 0);
        var hasInstance = CreateBuiltinPrototypeFunction(
            (BuiltinFunction1)PrototypeHasInstance, 1, "[Symbol.hasInstance]");
        PrototypeChain.SetPrototype(hasInstance, prototype);
        PropertyDescriptorStore.DefineOrUpdate(prototype, Symbol.hasInstance.DebugId, new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = false,
            Writable = false,
            Value = hasInstance
        });
        DefineRestrictedProperty(prototype, "caller");
        DefineRestrictedProperty(prototype, "arguments");
    }

    private static object PrototypeHasInstance(object? thisArgument, object? value)
        => Operators.OrdinaryHasInstance(value, thisArgument);

    private static void DefinePrototypeMethod(JsObject prototype, string name, Delegate method, double length)
    {
        var value = CreateBuiltinPrototypeFunction(method, length, name);
        PrototypeChain.SetPrototype(value, prototype);
        PropertyDescriptorStore.DefineOrUpdate(prototype, name, new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = true,
            Writable = true,
            Value = value
        });
    }

    internal static bool TryGetPrototypeValue(string name, out object? value)
    {
        if (PropertyDescriptorStore.TryGetOwn(Prototype, name, out var descriptor)
            && descriptor.Kind == JsPropertyDescriptorKind.Data)
        {
            value = descriptor.Value;
            return true;
        }

        value = null;
        return false;
    }

    private static Delegate CreateBuiltinPrototypeFunction(Delegate method, double length, string name)
    {
        ConfigureCallableObject(method, hasRestrictedProperties: false);
        PropertyDescriptorStore.DefineOrUpdate(method, "length", new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = true,
            Writable = false,
            Value = length
        });
        PropertyDescriptorStore.DefineOrUpdate(method, "name", new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = true,
            Writable = false,
            Value = name
        });
        PropertyDescriptorStore.DefineOrUpdate(method, "prototype", new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Data,
            Enumerable = false,
            Configurable = false,
            Writable = false,
            Value = null
        });
        return method;
    }

    private static void InitializeRestrictedPropertiesPrototype(JsObject prototype)
    {
        using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

        PrototypeChain.SetPrototype(prototype, Prototype);
        DefineRestrictedProperty(prototype, "caller");
        DefineRestrictedProperty(prototype, "arguments");
    }

    private static void DefineRestrictedProperty(object target, string propertyName)
    {
        var thrower = RestrictedPropertyThrower;
        PropertyDescriptorStore.DefineOrUpdate(target, propertyName, new JsPropertyDescriptor
        {
            Kind = JsPropertyDescriptorKind.Accessor,
            Enumerable = false,
            Configurable = true,
            Get = thrower,
            Set = thrower
        });
    }

    internal static void ConfigureCallableObject(object functionValue, bool hasRestrictedProperties)
    {
        functionValue =
            BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(
                functionValue);

        // Resolved before the adapter lock: see MaterializeFunctionIntrinsics.
        var prototype = MaterializeFunctionIntrinsics(ordinaryPrototypeRequired: false);

        if (functionValue is BuiltinDelegateFunctionAdapter adapter)
        {
            lock (adapter.InitializationLock)
            {
                using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                ConfigureCallableObjectCore(functionValue, prototype, hasRestrictedProperties);
            }
            return;
        }

        ConfigureCallableObjectCore(functionValue, prototype, hasRestrictedProperties);
    }

    private static void ConfigureCallableObjectCore(
        object functionValue,
        JsObject prototype,
        bool hasRestrictedProperties)
    {
        PrototypeChain.SetPrototype(functionValue, prototype);
        if (hasRestrictedProperties)
        {
            DefineRestrictedFunctionProperties(functionValue);
        }
    }

    /// <summary>
    /// Materializes every intrinsic a <see cref="BuiltinDelegateFunctionAdapter.InitializationLock"/>
    /// scope needs, before that lock is taken.
    /// </summary>
    /// <remarks>
    /// The adapter lock is a leaf in the runtime's lock order (intrinsic slot gate →
    /// adapter lock). Resolving <c>%Function.prototype%</c> or <c>%Object.prototype%</c>
    /// while holding an adapter lock would invert that order against an intrinsic
    /// initializer that configures built-in function objects, which is a deadlock.
    /// </remarks>
    private static JsObject MaterializeFunctionIntrinsics(bool ordinaryPrototypeRequired)
    {
        var prototype = Prototype;
        if (ordinaryPrototypeRequired)
        {
            // EnsureOrdinaryFunctionPrototype allocates through
            // ObjectRuntime.CreateOrdinaryObject, which needs %Object.prototype%.
            _ = GlobalThis.ObjectPrototypeValue;
        }

        return prototype;
    }

    internal static void DefineRestrictedFunctionProperties(object functionValue)
    {
        DefineRestrictedProperty(functionValue, "caller");
        DefineRestrictedProperty(functionValue, "arguments");
    }

    public static T InitializeLegacyFunctionProperties<T>(T functionValue)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(functionValue);
        DefineLegacyFunctionProperty(functionValue, "caller");
        DefineLegacyFunctionProperty(functionValue, "arguments");
        return functionValue;
    }

    private static void DefineLegacyFunctionProperty(
        object functionValue,
        string propertyName)
    {
        PropertyDescriptorStore.DefineOrUpdate(
            functionValue,
            propertyName,
            new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = false,
                Value = null
            });
    }

    internal static bool HasRestrictedFunctionProperties(object? functionValue)
        => functionValue is not null
            && PropertyDescriptorStore.TryGetOwn(functionValue, "caller", out var caller)
            && caller.Kind == JsPropertyDescriptorKind.Accessor
            && PropertyDescriptorStore.TryGetOwn(functionValue, "arguments", out var arguments)
            && arguments.Kind == JsPropertyDescriptorKind.Accessor;

    internal static object? GetEffectiveThisArg(
        object functionValue,
        bool usesEcmaScriptThisBinding,
        object? thisArg)
    {
        return (thisArg is null || thisArg is JsNull)
            && usesEcmaScriptThisBinding
            && !HasRestrictedFunctionProperties(functionValue)
            ? GlobalThis.globalThis
            : thisArg;
    }

    public static object? ResolveOrdinaryThisArgument(object? thisArg)
    {
        if (thisArg is null or JsNull)
        {
            return GlobalThis.globalThis;
        }

        // OrdinaryCallBindThis (10.2.1.2) step 7.b: box a non-object thisArg via ToObject
        // when binding a non-strict function's `this`.
        return Proxy.IsObjectLikeValue(thisArg) ? thisArg : ObjectRuntime.Construct(thisArg);
    }

        private static bool IsCallableObject(object? target)
            => CallableOperations.IsCallable(target);

        private static object? PrototypeApply(object? thisArgument, object? thisArgArgument, object? argArrayArgument)
        {
            if (!IsCallableObject(thisArgument))
            {
                throw new TypeError("Function.prototype.apply called on non-function");
            }

            return Apply(thisArgument!, thisArgArgument, argArrayArgument);
        }

        internal static bool IsPrototypeCall(Delegate target)
            => target.Equals((BuiltinFunctionVariadic)PrototypeCall);

        private static object? PrototypeCall(object? thisArgument, in JsCallArguments arguments)
        {
            if (!IsCallableObject(thisArgument))
            {
                throw new TypeError("Function.prototype.call called on non-function");
            }

            var thisArg = arguments.GetArgument(0);
            var callArgs = Tail(arguments);

            return Call(thisArgument!, thisArg, callArgs);
        }

        private static object? PrototypeBind(object? thisArgument, in JsCallArguments arguments)
        {
            if (!CallableOperations.IsCallable(thisArgument))
            {
                throw new TypeError("Function.prototype.bind called on non-function");
            }

            var thisArg = arguments.GetArgument(0);
            var boundArgs = Tail(arguments);

            return Bind(thisArgument!, thisArg, boundArgs);
        }

        private static object? PrototypeToString(object? thisArgument)
        {
            if (thisArgument is JsFunctionObject function
                && (function.SourceText ?? ObjectMethodSources.GetSource(function.GetType())) is { } source)
            {
                return source;
            }

            if (CallableOperations.IsCallable(thisArgument))
            {
                var name = ObjectRuntime.GetProperty(thisArgument!, "name") as string
                    ?? string.Empty;
                return FormatNativeSource(name);
            }
            throw new TypeError("Function.prototype.toString called on non-function");
        }

        /// <summary>
        /// Returns every argument after the leading <c>thisArg</c> as an array, for
        /// forwarding to <see cref="Call(object, object?, object?[])"/>/<see cref="Bind"/>.
        /// </summary>
        private static object?[] Tail(in JsCallArguments arguments)
        {
            var count = arguments.Count;
            if (count <= 1)
            {
                return System.Array.Empty<object?>();
            }

            var tail = new object?[count - 1];
            for (var index = 0; index < tail.Length; index++)
            {
                tail[index] = arguments.GetArgument(index + 1);
            }

            return tail;
        }

        private static object?[] NormalizeApplyArguments(object? argArray)
        {
            if (argArray is null || argArray is JsNull)
            {
                return System.Array.Empty<object?>();
            }

            if (argArray is JavaScriptRuntime.Array jsArr)
            {
                return jsArr.ToArray();
            }

            if (argArray is object?[] objArr)
            {
                return objArr;
            }

            if (argArray is ArgumentsObject)
            {
                var lengthValue = ObjectRuntime.GetProperty(argArray, "length");
                var numericLength = TypeUtilities.ToNumber(lengthValue);
                var length = double.IsNaN(numericLength) || numericLength <= 0d
                    ? 0
                    : (int)global::System.Math.Min(
                        global::System.Math.Truncate(numericLength),
                        int.MaxValue);
                var arguments = new object?[length];
                for (var index = 0; index < length; index++)
                {
                    arguments[index] = ObjectRuntime.GetProperty(
                        argArray,
                        index.ToString(global::System.Globalization.CultureInfo.InvariantCulture));
                }

                return arguments;
            }

            if (Proxy.IsObjectLikeValue(argArray))
            {
                // Generic array-like objects (CreateListFromArrayLike, ECMA-262 7.3.17): read
                // "length" and every index through ordinary [[Get]] so that accessor getters
                // (and any abrupt completion they raise) are observed, rather than falling
                // through to the raw IEnumerable branch below, which would silently enumerate
                // JsObject's backing dictionary instead of invoking property getters.
                var lengthValue = ObjectRuntime.GetProperty(argArray!, "length");
                var numericLength = TypeUtilities.ToNumber(lengthValue);
                var length = double.IsNaN(numericLength) || numericLength <= 0d
                    ? 0
                    : (int)global::System.Math.Min(
                        global::System.Math.Truncate(numericLength),
                        int.MaxValue);
                var arguments = new object?[length];
                for (var index = 0; index < length; index++)
                {
                    arguments[index] = ObjectRuntime.GetProperty(
                        argArray!,
                        index.ToString(global::System.Globalization.CultureInfo.InvariantCulture));
                }

                return arguments;
            }

            if (argArray is IEnumerable enumerable && argArray is not string)
            {
                var list = new List<object?>();
                foreach (var item in enumerable)
                {
                    list.Add(item);
                }
                return list.ToArray();
            }

            throw new TypeError("apply arguments must be an array (or null/undefined)");
        }

        public static object? Apply(Delegate target, object? thisArg, object? argArray)
        {
            ArgumentNullException.ThrowIfNull(target);
            return Apply((object)target, thisArg, argArray);
        }

        public static object? Apply(object target, object? thisArg, object? argArray)
        {
            if (CallableOperations.IsCallable(target))
            {
                var argsList = NormalizeApplyArguments(argArray);
                return CallableOperations.Call(target, thisArg, argsList);
            }

            throw new TypeError("Function.prototype.apply called on non-function");
        }

        public static object? Call(Delegate target, object? thisArg, object?[] args)
        {
            ArgumentNullException.ThrowIfNull(target);
            return Call((object)target, thisArg, args);
        }

        public static object? Call(object target, object? thisArg, object?[] args)
        {
            if (CallableOperations.IsCallable(target))
            {
                args ??= System.Array.Empty<object?>();
                return CallableOperations.Call(target, thisArg, args);
            }

            throw new TypeError("Function.prototype.call called on non-function");
        }

        public static JsFunctionObject Bind(
            object target,
            object? thisArg,
            object?[] boundArgs)
        {
            ArgumentNullException.ThrowIfNull(target);
            if (!CallableOperations.IsCallable(target))
            {
                throw new TypeError("Function.prototype.bind called on non-function");
            }

            var copiedArguments = boundArgs is null || boundArgs.Length == 0
                ? System.Array.Empty<object?>()
                : boundArgs.ToArray();
            var bound = new BoundFunctionObject(target, thisArg, copiedArguments);

            var boundLength = ComputeCopiedFunctionLength(target, copiedArguments.Length);
            var targetName = ObjectRuntime.GetProperty(target, "name") as string ?? string.Empty;
            InitializeFunctionInstance(
                bound,
                boundLength,
                $"bound {targetName}",
                requiresInvocationContext: false);
            MarkUndefinedPrototype(bound);
            return bound;
        }

        /// <summary>
        /// ECMA-262 Function.prototype.bind steps 5-7: computes the bound function's "length"
        /// from the target's own "length" (0 when absent or not a Number), applying
        /// ToIntegerOrInfinity and subtracting the bound-argument count, floored at 0.
        /// </summary>
        internal static double ComputeCopiedFunctionLength(object target, int boundArgumentCount = 0)
        {
            if (target is JsClassConstructorObject classConstructor)
            {
                _ = RuntimeServices.TryEnsureClassConstructorMetadataPropertyDescriptor(
                    classConstructor,
                    "length",
                    out _);
            }

            if (!ObjectRuntime.hasOwn(target, "length"))
            {
                return 0d;
            }

            var lengthValue = ObjectRuntime.GetProperty(target, "length");
            if (lengthValue is not double targetLength)
            {
                return 0d;
            }

            var integerLength = ToIntegerOrInfinity(targetLength);
            return global::System.Math.Max(integerLength - boundArgumentCount, 0d);
        }

        /// <summary>ECMA-262 ToIntegerOrInfinity, given an already-Number input.</summary>
        private static double ToIntegerOrInfinity(double number)
        {
            if (double.IsNaN(number) || number == 0d)
            {
                return 0d;
            }

            if (double.IsPositiveInfinity(number) || double.IsNegativeInfinity(number))
            {
                return number;
            }

            var integer = global::System.Math.Sign(number) * global::System.Math.Floor(global::System.Math.Abs(number));
            return integer == 0d ? 0d : integer;
        }

        public static T InitializeFunctionInstance<T>(T functionValue)
            where T : class
        {
            ArgumentNullException.ThrowIfNull(functionValue);
            var functionObject =
                BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(
                    functionValue);

            // Resolved before the adapter lock: see MaterializeFunctionIntrinsics.
            var prototype = MaterializeFunctionIntrinsics(ordinaryPrototypeRequired: false);

            if (functionObject is BuiltinDelegateFunctionAdapter adapter)
            {
                lock (adapter.InitializationLock)
                {
                    using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                    InitializeFunctionPrototype(functionObject, prototype);
                }
            }
            else
            {
                InitializeFunctionPrototype(functionObject, prototype);
            }

            return functionValue;
        }

        private static void InitializeFunctionPrototype(object functionObject, JsObject prototype)
        {
            RuntimeIntrinsics.AssociateFunction(functionObject);
            if (PrototypeChain.GetPrototypeOrNull(functionObject) == null)
            {
                PrototypeChain.SetPrototype(functionObject, prototype);
            }
        }

        public static object InitializeFunctionInstance(object functionValue)
            => InitializeFunctionInstance<object>(functionValue);

        public static T InitializeFunctionInstance<T>(T functionValue, double length, string? name)
            where T : class
        {
            return InitializeFunctionInstance(functionValue, length, name, requiresInvocationContext: true);
        }

        public static object InitializeFunctionInstance(object functionValue, double length, string? name)
            => InitializeFunctionInstance<object>(functionValue, length, name);

        public static T InitializeFunctionInstance<T>(T functionValue, double length, string? name, bool requiresInvocationContext)
            where T : class
            => InitializeFunctionInstance(functionValue, length, name, requiresInvocationContext, hasRestrictedProperties: false);

        public static object InitializeFunctionInstance(object functionValue, double length, string? name, bool requiresInvocationContext)
            => InitializeFunctionInstance<object>(functionValue, length, name, requiresInvocationContext);

        public static T InitializeFunctionInstance<T>(T functionValue, double length, string? name, bool requiresInvocationContext, bool hasRestrictedProperties)
            where T : class
        {
            var functionObject =
                BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(
                    functionValue);

            // Resolved before the adapter lock: see MaterializeFunctionIntrinsics.
            var prototype = MaterializeFunctionIntrinsics(ordinaryPrototypeRequired: true);

            if (functionObject is BuiltinDelegateFunctionAdapter adapter)
            {
                lock (adapter.InitializationLock)
                {
                    using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                    InitializeFunctionInstanceCore(
                        functionObject,
                        prototype,
                        length,
                        name,
                        requiresInvocationContext,
                        hasRestrictedProperties);
                }
            }
            else
            {
                InitializeFunctionInstanceCore(
                    functionObject,
                    prototype,
                    length,
                    name,
                    requiresInvocationContext,
                    hasRestrictedProperties);
            }

            return functionValue;
        }

        private static void InitializeFunctionInstanceCore(
            object functionObject,
            JsObject prototype,
            double length,
            string? name,
            bool requiresInvocationContext,
            bool hasRestrictedProperties)
        {
            InitializeFunctionPrototype(functionObject, prototype);
            if (hasRestrictedProperties)
            {
                DefineRestrictedFunctionProperties(functionObject);
            }

            if (functionObject is BuiltinDelegateFunctionAdapter adapter)
            {
                adapter.Configure(requiresInvocationContext);
            }
            DefineMetadataProperty(functionObject, "length", length);
            DefineMetadataProperty(functionObject, "name", name ?? string.Empty);
            if (functionObject is JsFunctionObject { IsConstructor: true } constructor)
            {
                EnsureOrdinaryFunctionPrototype(constructor);
            }
        }

        private static void EnsureOrdinaryFunctionPrototype(JsFunctionObject functionObject)
        {
            if (PropertyDescriptorStore.TryGetOwn(functionObject, "prototype", out _))
            {
                return;
            }

            var prototype = ObjectRuntime.CreateOrdinaryObject();
            PropertyDescriptorStore.DefineOrUpdate(functionObject, "prototype", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = true,
                Value = prototype
            });
            PropertyDescriptorStore.DefineOrUpdate(prototype, "constructor", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = functionObject
            });
        }

        public static object InitializeFunctionInstance(object functionValue, double length, string? name, bool requiresInvocationContext, bool hasRestrictedProperties)
            => InitializeFunctionInstance<object>(functionValue, length, name, requiresInvocationContext, hasRestrictedProperties);

        internal static void MarkConstructible(object functionValue)
        {
            var functionObject =
                BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(
                    functionValue);
            if (functionObject is BuiltinDelegateFunctionAdapter adapter)
            {
                // Resolved before the adapter lock: see MaterializeFunctionIntrinsics.
                _ = MaterializeFunctionIntrinsics(ordinaryPrototypeRequired: true);

                lock (adapter.InitializationLock)
                {
                    using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                    adapter.Configure(
                        adapter.RequiresInvocationContext,
                        isConstructor: true);
                    EnsureOrdinaryFunctionPrototype(adapter);
                }
            }
        }

        public static T MarkUndefinedPrototype<T>(T functionValue)
            where T : class
        {
            var functionObject =
                BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(
                    functionValue);
            if (functionObject is BuiltinDelegateFunctionAdapter adapter)
            {
                lock (adapter.InitializationLock)
                {
                    using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
                    PropertyDescriptorStore.Delete(adapter, "prototype");
                }
            }
            else if (functionObject is JsFunctionObject)
            {
                PropertyDescriptorStore.Delete(functionObject, "prototype");
            }

            return functionValue;
        }

        public static object MarkUndefinedPrototype(object functionValue)
            => MarkUndefinedPrototype<object>(functionValue);

        public static object BindWithObject(object functionValue, object withObject)
        {
            var normalized =
                BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                    functionValue);
            if (normalized is JsFunctionObject functionObject)
            {
                functionObject.BoundWithObject = withObject;
            }
            else
            {
                throw new TypeError(
                    "Cannot bind a with-environment to a non-function value");
            }

            return functionValue;
        }

        internal static bool TryGetBoundWithObject(object functionValue, out object? withObject)
        {
            var normalized =
                BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                    functionValue);
            if (normalized is JsFunctionObject functionObject)
            {
                withObject = functionObject.BoundWithObject;
                return withObject is not null;
            }

            withObject = null;
            return false;
        }

        internal static (string[] ParameterNames, string Body) PrepareDynamicFunctionSource(
            object?[] args,
            string functionKind = "function")
        {
            var (parameters, body) = PrepareDynamicFunctionText(args, functionKind);
            return (parameters.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), body);
        }

        internal static (string Parameters, string Body) PrepareDynamicFunctionText(
            object?[] args, string functionKind = "function")
        {
            var sources = args.Select(DotNet2JSConversions.ToStringRejectingSymbols).ToArray();
            foreach (var source in sources)
            {
                // Hashbang comments belong only to the beginning of a Script or Module,
                // never to a Function constructor's parameter or body source.
                if (source.TrimStart().StartsWith("#!", StringComparison.Ordinal))
                {
                    throw new SyntaxError("Hashbang comments are not allowed in dynamic function source.");
                }
            }

            var parameters = sources.Length <= 1
                ? string.Empty
                : string.Join(",", sources.Take(sources.Length - 1));
            var body = sources.Length == 0 ? string.Empty : sources[^1];
            ValidateSource(parameters, string.Empty);
            ValidateSource(string.Empty, body);
            ValidateSource(parameters, body);

            return (parameters, body);

            void ValidateSource(string parameterSource, string bodySource)
            {
                try
                {
                    var parser = new Acornima.Parser(new Acornima.ParserOptions
                    {
                        EcmaVersion = Acornima.EcmaVersion.Latest
                    });
                    var script = parser.ParseScript(
                        $"({functionKind} anonymous(\n{parameterSource}\n) {{\n{bodySource}\n}})");
                    if (script.Body.Count != 1
                        || script.Body[0] is not Acornima.Ast.ExpressionStatement
                        {
                            Expression: Acornima.Ast.FunctionExpression
                        })
                    {
                        throw new SyntaxError("Invalid dynamic function source.");
                    }
                }
                catch (Acornima.ParseErrorException ex)
                {
                    throw new SyntaxError(ex.Message);
                }
            }
        }

        public static object? SetInferredNameIfAnonymous(object? functionValue, object? propertyKey)
        {
            if (!CallableOperations.IsCallable(functionValue))
            {
                return functionValue;
            }

            var hasName = PropertyDescriptorStore.TryGetOwn(
                functionValue!,
                "name",
                out var nameDescriptor);
            if (hasName
                && nameDescriptor.Value is string existingName
                && !string.IsNullOrEmpty(existingName))
            {
                return functionValue;
            }

            var functionName = propertyKey is Symbol sym
                ? sym.Description is null ? string.Empty : $"[{sym.Description}]"
                : ObjectRuntime.ToPropertyKeyString(propertyKey);
            DefineMetadataProperty(functionValue!, "name", functionName);
            return functionValue;
        }

        public static object? SetAccessorNameIfAnonymous(
            object? functionValue,
            object? propertyKey,
            object? prefixValue)
        {
            if (!CallableOperations.IsCallable(functionValue))
            {
                return functionValue;
            }

            var prefix = prefixValue as string ?? string.Empty;
            if (propertyKey is string key)
            {
                propertyKey = ObjectRuntime.ToExternalPropertyKey(key);
            }
            var propertyName = propertyKey is Symbol symbol
                ? symbol.Description is null ? string.Empty : $"[{symbol.Description}]"
                : ObjectRuntime.ToPropertyKeyString(propertyKey);
            return SetInferredNameIfAnonymous(
                functionValue,
                string.IsNullOrEmpty(prefix)
                    ? propertyName
                    : $"{prefix} {propertyName}");
        }

        public static bool IsConstructorReturnOverride(object? value)
            => TypeUtilities.IsConstructorReturnOverride(value);

        public static object? ConstructGeneratedFunctionObject(
            JsFunctionObject constructor,
            JsCallArguments arguments,
            object? newTarget)
        {
            ArgumentNullException.ThrowIfNull(constructor);
            if (!constructor.IsConstructor)
            {
                throw new TypeError("Value is not a constructor");
            }

            var prototypeSource = newTarget is null or JsNull
                ? constructor
                : newTarget;
            var prototype = ObjectRuntime.GetItem(prototypeSource, "prototype");
            var constructorRealm = TypeUtilities.IsConstructorReturnOverride(prototype)
                ? RuntimeIntrinsics.Current
                : RuntimeIntrinsics.GetFunctionRealm(prototypeSource);
            var instance = ObjectRuntime.CreateOrdinaryObject(constructorRealm);
            if (TypeUtilities.IsConstructorReturnOverride(prototype))
            {
                PrototypeChain.SetPrototype(instance, prototype);
            }

            var previousThis = RuntimeServices.SetCurrentThis(instance);
            try
            {
                var result = constructor.InvokeConstructBody(
                    instance,
                    arguments,
                    newTarget);
                return TypeUtilities.IsConstructorReturnOverride(result)
                    ? result
                    : instance;
            }
            finally
            {
                RuntimeServices.SetCurrentThis(previousThis);
            }
        }

        public static T ConstructGeneratedFunctionWithReceiver0<T>(
            object constructor,
            object receiver,
            object? newTarget)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.Empty,
                newTarget)!;

        public static T ConstructGeneratedFunctionWithReceiver1<T>(
            object constructor,
            object receiver,
            object? newTarget,
            object? argument0)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.From(argument0),
                newTarget)!;

        public static T ConstructGeneratedFunctionWithReceiver2<T>(
            object constructor,
            object receiver,
            object? newTarget,
            object? argument0,
            object? argument1)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.From(argument0, argument1),
                newTarget)!;

        public static T ConstructGeneratedFunctionWithReceiver3<T>(
            object constructor,
            object receiver,
            object? newTarget,
            object? argument0,
            object? argument1,
            object? argument2)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.From(argument0, argument1, argument2),
                newTarget)!;

        public static T ConstructGeneratedFunctionWithReceiver4<T>(
            object constructor,
            object receiver,
            object? newTarget,
            object? argument0,
            object? argument1,
            object? argument2,
            object? argument3)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.From(
                    argument0,
                    argument1,
                    argument2,
                    argument3),
                newTarget)!;

        public static T ConstructGeneratedFunctionWithReceiver5<T>(
            object constructor,
            object receiver,
            object? newTarget,
            object? argument0,
            object? argument1,
            object? argument2,
            object? argument3,
            object? argument4)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.From(
                    argument0,
                    argument1,
                    argument2,
                    argument3,
                    argument4),
                newTarget)!;

        public static T ConstructGeneratedFunctionWithReceiverArray<T>(
            object constructor,
            object receiver,
            object? newTarget,
            object?[]? arguments)
            => (T)ConstructGeneratedFunctionWithReceiver(
                constructor,
                receiver,
                JsCallArguments.FromArray(arguments),
                newTarget)!;

        private static object? ConstructGeneratedFunctionWithReceiver(
            object constructor,
            object receiver,
            in JsCallArguments arguments,
            object? newTarget)
        {
            if (constructor is not JsFunctionObject functionObject
                || !functionObject.IsConstructor)
            {
                throw new TypeError("Value is not a constructor");
            }

            var prototypeSource = newTarget is null or JsNull
                ? constructor
                : newTarget;
            var prototype = ObjectRuntime.GetItem(
                prototypeSource,
                "prototype");
            PrototypeChain.SetPrototype(receiver,
                TypeUtilities.IsConstructorReturnOverride(prototype)
                    ? prototype
                    : RuntimeIntrinsics.GetFunctionRealm(prototypeSource).ObjectPrototype);

            var previousThis = RuntimeServices.SetCurrentThis(receiver);
            (_generatedConstructionReceivers ??= new()).Push(receiver);
            try
            {
                return CallableOperations.ConstructWithReceiver(
                    functionObject,
                    receiver,
                    arguments,
                    newTarget);
            }
            finally
            {
                _generatedConstructionReceivers.Pop();
                RuntimeServices.SetCurrentThis(previousThis);
            }
        }

        public static bool IsCurrentGeneratedConstructionReceiver(
            object receiver)
            => _generatedConstructionReceivers is
                {
                    Count: > 0
                } receivers
                && ReferenceEquals(receivers.Peek(), receiver);

        internal static void DefineMetadataProperty(object target, string propName, object? value)
        {
            target =
                BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(
                    target);
            PropertyDescriptorStore.DefineOrUpdate(target, propName, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = false,
                Value = value
            });
        }

        public static object? Construct(Delegate constructor, object?[]? args)
        {
            if (constructor is null) throw new ArgumentNullException(nameof(constructor));
            var adapter =
                BuiltinDelegateFunctionAdapter.FromDelegate(constructor);
            return CallableOperations.Construct(
                adapter,
                args,
                adapter);
        }

        internal static object? Construct(
            BuiltinDelegateFunctionAdapter constructor,
            in JsCallArguments arguments,
            object? newTarget)
        {
            if (constructor is null) throw new ArgumentNullException(nameof(constructor));
            if (!constructor.IsConstructor)
            {
                throw new TypeError("Value is not a constructor");
            }

            if (GeneratorObject.IsGeneratorFunctionValue(constructor))
            {
                throw new TypeError("Generator functions are not constructors");
            }

            if (GlobalThis.IsSymbolConstructorTarget(constructor.Target))
                throw new TypeError("Symbol is not a constructor");

            if (GlobalThis.IsRegExpConstructorTarget(constructor.Target))
                return RegExp.Construct(constructor, newTarget ?? constructor, arguments);

            if (JavaScriptRuntime.Number.IsNumberConstructor(
                    constructor.Target))
            {
                return JavaScriptRuntime.Number.Construct(
                    arguments.ToArray(),
                    newTarget ?? constructor);
            }

            if (GlobalThis.IsStringConstructorTarget(constructor.Target))
            {
                return JavaScriptRuntime.String.Construct(
                    arguments.ToArray(),
                    newTarget ?? constructor);
            }

            if (GlobalThis.IsBigIntConstructorTarget(constructor.Target))
            {
                return JavaScriptRuntime.BigInt.Construct(
                    arguments.ToArray(),
                    newTarget);
            }

            if (GlobalThis.IsBooleanConstructorTarget(constructor.Target))
            {
                var wrapper = new JavaScriptRuntime.Boolean(
                    arguments.GetArgument(0));
                var prototype = ObjectRuntime.GetItem(newTarget ?? constructor, "prototype");
                PrototypeChain.SetPrototype(
                    wrapper,
                    TypeUtilities.IsConstructorReturnOverride(prototype)
                        ? prototype
                        : RuntimeIntrinsics.GetFunctionRealm(newTarget ?? constructor).BooleanPrototype);
                return wrapper;
            }

            if (GlobalThis.IsBinaryMemoryConstructorTarget(constructor.Target))
            {
                return Closure.InvokeBuiltinDelegate(
                    constructor.Target,
                    constructor.InvokeMetadata,
                    constructor.Scopes,
                    null,
                    arguments,
                    newTarget ?? constructor);
            }

            if (newTarget is not null && !ReferenceEquals(newTarget, constructor)
                && GlobalThis.IsObjectConstructorTarget(constructor.Target))
            {
                var prototype = ObjectRuntime.GetItem(newTarget, "prototype");
                var result = new JsObject();
                PrototypeChain.InitializePrototype(
                    result,
                    TypeUtilities.IsConstructorReturnOverride(prototype)
                        ? prototype
                        : RuntimeIntrinsics.GetFunctionRealm(newTarget).ObjectPrototype);
                return result;
            }

            var constructorRealm = RuntimeIntrinsics.GetFunctionRealm(newTarget ?? constructor);
            var instance = ObjectRuntime.CreateOrdinaryObject(constructorRealm);

            // Override the ordinary Object.prototype default only when ctor.prototype is an object.
            // Null and primitive prototype values use Object.prototype per GetPrototypeFromConstructor.
            // Builtins that return their own object apply newTarget.prototype after their
            // argument validation, preserving each constructor's required operation order.
            var proto = JavaScriptRuntime.ObjectRuntime.GetItem(constructor, "prototype");
            if (TypeUtilities.IsConstructorReturnOverride(proto))
            {
                PrototypeChain.SetPrototype(instance, proto);
            }

            var previousThis = RuntimeServices.SetCurrentThis(instance);
            try
            {
                var result = Closure.InvokeBuiltinDelegate(
                    constructor.Target,
                    constructor.InvokeMetadata,
                    constructor.Scopes,
                    instance,
                    arguments,
                    newTarget);
                result = BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                    result,
                    RuntimeIntrinsics.GetFunctionRealm(constructor),
                    isConstructor: true);
                return TypeUtilities.IsConstructorReturnOverride(result)
                    ? ApplyBuiltinNewTargetPrototype(
                        result,
                        constructor,
                        newTarget)
                    : instance;
            }
            finally
            {
                RuntimeServices.SetCurrentThis(previousThis);
            }
        }

        internal static object? ConstructWithReceiver(
            BuiltinDelegateFunctionAdapter constructor,
            object receiver,
            object?[]? args,
            object? newTarget)
        {
            if (constructor is null) throw new ArgumentNullException(nameof(constructor));
            if (receiver is null) throw new ArgumentNullException(nameof(receiver));

            var callArgs = args ?? System.Array.Empty<object?>();

            using var realmScope = RuntimeServices.EnterFunctionRealm(constructor);
            var callArguments = JsCallArguments.FromArray(callArgs);
            var invocationState = RuntimeServices.PushInvocationFrame(
                constructor.InvocationRequirements,
                receiver,
                callArguments,
                constructor,
                newTarget);
            try
            {
                var result = Closure.InvokeBuiltinDelegate(
                    constructor.Target,
                    constructor.InvokeMetadata,
                    constructor.Scopes,
                    receiver,
                    JsCallArguments.FromArray(callArgs),
                    newTarget);
                result =
                    BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                        result);
                return TypeUtilities.IsConstructorReturnOverride(result)
                    ? ApplyBuiltinNewTargetPrototype(
                        result,
                        constructor,
                        newTarget)
                    : receiver;
            }
            finally
            {
                RuntimeServices.RestoreInvocationFrame(invocationState);
            }
        }

        private static object? ApplyBuiltinNewTargetPrototype(
            object? result,
            BuiltinDelegateFunctionAdapter constructor,
            object? newTarget)
        {
            if (result is null
                || result is JsNull
                || newTarget is null
                || newTarget is JsNull
                || ReferenceEquals(newTarget, constructor))
            {
                return result;
            }

            var prototype = ObjectRuntime.GetItem(newTarget, "prototype");
            if (TypeUtilities.IsConstructorReturnOverride(prototype))
            {
                PrototypeChain.SetPrototype(result, prototype!);
            }
            else
            {
                var intrinsics = RuntimeIntrinsics.GetFunctionRealm(newTarget);
                var defaultPrototype = GlobalThis.GetIntrinsicConstructorPrototype(
                    constructor.Target,
                    intrinsics);
                if (defaultPrototype is null)
                {
                    return result;
                }

                PrototypeChain.SetPrototype(result, defaultPrototype);
            }

            return result;
        }

        public static double GetLength(Delegate target)
        {
            if (target is null) throw new ArgumentNullException(nameof(target));
            if (BuiltinFunctionDelegates.TryGetLength(target, out var builtinLength))
            {
                return builtinLength;
            }

            var invoke = target.GetType().GetMethod("Invoke")
                ?? throw new ArgumentException($"Delegate type '{target.GetType()}' does not define Invoke().", nameof(target));
            var parameters = invoke.GetParameters();
            var abi = JsCallableScopeAbiResolver.Resolve(target);
            bool hasScopes = abi.HasExplicitScopePayload;
            bool hasNewTarget = JsCallableScopeAbiResolver.HasNewTargetParameter(parameters, abi.Kind);
            int jsParamStart = hasScopes
                ? (hasNewTarget ? 2 : 1)
                : (hasNewTarget ? 1 : 0);
            int expectedJsParamCount = parameters.Length - jsParamStart;
            bool hasParamsArray = expectedJsParamCount > 0
                && (
                    Attribute.IsDefined(parameters[^1], typeof(ParamArrayAttribute))
                    || (parameters[^1].ParameterType.IsArray && parameters[^1].ParameterType.GetElementType() == typeof(object))
                );

            return global::System.Math.Max(0, hasParamsArray ? expectedJsParamCount - 1 : expectedJsParamCount);
        }

        public static string GetName(Delegate target)
        {
            if (target is null) throw new ArgumentNullException(nameof(target));

            var name = target.Method.Name;

            if (string.Equals(name, "__js_call__", StringComparison.Ordinal))
            {
                var declaringTypeName = target.Method.DeclaringType?.Name;
                if (IsSyntheticDynamicFunctionDeclaringTypeName(declaringTypeName))
                {
                    return "anonymous";
                }

                if (!string.IsNullOrEmpty(declaringTypeName) && !declaringTypeName.StartsWith("<", StringComparison.Ordinal))
                {
                    return declaringTypeName;
                }
            }

            return string.IsNullOrEmpty(name) ? string.Empty : name;
        }

        internal static bool DeleteOwnProperty(Delegate target, string propName)
        {
            if (target is null) throw new ArgumentNullException(nameof(target));

            PropertyDescriptorStore.Delete(target, propName);

            return true;
        }

        private static bool IsSyntheticDynamicFunctionDeclaringTypeName(string? declaringTypeName)
        {
            const string prefix = "<>DynamicFunction_L";

            if (string.IsNullOrEmpty(declaringTypeName)
                || !declaringTypeName.StartsWith(prefix, StringComparison.Ordinal))
            {
                return false;
            }

            var index = prefix.Length;
            if (index >= declaringTypeName.Length || !char.IsDigit(declaringTypeName[index]))
            {
                return false;
            }

            while (index < declaringTypeName.Length && char.IsDigit(declaringTypeName[index]))
            {
                index++;
            }

            if (index >= declaringTypeName.Length || declaringTypeName[index] != 'C')
            {
                return false;
            }

            index++;
            if (index >= declaringTypeName.Length || !char.IsDigit(declaringTypeName[index]))
            {
                return false;
            }

            while (index < declaringTypeName.Length && char.IsDigit(declaringTypeName[index]))
            {
                index++;
            }

            return index == declaringTypeName.Length;
        }

        private static bool IsGeneratorFunction(Delegate target)
        {
            var declaringType = target.Method.DeclaringType;
            var scopeType = declaringType?.GetNestedType("Scope", BindingFlags.Public | BindingFlags.NonPublic);
            return scopeType != null && typeof(GeneratorScope).IsAssignableFrom(scopeType);
        }

        private static bool IsMetadataPropertyName(string propName)
            => string.Equals(propName, "length", StringComparison.Ordinal)
                || string.Equals(propName, "name", StringComparison.Ordinal);

        public static string ToSourceString(Delegate target)
        {
            if (target is null) throw new ArgumentNullException(nameof(target));
            return FormatNativeSource(GetName(target));
        }

        private static string FormatNativeSource(string name)
        {
            // A private identifier cannot occupy NativeFunction's optional IdentifierName.
            return string.IsNullOrEmpty(name) || name.StartsWith('#')
                ? "function () { [native code] }"
                : $"function {name}() {{ [native code] }}";
        }
    }
}
