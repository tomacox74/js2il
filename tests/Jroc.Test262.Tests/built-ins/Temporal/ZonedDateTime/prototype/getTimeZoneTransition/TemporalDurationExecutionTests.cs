using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.getTimeZoneTransition;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.getTimeZoneTransition") { }

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "direction-undefined.js")]
    public Task Port_direction_undefined() => ExecutionTestFromFile("direction-undefined");

    [Fact(DisplayName = "direction-wrong-type.js")]
    public Task Port_direction_wrong_type() => ExecutionTestFromFile("direction-wrong-type");

    [Fact(DisplayName = "offset-timezone-no-transitions.js")]
    public Task Port_offset_timezone_no_transitions() => ExecutionTestFromFile("offset-timezone-no-transitions");

    [Fact(DisplayName = "options-undefined.js")]
    public Task Port_options_undefined() => ExecutionTestFromFile("options-undefined");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "utc-no-transitions.js")]
    public Task Port_utc_no_transitions() => ExecutionTestFromFile("utc-no-transitions");

    [Fact(DisplayName = "wrong-string.js")]
    public Task Port_wrong_string() => ExecutionTestFromFile("wrong-string");

    [Fact(DisplayName = "wrong-type.js")]
    public Task Port_wrong_type() => ExecutionTestFromFile("wrong-type");
}
