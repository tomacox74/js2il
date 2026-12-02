namespace Jroc.Test262.Tests.language.statements.do_while;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/do-while") { }

    [Fact(DisplayName = "S12.6.1_A3.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_1_A3() => ExecutionTestFromFile("S12.6.1_A3");

    [Fact(DisplayName = "S12.6.1_A5.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_1_A5() => ExecutionTestFromFile("S12.6.1_A5");

    [Fact(DisplayName = "S12.6.1_A7.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_1_A7() => ExecutionTestFromFile("S12.6.1_A7");

    [Fact(DisplayName = "S12.6.1_A8.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_1_A8() => ExecutionTestFromFile("S12.6.1_A8");

    [Fact(DisplayName = "cptn-abrupt-empty.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_abrupt_empty() => ExecutionTestFromFile("cptn-abrupt-empty");

    [Fact(DisplayName = "cptn-normal.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_normal() => ExecutionTestFromFile("cptn-normal");
}
