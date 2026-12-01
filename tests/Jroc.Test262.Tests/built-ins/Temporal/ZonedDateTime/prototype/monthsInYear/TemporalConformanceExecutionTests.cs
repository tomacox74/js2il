using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.monthsInYear;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.monthsInYear") { }

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
