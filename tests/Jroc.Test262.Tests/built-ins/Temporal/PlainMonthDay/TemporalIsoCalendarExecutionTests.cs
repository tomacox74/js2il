using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainMonthDay;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainMonthDay") { }

    [Fact(DisplayName = "argument-convert.js")]
    public Task Port_argument_convert() => ExecutionTestFromFile("argument-convert");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "calendar-always.js")]
    public Task Port_calendar_always() => ExecutionTestFromFile("calendar-always");

    [Fact(DisplayName = "subclass.js")]
    public Task Port_subclass() => ExecutionTestFromFile("subclass");
}
