namespace Jroc.Test262.Tests.language.eval_code.indirect;

public sealed class RemainingCoreExecutionTests : DiskExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("language.eval_code.indirect") { }

    [Fact(DisplayName = "always-non-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_always_non_strict() => ExecutionTestFromFile("always-non-strict");

    [Fact(DisplayName = "block-decl-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_block_decl_strict() => ExecutionTestFromFile("block-decl-strict");

    [Fact(DisplayName = "cptn-nrml-empty-block.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_block() => ExecutionTestFromFile("cptn-nrml-empty-block");

    [Fact(DisplayName = "cptn-nrml-empty-do-while.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_do_while() => ExecutionTestFromFile("cptn-nrml-empty-do-while");

    [Fact(DisplayName = "cptn-nrml-empty-empty.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_empty() => ExecutionTestFromFile("cptn-nrml-empty-empty");

    [Fact(DisplayName = "cptn-nrml-empty-for.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_for() => ExecutionTestFromFile("cptn-nrml-empty-for");

    [Fact(DisplayName = "cptn-nrml-empty-if.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_if() => ExecutionTestFromFile("cptn-nrml-empty-if");

    [Fact(DisplayName = "cptn-nrml-empty-switch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_switch() => ExecutionTestFromFile("cptn-nrml-empty-switch");

    [Fact(DisplayName = "cptn-nrml-empty-var.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_var() => ExecutionTestFromFile("cptn-nrml-empty-var");

    [Fact(DisplayName = "cptn-nrml-empty-while.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_empty_while() => ExecutionTestFromFile("cptn-nrml-empty-while");

    [Fact(DisplayName = "cptn-nrml-expr-obj.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_expr_obj() => ExecutionTestFromFile("cptn-nrml-expr-obj");

    [Fact(DisplayName = "cptn-nrml-expr-prim.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_nrml_expr_prim() => ExecutionTestFromFile("cptn-nrml-expr-prim");

    [Fact(DisplayName = "export.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_export() => ExecutionTestFromFile("export");

    [Fact(DisplayName = "global-env-rec-catch.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_env_rec_catch() => ExecutionTestFromFile("global-env-rec-catch");

    [Fact(DisplayName = "global-env-rec-eval.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_env_rec_eval() => ExecutionTestFromFile("global-env-rec-eval");

    [Fact(DisplayName = "global-env-rec-fun.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_env_rec_fun() => ExecutionTestFromFile("global-env-rec-fun");

    [Fact(DisplayName = "global-env-rec-with.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_env_rec_with() => ExecutionTestFromFile("global-env-rec-with");

    [Fact(DisplayName = "global-env-rec.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_global_env_rec() => ExecutionTestFromFile("global-env-rec");

    [Fact(DisplayName = "import.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_import() => ExecutionTestFromFile("import");

    [Fact(DisplayName = "lex-env-distinct-cls.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_distinct_cls() => ExecutionTestFromFile("lex-env-distinct-cls");

    [Fact(DisplayName = "lex-env-distinct-const.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_distinct_const() => ExecutionTestFromFile("lex-env-distinct-const");

    [Fact(DisplayName = "lex-env-distinct-let.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_distinct_let() => ExecutionTestFromFile("lex-env-distinct-let");

    [Fact(DisplayName = "lex-env-heritage.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_heritage() => ExecutionTestFromFile("lex-env-heritage");

    [Fact(DisplayName = "lex-env-no-init-cls.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_no_init_cls() => ExecutionTestFromFile("lex-env-no-init-cls");

    [Fact(DisplayName = "lex-env-no-init-const.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_no_init_const() => ExecutionTestFromFile("lex-env-no-init-const");

    [Fact(DisplayName = "lex-env-no-init-let.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_lex_env_no_init_let() => ExecutionTestFromFile("lex-env-no-init-let");

    [Fact(DisplayName = "new.target.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_new_target() => ExecutionTestFromFile("new.target");

    [Fact(DisplayName = "non-definable-function-with-function.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_definable_function_with_function() => ExecutionTestFromFile("non-definable-function-with-function");

    [Fact(DisplayName = "non-definable-function-with-variable.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_definable_function_with_variable() => ExecutionTestFromFile("non-definable-function-with-variable");

    [Fact(DisplayName = "non-definable-global-function.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_definable_global_function() => ExecutionTestFromFile("non-definable-global-function");

    [Fact(DisplayName = "non-definable-global-generator.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_definable_global_generator() => ExecutionTestFromFile("non-definable-global-generator");

    [Fact(DisplayName = "non-definable-global-var.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_definable_global_var() => ExecutionTestFromFile("non-definable-global-var");

    [Fact(DisplayName = "non-string-object.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_string_object() => ExecutionTestFromFile("non-string-object");

    [Fact(DisplayName = "non-string-primitive.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_non_string_primitive() => ExecutionTestFromFile("non-string-primitive");

    [Fact(DisplayName = "parse-failure-1.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_parse_failure_1() => ExecutionTestFromFile("parse-failure-1");

    [Fact(DisplayName = "parse-failure-2.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_parse_failure_2() => ExecutionTestFromFile("parse-failure-2", allowUnhandledException: true);

    [Fact(DisplayName = "parse-failure-3.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_parse_failure_3() => ExecutionTestFromFile("parse-failure-3");

    [Fact(DisplayName = "parse-failure-4.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_parse_failure_4() => ExecutionTestFromFile("parse-failure-4");

    [Fact(DisplayName = "parse-failure-5.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_parse_failure_5() => ExecutionTestFromFile("parse-failure-5");

    [Fact(DisplayName = "parse-failure-6.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_parse_failure_6() => ExecutionTestFromFile("parse-failure-6");

    [Fact(DisplayName = "realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_realm() => ExecutionTestFromFile("realm");

    [Fact(DisplayName = "super-call.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_super_call() => ExecutionTestFromFile("super-call");

    [Fact(DisplayName = "super-prop.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_super_prop() => ExecutionTestFromFile("super-prop");

    [Fact(DisplayName = "switch-case-decl-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_switch_case_decl_strict() => ExecutionTestFromFile("switch-case-decl-strict");

    [Fact(DisplayName = "switch-dflt-decl-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_switch_dflt_decl_strict() => ExecutionTestFromFile("switch-dflt-decl-strict");

    [Fact(DisplayName = "this-value-func.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_this_value_func() => ExecutionTestFromFile("this-value-func");

    [Fact(DisplayName = "this-value-global.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_this_value_global() => ExecutionTestFromFile("this-value-global");

    [Fact(DisplayName = "var-env-func-init-global-new.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_func_init_global_new() => ExecutionTestFromFile("var-env-func-init-global-new");

    [Fact(DisplayName = "var-env-func-init-global-update-configurable.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_func_init_global_update_configurable() => ExecutionTestFromFile("var-env-func-init-global-update-configurable");

    [Fact(DisplayName = "var-env-func-init-global-update-non-configurable.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_func_init_global_update_non_configurable() => ExecutionTestFromFile("var-env-func-init-global-update-non-configurable");

    [Fact(DisplayName = "var-env-func-init-multi.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_func_init_multi() => ExecutionTestFromFile("var-env-func-init-multi");

    [Fact(DisplayName = "var-env-func-non-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_func_non_strict() => ExecutionTestFromFile("var-env-func-non-strict");

    [Fact(DisplayName = "var-env-func-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_func_strict() => ExecutionTestFromFile("var-env-func-strict");

    [Fact(DisplayName = "var-env-global-lex-non-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_global_lex_non_strict() => ExecutionTestFromFile("var-env-global-lex-non-strict");

    [Fact(DisplayName = "var-env-global-lex-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_global_lex_strict() => ExecutionTestFromFile("var-env-global-lex-strict");

    [Fact(DisplayName = "var-env-lower-lex-non-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_lower_lex_non_strict() => ExecutionTestFromFile("var-env-lower-lex-non-strict");

    [Fact(DisplayName = "var-env-lower-lex-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_lower_lex_strict() => ExecutionTestFromFile("var-env-lower-lex-strict");

    [Fact(DisplayName = "var-env-var-init-global-exstng.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_var_init_global_exstng() => ExecutionTestFromFile("var-env-var-init-global-exstng");

    [Fact(DisplayName = "var-env-var-init-global-new.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_var_init_global_new() => ExecutionTestFromFile("var-env-var-init-global-new");

    [Fact(DisplayName = "var-env-var-non-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_var_non_strict() => ExecutionTestFromFile("var-env-var-non-strict");

    [Fact(DisplayName = "var-env-var-strict.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_var_env_var_strict() => ExecutionTestFromFile("var-env-var-strict");
}
