namespace Jroc.Tests;

public sealed class GeneratedFacadePrimitiveExportTests
{
    [Fact]
    public void OrdinaryPrimitivesAndNullishValues_RoundTripWithExpectedRepresentations()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const textValue = "hello world";
            const boolValue = true;
            const numberValue = 42.5;
            const undefinedValue = undefined;
            const nullValue = null;

            function echo(value) { return value; }
            function describe(value) {
              if (value === undefined) return "undefined";
              if (value === null) return "null";
              return `${typeof value}:${String(value)}`;
            }
            function readExportedText() { return `${typeof module.exports.mutableText}:${module.exports.mutableText}`; }

            module.exports = {
              textValue,
              boolValue,
              numberValue,
              undefinedValue,
              nullValue,
              mutableText: "initial",
              echo,
              describe,
              readExportedText
            };
            """,
            "PrimitiveControlConsumer");

        var result = harness.Build(
            """
            using System.Globalization;
            using var exports = PrimitiveControlConsumer.Import();

            string text = exports.TextValue;
            bool flag = exports.BoolValue;
            double number = exports.NumberValue;
            object? jsUndefined = exports.UndefinedValue;
            object? jsNull = exports.NullValue;

            Console.WriteLine($"{text}|{flag}|{number.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine($"{jsUndefined is null}|{jsNull is not null}");
            Console.WriteLine(exports.Describe(text));
            Console.WriteLine(exports.Describe(flag));
            Console.WriteLine(exports.Describe(number));
            Console.WriteLine(exports.Describe(jsUndefined));
            Console.WriteLine(exports.Describe(jsNull));
            Console.WriteLine(exports.Describe(exports.Echo("")));
            // Compare before stdout encoding can replace the surrogate pair.
            var unicodeDescription = exports.Describe(exports.Echo("rocket-\uD83D\uDE80"));
            Console.WriteLine($"unicode-round-trip:{unicodeDescription is "string:rocket-\uD83D\uDE80"}");
            Console.WriteLine(exports.Describe(exports.Echo(false)));
            Console.WriteLine(exports.Describe(exports.Echo(-12.25)));
            Console.WriteLine(exports.Describe(exports.Echo(null)));
            Console.WriteLine(exports.Describe(exports.Echo(jsNull)));

            exports.MutableText = "updated";
            Console.WriteLine($"{exports.MutableText}|{exports.ReadExportedText()}");
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "hello world|True|42.5",
            "True|True",
            "string:hello world",
            "boolean:true",
            "number:42.5",
            "undefined",
            "null",
            "string:",
            "unicode-round-trip:True",
            "boolean:false",
            "number:-12.25",
            "undefined",
            "null",
            "updated|string:updated");

        using var directString = new GeneratedAssemblyConsumerHarness(
            """module.exports = "direct text";""",
            "DirectStringConsumer");
        var directStringResult = directString.Build(
            """
            using var exports = DirectStringConsumer.Import();
            string value = exports.Value;
            Console.WriteLine(value);
            """,
            run: true);
        AssertConsumerOutput(directStringResult, "direct text");

