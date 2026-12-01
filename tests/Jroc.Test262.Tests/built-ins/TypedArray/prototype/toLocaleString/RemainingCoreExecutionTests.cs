using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.toLocaleString;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.toLocaleString") { }

    [Fact(DisplayName = "detached-buffer.js")]
    public Task Port_detached_buffer() => ExecutionTestFromFile("detached-buffer");

    [Fact(DisplayName = "user-provided-tolocalestring-grow.js")]
    public Task Port_user_provided_tolocalestring_grow() => ExecutionTestFromFile("user-provided-tolocalestring-grow");

    [Fact(DisplayName = "user-provided-tolocalestring-shrink.js")]
    public Task Port_user_provided_tolocalestring_shrink() => ExecutionTestFromFile("user-provided-tolocalestring-shrink");
}
