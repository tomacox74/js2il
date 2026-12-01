using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ShadowRealm.prototype.evaluate;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/ShadowRealm/prototype/evaluate") { }

    [Fact(DisplayName = "errors-from-the-other-realm-is-wrapped-into-a-typeerror.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_errors_from_the_other_realm_is_wrapped_into_a_typeerror() => ExecutionTestFromFile("errors-from-the-other-realm-is-wrapped-into-a-typeerror");
}
