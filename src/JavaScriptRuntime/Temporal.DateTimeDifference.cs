using System.Numerics;

namespace JavaScriptRuntime;

public static partial class Temporal
{
    private const int DateTimeDayUnit = (int)DateUnit.Day;
    private const int DateTimeClockStart = DateTimeDayUnit + 1;
    private const int DateTimeNanosecondUnit = DateTimeClockStart + (int)TimeUnit.Nanosecond;

    private static int ParseDateTimeDifferenceUnit(string unit)
        => unit is "year" or "years" or "month" or "months" or "week" or "weeks" or "day" or "days"
            ? (int)ParseDateUnit(unit)
            : DateTimeClockStart + (int)GetTimeUnit(unit, true);

    private static TemporalDuration DifferencePlainDateTime(TemporalCalendarObject from, object? other,
        object? suppliedOptions, RuntimeIntrinsics intrinsics, bool since)
        => DifferenceCivilDateTimes(from, ToTemporalDateTime(other, null, intrinsics), suppliedOptions, since);

    private static TemporalDuration DifferenceCivilDateTimes(TemporalCalendarObject from, TemporalCalendarObject to,
        object? suppliedOptions, bool since)
    {
        var zoned = from.Kind == "ZonedDateTime";
        var (largestName, increment, mode, smallestName) = ReadTemporalDifferenceOptions(suppliedOptions);
        var smallest = smallestName is null ? DateTimeNanosecondUnit : ParseDateTimeDifferenceUnit(smallestName);
        var largest = largestName is null or "auto" ? System.Math.Min(zoned ? DateTimeClockStart : DateTimeDayUnit, smallest)
            : ParseDateTimeDifferenceUnit(largestName);
        return DifferenceCivilDateTimes(from, to, largest, smallest, increment, mode, since);
    }

    private static ISODateDifference DifferenceZonedDatePart(TemporalCalendarObject from, ISODate originDate,
        BigInteger targetEpoch, DateUnit largest)
    {
        var sign = (targetEpoch - from.EpochNanoseconds).Sign;
        if (sign == 0)
        {
            return default;
        }
        var zone = from.TimeZone!;
        var originDays = ISODaysFromEpoch(originDate);
        var (days, _) = SplitEpochAtOffset(targetEpoch, zone.OffsetAt(targetEpoch));
        // A date part must not leave a time remainder with the opposite sign.
        // On a transition, wall-clock ordering alone cannot decide this.
        while ((days - originDays) * sign > 0)
        {
            var anchor = zone.ResolveLocal(new BigInteger(days) * NanosecondsPerDay + from.Time.Nanoseconds);
            if ((targetEpoch - anchor).Sign != -sign)
            {
                return DifferenceISODates(originDate, ISODateFromEpochDays(days), largest);
            }
            days -= sign;
        }
        return default;
    }

    private static BigInteger ZonedDateAnchor(TemporalCalendarObject from, long days, long originDays)
        => days == originDays ? from.EpochNanoseconds
            : from.TimeZone!.ResolveLocal(new BigInteger(days) * NanosecondsPerDay + from.Time.Nanoseconds);

