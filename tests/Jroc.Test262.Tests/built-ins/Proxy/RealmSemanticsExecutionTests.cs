using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy") { }

    [Fact(DisplayName = "create-target-is-not-a-constructor.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_create_target_is_not_a_constructor() => ExecutionTestFromFile("create-target-is-not-a-constructor");

    [Fact(DisplayName = "get-fn-realm-recursive.js")]
    public Task Port_get_fn_realm_recursive() => ExecutionTestFromFile("get-fn-realm-recursive");

    [Fact(DisplayName = "get-fn-realm.js")]
    public Task Port_get_fn_realm() => ExecutionTestFromFile("get-fn-realm");
}
