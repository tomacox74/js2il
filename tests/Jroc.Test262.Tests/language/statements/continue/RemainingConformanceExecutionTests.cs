namespace Jroc.Test262.Tests.language.statements.continue_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/continue") { }

    [Fact(DisplayName = "S12.7_A7.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_7_A7() => ExecutionTestFromFile("S12.7_A7");
}
