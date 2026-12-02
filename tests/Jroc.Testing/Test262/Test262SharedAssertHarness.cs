using JavaScriptRuntime.DependencyInjection;
using JsError = JavaScriptRuntime.Error;
using JsNull = JavaScriptRuntime.JsNull;
using JsThrownValueException = JavaScriptRuntime.JsThrownValueException;
using ObjectRuntime = JavaScriptRuntime.ObjectRuntime;
using System.Text.RegularExpressions;
using Jroc;

namespace Jroc.Tests;

public static class Test262SharedAssertHarness
{
    public static InMemoryTestExecutionResult CompileAndExecute(
        string testName,
        string testCategory,
        Func<string, (string Script, string? SourcePath)> getJavaScriptAndSourcePath,
        bool enableIRMetrics = false,
        bool allowUnhandledException = false,
        Action<ServiceContainer>? addMocks = null,
        int timeoutMs = 30000,
        Action<CompilationCoverageReport>? onCompilationCoverage = null)
    {
        var (entryScript, entrySourcePath) = getJavaScriptAndSourcePath(testName);
        var metadata = ParseFrontmatter(entryScript);
        allowUnhandledException |= metadata.NegativePhase == "runtime";
        var preparedEntryScript = PrepareEntryScript(entryScript, metadata);
        return ExecuteWithFixtureRuntime(
            testName, metadata, allowUnhandledException, (hostRuntimeIntrinsics) =>
                InMemoryTestCompiler.CompileAndExecute(
                    testName,
                    testCategory,
                    name => ResolveJavaScriptAndSourcePath(
                        name, testName, preparedEntryScript, entrySourcePath, getJavaScriptAndSourcePath),
                    enableIRMetrics: enableIRMetrics,
                    allowUnhandledException: allowUnhandledException,
                    addMocks: ConfigureAgent(metadata, addMocks),
                    hostRuntimeIntrinsics: hostRuntimeIntrinsics,
                    timeoutMs: timeoutMs,
                    onCompilationCoverage: onCompilationCoverage,
                    parseAsModule: metadata.Module,
                    parseAsScript: !metadata.Module,
                    additionalModulePaths: GetDynamicImportTargets(preparedEntryScript, entrySourcePath)));
    }

    public static InMemoryTestExecutionResult ExecuteCompiledEntry(
        string testName,
        string entryScript,
        string entrySourcePath,
        JrocLoadedAssembly loadedAssembly,
        JrocCompiledAssemblyArtifact artifact,
        string moduleId,
        bool allowUnhandledException = false,
        int timeoutMs = 30000)
    {
        var metadata = ParseFrontmatter(entryScript);
        allowUnhandledException |= metadata.NegativePhase == "runtime";
        return ExecuteWithFixtureRuntime(
            testName, metadata, allowUnhandledException, hostRuntimeIntrinsics =>
                InMemoryTestCompiler.ExecuteLoadedEntry(
                    loadedAssembly, artifact, moduleId, entrySourcePath, testName,
                    allowUnhandledException: allowUnhandledException,
                    addMocks: ConfigureAgent(metadata, null),
                    hostRuntimeIntrinsics: hostRuntimeIntrinsics,
                    timeoutMs: timeoutMs));
    }

    public static IReadOnlyList<string> GetHarnessIncludes(string entryScript)
        => ParseFrontmatter(entryScript).Includes;

    private static Action<ServiceContainer>? ConfigureAgent(
        FrontmatterMetadata metadata, Action<ServiceContainer>? configure)
        => services =>
        {
            configure?.Invoke(services);
            services.RegisterInstance<Jroc.Runtime.IJsDynamicCodeCompiler>(new JrocDynamicCodeCompiler());
            if (metadata.CannotSuspend)
            {
                var realm = services.OwningRealm
                    ?? throw new InvalidOperationException("The Test262 runtime has no owning realm.");
                realm.Agent.CanSuspend = false;
            }
        };

    public static bool IsModule(string entryScript)
        => ParseFrontmatter(entryScript).Module;

    public static bool IsResolutionSyntaxError(string entryScript)
        => ParseFrontmatter(entryScript) is { NegativePhase: "resolution", NegativeType: "SyntaxError" };

    public static bool IsParseSyntaxError(string entryScript)
        => ParseFrontmatter(entryScript) is { NegativePhase: "parse", NegativeType: "SyntaxError" };

