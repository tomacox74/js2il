using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Instant.prototype.equals;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Instant.prototype.equals") { }

    [Fact(DisplayName = "argument-zoneddatetime.js")]
    public Task Port_argument_zoneddatetime() => ExecutionTestFromFile("argument-zoneddatetime");
}
