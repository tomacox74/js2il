namespace Jroc.Test262.Tests.language.expressions.call;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/expressions/call") { }

    [Fact(DisplayName = "tco-call-args.js")]
    public Task Port_tco_call_args() => ExecutionTestFromFile("tco-call-args");
}
