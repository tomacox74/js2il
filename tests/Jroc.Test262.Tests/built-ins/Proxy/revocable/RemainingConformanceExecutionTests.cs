using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Proxy.revocable;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Proxy/revocable") { }

    [Fact(DisplayName = "tco-fn-realm.js")]
    public Task Port_tco_fn_realm() => ExecutionTestFromFile("tco-fn-realm");
}
