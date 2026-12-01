using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.has;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.has") { }

    [Fact(DisplayName = "null-handler-using-with.js")]
    public Task Port_null_handler_using_with() => ExecutionTestFromFile("null-handler-using-with");

    [Fact(DisplayName = "return-false-target-not-extensible-using-with.js")]
    public Task Port_return_false_target_not_extensible_using_with() => ExecutionTestFromFile("return-false-target-not-extensible-using-with");

    [Fact(DisplayName = "return-false-targetdesc-not-configurable-using-with.js")]
    public Task Port_return_false_targetdesc_not_configurable_using_with() => ExecutionTestFromFile("return-false-targetdesc-not-configurable-using-with");

    [Fact(DisplayName = "return-is-abrupt-with.js")]
    public Task Port_return_is_abrupt_with() => ExecutionTestFromFile("return-is-abrupt-with");

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");

    [Fact(DisplayName = "trap-is-not-callable-using-with.js")]
    public Task Port_trap_is_not_callable_using_with() => ExecutionTestFromFile("trap-is-not-callable-using-with");
}
