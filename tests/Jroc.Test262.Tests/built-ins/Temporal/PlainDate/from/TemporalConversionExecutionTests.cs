using Jroc.Test262.Tests.built_ins;

namespace Jroc.Test262.Tests.built_ins.Temporal.PlainDate.from;

public sealed class TemporalConversionExecutionTests : InMemoryExecutionTestsBase
{
    public TemporalConversionExecutionTests() : base("built_ins.Temporal.PlainDate.from") { }

    [Fact(DisplayName = "argument-plaindatetime.js")]
    public Task Port_argument_plaindatetime() => ExecutionTestFromFile("argument-plaindatetime");
}