    public static IReadOnlyList<string> GetDynamicImportTargets(string entryScript, string? sourcePath)
    {
        if (sourcePath is null || Path.GetDirectoryName(sourcePath) is not { } sourceDirectory || !Directory.Exists(sourceDirectory))
            return [];
        var parser = new Jroc.Services.JavaScriptParser();
        var ast = IsModule(entryScript)
            ? parser.ParseJavaScriptModule(entryScript, sourcePath)
            : parser.ParseJavaScriptScript(entryScript, sourcePath);
        var computedImport = false;
        var shadowImports = new SortedSet<string>(StringComparer.Ordinal);
        var isShadowRealmFixture = ParseFrontmatter(entryScript).Features.Contains("ShadowRealm", StringComparer.Ordinal);
        parser.VisitAst(ast, node =>
        {
            if (node is Acornima.Ast.ImportExpression { Source: not Acornima.Ast.StringLiteral })
                computedImport = true;
            if (isShadowRealmFixture
                && node is Acornima.Ast.CallExpression
                {
                    Callee: Acornima.Ast.MemberExpression
                    {
                        Computed: false,
                        Property: Acornima.Ast.Identifier { Name: "importValue" }
                    }
                } call
                && call.Arguments.Count > 0
                && call.Arguments[0] is Acornima.Ast.StringLiteral literal
                && literal.Value.StartsWith("./", StringComparison.Ordinal))
            {
                var target = Path.GetFullPath(Path.Combine(sourceDirectory, literal.Value));
                if (Path.GetDirectoryName(target) == sourceDirectory && File.Exists(target))
                    shadowImports.Add(target);
            }
        });
        if (computedImport)
        {
            shadowImports.UnionWith(Directory.GetFiles(sourceDirectory, "*_FIXTURE.*")
                .Where(path => Path.GetExtension(path) is ".js" or ".mjs" or ".cjs" or ".json"));
        }
        return shadowImports.ToArray();
    }

    private static InMemoryTestExecutionResult ExecuteWithFixtureRuntime(
        string testName,
        FrontmatterMetadata metadata,
        bool allowUnhandledException,
        Func<JavaScriptRuntime.HostRuntimeIntrinsicDescriptors, InMemoryTestExecutionResult> execute)
    {
        var completion = new Test262AsyncCompletion(metadata.Async);
        using var agents = new Test262AgentHelpers();
        using var scripts = new Test262ScriptHelpers();
        var hostRuntimeIntrinsics = metadata.Raw
            ? JavaScriptRuntime.HostRuntimeIntrinsicDescriptors.Empty
            : Test262HostRuntimeIntrinsics.Create(metadata.Includes, completion, agents, scripts);
        var expectsRuntimeException = allowUnhandledException
            && string.Equals(metadata.NegativePhase, "runtime", StringComparison.OrdinalIgnoreCase);
        var result = execute(hostRuntimeIntrinsics);
        var asyncFailure = completion.GetFailure(testName, result.UnhandledException is not null);
        if (asyncFailure is not null)
        {
            if (!allowUnhandledException)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(asyncFailure).Throw();
            }
            result = result with { UnhandledException = result.UnhandledException ?? asyncFailure };
        }

        if (expectsRuntimeException)
        {
            AssertExpectedRuntimeException(testName, metadata.NegativeType, result.UnhandledException);
        }

