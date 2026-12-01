namespace Jroc.Test262.Tests.annexB.language.statements.function;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/function") { }

    [Fact(DisplayName = "default-parameters-emulates-undefined.js")]
    public Task Port_default_parameters_emulates_undefined() => ExecutionTestFromFile("default-parameters-emulates-undefined");
}
