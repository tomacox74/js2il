namespace Jroc.Test262.Tests.language.module_code.top_level_await;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/module-code/top-level-await") { }

    [Fact(DisplayName = "top-level-ticks.js")]
    public Task Port_top_level_ticks() => ExecutionTestFromFile("top-level-ticks");

    [Fact(DisplayName = "unobservable-global-async-evaluation-count-reset.js")]
    public Task Port_unobservable_global_async_evaluation_count_reset() => ExecutionTestFromFile("unobservable-global-async-evaluation-count-reset");

    [Fact(DisplayName = "void-await-expr.js")]
    public Task Port_void_await_expr() => ExecutionTestFromFile("void-await-expr");

    [Fact(DisplayName = "while-dynamic-evaluation.js")]
    public Task Port_while_dynamic_evaluation() => ExecutionTestFromFile("while-dynamic-evaluation");

    [Fact(DisplayName = "top-level-ticks-2.js")]
    public Task Port_top_level_ticks_2() => ExecutionTestFromFile("top-level-ticks-2");
}
