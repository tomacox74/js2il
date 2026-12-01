using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.sort;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.sort") { }

    [Fact(DisplayName = "comparefn-grow.js")]
    public Task Port_comparefn_grow() => ExecutionTestFromFile("comparefn-grow");

    [Fact(DisplayName = "comparefn-shrink.js")]
    public Task Port_comparefn_shrink() => ExecutionTestFromFile("comparefn-shrink");

    [Fact(DisplayName = "detached-buffer.js")]
    public Task Port_detached_buffer() => ExecutionTestFromFile("detached-buffer");

    [Fact(DisplayName = "sort-tonumber.js")]
    public Task Port_sort_tonumber() => ExecutionTestFromFile("sort-tonumber");
}
