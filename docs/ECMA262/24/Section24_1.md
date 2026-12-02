<!-- AUTO-GENERATED: generateEcma262SectionMarkdown.js -->

# Section 24.1: Map Objects

[Back to Section24](Section24.md) | [Back to Index](../Index.md)

> Last generated (UTC): 2026-12-01T23:43:02Z

| Clause | Title | Status | Link |
|---:|---|---|---|
| 24.1 | Map Objects | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map-objects) |

## Subclauses

| Clause | Title | Status | Spec |
|---:|---|---|---|
| 24.1.1 | The Map Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map-constructor) |
| 24.1.1.1 | Map ( [ iterable ] ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map-iterable) |
| 24.1.1.2 | AddEntriesFromIterable ( target , iterable , adder ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-add-entries-from-iterable) |
| 24.1.2 | Properties of the Map Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-map-constructor) |
| 24.1.2.1 | Map.groupBy ( items , callback ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.groupby) |
| 24.1.2.2 | Map.prototype | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype) |
| 24.1.2.3 | get Map [ %Symbol.species% ] | Supported | [tc39.es](https://tc39.es/ecma262/#sec-get-map-%symbol.species%) |
| 24.1.3 | Properties of the Map Prototype Object | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-map-prototype-object) |
| 24.1.3.1 | Map.prototype.clear ( ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.clear) |
| 24.1.3.2 | Map.prototype.constructor | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.constructor) |
| 24.1.3.3 | Map.prototype.delete ( key ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.delete) |
| 24.1.3.4 | Map.prototype.entries ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.entries) |
| 24.1.3.5 | Map.prototype.forEach ( callback [ , thisArg ] ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.foreach) |
| 24.1.3.6 | Map.prototype.get ( key ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.get) |
| 24.1.3.7 | Map.prototype.getOrInsert ( key , value ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.getorinsert) |
| 24.1.3.8 | Map.prototype.getOrInsertComputed ( key , callback ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.getorinsertcomputed) |
| 24.1.3.9 | Map.prototype.has ( key ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.has) |
| 24.1.3.10 | Map.prototype.keys ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.keys) |
| 24.1.3.11 | Map.prototype.set ( key , value ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.set) |
| 24.1.3.12 | get Map.prototype.size | Supported | [tc39.es](https://tc39.es/ecma262/#sec-get-map.prototype.size) |
| 24.1.3.13 | Map.prototype.values ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype.values) |
| 24.1.3.14 | Map.prototype [ %Symbol.iterator% ] ( ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype-%symbol.iterator%) |
| 24.1.3.15 | Map.prototype [ %Symbol.toStringTag% ] | Supported | [tc39.es](https://tc39.es/ecma262/#sec-map.prototype-%symbol.tostringtag%) |
| 24.1.4 | Properties of Map Instances | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-map-instances) |
| 24.1.5 | Map Iterator Objects | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-map-iterator-objects) |
| 24.1.5.1 | CreateMapIterator ( map , kind ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-createmapiterator) |
| 24.1.5.2 | The %MapIteratorPrototype% Object | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-%mapiteratorprototype%-object) |
| 24.1.5.2.1 | %MapIteratorPrototype%.next ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-%mapiteratorprototype%.next) |
| 24.1.5.2.2 | %MapIteratorPrototype% [ %Symbol.toStringTag% ] | Supported | [tc39.es](https://tc39.es/ecma262/#sec-%mapiteratorprototype%-%symbol.tostringtag%) |

## Support

Feature-level support tracking with repo test references and optional test262 evidence.

### 24.1.1.1 ([tc39.es](https://tc39.es/ecma262/#sec-map-iterable))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Cross-realm Map constructor default prototype | Supported | [`proto-from-ctor-realm.js`](../../../tests/Jroc.Test262.Tests/built-ins/Map/JavaScript/proto-from-ctor-realm.js) | `test/built-ins/Map/proto-from-ctor-realm.js` | When the new target's prototype is not an object, construction uses the Map.prototype intrinsic from the new target's realm. |
| new Map() | Supported | [`Map_Constructor_Empty.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Constructor_Empty.js) | `test/built-ins/Map/undefined-newtarget.js` | Zero-argument construction lowers to JavaScriptRuntime.Map() and produces an insertion-ordered keyed collection. |
| new Map(iterable) | Supported | [`Map_Constructor_Iterable.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Constructor_Iterable.js)<br>`tests/Jroc.Test262.Tests/built-ins/Map/RemainingCoreExecutionTests.cs` | `test/built-ins/Map/iterator-close-after-set-failure.js`<br>`test/built-ins/Map/iterator-close-failure-after-set-failure.js`<br>`test/built-ins/Map/iterator-item-first-entry-returns-abrupt.js`<br>`test/built-ins/Map/iterator-item-second-entry-returns-abrupt.js` | Consumes the iterable in order, honors the constructor's adder and entry property getters, and closes the iterator when entry extraction or insertion throws. If the iterator's return method also throws, the original error is preserved. |

### 24.1.2.1 ([tc39.es](https://tc39.es/ecma262/#sec-map.groupby))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.groupBy | Supported | `tests/Jroc.Test262.Tests/built-ins/Map/groupBy/ExecutionTests.cs` | `test/built-ins/Map/groupBy/callback-arg.js`<br>`test/built-ins/Map/groupBy/callback-throws.js`<br>`test/built-ins/Map/groupBy/emptyList.js`<br>`test/built-ins/Map/groupBy/evenOdd.js`<br>`test/built-ins/Map/groupBy/groupLength.js`<br>`test/built-ins/Map/groupBy/invalid-callback.js`<br>`test/built-ins/Map/groupBy/invalid-iterable.js`<br>`test/built-ins/Map/groupBy/iterator-next-throws.js`<br>`test/built-ins/Map/groupBy/length.js`<br>`test/built-ins/Map/groupBy/map-instance.js`<br>`test/built-ins/Map/groupBy/name.js`<br>`test/built-ins/Map/groupBy/negativeZero.js`<br>`test/built-ins/Map/groupBy/toPropertyKey.js` | Map.groupBy is exposed as a non-constructible static built-in with standard name and length metadata. It groups iterable values into insertion-ordered Map buckets, passes each callback (value, index), preserves object keys without property-key coercion, normalizes negative zero, and closes iterators after abrupt completion. |

### 24.1.2.2 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map constructor value and Map.prototype surface | Supported with Limitations | [`Map_Constructor_Prototype_Surface.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Constructor_Prototype_Surface.js) | `test/built-ins/Map/prototype-of-map.js` | JROC exposes globalThis.Map as a constructor value with test262-covered name/length/constructibility/global descriptor metadata, wires Map.prototype and Map.prototype.constructor, stamps new Map instances with that prototype, and supports reflective checks such as Object.getPrototypeOf(map) === Map.prototype and map instanceof Map. Iterable construction, forEach, and @@iterator are implemented. |

### 24.1.2.3 ([tc39.es](https://tc39.es/ecma262/#sec-get-map-%symbol.species%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map[Symbol.species] accessor | Supported | `tests/Jroc.Test262.Tests/built-ins/Map/Symbol.species/ExecutionTests.cs` | `test/built-ins/Map/Symbol.species/length.js`<br>`test/built-ins/Map/Symbol.species/return-value.js`<br>`test/built-ins/Map/Symbol.species/symbol-species-name.js`<br>`test/built-ins/Map/Symbol.species/symbol-species.js` | Map now exposes @@species as a configurable, non-enumerable accessor with no setter. The getter returns the this value and has covered function metadata (name "get [Symbol.species]", length 0). |

### 24.1.3 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-map-prototype-object))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Core Map mutators/accessors (set, get, has, delete, clear, size) | Supported | [`Map_Set_Get_Basic.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Set_Get_Basic.js)<br>[`Map_Has_Basic.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Has_Basic.js)<br>[`Map_Delete_Basic.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Delete_Basic.js)<br>[`Map_Clear_Basic.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Clear_Basic.js)<br>[`Map_Size_Property.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Size_Property.js)<br>[`Map_Set_Returns_This.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Set_Returns_This.js)<br>[`Map_Update_Existing_Key.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Update_Existing_Key.js)<br>[`Map_Multiple_Keys.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Multiple_Keys.js)<br>[`Map_Null_Key.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Null_Key.js)<br>`tests/Jroc.Test262.Tests/built-ins/Map/prototype/get/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Map/prototype/has/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Map/prototype/set/ExecutionTests.cs` | `test/built-ins/Map/prototype/get/get.js`<br>`test/built-ins/Map/prototype/get/returns-undefined.js`<br>`test/built-ins/Map/prototype/get/returns-value-different-key-types.js`<br>`test/built-ins/Map/prototype/get/returns-value-normalized-zero-key.js`<br>`test/built-ins/Map/prototype/get/this-not-object-throw.js`<br>`test/built-ins/Map/prototype/has/has.js`<br>`test/built-ins/Map/prototype/has/normalizes-zero-key.js`<br>`test/built-ins/Map/prototype/has/return-false-different-key-types.js`<br>`test/built-ins/Map/prototype/has/return-true-different-key-types.js`<br>`test/built-ins/Map/prototype/has/this-not-object-throw.js`<br>`test/built-ins/Map/prototype/set/append-new-values-normalizes-zero-key.js`<br>`test/built-ins/Map/prototype/set/append-new-values-return-map.js`<br>`test/built-ins/Map/prototype/set/replaces-a-value.js`<br>`test/built-ins/Map/prototype/set/set.js`<br>`test/built-ins/Map/prototype/set/this-not-object-throw.js`<br>`test/built-ins/Map/prototype/clear/name.js`<br>`test/built-ins/Map/prototype/delete/name.js`<br>`test/built-ins/Map/prototype/entries/name.js`<br>`test/built-ins/Map/prototype/get/name.js`<br>`test/built-ins/Map/prototype/has/name.js`<br>`test/built-ins/Map/prototype/keys/name.js`<br>`test/built-ins/Map/prototype/set/name.js`<br>`test/built-ins/Map/prototype/values/name.js`<br>`test/built-ins/Map/prototype/forEach/name.js` | These operations use insertion-order storage, SameValueZero-style key comparison for common numeric cases, receiver validation, chainable set(), and replacement of existing key records. The standard JavaScript names are now attached to the Map prototype methods, including iterator and forEach methods. |

### 24.1.3.4 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype.entries))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.prototype.keys / values / entries | Supported with Limitations | [`Map_Keys_Values_Entries.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Keys_Values_Entries.js)<br>[`Map_Symbol_Iterator.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Symbol_Iterator.js) |  | The methods return live native iterators. Deletions and clear do not advance active iterators past unvisited entries; newly inserted entries can be observed before exhaustion. |

### 24.1.3.5 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype.foreach))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.prototype.forEach | Supported | [`Map_ForEach_Basic.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_ForEach_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/Map/prototype/forEach/RemainingConformanceExecutionTests.cs` |  | forEach invokes the callback in insertion order with (value, key, map) and honors thisArg. It skips deleted entries and visits entries appended during traversal, including keys deleted and then reinserted. |

### 24.1.3.7 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype.getorinsert))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.prototype.getOrInsert | Supported | `tests/Jroc.Test262.Tests/built-ins/Map/prototype/getOrInsert/ExecutionTests.cs` | `test/built-ins/Map/prototype/getOrInsert/append-new-values.js`<br>`test/built-ins/Map/prototype/getOrInsert/append-new-values-normalizes-zero-key.js`<br>`test/built-ins/Map/prototype/getOrInsert/append-value-if-key-is-not-present-different-key-types.js`<br>`test/built-ins/Map/prototype/getOrInsert/returns-value-if-key-is-not-present-different-key-types.js`<br>`test/built-ins/Map/prototype/getOrInsert/returns-value-if-key-is-present-different-key-types.js`<br>`test/built-ins/Map/prototype/getOrInsert/returns-value-normalized-zero-key.js` | Returns an existing Map value or appends and returns the supplied value. SameValueZero key lookup, insertion order, key types, and negative-zero canonicalization are covered. |

### 24.1.3.8 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype.getorinsertcomputed))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.prototype.getOrInsertComputed | Supported | `tests/Jroc.Test262.Tests/built-ins/Map/prototype/getOrInsertComputed/ExecutionTests.cs` | `test/built-ins/Map/prototype/getOrInsertComputed/canonical-key-passed-to-callback.js`<br>`test/built-ins/Map/prototype/getOrInsertComputed/different-types-function-callbackfn-does-not-throw.js`<br>`test/built-ins/Map/prototype/getOrInsertComputed/does-not-evaluate-callbackfn-if-key-present.js`<br>`test/built-ins/Map/prototype/getOrInsertComputed/overwrites-mutation-from-callbackfn.js` | Returns existing values without invoking the callback; otherwise calls a validated callback with the canonical key and stores its result, overwriting same-key callback mutations as required. |

### 24.1.3.14 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype-%symbol.iterator%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.prototype[@@iterator] | Supported | [`Map_Symbol_Iterator.js`](../../../tests/Jroc.Tests/Map/JavaScript/Map_Symbol_Iterator.js) |  | Map instances now expose a Symbol.iterator method that returns the same entry iterator shape as entries(). |

### 24.1.3.15 ([tc39.es](https://tc39.es/ecma262/#sec-map.prototype-%symbol.tostringtag%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map.prototype[@@toStringTag] | Supported | `tests/Jroc.Test262.Tests/built-ins/Map/prototype/Symbol.toStringTag/ExecutionTests.cs` | `test/built-ins/Map/prototype/Symbol.toStringTag.js` | Map.prototype exposes the configurable, non-enumerable, non-writable "Map" @@toStringTag data property. |

### 24.1.5.1 ([tc39.es](https://tc39.es/ecma262/#sec-createmapiterator))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Map iteration in for-of and other runtime iterator consumers | Supported with Limitations |  |  | Map instances expose Symbol.iterator and the keys/values/entries methods return native iterator objects with a dedicated %MapIteratorPrototype%. |

### 24.1.5.2.1 ([tc39.es](https://tc39.es/ecma262/#sec-%mapiteratorprototype%.next))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Permanent exhaustion of mutable Map iterators | Supported with Limitations | [`iteration-mutable.js`](../../../tests/Jroc.Test262.Tests/built-ins/MapIteratorPrototype/next/JavaScript/iteration-mutable.js) |  | Map iterators observe additions before exhaustion, then remain completed on every later next call even if new entries are inserted. Completed results retain an undefined value. |

### 24.1.5.2.2 ([tc39.es](https://tc39.es/ecma262/#sec-%mapiteratorprototype%-%symbol.tostringtag%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| %MapIteratorPrototype%[@@toStringTag] | Supported | `tests/Jroc.Test262.Tests/built-ins/MapIteratorPrototype/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Object/prototype/toString/ExecutionTests.cs` | `test/built-ins/MapIteratorPrototype/Symbol.toStringTag.js`<br>`test/built-ins/Object/prototype/toString/symbol-tag-map-builtin.js` | Map iterator instances inherit from a dedicated %MapIteratorPrototype% with the configurable, non-enumerable, non-writable "Map Iterator" @@toStringTag data property. |

