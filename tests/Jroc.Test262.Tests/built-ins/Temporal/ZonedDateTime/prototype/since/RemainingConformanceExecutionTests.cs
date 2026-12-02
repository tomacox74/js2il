using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.since;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Temporal/ZonedDateTime/prototype/since") { }

    [Fact(DisplayName = "argument-string-date-with-utc-offset.js")]
    public Task Port_argument_string_date_with_utc_offset() => ExecutionTestFromFile("argument-string-date-with-utc-offset");
}
