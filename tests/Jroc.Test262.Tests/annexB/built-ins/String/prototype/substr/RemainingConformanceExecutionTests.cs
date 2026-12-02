namespace Jroc.Test262.Tests.annexB.built_ins.String.prototype.substr;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/String/prototype/substr") { }

    [Fact(DisplayName = "B.2.3.js")]
    public Task Port_B_2_3() => ExecutionTestFromFile("B.2.3");

    [Fact(DisplayName = "length-falsey.js")]
    public Task Port_length_falsey() => ExecutionTestFromFile("length-falsey");

    [Fact(DisplayName = "length-negative.js")]
    public Task Port_length_negative() => ExecutionTestFromFile("length-negative");

    [Fact(DisplayName = "length-positive.js")]
    public Task Port_length_positive() => ExecutionTestFromFile("length-positive");

    [Fact(DisplayName = "length-to-int-err.js")]
    public Task Port_length_to_int_err() => ExecutionTestFromFile("length-to-int-err");

    [Fact(DisplayName = "length-undef.js")]
    public Task Port_length_undef() => ExecutionTestFromFile("length-undef");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "start-and-length-as-numbers.js")]
    public Task Port_start_and_length_as_numbers() => ExecutionTestFromFile("start-and-length-as-numbers");

    [Fact(DisplayName = "start-negative.js")]
    public Task Port_start_negative() => ExecutionTestFromFile("start-negative");

    [Fact(DisplayName = "start-to-int-err.js")]
    public Task Port_start_to_int_err() => ExecutionTestFromFile("start-to-int-err");

    [Fact(DisplayName = "surrogate-pairs.js")]
    public Task Port_surrogate_pairs() => ExecutionTestFromFile("surrogate-pairs");

    [Fact(DisplayName = "this-non-obj-coerce.js")]
    public Task Port_this_non_obj_coerce() => ExecutionTestFromFile("this-non-obj-coerce");

    [Fact(DisplayName = "this-to-str-err.js")]
    public Task Port_this_to_str_err() => ExecutionTestFromFile("this-to-str-err");
}
