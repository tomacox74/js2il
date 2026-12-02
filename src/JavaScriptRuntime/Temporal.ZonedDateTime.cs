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
        DefineTemporalGetter(prototype, "offsetNanoseconds", receiver => (double)RequireZonedDateTime(receiver).OffsetNanoseconds);
        DefineTemporalGetter(prototype, "offset", receiver => FormatOffsetNanoseconds(RequireZonedDateTime(receiver).OffsetNanoseconds));
        DefineTemporalGetter(prototype, "hoursInDay", receiver =>
        {
            var (start, end) = GetZonedDayBounds(RequireZonedDateTime(receiver));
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
                return CreateZonedDateTime(value.EpochNanoseconds, ToTemporalTimeZone(zone), intrinsics);
            }), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "withCalendar",
            (BuiltinFunction1)((receiver, calendar) =>
            {
                var value = RequireZonedDateTime(receiver);
                ToCalendarIdentifier(calendar);
                return CreateZonedDateTime(value.EpochNanoseconds, value.TimeZone!, intrinsics);
            }), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "startOfDay",
            (BuiltinFunction0)(receiver =>
            {
                var value = RequireZonedDateTime(receiver);
                return CreateZonedDateTime(value.TimeZone!.StartOfDay(ZonedEpochDays(value)), value.TimeZone, intrinsics);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "equals",
            (BuiltinFunction1)((receiver, other) =>
            {
                var value = RequireZonedDateTime(receiver);
                var candidate = ToTemporalZonedDateTime(other, null, intrinsics);
                return value.EpochNanoseconds == candidate.EpochNanoseconds && SameTimeZone(value, candidate);
            }), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "add",
            (BuiltinFunction2)((receiver, duration, options) => AddZonedDateTime(RequireZonedDateTime(receiver),
                duration, options, intrinsics, 1)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "subtract",
            (BuiltinFunction2)((receiver, duration, options) => AddZonedDateTime(RequireZonedDateTime(receiver),
                duration, options, intrinsics, -1)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "since",
            (BuiltinFunction2)((receiver, other, options) => DifferenceCivilDateTimes(RequireZonedDateTime(receiver),
                ToTemporalZonedDateTime(other, null, intrinsics), options, since: true)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "until",
            (BuiltinFunction2)((receiver, other, options) => DifferenceCivilDateTimes(RequireZonedDateTime(receiver),
                ToTemporalZonedDateTime(other, null, intrinsics), options, since: false)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "round",
            (BuiltinFunction1)((receiver, options) => RoundZonedDateTime(RequireZonedDateTime(receiver), options, intrinsics)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "withPlainTime",
            (BuiltinFunction1)((receiver, time) =>
            {
                var value = RequireZonedDateTime(receiver);
                var zone = value.TimeZone!;
                var days = ZonedEpochDays(value);
                var epoch = time is null ? zone.StartOfDay(days)
                    : zone.ResolveLocal(new BigInteger(days) * NanosecondsPerDay + ToTemporalTime(time).Nanoseconds);
                return CreateZonedDateTime(epoch, zone, intrinsics);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "with",
            (BuiltinFunction2)((receiver, item, options) => WithZonedDateTime(RequireZonedDateTime(receiver),
                item, options, intrinsics)), 1d);
        GlobalThis.DefineBuiltinFunctionProperty(prototype, "getTimeZoneTransition",
            (BuiltinFunction1)((receiver, direction) =>
            {
                var value = RequireZonedDateTime(receiver);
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
                if (value.TimeZone!.CanChangeOffset)
                {
                    throw new RangeError("Temporal transition queries for named time zones are not supported");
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

    private static bool SameTimeZone(TemporalCalendarObject first, TemporalCalendarObject second)
        => string.Equals(first.TimeZoneId, second.TimeZoneId, StringComparison.OrdinalIgnoreCase);

    private static long ZonedEpochDays(TemporalCalendarObject value)
        => ISODaysFromEpoch(new ISODate(value.Year, value.Month, value.Day));

    private static (BigInteger Start, BigInteger End) GetZonedDayBounds(TemporalCalendarObject value)
    {
        var days = ZonedEpochDays(value);
        var start = value.TimeZone!.StartOfDay(days);
        var end = value.TimeZone.StartOfDay(days + 1);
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
        return AddZonedDuration(value, duration, intrinsics, sign, reject);
    }

    private static TemporalCalendarObject AddZonedDuration(TemporalCalendarObject value, TemporalDuration duration,
        RuntimeIntrinsics intrinsics, int sign, bool reject)
    {
        var zone = value.TimeZone!;
        var anchor = value.EpochNanoseconds;
        if (HasCalendarDuration(duration) || duration.Fields[3] != 0)
        {
            var date = new ISODate(value.Year, value.Month, value.Day);
            var days = AddISOCivilDuration(date, duration, sign, 0, reject);
            anchor = zone.ResolveLocal(days * NanosecondsPerDay + value.Time.Nanoseconds);
        }
        return CreateZonedDateTime(anchor + sign * duration.TimeNanoseconds, zone, intrinsics);
    }

    private static TemporalCalendarObject RoundZonedDateTime(TemporalCalendarObject value, object? options,
        RuntimeIntrinsics intrinsics)
    {
        var zone = value.TimeZone!;
        var (mode, quantum) = ReadCivilTimeRoundingOptions(value, options);
        if (quantum == NanosecondsPerDay)
        {
            var (start, end) = GetZonedDayBounds(value);
            return CreateZonedDateTime(start + RoundTimeDuration(value.EpochNanoseconds - start, end - start, mode),
                zone, intrinsics);
        }
        var rounded = RoundTimeDuration(value.Time.Nanoseconds, quantum, mode);
        var epoch = zone.IsNamed
            ? zone.ResolveLocal(new BigInteger(ZonedEpochDays(value)) * NanosecondsPerDay + rounded,
                offset: value.OffsetNanoseconds, offsetMode: "prefer")
            : value.EpochNanoseconds + rounded - value.Time.Nanoseconds;
        return CreateZonedDateTime(epoch, zone, intrinsics);
    }

    private static TemporalCalendarObject PlainDateTimeToZoned(TemporalCalendarObject value, object? item,
        object? suppliedOptions, RuntimeIntrinsics intrinsics)
    {
        var zone = ToTemporalTimeZone(item);
        var options = GetTemporalOptions(suppliedOptions);
        var disambiguation = GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
        return CreateZonedDateTime(zone.ResolveLocal(RelativeEpoch(value), disambiguation), zone, intrinsics);
    }

    private static TemporalCalendarObject PlainDateToZoned(TemporalPlainDate value, object? item, RuntimeIntrinsics intrinsics)
    {
        var isBag = !TypeUtilities.IsPrimitive(item) && item is not TemporalCalendarObject { Kind: "ZonedDateTime" };
        var property = isBag ? ObjectRuntime.GetItem(item!, "timeZone") : null;
        var zone = ToTemporalTimeZone(property ?? item);
        var timeLike = property is not null ? ObjectRuntime.GetItem(item!, "plainTime") : null;
        var epoch = timeLike is null ? zone.StartOfDay(value.EpochDays)
            : zone.ResolveLocal(new BigInteger(value.EpochDays) * NanosecondsPerDay + ToTemporalTime(timeLike).Nanoseconds);
        return CreateZonedDateTime(epoch, zone, intrinsics);
    }

    private static Zone ToTemporalTimeZone(object? zone)
    {
        if (zone is TemporalCalendarObject { Kind: "ZonedDateTime" } value)
        {
            return value.TimeZone!;
        }
        if (zone is not string text)
        {
            throw new TypeError("Temporal time zone must be a string");
        }
        if (text.Equals("UTC", StringComparison.OrdinalIgnoreCase) || text.Length is > 0 and <= 6 && text[0] is '+' or '-')
        {
            return ParseTimeZoneIdentifier(text);
        }
        if (FindNamedTimeZone(text) is Zone named)
        {
            return named;
        }
        var parsed = ParseISODateTime(text, allowDateOnly: true);
        if (parsed.Clock.Length != 0)
        {
            _ = ParseISOClockNanoseconds(parsed);
        }
        if (parsed.Annotations.TimeZone is string identifier)
        {
            return ParseTimeZoneIdentifier(identifier);
        }
        if (parsed.Offset is "Z" or "z")
        {
            return Zone.Utc;
        }
        if (parsed.Offset.Length == 0)
        {
            throw new RangeError("Temporal time zone string requires a time zone identifier or numeric offset");
        }
        return ParseTimeZoneIdentifier(parsed.Offset);
    }

    private static TemporalCalendarObject CreateZonedDateTime(BigInteger epoch, Zone zone,
        RuntimeIntrinsics intrinsics)
    {
        TemporalInstant.ValidateNanoseconds(epoch);
        var offset = zone.OffsetAt(epoch);
        var (days, time) = SplitEpochAtOffset(epoch, offset);
        var date = ISODateFromEpochDays(days);
        var result = new TemporalCalendarObject("ZonedDateTime", date.Year, date.Month, date.Day, time,
            epoch, zone, offset);
        PrototypeChain.SetPrototype(result, GetCalendarObjectPrototype(intrinsics, "ZonedDateTime"));
        return result;
    }

    private static TemporalCalendarObject ToTemporalZonedDateTime(object? item, object? suppliedOptions, RuntimeIntrinsics intrinsics)
    {
        (string Disambiguation, string OffsetMode) ReadOptions()
        {
            var options = GetTemporalOptions(suppliedOptions);
            var disambiguation = GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
            var offset = GetTemporalStringOption(options, "offset", ["prefer", "use", "ignore", "reject"], "reject");
            GetRejectOverflow(options);
            return (disambiguation, offset);
        }

        if (item is TemporalCalendarObject { Kind: "ZonedDateTime" } value)
        {
            ReadOptions();
            return CreateZonedDateTime(value.EpochNanoseconds, value.TimeZone!, intrinsics);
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
        var zone = ParseTimeZoneIdentifier(zoneName);
        ValidateCalendarIdentifier(parsed.Annotations.Calendar);
        var time = parsed.Clock.Length == 0 ? 0 : ParseISOClockNanoseconds(parsed);
        var (disambiguation, offsetMode) = ReadOptions();
        var days = ISODaysFromEpoch(date);
        var local = new BigInteger(days) * NanosecondsPerDay + time;
        var epoch = parsed.Offset switch
        {
            "Z" or "z" => local,
            _ when parsed.Clock.Length == 0 => zone.StartOfDay(days),
            "" => zone.ResolveLocal(local, disambiguation),
            _ => zone.ResolveLocal(local, disambiguation, ParseInstantOffset(parsed.Offset), offsetMode, matchMinutes: true)
        };
        return CreateZonedDateTime(epoch, zone, intrinsics);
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
        long? offsetNanoseconds = baseline?.OffsetNanoseconds;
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
        var zone = timeZone is null && relativeTo ? null : ToTemporalTimeZone(timeZone);
        var year = ReadDateNumber(item, "year");
        if (baseline is not null && !any && day is null && month is null && monthCode is null && year is null && offsetValue is null)
        {
            throw new TypeError("At least one Temporal zoned date-time field is required");
        }
        var options = GetTemporalOptions(suppliedOptions);
        var disambiguation = GetTemporalStringOption(options, "disambiguation", ["compatible", "earlier", "later", "reject"], "compatible");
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
        var epoch = zone!.ResolveLocal(new BigInteger(days) * NanosecondsPerDay + time,
            disambiguation, offsetNanoseconds, offsetMode);
        return CreateZonedDateTime(epoch, zone, intrinsics);
    }
}
