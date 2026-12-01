using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDate.prototype.withCalendar;

public sealed class TemporalIsoCalendarExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalIsoCalendarExecutionTests() : base("built_ins.Temporal.PlainDate.prototype.withCalendar") { }

    [Fact(DisplayName = "basic.js")]
    public Task Port_basic() => ExecutionTestFromFile("basic");

    [Fact(DisplayName = "branding.js")]
    public Task Port_branding() => ExecutionTestFromFile("branding");

    [Fact(DisplayName = "calendar-case-insensitive.js")]
    public Task Port_calendar_case_insensitive() => ExecutionTestFromFile("calendar-case-insensitive");

    [Fact(DisplayName = "calendar-invalid-iso-string.js")]
    public Task Port_calendar_invalid_iso_string() => ExecutionTestFromFile("calendar-invalid-iso-string");

    [Fact(DisplayName = "calendar-iso-string.js")]
    public Task Port_calendar_iso_string() => ExecutionTestFromFile("calendar-iso-string");

    [Fact(DisplayName = "calendar-string-leap-second.js")]
    public Task Port_calendar_string_leap_second() => ExecutionTestFromFile("calendar-string-leap-second");

    [Fact(DisplayName = "calendar-string.js")]
    public Task Port_calendar_string() => ExecutionTestFromFile("calendar-string");

    [Fact(DisplayName = "calendar-temporal-object.js")]
    public Task Port_calendar_temporal_object() => ExecutionTestFromFile("calendar-temporal-object");

    [Fact(DisplayName = "calendar-time-string.js")]
    public Task Port_calendar_time_string() => ExecutionTestFromFile("calendar-time-string");

    [Fact(DisplayName = "calendar-wrong-type.js")]
    public Task Port_calendar_wrong_type() => ExecutionTestFromFile("calendar-wrong-type");

    [Fact(DisplayName = "missing-argument.js")]
    public Task Port_missing_argument() => ExecutionTestFromFile("missing-argument");

    [Fact(DisplayName = "subclassing-ignored.js")]
    public Task Port_subclassing_ignored() => ExecutionTestFromFile("subclassing-ignored");
}
