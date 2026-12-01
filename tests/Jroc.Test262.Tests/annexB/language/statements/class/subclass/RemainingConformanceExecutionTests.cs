namespace Jroc.Test262.Tests.annexB.language.statements.class_.subclass;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/class/subclass") { }

    [Fact(DisplayName = "superclass-emulates-undefined.js")]
    public Task Port_superclass_emulates_undefined() => ExecutionTestFromFile("superclass-emulates-undefined");

    [Fact(DisplayName = "superclass-prototype-emulates-undefined.js")]
    public Task Port_superclass_prototype_emulates_undefined() => ExecutionTestFromFile("superclass-prototype-emulates-undefined");
}
