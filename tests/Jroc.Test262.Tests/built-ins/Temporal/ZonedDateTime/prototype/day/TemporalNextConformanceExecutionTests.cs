using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.day;

public sealed class TemporalNextConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalNextConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.day") { }

    [Fact(DisplayName = "balance-negative-time-units.js")]
    public Task Port_balance_negative_time_units() => ExecutionTestFromFile("balance-negative-time-units");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
