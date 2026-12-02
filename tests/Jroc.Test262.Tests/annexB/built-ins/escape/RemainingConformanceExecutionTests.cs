namespace Jroc.Test262.Tests.annexB.built_ins.escape;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/escape") { }

    [Fact(DisplayName = "argument_bigint.js")]
    public Task Port_argument_bigint() => ExecutionTestFromFile("argument_bigint");

    [Fact(DisplayName = "argument_types.js")]
    public Task Port_argument_types() => ExecutionTestFromFile("argument_types");

    [Fact(DisplayName = "empty-string.js")]
    public Task Port_empty_string() => ExecutionTestFromFile("empty-string");

    [Fact(DisplayName = "escape-above-astral.js")]
    public Task Port_escape_above_astral() => ExecutionTestFromFile("escape-above-astral");

    [Fact(DisplayName = "escape-above.js")]
    public Task Port_escape_above() => ExecutionTestFromFile("escape-above");

    [Fact(DisplayName = "escape-below.js")]
    public Task Port_escape_below() => ExecutionTestFromFile("escape-below");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "to-primitive-err.js")]
    public Task Port_to_primitive_err() => ExecutionTestFromFile("to-primitive-err");

    [Fact(DisplayName = "to-primitive-observe.js")]
    public Task Port_to_primitive_observe() => ExecutionTestFromFile("to-primitive-observe");

    [Fact(DisplayName = "to-string-err-symbol.js")]
    public Task Port_to_string_err_symbol() => ExecutionTestFromFile("to-string-err-symbol");

    [Fact(DisplayName = "to-string-err.js")]
    public Task Port_to_string_err() => ExecutionTestFromFile("to-string-err");

    [Fact(DisplayName = "to-string-observe.js")]
    public Task Port_to_string_observe() => ExecutionTestFromFile("to-string-observe");

    [Fact(DisplayName = "unmodified.js")]
    public Task Port_unmodified() => ExecutionTestFromFile("unmodified");
}
