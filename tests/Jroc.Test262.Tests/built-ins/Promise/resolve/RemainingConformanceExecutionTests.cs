using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Promise.resolve;

public sealed class RemainingConformanceExecutionTests : InMemoryExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("built-ins/Promise/resolve") { }

    [Fact(DisplayName = "S25.4.4.5_A2.2_T1.js")]
    public Task Port_S25_4_4_5_A2_2_T1() => ExecutionTestFromFile("S25.4.4.5_A2.2_T1");

    [Fact(DisplayName = "S25.4.4.5_A2.3_T1.js")]
    public Task Port_S25_4_4_5_A2_3_T1() => ExecutionTestFromFile("S25.4.4.5_A2.3_T1");

    [Fact(DisplayName = "S25.4.4.5_A3.1_T1.js")]
    public Task Port_S25_4_4_5_A3_1_T1() => ExecutionTestFromFile("S25.4.4.5_A3.1_T1");

    [Fact(DisplayName = "S25.4.4.5_A4.1_T1.js")]
    public Task Port_S25_4_4_5_A4_1_T1() => ExecutionTestFromFile("S25.4.4.5_A4.1_T1");

    [Fact(DisplayName = "S25.Promise_resolve_foreign_thenable_1.js")]
    public Task Port_S25_Promise_resolve_foreign_thenable_1() => ExecutionTestFromFile("S25.Promise_resolve_foreign_thenable_1");

    [Fact(DisplayName = "S25.Promise_resolve_foreign_thenable_2.js")]
    public Task Port_S25_Promise_resolve_foreign_thenable_2() => ExecutionTestFromFile("S25.Promise_resolve_foreign_thenable_2");

    [Fact(DisplayName = "arg-poisoned-then.js")]
    public Task Port_arg_poisoned_then() => ExecutionTestFromFile("arg-poisoned-then");

    [Fact(DisplayName = "arg-uniq-ctor.js")]
    public Task Port_arg_uniq_ctor() => ExecutionTestFromFile("arg-uniq-ctor");

    [Fact(DisplayName = "resolve-poisoned-then.js")]
    public Task Port_resolve_poisoned_then() => ExecutionTestFromFile("resolve-poisoned-then");

    [Fact(DisplayName = "resolve-self.js")]
    public Task Port_resolve_self() => ExecutionTestFromFile("resolve-self");

    [Fact(DisplayName = "resolve-thenable.js")]
    public Task Port_resolve_thenable() => ExecutionTestFromFile("resolve-thenable");
}
