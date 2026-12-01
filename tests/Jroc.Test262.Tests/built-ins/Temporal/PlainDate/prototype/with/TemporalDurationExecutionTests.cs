using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDate.prototype.with;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.PlainDate.prototype.with") { }

    [Fact(DisplayName = "plaindatelike-invalid.js")]
    public Task Port_plaindatelike_invalid() => ExecutionTestFromFile("plaindatelike-invalid");
}
