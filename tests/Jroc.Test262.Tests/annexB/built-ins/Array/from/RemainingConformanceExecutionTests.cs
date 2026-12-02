namespace Jroc.Test262.Tests.annexB.built_ins.Array.from;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/Array/from") { }

    [Fact(DisplayName = "iterator-method-emulates-undefined.js")]
    public Task Port_iterator_method_emulates_undefined() => ExecutionTestFromFile("iterator-method-emulates-undefined");
}
