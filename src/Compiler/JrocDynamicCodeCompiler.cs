using System.Reflection;
using Acornima;
using Acornima.Ast;
using JavaScriptRuntime.Modules.CommonJS;
using Jroc.Runtime;

namespace Jroc;

/// <summary>Opt-in runtime Script compiler for a JROC hosted realm.</summary>
public sealed class JrocDynamicCodeCompiler : IJsDynamicCodeCompiler
{
    public Func<object?> CompileScript(string source, bool isRealmEvaluation = false)
    {
        ArgumentNullException.ThrowIfNull(source);
        return Compile(source, null, isRealmEvaluation);
    }

    public Func<object?> CompileFunction(string parameters, string body)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(body);
        var prefix = $"(function ({parameters}\n) ";
        return Compile($"{prefix}{{\n{body}\n}})", prefix.Length, isRealmEvaluation: false);
    }

    private static Func<object?> Compile(string source, int? functionBodyStart, bool isRealmEvaluation)
    {
        var path = Path.Combine(Path.GetTempPath(), $"jroc-dynamic-{Guid.NewGuid():N}.js");
        try
        {
            var program = new Parser(new ParserOptions
            {
                EcmaVersion = EcmaVersion.Latest,
                ExperimentalESFeatures = ExperimentalESFeatures.Decorators
            }).ParseScript(source, path);
            if (functionBodyStart is int bodyStart
                && (program.Body.Count != 1
                    || program.Body[0] is not ExpressionStatement { Expression: FunctionExpression function }
                    || function.Body.Start != bodyStart
                    || function.Body.End != source.Length - 1))
            {
                throw new JavaScriptRuntime.SyntaxError("Invalid dynamic function parameter or body source");
            }
        }
        catch (ParseErrorException error)
        {
            throw new JavaScriptRuntime.SyntaxError(error.Message);
        }

        var artifact = JrocInMemoryCompiler.Compile(new JrocInMemoryCompileRequest(path)
        {
            SourceText = source,
            FileSystem = new SourceOnlyFileSystem(),
            ParseAsScript = true,
            CaptureScriptCompletion = true,
            UsesEvalScriptSemantics = isRealmEvaluation,
            GenerateModuleExportContracts = false
        });
        return () =>
        {
            using var loaded = JrocInMemoryAssemblyLoader.Load(artifact);
            var mapping = loaded.Assembly.GetCustomAttributes<JsCompiledModuleTypeAttribute>()
                .Single(attribute => attribute.CanonicalModuleId == artifact.EntryModuleId);
            var initializer = loaded.Assembly.GetType(mapping.TypeName, throwOnError: true)!
                .GetMethod("__js_module_init__", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new InvalidOperationException("The compiled script does not have a module initializer.");
            return DynamicScriptRunner.Evaluate(initializer.CreateDelegate<ModuleMainDelegate>(), path);
        };
    }

    private sealed class SourceOnlyFileSystem : IFileSystem
    {
        public bool FileExists(string path) => false;
        public string ReadAllText(string path) => throw new FileNotFoundException("Dynamic script compilation does not read files.", path);
        public byte[] ReadAllBytes(string path) => throw new FileNotFoundException("Dynamic script compilation does not read files.", path);
    }
}
