using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Duration.prototype.total;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.Duration.prototype.total") { }

    [Fact(DisplayName = "balances-days-up-to-both-years-and-months.js")]
    public Task Port_balances_days_up_to_both_years_and_months() => ExecutionTestFromFile("balances-days-up-to-both-years-and-months");

    [Fact(DisplayName = "blank-duration.js")]
    public Task Port_blank_duration() => ExecutionTestFromFile("blank-duration");

    [Fact(DisplayName = "calendar-possibly-required.js")]
    public Task Port_calendar_possibly_required() => ExecutionTestFromFile("calendar-possibly-required");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "does-not-accept-non-string-primitives-for-relativeTo.js")]
    public Task Port_does_not_accept_non_string_primitives_for_relativeTo() => ExecutionTestFromFile("does-not-accept-non-string-primitives-for-relativeTo");

    [Fact(DisplayName = "incorrect-properties-ignored.js")]
    public Task Port_incorrect_properties_ignored() => ExecutionTestFromFile("incorrect-properties-ignored");

    [Fact(DisplayName = "no-dst-day-length.js")]
    public Task Port_no_dst_day_length() => ExecutionTestFromFile("no-dst-day-length");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "precision-exact-mathematical-values-5.js")]
    public Task Port_precision_exact_mathematical_values_5() => ExecutionTestFromFile("precision-exact-mathematical-values-5");

    [Fact(DisplayName = "relativeto-argument-propertybag-calendar-invalid-iso-string.js")]
    public Task Port_relativeto_argument_propertybag_calendar_invalid_iso_string() => ExecutionTestFromFile("relativeto-argument-propertybag-calendar-invalid-iso-string");

    [Fact(DisplayName = "relativeto-argument-string-calendar-invalid-iso-string.js")]
    public Task Port_relativeto_argument_string_calendar_invalid_iso_string() => ExecutionTestFromFile("relativeto-argument-string-calendar-invalid-iso-string");

    [Fact(DisplayName = "relativeto-calendar-units-depend-on-relative-date.js")]
    public Task Port_relativeto_calendar_units_depend_on_relative_date() => ExecutionTestFromFile("relativeto-calendar-units-depend-on-relative-date");

    [Fact(DisplayName = "relativeto-duration-out-of-range-added-to-relative-date.js")]
    public Task Port_relativeto_duration_out_of_range_added_to_relative_date() => ExecutionTestFromFile("relativeto-duration-out-of-range-added-to-relative-date");

    [Fact(DisplayName = "relativeto-infinity-throws-rangeerror.js")]
    public Task Port_relativeto_infinity_throws_rangeerror() => ExecutionTestFromFile("relativeto-infinity-throws-rangeerror");

    [Fact(DisplayName = "relativeto-leap-second.js")]
    public Task Port_relativeto_leap_second() => ExecutionTestFromFile("relativeto-leap-second");

    [Fact(DisplayName = "relativeto-must-have-required-properties.js")]
    public Task Port_relativeto_must_have_required_properties() => ExecutionTestFromFile("relativeto-must-have-required-properties");

    [Fact(DisplayName = "relativeto-no-fractional-minutes-hours.js")]
    public Task Port_relativeto_no_fractional_minutes_hours() => ExecutionTestFromFile("relativeto-no-fractional-minutes-hours");

    [Fact(DisplayName = "relativeto-number.js")]
    public Task Port_relativeto_number() => ExecutionTestFromFile("relativeto-number");

    [Fact(DisplayName = "relativeto-plaindate-add24hourdaystonormalizedtimeduration-out-of-range.js")]
    public Task Port_relativeto_plaindate_add24hourdaystonormalizedtimeduration_out_of_range() => ExecutionTestFromFile("relativeto-plaindate-add24hourdaystonormalizedtimeduration-out-of-range");

    [Fact(DisplayName = "relativeto-plaindatetime.js")]
    public Task Port_relativeto_plaindatetime() => ExecutionTestFromFile("relativeto-plaindatetime");

    [Fact(DisplayName = "relativeto-propertybag-calendar-wrong-type.js")]
    public Task Port_relativeto_propertybag_calendar_wrong_type() => ExecutionTestFromFile("relativeto-propertybag-calendar-wrong-type");

    [Fact(DisplayName = "relativeto-propertybag-invalid-offset-string.js")]
    public Task Port_relativeto_propertybag_invalid_offset_string() => ExecutionTestFromFile("relativeto-propertybag-invalid-offset-string");

    [Fact(DisplayName = "relativeto-propertybag-no-time-units.js")]
    public Task Port_relativeto_propertybag_no_time_units() => ExecutionTestFromFile("relativeto-propertybag-no-time-units");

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
}
