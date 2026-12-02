namespace Jroc.Test262.Tests.annexB.built_ins.RegExp.named_groups;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/RegExp/named-groups") { }

    [Fact(DisplayName = "non-unicode-malformed-lookbehind.js")]
    public Task Port_non_unicode_malformed_lookbehind() => ExecutionTestFromFile("non-unicode-malformed-lookbehind");

    [Fact(DisplayName = "non-unicode-malformed.js")]
    public Task Port_non_unicode_malformed() => ExecutionTestFromFile("non-unicode-malformed");
}
