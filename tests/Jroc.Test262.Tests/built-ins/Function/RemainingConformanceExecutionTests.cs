using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Function;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Function") { }

    [Fact(DisplayName = "S15.3.2.1_A2_T4.js")]
    public Task Port_S15_3_2_1_A2_T4() => ExecutionTestFromFile("S15.3.2.1_A2_T4");

    [Fact(DisplayName = "S15.3.2.1_A2_T5.js")]
    public Task Port_S15_3_2_1_A2_T5() => ExecutionTestFromFile("S15.3.2.1_A2_T5");

    [Fact(DisplayName = "S15.3.2.1_A2_T6.js")]
    public Task Port_S15_3_2_1_A2_T6() => ExecutionTestFromFile("S15.3.2.1_A2_T6");

    [Fact(DisplayName = "proto-from-ctor-realm-prototype.js")]
    public Task Port_proto_from_ctor_realm_prototype() => ExecutionTestFromFile("proto-from-ctor-realm-prototype");
}
