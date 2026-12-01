using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDate.prototype.since;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.PlainDate.prototype.since") { }

    [Fact(DisplayName = "roundingmode-half-boundary.js")]
    public Task Port_roundingmode_half_boundary() => ExecutionTestFromFile("roundingmode-half-boundary");
}
