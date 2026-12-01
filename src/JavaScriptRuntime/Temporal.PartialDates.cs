using System.Globalization;
using System.Text.RegularExpressions;

namespace JavaScriptRuntime;

public static partial class Temporal
{
    private const string YearMonthKind = "PlainYearMonth";
    private const string MonthDayKind = "PlainMonthDay";
    private const int MonthDayReferenceYear = 1972;

    [GeneratedRegex(@"\A(?<year>[+-][0-9]{6}|[0-9]{4})-?(?<month>[0-9]{2})\z", TemporalRegexOptions)]
    private static partial Regex YearMonthStringPattern();

    [GeneratedRegex(@"\A(?:--)?(?<month>[0-9]{2})-?(?<day>[0-9]{2})\z", TemporalRegexOptions)]
    private static partial Regex MonthDayStringPattern();

    private static ISODate ParsePartialDate(string text, bool yearMonth)
    {
        var bracket = text.IndexOf('[');
        var core = bracket < 0 ? text : text[..bracket];
        var shortForm = (yearMonth ? YearMonthStringPattern() : MonthDayStringPattern()).Match(core);
        if (shortForm.Success)
        {
            var annotations = bracket < 0 ? default : ParseISOAnnotations(text[bracket..]);
            // Bracketed zones are syntactically valid but do not change
            // which calendar date is selected. Bare offsets need a clock.
            ValidateCalendarIdentifier(annotations.Calendar);
            var month = shortForm.Groups["month"].Value;
            var date = yearMonth
                ? $"{shortForm.Groups["year"].Value}-{month}-01"
                : $"1972-{month}-{shortForm.Groups["day"].Value}";
            return ParseISODate(date);
        }
        var parsed = ParseISODateTime(text, allowDateOnly: true);
        var fullDate = ValidateParsedDateTime(parsed, allowUtc: false);
        ValidateCalendarIdentifier(parsed.Annotations.Calendar);
        return fullDate;
    }

    private static TemporalCalendarObject CreatePartialDate(string kind, ISODate date, RuntimeIntrinsics intrinsics)
    {
        if (kind == YearMonthKind && !ISOYearMonthWithinLimits(date.Year, date.Month))
        {
            throw new RangeError("Temporal.PlainYearMonth is outside its valid range");
        }
        var result = new TemporalCalendarObject(kind, date.Year, date.Month, date.Day, 0, default, null, 0);
        PrototypeChain.SetPrototype(result, GetCalendarObjectPrototype(intrinsics, kind));
        return result;
    }

    private static TemporalCalendarObject ToTemporalPartialDate(object? item, object? options, string kind, RuntimeIntrinsics intrinsics)
    {
        var yearMonth = kind == YearMonthKind;
        if (item is TemporalCalendarObject sameKind && sameKind.Kind == kind)
        {
            GetRejectOverflow(GetTemporalOptions(options));
            return CreatePartialDate(kind, new ISODate(sameKind.Year, sameKind.Month, sameKind.Day), intrinsics);
        }
        if (item is string text)
        {
            var parsed = ParsePartialDate(text, yearMonth);
            GetRejectOverflow(GetTemporalOptions(options));
            return CreatePartialDate(kind, yearMonth ? parsed with { Day = 1 } : parsed with { Year = MonthDayReferenceYear }, intrinsics);
        }
        if (TypeUtilities.IsPrimitive(item))
        {
            throw new TypeError("Temporal." + kind + " requires a string or an object");
        }
        if (item is not ITemporalCalendarRecord && ObjectRuntime.GetItem(item!, "calendar") is object calendar)
        {
            ToCalendarIdentifier(calendar);
        }
        var fields = ReadPartialDateFields(item!, yearMonth);
        return ResolvePartialDate(kind, fields, GetRejectOverflow(GetTemporalOptions(options)), intrinsics);
    }

    private readonly record struct PartialDateFields(double? Year, double? Month, string? MonthCode, double? Day);

    private static PartialDateFields ReadPartialDateFields(object item, bool yearMonth)
    {
        var day = yearMonth ? null : ReadDateNumber(item, "day");
        var month = ReadDateNumber(item, "month");
        var monthCode = ReadTemporalMonthCode(item);
        var year = ReadDateNumber(item, "year");
        return new(year, month, monthCode, day);
    }

    private static TemporalCalendarObject ResolvePartialDate(string kind, PartialDateFields fields, bool reject,
        RuntimeIntrinsics intrinsics)
    {
        var date = kind == YearMonthKind
            ? RegulateISODate(fields.Year, fields.Month, fields.MonthCode, 1, reject)
            // The input year is used only for leap-day regulation. Reducing
            // modulo the 400-year Gregorian cycle avoids narrowing large JS numbers.
            : RegulateISODate(fields.Year is double year ? year % 400 : MonthDayReferenceYear,
                fields.Month, fields.MonthCode, fields.Day, reject) with { Year = MonthDayReferenceYear };
        return CreatePartialDate(kind, date, intrinsics);
    }

    private static int ComparePartialDates(TemporalCalendarObject first, TemporalCalendarObject second)
        => (first.Year, first.Month, first.Day).CompareTo((second.Year, second.Month, second.Day));

