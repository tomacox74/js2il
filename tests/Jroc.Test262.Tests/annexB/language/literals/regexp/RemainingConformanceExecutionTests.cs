namespace Jroc.Test262.Tests.annexB.language.literals.regexp;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/literals/regexp") { }

    [Fact(DisplayName = "extended-pattern-char.js")]
    public Task Port_extended_pattern_char() => ExecutionTestFromFile("extended-pattern-char");

    [Fact(DisplayName = "non-empty-class-ranges-no-dash.js")]
    public Task Port_non_empty_class_ranges_no_dash() => ExecutionTestFromFile("non-empty-class-ranges-no-dash");

    [Fact(DisplayName = "non-empty-class-ranges.js")]
    public Task Port_non_empty_class_ranges() => ExecutionTestFromFile("non-empty-class-ranges");

    [Fact(DisplayName = "quantifiable-assertion-followed-by.js")]
    public Task Port_quantifiable_assertion_followed_by() => ExecutionTestFromFile("quantifiable-assertion-followed-by");

    [Fact(DisplayName = "quantifiable-assertion-not-followed-by.js")]
    public Task Port_quantifiable_assertion_not_followed_by() => ExecutionTestFromFile("quantifiable-assertion-not-followed-by");

    [Fact(DisplayName = "class-escape.js")]
    public Task Port_class_escape() => ExecutionTestFromFile("class-escape");

    [Fact(DisplayName = "identity-escape.js")]
    public Task Port_identity_escape() => ExecutionTestFromFile("identity-escape");

    [Fact(DisplayName = "legacy-octal-escape.js")]
    public Task Port_legacy_octal_escape() => ExecutionTestFromFile("legacy-octal-escape");
}
