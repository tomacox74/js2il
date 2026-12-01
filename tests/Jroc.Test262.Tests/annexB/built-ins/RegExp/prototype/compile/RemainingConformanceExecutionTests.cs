namespace Jroc.Test262.Tests.annexB.built_ins.RegExp.prototype.compile;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp/prototype/compile") { }

    [Fact(DisplayName = "this-subclass-instance.js")]
    public Task Port_this_subclass_instance() => ExecutionTestFromFile("this-subclass-instance");

    [Fact(DisplayName = "B.RegExp.prototype.compile.js")]
    public Task Port_B_RegExp_prototype_compile() => ExecutionTestFromFile("B.RegExp.prototype.compile");

    [Fact(DisplayName = "duplicate-named-capturing-groups-syntax.js")]
    public Task Port_duplicate_named_capturing_groups_syntax() => ExecutionTestFromFile("duplicate-named-capturing-groups-syntax");

    [Fact(DisplayName = "flags-string-invalid.js")]
    public Task Port_flags_string_invalid() => ExecutionTestFromFile("flags-string-invalid");

    [Fact(DisplayName = "flags-to-string-err.js")]
    public Task Port_flags_to_string_err() => ExecutionTestFromFile("flags-to-string-err");

    [Fact(DisplayName = "flags-to-string.js")]
    public Task Port_flags_to_string() => ExecutionTestFromFile("flags-to-string");

    [Fact(DisplayName = "flags-undefined.js")]
    public Task Port_flags_undefined() => ExecutionTestFromFile("flags-undefined");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "pattern-regexp-distinct.js")]
    public Task Port_pattern_regexp_distinct() => ExecutionTestFromFile("pattern-regexp-distinct");

    [Fact(DisplayName = "pattern-regexp-flags-defined.js")]
    public Task Port_pattern_regexp_flags_defined() => ExecutionTestFromFile("pattern-regexp-flags-defined");

    [Fact(DisplayName = "pattern-regexp-immutable-lastindex.js")]
    public Task Port_pattern_regexp_immutable_lastindex() => ExecutionTestFromFile("pattern-regexp-immutable-lastindex");

    [Fact(DisplayName = "pattern-regexp-props.js")]
    public Task Port_pattern_regexp_props() => ExecutionTestFromFile("pattern-regexp-props");

    [Fact(DisplayName = "pattern-regexp-same.js")]
    public Task Port_pattern_regexp_same() => ExecutionTestFromFile("pattern-regexp-same");

    [Fact(DisplayName = "pattern-string-invalid-u.js")]
    public Task Port_pattern_string_invalid_u() => ExecutionTestFromFile("pattern-string-invalid-u");

    [Fact(DisplayName = "pattern-string-invalid.js")]
    public Task Port_pattern_string_invalid() => ExecutionTestFromFile("pattern-string-invalid");

    [Fact(DisplayName = "pattern-string-u.js")]
    public Task Port_pattern_string_u() => ExecutionTestFromFile("pattern-string-u");

    [Fact(DisplayName = "pattern-string.js")]
    public Task Port_pattern_string() => ExecutionTestFromFile("pattern-string");

    [Fact(DisplayName = "pattern-to-string-err.js")]
    public Task Port_pattern_to_string_err() => ExecutionTestFromFile("pattern-to-string-err");

    [Fact(DisplayName = "pattern-undefined.js")]
    public Task Port_pattern_undefined() => ExecutionTestFromFile("pattern-undefined");

    [Fact(DisplayName = "this-cross-realm-instance.js")]
    public Task Port_this_cross_realm_instance() => ExecutionTestFromFile("this-cross-realm-instance");

    [Fact(DisplayName = "this-not-object.js")]
    public Task Port_this_not_object() => ExecutionTestFromFile("this-not-object");

    [Fact(DisplayName = "this-obj-not-regexp.js")]
    public Task Port_this_obj_not_regexp() => ExecutionTestFromFile("this-obj-not-regexp");
}
