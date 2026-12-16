namespace Jroc.Tests;

public sealed class GeneratedFacadeClassTests
{
    [Fact]
    public void Construct_PreservesDefaultAndRestArgumentsAndInstanceIdentity()
    {
        AssertConsumerOutput(
            """
            using var exports = ClassConsumer.Import();
            using var defaultCounter = exports.Counter.Construct();
            using var explicitCounter = exports.Counter.Construct(7);
            using var variadicCounter = exports.Counter.Construct(2, 3, 5);

            Console.WriteLine($"{defaultCounter.Read()}:{explicitCounter.Read()}:{variadicCounter.Read()}");
            exports.Remember(defaultCounter);
            defaultCounter.Add(5);
            Console.WriteLine($"{defaultCounter.Read()}:{explicitCounter.Read()}:{variadicCounter.Read()}");
            Console.WriteLine(exports.IsRemembered(defaultCounter));
            Console.WriteLine(exports.IsRemembered(explicitCounter));
            """,
            "3:7:10",
            "8:7:10",
            "True",
            "False");
    }

    [Fact]
    public void StaticMethods_UseTheExportedConstructorAsReceiver()
    {
        AssertConsumerOutput(
            """
            using var exports = ClassConsumer.Import();
            Console.WriteLine(exports.BaseCounter.InheritedReceiver());
            Console.WriteLine(exports.Counter.InheritedReceiver());
            Console.WriteLine(exports.Counter.OwnReceiver());
            """,
            "BaseCounter:100",
            "Counter:10",
            "Counter:10");
    }

    [Fact]
    public void StaticState_IsSharedByInstancesButIsolatedBetweenImports()
    {
        AssertConsumerOutput(
            """
            using var exports = ClassConsumer.Import();
            var counter = exports.Counter;
            using var left = counter.Construct();
            using var right = counter.Construct(7);

            Console.WriteLine($"{counter.Shared}:{counter.Doubled}:{counter.Adjusted}");
            counter.Shared = 14;
            Console.WriteLine($"{left.ReadShared()}:{right.ReadShared()}:{exports.ReadStaticState()}");

            counter.Adjusted = 12;
            Console.WriteLine($"{counter.Shared}:{counter.Doubled}:{counter.Adjusted}");
            Console.WriteLine($"{left.ReadShared()}:{right.ReadShared()}:{exports.ReadStaticState()}");

            using var fresh = ClassConsumer.Import();
            Console.WriteLine($"{fresh.Counter.Shared}:{fresh.Counter.Doubled}:{fresh.Counter.Adjusted}");
            Console.WriteLine($"{exports.ReadStaticState()}|{fresh.ReadStaticState()}");
            """,
            "10:20:15",
            "14:14:14:28:19",
            "7:14:12",
            "7:7:7:14:12",
            "10:20:15",
            "7:14:12|10:20:15");
    }

    [Fact]
    public void Construct_ReportsJavaScriptFailureAndAllowsLaterConstruction()
    {
        AssertConsumerOutput(
            """
            using var exports = ClassConsumer.Import();
            try
            {
                using var unexpected = exports.Counter.Construct(-1);
            }
            catch (Exception exception) when (
                exception.Message.Contains("negative counter start", StringComparison.Ordinal)
                || exception.InnerException?.Message.Contains("negative counter start", StringComparison.Ordinal) == true)
            {
                Console.WriteLine(exception.GetType().Name);
            }

            using var counter = exports.Counter.Construct(6);
            Console.WriteLine(counter.Read());
            """,
            "JsInvocationException",
            "6");
    }

    [Fact]
    public void Construct_PreservesReplacementObjectAndItsMembers()
    {
        AssertConsumerOutput(
            """
            using var exports = ClassConsumer.Import();
            using var typedResult = exports.ReplacingCounter.Construct();
            Console.WriteLine(exports.IsReplacement(typedResult));

            using var constructor = exports.GetReplacementConstructor();
            using var result = constructor.Construct();

            Console.WriteLine(result.GetDynamicProperty("replacementOnly"));
            Console.WriteLine(exports.IsReplacement(result));
            """,
            "True",
            "replacement value",
            "True");
    }

    [Fact]
    public void Construct_ReplacementAccessorsUseTheReplacementAsReceiver()
    {
        AssertConsumerOutput(
            """
            using var exports = ClassConsumer.Import();
            using var constructor = exports.GetReplacementConstructor();
            using var result = constructor.Construct();

            Console.WriteLine(result.GetDynamicProperty("scaled"));
            result.SetDynamicProperty("scaled", 24);
            Console.WriteLine(result.GetDynamicProperty("scaled"));
            Console.WriteLine(exports.DescribeReplacement(result));
            """,
            "6",
            "24",
            "true:12");
    }

    private const string ClassJavaScript =
        """
        class BaseCounter {
          static shared = 100;
          static inheritedReceiver() { return `${this.name}:${this.shared}`; }
        }

        class Counter extends BaseCounter {
          static shared = 10;

          constructor(start = 3, ...increments) {
            super();
            if (start < 0) throw new Error("negative counter start");
            this.value = start;
            for (const increment of increments) this.value += increment;
          }

          read() { return this.value; }
          add(increment) { this.value += increment; }
          readShared() { return Counter.shared; }

          static ownReceiver() { return `${this.name}:${this.shared}`; }
          static get doubled() { return this.shared * 2; }
          static get adjusted() { return this.shared + 5; }
          static set adjusted(value) { this.shared = value - 5; }
        }

        let remembered;
        function remember(counter) { remembered = counter; }
        function isRemembered(counter) { return remembered === counter; }
        function readStaticState() { return `${Counter.shared}:${Counter.doubled}:${Counter.adjusted}`; }
        const replacement = {
          replacementOnly: "replacement value",
          state: 3,
          get scaled() { return this.state * 2; },
          set scaled(value) { this.state = value / 2; }
        };
        class ReplacingCounter {
          constructor() { return replacement; }
        }
        function getReplacementConstructor() {
          return class extends ReplacingCounter {};
        }
        function isReplacement(candidate) { return candidate === replacement; }
        function describeReplacement(candidate) {
          return `${isReplacement(candidate)}:${replacement.state}`;
        }
        module.exports = {
          BaseCounter, Counter, ReplacingCounter, remember, isRemembered, readStaticState,
          getReplacementConstructor, isReplacement, describeReplacement
        };
        """;

    private static void AssertConsumerOutput(string consumer, params string[] expected)
    {
        using var harness = new GeneratedAssemblyConsumerHarness(ClassJavaScript, "ClassConsumer");
        var result = harness.Build(consumer, run: true);

        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        Assert.Equal(expected, result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'));
    }
}
