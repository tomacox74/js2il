namespace Jroc.Test262.Tests.annexB.built_ins.RegExp.prototype.Symbol_split;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp/prototype/Symbol.split") { }

    [Fact(DisplayName = "Symbol.match-getter-recompiles-source.js")]
    public Task Port_Symbol_match_getter_recompiles_source() => ExecutionTestFromFile("Symbol.match-getter-recompiles-source");

    [Fact(DisplayName = "toint32-limit-recompiles-source.js")]
    public Task Port_toint32_limit_recompiles_source() => ExecutionTestFromFile("toint32-limit-recompiles-source");
}
