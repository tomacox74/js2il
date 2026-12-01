namespace Jroc.Test262.Tests.annexB.built_ins.RegExp;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp") { }

    [Fact(DisplayName = "RegExp-decimal-escape-class-range.js")]
    public Task Port_RegExp_decimal_escape_class_range() => ExecutionTestFromFile("RegExp-decimal-escape-class-range");

    [Fact(DisplayName = "RegExp-invalid-control-escape-character-class-range.js")]
    public Task Port_RegExp_invalid_control_escape_character_class_range() => ExecutionTestFromFile("RegExp-invalid-control-escape-character-class-range");

    [Fact(DisplayName = "RegExp-leading-escape-BMP.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_RegExp_leading_escape_BMP() => ExecutionTestFromFile("RegExp-leading-escape-BMP");

    [Fact(DisplayName = "RegExp-trailing-escape-BMP.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_RegExp_trailing_escape_BMP() => ExecutionTestFromFile("RegExp-trailing-escape-BMP");

    [Fact(DisplayName = "incomplete_hex_unicode_escape.js")]
    public Task Port_incomplete_hex_unicode_escape() => ExecutionTestFromFile("incomplete_hex_unicode_escape");
}
