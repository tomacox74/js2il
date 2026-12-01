using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainMonthDay.prototype.with;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.PlainMonthDay.prototype.with") { }

    [Fact(DisplayName = "monthdaylike-invalid.js")]
    public Task Port_monthdaylike_invalid() => ExecutionTestFromFile("monthdaylike-invalid");
}
