namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.trimRight;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/trimRight") { }

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "reference-trimEnd.js")]
    public Task Port_reference_trimEnd() => ExecutionTestFromFile("reference-trimEnd");
}
