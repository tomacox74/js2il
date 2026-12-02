using JavaScriptRuntime;
using JavaScriptRuntime.Node;

namespace Jroc.Runtime;

public sealed class JsModuleLoadOptions
{
    internal RuntimeAgentCluster? AgentCluster { get; init; }

    /// <summary>
    /// Launchable compiled assembly path used by hosted <c>child_process.fork()</c>.
    /// Hosted runtimes do not infer this automatically; set it explicitly when hosted code may call <c>fork()</c>.
    /// </summary>
    public string? CompiledAssemblyPath { get; init; }

    /// <summary>
    /// Optional host-controlled process launcher used for hosted <c>child_process.fork()</c> calls.
    /// </summary>
    public IChildProcessLauncher? ChildProcessLauncher { get; init; }

    /// <summary>
    /// Optional host-provided runtime intrinsics applied to the hosted JavaScript global object.
    /// </summary>
    public HostRuntimeIntrinsicDescriptors HostRuntimeIntrinsics { get; init; } = HostRuntimeIntrinsicDescriptors.Empty;

    /// <summary>Opt-in backend for runtime-supplied Function constructor source. Does not enable eval.</summary>
    public IJsDynamicCodeCompiler? DynamicCodeCompiler { get; init; }
}
