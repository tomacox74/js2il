using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainTime.prototype.with;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.PlainTime.prototype.with") { }

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");
}
