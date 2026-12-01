using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Object;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Object") { }

    [Fact(DisplayName = "is-a-constructor.js")]
    public Task Port_is_a_constructor() => ExecutionTestFromFile("is-a-constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "property-order.js")]
    public Task Port_property_order() => ExecutionTestFromFile("property-order");

    [Fact(DisplayName = "proto-from-ctor-realm.js")]
    public Task Port_proto_from_ctor_realm() => ExecutionTestFromFile("proto-from-ctor-realm");

    [Fact(DisplayName = "subclass-object-arg.js")]
    public Task Port_subclass_object_arg() => ExecutionTestFromFile("subclass-object-arg");
}
