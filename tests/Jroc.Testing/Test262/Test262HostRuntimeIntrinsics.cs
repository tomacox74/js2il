using JavaScriptRuntime;
using JavaScriptRuntime.Node;

namespace Jroc.Tests;

public static class Test262HostRuntimeIntrinsics
{
    public static HostRuntimeIntrinsicDescriptors Create(IEnumerable<string>? harnessFiles = null)
        => Create(harnessFiles, new Test262AsyncCompletion());

    internal static HostRuntimeIntrinsicDescriptors Create(
        IEnumerable<string>? harnessFiles,
        Test262AsyncCompletion completion,
        Test262AgentHelpers? agents = null,
        Test262ScriptHelpers? scripts = null)
    {
        var included = harnessFiles?.ToHashSet(StringComparer.Ordinal)
            ?? [];
        var builder = new HostRuntimeIntrinsicDescriptorsBuilder()
            .AddGlobalFactory("print", () => CreateFunction(
                (Action<object?>)(static value => _ = DotNet2JSConversions.ToString(value)),
                "print",
                1))
            .AddGlobalFactory("assert", () => CreateNodeAssertAdapter(included))
            .AddGlobalFactory("Test262Error", CreateTest262ErrorConstructor)
            .AddGlobalFactory("$ERROR", () => CreateFunction(
                (Action<object?>)(message => throw CreateTest262Error(message)),
                "$ERROR",
                1))
            .AddGlobalFactory("$DONE", () => CreateFunction(
                (Action<object?>)completion.Done,
                "$DONE",
                1))
            .AddGlobalFactory("$262", () => Create262Object(agents, included.Contains("atomicsHelper.js"), scripts))
            .AddGlobalFactory("compareArray", () => CreateFunction(
                (Func<object?, object?, bool>)CompareArray,
                "compareArray",
                2))
            .AddGlobalFactory("assertRelativeDateMs", () => CreateFunction(
                (Action<object?, object?>)AssertRelativeDateMs,
                "assertRelativeDateMs",
                2))
            .AddGlobalFactory("getWellKnownIntrinsicObject", () => CreateFunction(
                (Func<object?, object?>)GetWellKnownIntrinsicObject,
                "getWellKnownIntrinsicObject",
                1))
            .AddGlobalFactory("isConstructor", () => CreateFunction(
                (Func<object?, bool>)JavaScriptRuntime.ObjectRuntime.IsConstructibleValue,
                "isConstructor",
                1))
            .AddGlobalFactory("asyncTest", () => CreateFunction(
                (Action<object?>)completion.AsyncTest,
                "asyncTest",
                1));

        // Older hand-ported fixtures call these helpers without preserved includes metadata.
        Test262PropertyHelpers.Register(builder);

        if (included.Contains("fnGlobalObject.js"))
        {
            builder.AddGlobalFactory("fnGlobalObject", () =>
            {
                var globalObject = GlobalThis.globalThis;
                return CreateFunction((Func<object>)(() => globalObject), "fnGlobalObject", 0);
            });
        }

        if (included.Contains("testTypedArray.js"))
        {
            Test262TypedArrayHelpers.Register(builder);
        }

        if (included.Contains("resizableArrayBufferUtils.js"))
        {
            Test262ResizableArrayBufferHelpers.Register(builder);
        }

        if (included.Contains("detachArrayBuffer.js"))
        {
            builder.AddGlobalFactory("$DETACHBUFFER", () => CreateFunction(
                (Action<object?>)DetachArrayBuffer,
                "$DETACHBUFFER",
                1));
        }

        if (included.Contains("testAtomics.js"))
        {
            Test262AtomicsHelpers.Register(builder);
        }

        if (included.Contains("decimalToHexString.js"))
        {
            Test262EncodingHelpers.Register(builder);
        }

        if (included.Contains("promiseHelper.js"))
        {
            Test262PromiseHelpers.Register(builder);
        }

        if (included.Contains("tcoHelper.js"))
        {
            builder.AddGlobalValue("$MAX_ITERATIONS", 100000d);
        }

        if (included.Contains("nans.js"))
        {
            builder.AddGlobalFactory("NaNs", CreateNaNs);
        }

        if (included.Contains("dateConstants.js"))
        {
            // Pure data harness helper (harness/dateConstants.js); values mirror the upstream constants exactly.
            builder.AddGlobalValue("date_1899_end", -2208988800001d);
            builder.AddGlobalValue("date_1900_start", -2208988800000d);
            builder.AddGlobalValue("date_1969_end", -1d);
            builder.AddGlobalValue("date_1970_start", 0d);
            builder.AddGlobalValue("date_1999_end", 946684799999d);
            builder.AddGlobalValue("date_2000_start", 946684800000d);
            builder.AddGlobalValue("date_2099_end", 4102444799999d);
            builder.AddGlobalValue("date_2100_start", 4102444800000d);
            builder.AddGlobalValue("start_of_time", -8.64e15);
            builder.AddGlobalValue("end_of_time", 8.64e15);
        }

        if (included.Contains("regExpUtils.js"))
        {
            Test262RegExpHelpers.Register(builder);
        }

        if (included.Contains("proxyTrapsHelper.js"))
        {
            Test262ProxyTrapsHelpers.Register(builder);
        }

        if (included.Contains("nativeFunctionMatcher.js"))
        {
            Test262NativeFunctionMatcherHelpers.Register(builder);
        }

        if (included.Contains("wellKnownIntrinsicObjects.js"))
        {
            Test262WellKnownIntrinsicObjectsHelpers.Register(builder);
        }

        if (included.Contains("byteConversionValues.js"))
        {
            Test262ByteConversionHelpers.Register(builder);
        }
        if (included.Contains("temporalHelpers.js"))
        {
            Test262TemporalHelpers.Register(builder);
        }

        if (included.Contains("iteratorZipUtils.js"))
        {
            Test262IteratorZipHelpers.Register(builder);
        }

        return builder.Build();
    }

