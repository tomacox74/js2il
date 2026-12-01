using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.since;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.since") { }

    [Fact(DisplayName = "builtin.js")]
    public Task Port_builtin() => ExecutionTestFromFile("builtin");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "roundingincrement-non-integer.js")]
    public Task Port_roundingincrement_non_integer() => ExecutionTestFromFile("roundingincrement-non-integer");

    [Fact(DisplayName = "roundingmode-half-boundary.js")]
    public Task Port_roundingmode_half_boundary() => ExecutionTestFromFile("roundingmode-half-boundary");

    [Fact(DisplayName = "year-zero.js")]
    public Task Port_year_zero() => ExecutionTestFromFile("year-zero");
}
