namespace Jroc.Test262.Tests.annexB.language.statements.switch_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/switch") { }

    [Fact(DisplayName = "emulates-undefined.js")]
    public Task Port_emulates_undefined() => ExecutionTestFromFile("emulates-undefined");
}
