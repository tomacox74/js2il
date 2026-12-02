using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Reflect.enumerate;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Reflect/enumerate") { }

    [Fact(DisplayName = "undefined.js")]
    public Task Port_undefined() => ExecutionTestFromFile("undefined");
}
