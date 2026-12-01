using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.with;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.with") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "constrain-day.js")]
    public Task Port_constrain_day() => ExecutionTestFromFile("constrain-day");

    [Fact(DisplayName = "copy-properties-not-undefined.js")]
    public Task Port_copy_properties_not_undefined() => ExecutionTestFromFile("copy-properties-not-undefined");

    [Fact(DisplayName = "disambiguation-invalid-string.js")]
    public Task Port_disambiguation_invalid_string() => ExecutionTestFromFile("disambiguation-invalid-string");
}
