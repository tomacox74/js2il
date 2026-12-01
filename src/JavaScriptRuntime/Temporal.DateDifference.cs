namespace JavaScriptRuntime;

public static partial class Temporal
{
    private enum DateUnit { Year, Month, Week, Day }

    private readonly record struct ISODateDifference(long Years, long Months, long Weeks, long Days)
    {
        internal ISODateDifference At(DateUnit unit, long value) => unit switch
        {
            DateUnit.Year => new(value, 0, 0, 0),
            DateUnit.Month => new(Years, value, 0, 0),
            DateUnit.Week => new(Years, Months, value, 0),
            _ => this with { Days = value },
        };

        internal long In(DateUnit unit) => unit switch
        {
            DateUnit.Year => Years,
            DateUnit.Month => Months,
            DateUnit.Week => Weeks + Days / 7,
            _ => Days,
        };
    }

    private static DateUnit ParseDateUnit(string unit) => unit switch
    {
        "year" or "years" => DateUnit.Year,
        "month" or "months" => DateUnit.Month,
        "week" or "weeks" => DateUnit.Week,
        "day" or "days" => DateUnit.Day,
        _ => throw new RangeError("Invalid Temporal date difference unit"),
    };

    private static TemporalDuration DifferencePlainDate(object? receiver, object? other, object? suppliedOptions, bool since)
    {
        var from = RequirePlainDate(receiver);
        var to = ToTemporalDate(other);
        var options = GetTemporalOptions(suppliedOptions);
        var largestName = GetTemporalUnitOption(options, "largestUnit");
        var increment = (long)GetTemporalRoundingIncrement(options);
        var mode = GetTemporalRoundingMode(options, TemporalRoundingMode.Trunc);
        var smallestName = GetTemporalUnitOption(options, "smallestUnit");
        // Unit-group and pair checks follow all four observable option reads.
        var smallest = smallestName is null ? DateUnit.Day : ParseDateUnit(smallestName);
        var largest = largestName is null or "auto" ? smallest : ParseDateUnit(largestName);
        if (largest > smallest)
        {
            throw new RangeError("Temporal largestUnit is smaller than smallestUnit");
        }

        var origin = new ISODate(from.Year, from.Month, from.Day);
        var destination = new ISODate(to.Year, to.Month, to.Day);
        var sign = to.EpochDays.CompareTo(from.EpochDays);
        var difference = DifferenceISODates(origin, destination, largest);
        if (sign != 0 && (smallest != DateUnit.Day || increment != 1))
        {
            difference = RoundISODateDifference(origin, to.EpochDays, difference, sign, since,
                largest, smallest, increment, mode);
        }

        var direction = since ? -1 : 1;
        var fields = new double[10];
        fields[0] = direction * difference.Years;
        fields[1] = direction * difference.Months;
        fields[2] = direction * difference.Weeks;
        fields[3] = direction * difference.Days;
        return new TemporalDuration(fields);
    }

    private static ISODateDifference DifferenceISODates(ISODate from, ISODate to, DateUnit largest)
    {
        var fromDays = ISODaysFromEpoch(from);
        var toDays = ISODaysFromEpoch(to);
        var sign = toDays.CompareTo(fromDays);
        if (sign == 0)
        {
            return default;
        }
        if (largest >= DateUnit.Week)
        {
            var days = toDays - fromDays;
            return largest == DateUnit.Week ? new(0, 0, days / 7, days % 7) : new(0, 0, 0, days);
        }

        bool Surpasses(int year, int month)
            => (year, month, from.Day).CompareTo((to.Year, to.Month, to.Day)) == sign;

        var years = largest == DateUnit.Year ? to.Year - from.Year : 0;
        if (years != 0 && Surpasses(from.Year + years, from.Month))
        {
            years -= sign;
        }
        var months = (to.Year - from.Year - years) * 12 + to.Month - from.Month;
        // Compare with the original day, even for an impossible date (e.g.
        // February 31). Constrain that day only when computing the remainder.
        if (months != 0 && Surpasses(to.Year, to.Month))
        {
            months -= sign;
        }
        var partial = new ISODateDifference(years, months, 0, 0);
        return partial with { Days = toDays - AddISODateDifference(from, partial) };
    }

    private static long AddISODateDifference(ISODate date, ISODateDifference difference)
    {
        var unbalancedMonth = date.Month - 1 + difference.Months;
        var yearOffset = unbalancedMonth < 0 ? (unbalancedMonth - 11) / 12 : unbalancedMonth / 12;
        var year = date.Year + difference.Years + yearOffset;
        if (year < -271821 || year > 275760)
        {
            throw new RangeError("Temporal date arithmetic is outside its valid range");
        }
        var month = (int)(unbalancedMonth - yearOffset * 12) + 1;
        var day = System.Math.Min(date.Day, ISODaysInMonth((int)year, month));
        return ISODaysFromEpoch(new ISODate((int)year, month, day)) + difference.Weeks * 7 + difference.Days;
    }

    private static ISODateDifference RoundISODateDifference(ISODate from, long destination, ISODateDifference difference,
        int sign, bool since, DateUnit largest, DateUnit smallest, long increment, TemporalRoundingMode mode)
    {
        var toward = difference.In(smallest) / increment * increment;
        var effectiveSign = since ? -sign : sign;
        ISODateDifference rounded;
        long roundedDestination;

        if (smallest == DateUnit.Day)
        {
            var remainder = System.Math.Abs(difference.Days - toward);
            var expand = ShouldRoundAwayFromZero(effectiveSign, toward / increment % 2 == 0, remainder, increment, mode);
            if (!expand)
            {
                return difference.At(smallest, toward);
            }
            rounded = difference.At(smallest, toward + increment * sign);
            roundedDestination = destination + rounded.Days - difference.Days;
        }
        else
        {
            long Anchor(long units)
            {
                var day = AddISODateDifference(from, difference.At(smallest, units));
                if (day is < -100_000_001 or > 100_000_000)
                {
                    throw new RangeError("Temporal rounding anchor is outside the valid date range");
                }
                return day;
            }

            var away = toward + increment * sign;
            var start = Anchor(toward);
            var end = Anchor(away);
            // Constraining a month-end can put the destination past the
            // nominal calendar increment; adjust the window if necessary.
            if ((destination - end) * sign > 0)
            {
                toward = away;
                away += increment * sign;
                start = end;
                end = Anchor(away);
            }
            var remainder = System.Math.Abs(destination - start);
            var interval = System.Math.Abs(end - start);
            var expand = remainder == interval
                || ShouldRoundAwayFromZero(effectiveSign, toward / increment % 2 == 0, remainder, interval, mode);
            if (!expand)
            {
                return difference.At(smallest, toward);
            }
            rounded = difference.At(smallest, away);
            roundedDestination = end;
        }

        // Calendar rounding can carry a smaller unit across a larger unit
        // boundary (e.g. 1 year 12 months => 2 years).
        for (var unit = smallest - 1; unit >= largest; unit--)
        {
            if (unit == DateUnit.Week && largest != DateUnit.Week)
            {
                continue;
            }
            var next = rounded.At(unit, rounded.In(unit) + sign);
            if ((roundedDestination - AddISODateDifference(from, next)) * sign < 0)
            {
                break;
            }
            rounded = next;
        }
        return rounded;
    }
}
