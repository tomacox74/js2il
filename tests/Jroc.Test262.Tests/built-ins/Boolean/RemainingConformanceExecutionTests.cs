using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Boolean;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Boolean") { }

    [Fact(DisplayName = "S9.2_A1_T1.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S9_2_A1_T1() => ExecutionTestFromFile("S9.2_A1_T1");
}
