using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.daysInMonth;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.daysInMonth") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");
}
