using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Map.prototype.forEach;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.Map.prototype.forEach") { }

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");
}
