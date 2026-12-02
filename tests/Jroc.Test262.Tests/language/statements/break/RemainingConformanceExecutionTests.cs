namespace Jroc.Test262.Tests.language.statements.break_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/break") { }

    [Fact(DisplayName = "S12.8_A7.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_8_A7() => ExecutionTestFromFile("S12.8_A7");
}
