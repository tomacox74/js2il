namespace Jroc.Test262.Tests.language.module_code.ambiguous_export_bindings;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/module-code/ambiguous-export-bindings") { }

    [Fact(DisplayName = "error-export-from-named-as.js")]
    public Task Port_error_export_from_named_as() => CompilationFailureTest("error-export-from-named-as");

    [Fact(DisplayName = "error-export-from-named.js")]
    public Task Port_error_export_from_named() => CompilationFailureTest("error-export-from-named");

    [Fact(DisplayName = "error-import-named-as.js")]
    public Task Port_error_import_named_as() => CompilationFailureTest("error-import-named-as");

    [Fact(DisplayName = "error-import-named.js")]
    public Task Port_error_import_named() => CompilationFailureTest("error-import-named");
}
