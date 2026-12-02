namespace Jroc.Test262.Tests.annexB.built_ins.RegExp.legacy_accessors.rightContext;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp/legacy-accessors/rightContext") { }

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "this-cross-realm-constructor.js")]
    public Task Port_this_cross_realm_constructor() => ExecutionTestFromFile("this-cross-realm-constructor");

    [Fact(DisplayName = "this-not-regexp-constructor.js")]
    public Task Port_this_not_regexp_constructor() => ExecutionTestFromFile("this-not-regexp-constructor");

    [Fact(DisplayName = "this-subclass-constructor.js")]
    public Task Port_this_subclass_constructor() => ExecutionTestFromFile("this-subclass-constructor");
}
