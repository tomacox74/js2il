namespace Jroc.Runtime;

/// <summary>Optional compiler for JavaScript source supplied at runtime.</summary>
public interface IJsDynamicCodeCompiler
{
    /// <summary>Compiles Script code into a callable that evaluates it in the active JavaScript realm.</summary>
    Func<object?> CompileScript(string source, bool isRealmEvaluation = false);

    /// <summary>Compiles the distinct parameter and body source of an ordinary Function constructor.</summary>
    Func<object?> CompileFunction(string parameters, string body);
}
