using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.startOfDay;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.startOfDay") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "throws-if-epoch-nanoseconds-outside-valid-limits.js")]
    public Task Port_throws_if_epoch_nanoseconds_outside_valid_limits() => ExecutionTestFromFile("throws-if-epoch-nanoseconds-outside-valid-limits");
}
