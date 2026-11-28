using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.microsecond;

public sealed class TemporalNextConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalNextConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.microsecond") { }

    [Fact(DisplayName = "balance-negative-time-units.js")]
    public Task Port_balance_negative_time_units() => ExecutionTestFromFile("balance-negative-time-units");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "negative-epochnanoseconds.js")]
    public Task Port_negative_epochnanoseconds() => ExecutionTestFromFile("negative-epochnanoseconds");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
