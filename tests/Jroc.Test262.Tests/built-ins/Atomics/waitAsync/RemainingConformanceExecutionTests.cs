using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Atomics.waitAsync;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Atomics/waitAsync") { }

    [Fact(DisplayName = "true-for-timeout-agent.js")]
    public Task Port_true_for_timeout_agent() => ExecutionTestFromFile("true-for-timeout-agent");

    [Fact(DisplayName = "undefined-for-timeout-agent.js")]
    public Task Port_undefined_for_timeout_agent() => ExecutionTestFromFile("undefined-for-timeout-agent");

    [Fact(DisplayName = "value-not-equal-agent.js")]
    public Task Port_value_not_equal_agent() => ExecutionTestFromFile("value-not-equal-agent");

    [Fact(DisplayName = "waiterlist-block-indexedposition-wake.js")]
    public Task Port_waiterlist_block_indexedposition_wake() => ExecutionTestFromFile("waiterlist-block-indexedposition-wake");

    [Fact(DisplayName = "was-woken-before-timeout.js")]
    public Task Port_was_woken_before_timeout() => ExecutionTestFromFile("was-woken-before-timeout");
}
