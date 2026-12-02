namespace Jroc.Test262.Tests.language.statements.const_;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/statements/const") { }

    [Fact(DisplayName = "static-init-await-binding-valid.js")]
    public Task Port_static_init_await_binding_valid() => ExecutionTestFromFile("static-init-await-binding-valid");
}
