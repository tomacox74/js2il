namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.matchAll;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/matchAll") { }

    [Fact(DisplayName = "custom-matcher-emulates-undefined.js")]
    public Task Port_custom_matcher_emulates_undefined() => ExecutionTestFromFile("custom-matcher-emulates-undefined");
}
