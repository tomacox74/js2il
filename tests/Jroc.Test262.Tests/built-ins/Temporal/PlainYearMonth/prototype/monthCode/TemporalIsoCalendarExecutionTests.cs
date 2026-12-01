using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.monthCode;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.monthCode") { }

    [Fact(DisplayName = "no-leap-months.js")]
    public Task Port_no_leap_months() => ExecutionTestFromFile("no-leap-months");
}
