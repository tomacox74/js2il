using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.RegExpStringIteratorPrototype;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.RegExpStringIteratorPrototype") { }

    [Fact(DisplayName = "Symbol.toStringTag.js")]
    public Task Port_Symbol_toStringTag() => ExecutionTestFromFile("Symbol.toStringTag");

    [Fact(DisplayName = "ancestry.js")]
    public Task Port_ancestry() => ExecutionTestFromFile("ancestry");
}
