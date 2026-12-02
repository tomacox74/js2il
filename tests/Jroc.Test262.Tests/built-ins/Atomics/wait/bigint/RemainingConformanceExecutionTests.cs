using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Atomics.wait.bigint;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Atomics/wait/bigint") { }

    [Fact(DisplayName = "cannot-suspend-throws.js")]
    public Task Port_cannot_suspend_throws() => ExecutionTestFromFile("cannot-suspend-throws");
}
