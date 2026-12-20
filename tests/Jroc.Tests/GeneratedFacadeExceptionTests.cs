namespace Jroc.Tests;

public sealed class GeneratedFacadeExceptionTests(Xunit.Abstractions.ITestOutputHelper output)
{
    [Fact]
    public void CallbackFailure_PreservesOriginalExceptionAndAllowsLaterCallback()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            exports.callCallback = function(callback, value) {
              return "JavaScript saw " + callback(value);
            };
            """,
            "CallbackFailure");

        var result = harness.Build(
            """
            using var exports = CallbackFailure.Import();
            var original = new InvalidOperationException("callback boom");
            Func<object, object?> callback = value =>
                value is "fail" ? throw original : $"C# received {value}";

            try
            {
                _ = exports.CallCallback(callback, "fail");
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.GetType().Name);
                Console.WriteLine(ReferenceEquals(original, exception.InnerException));
                Console.WriteLine(exception.InnerException?.Message);
                Console.WriteLine(exception.GetType().GetProperty("ModuleId")?.GetValue(exception));
                Console.WriteLine(exception.GetType().GetProperty("MemberName")?.GetValue(exception));
            }

            Console.WriteLine(exports.CallCallback(callback, "ok"));
            """,
            run: true);

        var lines = GetConsumerOutput(result);
        Assert.Equal(6, lines.Length);
        output.WriteLine($"Callback classification: {lines[0]}");
        Assert.True(lines[0] is "JsContractProjectionException" or "JsInvocationException", lines[0]);
        Assert.Equal(["True", "callback boom", "entry", "callCallback", "JavaScript saw C# received ok"], lines[1..]);
    }

    [Fact]
    public void DeclarationReturnMismatch_SurfacesConversionFailureAndAllowsLaterCall()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            exports.score = function(valid) { return valid ? 42 : "not a number"; };
            """,
            "ScorePackage",
            new Dictionary<string, string>
            {
                ["node_modules/typed-score/package.json"] =
                    """{"name":"typed-score","main":"index.js","types":"index.d.ts"}""",
                ["node_modules/typed-score/index.d.ts"] =
                    """
                    interface Api { score(valid: boolean): number }
                    declare const api: Api
                    export = api
                    """
            },
            entryFileName: "node_modules/typed-score/index.js",
            rootModuleId: "typed-score");

        var result = harness.Build(
            """
            using var exports = ScorePackage.Import();
            try
            {
                double unexpected = exports.Score(false);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.GetType().Name);
                Console.WriteLine(exception.GetType().GetProperty("ModuleId")?.GetValue(exception));
                Console.WriteLine(exception.GetType().GetProperty("MemberName")?.GetValue(exception));
                Console.WriteLine(exception.InnerException is InvalidCastException cause
                    && cause.Message.Contains("not a number", StringComparison.Ordinal)
                    && cause.Message.Contains("System.Double", StringComparison.Ordinal));
            }

            double recovered = exports.Score(true);
            Console.WriteLine(recovered);
            """,
            run: true);

        Assert.Equal(["JsContractProjectionException", "typed-score/index", "score", "True", "42"], GetConsumerOutput(result));
    }

    private static string[] GetConsumerOutput(GeneratedAssemblyConsumerResult result)
    {
        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        return result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
    }
}
