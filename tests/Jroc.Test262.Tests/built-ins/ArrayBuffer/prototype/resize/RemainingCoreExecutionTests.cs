using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ArrayBuffer.prototype.resize;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.ArrayBuffer.prototype.resize") { }

    [Fact(DisplayName = "this-is-immutable-arraybuffer-object.js")]
    public Task Port_this_is_immutable_arraybuffer_object() => ExecutionTestFromFile("this-is-immutable-arraybuffer-object");
}
