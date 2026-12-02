using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ShadowRealm.prototype.importValue;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/ShadowRealm/prototype/importValue") { }

    [Fact(DisplayName = "descriptor.js")]
    public Task Port_descriptor() => ExecutionTestFromFile("descriptor");

    [Fact(DisplayName = "import-value.js")]
    public Task Port_import_value() => ExecutionTestFromFile("import-value");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "not-constructor.js")]
    public Task Port_not_constructor() => ExecutionTestFromFile("not-constructor");

    [Fact(DisplayName = "proto.js")]
    public Task Port_proto() => ExecutionTestFromFile("proto");

    [Fact(DisplayName = "specifier-tostring.js")]
    public Task Port_specifier_tostring() => ExecutionTestFromFile("specifier-tostring");

    [Fact(DisplayName = "throws-if-exportname-not-string.js")]
    public Task Port_throws_if_exportname_not_string() => ExecutionTestFromFile("throws-if-exportname-not-string");

    [Fact(DisplayName = "throws-if-import-value-does-not-exist.js")]
    public Task Port_throws_if_import_value_does_not_exist() => ExecutionTestFromFile("throws-if-import-value-does-not-exist");

    [Fact(DisplayName = "throws-typeerror-import-syntax-error.js")]
    public Task Port_throws_typeerror_import_syntax_error() => ExecutionTestFromFile("throws-typeerror-import-syntax-error");

    [Fact(DisplayName = "throws-typeerror-import-throws.js")]
    public Task Port_throws_typeerror_import_throws() => ExecutionTestFromFile("throws-typeerror-import-throws");

    [Fact(DisplayName = "validates-realm-object.js")]
    public Task Port_validates_realm_object() => ExecutionTestFromFile("validates-realm-object");
}
