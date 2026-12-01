using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.decodeURIComponent;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/decodeURIComponent") { }

    [Fact(DisplayName = "throw-URIError.js")]
    public Task Port_throw_URIError() => ExecutionTestFromFile("throw-URIError");
}
