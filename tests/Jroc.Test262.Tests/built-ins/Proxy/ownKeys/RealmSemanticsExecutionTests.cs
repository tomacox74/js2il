using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.ownKeys;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.ownKeys") { }

    [Fact(DisplayName = "return-not-list-object-throws-realm.js")]
    public Task Port_return_not_list_object_throws_realm() => ExecutionTestFromFile("return-not-list-object-throws-realm");

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");
}
