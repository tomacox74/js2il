using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.set;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.set") { }

    [Fact(DisplayName = "target-grow-mid-iteration.js")]
    public Task Port_target_grow_mid_iteration() => ExecutionTestFromFile("target-grow-mid-iteration");

    [Fact(DisplayName = "target-grow-source-length-getter.js")]
    public Task Port_target_grow_source_length_getter() => ExecutionTestFromFile("target-grow-source-length-getter");

    [Fact(DisplayName = "target-shrink-mid-iteration.js")]
    public Task Port_target_shrink_mid_iteration() => ExecutionTestFromFile("target-shrink-mid-iteration");

    [Fact(DisplayName = "target-shrink-source-length-getter.js")]
    public Task Port_target_shrink_source_length_getter() => ExecutionTestFromFile("target-shrink-source-length-getter");
}
