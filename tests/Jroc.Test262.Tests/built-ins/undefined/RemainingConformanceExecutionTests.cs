using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.undefined;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/undefined") { }

    [Fact(DisplayName = "S15.1.1.3_A1.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S15_1_1_3_A1() => ExecutionTestFromFile("S15.1.1.3_A1");
}
