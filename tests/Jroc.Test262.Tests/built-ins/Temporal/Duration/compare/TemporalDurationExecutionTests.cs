using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.compare;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.Duration.compare") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "blank-duration.js")]
    public Task Port_blank_duration() => ExecutionTestFromFile("blank-duration");

    [Fact(DisplayName = "calendar-possibly-required.js")]
    public Task Port_calendar_possibly_required() => ExecutionTestFromFile("calendar-possibly-required");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "duration-out-of-range-added-to-relativeto.js")]
    public Task Port_duration_out_of_range_added_to_relativeto() => ExecutionTestFromFile("duration-out-of-range-added-to-relativeto");

    [Fact(DisplayName = "exhaustive.js")]
    public Task Port_exhaustive() => ExecutionTestFromFile("exhaustive");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "relativeto-argument-propertybag-calendar-invalid-iso-string.js")]
    public Task Port_relativeto_argument_propertybag_calendar_invalid_iso_string() => ExecutionTestFromFile("relativeto-argument-propertybag-calendar-invalid-iso-string");

    [Fact(DisplayName = "relativeto-argument-string-calendar-invalid-iso-string.js")]
    public Task Port_relativeto_argument_string_calendar_invalid_iso_string() => ExecutionTestFromFile("relativeto-argument-string-calendar-invalid-iso-string");

    [Fact(DisplayName = "relativeto-hour.js")]
    public Task Port_relativeto_hour() => ExecutionTestFromFile("relativeto-hour");

    [Fact(DisplayName = "relativeto-month.js")]
    public Task Port_relativeto_month() => ExecutionTestFromFile("relativeto-month");

    [Fact(DisplayName = "relativeto-no-fractional-minutes-hours.js")]
    public Task Port_relativeto_no_fractional_minutes_hours() => ExecutionTestFromFile("relativeto-no-fractional-minutes-hours");

    [Fact(DisplayName = "relativeto-plaindate-add24hourdaystonormalizedtimeduration-out-of-range.js")]
    public Task Port_relativeto_plaindate_add24hourdaystonormalizedtimeduration_out_of_range() => ExecutionTestFromFile("relativeto-plaindate-add24hourdaystonormalizedtimeduration-out-of-range");

    [Fact(DisplayName = "relativeto-propertybag-infinity-throws-rangeerror.js")]
    public Task Port_relativeto_propertybag_infinity_throws_rangeerror() => ExecutionTestFromFile("relativeto-propertybag-infinity-throws-rangeerror");

    [Fact(DisplayName = "relativeto-propertybag-invalid-offset-string.js")]
    public Task Port_relativeto_propertybag_invalid_offset_string() => ExecutionTestFromFile("relativeto-propertybag-invalid-offset-string");

    [Fact(DisplayName = "relativeto-propertybag-invalid.js")]
    public Task Port_relativeto_propertybag_invalid() => ExecutionTestFromFile("relativeto-propertybag-invalid");

    [Fact(DisplayName = "relativeto-propertybag-optional-properties.js")]
    public Task Port_relativeto_propertybag_optional_properties() => ExecutionTestFromFile("relativeto-propertybag-optional-properties");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string-datetime.js")]
    public Task Port_relativeto_propertybag_timezone_string_datetime() => ExecutionTestFromFile("relativeto-propertybag-timezone-string-datetime");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string-leap-second.js")]
    public Task Port_relativeto_propertybag_timezone_string_leap_second() => ExecutionTestFromFile("relativeto-propertybag-timezone-string-leap-second");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string-year-zero.js")]
    public Task Port_relativeto_propertybag_timezone_string_year_zero() => ExecutionTestFromFile("relativeto-propertybag-timezone-string-year-zero");

    [Fact(DisplayName = "relativeto-propertybag-timezone-string.js")]
    public Task Port_relativeto_propertybag_timezone_string() => ExecutionTestFromFile("relativeto-propertybag-timezone-string");

    [Fact(DisplayName = "relativeto-propertybag-timezone-wrong-type.js")]
    public Task Port_relativeto_propertybag_timezone_wrong_type() => ExecutionTestFromFile("relativeto-propertybag-timezone-wrong-type");

    [Fact(DisplayName = "relativeto-string-invalid.js")]
    public Task Port_relativeto_string_invalid() => ExecutionTestFromFile("relativeto-string-invalid");

    [Fact(DisplayName = "relativeto-string-wrong-offset.js")]
    public Task Port_relativeto_string_wrong_offset() => ExecutionTestFromFile("relativeto-string-wrong-offset");

    [Fact(DisplayName = "relativeto-string.js")]
    public Task Port_relativeto_string() => ExecutionTestFromFile("relativeto-string");

    [Fact(DisplayName = "relativeto-sub-minute-offset.js")]
    public Task Port_relativeto_sub_minute_offset() => ExecutionTestFromFile("relativeto-sub-minute-offset");

    [Fact(DisplayName = "relativeto-year.js")]
    public Task Port_relativeto_year() => ExecutionTestFromFile("relativeto-year");

    [Fact(DisplayName = "relativeto-zoneddatetime-negative-epochnanoseconds.js")]
    public Task Port_relativeto_zoneddatetime_negative_epochnanoseconds() => ExecutionTestFromFile("relativeto-zoneddatetime-negative-epochnanoseconds");

    [Fact(DisplayName = "throws-when-target-zoned-date-time-outside-valid-limits.js")]
    public Task Port_throws_when_target_zoned_date_time_outside_valid_limits() => ExecutionTestFromFile("throws-when-target-zoned-date-time-outside-valid-limits");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
