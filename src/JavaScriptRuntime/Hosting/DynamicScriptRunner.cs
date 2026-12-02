using System.ComponentModel;
using JavaScriptRuntime;
using JavaScriptRuntime.Modules.CommonJS;

namespace Jroc.Runtime;

/// <summary>ABI between the runtime and a compiler for runtime-supplied Script code.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DynamicScriptRunner
{
    [ThreadStatic]
    private static ScriptResult? _result;

    public static object? Evaluate(ModuleMainDelegate script, string path)
    {
        ArgumentNullException.ThrowIfNull(script);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (RuntimeExecutionContext.Current is null)
        {
            throw new InvalidOperationException("Dynamic script evaluation requires an active JavaScript realm.");
        }

        var oldResult = _result;
        var result = new ScriptResult();
        _result = result;
        var oldThis = RuntimeServices.SetCurrentThis(GlobalThis.globalThis);
        try
        {
            script(null, static _ => throw new TypeError("require is not available in dynamic Script code"),
                null, path, Path.GetDirectoryName(path)!);
            return result.Value;
        }
        finally
        {
            RuntimeServices.SetCurrentThis(oldThis);
            _result = oldResult;
        }
    }

    internal static object? ExchangeCompletion(object? value)
    {
        var result = _result ?? throw new InvalidOperationException("No dynamic script evaluation is active.");
        var previous = result.Value;
        result.Value = value;
        return previous;
    }

    private sealed class ScriptResult
    {
        internal object? Value { get; set; }
    }
}
