using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.equals;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.equals") { }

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

    [Fact(DisplayName = "argument-propertybag-offset-not-agreeing-with-timezone.js")]
    public Task Port_argument_propertybag_offset_not_agreeing_with_timezone() => ExecutionTestFromFile("argument-propertybag-offset-not-agreeing-with-timezone");

    [Fact(DisplayName = "argument-propertybag-optional-properties.js")]
    public Task Port_argument_propertybag_optional_properties() => ExecutionTestFromFile("argument-propertybag-optional-properties");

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

    [Fact(DisplayName = "argument-string-calendar-invalid-iso-string.js")]
    public Task Port_argument_string_calendar_invalid_iso_string() => ExecutionTestFromFile("argument-string-calendar-invalid-iso-string");

    [Fact(DisplayName = "argument-string-critical-unknown-annotation.js")]
    public Task Port_argument_string_critical_unknown_annotation() => ExecutionTestFromFile("argument-string-critical-unknown-annotation");

    [Fact(DisplayName = "argument-string-minus-sign.js")]
    public Task Port_argument_string_minus_sign() => ExecutionTestFromFile("argument-string-minus-sign");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");

    [Fact(DisplayName = "zoneddatetime-string-multiple-offsets.js")]
    public Task Port_zoneddatetime_string_multiple_offsets() => ExecutionTestFromFile("zoneddatetime-string-multiple-offsets");

    [Fact(DisplayName = "zoneddatetime-string.js")]
    public Task Port_zoneddatetime_string() => ExecutionTestFromFile("zoneddatetime-string");
}