    private static object CreateNodeAssertAdapter(ISet<string> included)
    {
        var assert = new AssertModule();
        ObjectRuntime.SetItem(assert, "sameValue", CreateFunction(
            (Action<object?, object?, object?>)((actual, expected, message) =>
                assert.strictEqual(actual, expected, message)),
            "sameValue",
            3));
        ObjectRuntime.SetItem(assert, "notSameValue", CreateFunction(
            (Action<object?, object?, object?>)((actual, unexpected, message) =>
                assert.notStrictEqual(actual, unexpected, message)),
            "notSameValue",
            3));
        ObjectRuntime.SetItem(assert, "throws", CreateFunction(
            (Action<object?, object?, object?>)((expectedErrorConstructor, fn, message) =>
                assert.throws(
                    fn,
                    expectedErrorConstructor,
                    message is null or JsNull ? null : ToMessage(message))),
            "throws",
            3));
        ObjectRuntime.SetItem(assert, "compareArray", CreateFunction(
            (Action<object?, object?, object?>)((actual, expected, message) =>
                assert.ok(CompareArray(actual, expected), message)),
            "compareArray",
            3));
        if (included.Contains("deepEqual.js"))
        {
            Test262DeepEqualHelpers.Register(assert);
        }
        if (included.Contains("compareIterator.js"))
        {
            ObjectRuntime.SetItem(assert, "compareIterator", CreateFunction(
                Test262RegExpHelpers.CompareIterator,
                "compareIterator",
                3));
        }
        if (included.Contains("asyncHelpers.js"))
        {
            ObjectRuntime.SetItem(assert, "throwsAsync", CreateFunction(
                (Func<object?, object?, object?, object?>)Test262AsyncHelpers.ThrowsAsync,
                "throwsAsync",
                3));
        }

        return assert;
    }

    private static object CreateTest262ErrorConstructor()
    {
        var constructorIdentity = new object();
        var constructor = CreateFunction((Func<object[], object?[], object?>)((_, args) =>
        {
            GC.KeepAlive(constructorIdentity);
            var instance = RuntimeServices.GetCurrentThis();
            if (instance is null)
            {
                return CreateTest262Error(args.Length > 0 ? args[0] : null);
            }

            ObjectRuntime.SetItem(instance, "name", "Test262Error");
            ObjectRuntime.SetItem(instance, "message", ToMessage(args.Length > 0 ? args[0] : null));
            return null;
        }), "Test262Error", 1);
        Function.MarkConstructible(constructor);

