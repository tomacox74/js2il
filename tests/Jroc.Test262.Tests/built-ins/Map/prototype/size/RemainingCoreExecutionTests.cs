using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Map.prototype.size;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.Map.prototype.size") { }

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");
}
