using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainMonthDay.prototype.valueOf;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainMonthDay.prototype.valueOf") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");
}
