namespace Jroc.Test262.Tests.annexB.language.expressions.strict_equals;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/strict-equals") { }

    [Fact(DisplayName = "emulates-undefined.js")]
    public Task Port_emulates_undefined() => ExecutionTestFromFile("emulates-undefined");
}
