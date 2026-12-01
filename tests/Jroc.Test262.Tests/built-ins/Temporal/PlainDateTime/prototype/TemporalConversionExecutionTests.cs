using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDateTime.prototype;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.PlainDateTime.prototype") { }

    [Fact(DisplayName = "constructor.js")]
    public Task Port_constructor() => ExecutionTestFromFile("constructor");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
