using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.AsyncGeneratorFunction;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.AsyncGeneratorFunction") { }

    [Fact(DisplayName = "proto-from-ctor-realm-prototype.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_proto_from_ctor_realm_prototype() => ExecutionTestFromFile("proto-from-ctor-realm-prototype");

    [Fact(DisplayName = "proto-from-ctor-realm.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port_proto_from_ctor_realm() => ExecutionTestFromFile("proto-from-ctor-realm");
}