    private static void RejectCalendarAndTimeZone(object item)
    {
        if (item is ITemporalCalendarRecord || item is TemporalPlainTime
            || ObjectRuntime.GetItem(item, "calendar") is not null || ObjectRuntime.GetItem(item, "timeZone") is not null)
        {
            throw new TypeError("Temporal partial fields cannot supply a calendar or time zone");
        }
    }

    private static TemporalCalendarObject WithPartialDate(TemporalCalendarObject value, object? item, object? options,
        RuntimeIntrinsics intrinsics)
    {
        if (TypeUtilities.IsPrimitive(item))
        {
            throw new TypeError("Temporal partial fields must be an object");
        }
        RejectCalendarAndTimeZone(item!);
        var fields = ReadPartialDateFields(item!, value.Kind == YearMonthKind);
        if (fields == default)
        {
            throw new TypeError("At least one Temporal date field is required");
        }
        var reject = GetRejectOverflow(GetTemporalOptions(options));
        return ResolvePartialDate(value.Kind, fields with
        {
            Year = fields.Year ?? value.Year,
            Month = fields.Month ?? (fields.MonthCode is null ? value.Month : null),
            Day = fields.Day ?? value.Day,
        }, reject, intrinsics);
    }

    private static TemporalPlainDate PartialDateToPlainDate(TemporalCalendarObject value, object? item)
    {
        if (TypeUtilities.IsPrimitive(item))
        {
            throw new TypeError("Temporal.toPlainDate requires an object");
        }
        return value.Kind == YearMonthKind
            ? RegulateDate(value.Year, value.Month, null, ReadDateNumber(item!, "day"), false)
            : RegulateDate(ReadDateNumber(item!, "year"), value.Month, null, value.Day, false);
    }

    private static TemporalCalendarObject AddPlainYearMonth(TemporalCalendarObject value, object? item, object? options,
        RuntimeIntrinsics intrinsics, bool subtract)
    {
        var duration = ToTemporalDuration(item);
        GetRejectOverflow(GetTemporalOptions(options));
        var direction = subtract ? -1 : 1;
        var firstDay = new ISODate(value.Year, value.Month, 1);
        ValidatePlainDate(firstDay.Year, firstDay.Month, 1);
        if (duration.Fields.AsSpan(2).ContainsAnyExcept(0d))
        {
            throw new RangeError("Temporal.PlainYearMonth arithmetic only accepts years and months");
        }
        var reference = firstDay;
        if (duration.Sign * direction < 0)
        {
            // The final representable month ends beyond the date limit.
            // Use its civil end as a calculation anchor, not a Temporal date:
            // a move backwards can still land on a representable date.
            reference = reference with { Day = ISODaysInMonth(value.Year, value.Month) };
        }
        // Move whole ISO months from the start/end anchor. For ISO the
        // overflow option is validated but cannot alter the resulting month.
        var days = AddISOCivilDuration(reference, duration, direction, 0, reject: false);
        if (days < -100_000_001 || days > 100_000_000)
        {
            throw new RangeError("Temporal.PlainYearMonth arithmetic is outside the valid date range");
        }
        return CreatePartialDate(YearMonthKind, ISODateFromEpochDays((long)days) with { Day = 1 }, intrinsics);
    }

    private static TemporalDuration DifferencePlainYearMonth(TemporalCalendarObject from, object? other,
        object? suppliedOptions, RuntimeIntrinsics intrinsics, bool since)
    {
        var to = ToTemporalPartialDate(other, null, YearMonthKind, intrinsics);
        var options = GetTemporalOptions(suppliedOptions);
        var largestName = GetTemporalUnitOption(options, "largestUnit");
        var increment = (long)GetTemporalRoundingIncrement(options);
        var mode = GetTemporalRoundingMode(options, TemporalRoundingMode.Trunc);
        var smallestName = GetTemporalUnitOption(options, "smallestUnit");
        var largest = largestName is null or "auto" ? DateUnit.Year : ParseDateUnit(largestName);
        var smallest = smallestName is null ? DateUnit.Month : ParseDateUnit(smallestName);
        if (smallest > DateUnit.Month || largest > smallest)
        {
            throw new RangeError("Invalid Temporal.PlainYearMonth difference units");
        }
        var fields = new double[10];
        if (ComparePartialDates(from, to) != 0)
        {
            var start = new ISODate(from.Year, from.Month, 1);
            var end = new ISODate(to.Year, to.Month, 1);
            var startDay = ValidatePlainDate(start.Year, start.Month, start.Day);
            var endDay = ValidatePlainDate(end.Year, end.Month, end.Day);
            var sign = endDay.CompareTo(startDay);
            var result = DifferenceISODates(start, end, largest);
            if (sign != 0 && (smallest != DateUnit.Month || increment != 1))
            {
                result = RoundISODateDifference(start, endDay, result, sign, since, largest, smallest, increment, mode);
            }
            var direction = since ? -1 : 1;
            fields[0] = direction * result.Years;
            fields[1] = direction * result.Months;
        }
        return new TemporalDuration(fields);
    }
}
