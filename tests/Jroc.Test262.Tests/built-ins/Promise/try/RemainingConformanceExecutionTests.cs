using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Promise.try_;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Promise/try") { }

    [Fact(DisplayName = "args.js")]
    public Task Port_args() => ExecutionTestFromFile("args");

    [Fact(DisplayName = "return-value.js")]
    public Task Port_return_value() => ExecutionTestFromFile("return-value");

    [Fact(DisplayName = "throws.js")]
    public Task Port_throws() => ExecutionTestFromFile("throws");
}
