namespace Jroc.Test262.Tests.annexB.language.statements.const_.dstr;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/const/dstr") { }

    [Fact(DisplayName = "array-pattern-emulates-undefined.js")]
    public Task Port_array_pattern_emulates_undefined() => ExecutionTestFromFile("array-pattern-emulates-undefined");

    [Fact(DisplayName = "object-pattern-emulates-undefined.js")]
    public Task Port_object_pattern_emulates_undefined() => ExecutionTestFromFile("object-pattern-emulates-undefined");
}
