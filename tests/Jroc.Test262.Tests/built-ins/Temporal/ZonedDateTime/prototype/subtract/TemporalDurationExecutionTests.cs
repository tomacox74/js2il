using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.subtract;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.subtract") { }

    [Fact(DisplayName = "argument-duration-max-plus-min-date.js")]
    public Task Port_argument_duration_max_plus_min_date() => ExecutionTestFromFile("argument-duration-max-plus-min-date");

    [Fact(DisplayName = "argument-duration-max.js")]
    public Task Port_argument_duration_max() => ExecutionTestFromFile("argument-duration-max");

    [Fact(DisplayName = "argument-duration-out-of-range.js")]
    public Task Port_argument_duration_out_of_range() => ExecutionTestFromFile("argument-duration-out-of-range");

    [Fact(DisplayName = "argument-invalid-property.js")]
    public Task Port_argument_invalid_property() => ExecutionTestFromFile("argument-invalid-property");

    [Fact(DisplayName = "argument-mixed-sign.js")]
    public Task Port_argument_mixed_sign() => ExecutionTestFromFile("argument-mixed-sign");

    [Fact(DisplayName = "argument-not-object.js")]
    public Task Port_argument_not_object() => ExecutionTestFromFile("argument-not-object");

    [Fact(DisplayName = "argument-propertybag-optional-properties.js")]
    public Task Port_argument_propertybag_optional_properties() => ExecutionTestFromFile("argument-propertybag-optional-properties");

    [Fact(DisplayName = "argument-singular-properties.js")]
    public Task Port_argument_singular_properties() => ExecutionTestFromFile("argument-singular-properties");

    [Fact(DisplayName = "argument-string-fractional-units-rounding-mode.js")]
    public Task Port_argument_string_fractional_units_rounding_mode() => ExecutionTestFromFile("argument-string-fractional-units-rounding-mode");

    [Fact(DisplayName = "argument-string-negative-fractional-units.js")]
    public Task Port_argument_string_negative_fractional_units() => ExecutionTestFromFile("argument-string-negative-fractional-units");

    [Fact(DisplayName = "basic-arithmetic.js")]
    public Task Port_basic_arithmetic() => ExecutionTestFromFile("basic-arithmetic");

    [Fact(DisplayName = "blank-duration.js")]
    public Task Port_blank_duration() => ExecutionTestFromFile("blank-duration");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "casts-argument.js")]
    public Task Port_casts_argument() => ExecutionTestFromFile("casts-argument");

    [Fact(DisplayName = "constrain-when-ambiguous-result.js")]
    public Task Port_constrain_when_ambiguous_result() => ExecutionTestFromFile("constrain-when-ambiguous-result");

    [Fact(DisplayName = "math-order-of-operations-subtract-constrain.js")]
    public Task Port_math_order_of_operations_subtract_constrain() => ExecutionTestFromFile("math-order-of-operations-subtract-constrain");

    [Fact(DisplayName = "math-order-of-operations-subtract-none.js")]
    public Task Port_math_order_of_operations_subtract_none() => ExecutionTestFromFile("math-order-of-operations-subtract-none");

    [Fact(DisplayName = "math-order-of-operations-subtract-reject.js")]
    public Task Port_math_order_of_operations_subtract_reject() => ExecutionTestFromFile("math-order-of-operations-subtract-reject");

    [Fact(DisplayName = "month-boundary.js")]
    public Task Port_month_boundary() => ExecutionTestFromFile("month-boundary");

    [Fact(DisplayName = "negative-epochnanoseconds.js")]
    public Task Port_negative_epochnanoseconds() => ExecutionTestFromFile("negative-epochnanoseconds");

    [Fact(DisplayName = "non-integer-throws-rangeerror.js")]
    public Task Port_non_integer_throws_rangeerror() => ExecutionTestFromFile("non-integer-throws-rangeerror");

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

    [Fact(DisplayName = "subtract-duration-object.js")]
    public Task Port_subtract_duration_object() => ExecutionTestFromFile("subtract-duration-object");
}
