using System.Numerics;
using System.Text.RegularExpressions;

namespace JavaScriptRuntime;

public static partial class Temporal
{
    [GeneratedRegex(
        @"\A[+-][0-9]{2}(?::[0-9]{2}(?::[0-9]{2}(?:[.,][0-9]{1,9})?)?|[0-9]{2}(?:[0-9]{2}(?:[.,][0-9]{1,9})?)?)?\z",
        TemporalRegexOptions)]
    private static partial Regex ZonedDateTimeOffsetPattern();

    private static TemporalCalendarObject RequireZonedDateTime(object? receiver)
        => receiver is TemporalCalendarObject { Kind: "ZonedDateTime" } value
            ? value
            : throw new TypeError("Temporal.ZonedDateTime method called on incompatible receiver");

    private static void ConfigureZonedDateTimePrototype(JsObject prototype, RuntimeIntrinsics intrinsics)
    {
        DefineTemporalGetter(prototype, "epochNanoseconds", receiver => RequireZonedDateTime(receiver).EpochNanoseconds);
        DefineTemporalGetter(prototype, "epochMilliseconds", receiver =>
            (double)FloorDivide(RequireZonedDateTime(receiver).EpochNanoseconds, 1_000_000));
        DefineTemporalGetter(prototype, "timeZoneId", receiver => RequireZonedDateTime(receiver).TimeZoneId);
        DefineTemporalGetter(prototype, "offsetNanoseconds", receiver =>
            (double)(RequireZonedDateTime(receiver).OffsetMinutes * TimeUnitLength(TimeUnit.Minute)));
        DefineTemporalGetter(prototype, "offset", receiver => FormatOffsetTimeZoneIdentifier(RequireZonedDateTime(receiver).OffsetMinutes));
        DefineTemporalGetter(prototype, "hoursInDay", receiver => { RequireZonedDateTime(receiver); return 24d; });
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "toInstant",
            (BuiltinFunction0)(receiver => new TemporalInstant(RequireZonedDateTime(receiver).EpochNanoseconds)), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "toPlainDate",
            (BuiltinFunction0)(receiver =>
            {
                var value = RequireZonedDateTime(receiver);
                return new TemporalPlainDate(value.Year, value.Month, value.Day);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "toPlainTime",
            (BuiltinFunction0)(receiver => new TemporalPlainTime(RequireZonedDateTime(receiver).Time.Nanoseconds)), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "toPlainDateTime",
            (BuiltinFunction0)(receiver =>
            {
                var value = RequireZonedDateTime(receiver);
                var date = new ISODate(value.Year, value.Month, value.Day);
                return CreatePlainDateTime(date, ISODaysFromEpoch(date), value.Time.Nanoseconds, intrinsics);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "withTimeZone",
            (BuiltinFunction1)((receiver, zone) =>
            {
                var value = RequireZonedDateTime(receiver);
                return CreateZonedDateTime(value.EpochNanoseconds, ToFixedTimeZone(zone), intrinsics);
            }), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "withCalendar",
            (BuiltinFunction1)((receiver, calendar) =>
            {
                var value = RequireZonedDateTime(receiver);
                ToCalendarIdentifier(calendar);
                return CreateZonedDateTime(value.EpochNanoseconds, (value.TimeZoneId!, value.OffsetMinutes), intrinsics);
            }), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "startOfDay",
            (BuiltinFunction0)(receiver =>
            {
                var value = RequireZonedDateTime(receiver);
                return CreateZonedDateTime(value.EpochNanoseconds - value.Time.Nanoseconds,
                    (value.TimeZoneId!, value.OffsetMinutes), intrinsics);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "equals",
            (BuiltinFunction1)((receiver, other) =>
            {
                var value = RequireZonedDateTime(receiver);
                var candidate = ToTemporalZonedDateTime(other, null, intrinsics);
                return value.EpochNanoseconds == candidate.EpochNanoseconds && value.TimeZoneId == candidate.TimeZoneId;
            }), 1d);
    }

    private static (string Identifier, int OffsetMinutes) ToFixedTimeZone(object? zone)
    {
        if (zone is not string text)
        {
            throw new TypeError("Temporal time zone must be a string");
        }
        if (text.Equals("UTC", StringComparison.OrdinalIgnoreCase) || text.Length is > 0 and <= 6 && text[0] is '+' or '-')
        {
            return ParseZonedDateTimeTimeZone(text);
        }
        var parsed = ParseISODateTime(text, allowDateOnly: true);
        if (parsed.Clock.Length != 0)
        {
            _ = ParseInstantClock(parsed);
        }
        if (parsed.Annotations.TimeZone is string identifier)
        {
            return ParseZonedDateTimeTimeZone(identifier);
        }
        if (parsed.Offset is "Z" or "z")
        {
            return ("UTC", 0);
        }
        if (parsed.Offset.Length == 0)
        {
            throw new RangeError("Temporal time zone string requires a time zone identifier or numeric offset");
        }
        return ParseZonedDateTimeTimeZone(parsed.Offset);
    }

    private static TemporalCalendarObject CreateZonedDateTime(BigInteger epoch, (string Identifier, int OffsetMinutes) zone,
        RuntimeIntrinsics intrinsics)
    {
        _ = new TemporalInstant(epoch);
        var local = epoch + zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute);
        var days = FloorDivide(local, NanosecondsPerDay);
        var date = ISODateFromEpochDays((long)days);
        var time = (long)(local - days * NanosecondsPerDay);
        var result = new TemporalCalendarObject("ZonedDateTime", date.Year, date.Month, date.Day, time,
            epoch, zone.Identifier, zone.OffsetMinutes);
        PrototypeChain.SetPrototype(result, GetCalendarObjectPrototype(intrinsics, "ZonedDateTime"));
        return result;
    }

    private static TemporalCalendarObject ToTemporalZonedDateTime(object? item, object? suppliedOptions, RuntimeIntrinsics intrinsics)
    {
        string ReadOptions(string fallback)
        {
            var options = GetTemporalOptions(suppliedOptions);
            GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
            var offset = GetTemporalStringOption(options, "offset", ["prefer", "use", "ignore", "reject"], fallback);
            GetRejectOverflow(options);
            return offset;
        }

        if (item is TemporalCalendarObject { Kind: "ZonedDateTime" } value)
        {
            ReadOptions("reject");
            return CreateZonedDateTime(value.EpochNanoseconds, (value.TimeZoneId!, value.OffsetMinutes), intrinsics);
        }
        if (item is not string text)
        {
            if (TypeUtilities.IsPrimitive(item))
            {
                throw new TypeError("Temporal ZonedDateTime must be a string or an object");
            }
            return ZonedDateTimeFromFields(item!, suppliedOptions, intrinsics);
        }
        var parsed = ParseISODateTime(text, allowDateOnly: true);
        var date = ValidateParsedDateTime(parsed, allowUtc: true);
        if (parsed.Annotations.TimeZone is not string zoneName)
        {
            throw new RangeError("Temporal zoned date-time requires a time-zone annotation");
        }
        var zone = ParseZonedDateTimeTimeZone(zoneName);
        ValidateCalendarIdentifier(parsed.Annotations.Calendar);
        var time = parsed.Clock.Length == 0 ? 0 : ParseInstantClock(parsed);
        var offsetMode = ReadOptions("reject");
        var zoneOffset = zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute);
        var offset = parsed.Offset is "Z" or "z" ? 0L : zoneOffset;
        if (parsed.Offset.Length != 0 && parsed.Offset is not ("Z" or "z"))
        {
            offset = ResolveFixedOffset(ParseInstantOffset(parsed.Offset), zoneOffset, offsetMode);
        }
        return CreateZonedDateTime(new BigInteger(ISODaysFromEpoch(date)) * NanosecondsPerDay + time - offset, zone, intrinsics);
    }

    private static long ResolveFixedOffset(long suppliedOffset, long zoneOffset, string mode)
        => mode switch
        {
            "use" => suppliedOffset,
            "reject" when suppliedOffset != zoneOffset => throw new RangeError("Offset does not match the Temporal time zone"),
            _ => zoneOffset
        };

    private static TemporalCalendarObject ZonedDateTimeFromFields(object item, object? suppliedOptions, RuntimeIntrinsics intrinsics)
    {
        if (item is not ITemporalCalendarRecord && ObjectRuntime.GetItem(item, "calendar") is object calendar)
        {
            ToCalendarIdentifier(calendar);
        }
        var day = ReadDateNumber(item, "day");
        var fields = new double[6];
        fields[(int)TimeUnit.Hour] = ReadDateNumber(item, "hour") ?? 0;
        fields[(int)TimeUnit.Microsecond] = ReadDateNumber(item, "microsecond") ?? 0;
        fields[(int)TimeUnit.Millisecond] = ReadDateNumber(item, "millisecond") ?? 0;
        fields[(int)TimeUnit.Minute] = ReadDateNumber(item, "minute") ?? 0;
        var month = ReadDateNumber(item, "month");
        var monthCode = ReadTemporalMonthCode(item);
        fields[(int)TimeUnit.Nanosecond] = ReadDateNumber(item, "nanosecond") ?? 0;
        var offsetValue = ObjectRuntime.GetItem(item, "offset");
        if (offsetValue is not null && !TypeUtilities.IsPrimitive(offsetValue)
            && !TypeUtilities.TryCoerceObjectToPrimitive(offsetValue, "string", out offsetValue))
        {
            throw new TypeError("Cannot convert Temporal offset to a primitive value");
        }
        if (offsetValue is not null and not string)
        {
            throw new TypeError("Temporal offset must be a string");
        }
        fields[(int)TimeUnit.Second] = ReadDateNumber(item, "second") ?? 0;
        var zone = ToFixedTimeZone(ObjectRuntime.GetItem(item, "timeZone"));
        var year = ReadDateNumber(item, "year");
        var options = GetTemporalOptions(suppliedOptions);
        GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
        var offsetMode = GetTemporalStringOption(options, "offset", ["prefer", "use", "ignore", "reject"], "reject");
        var reject = GetRejectOverflow(options);
        var date = RegulateISODate(year, month, monthCode, day, reject);
        var time = RegulateTime(fields, reject);
        var zoneOffset = zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute);
        var effectiveOffset = zoneOffset;
        if (offsetValue is string offset)
        {
            if (!ZonedDateTimeOffsetPattern().IsMatch(offset))
            {
                throw new RangeError("Invalid Temporal offset");
            }
            effectiveOffset = ResolveFixedOffset(ParseInstantOffset(offset), zoneOffset, offsetMode);
        }
        return CreateZonedDateTime(new BigInteger(ISODaysFromEpoch(date)) * NanosecondsPerDay + time - effectiveOffset, zone, intrinsics);
    }
}
