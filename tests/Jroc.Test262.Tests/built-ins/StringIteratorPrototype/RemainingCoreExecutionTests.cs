using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.StringIteratorPrototype;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.StringIteratorPrototype") { }

    [Fact(DisplayName = "ancestry.js")]
    public Task Port_ancestry() => ExecutionTestFromFile("ancestry");
}
