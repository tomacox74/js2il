using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.JSON;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/JSON") { }

    [Fact(DisplayName = "15.12-0-2.js")]
    public Task Port__15_12_0_2() => ExecutionTestFromFile("15.12-0-2");

    [Fact(DisplayName = "prop-desc.js")]
    public Task Port_prop_desc() => ExecutionTestFromFile("prop-desc");
}
