public class CompilerOptions
{
    /// <summary>
    /// Authoritative assembly identity and artifact basename. When omitted, the entry source
    /// filename without its extension is used for backward compatibility.
    /// </summary>
    public string? AssemblyName { get; set; }

    public string? OutputDirectory { get; set; } = null;
    public bool Verbose { get; set; } = false;
    public string? DiagnosticFilePath { get; set; } = null;
    public bool AnalyzeUnused { get; set; } = false;    
    public bool CollectCompilationCoverage { get; set; }
    internal bool CaptureScriptCompletion { get; set; }
    internal bool UsesEvalScriptSemantics { get; set; }
    public bool DiagnosticsEnabled => Verbose || !string.IsNullOrWhiteSpace(DiagnosticFilePath);

    /// <summary>
    /// When true, emits Portable PDB debug symbols alongside the generated assembly.
    /// </summary>
    public bool EmitPdb { get; set; } = false;

    /// <summary>
    /// Controls cumulative LIR stack-scheduler coverage. Identity mode is the
    /// no-optimization foundation and must preserve legacy IL byte-for-byte.
    /// </summary>
    internal Jroc.IL.LIRStackSchedulerMode LIRStackSchedulerMode { get; set; } =
        Jroc.IL.LIRStackSchedulerMode.GeneralRegions;

    /// <summary>
    /// Controls whether invalid optimized schedules fail fast or fall back to
    /// the validated identity plan.
    /// </summary>
    internal Jroc.IL.LIRStackScheduleValidationBehavior
        LIRStackScheduleValidationBehavior { get; set; } =
#if DEBUG
            Jroc.IL.LIRStackScheduleValidationBehavior.Throw;
#else
            Jroc.IL.LIRStackScheduleValidationBehavior.FallbackToIdentity;
#endif

    /// <summary>
    /// When true, JROC emits strongly-typed .NET contracts for CommonJS <c>module.exports</c>
    /// into the compiled assembly for hosting via <see cref="Jroc.Runtime.JsEngine"/>.
    /// </summary>
    public bool GenerateModuleExportContracts { get; set; } = true;

    /// <summary>
    /// Allows guard-free intrinsic global calls when the compiled sources do not expose or
    /// reassign those bindings. The host must start with the original global bindings and
    /// must not change them (including during callbacks) for the lifetime of each invocation.
    /// </summary>
    public bool AssumeUnmodifiedHostGlobals { get; set; }

    public IReadOnlyList<string> AdditionalModulePaths { get; set; } = [];

    /// <summary>
    /// Resolved target-framework assembly identities supplied by an MSBuild or CLI consumer.
    /// When empty, emission uses the executing runtime.
    /// </summary>
    public IReadOnlyList<System.Reflection.AssemblyName> TargetFrameworkReferences { get; set; } = [];

    /// <summary>
    /// Host-provided runtime intrinsics that should be visible during compilation.
    /// </summary>
    public JavaScriptRuntime.HostRuntimeIntrinsicDescriptors HostRuntimeIntrinsics { get; set; } =
        JavaScriptRuntime.HostRuntimeIntrinsicDescriptors.Empty;

    /// <summary>
    /// Computed per compilation. When true, the compiler emits a runtime prologue that enables
    /// prototype-chain behavior. This is automatically determined based on whether the code
    /// uses prototype-related features (e.g. __proto__, Object.getPrototypeOf, Object.setPrototypeOf).
    /// </summary>
    public bool PrototypeChainEnabled { get; internal set; } = false;
}
