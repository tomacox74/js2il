namespace Jroc.Test262.Tests.annexB.language.expressions.yield;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/yield") { }

    [Fact(DisplayName = "star-iterable-return-emulates-undefined-throws-when-called.js")]
    public Task Port_star_iterable_return_emulates_undefined_throws_when_called() => ExecutionTestFromFile("star-iterable-return-emulates-undefined-throws-when-called");

    [Fact(DisplayName = "star-iterable-throw-emulates-undefined-throws-when-called.js")]
    public Task Port_star_iterable_throw_emulates_undefined_throws_when_called() => ExecutionTestFromFile("star-iterable-throw-emulates-undefined-throws-when-called");
}
