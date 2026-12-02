using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.SetIteratorPrototype.next;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/SetIteratorPrototype/next") { }

    [Fact(DisplayName = "iteration.js")]
    public Task Port_iteration() => ExecutionTestFromFile("iteration");

    [Fact(DisplayName = "this-not-object-throw-entries.js")]
    public Task Port_this_not_object_throw_entries() => ExecutionTestFromFile("this-not-object-throw-entries");

    [Fact(DisplayName = "this-not-object-throw-keys.js")]
    public Task Port_this_not_object_throw_keys() => ExecutionTestFromFile("this-not-object-throw-keys");

    [Fact(DisplayName = "this-not-object-throw-prototype-iterator.js")]
    public Task Port_this_not_object_throw_prototype_iterator() => ExecutionTestFromFile("this-not-object-throw-prototype-iterator");

    [Fact(DisplayName = "this-not-object-throw-values.js")]
    public Task Port_this_not_object_throw_values() => ExecutionTestFromFile("this-not-object-throw-values");
}
