using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.BigInt.prototype.valueOf;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/BigInt/prototype/valueOf") { }

    [Fact(DisplayName = "cross-realm.js")]
    public Task Port_cross_realm() => ExecutionTestFromFile("cross-realm");
}
