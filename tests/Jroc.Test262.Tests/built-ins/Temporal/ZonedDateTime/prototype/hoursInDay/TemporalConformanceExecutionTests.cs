using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.hoursInDay;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.hoursInDay") { }

    [Fact(DisplayName = "get-start-of-day-throws.js")]
    public Task Port_get_start_of_day_throws() => ExecutionTestFromFile("get-start-of-day-throws");

    [Fact(DisplayName = "next-day-out-of-range.js")]
    public Task Port_next_day_out_of_range() => ExecutionTestFromFile("next-day-out-of-range");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
