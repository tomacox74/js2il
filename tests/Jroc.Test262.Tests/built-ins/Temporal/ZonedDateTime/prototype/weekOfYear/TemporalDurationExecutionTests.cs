using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.weekOfYear;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.weekOfYear") { }

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");
}
