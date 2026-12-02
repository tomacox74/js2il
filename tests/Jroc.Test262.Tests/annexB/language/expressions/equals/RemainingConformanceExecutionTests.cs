namespace Jroc.Test262.Tests.annexB.language.expressions.equals;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/equals") { }

    [Fact(DisplayName = "emulates-undefined.js")]
    public Task Port_emulates_undefined() => ExecutionTestFromFile("emulates-undefined");
}
