using JavaScriptRuntime;
using static Jroc.Tests.Test262HostRuntimeIntrinsics;

namespace Jroc.Tests;

// Partial-date assertions and ISO input matrices from pinned temporalHelpers.js.
internal static partial class Test262TemporalHelpers
{
    private static void RegisterPartialDateHelpers(JsObject helpers, JsObject iso)
    {
        ObjectRuntime.SetItem(helpers, "assertPlainMonthDay", CreateFunction(
            (BuiltinFunctionVariadic)AssertPlainMonthDay, "assertPlainMonthDay", 3));
        ObjectRuntime.SetItem(helpers, "assertPlainYearMonth", CreateFunction(
            (BuiltinFunctionVariadic)((object? _, in JsCallArguments args) =>
                AssertPlainYearMonth(helpers, args)), "assertPlainYearMonth", 4));
        var months = new JavaScriptRuntime.Array();
        for (var month = 1; month <= 12; month++)
        {
            var value = new JsObject();
            ObjectRuntime.SetItem(value, "month", (double)month);
            ObjectRuntime.SetItem(value, "monthCode", $"M{month:D2}");
            ObjectRuntime.SetItem(value, "daysInMonth", (double)DateTime.DaysInMonth(1972, month));
            months.Add(value);
        }
        ObjectRuntime.SetItem(helpers, "ISOMonths", months);

        void Strings(string name, params string[] entries)
            => ObjectRuntime.SetItem(iso, name, CreateFunction(
                (Func<object>)(() => new JavaScriptRuntime.Array(entries)), name, 0));

        Strings("plainMonthDayStringsInvalid",
            "11-18junk", "11-18[u-ca=gregory]", "11-18[u-ca=hebrew]", "11-18[U-CA=iso8601]",
            "11-18[u-CA=iso8601]", "11-18[FOO=bar]", "-999999-01-01[u-ca=gregory]",
            "-999999-01-01[u-ca=chinese]", "+999999-01-01[u-ca=gregory]", "+999999-01-01[u-ca=chinese]");
        Strings("plainMonthDayStringsValid",
            "10-01", "1001", "1965-10-01", "1976-10-01T152330.1+00:00", "19761001T15:23:30.1+00:00",
            "1976-10-01T15:23:30.1+0000", "1976-10-01T152330.1+0000", "19761001T15:23:30.1+0000",
            "19761001T152330.1+00:00", "19761001T152330.1+0000", "+001976-10-01T152330.1+00:00",
            "+0019761001T15:23:30.1+00:00", "+001976-10-01T15:23:30.1+0000", "+001976-10-01T152330.1+0000",
            "+0019761001T15:23:30.1+0000", "+0019761001T152330.1+00:00", "+0019761001T152330.1+0000",
            "1976-10-01T15:23:00", "1976-10-01T15:23", "1976-10-01T15", "1976-10-01", "--10-01",
            "--1001", "-999999-10-01", "-999999-10-01[u-ca=iso8601]", "+999999-10-01", "+999999-10-01[u-ca=iso8601]");
        Strings("plainYearMonthStringsInvalid",
            "2020-13", "1976-11[u-ca=gregory]", "1976-11[u-ca=hebrew]", "1976-11[U-CA=iso8601]",
            "1976-11[u-CA=iso8601]", "1976-11[FOO=bar]", "+999999-01", "-999999-01");
        Strings("plainYearMonthStringsValid",
            "1976-11", "1976-11-10", "1976-11-01T09:00:00+00:00", "1976-11-01T00:00:00+05:00",
            "197611", "+00197611", "1976-11-18T15:23:30.1-02:00", "1976-11-18T152330.1+00:00",
            "19761118T15:23:30.1+00:00", "1976-11-18T15:23:30.1+0000", "1976-11-18T152330.1+0000",
            "19761118T15:23:30.1+0000", "19761118T152330.1+00:00", "19761118T152330.1+0000",
            "+001976-11-18T152330.1+00:00", "+0019761118T15:23:30.1+00:00", "+001976-11-18T15:23:30.1+0000",
            "+001976-11-18T152330.1+0000", "+0019761118T15:23:30.1+0000", "+0019761118T152330.1+00:00",
            "+0019761118T152330.1+0000", "1976-11-18T15:23", "1976-11-18T15", "1976-11-18");
        Strings("plainYearMonthStringsValidNegativeYear", "-009999-11");
    }

    private static object? AssertPlainMonthDay(object? _, in JsCallArguments args)
    {
        var value = args.GetArgument(0);
        var prefix = DescriptionPrefix(args.GetArgument(3));
        Assert.strictEqual(IsCalendarType(value, "PlainMonthDay"), true, prefix + "instanceof");
        Assert.strictEqual(ObjectRuntime.GetItem(value!, "monthCode"), args.GetArgument(1), prefix + "monthCode result:");
        Assert.strictEqual(ObjectRuntime.GetItem(value!, "day"), args.GetArgument(2), prefix + "day result:");
        var isoYear = TypeUtilities.ToNumber(PartialDateString(value!).Split('-')[0]);
        Assert.strictEqual(isoYear, args.GetArgument(4) ?? 1972d, prefix + "referenceISOYear result:");
        return null;
    }

    private static object? AssertPlainYearMonth(object helpers, in JsCallArguments args)
    {
        var value = args.GetArgument(0);
        var prefix = DescriptionPrefix(args.GetArgument(4));
        var expected = args.GetArgument(7) ?? 1d;
        Assert.strictEqual(expected is double or JsNull, true, prefix + "invalid referenceISODay");
        AssertCalendarFields(helpers, args, "PlainYearMonth", ["year", "month", "monthCode"]);
        var parts = PartialDateString(value!)[1..].Split('-');
        var actual = TypeUtilities.ToNumber(parts[2][..2]);
        if (expected is JsNull)
        {
            var fields = new JsObject();
            ObjectRuntime.SetItem(fields, "day", 1d);
            var date = ObjectRuntime.CallMember(value!, "toPlainDate", [fields]);
            date = ObjectRuntime.CallMember(date!, "withCalendar", ["iso8601"]);
            expected = ObjectRuntime.GetItem(date!, "day");
        }
        Assert.strictEqual(actual, expected, prefix + "referenceISODay result:");
        return null;
    }

    private static string PartialDateString(object value)
    {
        var options = new JsObject();
        ObjectRuntime.SetItem(options, "calendarName", "always");
        return StringValue(ObjectRuntime.CallMember(value, "toString", [options]));
    }
}
