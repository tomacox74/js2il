using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.subarray;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.subarray") { }

    [Fact(DisplayName = "byteoffset-with-detached-buffer.js")]
    public Task Port_byteoffset_with_detached_buffer() => ExecutionTestFromFile("byteoffset-with-detached-buffer");

    [Fact(DisplayName = "coerced-begin-end-grow.js")]
    public Task Port_coerced_begin_end_grow() => ExecutionTestFromFile("coerced-begin-end-grow");

    [Fact(DisplayName = "coerced-begin-end-shrink.js")]
    public Task Port_coerced_begin_end_shrink() => ExecutionTestFromFile("coerced-begin-end-shrink");

    [Fact(DisplayName = "detached-buffer.js")]
    public Task Port_detached_buffer() => ExecutionTestFromFile("detached-buffer");
}
