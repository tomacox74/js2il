namespace Jroc.Test262.Tests.annexB.language.expressions.assignmenttargettype;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/expressions/assignmenttargettype") { }

    [Fact(DisplayName = "callexpression-as-for-in-lhs.js")]
    public Task Port_callexpression_as_for_in_lhs() => ExecutionTestFromFile("callexpression-as-for-in-lhs");

    [Fact(DisplayName = "callexpression-as-for-of-lhs.js")]
    public Task Port_callexpression_as_for_of_lhs() => ExecutionTestFromFile("callexpression-as-for-of-lhs");

    [Fact(DisplayName = "callexpression-in-compound-assignment.js")]
    public Task Port_callexpression_in_compound_assignment() => ExecutionTestFromFile("callexpression-in-compound-assignment");

    [Fact(DisplayName = "callexpression-in-postfix-update.js")]
    public Task Port_callexpression_in_postfix_update() => ExecutionTestFromFile("callexpression-in-postfix-update");

    [Fact(DisplayName = "callexpression-in-prefix-update.js")]
    public Task Port_callexpression_in_prefix_update() => ExecutionTestFromFile("callexpression-in-prefix-update");

    [Fact(DisplayName = "callexpression.js")]
    public Task Port_callexpression() => ExecutionTestFromFile("callexpression");

    [Fact(DisplayName = "cover-callexpression-and-asyncarrowhead.js")]
    public Task Port_cover_callexpression_and_asyncarrowhead() => ExecutionTestFromFile("cover-callexpression-and-asyncarrowhead");
}
