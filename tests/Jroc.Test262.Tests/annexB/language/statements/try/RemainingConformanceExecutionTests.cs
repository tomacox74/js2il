namespace Jroc.Test262.Tests.annexB.language.statements.try_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/try") { }

    [Fact(DisplayName = "catch-redeclared-for-in-var.js")]
    public Task Port_catch_redeclared_for_in_var() => ExecutionTestFromFile("catch-redeclared-for-in-var");

    [Fact(DisplayName = "catch-redeclared-for-of-var.js")]
    public Task Port_catch_redeclared_for_of_var() => ExecutionTestFromFile("catch-redeclared-for-of-var");

    [Fact(DisplayName = "catch-redeclared-for-var.js")]
    public Task Port_catch_redeclared_for_var() => ExecutionTestFromFile("catch-redeclared-for-var");

    [Fact(DisplayName = "catch-redeclared-var-statement-captured.js")]
    public Task Port_catch_redeclared_var_statement_captured() => ExecutionTestFromFile("catch-redeclared-var-statement-captured");

    [Fact(DisplayName = "catch-redeclared-var-statement.js")]
    public Task Port_catch_redeclared_var_statement() => ExecutionTestFromFile("catch-redeclared-var-statement");
}
