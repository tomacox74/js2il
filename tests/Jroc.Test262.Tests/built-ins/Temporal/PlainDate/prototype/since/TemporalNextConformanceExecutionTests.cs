using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDate.prototype.since;

public sealed class TemporalNextConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalNextConformanceExecutionTests() : base("built_ins.Temporal.PlainDate.prototype.since") { }

    [Fact(DisplayName = "argument-leap-second.js")]
    public Task Port_argument_leap_second() => ExecutionTestFromFile("argument-leap-second");

    [Fact(DisplayName = "argument-number.js")]
    public Task Port_argument_number() => ExecutionTestFromFile("argument-number");

    [Fact(DisplayName = "argument-propertybag-calendar-case-insensitive.js")]
    public Task Port_argument_propertybag_calendar_case_insensitive() => ExecutionTestFromFile("argument-propertybag-calendar-case-insensitive");

    [Fact(DisplayName = "argument-propertybag-calendar-invalid-iso-string.js")]
    public Task Port_argument_propertybag_calendar_invalid_iso_string() => ExecutionTestFromFile("argument-propertybag-calendar-invalid-iso-string");

    [Fact(DisplayName = "argument-propertybag-calendar-iso-string.js")]
    public Task Port_argument_propertybag_calendar_iso_string() => ExecutionTestFromFile("argument-propertybag-calendar-iso-string");

    [Fact(DisplayName = "argument-propertybag-calendar-leap-second.js")]
    public Task Port_argument_propertybag_calendar_leap_second() => ExecutionTestFromFile("argument-propertybag-calendar-leap-second");

    [Fact(DisplayName = "argument-propertybag-calendar-string.js")]
    public Task Port_argument_propertybag_calendar_string() => ExecutionTestFromFile("argument-propertybag-calendar-string");

    [Fact(DisplayName = "argument-propertybag-calendar-wrong-type.js")]
    public Task Port_argument_propertybag_calendar_wrong_type() => ExecutionTestFromFile("argument-propertybag-calendar-wrong-type");

    [Fact(DisplayName = "argument-propertybag-calendar-year-zero.js")]
    public Task Port_argument_propertybag_calendar_year_zero() => ExecutionTestFromFile("argument-propertybag-calendar-year-zero");

    [Fact(DisplayName = "argument-string-calendar-annotation-invalid-key.js")]
    public Task Port_argument_string_calendar_annotation_invalid_key() => ExecutionTestFromFile("argument-string-calendar-annotation-invalid-key");

    [Fact(DisplayName = "argument-string-calendar-annotation.js")]
    public Task Port_argument_string_calendar_annotation() => ExecutionTestFromFile("argument-string-calendar-annotation");

    [Fact(DisplayName = "argument-string-calendar-invalid-iso-string.js")]
    public Task Port_argument_string_calendar_invalid_iso_string() => ExecutionTestFromFile("argument-string-calendar-invalid-iso-string");

    [Fact(DisplayName = "argument-string-critical-unknown-annotation.js")]
    public Task Port_argument_string_critical_unknown_annotation() => ExecutionTestFromFile("argument-string-critical-unknown-annotation");

    [Fact(DisplayName = "argument-string-date-with-utc-offset.js")]
    public Task Port_argument_string_date_with_utc_offset() => ExecutionTestFromFile("argument-string-date-with-utc-offset");

    [Fact(DisplayName = "argument-string-invalid.js")]
    public Task Port_argument_string_invalid() => ExecutionTestFromFile("argument-string-invalid");

    [Fact(DisplayName = "argument-string-limits.js")]
    public Task Port_argument_string_limits() => ExecutionTestFromFile("argument-string-limits");

    [Fact(DisplayName = "argument-string-minus-sign.js")]
    public Task Port_argument_string_minus_sign() => ExecutionTestFromFile("argument-string-minus-sign");

    [Fact(DisplayName = "argument-string-multiple-calendar.js")]
    public Task Port_argument_string_multiple_calendar() => ExecutionTestFromFile("argument-string-multiple-calendar");

    [Fact(DisplayName = "argument-string-multiple-time-zone.js")]
    public Task Port_argument_string_multiple_time_zone() => ExecutionTestFromFile("argument-string-multiple-time-zone");

    [Fact(DisplayName = "argument-string-time-separators.js")]
    public Task Port_argument_string_time_separators() => ExecutionTestFromFile("argument-string-time-separators");

    [Fact(DisplayName = "argument-string-time-zone-annotation.js")]
    public Task Port_argument_string_time_zone_annotation() => ExecutionTestFromFile("argument-string-time-zone-annotation");

    [Fact(DisplayName = "argument-string-too-many-decimals.js")]
    public Task Port_argument_string_too_many_decimals() => ExecutionTestFromFile("argument-string-too-many-decimals");

    [Fact(DisplayName = "argument-string-unknown-annotation.js")]
    public Task Port_argument_string_unknown_annotation() => ExecutionTestFromFile("argument-string-unknown-annotation");

    [Fact(DisplayName = "argument-string-with-utc-designator.js")]
    public Task Port_argument_string_with_utc_designator() => ExecutionTestFromFile("argument-string-with-utc-designator");

    [Fact(DisplayName = "argument-wrong-type.js")]
    public Task Port_argument_wrong_type() => ExecutionTestFromFile("argument-wrong-type");

    [Fact(DisplayName = "argument-zoneddatetime-slots.js")]
    public Task Port_argument_zoneddatetime_slots() => ExecutionTestFromFile("argument-zoneddatetime-slots");

    [Fact(DisplayName = "basic-arithmetic.js")]
    public Task Port_basic_arithmetic() => ExecutionTestFromFile("basic-arithmetic");

    [Fact(DisplayName = "basic-conversions.js")]
    public Task Port_basic_conversions() => ExecutionTestFromFile("basic-conversions");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "blank-result.js")]
    public Task Port_blank_result() => ExecutionTestFromFile("blank-result");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "calendar-id-match.js")]
    public Task Port_calendar_id_match() => ExecutionTestFromFile("calendar-id-match");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "days-in-month.js")]
    public Task Port_days_in_month() => ExecutionTestFromFile("days-in-month");

    [Fact(DisplayName = "days-in-year.js")]
    public Task Port_days_in_year() => ExecutionTestFromFile("days-in-year");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "largestunit-default.js")]
    public Task Port_largestunit_default() => ExecutionTestFromFile("largestunit-default");

    [Fact(DisplayName = "largestunit-higher-units.js")]
    public Task Port_largestunit_higher_units() => ExecutionTestFromFile("largestunit-higher-units");

    [Fact(DisplayName = "largestunit-invalid-string.js")]
    public Task Port_largestunit_invalid_string() => ExecutionTestFromFile("largestunit-invalid-string");

    [Fact(DisplayName = "largestunit-plurals-accepted.js")]
    public Task Port_largestunit_plurals_accepted() => ExecutionTestFromFile("largestunit-plurals-accepted");

    [Fact(DisplayName = "largestunit-smallestunit-mismatch.js")]
    public Task Port_largestunit_smallestunit_mismatch() => ExecutionTestFromFile("largestunit-smallestunit-mismatch");

    [Fact(DisplayName = "largestunit-undefined.js")]
    public Task Port_largestunit_undefined() => ExecutionTestFromFile("largestunit-undefined");

    [Fact(DisplayName = "largestunit-wrong-type.js")]
    public Task Port_largestunit_wrong_type() => ExecutionTestFromFile("largestunit-wrong-type");

    [Fact(DisplayName = "largestunit.js")]
    public Task Port_largestunit() => ExecutionTestFromFile("largestunit");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "no-fractional-minutes-hours.js")]
    public Task Port_no_fractional_minutes_hours() => ExecutionTestFromFile("no-fractional-minutes-hours");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "round-cross-unit-boundary.js")]
    public Task Port_round_cross_unit_boundary() => ExecutionTestFromFile("round-cross-unit-boundary");

    [Fact(DisplayName = "rounding-relative.js")]
    public Task Port_rounding_relative() => ExecutionTestFromFile("rounding-relative");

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

    [Fact(DisplayName = "roundingincrement.js")]
    public Task Port_roundingincrement() => ExecutionTestFromFile("roundingincrement");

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

    [Fact(DisplayName = "smallestunit-higher-units.js")]
    public Task Port_smallestunit_higher_units() => ExecutionTestFromFile("smallestunit-higher-units");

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

    [Fact(DisplayName = "throws-with-time-units.js")]
    public Task Port_throws_with_time_units() => ExecutionTestFromFile("throws-with-time-units");

    [Fact(DisplayName = "weeks-months.js")]
    public Task Port_weeks_months() => ExecutionTestFromFile("weeks-months");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");

    [Fact(DisplayName = "argument-plaindatetime.js")]
    public Task Port_argument_plaindatetime() => ExecutionTestFromFile("argument-plaindatetime");
}