        return result;
    }

    public static string PrepareEntryScript(string entryScript)
    {
        ArgumentNullException.ThrowIfNull(entryScript);
        return PrepareEntryScript(entryScript, ParseFrontmatter(entryScript));
    }

    public static void AssertNoOutput(string testName, string output)
    {
        if (!string.IsNullOrEmpty(output))
        {
            throw new InvalidOperationException(
                $"Test262 test '{testName}' produced unexpected output:{Environment.NewLine}{output}");
        }
    }

    private static string PrepareEntryScript(
        string entryScript,
        FrontmatterMetadata metadata)
    {
        // Insert before the first token, not after a guessed directive prologue:
        // a leading string can be an operand ('caller' in function() {}).
        // Repeating an existing "use strict" directive is harmless.
        var index = 0;
        SkipTrivia(entryScript, ref index);
        var scriptBuilder = new System.Text.StringBuilder();
        scriptBuilder.Append(entryScript.AsSpan(0, index));

        if (metadata.OnlyStrict)
        {
            scriptBuilder.AppendLine("\"use strict\";");
        }

        scriptBuilder.Append(entryScript.AsSpan(index));
        return scriptBuilder.ToString();
    }

    private static (string Script, string? SourcePath) ResolveJavaScriptAndSourcePath(
        string requestedScriptName,
        string entryTestName,
        string preparedEntryScript,
        string? entrySourcePath,
        Func<string, (string Script, string? SourcePath)> getJavaScriptAndSourcePath)
    {
        if (string.Equals(requestedScriptName, entryTestName, StringComparison.Ordinal))
        {
            return (preparedEntryScript, entrySourcePath);
        }

        return getJavaScriptAndSourcePath(requestedScriptName);
    }

    private static FrontmatterMetadata ParseFrontmatter(string script)
    {
        var match = Regex.Match(script, @"/\*---(?<body>.*?)---\*/", RegexOptions.Singleline);
        if (!match.Success)
        {
            return FrontmatterMetadata.Empty;
        }

        var body = match.Groups["body"].Value.Replace("\r\n", "\n").Replace('\r', '\n');
        var flags = ParseArrayValue(body, "flags");
        return new FrontmatterMetadata(
            flags.Contains("onlyStrict", StringComparer.Ordinal),
            flags.Contains("async", StringComparer.Ordinal),
            flags.Contains("module", StringComparer.Ordinal),
            flags.Contains("CanBlockIsFalse", StringComparer.Ordinal),
            flags.Contains("raw", StringComparer.Ordinal),
            ParseArrayValue(body, "includes"),
            ParseArrayValue(body, "features"),
            ParseScalarValue(body, "phase"),
            ParseScalarValue(body, "type"));
    }

    private static string? ParseScalarValue(string frontmatterBody, string key)
    {
        var match = Regex.Match(
            frontmatterBody,
            @"(?m)^\s*" + Regex.Escape(key) + @"\s*:\s*(?<value>[^\s#]+)");
        return match.Success ? match.Groups["value"].Value.Trim('\'', '"') : null;
    }

    private static IReadOnlyList<string> ParseArrayValue(string frontmatterBody, string key)
    {
        var match = Regex.Match(
            frontmatterBody,
            @"(?m)^\s*" + Regex.Escape(key) + @"\s*:\s*\[(?<value>[^\]]*)\]");
        if (!match.Success)
        {
            var block = Regex.Match(
                frontmatterBody,
                @"(?m)^[ \t]*" + Regex.Escape(key)
                    + @"[ \t]*:[ \t]*\n(?<value>(?:[ \t]*-[ \t]+[^\n]*(?:\n|$))+)");
            if (!block.Success)
            {
                return Array.Empty<string>();
            }

            return block.Groups["value"].Value
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(entry => entry[1..].Split('#', 2)[0].Trim().Trim('\'', '"'))
                .Where(entry => !string.IsNullOrWhiteSpace(entry))
                .ToArray();
        }

        return match.Groups["value"].Value
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(entry => entry.Trim().Trim('\'', '"'))
            .Where(entry => !string.IsNullOrWhiteSpace(entry))
            .ToArray();
    }

    private static (string Prefix, string Remainder, bool HasUseStrictDirective) SplitDirectivePrologue(string script)
    {
        var index = 0;
        var prefixEnd = 0;
        var hasUseStrictDirective = false;

        SkipTrivia(script, ref index);
        prefixEnd = index;

        while (TryConsumeDirective(script, ref index, out var directiveValue))
        {
            if (string.Equals(directiveValue, "use strict", StringComparison.Ordinal))
            {
                hasUseStrictDirective = true;
            }

            SkipTrivia(script, ref index);
            prefixEnd = index;
        }

        return (script[..prefixEnd], script[prefixEnd..], hasUseStrictDirective);
    }

    private static void SkipTrivia(string script, ref int index)
    {
        while (index < script.Length)
        {
            if (char.IsWhiteSpace(script[index]))
            {
                index++;
                continue;
            }

            if (index + 1 < script.Length && script[index] == '/' && script[index + 1] == '/')
            {
                index += 2;
                while (index < script.Length && script[index] != '\r' && script[index] != '\n')
                {
                    index++;
                }

                continue;
            }

            if (index + 1 < script.Length && script[index] == '/' && script[index + 1] == '*')
            {
                index += 2;
                while (index + 1 < script.Length && !(script[index] == '*' && script[index + 1] == '/'))
                {
                    index++;
                }

                if (index + 1 < script.Length)
                {
                    index += 2;
                }

                continue;
            }

            break;
        }
    }

    private static bool TryConsumeDirective(string script, ref int index, out string directiveValue)
    {
        directiveValue = string.Empty;
        if (index >= script.Length)
        {
            return false;
        }

        var quote = script[index];
        if (quote != '"' && quote != '\'')
        {
            return false;
        }

        var literalStart = index;
        index++;
        while (index < script.Length)
        {
            if (script[index] == '\\')
            {
                index += 2;
                continue;
            }

            if (script[index] == quote)
            {
                directiveValue = script[(literalStart + 1)..index];
                index++;
                while (index < script.Length && (script[index] == ' ' || script[index] == '\t'))
                {
                    index++;
                }

                if (index < script.Length && script[index] == ';')
                {
                    index++;
                }

                return true;
            }

            if (script[index] == '\r' || script[index] == '\n')
            {
                return false;
            }

            index++;
        }

        return false;
    }

    private static void AssertExpectedRuntimeException(
        string testName,
        string? expectedType,
        Exception? exception)
    {
        if (exception is null)
        {
            throw new InvalidOperationException(
                $"Test262 test '{testName}' expected a runtime {expectedType ?? "exception"}, but completed successfully.");
        }

        var thrownValue = exception is JsThrownValueException thrown
            ? thrown.Value
            : exception;
        var actualType = thrownValue switch
        {
            JsError error => error.name,
            null or JsNull => string.Empty,
            _ => ObjectRuntime.GetItem(thrownValue, "name") as string ?? thrownValue.GetType().Name
        };

        if (!string.IsNullOrWhiteSpace(expectedType)
            && !string.Equals(actualType, expectedType, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Test262 test '{testName}' expected runtime exception '{expectedType}', but got '{actualType}'.",
                exception);
        }
    }

    private sealed record FrontmatterMetadata(
        bool OnlyStrict,
        bool Async,
        bool Module,
        bool CannotSuspend,
        bool Raw,
        IReadOnlyList<string> Includes,
        IReadOnlyList<string> Features,
        string? NegativePhase,
        string? NegativeType)
    {
        public static FrontmatterMetadata Empty { get; } = new(false, false, false, false, false, [], [], null, null);
    }
}
