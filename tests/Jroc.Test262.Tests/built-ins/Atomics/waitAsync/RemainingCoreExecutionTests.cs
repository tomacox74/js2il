using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Atomics.waitAsync;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.Atomics.waitAsync") { }

    [Fact(DisplayName = "poisoned-object-for-timeout-throws-agent.js")]
    public Task Port_poisoned_object_for_timeout_throws_agent() => ExecutionTestFromFile("poisoned-object-for-timeout-throws-agent");

    [Fact(DisplayName = "returns-result-object-value-is-promise-resolves-to-timed-out.js")]
    public Task Port_returns_result_object_value_is_promise_resolves_to_timed_out() => ExecutionTestFromFile("returns-result-object-value-is-promise-resolves-to-timed-out");

    [Fact(DisplayName = "symbol-for-index-throws-agent.js")]
    public Task Port_symbol_for_index_throws_agent() => ExecutionTestFromFile("symbol-for-index-throws-agent");

    [Fact(DisplayName = "symbol-for-timeout-throws-agent.js")]
    public Task Port_symbol_for_timeout_throws_agent() => ExecutionTestFromFile("symbol-for-timeout-throws-agent");

    [Fact(DisplayName = "symbol-for-value-throws-agent.js")]
    public Task Port_symbol_for_value_throws_agent() => ExecutionTestFromFile("symbol-for-value-throws-agent");

    [Fact(DisplayName = "true-for-timeout.js")]
    public Task Port_true_for_timeout() => ExecutionTestFromFile("true-for-timeout");

    [Fact(DisplayName = "undefined-index-defaults-to-zero-agent.js")]
    public Task Port_undefined_index_defaults_to_zero_agent() => ExecutionTestFromFile("undefined-index-defaults-to-zero-agent");
}
