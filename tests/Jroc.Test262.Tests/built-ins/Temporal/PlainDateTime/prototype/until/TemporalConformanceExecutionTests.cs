using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.until;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.until") { }

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "roundingincrement-non-integer.js")]
    public Task Port_roundingincrement_non_integer() => ExecutionTestFromFile("roundingincrement-non-integer");

    [Fact(DisplayName = "smallestunit-wrong-type.js")]
    public Task Port_smallestunit_wrong_type() => ExecutionTestFromFile("smallestunit-wrong-type");

    [Fact(DisplayName = "subseconds.js")]
    public Task Port_subseconds() => ExecutionTestFromFile("subseconds");

    [Fact(DisplayName = "units-changed.js")]
    public Task Port_units_changed() => ExecutionTestFromFile("units-changed");

    [Fact(DisplayName = "weeks-months-mutually-exclusive.js")]
    public Task Port_weeks_months_mutually_exclusive() => ExecutionTestFromFile("weeks-months-mutually-exclusive");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
