namespace Jroc.Test262.Tests.language.identifier_resolution;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/identifier-resolution") { }

    [Fact(DisplayName = "S10.2.2_A1_T5.js")]
    public Task Port_S10_2_2_A1_T5() => ExecutionTestFromFile("S10.2.2_A1_T5");

    [Fact(DisplayName = "S10.2.2_A1_T6.js")]
    public Task Port_S10_2_2_A1_T6() => ExecutionTestFromFile("S10.2.2_A1_T6");

    [Fact(DisplayName = "S10.2.2_A1_T7.js")]
    public Task Port_S10_2_2_A1_T7() => ExecutionTestFromFile("S10.2.2_A1_T7");

    [Fact(DisplayName = "S10.2.2_A1_T8.js")]
    public Task Port_S10_2_2_A1_T8() => ExecutionTestFromFile("S10.2.2_A1_T8");

    [Fact(DisplayName = "S10.2.2_A1_T9.js")]
    public Task Port_S10_2_2_A1_T9() => ExecutionTestFromFile("S10.2.2_A1_T9");

    [Fact(DisplayName = "assign-to-global-undefined.js")]
    public Task Port_assign_to_global_undefined() => ExecutionTestFromFile("assign-to-global-undefined", allowUnhandledException: true);
}
