using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainYearMonth.prototype.subtract;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainYearMonth.prototype.subtract") { }

    [Fact(DisplayName = "argument-duration-max.js")]
    public Task Port_argument_duration_max() => ExecutionTestFromFile("argument-duration-max");

    [Fact(DisplayName = "argument-duration-object.js")]
    public Task Port_argument_duration_object() => ExecutionTestFromFile("argument-duration-object");

    [Fact(DisplayName = "argument-duration-out-of-range.js")]
    public Task Port_argument_duration_out_of_range() => ExecutionTestFromFile("argument-duration-out-of-range");

    [Fact(DisplayName = "argument-invalid-property.js")]
    public Task Port_argument_invalid_property() => ExecutionTestFromFile("argument-invalid-property");

    [Fact(DisplayName = "argument-lower-units.js")]
    public Task Port_argument_lower_units() => ExecutionTestFromFile("argument-lower-units");

    [Fact(DisplayName = "argument-mixed-sign.js")]
    public Task Port_argument_mixed_sign() => ExecutionTestFromFile("argument-mixed-sign");

    [Fact(DisplayName = "argument-not-object.js")]
    public Task Port_argument_not_object() => ExecutionTestFromFile("argument-not-object");

    [Fact(DisplayName = "argument-object.js")]
    public Task Port_argument_object() => ExecutionTestFromFile("argument-object");

    [Fact(DisplayName = "argument-propertybag-optional-properties.js")]
    public Task Port_argument_propertybag_optional_properties() => ExecutionTestFromFile("argument-propertybag-optional-properties");

    [Fact(DisplayName = "argument-singular-properties.js")]
    public Task Port_argument_singular_properties() => ExecutionTestFromFile("argument-singular-properties");

    [Fact(DisplayName = "argument-string.js")]
    public Task Port_argument_string() => ExecutionTestFromFile("argument-string");

    [Fact(DisplayName = "blank-duration.js")]
    public Task Port_blank_duration() => ExecutionTestFromFile("blank-duration");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin-calendar-no-array-iteration.js")]
    public Task Port_builtin_calendar_no_array_iteration() => ExecutionTestFromFile("builtin-calendar-no-array-iteration");

    [Fact(DisplayName = "end-of-month-out-of-range.js")]
    public Task Port_end_of_month_out_of_range() => ExecutionTestFromFile("end-of-month-out-of-range");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "limits.js")]
    public Task Port_limits() => ExecutionTestFromFile("limits");

    [Fact(DisplayName = "negative-infinity-throws-rangeerror.js")]
    public Task Port_negative_infinity_throws_rangeerror() => ExecutionTestFromFile("negative-infinity-throws-rangeerror");

    [Fact(DisplayName = "non-integer-throws-rangeerror.js")]
    public Task Port_non_integer_throws_rangeerror() => ExecutionTestFromFile("non-integer-throws-rangeerror");

    [Fact(DisplayName = "options-invalid.js")]
    public Task Port_options_invalid() => ExecutionTestFromFile("options-invalid");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "overflow-invalid-string.js")]
    public Task Port_overflow_invalid_string() => ExecutionTestFromFile("overflow-invalid-string");

    [Fact(DisplayName = "overflow-subtracting-months-from-min-year.js")]
    public Task Port_overflow_subtracting_months_from_min_year() => ExecutionTestFromFile("overflow-subtracting-months-from-min-year");

    [Fact(DisplayName = "overflow-undefined.js")]
    public Task Port_overflow_undefined() => ExecutionTestFromFile("overflow-undefined");

    [Fact(DisplayName = "overflow-wrong-type.js")]
    public Task Port_overflow_wrong_type() => ExecutionTestFromFile("overflow-wrong-type");

    [Fact(DisplayName = "overflow.js")]
    public Task Port_overflow() => ExecutionTestFromFile("overflow");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "subtract-from-last-representable-month.js")]
    public Task Port_subtract_from_last_representable_month() => ExecutionTestFromFile("subtract-from-last-representable-month");

    [Fact(DisplayName = "throws-if-year-outside-valid-iso-range.js")]
    public Task Port_throws_if_year_outside_valid_iso_range() => ExecutionTestFromFile("throws-if-year-outside-valid-iso-range");
}