        using var defaultBool = new GeneratedAssemblyConsumerHarness(
            "export default true;",
            "DefaultBoolConsumer");
        var defaultBoolResult = defaultBool.Build(
            """
            using var exports = DefaultBoolConsumer.Import();
            bool value = exports.Default;
            Console.WriteLine(value);
            """,
            run: true);
        AssertConsumerOutput(defaultBoolResult, "True");
    }

    [Fact]
    public void BigInt_InferredExportsAndWritableMembers_RoundTripOutsideInt64Range()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const zero = 0n;
            const aboveInt64 = 9223372036854775808n;
            const aboveUInt64 = 18446744073709551617n;

            function getPositiveLiteral() { return 9223372036854775808n; }
            function describeBigInt(value, expectedText) {
              const expected = BigInt(expectedText);
              return `${typeof value}:${value === expected}:${value.toString()}`;
            }
            function describeExportedMutable(expectedText) {
              const current = module.exports.mutableBig;
              const expected = BigInt(expectedText);
              return `${typeof current}:${current === expected}:${current.toString()}`;
            }

            module.exports = {
              zero,
              aboveInt64,
              aboveUInt64,
              mutableBig: 9223372036854775808n,
              getPositiveLiteral,
              describeBigInt,
              describeExportedMutable
            };
            """,
            "BigIntConsumer");

        var result = harness.Build(
            """
            using System.Globalization;
            using System.Numerics;
            using var exports = BigIntConsumer.Import();

            var expectedZero = BigInteger.Zero;
            var expectedAboveInt64 = BigInteger.Parse("9223372036854775808", CultureInfo.InvariantCulture);
            var expectedBelowInt64 = BigInteger.Parse("-9223372036854775809", CultureInfo.InvariantCulture);
            var expectedAboveUInt64 = BigInteger.Parse("18446744073709551617", CultureInfo.InvariantCulture);

            BigInteger zero = exports.Zero;
            BigInteger aboveInt64 = exports.AboveInt64;
            BigInteger aboveUInt64 = exports.AboveUInt64;
            BigInteger fromMethod = exports.GetPositiveLiteral();

            Console.WriteLine($"{zero == expectedZero}|{aboveInt64 == expectedAboveInt64}|{aboveUInt64 == expectedAboveUInt64}|{fromMethod == expectedAboveInt64}");
            Console.WriteLine(exports.DescribeBigInt(expectedAboveInt64, "9223372036854775808"));
            Console.WriteLine(exports.DescribeBigInt(expectedBelowInt64, "-9223372036854775809"));
            Console.WriteLine(exports.DescribeBigInt(expectedAboveUInt64, "18446744073709551617"));

            exports.MutableBig = expectedBelowInt64;
            BigInteger roundTripped = exports.MutableBig;
            Console.WriteLine($"{roundTripped == expectedBelowInt64}|{roundTripped.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine(exports.DescribeExportedMutable("-9223372036854775809"));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "True|True|True|True",
            "bigint:true:9223372036854775808",
            "bigint:true:-9223372036854775809",
            "bigint:true:18446744073709551617",
            "True|-9223372036854775809",
            "bigint:true:-9223372036854775809");

        using var directCjs = new GeneratedAssemblyConsumerHarness(
            "module.exports = 9223372036854775808n;",
            "DirectBigIntConsumer");
        var directCjsResult = directCjs.Build(
            """
            using System.Globalization;
            using System.Numerics;
            using var exports = DirectBigIntConsumer.Import();
            BigInteger value = exports.Value;
            var expected = BigInteger.Parse("9223372036854775808", CultureInfo.InvariantCulture);
            Console.WriteLine($"{value == expected}|{value.ToString(CultureInfo.InvariantCulture)}");
            """,
            run: true);
        AssertConsumerOutput(directCjsResult, "True|9223372036854775808");

        using var esmDefault = new GeneratedAssemblyConsumerHarness(
            "export default 18446744073709551617n;",
            "EsmDefaultBigIntConsumer");
        var esmDefaultResult = esmDefault.Build(
            """
            using System.Globalization;
            using System.Numerics;
            using var exports = EsmDefaultBigIntConsumer.Import();
            BigInteger value = exports.Default;
            var expected = BigInteger.Parse("18446744073709551617", CultureInfo.InvariantCulture);
            Console.WriteLine($"{value == expected}|{value.ToString(CultureInfo.InvariantCulture)}");
            """,
            run: true);
        AssertConsumerOutput(esmDefaultResult, "True|18446744073709551617");
    }

    [Fact]
    public void BigInt_ObjectValuedAndNegativeExports_ProjectAsBigInteger()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const belowInt64 = -9223372036854775809n;
            const fromCall = BigInt("-18446744073709551617");
            const numbers = [fromCall];
            const map = new Map([["big", fromCall]]);

            function echo(value) { return value; }
            async function echoAsync(value) { return value; }
            function describeBigInt(value, expectedText) {
              const expected = BigInt(expectedText);
              return `${typeof value}:${value === expected}:${value.toString()}`;
            }

            module.exports = { belowInt64, fromCall, numbers, map, echo, echoAsync, describeBigInt };
            """,
            "BigIntFallbackConsumer");

        var result = harness.Build(
            """
            using System.Globalization;
            using System.Numerics;
            using var exports = BigIntFallbackConsumer.Import();

            var expectedBelow = BigInteger.Parse("-9223372036854775809", CultureInfo.InvariantCulture);
            var expectedHugeNeg = BigInteger.Parse("-18446744073709551617", CultureInfo.InvariantCulture);

            object below = exports.BelowInt64!;
            object fromCall = exports.FromCall!;
            object echoed = exports.Echo(expectedBelow)!;
            using var numbers = exports.Numbers;
            using var map = exports.Map;
            Task<object> pending = exports.EchoAsync(expectedBelow);

            Console.WriteLine(exports.DescribeBigInt(below, "-9223372036854775809"));
            Console.WriteLine(exports.DescribeBigInt(fromCall, "-18446744073709551617"));
            Console.WriteLine(exports.DescribeBigInt(echoed, "-9223372036854775809"));
            Console.WriteLine($"{(BigInteger)below == expectedBelow}|{(BigInteger)fromCall == expectedHugeNeg}|{(BigInteger)echoed == expectedBelow}");
            Console.WriteLine($"{(BigInteger)numbers.Get(0)! == expectedHugeNeg}|{(BigInteger)map.Get("big")! == expectedHugeNeg}|{(BigInteger)(await pending) == expectedBelow}");
            Console.WriteLine(typeof(BigIntFallbackConsumer.Scripts.entry.IExports).GetProperty("BelowInt64")!.PropertyType);
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "bigint:true:-9223372036854775809",
            "bigint:true:-18446744073709551617",
            "bigint:true:-9223372036854775809",
            "True|True|True",
            "True|True|True",
            "System.Numerics.BigInteger");

        using var directNeg = new GeneratedAssemblyConsumerHarness(
            "module.exports = -9223372036854775809n;",
            "DirectNegativeBigIntConsumer");
        var directNegResult = directNeg.Build(
            """
            using System.Globalization;
            using System.Numerics;
            using var exports = DirectNegativeBigIntConsumer.Import();
            Console.WriteLine(((BigInteger)exports.Value!).ToString(CultureInfo.InvariantCulture));
            Console.WriteLine(typeof(DirectNegativeBigIntConsumer.Scripts.entry.IExports).GetProperty("Value")!.PropertyType);
            """,
            run: true);
        AssertConsumerOutput(directNegResult, "-9223372036854775809", "System.Numerics.BigInteger");

        using var esmDefaultNeg = new GeneratedAssemblyConsumerHarness(
            "export default -9223372036854775809n;",
            "EsmDefaultNegativeBigIntConsumer");
        var esmDefaultNegResult = esmDefaultNeg.Build(
            """
            using System.Globalization;
            using System.Numerics;
            using var exports = EsmDefaultNegativeBigIntConsumer.Import();
            Console.WriteLine(((BigInteger)exports.Default!).ToString(CultureInfo.InvariantCulture));
            Console.WriteLine(typeof(EsmDefaultNegativeBigIntConsumer.Scripts.entry.IExports).GetProperty("Default")!.PropertyType);
            """,
            run: true);
        AssertConsumerOutput(esmDefaultNegResult, "-9223372036854775809", "System.Numerics.BigInteger");
    }

    [Fact]
    public void BinaryExpressions_InferOnlyGuaranteedResultTypes()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const addedLiteral = 9223372036854775808n + 1n;
            const a = "outer";
            function shift() { return (-9223372036854775809n) >> 1n; }
            function shiftByOne(a, one) { return a >> one; }
            function add(a, b) { return a + b; }
            function subtract(a) { return a - 2n; }
            function numeric() { return 2 * 3; }
            function unsigned(a) { return a >>> 1; }
            function equal(a, b) { return a === b; }
            module.exports = { addedLiteral, shift, shiftByOne, add, subtract, numeric, unsigned, equal };
            """,
            "BinaryConsumer");

        var result = harness.Build(
            """
            using System.Numerics;
            using var exports = BinaryConsumer.Import();
            var contract = typeof(BinaryConsumer.Scripts.entry.IExports);
            var big = (BigInteger)long.MaxValue + 1;
            Console.WriteLine(contract.GetProperty("AddedLiteral")!.PropertyType);
            Console.WriteLine(contract.GetMethod("Shift")!.ReturnType);
            Console.WriteLine(contract.GetMethod("ShiftByOne")!.ReturnType);
            Console.WriteLine(contract.GetMethod("Add")!.ReturnType);
            Console.WriteLine(contract.GetMethod("Subtract")!.ReturnType);
            Console.WriteLine(contract.GetMethod("Unsigned")!.ReturnType);
            Console.WriteLine($"{(BigInteger)(object)exports.AddedLiteral == big + 1}|{(BigInteger)(object)exports.Shift() == (-(big + 1) >> 1)}");
            Console.WriteLine($"{(object)exports.ShiftByOne(big, BigInteger.One) is BigInteger shifted && shifted == (big >> 1)}|{(object)exports.ShiftByOne(5, 1) is double intShift && intShift == 2}");
            Console.WriteLine($"{(object)exports.Add(big, BigInteger.One) is BigInteger sum && sum == big + 1}|{(object)exports.Add(2, 3) is double number && number == 5}|{(object)exports.Add("value=", 2) is string text && text == "value=2"}");
            Console.WriteLine($"{(object)exports.Subtract(big) is BigInteger difference && difference == big - 2}|{exports.Numeric()}|{exports.Unsigned(-2)}|{exports.Equal(big, big)}");
            """,
            run: true);

        AssertConsumerOutput(result,
            "System.Numerics.BigInteger", "System.Numerics.BigInteger", "System.Object", "System.Object", "System.Object", "System.Double",
            "True|True", "True|True", "True|True|True", "True|6|2147483647|True");
    }

    [Fact]
    public void BinaryExpressions_ModuleExportsUseStableConstantsButCallableParametersCanShadowThem()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const x = 6;
            export const doubled = x * 2;
            export default x * 3;
            export function add(x, y) { return x + y; }
            """,
            "ConstantBinaryConsumer");

        var result = harness.Build(
            """
            using var exports = ConstantBinaryConsumer.Import();
            var contract = typeof(ConstantBinaryConsumer.Scripts.entry.IExports);
            Console.WriteLine(contract.GetProperty("Doubled")!.PropertyType);
            Console.WriteLine(contract.GetProperty("Default")!.PropertyType);
            Console.WriteLine($"{exports.Doubled}|{exports.Default}|{exports.Add("inner=", 5)}");
            """,
            run: true);

        AssertConsumerOutput(result, "System.Double", "System.Double", "12|18|inner=5");
    }

    [Fact]
    public void NumberEdgeValues_NaNInfinitiesAndSignedZeros_PreserveSemanticsOnTypedAndObjectPaths()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const nanValue = NaN;
            const posInfValue = Infinity;
            const negInfValue = -Infinity;
            const negZeroValue = -0;
            const posZeroValue = 0;

            function typedNan() { return 0 / 0; }
            function typedPosInf() { return 1 / 0; }
            function typedNegInf() { return -1 / 0; }
            function typedNegZero() { return -1 * 0; }
            function typedPosZero() { return 0; }
            function echo(value) { return value; }

            function inspectNumber(value) {
              if (typeof value !== "number") return `non-number:${typeof value}`;
              if (Number.isNaN(value)) return "NaN";
              if (value === Infinity) return "+Infinity";
              if (value === -Infinity) return "-Infinity";
              if (Object.is(value, -0)) return "-0";
              if (Object.is(value, 0)) return "+0";
              return String(value);
            }
            function inspectSlot() { return inspectNumber(module.exports.slot); }

            module.exports = {
              nanValue,
              posInfValue,
              negInfValue,
              negZeroValue,
              posZeroValue,
              slot: 0,
              typedNan,
              typedPosInf,
              typedNegInf,
              typedNegZero,
              typedPosZero,
              echo,
              inspectNumber,
              inspectSlot
            };
            """,
            "NumberEdgeConsumer");

        var result = harness.Build(
            """
            using System.Globalization;
            using var exports = NumberEdgeConsumer.Import();

            static string Classify(double d)
            {
                if (double.IsNaN(d)) return "NaN";
                if (double.IsPositiveInfinity(d)) return "+Infinity";
                if (double.IsNegativeInfinity(d)) return "-Infinity";
                var bits = BitConverter.DoubleToInt64Bits(d);
                if (bits == BitConverter.DoubleToInt64Bits(-0.0)) return "-0";
                if (bits == BitConverter.DoubleToInt64Bits(+0.0)) return "+0";
                return d.ToString(CultureInfo.InvariantCulture);
            }

            static string ClassifyBoxed(object? value)
                => value is double d ? Classify(d) : $"not-double:{value?.GetType().Name ?? "<null>"}";

            Console.WriteLine("typed:" + string.Join(",",
                Classify(exports.TypedNan()),
                Classify(exports.TypedPosInf()),
                Classify(exports.TypedNegInf()),
                Classify(exports.TypedNegZero()),
                Classify(exports.TypedPosZero())));

            Console.WriteLine("object:" + string.Join(",",
                ClassifyBoxed(exports.NanValue),
                ClassifyBoxed(exports.PosInfValue),
                ClassifyBoxed(exports.NegInfValue),
                ClassifyBoxed(exports.NegZeroValue),
                Classify(exports.PosZeroValue)));

            var inputs = new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, -0.0, +0.0 };
            Console.WriteLine("js:" + string.Join(",", inputs.Select(v => exports.InspectNumber(v))));
            Console.WriteLine("echo:" + string.Join(",", inputs.Select(v => ClassifyBoxed(exports.Echo(v)))));

            var slotResults = new List<string>();
            foreach (var input in inputs)
            {
                exports.Slot = input;
                slotResults.Add($"{exports.InspectSlot()}/{Classify(exports.Slot)}");
            }
            Console.WriteLine("slot:" + string.Join(",", slotResults));
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "typed:NaN,+Infinity,-Infinity,-0,+0",
            "object:NaN,+Infinity,-Infinity,-0,+0",
            "js:NaN,+Infinity,-Infinity,-0,+0",
            "echo:NaN,+Infinity,-Infinity,-0,+0",
            "slot:NaN/NaN,+Infinity/+Infinity,-Infinity/-Infinity,-0/-0,+0/+0");

        using var directNegZero = new GeneratedAssemblyConsumerHarness(
            "module.exports = -0;",
            "DirectNegZeroConsumer");
        var directNegZeroResult = directNegZero.Build(
            """
            using var exports = DirectNegZeroConsumer.Import();
            object? raw = exports.Value;
            Console.WriteLine($"{raw is double}|{raw is double d && BitConverter.DoubleToInt64Bits(d) == BitConverter.DoubleToInt64Bits(-0.0)}");
            """,
            run: true);
        AssertConsumerOutput(directNegZeroResult, "True|True");

        using var esmNegInf = new GeneratedAssemblyConsumerHarness(
            "export default -Infinity;",
            "EsmNegInfConsumer");
        var esmNegInfResult = esmNegInf.Build(
            """
            using var exports = EsmNegInfConsumer.Import();
            object? raw = exports.Default;
            Console.WriteLine($"{raw is double}|{raw is double d && double.IsNegativeInfinity(d)}");
            """,
            run: true);
        AssertConsumerOutput(esmNegInfResult, "True|True");
    }

    [Fact]
    public void LocalSymbols_PreserveIdentityMetadataAndOpaqueSurface()
    {
        using var harness = new GeneratedAssemblyConsumerHarness(
            """
            const local = Symbol("local");
            const alias = local;
            const otherLocal = Symbol("local");
            const undescribed = Symbol();
            const emptyDesc = Symbol("");

            function getLocal() { return local; }
            function makeLocal() { return Symbol("fresh"); }
            function echo(value) { return value; }
            function isLocal(value) { return value === local; }
            function areSame(left, right) { return left === right; }
            function describeSymbol(value) {
              return `${typeof value}:${value === local}:${value === otherLocal}:${value === undescribed}:${String(value.description)}:${Symbol.keyFor(value) === undefined}`;
            }

            module.exports = {
              local,
              alias,
              otherLocal,
              undescribed,
              emptyDesc,
              getLocal,
              makeLocal,
              echo,
              isLocal,
              areSame,
              describeSymbol
            };
            """,
            "SymbolConsumer");

        var result = harness.Build(
            """
            using var exports = SymbolConsumer.Import();

            using var local = exports.Local;
            var alias = exports.Alias;
            using var otherLocal = exports.OtherLocal;
            using var undescribed = exports.Undescribed;
            using var emptyDesc = exports.EmptyDesc;
            using var freshFirst = exports.MakeLocal();
            using var freshSecond = exports.MakeLocal();

            var symbolInterface = typeof(SymbolConsumer.Scripts.entry.ISymbol);
            Console.WriteLine("idisp:" + typeof(IDisposable).IsAssignableFrom(symbolInterface));
            Console.WriteLine("noStringConv:" + (!symbolInterface.GetMethods().Any(m => m.Name is "op_Implicit" or "op_Explicit")));
            Console.WriteLine("readOnlyMeta:" + symbolInterface.GetProperties().All(p => p.CanRead && !p.CanWrite));

            Console.WriteLine($"meta.local:{local.Description}|{local.RegistryKey is null}|{local.WellKnownName is null}|{local.ToDisplayString()}");
            Console.WriteLine($"meta.undescribed:{undescribed.Description is null}|{undescribed.RegistryKey is null}|{undescribed.WellKnownName is null}|{undescribed.ToDisplayString()}");
            Console.WriteLine($"meta.empty:{emptyDesc.Description == ""}|{emptyDesc.ToDisplayString()}");

            Console.WriteLine($"ref:{ReferenceEquals(local, alias)}|{ReferenceEquals(local, exports.GetLocal())}|{!ReferenceEquals(local, otherLocal)}|{!ReferenceEquals(freshFirst, freshSecond)}");
            Console.WriteLine($"js:{exports.IsLocal(local)}|{exports.IsLocal(alias)}|{exports.IsLocal(otherLocal)}|{exports.AreSame(local, alias)}|{exports.AreSame(local, otherLocal)}|{exports.AreSame(freshFirst, freshSecond)}");
            Console.WriteLine("desc.local:" + exports.DescribeSymbol(local));
            Console.WriteLine("desc.other:" + exports.DescribeSymbol(otherLocal));
            Console.WriteLine("desc.undesc:" + exports.DescribeSymbol(undescribed));

            var echoed = exports.Echo(local);
            Console.WriteLine($"echo:jsSame={exports.IsLocal(echoed)}|refEcho={ReferenceEquals(echoed, exports.Echo(alias))}");
            """,
            run: true);

        AssertConsumerOutput(
            result,
            "idisp:True",
            "noStringConv:True",
            "readOnlyMeta:True",
            "meta.local:local|True|True|Symbol(local)",
            "meta.undescribed:True|True|True|Symbol()",
            "meta.empty:True|Symbol()",
            "ref:True|True|True|True",
            "js:True|True|False|True|False|False",
            "desc.local:symbol:true:false:false:local:true",
            "desc.other:symbol:false:true:false:local:true",
            "desc.undesc:symbol:false:false:true:undefined:true",
            "echo:jsSame=True|refEcho=True");

        using var directSymbol = new GeneratedAssemblyConsumerHarness(
            "module.exports = Symbol('direct');",
            "DirectSymbolConsumer");
        var directResult = directSymbol.Build(
            """
            using var exports = DirectSymbolConsumer.Import();
            using var symbol = exports.Value;
            Console.WriteLine($"{symbol.Description}|{symbol.RegistryKey is null}|{symbol.WellKnownName is null}|{symbol.ToDisplayString()}");
            """,
            run: true);
        AssertConsumerOutput(directResult, "direct|True|True|Symbol(direct)");

        using var esmSymbol = new GeneratedAssemblyConsumerHarness(
            "export default Symbol('esm-default');",
            "EsmSymbolConsumer");
        var esmResult = esmSymbol.Build(
            """
            using var exports = EsmSymbolConsumer.Import();
            using var symbol = exports.Default;
            Console.WriteLine($"{symbol.Description}|{symbol.RegistryKey is null}|{symbol.WellKnownName is null}|{symbol.ToDisplayString()}");
            """,
            run: true);
        AssertConsumerOutput(esmResult, "esm-default|True|True|Symbol(esm-default)");
    }

    private static void AssertConsumerOutput(GeneratedAssemblyConsumerResult result, params string[] expected)
    {
        Assert.True(result.BuildExitCode == 0, result.BuildDiagnostics);
        Assert.True(result.RunExitCode == 0, $"{result.RunStandardOutput}\n{result.RunStandardError}");
        Assert.Equal(expected, result.RunStandardOutput.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'));
    }
}