        var prototype = new JsObject();
        ObjectRuntime.SetItem(prototype, "constructor", constructor);
        ObjectRuntime.SetItem(constructor, "prototype", prototype);
        ObjectRuntime.SetItem(constructor, "thrower", CreateFunction(
            (Action<object?>)(message => throw CreateTest262Error(message)),
            "thrower",
            1));

        return constructor;
    }

    private static object Create262Object(Test262AgentHelpers? agents, bool atomicsHelper, Test262ScriptHelpers? scripts)
    {
        var result = new JsObject();
        ObjectRuntime.SetItem(result, "createRealm", CreateFunction(
            (Func<object>)CreateRealm,
            "createRealm",
            0));
        ObjectRuntime.SetItem(result, "detachArrayBuffer", CreateFunction(
            (Action<object?>)DetachArrayBuffer,
            "detachArrayBuffer",
            1));
        ObjectRuntime.SetItem(result, "evalScript", scripts is null
            ? Unsupported262("$262.evalScript")
            : CreateFunction((Func<object?, object?>)scripts.Evaluate, "evalScript", 1));
        ObjectRuntime.SetItem(result, "gc", Unsupported262("$262.gc"));
        ObjectRuntime.SetItem(result, "IsHTMLDDA", new HtmlDdaObject());
        ObjectRuntime.SetItem(result, "AbstractModuleSource", JavaScriptRuntime.Modules.ESM.AbstractModuleSource.Constructor);
        ObjectRuntime.SetItem(result, "agent", (agents ?? new Test262AgentHelpers()).CreateAgentObject(atomicsHelper));
        return result;
    }

    private static void DetachArrayBuffer(object? value)
    {
        if (value is not ArrayBuffer buffer || value is SharedArrayBuffer)
        {
            throw new TypeError("$262.detachArrayBuffer requires an ArrayBuffer");
        }

        buffer.Detach();
    }

    private static object CreateRealm()
    {
        var caller = RuntimeExecutionContext.Current
            ?? throw new InvalidOperationException("$262.createRealm requires an active test262 realm.");
        var realm = caller.Agent.CreateRealm();
        RuntimeServices.ConfigureServiceProvider(realm.Services);
        if (caller.Services.TryResolve<Jroc.Runtime.IJsDynamicCodeCompiler>(out var compiler) && compiler is not null)
        {
            realm.Services.RegisterInstance<Jroc.Runtime.IJsDynamicCodeCompiler>(compiler);
        }
        var context = RuntimeExecutionContext.GetOrCreate(realm.Services);
        using var scope = context.EnterAsRoot();

        var result = new JsObject();
        ObjectRuntime.SetItem(result, "global", context.GetOrCreateGlobalObject());
        if (compiler is not null)
        {
            ObjectRuntime.SetItem(result, "evalScript", CreateFunction(
                (Func<object?, object?>)(source => compiler.CompileScript(DotNet2JSConversions.ToStringRejectingSymbols(source))()),
                "evalScript",
                1));
        }
        return result;
    }

    private static JsFunctionObject Unsupported262(string name)
        => CreateFunction(
            (Action)(() => throw CreateTest262Error($"{name} is not supported by the JROC C# test262 harness.")),
            name,
            0);

    private static bool CompareArray(object? actual, object? expected)
    {
        if (actual is null || expected is null)
        {
            return false;
        }

        var actualLength = ToLength(ObjectRuntime.GetItem(actual, "length"));
        var expectedLength = ToLength(ObjectRuntime.GetItem(expected, "length"));
        if (actualLength != expectedLength)
        {
            return false;
        }

        for (var i = 0L; i < actualLength; i++)
        {
            if (!JavaScriptRuntime.Object.@is(ObjectRuntime.GetItem(actual, (double)i), ObjectRuntime.GetItem(expected, (double)i)))
            {
                return false;
            }
        }

        return true;
    }

    private static void AssertRelativeDateMs(object? date, object? expectedMs)
    {
        var actualMs = ObjectRuntime.CallMember(date!, "valueOf", global::System.Array.Empty<object>());
        var timezoneOffsetMinutes = ObjectRuntime.CallMember(date!, "getTimezoneOffset", global::System.Array.Empty<object>());
        var normalizedActualMs = TypeUtilities.ToNumber(actualMs) - TypeUtilities.ToNumber(timezoneOffsetMinutes) * 60_000d;
        var passed = JavaScriptRuntime.Object.@is(normalizedActualMs, TypeUtilities.ToNumber(expectedMs));
        if (!passed)
        {
            ThrowAssertion($"Expected date value {ToMessage(expectedMs)}");
        }
    }

