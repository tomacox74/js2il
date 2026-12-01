using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.from;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.PlainDateTime.from") { }

    [Fact(DisplayName = "argument-plaindate.js")]
    public Task Port_argument_plaindate() => ExecutionTestFromFile("argument-plaindate");
}
