using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.getOwnPropertyDescriptor;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.getOwnPropertyDescriptor") { }

    [Fact(DisplayName = "result-type-is-not-object-nor-undefined-realm.js")]
    public Task Port_result_type_is_not_object_nor_undefined_realm() => ExecutionTestFromFile("result-type-is-not-object-nor-undefined-realm");

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");
}
