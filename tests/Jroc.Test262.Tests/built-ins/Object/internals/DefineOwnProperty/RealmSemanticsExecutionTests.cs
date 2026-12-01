using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Object.internals.DefineOwnProperty;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Object.internals.DefineOwnProperty") { }

    [Fact(DisplayName = "consistent-value-function-caller.js")]
    public Task Port_consistent_value_function_caller() => ExecutionTestFromFile("consistent-value-function-caller");

    [Fact(DisplayName = "consistent-value-regexp-dollar1.js")]
    public Task Port_consistent_value_regexp_dollar1() => ExecutionTestFromFile("consistent-value-regexp-dollar1");

    [Fact(DisplayName = "consistent-writable-regexp-dollar1.js")]
    public Task Port_consistent_writable_regexp_dollar1() => ExecutionTestFromFile("consistent-writable-regexp-dollar1");
}
