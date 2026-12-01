using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Instant.prototype.toZonedDateTimeISO;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Instant.prototype.toZonedDateTimeISO") { }

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "calendar-is-builtin.js")]
    public Task Port_calendar_is_builtin() => ExecutionTestFromFile("calendar-is-builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "no-observable-array-iteration.js")]
    public Task Port_no_observable_array_iteration() => ExecutionTestFromFile("no-observable-array-iteration");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "timezone-case-insensitive.js")]
    public Task Port_timezone_case_insensitive() => ExecutionTestFromFile("timezone-case-insensitive");

    [Fact(DisplayName = "timezone-missing.js")]
    public Task Port_timezone_missing() => ExecutionTestFromFile("timezone-missing");

    [Fact(DisplayName = "timezone-string-datetime.js")]
    public Task Port_timezone_string_datetime() => ExecutionTestFromFile("timezone-string-datetime");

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

    [Fact(DisplayName = "to-zoned-date-time-iso.js")]
    public Task Port_to_zoned_date_time_iso() => ExecutionTestFromFile("to-zoned-date-time-iso");
}
