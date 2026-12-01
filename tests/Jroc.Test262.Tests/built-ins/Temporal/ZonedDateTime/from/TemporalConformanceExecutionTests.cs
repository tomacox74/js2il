using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.from;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.from") { }

    [Fact(DisplayName = "argument-string-limits.js")]
    public Task Port_argument_string_limits() => ExecutionTestFromFile("argument-string-limits");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "offset-string-invalid.js")]
    public Task Port_offset_string_invalid() => ExecutionTestFromFile("offset-string-invalid");

    [Fact(DisplayName = "zoneddatetime-string-multiple-offsets.js")]
    public Task Port_zoneddatetime_string_multiple_offsets() => ExecutionTestFromFile("zoneddatetime-string-multiple-offsets");

    [Fact(DisplayName = "zoneddatetime-string.js")]
    public Task Port_zoneddatetime_string() => ExecutionTestFromFile("zoneddatetime-string");
}
