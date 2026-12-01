namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.search;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/search") { }

    [Fact(DisplayName = "custom-searcher-emulates-undefined.js")]
    public Task Port_custom_searcher_emulates_undefined() => ExecutionTestFromFile("custom-searcher-emulates-undefined");
}
