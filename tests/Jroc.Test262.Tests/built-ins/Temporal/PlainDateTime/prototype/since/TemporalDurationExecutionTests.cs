using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype.since;

public sealed class TemporalDurationExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalDurationExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype.since") { }

    [Fact(DisplayName = "argument-plaindate.js")]
    public Task Port_argument_plaindate() => ExecutionTestFromFile("argument-plaindate");

    [Fact(DisplayName = "returns-days.js")]
    public Task Port_returns_days() => ExecutionTestFromFile("returns-days");

    [Fact(DisplayName = "round-negative-duration.js")]
    public Task Port_round_negative_duration() => ExecutionTestFromFile("round-negative-duration");

    [Fact(DisplayName = "round-relative-to-receiver.js")]
    public Task Port_round_relative_to_receiver() => ExecutionTestFromFile("round-relative-to-receiver");

    [Fact(DisplayName = "roundingincrement-basic.js")]
    public Task Port_roundingincrement_basic() => ExecutionTestFromFile("roundingincrement-basic");

    [Fact(DisplayName = "roundingincrement-cleanly-divides.js")]
    public Task Port_roundingincrement_cleanly_divides() => ExecutionTestFromFile("roundingincrement-cleanly-divides");

    [Fact(DisplayName = "roundingincrement-does-not-divide.js")]
    public Task Port_roundingincrement_does_not_divide() => ExecutionTestFromFile("roundingincrement-does-not-divide");

    [Fact(DisplayName = "roundingincrement-nan.js")]
    public Task Port_roundingincrement_nan() => ExecutionTestFromFile("roundingincrement-nan");

    [Fact(DisplayName = "roundingincrement-out-of-range.js")]
    public Task Port_roundingincrement_out_of_range() => ExecutionTestFromFile("roundingincrement-out-of-range");

    [Fact(DisplayName = "roundingincrement-undefined.js")]
    public Task Port_roundingincrement_undefined() => ExecutionTestFromFile("roundingincrement-undefined");

    [Fact(DisplayName = "roundingincrement-wrong-type.js")]
    public Task Port_roundingincrement_wrong_type() => ExecutionTestFromFile("roundingincrement-wrong-type");

    [Fact(DisplayName = "roundingmode-ceil.js")]
    public Task Port_roundingmode_ceil() => ExecutionTestFromFile("roundingmode-ceil");

    [Fact(DisplayName = "roundingmode-expand.js")]
    public Task Port_roundingmode_expand() => ExecutionTestFromFile("roundingmode-expand");

    [Fact(DisplayName = "roundingmode-floor.js")]
    public Task Port_roundingmode_floor() => ExecutionTestFromFile("roundingmode-floor");

    [Fact(DisplayName = "roundingmode-halfCeil.js")]
    public Task Port_roundingmode_halfCeil() => ExecutionTestFromFile("roundingmode-halfCeil");

    [Fact(DisplayName = "roundingmode-halfEven.js")]
    public Task Port_roundingmode_halfEven() => ExecutionTestFromFile("roundingmode-halfEven");

    [Fact(DisplayName = "roundingmode-halfExpand.js")]
    public Task Port_roundingmode_halfExpand() => ExecutionTestFromFile("roundingmode-halfExpand");

    [Fact(DisplayName = "roundingmode-halfFloor.js")]
    public Task Port_roundingmode_halfFloor() => ExecutionTestFromFile("roundingmode-halfFloor");

    [Fact(DisplayName = "roundingmode-halfTrunc.js")]
    public Task Port_roundingmode_halfTrunc() => ExecutionTestFromFile("roundingmode-halfTrunc");

    [Fact(DisplayName = "roundingmode-halfexpand-default-changes.js")]
    public Task Port_roundingmode_halfexpand_default_changes() => ExecutionTestFromFile("roundingmode-halfexpand-default-changes");

    [Fact(DisplayName = "roundingmode-invalid-string.js")]
    public Task Port_roundingmode_invalid_string() => ExecutionTestFromFile("roundingmode-invalid-string");

    [Fact(DisplayName = "roundingmode-trunc-is-default.js")]
    public Task Port_roundingmode_trunc_is_default() => ExecutionTestFromFile("roundingmode-trunc-is-default");

    [Fact(DisplayName = "roundingmode-trunc.js")]
    public Task Port_roundingmode_trunc() => ExecutionTestFromFile("roundingmode-trunc");

    [Fact(DisplayName = "roundingmode-undefined.js")]
    public Task Port_roundingmode_undefined() => ExecutionTestFromFile("roundingmode-undefined");

    [Fact(DisplayName = "roundingmode-wrong-type.js")]
    public Task Port_roundingmode_wrong_type() => ExecutionTestFromFile("roundingmode-wrong-type");

    [Fact(DisplayName = "smallestunit-invalid-string.js")]
    public Task Port_smallestunit_invalid_string() => ExecutionTestFromFile("smallestunit-invalid-string");

    [Fact(DisplayName = "smallestunit-plurals-accepted.js")]
    public Task Port_smallestunit_plurals_accepted() => ExecutionTestFromFile("smallestunit-plurals-accepted");

    [Fact(DisplayName = "smallestunit-undefined.js")]
    public Task Port_smallestunit_undefined() => ExecutionTestFromFile("smallestunit-undefined");

    [Fact(DisplayName = "smallestunit-wrong-type.js")]
    public Task Port_smallestunit_wrong_type() => ExecutionTestFromFile("smallestunit-wrong-type");

    [Fact(DisplayName = "subseconds.js")]
    public Task Port_subseconds() => ExecutionTestFromFile("subseconds");

    [Fact(DisplayName = "weeks-months-mutually-exclusive.js")]
    public Task Port_weeks_months_mutually_exclusive() => ExecutionTestFromFile("weeks-months-mutually-exclusive");
}
