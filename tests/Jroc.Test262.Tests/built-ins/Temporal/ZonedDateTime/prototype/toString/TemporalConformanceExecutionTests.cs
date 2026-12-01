using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.toString;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.toString") { }

    [Fact(DisplayName = "offset-auto.js")]
    public Task Port_offset_auto() => ExecutionTestFromFile("offset-auto");

    [Fact(DisplayName = "offset-never.js")]
    public Task Port_offset_never() => ExecutionTestFromFile("offset-never");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");
}
