using System;
using System.Collections.Generic;

namespace JavaScriptRuntime
{
    [IntrinsicObject("ObjectRuntime")]
    /// <summary>
    /// Low-level object runtime surface.
    /// Runtime helpers live here while JavaScript Object built-ins stay on <see cref="Object"/>.
    /// </summary>
    public static partial class ObjectRuntime
    {
        internal static bool TryGetOwnValue(object target, string key, out object? value)
        {
            if (target is JsObject jsObject)
            {
                return jsObject.TryGetOwnPropertyValue(key, out value);
            }

            value = null;
            return false;
        }

        internal static bool HasOwnValue(object target, string key)
        {
            if (target is JsObject jsObject)
            {
                return jsObject.HasOwnPropertyValue(key);
            }

            return false;
        }

        public static bool HasOwnPropertyOverride(object target, string key)
        {
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(key);

            return HasOwnValue(target, key)
                || PropertyDescriptorStore.GetOwnLookup(target, key, out _) != PropertyDescriptorLookup.None;
        }

        public static bool HasOwnIntrinsicMemberOverride(
            object target,
            string key)
        {
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(key);

            return target is JsObject jsObject
                && jsObject.HasOwnPropertyValue(key);
        }

        internal static bool TrySetOwnValue(object target, string key, object? value)
        {
            if (target is JsObject jsObject)
            {
                return jsObject.SetOwnPropertyValue(key, value);
            }

            return false;
        }

        internal static IEnumerable<string> GetOwnKeys(object target)
        {
            if (target is JsObject jsObject)
            {
                return jsObject.GetOwnPropertyKeys();
            }

            return System.Array.Empty<string>();
        }

        public static object? GetGlobalBindingValue(string name)
        {
            if (TryGetGlobalLexicalBinding(name, out var lexical) && lexical is not null)
            {
                if (!lexical.Initialized)
                {
                    throw new ReferenceError($"Cannot access '{name}' before initialization");
                }
                return lexical.Value;
            }
            if (!HasGlobalBinding(name))
            {
                throw new ReferenceError($"{name} is not defined");
            }

            return GetProperty(GlobalThis.globalThis, name);
        }

        public static object? SetGlobalBindingValue(string name, object? value, bool strict)
        {
            if (TryGetGlobalLexicalBinding(name, out var lexical) && lexical is not null)
            {
                return SetGlobalLexicalBindingValue(lexical, name, value);
            }
            if (strict && !HasGlobalBinding(name))
            {
                throw new ReferenceError($"{name} is not defined");
            }

            return SetProperty(GlobalThis.globalThis, name, value, throwOnError: strict);
        }

        public static object? ResolveStrictGlobalAssignmentTarget(string name)
        {
            if (TryGetGlobalLexicalBinding(name, out var lexical))
            {
                return lexical;
            }
            var global = GlobalThis.globalThis;
            return HasProperty(global, name) ? global : null;
        }

        public static object? SetResolvedStrictGlobalBindingValue(object? target, string name, object? value)
            => target switch
            {
                ScriptLexicalBinding lexical => SetGlobalLexicalBindingValue(lexical, name, value),
                _ when target is not null && HasProperty(target, name) => SetProperty(target, name, value, throwOnError: true),
                _ => throw new ReferenceError($"{name} is not defined")
            };

        private static object? SetGlobalLexicalBindingValue(ScriptLexicalBinding lexical, string name, object? value)
        {
            if (!lexical.Initialized)
            {
                throw new ReferenceError($"Cannot access '{name}' before initialization");
            }
            if (lexical.Immutable)
            {
                throw new TypeError("Assignment to constant variable.");
            }
            lexical.Value = value;
            return value;
        }

        public static void EnsureGlobalVarBinding(string name)
            => EnsureGlobalVarBindingCore(name, configurable: false);

        private static void EnsureGlobalVarBindingCore(string name, bool configurable)
        {
            var global = GlobalThis.globalThis;
            if (TryGetOwnPropertyDescriptor(global, name, out _))
            {
                return;
            }

            var descriptor = new JsObject();
            descriptor["value"] = null;
            descriptor["writable"] = true;
            descriptor["enumerable"] = true;
            descriptor["configurable"] = configurable;
            defineProperty(global, name, descriptor);
        }

        public static bool DeleteGlobalBinding(string name)
        {
            if (TryGetGlobalLexicalBinding(name, out _))
            {
                return false;
            }
            if (!HasGlobalBinding(name))
            {
                return true;
            }

            var deleted = DeletePropertyNonStrict(GlobalThis.globalThis, name);
            if (deleted)
            {
                RuntimeExecutionContext.CurrentOrOverride?.GlobalVarDeclaredNames.Remove(name);
            }
            return deleted;
        }

        public static string TypeOfGlobalBinding(string name)
        {
            if (TryGetGlobalLexicalBinding(name, out _))
            {
                return TypeUtilities.Typeof(GetGlobalBindingValue(name));
            }
            if (!HasGlobalBinding(name))
            {
                return "undefined";
            }

            return TypeUtilities.Typeof(GetProperty(GlobalThis.globalThis, name));
        }

        public static object DefineObjectLiteralDataProperty(object target, object? prop, object? value)
        {
            var key = ToPropertyKeyString(prop);
            ConfigureFunctionNameFromPropertyKey(ToExternalPropertyKey(key), value);
            return DefineDataPropertyCore(
                target,
                key,
                value,
                static (jsObject, key, objectValue) => jsObject.SetObject(key, objectValue),
                enumerable: true);
        }

        public static object DefineObjectLiteralDataPropertyWithoutNameInference(object target, object? prop, object? value)
            => DefineDataPropertyCore(
                target,
                ToPropertyKeyString(prop),
                value,
                static (jsObject, key, objectValue) => jsObject.SetObject(key, objectValue),
                enumerable: true);

        public static object DefineObjectLiteralDataProperty(object target, string prop, double value)
            => DefineDataPropertyCore(
                target,
                prop,
                value,
                static (jsObject, key, numberValue) => jsObject.SetNumber(key, numberValue),
                enumerable: true);

        public static object DefineObjectLiteralDataProperty(object target, string prop, bool value)
            => DefineDataPropertyCore(
                target,
                prop,
                value,
                static (jsObject, key, boolValue) => jsObject.SetBoolean(key, boolValue),
                enumerable: true);

