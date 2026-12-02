using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.prototype.round;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Temporal/Duration/prototype/round") { }

    [Fact(DisplayName = "rounding-increment-relativeto.js")]
    public Task Port_rounding_increment_relativeto() => ExecutionTestFromFile("rounding-increment-relativeto");
}
