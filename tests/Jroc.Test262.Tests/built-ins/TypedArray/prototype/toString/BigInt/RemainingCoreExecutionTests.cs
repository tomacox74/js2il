using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.toString.BigInt;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.toString.BigInt") { }

    [Fact(DisplayName = "detached-buffer.js")]
    public Task Port_detached_buffer() => ExecutionTestFromFile("detached-buffer");
}
