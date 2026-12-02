using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace JavaScriptRuntime
{
    public static class TypeUtilities
    {
        /// <summary>
        /// JavaScript constructor semantics: if a constructor explicitly returns an object (or function),
        /// the result of <c>new C()</c> is that value; otherwise the constructed instance is used.
        /// In this runtime, primitives are typically boxed value types (double/bool/etc) or string;
        /// JS null is represented as <see cref="JsNull"/> and JS undefined is CLR null.
        /// </summary>
        public static bool IsConstructorReturnOverride(object? value)
        {
            // undefined / null never override
            if (value is null) return false;
            if (value is JsNull) return false;

            // JS primitives never override
            if (value is string or Symbol) return false;
            if (value.GetType().IsValueType) return false;

            // Any remaining reference type (ordinary object, Array, Delegate, host object, etc.) counts as an object.
            return true;
        }

        /// <summary>
        /// ECMA-262 CanBeHeldWeakly accepts objects plus non-registered symbols.
        /// </summary>
        public static bool CanBeHeldWeakly(object? value)
        {
            if (value is JavaScriptRuntime.Symbol symbol)
            {
                return !JavaScriptRuntime.Symbol.IsRegistered(symbol);
            }

            return IsConstructorReturnOverride(value);
        }

        // JS ToNumber coercion used by codegen slow paths when operand type is uncertain
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double ToNumber(object? value)
        {
            if (value is double d) return d;
            // JS ToNumber(undefined) => NaN (undefined is represented as CLR null)
            if (value == null) return double.NaN;

            return ToNumberSlow(value);
        }

        private static double ToNumberSlow(object value)
        {
            switch (value)
            {
                case float f: return (double)f;
                case int i: return i;
                case long l: return l;
                case short s: return s;
                case byte b: return b;
                case bool bo: return bo ? 1d : 0d;
                case JavaScriptRuntime.Symbol:
                    throw new TypeError("Cannot convert a Symbol value to a number");
                case string str:
                    return ParseStringNumber(str);
                case JsNull: return 0d; // JS ToNumber(null) => +0 (JsNull represents JS null)
                case BigInteger:
                    throw new TypeError("Cannot convert a BigInt value to a number");
            }

            if (TryCoerceObjectToNumber(value, out var coercedNumber))
            {
                return coercedNumber;
            }

            throw new TypeError("Cannot convert object to primitive value");
        }
        // Minimal typeof implementation for our runtime object shapes
        public static string Typeof(object? value)
            => value is HtmlDdaObject ? "undefined" : TypeofValue(value);

        internal static string TypeofValue(object? value)
        {
            // JS: typeof null === 'object'; in our model CLR null is 'undefined' and JsNull represents JS null.
            if (value is null) return "undefined";
            switch (value)
            {
                case string: return "string";
                case bool: return "boolean";
                case double: return "number";
                case float: return "number";
                case int: return "number";
                case long: return "number";
                case short: return "number";
                case byte: return "number";
                case BigInteger: return "bigint";
                case JsNull: return "object"; // JS null reports as 'object'
                case JavaScriptRuntime.Symbol: return "symbol";
            }
            if (CallableOperations.IsCallable(value)) return "function";
            if (value is JsObject) return "object";
            if (value is Array) return "object";
            return "object";
        }

        /// <summary>
        /// ECMA-262 §7.1.6 ToInt32 ( argument )
        /// Converts argument to a signed 32-bit integer in the range [-2^31, 2^31-1].
        /// https://tc39.es/ecma262/#sec-toint32
        /// </summary>
        public static int ToInt32(object? value)
            => ToInt32(ToNumber(value));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ToInt32(double number)
        {
            if (number >= int.MinValue && number <= int.MaxValue)
            {
                return (int)number;
            }

            return ToInt32Slow(number);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int ToInt32Slow(double number)
        {
            // Step 2: If number is NaN, +0, -0, +∞, or -∞, return +0.
            if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
            {
                return 0;
            }

            // Step 3: Let int be truncate(ℝ(number)).
            // Step 4-5: Let int32bit be int modulo 2^32, then adjust to signed range.
            var uint32 = ToUint32(number);
            return uint32 >= 0x80000000u
                ? (int)(uint32 - 4294967296.0)
                : (int)uint32;
        }

        /// <summary>
        /// ECMA-262 §7.1.7 ToUint32 ( argument ).
        /// Converts argument to an unsigned 32-bit integer in the range [0, 2^32-1].
        /// </summary>
        public static uint ToUint32(object? value)
            => ToUint32(ToNumber(value));

        public static uint ToUint32(double number)
        {
            if (number >= uint.MinValue && number <= uint.MaxValue)
            {
                return (uint)number;
            }

            if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
            {
                return 0;
            }

            const double two32 = 4294967296.0;
            var integer = global::System.Math.Truncate(number);
            var uint32bit = integer % two32;
            if (uint32bit < 0)
            {
                uint32bit += two32;
            }

            return (uint)uint32bit;
        }

        public static int ToUint32AsInt32(double number)
            => unchecked((int)ToUint32(number));

        /// <summary>
        /// ECMA-262 §7.1.3 ToNumeric ( value ).
        /// </summary>
        public static object ToNumeric(object? value)
        {
            // Already a Number or BigInt: hand back the same box instead of unboxing and re-boxing.
            if (value is double or BigInteger)
            {
                return value;
            }

            if (value is not null
                && value is not JsNull
                && !IsPrimitive(value))
            {
                if (!TryCoerceObjectToPrimitive(value, "number", out value))
                {
                    throw new TypeError("Cannot convert object to primitive value");
                }

                if (value is double or BigInteger)
                {
                    return value;
                }
            }

            return BoxedNumber.Box(ToNumber(value));
        }

        public static short ToInt16(object? value)
        {
            var number = ToNumber(value);
            if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
            {
                return 0;
            }

            const double two16 = 65536.0;
            var integer = global::System.Math.Truncate(number);
            var uint16bit = integer % two16;
            if (uint16bit < 0)
            {
                uint16bit += two16;
            }

            return uint16bit >= 32768.0
                ? (short)(uint16bit - two16)
                : (short)uint16bit;
        }

        public static ushort ToUint16(object? value)
        {
            var number = ToNumber(value);
            if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
            {
                return 0;
            }

            const double two16 = 65536.0;
            var integer = global::System.Math.Truncate(number);
            var uint16bit = integer % two16;
            if (uint16bit < 0)
            {
                uint16bit += two16;
            }

            return (ushort)uint16bit;
        }

        public static sbyte ToInt8(object? value)
        {
            var number = ToNumber(value);
            if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
            {
                return 0;
            }

            const double two8 = 256.0;
            var integer = global::System.Math.Truncate(number);
            var uint8bit = integer % two8;
            if (uint8bit < 0)
            {
                uint8bit += two8;
            }

            return uint8bit >= 128.0
                ? (sbyte)(uint8bit - two8)
                : (sbyte)uint8bit;
        }

        public static byte ToUint8(object? value)
        {
            var number = ToNumber(value);
            if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
            {
                return 0;
            }

            const double two8 = 256.0;
            var integer = global::System.Math.Truncate(number);
            var uint8bit = integer % two8;
            if (uint8bit < 0)
            {
                uint8bit += two8;
            }

            return (byte)uint8bit;
        }

        public static byte ToUint8Clamp(object? value)
        {
            var number = ToNumber(value);
            if (double.IsNaN(number) || number <= 0.0)
            {
                return 0;
            }

            if (number >= 255.0)
            {
                return 255;
            }

            var floor = global::System.Math.Floor(number);
            if (floor + 0.5 < number)
            {
                return (byte)(floor + 1.0);
            }

            if (number < floor + 0.5)
            {
                return (byte)floor;
            }

            return ((long)floor & 1L) == 0L
                ? (byte)floor
                : (byte)(floor + 1.0);
        }

        // JS ToBoolean coercion used in conditional tests and logical contexts
        public static bool ToBoolean(double value)
        {
            // JavaScript uses IEEE 754 semantics: 0, -0, and NaN are falsy
            return value != 0.0 && !double.IsNaN(value);
        }

        public static bool ToBoolean(object? value)
        {
            // undefined (CLR null) and null => false
            if (value is null) return false;
            switch (value)
            {
                case bool b:
                    return b;
                case JsNull or HtmlDdaObject:
                    return false;
                case string s:
                    return s.Length != 0;
                case double d:
                    return ToBoolean(d);
                case float f:
                    return f != 0.0f && !float.IsNaN(f);
                case int i:
                    return i != 0;
                case long l:
                    return l != 0;
                case short sh:
                    return sh != 0;
                case byte by:
                    return by != 0;
                case BigInteger bi:
                    return bi != BigInteger.Zero;
            }
            // Objects (including arrays, functions, expando) are truthy
            return true;
        }

        internal static double ParseStringNumber(string str)
        {
            var trimmed = str.Trim();
            if (trimmed.Length == 0)
            {
                return 0d;
            }

            if (trimmed.StartsWith("0b", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("0o", StringComparison.OrdinalIgnoreCase))
            {
                if (trimmed.Length == 2)
                {
                    return double.NaN;
                }

                var bitsPerDigit = trimmed[1] is 'b' or 'B' ? 1 : 3;
                var radix = 1 << bitsPerDigit;
                var integer = BigInteger.Zero;
                foreach (var digit in trimmed.AsSpan(2))
                {
                    var digitValue = digit - '0';
                    if (digitValue < 0 || digitValue >= radix)
                    {
                        return double.NaN;
                    }

                    integer = (integer << bitsPerDigit) + digitValue;
                }

                return Number.FromNumberConstructorArgument(integer);
            }

            if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                if (long.TryParse(trimmed.Substring(2), System.Globalization.NumberStyles.AllowHexSpecifier, System.Globalization.CultureInfo.InvariantCulture, out var hex))
                {
                    return (double)hex;
                }

                return double.NaN;
            }

            return trimmed switch
            {
                "Infinity" or "+Infinity" => double.PositiveInfinity,
                "-Infinity" => double.NegativeInfinity,
                "NaN" => double.NaN,
                _ when ContainsDisallowedAlphaNumericCharacters(trimmed) => double.NaN,
                _ => double.TryParse(trimmed, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsed)
                    ? parsed
                    : double.NaN
            };
        }

        private static bool ContainsDisallowedAlphaNumericCharacters(string value)
        {
            foreach (var ch in value)
            {
                if (char.IsLetter(ch) && ch is not 'e' and not 'E')
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryCoerceObjectToNumber(object value, out double result)
        {
            if (value.GetType().IsValueType || value is string)
            {
                result = double.NaN;
                return false;
            }

            if (TryCoerceObjectToPrimitive(value, "number", out var primitive))
            {
                result = ToNumber(primitive);
                return true;
            }

            result = double.NaN;
            return false;
        }

        internal static bool TryCoerceObjectToPrimitive(object value, string hint, out object? result)
            => TryCoerceObjectToPrimitive(value, hint, out result, out _);

        internal static bool TryCoerceObjectToPrimitive(
            object value,
            string hint,
            out object? result,
            out bool ordinaryCoercionAttempted)
        {
            ordinaryCoercionAttempted = false;

            if (value.GetType().IsValueType || value is string)
            {
                result = value;
                return true;
            }

            if (TryInvokeToPrimitiveMethod(value, hint, out result))
            {
                return true;
            }

            return TryInvokeOrdinaryToPrimitive(value, hint, out result, out ordinaryCoercionAttempted);
        }

        private static bool TryInvokeToPrimitiveMethod(object receiver, string hint, out object? result)
        {
            var toPrimitive = ObjectRuntime.GetProperty(receiver, Symbol.toPrimitive.DebugId);
            if (toPrimitive is null || toPrimitive is JsNull)
            {
                result = null;
                return false;
            }

            if (!IsCallable(toPrimitive))
            {
                throw new TypeError("@@toPrimitive must be callable.");
            }

            result = InvokeWithThis(receiver, toPrimitive!, hint);
            if (!IsPrimitive(result))
            {
                throw new TypeError("@@toPrimitive must return a primitive value.");
            }

            return true;
        }

        private static bool TryInvokeOrdinaryToPrimitive(
            object receiver,
            string hint,
            out object? result,
            out bool attempted)
        {
            attempted = false;
            var methodNames = string.Equals(hint, "string", StringComparison.Ordinal)
                ? new[] { "toString", "valueOf" }
                : new[] { "valueOf", "toString" };

            foreach (var methodName in methodNames)
            {
                var member = ObjectRuntime.GetProperty(receiver, methodName);
                if (!IsCallable(member))
                {
                    continue;
                }

                attempted = true;
                result = InvokeWithThis(receiver, member!);
                if (IsPrimitive(result))
                {
                    return true;
                }
            }

            result = null;
            return false;
        }

        private static object? InvokeWithThis(object receiver, object callable, params object?[] args)
            => CallableOperations.Call(callable, receiver, args);

        private static bool IsCallable(object? value)
            => CallableOperations.IsCallable(value);

        internal static bool IsPrimitive(object? value)
        {
            if (value is null || value is JsNull)
            {
                return true;
            }

            if (value is string || value is Symbol || value is BigInteger)
            {
                return true;
            }

            return value.GetType().IsValueType;
        }
    }
}
