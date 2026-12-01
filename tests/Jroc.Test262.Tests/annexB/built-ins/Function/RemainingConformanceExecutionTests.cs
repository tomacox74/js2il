namespace Jroc.Test262.Tests.annexB.built_ins.Function;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/built-ins/Function") { }

    [Fact(DisplayName = "createdynfn-html-close-comment-body.js")]
    public Task Port_createdynfn_html_close_comment_body() => ExecutionTestFromFile("createdynfn-html-close-comment-body");

    [Fact(DisplayName = "createdynfn-html-close-comment-params.js")]
    public Task Port_createdynfn_html_close_comment_params() => ExecutionTestFromFile("createdynfn-html-close-comment-params");

    [Fact(DisplayName = "createdynfn-html-open-comment-body.js")]
    public Task Port_createdynfn_html_open_comment_body() => ExecutionTestFromFile("createdynfn-html-open-comment-body");

    [Fact(DisplayName = "createdynfn-html-open-comment-params.js")]
    public Task Port_createdynfn_html_open_comment_params() => ExecutionTestFromFile("createdynfn-html-open-comment-params");

    [Fact(DisplayName = "createdynfn-no-line-terminator-html-close-comment-body.js")]
    public Task Port_createdynfn_no_line_terminator_html_close_comment_body() => ExecutionTestFromFile("createdynfn-no-line-terminator-html-close-comment-body");

    [Fact(DisplayName = "createdynfn-no-line-terminator-html-close-comment-params.js")]
    public Task Port_createdynfn_no_line_terminator_html_close_comment_params() => ExecutionTestFromFile("createdynfn-no-line-terminator-html-close-comment-params");
}
