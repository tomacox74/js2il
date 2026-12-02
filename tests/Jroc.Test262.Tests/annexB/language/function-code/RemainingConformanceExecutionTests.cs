namespace Jroc.Test262.Tests.annexB.language.function_code;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/function-code") { }

    [Fact(DisplayName = "block-decl-func-existing-fn-no-init.js")]
    public Task Port_block_decl_func_existing_fn_no_init() => ExecutionTestFromFile("block-decl-func-existing-fn-no-init");

    [Fact(DisplayName = "block-decl-func-existing-var-no-init.js")]
    public Task Port_block_decl_func_existing_var_no_init() => ExecutionTestFromFile("block-decl-func-existing-var-no-init");

    [Fact(DisplayName = "block-decl-func-skip-arguments.js")]
    public Task Port_block_decl_func_skip_arguments() => ExecutionTestFromFile("block-decl-func-skip-arguments");

    [Fact(DisplayName = "block-decl-func-skip-dft-param.js")]
    public Task Port_block_decl_func_skip_dft_param() => ExecutionTestFromFile("block-decl-func-skip-dft-param");

    [Fact(DisplayName = "block-decl-func-skip-early-err-block.js")]
    public Task Port_block_decl_func_skip_early_err_block() => ExecutionTestFromFile("block-decl-func-skip-early-err-block");

    [Fact(DisplayName = "block-decl-func-skip-early-err-for-in.js")]
    public Task Port_block_decl_func_skip_early_err_for_in() => ExecutionTestFromFile("block-decl-func-skip-early-err-for-in");

    [Fact(DisplayName = "block-decl-func-skip-early-err-for-of.js")]
    public Task Port_block_decl_func_skip_early_err_for_of() => ExecutionTestFromFile("block-decl-func-skip-early-err-for-of");

    [Fact(DisplayName = "block-decl-func-skip-early-err-for.js")]
    public Task Port_block_decl_func_skip_early_err_for() => ExecutionTestFromFile("block-decl-func-skip-early-err-for");

    [Fact(DisplayName = "block-decl-func-skip-early-err-switch.js")]
    public Task Port_block_decl_func_skip_early_err_switch() => ExecutionTestFromFile("block-decl-func-skip-early-err-switch");

    [Fact(DisplayName = "block-decl-func-skip-early-err-try.js")]
    public Task Port_block_decl_func_skip_early_err_try() => ExecutionTestFromFile("block-decl-func-skip-early-err-try");

    [Fact(DisplayName = "block-decl-func-skip-early-err.js")]
    public Task Port_block_decl_func_skip_early_err() => ExecutionTestFromFile("block-decl-func-skip-early-err");

    [Fact(DisplayName = "block-decl-func-skip-param.js")]
    public Task Port_block_decl_func_skip_param() => ExecutionTestFromFile("block-decl-func-skip-param");

    [Fact(DisplayName = "function-redeclaration-block.js")]
    public Task Port_function_redeclaration_block() => ExecutionTestFromFile("function-redeclaration-block");

    [Fact(DisplayName = "function-redeclaration-switch.js")]
    public Task Port_function_redeclaration_switch() => ExecutionTestFromFile("function-redeclaration-switch");

    [Fact(DisplayName = "if-decl-else-decl-a-func-existing-block-fn-update.js")]
    public Task Port_if_decl_else_decl_a_func_existing_block_fn_update() => ExecutionTestFromFile("if-decl-else-decl-a-func-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-a-func-existing-fn-no-init.js")]
    public Task Port_if_decl_else_decl_a_func_existing_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-a-func-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-a-func-existing-var-no-init.js")]
    public Task Port_if_decl_else_decl_a_func_existing_var_no_init() => ExecutionTestFromFile("if-decl-else-decl-a-func-existing-var-no-init");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err-block.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err_block() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err-block");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err-for-in.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err-for-of.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err-for.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err_for() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err-for");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err-switch.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err_switch() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err-try.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err_try() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err-try");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-early-err.js")]
    public Task Port_if_decl_else_decl_a_func_skip_early_err() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-early-err");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-param.js")]
    public Task Port_if_decl_else_decl_a_func_skip_param() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-param");

    [Fact(DisplayName = "if-decl-else-decl-a-func-update.js")]
    public Task Port_if_decl_else_decl_a_func_update() => ExecutionTestFromFile("if-decl-else-decl-a-func-update");

    [Fact(DisplayName = "if-decl-else-decl-b-func-existing-block-fn-update.js")]
    public Task Port_if_decl_else_decl_b_func_existing_block_fn_update() => ExecutionTestFromFile("if-decl-else-decl-b-func-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-b-func-existing-fn-no-init.js")]
    public Task Port_if_decl_else_decl_b_func_existing_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-b-func-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-b-func-existing-var-no-init.js")]
    public Task Port_if_decl_else_decl_b_func_existing_var_no_init() => ExecutionTestFromFile("if-decl-else-decl-b-func-existing-var-no-init");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err-block.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err_block() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err-block");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err-for-in.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err-for-of.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err-for.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err_for() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err-for");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err-switch.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err_switch() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err-try.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err_try() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err-try");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-early-err.js")]
    public Task Port_if_decl_else_decl_b_func_skip_early_err() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-early-err");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-param.js")]
    public Task Port_if_decl_else_decl_b_func_skip_param() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-param");

    [Fact(DisplayName = "if-decl-else-decl-b-func-update.js")]
    public Task Port_if_decl_else_decl_b_func_update() => ExecutionTestFromFile("if-decl-else-decl-b-func-update");

    [Fact(DisplayName = "if-decl-else-stmt-func-existing-block-fn-update.js")]
    public Task Port_if_decl_else_stmt_func_existing_block_fn_update() => ExecutionTestFromFile("if-decl-else-stmt-func-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-else-stmt-func-existing-fn-no-init.js")]
    public Task Port_if_decl_else_stmt_func_existing_fn_no_init() => ExecutionTestFromFile("if-decl-else-stmt-func-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-else-stmt-func-existing-var-no-init.js")]
    public Task Port_if_decl_else_stmt_func_existing_var_no_init() => ExecutionTestFromFile("if-decl-else-stmt-func-existing-var-no-init");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err-block.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err_block() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err-block");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err-for-in.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err-for-of.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err-for.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err_for() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err-for");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err-switch.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err_switch() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err-try.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err_try() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err-try");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-early-err.js")]
    public Task Port_if_decl_else_stmt_func_skip_early_err() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-early-err");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-param.js")]
    public Task Port_if_decl_else_stmt_func_skip_param() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-param");

    [Fact(DisplayName = "if-decl-else-stmt-func-update.js")]
    public Task Port_if_decl_else_stmt_func_update() => ExecutionTestFromFile("if-decl-else-stmt-func-update");

    [Fact(DisplayName = "if-decl-no-else-func-existing-block-fn-update.js")]
    public Task Port_if_decl_no_else_func_existing_block_fn_update() => ExecutionTestFromFile("if-decl-no-else-func-existing-block-fn-update");

    [Fact(DisplayName = "if-decl-no-else-func-existing-fn-no-init.js")]
    public Task Port_if_decl_no_else_func_existing_fn_no_init() => ExecutionTestFromFile("if-decl-no-else-func-existing-fn-no-init");

    [Fact(DisplayName = "if-decl-no-else-func-existing-var-no-init.js")]
    public Task Port_if_decl_no_else_func_existing_var_no_init() => ExecutionTestFromFile("if-decl-no-else-func-existing-var-no-init");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err-block.js")]
    public Task Port_if_decl_no_else_func_skip_early_err_block() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err-block");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err-for-in.js")]
    public Task Port_if_decl_no_else_func_skip_early_err_for_in() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err-for-in");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err-for-of.js")]
    public Task Port_if_decl_no_else_func_skip_early_err_for_of() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err-for-of");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err-for.js")]
    public Task Port_if_decl_no_else_func_skip_early_err_for() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err-for");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err-switch.js")]
    public Task Port_if_decl_no_else_func_skip_early_err_switch() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err-switch");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err-try.js")]
    public Task Port_if_decl_no_else_func_skip_early_err_try() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err-try");

    [Fact(DisplayName = "if-decl-no-else-func-skip-early-err.js")]
    public Task Port_if_decl_no_else_func_skip_early_err() => ExecutionTestFromFile("if-decl-no-else-func-skip-early-err");

    [Fact(DisplayName = "if-decl-no-else-func-skip-param.js")]
    public Task Port_if_decl_no_else_func_skip_param() => ExecutionTestFromFile("if-decl-no-else-func-skip-param");

    [Fact(DisplayName = "if-decl-no-else-func-update.js")]
    public Task Port_if_decl_no_else_func_update() => ExecutionTestFromFile("if-decl-no-else-func-update");

    [Fact(DisplayName = "if-stmt-else-decl-func-existing-block-fn-update.js")]
    public Task Port_if_stmt_else_decl_func_existing_block_fn_update() => ExecutionTestFromFile("if-stmt-else-decl-func-existing-block-fn-update");

    [Fact(DisplayName = "if-stmt-else-decl-func-existing-fn-no-init.js")]
    public Task Port_if_stmt_else_decl_func_existing_fn_no_init() => ExecutionTestFromFile("if-stmt-else-decl-func-existing-fn-no-init");

    [Fact(DisplayName = "if-stmt-else-decl-func-existing-var-no-init.js")]
    public Task Port_if_stmt_else_decl_func_existing_var_no_init() => ExecutionTestFromFile("if-stmt-else-decl-func-existing-var-no-init");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err-block.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err_block() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err-block");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err-for-in.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err_for_in() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err-for-in");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err-for-of.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err_for_of() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err-for-of");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err-for.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err_for() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err-for");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err-switch.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err_switch() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err-switch");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err-try.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err_try() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err-try");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-early-err.js")]
    public Task Port_if_stmt_else_decl_func_skip_early_err() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-early-err");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-param.js")]
    public Task Port_if_stmt_else_decl_func_skip_param() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-param");

    [Fact(DisplayName = "if-stmt-else-decl-func-update.js")]
    public Task Port_if_stmt_else_decl_func_update() => ExecutionTestFromFile("if-stmt-else-decl-func-update");

    [Fact(DisplayName = "switch-case-func-existing-fn-no-init.js")]
    public Task Port_switch_case_func_existing_fn_no_init() => ExecutionTestFromFile("switch-case-func-existing-fn-no-init");

    [Fact(DisplayName = "switch-case-func-existing-var-no-init.js")]
    public Task Port_switch_case_func_existing_var_no_init() => ExecutionTestFromFile("switch-case-func-existing-var-no-init");

    [Fact(DisplayName = "switch-case-func-skip-dft-param.js")]
    public Task Port_switch_case_func_skip_dft_param() => ExecutionTestFromFile("switch-case-func-skip-dft-param");

    [Fact(DisplayName = "switch-case-func-skip-early-err-block.js")]
    public Task Port_switch_case_func_skip_early_err_block() => ExecutionTestFromFile("switch-case-func-skip-early-err-block");

    [Fact(DisplayName = "switch-case-func-skip-early-err-for-in.js")]
    public Task Port_switch_case_func_skip_early_err_for_in() => ExecutionTestFromFile("switch-case-func-skip-early-err-for-in");

    [Fact(DisplayName = "switch-case-func-skip-early-err-for-of.js")]
    public Task Port_switch_case_func_skip_early_err_for_of() => ExecutionTestFromFile("switch-case-func-skip-early-err-for-of");

    [Fact(DisplayName = "switch-case-func-skip-early-err-for.js")]
    public Task Port_switch_case_func_skip_early_err_for() => ExecutionTestFromFile("switch-case-func-skip-early-err-for");

    [Fact(DisplayName = "switch-case-func-skip-early-err-switch.js")]
    public Task Port_switch_case_func_skip_early_err_switch() => ExecutionTestFromFile("switch-case-func-skip-early-err-switch");

    [Fact(DisplayName = "switch-case-func-skip-early-err-try.js")]
    public Task Port_switch_case_func_skip_early_err_try() => ExecutionTestFromFile("switch-case-func-skip-early-err-try");

    [Fact(DisplayName = "switch-case-func-skip-early-err.js")]
    public Task Port_switch_case_func_skip_early_err() => ExecutionTestFromFile("switch-case-func-skip-early-err");

    [Fact(DisplayName = "switch-case-func-skip-param.js")]
    public Task Port_switch_case_func_skip_param() => ExecutionTestFromFile("switch-case-func-skip-param");

    [Fact(DisplayName = "switch-dflt-func-existing-fn-no-init.js")]
    public Task Port_switch_dflt_func_existing_fn_no_init() => ExecutionTestFromFile("switch-dflt-func-existing-fn-no-init");

    [Fact(DisplayName = "switch-dflt-func-existing-var-no-init.js")]
    public Task Port_switch_dflt_func_existing_var_no_init() => ExecutionTestFromFile("switch-dflt-func-existing-var-no-init");

    [Fact(DisplayName = "switch-dflt-func-skip-dft-param.js")]
    public Task Port_switch_dflt_func_skip_dft_param() => ExecutionTestFromFile("switch-dflt-func-skip-dft-param");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err-block.js")]
    public Task Port_switch_dflt_func_skip_early_err_block() => ExecutionTestFromFile("switch-dflt-func-skip-early-err-block");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err-for-in.js")]
    public Task Port_switch_dflt_func_skip_early_err_for_in() => ExecutionTestFromFile("switch-dflt-func-skip-early-err-for-in");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err-for-of.js")]
    public Task Port_switch_dflt_func_skip_early_err_for_of() => ExecutionTestFromFile("switch-dflt-func-skip-early-err-for-of");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err-for.js")]
    public Task Port_switch_dflt_func_skip_early_err_for() => ExecutionTestFromFile("switch-dflt-func-skip-early-err-for");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err-switch.js")]
    public Task Port_switch_dflt_func_skip_early_err_switch() => ExecutionTestFromFile("switch-dflt-func-skip-early-err-switch");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err-try.js")]
    public Task Port_switch_dflt_func_skip_early_err_try() => ExecutionTestFromFile("switch-dflt-func-skip-early-err-try");

    [Fact(DisplayName = "switch-dflt-func-skip-early-err.js")]
    public Task Port_switch_dflt_func_skip_early_err() => ExecutionTestFromFile("switch-dflt-func-skip-early-err");

    [Fact(DisplayName = "switch-dflt-func-skip-param.js")]
    public Task Port_switch_dflt_func_skip_param() => ExecutionTestFromFile("switch-dflt-func-skip-param");

    [Fact(DisplayName = "block-decl-func-block-scoping.js")]
    public Task Port_block_decl_func_block_scoping() => ExecutionTestFromFile("block-decl-func-block-scoping");

    [Fact(DisplayName = "block-decl-func-existing-block-fn-no-init.js")]
    public Task Port_block_decl_func_existing_block_fn_no_init() => ExecutionTestFromFile("block-decl-func-existing-block-fn-no-init");

    [Fact(DisplayName = "block-decl-func-existing-block-fn-update.js")]
    public Task Port_block_decl_func_existing_block_fn_update() => ExecutionTestFromFile("block-decl-func-existing-block-fn-update");

    [Fact(DisplayName = "block-decl-func-existing-fn-update.js")]
    public Task Port_block_decl_func_existing_fn_update() => ExecutionTestFromFile("block-decl-func-existing-fn-update");

    [Fact(DisplayName = "block-decl-func-existing-var-update.js")]
    public Task Port_block_decl_func_existing_var_update() => ExecutionTestFromFile("block-decl-func-existing-var-update");

    [Fact(DisplayName = "block-decl-func-init.js")]
    public Task Port_block_decl_func_init() => ExecutionTestFromFile("block-decl-func-init");

    [Fact(DisplayName = "block-decl-func-no-skip-try.js")]
    public Task Port_block_decl_func_no_skip_try() => ExecutionTestFromFile("block-decl-func-no-skip-try");

    [Fact(DisplayName = "block-decl-func-update.js")]
    public Task Port_block_decl_func_update() => ExecutionTestFromFile("block-decl-func-update");

    [Fact(DisplayName = "block-decl-nested-blocks-with-fun-decl.js")]
    public Task Port_block_decl_nested_blocks_with_fun_decl() => ExecutionTestFromFile("block-decl-nested-blocks-with-fun-decl");

    [Fact(DisplayName = "block-decl-nostrict.js")]
    public Task Port_block_decl_nostrict() => ExecutionTestFromFile("block-decl-nostrict");

    [Fact(DisplayName = "if-decl-else-decl-a-func-block-scoping.js")]
    public Task Port_if_decl_else_decl_a_func_block_scoping() => ExecutionTestFromFile("if-decl-else-decl-a-func-block-scoping");

    [Fact(DisplayName = "if-decl-else-decl-a-func-existing-block-fn-no-init.js")]
    public Task Port_if_decl_else_decl_a_func_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-a-func-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-a-func-existing-fn-update.js")]
    public Task Port_if_decl_else_decl_a_func_existing_fn_update() => ExecutionTestFromFile("if-decl-else-decl-a-func-existing-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-a-func-existing-var-update.js")]
    public Task Port_if_decl_else_decl_a_func_existing_var_update() => ExecutionTestFromFile("if-decl-else-decl-a-func-existing-var-update");

    [Fact(DisplayName = "if-decl-else-decl-a-func-init.js")]
    public Task Port_if_decl_else_decl_a_func_init() => ExecutionTestFromFile("if-decl-else-decl-a-func-init");

    [Fact(DisplayName = "if-decl-else-decl-a-func-no-skip-try.js")]
    public Task Port_if_decl_else_decl_a_func_no_skip_try() => ExecutionTestFromFile("if-decl-else-decl-a-func-no-skip-try");

    [Fact(DisplayName = "if-decl-else-decl-a-func-skip-dft-param.js")]
    public Task Port_if_decl_else_decl_a_func_skip_dft_param() => ExecutionTestFromFile("if-decl-else-decl-a-func-skip-dft-param");

    [Fact(DisplayName = "if-decl-else-decl-b-func-block-scoping.js")]
    public Task Port_if_decl_else_decl_b_func_block_scoping() => ExecutionTestFromFile("if-decl-else-decl-b-func-block-scoping");

    [Fact(DisplayName = "if-decl-else-decl-b-func-existing-block-fn-no-init.js")]
    public Task Port_if_decl_else_decl_b_func_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-else-decl-b-func-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-else-decl-b-func-existing-fn-update.js")]
    public Task Port_if_decl_else_decl_b_func_existing_fn_update() => ExecutionTestFromFile("if-decl-else-decl-b-func-existing-fn-update");

    [Fact(DisplayName = "if-decl-else-decl-b-func-existing-var-update.js")]
    public Task Port_if_decl_else_decl_b_func_existing_var_update() => ExecutionTestFromFile("if-decl-else-decl-b-func-existing-var-update");

    [Fact(DisplayName = "if-decl-else-decl-b-func-init.js")]
    public Task Port_if_decl_else_decl_b_func_init() => ExecutionTestFromFile("if-decl-else-decl-b-func-init");

    [Fact(DisplayName = "if-decl-else-decl-b-func-no-skip-try.js")]
    public Task Port_if_decl_else_decl_b_func_no_skip_try() => ExecutionTestFromFile("if-decl-else-decl-b-func-no-skip-try");

    [Fact(DisplayName = "if-decl-else-decl-b-func-skip-dft-param.js")]
    public Task Port_if_decl_else_decl_b_func_skip_dft_param() => ExecutionTestFromFile("if-decl-else-decl-b-func-skip-dft-param");

    [Fact(DisplayName = "if-decl-else-stmt-func-block-scoping.js")]
    public Task Port_if_decl_else_stmt_func_block_scoping() => ExecutionTestFromFile("if-decl-else-stmt-func-block-scoping");

    [Fact(DisplayName = "if-decl-else-stmt-func-existing-block-fn-no-init.js")]
    public Task Port_if_decl_else_stmt_func_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-else-stmt-func-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-else-stmt-func-existing-fn-update.js")]
    public Task Port_if_decl_else_stmt_func_existing_fn_update() => ExecutionTestFromFile("if-decl-else-stmt-func-existing-fn-update");

    [Fact(DisplayName = "if-decl-else-stmt-func-existing-var-update.js")]
    public Task Port_if_decl_else_stmt_func_existing_var_update() => ExecutionTestFromFile("if-decl-else-stmt-func-existing-var-update");

    [Fact(DisplayName = "if-decl-else-stmt-func-init.js")]
    public Task Port_if_decl_else_stmt_func_init() => ExecutionTestFromFile("if-decl-else-stmt-func-init");

    [Fact(DisplayName = "if-decl-else-stmt-func-no-skip-try.js")]
    public Task Port_if_decl_else_stmt_func_no_skip_try() => ExecutionTestFromFile("if-decl-else-stmt-func-no-skip-try");

    [Fact(DisplayName = "if-decl-else-stmt-func-skip-dft-param.js")]
    public Task Port_if_decl_else_stmt_func_skip_dft_param() => ExecutionTestFromFile("if-decl-else-stmt-func-skip-dft-param");

    [Fact(DisplayName = "if-decl-no-else-func-block-scoping.js")]
    public Task Port_if_decl_no_else_func_block_scoping() => ExecutionTestFromFile("if-decl-no-else-func-block-scoping");

    [Fact(DisplayName = "if-decl-no-else-func-existing-block-fn-no-init.js")]
    public Task Port_if_decl_no_else_func_existing_block_fn_no_init() => ExecutionTestFromFile("if-decl-no-else-func-existing-block-fn-no-init");

    [Fact(DisplayName = "if-decl-no-else-func-existing-fn-update.js")]
    public Task Port_if_decl_no_else_func_existing_fn_update() => ExecutionTestFromFile("if-decl-no-else-func-existing-fn-update");

    [Fact(DisplayName = "if-decl-no-else-func-existing-var-update.js")]
    public Task Port_if_decl_no_else_func_existing_var_update() => ExecutionTestFromFile("if-decl-no-else-func-existing-var-update");

    [Fact(DisplayName = "if-decl-no-else-func-init.js")]
    public Task Port_if_decl_no_else_func_init() => ExecutionTestFromFile("if-decl-no-else-func-init");

    [Fact(DisplayName = "if-decl-no-else-func-no-skip-try.js")]
    public Task Port_if_decl_no_else_func_no_skip_try() => ExecutionTestFromFile("if-decl-no-else-func-no-skip-try");

    [Fact(DisplayName = "if-decl-no-else-func-skip-dft-param.js")]
    public Task Port_if_decl_no_else_func_skip_dft_param() => ExecutionTestFromFile("if-decl-no-else-func-skip-dft-param");

    [Fact(DisplayName = "if-stmt-else-decl-func-block-scoping.js")]
    public Task Port_if_stmt_else_decl_func_block_scoping() => ExecutionTestFromFile("if-stmt-else-decl-func-block-scoping");

    [Fact(DisplayName = "if-stmt-else-decl-func-existing-block-fn-no-init.js")]
    public Task Port_if_stmt_else_decl_func_existing_block_fn_no_init() => ExecutionTestFromFile("if-stmt-else-decl-func-existing-block-fn-no-init");

    [Fact(DisplayName = "if-stmt-else-decl-func-existing-fn-update.js")]
    public Task Port_if_stmt_else_decl_func_existing_fn_update() => ExecutionTestFromFile("if-stmt-else-decl-func-existing-fn-update");

    [Fact(DisplayName = "if-stmt-else-decl-func-existing-var-update.js")]
    public Task Port_if_stmt_else_decl_func_existing_var_update() => ExecutionTestFromFile("if-stmt-else-decl-func-existing-var-update");

    [Fact(DisplayName = "if-stmt-else-decl-func-init.js")]
    public Task Port_if_stmt_else_decl_func_init() => ExecutionTestFromFile("if-stmt-else-decl-func-init");

    [Fact(DisplayName = "if-stmt-else-decl-func-no-skip-try.js")]
    public Task Port_if_stmt_else_decl_func_no_skip_try() => ExecutionTestFromFile("if-stmt-else-decl-func-no-skip-try");

    [Fact(DisplayName = "if-stmt-else-decl-func-skip-dft-param.js")]
    public Task Port_if_stmt_else_decl_func_skip_dft_param() => ExecutionTestFromFile("if-stmt-else-decl-func-skip-dft-param");

    [Fact(DisplayName = "switch-case-decl-nostrict.js")]
    public Task Port_switch_case_decl_nostrict() => ExecutionTestFromFile("switch-case-decl-nostrict");

    [Fact(DisplayName = "switch-case-func-block-scoping.js")]
    public Task Port_switch_case_func_block_scoping() => ExecutionTestFromFile("switch-case-func-block-scoping");

    [Fact(DisplayName = "switch-case-func-existing-block-fn-no-init.js")]
    public Task Port_switch_case_func_existing_block_fn_no_init() => ExecutionTestFromFile("switch-case-func-existing-block-fn-no-init");

    [Fact(DisplayName = "switch-case-func-existing-block-fn-update.js")]
    public Task Port_switch_case_func_existing_block_fn_update() => ExecutionTestFromFile("switch-case-func-existing-block-fn-update");

    [Fact(DisplayName = "switch-case-func-existing-fn-update.js")]
    public Task Port_switch_case_func_existing_fn_update() => ExecutionTestFromFile("switch-case-func-existing-fn-update");

    [Fact(DisplayName = "switch-case-func-existing-var-update.js")]
    public Task Port_switch_case_func_existing_var_update() => ExecutionTestFromFile("switch-case-func-existing-var-update");

    [Fact(DisplayName = "switch-case-func-init.js")]
    public Task Port_switch_case_func_init() => ExecutionTestFromFile("switch-case-func-init");

    [Fact(DisplayName = "switch-case-func-no-skip-try.js")]
    public Task Port_switch_case_func_no_skip_try() => ExecutionTestFromFile("switch-case-func-no-skip-try");

    [Fact(DisplayName = "switch-case-func-update.js")]
    public Task Port_switch_case_func_update() => ExecutionTestFromFile("switch-case-func-update");

    [Fact(DisplayName = "switch-dflt-decl-nostrict.js")]
    public Task Port_switch_dflt_decl_nostrict() => ExecutionTestFromFile("switch-dflt-decl-nostrict");

    [Fact(DisplayName = "switch-dflt-func-block-scoping.js")]
    public Task Port_switch_dflt_func_block_scoping() => ExecutionTestFromFile("switch-dflt-func-block-scoping");

    [Fact(DisplayName = "switch-dflt-func-existing-block-fn-no-init.js")]
    public Task Port_switch_dflt_func_existing_block_fn_no_init() => ExecutionTestFromFile("switch-dflt-func-existing-block-fn-no-init");

    [Fact(DisplayName = "switch-dflt-func-existing-block-fn-update.js")]
    public Task Port_switch_dflt_func_existing_block_fn_update() => ExecutionTestFromFile("switch-dflt-func-existing-block-fn-update");

    [Fact(DisplayName = "switch-dflt-func-existing-fn-update.js")]
    public Task Port_switch_dflt_func_existing_fn_update() => ExecutionTestFromFile("switch-dflt-func-existing-fn-update");

    [Fact(DisplayName = "switch-dflt-func-existing-var-update.js")]
    public Task Port_switch_dflt_func_existing_var_update() => ExecutionTestFromFile("switch-dflt-func-existing-var-update");

    [Fact(DisplayName = "switch-dflt-func-init.js")]
    public Task Port_switch_dflt_func_init() => ExecutionTestFromFile("switch-dflt-func-init");

    [Fact(DisplayName = "switch-dflt-func-no-skip-try.js")]
    public Task Port_switch_dflt_func_no_skip_try() => ExecutionTestFromFile("switch-dflt-func-no-skip-try");

    [Fact(DisplayName = "switch-dflt-func-update.js")]
    public Task Port_switch_dflt_func_update() => ExecutionTestFromFile("switch-dflt-func-update");
}
