using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.set;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.set") { }

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");
}
