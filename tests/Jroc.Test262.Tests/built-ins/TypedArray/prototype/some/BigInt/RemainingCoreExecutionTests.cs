using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.some.BigInt;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.some.BigInt") { }

    [Fact(DisplayName = "callbackfn-detachbuffer.js")]
    public Task Port_callbackfn_detachbuffer() => ExecutionTestFromFile("callbackfn-detachbuffer");

    [Fact(DisplayName = "detached-buffer.js")]
    public Task Port_detached_buffer() => ExecutionTestFromFile("detached-buffer");
}