        public static object DefineObjectLiteralDataProperty(object target, string prop, object? value)
        {
            ConfigureFunctionNameFromPropertyKey(ToExternalPropertyKey(prop), value);
            return DefineDataPropertyCore(
                target,
                prop,
                value,
                static (jsObject, key, objectValue) => jsObject.SetObject(key, objectValue),
                enumerable: true);
        }

        public static object SetObjectLiteralPrototype(object target, object? value)
        {
            // Object literal __proto__ only mutates [[Prototype]] for object-or-null values;
            // non-object primitives, including Symbol values, are ignored and do not create a property.
            if (value is JsNull || (value is not Symbol && TypeUtilities.IsConstructorReturnOverride(value)))
            {
                PrototypeChain.SetPrototype(target, value);
            }

            return target;
        }

        public static object? ValidateClassHeritage(object? heritage)
            => RuntimeServices.ValidateClassHeritage(heritage);

        public static object ValidateDirectClassPrivateMethodReceiver(object? receiver, Type ownerType)
            => RuntimeServices.ValidateDirectClassPrivateMethodReceiver(receiver, ownerType);

        public static bool DeleteSuperProperty()
            => throw new ReferenceError("Cannot delete a super property");

        public static object? GetSuperProperty(string propertyName)
        {
            var receiver = RuntimeServices.GetCurrentLexicalSuperPropertyReceiver();
            return GetSuperProperty(GetSuperPropertyBase(), receiver, propertyName);
        }

        public static object? GetSuperProperty(object prototypeValue, object? receiver, object? propertyKey)
        {
            var prototype = RequireObjectCoercible(prototypeValue);
            var propertyName = ToPropertyKeyString(propertyKey);

            if (TryGetOwnPropertyValue(prototype, propertyName, receiver!, out var value)
                || TryGetInheritedPropertyValue(prototype, propertyName, receiver!, out value))
            {
                return value;
            }

            return GetProperty(prototype, propertyName);
        }

        public static object? CallSuperMember(string propertyName, object?[] arguments)
        {
            var method = GetSuperProperty(propertyName);
            var receiver = RuntimeServices.GetCurrentLexicalSuperPropertyReceiver();
            return CallableOperations.Call(method, receiver, arguments);
        }

        public static object GetSuperPropertyBase()
        {
            var homeObject = RuntimeServices.GetCurrentSuperPropertyHomeObject();
            if (homeObject is null or JsNull)
            {
                throw new TypeError("Super object is unavailable");
            }
            return PrototypeChain.GetPrototypeOrNull(homeObject)
                ?? JsNull.Null;
        }

        public static object? SetSuperProperty(object prototype, object? receiver, string propertyName, object? value)
            => SetSuperProperty(prototype, receiver, propertyName, value, strict: true);

        public static object? SetSuperProperty(object prototype, object? receiver, object? propertyName, object? value, bool strict)
        {
            RequireObjectCoercible(prototype);
            if (!ReflectSet(prototype, propertyName!, value, receiver) && strict)
            {
                throw new TypeError($"Cannot assign to super property '{propertyName}'");
            }
            return value;
        }

        public static object DefineObjectLiteralAccessorProperty(object target, object? prop, object? getter, object? setter)
            => DefineAccessorProperty(target, prop, getter, setter, enumerable: true, createDictionarySlot: true);

        public static object DefineClassElementDataProperty(object target, object? prop, object? value)
        {
            var key = ToPropertyKeyString(prop);
            EnsureClassElementCanBeDefined(target, key);
            ConfigureFunctionNameFromPropertyKey(ToExternalPropertyKey(key), value);
            return DefineDataPropertyCore(
                target,
                key,
                value,
                static (jsObject, key, objectValue) => jsObject.SetObject(key, objectValue),
                enumerable: false);
        }

        public static object DefineClassMethodDataProperty(object[] args)
        {
            if (args.Length != 11)
            {
                throw new ArgumentException("Class method definition requires 11 arguments.", nameof(args));
            }

            return RuntimeServices.DefineClassMethodDataProperty(
                args[0],
                args[1],
                args[2],
                args[3],
                args[4],
                args[5],
                args[6],
                args[7],
                args[8],
                args[9],
                args[10]);
        }

        public static object RegisterLazyClassMethodDataProperty(object[] args)
        {
            if (args.Length != 10)
            {
                throw new ArgumentException("Lazy class method definition requires 10 arguments.", nameof(args));
            }

            return RuntimeServices.RegisterLazyClassMethodDataProperty(
                args[0],
                args[1],
                args[2],
                args[3],
                args[4],
                args[5],
                args[6],
                args[7],
                args[8],
                args[9]);
        }

        public static object DefineClassMethodAccessorProperty(object[] args)
        {
            if (args.Length != 12)
            {
                throw new ArgumentException("Class accessor definition requires 12 arguments.", nameof(args));
            }

            return RuntimeServices.DefineClassMethodAccessorProperty(
                args[0],
                args[1],
                args[2],
                args[3],
                args[4],
                args[5],
                args[6],
                args[7],
                args[8],
                args[9],
                args[10],
                args[11]);
        }

        public static object DefineClassFieldDataProperty(object target, object? prop, object? value)
        {
            var key = ToPropertyKeyString(prop);
            ConfigureFunctionNameFromPropertyKey(ToExternalPropertyKey(key), value);
            if (!isExtensible(target) && !hasOwn(target, key))
                throw new TypeError($"Cannot define property {key}, object is not extensible");
            if (target is IExoticJsObject)
            {
                var descriptor = new JsObject();
                descriptor.SetValue("value", value);
                descriptor.SetBoolean("writable", true);
                descriptor.SetBoolean("enumerable", true);
                descriptor.SetBoolean("configurable", true);
                defineProperty(target, key, descriptor);
                return value!;
            }
            if ((target is Type && string.Equals(key, "prototype", StringComparison.Ordinal))
                || (PropertyDescriptorStore.TryGetOwn(target, key, out var existingDescriptor)
                && existingDescriptor.Kind == JsPropertyDescriptorKind.Data
                && !existingDescriptor.Configurable))
            {
                throw new TypeError($"Cannot redefine property: {key}");
            }

