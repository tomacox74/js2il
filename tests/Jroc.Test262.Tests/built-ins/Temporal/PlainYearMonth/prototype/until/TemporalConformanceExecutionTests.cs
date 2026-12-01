using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.until;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.until") { }

    [Fact(DisplayName = "roundingmode-half-boundary.js")]
    public Task Port_roundingmode_half_boundary() => ExecutionTestFromFile("roundingmode-half-boundary");
}
