namespace Jroc.Test262.Tests.language.expressions.tagged_template;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/expressions/tagged-template") { }

    [Fact(DisplayName = "tco-call.js")]
    public Task Port_tco_call() => ExecutionTestFromFile("tco-call");

    [Fact(DisplayName = "tco-member.js")]
    public Task Port_tco_member() => ExecutionTestFromFile("tco-member");
}