            return DefineDataPropertyCore(
                target,
                key,
                value,
                static (jsObject, key, objectValue) => jsObject.SetObject(key, objectValue),
                enumerable: true);
        }

        public static object EnsureCanAddPrivateElement(object target)
        {
            if (target is Modules.ESM.ModuleNamespace)
                throw new TypeError("Cannot add a private element to a module namespace object");
            return target;
        }

        public static object DefineClassElementAccessorProperty(object target, object? prop, object? getter, object? setter)
        {
            var key = ToPropertyKeyString(prop);
            EnsureClassElementCanBeDefined(target, key);
            var propertyKey = ToExternalPropertyKey(key);
            Function.SetAccessorNameIfAnonymous(getter, propertyKey, "get");
            Function.SetAccessorNameIfAnonymous(setter, propertyKey, "set");
            return DefineAccessorProperty(target, key, getter, setter, enumerable: false, createDictionarySlot: false);
        }

        internal static void EnsureClassElementCanBeDefined(object target, string key)
        {
            if ((target is Type && string.Equals(key, "prototype", StringComparison.Ordinal))
                || (PropertyDescriptorStore.TryGetOwn(target, key, out var existing)
                    && !existing.Configurable))
            {
                throw new TypeError($"Cannot redefine property: {key}");
            }
        }

        private static object DefineAccessorProperty(
            object target,
            object? prop,
            object? getter,
            object? setter,
            bool enumerable,
            bool createDictionarySlot)
        {
            if (target is null || target is JsNull)
            {
                throw new TypeError("Cannot convert undefined or null to object");
            }

            getter =
                BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                    getter);
            setter =
                BuiltinDelegateFunctionAdapter.WrapJavaScriptVisibleValue(
                    setter);

            if (getter is not null && getter is not JsNull && !CallableOperations.IsCallable(getter))
            {
                throw new TypeError("Getter must be a function");
            }

            if (setter is not null && setter is not JsNull && !CallableOperations.IsCallable(setter))
            {
                throw new TypeError("Setter must be a function");
            }

            var key = ToPropertyKeyString(prop);
            InvalidateRegExpWellKnownSymbolFastPath(target, key);

            object? existingGetter = null;
            object? existingSetter = null;
            if (PropertyDescriptorStore.TryGetOwn(target, key, out var existing) && existing.Kind == JsPropertyDescriptorKind.Accessor)
            {
                existingGetter = existing.Get;
                existingSetter = existing.Set;
            }

            var descriptor = new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Accessor,
                Enumerable = enumerable,
                Configurable = true,
                Get = getter is null || getter is JsNull ? existingGetter : getter,
                Set = setter is null || setter is JsNull ? existingSetter : setter
            };

            if (target is JsObject jsObject)
            {
                if (!jsObject.DefineOwnProperty(key, descriptor))
                {
                    throw new TypeError($"Cannot define property: {key}");
                }
            }
            else
            {
                PropertyDescriptorStore.DefineOrUpdate(target, key, descriptor);
                if (createDictionarySlot && target is IDictionary<string, object?> dict && !dict.ContainsKey(key))
                {
                    dict[key] = null;
                }
            }

