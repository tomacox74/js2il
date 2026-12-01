using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.withCalendar;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.withCalendar") { }

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");
}
