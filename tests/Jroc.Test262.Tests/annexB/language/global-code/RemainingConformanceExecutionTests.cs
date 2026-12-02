namespace Jroc.Test262.Tests.annexB.language.global_code;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/global-code") { }

    [Fact(DisplayName = "block-decl-global-existing-fn-no-init.js")]
    public Task Port_block_decl_global_existing_fn_no_init() => ExecutionTestFromFile("block-decl-global-existing-fn-no-init");

    [Fact(DisplayName = "block-decl-global-existing-global-init.js")]
    public Task Port_block_decl_global_existing_global_init() => ExecutionTestFromFile("block-decl-global-existing-global-init");

    [Fact(DisplayName = "block-decl-global-existing-var-no-init.js")]
    public Task Port_block_decl_global_existing_var_no_init() => ExecutionTestFromFile("block-decl-global-existing-var-no-init");

    [Fact(DisplayName = "block-decl-global-skip-early-err-block.js")]
    public Task Port_block_decl_global_skip_early_err_block() => ExecutionTestFromFile("block-decl-global-skip-early-err-block");

    [Fact(DisplayName = "block-decl-global-skip-early-err-for-in.js")]
    public Task Port_block_decl_global_skip_early_err_for_in() => ExecutionTestFromFile("block-decl-global-skip-early-err-for-in");

    [Fact(DisplayName = "block-decl-global-skip-early-err-for-of.js")]
    public Task Port_block_decl_global_skip_early_err_for_of() => ExecutionTestFromFile("block-decl-global-skip-early-err-for-of");

    [Fact(DisplayName = "block-decl-global-skip-early-err-for.js")]
    public Task Port_block_decl_global_skip_early_err_for() => ExecutionTestFromFile("block-decl-global-skip-early-err-for");

    [Fact(DisplayName = "block-decl-global-skip-early-err-switch.js")]
    public Task Port_block_decl_global_skip_early_err_switch() => ExecutionTestFromFile("block-decl-global-skip-early-err-switch");

    [Fact(DisplayName = "block-decl-global-skip-early-err-try.js")]
    public Task Port_block_decl_global_skip_early_err_try() => ExecutionTestFromFile("block-decl-global-skip-early-err-try");

    [Fact(DisplayName = "block-decl-global-skip-early-err.js")]
    public Task Port_block_decl_global_skip_early_err() => ExecutionTestFromFile("block-decl-global-skip-early-err");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-block-fn-no-init.js")]
    public Task Port_if_decl_else_decl_a_global_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-fn-no-init.js")]
    public Task Port_if_decl_else_decl_a_global_existing_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-global-init.js")]
    public Task Port_if_decl_else_decl_a_global_existing_global_init() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-global-init");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-var-no-init.js")]
    public Task Port_if_decl_else_decl_a_global_existing_var_no_init() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-var-no-init");

    [Fact(DisplayName = "if-decl-else-decl-a-global-init.js")]
    public Task Port_if_decl_else_decl_a_global_init() => ExecutionTestFromFile("if-decl-else-decl-a-global-init");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err-block.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err_block() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err-block");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err-for-in.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err-for-of.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err-for.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err_for() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err-for");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err-switch.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err_switch() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err-try.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err_try() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err-try");

    [Fact(DisplayName = "if-decl-else-decl-a-global-skip-early-err.js")]
    public Task Port_if_decl_else_decl_a_global_skip_early_err() => ExecutionTestFromFile("if-decl-else-decl-a-global-skip-early-err");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-block-fn-no-init.js")]
    public Task Port_if_decl_else_decl_b_global_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-fn-no-init.js")]
    public Task Port_if_decl_else_decl_b_global_existing_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-global-init.js")]
    public Task Port_if_decl_else_decl_b_global_existing_global_init() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-global-init");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-var-no-init.js")]
    public Task Port_if_decl_else_decl_b_global_existing_var_no_init() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-var-no-init");

    [Fact(DisplayName = "if-decl-else-decl-b-global-init.js")]
    public Task Port_if_decl_else_decl_b_global_init() => ExecutionTestFromFile("if-decl-else-decl-b-global-init");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err-block.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err_block() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err-block");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err-for-in.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err-for-of.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err-for.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err_for() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err-for");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err-switch.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err_switch() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err-try.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err_try() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err-try");

    [Fact(DisplayName = "if-decl-else-decl-b-global-skip-early-err.js")]
    public Task Port_if_decl_else_decl_b_global_skip_early_err() => ExecutionTestFromFile("if-decl-else-decl-b-global-skip-early-err");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-block-fn-no-init.js")]
    public Task Port_if_decl_else_stmt_global_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-fn-no-init.js")]
    public Task Port_if_decl_else_stmt_global_existing_fn_no_init() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-global-init.js")]
    public Task Port_if_decl_else_stmt_global_existing_global_init() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-global-init");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-var-no-init.js")]
    public Task Port_if_decl_else_stmt_global_existing_var_no_init() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-var-no-init");

    [Fact(DisplayName = "if-decl-else-stmt-global-init.js")]
    public Task Port_if_decl_else_stmt_global_init() => ExecutionTestFromFile("if-decl-else-stmt-global-init");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err-block.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err_block() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err-block");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err-for-in.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err-for-of.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err-for.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err_for() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err-for");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err-switch.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err_switch() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err-try.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err_try() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err-try");

    [Fact(DisplayName = "if-decl-else-stmt-global-skip-early-err.js")]
    public Task Port_if_decl_else_stmt_global_skip_early_err() => ExecutionTestFromFile("if-decl-else-stmt-global-skip-early-err");

    [Fact(DisplayName = "if-decl-no-else-global-existing-block-fn-no-init.js")]
    public Task Port_if_decl_no_else_global_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-no-else-global-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-no-else-global-existing-fn-no-init.js")]
    public Task Port_if_decl_no_else_global_existing_fn_no_init() => ExecutionTestFromFile("if-decl-no-else-global-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-no-else-global-existing-global-init.js")]
    public Task Port_if_decl_no_else_global_existing_global_init() => ExecutionTestFromFile("if-decl-no-else-global-existing-global-init");

    [Fact(DisplayName = "if-decl-no-else-global-existing-var-no-init.js")]
    public Task Port_if_decl_no_else_global_existing_var_no_init() => ExecutionTestFromFile("if-decl-no-else-global-existing-var-no-init");

    [Fact(DisplayName = "if-decl-no-else-global-init.js")]
    public Task Port_if_decl_no_else_global_init() => ExecutionTestFromFile("if-decl-no-else-global-init");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err-block.js")]
    public Task Port_if_decl_no_else_global_skip_early_err_block() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err-block");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err-for-in.js")]
    public Task Port_if_decl_no_else_global_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err-for-of.js")]
    public Task Port_if_decl_no_else_global_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err-for.js")]
    public Task Port_if_decl_no_else_global_skip_early_err_for() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err-for");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err-switch.js")]
    public Task Port_if_decl_no_else_global_skip_early_err_switch() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err-try.js")]
    public Task Port_if_decl_no_else_global_skip_early_err_try() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err-try");

    [Fact(DisplayName = "if-decl-no-else-global-skip-early-err.js")]
    public Task Port_if_decl_no_else_global_skip_early_err() => ExecutionTestFromFile("if-decl-no-else-global-skip-early-err");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-block-fn-no-init.js")]
    public Task Port_if_stmt_else_decl_global_existing_block_fn_no_init() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-block-fn-no-init");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-fn-no-init.js")]
    public Task Port_if_stmt_else_decl_global_existing_fn_no_init() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-fn-no-init");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-global-init.js")]
    public Task Port_if_stmt_else_decl_global_existing_global_init() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-global-init");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-var-no-init.js")]
    public Task Port_if_stmt_else_decl_global_existing_var_no_init() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-var-no-init");

    [Fact(DisplayName = "if-stmt-else-decl-global-init.js")]
    public Task Port_if_stmt_else_decl_global_init() => ExecutionTestFromFile("if-stmt-else-decl-global-init");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err-block.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err_block() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err-block");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err-for-in.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err_for_in() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err-for-in");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err-for-of.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err_for_of() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err-for-of");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err-for.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err_for() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err-for");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err-switch.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err_switch() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err-switch");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err-try.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err_try() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err-try");

    [Fact(DisplayName = "if-stmt-else-decl-global-skip-early-err.js")]
    public Task Port_if_stmt_else_decl_global_skip_early_err() => ExecutionTestFromFile("if-stmt-else-decl-global-skip-early-err");

    [Fact(DisplayName = "switch-case-global-existing-fn-no-init.js")]
    public Task Port_switch_case_global_existing_fn_no_init() => ExecutionTestFromFile("switch-case-global-existing-fn-no-init");

    [Fact(DisplayName = "switch-case-global-existing-global-init.js")]
    public Task Port_switch_case_global_existing_global_init() => ExecutionTestFromFile("switch-case-global-existing-global-init");

    [Fact(DisplayName = "switch-case-global-existing-var-no-init.js")]
    public Task Port_switch_case_global_existing_var_no_init() => ExecutionTestFromFile("switch-case-global-existing-var-no-init");

    [Fact(DisplayName = "switch-case-global-skip-early-err-block.js")]
    public Task Port_switch_case_global_skip_early_err_block() => ExecutionTestFromFile("switch-case-global-skip-early-err-block");

    [Fact(DisplayName = "switch-case-global-skip-early-err-for-in.js")]
    public Task Port_switch_case_global_skip_early_err_for_in() => ExecutionTestFromFile("switch-case-global-skip-early-err-for-in");

    [Fact(DisplayName = "switch-case-global-skip-early-err-for-of.js")]
    public Task Port_switch_case_global_skip_early_err_for_of() => ExecutionTestFromFile("switch-case-global-skip-early-err-for-of");

    [Fact(DisplayName = "switch-case-global-skip-early-err-for.js")]
    public Task Port_switch_case_global_skip_early_err_for() => ExecutionTestFromFile("switch-case-global-skip-early-err-for");

    [Fact(DisplayName = "switch-case-global-skip-early-err-switch.js")]
    public Task Port_switch_case_global_skip_early_err_switch() => ExecutionTestFromFile("switch-case-global-skip-early-err-switch");

    [Fact(DisplayName = "switch-case-global-skip-early-err-try.js")]
    public Task Port_switch_case_global_skip_early_err_try() => ExecutionTestFromFile("switch-case-global-skip-early-err-try");

    [Fact(DisplayName = "switch-case-global-skip-early-err.js")]
    public Task Port_switch_case_global_skip_early_err() => ExecutionTestFromFile("switch-case-global-skip-early-err");

    [Fact(DisplayName = "switch-dflt-global-existing-fn-no-init.js")]
    public Task Port_switch_dflt_global_existing_fn_no_init() => ExecutionTestFromFile("switch-dflt-global-existing-fn-no-init");

    [Fact(DisplayName = "switch-dflt-global-existing-global-init.js")]
    public Task Port_switch_dflt_global_existing_global_init() => ExecutionTestFromFile("switch-dflt-global-existing-global-init");

    [Fact(DisplayName = "switch-dflt-global-existing-var-no-init.js")]
    public Task Port_switch_dflt_global_existing_var_no_init() => ExecutionTestFromFile("switch-dflt-global-existing-var-no-init");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err-block.js")]
    public Task Port_switch_dflt_global_skip_early_err_block() => ExecutionTestFromFile("switch-dflt-global-skip-early-err-block");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err-for-in.js")]
    public Task Port_switch_dflt_global_skip_early_err_for_in() => ExecutionTestFromFile("switch-dflt-global-skip-early-err-for-in");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err-for-of.js")]
    public Task Port_switch_dflt_global_skip_early_err_for_of() => ExecutionTestFromFile("switch-dflt-global-skip-early-err-for-of");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err-for.js")]
    public Task Port_switch_dflt_global_skip_early_err_for() => ExecutionTestFromFile("switch-dflt-global-skip-early-err-for");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err-switch.js")]
    public Task Port_switch_dflt_global_skip_early_err_switch() => ExecutionTestFromFile("switch-dflt-global-skip-early-err-switch");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err-try.js")]
    public Task Port_switch_dflt_global_skip_early_err_try() => ExecutionTestFromFile("switch-dflt-global-skip-early-err-try");

    [Fact(DisplayName = "switch-dflt-global-skip-early-err.js")]
    public Task Port_switch_dflt_global_skip_early_err() => ExecutionTestFromFile("switch-dflt-global-skip-early-err");

    [Fact(DisplayName = "block-decl-global-block-scoping.js")]
    public Task Port_block_decl_global_block_scoping() => ExecutionTestFromFile("block-decl-global-block-scoping");

    [Fact(DisplayName = "block-decl-global-existing-block-fn-no-init.js")]
    public Task Port_block_decl_global_existing_block_fn_no_init() => ExecutionTestFromFile("block-decl-global-existing-block-fn-no-init");

    [Fact(DisplayName = "block-decl-global-existing-block-fn-update.js")]
    public Task Port_block_decl_global_existing_block_fn_update() => ExecutionTestFromFile("block-decl-global-existing-block-fn-update");

    [Fact(DisplayName = "block-decl-global-existing-fn-update.js")]
    public Task Port_block_decl_global_existing_fn_update() => ExecutionTestFromFile("block-decl-global-existing-fn-update");

    [Fact(DisplayName = "block-decl-global-existing-non-enumerable-global-init.js")]
    public Task Port_block_decl_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("block-decl-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "block-decl-global-existing-var-update.js")]
    public Task Port_block_decl_global_existing_var_update() => ExecutionTestFromFile("block-decl-global-existing-var-update");

    [Fact(DisplayName = "block-decl-global-init.js")]
    public Task Port_block_decl_global_init() => ExecutionTestFromFile("block-decl-global-init");

    [Fact(DisplayName = "block-decl-global-no-skip-try.js")]
    public Task Port_block_decl_global_no_skip_try() => ExecutionTestFromFile("block-decl-global-no-skip-try");

    [Fact(DisplayName = "block-decl-global-update.js")]
    public Task Port_block_decl_global_update() => ExecutionTestFromFile("block-decl-global-update");

    [Fact(DisplayName = "if-decl-else-decl-a-global-block-scoping.js")]
    public Task Port_if_decl_else_decl_a_global_block_scoping() => ExecutionTestFromFile("if-decl-else-decl-a-global-block-scoping");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-block-fn-update.js")]
    public Task Port_if_decl_else_decl_a_global_existing_block_fn_update() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-fn-update.js")]
    public Task Port_if_decl_else_decl_a_global_existing_fn_update() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-non-enumerable-global-init.js")]
    public Task Port_if_decl_else_decl_a_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "if-decl-else-decl-a-global-existing-var-update.js")]
    public Task Port_if_decl_else_decl_a_global_existing_var_update() => ExecutionTestFromFile("if-decl-else-decl-a-global-existing-var-update");

    [Fact(DisplayName = "if-decl-else-decl-a-global-no-skip-try.js")]
    public Task Port_if_decl_else_decl_a_global_no_skip_try() => ExecutionTestFromFile("if-decl-else-decl-a-global-no-skip-try");

    [Fact(DisplayName = "if-decl-else-decl-a-global-update.js")]
    public Task Port_if_decl_else_decl_a_global_update() => ExecutionTestFromFile("if-decl-else-decl-a-global-update");

    [Fact(DisplayName = "if-decl-else-decl-b-global-block-scoping.js")]
    public Task Port_if_decl_else_decl_b_global_block_scoping() => ExecutionTestFromFile("if-decl-else-decl-b-global-block-scoping");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-block-fn-update.js")]
    public Task Port_if_decl_else_decl_b_global_existing_block_fn_update() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-fn-update.js")]
    public Task Port_if_decl_else_decl_b_global_existing_fn_update() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-non-enumerable-global-init.js")]
    public Task Port_if_decl_else_decl_b_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "if-decl-else-decl-b-global-existing-var-update.js")]
    public Task Port_if_decl_else_decl_b_global_existing_var_update() => ExecutionTestFromFile("if-decl-else-decl-b-global-existing-var-update");

    [Fact(DisplayName = "if-decl-else-decl-b-global-no-skip-try.js")]
    public Task Port_if_decl_else_decl_b_global_no_skip_try() => ExecutionTestFromFile("if-decl-else-decl-b-global-no-skip-try");

    [Fact(DisplayName = "if-decl-else-decl-b-global-update.js")]
    public Task Port_if_decl_else_decl_b_global_update() => ExecutionTestFromFile("if-decl-else-decl-b-global-update");

    [Fact(DisplayName = "if-decl-else-stmt-global-block-scoping.js")]
    public Task Port_if_decl_else_stmt_global_block_scoping() => ExecutionTestFromFile("if-decl-else-stmt-global-block-scoping");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-block-fn-update.js")]
    public Task Port_if_decl_else_stmt_global_existing_block_fn_update() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-fn-update.js")]
    public Task Port_if_decl_else_stmt_global_existing_fn_update() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-fn-update");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-non-enumerable-global-init.js")]
    public Task Port_if_decl_else_stmt_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "if-decl-else-stmt-global-existing-var-update.js")]
    public Task Port_if_decl_else_stmt_global_existing_var_update() => ExecutionTestFromFile("if-decl-else-stmt-global-existing-var-update");

    [Fact(DisplayName = "if-decl-else-stmt-global-no-skip-try.js")]
    public Task Port_if_decl_else_stmt_global_no_skip_try() => ExecutionTestFromFile("if-decl-else-stmt-global-no-skip-try");

    [Fact(DisplayName = "if-decl-else-stmt-global-update.js")]
    public Task Port_if_decl_else_stmt_global_update() => ExecutionTestFromFile("if-decl-else-stmt-global-update");

    [Fact(DisplayName = "if-decl-no-else-global-block-scoping.js")]
    public Task Port_if_decl_no_else_global_block_scoping() => ExecutionTestFromFile("if-decl-no-else-global-block-scoping");

    [Fact(DisplayName = "if-decl-no-else-global-existing-block-fn-update.js")]
    public Task Port_if_decl_no_else_global_existing_block_fn_update() => ExecutionTestFromFile("if-decl-no-else-global-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-no-else-global-existing-fn-update.js")]
    public Task Port_if_decl_no_else_global_existing_fn_update() => ExecutionTestFromFile("if-decl-no-else-global-existing-fn-update");

    [Fact(DisplayName = "if-decl-no-else-global-existing-non-enumerable-global-init.js")]
    public Task Port_if_decl_no_else_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("if-decl-no-else-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "if-decl-no-else-global-existing-var-update.js")]
    public Task Port_if_decl_no_else_global_existing_var_update() => ExecutionTestFromFile("if-decl-no-else-global-existing-var-update");

    [Fact(DisplayName = "if-decl-no-else-global-no-skip-try.js")]
    public Task Port_if_decl_no_else_global_no_skip_try() => ExecutionTestFromFile("if-decl-no-else-global-no-skip-try");

    [Fact(DisplayName = "if-decl-no-else-global-update.js")]
    public Task Port_if_decl_no_else_global_update() => ExecutionTestFromFile("if-decl-no-else-global-update");

    [Fact(DisplayName = "if-stmt-else-decl-global-block-scoping.js")]
    public Task Port_if_stmt_else_decl_global_block_scoping() => ExecutionTestFromFile("if-stmt-else-decl-global-block-scoping");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-block-fn-update.js")]
    public Task Port_if_stmt_else_decl_global_existing_block_fn_update() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-block-fn-update");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-fn-update.js")]
    public Task Port_if_stmt_else_decl_global_existing_fn_update() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-fn-update");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-non-enumerable-global-init.js")]
    public Task Port_if_stmt_else_decl_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "if-stmt-else-decl-global-existing-var-update.js")]
    public Task Port_if_stmt_else_decl_global_existing_var_update() => ExecutionTestFromFile("if-stmt-else-decl-global-existing-var-update");

    [Fact(DisplayName = "if-stmt-else-decl-global-no-skip-try.js")]
    public Task Port_if_stmt_else_decl_global_no_skip_try() => ExecutionTestFromFile("if-stmt-else-decl-global-no-skip-try");

    [Fact(DisplayName = "if-stmt-else-decl-global-update.js")]
    public Task Port_if_stmt_else_decl_global_update() => ExecutionTestFromFile("if-stmt-else-decl-global-update");

    [Fact(DisplayName = "script-decl-lex-collision.js")]
    public Task Port_script_decl_lex_collision() => ExecutionTestFromFile("script-decl-lex-collision");

    [Fact(DisplayName = "switch-case-global-block-scoping.js")]
    public Task Port_switch_case_global_block_scoping() => ExecutionTestFromFile("switch-case-global-block-scoping");

    [Fact(DisplayName = "switch-case-global-existing-block-fn-no-init.js")]
    public Task Port_switch_case_global_existing_block_fn_no_init() => ExecutionTestFromFile("switch-case-global-existing-block-fn-no-init");

    [Fact(DisplayName = "switch-case-global-existing-block-fn-update.js")]
    public Task Port_switch_case_global_existing_block_fn_update() => ExecutionTestFromFile("switch-case-global-existing-block-fn-update");

    [Fact(DisplayName = "switch-case-global-existing-fn-update.js")]
    public Task Port_switch_case_global_existing_fn_update() => ExecutionTestFromFile("switch-case-global-existing-fn-update");

    [Fact(DisplayName = "switch-case-global-existing-non-enumerable-global-init.js")]
    public Task Port_switch_case_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("switch-case-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "switch-case-global-existing-var-update.js")]
    public Task Port_switch_case_global_existing_var_update() => ExecutionTestFromFile("switch-case-global-existing-var-update");

    [Fact(DisplayName = "switch-case-global-init.js")]
    public Task Port_switch_case_global_init() => ExecutionTestFromFile("switch-case-global-init");

    [Fact(DisplayName = "switch-case-global-no-skip-try.js")]
    public Task Port_switch_case_global_no_skip_try() => ExecutionTestFromFile("switch-case-global-no-skip-try");

    [Fact(DisplayName = "switch-case-global-update.js")]
    public Task Port_switch_case_global_update() => ExecutionTestFromFile("switch-case-global-update");

    [Fact(DisplayName = "switch-dflt-global-block-scoping.js")]
    public Task Port_switch_dflt_global_block_scoping() => ExecutionTestFromFile("switch-dflt-global-block-scoping");

    [Fact(DisplayName = "switch-dflt-global-existing-block-fn-no-init.js")]
    public Task Port_switch_dflt_global_existing_block_fn_no_init() => ExecutionTestFromFile("switch-dflt-global-existing-block-fn-no-init");

    [Fact(DisplayName = "switch-dflt-global-existing-block-fn-update.js")]
    public Task Port_switch_dflt_global_existing_block_fn_update() => ExecutionTestFromFile("switch-dflt-global-existing-block-fn-update");

    [Fact(DisplayName = "switch-dflt-global-existing-fn-update.js")]
    public Task Port_switch_dflt_global_existing_fn_update() => ExecutionTestFromFile("switch-dflt-global-existing-fn-update");

    [Fact(DisplayName = "switch-dflt-global-existing-non-enumerable-global-init.js")]
    public Task Port_switch_dflt_global_existing_non_enumerable_global_init() => ExecutionTestFromFile("switch-dflt-global-existing-non-enumerable-global-init");

    [Fact(DisplayName = "switch-dflt-global-existing-var-update.js")]
    public Task Port_switch_dflt_global_existing_var_update() => ExecutionTestFromFile("switch-dflt-global-existing-var-update");

    [Fact(DisplayName = "switch-dflt-global-init.js")]
    public Task Port_switch_dflt_global_init() => ExecutionTestFromFile("switch-dflt-global-init");

    [Fact(DisplayName = "switch-dflt-global-no-skip-try.js")]
    public Task Port_switch_dflt_global_no_skip_try() => ExecutionTestFromFile("switch-dflt-global-no-skip-try");

    [Fact(DisplayName = "switch-dflt-global-update.js")]
    public Task Port_switch_dflt_global_update() => ExecutionTestFromFile("switch-dflt-global-update");
}
