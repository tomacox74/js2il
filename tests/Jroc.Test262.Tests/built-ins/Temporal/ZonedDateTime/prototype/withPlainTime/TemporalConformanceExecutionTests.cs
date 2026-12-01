using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.withPlainTime;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.withPlainTime") { }

    [Fact(DisplayName = "argument-string-calendar-annotation-invalid-key.js")]
    public Task Port_argument_string_calendar_annotation_invalid_key() => ExecutionTestFromFile("argument-string-calendar-annotation-invalid-key");

    [Fact(DisplayName = "argument-string-critical-unknown-annotation.js")]
    public Task Port_argument_string_critical_unknown_annotation() => ExecutionTestFromFile("argument-string-critical-unknown-annotation");

    [Fact(DisplayName = "argument-string-minus-sign.js")]
    public Task Port_argument_string_minus_sign() => ExecutionTestFromFile("argument-string-minus-sign");

    [Fact(DisplayName = "argument-string-time-designator-required-for-disambiguation.js")]
    public Task Port_argument_string_time_designator_required_for_disambiguation() => ExecutionTestFromFile("argument-string-time-designator-required-for-disambiguation");

    [Fact(DisplayName = "argument-string-time-separators.js")]
    public Task Port_argument_string_time_separators() => ExecutionTestFromFile("argument-string-time-separators");

    [Fact(DisplayName = "argument-string-too-many-decimals.js")]
    public Task Port_argument_string_too_many_decimals() => ExecutionTestFromFile("argument-string-too-many-decimals");

    [Fact(DisplayName = "argument-string-unknown-annotation.js")]
    public Task Port_argument_string_unknown_annotation() => ExecutionTestFromFile("argument-string-unknown-annotation");

    [Fact(DisplayName = "argument-string-with-time-designator.js")]
    public Task Port_argument_string_with_time_designator() => ExecutionTestFromFile("argument-string-with-time-designator");

    [Fact(DisplayName = "argument-string-with-utc-designator.js")]
    public Task Port_argument_string_with_utc_designator() => ExecutionTestFromFile("argument-string-with-utc-designator");

    [Fact(DisplayName = "argument-wrong-type.js")]
    public Task Port_argument_wrong_type() => ExecutionTestFromFile("argument-wrong-type");

    [Fact(DisplayName = "argument-zoneddatetime-balance-negative-time-units.js")]
    public Task Port_argument_zoneddatetime_balance_negative_time_units() => ExecutionTestFromFile("argument-zoneddatetime-balance-negative-time-units");

    [Fact(DisplayName = "argument-zoneddatetime-negative-epochnanoseconds.js")]
    public Task Port_argument_zoneddatetime_negative_epochnanoseconds() => ExecutionTestFromFile("argument-zoneddatetime-negative-epochnanoseconds");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "get-start-of-day-throws.js")]
    public Task Port_get_start_of_day_throws() => ExecutionTestFromFile("get-start-of-day-throws");

    [Fact(DisplayName = "incorrectly-spelled-properties-ignored.js")]
    public Task Port_incorrectly_spelled_properties_ignored() => ExecutionTestFromFile("incorrectly-spelled-properties-ignored");

    [Fact(DisplayName = "leap-second.js")]
    public Task Port_leap_second() => ExecutionTestFromFile("leap-second");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "plaintime-propertybag-no-time-units.js")]
    public Task Port_plaintime_propertybag_no_time_units() => ExecutionTestFromFile("plaintime-propertybag-no-time-units");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "throws-if-epoch-nanoseconds-outside-valid-limits.js")]
    public Task Port_throws_if_epoch_nanoseconds_outside_valid_limits() => ExecutionTestFromFile("throws-if-epoch-nanoseconds-outside-valid-limits");

    [Fact(DisplayName = "time-undefined.js")]
    public Task Port_time_undefined() => ExecutionTestFromFile("time-undefined");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
