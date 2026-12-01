using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Function.internals.Call;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Function.internals.Call") { }

    [Fact(DisplayName = "class-ctor-realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_class_ctor_realm() => ExecutionTestFromFile("class-ctor-realm");
}
