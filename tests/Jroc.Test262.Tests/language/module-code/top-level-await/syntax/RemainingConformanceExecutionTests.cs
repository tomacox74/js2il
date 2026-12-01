namespace Jroc.Test262.Tests.language.module_code.top_level_await.syntax;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/module-code/top-level-await/syntax") { }

    [Fact(DisplayName = "await-expr-dyn-import.js")]
    public Task Port_await_expr_dyn_import() => ExecutionTestFromFile("await-expr-dyn-import");

    [Fact(DisplayName = "while-await-expr-obj-literal.js")]
    public Task Port_while_await_expr_obj_literal() => ExecutionTestFromFile("while-await-expr-obj-literal");

    [Fact(DisplayName = "while-await-expr-regexp.js")]
    public Task Port_while_await_expr_regexp() => ExecutionTestFromFile("while-await-expr-regexp");

    [Fact(DisplayName = "while-await-expr-template-literal.js")]
    public Task Port_while_await_expr_template_literal() => ExecutionTestFromFile("while-await-expr-template-literal");

    [Fact(DisplayName = "while-await-expr-this.js")]
    public Task Port_while_await_expr_this() => ExecutionTestFromFile("while-await-expr-this");
}
