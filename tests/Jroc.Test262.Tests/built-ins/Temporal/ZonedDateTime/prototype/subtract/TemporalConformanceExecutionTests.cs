using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.subtract;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.subtract") { }

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "subtract-large-subseconds.js")]
    public Task Port_subtract_large_subseconds() => ExecutionTestFromFile("subtract-large-subseconds");

    [Fact(DisplayName = "symmetrical-wrt-negative-durations.js")]
    public Task Port_symmetrical_wrt_negative_durations() => ExecutionTestFromFile("symmetrical-wrt-negative-durations");

    [Fact(DisplayName = "throw-when-ambiguous-result-with-reject.js")]
    public Task Port_throw_when_ambiguous_result_with_reject() => ExecutionTestFromFile("throw-when-ambiguous-result-with-reject");

    [Fact(DisplayName = "throw-when-intermediate-datetime-outside-valid-limits.js")]
    public Task Port_throw_when_intermediate_datetime_outside_valid_limits() => ExecutionTestFromFile("throw-when-intermediate-datetime-outside-valid-limits");
}
