using System.Reflection;

namespace Jroc.Tests;

public sealed class GeneratedFacadeArgumentTests
{
    [Fact]
    public void DefaultParameters_DistinguishOmittedUndefinedJsNullAndFalsyValues()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            function describeValue(value) {
              if (value === undefined) return "undefined";
              if (value === null) return "null";
              return `${typeof value}:${String(value)}`;
            }

            function inspect(value = "default") {
              const rawPresent = 0 in arguments;
              const rawMarker = rawPresent ? describeValue(arguments[0]) : "<omitted>";
              return `${arguments.length}|${rawPresent}|${rawMarker}|${describeValue(value)}`;
            }

            function plain(value) {
              const rawPresent = 0 in arguments;
              return `${arguments.length}|${rawPresent}|${describeValue(value)}`;
            }

            function getInspect() { return inspect; }
            function getNull() { return null; }

            module.exports = { inspect, plain, getInspect, getNull, nullValue: null };
            """,
            "ArgumentConsumer");

        using (var loaded = JrocInMemoryAssemblyLoader.Load(harness.Artifact))
        {
            var exportsInterface = loaded.Assembly
                .GetTypes()
                .Single(type => type.IsInterface && type.Name == "IExports");

            var inspectMethod = exportsInterface.GetMethod("Inspect");
            Assert.NotNull(inspectMethod);
            var inspectParams = inspectMethod!.GetParameters();
            Assert.Single(inspectParams);
            Assert.Equal(typeof(object[]), inspectParams[0].ParameterType);
            Assert.True(inspectParams[0].IsDefined(typeof(ParamArrayAttribute), inherit: false));

            var plainMethod = exportsInterface.GetMethod("Plain");
            Assert.NotNull(plainMethod);
            var plainParams = plainMethod!.GetParameters();
            Assert.Single(plainParams);
            Assert.Equal(typeof(object), plainParams[0].ParameterType);
            Assert.False(plainParams[0].IsDefined(typeof(ParamArrayAttribute), inherit: false));
        }

        var result = harness.Build(
            """
            using var exports = ArgumentConsumer.Import();
            var jsNullFromProp = exports.NullValue;
            var jsNullFromMethod = exports.GetNull();

            Console.WriteLine("facade:none=" + exports.Inspect());
            Console.WriteLine("facade:undef=" + exports.Inspect((object?)null));
            Console.WriteLine("facade:jsNullProp=" + exports.Inspect(jsNullFromProp));
            Console.WriteLine("facade:jsNullMethod=" + exports.Inspect(jsNullFromMethod));
            Console.WriteLine("facade:zero=" + exports.Inspect(0));
            Console.WriteLine("facade:false=" + exports.Inspect(false));
            Console.WriteLine("facade:empty=" + exports.Inspect(""));

            Console.WriteLine("plain:undef=" + exports.Plain(null!));
            Console.WriteLine("plain:jsNull=" + exports.Plain(jsNullFromProp));

