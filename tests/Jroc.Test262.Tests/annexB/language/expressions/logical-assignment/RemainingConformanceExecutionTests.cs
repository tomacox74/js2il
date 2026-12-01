namespace Jroc.Test262.Tests.annexB.language.expressions.logical_assignment;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/logical-assignment") { }

    [Fact(DisplayName = "emulates-undefined-and.js")]
    public Task Port_emulates_undefined_and() => ExecutionTestFromFile("emulates-undefined-and");

    [Fact(DisplayName = "emulates-undefined-coalesce.js")]
    public Task Port_emulates_undefined_coalesce() => ExecutionTestFromFile("emulates-undefined-coalesce");

    [Fact(DisplayName = "emulates-undefined-or.js")]
    public Task Port_emulates_undefined_or() => ExecutionTestFromFile("emulates-undefined-or");
}
