using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.Now.instant;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal.Now.instant") { }

    [Fact(DisplayName = "extensible.js")]
    public Task Port_extensible() => ExecutionTestFromFile("extensible");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "not-a-constructor.js")]
    public Task Port_not_a_constructor() => ExecutionTestFromFile("not-a-constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");

    [Fact(DisplayName = "return-value-distinct.js")]
    public Task Port_return_value_distinct() => ExecutionTestFromFile("return-value-distinct");

    [Fact(DisplayName = "return-value-instance.js")]
    public Task Port_return_value_instance() => ExecutionTestFromFile("return-value-instance");

    [Fact(DisplayName = "return-value-prototype.js")]
    public Task Port_return_value_prototype() => ExecutionTestFromFile("return-value-prototype");

    [Fact(DisplayName = "return-value-value.js")]
    public Task Port_return_value_value() => ExecutionTestFromFile("return-value-value");
}
