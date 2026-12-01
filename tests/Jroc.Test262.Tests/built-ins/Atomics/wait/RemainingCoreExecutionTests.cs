using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Atomics.wait;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.Atomics.wait") { }

    [Fact(DisplayName = "false-for-timeout.js")]
    public Task Port_false_for_timeout() => ExecutionTestFromFile("false-for-timeout");

    [Fact(DisplayName = "negative-timeout.js")]
    public Task Port_negative_timeout() => ExecutionTestFromFile("negative-timeout");

    [Fact(DisplayName = "null-for-timeout.js")]
    public Task Port_null_for_timeout() => ExecutionTestFromFile("null-for-timeout");

    [Fact(DisplayName = "object-for-timeout.js")]
    public Task Port_object_for_timeout() => ExecutionTestFromFile("object-for-timeout");

    [Fact(DisplayName = "true-for-timeout.js")]
    public Task Port_true_for_timeout() => ExecutionTestFromFile("true-for-timeout");
}
