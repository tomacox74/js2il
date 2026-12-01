namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.strike;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/strike") { }

    [Fact(DisplayName = "B.2.3.12.js")]
    public Task Port_B_2_3_12() => ExecutionTestFromFile("B.2.3.12");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "this-val-tostring-err.js")]
    public Task Port_this_val_tostring_err() => ExecutionTestFromFile("this-val-tostring-err");
}
