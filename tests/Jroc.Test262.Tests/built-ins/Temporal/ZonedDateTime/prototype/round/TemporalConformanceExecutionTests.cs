using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.ZonedDateTime.prototype.round;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.ZonedDateTime.prototype.round") { }

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "day-rounding-out-of-range.js")]
    public Task Port_day_rounding_out_of_range() => ExecutionTestFromFile("day-rounding-out-of-range");

    [Fact(DisplayName = "get-start-of-day-throws.js")]
    public Task Port_get_start_of_day_throws() => ExecutionTestFromFile("get-start-of-day-throws");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "smallestunit-plurals-accepted.js")]
    public Task Port_smallestunit_plurals_accepted() => ExecutionTestFromFile("smallestunit-plurals-accepted");

    [Fact(DisplayName = "string-shorthand-no-object-prototype-pollution.js")]
    public Task Port_string_shorthand_no_object_prototype_pollution() => ExecutionTestFromFile("string-shorthand-no-object-prototype-pollution");

    [Fact(DisplayName = "throws-on-invalid-increments.js")]
    public Task Port_throws_on_invalid_increments() => ExecutionTestFromFile("throws-on-invalid-increments");

    [Fact(DisplayName = "throws-without-parameter.js")]
    public Task Port_throws_without_parameter() => ExecutionTestFromFile("throws-without-parameter");

    [Fact(DisplayName = "throws-without-smallestunit.js")]
    public Task Port_throws_without_smallestunit() => ExecutionTestFromFile("throws-without-smallestunit");

    [Fact(DisplayName = "valid-increments.js")]
    public Task Port_valid_increments() => ExecutionTestFromFile("valid-increments");
}
