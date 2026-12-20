namespace Jroc.Tests;

public sealed class GeneratedFacadeCallbackTests
{
    [Fact]
    public void FuncCallback_PreservesCallOrderArgumentsResultsAndObjectIdentity()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const source = { label: "original" };

            exports.applyTwice = function(callback) {
              const first = callback(10, 0, source);
              const second = callback(30, 2, source);
              return first * 10 + second;
            };

            exports.isSource = function(value) {
              return value === source;
            };
            """,
            "CallbackConsumer");

        var result = harness.Build(
            """
            using var exports = CallbackConsumer.Import();
            var calls = new List<(double Value, double Index, object Source)>();
            Func<object, object, object, object?> callback = (value, index, source) =>
            {
                var number = (double)value;
                var position = (double)index;
                calls.Add((number, position, source));
                return number + position + 1;
            };

            Console.WriteLine(exports.ApplyTwice(callback));
            foreach (var (value, index, source) in calls)
            {
                Console.WriteLine($"{value}:{index}:{exports.IsSource(source)}");
            }
            """,
            run: true);

        AssertConsumerOutput(result, "143", "10:0:True", "30:2:True");
    }

    [Fact]
    public void ActionCallback_RecordsOrderedNotificationsAndReturnsUndefined()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            exports.notifyTwice = function(callback) {
              const first = callback("starting");
              const second = callback("finished");
              return `${first === undefined}:${second === undefined}`;
            };
            """,
            "CallbackConsumer");

        var result = harness.Build(
            """
            using var exports = CallbackConsumer.Import();
            var notifications = new List<string>();
            Action<object> callback = value => notifications.Add((string)value);

            Console.WriteLine(exports.NotifyTwice(callback));
            foreach (var notification in notifications)
            {
                Console.WriteLine(notification);
            }
            """,
            run: true);

        AssertConsumerOutput(result, "true:true", "starting", "finished");
    }

    [Fact]
    public void ReturnedCallable_CanBePassedBackToJavaScriptWithItsCapturedState()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            exports.makeAdder = function(offset) {
              return function(value) { return offset + value; };
            };

            exports.invokeCallback = function(callback, value) {
              return callback(value);
            };
            """,
            "CallbackConsumer");

        var result = harness.Build(
            """
            using var exports = CallbackConsumer.Import();
            using CallbackConsumer.Scripts.entry.ICallable addOffset = exports.MakeAdder(40);
            Console.WriteLine(addOffset.Invoke(2));
            Console.WriteLine(exports.InvokeCallback(addOffset, 7));
            """,
            run: true);

        AssertConsumerOutput(result, "42", "47");
    }

    [Fact]
    public void ThrowingCallback_StopsJavaScriptPreservesCauseAndAllowsLaterCall()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            let progress = "";

            exports.runCallbacks = function(callback) {
              progress = "before-first";
              const first = callback("first");
              progress += "|after-first";
              const second = callback("second");
              progress += "|after-second";
              return first + second;
            };

            exports.readProgress = function() {
              return progress;
            };
            """,
            "CallbackConsumer");

        var result = harness.Build(
            """
            using var exports = CallbackConsumer.Import();
            var original = new ApplicationException("callback audit failure");
            var calls = new List<string>();
            var fail = true;
            Func<object, object?> callback = value =>
            {
                var step = (string)value;
                calls.Add(step);
                return fail && step == "first" ? throw original : step + ";";
            };

            try
            {
                _ = exports.RunCallbacks(callback);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.GetType().Name);
                Console.WriteLine(ReferenceEquals(original, exception.InnerException));
                Console.WriteLine(exception.InnerException?.Message);
                Console.WriteLine(exception.GetType().GetProperty("ModuleId")?.GetValue(exception));
                Console.WriteLine(exception.GetType().GetProperty("MemberName")?.GetValue(exception));
            }

            Console.WriteLine(exports.ReadProgress());
            Console.WriteLine(string.Join(",", calls));
            calls.Clear();
            fail = false;
            Console.WriteLine(exports.RunCallbacks(callback));
            Console.WriteLine(exports.ReadProgress());
            Console.WriteLine(string.Join(",", calls));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "JsInvocationException", "True", "callback audit failure", "entry", "runCallbacks",
            "before-first", "first",
            "first;second;", "before-first|after-first|after-second", "first,second");
    }

    private static void AssertConsumerOutput(GeneratedAssemblyConsumerResult result, params string[] expected)
    {
        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        Assert.Equal(expected, result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'));
    }
}
