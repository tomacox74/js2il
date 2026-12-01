namespace Jroc.Test262.Tests.language.statements.empty;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/empty") { }

    [Fact(DisplayName = "cptn-value.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_cptn_value() => ExecutionTestFromFile("cptn-value");
}
