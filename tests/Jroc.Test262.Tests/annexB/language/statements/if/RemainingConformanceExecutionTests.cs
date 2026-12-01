namespace Jroc.Test262.Tests.annexB.language.statements.if_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/if") { }

    [Fact(DisplayName = "emulated-undefined.js")]
    public Task Port_emulated_undefined() => ExecutionTestFromFile("emulated-undefined");
}
