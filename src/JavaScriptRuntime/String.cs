using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace JavaScriptRuntime
{
    /// <summary>
    /// JavaScript String intrinsic helpers used by the IL generator.
    /// Focused, minimal surface to support common patterns during compilation.
    /// </summary>
    [IntrinsicObject("String")]
    public static class String
    {
        internal const string StringDataPropertyName = "[[StringData]]";
        private const int MaxRepeatResultLength = 50_000_000;
        private static readonly string IteratorSymbolPropertyKey = Symbol.iterator.DebugId;
        private static readonly string ToStringTagSymbolPropertyKey = Symbol.toStringTag.DebugId;
        private static readonly string[] Latin1CharStrings = CreateLatin1CharStrings();
        private const int SubstringCacheSize = 32;
        private const int MaxCachedSubstringLength = 262_144;
        [ThreadStatic]
        private static SubstringCacheEntry[]? substringCache;
        [ThreadStatic]
        private static int substringCacheNextIndex;
        /// <summary>Realm-owned <c>String.prototype</c> intrinsic (issue #1824).</summary>
        internal static JsObject Prototype
            => GetPrototype(RuntimeIntrinsics.Current);

        internal static JsObject GetPrototype(RuntimeIntrinsics intrinsics)
            => intrinsics.GetOrCreate(
                RuntimeIntrinsicSlot.StringPrototype,
                static () => new JsObject(),
                static prototype => InitializePrototype(prototype));
        /// <summary>Realm-owned <c>String Iterator prototype</c> intrinsic (issue #1824).</summary>
        internal static JsObject StringIteratorPrototype
            => RuntimeIntrinsics.Current.GetOrCreate(
                RuntimeIntrinsicSlot.StringIteratorPrototype,
                static () => new JsObject(),
                static prototype => InitializeStringIteratorPrototype(prototype));

        private readonly struct SubstringCacheEntry
        {
            public SubstringCacheEntry(string input, int start, int count, string result)
            {
                Input = input;
                Start = start;
                Count = count;
                Result = result;
            }

            public string? Input { get; }
            public int Start { get; }
            public int Count { get; }
            public string? Result { get; }
        }

        private static void InitializePrototype(JsObject prototype)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();


            DefinePrototypeMethod(prototype, "anchor", (BuiltinFunction1)(static (receiver, name) => CreateHtml(receiver, "a", "name", name)), 1);
            DefinePrototypeMethod(prototype, "at", (BuiltinFunction1)PrototypeAt, 1);
            DefinePrototypeMethod(prototype, "big", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "big")), 0);
            DefinePrototypeMethod(prototype, "blink", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "blink")), 0);
            DefinePrototypeMethod(prototype, "bold", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "b")), 0);
            DefinePrototypeMethod(prototype, "charAt", (BuiltinFunction1)PrototypeCharAt, 1);
            DefinePrototypeMethod(prototype, "charCodeAt", (BuiltinFunction1)PrototypeCharCodeAt, 1);
            DefinePrototypeMethod(prototype, "codePointAt", (BuiltinFunction1)PrototypeCodePointAt, 1);
            DefinePrototypeMethod(prototype, "concat", (BuiltinFunctionVariadic)PrototypeConcat, 1);
            DefinePrototypeMethod(prototype, "endsWith", (BuiltinFunction2)PrototypeEndsWith, 1);
            DefinePrototypeMethod(prototype, "fixed", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "tt")), 0);
            DefinePrototypeMethod(prototype, "fontcolor", (BuiltinFunction1)(static (receiver, color) => CreateHtml(receiver, "font", "color", color)), 1);
            DefinePrototypeMethod(prototype, "fontsize", (BuiltinFunction1)(static (receiver, size) => CreateHtml(receiver, "font", "size", size)), 1);
            DefinePrototypeMethod(prototype, "includes", (BuiltinFunction2)PrototypeIncludes, 1);
            DefinePrototypeMethod(prototype, "indexOf", (BuiltinFunction2)PrototypeIndexOf, 1);
            DefinePrototypeMethod(prototype, "isWellFormed", (BuiltinFunction0)PrototypeIsWellFormed, 0);
            DefinePrototypeMethod(prototype, "italics", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "i")), 0);
            DefinePrototypeMethod(prototype, "lastIndexOf", (BuiltinFunction2)PrototypeLastIndexOf, 1);
            DefinePrototypeMethod(prototype, "link", (BuiltinFunction1)(static (receiver, url) => CreateHtml(receiver, "a", "href", url)), 1);
            DefinePrototypeMethod(prototype, "localeCompare", (BuiltinFunction3)PrototypeLocaleCompare, 1);
            DefinePrototypeMethod(prototype, "match", (BuiltinFunction1)PrototypeMatch, 1);
            DefinePrototypeMethod(prototype, "matchAll", (BuiltinFunction1)PrototypeMatchAll, 1);
            DefinePrototypeMethod(prototype, "normalize", (BuiltinFunction1)PrototypeNormalize, 0);
            DefinePrototypeMethod(prototype, "padEnd", (BuiltinFunction2)PrototypePadEnd, 1);
            DefinePrototypeMethod(prototype, "padStart", (BuiltinFunction2)PrototypePadStart, 1);
            DefinePrototypeMethod(prototype, "repeat", (BuiltinFunction1)PrototypeRepeat, 1);
            DefinePrototypeMethod(prototype, "replace", (BuiltinFunction2)PrototypeReplace, 2);
            DefinePrototypeMethod(prototype, "replaceAll", (BuiltinFunction2)PrototypeReplaceAll, 2);
            DefinePrototypeMethod(prototype, "search", (BuiltinFunction1)PrototypeSearch, 1);
            DefinePrototypeMethod(prototype, "slice", (BuiltinFunction2)PrototypeSlice, 2);
            DefinePrototypeMethod(prototype, "small", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "small")), 0);
            DefinePrototypeMethod(prototype, "split", (BuiltinFunction2)PrototypeSplit, 2);
            DefinePrototypeMethod(prototype, "startsWith", (BuiltinFunction2)PrototypeStartsWith, 1);
            DefinePrototypeMethod(prototype, "strike", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "strike")), 0);
            DefinePrototypeMethod(prototype, "sub", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "sub")), 0);
            DefinePrototypeMethod(prototype, "substr", (BuiltinFunction2)PrototypeSubstr, 2);
            DefinePrototypeMethod(prototype, "substring", (BuiltinFunction2)PrototypeSubstring, 2);
            DefinePrototypeMethod(prototype, "sup", (BuiltinFunction0)(static receiver => CreateHtml(receiver, "sup")), 0);
            DefinePrototypeMethod(prototype, "toLowerCase", (BuiltinFunction0)PrototypeToLowerCase, 0);
            DefinePrototypeMethod(prototype, "toLocaleLowerCase", (BuiltinFunction0)PrototypeToLocaleLowerCase, 0);
            DefinePrototypeMethod(prototype, "toLocaleUpperCase", (BuiltinFunction0)PrototypeToLocaleUpperCase, 0);
            DefinePrototypeMethod(prototype, "toString", (BuiltinFunction0)PrototypeToString, 0);
            DefinePrototypeMethod(prototype, "toUpperCase", (BuiltinFunction0)PrototypeToUpperCase, 0);
            DefinePrototypeMethod(prototype, "toWellFormed", (BuiltinFunction0)PrototypeToWellFormed, 0);
            DefinePrototypeMethod(prototype, "trim", (BuiltinFunction0)PrototypeTrim, 0);
            DefinePrototypeMethod(prototype, "trimEnd", (BuiltinFunction0)PrototypeTrimEnd, 0);
            DefinePrototypeMethod(prototype, "trimStart", (BuiltinFunction0)PrototypeTrimStart, 0);
            DefinePrototypeAlias(prototype, "trimLeft", "trimStart");
            DefinePrototypeAlias(prototype, "trimRight", "trimEnd");
            DefinePrototypeMethod(prototype, "valueOf", (BuiltinFunction0)PrototypeValueOf, 0);
            DefinePrototypeMethod(prototype, IteratorSymbolPropertyKey, (BuiltinFunction0)PrototypeIterator, 0, "[Symbol.iterator]");
            PropertyDescriptorStore.DefineOrUpdate(prototype, StringDataPropertyName, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = true,
                Value = string.Empty
            });
            PropertyDescriptorStore.DefineOrUpdate(prototype, "length", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = false,
                Value = 0d
            });
        }

        private static void InitializeStringIteratorPrototype(JsObject prototype)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

            DefinePrototypeMethod(prototype, "next", (BuiltinFunction0)StringIteratorPrototypeNext, 0);
            DefinePrototypeMethod(prototype, IteratorSymbolPropertyKey, (BuiltinFunction0)StringIteratorPrototypeIterator, 0, "[Symbol.iterator]");
            PropertyDescriptorStore.DefineOrUpdate(prototype, ToStringTagSymbolPropertyKey, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = false,
                Value = "String Iterator"
            });
        }

        private static void DefinePrototypeMethod(object target, string key, object? value, double length, string? functionNameOverride = null)
        {
            value =
                BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                    value);
            if (value is BuiltinDelegateFunctionAdapter builtinFunction)
            {
                var functionName = functionNameOverride ?? (key.StartsWith("Symbol.", StringComparison.Ordinal)
                    ? $"[{key}]"
                    : key);
                JavaScriptRuntime.Function.InitializeFunctionInstance(
                    builtinFunction,
                    length,
                    functionName,
                    requiresInvocationContext:
                        !BuiltinFunctionDelegates.IsReceiverAware(
                            builtinFunction.Target));
                PropertyDescriptorStore.DefineOrUpdate(builtinFunction, "prototype", new JsPropertyDescriptor
                {
                    Kind = JsPropertyDescriptorKind.Data,
                    Enumerable = false,
                    Configurable = false,
                    Writable = false,
                    Value = null
                });
            }

            PropertyDescriptorStore.DefineOrUpdate(target, key, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = value
            });
        }

        private static void DefinePrototypeAlias(object target, string alias, string canonicalName)
        {
            if (!PropertyDescriptorStore.TryGetOwn(target, canonicalName, out var canonicalDescriptor))
            {
                throw new InvalidOperationException($"String.prototype.{canonicalName} is not initialized.");
            }

            PropertyDescriptorStore.DefineOrUpdate(target, alias, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = canonicalDescriptor.Value
            });
        }

        public static void ConfigureIntrinsicSurface(object stringConstructorValue)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
            JavaScriptRuntime.Function.MarkConstructible(
                stringConstructorValue);

            PrototypeChain.SetPrototype(Prototype, GlobalThis.ObjectPrototypeValue);
            PrototypeChain.SetPrototype(StringIteratorPrototype, Iterator.Prototype);
            PropertyDescriptorStore.DefineOrUpdate(stringConstructorValue, "prototype", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = false,
                Value = Prototype
            });
            DefinePrototypeMethod(stringConstructorValue, "fromCharCode", (BuiltinFunctionVariadic)ConstructorFromCharCode, 1);
            DefinePrototypeMethod(stringConstructorValue, "fromCodePoint", (BuiltinFunctionVariadic)ConstructorFromCodePoint, 1);
            DefinePrototypeMethod(stringConstructorValue, "raw", (BuiltinFunctionVariadic)ConstructorRaw, 1);
            PropertyDescriptorStore.DefineOrUpdate(Prototype, "constructor", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = stringConstructorValue
            });
        }

        internal static bool TryGetPrototypeProperty(object receiver, string propertyKey, out object? value)
        {
            value = null;

            if (!TryGetDescriptorValue(Prototype, propertyKey, receiver, out value))
            {
                return false;
            }

            return true;
        }

        private static string[] CreateLatin1CharStrings()
        {
            var chars = new string[256];
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = ((char)i).ToString();
            }

            return chars;
        }

        internal static string CharToStringFast(char ch)
        {
            return ch <= '\u00FF' ? Latin1CharStrings[ch] : ch.ToString();
        }

        private static string SubstringFast(string input, int start, int count)
        {
            if (count <= 0)
            {
                return string.Empty;
            }

            if (start == 0 && count == input.Length)
            {
                return input;
            }

            if (count == 1)
            {
                return CharToStringFast(input[start]);
            }

            if (count > MaxCachedSubstringLength)
            {
                return input.Substring(start, count);
            }

            var cache = substringCache ??= new SubstringCacheEntry[SubstringCacheSize];
            for (int i = 0; i < cache.Length; i++)
            {
                var entry = cache[i];
                if (entry.Result != null
                    && ReferenceEquals(entry.Input, input)
                    && entry.Start == start
                    && entry.Count == count)
                {
                    return entry.Result;
                }
            }

            var result = input.Substring(start, count);
            cache[substringCacheNextIndex] = new SubstringCacheEntry(input, start, count, result);
            substringCacheNextIndex = (substringCacheNextIndex + 1) & (SubstringCacheSize - 1);
            return result;
        }

        private static bool IsEcmaWhitespaceOrLineTerminator(char ch)
        {
            // ECMA-262 WhiteSpace + LineTerminator code points (BMP subset).
            // This is intentionally explicit to avoid differences with .NET's Unicode trimming.
            return ch switch
            {
                '\u0009' => true, // TAB
                '\u000A' => true, // LF
                '\u000B' => true, // VT
                '\u000C' => true, // FF
                '\u000D' => true, // CR
                '\u0020' => true, // SPACE
                '\u00A0' => true, // NO-BREAK SPACE
                '\u1680' => true, // OGHAM SPACE MARK
                '\u2000' => true, // EN QUAD
                '\u2001' => true, // EM QUAD
                '\u2002' => true, // EN SPACE
                '\u2003' => true, // EM SPACE
                '\u2004' => true, // THREE-PER-EM SPACE
                '\u2005' => true, // FOUR-PER-EM SPACE
                '\u2006' => true, // SIX-PER-EM SPACE
                '\u2007' => true, // FIGURE SPACE
                '\u2008' => true, // PUNCTUATION SPACE
                '\u2009' => true, // THIN SPACE
                '\u200A' => true, // HAIR SPACE
                '\u2028' => true, // LINE SEPARATOR
                '\u2029' => true, // PARAGRAPH SEPARATOR
                '\u202F' => true, // NARROW NO-BREAK SPACE
                '\u205F' => true, // MEDIUM MATHEMATICAL SPACE
                '\u3000' => true, // IDEOGRAPHIC SPACE
                '\uFEFF' => true, // ZERO WIDTH NO-BREAK SPACE (BOM)
                _ => false
            };
        }

        private static string TrimEcma(string? input)
        {
            var s = input ?? string.Empty;
            if (s.Length == 0)
            {
                return s;
            }

            int start = 0;
            int end = s.Length - 1;

            while (start <= end && IsEcmaWhitespaceOrLineTerminator(s[start]))
            {
                start++;
            }

            while (end >= start && IsEcmaWhitespaceOrLineTerminator(s[end]))
            {
                end--;
            }

            if (start == 0 && end == s.Length - 1)
            {
                return s;
            }

            if (end < start)
            {
                return string.Empty;
            }

            return s.Substring(start, end - start + 1);
        }

        private static string TrimStartEcma(string? input)
        {
            var s = input ?? string.Empty;
            if (s.Length == 0)
            {
                return s;
            }

            int start = 0;
            while (start < s.Length && IsEcmaWhitespaceOrLineTerminator(s[start]))
            {
                start++;
            }

            if (start == 0)
            {
                return s;
            }

            return start >= s.Length ? string.Empty : s.Substring(start, s.Length - start);
        }

        private static string TrimEndEcma(string? input)
        {
            var s = input ?? string.Empty;
            if (s.Length == 0)
            {
                return s;
            }

            int end = s.Length - 1;
            while (end >= 0 && IsEcmaWhitespaceOrLineTerminator(s[end]))
            {
                end--;
            }

            if (end == s.Length - 1)
            {
                return s;
            }

            return end < 0 ? string.Empty : s.Substring(0, end + 1);
        }

        private static object? GetArg(object?[]? args, int index)
        {
            return args != null && index < args.Length ? args[index] : null;
        }

        private static string ThisStringValue(object? value)
        {
            return value switch
            {
                null => throw new TypeError("String.prototype method called on null or undefined"),
                JsNull => throw new TypeError("String.prototype method called on null or undefined"),
                string s => s,
                char[] chars => new string(chars),
                StringBuilder builder => builder.ToString(),
                _ when value is not null && value.GetType().IsValueType => DotNet2JSConversions.ToString(value),
                _ when Number.TryGetWrappedNumberValue(value, out var wrappedNumber) => DotNet2JSConversions.ToString(wrappedNumber),
                _ when value is not null
                    && PropertyDescriptorStore.TryGetOwn(value, StringDataPropertyName, out var descriptor)
                    && descriptor.Kind == JsPropertyDescriptorKind.Data
                    => DotNet2JSConversions.ToString(descriptor.Value),
                Symbol => throw new TypeError("Cannot convert a Symbol value to a string"),
                Type type when type == typeof(Math) => "[object Math]",
                _ when value is not null && TypeUtilities.TryCoerceObjectToPrimitive(value, "string", out var primitive)
                    => ThisStringValue(primitive),
                _ => throw new TypeError("Cannot convert object to primitive value")
            };
        }

        private static string ToSearchString(object? value)
        {
            if (value is Symbol)
            {
                throw new TypeError("Cannot convert a Symbol value to a string");
            }

            if (value is null or JsNull or string || value.GetType().IsValueType)
            {
                return DotNet2JSConversions.ToString(value);
            }

            if (!TypeUtilities.TryCoerceObjectToPrimitive(value, "string", out var primitive))
            {
                throw new TypeError("Cannot convert object to primitive value");
            }

            return ToSearchString(primitive);
        }

        internal static object Construct(object?[]? args, object? newTarget)
        {
            var value = args != null && args.Length > 0
                ? ToSearchString(args[0])
                : string.Empty;

            var wrapper = ObjectRuntime.CreateOrdinaryObject();
            object? prototype = Prototype;

            if (newTarget is not null and not JsNull)
            {
                var candidatePrototype = ObjectRuntime.GetItem(newTarget, "prototype");
                if (TypeUtilities.IsConstructorReturnOverride(candidatePrototype))
                {
                    prototype = candidatePrototype;
                }
                else
                {
                    prototype = GetPrototype(RuntimeIntrinsics.GetFunctionRealm(newTarget));
                }
            }

            PrototypeChain.SetPrototype(wrapper, prototype);
            PropertyDescriptorStore.DefineOrUpdate(wrapper, StringDataPropertyName, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = true,
                Value = value
            });
            PropertyDescriptorStore.DefineOrUpdate(wrapper, "length", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = false,
                Value = (double)value.Length
            });

            return wrapper;
        }

        private static double ToIntegerOrInfinity(object? value, double defaultValue)
        {
            if (value == null)
            {
                return defaultValue;
            }

            double number = TypeUtilities.ToNumber(value);

            if (double.IsNaN(number))
            {
                return 0d;
            }

            if (double.IsInfinity(number))
            {
                return number;
            }

            return global::System.Math.Truncate(number);
        }

        private static double ToNumberForStringIndex(object? value)
        {
            if (value is null)
            {
                return double.NaN;
            }

            if (value is string or JsNull || value.GetType().IsValueType)
            {
                return TypeUtilities.ToNumber(value);
            }

            if (!TypeUtilities.TryCoerceObjectToPrimitive(value, "number", out var primitive))
            {
                throw new TypeError("Cannot convert object to primitive value");
            }

            return TypeUtilities.ToNumber(primitive);
        }

        private static int ToLength(object? value, int defaultValue = 0)
        {
            var number = ToIntegerOrInfinity(value, defaultValue);
            if (double.IsNaN(number) || number <= 0)
            {
                return 0;
            }

            if (double.IsPositiveInfinity(number))
            {
                return int.MaxValue;
            }

            return number >= int.MaxValue ? int.MaxValue : (int)number;
        }

        private static bool TryGetDescriptorValue(object target, string propertyKey, object receiver, out object? value)
        {
            value = null;
            var lookup = PropertyDescriptorStore.GetOwnLookup(target, propertyKey, out var descriptor);
            if (lookup == PropertyDescriptorLookup.Deleted)
            {
                return false;
            }

            if (lookup != PropertyDescriptorLookup.Found)
            {
                if (target is IDictionary<string, object?> dict && dict.TryGetValue(propertyKey, out value))
                {
                    return true;
                }

                return false;
            }

            if (descriptor.Kind == JsPropertyDescriptorKind.Accessor)
            {
                if (descriptor.Get is null || descriptor.Get is JsNull)
                {
                    value = null;
                    return true;
                }

                if (!CallableOperations.IsCallable(descriptor.Get))
                {
                    throw new TypeError("Property accessor is not a function");
                }

                value = CallableOperations.Call0(
                    descriptor.Get,
                    receiver);
                return true;
            }

            value = descriptor.Value;
            return true;
        }

        private static string BuildPadding(string fillString, int totalCount)
        {
            if (totalCount <= 0 || fillString.Length == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder(totalCount);
            while (builder.Length < totalCount)
            {
                var remaining = totalCount - builder.Length;
                if (fillString.Length <= remaining)
                {
                    builder.Append(fillString);
                }
                else
                {
                    builder.Append(fillString, 0, remaining);
                }
            }

            return builder.ToString();
        }

        private static object? PrototypeAt(object? thisArgument, object? index)
            => At(ThisStringValue(thisArgument), index);

        private static object? PrototypeCharAt(object? thisArgument, object? index)
            => CharAt(ThisStringValue(thisArgument), index);

        private static object? PrototypeCharCodeAt(object? thisArgument, object? index)
            => CharCodeAt(ThisStringValue(thisArgument), index);

        private static object? PrototypeCodePointAt(object? thisArgument, object? index)
            => CodePointAt(ThisStringValue(thisArgument), index);

        private static object? PrototypeConcat(object? thisArgument, in JsCallArguments arguments)
        {
            var builder = new StringBuilder(ThisStringValue(thisArgument));
            for (var index = 0; index < arguments.Count; index++)
            {
                var argument = arguments.GetArgument(index);
                if (argument is Symbol)
                {
                    throw new TypeError("Cannot convert a Symbol value to a string");
                }

                builder.Append(DotNet2JSConversions.ToString(argument));
            }

            return builder.ToString();
        }

        private static object? PrototypeEndsWith(object? thisArgument, object? searchString, object? endPosition)
            => EndsWith(ThisStringValue(thisArgument), searchString, endPosition);

        private static object? PrototypeIncludes(object? thisArgument, object? searchString, object? position)
            => IncludesDynamic(ThisStringValue(thisArgument), searchString, position);

        private static object? PrototypeIndexOf(object? thisArgument, object? searchString, object? position)
            => IndexOfDynamic(ThisStringValue(thisArgument), searchString, position);

        private static object? PrototypeIsWellFormed(object? thisArgument)
            => IsWellFormed(ThisStringValue(thisArgument));

        private static object? PrototypeIterator(object? thisArgument)
            => CreateIterator(ThisStringValue(thisArgument));

        private static object? PrototypeLastIndexOf(object? thisArgument, object? searchString, object? position)
            => LastIndexOfDynamic(ThisStringValue(thisArgument), searchString, position);

        private static object? PrototypeLocaleCompare(
            object? thisArgument,
            object? compareString,
            object? locales,
            object? options)
            => LocaleCompare(
                ThisStringValue(thisArgument),
                DotNet2JSConversions.ToString(compareString),
                locales,
                options);

        private static object? PrototypeMatch(object? thisArgument, object? regexp)
            => Match(ThisStringValue(thisArgument), regexp);

        private static object? PrototypeMatchAll(object? thisArgument, object? regexp)
            => MatchAll(ThisStringValue(thisArgument), regexp);

        private static object? PrototypeNormalize(object? thisArgument, object? form)
            => Normalize(ThisStringValue(thisArgument), form);

        private static object? PrototypePadEnd(object? thisArgument, object? maxLength, object? fillString)
            => PadEnd(ThisStringValue(thisArgument), maxLength, fillString);

        private static object? PrototypePadStart(object? thisArgument, object? maxLength, object? fillString)
            => PadStart(ThisStringValue(thisArgument), maxLength, fillString);

        private static object? PrototypeRepeat(object? thisArgument, object? count)
            => Repeat(ThisStringValue(thisArgument), count);

        private static object? PrototypeReplace(object? thisArgument, object? searchValue, object? replaceValue)
            => Replace(ThisStringValue(thisArgument), searchValue, replaceValue);

        private static object? PrototypeReplaceAll(object? thisArgument, object? searchValue, object? replaceValue)
            => ReplaceAll(thisArgument, searchValue, replaceValue);

        private static object? PrototypeSearch(object? thisArgument, object? regexp)
            => Search(ThisStringValue(thisArgument), regexp);

        private static object? PrototypeSlice(object? thisArgument, object? start, object? end)
            => Slice(ThisStringValue(thisArgument), start, end);

        private static object? PrototypeSplit(object? thisArgument, object? separator, object? limit)
        {
            // Steps 1-2: RequireObjectCoercible(this) happens before any separator handling,
            // and — critically — before ToString(this). A custom @@split method (or the
            // built-in RegExp.prototype[@@split]) must receive the *raw*, unconverted this
            // value, so this value must not be stringified until after the @@split dispatch
            // below has been ruled out.
            RequireObjectCoercible(thisArgument);

            if (TryInvokeWellKnownSymbol(separator, Symbol.split, thisArgument!, limit, out var symbolResult))
            {
                return symbolResult;
            }

            var input = ToSearchString(thisArgument);
            return Split(input, separator, limit);
        }

        private static object? PrototypeStartsWith(object? thisArgument, object? searchString, object? position)
            => StartsWith(ThisStringValue(thisArgument), searchString, position);

        private static object? PrototypeSubstr(object? thisArgument, object? start, object? length)
            => Substr(ThisStringValue(thisArgument), start, length);

        private static object? PrototypeSubstring(object? thisArgument, object? start, object? end)
            => Substring(ThisStringValue(thisArgument), start, end);

        private static object? PrototypeToLowerCase(object? thisArgument)
            => ToLowerCase(ThisStringValue(thisArgument));

        private static object? PrototypeToLocaleLowerCase(object? thisArgument)
            => ToLocaleLowerCase(ThisStringValue(thisArgument));

        private static object? PrototypeToLocaleUpperCase(object? thisArgument)
            => ToLocaleUpperCase(ThisStringValue(thisArgument));

        private static object? PrototypeToString(object? thisArgument)
            => ThisStringPrimitiveValue(thisArgument);

        private static object? PrototypeToUpperCase(object? thisArgument)
            => ToUpperCase(ThisStringValue(thisArgument));

        private static object? PrototypeToWellFormed(object? thisArgument)
            => ToWellFormed(ThisStringValue(thisArgument));

        private static object? PrototypeTrim(object? thisArgument)
            => Trim(ThisStringValue(thisArgument));

        private static object? PrototypeTrimEnd(object? thisArgument)
            => TrimEnd(ThisStringValue(thisArgument));

        private static object? PrototypeTrimStart(object? thisArgument)
            => TrimStart(ThisStringValue(thisArgument));

        private static string CreateHtml(object? receiver, string tag, string attribute = "", object? value = null)
        {
            RequireObjectCoercible(receiver);
            var content = DotNet2JSConversions.ToStringRejectingSymbols(receiver);
            if (attribute.Length == 0)
            {
                return $"<{tag}>{content}</{tag}>";
            }

            var attributeValue = DotNet2JSConversions.ToStringRejectingSymbols(value).Replace("\"", "&quot;", StringComparison.Ordinal);
            return $"<{tag} {attribute}=\"{attributeValue}\">{content}</{tag}>";
        }

        private static object? PrototypeValueOf(object? thisArgument)
            => ThisStringPrimitiveValue(thisArgument);

        private static string ThisStringPrimitiveValue(object? value)
        {
            if (value is string text)
            {
                return text;
            }
            if (value is not null
                && PropertyDescriptorStore.TryGetOwn(value, StringDataPropertyName, out var descriptor)
                && descriptor.Kind == JsPropertyDescriptorKind.Data
                && descriptor.Value is string wrapped)
            {
                return wrapped;
            }
            throw new TypeError("String.prototype method called on incompatible receiver");
        }

        private static object? ConstructorFromCharCode(object? thisArgument, in JsCallArguments arguments)
            => FromCharCode(arguments.ToArray());

        private static object? ConstructorFromCodePoint(object? thisArgument, in JsCallArguments arguments)
            => FromCodePoint(arguments.ToArray());

        private static object? ConstructorRaw(object? thisArgument, in JsCallArguments arguments)
            => Raw(arguments.ToArray());

        private static object? StringIteratorPrototypeIterator(object? thisArgument)
            => thisArgument;

        private static object? StringIteratorPrototypeNext(object? thisArgument)
        {
            var iterator = thisArgument as PublicStringIterator
                ?? throw new TypeError("String Iterator.prototype.next called on incompatible receiver");
            return iterator.next();
        }

        /// <summary>
        /// Implements String.prototype.substring(start[, end]).
        /// Semantics (subset):
        ///  - start/end are coerced to numbers, NaN -> 0
        ///  - values are truncated toward zero
        ///  - negatives clamp to 0, values > length clamp to length
        ///  - if start > end, the arguments are swapped
        /// </summary>
        public static string Substring(string input, object? start)
        {
            return Substring(input, start, null);
        }

        public static string Normalize(string input, object? form)
        {
            var normalizedForm = form switch
            {
                null => "NFC",
                Symbol => throw new TypeError("Cannot convert a Symbol value to a string"),
                _ => DotNet2JSConversions.ToString(form)
            };

            var normalizationForm = normalizedForm switch
            {
                "NFC" => NormalizationForm.FormC,
                "NFD" => NormalizationForm.FormD,
                "NFKC" => NormalizationForm.FormKC,
                "NFKD" => NormalizationForm.FormKD,
                _ => throw new RangeError("Invalid normalization form")
            };

            return input.Normalize(normalizationForm);
        }

        public static string Concat(string input, params object?[] args)
        {
            var builder = new StringBuilder(input);
            foreach (var argument in args)
            {
                if (argument is Symbol)
                {
                    throw new TypeError("Cannot convert a Symbol value to a string");
                }

                builder.Append(DotNet2JSConversions.ToString(argument));
            }

            return builder.ToString();
        }

        public static string Substring(string input, object? start, object? end)
        {
            return SubstringCore(input,
                start is null ? 0d : TypeUtilities.ToNumber(start),
                end is null ? null : TypeUtilities.ToNumber(end));
        }

        public static string Substring(string input, double start) => SubstringCore(input, start, null);

        public static string Substring(string input, double start, double end)
            => SubstringCore(input, start, end);

        public static string Substring(string input, double start, object? end)
            => SubstringCore(input, start, end is null ? null : TypeUtilities.ToNumber(end));

        public static string Substring(string input, object? start, double end)
            => SubstringCore(input, start is null ? 0d : TypeUtilities.ToNumber(start), end);

        private static string SubstringCore(string input, double start, double? end)
        {
            input ??= string.Empty;
            int len = input.Length;

            static int ToClampedIndex(double d, int length)
            {
                if (double.IsNaN(d)) d = 0d;
                if (double.IsNegativeInfinity(d)) d = 0d;
                if (double.IsPositiveInfinity(d)) d = length;

                d = global::System.Math.Truncate(d);

                if (d < 0) d = 0;
                if (d > length) d = length;
                return (int)d;
            }

            int startIndex = ToClampedIndex(start, len);
            int endIndex = end is null ? len : ToClampedIndex(end.Value, len);

            if (startIndex > endIndex)
            {
                (startIndex, endIndex) = (endIndex, startIndex);
            }

            int count = endIndex - startIndex;
            if (count <= 0)
            {
                return string.Empty;
            }

            return SubstringFast(input, startIndex, count);
        }

        /// <summary>
        /// Implements String.prototype.substr(start[, length]).
        /// Notes:
        ///  - start is coerced to integer (NaN -> 0)
        ///  - if start is negative, it is treated as length+start (clamped to 0)
        ///  - length is coerced to integer; if omitted -> to end; if negative -> 0
        /// </summary>
        public static string Substr(string input, object? start)
        {
            return Substr(input, start, null);
        }

        public static string Substr(string input, object? start, object? length)
        {
            return SubstrCore(input, TypeUtilities.ToNumber(start),
                length is null ? null : TypeUtilities.ToNumber(length));
        }

        public static string Substr(string input, double start) => SubstrCore(input, start, null);

        public static string Substr(string input, double start, double length)
            => SubstrCore(input, start, length);

        public static string Substr(string input, double start, object? length)
            => SubstrCore(input, start, length is null ? null : TypeUtilities.ToNumber(length));

        public static string Substr(string input, object? start, double length)
            => SubstrCore(input, TypeUtilities.ToNumber(start), length);

        private static string SubstrCore(string input, double startNum, double? lengthNum)
        {
            input ??= string.Empty;
            int len = input.Length;
            var start = double.IsNaN(startNum) ? 0d : global::System.Math.Truncate(startNum);
            var startIndex = (int)(start < 0
                ? global::System.Math.Max(len + start, 0)
                : global::System.Math.Min(start, len));
            var maxCount = len - startIndex;
            var length = lengthNum ?? maxCount;
            var count = double.IsNaN(length)
                ? 0
                : (int)global::System.Math.Clamp(global::System.Math.Truncate(length), 0, maxCount);
            return count == 0 ? string.Empty : SubstringFast(input, startIndex, count);
        }

        /// <summary>
        /// Implements String.prototype.slice(start[, end]).
        /// </summary>
        public static string Slice(string input, object? start)
        {
            return Slice(input, start, null);
        }

        public static string Slice(string input, object? start, object? end)
        {
            return SliceCore(input,
                start is null ? 0d : TypeUtilities.ToNumber(start),
                end is null ? null : TypeUtilities.ToNumber(end));
        }

        public static string Slice(string input, double start) => SliceCore(input, start, null);

        public static string Slice(string input, double start, double end)
            => SliceCore(input, start, end);

        public static string Slice(string input, double start, object? end)
            => SliceCore(input, start, end is null ? null : TypeUtilities.ToNumber(end));

        public static string Slice(string input, object? start, double end)
            => SliceCore(input, start is null ? 0d : TypeUtilities.ToNumber(start), end);

        private static string SliceCore(string input, double start, double? end)
        {
            input ??= string.Empty;
            int len = input.Length;

            static int ToSliceIndex(double d, int length)
            {
                if (double.IsNaN(d) || double.IsNegativeInfinity(d)) d = 0;
                if (double.IsPositiveInfinity(d)) d = length;
                d = global::System.Math.Truncate(d);

                int i = (int)d;
                if (i < 0) i = length + i;
                if (i < 0) i = 0;
                if (i > length) i = length;
                return i;
            }

            int startIndex = ToSliceIndex(start, len);
            int endIndex = end is null ? len : ToSliceIndex(end.Value, len);
            if (endIndex < startIndex) return string.Empty;
            return SubstringFast(input, startIndex, endIndex - startIndex);
        }

        /// <summary>
        /// Implements String.prototype.indexOf(searchString[, position]).
        /// </summary>
        public static double IndexOf(string input, string searchString)
        {
            return IndexOfCore(input, searchString, null);
        }

        public static double IndexOf(string input, string searchString, object? position)
        {
            return IndexOfCore(input, searchString, position);
        }

        public static double IndexOfDynamic(string input, object? searchString, object? position)
        {
            return IndexOfCore(input, ToSearchString(searchString), position);
        }

        private static double IndexOfCore(string input, string searchString, object? position)
        {
            input ??= string.Empty;
            searchString ??= string.Empty;

            int startIndex = 0;
            if (position is not null)
            {
                double d = TypeUtilities.ToNumber(position);
                if (double.IsNaN(d) || double.IsNegativeInfinity(d)) d = 0;
                if (double.IsPositiveInfinity(d)) d = input.Length;
                d = global::System.Math.Truncate(d);
                startIndex = (int)d;
                if (startIndex < 0) startIndex = 0;
                if (startIndex > input.Length) startIndex = input.Length;
            }

            int idx = input.IndexOf(searchString, startIndex, StringComparison.Ordinal);
            return (double)idx;
        }

        /// <summary>
        /// Implements String.prototype.lastIndexOf(searchString[, position]).
        /// </summary>
        public static double LastIndexOf(string input, string searchString)
        {
            return LastIndexOfCore(input, searchString ?? "undefined", null);
        }

        public static double LastIndexOf(string input, string searchString, object? position)
        {
            return LastIndexOfCore(input, searchString ?? "undefined", position);
        }

        public static double LastIndexOfDynamic(string input, object? searchString, object? position)
        {
            return LastIndexOfCore(input, ToSearchString(searchString), position);
        }

        private static double LastIndexOfCore(string input, string searchString, object? position)
        {
            input ??= string.Empty;
            searchString ??= string.Empty;

            int len = input.Length;
            int startIndex = ToLastIndexPosition(position, len);

            if (searchString.Length == 0)
            {
                return (double)startIndex;
            }

            if (len == 0)
            {
                return -1;
            }

            int maxStart = len - searchString.Length;
            if (maxStart < 0)
            {
                return -1;
            }

            if (startIndex > maxStart)
            {
                startIndex = maxStart;
            }

            int searchLength = startIndex + searchString.Length;
            int idx = input.AsSpan(0, searchLength)
                .LastIndexOf(searchString.AsSpan(), StringComparison.Ordinal);
            return (double)idx;
        }

        private static int ToLastIndexPosition(object? value, int length)
        {
            if (value is null)
            {
                return length;
            }

            var position = TypeUtilities.ToNumber(value);
            if (double.IsNaN(position) || double.IsPositiveInfinity(position))
            {
                return length;
            }

            if (double.IsNegativeInfinity(position) || position <= 0d)
            {
                return 0;
            }

            return position >= length ? length : (int)global::System.Math.Truncate(position);
        }

        /// <summary>
        /// Implements String.prototype.trim().
        /// </summary>
        public static string Trim(string input)
        {
            return TrimEcma(input);
        }

        /// <summary>
        /// Implements String.prototype.trimStart()/trimLeft().
        /// </summary>
        public static string TrimStart(string input)
        {
            return TrimStartEcma(input);
        }

        public static string TrimLeft(string input)
        {
            return TrimStart(input);
        }

        /// <summary>
        /// Implements String.prototype.trimEnd()/trimRight().
        /// </summary>
        public static string TrimEnd(string input)
        {
            return TrimEndEcma(input);
        }

        public static string TrimRight(string input)
        {
            return TrimEnd(input);
        }

        /// <summary>
        /// Implements String.prototype.repeat(count).
        /// </summary>
        public static string Repeat(string input, object? count)
        {
            input ??= string.Empty;

            double d = TypeUtilities.ToNumber(count);

            if (double.IsNaN(d)) d = 0;
            if (double.IsInfinity(d) || d < 0)
            {
                throw new RangeError("Invalid count value");
            }

            d = global::System.Math.Truncate(d);
            int n = (int)d;
            if (n <= 0) return string.Empty;

            if (n == 1) return input;

            // Prevent pathological allocations.
            long totalLength = (long)input.Length * n;
            if (totalLength > MaxRepeatResultLength)
            {
                throw new RangeError("Invalid string length");
            }

            var sb = new StringBuilder((int)totalLength);
            for (int i = 0; i < n; i++)
            {
                sb.Append(input);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Implements String.prototype.match(regexp).
        /// Minimal semantics to support common libraries:
        ///  - If regexp is a RegExp with /g, returns an Array of matched substrings or null.
        ///  - Otherwise returns the result of RegExp.exec (Array with groups/index/input) or null.
        ///  - Non-RegExp values are coerced to string and treated as a RegExp pattern.
        /// </summary>
        public static object Match(string input)
        {
            return Match(input, null);
        }

        public static object Match(string input, object? regexp)
        {
            input ??= string.Empty;

            if (TryInvokeWellKnownSymbol(regexp, Symbol.match, input, out var symbolResult))
            {
                return symbolResult!;
            }

            var re = regexp as JavaScriptRuntime.RegExp
                ?? new JavaScriptRuntime.RegExp(regexp);

            if (TryInvokeWellKnownSymbol(re, Symbol.match, input, out symbolResult))
            {
                return symbolResult!;
            }

            throw new TypeError("Symbol.match is not a function");
        }

        /// <summary>
        /// Implements String.prototype.search(regexp).
        /// When a custom @@search override is present its return value is forwarded as-is.
        /// </summary>
        public static object Search(string input)
        {
            return Search(input, null);
        }

        public static object Search(string input, object? regexp)
        {
            input ??= string.Empty;

            if (TryInvokeWellKnownSymbol(regexp, Symbol.search, input, out var symbolResult))
            {
                return symbolResult!;
            }

            var re = regexp as JavaScriptRuntime.RegExp
                ?? new JavaScriptRuntime.RegExp(regexp);

            if (TryInvokeWellKnownSymbol(re, Symbol.search, input, out symbolResult))
            {
                return symbolResult!;
            }

            return SearchWithRegExp(input, re);
        }

        public static object MatchAll(string input, object? regexp)
        {
            input ??= string.Empty;

            if (regexp is not null
                && regexp is not JsNull
                && RegExp.IsRegExp(regexp))
            {
                ValidateGlobalRegExp(regexp, "String.prototype.matchAll requires a global RegExp");
            }

            if (TryInvokeWellKnownSymbol(regexp, Symbol.matchAll, input, out var symbolResult))
            {
                return symbolResult!;
            }

            var matcher = new RegExp(regexp, "g");
            if (TryInvokeWellKnownSymbol(matcher, Symbol.matchAll, input, out symbolResult))
            {
                return symbolResult!;
            }

            throw new TypeError("Symbol.matchAll is not a function");
        }

        /// <summary>
        /// Implements String.prototype.charAt([index]).
        /// Returns a one-code-unit string, or the empty string when out of range.
        /// </summary>
        public static string CharAt(string input)
        {
            return CharAt(input, null);
        }

        /// <summary>
        /// Implements String.prototype.charAt(index).
        /// </summary>
        public static string CharAt(string input, object? index)
        {
            return CharAt(input, index == null ? 0d : ToNumberForStringIndex(index));
        }

        public static string CharAt(string input, double index)
        {
            input ??= string.Empty;
            var idx = index;

            if (double.IsNaN(idx))
            {
                idx = 0d;
            }
            else if (double.IsInfinity(idx))
            {
                return string.Empty;
            }

            idx = global::System.Math.Truncate(idx);
            if (idx < 0 || idx >= input.Length)
            {
                return string.Empty;
            }

            return CharToStringFast(input[(int)idx]);
        }

        public static StringBuilder CreateConcatBuilder(string initialValue)
        {
            initialValue ??= string.Empty;
            return new StringBuilder(initialValue, global::System.Math.Max(initialValue.Length + 16, 256));
        }

        public static void AppendConcatBuilder(StringBuilder builder, string value)
        {
            builder.Append(value);
        }

        public static string MaterializeConcatBuilder(StringBuilder builder)
        {
            return builder.ToString();
        }

        /// <summary>
        /// Compiler-internal accumulator for <c>+=</c> string concatenation on a non-captured local whose
        /// initial value is not statically a string (for example <c>var s = new String(); s += "a";</c>).
        /// The compiler materializes every JavaScript-visible read through
        /// <see cref="MaterializeConcatValue"/>, so this type is never observable from script.
        /// </summary>
        internal sealed class ConcatAccumulator
        {
            private readonly StringBuilder _builder;
            private string? _materialized;

            internal ConcatAccumulator(string seed)
            {
                _builder = CreateConcatBuilder(seed);
                _materialized = seed;
            }

            internal void Append(string value)
            {
                if (value.Length == 0)
                {
                    return;
                }

                _builder.Append(value);
                _materialized = null;
            }

            internal string Materialize()
            {
                return _materialized ??= _builder.ToString();
            }
        }

        /// <summary>
        /// Implements <c>local += value</c> for a compiler-managed concat local. The first append applies
        /// the full <c>+</c> operator to the current value (ToPrimitive on wrapper objects, TypeError on
        /// symbols) and seeds an accumulator; subsequent appends reuse the accumulator.
        /// </summary>
        public static object AppendConcatValue(object? current, string value)
        {
            if (current is ConcatAccumulator accumulator)
            {
                accumulator.Append(value);
                return accumulator;
            }

            var seed = (string)Operators.Add(current, value);
            return new ConcatAccumulator(seed);
        }

        /// <summary>
        /// Converts a compiler-managed concat local back to its JavaScript-visible value.
        /// </summary>
        public static object? MaterializeConcatValue(object? value)
        {
            return value is ConcatAccumulator accumulator ? accumulator.Materialize() : value;
        }

        /// <summary>
        /// Implements String.prototype.charCodeAt([index]).
        /// Returns a UTF-16 code unit as a number, or NaN when out of range.
        /// </summary>
        public static double CharCodeAt(string input)
        {
            return CharCodeAt(input, 0d);
        }

        /// <summary>
        /// Implements String.prototype.charCodeAt(index).
        /// </summary>
        public static double CharCodeAt(string input, object? index)
        {
            // JS default index is 0 when omitted/undefined/null.
            var idx = index == null ? 0d : ToNumberForStringIndex(index);
            return CharCodeAt(input, idx);
        }

        /// <summary>
        /// Implements String.prototype.charCodeAt(index) for call sites that already have an unboxed numeric index.
        /// </summary>
        public static double CharCodeAt(string input, double index)
        {
            input ??= string.Empty;

            if (double.IsNaN(index))
            {
                index = 0d;
            }
            else if (double.IsInfinity(index))
            {
                return double.NaN;
            }

            // ToIntegerOrInfinity truncates toward zero.
            var idx = global::System.Math.Truncate(index);

            if (idx < 0 || idx >= input.Length)
            {
                return double.NaN;
            }

            return (double)input[(int)idx];
        }

        public static double CharCodeAtAsNumber(object? receiver, double index)
        {
            if (receiver is string input)
            {
                return CharCodeAt(input, index);
            }

            return JavaScriptRuntime.TypeUtilities.ToNumber(
                JavaScriptRuntime.ObjectRuntime.CallMember1(receiver!, "charCodeAt", index));
        }

        public static double CharCodeAtAsNumber(object? receiver, object? index)
        {
            if (receiver is string input)
            {
                return CharCodeAt(input, index);
            }

            return JavaScriptRuntime.TypeUtilities.ToNumber(
                JavaScriptRuntime.ObjectRuntime.CallMember1(receiver!, "charCodeAt", index));
        }

        public static string ToLowerCase(string input)
        {
            input ??= string.Empty;
            return UnicodeCaseConversion.ToLower(
                input,
                global::System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string ToUpperCase(string input)
        {
            input ??= string.Empty;
            return UnicodeCaseConversion.ToUpper(
                input,
                global::System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string ToLocaleLowerCase(string input)
        {
            input ??= string.Empty;
            return UnicodeCaseConversion.ToLower(
                input,
                global::System.Globalization.CultureInfo.CurrentCulture);
        }

        public static string ToLocaleUpperCase(string input)
        {
            input ??= string.Empty;
            return UnicodeCaseConversion.ToUpper(
                input,
                global::System.Globalization.CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Implements String.fromCharCode(codeUnit).
        /// </summary>
        public static string FromCharCode(object? codeUnit)
        {
            return CharToStringFast(ToCharCodeUnit(codeUnit));
        }

        /// <summary>
        /// Implements String.fromCharCode(...codeUnits).
        /// </summary>
        public static string FromCharCode(object?[]? codeUnits)
        {
            if (codeUnits == null || codeUnits.Length == 0)
            {
                return string.Empty;
            }

            var chars = new char[codeUnits.Length];
            for (int i = 0; i < codeUnits.Length; i++)
            {
                chars[i] = ToCharCodeUnit(codeUnits[i]);
            }

            return new string(chars);
        }

        private static char ToCharCodeUnit(object? codeUnit)
            => (char)TypeUtilities.ToUint16(codeUnit);

        public static string FromCodePoint(object?[]? codePoints)
        {
            if (codePoints == null || codePoints.Length == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            foreach (var codePoint in codePoints)
            {
                builder.Append(CodePointToString(codePoint));
            }

            return builder.ToString();
        }

        public static string Raw(object?[]? arguments)
        {
            var template = GetArg(arguments, 0);
            if (template is null || template is JsNull)
            {
                throw new TypeError("Cannot convert undefined or null to object");
            }

            var cooked = ObjectRuntime.Construct(template);
            var rawValue = ObjectRuntime.GetItem(cooked, "raw");
            if (rawValue is null || rawValue is JsNull)
            {
                throw new TypeError("String.raw requires a template.raw property");
            }

            var raw = ObjectRuntime.Construct(rawValue);
            var length = ToIntegerOrInfinity(ObjectRuntime.GetItem(raw, "length"), 0d);
            var literalCount = (long)global::System.Math.Clamp(length, 0d, 9007199254740991d);
            if (literalCount == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            for (long i = 0; i < literalCount; i++)
            {
                builder.Append(ToSearchString(ObjectRuntime.GetItem(raw, (double)i)));
                if (i + 1 >= literalCount)
                {
                    break;
                }

                if (arguments != null && i + 1 < arguments.Length)
                {
                    builder.Append(ToSearchString(arguments[i + 1]));
                }
            }

            return builder.ToString();
        }

        public static object? At(string input, object? index)
        {
            input ??= string.Empty;

            var relativeIndex = ToIntegerOrInfinity(index, 0d);
            if (double.IsNegativeInfinity(relativeIndex))
            {
                return null;
            }

            var actualIndex = relativeIndex < 0 ? input.Length + (int)relativeIndex : (int)relativeIndex;
            if (actualIndex < 0 || actualIndex >= input.Length)
            {
                return null;
            }

            return CharToStringFast(input[actualIndex]);
        }

        public static object? CodePointAt(string input, object? index)
        {
            input ??= string.Empty;

            var position = ToIntegerOrInfinity(index, 0d);
            if (double.IsInfinity(position))
            {
                return null;
            }

            if (position < 0 || position >= input.Length)
            {
                return null;
            }

            int actualIndex = (int)position;
            char first = input[actualIndex];
            if (char.IsHighSurrogate(first)
                && actualIndex + 1 < input.Length
                && char.IsLowSurrogate(input[actualIndex + 1]))
            {
                return (double)char.ConvertToUtf32(first, input[actualIndex + 1]);
            }

            return (double)first;
        }

        /// <summary>
        /// Implements String.prototype.startsWith(searchString[, position]).
        /// </summary>
        public static bool StartsWith(string input, string searchString)
        {
            return StartsWithCore(input, searchString, null);
        }

        public static bool StartsWith(string input, string searchString, object? position)
        {
            return StartsWithCore(input, searchString, position);
        }

        public static bool StartsWith(string input, object? searchString, object? position = null)
        {
            if (RegExp.IsRegExp(searchString))
            {
                throw new TypeError("First argument to String.prototype.startsWith must not be a RegExp");
            }

            return StartsWithCore(input, ToSearchString(searchString), position);
        }

        private static bool StartsWithCore(string input, string search, object? position)
        {
            input ??= string.Empty;
            search ??= string.Empty;
            var relativePosition = ToIntegerOrInfinity(position, 0d);
            var pos = relativePosition <= 0d
                ? 0
                : relativePosition >= input.Length
                    ? input.Length
                    : (int)relativePosition;

            if (search.Length == 0)
            {
                return true; // empty string starts at any position (pos is clamped to length)
            }
            if (pos + search.Length > input.Length) return false;
            return input.AsSpan(pos).StartsWith(search.AsSpan(), StringComparison.Ordinal);
        }

        /// <summary>
        /// Implements a subset of String.prototype.replace when the pattern is a plain string.
        /// Only replaces the first occurrence, matching JS behavior for string patterns.
        /// When a custom @@replace override is present its return value is forwarded as-is.
        /// </summary>
        public static object Replace(string input, object? patternOrString, object? replacement)
        {
            input ??= string.Empty;

            if (patternOrString is not null
                && patternOrString is not JsNull
                && !TypeUtilities.IsPrimitive(patternOrString)
                && TryInvokeWellKnownSymbol(patternOrString, Symbol.replace, input, replacement, out var symbolResult))
            {
                return symbolResult!;
            }

            if (patternOrString is RegExp regExp)
            {
                return ReplaceWithRegExp(input, regExp, replacement);
            }

            var pattern = ToSearchString(patternOrString);
            var hasReplacementCallback = CallableOperations.IsCallable(replacement);
            var replacementText = !hasReplacementCallback
                ? ToSearchString(replacement)
                : null;
            if (pattern.Length == 0)
            {
                var startReplacement = hasReplacementCallback
                    ? InvokeStringReplaceCallback(replacement!, string.Empty, 0d, input)
                    : GetSubstitution(replacementText!, string.Empty, input, 0, null);
                return startReplacement + input;
            }

            var idx = input.IndexOf(pattern, StringComparison.Ordinal);
            if (idx < 0) return input;

            var repl = hasReplacementCallback
                ? InvokeStringReplaceCallback(replacement!, pattern, (double)idx, input)
                : GetSubstitution(replacementText!, pattern, input, idx, null);

            return input.Substring(0, idx) + repl + input.Substring(idx + pattern.Length);
        }

        private static string GetSubstitution(string replacement, string matched, string input, int position, Match? match)
        {
            if (replacement.IndexOf('$') < 0)
            {
                return replacement;
            }

            var result = new StringBuilder(replacement.Length);
            for (var i = 0; i < replacement.Length; i++)
            {
                if (replacement[i] != '$' || i + 1 >= replacement.Length)
                {
                    result.Append(replacement[i]);
                    continue;
                }

                var token = replacement[++i];
                switch (token)
                {
                    case '$': result.Append('$'); break;
                    case '&': result.Append(matched); break;
                    case '`': result.Append(input, 0, position); break;
                    case '\'': result.Append(input, position + matched.Length, input.Length - position - matched.Length); break;
                    default:
                        if (char.IsDigit(token) && match is not null)
                        {
                            var captureCount = match.Groups.Count - 1;
                            var digitCount = i + 1 < replacement.Length && char.IsDigit(replacement[i + 1]) ? 2 : 1;
                            var capture = token - '0';
                            if (digitCount == 2)
                            {
                                capture = capture * 10 + replacement[i + 1] - '0';
                                if (capture > captureCount)
                                {
                                    capture = token - '0';
                                    digitCount = 1;
                                }
                            }

                            if (capture is >= 1 && capture <= captureCount)
                            {
                                i += digitCount - 1;
                                result.Append(match.Groups[capture].Success ? match.Groups[capture].Value : string.Empty);
                                break;
                            }

                            result.Append('$').Append(token);
                            if (digitCount == 2)
                            {
                                result.Append(replacement[++i]);
                            }
                            break;
                        }

                        result.Append('$').Append(token);
                        break;
                }
            }

            return result.ToString();
        }

        private static string InvokeStringReplaceCallback(object callback, string matched, double position, string input)
        {
            var callbackResult = CallableOperations.Call3(
                callback,
                null,
                matched,
                position,
                input);
            return ToSearchString(callbackResult);
        }

        private static string InvokeRegExpReplaceCallback(object callback, Match match, string input)
        {
            var args = new object?[match.Groups.Count + 2];
            args[0] = match.Value;

            for (var i = 1; i < match.Groups.Count; i++)
            {
                var group = match.Groups[i];
                args[i] = group.Success ? group.Value : null;
            }

            args[match.Groups.Count] = (double)match.Index;
            args[match.Groups.Count + 1] = input;

            var callbackResult = CallableOperations.Call(callback, null, args);
            return ToSearchString(callbackResult);
        }

        /// <summary>
        /// Implements String.prototype.endsWith(searchString[, length]).
        /// If length is provided, the string is treated as if it were truncated to that length.
        /// Uses ordinal comparison.
        /// </summary>
        public static bool EndsWith(string input, string searchString)
        {
            return EndsWithCore(input, searchString, null);
        }

        public static bool EndsWith(string input, string searchString, object? length)
        {
            return EndsWithCore(input, searchString, length);
        }

        public static bool EndsWith(string input, object? searchString, object? length = null)
        {
            if (RegExp.IsRegExp(searchString))
            {
                throw new TypeError("First argument to String.prototype.endsWith must not be a RegExp");
            }

            return EndsWithCore(input, ToSearchString(searchString), length);
        }

        private static bool EndsWithCore(string input, string search, object? length)
        {
            input ??= string.Empty;
            search ??= string.Empty;
            var relativeLength = ToIntegerOrInfinity(length, input.Length);
            var len = relativeLength <= 0d
                ? 0
                : relativeLength >= input.Length
                    ? input.Length
                    : (int)relativeLength;

            if (search.Length == 0) return true;
            if (len < search.Length) return false;
            return input.AsSpan(0, len).EndsWith(search.AsSpan(), StringComparison.Ordinal);
        }

        public static bool Includes(string input, string searchString)
        {
            return IncludesCore(input, searchString, null);
        }

        public static bool Includes(string input, string searchString, object? position)
        {
            return IncludesCore(input, searchString, position);
        }

        public static bool IncludesDynamic(string input, object? searchString, object? position)
        {
            if (RegExp.IsRegExp(searchString))
            {
                throw new TypeError("First argument to String.prototype.includes must not be a RegExp");
            }

            return IncludesCore(input, ToSearchString(searchString), position);
        }

        private static bool IncludesCore(string input, string searchString, object? position)
        {
            input ??= string.Empty;
            searchString ??= string.Empty;
            var relativePosition = ToIntegerOrInfinity(position, 0d);
            var pos = relativePosition <= 0d
                ? 0
                : relativePosition >= input.Length
                    ? input.Length
                    : (int)relativePosition;

            if (searchString.Length == 0) return true;
            return input.IndexOf(searchString, pos, StringComparison.Ordinal) >= 0;
        }

        public static bool IsWellFormed(string input)
        {
            input ??= string.Empty;
            for (int i = 0; i < input.Length; i++)
            {
                var ch = input[i];
                if (char.IsHighSurrogate(ch))
                {
                    if (i + 1 >= input.Length || !char.IsLowSurrogate(input[i + 1]))
                    {
                        return false;
                    }

                    i++;
                    continue;
                }

                if (char.IsLowSurrogate(ch))
                {
                    return false;
                }
            }

            return true;
        }

        public static string ToWellFormed(string input)
        {
            input ??= string.Empty;
            if (input.Length == 0)
            {
                return input;
            }

            StringBuilder? builder = null;
            for (int i = 0; i < input.Length; i++)
            {
                var ch = input[i];
                if (char.IsHighSurrogate(ch))
                {
                    if (i + 1 < input.Length && char.IsLowSurrogate(input[i + 1]))
                    {
                        builder?.Append(ch).Append(input[i + 1]);
                        i++;
                        continue;
                    }

                    builder ??= new StringBuilder(input.Length);
                    if (i > 0 && builder.Length == 0)
                    {
                        builder.Append(input, 0, i);
                    }

                    builder.Append('\uFFFD');
                    continue;
                }

                if (char.IsLowSurrogate(ch))
                {
                    builder ??= new StringBuilder(input.Length);
                    if (i > 0 && builder.Length == 0)
                    {
                        builder.Append(input, 0, i);
                    }

                    builder.Append('\uFFFD');
                    continue;
                }

                builder?.Append(ch);
            }

            return builder?.ToString() ?? input;
        }

        public static string PadEnd(string input, object? maxLength, object? fillString)
        {
            return Pad(input, maxLength, fillString, padStart: false);
        }

        public static string PadStart(string input, object? maxLength, object? fillString)
        {
            return Pad(input, maxLength, fillString, padStart: true);
        }

        /// <summary>
        /// Implements a subset of String.prototype.replace when the pattern is a regular expression literal
        /// and the replacement is a string. Supports global and ignoreCase flags.
        /// </summary>
        public static string Replace(string input, string pattern, string replacement, bool global, bool ignoreCase)
        {
            if (input == null) return string.Empty;
            var options = RegexOptions.CultureInvariant;
            if (ignoreCase) options |= RegexOptions.IgnoreCase;

            Regex re;
            try
            {
                re = new Regex(pattern, options);
            }
            catch (RegexParseException)
            {
                // Pattern is not a valid regex, treat as literal string (fallback to simple replace)
                // This handles cases like string.replace('\\', '/') where the pattern is a plain string
                var escapedPattern = Regex.Escape(pattern);
                re = new Regex(escapedPattern, options);
            }
            
            if (global)
            {
                return re.Replace(input, replacement);
            }
            else
            {
                // Replace only the first occurrence
                return re.Replace(input, replacement, 1);
            }
        }

        public static object ReplaceAll(string input, object? searchValue, object? replaceValue)
        {
            return ReplaceAll((object?)input, searchValue, replaceValue);
        }

        public static object ReplaceAll(object? receiver, object? searchValue, object? replaceValue)
        {
            RequireObjectCoercible(receiver);

            if (searchValue is not null
                && searchValue is not JsNull)
            {
                if (RegExp.IsRegExp(searchValue))
                {
                    ValidateGlobalRegExp(
                        searchValue,
                        "String.prototype.replaceAll called with a non-global RegExp argument");
                }

                if (TryInvokeWellKnownSymbol(searchValue, Symbol.replace, receiver!, replaceValue, out var symbolResult))
                {
                    return symbolResult!;
                }
            }

            var input = ToSearchString(receiver);
            return ReplaceAllLiteral(input, searchValue, replaceValue);
        }

        private static object ReplaceAllLiteral(string input, object? searchValue, object? replaceValue)
        {
            var pattern = ToSearchString(searchValue);
            if (CallableOperations.IsCallable(replaceValue))
            {
                if (pattern.Length == 0)
                {
                    return ReplaceEmptyPattern(
                        input,
                        index => InvokeStringReplaceCallback(replaceValue!, string.Empty, index, input));
                }

                return ReplaceLiteralWithCallback(
                    input,
                    pattern,
                    global: true,
                    (match, index) => InvokeStringReplaceCallback(replaceValue!, match, index, input));
            }

            var replacementText = ToSearchString(replaceValue);
            if (pattern.Length == 0)
            {
                return ReplaceEmptyPattern(input, index => GetSubstitution(replacementText, string.Empty, input, index, null));
            }

            if (replacementText.IndexOf('$') < 0)
            {
                return input.Replace(pattern, replacementText, StringComparison.Ordinal);
            }

            return ReplaceLiteralWithCallback(input, pattern, global: true,
                (match, index) => GetSubstitution(replacementText, match, input, index, null));
        }

        private static void RequireObjectCoercible(object? value)
        {
            if (value is null or JsNull)
            {
                throw new TypeError("String.prototype method called on null or undefined");
            }
        }

        private static void ValidateGlobalRegExp(object value, string errorMessage)
        {
            var flags = ObjectRuntime.GetItem(value, "flags");
            RequireObjectCoercible(flags);
            if (ToSearchString(flags).IndexOf('g') < 0)
            {
                throw new TypeError(errorMessage);
            }
        }

        private static string Pad(string input, object? maxLength, object? fillString, bool padStart)
        {
            input ??= string.Empty;
            int targetLength = ToLength(maxLength, input.Length);
            if (targetLength <= input.Length)
            {
                return input;
            }

            var filler = fillString switch
            {
                null => " ",
                Symbol => throw new TypeError("Cannot convert a Symbol value to a string"),
                _ => DotNet2JSConversions.ToString(fillString)
            };
            if (filler.Length == 0)
            {
                return input;
            }

            var padding = BuildPadding(filler, targetLength - input.Length);
            return padStart ? padding + input : input + padding;
        }

        /// <summary>
        /// Replace with a callback function: replacement can be a bound delegate. We support common delegate
        /// shapes produced by the compiler (Func<object[], object> and Func<object[], object, object>). The callback
        /// receives the matched substring; its return value is coerced to string.
        /// </summary>
        public static string Replace(string input, string pattern, object replacementCallback, bool global, bool ignoreCase)
        {
            if (input == null) return string.Empty;
            var options = RegexOptions.CultureInvariant;
            if (ignoreCase) options |= RegexOptions.IgnoreCase;
            var re = new Regex(pattern, options);

            string Invoke(object? cb, Match match)
            {
                if (CallableOperations.IsCallable(cb))
                {
                    return InvokeRegExpReplaceCallback(cb!, match, input);
                }

                // Fallback: ToString on callback object (unlikely useful)
                return DotNet2JSConversions.ToString(cb) ?? string.Empty;
            }

            var evaluator = new MatchEvaluator(m => Invoke(replacementCallback, m));
            if (global)
            {
                return re.Replace(input, evaluator);
            }
            else
            {
                // Replace the first match only
                int count = 0;
                return re.Replace(input, m =>
                {
                    if (count++ == 0) return Invoke(replacementCallback, m);
                    return m.Value;
                });
            }
        }

        /// <summary>
        /// Implements a subset of String.prototype.localeCompare.
        /// Supports locales (ignored) and options; recognizes options.numeric === true to enable numeric-aware comparison.
        /// Returns -1, 0, or 1 as a JavaScript number (double).
        /// </summary>
        public static double LocaleCompare(string input, string other, object? locales, object? options)
        {
            input ??= string.Empty;
            other ??= string.Empty;
            input = NormalizeForLocaleCompare(input);
            other = NormalizeForLocaleCompare(other);

            var numeric = OptionsHasNumericTrue(options);
            if (!numeric)
            {
                return string.Compare(input, other, StringComparison.Ordinal) switch
                {
                    < 0 => -1d,
                    0 => 0d,
                    _ => 1d
                };
            }
            var cmp = NumericAwareCompare(input, other);
            return cmp < 0 ? -1d : (cmp > 0 ? 1d : 0d);
        }

        private static string NormalizeForLocaleCompare(string value)
        {
            if (IsWellFormed(value))
            {
                return value.Normalize(NormalizationForm.FormC);
            }

            var result = new StringBuilder(value.Length);
            var segmentStart = 0;
            for (var index = 0; index < value.Length; index++)
            {
                var isUnpairedSurrogate = char.IsSurrogate(value[index])
                    && !(char.IsHighSurrogate(value[index])
                        && index + 1 < value.Length
                        && char.IsLowSurrogate(value[index + 1]));
                if (!isUnpairedSurrogate)
                {
                    if (char.IsHighSurrogate(value[index]))
                    {
                        index++;
                    }

                    continue;
                }

                AppendNormalizedSegment(
                    result,
                    value,
                    segmentStart,
                    index - segmentStart);
                result.Append(value[index]);
                segmentStart = index + 1;
            }

            AppendNormalizedSegment(
                result,
                value,
                segmentStart,
                value.Length - segmentStart);
            return result.ToString();
        }

        private static void AppendNormalizedSegment(
            StringBuilder result,
            string value,
            int start,
            int length)
        {
            if (length > 0)
            {
                result.Append(
                    value.Substring(start, length)
                        .Normalize(NormalizationForm.FormC));
            }
        }

        private static bool OptionsHasNumericTrue(object? options)
        {
            if (options == null) return false;

            // Handle dictionary-backed host option objects.
            if (options is System.Collections.Generic.IDictionary<string, object> dict)
            {
                foreach (var kv in dict)
                {
                    if (string.Equals(kv.Key, "numeric", StringComparison.OrdinalIgnoreCase))
                    {
                        var val = kv.Value;
                        if (val is bool b) return b;
                        if (val is string s && bool.TryParse(s, out var pb)) return pb;
                        if (val is IConvertible c) { try { return Convert.ToBoolean(c); } catch { }
                        }
                        return false;
                    }
                }
            }

            // Fallback: try reflection for POCO-style options objects
            try
            {
                var t = options.GetType();
                var prop = t.GetProperty("numeric", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
                if (prop != null)
                {
                    var val = prop.GetValue(options);
                    if (val is bool b) return b;
                    if (val is string s && bool.TryParse(s, out var pb)) return pb;
                    if (val is IConvertible c) { try { return Convert.ToBoolean(c); } catch { } }
                }
            }
            catch { }
            return false;
        }

        private static int NumericAwareCompare(string a, string b)
        {
            int ia = 0, ib = 0;
            while (ia < a.Length && ib < b.Length)
            {
                char ca = a[ia];
                char cb = b[ib];
                bool da = char.IsDigit(ca);
                bool db = char.IsDigit(cb);
                if (da && db)
                {
                    // Compare consecutive digit runs numerically
                    long na = 0, nb = 0;
                    int sa = ia, sb = ib;
                    while (ia < a.Length && char.IsDigit(a[ia])) { na = na * 10 + (a[ia] - '0'); ia++; }
                    while (ib < b.Length && char.IsDigit(b[ib])) { nb = nb * 10 + (b[ib] - '0'); ib++; }
                    if (na != nb) return na < nb ? -1 : 1;
                    // If equal numbers, shorter digit run sorts before longer (e.g., 2 vs 02 -> 2 < 02)
                    int la = ia - sa, lb = ib - sb;
                    if (la != lb) return la < lb ? -1 : 1;
                    continue;
                }
                if (ca != cb) return ca < cb ? -1 : 1;
                ia++; ib++;
            }
            if (ia == a.Length && ib == b.Length) return 0;
            return ia == a.Length ? -1 : 1;
        }

        /// <summary>
        /// Implements a subset of String.prototype.split(separator[, limit]).
        /// Supports string or regular expression separators and optional limit.
        /// Returns a JavaScriptRuntime.Array of strings.
        /// </summary>
        public static object Split(string input)
        {
            return Split(input, null, null);
        }

        public static object Split(string input, object? separatorOrPattern)
        {
            return Split(input, separatorOrPattern, null);
        }

        /// <summary>
        /// Split with optional limit. Separator can be string, Regex, or null/undefined.
        /// Any @@split dispatch for object separators must already have happened in the
        /// caller (see <see cref="PrototypeSplit"/>) using the raw, unconverted receiver;
        /// by the time execution reaches here the receiver has already been converted to a
        /// string and only the literal-separator algorithm below applies.
        /// </summary>
        public static object Split(string input, object? separatorOrPattern, object? limit)
        {
            input ??= string.Empty;

            // Step 5: lim = ToUint32(limit), or 2^32-1 when limit is undefined.
            int maxCount = ToSplitLimit(limit);

            // Internal fast path used by the compiler for statically-known regular
            // expression separators; this is not a JS-observable value, so it is exempt
            // from the ToString(separator) ordering requirements below.
            if (separatorOrPattern is Regex rx)
            {
                return maxCount == 0 ? new JavaScriptRuntime.Array() : SplitWithRegex(input, rx, maxCount);
            }

            // Step 6: separatorString = ? ToString(separator). This must run unconditionally
            // — even when separator is undefined or lim is 0 — so that a poisoned separator's
            // ToString still throws before the short-circuits in steps 7-8 below.
            var sep = separatorOrPattern == null ? null : DotNet2JSConversions.ToString(separatorOrPattern);

            // Step 7: If lim = 0, return [].
            if (maxCount == 0)
            {
                return new JavaScriptRuntime.Array();
            }

            // Step 8: If separator is undefined, return [string].
            if (separatorOrPattern == null)
            {
                var one = new JavaScriptRuntime.Array(1) { input };
                return one;
            }

            if (sep!.Length == 0)
            {
                // Empty string => split into UTF-16 code units
                int take = global::System.Math.Min(input.Length, maxCount);
                var items = new object?[take];
                for (int i = 0; i < take; i++)
                {
                    items[i] = CharToStringFast(input[i]);
                }

                return new JavaScriptRuntime.Array(items);
            }

            return SplitWithLiteralSeparator(input, sep, maxCount);
        }

        internal static object MatchWithRegExp(string input, JavaScriptRuntime.RegExp re)
        {
            if (!re.Global)
            {
                var single = re.exec(input);
                return single is JsNull ? JsNull.Null : single;
            }

            var result = new JavaScriptRuntime.Array();
            re.SetLastIndexValue(0d);

            if (re.SimpleLiteralPattern is string literalPattern)
            {
                var searchIndex = 0;
                while (true)
                {
                    var matchIndex = input.IndexOf(literalPattern, searchIndex, StringComparison.Ordinal);
                    if (matchIndex < 0)
                    {
                        break;
                    }

                    result.Add(literalPattern);
                    searchIndex = matchIndex + literalPattern.Length;
                }

                re.SetLastIndexValue(0d);
                if (result.Count > 0)
                {
                    re.RecordLegacyMatch(input, searchIndex - literalPattern.Length, literalPattern.Length);
                }
                return result.Count == 0 ? JsNull.Null : result;
            }

            if (re.CanUseEnumerateMatchesFastPath && !re.HasCaptures)
            {
                var lastIndex = 0;
                var lastLength = 0;
                foreach (var match in re.Regex.EnumerateMatches(input.AsSpan()))
                {
                    result.Add(input.Substring(match.Index, match.Length));
                    lastIndex = match.Index;
                    lastLength = match.Length;
                }

                re.SetLastIndexValue(0d);
                if (result.Count > 0)
                {
                    re.RecordLegacyMatch(input, lastIndex, lastLength);
                }
                return result.Count == 0 ? JsNull.Null : result;
            }

            while (re.TryMatch(input, out var match))
            {
                result.Add(match.Value);
                re.CompleteMatch(input, match.Index, match.Length, match);

                if (match.Length == 0)
                {
                    var index = (int)re.GetLastIndexLength();
                    re.SetLastIndexValue((double)AdvanceSplitIndex(input, index, re.unicode || re.unicodeSets));
                }
            }

            re.SetLastIndexValue(0d);
            return result.Count == 0 ? JsNull.Null : result;
        }

        internal static double SearchWithRegExp(string input, JavaScriptRuntime.RegExp re)
        {
            var savedLastIndex = re.lastIndex;
            try
            {
                re.lastIndex = 0;
                if (!re.TryGetMatchBounds(input, out var matchIndex, out var length, out var captures))
                {
                    return -1d;
                }

                re.CompleteMatch(input, matchIndex, length, captures);
                return matchIndex;
            }
            finally
            {
                re.lastIndex = savedLastIndex;
            }
        }

        internal static string ReplaceWithRegExp(string input, JavaScriptRuntime.RegExp regExp, object? replacement)
            => ReplaceWithRegExp(input, (object)regExp, replacement);

        internal static string ReplaceWithRegExp(string input, object receiver, object? replacement)
        {
            if (TypeUtilities.IsPrimitive(receiver))
            {
                throw new TypeError("RegExp.prototype[@@replace] called on incompatible receiver");
            }

            var functional = CallableOperations.IsCallable(replacement);
            var replacementText = functional ? null : DotNet2JSConversions.ToStringRejectingSymbols(replacement);
            var flags = DotNet2JSConversions.ToStringRejectingSymbols(ObjectRuntime.GetItem(receiver, "flags"));
            var global = flags.IndexOf('g') >= 0;
            var unicode = flags.IndexOf('u') >= 0 || flags.IndexOf('v') >= 0;
            if (global)
            {
                ObjectRuntime.SetItem(receiver, "lastIndex", 0d, true);
            }

            var results = new List<object>();
            while (true)
            {
                var result = ExecuteRegExp(receiver, input);
                if (result is null or JsNull)
                {
                    break;
                }

                results.Add(result);
                if (!global)
                {
                    break;
                }

                var matched = DotNet2JSConversions.ToStringRejectingSymbols(ObjectRuntime.GetItem(result, 0d));
                if (matched.Length == 0)
                {
                    var index = ToRegExpLength(ObjectRuntime.GetItem(receiver, "lastIndex"));
                    ObjectRuntime.SetItem(receiver, "lastIndex", AdvanceRegExpIndex(input, index, unicode), true);
                }
            }

            if (results.Count == 0)
            {
                return input;
            }

            var nextSourcePosition = 0;
            var output = new StringBuilder();
            foreach (var result in results)
            {
                var length = ToRegExpLength(ObjectRuntime.GetItem(result, "length"));
                var captures = new object?[(int)global::System.Math.Min(global::System.Math.Max(0, length - 1), int.MaxValue)];
                var matched = DotNet2JSConversions.ToStringRejectingSymbols(ObjectRuntime.GetItem(result, 0d));
                var positionValue = ToIntegerOrInfinity(ObjectRuntime.GetItem(result, "index"), 0d);
                var position = (int)global::System.Math.Min(global::System.Math.Max(positionValue, 0d), input.Length);
                for (var i = 0; i < captures.Length; i++)
                {
                    var capture = ObjectRuntime.GetItem(result, (double)(i + 1));
                    captures[i] = capture is null ? null : DotNet2JSConversions.ToStringRejectingSymbols(capture);
                }

                var groups = ObjectRuntime.GetItem(result, "groups");
                string substituted;
                if (functional)
                {
                    var arguments = new object?[captures.Length + (groups is null ? 3 : 4)];
                    arguments[0] = matched;
                    global::System.Array.Copy(captures, 0, arguments, 1, captures.Length);
                    arguments[captures.Length + 1] = (double)position;
                    arguments[captures.Length + 2] = input;
                    if (groups is not null)
                    {
                        arguments[^1] = groups;
                    }

                    substituted = DotNet2JSConversions.ToStringRejectingSymbols(
                        CallableOperations.Call(replacement, null, arguments));
                }
                else
                {
                    if (groups is JsNull)
                    {
                        throw new TypeError("Cannot convert null to object");
                    }

                    substituted = GetRegExpSubstitution(replacementText!, matched, input, position, captures, groups);
                }

                if (position < nextSourcePosition)
                {
                    continue;
                }

                output.Append(input, nextSourcePosition, position - nextSourcePosition);
                output.Append(substituted);
                nextSourcePosition = global::System.Math.Min(position + matched.Length, input.Length);
            }

            output.Append(input, nextSourcePosition, input.Length - nextSourcePosition);
            return output.ToString();
        }

        private static object? ExecuteRegExp(object receiver, string input)
            => JavaScriptRuntime.RegExp.RegExpExec(receiver, input);

        private static double ToRegExpLength(object? value)
        {
            var number = TypeUtilities.ToNumber(value);
            return double.IsNaN(number) || number <= 0 ? 0d
                : global::System.Math.Min(global::System.Math.Floor(number), 9007199254740991d);
        }

        private static double AdvanceRegExpIndex(string input, double index, bool unicode)
        {
            if (!unicode || index + 1 >= input.Length)
            {
                return index + 1;
            }

            var i = (int)index;
            return char.IsHighSurrogate(input[i]) && char.IsLowSurrogate(input[i + 1])
                ? index + 2 : index + 1;
        }

        private static string GetRegExpSubstitution(
            string replacement, string matched, string input, int position, object?[] captures, object? groups)
        {
            var output = new StringBuilder();
            for (var i = 0; i < replacement.Length; i++)
            {
                if (replacement[i] != '$' || i + 1 == replacement.Length)
                {
                    output.Append(replacement[i]);
                    continue;
                }

                switch (replacement[i + 1])
                {
                    case '$': output.Append('$'); i++; break;
                    case '&': output.Append(matched); i++; break;
                    case '`': output.Append(input, 0, position); i++; break;
                    case '\'':
                        var suffixPosition = global::System.Math.Min(position + matched.Length, input.Length);
                        output.Append(input, suffixPosition, input.Length - suffixPosition);
                        i++;
                        break;
                    case '<' when groups is not null:
                        var end = replacement.IndexOf('>', i + 2);
                        if (end < 0)
                        {
                            output.Append("$<");
                            i++;
                            break;
                        }
                        var named = ObjectRuntime.GetItem(groups, replacement.Substring(i + 2, end - i - 2));
                        if (named is not null)
                        {
                            output.Append(DotNet2JSConversions.ToStringRejectingSymbols(named));
                        }
                        i = end;
                        break;
                    default:
                        var digit = replacement[i + 1] - '0';
                        if (digit is >= 0 and <= 9)
                        {
                            var captureIndex = digit;
                            var consumed = 1;
                            if (i + 2 < replacement.Length && replacement[i + 2] is >= '0' and <= '9')
                            {
                                var twoDigitIndex = captureIndex * 10 + replacement[i + 2] - '0';
                                if (twoDigitIndex is > 0 && twoDigitIndex <= captures.Length)
                                {
                                    captureIndex = twoDigitIndex;
                                    consumed = 2;
                                }
                            }
                            if (captureIndex is > 0 && captureIndex <= captures.Length)
                            {
                                output.Append(captures[captureIndex - 1]);
                                i += consumed;
                                break;
                            }
                        }
                        output.Append('$');
                        break;
                }
            }
            return output.ToString();
        }

        private static string ReplaceLiteralWithCallback(string input, string literalPattern, bool global, Func<string, int, string> replacementFactory)
        {
            var firstMatchIndex = input.IndexOf(literalPattern, StringComparison.Ordinal);
            if (firstMatchIndex < 0)
            {
                return input;
            }

            if (!global)
            {
                return input.Substring(0, firstMatchIndex)
                    + replacementFactory(literalPattern, firstMatchIndex)
                    + input.Substring(firstMatchIndex + literalPattern.Length);
            }

            var builder = new StringBuilder(input.Length);
            var searchIndex = 0;
            while (true)
            {
                var matchIndex = input.IndexOf(literalPattern, searchIndex, StringComparison.Ordinal);
                if (matchIndex < 0)
                {
                    builder.Append(input, searchIndex, input.Length - searchIndex);
                    break;
                }

                builder.Append(input, searchIndex, matchIndex - searchIndex);
                builder.Append(replacementFactory(literalPattern, matchIndex));
                searchIndex = matchIndex + literalPattern.Length;
            }

            return builder.ToString();
        }

        internal static JavaScriptRuntime.Array SplitWithRegExp(string input, JavaScriptRuntime.RegExp regExp, object? limit)
            => SplitWithRegExp(input, (object)regExp, limit);

        internal static JavaScriptRuntime.Array SplitWithRegExp(string input, object receiver, object? limit)
        {
            if (TypeUtilities.IsPrimitive(receiver))
            {
                throw new TypeError("RegExp.prototype[@@split] called on incompatible receiver");
            }

            var constructor = ObjectRuntime.GetItem(receiver, "constructor");
            object? species = null;
            if (constructor is not null)
            {
                if (TypeUtilities.IsPrimitive(constructor))
                {
                    throw new TypeError("RegExp constructor is not an object");
                }

                species = ObjectRuntime.GetItem(constructor, Symbol.species);
            }

            var flags = DotNet2JSConversions.ToStringRejectingSymbols(ObjectRuntime.GetItem(receiver, "flags"));
            var newFlags = flags.IndexOf('y') >= 0 ? flags : flags + "y";
            if (species is null)
            {
                // The intrinsic RegExp constructor observes @@match on its pattern.
                JavaScriptRuntime.RegExp.IsRegExp(receiver);
            }

            var splitter = species is null or JsNull
                ? CallableOperations.Construct(
                    BuiltinDelegateFunctionAdapter.FromDelegate(GlobalThis.RegExp),
                    new object?[] { receiver, newFlags })
                : CallableOperations.Construct(species, new object?[] { receiver, newFlags });
            if (splitter is null || TypeUtilities.IsPrimitive(splitter))
            {
                throw new TypeError("RegExp species constructor must return an object");
            }

            var fullUnicode = flags.IndexOf('u') >= 0 || flags.IndexOf('v') >= 0;
            var maxCount = ToSplitLimit(limit);
            var result = new JavaScriptRuntime.Array();
            if (maxCount == 0)
            {
                return result;
            }

            if ((species is null or JsNull || JavaScriptRuntime.RegExp.IsSameRegExpConstructor(species))
                && receiver is JavaScriptRuntime.RegExp original
                && original.CanUseBuiltinExecFastPath()
                && splitter is JavaScriptRuntime.RegExp builtinSplitter
                && builtinSplitter.CanUseBuiltinExecFastPath())
            {
                if (builtinSplitter.IsEmptySplitPattern)
                {
                    return SplitWithEmptyRegExp(input, fullUnicode, maxCount, builtinSplitter);
                }

                if (original.SimpleLiteralPattern is string literal
                    && flags == original.flags
                    && newFlags == builtinSplitter.flags
                    && builtinSplitter.source == literal
                    && flags.IndexOf('i') < 0
                    && flags.IndexOf('u') < 0
                    && flags.IndexOf('v') < 0)
                {
                    return SplitWithLiteralSeparator(input, literal, maxCount, builtinSplitter);
                }

                if (!fullUnicode
                    && newFlags == builtinSplitter.flags
                    && builtinSplitter.Regex.GetGroupNumbers().Length == 1)
                {
                    return SplitWithUncapturedRegExp(input, builtinSplitter, maxCount);
                }
            }

            if (input.Length == 0)
            {
                ObjectRuntime.SetItem(splitter, "lastIndex", 0d, true);
                if (ExecuteRegExp(splitter, input) is null or JsNull)
                {
                    result.Add(input);
                }
                return result;
            }

            var p = 0;
            var q = 0;
            while (q < input.Length)
            {
                ObjectRuntime.SetItem(splitter, "lastIndex", (double)q, true);
                var match = ExecuteRegExp(splitter, input);
                if (match is null or JsNull)
                {
                    q = (int)AdvanceRegExpIndex(input, q, fullUnicode);
                    continue;
                }

                var end = (int)global::System.Math.Min(ToRegExpLength(ObjectRuntime.GetItem(splitter, "lastIndex")), input.Length);
                if (end == p)
                {
                    q = (int)AdvanceRegExpIndex(input, q, fullUnicode);
                    continue;
                }

                result.Add(input.Substring(p, q - p));
                if (result.Count >= maxCount)
                {
                    return result;
                }

                p = end;
                var length = ToRegExpLength(ObjectRuntime.GetItem(match, "length"));
                for (double i = 1; i < length && result.Count < maxCount; i++)
                {
                    result.Add(ObjectRuntime.GetItem(match, i));
                }
                if (result.Count >= maxCount)
                {
                    return result;
                }
                q = p;
            }

            result.Add(input.Substring(p, input.Length - p));
            return result;
        }

        private static JavaScriptRuntime.Array SplitWithEmptyRegExp(string input, bool unicode, int maxCount, RegExp splitter)
        {
            if (input.Length == 0)
            {
                splitter.RecordLegacyMatch(input, 0, 0);
                return new JavaScriptRuntime.Array();
            }

            var count = global::System.Math.Min(input.Length, maxCount);
            if (unicode)
            {
                count = 0;
                for (var index = 0; index < input.Length && count < maxCount; count++)
                {
                    index = AdvanceSplitIndex(input, index, unicode: true);
                }
            }

            var result = JavaScriptRuntime.Array.CreateWithDenseLength(count, out var elements);
            if (!unicode)
            {
                for (var index = 0; index < elements.Length; index++)
                {
                    elements[index] = CharToStringFast(input[index]);
                }
                splitter.RecordLegacyMatch(input, global::System.Math.Min(elements.Length, input.Length - 1), 0);
                return result;
            }

            var inputIndex = 0;
            var lastCodePointStart = 0;
            for (var index = 0; index < elements.Length; index++)
            {
                lastCodePointStart = inputIndex;
                var nextIndex = AdvanceSplitIndex(input, inputIndex, unicode: true);
                elements[index] = nextIndex == inputIndex + 1
                    ? CharToStringFast(input[inputIndex])
                    : input.Substring(inputIndex, nextIndex - inputIndex);
                inputIndex = nextIndex;
            }
            splitter.RecordLegacyMatch(input, inputIndex < input.Length ? inputIndex : lastCodePointStart, 0);

            return result;
        }

        private static JavaScriptRuntime.Array SplitWithUncapturedRegExp(
            string input, JavaScriptRuntime.RegExp splitter, int maxCount)
        {
            var result = new JavaScriptRuntime.Array();
            var start = 0;
            // The fresh intrinsic splitter cannot escape. Enumerate bounds without
            // allocating JS exec results; skip the same zero-length boundaries as @@split.
            foreach (var match in splitter.Regex.EnumerateMatches(input.AsSpan()))
            {
                if (input.Length == 0)
                {
                    splitter.RecordLegacyMatch(input, 0, 0);
                    return result;
                }
                if (match.Index == input.Length)
                {
                    break;
                }

                var end = match.Index + match.Length;
                splitter.RecordLegacyMatch(input, match.Index, match.Length);
                if (end == start)
                {
                    continue;
                }

                result.Add(input.Substring(start, match.Index - start));
                if (result.Count >= maxCount)
                {
                    return result;
                }
                start = end;
            }

            result.Add(input.Substring(start));
            return result;
        }

        private static int AdvanceSplitIndex(string input, int index, bool unicode)
        {
            if (!unicode || index < 0 || index >= input.Length)
            {
                return index + 1;
            }

            if (char.IsHighSurrogate(input[index])
                && index + 1 < input.Length
                && char.IsLowSurrogate(input[index + 1]))
            {
                return index + 2;
            }

            return index + 1;
        }

        private static JavaScriptRuntime.Array SplitWithLiteralSeparator(string input, string separator, int maxCount, RegExp? splitter = null)
        {
            var result = new JavaScriptRuntime.Array(EstimateLiteralSplitCount(input, separator, maxCount));
            int start = 0;
            while (true)
            {
                if (result.Count >= maxCount) break;
                int idx = input.IndexOf(separator, start, StringComparison.Ordinal);
                if (idx < 0)
                {
                    result.Add(input.Substring(start));
                    break;
                }

                splitter?.RecordLegacyMatch(input, idx, separator.Length);
                result.Add(input.Substring(start, idx - start));
                start = idx + separator.Length;

                if (start == input.Length && result.Count < maxCount)
                {
                    result.Add(string.Empty);
                    break;
                }
            }

            return result;
        }

        private static int EstimateLiteralSplitCount(string input, string separator, int maxCount)
        {
            if (maxCount <= 0)
            {
                return 0;
            }

            int count = 1;
            int start = 0;
            while (count < maxCount)
            {
                int idx = input.IndexOf(separator, start, StringComparison.Ordinal);
                if (idx < 0)
                {
                    break;
                }

                count++;
                start = idx + separator.Length;
                if (start == input.Length)
                {
                    break;
                }
            }

            return count;
        }

        /// <summary>
        /// Split using a regex pattern with flags provided by the generator.
        /// Currently only ignoreCase is observed for split behavior.
        /// </summary>
        public static JavaScriptRuntime.Array Split(string input, string pattern, bool ignoreCase)
        {
            return Split(input, pattern, ignoreCase, null);
        }

        /// <summary>
        /// Split using a string separator with optional ignoreCase and limit.
        /// Note: When called with a plain string (not a regex literal), the pattern
        /// should be treated as a literal string, not a regex pattern.
        /// </summary>
        public static JavaScriptRuntime.Array Split(string input, string pattern, bool ignoreCase, object? limit)
        {
            input ??= string.Empty;
            int maxCount = ToSplitLimit(limit);
            if (maxCount == 0) return new JavaScriptRuntime.Array();
            
            // Escape the pattern to treat it as a literal string, not a regex
            var escapedPattern = Regex.Escape(pattern);
            var options = RegexOptions.CultureInvariant;
            if (ignoreCase) options |= RegexOptions.IgnoreCase;
            var rx = new Regex(escapedPattern, options);
            return SplitWithRegex(input, rx, maxCount);
        }

        private static JavaScriptRuntime.Array SplitWithRegex(string input, Regex rx, int maxCount)
        {
            var parts = rx.Split(input);
            var arr = new JavaScriptRuntime.Array(parts.Length);
            for (int i = 0; i < parts.Length && i < maxCount; i++)
            {
                arr.Add(parts[i] ?? string.Empty);
            }
            return arr;
        }

        private static string CodePointToString(object? codePoint)
        {
            var numericCodePoint = TypeUtilities.ToNumber(codePoint);
            if (!double.IsFinite(numericCodePoint)
                || !double.IsInteger(numericCodePoint)
                || numericCodePoint < 0
                || numericCodePoint > 0x10FFFF)
            {
                throw new RangeError("Invalid code point");
            }

            return numericCodePoint <= 0xFFFF
                ? CharToStringFast((char)numericCodePoint)
                : char.ConvertFromUtf32((int)numericCodePoint);
        }

        private static string ReplaceEmptyPattern(string input, Func<int, string> replacementFactory)
        {
            var builder = new StringBuilder();
            builder.Append(replacementFactory(0));
            for (int i = 0; i < input.Length; i++)
            {
                builder.Append(input[i]);
                builder.Append(replacementFactory(i + 1));
            }

            return builder.ToString();
        }

        internal static IJavaScriptIterator CreateIterator(string input)
        {
            return new PublicStringIterator(input);
        }

        /// <summary>
        /// Public iterator object returned by <c>String.prototype[@@iterator]</c>.
        /// Iterates JavaScript strings by Unicode code point while implementing the runtime iterator protocol.
        /// </summary>
        public sealed class PublicStringIterator : IJavaScriptIterator
        {
            private readonly string _input;
            private int _index;
            private bool _isClosed;

            public PublicStringIterator(string input)
            {
                _input = input ?? string.Empty;
                PrototypeChain.SetPrototype(this, StringIteratorPrototype);
            }

            public bool HasReturn => true;

            public IteratorResultObject Next()
            {
                return Advance();
            }

            public IteratorResultObject next()
            {
                return Advance();
            }

            public void Return()
            {
                _isClosed = true;
            }

            internal IteratorResultObject Advance()
            {
                if (_isClosed || _index >= _input.Length)
                {
                    return new IteratorResultObject(null, done: true);
                }

                int nextIndex = AdvanceSplitIndex(_input, _index, unicode: true);
                var value = _input.Substring(_index, nextIndex - _index);
                _index = nextIndex;
                return new IteratorResultObject(value, done: false);
            }
        }

        private static bool TryInvokeWellKnownSymbol(object? target, Symbol symbol, string input, out object? result)
        {
            result = null;
            if (target is JavaScriptRuntime.RegExp regexp
                && regexp.TryInvokeIntrinsicWellKnownSymbol(symbol, input, out result))
            {
                return true;
            }

            if (!TryGetWellKnownSymbolCallable(target, symbol, out var callable))
            {
                return false;
            }

            result = CallableOperations.Call1(callable, target, input);
            return true;
        }

        private static bool TryInvokeWellKnownSymbol(object? target, Symbol symbol, string input, object? arg1, out object? result)
        {
            result = null;
            if (target is JavaScriptRuntime.RegExp regexp
                && regexp.TryInvokeIntrinsicWellKnownSymbol(symbol, input, arg1, out result))
            {
                return true;
            }

            if (!TryGetWellKnownSymbolCallable(target, symbol, out var callable))
            {
                return false;
            }

            result = CallableOperations.Call2(callable, target, input, arg1);
            return true;
        }

        private static bool TryInvokeWellKnownSymbol(
            object? target,
            Symbol symbol,
            object receiver,
            object? arg1,
            out object? result)
        {
            result = null;
            if (!TryGetWellKnownSymbolCallable(target, symbol, out var callable))
            {
                return false;
            }

            result = CallableOperations.Call2(callable, target, receiver, arg1);
            return true;
        }

        private static bool TryGetWellKnownSymbolCallable(object? target, Symbol symbol, out object callable)
        {
            callable = null!;
            if (target is null || target is JsNull)
            {
                return false;
            }

            if (TypeUtilities.IsPrimitive(target))
            {
                return false;
            }

            var symbolMethod = ObjectRuntime.GetItem(target, symbol);
            if (symbolMethod is null || symbolMethod is JsNull)
            {
                return false;
            }

            if (!CallableOperations.IsCallable(symbolMethod))
            {
                throw new JavaScriptRuntime.TypeError($"{GetWellKnownSymbolName(symbol)} is not a function");
            }

            callable = symbolMethod;
            return true;
        }

        private static string GetWellKnownSymbolName(Symbol symbol)
        {
            var symbolName = symbol.ToString();
            const string prefix = "Symbol(";
            const string suffix = ")";

            if (symbolName.StartsWith(prefix, StringComparison.Ordinal)
                && symbolName.EndsWith(suffix, StringComparison.Ordinal))
            {
                symbolName = symbolName.Substring(prefix.Length, symbolName.Length - prefix.Length - suffix.Length);
            }

            return symbolName;
        }

        private static int ToSplitLimit(object? limit)
        {
            if (limit == null) return int.MaxValue; // Omitted => effectively unlimited

            var uintLimit = TypeUtilities.ToUint32(limit);
            if (uintLimit == 0) return 0;
            return uintLimit > int.MaxValue ? int.MaxValue : (int)uintLimit;
        }
    }
}
