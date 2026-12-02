using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.AbstractModuleSource.prototype;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/AbstractModuleSource/prototype") { }

    [Fact(DisplayName = "Symbol.toStringTag.js")]
    public Task Port_Symbol_toStringTag() => ExecutionTestFromFile("Symbol.toStringTag");

    [Fact(DisplayName = "constructor.js")]
    public Task Port_constructor() => ExecutionTestFromFile("constructor");

    [Fact(DisplayName = "proto.js")]
    public Task Port_proto() => ExecutionTestFromFile("proto");
}
