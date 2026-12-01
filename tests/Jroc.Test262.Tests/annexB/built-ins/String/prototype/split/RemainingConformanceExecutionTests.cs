namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.split;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/split") { }

    [Fact(DisplayName = "custom-splitter-emulates-undefined.js")]
    public Task Port_custom_splitter_emulates_undefined() => ExecutionTestFromFile("custom-splitter-emulates-undefined");
}
