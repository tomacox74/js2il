using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth") { }

    [Fact(DisplayName = "argument-convert.js")]
    public Task Port_argument_convert() => ExecutionTestFromFile("argument-convert");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "calendar-always.js")]
    public Task Port_calendar_always() => ExecutionTestFromFile("calendar-always");

    [Fact(DisplayName = "limits.js")]
    public Task Port_limits() => ExecutionTestFromFile("limits");

    [Fact(DisplayName = "subclass.js")]
    public Task Port_subclass() => ExecutionTestFromFile("subclass");
}
