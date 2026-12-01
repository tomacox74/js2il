using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.with;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.with") { }

    [Fact(DisplayName = "argument-not-object.js")]
    public Task Port_argument_not_object() => ExecutionTestFromFile("argument-not-object");

    [Fact(DisplayName = "argument-object-insufficient-data.js")]
    public Task Port_argument_object_insufficient_data() => ExecutionTestFromFile("argument-object-insufficient-data");

    [Fact(DisplayName = "basic-year-month-day.js")]
    public Task Port_basic_year_month_day() => ExecutionTestFromFile("basic-year-month-day");

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "calendar-throws.js")]
    public Task Port_calendar_throws() => ExecutionTestFromFile("calendar-throws");

    [Fact(DisplayName = "constrain-day.js")]
    public Task Port_constrain_day() => ExecutionTestFromFile("constrain-day");

    [Fact(DisplayName = "copy-properties-not-undefined.js")]
    public Task Port_copy_properties_not_undefined() => ExecutionTestFromFile("copy-properties-not-undefined");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "month-and-monthcode-must-agree.js")]
    public Task Port_month_and_monthcode_must_agree() => ExecutionTestFromFile("month-and-monthcode-must-agree");

    [Fact(DisplayName = "multiple-unrecognized-properties-ignored.js")]
    public Task Port_multiple_unrecognized_properties_ignored() => ExecutionTestFromFile("multiple-unrecognized-properties-ignored");

    [Fact(DisplayName = "options-empty.js")]
    public Task Port_options_empty() => ExecutionTestFromFile("options-empty");

    [Fact(DisplayName = "options-invalid.js")]
    public Task Port_options_invalid() => ExecutionTestFromFile("options-invalid");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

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

    [Fact(DisplayName = "string-throws.js")]
    public Task Port_string_throws() => ExecutionTestFromFile("string-throws");

    [Fact(DisplayName = "timezone-throws.js")]
    public Task Port_timezone_throws() => ExecutionTestFromFile("timezone-throws");
}
