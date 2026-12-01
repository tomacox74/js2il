using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Map;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.Map") { }

    [Fact(DisplayName = "iterator-close-after-set-failure.js")]
    public Task Port_iterator_close_after_set_failure() => ExecutionTestFromFile("iterator-close-after-set-failure");

    [Fact(DisplayName = "iterator-close-failure-after-set-failure.js")]
    public Task Port_iterator_close_failure_after_set_failure() => ExecutionTestFromFile("iterator-close-failure-after-set-failure");

    [Fact(DisplayName = "iterator-item-first-entry-returns-abrupt.js")]
    public Task Port_iterator_item_first_entry_returns_abrupt() => ExecutionTestFromFile("iterator-item-first-entry-returns-abrupt");

    [Fact(DisplayName = "iterator-item-second-entry-returns-abrupt.js")]
    public Task Port_iterator_item_second_entry_returns_abrupt() => ExecutionTestFromFile("iterator-item-second-entry-returns-abrupt");
}
