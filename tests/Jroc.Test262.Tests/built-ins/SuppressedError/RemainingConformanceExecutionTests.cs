using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.SuppressedError;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/SuppressedError") { }

    [Fact(DisplayName = "newtarget-proto-custom.js")]
    public Task Port_newtarget_proto_custom() => ExecutionTestFromFile("newtarget-proto-custom");

    [Fact(DisplayName = "proto-from-ctor-realm.js")]
    public Task Port_proto_from_ctor_realm() => ExecutionTestFromFile("proto-from-ctor-realm");
}
