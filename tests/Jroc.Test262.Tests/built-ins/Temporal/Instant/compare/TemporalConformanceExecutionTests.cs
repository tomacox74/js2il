using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Instant.compare;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Instant.compare") { }

    [Fact(DisplayName = "argument-zoneddatetime.js")]
    public Task Port_argument_zoneddatetime() => ExecutionTestFromFile("argument-zoneddatetime");
}
