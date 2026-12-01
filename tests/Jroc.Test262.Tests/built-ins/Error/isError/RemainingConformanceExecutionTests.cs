using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Error.isError;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Error/isError") { }

    [Fact(DisplayName = "non-error-objects-other-realm.js")]
    public Task Port_non_error_objects_other_realm() => ExecutionTestFromFile("non-error-objects-other-realm");
}
