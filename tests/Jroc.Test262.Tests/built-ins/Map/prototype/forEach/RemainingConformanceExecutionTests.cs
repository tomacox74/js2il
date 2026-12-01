using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Map.prototype.forEach;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Map/prototype/forEach") { }

    [Fact(DisplayName = "iterates-values-deleted-then-readded.js")]
    public Task Port_iterates_values_deleted_then_readded() => ExecutionTestFromFile("iterates-values-deleted-then-readded");
}
