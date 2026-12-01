namespace Jroc.Test262.Tests.annexB.language.expressions.logical_not;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/logical-not") { }

    [Fact(DisplayName = "emulates-undefined.js")]
    public Task Port_emulates_undefined() => ExecutionTestFromFile("emulates-undefined");
}
