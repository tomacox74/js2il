using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.prototype.round;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Duration.prototype.round") { }

    [Fact(DisplayName = "balances-up-to-next-unit-after-rounding.js")]
    public Task Port_balances_up_to_next_unit_after_rounding() => ExecutionTestFromFile("balances-up-to-next-unit-after-rounding");

    [Fact(DisplayName = "balances-up-to-weeks.js")]
    public Task Port_balances_up_to_weeks() => ExecutionTestFromFile("balances-up-to-weeks");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "case-where-relativeto-affects-rounding-mode-half-even.js")]
    public Task Port_case_where_relativeto_affects_rounding_mode_half_even() => ExecutionTestFromFile("case-where-relativeto-affects-rounding-mode-half-even");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "next-day-out-of-range.js")]
    public Task Port_next_day_out_of_range() => ExecutionTestFromFile("next-day-out-of-range");

    [Fact(DisplayName = "relativeto-balances-up-differently-depending-on-relative-date.js")]
    public Task Port_relativeto_balances_up_differently_depending_on_relative_date() => ExecutionTestFromFile("relativeto-balances-up-differently-depending-on-relative-date");

    [Fact(DisplayName = "relativeto-casts-relative-date-to-plain-date.js")]
    public Task Port_relativeto_casts_relative_date_to_plain_date() => ExecutionTestFromFile("relativeto-casts-relative-date-to-plain-date");

    [Fact(DisplayName = "relativeto-date-limits.js")]
    public Task Port_relativeto_date_limits() => ExecutionTestFromFile("relativeto-date-limits");

    [Fact(DisplayName = "relativeto-days-24-hours-relative-to-plain-date.js")]
    public Task Port_relativeto_days_24_hours_relative_to_plain_date() => ExecutionTestFromFile("relativeto-days-24-hours-relative-to-plain-date");

    [Fact(DisplayName = "relativeto-days-24-hours-relative-to-zoned-date-time.js")]
    public Task Port_relativeto_days_24_hours_relative_to_zoned_date_time() => ExecutionTestFromFile("relativeto-days-24-hours-relative-to-zoned-date-time");

    [Fact(DisplayName = "relativeto-duration-out-of-range-added-to-relative-date.js")]
    public Task Port_relativeto_duration_out_of_range_added_to_relative_date() => ExecutionTestFromFile("relativeto-duration-out-of-range-added-to-relative-date");

    [Fact(DisplayName = "relativeto-ignores-incorrect-properties.js")]
    public Task Port_relativeto_ignores_incorrect_properties() => ExecutionTestFromFile("relativeto-ignores-incorrect-properties");

    [Fact(DisplayName = "relativeto-infinity-throws-rangeerror.js")]
    public Task Port_relativeto_infinity_throws_rangeerror() => ExecutionTestFromFile("relativeto-infinity-throws-rangeerror");

    [Fact(DisplayName = "relativeto-largestunit-smallestunit-combinations.js")]
    public Task Port_relativeto_largestunit_smallestunit_combinations() => ExecutionTestFromFile("relativeto-largestunit-smallestunit-combinations");

    [Fact(DisplayName = "relativeto-leap-second.js")]
    public Task Port_relativeto_leap_second() => ExecutionTestFromFile("relativeto-leap-second");

    [Fact(DisplayName = "relativeto-no-fractional-minutes-hours.js")]
    public Task Port_relativeto_no_fractional_minutes_hours() => ExecutionTestFromFile("relativeto-no-fractional-minutes-hours");

    [Fact(DisplayName = "relativeto-not-required-to-round-non-calendar-units.js")]
    public Task Port_relativeto_not_required_to_round_non_calendar_units() => ExecutionTestFromFile("relativeto-not-required-to-round-non-calendar-units");

    [Fact(DisplayName = "relativeto-number.js")]
    public Task Port_relativeto_number() => ExecutionTestFromFile("relativeto-number");

    [Fact(DisplayName = "relativeto-propertybag-calendar-wrong-type.js")]
    public Task Port_relativeto_propertybag_calendar_wrong_type() => ExecutionTestFromFile("relativeto-propertybag-calendar-wrong-type");

    [Fact(DisplayName = "relativeto-propertybag-invalid-offset-string.js")]
    public Task Port_relativeto_propertybag_invalid_offset_string() => ExecutionTestFromFile("relativeto-propertybag-invalid-offset-string");

    [Fact(DisplayName = "relativeto-propertybag-no-time-units.js")]
    public Task Port_relativeto_propertybag_no_time_units() => ExecutionTestFromFile("relativeto-propertybag-no-time-units");

    [Fact(DisplayName = "relativeto-propertybag-optional-properties.js")]
    public Task Port_relativeto_propertybag_optional_properties() => ExecutionTestFromFile("relativeto-propertybag-optional-properties");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string-datetime.js")]
    public Task Port_relativeto_propertybag_timezone_string_datetime() => ExecutionTestFromFile("relativeto-propertybag-timezone-string-datetime");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string-leap-second.js")]
    public Task Port_relativeto_propertybag_timezone_string_leap_second() => ExecutionTestFromFile("relativeto-propertybag-timezone-string-leap-second");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string-year-zero.js")]
    public Task Port_relativeto_propertybag_timezone_string_year_zero() => ExecutionTestFromFile("relativeto-propertybag-timezone-string-year-zero");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string.js")]
    public Task Port_relativeto_propertybag_timezone_string() => ExecutionTestFromFile("relativeto-propertybag-timezone-string");

    [Fact(DisplayName = "relativeto-propertybag-timezone-wrong-type.js")]
    public Task Port_relativeto_propertybag_timezone_wrong_type() => ExecutionTestFromFile("relativeto-propertybag-timezone-wrong-type");

    [Fact(DisplayName = "relativeto-required-for-rounding-durations-with-calendar-units.js")]
    public Task Port_relativeto_required_for_rounding_durations_with_calendar_units() => ExecutionTestFromFile("relativeto-required-for-rounding-durations-with-calendar-units");

    [Fact(DisplayName = "relativeto-required-properties.js")]
    public Task Port_relativeto_required_properties() => ExecutionTestFromFile("relativeto-required-properties");

    [Fact(DisplayName = "relativeto-required-to-round-calendar-units.js")]
    public Task Port_relativeto_required_to_round_calendar_units() => ExecutionTestFromFile("relativeto-required-to-round-calendar-units");

    [Fact(DisplayName = "relativeto-rounding-date.js")]
    public Task Port_relativeto_rounding_date() => ExecutionTestFromFile("relativeto-rounding-date");

    [Fact(DisplayName = "relativeto-string-invalid.js")]
    public Task Port_relativeto_string_invalid() => ExecutionTestFromFile("relativeto-string-invalid");

    [Fact(DisplayName = "relativeto-string-limits.js")]
    public Task Port_relativeto_string_limits() => ExecutionTestFromFile("relativeto-string-limits");

    [Fact(DisplayName = "relativeto-string-wrong-offset.js")]
    public Task Port_relativeto_string_wrong_offset() => ExecutionTestFromFile("relativeto-string-wrong-offset");

    [Fact(DisplayName = "relativeto-string.js")]
    public Task Port_relativeto_string() => ExecutionTestFromFile("relativeto-string");

    [Fact(DisplayName = "relativeto-sub-minute-offset.js")]
    public Task Port_relativeto_sub_minute_offset() => ExecutionTestFromFile("relativeto-sub-minute-offset");

    [Fact(DisplayName = "relativeto-undefined-throw-on-calendar-units.js")]
    public Task Port_relativeto_undefined_throw_on_calendar_units() => ExecutionTestFromFile("relativeto-undefined-throw-on-calendar-units");

    [Fact(DisplayName = "relativeto-wrong-type.js")]
    public Task Port_relativeto_wrong_type() => ExecutionTestFromFile("relativeto-wrong-type");

    [Fact(DisplayName = "relativeto-zoneddatetime-negative-epochnanoseconds.js")]
    public Task Port_relativeto_zoneddatetime_negative_epochnanoseconds() => ExecutionTestFromFile("relativeto-zoneddatetime-negative-epochnanoseconds");

    [Fact(DisplayName = "relativeto-zoneddatetime-slots.js")]
    public Task Port_relativeto_zoneddatetime_slots() => ExecutionTestFromFile("relativeto-zoneddatetime-slots");

    [Fact(DisplayName = "result-out-of-range.js")]
    public Task Port_result_out_of_range() => ExecutionTestFromFile("result-out-of-range");

    [Fact(DisplayName = "round-and-balance-calendar-units-with-increment-disallowed.js")]
    public Task Port_round_and_balance_calendar_units_with_increment_disallowed() => ExecutionTestFromFile("round-and-balance-calendar-units-with-increment-disallowed");

    [Fact(DisplayName = "round-negative-result.js")]
    public Task Port_round_negative_result() => ExecutionTestFromFile("round-negative-result");

    [Fact(DisplayName = "rounding-increments.js")]
    public Task Port_rounding_increments() => ExecutionTestFromFile("rounding-increments");

    [Fact(DisplayName = "rounding-is-noop.js")]
    public Task Port_rounding_is_noop() => ExecutionTestFromFile("rounding-is-noop");

    [Fact(DisplayName = "rounding-window.js")]
    public Task Port_rounding_window() => ExecutionTestFromFile("rounding-window");

    [Fact(DisplayName = "roundingincrement-days-large.js")]
    public Task Port_roundingincrement_days_large() => ExecutionTestFromFile("roundingincrement-days-large");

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

    [Fact(DisplayName = "roundto-invalid-string.js")]
    public Task Port_roundto_invalid_string() => ExecutionTestFromFile("roundto-invalid-string");

    [Fact(DisplayName = "singular-units.js")]
    public Task Port_singular_units() => ExecutionTestFromFile("singular-units");

    [Fact(DisplayName = "smallestunit-invalid-string.js")]
    public Task Port_smallestunit_invalid_string() => ExecutionTestFromFile("smallestunit-invalid-string");

    [Fact(DisplayName = "smallestunit-plurals-accepted-string.js")]
    public Task Port_smallestunit_plurals_accepted_string() => ExecutionTestFromFile("smallestunit-plurals-accepted-string");

    [Fact(DisplayName = "smallestunit-plurals-accepted.js")]
    public Task Port_smallestunit_plurals_accepted() => ExecutionTestFromFile("smallestunit-plurals-accepted");

    [Fact(DisplayName = "smallestunit-string-shorthand-string.js")]
    public Task Port_smallestunit_string_shorthand_string() => ExecutionTestFromFile("smallestunit-string-shorthand-string");

    [Fact(DisplayName = "smallestunit-undefined.js")]
    public Task Port_smallestunit_undefined() => ExecutionTestFromFile("smallestunit-undefined");

    [Fact(DisplayName = "smallestunit-wrong-type.js")]
    public Task Port_smallestunit_wrong_type() => ExecutionTestFromFile("smallestunit-wrong-type");

    [Fact(DisplayName = "smallestunit.js")]
    public Task Port_smallestunit() => ExecutionTestFromFile("smallestunit");

    [Fact(DisplayName = "string-shorthand-no-object-prototype-pollution.js")]
    public Task Port_string_shorthand_no_object_prototype_pollution() => ExecutionTestFromFile("string-shorthand-no-object-prototype-pollution");

    [Fact(DisplayName = "succeeds-with-largest-unit-auto.js")]
    public Task Port_succeeds_with_largest_unit_auto() => ExecutionTestFromFile("succeeds-with-largest-unit-auto");

    [Fact(DisplayName = "throws-if-neither-largestUnit-nor-smallestUnit-is-given.js")]
    public Task Port_throws_if_neither_largestUnit_nor_smallestUnit_is_given() => ExecutionTestFromFile("throws-if-neither-largestUnit-nor-smallestUnit-is-given");

    [Fact(DisplayName = "throws-on-wrong-offset-for-zoned-date-time-relative-to.js")]
    public Task Port_throws_on_wrong_offset_for_zoned_date_time_relative_to() => ExecutionTestFromFile("throws-on-wrong-offset-for-zoned-date-time-relative-to");

    [Fact(DisplayName = "total-duration-nanoseconds-too-large-with-zoned-datetime.js")]
    public Task Port_total_duration_nanoseconds_too_large_with_zoned_datetime() => ExecutionTestFromFile("total-duration-nanoseconds-too-large-with-zoned-datetime");

    [Fact(DisplayName = "valid-increments.js")]
    public Task Port_valid_increments() => ExecutionTestFromFile("valid-increments");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");

    [Fact(DisplayName = "zero-duration.js")]
    public Task Port_zero_duration() => ExecutionTestFromFile("zero-duration");
}
