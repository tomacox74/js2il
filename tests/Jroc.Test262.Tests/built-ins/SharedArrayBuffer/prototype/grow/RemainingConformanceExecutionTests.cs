using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.SharedArrayBuffer.prototype.grow;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/SharedArrayBuffer/prototype/grow") { }

    [Fact(DisplayName = "nonconstructor.js")]
    public Task Port_nonconstructor() => ExecutionTestFromFile("nonconstructor");
}
