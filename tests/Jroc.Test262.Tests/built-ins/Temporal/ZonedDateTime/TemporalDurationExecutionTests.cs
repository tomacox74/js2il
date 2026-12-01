using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime") { }

    [Fact(DisplayName = "construction-and-properties.js")]
    public Task Port_construction_and_properties() => ExecutionTestFromFile("construction-and-properties");
}