    private static object? GetWellKnownIntrinsicObject(object? name)
    {
        return ToMessage(name) switch
        {
            // Touch the realm-owned intrinsic prototype first: it is the slot whose
            // initializer wires this realm's %AsyncFunction%/%GeneratorFunction%
            // constructor surface (issue #1824). Ordinary JavaScript reaches these
            // constructors through Object.getPrototypeOf(fn).constructor, which
            // materializes the same slot; only this reflection shortcut needs the hint.
            "%AsyncFunction%" => EnsureRealmIntrinsic(
                AsyncFunction.Prototype,
                GetStaticFieldValue(typeof(AsyncFunction), "ConstructorValue")),
            "%GeneratorFunction%" => EnsureRealmIntrinsic(
                GeneratorObject.GeneratorFunctionPrototypeObject,
                GetStaticFieldValue(typeof(GeneratorObject), "_generatorFunctionConstructor")),
            "%AsyncGeneratorFunction%" => EnsureRealmIntrinsic(
                AsyncGeneratorFunction.Prototype,
                GetStaticFieldValue(typeof(AsyncGeneratorFunction), "_constructor")),
            "%IteratorHelperPrototype%" => Iterator.HelperPrototype,
            var unsupported => throw CreateTest262Error($"Unsupported intrinsic {unsupported}")
        };
    }

    private static object EnsureRealmIntrinsic(object realmPrototype, object constructorValue)
    {
        _ = realmPrototype;
        return constructorValue;
    }

    private static object GetStaticFieldValue(Type type, string fieldName)
    {
        var field = type.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?? throw new InvalidOperationException($"Unable to resolve {type.FullName}.{fieldName}.");
        return field.GetValue(null)
            ?? throw new InvalidOperationException($"Resolved {type.FullName}.{fieldName} to null.");
    }

    internal static bool HasOwn(object? target, object name)
        => target is not null && target is not JsNull && JavaScriptRuntime.Object.hasOwn(target, name);

    private static long ToLength(object? value)
    {
        var number = TypeUtilities.ToNumber(value);
        if (double.IsNaN(number) || number <= 0)
        {
            return 0;
        }

        if (double.IsPositiveInfinity(number))
        {
            return long.MaxValue;
        }

        return (long)global::System.Math.Min(global::System.Math.Floor(number), long.MaxValue);
    }

    internal static void ThrowAssertion(object? message, string fallback = "Assertion failed")
        => throw CreateTest262Error(string.IsNullOrEmpty(ToMessage(message)) ? fallback : ToMessage(message));

    internal static Test262Error CreateTest262Error(object? message)
        => new(ToMessage(message));

    internal static BuiltinDelegateFunctionAdapter CreateFunction(
        Delegate function,
        string name,
        double length)
    {
        var adapter = BuiltinDelegateFunctionAdapter.FromDelegate(function);
        Function.InitializeFunctionInstance(
            adapter,
            length,
            name,
            requiresInvocationContext: false);
        Function.MarkUndefinedPrototype(adapter);
        return adapter;
    }

    internal static string ToMessage(object? value)
        => value switch
        {
            null or JsNull => string.Empty,
            _ => DotNet2JSConversions.ToString(value)
        };

    internal static object? Invoke(object? callback, params object?[] args)
        => Closure.InvokeWithArgs(callback!, RuntimeServices.EmptyScopes, args);

    private static object CreateNaNs()
    {
        var zero = 0d;
        var invalidDivision = zero / zero;
        var invalidPower = global::System.Math.Pow(-1d, 0.5d);
        return new JavaScriptRuntime.Array(
        new object?[]
        {
            double.NaN,
            double.NaN,
            double.NaN * zero,
            invalidDivision,
            double.PositiveInfinity / double.PositiveInfinity,
            -invalidDivision,
            invalidPower,
            -invalidPower,
            double.NaN
        });
    }

    internal sealed class Test262Error : Error
    {
        public Test262Error(string message)
            : base(message)
        {
            Name = "Test262Error";
        }
    }
}
