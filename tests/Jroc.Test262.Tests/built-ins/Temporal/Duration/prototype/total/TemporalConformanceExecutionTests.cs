using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.prototype.total;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Duration.prototype.total") { }

    [Fact(DisplayName = "relativeto-date-limits.js")]
    public Task Port_relativeto_date_limits() => ExecutionTestFromFile("relativeto-date-limits");

    [Fact(DisplayName = "relativeto-string-limits.js")]
    public Task Port_relativeto_string_limits() => ExecutionTestFromFile("relativeto-string-limits");

    [Fact(DisplayName = "relativeto-sub-minute-offset.js")]
    public Task Port_relativeto_sub_minute_offset() => ExecutionTestFromFile("relativeto-sub-minute-offset");

    [Fact(DisplayName = "relativeto-total-of-each-unit.js")]
    public Task Port_relativeto_total_of_each_unit() => ExecutionTestFromFile("relativeto-total-of-each-unit");

    [Fact(DisplayName = "relativeto-unit-weeks-balances-hours-into-days.js")]
    public Task Port_relativeto_unit_weeks_balances_hours_into_days() => ExecutionTestFromFile("relativeto-unit-weeks-balances-hours-into-days");

    [Fact(DisplayName = "relativeto-wrong-type.js")]
    public Task Port_relativeto_wrong_type() => ExecutionTestFromFile("relativeto-wrong-type");

    [Fact(DisplayName = "relativeto-zoneddatetime-negative-epochnanoseconds.js")]
    public Task Port_relativeto_zoneddatetime_negative_epochnanoseconds() => ExecutionTestFromFile("relativeto-zoneddatetime-negative-epochnanoseconds");

    [Fact(DisplayName = "relativeto-zoneddatetime-with-fractional-days.js")]
    public Task Port_relativeto_zoneddatetime_with_fractional_days() => ExecutionTestFromFile("relativeto-zoneddatetime-with-fractional-days");

    [Fact(DisplayName = "rounding-window.js")]
    public Task Port_rounding_window() => ExecutionTestFromFile("rounding-window");

    [Fact(DisplayName = "throws-if-date-time-invalid-with-plaindate-relative.js")]
    public Task Port_throws_if_date_time_invalid_with_plaindate_relative() => ExecutionTestFromFile("throws-if-date-time-invalid-with-plaindate-relative");

    [Fact(DisplayName = "throws-if-date-time-invalid-with-zoneddatetime-relative.js")]
    public Task Port_throws_if_date_time_invalid_with_zoneddatetime_relative() => ExecutionTestFromFile("throws-if-date-time-invalid-with-zoneddatetime-relative");

    [Fact(DisplayName = "throws-if-target-nanoseconds-outside-valid-limits.js")]
    public Task Port_throws_if_target_nanoseconds_outside_valid_limits() => ExecutionTestFromFile("throws-if-target-nanoseconds-outside-valid-limits");

    [Fact(DisplayName = "throws-on-wrong-offset-for-zoneddatetime-relativeto.js")]
    public Task Port_throws_on_wrong_offset_for_zoneddatetime_relativeto() => ExecutionTestFromFile("throws-on-wrong-offset-for-zoneddatetime-relativeto");

    [Fact(DisplayName = "unit-plurals-accepted.js")]
    public Task Port_unit_plurals_accepted() => ExecutionTestFromFile("unit-plurals-accepted");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");

    [Fact(DisplayName = "zero-duration.js")]
    public Task Port_zero_duration() => ExecutionTestFromFile("zero-duration");
}
