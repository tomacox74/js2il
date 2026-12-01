using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.toInstant;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.toInstant") { }

    [Fact(DisplayName = "recent-date.js")]
    public Task Port_recent_date() => ExecutionTestFromFile("recent-date");

    [Fact(DisplayName = "year-zero-leap-day.js")]
    public Task Port_year_zero_leap_day() => ExecutionTestFromFile("year-zero-leap-day");
}
