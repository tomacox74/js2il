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

    [Fact(DisplayName = "import-attribute-key-identifiername.js")]
    public Task Port_import_attribute_key_identifiername() => CompilationFailureTest("import-attribute-key-identifiername");

    [Fact(DisplayName = "import-attribute-key-string-double.js")]
    public Task Port_import_attribute_key_string_double() => CompilationFailureTest("import-attribute-key-string-double");

    [Fact(DisplayName = "import-attribute-key-string-single.js")]
    public Task Port_import_attribute_key_string_single() => CompilationFailureTest("import-attribute-key-string-single");

    [Fact(DisplayName = "import-attribute-many.js")]
    public Task Port_import_attribute_many() => CompilationFailureTest("import-attribute-many");

    [Fact(DisplayName = "import-attribute-newlines.js")]
    public Task Port_import_attribute_newlines() => CompilationFailureTest("import-attribute-newlines");

    [Fact(DisplayName = "import-attribute-trlng-comma.js")]
    public Task Port_import_attribute_trlng_comma() => CompilationFailureTest("import-attribute-trlng-comma");

    [Fact(DisplayName = "import-attribute-value-string-double.js")]
    public Task Port_import_attribute_value_string_double() => CompilationFailureTest("import-attribute-value-string-double");

    [Fact(DisplayName = "import-attribute-value-string-single.js")]
    public Task Port_import_attribute_value_string_single() => CompilationFailureTest("import-attribute-value-string-single");
}
