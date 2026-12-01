namespace Jroc.Test262.Tests.annexB.language.eval_code.indirect;

public sealed class AnnexBEvalExecutionTests : DiskExecutionTestsBase
{
    public AnnexBEvalExecutionTests() : base("annexB/language/eval-code/indirect") { }

    [Fact(DisplayName = "global-block-decl-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_block_scoping() => ExecutionTestFromFile("global-block-decl-eval-global-block-scoping");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-block-decl-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-block-decl-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-block-decl-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_fn_update() => ExecutionTestFromFile("global-block-decl-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_global_init() => ExecutionTestFromFile("global-block-decl-eval-global-existing-global-init");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_global_update() => ExecutionTestFromFile("global-block-decl-eval-global-existing-global-update");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-block-decl-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-block-decl-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-block-decl-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_existing_var_update() => ExecutionTestFromFile("global-block-decl-eval-global-existing-var-update");

    [Fact(DisplayName = "global-block-decl-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_init() => ExecutionTestFromFile("global-block-decl-eval-global-init");

    [Fact(DisplayName = "global-block-decl-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_no_skip_try() => ExecutionTestFromFile("global-block-decl-eval-global-no-skip-try");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-block-decl-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_skip_early_err() => ExecutionTestFromFile("global-block-decl-eval-global-skip-early-err");

    [Fact(DisplayName = "global-block-decl-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_block_decl_eval_global_update() => ExecutionTestFromFile("global-block-decl-eval-global-update");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_block_scoping() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-block-scoping");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_fn_update() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_global_init() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-global-init");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_global_update() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-global-update");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_existing_var_update() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-existing-var-update");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_init() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-init");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_no_skip_try() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-no-skip-try");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_skip_early_err() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-skip-early-err");

    [Fact(DisplayName = "global-if-decl-else-decl-a-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_a_eval_global_update() => ExecutionTestFromFile("global-if-decl-else-decl-a-eval-global-update");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_block_scoping() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-block-scoping");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_fn_update() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_global_init() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-global-init");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_global_update() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-global-update");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_existing_var_update() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-existing-var-update");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_init() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-init");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_no_skip_try() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-no-skip-try");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_skip_early_err() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-skip-early-err");

    [Fact(DisplayName = "global-if-decl-else-decl-b-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_decl_b_eval_global_update() => ExecutionTestFromFile("global-if-decl-else-decl-b-eval-global-update");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_block_scoping() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-block-scoping");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_fn_update() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_global_init() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-global-init");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_global_update() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-global-update");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_existing_var_update() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-existing-var-update");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_init() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-init");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_no_skip_try() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-no-skip-try");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_skip_early_err() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-skip-early-err");

    [Fact(DisplayName = "global-if-decl-else-stmt-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_else_stmt_eval_global_update() => ExecutionTestFromFile("global-if-decl-else-stmt-eval-global-update");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_block_scoping() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-block-scoping");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_fn_update() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_global_init() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-global-init");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_global_update() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-global-update");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_existing_var_update() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-existing-var-update");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_init() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-init");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_no_skip_try() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-no-skip-try");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_skip_early_err() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-skip-early-err");

    [Fact(DisplayName = "global-if-decl-no-else-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_decl_no_else_eval_global_update() => ExecutionTestFromFile("global-if-decl-no-else-eval-global-update");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_block_scoping() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-block-scoping");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_fn_update() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_global_init() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-global-init");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_global_update() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-global-update");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_existing_var_update() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-existing-var-update");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_init() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-init");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_no_skip_try() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-no-skip-try");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_skip_early_err() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-skip-early-err");

    [Fact(DisplayName = "global-if-stmt-else-decl-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_if_stmt_else_decl_eval_global_update() => ExecutionTestFromFile("global-if-stmt-else-decl-eval-global-update");

    [Fact(DisplayName = "global-switch-case-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_block_scoping() => ExecutionTestFromFile("global-switch-case-eval-global-block-scoping");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-switch-case-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-switch-case-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-switch-case-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_fn_update() => ExecutionTestFromFile("global-switch-case-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_global_init() => ExecutionTestFromFile("global-switch-case-eval-global-existing-global-init");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_global_update() => ExecutionTestFromFile("global-switch-case-eval-global-existing-global-update");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-switch-case-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-switch-case-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-switch-case-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_existing_var_update() => ExecutionTestFromFile("global-switch-case-eval-global-existing-var-update");

    [Fact(DisplayName = "global-switch-case-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_init() => ExecutionTestFromFile("global-switch-case-eval-global-init");

    [Fact(DisplayName = "global-switch-case-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_no_skip_try() => ExecutionTestFromFile("global-switch-case-eval-global-no-skip-try");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-switch-case-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_skip_early_err() => ExecutionTestFromFile("global-switch-case-eval-global-skip-early-err");

    [Fact(DisplayName = "global-switch-case-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_case_eval_global_update() => ExecutionTestFromFile("global-switch-case-eval-global-update");

    [Fact(DisplayName = "global-switch-dflt-eval-global-block-scoping.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_block_scoping() => ExecutionTestFromFile("global-switch-dflt-eval-global-block-scoping");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-block-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_block_fn_no_init() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-block-fn-no-init");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-block-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_block_fn_update() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-block-fn-update");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-fn-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_fn_no_init() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-fn-no-init");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-fn-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_fn_update() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-fn-update");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_global_init() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-global-init");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_global_update() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-global-update");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-non-enumerable-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-var-no-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_var_no_init() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-var-no-init");

    [Fact(DisplayName = "global-switch-dflt-eval-global-existing-var-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_existing_var_update() => ExecutionTestFromFile("global-switch-dflt-eval-global-existing-var-update");

    [Fact(DisplayName = "global-switch-dflt-eval-global-init.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_init() => ExecutionTestFromFile("global-switch-dflt-eval-global-init");

    [Fact(DisplayName = "global-switch-dflt-eval-global-no-skip-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_no_skip_try() => ExecutionTestFromFile("global-switch-dflt-eval-global-no-skip-try");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err_block() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err-block");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err-for-in.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err_for_in() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err-for-in");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err-for-of.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err_for_of() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err-for-of");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err_for() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err-for");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err_switch() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err-switch");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err-try.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err_try() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err-try");

    [Fact(DisplayName = "global-switch-dflt-eval-global-skip-early-err.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_skip_early_err() => ExecutionTestFromFile("global-switch-dflt-eval-global-skip-early-err");

    [Fact(DisplayName = "global-switch-dflt-eval-global-update.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_switch_dflt_eval_global_update() => ExecutionTestFromFile("global-switch-dflt-eval-global-update");
}
