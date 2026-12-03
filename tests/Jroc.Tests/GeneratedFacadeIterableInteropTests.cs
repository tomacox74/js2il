namespace Jroc.Tests;

public sealed class GeneratedFacadeIterableInteropTests
{
    [Fact]
    public void SyncGenerator_MoveNextResumesWithUndefinedAndCompletes()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            SyncGeneratorJavaScript + "\nmodule.exports = { sequence };",
            "IterableConsumer");

        var result = harness.Build(
            """
            using var exports = IterableConsumer.Import();
            IEnumerable<object> values = exports.Sequence();
            using var iterator = values.GetEnumerator();

            while (iterator.MoveNext())
            {
                Console.WriteLine(iterator.Current);
            }
            Console.WriteLine("completed");
            """,
            run: true);

        AssertConsumerOutput(result, "ready", "resume:undefined", "completed");
    }

    [Fact]
    public void AsyncGenerator_MoveNextAsyncResumesWithUndefinedAndCompletes()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            async function* sequence() {
              const received = yield "ready";
              await Promise.resolve();
              yield received === undefined ? "resume:undefined" : "resume:" + received;
              return "not yielded";
            }
            module.exports = { sequence };
            """,
            "IterableConsumer");

        var result = harness.Build(
            """
            using var exports = IterableConsumer.Import();
            IAsyncEnumerable<object> values = exports.Sequence();
            await using var iterator = values.GetAsyncEnumerator();

            while (await iterator.MoveNextAsync())
            {
                Console.WriteLine(iterator.Current);
            }
            Console.WriteLine("completed");
            """,
            run: true);

        AssertConsumerOutput(result, "ready", "resume:undefined", "completed");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AsyncGenerator_ExceptionDuringIterationRunsFinally(bool throwsFromJavaScript)
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            let cleanups = 0;
            async function* sequence(throwFromGenerator) {
              try {
                yield "ready";
                if (throwFromGenerator) throw new Error("generator boom");
                yield "second";
              } finally {
                await Promise.resolve();
                cleanups++;
              }
            }
            function cleanupCount() { return cleanups; }
            module.exports = { sequence, cleanupCount };
            """,
            "IterableConsumer");

        var result = harness.Build(
            $$"""
            using var exports = IterableConsumer.Import();
            var throwsFromJavaScript = {{(throwsFromJavaScript ? "true" : "false")}};
            var consumerException = new InvalidOperationException("consumer boom");
            try
            {
                await foreach (var value in exports.Sequence(throwsFromJavaScript))
                {
                    Console.WriteLine(value);
                    if (!throwsFromJavaScript)
                    {
                        throw consumerException;
                    }
                }
            }
            catch (Exception exception)
            {
                var expectedException = throwsFromJavaScript
                    ? exception.Message.Contains("generator boom", StringComparison.Ordinal)
                        || exception.InnerException?.Message.Contains("generator boom", StringComparison.Ordinal) == true
                    : ReferenceEquals(exception, consumerException);
                if (!expectedException) throw;

                Console.WriteLine(exception.GetType().Name);
                Console.WriteLine($"cleanups at catch: {exports.CleanupCount()}");
            }
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "ready",
            throwsFromJavaScript ? "JsErrorException" : "InvalidOperationException",
            "cleanups at catch: 1");
    }

    [Fact]
    public void JavaScriptDriver_PassesResumeValueAndReturnsResultToCSharp()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            SyncGeneratorJavaScript + "\n" +
            """
            function drive(value) {
              const iterator = sequence();
              const ready = iterator.next();
              const resumed = iterator.next(value);
              const completed = iterator.next();
              return ready.value + ":" + ready.done + "|" +
                     resumed.value + ":" + resumed.done + "|" +
                     completed.value + ":" + completed.done;
            }
            module.exports = { drive };
            """,
            "IterableConsumer");

        var result = harness.Build(
            """
            using var exports = IterableConsumer.Import();
            Console.WriteLine(exports.Drive("sent"));
            """,
            run: true);

        AssertConsumerOutput(result, "ready:false|resume:sent:false|not yielded:true");
    }

    private const string SyncGeneratorJavaScript =
        """
        function* sequence() {
          const received = yield "ready";
          yield received === undefined ? "resume:undefined" : "resume:" + received;
          return "not yielded";
        }
        """;

    private static void AssertConsumerOutput(GeneratedAssemblyConsumerResult result, params string[] expected)
    {
        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        Assert.Equal(expected, result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'));
    }
}
