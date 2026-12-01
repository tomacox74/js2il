using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.length;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.length") { }

    [Fact(DisplayName = "resized-out-of-bounds-1.js")]
    public Task Port_resized_out_of_bounds_1() => ExecutionTestFromFile("resized-out-of-bounds-1");

    [Fact(DisplayName = "resized-out-of-bounds-2.js")]
    public Task Port_resized_out_of_bounds_2() => ExecutionTestFromFile("resized-out-of-bounds-2");
}
