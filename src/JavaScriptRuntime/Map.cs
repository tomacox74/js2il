using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace JavaScriptRuntime
{
    [IntrinsicObject("Map")]
    public sealed class Map : JsObject, IEnumerable<object[]>
    {
        private static readonly BuiltinFunction0 _prototypeEntriesValue = PrototypeEntries;
        private static readonly BuiltinFunction2 _groupByValue =
            static (_, items, callback) => groupBy(items, callback);

        /// <summary>Realm-owned <c>Map Iterator prototype</c> intrinsic (issue #1824).</summary>
        internal static JsObject IteratorPrototype
            => RuntimeIntrinsics.Current.GetOrCreate(
                RuntimeIntrinsicSlot.MapIteratorPrototype,
                static () => new JsObject(),
                static prototype => InitializeIteratorPrototype(prototype));
        /// <summary>Realm-owned <c>Map.prototype</c> intrinsic (issue #1824).</summary>
        internal static JsObject Prototype
            => GetPrototype(RuntimeIntrinsics.Current);

        internal static JsObject GetPrototype(RuntimeIntrinsics intrinsics)
            => intrinsics.GetOrCreate(
                RuntimeIntrinsicSlot.MapPrototype,
                static () => new JsObject(),
                static exp => InitializePrototype(exp));
        private static readonly object NullKeySentinel = new object();
        private readonly List<object[]> _entries = new List<object[]>(); // [key, value] pairs
        private readonly Dictionary<object, int> _keyIndex = new Dictionary<object, int>(new SameValueZeroKeyComparer());
        private ConditionalWeakTable<EntryCursor, Map>? _entryCursors;

        private sealed class EntryCursor
        {
            public int Index;
        }

        private EntryCursor OpenEntryCursor()
        {
            var cursor = new EntryCursor();
            (_entryCursors ??= new()).Add(cursor, this);
            return cursor;
        }

        private void CloseEntryCursor(EntryCursor cursor)
            => _entryCursors?.Remove(cursor);

        internal static void ConfigureIntrinsicSurface(
            object constructorValue,
            RuntimeIntrinsics intrinsics)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();
            var prototypeValue = Prototype;

            GlobalThis.ConfigureBuiltinFunctionObject(constructorValue);
            Function.MarkConstructible(constructorValue);
            PrototypeChain.SetPrototype(prototypeValue, intrinsics.ObjectPrototype);
            PropertyDescriptorStore.DefineOrUpdate(constructorValue, "prototype", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = false,
                Writable = false,
                Value = prototypeValue
            });
            PropertyDescriptorStore.DefineOrUpdate(prototypeValue, "constructor", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = constructorValue
            });
            PropertyDescriptorStore.DefineOrUpdate(constructorValue, "length", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = false,
                Value = 0d
            });
            PropertyDescriptorStore.DefineOrUpdate(constructorValue, "name", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = false,
                Value = "Map"
            });
            GlobalThis.DefineSpeciesAccessorProperty(constructorValue);
            GlobalThis.DefineBuiltinFunctionProperty(constructorValue, "groupBy", _groupByValue, 2d);
        }

        private static void InitializePrototype(JsObject exp)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

            DefinePrototypeMethod(exp, "set", (BuiltinFunction2)PrototypeSet);
            DefinePrototypeMethod(exp, "get", (BuiltinFunction1)PrototypeGet);
            DefinePrototypeMethod(exp, "has", (BuiltinFunction1)PrototypeHas);
            DefinePrototypeMethod(exp, "delete", (BuiltinFunction1)PrototypeDelete);
            DefinePrototypeMethod(exp, "clear", (BuiltinFunction0)PrototypeClear);
            DefinePrototypeMethod(exp, "keys", (BuiltinFunction0)PrototypeKeys);
            DefinePrototypeMethod(exp, "values", (BuiltinFunction0)PrototypeValues);
            DefinePrototypeMethod(exp, "entries", _prototypeEntriesValue);
            DefinePrototypeMethod(exp, "forEach", (BuiltinFunction2)PrototypeForEach, 1d);
            DefinePrototypeMethod(exp, "getOrInsert", (BuiltinFunction2)PrototypeGetOrInsert, 2);
            DefinePrototypeMethod(exp, "getOrInsertComputed", (BuiltinFunction2)PrototypeGetOrInsertComputed, 2);
            PropertyDescriptorStore.DefineOrUpdate(exp, Symbol.iterator.DebugId, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = _prototypeEntriesValue
            });
            BuiltinFunction0 sizeGetter = PrototypeSizeGetter;
            Function.InitializeFunctionInstance(sizeGetter, 0d, "get size", requiresInvocationContext: false);
            Function.MarkUndefinedPrototype(sizeGetter);
            PropertyDescriptorStore.DefineOrUpdate(exp, "size", new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Accessor,
                Enumerable = false,
                Configurable = true,
                Get = sizeGetter
            });
            PropertyDescriptorStore.DefineOrUpdate(exp, Symbol.toStringTag.DebugId, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = false,
                Value = "Map"
            });
        }

        private static void InitializeIteratorPrototype(JsObject prototype)
        {
            using var _ = PropertyDescriptorStore.BeginIntrinsicInitialization();

            PrototypeChain.SetPrototype(prototype, Iterator.Prototype);
            DefinePrototypeMethod(prototype, "next", (BuiltinFunction0)IteratorPrototypeNext, 0d);
            PropertyDescriptorStore.DefineOrUpdate(prototype, Symbol.toStringTag.DebugId, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = false,
                Value = "Map Iterator"
            });
        }

        private static object? IteratorPrototypeNext(object? thisArgument)
        {
            if (thisArgument is not MapIterator iterator)
            {
                throw new TypeError(
                    "Map Iterator.prototype.next called on incompatible receiver");
            }

            return iterator.Next();
        }

        private static void DefinePrototypeMethod(JsObject prototype, string name, Delegate method)
            => DefinePrototypeMethod(prototype, name, method, Function.GetLength(method));

        private static void DefinePrototypeMethod(
            JsObject prototype,
            string name,
            Delegate method,
            double length)
        {
            Function.InitializeFunctionInstance(
                method,
                length,
                name,
                requiresInvocationContext: !BuiltinFunctionDelegates.IsReceiverAware(method));
            Function.MarkUndefinedPrototype(method);
            PropertyDescriptorStore.DefineOrUpdate(prototype, name, new JsPropertyDescriptor
            {
                Kind = JsPropertyDescriptorKind.Data,
                Enumerable = false,
                Configurable = true,
                Writable = true,
                Value = method
            });
        }

        private static Map GetMapReceiver(object? thisArgument, string methodName)
        {
            if (thisArgument is not Map map)
            {
                throw new TypeError($"Map.prototype.{methodName} called on incompatible receiver");
            }

            return map;
        }

        private static object? PrototypeSet(object? thisArgument, object? key, object? value)
        {
            var map = GetMapReceiver(thisArgument, "set");
            return map.set(key, value);
        }

        private static object? PrototypeGet(object? thisArgument, object? key)
        {
            var map = GetMapReceiver(thisArgument, "get");
            return map.get(key);
        }

        private static object? PrototypeHas(object? thisArgument, object? key)
        {
            var map = GetMapReceiver(thisArgument, "has");
            return map.has(key);
        }

        private static object? PrototypeDelete(object? thisArgument, object? key)
        {
            var map = GetMapReceiver(thisArgument, "delete");
            return map.delete(key);
        }

        private static object? PrototypeClear(object? thisArgument)
        {
            GetMapReceiver(thisArgument, "clear").clear();
            return null;
        }

        private static object? PrototypeKeys(object? thisArgument)
        {
            return GetMapReceiver(thisArgument, "keys").keys();
        }

        private static object? PrototypeValues(object? thisArgument)
        {
            return GetMapReceiver(thisArgument, "values").values();
        }

        private static object? PrototypeEntries(object? thisArgument)
        {
            return GetMapReceiver(thisArgument, "entries").entries();
        }

        private static object? PrototypeForEach(object? thisArgument, object? callback, object? forEachThisArg)
        {
            var map = GetMapReceiver(thisArgument, "forEach");
            map.forEach(callback, forEachThisArg);
            return null;
        }

        private static object? PrototypeGetOrInsert(object? thisArgument, object? key, object? value)
        {
            var map = GetMapReceiver(thisArgument, "getOrInsert");
            return map.getOrInsert(key, value);
        }

        private static object? PrototypeGetOrInsertComputed(object? thisArgument, object? key, object? callback)
        {
            var map = GetMapReceiver(thisArgument, "getOrInsertComputed");
            return map.getOrInsertComputed(key, callback);
        }

        private static object? PrototypeSizeGetter(object? thisArgument)
        {
            return GetMapReceiver(thisArgument, "size").size;
        }

        private void InitializeIntrinsicSurface()
        {
            PrototypeChain.InitializePrototype(this, Prototype);
        }

        public Map()
        {
            InitializeIntrinsicSurface();
        }

        public Map(object? iterable)
        {
            InitializeIntrinsicSurface();
            if (iterable is null || iterable is JsNull)
            {
                return;
            }

            AddEntriesFromIterable(iterable);
        }

        public static Map groupBy(object? items, object? callback)
        {
            if (!CallableOperations.IsCallable(callback))
            {
                throw new TypeError("Map.groupBy callback must be a function");
            }

            var map = new Map();
            var iterator = ObjectRuntime.GetIterator(items);
            var completedNormally = false;
            var index = 0;

            try
            {
                while (true)
                {
                    var step = JavaScriptRuntime.ObjectRuntime.IteratorNext(iterator);
                    if (JavaScriptRuntime.ObjectRuntime.IteratorResultDone(step))
                    {
                        completedNormally = true;
                        return map;
                    }

                    var value = JavaScriptRuntime.ObjectRuntime.IteratorResultValue(step);
                    var key = ObjectRuntime.InvokeCallable(
                        callback,
                        null!,
                        new object?[] { value, (double)index });
                    if (key is double number && number == 0d)
                    {
                        key = 0d;
                    }

                    if (!map.has(key))
                    {
                        map.set(key, new JavaScriptRuntime.Array(new[] { value }));
                    }
                    else
                    {
                        ((JavaScriptRuntime.Array)map.get(key)!).Add(value);
                    }

                    index++;
                }
            }
            finally
            {
                if (!completedNormally)
                {
                    JavaScriptRuntime.ObjectRuntime.IteratorCloseForThrowCompletion(iterator);
                }
            }
        }

        private void AddEntriesFromIterable(object iterable)
        {
            var adder = GetCallableAdder("set");
            var iterator = ObjectRuntime.GetIterator(iterable);
            while (true)
            {
                var step = ObjectRuntime.IteratorNext(iterator);
                if (ObjectRuntime.IteratorResultDone(step))
                {
                    return;
                }

                var entry = ObjectRuntime.IteratorResultValue(step);
                try
                {
                    var (key, value) = ExtractEntry(entry);
                    CallAdder(adder, key, value);
                }
                catch
                {
                    ObjectRuntime.IteratorCloseForThrowCompletion(iterator);
                    throw;
                }
            }
        }

        private object GetCallableAdder(string name)
        {
            var adder = ObjectRuntime.GetProperty(this, name);
            if (!CallableOperations.IsCallable(adder))
            {
                throw new TypeError($"Map.prototype.{name} is not callable");
            }

            return adder!;
        }

        private object? CallAdder(object adder, object? key, object? value)
            => CallableOperations.Call2(adder, this, key, value);

        private static (object? Key, object? Value) ExtractEntry(object? entry)
        {
            if (entry is null || entry is JsNull)
            {
                throw new TypeError("Iterator value must be an object");
            }

            var entryType = TypeUtilities.TypeofValue(entry);
            if (entryType != "object" && entryType != "function")
            {
                throw new TypeError("Iterator value is not an entry object");
            }

            if (entry is not JavaScriptRuntime.Array && entry is System.Collections.IList listEntry)
            {
                return (
                    listEntry.Count > 0 ? listEntry[0] : null,
                    listEntry.Count > 1 ? listEntry[1] : null
                );
            }

            return (ObjectRuntime.GetItem(entry, 0.0), ObjectRuntime.GetItem(entry, 1.0));
        }

        // JavaScript Map.prototype.size property
        public double size
        {
            get { return _entries.Count; }
        }

        public object set(object? key, object? value)
        {
            var k = NormalizeKey(key);
            var storedKey = key is null ? null : k;
            if (_keyIndex.TryGetValue(k, out var idx))
            {
                // Update existing key
                _entries[idx] = new object[] { storedKey!, value! };
            }
            else
            {
                // Add new key
                _keyIndex[k] = _entries.Count;
                _entries.Add(new object[] { storedKey!, value! });
            }
            return this;
        }

        public object? get(object? key)
        {
            var k = NormalizeKey(key);
            if (_keyIndex.TryGetValue(k, out var idx))
            {
                return _entries[idx][1];
            }
            return null; // JavaScript undefined, represented as null in .NET
        }

        public object? getOrInsert(object? key, object? value)
        {
            var normalizedKey = NormalizeKey(key);
            if (_keyIndex.TryGetValue(normalizedKey, out var index))
            {
                return _entries[index][1];
            }

            set(key, value);
            return value;
        }

        public object? getOrInsertComputed(object? key, object? callback)
        {
            if (!Proxy.IsCallableValue(callback))
            {
                throw new TypeError("Map.prototype.getOrInsertComputed callback must be a function");
            }

            var canonicalKey = CanonicalizeKeyedCollectionKey(key);
            var normalizedKey = NormalizeKey(canonicalKey);
            if (_keyIndex.TryGetValue(normalizedKey, out var index))
            {
                return _entries[index][1];
            }

            var value = Closure.InvokeFunctionCallWithArgs1(
                callback!,
                System.Array.Empty<object>(),
                canonicalKey);
            set(canonicalKey, value);
            return value;
        }

        public bool has(object? key)
        {
            return _keyIndex.ContainsKey(NormalizeKey(key));
        }

        public bool delete(object? key)
        {
            // Current implementation preserves insertion order by compacting the list,
            // which requires re-indexing following entries (O(n) delete).
            var k = NormalizeKey(key);
            if (_keyIndex.TryGetValue(k, out var idx))
            {
                _keyIndex.Remove(k);
                _entries.RemoveAt(idx);

                if (_entryCursors is not null)
                {
                    foreach (var active in _entryCursors)
                    {
                        if (active.Key.Index > idx)
                        {
                            active.Key.Index--;
                        }
                    }
                }
                // Rebuild index for entries after removed item
                for (int i = idx; i < _entries.Count; i++)
                {
                    _keyIndex[NormalizeKey(_entries[i][0])] = i;
                }
                return true;
            }
            return false;
        }

        public void clear()
        {
            _keyIndex.Clear();
            _entries.Clear();
            if (_entryCursors is not null)
            {
                foreach (var active in _entryCursors)
                {
                    active.Key.Index = 0;
                }
            }
        }

        public void forEach(object? callback)
        {
            forEach(callback, null);
        }

        public void forEach(object? callback, object? thisArg)
        {
            if (!CallableOperations.IsCallable(callback))
            {
                throw new TypeError("Map.prototype.forEach callback must be a function");
            }

            var cursor = OpenEntryCursor();
            try
            {
                while (cursor.Index < _entries.Count)
                {
                    var entry = _entries[cursor.Index++];
                    CallableOperations.Call3(callback, thisArg, entry[1], entry[0], this);
                }
            }
            finally
            {
                CloseEntryCursor(cursor);
            }
        }

        // Iterator support - returns entries as [key, value] arrays
        public new IEnumerator<object[]> GetEnumerator() => _entries.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => _entries.GetEnumerator();

        // JavaScript Map.prototype.keys()
        public IJavaScriptIterator keys() => new MapIterator(this, MapIteratorKind.Keys);

        // JavaScript Map.prototype.values()
        public IJavaScriptIterator values() => new MapIterator(this, MapIteratorKind.Values);

        // JavaScript Map.prototype.entries()
        public IJavaScriptIterator entries() => new MapIterator(this, MapIteratorKind.Entries);

        private static object? CanonicalizeKeyedCollectionKey(object? key)
        {
            return key switch
            {
                byte value => (double)value,
                sbyte value => (double)value,
                short value => (double)value,
                ushort value => (double)value,
                int value => (double)value,
                uint value => (double)value,
                long value => (double)value,
                ulong value => (double)value,
                double value when value == 0d => 0d,
                float value when value == 0f => 0d,
                float value => (double)value,
                decimal value => (double)value,
                _ => key
            };
        }

        private static object NormalizeKey(object? key)
        {
            return CanonicalizeKeyedCollectionKey(key) ?? NullKeySentinel;
        }

        private enum MapIteratorKind
        {
            Keys,
            Values,
            Entries
        }

        private sealed class MapIterator : JsObject, IJavaScriptIterator
        {
            private readonly Map _map;
            private readonly MapIteratorKind _kind;
            private EntryCursor? _cursor;

            public MapIterator(Map map, MapIteratorKind kind)
            {
                _map = map;
                _kind = kind;
                _cursor = map.OpenEntryCursor();
                PrototypeChain.InitializePrototype(this, IteratorPrototype);
            }

            public bool HasReturn => true;

            public IteratorResultObject Next()
            {
                if (_cursor is not { } cursor)
                {
                    return new IteratorResultObject(null, done: true);
                }

                if (cursor.Index >= _map._entries.Count)
                {
                    Return();
                    return new IteratorResultObject(null, done: true);
                }

                var entry = _map._entries[cursor.Index++];
                object? value = _kind switch
                {
                    MapIteratorKind.Keys => entry[0],
                    MapIteratorKind.Values => entry[1],
                    MapIteratorKind.Entries => new JavaScriptRuntime.Array(new object?[] { entry[0], entry[1] }),
                    _ => null
                };

                return new IteratorResultObject(value, done: false);
            }

            public object next(object? value = null) => Next();

            public void Return()
            {
                if (_cursor is { } cursor)
                {
                    _map.CloseEntryCursor(cursor);
                    _cursor = null;
                }
            }
        }

        private sealed class SameValueZeroKeyComparer : IEqualityComparer<object>
        {
            public new bool Equals(object? x, object? y)
            {
                if (ReferenceEquals(x, y)) return true;
                if (x is null || y is null) return false;

                if (x is double dx && y is double dy)
                {
                    return (double.IsNaN(dx) && double.IsNaN(dy)) || dx == dy;
                }

                if (x is float fx && y is float fy)
                {
                    return (float.IsNaN(fx) && float.IsNaN(fy)) || fx == fy;
                }

                return x.Equals(y);
            }

            public int GetHashCode(object obj)
            {
                if (obj is null) return 0;

                if (obj is double d)
                {
                    if (double.IsNaN(d)) return 0x7ff80000;
                    if (d == 0d) return 0;
                    return d.GetHashCode();
                }

                if (obj is float f)
                {
                    if (float.IsNaN(f)) return 0x7fc00000;
                    if (f == 0f) return 0;
                    return f.GetHashCode();
                }

                return obj.GetHashCode();
            }
        }
    }
}
