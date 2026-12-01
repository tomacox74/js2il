using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDate.prototype.with;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainDate.prototype.with") { }

    [Fact(DisplayName = "basic-year-month-day.js")]
    public Task Port_basic_year_month_day() => ExecutionTestFromFile("basic-year-month-day");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "constrain-day.js")]
    public Task Port_constrain_day() => ExecutionTestFromFile("constrain-day");

    [Fact(DisplayName = "constrain-days.js")]
    public Task Port_constrain_days() => ExecutionTestFromFile("constrain-days");

    [Fact(DisplayName = "copy-properties-not-undefined.js")]
    public Task Port_copy_properties_not_undefined() => ExecutionTestFromFile("copy-properties-not-undefined");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "leap-year.js")]
    public Task Port_leap_year() => ExecutionTestFromFile("leap-year");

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

    [Fact(DisplayName = "overflow.js")]
    public Task Port_overflow() => ExecutionTestFromFile("overflow");

    [Fact(DisplayName = "plural-units-ignored.js")]
    public Task Port_plural_units_ignored() => ExecutionTestFromFile("plural-units-ignored");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "time-units-ignored.js")]
    public Task Port_time_units_ignored() => ExecutionTestFromFile("time-units-ignored");
}
