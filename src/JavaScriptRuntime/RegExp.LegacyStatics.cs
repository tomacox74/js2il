using System.Globalization;
using System.Text.RegularExpressions;

namespace JavaScriptRuntime;

public sealed partial class RegExp
{
    private const int LegacyCaptureLimit = 9;
    private const int LegacyInput = 0;
    private const int LegacyMatch = 1;
    private const int LegacyLastParen = 2;
    private const int LegacyLeft = 3;
    private const int LegacyRight = 4;
    private const int LegacyFirstCapture = 5;

    private static LegacyMatchState GetLegacyMatchState(RuntimeIntrinsics realm)
        => realm.GetOrCreate(RuntimeIntrinsicSlot.RegExpLegacyMatchState, static () => new LegacyMatchState());

    private static void ConfigureLegacyStaticProperties(object constructorValue)
    {
        var state = GetLegacyMatchState(RuntimeIntrinsics.Current);
        var constructor = BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(constructorValue);

        void CheckReceiver(object? receiver)
        {
            if (receiver is null || !ReferenceEquals(BuiltinDelegateFunctionAdapter.NormalizeJavaScriptObject(receiver), constructor))
            {
                throw new TypeError("RegExp legacy static property requires its own realm's RegExp constructor");
            }
        }

        void DefineLegacyAccessor(string name, int slot)
        {
            BuiltinFunction0 getter = receiver =>
            {
                CheckReceiver(receiver);
                return state.Get(slot);
            };
            Function.InitializeFunctionInstance(getter, 0d, "get " + name, requiresInvocationContext: false);
            Function.MarkUndefinedPrototype(getter);
            BuiltinFunction1? setter = null;
            if (slot == LegacyInput)
            {
                setter = (receiver, value) =>
                {
                    CheckReceiver(receiver);
                    state.Input = DotNet2JSConversions.ToStringRejectingSymbols(value);
                    return null;
                };
                Function.InitializeFunctionInstance(setter, 1d, "set " + name, requiresInvocationContext: false);
                Function.MarkUndefinedPrototype(setter);
            }
            PropertyDescriptorStore.DefineOrUpdate(constructor, name, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Accessor,
                Configurable = true,
                Get = getter,
                Set = setter
            });
        }

        DefineLegacyAccessor("input", LegacyInput);
        DefineLegacyAccessor("$_", LegacyInput);
        DefineLegacyAccessor("lastMatch", LegacyMatch);
        DefineLegacyAccessor("$&", LegacyMatch);
        DefineLegacyAccessor("lastParen", LegacyLastParen);
        DefineLegacyAccessor("$+", LegacyLastParen);
        DefineLegacyAccessor("leftContext", LegacyLeft);
        DefineLegacyAccessor("$`", LegacyLeft);
        DefineLegacyAccessor("rightContext", LegacyRight);
        DefineLegacyAccessor("$'", LegacyRight);
        for (var index = 0; index < LegacyCaptureLimit; index++)
        {
            DefineLegacyAccessor("$" + (index + 1).ToString(CultureInfo.InvariantCulture), LegacyFirstCapture + index);
        }
    }

    internal bool HasCaptures => _captureCount != 0;

    internal void RecordLegacyMatch(string input, int index, int length, Match? captures = null)
    {
        if (!ReferenceEquals(_creatingRealm, RuntimeIntrinsics.Current))
        {
            return;
        }
        var state = GetLegacyMatchState(_creatingRealm);
        if (!_legacyFeaturesEnabled)
        {
            state.Invalidate();
            return;
        }
        state.SetMatch(input, index, length);
        if (captures is null)
        {
            return;
        }
        for (var i = 1; i <= global::System.Math.Min(_captureCount, LegacyCaptureLimit); i++)
        {
            if (IsCaptureParticipating(captures, i))
            {
                state.Captures[i - 1] = captures.Groups[i].Value;
            }
        }
        if (_captureCount != 0 && IsCaptureParticipating(captures, _captureCount))
        {
            state.LastParen = _captureCount <= LegacyCaptureLimit
                ? state.Captures[_captureCount - 1]!
                : captures.Groups[_captureCount].Value;
        }
    }

    private sealed class LegacyMatchState
    {
        private string? _matchInput = string.Empty;
        private int _start;
        private int _end;
        internal string? Input = string.Empty;
        internal string LastParen = string.Empty;
        internal string?[] Captures { get; } = new string?[LegacyCaptureLimit];

        internal void SetMatch(string input, int start, int length)
        {
            _matchInput = Input = input;
            _start = start;
            _end = start + length;
            LastParen = string.Empty;
            System.Array.Clear(Captures);
        }

        internal void Invalidate()
        {
            _matchInput = Input = null;
            LastParen = string.Empty;
            System.Array.Clear(Captures);
        }

        internal string Get(int slot)
        {
            if (slot == LegacyInput)
            {
                return Input ?? throw new TypeError("RegExp legacy match state is unavailable");
            }
            var input = _matchInput ?? throw new TypeError("RegExp legacy match state is unavailable");
            return slot switch
            {
                LegacyMatch => input[_start.._end],
                LegacyLastParen => LastParen,
                LegacyLeft => input[.._start],
                LegacyRight => input[_end..],
                _ => Captures[slot - LegacyFirstCapture] ?? string.Empty
            };
        }
    }
}
