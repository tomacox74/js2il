using System.Numerics;

namespace JavaScriptRuntime;

public static partial class Temporal
{
    private static TemporalCalendarObject? ReadDurationRelativeTo(object? item)
    {
        if (item is null)
        {
            return null;
        }
        if (item is TemporalCalendarObject { Kind: "ZonedDateTime" } zoned)
        {
            return zoned;
        }
        var intrinsics = RuntimeIntrinsics.Current;
        if (item is string text)
        {
            var parsed = ParseISODateTime(text, allowDateOnly: true);
            if (parsed.Annotations.TimeZone is not null)
            {
                return ToTemporalZonedDateTime(text, null, intrinsics);
            }
        }
        else if (!TypeUtilities.IsPrimitive(item) && item is not ITemporalCalendarRecord)
        {
            return ZonedDateTimeFromFields(item, null, intrinsics, relativeTo: true);
        }
        var date = ToTemporalDate(item);
        return CreateDurationRelativeDate(new ISODate(date.Year, date.Month, date.Day));
    }

    // The earliest PlainDate can be a relative date even though its midnight is not a PlainDateTime.
    private static TemporalCalendarObject CreateDurationRelativeDate(ISODate date)
        => new("PlainDateTime", date.Year, date.Month, date.Day, 0, default);

    private static TemporalCalendarObject AddRelativeDuration(TemporalCalendarObject relative, TemporalDuration duration)
    {
        if (duration.Sign == 0)
        {
            return relative;
        }
        var intrinsics = RuntimeIntrinsics.Current;
        if (relative.Kind == "ZonedDateTime")
        {
            return AddZonedDuration(relative, duration, intrinsics, 1, reject: false);
        }
        ValidateDurationRelativeDateTime(relative);
        var (days, time) = AddFixedCivilDateTime(relative, duration, 1, reject: false);
        if (days < -100_000_001 || days > 100_000_000)
        {
            throw new RangeError("Temporal relative duration is outside the supported range");
        }
        return CreatePlainDateTime((long)days, time, intrinsics);
    }

    private static void ValidateDurationRelativeDateTime(TemporalCalendarObject relative)
    {
        if (relative.Kind != "ZonedDateTime" && !ISODateTimeWithinLimits(
            ISODaysFromEpoch(new ISODate(relative.Year, relative.Month, relative.Day)), relative.Time.Nanoseconds))
        {
            throw new RangeError("Temporal relative date midnight is outside the date-time range");
        }
    }

    private static BigInteger RelativeEpoch(TemporalCalendarObject value)
        => new BigInteger(ISODaysFromEpoch(new ISODate(value.Year, value.Month, value.Day))) * NanosecondsPerDay
            + value.Time.Nanoseconds;

    private static BigInteger RelativeInstant(TemporalCalendarObject value)
        => value.Kind == "ZonedDateTime" ? value.EpochNanoseconds : RelativeEpoch(value);

    private static double TotalRelativeDuration(TemporalCalendarObject relative, TemporalDuration duration, int unit)
    {
        var target = AddRelativeDuration(relative, duration);
        var delta = RelativeInstant(target) - RelativeInstant(relative);
        if (relative.TimeZone?.IsNamed == true && unit <= DateTimeDayUnit)
        {
            return TotalNamedZoneDuration(relative, target, delta, (DateUnit)unit);
        }
        if (unit >= DateTimeDayUnit)
        {
            if (unit == DateTimeDayUnit && relative.Kind == "ZonedDateTime")
            {
                var anchor = relative.EpochNanoseconds + delta / NanosecondsPerDay * NanosecondsPerDay;
                ValidateZonedTimeRoundingDay(anchor, delta.Sign < 0 ? -1 : 1);
            }
            return DivideDuration(delta, unit == DateTimeDayUnit ? NanosecondsPerDay
                : TimeUnitLength((TimeUnit)(unit - DateTimeClockStart)));
        }
        if (delta.IsZero)
        {
            return 0d;
        }
        var date = new ISODate(relative.Year, relative.Month, relative.Day);
        var dateUnit = (DateUnit)unit;
        var days = ISODaysFromEpoch(date);
        var whole = DifferenceISODates(date, ISODateFromEpochDays(days + (long)(delta / NanosecondsPerDay)), dateUnit)
            .In(dateUnit);
        BigInteger At(long n) => new BigInteger(AddISODateDifference(date, default(ISODateDifference).At(dateUnit, n))
            - days) * NanosecondsPerDay;
        var lower = At(whole);
        var upper = At(whole + delta.Sign);
        if ((delta - upper).Sign == delta.Sign)
        {
            whole += delta.Sign;
            lower = upper;
            upper = At(whole + delta.Sign);
        }
        var interval = BigInteger.Abs(upper - lower);
        return DivideDuration(whole * interval + delta - lower, interval);
    }

