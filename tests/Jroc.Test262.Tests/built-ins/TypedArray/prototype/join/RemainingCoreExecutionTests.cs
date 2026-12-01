using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.join;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.join") { }

    [Fact(DisplayName = "coerced-separator-grow.js")]
    public Task Port_coerced_separator_grow() => ExecutionTestFromFile("coerced-separator-grow");

    [Fact(DisplayName = "coerced-separator-shrink.js")]
    public Task Port_coerced_separator_shrink() => ExecutionTestFromFile("coerced-separator-shrink");
}
