using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.toSorted;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.toSorted") { }

    [Fact(DisplayName = "this-value-invalid.js")]
    public Task Port_this_value_invalid() => ExecutionTestFromFile("this-value-invalid");
}
