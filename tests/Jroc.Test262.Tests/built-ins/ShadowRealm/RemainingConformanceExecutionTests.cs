using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.ShadowRealm;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/ShadowRealm") { }

    [Fact(DisplayName = "constructor.js")]
    public Task Port_constructor() => ExecutionTestFromFile("constructor");

    [Fact(DisplayName = "descriptor.js")]
    public Task Port_descriptor() => ExecutionTestFromFile("descriptor");

    [Fact(DisplayName = "extensibility.js")]
    public Task Port_extensibility() => ExecutionTestFromFile("extensibility");

    [Fact(DisplayName = "instance-extensibility.js")]
    public Task Port_instance_extensibility() => ExecutionTestFromFile("instance-extensibility");

    [Fact(DisplayName = "instance.js")]
    public Task Port_instance() => ExecutionTestFromFile("instance");

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "proto.js")]
    public Task Port_proto() => ExecutionTestFromFile("proto");
}
