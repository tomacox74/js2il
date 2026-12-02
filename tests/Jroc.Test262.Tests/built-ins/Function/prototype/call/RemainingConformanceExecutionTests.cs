using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Function.prototype.call;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Function/prototype/call") { }

    [Fact(DisplayName = "S15.3.4.4_A3_T9.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S15_3_4_4_A3_T9() => ExecutionTestFromFile("S15.3.4.4_A3_T9");

    [Fact(DisplayName = "S15.3.4.4_A6_T3.js")]
    public Task Port_S15_3_4_4_A6_T3() => ExecutionTestFromFile("S15.3.4.4_A6_T3");

    [Fact(DisplayName = "S15.3.4.4_A6_T4.js")]
    public Task Port_S15_3_4_4_A6_T4() => ExecutionTestFromFile("S15.3.4.4_A6_T4");
}
