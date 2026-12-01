using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.JSON.stringify;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/JSON/stringify") { }

    [Fact(DisplayName = "value-bigint-cross-realm.js")]
    public Task Port_value_bigint_cross_realm() => ExecutionTestFromFile("value-bigint-cross-realm");
}
