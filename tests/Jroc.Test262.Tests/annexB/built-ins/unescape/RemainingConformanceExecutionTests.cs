namespace Jroc.Test262.Tests.annexB.built_ins.unescape;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/unescape") { }

    [Fact(DisplayName = "argument_bigint.js")]
    public Task Port_argument_bigint() => ExecutionTestFromFile("argument_bigint");

    [Fact(DisplayName = "argument_types.js")]
    public Task Port_argument_types() => ExecutionTestFromFile("argument_types");

    [Fact(DisplayName = "empty-string.js")]
    public Task Port_empty_string() => ExecutionTestFromFile("empty-string");

    [Fact(DisplayName = "four-ignore-bad-u.js")]
    public Task Port_four_ignore_bad_u() => ExecutionTestFromFile("four-ignore-bad-u");

    [Fact(DisplayName = "four-ignore-end-str.js")]
    public Task Port_four_ignore_end_str() => ExecutionTestFromFile("four-ignore-end-str");

    [Fact(DisplayName = "four-ignore-non-hex.js")]
    public Task Port_four_ignore_non_hex() => ExecutionTestFromFile("four-ignore-non-hex");

    [Fact(DisplayName = "four.js")]
    public Task Port_four() => ExecutionTestFromFile("four");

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

    [Fact(DisplayName = "two-ignore-end-str.js")]
    public Task Port_two_ignore_end_str() => ExecutionTestFromFile("two-ignore-end-str");

    [Fact(DisplayName = "two-ignore-non-hex.js")]
    public Task Port_two_ignore_non_hex() => ExecutionTestFromFile("two-ignore-non-hex");

    [Fact(DisplayName = "two.js")]
    public Task Port_two() => ExecutionTestFromFile("two");
}
