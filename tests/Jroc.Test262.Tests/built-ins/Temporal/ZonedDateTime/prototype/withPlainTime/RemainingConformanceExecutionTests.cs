using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.withPlainTime;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Temporal/ZonedDateTime/prototype/withPlainTime") { }

    [Fact(DisplayName = "argument-string-date-with-utc-offset.js")]
    public Task Port_argument_string_date_with_utc_offset() => ExecutionTestFromFile("argument-string-date-with-utc-offset");

    [Fact(DisplayName = "argument-string-time-zone-annotation.js")]
    public Task Port_argument_string_time_zone_annotation() => ExecutionTestFromFile("argument-string-time-zone-annotation");
}
