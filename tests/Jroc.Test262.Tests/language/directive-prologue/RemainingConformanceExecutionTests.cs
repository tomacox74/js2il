namespace Jroc.Test262.Tests.language.directive_prologue;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/directive-prologue") { }

    [Fact(DisplayName = "10.1.1-11-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_11_s() => ExecutionTestFromFile("10.1.1-11-s");

    [Fact(DisplayName = "10.1.1-12-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_12_s() => ExecutionTestFromFile("10.1.1-12-s");

    [Fact(DisplayName = "10.1.1-13-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_13_s() => ExecutionTestFromFile("10.1.1-13-s");

    [Fact(DisplayName = "10.1.1-14-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_14_s() => ExecutionTestFromFile("10.1.1-14-s");

    [Fact(DisplayName = "10.1.1-30-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_30_s() => ExecutionTestFromFile("10.1.1-30-s");

    [Fact(DisplayName = "10.1.1-5-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_5_s() => ExecutionTestFromFile("10.1.1-5-s");

    [Fact(DisplayName = "10.1.1-8-s.js", Skip = "The eval intrinsic is not supported.")]
    public Task Port__10_1_1_8_s() => ExecutionTestFromFile("10.1.1-8-s");
}
