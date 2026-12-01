namespace Jroc.Test262.Tests.annexB.language.expressions.template_literal;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/template-literal") { }

    [Fact(DisplayName = "legacy-octal-escape-sequence-non-strict.js")]
    public Task Port_legacy_octal_escape_sequence_non_strict() => ExecutionTestFromFile("legacy-octal-escape-sequence-non-strict");

    [Fact(DisplayName = "legacy-octal-escape-sequence-strict.js")]
    public Task Port_legacy_octal_escape_sequence_strict() => CompilationFailureTest("legacy-octal-escape-sequence-strict");
}
