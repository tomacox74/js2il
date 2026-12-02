namespace Jroc;

public sealed record JrocInMemoryCompileRequest(string EntryFilePath)
{
    public string? AssemblyName { get; init; }

    public string? SourceText { get; init; }

    public IFileSystem? FileSystem { get; init; }

    /// <summary>Additional module files to bundle as possible computed import() targets, without executing them.</summary>
    public IReadOnlyList<string> AdditionalModulePaths { get; init; } = [];

    public string? RootModuleIdOverride { get; init; }

    public bool ParseAsModule { get; init; }
    public bool ParseAsScript { get; init; }

    internal bool CaptureScriptCompletion { get; init; }
    internal bool UsesEvalScriptSemantics { get; init; }

    public bool EmitPdb { get; init; }

    public bool Verbose { get; init; }

    public string? DiagnosticFilePath { get; init; }

    public bool AnalyzeUnused { get; init; }
    public bool CollectCompilationCoverage { get; init; }

    public bool GenerateModuleExportContracts { get; init; } = true;

    public bool AssumeUnmodifiedHostGlobals { get; init; }

    public JavaScriptRuntime.HostRuntimeIntrinsicDescriptors HostRuntimeIntrinsics { get; init; } =
        JavaScriptRuntime.HostRuntimeIntrinsicDescriptors.Empty;
}
