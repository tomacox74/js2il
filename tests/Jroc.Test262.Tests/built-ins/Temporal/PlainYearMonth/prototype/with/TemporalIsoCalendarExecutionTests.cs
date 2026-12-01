using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.with;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.with") { }

    [Fact(DisplayName = "argument-calendar-field.js")]
    public Task Port_argument_calendar_field() => ExecutionTestFromFile("argument-calendar-field");

    [Fact(DisplayName = "argument-missing-fields.js")]
    public Task Port_argument_missing_fields() => ExecutionTestFromFile("argument-missing-fields");

    [Fact(DisplayName = "argument-timezone-field.js")]
    public Task Port_argument_timezone_field() => ExecutionTestFromFile("argument-timezone-field");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "copy-properties-not-undefined.js")]
    public Task Port_copy_properties_not_undefined() => ExecutionTestFromFile("copy-properties-not-undefined");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-undefined.js")]
    public Task Port_options_undefined() => ExecutionTestFromFile("options-undefined");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "overflow-invalid-string.js")]
    public Task Port_overflow_invalid_string() => ExecutionTestFromFile("overflow-invalid-string");

    [Fact(DisplayName = "overflow-undefined.js")]
    public Task Port_overflow_undefined() => ExecutionTestFromFile("overflow-undefined");

    [Fact(DisplayName = "overflow-wrong-type.js")]
    public Task Port_overflow_wrong_type() => ExecutionTestFromFile("overflow-wrong-type");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");
}
