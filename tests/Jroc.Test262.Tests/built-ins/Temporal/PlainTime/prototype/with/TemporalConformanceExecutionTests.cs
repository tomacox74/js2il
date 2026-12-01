using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainTime.prototype.with;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.PlainTime.prototype.with") { }

    [Fact(DisplayName = "plaintimelike-invalid.js")]
    public Task Port_plaintimelike_invalid() => ExecutionTestFromFile("plaintimelike-invalid");
}
