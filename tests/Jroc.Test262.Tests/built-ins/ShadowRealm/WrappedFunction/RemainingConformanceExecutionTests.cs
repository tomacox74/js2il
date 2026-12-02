using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ShadowRealm.WrappedFunction;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/ShadowRealm/WrappedFunction") { }

    [Fact(DisplayName = "length-throws-typeerror.js")]
    public Task Port_length_throws_typeerror() => ExecutionTestFromFile("length-throws-typeerror");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name-throws-typeerror.js")]
    public Task Port_name_throws_typeerror() => ExecutionTestFromFile("name-throws-typeerror");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "throws-typeerror-on-revoked-proxy.js")]
    public Task Port_throws_typeerror_on_revoked_proxy() => ExecutionTestFromFile("throws-typeerror-on-revoked-proxy");
}
