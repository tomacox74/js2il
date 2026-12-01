using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.defineProperty;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.defineProperty") { }

    [Fact(DisplayName = "desc-realm.js")]
    public Task Port_desc_realm() => ExecutionTestFromFile("desc-realm");

    [Fact(DisplayName = "null-handler-realm.js")]
    public Task Port_null_handler_realm() => ExecutionTestFromFile("null-handler-realm");

    [Fact(DisplayName = "targetdesc-configurable-desc-not-configurable-realm.js")]
    public Task Port_targetdesc_configurable_desc_not_configurable_realm() => ExecutionTestFromFile("targetdesc-configurable-desc-not-configurable-realm");

    [Fact(DisplayName = "targetdesc-not-compatible-descriptor-not-configurable-target-realm.js")]
    public Task Port_targetdesc_not_compatible_descriptor_not_configurable_target_realm() => ExecutionTestFromFile("targetdesc-not-compatible-descriptor-not-configurable-target-realm");

    [Fact(DisplayName = "targetdesc-not-compatible-descriptor-realm.js")]
    public Task Port_targetdesc_not_compatible_descriptor_realm() => ExecutionTestFromFile("targetdesc-not-compatible-descriptor-realm");

    [Fact(DisplayName = "targetdesc-undefined-not-configurable-descriptor-realm.js")]
    public Task Port_targetdesc_undefined_not_configurable_descriptor_realm() => ExecutionTestFromFile("targetdesc-undefined-not-configurable-descriptor-realm");

    [Fact(DisplayName = "targetdesc-undefined-target-is-not-extensible-realm.js")]
    public Task Port_targetdesc_undefined_target_is_not_extensible_realm() => ExecutionTestFromFile("targetdesc-undefined-target-is-not-extensible-realm");

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");
}
