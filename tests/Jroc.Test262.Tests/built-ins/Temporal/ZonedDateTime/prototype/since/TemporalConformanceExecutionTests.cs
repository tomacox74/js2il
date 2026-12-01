using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.since;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.since") { }

    [Fact(DisplayName = "argument-at-limits.js")]
    public Task Port_argument_at_limits() => ExecutionTestFromFile("argument-at-limits");

    [Fact(DisplayName = "argument-string-limits.js")]
    public Task Port_argument_string_limits() => ExecutionTestFromFile("argument-string-limits");

    [Fact(DisplayName = "balance-negative-time-units.js")]
    public Task Port_balance_negative_time_units() => ExecutionTestFromFile("balance-negative-time-units");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "can-return-lower-or-higher-units.js")]
    public Task Port_can_return_lower_or_higher_units() => ExecutionTestFromFile("can-return-lower-or-higher-units");

    [Fact(DisplayName = "casts-argument.js")]
    public Task Port_casts_argument() => ExecutionTestFromFile("casts-argument");

    [Fact(DisplayName = "defaults-to-returning-hours.js")]
    public Task Port_defaults_to_returning_hours() => ExecutionTestFromFile("defaults-to-returning-hours");

    [Fact(DisplayName = "does-not-include-higher-units-than-necessary.js")]
    public Task Port_does_not_include_higher_units_than_necessary() => ExecutionTestFromFile("does-not-include-higher-units-than-necessary");

    [Fact(DisplayName = "float64-representable-integer.js")]
    public Task Port_float64_representable_integer() => ExecutionTestFromFile("float64-representable-integer");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "invalid-rounding-increments.js")]
    public Task Port_invalid_rounding_increments() => ExecutionTestFromFile("invalid-rounding-increments");

    [Fact(DisplayName = "largestunit-default.js")]
    public Task Port_largestunit_default() => ExecutionTestFromFile("largestunit-default");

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

    [Fact(DisplayName = "leap-second.js")]
    public Task Port_leap_second() => ExecutionTestFromFile("leap-second");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "negative-epochnanoseconds.js")]
    public Task Port_negative_epochnanoseconds() => ExecutionTestFromFile("negative-epochnanoseconds");

    [Fact(DisplayName = "no-fractional-minutes-hours.js")]
    public Task Port_no_fractional_minutes_hours() => ExecutionTestFromFile("no-fractional-minutes-hours");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-undefined.js")]
    public Task Port_options_undefined() => ExecutionTestFromFile("options-undefined");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "reversibility-of-differences.js")]
    public Task Port_reversibility_of_differences() => ExecutionTestFromFile("reversibility-of-differences");

    [Fact(DisplayName = "round-cross-unit-boundary.js")]
    public Task Port_round_cross_unit_boundary() => ExecutionTestFromFile("round-cross-unit-boundary");

    [Fact(DisplayName = "rounding-increments.js")]
    public Task Port_rounding_increments() => ExecutionTestFromFile("rounding-increments");

    [Fact(DisplayName = "roundingincrement-addition-out-of-range.js")]
    public Task Port_roundingincrement_addition_out_of_range() => ExecutionTestFromFile("roundingincrement-addition-out-of-range");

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

    [Fact(DisplayName = "roundingmode-half-boundary.js")]
    public Task Port_roundingmode_half_boundary() => ExecutionTestFromFile("roundingmode-half-boundary");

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

    [Fact(DisplayName = "rounds-relative-to-receiver.js")]
    public Task Port_rounds_relative_to_receiver() => ExecutionTestFromFile("rounds-relative-to-receiver");

    [Fact(DisplayName = "same-epoch-nanoseconds.js")]
    public Task Port_same_epoch_nanoseconds() => ExecutionTestFromFile("same-epoch-nanoseconds");

    [Fact(DisplayName = "since-until.js")]
    public Task Port_since_until() => ExecutionTestFromFile("since-until");

    [Fact(DisplayName = "smallestunit-invalid-string.js")]
    public Task Port_smallestunit_invalid_string() => ExecutionTestFromFile("smallestunit-invalid-string");

    [Fact(DisplayName = "smallestunit-plurals-accepted.js")]
    public Task Port_smallestunit_plurals_accepted() => ExecutionTestFromFile("smallestunit-plurals-accepted");

    [Fact(DisplayName = "smallestunit-undefined.js")]
    public Task Port_smallestunit_undefined() => ExecutionTestFromFile("smallestunit-undefined");

    [Fact(DisplayName = "smallestunit-wrong-type.js")]
    public Task Port_smallestunit_wrong_type() => ExecutionTestFromFile("smallestunit-wrong-type");

    [Fact(DisplayName = "subseconds.js")]
    public Task Port_subseconds() => ExecutionTestFromFile("subseconds");

    [Fact(DisplayName = "valid-rounding-increments.js")]
    public Task Port_valid_rounding_increments() => ExecutionTestFromFile("valid-rounding-increments");

    [Fact(DisplayName = "weeks-and-months-are-mutually-exclusive.js")]
    public Task Port_weeks_and_months_are_mutually_exclusive() => ExecutionTestFromFile("weeks-and-months-are-mutually-exclusive");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");

    [Fact(DisplayName = "zoneddatetime-string-multiple-offsets.js")]
    public Task Port_zoneddatetime_string_multiple_offsets() => ExecutionTestFromFile("zoneddatetime-string-multiple-offsets");

    [Fact(DisplayName = "zoneddatetime-string.js")]
    public Task Port_zoneddatetime_string() => ExecutionTestFromFile("zoneddatetime-string");
}
