namespace Jroc.Test262.Tests.language.statements.while_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/while") { }

    [Fact(DisplayName = "S12.6.2_A3.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_2_A3() => ExecutionTestFromFile("S12.6.2_A3");

    [Fact(DisplayName = "S12.6.2_A5.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_2_A5() => ExecutionTestFromFile("S12.6.2_A5");

    [Fact(DisplayName = "S12.6.2_A6_T6.js")]
    public Task Port_S12_6_2_A6_T6() => CompilationFailureTest("S12.6.2_A6_T6");

    [Fact(DisplayName = "S12.6.2_A7.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_2_A7() => ExecutionTestFromFile("S12.6.2_A7");

    [Fact(DisplayName = "S12.6.2_A8.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_S12_6_2_A8() => ExecutionTestFromFile("S12.6.2_A8");

    [Fact(DisplayName = "cptn-abrupt-empty.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_abrupt_empty() => ExecutionTestFromFile("cptn-abrupt-empty");

    [Fact(DisplayName = "cptn-iter.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_iter() => ExecutionTestFromFile("cptn-iter");

    [Fact(DisplayName = "cptn-no-iter.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_no_iter() => ExecutionTestFromFile("cptn-no-iter");

    [Fact(DisplayName = "decl-async-fun.js")]
    public Task Port_decl_async_fun() => CompilationFailureTest("decl-async-fun");

    [Fact(DisplayName = "decl-async-gen.js")]
    public Task Port_decl_async_gen() => CompilationFailureTest("decl-async-gen");

    [Fact(DisplayName = "decl-cls.js")]
    public Task Port_decl_cls() => CompilationFailureTest("decl-cls");

    [Fact(DisplayName = "decl-const.js")]
    public Task Port_decl_const() => CompilationFailureTest("decl-const");

    [Fact(DisplayName = "decl-fun.js")]
    public Task Port_decl_fun() => CompilationFailureTest("decl-fun");

    [Fact(DisplayName = "decl-gen.js")]
    public Task Port_decl_gen() => CompilationFailureTest("decl-gen");

    [Fact(DisplayName = "decl-let.js")]
    public Task Port_decl_let() => CompilationFailureTest("decl-let");

    [Fact(DisplayName = "labelled-fn-stmt.js")]
    public Task Port_labelled_fn_stmt() => CompilationFailureTest("labelled-fn-stmt");

    [Fact(DisplayName = "let-array-with-newline.js")]
    public Task Port_let_array_with_newline() => CompilationFailureTest("let-array-with-newline");

    [Fact(DisplayName = "let-block-with-newline.js")]
    public Task Port_let_block_with_newline() => ExecutionTestFromFile("let-block-with-newline");

    [Fact(DisplayName = "let-identifier-with-newline.js")]
    public Task Port_let_identifier_with_newline() => ExecutionTestFromFile("let-identifier-with-newline");
}
