using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.prototype.total;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.Duration.prototype.total") { }

    [Fact(DisplayName = "balance-negative-result.js")]
    public Task Port_balance_negative_result() => ExecutionTestFromFile("balance-negative-result");

    [Fact(DisplayName = "balance-subseconds.js")]
    public Task Port_balance_subseconds() => ExecutionTestFromFile("balance-subseconds");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "no-precision-loss-for-small-units.js")]
    public Task Port_no_precision_loss_for_small_units() => ExecutionTestFromFile("no-precision-loss-for-small-units");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "precision-exact-mathematical-values-1.js")]
    public Task Port_precision_exact_mathematical_values_1() => ExecutionTestFromFile("precision-exact-mathematical-values-1");

    [Fact(DisplayName = "precision-exact-mathematical-values-2.js")]
    public Task Port_precision_exact_mathematical_values_2() => ExecutionTestFromFile("precision-exact-mathematical-values-2");

    [Fact(DisplayName = "precision-exact-mathematical-values-6.js")]
    public Task Port_precision_exact_mathematical_values_6() => ExecutionTestFromFile("precision-exact-mathematical-values-6");

    [Fact(DisplayName = "precision-exact-mathematical-values-7.js")]
    public Task Port_precision_exact_mathematical_values_7() => ExecutionTestFromFile("precision-exact-mathematical-values-7");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "relativeto-fixed-length-units-ignore-relative-date.js")]
    public Task Port_relativeto_fixed_length_units_ignore_relative_date() => ExecutionTestFromFile("relativeto-fixed-length-units-ignore-relative-date");

    [Fact(DisplayName = "relativeto-undefined-throw-on-calendar-units.js")]
    public Task Port_relativeto_undefined_throw_on_calendar_units() => ExecutionTestFromFile("relativeto-undefined-throw-on-calendar-units");

    [Fact(DisplayName = "rounds-calendar-units-in-durations-without-calendar-units.js")]
    public Task Port_rounds_calendar_units_in_durations_without_calendar_units() => ExecutionTestFromFile("rounds-calendar-units-in-durations-without-calendar-units");

    [Fact(DisplayName = "rounds-durations-with-calendar-units.js")]
    public Task Port_rounds_durations_with_calendar_units() => ExecutionTestFromFile("rounds-durations-with-calendar-units");

    [Fact(DisplayName = "string-shorthand-no-object-prototype-pollution.js")]
    public Task Port_string_shorthand_no_object_prototype_pollution() => ExecutionTestFromFile("string-shorthand-no-object-prototype-pollution");

    [Fact(DisplayName = "throws-if-unit-property-missing.js")]
    public Task Port_throws_if_unit_property_missing() => ExecutionTestFromFile("throws-if-unit-property-missing");

    [Fact(DisplayName = "throws-on-disallowed-or-invalid-unit.js")]
    public Task Port_throws_on_disallowed_or_invalid_unit() => ExecutionTestFromFile("throws-on-disallowed-or-invalid-unit");

    [Fact(DisplayName = "total-of-each-unit.js")]
    public Task Port_total_of_each_unit() => ExecutionTestFromFile("total-of-each-unit");

    [Fact(DisplayName = "unit-disallowed-units-string.js")]
    public Task Port_unit_disallowed_units_string() => ExecutionTestFromFile("unit-disallowed-units-string");

    [Fact(DisplayName = "unit-invalid-string.js")]
    public Task Port_unit_invalid_string() => ExecutionTestFromFile("unit-invalid-string");

    [Fact(DisplayName = "unit-plurals-accepted-string.js")]
    public Task Port_unit_plurals_accepted_string() => ExecutionTestFromFile("unit-plurals-accepted-string");

    [Fact(DisplayName = "unit-string-shorthand-string.js")]
    public Task Port_unit_string_shorthand_string() => ExecutionTestFromFile("unit-string-shorthand-string");

    [Fact(DisplayName = "unit-wrong-type.js")]
    public Task Port_unit_wrong_type() => ExecutionTestFromFile("unit-wrong-type");
}
