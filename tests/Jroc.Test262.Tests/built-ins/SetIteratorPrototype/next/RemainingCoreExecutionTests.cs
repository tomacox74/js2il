using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.SetIteratorPrototype.next;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.SetIteratorPrototype.next") { }

    [Fact(DisplayName = "does-not-have-mapiterator-internal-slots-set.js")]
    public Task Port_does_not_have_mapiterator_internal_slots_set() => ExecutionTestFromFile("does-not-have-mapiterator-internal-slots-set");

    [Fact(DisplayName = "does-not-have-mapiterator-internal-slots.js")]
    public Task Port_does_not_have_mapiterator_internal_slots() => ExecutionTestFromFile("does-not-have-mapiterator-internal-slots");

    [Fact(DisplayName = "iteration-mutable.js")]
    public Task Port_iteration_mutable() => ExecutionTestFromFile("iteration-mutable");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");
}
