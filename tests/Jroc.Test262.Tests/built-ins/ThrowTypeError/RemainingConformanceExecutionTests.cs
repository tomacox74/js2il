using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ThrowTypeError;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/ThrowTypeError") { }

    [Fact(DisplayName = "distinct-cross-realm.js")]
    public Task Port_distinct_cross_realm() => ExecutionTestFromFile("distinct-cross-realm");

    [Fact(DisplayName = "extensible.js")]
    public Task Port_extensible() => ExecutionTestFromFile("extensible");

    [Fact(DisplayName = "forbidden-arguments.js")]
    public Task Port_forbidden_arguments() => ExecutionTestFromFile("forbidden-arguments");

    [Fact(DisplayName = "forbidden-caller.js")]
    public Task Port_forbidden_caller() => ExecutionTestFromFile("forbidden-caller");

    [Fact(DisplayName = "frozen.js")]
    public Task Port_frozen() => ExecutionTestFromFile("frozen");

    [Fact(DisplayName = "is-function.js")]
    public Task Port_is_function() => ExecutionTestFromFile("is-function");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "property-order.js")]
    public Task Port_property_order() => ExecutionTestFromFile("property-order");

    [Fact(DisplayName = "prototype.js")]
    public Task Port_prototype() => ExecutionTestFromFile("prototype");

    [Fact(DisplayName = "throws-type-error.js")]
    public Task Port_throws_type_error() => ExecutionTestFromFile("throws-type-error");

    [Fact(DisplayName = "unique-per-realm-function-proto.js")]
    public Task Port_unique_per_realm_function_proto() => ExecutionTestFromFile("unique-per-realm-function-proto");

    [Fact(DisplayName = "unique-per-realm-non-simple.js")]
    public Task Port_unique_per_realm_non_simple() => ExecutionTestFromFile("unique-per-realm-non-simple");

    [Fact(DisplayName = "unique-per-realm-unmapped-args.js")]
    public Task Port_unique_per_realm_unmapped_args() => ExecutionTestFromFile("unique-per-realm-unmapped-args");
}
