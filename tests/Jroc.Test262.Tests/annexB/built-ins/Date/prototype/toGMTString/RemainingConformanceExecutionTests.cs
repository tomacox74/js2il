namespace Jroc.Test262.Tests.annexB.built_ins.Date.prototype.toGMTString;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/Date/prototype/toGMTString") { }

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");
}
