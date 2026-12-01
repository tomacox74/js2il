using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.construct;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Proxy.construct") { }

    [Fact(DisplayName = "arguments-realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_arguments_realm() => ExecutionTestFromFile("arguments-realm");

    [Fact(DisplayName = "null-handler-realm.js")]
    public Task Port_null_handler_realm() => ExecutionTestFromFile("null-handler-realm");

    [Fact(DisplayName = "return-not-object-throws-boolean-realm.js")]
    public Task Port_return_not_object_throws_boolean_realm() => ExecutionTestFromFile("return-not-object-throws-boolean-realm");

    [Fact(DisplayName = "return-not-object-throws-null-realm.js")]
    public Task Port_return_not_object_throws_null_realm() => ExecutionTestFromFile("return-not-object-throws-null-realm");

    [Fact(DisplayName = "return-not-object-throws-number-realm.js")]
    public Task Port_return_not_object_throws_number_realm() => ExecutionTestFromFile("return-not-object-throws-number-realm");

    [Fact(DisplayName = "return-not-object-throws-string-realm.js")]
    public Task Port_return_not_object_throws_string_realm() => ExecutionTestFromFile("return-not-object-throws-string-realm");

    [Fact(DisplayName = "return-not-object-throws-symbol-realm.js")]
    public Task Port_return_not_object_throws_symbol_realm() => ExecutionTestFromFile("return-not-object-throws-symbol-realm");

    [Fact(DisplayName = "return-not-object-throws-undefined-realm.js")]
    public Task Port_return_not_object_throws_undefined_realm() => ExecutionTestFromFile("return-not-object-throws-undefined-realm");

    [Fact(DisplayName = "trap-is-not-callable-realm.js")]
    public Task Port_trap_is_not_callable_realm() => ExecutionTestFromFile("trap-is-not-callable-realm");

    [Fact(DisplayName = "trap-is-undefined-proto-from-cross-realm-newtarget.js")]
    public Task Port_trap_is_undefined_proto_from_cross_realm_newtarget() => ExecutionTestFromFile("trap-is-undefined-proto-from-cross-realm-newtarget");

    [Fact(DisplayName = "trap-is-undefined-proto-from-newtarget-realm.js")]
    public Task Port_trap_is_undefined_proto_from_newtarget_realm() => ExecutionTestFromFile("trap-is-undefined-proto-from-newtarget-realm");
}
