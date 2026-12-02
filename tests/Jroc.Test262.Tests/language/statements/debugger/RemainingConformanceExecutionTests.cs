namespace Jroc.Test262.Tests.language.statements.debugger;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/debugger") { }

    [Fact(DisplayName = "statement.js")]
    public Task Port_statement() => ExecutionTestFromFile("statement");
}
