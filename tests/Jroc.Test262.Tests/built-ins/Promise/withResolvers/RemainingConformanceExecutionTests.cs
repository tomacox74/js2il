using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Promise.withResolvers;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Promise/withResolvers") { }

    [Fact(DisplayName = "ctx-ctor.js")]
    public Task Port_ctx_ctor() => ExecutionTestFromFile("ctx-ctor");
}
