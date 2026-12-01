<!-- AUTO-GENERATED: generateEcma262SectionMarkdown.js -->

# Section 20.4: Symbol Objects

[Back to Section20](Section20.md) | [Back to Index](../Index.md)

> Last generated (UTC): 2026-12-01T23:03:02Z

JROC supports Symbol callable creation, global registry APIs (Symbol.for/keyFor), well-known symbols, core Symbol.prototype behaviors (description/toString/valueOf), symbol-key reflection on ordinary objects, Array.prototype.concat spreadability hooks, and Object.prototype.toString Symbol.toStringTag lookup. Some broader well-known-symbol protocol integrations remain tracked as limitations.

| Clause | Title | Status | Link |
|---:|---|---|---|
| 20.4 | Symbol Objects | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol-objects) |

## Subclauses

| Clause | Title | Status | Spec |
|---:|---|---|---|
| 20.4.1 | The Symbol Constructor | Supported | [tc39.es](https://tc39.es/ecma262/#sec-symbol-constructor) |
| 20.4.1.1 | Symbol ( [ description ] ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-symbol-description) |
| 20.4.2 | Properties of the Symbol Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-symbol-constructor) |
| 20.4.2.1 | Symbol.asyncIterator | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.asynciterator) |
| 20.4.2.2 | Symbol.for ( key ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.for) |
| 20.4.2.3 | Symbol.hasInstance | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.hasinstance) |
| 20.4.2.4 | Symbol.isConcatSpreadable | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.isconcatspreadable) |
| 20.4.2.5 | Symbol.iterator | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.iterator) |
| 20.4.2.6 | Symbol.keyFor ( sym ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.keyfor) |
| 20.4.2.7 | Symbol.match | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.match) |
| 20.4.2.8 | Symbol.matchAll | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.matchall) |
| 20.4.2.9 | Symbol.prototype | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype) |
| 20.4.2.10 | Symbol.replace | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.replace) |
| 20.4.2.11 | Symbol.search | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.search) |
| 20.4.2.12 | Symbol.species | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.species) |
| 20.4.2.13 | Symbol.split | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.split) |
| 20.4.2.14 | Symbol.toPrimitive | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.toprimitive) |
| 20.4.2.15 | Symbol.toStringTag | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.tostringtag) |
| 20.4.2.16 | Symbol.unscopables | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.unscopables) |
| 20.4.3 | Properties of the Symbol Prototype Object | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-symbol-prototype-object) |
| 20.4.3.1 | Symbol.prototype.constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype.constructor) |
| 20.4.3.2 | get Symbol.prototype.description | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype.description) |
| 20.4.3.3 | Symbol.prototype.toString ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype.tostring) |
| 20.4.3.3.1 | SymbolDescriptiveString ( sym ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symboldescriptivestring) |
| 20.4.3.4 | Symbol.prototype.valueOf ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype.valueof) |
| 20.4.3.4.1 | ThisSymbolValue ( value ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-thissymbolvalue) |
| 20.4.3.5 | Symbol.prototype [ %Symbol.toPrimitive% ] ( hint ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype-%symbol.toprimitive%) |
| 20.4.3.6 | Symbol.prototype [ %Symbol.toStringTag% ] | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-symbol.prototype-%symbol.tostringtag%) |
| 20.4.4 | Properties of Symbol Instances | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-symbol-instances) |
| 20.4.5 | Abstract Operations for Symbols | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-abstract-operations-for-symbols) |
| 20.4.5.1 | KeyForSymbol ( sym ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-keyforsymbol) |

## Support

Feature-level support tracking with repo test references and optional test262 evidence.

### 20.4.1.1 ([tc39.es](https://tc39.es/ecma262/#sec-symbol-description))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Symbol([description]) call and construction | Supported with Limitations | [`IntrinsicCallables_Symbol_Callable_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_Symbol_Callable_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/RealmSemanticsExecutionTests.cs` | `test/built-ins/Symbol/invoked-with-new.js`<br>`test/built-ins/Symbol/is-constructor.js`<br>`test/built-ins/Symbol/name.js` | Calls create unique values with typeof === 'symbol'. Symbol has constructor identity but invoking it with new throws TypeError. The built-in function exposes the standard Symbol name. |

