namespace Jroc.Test262.Tests.annexB.language.statements.labeled;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/labeled") { }

    [Fact(DisplayName = "function-declaration.js")]
    public Task Port_function_declaration() => ExecutionTestFromFile("function-declaration");
}
