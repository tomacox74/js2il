using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.lastIndexOf;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.lastIndexOf") { }

    [Fact(DisplayName = "coerced-position-grow.js")]
    public Task Port_coerced_position_grow() => ExecutionTestFromFile("coerced-position-grow");

    [Fact(DisplayName = "coerced-position-shrink.js")]
    public Task Port_coerced_position_shrink() => ExecutionTestFromFile("coerced-position-shrink");
}
