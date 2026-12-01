using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainTime.prototype.equals;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.PlainTime.prototype.equals") { }

    [Fact(DisplayName = "argument-zoneddatetime-balance-negative-time-units.js")]
    public Task Port_argument_zoneddatetime_balance_negative_time_units() => ExecutionTestFromFile("argument-zoneddatetime-balance-negative-time-units");

    [Fact(DisplayName = "argument-zoneddatetime-negative-epochnanoseconds.js")]
    public Task Port_argument_zoneddatetime_negative_epochnanoseconds() => ExecutionTestFromFile("argument-zoneddatetime-negative-epochnanoseconds");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");
}
