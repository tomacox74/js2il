namespace Jroc.Test262.Tests.annexB.language.comments;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/comments") { }

    [Fact(DisplayName = "multi-line-html-close.js")]
    public Task Port_multi_line_html_close() => ExecutionTestFromFile("multi-line-html-close", allowUnhandledException: true);

    [Fact(DisplayName = "single-line-html-close-asi.js")]
    public Task Port_single_line_html_close_asi() => ExecutionTestFromFile("single-line-html-close-asi", allowUnhandledException: true);

    [Fact(DisplayName = "single-line-html-close-unicode-separators.js")]
    public Task Port_single_line_html_close_unicode_separators() => ExecutionTestFromFile("single-line-html-close-unicode-separators", allowUnhandledException: true);

    [Fact(DisplayName = "single-line-html-close.js")]
    public Task Port_single_line_html_close() => ExecutionTestFromFile("single-line-html-close", allowUnhandledException: true);

    [Fact(DisplayName = "single-line-html-open.js")]
    public Task Port_single_line_html_open() => ExecutionTestFromFile("single-line-html-open", allowUnhandledException: true);
}
