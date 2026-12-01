using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Now.plainTimeISO;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Now.plainTimeISO") { }

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "return-value.js")]
    public Task Port_return_value() => ExecutionTestFromFile("return-value");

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

    [Fact(DisplayName = "toPlainTime-override.js")]
    public Task Port_toPlainTime_override() => ExecutionTestFromFile("toPlainTime-override");
}
