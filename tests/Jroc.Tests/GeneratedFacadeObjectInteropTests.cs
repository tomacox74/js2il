namespace Jroc.Tests;

public sealed class GeneratedFacadeObjectInteropTests
{
    [Fact]
    public void ReturnedObject_PreservesNestedAliasAndIdentityAfterMutation()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const key = "stored-status";
            const graph = { nested: { label: "original" } };
            graph.alias = graph.nested;
            graph[key] = "pending";

            function getGraph() { return graph; }
            function describeGraph(candidate) {
              return `${candidate === graph}:${graph.alias === graph.nested}:${graph.alias.label}:${graph[key]}`;
            }
            module.exports = { getGraph, describeGraph };
            """,
            "ObjectConsumer");

        var result = harness.Build(
            """
            using var exports = ObjectConsumer.Import();
            using var graph = exports.GetGraph();
            using var nested = (ObjectConsumer.Scripts.entry.IObject)graph.GetDynamicProperty("nested")!;

            Console.WriteLine(nested.GetDynamicProperty("label"));
            Console.WriteLine(graph.HasDynamicProperty("stored-status"));
            Console.WriteLine(graph.GetDynamicProperty("stored-status"));
            Console.WriteLine(ReferenceEquals(nested, graph.GetDynamicProperty("alias")));

            nested.SetDynamicProperty("label", "updated");
            graph.SetDynamicProperty("stored-status", "done");
            Console.WriteLine(graph.GetDynamicProperty("stored-status"));
            Console.WriteLine(exports.DescribeGraph(graph));
            """,
            run: true);

        AssertConsumerOutput(result, "original", "True", "pending", "True", "done", "true:true:updated:done");
    }

    [Fact]
    public void ReturnedObjects_AccessorsUseEachObjectsOwnReceiver()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            function createCounter(initial) {
              return {
                state: initial,
                get scaled() { return this.state * 2; },
                set scaled(value) { this.state = value / 2; }
              };
            }
            function describeCounters(left, right) {
              return `${left !== right}:${left.state}:${right.state}`;
            }
            module.exports = { createCounter, describeCounters };
            """,
            "ObjectConsumer");

        var result = harness.Build(
            """
            using var exports = ObjectConsumer.Import();
            using var left = exports.CreateCounter(3);
            using var right = exports.CreateCounter(10);

            Console.WriteLine($"{left.GetDynamicProperty("scaled")}:{right.GetDynamicProperty("scaled")}");
            left.SetDynamicProperty("scaled", 14);
            Console.WriteLine($"{left.GetDynamicProperty("scaled")}:{right.GetDynamicProperty("scaled")}");
            right.SetDynamicProperty("scaled", 22);
            Console.WriteLine($"{left.GetDynamicProperty("scaled")}:{right.GetDynamicProperty("scaled")}");
            Console.WriteLine(exports.DescribeCounters(left, right));
            """,
            run: true);

        AssertConsumerOutput(result, "6:20", "14:20", "14:22", "true:7:11");
    }

    [Fact]
    public void ReturnedArrays_PreserveSparsePresenceThroughFillExtendAndTruncate()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const sparse = ["head", , undefined];
            const dense = ["one", "two"];

            function getSparse() { return sparse; }
            function getDense() { return dense; }
            function slot(array, index) {
              return Object.hasOwn(array, index) ? String(array[index]) : "<hole>";
            }
            function describeSparse(candidate) {
              return `${candidate === sparse}:${sparse.length}:${slot(sparse, 0)}:${slot(sparse, 1)}:${slot(sparse, 2)}:${slot(sparse, 3)}:${slot(sparse, 5)}`;
            }
            function describeDense(candidate) {
              return `${candidate === dense}:${dense.length}:${slot(dense, 0)}:${slot(dense, 1)}:${slot(dense, 2)}`;
            }
            module.exports = { getSparse, getDense, describeSparse, describeDense };
            """,
            "ObjectConsumer");

        var result = harness.Build(
            """
            using var exports = ObjectConsumer.Import();
            using var sparse = exports.GetSparse();
            Console.WriteLine($"{sparse.Length}:{sparse.Get(0)}:{sparse.HasIndex(1)}:{sparse.Get(1) is null}:{sparse.HasIndex(2)}:{sparse.Get(2) is null}");
            Console.WriteLine(exports.DescribeSparse(sparse));

            sparse.Set(1, "filled");
            sparse.Set(5, "tail");
            Console.WriteLine($"{sparse.Length}:{sparse.HasIndex(1)}:{sparse.Get(1)}:{sparse.HasIndex(3)}:{sparse.Get(5)}");
            Console.WriteLine(exports.DescribeSparse(sparse));

            sparse.Length = 3;
            Console.WriteLine($"{sparse.Length}:{sparse.HasIndex(2)}:{sparse.HasIndex(5)}");
            Console.WriteLine(exports.DescribeSparse(sparse));

            using var dense = exports.GetDense();
            Console.WriteLine($"{dense.Length}:{dense.HasIndex(0)}:{dense.HasIndex(1)}:{dense.Get(1)}");
            dense.Set(1, "updated");
            Console.WriteLine(dense.Push("three"));
            Console.WriteLine(exports.DescribeDense(dense));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "3:head:False:True:True:True",
            "true:3:head:<hole>:undefined:<hole>:<hole>",
            "6:True:filled:False:tail",
            "true:6:head:filled:undefined:<hole>:tail",
            "3:True:False",
            "true:3:head:filled:undefined:<hole>:<hole>",
            "2:True:True:two",
            "3",
            "true:3:one:updated:three");
    }

    [Fact]
    public void ArrayPush_RepeatedHostDictionaryArgumentsShareOneJavaScriptObject()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const items = [];
            function describe() {
              return `${items[0] === items[1]}:${items[0] !== items[2]}:${items[0].count === 5}`;
            }
            module.exports = { items, describe };
            """,
            "PushOptionsConsumer");

        var result = harness.Build(
            """
            using var exports = PushOptionsConsumer.Import();
            using var items = exports.Items;
            var shared = new Dictionary<string, object?> { ["count"] = 5L };
            var distinct = new Dictionary<string, object?> { ["count"] = 5L };
            Console.WriteLine(items.Push(shared, shared, distinct));
            Console.WriteLine(exports.Describe());
            """,
            run: true);

        AssertConsumerOutput(result, "3", "true:true:true");
    }

    private static void AssertConsumerOutput(GeneratedAssemblyConsumerResult result, params string[] expected)
    {
        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        Assert.Equal(expected, result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'));
    }
}