    private static TemporalDuration DifferenceCivilDateTimes(TemporalCalendarObject from, TemporalCalendarObject to,
        int largest, int smallest, long increment, TemporalRoundingMode mode, bool since)
    {
        var zoned = from.Kind == "ZonedDateTime";
        var named = from.TimeZone?.IsNamed == true;
        if (largest > smallest)
        {
            throw new RangeError("Temporal largestUnit is smaller than smallestUnit");
        }
        if (smallest >= DateTimeClockStart)
        {
            ValidateTimeRoundingIncrement(increment, (TimeUnit)(smallest - DateTimeClockStart), false);
        }
        if (zoned && largest <= DateTimeDayUnit && !SameTimeZone(from, to))
        {
            throw new RangeError("Temporal.ZonedDateTime calendar differences require matching time zones");
        }

        var originDate = new ISODate(from.Year, from.Month, from.Day);
        var originDays = ISODaysFromEpoch(originDate);
        var destinationDays = ISODaysFromEpoch(new ISODate(to.Year, to.Month, to.Day));
        var clockDelta = to.Time.Nanoseconds - from.Time.Nanoseconds;
        var difference = zoned ? to.EpochNanoseconds - from.EpochNanoseconds
            : new BigInteger(destinationDays - originDays) * NanosecondsPerDay + clockDelta;
        var sign = difference.Sign;
        var direction = since ? -1 : 1;
        var fields = new double[10];
        if (sign == 0)
        {
            return new TemporalDuration(fields);
        }
        if (!zoned && largest == DateTimeDayUnit && smallest == DateTimeDayUnit)
        {
            var rounded = RoundTimeDuration(direction * difference, new BigInteger(increment) * NanosecondsPerDay, mode);
            fields[DateTimeDayUnit] = Number.ConvertBigIntegerToDouble(rounded / NanosecondsPerDay);
            return new TemporalDuration(fields);
        }

        ISODateDifference DatePart(BigInteger delta)
            => named ? DifferenceZonedDatePart(from, originDate, from.EpochNanoseconds + delta, (DateUnit)largest)
                : DifferenceISODates(originDate, ISODateFromEpochDays(originDays + (long)(delta / NanosecondsPerDay)),
                    (DateUnit)largest);
        BigInteger At(long days)
            => named ? ZonedDateAnchor(from, days, originDays) - from.EpochNanoseconds
                : new BigInteger(days - originDays) * NanosecondsPerDay;
        BigInteger Anchor(ISODateDifference part) => At(AddISODateDifference(originDate, part));
        BigInteger RoundingAnchor(ISODateDifference part)
        {
            var days = AddISODateDifference(originDate, part);
            if (!ISODateTimeWithinLimits(days, from.Time.Nanoseconds))
            {
                throw new RangeError("Temporal rounding anchor is outside the valid date-time range");
            }
            var delta = At(days);
            if (zoned)
            {
                TemporalInstant.ValidateNanoseconds(from.EpochNanoseconds + delta);
            }
            return delta;
        }

        var datePart = largest <= DateTimeDayUnit ? DatePart(difference) : default;
        if (smallest <= DateTimeDayUnit)
        {
            var unit = (DateUnit)smallest;
            var toward = datePart.In(unit) / increment * increment;
            var lower = datePart.At(unit, toward);
            var lowerAnchor = RoundingAnchor(lower);
            if (unit != DateUnit.Day || difference != lowerAnchor)
            {
                var upper = datePart.At(unit, toward + increment * sign);
                var upperAnchor = unit == DateUnit.Day && !zoned ? Anchor(upper) : RoundingAnchor(upper);
                if ((difference - upperAnchor).Sign == sign)
                {
                    toward += increment * sign;
                    lower = upper;
                    lowerAnchor = upperAnchor;
                    upper = datePart.At(unit, toward + increment * sign);
                    upperAnchor = unit == DateUnit.Day && !zoned ? Anchor(upper) : RoundingAnchor(upper);
                }
                if (difference == upperAnchor || ShouldRoundAwayFromZero(sign * direction, toward / increment % 2 == 0,
                    BigInteger.Abs(difference - lowerAnchor), BigInteger.Abs(upperAnchor - lowerAnchor), mode))
                {
                    lower = upper;
                    lowerAnchor = upperAnchor;
                }
            }
            if (!ISODateTimeWithinLimits(AddISODateDifference(originDate, lower), from.Time.Nanoseconds))
            {
                throw new RangeError("Rounded Temporal date-time is outside its valid range");
            }
            datePart = lower;
            for (var larger = unit - 1; larger >= (DateUnit)largest; larger--)
            {
                if (larger == DateUnit.Week && largest != (int)DateUnit.Week)
                {
                    continue;
                }
                var previous = larger == DateUnit.Week ? datePart.Weeks : datePart.In(larger);
                var next = datePart.At(larger, previous + sign);
                if ((lowerAnchor - Anchor(next)).Sign == -sign)
                {
                    break;
                }
                datePart = next;
            }
            difference = Anchor(datePart);
        }
        else
        {
            var quantum = increment * TimeUnitLength((TimeUnit)(smallest - DateTimeClockStart));
            // Zoned rounding treats the calendar part and the clock remainder separately.
            var anchor = zoned && largest <= DateTimeDayUnit ? Anchor(datePart) : BigInteger.Zero;
            if (zoned && largest <= DateTimeDayUnit && (smallest != DateTimeNanosecondUnit || increment != 1))
            {
                if (named)
                {
                    var next = datePart with { Days = datePart.Days + sign };
                    _ = RoundingAnchor(next);
                }
                else
                {
                    ValidateZonedTimeRoundingDay(from.EpochNanoseconds + anchor, sign);
                }
            }
            difference = anchor + direction * RoundTimeDuration(direction * (difference - anchor), quantum, mode);
            if (largest <= DateTimeDayUnit)
            {
                datePart = DatePart(difference);
            }
        }

        if (largest <= DateTimeDayUnit)
        {
            fields[0] = direction * datePart.Years;
            fields[1] = direction * datePart.Months;
            fields[2] = direction * datePart.Weeks;
            fields[3] = direction * datePart.Days;
            difference -= Anchor(datePart);
        }
        for (var unit = System.Math.Max(largest, DateTimeClockStart); unit <= smallest; unit++)
        {
            var size = TimeUnitLength((TimeUnit)(unit - DateTimeClockStart));
            var quotient = BigInteger.DivRem(difference, size, out difference);
            fields[unit] = quotient.IsZero ? 0d : direction * Number.ConvertBigIntegerToDouble(quotient);
        }
        return new TemporalDuration(fields);
    }
}
