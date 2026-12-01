namespace Jroc.Test262.Tests.annexB.built_ins.RegExp.prototype.compile;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp/prototype/compile") { }

    [Fact(DisplayName = "this-subclass-instance.js")]
    public Task Port_this_subclass_instance() => ExecutionTestFromFile("this-subclass-instance");
}