            return target;
        }

        private static object DefineDataPropertyCore<TValue>(
            object target,
            string key,
            TValue value,
            Action<JsObject, string, TValue> setJsObjectValue,
            bool enumerable)
        {
            if (target is null || target is JsNull)
            {
                throw new TypeError("Cannot convert undefined or null to object");
            }

            InvalidateRegExpWellKnownSymbolFastPath(target, key);

            if (target is JavaScriptRuntime.Proxy)
            {
                return defineProperty(target, key, CreateDataPropertyDescriptor(value, enumerable));
            }

            var descriptor = new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Value = value,
                Writable = true,
                Enumerable = enumerable,
                Configurable = true
            };

            if (target is JsObject jsObject)
            {
                if (jsObject is IExoticJsObject)
                {
                    if (!jsObject.DefineOwnProperty(key, descriptor))
                    {
                        throw new TypeError($"Cannot define property: {key}");
                    }
                }
                else if (!PropertyDescriptorStore.HasIntrinsicProperties(target) && enumerable)
                {
                    setJsObjectValue(jsObject, key, value);
                }
                else if (!jsObject.DefineOwnProperty(key, descriptor))
                {
                    throw new TypeError($"Cannot define property: {key}");
                }

                return target;
            }

            if (target is IDictionary<string, object?> dict
                && !PropertyDescriptorStore.HasIntrinsicProperties(target))
            {
                dict[key] = value;
            }

            PropertyDescriptorStore.DefineOrUpdate(target, key, descriptor);

            return target;
        }

        private static object CreateDataPropertyDescriptor(object? value, bool enumerable)
        {
            var descriptor = new JsObject();
            descriptor["value"] = value;
            descriptor["writable"] = true;
            descriptor["enumerable"] = enumerable;
            descriptor["configurable"] = true;
            return descriptor;
        }

        private static void ConfigureFunctionNameFromPropertyKey(object? propertyKey, object? value)
        {
            Function.SetInferredNameIfAnonymous(value, propertyKey);
        }

        private static bool HasGlobalBinding(string name)
        {
            var global = GlobalThis.globalThis;
            if (global is IDictionary<string, object?> dict && dict.ContainsKey(name))
            {
                return true;
            }

            return PropertyDescriptorStore.TryGetOwn(global, name, out _);
        }

        public static object? ApplyResolvedWithVarInitializer(bool withHasBinding, object withObject, string name, object? assignedValue, object? fallbackBindingValue)
        {
            if (withHasBinding)
            {
                RuntimeServices.SetWithBindingValue(withObject, name, assignedValue, strict: false);
                return fallbackBindingValue;
            }

            return assignedValue;
        }

        public static object ToObject(object? value)
            => Construct(RequireObjectCoercible(value));

        public static object RequireObjectCoercible(object? value)
            => RequireObjectCoercible<object?>(value)!;

        public static T RequireObjectCoercible<T>(T value)
        {
            if (value is null || value is JsNull)
            {
                throw new TypeError("Cannot read properties of null or undefined");
            }

            return value;
        }

        /// <summary>
        /// Implements the JavaScript <c>delete obj.prop</c> runtime semantics for this
        /// strict-mode-only runtime. Returns true if the deletion succeeds or the property
        /// is not present, and throws for non-configurable own properties.
        /// </summary>
        public static bool DeleteProperty(object? receiver, object? propName)
            => DeletePropertyCore(receiver, propName, throwOnError: true);

        public static bool DeletePropertyNonStrict(object? receiver, object? propName)
            => DeletePropertyCore(receiver, propName, throwOnError: false);

        private static bool DeletePropertyCore(object? receiver, object? propName, bool throwOnError)
        {
            if (receiver is null || receiver is JsNull)
            {
                throw new JavaScriptRuntime.TypeError("Cannot convert undefined or null to object");
            }

            var key = ToPropertyKeyString(propName);

            if (receiver is JavaScriptRuntime.Proxy proxy)
            {
                var target = proxy.GetTarget("deleteProperty");
                if (proxy.TryInvokeTrap("deleteProperty", "deleteProperty", new object?[] { target, ToExternalPropertyKey(key) }, out var trapResult))
                {
                    if (!TypeUtilities.ToBoolean(trapResult))
                    {
                        if (throwOnError)
                        {
                            throw new JavaScriptRuntime.TypeError($"Cannot delete property '{key}' of object");
                        }

                        return false;
                    }

                    if (!TryGetOwnPropertyDescriptor(target, key, out var targetDescriptor))
                    {
                        return true;
                    }

                    if (!targetDescriptor.Configurable || !isExtensible(target))
                    {
                        throw new JavaScriptRuntime.TypeError("Proxy deleteProperty trap reported an incompatible property descriptor");
                    }

                    return true;
                }

                return DeletePropertyCore(target, key, throwOnError);
            }

            if (receiver is Modules.ESM.ModuleNamespace moduleNamespace)
            {
                var deleted = moduleNamespace.DeleteOwnProperty(key);
                if (!deleted && throwOnError)
                    throw new JavaScriptRuntime.TypeError($"Cannot delete property '{key}' of object");
                return deleted;
            }

            if (TryGetOwnPropertyDescriptor(receiver, key, out var ownDescriptor)
                && !ownDescriptor.Configurable)
            {
                if (throwOnError)
                {
                    throw new JavaScriptRuntime.TypeError($"Cannot delete property '{key}' of object");
                }

                return false;
            }

            if (!throwOnError && receiver is JsObject nonStrictObject)
            {
                return nonStrictObject.DeleteOwnProperty(key);
            }

            RuntimeServices.MarkLazyClassMethodPropertyDeleted(receiver, key);

            if (receiver is JsObject jsObject)
            {
                if (!jsObject.DeleteOwnProperty(key))
                {
                    throw new JavaScriptRuntime.TypeError($"Cannot delete property '{key}' of object");
                }

                return true;
            }

            if (receiver is System.Collections.Generic.IDictionary<string, object?> dictGeneric)
            {
                if (!PropertyDescriptorStore.HasIntrinsicProperties(receiver))
                {
                    dictGeneric.Remove(key);
                }

                PropertyDescriptorStore.Delete(receiver, key);
                return true;
            }

            if (receiver is System.Collections.IDictionary dictObj)
            {
                if (!PropertyDescriptorStore.HasIntrinsicProperties(receiver) && dictObj.Contains(key))
                {
                    dictObj.Remove(key);
                    return true;
                }

                object? match = null;
                if (!PropertyDescriptorStore.HasIntrinsicProperties(receiver))
                {
                    foreach (var k in dictObj.Keys)
                    {
                        if (string.Equals(DotNet2JSConversions.ToString(k), key, StringComparison.Ordinal))
                        {
                            match = k;
                            break;
                        }
                    }

                    if (match != null)
                    {
                        dictObj.Remove(match);
                    }
                }

                PropertyDescriptorStore.Delete(receiver, key);
                return true;
            }

            // Arrays/typed arrays/strings and other CLR-backed objects: best-effort deletion.
            // We currently only materialize configurable own properties in PropertyDescriptorStore
            // for these receivers, so removing the descriptor is enough for surfaced built-ins like
            // Promise[Symbol.species].
            PropertyDescriptorStore.Delete(receiver, key);
            return true;
        }

        /// <summary>
        /// Implements the JavaScript <c>delete obj[index]</c> runtime semantics (minimal).
        /// </summary>
        public static bool DeleteItem(object? receiver, object? index)
        {
            return DeleteProperty(receiver, index);
        }

        public static bool DeleteItemNonStrict(object? receiver, object? index)
        {
            return DeletePropertyNonStrict(receiver, index);
        }

        // Determines whether a computed key should be treated as an array index.
        // We intentionally require a *canonical* decimal representation for string keys:
        //  - "0", "1", ... are indices
        //  - "01", "1.0", "-1", "length", "true" are properties
        internal static bool TryGetCanonicalArrayIndex(object index, string propName, out int intIndex)
        {
            intIndex = 0;

            switch (index)
            {
                case int ii:
                    if (ii < 0) return false;
                    intIndex = ii;
                    return true;
                case long ll:
                    if (ll < 0 || ll > int.MaxValue) return false;
                    intIndex = (int)ll;
                    return true;
                case short ss:
                    if (ss < 0) return false;
                    intIndex = ss;
                    return true;
                case byte bb:
                    intIndex = bb;
                    return true;
                case double dd:
                    if (double.IsNaN(dd) || double.IsInfinity(dd)) return false;
                    if (dd < 0 || dd > int.MaxValue) return false;
                    if (!double.IsInteger(dd)) return false;
                    intIndex = (int)dd;
                    return true;
                case float ff:
                    if (float.IsNaN(ff) || float.IsInfinity(ff)) return false;
                    if (ff < 0 || ff > int.MaxValue) return false;
                    if (!float.IsInteger(ff)) return false;
                    intIndex = (int)ff;
                    return true;
                case string s:
                    return TryParseCanonicalIndexString(s, out intIndex);
            }

            // Fallback: try the ToPropertyKey string representation.
            return TryParseCanonicalIndexString(propName, out intIndex);
        }

        internal static bool TryParseCanonicalIndexString(string s, out int parsed)
            => CanonicalArrayIndex.TryParseInt32(s, out parsed);

        internal static bool TryParseCanonicalArrayIndexUInt(string s, out uint parsed)
            => CanonicalArrayIndex.TryParse(s, out parsed);

        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static bool TryGetCanonicalInt32Index(double index, out int intIndex)
        {
            if (!double.IsNaN(index)
                && !double.IsInfinity(index)
                && index % 1.0 == 0.0
                && index >= 0
                && index <= int.MaxValue)
            {
                intIndex = (int)index;
                return true;
            }

            intIndex = 0;
            return false;
        }

        // Array branches in the numeric overloads below are intentional: they
        // preserve dense element access without allocating or parsing string keys.
        public static object GetItem(object obj, object index)
        {
            if (obj is null || obj is JsNull)
            {
                throw new TypeError("Cannot read properties of null or undefined");
            }

            // Boxed numeric indices take the numeric fast path, which avoids
            // materializing the property key string for dense array reads.
            if (index is double doubleIndex)
            {
                return GetItem(obj, doubleIndex);
            }

            if (index is int int32Index)
            {
                return GetItem(obj, (double)int32Index);
            }

            var propName = ToPropertyKeyString(index);

            if (IsRestrictedFunctionPrototypeProperty(obj, propName))
            {
                throw new TypeError($"Cannot access restricted function property '{propName}'");
            }

            // Proxy get trap: treat item access as property access using ToPropertyKey
            if (obj is JavaScriptRuntime.Proxy)
            {
                return GetProperty(obj, propName)!;
            }

            // Symbol keys are always properties.
            if (index is Symbol)
            {
                return GetProperty(obj, propName)!;
            }

            bool isIndex = TryGetCanonicalArrayIndex(index, propName, out int intIndex);

            // String: return character at index as a 1-length string
            if (obj is string str)
            {
                if (!isIndex)
                {
                    return GetProperty(obj, propName)!;
                }
                if (intIndex < 0 || intIndex >= str.Length)
                {
                    return null!; // undefined
                }
                return JavaScriptRuntime.String.CharToStringFast(str[intIndex]);
            }

            if (obj is Array array)
            {
                if (!isIndex)
                {
                    return GetProperty(array, propName)!;
                }
                if (PropertyDescriptorStore.HasAny(array)
                    && PropertyDescriptorStore.GetOwnLookupCore(array, propName, out _) != PropertyDescriptorLookup.None)
                {
                    return GetProperty(array, propName)!;
                }
                if (intIndex < 0 || intIndex >= array.Count || !array.HasOwnIndex(intIndex))
                {
                    return GetProperty(array, propName)!;
                }
                return array[intIndex]!;
            }
            else if (obj is ArgumentsObject argumentsObject
                && PropertyDescriptorStore.GetOwnLookupCore(
                    argumentsObject,
                    propName,
                    out _) == PropertyDescriptorLookup.None
                && argumentsObject.TryGetValue(propName, out var argumentsValue))
            {
                return argumentsValue!;
            }
            // Ordinary object: numeric index coerces to a property-name string per JS ToPropertyKey.
            else if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                return GetProperty(obj, propName)!;
            }
            else if (obj is TypedArrayBase typedArray)
            {
                if (!isIndex)
                {
                    return GetProperty(typedArray, propName)!;
                }

                return typedArray[(double)intIndex];
            }
            else if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!isIndex)
                {
                    return GetProperty(buffer, propName)!;
                }
                // Reads outside bounds return undefined per Node.js Buffer semantics
                return buffer[(double)intIndex]!;
            }
            else
            {
                // Generic object index access: treat index as a property key (JS ToPropertyKey -> string)
                // and fall back to dynamic property lookup (public fields/properties and host objects).
                return GetProperty(obj, propName)!;
            }
        }

        public static object GetItem(object obj, double index)
        {
            if (obj is null || obj is JsNull)
            {
                throw new TypeError("Cannot read properties of null or undefined");
            }

            // Proxy get trap: numeric index coerces to property key
            if (obj is JavaScriptRuntime.Proxy)
            {
                var propName = ToPropertyKeyString(index);
                return GetProperty(obj, propName)!;
            }

            // String: return character at index as a 1-length string
            if (obj is string str)
            {
                if (!TryGetCanonicalInt32Index(index, out var intIndex))
                {
                    return GetProperty(obj, ToPropertyKeyString(index))!;
                }

                if (intIndex < 0 || intIndex >= str.Length)
                {
                    return null!; // undefined
                }
                return JavaScriptRuntime.String.CharToStringFast(str[intIndex]);
            }

            if (obj is Array array)
            {
                if (TryGetCanonicalInt32Index(index, out var intIndex))
                {
                    if (PropertyDescriptorStore.HasAny(array))
                    {
                        var arrayIndexKey = intIndex.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
                        if (PropertyDescriptorStore.GetOwnLookupCore(array, arrayIndexKey, out _) != PropertyDescriptorLookup.None)
                        {
                            return GetProperty(array, arrayIndexKey)!;
                        }
                    }

                    if (intIndex >= array.Count)
                    {
                        var arrayIndexKey = intIndex.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
                        return GetProperty(array, arrayIndexKey)!;
                    }

                    if (!array.HasOwnIndex(intIndex))
                    {
                        var arrayIndexKey = intIndex.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
                        return GetProperty(array, arrayIndexKey)!;
                    }

                    return array[intIndex]!;
                }

                intIndex = (int)index;
                var propName = ToPropertyKeyString(index);
                if (PropertyDescriptorStore.GetOwnLookupCore(array, propName, out _) != PropertyDescriptorLookup.None)
                {
                    return GetProperty(array, propName)!;
                }
                if (intIndex < 0 || intIndex >= array.Count || !array.HasOwnIndex(intIndex))
                {
                    return GetProperty(array, propName)!;
                }
                return array[intIndex]!;
            }
            else if (obj is ArgumentsObject argumentsObject)
            {
                var propName = ToPropertyKeyString(index);
                if (PropertyDescriptorStore.GetOwnLookupCore(
                        argumentsObject,
                        propName,
                        out _) == PropertyDescriptorLookup.None
                    && argumentsObject.TryGetValue(propName, out var argumentsValue))
                {
                    return argumentsValue!;
                }

                return GetProperty(obj, propName)!;
            }
            else if (obj is TypedArrayBase typedArray)
            {
                return typedArray.GetElementOrUndefinedForPropertyAccess(index)!;
            }
            // Ordinary object: numeric index coerces to a property-name string per JS ToPropertyKey.
            else if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                var propName = ToPropertyKeyString(index);
                return GetProperty(obj, propName)!;
            }
            else if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!TryGetCanonicalInt32Index(index, out _))
                {
                    if (!double.IsInteger(index))
                    {
                        var propName = ToPropertyKeyString(index);
                        return GetProperty(buffer, propName)!;
                    }

                    return null!;
                }

                // Reads outside bounds return undefined per Node.js Buffer semantics
                return buffer[index]!;
            }
            else
            {
                // Generic object index access: treat index as a property key (JS ToPropertyKey -> string)
                // and fall back to dynamic property lookup (public fields/properties and host objects).
                var propName = ToPropertyKeyString(index);
                return GetProperty(obj, propName)!;
            }
        }

        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static object GetStringElementWithFallback(
            object receiver,
            double index)
        {
            if (receiver is string value
                && TryGetCanonicalInt32Index(index, out var intIndex)
                && (uint)intIndex < (uint)value.Length)
            {
                return JavaScriptRuntime.String.CharToStringFast(
                    value[intIndex]);
            }

            return GetItem(receiver, index);
        }

        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static double GetArrayLengthWithFallback(
            object receiver)
        {
            if (receiver is Array array)
            {
                return array.length;
            }

            return TypeUtilities.ToNumber(
                GetItem(receiver, "length"));
        }

        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static object GetArrayElementWithFallback(
            object receiver,
            double index)
        {
            if (receiver is Array array)
            {
                return array[index]!;
            }

            return GetItem(receiver, index);
        }

        /// <summary>
        /// Fast-path overload for string key reads.
        /// Avoids boxing at the call site when the compiler has proven the key is a string.
        /// Skips ToPropertyKeyString/Symbol checks and directly tests the canonical index string path.
        /// </summary>
        public static object GetItem(object obj, string key)
        {
            if (obj is null || obj is JsNull)
            {
                throw new TypeError("Cannot read properties of null or undefined");
            }

            if (IsRestrictedFunctionPrototypeProperty(obj, key))
            {
                throw new TypeError($"Cannot access restricted function property '{key}'");
            }

            // Proxy get trap: treat item access as property access
            if (obj is JavaScriptRuntime.Proxy)
            {
                return GetProperty(obj, key)!;
            }

            bool isIndex = TryParseCanonicalIndexString(key, out int intIndex);

            // String: return character at index as a 1-length string
            if (obj is string str)
            {
                if (!isIndex)
                {
                    return GetProperty(obj, key)!;
                }
                if (intIndex < 0 || intIndex >= str.Length)
                {
                    return null!; // undefined
                }
                return JavaScriptRuntime.String.CharToStringFast(str[intIndex]);
            }

            if (obj is Array array)
            {
                if (!isIndex)
                {
                    return GetProperty(array, key)!;
                }
                if (PropertyDescriptorStore.HasAny(array)
                    && PropertyDescriptorStore.GetOwnLookupCore(array, key, out _) != PropertyDescriptorLookup.None)
                {
                    return GetProperty(array, key)!;
                }
                if (intIndex < 0 || intIndex >= array.Count || !array.HasOwnIndex(intIndex))
                {
                    return GetProperty(array, key)!;
                }
                return array[intIndex]!;
            }
            else if (obj is ArgumentsObject argumentsObject
                && PropertyDescriptorStore.GetOwnLookupCore(
                    argumentsObject,
                    key,
                    out _) == PropertyDescriptorLookup.None
                && argumentsObject.TryGetValue(key, out var argumentsValue))
            {
                return argumentsValue!;
            }
            // Ordinary object: key is already a string property.
            else if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                return GetProperty(obj, key)!;
            }
            else if (obj is TypedArrayBase typedArray)
            {
                if (!isIndex)
                {
                    return GetProperty(typedArray, key)!;
                }

                return typedArray[(double)intIndex];
            }
            else if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!isIndex)
                {
                    return GetProperty(buffer, key)!;
                }
                // Reads outside bounds return undefined per Node.js Buffer semantics
                return buffer[(double)intIndex]!;
            }
            else
            {
                return GetProperty(obj, key)!;
            }
        }

        /// <summary>
        /// Gets an item from an object and converts the result to a number (double).
        /// Provides fast paths for Array and typed-array receivers that avoid boxing the element value.
        /// For all other receivers, falls back to TypeUtilities.ToNumber(GetItem(obj, index)).
        /// </summary>
        public static double GetItemAsNumber(object obj, double index)
        {
            if (obj is Array array)
            {
                return array.GetItemAsNumber(index);
            }

            if (obj is TypedArrayBase typedArray)
            {
                return typedArray[index];
            }

            return TypeUtilities.ToNumber(GetItem(obj, index));
        }

        /// <summary>
        /// Gets an item from an object and converts the result to a number (double).
        /// Provides fast paths for Array and typed-array receivers that avoid boxing the element value.
        /// For all other receivers, falls back to TypeUtilities.ToNumber(GetItem(obj, index)).
        /// </summary>
        public static double GetItemAsNumber(object obj, object index)
        {
            if (index is string key)
            {
                return GetItemAsNumber(obj, key);
            }

            if (obj is Array array && index is double arrayIndex)
            {
                return array.GetItemAsNumber(arrayIndex);
            }

            if (obj is TypedArrayBase typedArray && index is double d)
            {
                return typedArray[d];
            }

            return TypeUtilities.ToNumber(GetItem(obj, index));
        }

        /// <summary>
        /// Fast-path overload for string key reads that returns an unboxed number.
        /// Avoids boxing at the call site when the compiler has proven the key is a string
        /// and the result is consumed as a number. Reads ordinary numeric slots without boxing.
        /// </summary>
        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static double GetItemAsNumber(object obj, string key)
        {
            if (obj is not null
                && obj.GetType() == typeof(JsObject)
                && !MayBeStringObjectIndex(key))
            {
                var ordinaryObject = (JsObject)obj;
                if (!ordinaryObject.IsFunctionPrototype
                    && ordinaryObject.TryGetOwnNumberValue(key, out var value))
                {
                    return value;
                }
            }

            return TypeUtilities.ToNumber(GetItem(obj!, key));
        }

        public static JsValue GetItemValue(object obj, double index)
            => obj is Array array
                ? array.GetItemValue(index)
                : GetItemValue(obj, DotNet2JSConversions.ToString(index));

        public static JsValue GetItemValue(object obj, object index)
            => index switch
            {
                string key => GetItemValue(obj, key),
                double number => GetItemValue(obj, number),
                _ => JsValue.FromObject(GetItem(obj, index))
            };

        public static JsValue GetItemValue(object obj, string key)
        {
            if (obj is not null
                && obj.GetType() == typeof(JsObject)
                && (!MayBeStringObjectIndex(key) || !TryGetStringObjectValue(obj, out _)))
            {
                var ordinaryObject = (JsObject)obj;
                if (!ordinaryObject.IsFunctionPrototype
                    && ordinaryObject.TryGetOwnValue(key, out var value))
                {
                    return value;
                }
            }

            return JsValue.FromObject(GetItem(obj!, key));
        }

        /// <summary>
        /// Sets an item on an object by index/key.
        /// Used by codegen for computed member assignment and property assignment.
        /// Returns the assigned value to match JavaScript assignment expression semantics.
        /// </summary>
        public static object? SetItem(object? obj, object index, object? value)
            => SetItem(obj, index, value, throwOnError: true);

        public static object? SetItem(object? obj, object index, object? value, bool throwOnError)
        {
            if (obj is null)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null or undefined");
            }

            if (obj is JsNull)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null");
            }

            var propName = ToPropertyKeyString(index);
            bool isIndex = TryGetCanonicalArrayIndex(index, propName, out int intIndex);

            // Proxy set trap
            if (obj is JavaScriptRuntime.Proxy)
            {
                return SetProperty(obj, propName, value, throwOnError);
            }

            // String own indices are immutable, but inherited setters still apply.
            if (obj is string)
            {
                return SetProperty(obj, propName, value, throwOnError);
            }

            // JS Array index assignment
            if (obj is Array array)
            {
                if (!isIndex)
                {
                    // Non-index keys behave like properties in JS (e.g. "length").
                    return SetProperty(array, propName, value, throwOnError);
                }

                array.TrySetIndexValue(intIndex, value, throwOnError);
                return value;
            }

            if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                return SetProperty(obj, propName, value, throwOnError);
            }

            // Typed arrays: coerce and store when in-bounds
            if (obj is TypedArrayBase typedArray)
            {
                if (!isIndex)
                {
                    return SetProperty(typedArray, propName, value, throwOnError);
                }

                typedArray[(double)intIndex] = JavaScriptRuntime.TypeUtilities.ToNumber(value);
                return value;
            }

            // Buffer: coerce and store when in-bounds
            if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!isIndex)
                {
                    return SetProperty(buffer, propName, value, throwOnError);
                }
                // Buffer indexer expects numeric value
                buffer[(double)intIndex] = value;
                return value;
            }

            // Generic object: treat as property assignment (ToPropertyKey -> string)
            return SetProperty(obj, propName, value, throwOnError);
        }

        /// <summary>
        /// Fast-path overload for numeric indices and object values.
        /// Avoids boxing the index while preserving the generic value and assignment result.
        /// </summary>
        public static object? SetItem(object? obj, double index, object? value)
            => SetItem(obj, index, value, throwOnError: true);

        public static object? SetItem(object? obj, double index, object? value, bool throwOnError)
        {
            if (obj is null)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null or undefined");
            }

            if (obj is JsNull)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null");
            }

            var isCanonicalArrayIndex = TryGetCanonicalInt32Index(index, out var intIndex);

            if (obj is JavaScriptRuntime.Proxy)
            {
                return SetProperty(
                    obj,
                    DotNet2JSConversions.ToString(index),
                    value,
                    throwOnError);
            }

            if (obj is string)
            {
                return SetProperty(obj, DotNet2JSConversions.ToString(index), value, throwOnError);
            }

            if (obj is Array array)
            {
                if (!isCanonicalArrayIndex)
                {
                    return SetProperty(
                        array,
                        DotNet2JSConversions.ToString(index),
                        value,
                        throwOnError);
                }

                array.TrySetIndexValue(intIndex, value, throwOnError);
                return value;
            }

            if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                return SetProperty(
                    obj,
                    DotNet2JSConversions.ToString(index),
                    value,
                    throwOnError);
            }

            if (obj is TypedArrayBase typedArray)
            {
                if (!isCanonicalArrayIndex)
                {
                    return SetProperty(
                        typedArray,
                        DotNet2JSConversions.ToString(index),
                        value,
                        throwOnError);
                }

                typedArray[(double)intIndex] = TypeUtilities.ToNumber(value);
                return value;
            }

            if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!isCanonicalArrayIndex)
                {
                    return SetProperty(
                        buffer,
                        DotNet2JSConversions.ToString(index),
                        value,
                        throwOnError);
                }

                buffer[(double)intIndex] = value;
                return value;
            }

            return SetProperty(
                obj,
                DotNet2JSConversions.ToString(index),
                value,
                throwOnError);
        }

        /// <summary>
        /// Fast-path overload for string key writes.
        /// Avoids boxing at the call site when the compiler has proven the key is a string.
        /// Skips ToPropertyKeyString/Symbol checks and directly tests the canonical index string path.
        /// Returns the assigned value to match JavaScript assignment expression semantics.
        /// </summary>
        public static object? SetItem(object? obj, string key, object? value)
            => SetItem(obj, key, value, throwOnError: true);

        public static object? SetItem(object? obj, string key, object? value, bool throwOnError)
        {
            if (obj is null)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null or undefined");
            }

            if (obj is JsNull)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null");
            }

            // Proxy set trap
            if (obj is JavaScriptRuntime.Proxy)
            {
                return SetProperty(obj, key, value, throwOnError);
            }

            // String own indices are immutable, but inherited setters still apply.
            if (obj is string)
            {
                return SetProperty(obj, key, value, throwOnError);
            }

            bool isIndex = TryParseCanonicalIndexString(key, out int intIndex);

            // JS Array index assignment
            if (obj is Array array)
            {
                if (!isIndex)
                {
                    return SetProperty(array, key, value, throwOnError);
                }

                array.TrySetIndexValue(intIndex, value, throwOnError);
                return value;
            }

            if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                return SetProperty(obj, key, value, throwOnError);
            }

            // Typed arrays: coerce and store when in-bounds
            if (obj is TypedArrayBase typedArray)
            {
                if (!isIndex)
                {
                    return SetProperty(typedArray, key, value, throwOnError);
                }

                typedArray[(double)intIndex] = JavaScriptRuntime.TypeUtilities.ToNumber(value);
                return value;
            }

            // Buffer: coerce and store when in-bounds
            if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!isIndex)
                {
                    return SetProperty(buffer, key, value, throwOnError);
                }
                // Buffer indexer expects numeric value
                buffer[(double)intIndex] = value;
                return value;
            }

            // Generic object: treat as property assignment
            return SetProperty(obj, key, value, throwOnError);
        }

        /// <summary>
        /// Fast-path overload for string key writes with numeric values.
        /// Avoids boxing at the call site when the compiler has an unboxed double.
        /// Returns the assigned value to match JavaScript assignment expression semantics.
        /// </summary>
        public static object? SetItem(object? obj, string key, double value)
            => SetItem(obj, key, value, throwOnError: true);

        public static object? SetItem(object? obj, string key, double value, bool throwOnError)
        {
            if (obj is null)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null or undefined");
            }

            if (obj is JsNull)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null");
            }

            // Proxy set trap
            if (obj is JavaScriptRuntime.Proxy)
            {
                return SetProperty(obj, key, value, throwOnError);
            }

            // String own indices are immutable, but inherited setters still apply.
            if (obj is string)
            {
                return SetProperty(obj, key, value, throwOnError);
            }

            bool isIndex = TryParseCanonicalIndexString(key, out int intIndex);

            // JS Array index assignment
            if (obj is Array array)
            {
                if (!isIndex)
                {
                    return SetProperty(array, key, value, throwOnError);
                }

                array.TrySetIndexValue(intIndex, value, throwOnError);
                return value;
            }

            if (obj is JsObject && obj is not JavaScriptRuntime.Node.Buffer)
            {
                return SetProperty(obj, key, value, throwOnError);
            }

            // Typed arrays: value is already numeric.
            if (obj is TypedArrayBase typedArray)
            {
                if (!isIndex)
                {
                    return SetProperty(typedArray, key, value, throwOnError);
                }

                typedArray[(double)intIndex] = value;
                return value;
            }

            // Buffer: value is already numeric.
            if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (!isIndex)
                {
                    return SetProperty(buffer, key, value, throwOnError);
                }
                buffer[(double)intIndex] = value;
                return value;
            }

            // Generic object: treat as property assignment
            return SetProperty(obj, key, value, throwOnError);
        }

        /// <summary>
        /// Fast-path overload for numeric index and numeric value.
        /// Avoids boxing at the call site when the compiler has unboxed doubles.
        /// Returns the assigned value (boxed) to match JavaScript assignment expression semantics.
        /// </summary>
        public static object SetItem(object? obj, double index, double value)
            => SetItem(obj, index, value, throwOnError: true);

        public static object SetItem(object? obj, double index, double value, bool throwOnError)
        {
            SetItemNumber(obj, index, value, throwOnError);
            return value;
        }

        public static void SetItemNumber(object? obj, double index, double value, bool throwOnError)
        {
            if (obj is null)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null or undefined");
            }

            if (obj is JsNull)
            {
                throw new JavaScriptRuntime.TypeError("Cannot set properties of null");
            }

            var isCanonicalArrayIndex = TryGetCanonicalInt32Index(index, out var intIndex);

            // String own indices are immutable, but inherited setters still apply.
            if (obj is string)
            {
                SetProperty(obj, DotNet2JSConversions.ToString(index), value, throwOnError);
                return;
            }

            // JS Array index assignment
            if (obj is Array array)
            {
                if (!isCanonicalArrayIndex)
                {
                    var nonCanonicalIndexKey = DotNet2JSConversions.ToString(index);
                    SetProperty(array, nonCanonicalIndexKey, value, throwOnError);
                    return;
                }

                array.TrySetIndexNumber(intIndex, value, throwOnError);
                return;
            }

            // Typed arrays: only use element write path if index is finite, integer, and in-bounds.
            // Otherwise treat as no-op (typed arrays do not store non-integer-index properties).
            if (obj is TypedArrayBase typedArray)
            {
                if (isCanonicalArrayIndex)
                {
                    if (intIndex < (int)typedArray.length)
                    {
                        typedArray.SetFromDouble(intIndex, value);
                    }
                }
                return;
            }

            // Buffer: only use element write path if index is finite, integer, and in-bounds.
            if (obj is JavaScriptRuntime.Node.Buffer buffer)
            {
                if (isCanonicalArrayIndex)
                {
                    if (intIndex < (int)buffer.length)
                    {
                        buffer[(double)intIndex] = value;
                    }
                }
                return;
            }

            // Fallback: treat numeric index as a property key string.
            SetProperty(obj, DotNet2JSConversions.ToString(index), value, throwOnError);
        }

        /// <summary>
        /// Dynamic indexed / computed property assignment used when the compiler
        /// cannot statically bind an Array or typed-array element store. Returns the
        /// assigned value (boxed) to match JavaScript assignment expression result.
        /// Supports:
        ///  - JavaScriptRuntime.Array (List<object>) with numeric index (expands with nulls)
        ///  - JavaScriptRuntime.TypedArrayBase (ignored if OOB)
        ///  - Fallback: throws for unsupported receiver types.
        /// </summary>
        public static object? AssignItem(object receiver, object index, object value)
        {
            if (receiver == null) throw new ArgumentNullException(nameof(receiver));

            var indexKey = ToPropertyKeyString(index);
            if (!TryGetCanonicalArrayIndex(index, indexKey, out var i))
            {
                if (receiver is Array jsArrayLike)
                {
                    SetProperty(jsArrayLike, indexKey, value);
                    return value;
                }

                return value;
            }

            if (receiver is Array jsArray)
            {
                jsArray.TrySetIndexValue(i, value, throwOnError: true);
                return value;
            }
            if (receiver is TypedArrayBase typedArray)
            {
                if (i < typedArray.length)
                {
                    typedArray[(double)i] = TypeUtilities.ToNumber(value);
                }
                return value;
            }

            // Future: object / expando numeric property assignment
            throw new NotSupportedException($"AssignItem not supported for receiver type '{receiver.GetType().FullName}'");
        }
    }
}
