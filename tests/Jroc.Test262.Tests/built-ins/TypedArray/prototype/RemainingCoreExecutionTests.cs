using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype") { }

    [Fact(DisplayName = "resizable-and-fixed-have-same-prototype.js")]
    public Task Port_resizable_and_fixed_have_same_prototype() => ExecutionTestFromFile("resizable-and-fixed-have-same-prototype");
}
