using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.round;

public sealed class TemporalNextConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalNextConformanceExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.round") { }

    [Fact(DisplayName = "balance.js")]
    public Task Port_balance() => ExecutionTestFromFile("balance");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "limits.js")]
    public Task Port_limits() => ExecutionTestFromFile("limits");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "negative-time.js")]
    public Task Port_negative_time() => ExecutionTestFromFile("negative-time");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "rounding-direction.js")]
    public Task Port_rounding_direction() => ExecutionTestFromFile("rounding-direction");

    [Fact(DisplayName = "roundingincrement-divides.js")]
    public Task Port_roundingincrement_divides() => ExecutionTestFromFile("roundingincrement-divides");

    [Fact(DisplayName = "roundingincrement-does-not-divide.js")]
    public Task Port_roundingincrement_does_not_divide() => ExecutionTestFromFile("roundingincrement-does-not-divide");

    [Fact(DisplayName = "roundingincrement-nan.js")]
    public Task Port_roundingincrement_nan() => ExecutionTestFromFile("roundingincrement-nan");

    [Fact(DisplayName = "roundingincrement-non-integer.js")]
    public Task Port_roundingincrement_non_integer() => ExecutionTestFromFile("roundingincrement-non-integer");

    [Fact(DisplayName = "roundingincrement-one-day.js")]
    public Task Port_roundingincrement_one_day() => ExecutionTestFromFile("roundingincrement-one-day");

    [Fact(DisplayName = "roundingincrement-out-of-range.js")]
    public Task Port_roundingincrement_out_of_range() => ExecutionTestFromFile("roundingincrement-out-of-range");

    [Fact(DisplayName = "roundingincrement-undefined.js")]
    public Task Port_roundingincrement_undefined() => ExecutionTestFromFile("roundingincrement-undefined");

    [Fact(DisplayName = "roundingincrement-wrong-type.js")]
    public Task Port_roundingincrement_wrong_type() => ExecutionTestFromFile("roundingincrement-wrong-type");

    [Fact(DisplayName = "roundingmode-basic.js")]
    public Task Port_roundingmode_basic() => ExecutionTestFromFile("roundingmode-basic");

    [Fact(DisplayName = "roundingmode-ceil.js")]
    public Task Port_roundingmode_ceil() => ExecutionTestFromFile("roundingmode-ceil");

    [Fact(DisplayName = "roundingmode-expand.js")]
    public Task Port_roundingmode_expand() => ExecutionTestFromFile("roundingmode-expand");

    [Fact(DisplayName = "roundingmode-floor.js")]
    public Task Port_roundingmode_floor() => ExecutionTestFromFile("roundingmode-floor");

    [Fact(DisplayName = "roundingmode-halfCeil.js")]
    public Task Port_roundingmode_halfCeil() => ExecutionTestFromFile("roundingmode-halfCeil");

    [Fact(DisplayName = "roundingmode-halfEven.js")]
    public Task Port_roundingmode_halfEven() => ExecutionTestFromFile("roundingmode-halfEven");

    [Fact(DisplayName = "roundingmode-halfExpand.js")]
    public Task Port_roundingmode_halfExpand() => ExecutionTestFromFile("roundingmode-halfExpand");

    [Fact(DisplayName = "roundingmode-halfFloor.js")]
    public Task Port_roundingmode_halfFloor() => ExecutionTestFromFile("roundingmode-halfFloor");

    [Fact(DisplayName = "roundingmode-halfTrunc.js")]
    public Task Port_roundingmode_halfTrunc() => ExecutionTestFromFile("roundingmode-halfTrunc");

    [Fact(DisplayName = "roundingmode-halfexpand-is-default.js")]
    public Task Port_roundingmode_halfexpand_is_default() => ExecutionTestFromFile("roundingmode-halfexpand-is-default");

    [Fact(DisplayName = "roundingmode-invalid-string.js")]
    public Task Port_roundingmode_invalid_string() => ExecutionTestFromFile("roundingmode-invalid-string");

    [Fact(DisplayName = "roundingmode-trunc.js")]
    public Task Port_roundingmode_trunc() => ExecutionTestFromFile("roundingmode-trunc");

    [Fact(DisplayName = "roundingmode-undefined.js")]
    public Task Port_roundingmode_undefined() => ExecutionTestFromFile("roundingmode-undefined");

    [Fact(DisplayName = "roundingmode-wrong-type.js")]
    public Task Port_roundingmode_wrong_type() => ExecutionTestFromFile("roundingmode-wrong-type");

    [Fact(DisplayName = "roundto-invalid-string.js")]
    public Task Port_roundto_invalid_string() => ExecutionTestFromFile("roundto-invalid-string");

    [Fact(DisplayName = "smallestunit-invalid-string.js")]
    public Task Port_smallestunit_invalid_string() => ExecutionTestFromFile("smallestunit-invalid-string");

    [Fact(DisplayName = "smallestunit-plurals-accepted.js")]
    public Task Port_smallestunit_plurals_accepted() => ExecutionTestFromFile("smallestunit-plurals-accepted");

    [Fact(DisplayName = "smallestunit-string-shorthand.js")]
    public Task Port_smallestunit_string_shorthand() => ExecutionTestFromFile("smallestunit-string-shorthand");

    [Fact(DisplayName = "smallestunit-wrong-type.js")]
    public Task Port_smallestunit_wrong_type() => ExecutionTestFromFile("smallestunit-wrong-type");

    [Fact(DisplayName = "string-shorthand-no-object-prototype-pollution.js")]
    public Task Port_string_shorthand_no_object_prototype_pollution() => ExecutionTestFromFile("string-shorthand-no-object-prototype-pollution");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "throws-argument-object-insufficient-data.js")]
    public Task Port_throws_argument_object_insufficient_data() => ExecutionTestFromFile("throws-argument-object-insufficient-data");

    [Fact(DisplayName = "throws-argument-object.js")]
    public Task Port_throws_argument_object() => ExecutionTestFromFile("throws-argument-object");

    [Fact(DisplayName = "throws-no-argument.js")]
    public Task Port_throws_no_argument() => ExecutionTestFromFile("throws-no-argument");

    [Fact(DisplayName = "throws-undefined.js")]
    public Task Port_throws_undefined() => ExecutionTestFromFile("throws-undefined");
}
