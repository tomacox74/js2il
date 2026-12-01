using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.with;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.with") { }

    [Fact(DisplayName = "basic-year-month-day.js")]
    public Task Port_basic_year_month_day() => ExecutionTestFromFile("basic-year-month-day");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "disambiguation-wrong-type.js")]
    public Task Port_disambiguation_wrong_type() => ExecutionTestFromFile("disambiguation-wrong-type");

    [Fact(DisplayName = "incorrectly-spelled-properties-ignored.js")]
    public Task Port_incorrectly_spelled_properties_ignored() => ExecutionTestFromFile("incorrectly-spelled-properties-ignored");

    [Fact(DisplayName = "infinity-throws-rangeerror.js")]
    public Task Port_infinity_throws_rangeerror() => ExecutionTestFromFile("infinity-throws-rangeerror");

    [Fact(DisplayName = "invalid-disambiguation.js")]
    public Task Port_invalid_disambiguation() => ExecutionTestFromFile("invalid-disambiguation");

    [Fact(DisplayName = "invalid-offset.js")]
    public Task Port_invalid_offset() => ExecutionTestFromFile("invalid-offset");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "minimum-instant-with-one-hour-offset.js")]
    public Task Port_minimum_instant_with_one_hour_offset() => ExecutionTestFromFile("minimum-instant-with-one-hour-offset");

    [Fact(DisplayName = "month-and-month-code-must-agree.js")]
    public Task Port_month_and_month_code_must_agree() => ExecutionTestFromFile("month-and-month-code-must-agree");

    [Fact(DisplayName = "object-must-contain-at-least-one-property.js")]
    public Task Port_object_must_contain_at_least_one_property() => ExecutionTestFromFile("object-must-contain-at-least-one-property");

    [Fact(DisplayName = "offset-invalid-string.js")]
    public Task Port_offset_invalid_string() => ExecutionTestFromFile("offset-invalid-string");

    [Fact(DisplayName = "offset-property-invalid-string.js")]
    public Task Port_offset_property_invalid_string() => ExecutionTestFromFile("offset-property-invalid-string");

    [Fact(DisplayName = "offset-undefined.js")]
    public Task Port_offset_undefined() => ExecutionTestFromFile("offset-undefined");

    [Fact(DisplayName = "offset-wrong-type.js")]
    public Task Port_offset_wrong_type() => ExecutionTestFromFile("offset-wrong-type");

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

    [Fact(DisplayName = "overflow-options.js")]
    public Task Port_overflow_options() => ExecutionTestFromFile("overflow-options");

    [Fact(DisplayName = "overflow-reject-throws.js")]
    public Task Port_overflow_reject_throws() => ExecutionTestFromFile("overflow-reject-throws");

    [Fact(DisplayName = "overflow-undefined.js")]
    public Task Port_overflow_undefined() => ExecutionTestFromFile("overflow-undefined");

    [Fact(DisplayName = "overflow-wrong-type.js")]
    public Task Port_overflow_wrong_type() => ExecutionTestFromFile("overflow-wrong-type");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "throws-if-calendar-name-included.js")]
    public Task Port_throws_if_calendar_name_included() => ExecutionTestFromFile("throws-if-calendar-name-included");

    [Fact(DisplayName = "throws-if-timezone-included.js")]
    public Task Port_throws_if_timezone_included() => ExecutionTestFromFile("throws-if-timezone-included");

    [Fact(DisplayName = "throws-on-string.js")]
    public Task Port_throws_on_string() => ExecutionTestFromFile("throws-on-string");

    [Fact(DisplayName = "throws-on-temporal-object-with-calendar.js")]
    public Task Port_throws_on_temporal_object_with_calendar() => ExecutionTestFromFile("throws-on-temporal-object-with-calendar");

    [Fact(DisplayName = "throws-on-temporal-object-with-time-zone.js")]
    public Task Port_throws_on_temporal_object_with_time_zone() => ExecutionTestFromFile("throws-on-temporal-object-with-time-zone");

    [Fact(DisplayName = "zoned-datetime-like-at-minimum-date-time-with-offset.js")]
    public Task Port_zoned_datetime_like_at_minimum_date_time_with_offset() => ExecutionTestFromFile("zoned-datetime-like-at-minimum-date-time-with-offset");

    [Fact(DisplayName = "zoned-datetime-like-at-minimum-date-time.js")]
    public Task Port_zoned_datetime_like_at_minimum_date_time() => ExecutionTestFromFile("zoned-datetime-like-at-minimum-date-time");
}