    private static double TotalNamedZoneDuration(TemporalCalendarObject relative, TemporalCalendarObject target,
        BigInteger delta, DateUnit unit)
    {
        if (delta.IsZero)
        {
            return 0d;
        }
        var date = new ISODate(relative.Year, relative.Month, relative.Day);
        var days = ISODaysFromEpoch(date);
        var whole = DifferenceZonedDatePart(relative, date, target.EpochNanoseconds, unit).In(unit);
        BigInteger At(long n)
            => ZonedDateAnchor(relative, AddISODateDifference(date, default(ISODateDifference).At(unit, n)), days)
                - relative.EpochNanoseconds;
        var lower = At(whole);
        if (lower == delta)
        {
            return whole;
        }
        var upper = At(whole + delta.Sign);
        // Skipped dates can put two distinct date amounts at the same instant.
        while ((delta - upper).Sign == delta.Sign)
        {
            whole += delta.Sign;
            lower = upper;
            upper = At(whole + delta.Sign);
        }
        var interval = BigInteger.Abs(upper - lower);
        return DivideDuration(whole * interval + delta - lower, interval);
    }

    private static TemporalDuration RoundDuration(TemporalDuration duration, object? suppliedOptions)
    {
        if (suppliedOptions is null)
        {
            throw new TypeError("Temporal.Duration.round requires an argument");
        }
        var options = suppliedOptions is string ? null : GetTemporalOptions(suppliedOptions);
        var largestName = GetTemporalUnitOption(options, "largestUnit");
        var relative = ReadDurationRelativeTo(GetTemporalOption(options, "relativeTo"));
        var increment = (long)GetTemporalRoundingIncrement(options);
        var mode = GetTemporalRoundingMode(options, TemporalRoundingMode.HalfExpand);
        var smallestName = suppliedOptions as string ?? GetTemporalUnitOption(options, "smallestUnit");
        if (smallestName is null && largestName is null)
        {
            throw new RangeError("Temporal.Duration.round requires a rounding unit");
        }
        var smallest = smallestName is null ? DateTimeNanosecondUnit : ParseDateTimeDifferenceUnit(smallestName);
        var largest = largestName is null or "auto" ? System.Math.Min(smallest, LargestDurationField(duration))
            : ParseDateTimeDifferenceUnit(largestName);
        if (largest > smallest)
        {
            throw new RangeError("Temporal largestUnit is smaller than smallestUnit");
        }
        if (smallest <= DateTimeDayUnit && largest != smallest && increment != 1)
        {
            throw new RangeError("Temporal calendar increments require equal largest and smallest units");
        }
        if (relative is not null && (relative.Kind == "ZonedDateTime" || largest < DateTimeDayUnit
            || HasCalendarDuration(duration)))
        {
            if (relative.Kind == "ZonedDateTime" && duration.Sign == 0 && largest <= DateTimeDayUnit
                && smallest > DateTimeDayUnit && (smallest != DateTimeNanosecondUnit || increment != 1))
            {
                if (relative.TimeZone!.IsNamed)
                {
                    TemporalInstant.ValidateNanoseconds(ZonedDateAnchor(relative, ZonedEpochDays(relative) + 1,
                        ZonedEpochDays(relative)));
                }
                else
                {
                    ValidateZonedTimeRoundingDay(relative.EpochNanoseconds, 1);
                }
            }
            return DifferenceCivilDateTimes(relative, AddRelativeDuration(relative, duration),
                largest, smallest, increment, mode, since: false);
        }
        if (largest < DateTimeDayUnit || HasCalendarDuration(duration))
        {
            throw new RangeError("Rounding calendar units requires a relative date");
        }
        if (relative is not null && duration.Sign != 0)
        {
            ValidateDurationRelativeDateTime(relative);
        }
        long Length(int unit) => unit == DateTimeDayUnit ? NanosecondsPerDay
            : TimeUnitLength((TimeUnit)(unit - DateTimeClockStart));
        if (smallest > DateTimeDayUnit)
        {
            ValidateTimeRoundingIncrement(increment, (TimeUnit)(smallest - DateTimeClockStart), false);
        }
        var remainder = RoundTimeDuration(DurationNanoseconds(duration), new BigInteger(increment) * Length(smallest), mode);
        var fields = new double[10];
        for (var unit = largest; unit <= smallest; unit++)
        {
            var q = BigInteger.DivRem(remainder, Length(unit), out remainder);
            fields[unit] = Number.ConvertBigIntegerToDouble(q);
        }
        return new TemporalDuration(fields);
    }
}