### 20.4.2 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-symbol-constructor))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Symbol constructor properties (well-known symbols) | Supported with Limitations | [`IntrinsicCallables_Symbol_Registry_WellKnown.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_Symbol_Registry_WellKnown.js)<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/hasInstance/NextBatch100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/isConcatSpreadable/NextBatch100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/iterator/NextBatch100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/match/NextBatch100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/matchAll/NextBatch100ExecutionTests.cs` | `test/built-ins/Symbol/hasInstance/prop-desc.js`<br>`test/built-ins/Symbol/isConcatSpreadable/prop-desc.js`<br>`test/built-ins/Symbol/iterator/prop-desc.js`<br>`test/built-ins/Symbol/match/prop-desc.js`<br>`test/built-ins/Symbol/matchAll/prop-desc.js` | Supports Symbol.iterator, Symbol.asyncIterator, Symbol.hasInstance, Symbol.isConcatSpreadable, Symbol.match, Symbol.matchAll, Symbol.replace, Symbol.search, Symbol.species, Symbol.split, Symbol.toPrimitive, Symbol.toStringTag, and Symbol.unscopables as stable singletons with standard property descriptors. jroc also wires Symbol.asyncIterator, RegExp symbol dispatch, Array.prototype.concat spreadability, and Object.prototype.toString Symbol.toStringTag lookup; hasInstance/species/toPrimitive protocol hooks remain partial. |

### 20.4.2.2 ([tc39.es](https://tc39.es/ecma262/#sec-symbol.for))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Symbol.for(key) and Symbol.keyFor(sym) registry APIs | Supported | [`IntrinsicCallables_Symbol_Registry_WellKnown.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_Symbol_Registry_WellKnown.js)<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/PortNext100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/for/RealmSemanticsExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/keyFor/RealmSemanticsExecutionTests.cs` | `test/built-ins/Symbol/for/cross-realm.js`<br>`test/built-ins/Symbol/keyFor/cross-realm.js` | The symbol registry is shared by realms within one JavaScript agent. Supports key coercion, registry hits and misses, and TypeError on non-symbol Symbol.keyFor inputs. |

### 20.4.2.4 ([tc39.es](https://tc39.es/ecma262/#sec-symbol.isconcatspreadable))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Symbol.isConcatSpreadable influences Array.prototype.concat | Supported with Limitations | [`Array_Concat_SymbolIsConcatSpreadable.js`](../../../tests/Jroc.Tests/Array/JavaScript/Array_Concat_SymbolIsConcatSpreadable.js) |  | Array.prototype.concat honors explicit Symbol.isConcatSpreadable flags on arrays and ordinary array-like objects. Species, sparse-hole fidelity, and broader exotic concat edge cases remain limited. |

### 20.4.2.15 ([tc39.es](https://tc39.es/ecma262/#sec-symbol.tostringtag))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Symbol.toStringTag participates in Object.prototype.toString | Supported with Limitations | [`Object_Prototype_ToString_SymbolToStringTag_Custom.js`](../../../tests/Jroc.Tests/Object/JavaScript/Object_Prototype_ToString_SymbolToStringTag_Custom.js)<br>[`Generator_Prototype_ToStringTag.js`](../../../tests/Jroc.Tests/Generator/JavaScript/Generator_Prototype_ToStringTag.js) |  | Object.prototype.toString consults Symbol.toStringTag for ordinary objects, arrays, and the built-in generator/runtime types that expose custom brands. Full exotic-brand coverage is not exhaustive. |

### 20.4.3 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-symbol-prototype-object))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Symbol.prototype core surface | Supported | [`IntrinsicCallables_Symbol_Prototype_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_Symbol_Prototype_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/prototype/Symbol.toPrimitive/NextBatch100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/prototype/description/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/prototype/toString/NextBatch100ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/prototype/toString/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/Symbol/prototype/valueOf/ExecutionTests.cs` | `test/built-ins/Symbol/prototype/toString/name.js`<br>`test/built-ins/Symbol/prototype/toString/length.js`<br>`test/built-ins/Symbol/prototype/toString/not-a-constructor.js`<br>`test/built-ins/Symbol/prototype/toString/prop-desc.js`<br>`test/built-ins/Symbol/prototype/toString/toString-default-attributes-non-strict.js`<br>`test/built-ins/Symbol/prototype/toString/toString-default-attributes-strict.js`<br>`test/built-ins/Symbol/prototype/Symbol.toPrimitive/this-val-obj-non-symbol-wrapper.js`<br>`test/built-ins/Symbol/prototype/Symbol.toPrimitive/this-val-symbol.js`<br>`test/built-ins/Symbol/prototype/valueOf/name.js`<br>`test/built-ins/Symbol/prototype/description/descriptor.js`<br>`test/built-ins/Symbol/prototype/description/this-val-symbol.js`<br>`test/built-ins/Symbol/prototype/description/this-val-non-symbol.js`<br>`test/built-ins/Symbol/prototype/description/wrapper.js`<br>`test/built-ins/Symbol/prototype/description/is-not-own-property.js` | Supports the Symbol.prototype description accessor, toString(), and valueOf() for primitive symbols and wrappers, including incompatible-receiver TypeErrors, accessor/property descriptors, non-own description behavior, and standard function-name metadata. |

