namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.replace;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/replace") { }

    [Fact(DisplayName = "custom-replacer-emulates-undefined.js")]
    public Task Port_custom_replacer_emulates_undefined() => ExecutionTestFromFile("custom-replacer-emulates-undefined");
}
