using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.add;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.add") { }

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "overflow-wrong-type.js")]
    public Task Port_overflow_wrong_type() => ExecutionTestFromFile("overflow-wrong-type");

    [Fact(DisplayName = "overflow.js")]
    public Task Port_overflow() => ExecutionTestFromFile("overflow");

    [Fact(DisplayName = "symmetrical-wrt-negative-durations-in-time-part.js")]
    public Task Port_symmetrical_wrt_negative_durations_in_time_part() => ExecutionTestFromFile("symmetrical-wrt-negative-durations-in-time-part");

    [Fact(DisplayName = "throw-when-ambiguous-result-with-reject.js")]
    public Task Port_throw_when_ambiguous_result_with_reject() => ExecutionTestFromFile("throw-when-ambiguous-result-with-reject");

    [Fact(DisplayName = "throw-when-intermediate-datetime-outside-valid-limits.js")]
    public Task Port_throw_when_intermediate_datetime_outside_valid_limits() => ExecutionTestFromFile("throw-when-intermediate-datetime-outside-valid-limits");
}
