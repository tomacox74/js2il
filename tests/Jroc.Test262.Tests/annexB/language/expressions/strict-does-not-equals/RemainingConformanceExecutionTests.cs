namespace Jroc.Test262.Tests.annexB.language.expressions.strict_does_not_equals;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/strict-does-not-equals") { }

    [Fact(DisplayName = "emulates-undefined.js")]
    public Task Port_emulates_undefined() => ExecutionTestFromFile("emulates-undefined");
}
