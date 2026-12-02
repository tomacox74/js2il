namespace Jroc.Test262.Tests.language.module_code;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/module-code") { }

    [Fact(DisplayName = "instn-iee-err-circular-as.js")]
    public Task Port_instn_iee_err_circular_as() => CompilationFailureTest("instn-iee-err-circular-as");

    [Fact(DisplayName = "instn-iee-err-circular.js")]
    public Task Port_instn_iee_err_circular() => CompilationFailureTest("instn-iee-err-circular");

    [Fact(DisplayName = "instn-iee-err-dflt-thru-star-as.js")]
    public Task Port_instn_iee_err_dflt_thru_star_as() => CompilationFailureTest("instn-iee-err-dflt-thru-star-as");

    [Fact(DisplayName = "instn-iee-err-dflt-thru-star.js")]
    public Task Port_instn_iee_err_dflt_thru_star() => CompilationFailureTest("instn-iee-err-dflt-thru-star");

    [Fact(DisplayName = "instn-named-err-dflt-thru-star-as.js")]
    public Task Port_instn_named_err_dflt_thru_star_as() => CompilationFailureTest("instn-named-err-dflt-thru-star-as");

    [Fact(DisplayName = "instn-named-err-dflt-thru-star-dflt.js")]
    public Task Port_instn_named_err_dflt_thru_star_dflt() => CompilationFailureTest("instn-named-err-dflt-thru-star-dflt");

    [Fact(DisplayName = "instn-resolve-empty-export.js")]
    public Task Port_instn_resolve_empty_export() => CompilationFailureTest("instn-resolve-empty-export");

    [Fact(DisplayName = "instn-resolve-empty-import.js")]
    public Task Port_instn_resolve_empty_import() => CompilationFailureTest("instn-resolve-empty-import");

    [Fact(DisplayName = "instn-resolve-err-syntax-1.js")]
    public Task Port_instn_resolve_err_syntax_1() => CompilationFailureTest("instn-resolve-err-syntax-1");

    [Fact(DisplayName = "instn-resolve-err-syntax-2.js")]
    public Task Port_instn_resolve_err_syntax_2() => CompilationFailureTest("instn-resolve-err-syntax-2");

    [Fact(DisplayName = "instn-resolve-order-depth.js")]
    public Task Port_instn_resolve_order_depth() => CompilationFailureTest("instn-resolve-order-depth");

    [Fact(DisplayName = "instn-resolve-order-src.js")]
    public Task Port_instn_resolve_order_src() => CompilationFailureTest("instn-resolve-order-src");

    [Fact(DisplayName = "instn-iee-err-not-found-as.js")]
    public Task Port_instn_iee_err_not_found_as() => CompilationFailureTest("instn-iee-err-not-found-as");

    [Fact(DisplayName = "instn-iee-err-not-found.js")]
    public Task Port_instn_iee_err_not_found() => CompilationFailureTest("instn-iee-err-not-found");

    [Fact(DisplayName = "instn-named-err-not-found-as.js")]
    public Task Port_instn_named_err_not_found_as() => CompilationFailureTest("instn-named-err-not-found-as");

    [Fact(DisplayName = "instn-named-err-not-found-dflt.js")]
    public Task Port_instn_named_err_not_found_dflt() => CompilationFailureTest("instn-named-err-not-found-dflt");

    [Fact(DisplayName = "instn-named-err-not-found.js")]
    public Task Port_instn_named_err_not_found() => CompilationFailureTest("instn-named-err-not-found");

    [Fact(DisplayName = "instn-star-err-not-found.js")]
    public Task Port_instn_star_err_not_found() => CompilationFailureTest("instn-star-err-not-found");

    [Fact(DisplayName = "verify-dfs.js")]
    public Task Port_verify_dfs() => ExecutionTestFromFile("verify-dfs");
}