            using var callable = exports.GetInspect();
            Console.WriteLine("callable:none=" + callable.Invoke());
            Console.WriteLine("callable:undef=" + callable.Invoke((object?)null));
            Console.WriteLine("callable:jsNullProp=" + callable.Invoke(jsNullFromProp));
            Console.WriteLine("callable:zero=" + callable.Invoke(0));
            Console.WriteLine("callable:false=" + callable.Invoke(false));
            Console.WriteLine("callable:empty=" + callable.Invoke(""));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "facade:none=0|false|<omitted>|string:default",
            "facade:undef=1|true|undefined|string:default",
            "facade:jsNullProp=1|true|null|null",
            "facade:jsNullMethod=1|true|null|null",
            "facade:zero=1|true|number:0|number:0",
            "facade:false=1|true|boolean:false|boolean:false",
            "facade:empty=1|true|string:|string:",
            "plain:undef=1|true|undefined",
            "plain:jsNull=1|true|null",
            "callable:none=0|false|<omitted>|string:default",
            "callable:undef=1|true|undefined|string:default",
            "callable:jsNullProp=1|true|null|null",
            "callable:zero=1|true|number:0|number:0",
            "callable:false=1|true|boolean:false|boolean:false",
            "callable:empty=1|true|string:|string:");
    }

    [Fact]
    public void DependentDefaults_UseBoundEarlierParameterAndPreserveFalsyInputs()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            function describeValue(value) {
              if (value === undefined) return "undefined";
              if (value === null) return "null";
              return `${typeof value}:${String(value)}`;
            }

            function choose(first = 5, second = first + 1) {
              return `${arguments.length}|${describeValue(first)}|${describeValue(second)}`;
            }

            module.exports = { choose };
            """,
            "ArgumentConsumer");

        var result = harness.Build(
            """
            using var exports = ArgumentConsumer.Import();
            Console.WriteLine(exports.Choose());
            Console.WriteLine(exports.Choose((object?)null));
            Console.WriteLine(exports.Choose(10));
            Console.WriteLine(exports.Choose(10, 20));
            Console.WriteLine(exports.Choose((object?)null, 20));
            Console.WriteLine(exports.Choose(0));
            Console.WriteLine(exports.Choose(0, 0));
            Console.WriteLine(exports.Choose(false, ""));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "0|number:5|number:6",
            "1|number:5|number:6",
            "1|number:10|number:11",
            "2|number:10|number:20",
            "2|number:5|number:20",
            "1|number:0|number:1",
            "2|number:0|number:0",
            "2|boolean:false|string:");
    }

    [Fact]
    public void GeneratedHandleMethods_UnpackDefaultRestAndDestructuredArguments()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const service = {
              configure(options = {}) {
                const { port = 8080 } = options;
                return `${arguments.length}|${port}`;
              }
            };
            class Runner {
              run(label = "default-run", count = 1) {
                return `${arguments.length}|${label}|${count}`;
              }
              collect({ prefix }, ...items) {
                return `${prefix}|${items.join(",")}`;
              }
            }
            module.exports = { service, Runner };
            """,
            "HandleArgumentConsumer");

        var result = harness.Build(
            """
            using var exports = HandleArgumentConsumer.Import();
            using var service = exports.Service;
            Console.WriteLine(service.Configure());
            Console.WriteLine(service.Configure(new Dictionary<string, object?> { ["port"] = 3000 }));

            using var runner = exports.Runner.Construct();
            Console.WriteLine(runner.Run());
            Console.WriteLine(runner.Run("fast"));
            Console.WriteLine(runner.Run("fast", 4));
            Console.WriteLine(runner.Collect(new Dictionary<string, object?> { ["prefix"] = "items" }, "a", "b"));
            """,
            run: true);

        AssertConsumerOutput(result, "0|8080", "1|3000", "0|default-run|1", "1|fast|1", "2|fast|4", "items|a,b");
    }

    [Fact]
    public void OptionsObjects_JavaScriptHandlesPreserveOmittedEmptyPartialNestedNullAndIdentity()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            function describeValue(value) {
              if (value === undefined) return "undefined";
              if (value === null) return "null";
              return `${typeof value}:${String(value)}`;
            }

            function configure(options = {}) {
              if (options === null) {
                return "top-level-null";
              }

              const hasPort = "port" in options;
              const ownPort = Object.hasOwn(options, "port");
              const hasLabel = "label" in options;
              const {
                port = 8080,
                verbose = true,
                label = "default-label",
                tag = "default-tag",
                nested: {
                  host = "127.0.0.1",
                  retries = 3,
                  tls = true,
                  note = "default-note"
                } = {}
              } = options;

              return [
                `port=${describeValue(port)}(in:${hasPort},own:${ownPort})`,
                `verbose=${describeValue(verbose)}`,
                `label=${describeValue(label)}(in:${hasLabel})`,
                `tag=${describeValue(tag)}`,
                `host=${describeValue(host)}`,
                `retries=${describeValue(retries)}`,
                `tls=${describeValue(tls)}`,
                `note=${describeValue(note)}`
              ].join("|");
            }

            function configureDestructured({
              port = 8080,
              verbose = true,
              label = "default-label",
              nested: { host = "127.0.0.1", retries = 3 } = {}
            } = {}) {
              return `${describeValue(port)}|${describeValue(verbose)}|${describeValue(label)}|${describeValue(host)}|${describeValue(retries)}`;
            }

            let remembered = null;
            let rememberedNested = null;
            function createEmptyOptions() {
              return {};
            }
            function createNestedOptions() {
              return { port: 9000, nested: { host: "example.test", retries: 7 } };
            }
            function remember(candidate) {
              remembered = candidate;
              rememberedNested = candidate && candidate.nested;
            }
            function checkIdentity(candidate) {
              return `${candidate === remembered}:${candidate.nested === rememberedNested}`;
            }

            module.exports = {
              configure,
              configureDestructured,
              createEmptyOptions,
              createNestedOptions,
              remember,
              checkIdentity,
              nullValue: null
            };
            """,
            "OptionsConsumer");

        var result = harness.Build(
            """
            using var exports = OptionsConsumer.Import();
            var jsNull = exports.NullValue;

            Console.WriteLine("omitted=" + exports.Configure());
            Console.WriteLine("undef=" + exports.Configure((object?)null));
            Console.WriteLine("topNull=" + exports.Configure(jsNull));
            Console.WriteLine("destructuredOmitted=" + exports.ConfigureDestructured());
            Console.WriteLine("destructuredUndef=" + exports.ConfigureDestructured((object?)null));

            try
            {
                exports.ConfigureDestructured(jsNull);
                Console.WriteLine("destructuredNull=unexpected-success");
            }
            catch (Exception exception)
            {
                Console.WriteLine("destructuredNull=" + exception.GetType().Name);
            }

            using var empty = exports.CreateEmptyOptions();
            Console.WriteLine("empty=" + exports.Configure(empty));

            using var partial = exports.CreateEmptyOptions();
            partial.SetDynamicProperty("port", null);
            partial.SetDynamicProperty("verbose", false);
            partial.SetDynamicProperty("label", "");
            partial.SetDynamicProperty("tag", jsNull);
            using var nested = exports.CreateEmptyOptions();
            nested.SetDynamicProperty("host", "");
            nested.SetDynamicProperty("retries", 0);
            nested.SetDynamicProperty("tls", false);
            nested.SetDynamicProperty("note", jsNull);
            partial.SetDynamicProperty("nested", nested);
            Console.WriteLine("partial=" + exports.Configure(partial));

            using var created = exports.CreateNestedOptions();
            exports.Remember(created);
            Console.WriteLine("identity=" + exports.CheckIdentity(created));
            Console.WriteLine("created=" + exports.Configure(created));
            created.SetDynamicProperty("port", 0);
            Console.WriteLine("mutated=" + exports.Configure(created));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "omitted=port=number:8080(in:false,own:false)|verbose=boolean:true|label=string:default-label(in:false)|tag=string:default-tag|host=string:127.0.0.1|retries=number:3|tls=boolean:true|note=string:default-note",
            "undef=port=number:8080(in:false,own:false)|verbose=boolean:true|label=string:default-label(in:false)|tag=string:default-tag|host=string:127.0.0.1|retries=number:3|tls=boolean:true|note=string:default-note",
            "topNull=top-level-null",
            "destructuredOmitted=number:8080|boolean:true|string:default-label|string:127.0.0.1|number:3",
            "destructuredUndef=number:8080|boolean:true|string:default-label|string:127.0.0.1|number:3",
            "destructuredNull=JsInvocationException",
            "empty=port=number:8080(in:false,own:false)|verbose=boolean:true|label=string:default-label(in:false)|tag=string:default-tag|host=string:127.0.0.1|retries=number:3|tls=boolean:true|note=string:default-note",
            "partial=port=number:8080(in:true,own:true)|verbose=boolean:false|label=string:(in:true)|tag=null|host=string:|retries=number:0|tls=boolean:false|note=null",
            "identity=true:true",
            "created=port=number:9000(in:true,own:true)|verbose=boolean:true|label=string:default-label(in:false)|tag=string:default-tag|host=string:example.test|retries=number:7|tls=boolean:true|note=string:default-note",
            "mutated=port=number:0(in:true,own:true)|verbose=boolean:true|label=string:default-label(in:false)|tag=string:default-tag|host=string:example.test|retries=number:7|tls=boolean:true|note=string:default-note");
    }

    [Fact]
    public void OptionsObjects_BclDictionarySuppliesHostSelectedKeysNestedValuesAndDefaults()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            function describeValue(value) {
              if (value === undefined) return "undefined";
              if (value === null) return "null";
              return `${typeof value}:${String(value)}`;
            }

            function configure(options = {}) {
              if (options === null) {
                return "top-level-null";
              }

              const hasPort = "port" in options;
              const ownPort = Object.hasOwn(options, "port");
              const hasMissing = "missing" in options;
              const {
                port = 8080,
                verbose = true,
                label = "default-label",
                missing = "default-missing",
                nested: {
                  host = "127.0.0.1",
                  retries = 3,
                  tls = true
                } = {}
              } = options;

              return [
                `port=${describeValue(port)}(strict0:${port === 0},is0:${Object.is(port, 0)},in:${hasPort},own:${ownPort})`,
                `verbose=${describeValue(verbose)}`,
                `label=${describeValue(label)}`,
                `missing=${describeValue(missing)}(in:${hasMissing})`,
                `host=${describeValue(host)}`,
                `retries=${describeValue(retries)}(strict0:${retries === 0})`,
                `tls=${describeValue(tls)}`
              ].join("|");
            }

            function configureDestructured({
              port = 8080,
              verbose = true,
              label = "default-label",
              nested: { host = "127.0.0.1", retries = 3 } = {}
            } = {}) {
              return `${describeValue(port)}|${describeValue(verbose)}|${describeValue(label)}|${describeValue(host)}|${describeValue(retries)}`;
            }

            module.exports = { configure, configureDestructured };
            """,
            "DictOptionsConsumer");

        var result = harness.Build(
            """
            using System.Collections.Generic;

            using var exports = DictOptionsConsumer.Import();

            Console.WriteLine("empty=" + exports.Configure(new Dictionary<string, object?>()));

            var partial = new Dictionary<string, object?>
            {
                ["port"] = 0,
                ["verbose"] = false,
                ["label"] = "",
                ["nested"] = new Dictionary<string, object?>
                {
                    ["host"] = "",
                    ["retries"] = 0,
                    ["tls"] = false
                }
            };
            Console.WriteLine("partial=" + exports.Configure(partial));
            Console.WriteLine("destructured=" + exports.ConfigureDestructured(partial));

            var presentUndefined = new Dictionary<string, object?>
            {
                ["port"] = null,
                ["nested"] = new Dictionary<string, object?>
                {
                    ["retries"] = null
                }
            };
            Console.WriteLine("presentUndefined=" + exports.Configure(presentUndefined));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "empty=port=number:8080(strict0:false,is0:false,in:false,own:false)|verbose=boolean:true|label=string:default-label|missing=string:default-missing(in:false)|host=string:127.0.0.1|retries=number:3(strict0:false)|tls=boolean:true",
            "partial=port=number:0(strict0:true,is0:true,in:true,own:true)|verbose=boolean:false|label=string:|missing=string:default-missing(in:false)|host=string:|retries=number:0(strict0:true)|tls=boolean:false",
            "destructured=number:0|boolean:false|string:|string:|number:0",
            "presentUndefined=port=number:8080(strict0:false,is0:false,in:true,own:true)|verbose=boolean:true|label=string:default-label|missing=string:default-missing(in:false)|host=string:127.0.0.1|retries=number:3(strict0:false)|tls=boolean:true");
    }

    [Fact]
    public void OptionsObjects_BclDictionaryNormalizesNestedValuesAndPreservesGraphIdentity()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const shared = { marker: "shared" };
            function getShared() { return shared; }
            function increment(value) { return value + 1; }
            function getIncrement() { return increment; }
            function inspect(options, alias) {
              const result = [
                options.tag === null && options.nested.note === null,
                options.handle === shared,
                options.long === 5 && options.decimal === 1.5 && options.char === "x",
                typeof options.callback === "function" && options.callback(4) === 8,
                options.nested.increment === increment && options.nested.increment(4) === 5,
                options === alias && options.nested === options.other && options.nested.parent === options,
                JSON.stringify({ tag: options.tag, handle: options.handle, note: options.nested.note })
              ].join("|");
              options.long = 9;
              return result;
            }
            module.exports = { inspect, getShared, getIncrement, nullValue: null };
            """,
            "NestedOptionsConsumer");

        var result = harness.Build(
            """
            using var exports = NestedOptionsConsumer.Import();
            var jsNull = exports.NullValue;
            using var shared = exports.GetShared();
            using var increment = exports.GetIncrement();
            var nested = new Dictionary<string, object?> { ["note"] = jsNull, ["increment"] = increment };
            var options = new Dictionary<string, object?>
            {
                ["tag"] = jsNull,
                ["handle"] = shared,
                ["long"] = 5L,
                ["decimal"] = 1.5m,
                ["char"] = 'x',
                ["callback"] = (Func<double, double>)(value => value * 2),
                ["nested"] = nested,
                ["other"] = nested
            };
            nested["parent"] = options;
            Console.WriteLine(exports.Inspect(options, options));
            Console.WriteLine(ReferenceEquals(options["handle"], shared) && options["long"] is 5L);
            """,
            run: true);

        AssertConsumerOutput(
            result,
            """true|true|true|true|true|true|{"tag":null,"handle":{"marker":"shared"},"note":null}""",
            "True");
    }

    private static void AssertConsumerOutput(GeneratedAssemblyConsumerResult result, params string[] expected)
    {
        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        var actualLines = result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
        Assert.Equal(expected.Length, actualLines.Length);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], actualLines[i]);
        }
    }
}
