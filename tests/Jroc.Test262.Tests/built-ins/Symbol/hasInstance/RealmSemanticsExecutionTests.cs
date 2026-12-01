using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Symbol.hasInstance;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Symbol.hasInstance") { }

    [Fact(DisplayName = "cross-realm.js")]
    public Task Port_cross_realm() => ExecutionTestFromFile("cross-realm");
}
