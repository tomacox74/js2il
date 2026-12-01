using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Function.internals.Construct;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Function.internals.Construct") { }

    [Fact(DisplayName = "derived-return-val-realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_derived_return_val_realm() => ExecutionTestFromFile("derived-return-val-realm");

    [Fact(DisplayName = "derived-this-uninitialized-realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_derived_this_uninitialized_realm() => ExecutionTestFromFile("derived-this-uninitialized-realm");
}
