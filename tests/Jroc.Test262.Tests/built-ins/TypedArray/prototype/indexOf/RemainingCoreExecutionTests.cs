using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArray.prototype.indexOf;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArray.prototype.indexOf") { }

    [Fact(DisplayName = "coerced-searchelement-fromindex-grow.js")]
    public Task Port_coerced_searchelement_fromindex_grow() => ExecutionTestFromFile("coerced-searchelement-fromindex-grow");

    [Fact(DisplayName = "coerced-searchelement-fromindex-shrink.js")]
    public Task Port_coerced_searchelement_fromindex_shrink() => ExecutionTestFromFile("coerced-searchelement-fromindex-shrink");
}
