using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.toPlainTime;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.toPlainTime") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "negative-epochnanoseconds.js")]
    public Task Port_negative_epochnanoseconds() => ExecutionTestFromFile("negative-epochnanoseconds");
}
