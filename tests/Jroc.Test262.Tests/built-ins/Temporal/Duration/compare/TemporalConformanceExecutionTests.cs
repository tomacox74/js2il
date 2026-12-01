using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.compare;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Duration.compare") { }

    [Fact(DisplayName = "relativeto-string-limits.js")]
    public Task Port_relativeto_string_limits() => ExecutionTestFromFile("relativeto-string-limits");
}
