using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.monthCode;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.monthCode") { }

    [Fact(DisplayName = "no-leap-months.js")]
    public Task Port_no_leap_months() => ExecutionTestFromFile("no-leap-months");
}
