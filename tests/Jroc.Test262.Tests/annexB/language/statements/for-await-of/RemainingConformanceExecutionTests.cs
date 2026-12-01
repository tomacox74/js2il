namespace Jroc.Test262.Tests.annexB.language.statements.for_await_of;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/for-await-of") { }

    [Fact(DisplayName = "iterator-close-return-emulates-undefined-throws-when-called.js")]
    public Task Port_iterator_close_return_emulates_undefined_throws_when_called() => ExecutionTestFromFile("iterator-close-return-emulates-undefined-throws-when-called");
}
