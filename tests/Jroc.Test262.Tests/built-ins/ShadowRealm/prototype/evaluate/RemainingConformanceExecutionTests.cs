using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ShadowRealm.prototype.evaluate;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/ShadowRealm/prototype/evaluate") { }

    [Fact(DisplayName = "errors-from-the-other-realm-is-wrapped-into-a-typeerror.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_errors_from_the_other_realm_is_wrapped_into_a_typeerror() => ExecutionTestFromFile("errors-from-the-other-realm-is-wrapped-into-a-typeerror");

    [Fact(DisplayName = "descriptor.js")]
    public Task Port_descriptor() => ExecutionTestFromFile("descriptor");

    [Fact(DisplayName = "globalthis-available-properties.js")]
    public Task Port_globalthis_available_properties() => ExecutionTestFromFile("globalthis-available-properties");

    [Fact(DisplayName = "globalthis-config-only-properties.js")]
    public Task Port_globalthis_config_only_properties() => ExecutionTestFromFile("globalthis-config-only-properties");

    [Fact(DisplayName = "globalthis-ordinary-object.js")]
    public Task Port_globalthis_ordinary_object() => ExecutionTestFromFile("globalthis-ordinary-object");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "nested-realms.js")]
    public Task Port_nested_realms() => ExecutionTestFromFile("nested-realms");

    [Fact(DisplayName = "no-conditional-strict-mode.js")]
    public Task Port_no_conditional_strict_mode() => ExecutionTestFromFile("no-conditional-strict-mode");

    [Fact(DisplayName = "not-constructor.js")]
    public Task Port_not_constructor() => ExecutionTestFromFile("not-constructor");

    [Fact(DisplayName = "proto.js")]
    public Task Port_proto() => ExecutionTestFromFile("proto");

    [Fact(DisplayName = "returns-primitive-values.js")]
    public Task Port_returns_primitive_values() => ExecutionTestFromFile("returns-primitive-values");

    [Fact(DisplayName = "returns-proxy-callable-object.js")]
    public Task Port_returns_proxy_callable_object() => ExecutionTestFromFile("returns-proxy-callable-object");

    [Fact(DisplayName = "returns-symbol-values.js")]
    public Task Port_returns_symbol_values() => ExecutionTestFromFile("returns-symbol-values");

    [Fact(DisplayName = "throws-error-from-ctor-realm.js")]
    public Task Port_throws_error_from_ctor_realm() => ExecutionTestFromFile("throws-error-from-ctor-realm");

    [Fact(DisplayName = "throws-syntaxerror-on-bad-syntax.js")]
    public Task Port_throws_syntaxerror_on_bad_syntax() => ExecutionTestFromFile("throws-syntaxerror-on-bad-syntax");

    [Fact(DisplayName = "throws-typeerror-if-evaluation-resolves-to-non-primitive.js")]
    public Task Port_throws_typeerror_if_evaluation_resolves_to_non_primitive() => ExecutionTestFromFile("throws-typeerror-if-evaluation-resolves-to-non-primitive");

    [Fact(DisplayName = "throws-typeerror-wrap-throwing.js")]
    public Task Port_throws_typeerror_wrap_throwing() => ExecutionTestFromFile("throws-typeerror-wrap-throwing");

    [Fact(DisplayName = "throws-when-argument-is-not-a-string.js")]
    public Task Port_throws_when_argument_is_not_a_string() => ExecutionTestFromFile("throws-when-argument-is-not-a-string");

    [Fact(DisplayName = "validates-realm-object.js")]
    public Task Port_validates_realm_object() => ExecutionTestFromFile("validates-realm-object");

    [Fact(DisplayName = "wrapped-function-arguments-are-wrapped-into-the-inner-realm-extended.js")]
    public Task Port_wrapped_function_arguments_are_wrapped_into_the_inner_realm_extended() => ExecutionTestFromFile("wrapped-function-arguments-are-wrapped-into-the-inner-realm-extended");

    [Fact(DisplayName = "wrapped-function-arguments-are-wrapped-into-the-inner-realm.js")]
    public Task Port_wrapped_function_arguments_are_wrapped_into_the_inner_realm() => ExecutionTestFromFile("wrapped-function-arguments-are-wrapped-into-the-inner-realm");

    [Fact(DisplayName = "wrapped-function-from-return-values-share-no-identity.js")]
    public Task Port_wrapped_function_from_return_values_share_no_identity() => ExecutionTestFromFile("wrapped-function-from-return-values-share-no-identity");

    [Fact(DisplayName = "wrapped-function-multiple-different-realms-nested.js")]
    public Task Port_wrapped_function_multiple_different_realms_nested() => ExecutionTestFromFile("wrapped-function-multiple-different-realms-nested");

    [Fact(DisplayName = "wrapped-function-multiple-different-realms.js")]
    public Task Port_wrapped_function_multiple_different_realms() => ExecutionTestFromFile("wrapped-function-multiple-different-realms");

    [Fact(DisplayName = "wrapped-function-observing-their-scopes.js")]
    public Task Port_wrapped_function_observing_their_scopes() => ExecutionTestFromFile("wrapped-function-observing-their-scopes");

    [Fact(DisplayName = "wrapped-function-proto-from-caller-realm.js")]
    public Task Port_wrapped_function_proto_from_caller_realm() => ExecutionTestFromFile("wrapped-function-proto-from-caller-realm");

    [Fact(DisplayName = "wrapped-function-proxied-observes-boundary.js")]
    public Task Port_wrapped_function_proxied_observes_boundary() => ExecutionTestFromFile("wrapped-function-proxied-observes-boundary");

    [Fact(DisplayName = "wrapped-function-throws-typeerror-from-caller-realm.js")]
    public Task Port_wrapped_function_throws_typeerror_from_caller_realm() => ExecutionTestFromFile("wrapped-function-throws-typeerror-from-caller-realm");

    [Fact(DisplayName = "wrapped-function-throws-typeerror-on-exceptional-exit.js")]
    public Task Port_wrapped_function_throws_typeerror_on_exceptional_exit() => ExecutionTestFromFile("wrapped-function-throws-typeerror-on-exceptional-exit");

    [Fact(DisplayName = "wrapped-function-throws-typeerror-on-non-primitive-arguments.js")]
    public Task Port_wrapped_function_throws_typeerror_on_non_primitive_arguments() => ExecutionTestFromFile("wrapped-function-throws-typeerror-on-non-primitive-arguments");

    [Fact(DisplayName = "wrapped-function-throws-typeerror-on-non-primitive-returns.js")]
    public Task Port_wrapped_function_throws_typeerror_on_non_primitive_returns() => ExecutionTestFromFile("wrapped-function-throws-typeerror-on-non-primitive-returns");

    [Fact(DisplayName = "wrapped-functions-accepts-callable-objects.js")]
    public Task Port_wrapped_functions_accepts_callable_objects() => ExecutionTestFromFile("wrapped-functions-accepts-callable-objects");

    [Fact(DisplayName = "wrapped-functions-can-resolve-callable-returns.js")]
    public Task Port_wrapped_functions_can_resolve_callable_returns() => ExecutionTestFromFile("wrapped-functions-can-resolve-callable-returns");

    [Fact(DisplayName = "wrapped-functions-new-wrapping-on-each-evaluation.js")]
    public Task Port_wrapped_functions_new_wrapping_on_each_evaluation() => ExecutionTestFromFile("wrapped-functions-new-wrapping-on-each-evaluation");

    [Fact(DisplayName = "wrapped-functions-share-no-properties-extended.js")]
    public Task Port_wrapped_functions_share_no_properties_extended() => ExecutionTestFromFile("wrapped-functions-share-no-properties-extended");

    [Fact(DisplayName = "wrapped-functions-share-no-properties.js")]
    public Task Port_wrapped_functions_share_no_properties() => ExecutionTestFromFile("wrapped-functions-share-no-properties");
}
