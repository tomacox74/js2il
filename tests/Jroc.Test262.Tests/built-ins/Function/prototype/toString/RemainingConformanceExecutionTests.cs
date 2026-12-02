using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Function.prototype.toString;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Function/prototype/toString") { }

    [Fact(DisplayName = "method-computed-property-name.js")]
    public Task Port_method_computed_property_name() => ExecutionTestFromFile("method-computed-property-name");
}
