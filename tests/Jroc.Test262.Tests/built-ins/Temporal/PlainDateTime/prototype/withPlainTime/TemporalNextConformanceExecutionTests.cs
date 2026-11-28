using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.withPlainTime;

public sealed class TemporalNextConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalNextConformanceExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.withPlainTime") { }

    [Fact(DisplayName = "argument-number.js")]
    public Task Port_argument_number() => ExecutionTestFromFile("argument-number");

    [Fact(DisplayName = "argument-object-insufficient-data.js")]
    public Task Port_argument_object_insufficient_data() => ExecutionTestFromFile("argument-object-insufficient-data");

    [Fact(DisplayName = "argument-propertybag-optional-properties.js")]
    public Task Port_argument_propertybag_optional_properties() => ExecutionTestFromFile("argument-propertybag-optional-properties");

    [Fact(DisplayName = "argument-string-calendar-annotation-invalid-key.js")]
    public Task Port_argument_string_calendar_annotation_invalid_key() => ExecutionTestFromFile("argument-string-calendar-annotation-invalid-key");

    [Fact(DisplayName = "argument-string-calendar-annotation.js")]
    public Task Port_argument_string_calendar_annotation() => ExecutionTestFromFile("argument-string-calendar-annotation");

    [Fact(DisplayName = "argument-string-critical-unknown-annotation.js")]
    public Task Port_argument_string_critical_unknown_annotation() => ExecutionTestFromFile("argument-string-critical-unknown-annotation");

    [Fact(DisplayName = "argument-string-date-with-utc-offset.js")]
    public Task Port_argument_string_date_with_utc_offset() => ExecutionTestFromFile("argument-string-date-with-utc-offset");

    [Fact(DisplayName = "argument-string-minus-sign.js")]
    public Task Port_argument_string_minus_sign() => ExecutionTestFromFile("argument-string-minus-sign");

    [Fact(DisplayName = "argument-string-multiple-calendar.js")]
    public Task Port_argument_string_multiple_calendar() => ExecutionTestFromFile("argument-string-multiple-calendar");

    [Fact(DisplayName = "argument-string-multiple-time-zone.js")]
    public Task Port_argument_string_multiple_time_zone() => ExecutionTestFromFile("argument-string-multiple-time-zone");

    [Fact(DisplayName = "argument-string-no-implicit-midnight.js")]
    public Task Port_argument_string_no_implicit_midnight() => ExecutionTestFromFile("argument-string-no-implicit-midnight");

    [Fact(DisplayName = "argument-string-time-designator-required-for-disambiguation.js")]
    public Task Port_argument_string_time_designator_required_for_disambiguation() => ExecutionTestFromFile("argument-string-time-designator-required-for-disambiguation");

    [Fact(DisplayName = "argument-string-time-separators.js")]
    public Task Port_argument_string_time_separators() => ExecutionTestFromFile("argument-string-time-separators");

    [Fact(DisplayName = "argument-string-time-zone-annotation.js")]
    public Task Port_argument_string_time_zone_annotation() => ExecutionTestFromFile("argument-string-time-zone-annotation");

    [Fact(DisplayName = "argument-string-too-many-decimals.js")]
    public Task Port_argument_string_too_many_decimals() => ExecutionTestFromFile("argument-string-too-many-decimals");

    [Fact(DisplayName = "argument-string-unknown-annotation.js")]
    public Task Port_argument_string_unknown_annotation() => ExecutionTestFromFile("argument-string-unknown-annotation");

    [Fact(DisplayName = "argument-string-with-time-designator.js")]
    public Task Port_argument_string_with_time_designator() => ExecutionTestFromFile("argument-string-with-time-designator");

    [Fact(DisplayName = "argument-string-with-utc-designator.js")]
    public Task Port_argument_string_with_utc_designator() => ExecutionTestFromFile("argument-string-with-utc-designator");

    [Fact(DisplayName = "argument-string-without-time-designator.js")]
    public Task Port_argument_string_without_time_designator() => ExecutionTestFromFile("argument-string-without-time-designator");

    [Fact(DisplayName = "argument-time.js")]
    public Task Port_argument_time() => ExecutionTestFromFile("argument-time");

    [Fact(DisplayName = "argument-wrong-type.js")]
    public Task Port_argument_wrong_type() => ExecutionTestFromFile("argument-wrong-type");

    [Fact(DisplayName = "argument-zoneddatetime-balance-negative-time-units.js")]
    public Task Port_argument_zoneddatetime_balance_negative_time_units() => ExecutionTestFromFile("argument-zoneddatetime-balance-negative-time-units");

    [Fact(DisplayName = "argument-zoneddatetime-negative-epochnanoseconds.js")]
    public Task Port_argument_zoneddatetime_negative_epochnanoseconds() => ExecutionTestFromFile("argument-zoneddatetime-negative-epochnanoseconds");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "leap-second.js")]
    public Task Port_leap_second() => ExecutionTestFromFile("leap-second");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "no-argument-default-to-midnight.js")]
    public Task Port_no_argument_default_to_midnight() => ExecutionTestFromFile("no-argument-default-to-midnight");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "order-of-operations.js")]
    public Task Port_order_of_operations() => ExecutionTestFromFile("order-of-operations");

    [Fact(DisplayName = "plaintime-propertybag-no-time-units.js")]
    public Task Port_plaintime_propertybag_no_time_units() => ExecutionTestFromFile("plaintime-propertybag-no-time-units");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");

    [Fact(DisplayName = "throws-if-combined-date-time-outside-valid-iso-range.js")]
    public Task Port_throws_if_combined_date_time_outside_valid_iso_range() => ExecutionTestFromFile("throws-if-combined-date-time-outside-valid-iso-range");

    [Fact(DisplayName = "time-undefined.js")]
    public Task Port_time_undefined() => ExecutionTestFromFile("time-undefined");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
