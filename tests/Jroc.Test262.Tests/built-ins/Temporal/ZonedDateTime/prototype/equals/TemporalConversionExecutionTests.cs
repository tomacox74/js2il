using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.equals;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.equals") { }

    [Fact(DisplayName = "argument-propertybag-invalid-offset-string.js")]
    public Task Port_argument_propertybag_invalid_offset_string() => ExecutionTestFromFile("argument-propertybag-invalid-offset-string");

    [Fact(DisplayName = "argument-propertybag-timezone-case-insensitive.js")]
    public Task Port_argument_propertybag_timezone_case_insensitive() => ExecutionTestFromFile("argument-propertybag-timezone-case-insensitive");

    [Fact(DisplayName = "argument-propertybag-timezone-normalize-offset-strings.js")]
    public Task Port_argument_propertybag_timezone_normalize_offset_strings() => ExecutionTestFromFile("argument-propertybag-timezone-normalize-offset-strings");

    [Fact(DisplayName = "argument-string-multiple-calendar.js")]
    public Task Port_argument_string_multiple_calendar() => ExecutionTestFromFile("argument-string-multiple-calendar");

    [Fact(DisplayName = "argument-string-multiple-time-zone.js")]
    public Task Port_argument_string_multiple_time_zone() => ExecutionTestFromFile("argument-string-multiple-time-zone");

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

    [Fact(DisplayName = "argument-valid.js")]
    public Task Port_argument_valid() => ExecutionTestFromFile("argument-valid");

    [Fact(DisplayName = "argument-wrong-type.js")]
    public Task Port_argument_wrong_type() => ExecutionTestFromFile("argument-wrong-type");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "casts-argument.js")]
    public Task Port_casts_argument() => ExecutionTestFromFile("casts-argument");

    [Fact(DisplayName = "constructed-from-equivalent-parameters-are-equal.js")]
    public Task Port_constructed_from_equivalent_parameters_are_equal() => ExecutionTestFromFile("constructed-from-equivalent-parameters-are-equal");

    [Fact(DisplayName = "different-instant-not-equal.js")]
    public Task Port_different_instant_not_equal() => ExecutionTestFromFile("different-instant-not-equal");

    [Fact(DisplayName = "different-time-zone-not-equal.js")]
    public Task Port_different_time_zone_not_equal() => ExecutionTestFromFile("different-time-zone-not-equal");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "leap-second.js")]
    public Task Port_leap_second() => ExecutionTestFromFile("leap-second");

    [Fact(DisplayName = "no-fractional-minutes-hours.js")]
    public Task Port_no_fractional_minutes_hours() => ExecutionTestFromFile("no-fractional-minutes-hours");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "requires-properties.js")]
    public Task Port_requires_properties() => ExecutionTestFromFile("requires-properties");
}
