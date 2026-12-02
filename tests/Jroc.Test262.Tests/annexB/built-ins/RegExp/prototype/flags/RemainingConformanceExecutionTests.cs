namespace Jroc.Test262.Tests.annexB.built_ins.RegExp.prototype.flags;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp/prototype/flags") { }

    [Fact(DisplayName = "order-after-compile.js")]
    public Task Port_order_after_compile() => ExecutionTestFromFile("order-after-compile");
}
