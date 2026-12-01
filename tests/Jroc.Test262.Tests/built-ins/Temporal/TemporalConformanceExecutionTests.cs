using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal;

public sealed class TemporalConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConformanceExecutionTests() : base("built_ins.Temporal") { }

    [Fact(DisplayName = "getOwnPropertyNames.js")]
    public Task Port_getOwnPropertyNames() => ExecutionTestFromFile("getOwnPropertyNames");
}
