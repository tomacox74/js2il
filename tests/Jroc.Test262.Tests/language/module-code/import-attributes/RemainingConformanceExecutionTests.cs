namespace Jroc.Test262.Tests.language.module_code.import_attributes;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/module-code/import-attributes") { }

    [Fact(DisplayName = "allow-nlt-before-with.js")]
    public Task Port_allow_nlt_before_with() => CompilationFailureTest("allow-nlt-before-with");

    [Fact(DisplayName = "early-dup-attribute-key-export.js")]
    public Task Port_early_dup_attribute_key_export() => CompilationFailureTest("early-dup-attribute-key-export");

    [Fact(DisplayName = "early-dup-attribute-key-import-nobinding.js")]
    public Task Port_early_dup_attribute_key_import_nobinding() => CompilationFailureTest("early-dup-attribute-key-import-nobinding");

    [Fact(DisplayName = "early-dup-attribute-key-import-withbinding.js")]
    public Task Port_early_dup_attribute_key_import_withbinding() => CompilationFailureTest("early-dup-attribute-key-import-withbinding");
}
