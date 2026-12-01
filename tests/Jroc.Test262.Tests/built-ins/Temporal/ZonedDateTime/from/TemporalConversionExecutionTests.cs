using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.from;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.from") { }

    [Fact(DisplayName = "argument-object.js")]
    public Task Port_argument_object() => ExecutionTestFromFile("argument-object");

    [Fact(DisplayName = "argument-propertybag-calendar-case-insensitive.js")]
    public Task Port_argument_propertybag_calendar_case_insensitive() => ExecutionTestFromFile("argument-propertybag-calendar-case-insensitive");

    [Fact(DisplayName = "argument-propertybag-calendar-invalid-iso-string.js")]
    public Task Port_argument_propertybag_calendar_invalid_iso_string() => ExecutionTestFromFile("argument-propertybag-calendar-invalid-iso-string");

    [Fact(DisplayName = "argument-propertybag-calendar-iso-string.js")]
    public Task Port_argument_propertybag_calendar_iso_string() => ExecutionTestFromFile("argument-propertybag-calendar-iso-string");

    [Fact(DisplayName = "argument-propertybag-calendar-leap-second.js")]
    public Task Port_argument_propertybag_calendar_leap_second() => ExecutionTestFromFile("argument-propertybag-calendar-leap-second");

    [Fact(DisplayName = "argument-propertybag-calendar-string.js")]
    public Task Port_argument_propertybag_calendar_string() => ExecutionTestFromFile("argument-propertybag-calendar-string");

    [Fact(DisplayName = "argument-propertybag-calendar-wrong-type.js")]
    public Task Port_argument_propertybag_calendar_wrong_type() => ExecutionTestFromFile("argument-propertybag-calendar-wrong-type");

    [Fact(DisplayName = "argument-propertybag-calendar-year-zero.js")]
    public Task Port_argument_propertybag_calendar_year_zero() => ExecutionTestFromFile("argument-propertybag-calendar-year-zero");

    [Fact(DisplayName = "argument-propertybag-empty-throws.js")]
    public Task Port_argument_propertybag_empty_throws() => ExecutionTestFromFile("argument-propertybag-empty-throws");

    [Fact(DisplayName = "argument-propertybag-offset-not-agreeing-with-timezone.js")]
    public Task Port_argument_propertybag_offset_not_agreeing_with_timezone() => ExecutionTestFromFile("argument-propertybag-offset-not-agreeing-with-timezone");

    [Fact(DisplayName = "argument-propertybag-optional-properties.js")]
    public Task Port_argument_propertybag_optional_properties() => ExecutionTestFromFile("argument-propertybag-optional-properties");

    [Fact(DisplayName = "argument-propertybag-required-correctly-spelled-properties.js")]
    public Task Port_argument_propertybag_required_correctly_spelled_properties() => ExecutionTestFromFile("argument-propertybag-required-correctly-spelled-properties");

    [Fact(DisplayName = "argument-propertybag-required-prop-undefined-throws.js")]
    public Task Port_argument_propertybag_required_prop_undefined_throws() => ExecutionTestFromFile("argument-propertybag-required-prop-undefined-throws");

    [Fact(DisplayName = "argument-propertybag-timezone-string-datetime.js")]
    public Task Port_argument_propertybag_timezone_string_datetime() => ExecutionTestFromFile("argument-propertybag-timezone-string-datetime");

    [Fact(DisplayName = "argument-propertybag-timezone-string-leap-second.js")]
    public Task Port_argument_propertybag_timezone_string_leap_second() => ExecutionTestFromFile("argument-propertybag-timezone-string-leap-second");

    [Fact(DisplayName = "argument-propertybag-timezone-string-multiple-offsets.js")]
    public Task Port_argument_propertybag_timezone_string_multiple_offsets() => ExecutionTestFromFile("argument-propertybag-timezone-string-multiple-offsets");

    [Fact(DisplayName = "argument-propertybag-timezone-string-sub-minute-offset.js")]
    public Task Port_argument_propertybag_timezone_string_sub_minute_offset() => ExecutionTestFromFile("argument-propertybag-timezone-string-sub-minute-offset");

    [Fact(DisplayName = "argument-propertybag-timezone-string-year-zero.js")]
    public Task Port_argument_propertybag_timezone_string_year_zero() => ExecutionTestFromFile("argument-propertybag-timezone-string-year-zero");

    [Fact(DisplayName = "argument-propertybag-timezone-string.js")]
    public Task Port_argument_propertybag_timezone_string() => ExecutionTestFromFile("argument-propertybag-timezone-string");

    [Fact(DisplayName = "argument-propertybag-timezone-wrong-type.js")]
    public Task Port_argument_propertybag_timezone_wrong_type() => ExecutionTestFromFile("argument-propertybag-timezone-wrong-type");

    [Fact(DisplayName = "argument-string-calendar-annotation-invalid-key.js")]
    public Task Port_argument_string_calendar_annotation_invalid_key() => ExecutionTestFromFile("argument-string-calendar-annotation-invalid-key");

    [Fact(DisplayName = "argument-string-calendar-annotation.js")]
    public Task Port_argument_string_calendar_annotation() => ExecutionTestFromFile("argument-string-calendar-annotation");

    [Fact(DisplayName = "argument-string-calendar-case-insensitive.js")]
    public Task Port_argument_string_calendar_case_insensitive() => ExecutionTestFromFile("argument-string-calendar-case-insensitive");

    [Fact(DisplayName = "argument-string-calendar-invalid-iso-string.js")]
    public Task Port_argument_string_calendar_invalid_iso_string() => ExecutionTestFromFile("argument-string-calendar-invalid-iso-string");

    [Fact(DisplayName = "argument-string-critical-unknown-annotation.js")]
    public Task Port_argument_string_critical_unknown_annotation() => ExecutionTestFromFile("argument-string-critical-unknown-annotation");

    [Fact(DisplayName = "argument-string-invalid.js")]
    public Task Port_argument_string_invalid() => ExecutionTestFromFile("argument-string-invalid");

    [Fact(DisplayName = "argument-string-minus-sign.js")]
    public Task Port_argument_string_minus_sign() => ExecutionTestFromFile("argument-string-minus-sign");

    [Fact(DisplayName = "argument-string-multiple-calendar.js")]
    public Task Port_argument_string_multiple_calendar() => ExecutionTestFromFile("argument-string-multiple-calendar");

    [Fact(DisplayName = "argument-string-multiple-time-zone.js")]
    public Task Port_argument_string_multiple_time_zone() => ExecutionTestFromFile("argument-string-multiple-time-zone");

    [Fact(DisplayName = "argument-string-no-junk-at-end.js")]
    public Task Port_argument_string_no_junk_at_end() => ExecutionTestFromFile("argument-string-no-junk-at-end");

    [Fact(DisplayName = "argument-string-start-of-day-not-valid-epoch-nanoseconds.js")]
    public Task Port_argument_string_start_of_day_not_valid_epoch_nanoseconds() => ExecutionTestFromFile("argument-string-start-of-day-not-valid-epoch-nanoseconds");

    [Fact(DisplayName = "argument-string-sub-minute-offset.js")]
    public Task Port_argument_string_sub_minute_offset() => ExecutionTestFromFile("argument-string-sub-minute-offset");

    [Fact(DisplayName = "argument-string-time-separators.js")]
    public Task Port_argument_string_time_separators() => ExecutionTestFromFile("argument-string-time-separators");

    [Fact(DisplayName = "argument-string-time-zone-annotation.js")]
    public Task Port_argument_string_time_zone_annotation() => ExecutionTestFromFile("argument-string-time-zone-annotation");

    [Fact(DisplayName = "argument-string-too-many-decimals.js")]
    public Task Port_argument_string_too_many_decimals() => ExecutionTestFromFile("argument-string-too-many-decimals");

    [Fact(DisplayName = "argument-string-unknown-annotation.js")]
    public Task Port_argument_string_unknown_annotation() => ExecutionTestFromFile("argument-string-unknown-annotation");

    [Fact(DisplayName = "argument-string.js")]
    public Task Port_argument_string() => ExecutionTestFromFile("argument-string");

    [Fact(DisplayName = "argument-wrong-type.js")]
    public Task Port_argument_wrong_type() => ExecutionTestFromFile("argument-wrong-type");

    [Fact(DisplayName = "argument-zoneddatetime.js")]
    public Task Port_argument_zoneddatetime() => ExecutionTestFromFile("argument-zoneddatetime");

    [Fact(DisplayName = "bad-disambiguation.js")]
    public Task Port_bad_disambiguation() => ExecutionTestFromFile("bad-disambiguation");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "calendarresolvefields-error-ordering.js")]
    public Task Port_calendarresolvefields_error_ordering() => ExecutionTestFromFile("calendarresolvefields-error-ordering");

    [Fact(DisplayName = "constrain-has-no-effect-on-invalid-iso-string.js")]
    public Task Port_constrain_has_no_effect_on_invalid_iso_string() => ExecutionTestFromFile("constrain-has-no-effect-on-invalid-iso-string");

    [Fact(DisplayName = "disambiguation-invalid-string.js")]
    public Task Port_disambiguation_invalid_string() => ExecutionTestFromFile("disambiguation-invalid-string");

    [Fact(DisplayName = "disambiguation-wrong-type.js")]
    public Task Port_disambiguation_wrong_type() => ExecutionTestFromFile("disambiguation-wrong-type");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "leap-second.js")]
    public Task Port_leap_second() => ExecutionTestFromFile("leap-second");

    [Fact(DisplayName = "month-code-wrong-type.js")]
    public Task Port_month_code_wrong_type() => ExecutionTestFromFile("month-code-wrong-type");

    [Fact(DisplayName = "options-read-before-algorithmic-validation.js")]
    public Task Port_options_read_before_algorithmic_validation() => ExecutionTestFromFile("options-read-before-algorithmic-validation");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");
}
