using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.apply;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.apply") { }

    [Fact(DisplayName = "arguments-realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_arguments_realm() => ExecutionTestFromFile("arguments-realm");

    [Fact(DisplayName = "null-handler-realm.js")]
    public Task Port_null_handler_realm() => ExecutionTestFromFile("null-handler-realm");

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");
}
