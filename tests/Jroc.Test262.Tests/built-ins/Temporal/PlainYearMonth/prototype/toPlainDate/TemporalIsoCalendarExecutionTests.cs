using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.toPlainDate;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.toPlainDate") { }

    [Fact(DisplayName = "argument-not-object.js")]
    public Task Port_argument_not_object() => ExecutionTestFromFile("argument-not-object");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "default-overflow-behaviour.js")]
    public Task Port_default_overflow_behaviour() => ExecutionTestFromFile("default-overflow-behaviour");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "limits.js")]
    public Task Port_limits() => ExecutionTestFromFile("limits");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");
}
