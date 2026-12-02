namespace Jroc.Test262.Tests.language.module_code.source_phase_import;

public sealed class RemainingConformanceExecutionTests : DiskExecutionTestsBase
{
    public RemainingConformanceExecutionTests() : base("language/module-code/source-phase-import") { }

    [Fact(DisplayName = "import-source.js")]
    public Task Port_import_source() => ExecutionTestFromFile("import-source");
}
