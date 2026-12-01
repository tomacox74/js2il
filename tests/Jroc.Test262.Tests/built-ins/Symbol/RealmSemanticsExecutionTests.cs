using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Symbol;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Symbol") { }

    [Fact(DisplayName = "invoked-with-new.js")]
    public Task Port_invoked_with_new() => ExecutionTestFromFile("invoked-with-new");

    [Fact(DisplayName = "is-constructor.js")]
    public Task Port_is_constructor() => ExecutionTestFromFile("is-constructor");

    [Fact(DisplayName = "name.js")]
    public Task Port_name() => ExecutionTestFromFile("name");
}
