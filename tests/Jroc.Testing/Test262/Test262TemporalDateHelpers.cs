using JavaScriptRuntime;
using System.Numerics;
using static Jroc.Tests.Test262HostRuntimeIntrinsics;

namespace Jroc.Tests;

// Native equivalents of the PlainDate assertions and calendar-slot matrix in
// the pinned temporalHelpers.js. No upstream helper JavaScript is executed.
internal static partial class Test262TemporalHelpers
{
    private static void RegisterPlainDateHelpers(JsObject helpers)
    {
        ObjectRuntime.SetItem(helpers, "canonicalizeCalendarEra", CreateFunction(
            (Func<object?, object?, object?>)CanonicalizeCalendarEra, "canonicalizeCalendarEra", 2));
        ObjectRuntime.SetItem(helpers, "assertPlainDate", CreateFunction(
            (BuiltinFunctionVariadic)((object? _, in JsCallArguments args) =>
                AssertCalendarFields(helpers, args, "PlainDate", ["year", "month", "monthCode", "day"])), "assertPlainDate", 5));
        ObjectRuntime.SetItem(helpers, "assertPlainDateTime", CreateFunction(
            (BuiltinFunctionVariadic)((object? _, in JsCallArguments args) =>
                AssertCalendarFields(helpers, args, "PlainDateTime",
                    ["year", "month", "monthCode", "day", "hour", "minute", "second", "millisecond", "microsecond", "nanosecond"])),
            "assertPlainDateTime", 11));
        ObjectRuntime.SetItem(helpers, "assertPlainDatesEqual", CreateFunction(
            (Action<object?, object?, object?>)((actual, expected, description) =>
                AssertCalendarObjectsEqual(actual, expected, description, "PlainDate")), "assertPlainDatesEqual", 2));
        ObjectRuntime.SetItem(helpers, "assertPlainDateTimesEqual", CreateFunction(
            (Action<object?, object?, object?>)((actual, expected, description) =>
                AssertCalendarObjectsEqual(actual, expected, description, "PlainDateTime")), "assertPlainDateTimesEqual", 2));
        ObjectRuntime.SetItem(helpers, "checkToTemporalCalendarFastPath", CreateFunction(
            (Action<object?>)CheckToTemporalCalendarFastPath, "checkToTemporalCalendarFastPath", 1));
        ObjectRuntime.SetItem(helpers, "checkPlainDateTimeConversionFastPath", CreateFunction(
            (Action<object?, object?>)CheckPlainDateTimeConversionFastPath, "checkPlainDateTimeConversionFastPath", 1));
        ObjectRuntime.SetItem(helpers, "checkToTemporalPlainDateTimeFastPath", CreateFunction(
            (Action<object?>)CheckToTemporalPlainDateTimeFastPath, "checkToTemporalPlainDateTimeFastPath", 1));
    }

    private static bool IsCalendarType(object? value, string kind)
    {
        var temporal = ObjectRuntime.GetItem(GlobalThis.globalThis, "Temporal");
        return Operators.InstanceOf(value, ObjectRuntime.GetItem(temporal!, kind));
    }

    private static object? CanonicalizeCalendarEra(object? calendar, object? era)
    {
        Assert.strictEqual(calendar is string, true, "calendar must be string in canonicalizeCalendarEra");
        string[]? known = calendar switch
        {
            "buddhist" => ["be"],
            "coptic" or "hebrew" => ["am"],
            "ethiopic" => ["aa", "am"],
            "ethioaa" => ["aa"],
            "gregory" => ["bce", "ce"],
            "indian" => ["shaka"],
            "islamic-civil" or "islamic-tbla" or "islamic-umalqura" => ["bh", "ah"],
            "japanese" => ["bce", "ce", "heisei", "meiji", "reiwa", "showa", "taisho"],
            "persian" => ["ap"],
            "roc" => ["roc", "broc"],
            _ => null
        };
        if (known is null)
        {
            Assert.strictEqual(era, null);
            return null;
        }
        Assert.strictEqual(era is string, true, "eraName must be string or undefined in canonicalizeCalendarEra");
        var canonical = calendar is "gregory" or "japanese"
            ? era switch { "bc" => "bce", "ad" => "ce", _ => era }
            : era;
        if (canonical is string name && known.Contains(name))
        {
            return name;
        }
        throw CreateTest262Error("Unsupported era name: " + StringValue(era));
    }

    private static object? AssertCalendarFields(object helpers, in JsCallArguments args, string kind, ReadOnlySpan<string> fields)
    {
        var date = args.GetArgument(0);
        var prefix = DescriptionPrefix(args.GetArgument(fields.Length + 1));
        Assert.strictEqual(IsCalendarType(date, kind), true, prefix + "instanceof");
        var actualEra = ObjectRuntime.CallMember(helpers, "canonicalizeCalendarEra",
            [ObjectRuntime.GetItem(date!, "calendarId")!, ObjectRuntime.GetItem(date!, "era")!]);
        var expectedEra = ObjectRuntime.CallMember(helpers, "canonicalizeCalendarEra",
            [ObjectRuntime.GetItem(date!, "calendarId")!, args.GetArgument(fields.Length + 2)!]);
        Assert.strictEqual(actualEra, expectedEra, prefix + "era result:");
        Assert.strictEqual(ObjectRuntime.GetItem(date!, "eraYear"), args.GetArgument(fields.Length + 3), prefix + "eraYear result:");
        for (var i = 0; i < fields.Length; i++)
        {
            Assert.strictEqual(ObjectRuntime.GetItem(date!, fields[i]), args.GetArgument(i + 1), prefix + fields[i] + " result:");
        }
        return null;
    }

