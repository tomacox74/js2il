namespace Jroc.Test262.Tests.annexB.language.statements.for_in;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("annexB/language/statements/for-in") { }

    [Fact(DisplayName = "bare-initializer.js")]
    public Task Port_bare_initializer() => CompilationFailureTest("bare-initializer");

    [Fact(DisplayName = "const-initializer.js")]
    public Task Port_const_initializer() => CompilationFailureTest("const-initializer");

    [Fact(DisplayName = "let-initializer.js")]
    public Task Port_let_initializer() => CompilationFailureTest("let-initializer");

    [Fact(DisplayName = "strict-initializer.js")]
    public Task Port_strict_initializer() => CompilationFailureTest("strict-initializer");

    [Fact(DisplayName = "var-arraybindingpattern-initializer.js")]
    public Task Port_var_arraybindingpattern_initializer() => CompilationFailureTest("var-arraybindingpattern-initializer");

    [Fact(DisplayName = "var-objectbindingpattern-initializer.js")]
    public Task Port_var_objectbindingpattern_initializer() => CompilationFailureTest("var-objectbindingpattern-initializer");

    [Fact(DisplayName = "nonstrict-initializer.js")]
    public Task Port_nonstrict_initializer() => ExecutionTestFromFile("nonstrict-initializer");
}
