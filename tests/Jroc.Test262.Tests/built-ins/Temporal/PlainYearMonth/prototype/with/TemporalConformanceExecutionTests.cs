using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.with;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.with") { }

    [Fact(DisplayName = "yearmonthlike-invalid.js")]
    public Task Port_yearmonthlike_invalid() => ExecutionTestFromFile("yearmonthlike-invalid");
}
