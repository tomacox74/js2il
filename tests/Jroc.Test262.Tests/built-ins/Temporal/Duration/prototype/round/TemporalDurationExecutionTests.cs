using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.prototype.round;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.Duration.prototype.round") { }

    [Fact(DisplayName = "balance-negative-result.js")]
    public Task Port_balance_negative_result() => ExecutionTestFromFile("balance-negative-result");

    [Fact(DisplayName = "balance-subseconds.js")]
    public Task Port_balance_subseconds() => ExecutionTestFromFile("balance-subseconds");

    [Fact(DisplayName = "balances-days-up-to-both-years-and-months.js")]
    public Task Port_balances_days_up_to_both_years_and_months() => ExecutionTestFromFile("balances-days-up-to-both-years-and-months");

    [Fact(DisplayName = "blank-duration.js")]
    public Task Port_blank_duration() => ExecutionTestFromFile("blank-duration");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "bubble-time-unit.js")]
    public Task Port_bubble_time_unit() => ExecutionTestFromFile("bubble-time-unit");

    [Fact(DisplayName = "calendar-possibly-required.js")]
    public Task Port_calendar_possibly_required() => ExecutionTestFromFile("calendar-possibly-required");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "days-24-hours.js")]
    public Task Port_days_24_hours() => ExecutionTestFromFile("days-24-hours");

    [Fact(DisplayName = "does-not-balance-up-to-weeks-if-largest-unit-is-larger-than-weeks.js")]
    public Task Port_does_not_balance_up_to_weeks_if_largest_unit_is_larger_than_weeks() => ExecutionTestFromFile("does-not-balance-up-to-weeks-if-largest-unit-is-larger-than-weeks");

    [Fact(DisplayName = "durations-do-not-balance-beyond-largest-unit.js")]
    public Task Port_durations_do_not_balance_beyond_largest_unit() => ExecutionTestFromFile("durations-do-not-balance-beyond-largest-unit");

    [Fact(DisplayName = "end-of-month-round-up.js")]
    public Task Port_end_of_month_round_up() => ExecutionTestFromFile("end-of-month-round-up");

    [Fact(DisplayName = "february-leap-year.js")]
    public Task Port_february_leap_year() => ExecutionTestFromFile("february-leap-year");

    [Fact(DisplayName = "float64-representable-integer.js")]
    public Task Port_float64_representable_integer() => ExecutionTestFromFile("float64-representable-integer");

    [Fact(DisplayName = "half-expand-is-default.js")]
    public Task Port_half_expand_is_default() => ExecutionTestFromFile("half-expand-is-default");

    [Fact(DisplayName = "invalid-increments.js")]
    public Task Port_invalid_increments() => ExecutionTestFromFile("invalid-increments");

    [Fact(DisplayName = "largestunit-correct-rebalancing.js")]
    public Task Port_largestunit_correct_rebalancing() => ExecutionTestFromFile("largestunit-correct-rebalancing");

    [Fact(DisplayName = "largestunit-invalid-string.js")]
    public Task Port_largestunit_invalid_string() => ExecutionTestFromFile("largestunit-invalid-string");

    [Fact(DisplayName = "largestunit-plurals-accepted.js")]
    public Task Port_largestunit_plurals_accepted() => ExecutionTestFromFile("largestunit-plurals-accepted");

    [Fact(DisplayName = "largestunit-smallestunit-combinations.js")]
    public Task Port_largestunit_smallestunit_combinations() => ExecutionTestFromFile("largestunit-smallestunit-combinations");

    [Fact(DisplayName = "largestunit-smallestunit-default.js")]
    public Task Port_largestunit_smallestunit_default() => ExecutionTestFromFile("largestunit-smallestunit-default");

    [Fact(DisplayName = "largestunit-smallestunit-mismatch.js")]
    public Task Port_largestunit_smallestunit_mismatch() => ExecutionTestFromFile("largestunit-smallestunit-mismatch");

    [Fact(DisplayName = "largestunit-undefined.js")]
    public Task Port_largestunit_undefined() => ExecutionTestFromFile("largestunit-undefined");

    [Fact(DisplayName = "largestunit-wrong-type.js")]
    public Task Port_largestunit_wrong_type() => ExecutionTestFromFile("largestunit-wrong-type");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "out-of-range-when-converting-from-normalized-duration.js")]
    public Task Port_out_of_range_when_converting_from_normalized_duration() => ExecutionTestFromFile("out-of-range-when-converting-from-normalized-duration");

    [Fact(DisplayName = "precision-exact-in-balance-time-duration.js")]
    public Task Port_precision_exact_in_balance_time_duration() => ExecutionTestFromFile("precision-exact-in-balance-time-duration");

    [Fact(DisplayName = "precision-exact-in-round-duration.js")]
    public Task Port_precision_exact_in_round_duration() => ExecutionTestFromFile("precision-exact-in-round-duration");

    [Fact(DisplayName = "relativeto-argument-propertybag-calendar-invalid-iso-string.js")]
    public Task Port_relativeto_argument_propertybag_calendar_invalid_iso_string() => ExecutionTestFromFile("relativeto-argument-propertybag-calendar-invalid-iso-string");

    [Fact(DisplayName = "relativeto-argument-string-calendar-invalid-iso-string.js")]
    public Task Port_relativeto_argument_string_calendar_invalid_iso_string() => ExecutionTestFromFile("relativeto-argument-string-calendar-invalid-iso-string");

    [Fact(DisplayName = "relativeto-balances-down-differently-depending-on-relative-date.js")]
    public Task Port_relativeto_balances_down_differently_depending_on_relative_date() => ExecutionTestFromFile("relativeto-balances-down-differently-depending-on-relative-date");

    [Fact(DisplayName = "round-cross-unit-boundary.js")]
    public Task Port_round_cross_unit_boundary() => ExecutionTestFromFile("round-cross-unit-boundary");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");
}
