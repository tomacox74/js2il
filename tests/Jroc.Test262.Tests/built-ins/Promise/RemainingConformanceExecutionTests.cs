using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Promise;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Promise") { }

    [Fact(DisplayName = "reject-via-fn-immed-queue.js")]
    public Task Port_reject_via_fn_immed_queue() => ExecutionTestFromFile("reject-via-fn-immed-queue");

    [Fact(DisplayName = "resolve-ignored-via-fn-deferred.js")]
    public Task Port_resolve_ignored_via_fn_deferred() => ExecutionTestFromFile("resolve-ignored-via-fn-deferred");

    [Fact(DisplayName = "resolve-non-obj-deferred.js")]
    public Task Port_resolve_non_obj_deferred() => ExecutionTestFromFile("resolve-non-obj-deferred");

    [Fact(DisplayName = "resolve-non-thenable-deferred.js")]
    public Task Port_resolve_non_thenable_deferred() => ExecutionTestFromFile("resolve-non-thenable-deferred");

    [Fact(DisplayName = "resolve-poisoned-then-deferred.js")]
    public Task Port_resolve_poisoned_then_deferred() => ExecutionTestFromFile("resolve-poisoned-then-deferred");

    [Fact(DisplayName = "resolve-poisoned-then-immed.js")]
    public Task Port_resolve_poisoned_then_immed() => ExecutionTestFromFile("resolve-poisoned-then-immed");

    [Fact(DisplayName = "resolve-prms-cstm-then-deferred.js")]
    public Task Port_resolve_prms_cstm_then_deferred() => ExecutionTestFromFile("resolve-prms-cstm-then-deferred");

    [Fact(DisplayName = "resolve-prms-cstm-then-immed.js")]
    public Task Port_resolve_prms_cstm_then_immed() => ExecutionTestFromFile("resolve-prms-cstm-then-immed");

    [Fact(DisplayName = "resolve-self.js")]
    public Task Port_resolve_self() => ExecutionTestFromFile("resolve-self");

    [Fact(DisplayName = "resolve-thenable-deferred.js")]
    public Task Port_resolve_thenable_deferred() => ExecutionTestFromFile("resolve-thenable-deferred");

    [Fact(DisplayName = "resolve-thenable-immed.js")]
    public Task Port_resolve_thenable_immed() => ExecutionTestFromFile("resolve-thenable-immed");
}
