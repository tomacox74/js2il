using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.TypedArrayConstructors.ctors_bigint.buffer_arg;

public sealed class RemainingCoreExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingCoreExecutionTests() : base("built_ins.TypedArrayConstructors.ctors_bigint.buffer_arg") { }

    [Fact(DisplayName = "proto-from-ctor-realm-sab.js")]
    public Task Port_proto_from_ctor_realm_sab() => ExecutionTestFromFile("proto-from-ctor-realm-sab");
}
