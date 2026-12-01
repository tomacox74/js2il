using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.offsetNanoseconds;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.offsetNanoseconds") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");
}
