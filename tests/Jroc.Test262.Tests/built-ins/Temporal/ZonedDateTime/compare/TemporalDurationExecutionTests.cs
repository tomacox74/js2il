using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.compare;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.compare") { }

    [Fact(DisplayName = "argument-propertybag-invalid-offset-string.js")]
    public Task Port_argument_propertybag_invalid_offset_string() => ExecutionTestFromFile("argument-propertybag-invalid-offset-string");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");
}
