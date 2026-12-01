using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.withTimeZone;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.withTimeZone") { }

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "timezone-case-insensitive.js")]
    public Task Port_timezone_case_insensitive() => ExecutionTestFromFile("timezone-case-insensitive");

    [Fact(DisplayName = "timezone-string-leap-second.js")]
    public Task Port_timezone_string_leap_second() => ExecutionTestFromFile("timezone-string-leap-second");

    [Fact(DisplayName = "timezone-string-multiple-offsets.js")]
    public Task Port_timezone_string_multiple_offsets() => ExecutionTestFromFile("timezone-string-multiple-offsets");

    [Fact(DisplayName = "timezone-string-sub-minute-offset.js")]
    public Task Port_timezone_string_sub_minute_offset() => ExecutionTestFromFile("timezone-string-sub-minute-offset");

    [Fact(DisplayName = "timezone-string-year-zero.js")]
    public Task Port_timezone_string_year_zero() => ExecutionTestFromFile("timezone-string-year-zero");

    [Fact(DisplayName = "timezone-string.js")]
    public Task Port_timezone_string() => ExecutionTestFromFile("timezone-string");

    [Fact(DisplayName = "timezone-wrong-type.js")]
    public Task Port_timezone_wrong_type() => ExecutionTestFromFile("timezone-wrong-type");
}
