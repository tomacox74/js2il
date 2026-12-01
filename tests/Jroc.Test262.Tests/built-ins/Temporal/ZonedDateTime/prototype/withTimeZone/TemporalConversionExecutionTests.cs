using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.withTimeZone;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.withTimeZone") { }

    [Fact(DisplayName = "preserves-instant.js")]
    public Task Port_preserves_instant() => ExecutionTestFromFile("preserves-instant");

    [Fact(DisplayName = "timezone-string-datetime.js")]
    public Task Port_timezone_string_datetime() => ExecutionTestFromFile("timezone-string-datetime");
}
