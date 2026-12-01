using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.slice;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.slice") { }

    [Fact(DisplayName = "coerced-start-end-grow.js")]
    public Task Port_coerced_start_end_grow() => ExecutionTestFromFile("coerced-start-end-grow");

    [Fact(DisplayName = "coerced-start-end-shrink.js")]
    public Task Port_coerced_start_end_shrink() => ExecutionTestFromFile("coerced-start-end-shrink");

    [Fact(DisplayName = "detached-buffer.js")]
    public Task Port_detached_buffer() => ExecutionTestFromFile("detached-buffer");

    [Fact(DisplayName = "speciesctor-resize.js")]
    public Task Port_speciesctor_resize() => ExecutionTestFromFile("speciesctor-resize");
}
