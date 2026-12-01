using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.day;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.day") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");
}