    private static void AssertCalendarObjectsEqual(object? actual, object? expected, object? description, string kind)
    {
        var prefix = DescriptionPrefix(description);
        Assert.strictEqual(IsCalendarType(expected, kind), true, prefix + "expected value should be a Temporal." + kind);
        Assert.strictEqual(IsCalendarType(actual, kind), true, prefix + "instanceof");
        Assert.strictEqual(ObjectRuntime.CallMember(actual!, "equals", [expected!]), true, prefix + "equals method");
        Assert.strictEqual(ObjectRuntime.GetItem(actual!, "calendarId"), ObjectRuntime.GetItem(expected!, "calendarId"),
            prefix + "calendar same value:");
    }

    private static void CheckPlainDateTimeConversionFastPath(object? callback, object? description)
    {
        var temporal = ObjectRuntime.GetItem(GlobalThis.globalThis, "Temporal")!;
        var constructor = ObjectRuntime.GetItem(temporal, "PlainDateTime")!;
        var prototype = ObjectRuntime.GetItem(constructor, "prototype")!;
        const string calendar = "iso8601";
        var value = CallableOperations.Construct(constructor, [2000d, 5d, 2d, 12d, 34d, 56d, 987d, 654d, 321d, calendar])!;
        var calls = new List<string>();
        foreach (var name in new[] { "year", "month", "monthCode", "day", "hour", "minute", "second", "millisecond", "microsecond", "nanosecond" })
        {
            var inheritedGetter = ObjectRuntime.GetItem(Reflect.getOwnPropertyDescriptor(prototype, name)!, "get");
            DefineObservedGetter(name, receiver =>
            {
                var field = CallableOperations.Call(inheritedGetter, receiver, System.Array.Empty<object>());
                var wrapper = new JsObject();
                ObjectRuntime.SetItem(wrapper, "toString", CreateFunction((Func<object?>)(() =>
                {
                    calls.Add("toString " + name);
                    return ObjectRuntime.CallMember(field!, "toString", []);
                }), "toString", 0));
                ObjectRuntime.SetItem(wrapper, "valueOf", CreateFunction((Func<object?>)(() =>
                {
                    calls.Add("valueOf " + name);
                    return field;
                }), "valueOf", 0));
                return wrapper;
            });
        }
        DefineObservedGetter("calendar", _ => calendar);
        Call(callback, value);
        var message = description is null ? "checkPlainDateTimeConversionFastPath" : StringValue(description);
        Assert.strictEqual(calls.Count, 0, message + ": property getters not called: " + string.Join(", ", calls));

        void DefineObservedGetter(string name, Func<object?, object?> get)
            => PropertyDescriptorStore.DefineOrUpdate(value, name, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Accessor,
                Get = CreateFunction((BuiltinFunction0)(receiver =>
                {
                    calls.Add("get " + name);
                    return get(receiver);
                }), "get", 0),
                Enumerable = false,
                Configurable = false
            });
    }

    private static void CheckToTemporalPlainDateTimeFastPath(object? callback)
    {
        var temporal = ObjectRuntime.GetItem(GlobalThis.globalThis, "Temporal")!;
        var constructor = ObjectRuntime.GetItem(temporal, "PlainDate")!;
        var prototype = ObjectRuntime.GetItem(constructor, "prototype")!;
        var date = CallableOperations.Construct(constructor, [2000d, 5d, 2d, "iso8601"])!;
        var calls = new List<string>();
        var coercionCalls = new JavaScriptRuntime.Array();
        foreach (var name in new[] { "year", "month", "monthCode", "day", "hour", "minute", "second", "millisecond",
            "microsecond", "nanosecond", "calendar" })
        {
            var descriptor = Reflect.getOwnPropertyDescriptor(prototype, name);
            var getter = descriptor is JsObject ? ObjectRuntime.GetItem(descriptor, "get") : null;
            PropertyDescriptorStore.DefineOrUpdate(date, name, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Accessor,
                Get = CreateFunction((BuiltinFunction0)(receiver =>
                {
                    calls.Add("get " + name);
                    if (name == "calendar")
                    {
                        return "iso8601";
                    }
                    return getter is null ? null : ToPrimitiveObserver(coercionCalls,
                        CallableOperations.Call(getter, receiver, System.Array.Empty<object>()), name);
                }), "get", 0)
            });
        }
        Call(callback, date);
        Assert.strictEqual(calls.Count, 0, "property getters not called: " + string.Join(", ", calls));
    }

    private static void CheckToTemporalCalendarFastPath(object? callback)
    {
        var temporal = ObjectRuntime.GetItem(GlobalThis.globalThis, "Temporal")!;
        object Construct(string name, params object?[] args)
            => CallableOperations.Construct(ObjectRuntime.GetItem(temporal, name), args)!;
        object[] objects =
        [
            Construct("PlainDate", 2000d, 5d, 2d, "iso8601"),
            Construct("PlainDateTime", 2000d, 5d, 2d, 12d, 34d, 56d, 987d, 654d, 321d, "iso8601"),
            Construct("PlainMonthDay", 5d, 2d, "iso8601"),
            Construct("PlainYearMonth", 2000d, 5d, "iso8601"),
            Construct("ZonedDateTime", BigInteger.Parse("1000000000000000000"), "UTC", "iso8601")
        ];
        foreach (var value in objects)
        {
            foreach (var property in new[] { "calendar", "calendarId" })
            {
                var name = property;
                PropertyDescriptorStore.DefineOrUpdate(value, name, new JsPropertyDescriptor
                {
                    Kind = JsPropertyDescriptorKind.Accessor,
                    Get = CreateFunction((Func<object?>)(() => throw CreateTest262Error("should not get '" + name + "' property")), "get", 0),
                    Enumerable = false,
                    Configurable = false
                });
            }
            Call(callback, value);
        }
    }
}
