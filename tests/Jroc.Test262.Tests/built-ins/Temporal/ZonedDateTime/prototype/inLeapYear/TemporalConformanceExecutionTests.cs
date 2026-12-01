using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.inLeapYear;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.inLeapYear") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
