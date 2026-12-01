using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray") { }

    [Fact(DisplayName = "out-of-bounds-behaves-like-detached.js")]
    public Task Port_out_of_bounds_behaves_like_detached() => ExecutionTestFromFile("out-of-bounds-behaves-like-detached");

    [Fact(DisplayName = "out-of-bounds-get-and-set.js")]
    public Task Port_out_of_bounds_get_and_set() => ExecutionTestFromFile("out-of-bounds-get-and-set");

    [Fact(DisplayName = "out-of-bounds-has.js")]
    public Task Port_out_of_bounds_has() => ExecutionTestFromFile("out-of-bounds-has");
}
