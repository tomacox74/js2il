using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Symbol.species;

public sealed class RealmSemanticsExecutionTests : InMemoryExecutionTestsBase
{
    public RealmSemanticsExecutionTests() : base("built_ins.Symbol.species") { }

    [Fact(DisplayName = "builtin-getter-name.js")]
    public Task Port_builtin_getter_name() => ExecutionTestFromFile("builtin-getter-name");

    [Fact(DisplayName = "cross-realm.js")]
    public Task Port_cross_realm() => ExecutionTestFromFile("cross-realm");

    [Fact(DisplayName = "subclassing.js")]
    public Task Port_subclassing() => ExecutionTestFromFile("subclassing");
}
