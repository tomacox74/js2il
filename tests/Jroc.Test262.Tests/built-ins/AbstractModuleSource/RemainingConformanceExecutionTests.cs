using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.AbstractModuleSource;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/AbstractModuleSource") { }

    [Fact(DisplayName = "length.js")]
    public Task Port_length() => ExecutionTestFromFile("length");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");

    [Fact(DisplayName = "proto.js")]
    public Task Port_proto() => ExecutionTestFromFile("proto");

    [Fact(DisplayName = "prototype.js")]
    public Task Port_prototype() => ExecutionTestFromFile("prototype");

    [Fact(DisplayName = "throw-from-constructor.js")]
    public Task Port_throw_from_constructor() => ExecutionTestFromFile("throw-from-constructor");
}
