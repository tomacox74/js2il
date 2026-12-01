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
        DefineTemporalGetter(prototype, "hoursInDay", receiver =>
        {
            var (start, end) = GetFixedZonedDayBounds(RequireZonedDateTime(receiver));
            return (double)(end - start) / TimeUnitLength(TimeUnit.Hour);
        });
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
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "add",
            (BuiltinFunction2)((receiver, duration, options) => AddZonedDateTime(RequireZonedDateTime(receiver),
                duration, options, intrinsics, 1)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "subtract",
            (BuiltinFunction2)((receiver, duration, options) => AddZonedDateTime(RequireZonedDateTime(receiver),
                duration, options, intrinsics, -1)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "since",
            (BuiltinFunction2)((receiver, other, options) => DifferenceFixedCivilDateTimes(RequireZonedDateTime(receiver),
                ToTemporalZonedDateTime(other, null, intrinsics), options, since: true)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "until",
            (BuiltinFunction2)((receiver, other, options) => DifferenceFixedCivilDateTimes(RequireZonedDateTime(receiver),
                ToTemporalZonedDateTime(other, null, intrinsics), options, since: false)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "round",
            (BuiltinFunction1)((receiver, options) =>
            {
                var value = RequireZonedDateTime(receiver);
                var rounded = RoundFixedCivilTime(value, options);
                return CreateZonedDateTime(value.EpochNanoseconds + rounded - value.Time.Nanoseconds,
                    (value.TimeZoneId!, value.OffsetMinutes), intrinsics);
            }), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "withPlainTime",
            (BuiltinFunction1)((receiver, time) =>
            {
                var value = RequireZonedDateTime(receiver);
                var replacement = time is null ? 0 : ToTemporalTime(time).Nanoseconds;
                return CreateZonedDateTime(value.EpochNanoseconds + replacement - value.Time.Nanoseconds,
                    (value.TimeZoneId!, value.OffsetMinutes), intrinsics);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "with",
            (BuiltinFunction2)((receiver, item, options) => WithZonedDateTime(RequireZonedDateTime(receiver),
                item, options, intrinsics)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "getTimeZoneTransition",
            (BuiltinFunction1)((receiver, direction) =>
            {
                RequireZonedDateTime(receiver);
                if (direction is not string)
                {
                    if (direction is null)
                    {
                        throw new TypeError("Temporal getTimeZoneTransition requires a direction");
                    }
                    direction = GetTemporalOption(GetTemporalOptions(direction), "direction");
                    if (direction is null)
                    {
                        throw new RangeError("Temporal transition direction is required");
                    }
                }
                if (DotNet2JSConversions.ToStringRejectingSymbols(direction) is not ("next" or "previous"))
                {
                    throw new RangeError("Invalid Temporal transition direction");
                }
                return JsNull.Null;
            }), 1d);
    }

    private static TemporalCalendarObject WithZonedDateTime(TemporalCalendarObject value, object? item,
        object? options, RuntimeIntrinsics intrinsics)
    {
        if (TypeUtilities.IsPrimitive(item))
        {
            throw new TypeError("Temporal partial fields must be an object");
        }
        RejectCalendarAndTimeZone(item!);
        return ZonedDateTimeFromFields(item!, options, intrinsics, baseline: value);
    }

    private static (BigInteger Start, BigInteger End) GetFixedZonedDayBounds(TemporalCalendarObject value)
    {
        var start = value.EpochNanoseconds - value.Time.Nanoseconds;
        var end = start + NanosecondsPerDay;
        TemporalInstant.ValidateNanoseconds(start);
        TemporalInstant.ValidateNanoseconds(end);
        return (start, end);
    }

    private static void ValidateZonedTimeRoundingDay(BigInteger start, int direction)
    {
        TemporalInstant.ValidateNanoseconds(start);
        TemporalInstant.ValidateNanoseconds(start + direction * NanosecondsPerDay);
    }

    private static TemporalCalendarObject AddZonedDateTime(TemporalCalendarObject value, object? item, object? options,
        RuntimeIntrinsics intrinsics, int sign)
    {
        var duration = ToTemporalDuration(item);
        var reject = GetRejectOverflow(GetTemporalOptions(options));
        var (days, time) = AddFixedCivilDateTime(value, duration, sign, reject);
        var epoch = days * NanosecondsPerDay + time - value.OffsetMinutes * TimeUnitLength(TimeUnit.Minute);
        return CreateZonedDateTime(epoch, (value.TimeZoneId!, value.OffsetMinutes), intrinsics);
    }

    private static TemporalCalendarObject PlainDateTimeToZoned(TemporalCalendarObject value, object? item,
        object? suppliedOptions, RuntimeIntrinsics intrinsics)
    {
        var zone = ToFixedTimeZone(item);
        var options = GetTemporalOptions(suppliedOptions);
        GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
        return CreateZonedDateTime(RelativeEpoch(value) - zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute),
            zone, intrinsics);
    }

    private static TemporalCalendarObject PlainDateToZoned(TemporalPlainDate value, object? item, RuntimeIntrinsics intrinsics)
    {
        var isBag = !TypeUtilities.IsPrimitive(item) && item is not TemporalCalendarObject { Kind: "ZonedDateTime" };
        var property = isBag ? ObjectRuntime.GetItem(item!, "timeZone") : null;
        var zone = ToFixedTimeZone(property ?? item);
        var timeLike = property is not null ? ObjectRuntime.GetItem(item!, "plainTime") : null;
        var time = timeLike is null ? 0 : ToTemporalTime(timeLike).Nanoseconds;
        return CreateZonedDateTime(new BigInteger(value.EpochDays) * NanosecondsPerDay + time
            - zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute), zone, intrinsics);
    }

    private static (string Identifier, int OffsetMinutes) ToFixedTimeZone(object? zone)
    {
        if (zone is TemporalCalendarObject { Kind: "ZonedDateTime" } value)
        {
            return (value.TimeZoneId!, value.OffsetMinutes);
        }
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
        TemporalInstant.ValidateNanoseconds(epoch);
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
        var days = ISODaysFromEpoch(date);
        var zoneOffset = zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute);
        var offset = parsed.Offset is "Z" or "z" ? 0L : zoneOffset;
        if (parsed.Offset.Length != 0 && parsed.Offset is not ("Z" or "z"))
        {
            offset = ResolveFixedOffset(ParseInstantOffset(parsed.Offset), zoneOffset, offsetMode, days);
        }
        return CreateZonedDateTime(new BigInteger(days) * NanosecondsPerDay + time - offset, zone, intrinsics);
    }

    private static long ResolveFixedOffset(long suppliedOffset, long zoneOffset, string mode, long localDays)
    {
        if (mode == "use")
        {
            return suppliedOffset;
        }
        // Matching an offset first interprets the wall-clock ISO date as UTC, unlike use or ignore.
        if (mode is "prefer" or "reject" && localDays is < -100_000_000 or > 100_000_000)
        {
            throw new RangeError("Temporal wall-clock date is outside the instant day range");
        }
        if (mode == "reject" && suppliedOffset != zoneOffset)
        {
            throw new RangeError("Offset does not match the Temporal time zone");
        }
        return zoneOffset;
    }

    private static TemporalCalendarObject ZonedDateTimeFromFields(object item, object? suppliedOptions,
        RuntimeIntrinsics intrinsics, bool relativeTo = false, TemporalCalendarObject? baseline = null)
    {
        if (baseline is null && item is not ITemporalCalendarRecord && ObjectRuntime.GetItem(item, "calendar") is object calendar)
        {
            ToCalendarIdentifier(calendar);
        }
        var any = false;
        double ReadTime(TimeUnit unit)
        {
            var value = ReadDateNumber(item, TimeFieldNames[(int)unit]);
            any |= value.HasValue;
            return value ?? baseline?.Time.GetField((int)unit) ?? 0;
        }
        var day = ReadDateNumber(item, "day");
        var fields = new double[6];
        fields[(int)TimeUnit.Hour] = ReadTime(TimeUnit.Hour);
        fields[(int)TimeUnit.Microsecond] = ReadTime(TimeUnit.Microsecond);
        fields[(int)TimeUnit.Millisecond] = ReadTime(TimeUnit.Millisecond);
        fields[(int)TimeUnit.Minute] = ReadTime(TimeUnit.Minute);
        var month = ReadDateNumber(item, "month");
        var monthCode = ReadTemporalMonthCode(item);
        fields[(int)TimeUnit.Nanosecond] = ReadTime(TimeUnit.Nanosecond);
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
        long? offsetNanoseconds = null;
        if (offsetValue is string offset)
        {
            if (!ZonedDateTimeOffsetPattern().IsMatch(offset))
            {
                throw new RangeError("Invalid Temporal offset");
            }
            offsetNanoseconds = ParseInstantOffset(offset);
        }
        fields[(int)TimeUnit.Second] = ReadTime(TimeUnit.Second);
        var timeZone = baseline ?? ObjectRuntime.GetItem(item, "timeZone");
        var zone = timeZone is null && relativeTo ? default : ToFixedTimeZone(timeZone);
        var year = ReadDateNumber(item, "year");
        if (baseline is not null && !any && day is null && month is null && monthCode is null && year is null && offsetValue is null)
        {
            throw new TypeError("At least one Temporal zoned date-time field is required");
        }
        var options = GetTemporalOptions(suppliedOptions);
        GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
        var offsetMode = GetTemporalStringOption(options, "offset", ["prefer", "use", "ignore", "reject"],
            baseline is null ? "reject" : "prefer");
        var reject = GetRejectOverflow(options);
        var date = RegulateISODate(year ?? baseline?.Year, month ?? (monthCode is null ? baseline?.Month : null),
            monthCode, day ?? baseline?.Day, reject);
        var time = RegulateTime(fields, reject);
        if (timeZone is null && relativeTo)
        {
            ValidatePlainDate(date.Year, date.Month, date.Day);
            return CreateDurationRelativeDate(date);
        }
        var days = ISODaysFromEpoch(date);
        var zoneOffset = zone.OffsetMinutes * TimeUnitLength(TimeUnit.Minute);
        var effectiveOffset = offsetNanoseconds is long supplied
            ? ResolveFixedOffset(supplied, zoneOffset, offsetMode, days) : zoneOffset;
        return CreateZonedDateTime(new BigInteger(days) * NanosecondsPerDay + time - effectiveOffset, zone, intrinsics);
    }
}
