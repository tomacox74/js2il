using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.until;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.until") { }

    [Fact(DisplayName = "argument-casting.js")]
    public Task Port_argument_casting() => ExecutionTestFromFile("argument-casting");

    [Fact(DisplayName = "argument-number.js")]
    public Task Port_argument_number() => ExecutionTestFromFile("argument-number");

    [Fact(DisplayName = "argument-string-limits.js")]
    public Task Port_argument_string_limits() => ExecutionTestFromFile("argument-string-limits");

    [Fact(DisplayName = "argument-string.js")]
    public Task Port_argument_string() => ExecutionTestFromFile("argument-string");

    [Fact(DisplayName = "argument-wrong-type.js")]
    public Task Port_argument_wrong_type() => ExecutionTestFromFile("argument-wrong-type");

    [Fact(DisplayName = "arguments-missing-throws.js")]
    public Task Port_arguments_missing_throws() => ExecutionTestFromFile("arguments-missing-throws");

    [Fact(DisplayName = "blank-result.js")]
    public Task Port_blank_result() => ExecutionTestFromFile("blank-result");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "largestunit-auto.js")]
    public Task Port_largestunit_auto() => ExecutionTestFromFile("largestunit-auto");

    [Fact(DisplayName = "largestunit-disallowed-units.js")]
    public Task Port_largestunit_disallowed_units() => ExecutionTestFromFile("largestunit-disallowed-units");

    [Fact(DisplayName = "largestunit-invalid-string.js")]
    public Task Port_largestunit_invalid_string() => ExecutionTestFromFile("largestunit-invalid-string");

    [Fact(DisplayName = "largestunit-months.js")]
    public Task Port_largestunit_months() => ExecutionTestFromFile("largestunit-months");

    [Fact(DisplayName = "largestunit-plurals-accepted.js")]
    public Task Port_largestunit_plurals_accepted() => ExecutionTestFromFile("largestunit-plurals-accepted");

    [Fact(DisplayName = "largestunit-smallestunit-mismatch.js")]
    public Task Port_largestunit_smallestunit_mismatch() => ExecutionTestFromFile("largestunit-smallestunit-mismatch");

    [Fact(DisplayName = "largestunit-undefined.js")]
    public Task Port_largestunit_undefined() => ExecutionTestFromFile("largestunit-undefined");

    [Fact(DisplayName = "largestunit-wrong-type.js")]
    public Task Port_largestunit_wrong_type() => ExecutionTestFromFile("largestunit-wrong-type");

    [Fact(DisplayName = "largestunit-years.js")]
    public Task Port_largestunit_years() => ExecutionTestFromFile("largestunit-years");

    [Fact(DisplayName = "no-fractional-minutes-hours.js")]
    public Task Port_no_fractional_minutes_hours() => ExecutionTestFromFile("no-fractional-minutes-hours");

    [Fact(DisplayName = "options-invalid.js")]
    public Task Port_options_invalid() => ExecutionTestFromFile("options-invalid");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-undefined.js")]
    public Task Port_options_undefined() => ExecutionTestFromFile("options-undefined");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "round-cross-unit-boundary.js")]
    public Task Port_round_cross_unit_boundary() => ExecutionTestFromFile("round-cross-unit-boundary");

    [Fact(DisplayName = "roundingincrement-as-expected.js")]
    public Task Port_roundingincrement_as_expected() => ExecutionTestFromFile("roundingincrement-as-expected");

    [Fact(DisplayName = "roundingincrement-nan.js")]
    public Task Port_roundingincrement_nan() => ExecutionTestFromFile("roundingincrement-nan");

    [Fact(DisplayName = "roundingincrement-non-integer.js")]
    public Task Port_roundingincrement_non_integer() => ExecutionTestFromFile("roundingincrement-non-integer");

    [Fact(DisplayName = "roundingincrement-out-of-range.js")]
    public Task Port_roundingincrement_out_of_range() => ExecutionTestFromFile("roundingincrement-out-of-range");

    [Fact(DisplayName = "roundingincrement-undefined.js")]
    public Task Port_roundingincrement_undefined() => ExecutionTestFromFile("roundingincrement-undefined");

    [Fact(DisplayName = "roundingincrement-wrong-type.js")]
    public Task Port_roundingincrement_wrong_type() => ExecutionTestFromFile("roundingincrement-wrong-type");

    [Fact(DisplayName = "roundingmode-ceil.js")]
    public Task Port_roundingmode_ceil() => ExecutionTestFromFile("roundingmode-ceil");

    [Fact(DisplayName = "roundingmode-expand.js")]
    public Task Port_roundingmode_expand() => ExecutionTestFromFile("roundingmode-expand");

    [Fact(DisplayName = "roundingmode-floor.js")]
    public Task Port_roundingmode_floor() => ExecutionTestFromFile("roundingmode-floor");

    [Fact(DisplayName = "roundingmode-halfCeil.js")]
    public Task Port_roundingmode_halfCeil() => ExecutionTestFromFile("roundingmode-halfCeil");

    [Fact(DisplayName = "roundingmode-halfEven.js")]
    public Task Port_roundingmode_halfEven() => ExecutionTestFromFile("roundingmode-halfEven");

    [Fact(DisplayName = "roundingmode-halfExpand.js")]
    public Task Port_roundingmode_halfExpand() => ExecutionTestFromFile("roundingmode-halfExpand");

    [Fact(DisplayName = "roundingmode-halfFloor.js")]
    public Task Port_roundingmode_halfFloor() => ExecutionTestFromFile("roundingmode-halfFloor");

    [Fact(DisplayName = "roundingmode-halfTrunc.js")]
    public Task Port_roundingmode_halfTrunc() => ExecutionTestFromFile("roundingmode-halfTrunc");

    [Fact(DisplayName = "roundingmode-invalid-string.js")]
    public Task Port_roundingmode_invalid_string() => ExecutionTestFromFile("roundingmode-invalid-string");

    [Fact(DisplayName = "roundingmode-trunc.js")]
    public Task Port_roundingmode_trunc() => ExecutionTestFromFile("roundingmode-trunc");

    [Fact(DisplayName = "roundingmode-undefined.js")]
    public Task Port_roundingmode_undefined() => ExecutionTestFromFile("roundingmode-undefined");

    [Fact(DisplayName = "roundingmode-wrong-type.js")]
    public Task Port_roundingmode_wrong_type() => ExecutionTestFromFile("roundingmode-wrong-type");

    [Fact(DisplayName = "smallestunit-invalid-string.js")]
    public Task Port_smallestunit_invalid_string() => ExecutionTestFromFile("smallestunit-invalid-string");

    [Fact(DisplayName = "smallestunit-plurals-accepted.js")]
    public Task Port_smallestunit_plurals_accepted() => ExecutionTestFromFile("smallestunit-plurals-accepted");

    [Fact(DisplayName = "smallestunit-undefined.js")]
    public Task Port_smallestunit_undefined() => ExecutionTestFromFile("smallestunit-undefined");

    [Fact(DisplayName = "smallestunit-wrong-type.js")]
    public Task Port_smallestunit_wrong_type() => ExecutionTestFromFile("smallestunit-wrong-type");

    [Fact(DisplayName = "throws-if-rounded-date-outside-valid-iso-range.js")]
    public Task Port_throws_if_rounded_date_outside_valid_iso_range() => ExecutionTestFromFile("throws-if-rounded-date-outside-valid-iso-range");

    [Fact(DisplayName = "throws-if-year-outside-valid-iso-range.js")]
    public Task Port_throws_if_year_outside_valid_iso_range() => ExecutionTestFromFile("throws-if-year-outside-valid-iso-range");
}
