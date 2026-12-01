using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.from;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.from") { }

    [Fact(DisplayName = "argument-propertybag-function-object.js")]
    public Task Port_argument_propertybag_function_object() => ExecutionTestFromFile("argument-propertybag-function-object");

    [Fact(DisplayName = "argument-propertybag-ignores-incorrect-properties.js")]
    public Task Port_argument_propertybag_ignores_incorrect_properties() => ExecutionTestFromFile("argument-propertybag-ignores-incorrect-properties");

    [Fact(DisplayName = "argument-propertybag-invalid-offset-string.js")]
    public Task Port_argument_propertybag_invalid_offset_string() => ExecutionTestFromFile("argument-propertybag-invalid-offset-string");

    [Fact(DisplayName = "argument-propertybag-monthcode-month.js")]
    public Task Port_argument_propertybag_monthcode_month() => ExecutionTestFromFile("argument-propertybag-monthcode-month");

    [Fact(DisplayName = "argument-propertybag-timezone-object.js")]
    public Task Port_argument_propertybag_timezone_object() => ExecutionTestFromFile("argument-propertybag-timezone-object");

    [Fact(DisplayName = "argument-string-basic-and-extended-format.js")]
    public Task Port_argument_string_basic_and_extended_format() => ExecutionTestFromFile("argument-string-basic-and-extended-format");

    [Fact(DisplayName = "argument-string-decimal-places.js")]
    public Task Port_argument_string_decimal_places() => ExecutionTestFromFile("argument-string-decimal-places");

    [Fact(DisplayName = "argument-string-negative-extended-year.js")]
    public Task Port_argument_string_negative_extended_year() => ExecutionTestFromFile("argument-string-negative-extended-year");

    [Fact(DisplayName = "argument-string-optional-parts.js")]
    public Task Port_argument_string_optional_parts() => ExecutionTestFromFile("argument-string-optional-parts");

    [Fact(DisplayName = "argument-string-variant-decimal-separator.js")]
    public Task Port_argument_string_variant_decimal_separator() => ExecutionTestFromFile("argument-string-variant-decimal-separator");

    [Fact(DisplayName = "monthcode-invalid.js")]
    public Task Port_monthcode_invalid() => ExecutionTestFromFile("monthcode-invalid");

    [Fact(DisplayName = "negative-month-or-day.js")]
    public Task Port_negative_month_or_day() => ExecutionTestFromFile("negative-month-or-day");

    [Fact(DisplayName = "no-fractional-minutes-hours.js")]
    public Task Port_no_fractional_minutes_hours() => ExecutionTestFromFile("no-fractional-minutes-hours");

    [Fact(DisplayName = "observable-get-overflow-argument-primitive.js")]
    public Task Port_observable_get_overflow_argument_primitive() => ExecutionTestFromFile("observable-get-overflow-argument-primitive");

    [Fact(DisplayName = "observable-get-overflow-argument-string-invalid.js")]
    public Task Port_observable_get_overflow_argument_string_invalid() => ExecutionTestFromFile("observable-get-overflow-argument-string-invalid");

    [Fact(DisplayName = "offset-does-not-match-iana-time-zone.js")]
    public Task Port_offset_does_not_match_iana_time_zone() => ExecutionTestFromFile("offset-does-not-match-iana-time-zone");

    [Fact(DisplayName = "offset-invalid-string.js")]
    public Task Port_offset_invalid_string() => ExecutionTestFromFile("offset-invalid-string");

    [Fact(DisplayName = "offset-overrides-critical-flag.js")]
    public Task Port_offset_overrides_critical_flag() => ExecutionTestFromFile("offset-overrides-critical-flag");

    [Fact(DisplayName = "offset-undefined.js")]
    public Task Port_offset_undefined() => ExecutionTestFromFile("offset-undefined");

    [Fact(DisplayName = "offset-wrong-type.js")]
    public Task Port_offset_wrong_type() => ExecutionTestFromFile("offset-wrong-type");

    [Fact(DisplayName = "options-object.js")]
    public Task Port_options_object() => ExecutionTestFromFile("options-object");

    [Fact(DisplayName = "options-wrong-type.js")]
    public Task Port_options_wrong_type() => ExecutionTestFromFile("options-wrong-type");

    [Fact(DisplayName = "overflow-invalid-string.js")]
    public Task Port_overflow_invalid_string() => ExecutionTestFromFile("overflow-invalid-string");

    [Fact(DisplayName = "overflow-options.js")]
    public Task Port_overflow_options() => ExecutionTestFromFile("overflow-options");

    [Fact(DisplayName = "overflow-undefined.js")]
    public Task Port_overflow_undefined() => ExecutionTestFromFile("overflow-undefined");

    [Fact(DisplayName = "overflow-wrong-type.js")]
    public Task Port_overflow_wrong_type() => ExecutionTestFromFile("overflow-wrong-type");

    [Fact(DisplayName = "roundtrip-from-property-bag.js")]
    public Task Port_roundtrip_from_property_bag() => ExecutionTestFromFile("roundtrip-from-property-bag");

    [Fact(DisplayName = "roundtrip-from-string.js")]
    public Task Port_roundtrip_from_string() => ExecutionTestFromFile("roundtrip-from-string");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "timezone-case-insensitive.js")]
    public Task Port_timezone_case_insensitive() => ExecutionTestFromFile("timezone-case-insensitive");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
