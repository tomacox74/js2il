using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.eval;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.eval") { }

    [Fact(DisplayName = "length-enumerable.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_length_enumerable() => ExecutionTestFromFile("length-enumerable");

    [Fact(DisplayName = "length-non-configurable.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_length_non_configurable() => ExecutionTestFromFile("length-non-configurable");

    [Fact(DisplayName = "length-non-writable.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_length_non_writable() => ExecutionTestFromFile("length-non-writable");

    [Fact(DisplayName = "length-value.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_length_value() => ExecutionTestFromFile("length-value");

    [Fact(DisplayName = "name.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "no-construct.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_no_construct() => ExecutionTestFromFile("no-construct");

    [Fact(DisplayName = "no-proto.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_no_proto() => ExecutionTestFromFile("no-proto");

    [Fact(DisplayName = "not-a-constructor.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "private-identifiers-not-empty.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_private_identifiers_not_empty() => ExecutionTestFromFile("private-identifiers-not-empty");

    [Fact(DisplayName = "prop-desc.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
