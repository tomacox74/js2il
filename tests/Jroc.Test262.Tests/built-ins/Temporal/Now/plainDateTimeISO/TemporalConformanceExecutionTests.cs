using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Now.plainDateTimeISO;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Now.plainDateTimeISO") { }

    [Fact(DisplayName = "extensible.js")]
    public Task Port_extensible() => ExecutionTestFromFile("extensible");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "return-value-calendar.js")]
    public Task Port_return_value_calendar() => ExecutionTestFromFile("return-value-calendar");

    [Fact(DisplayName = "time-zone-undefined.js")]
    public Task Port_time_zone_undefined() => ExecutionTestFromFile("time-zone-undefined");

    [Fact(DisplayName = "timezone-string-datetime.js")]
    public Task Port_timezone_string_datetime() => ExecutionTestFromFile("timezone-string-datetime");

    [Fact(DisplayName = "timezone-string-leap-second.js")]
    public Task Port_timezone_string_leap_second() => ExecutionTestFromFile("timezone-string-leap-second");

    [Fact(DisplayName = "timezone-string-sub-minute-offset.js")]
    public Task Port_timezone_string_sub_minute_offset() => ExecutionTestFromFile("timezone-string-sub-minute-offset");

    [Fact(DisplayName = "timezone-string-year-zero.js")]
    public Task Port_timezone_string_year_zero() => ExecutionTestFromFile("timezone-string-year-zero");

    [Fact(DisplayName = "timezone-string.js")]
    public Task Port_timezone_string() => ExecutionTestFromFile("timezone-string");

    [Fact(DisplayName = "timezone-wrong-type.js")]
    public Task Port_timezone_wrong_type() => ExecutionTestFromFile("timezone-wrong-type");
}
