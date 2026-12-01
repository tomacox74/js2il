using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.PlainDateTime") { }

    [Fact(DisplayName = "datetime-math.js")]
    public Task Port_datetime_math() => ExecutionTestFromFile("datetime-math");
}
