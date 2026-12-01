using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.toZonedDateTime;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.toZonedDateTime") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "constant-offset.js")]
    public Task Port_constant_offset() => ExecutionTestFromFile("constant-offset");

    [Fact(DisplayName = "disambiguation-invalid-string.js")]
    public Task Port_disambiguation_invalid_string() => ExecutionTestFromFile("disambiguation-invalid-string");

    [Fact(DisplayName = "disambiguation-wrong-type.js")]
    public Task Port_disambiguation_wrong_type() => ExecutionTestFromFile("disambiguation-wrong-type");

    [Fact(DisplayName = "disambiguation.js")]
    public Task Port_disambiguation() => ExecutionTestFromFile("disambiguation");

    [Fact(DisplayName = "fixed-offset-near-date-time-limits.js")]
    public Task Port_fixed_offset_near_date_time_limits() => ExecutionTestFromFile("fixed-offset-near-date-time-limits");

    [Fact(DisplayName = "invalid-instant.js")]
    public Task Port_invalid_instant() => ExecutionTestFromFile("invalid-instant");

    [Fact(DisplayName = "negative-year.js")]
    public Task Port_negative_year() => ExecutionTestFromFile("negative-year");

    [Fact(DisplayName = "no-observable-array-iteration.js")]
    public Task Port_no_observable_array_iteration() => ExecutionTestFromFile("no-observable-array-iteration");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "plain-date-time-near-limits.js")]
    public Task Port_plain_date_time_near_limits() => ExecutionTestFromFile("plain-date-time-near-limits");

    [Fact(DisplayName = "timezone-case-insensitive.js")]
    public Task Port_timezone_case_insensitive() => ExecutionTestFromFile("timezone-case-insensitive");

    [Fact(DisplayName = "timezone-string-datetime.js")]
    public Task Port_timezone_string_datetime() => ExecutionTestFromFile("timezone-string-datetime");

    [Fact(DisplayName = "timezone-string-leap-second.js")]
    public Task Port_timezone_string_leap_second() => ExecutionTestFromFile("timezone-string-leap-second");

    [Fact(DisplayName = "timezone-string-multiple-offsets.js")]
    public Task Port_timezone_string_multiple_offsets() => ExecutionTestFromFile("timezone-string-multiple-offsets");

    [Fact(DisplayName = "timezone-string-year-zero.js")]
    public Task Port_timezone_string_year_zero() => ExecutionTestFromFile("timezone-string-year-zero");

    [Fact(DisplayName = "timezone-string.js")]
    public Task Port_timezone_string() => ExecutionTestFromFile("timezone-string");

    [Fact(DisplayName = "timezone-wrong-type.js")]
    public Task Port_timezone_wrong_type() => ExecutionTestFromFile("timezone-wrong-type");

    [Fact(DisplayName = "two-digit-year.js")]
    public Task Port_two_digit_year() => ExecutionTestFromFile("two-digit-year");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
