namespace Jroc.Test262.Tests.language.statements.expression;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/expression") { }

    [Fact(DisplayName = "S12.4_A2_T1.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_4_A2_T1() => ExecutionTestFromFile("S12.4_A2_T1");

    [Fact(DisplayName = "S12.4_A2_T2.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_4_A2_T2() => ExecutionTestFromFile("S12.4_A2_T2");
}
