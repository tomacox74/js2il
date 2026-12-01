<!-- AUTO-GENERATED: generateEcma262SectionMarkdown.js -->

# Section 22.1: String Objects

[Back to Section22](Section22.md) | [Back to Index](../Index.md)

> Last generated (UTC): 2026-12-01T23:43:02Z

| Clause | Title | Status | Link |
|---:|---|---|---|
| 22.1 | String Objects | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string-objects) |

## Subclauses

| Clause | Title | Status | Spec |
|---:|---|---|---|
| 22.1.1 | The String Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string-constructor) |
| 22.1.1.1 | String ( value ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string-constructor-string-value) |
| 22.1.2 | Properties of the String Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-string-constructor) |
| 22.1.2.1 | String.fromCharCode ( ... codeUnits ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.fromcharcode) |
| 22.1.2.2 | String.fromCodePoint ( ... codePoints ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.fromcodepoint) |
| 22.1.2.3 | String.prototype | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype) |
| 22.1.2.4 | String.raw ( template , ... substitutions ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.raw) |
| 22.1.3 | Properties of the String Prototype Object | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-string-prototype-object) |
| 22.1.3.1 | String.prototype.at ( index ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.at) |
| 22.1.3.2 | String.prototype.charAt ( pos ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.charat) |
| 22.1.3.3 | String.prototype.charCodeAt ( pos ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.charcodeat) |
| 22.1.3.4 | String.prototype.codePointAt ( pos ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.codepointat) |
| 22.1.3.5 | String.prototype.concat ( ... args ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.concat) |
| 22.1.3.6 | String.prototype.constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.constructor) |
| 22.1.3.7 | String.prototype.endsWith ( searchString [ , endPosition ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.endswith) |
| 22.1.3.8 | String.prototype.includes ( searchString [ , position ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.includes) |
| 22.1.3.9 | String.prototype.indexOf ( searchString [ , position ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.indexof) |
| 22.1.3.10 | String.prototype.isWellFormed ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.iswellformed) |
| 22.1.3.11 | String.prototype.lastIndexOf ( searchString [ , position ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.lastindexof) |
| 22.1.3.12 | String.prototype.localeCompare ( that [ , reserved1 [ , reserved2 ] ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.localecompare) |
| 22.1.3.13 | String.prototype.match ( regexp ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.match) |
| 22.1.3.14 | String.prototype.matchAll ( regexp ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.matchall) |
| 22.1.3.15 | String.prototype.normalize ( [ form ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.normalize) |
| 22.1.3.16 | String.prototype.padEnd ( maxLength [ , fillString ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.padend) |
| 22.1.3.17 | String.prototype.padStart ( maxLength [ , fillString ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.padstart) |
| 22.1.3.17.1 | StringPaddingBuiltinsImpl ( O , maxLength , fillString , placement ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-stringpaddingbuiltinsimpl) |
| 22.1.3.17.2 | StringPad ( S , maxLength , fillString , placement ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-stringpad) |
| 22.1.3.17.3 | ToZeroPaddedDecimalString ( n , minLength ) | Not Yet Supported | [tc39.es](https://tc39.es/ecma262/#sec-tozeropaddeddecimalstring) |
| 22.1.3.18 | String.prototype.repeat ( count ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.repeat) |
| 22.1.3.19 | String.prototype.replace ( searchValue , replaceValue ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.replace) |
| 22.1.3.19.1 | GetSubstitution ( matched , str , position , captures , namedCaptures , replacementTemplate ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-getsubstitution) |
| 22.1.3.20 | String.prototype.replaceAll ( searchValue , replaceValue ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.replaceall) |
| 22.1.3.21 | String.prototype.search ( regexp ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.search) |
| 22.1.3.22 | String.prototype.slice ( start , end ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.slice) |
| 22.1.3.23 | String.prototype.split ( separator , limit ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.split) |
| 22.1.3.24 | String.prototype.startsWith ( searchString [ , position ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.startswith) |
| 22.1.3.25 | String.prototype.substring ( start , end ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.substring) |
| 22.1.3.26 | String.prototype.toLocaleLowerCase ( [ reserved1 [ , reserved2 ] ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tolocalelowercase) |
| 22.1.3.27 | String.prototype.toLocaleUpperCase ( [ reserved1 [ , reserved2 ] ] ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tolocaleuppercase) |
| 22.1.3.28 | String.prototype.toLowerCase ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tolowercase) |
| 22.1.3.29 | String.prototype.toString ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tostring) |
| 22.1.3.30 | String.prototype.toUpperCase ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.touppercase) |
| 22.1.3.31 | String.prototype.toWellFormed ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.towellformed) |
| 22.1.3.32 | String.prototype.trim ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.trim) |
| 22.1.3.32.1 | TrimString ( string , where ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-trimstring) |
| 22.1.3.33 | String.prototype.trimEnd ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.trimend) |
| 22.1.3.34 | String.prototype.trimStart ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.trimstart) |
| 22.1.3.35 | String.prototype.valueOf ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype.valueof) |
| 22.1.3.35.1 | ThisStringValue ( value ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-thisstringvalue) |
| 22.1.3.36 | String.prototype [ %Symbol.iterator% ] ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string.prototype-%symbol.iterator%) |
| 22.1.4 | Properties of String Instances | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-string-instances) |
| 22.1.4.1 | length | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-string-instances-length) |
| 22.1.5 | String Iterator Objects | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-string-iterator-objects) |
| 22.1.5.1 | The %StringIteratorPrototype% Object | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-%stringiteratorprototype%-object) |
| 22.1.5.1.1 | %StringIteratorPrototype%.next ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-%stringiteratorprototype%.next) |
| 22.1.5.1.2 | %StringIteratorPrototype% [ %Symbol.toStringTag% ] | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-%stringiteratorprototype%-%symbol.tostringtag%) |

## Support

Feature-level support tracking with repo test references and optional test262 evidence.

### 22.1 ([tc39.es](https://tc39.es/ecma262/#sec-string-objects))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Complete pinned String Test262 registration | Supported with Limitations |  | `test/built-ins/String/symbol-wrapping.js`<br>`test/built-ins/String/prototype/toString/non-generic.js`<br>`test/built-ins/String/prototype/toString/non-generic-realm.js`<br>`test/built-ins/String/prototype/valueOf/non-generic.js`<br>`test/built-ins/String/prototype/valueOf/non-generic-realm.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-replacer-RegExp-call.js` | Twenty-seven final fixtures complete all 1,223 unique applicable pinned String registrations: sixteen new runnable cases pass and eleven actual eval dependencies are explicitly skipped. Overall String evidence is 1,211 passing and twelve known-unsupported cases. toString and valueOf require a string primitive or boxed String data rather than coercing incompatible receivers. new String(Symbol) rejects Symbol conversion, while String(Symbol) retains descriptive-string behavior. Computed RegExp subclass methods retain their home object and support computed super calls with spread. Preserved match, matchAll, replace, search, and replaceAll cases additionally verify duplicate named capture properties and the documented Unicode RegExp subset. |

### 22.1.1 ([tc39.es](https://tc39.es/ecma262/#sec-string-constructor))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String constructor (call/new) | Supported with Limitations | [`String_New_Sugar.js`](../../../tests/Jroc.Tests/String/JavaScript/String_New_Sugar.js) |  | String(x) returns a primitive string and permits direct Symbol descriptive-string conversion. new String(x) creates a boxed String value with String data, length, indexed characters, and the selected new-target prototype, and rejects Symbol-to-string conversion. |

### 22.1.1.1 ([tc39.es](https://tc39.es/ecma262/#sec-string-constructor-string-value))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Cross-realm String wrapper default prototype | Supported | `tests/Jroc.Tests/RuntimeIntrinsicIsolationTests.cs`<br>[`proto-from-ctor-realm.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/JavaScript/proto-from-ctor-realm.js) | `test/built-ins/String/proto-from-ctor-realm.js` | Reflective String construction retains the boxed string value and selects String.prototype from the new target's realm for any non-object prototype, including null. Explicit object prototypes are preserved. |
| String ( value ) | Supported with Limitations | [`String_New_Sugar.js`](../../../tests/Jroc.Tests/String/JavaScript/String_New_Sugar.js)<br>[`S15.5.1.1_A1_T14.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/JavaScript/S15.5.1.1_A1_T14.js)<br>[`S15.5.1.1_A1_T8.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/JavaScript/S15.5.1.1_A1_T8.js) | `test/built-ins/String/S15.5.1.1_A1_T14.js`<br>`test/built-ins/String/S15.5.1.1_A1_T8.js` | Runtime coercion follows DotNet2JSConversions.ToString and always returns a primitive string. It now honors ordinary object-to-primitive coercion for arrays so overridden Array.prototype.toString can participate, and numeric -0 stringifies as "0". Wrapper object semantics (property attributes, prototype chain) are not implemented. |

### 22.1.2.1 ([tc39.es](https://tc39.es/ecma262/#sec-string.fromcharcode))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.fromCharCode | Supported with Limitations | [`String_FromCharCode_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_FromCharCode_Basic.js)<br>[`Array_Slice_FromCharCode_Apply.js`](../../../tests/Jroc.Tests/Array/JavaScript/Array_Slice_FromCharCode_Apply.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/fromCharCode/ExecutionTests.cs` | `test/built-ins/String/fromCharCode/S9.7_A2.1.js`<br>`test/built-ins/String/fromCharCode/touint16-tonumber-throws-bigint.js`<br>`test/built-ins/String/fromCharCode/touint16-tonumber-throws-valueof.js` | Direct and receiver-aware calls use the same ToUint16 conversion for single and variadic arguments. Finite numbers truncate and wrap modulo 65536, including values outside Int32; NaN, infinities, and signed zero produce the zero code unit. ToNumber errors propagate unchanged and stop subsequent argument conversion. Broader metadata and exotic-object coverage remains limited. |

### 22.1.2.2 ([tc39.es](https://tc39.es/ecma262/#sec-string.fromcodepoint))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.fromCodePoint | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js)<br>`tests/Jroc.Tests/String/StringConstructorBuiltinAdapterRuntimeTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/String/fromCodePoint/ExecutionTests.cs` | `test/built-ins/String/fromCodePoint/argument-is-Symbol.js`<br>`test/built-ins/String/fromCodePoint/argument-not-coercible.js` | Implemented in JavaScriptRuntime.String.FromCodePoint with UTF-16 encoding for integer code points from 0 through 0x10FFFF, including surrogate code units. ToNumber failures propagate unchanged, including Symbol TypeErrors and user conversion exceptions; nonintegral or out-of-range numeric values throw RangeError. Direct and receiver-aware calls share the implementation. |

### 22.1.2.3 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype object | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js)<br>[`String_PrototypeMethodOverrides.js`](../../../tests/Jroc.Tests/String/JavaScript/String_PrototypeMethodOverrides.js)<br>[`S15.5.4_A1.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/JavaScript/S15.5.4_A1.js)<br>[`S15.5.4_A2.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/JavaScript/S15.5.4_A2.js)<br>[`S15.5.4_A3.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/JavaScript/S15.5.4_A3.js) | `test/built-ins/String/prototype/S15.5.4_A1.js`<br>`test/built-ins/String/prototype/S15.5.4_A2.js`<br>`test/built-ins/String/prototype/S15.5.4_A3.js` | GlobalThis.String.prototype is exposed as a realm-owned runtime object with [[StringData]]="" behavior and String toStringTag metadata so legacy prototype-object checks align with the covered spec slice. Primitive string property reads and method calls observe its descriptors, mutations, and inherited properties; unguarded direct helper dispatch is intentionally not used. Full boxed-string exotic behavior remains limited. |

### 22.1.2.4 ([tc39.es](https://tc39.es/ecma262/#sec-string.raw))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.raw | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js)<br>`tests/Jroc.Tests/String/StringConstructorBuiltinAdapterRuntimeTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/String/raw/ExecutionTests.cs` | `test/built-ins/String/raw/nextkey-is-symbol-throws.js`<br>`test/built-ins/String/raw/return-the-string-value.js`<br>`test/built-ins/String/raw/returns-abrupt-from-next-key-toString.js`<br>`test/built-ins/String/raw/returns-abrupt-from-next-key.js`<br>`test/built-ins/String/raw/returns-abrupt-from-substitution-symbol.js`<br>`test/built-ins/String/raw/substitutions-are-appended-on-same-index.js`<br>`test/built-ins/String/raw/template-length-is-symbol-throws.js`<br>`test/built-ins/String/raw/template-length-throws.js` | Implemented in JavaScriptRuntime.String.Raw with a shared variadic argument-array path for direct and receiver-aware calls. Applies ToObject to the template and raw values, reads the actual raw.length property with the ToLength bound, and accesses segments and needed substitutions in order. String conversion preserves observable getters and abrupt completions, rejects Symbol primitives, and honors custom primitive conversion on boxed Symbols. Unused substitutions are not coerced. Very large results remain subject to CLR string and memory limits; broad exotic-object and property-attribute coverage remains limited. |

### 22.1.3 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-string-prototype-object))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Annex B String HTML wrappers | Supported | `tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/big/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/bold/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/anchor/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/blink/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/fixed/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/fontcolor/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/fontsize/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/italics/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/link/RemainingConformanceExecutionTests.cs` | `test/annexB/built-ins/String/prototype/big/B.2.3.3.js`<br>`test/annexB/built-ins/String/prototype/big/this-val-tostring-err.js`<br>`test/annexB/built-ins/String/prototype/bold/B.2.3.5.js`<br>`test/annexB/built-ins/String/prototype/anchor/B.2.3.2.js`<br>`test/annexB/built-ins/String/prototype/anchor/attr-tostring-err.js`<br>`test/annexB/built-ins/String/prototype/fontcolor/B.2.3.7.js`<br>`test/annexB/built-ins/String/prototype/fontsize/B.2.3.8.js`<br>`test/annexB/built-ins/String/prototype/italics/B.2.3.9.js` | The legacy anchor, big, blink, bold, fixed, fontcolor, fontsize, italics, link, small, strike, sub, and sup methods reject null or undefined receivers and coerce other receivers to strings before attribute coercion. HTML content remains unescaped; attribute values escape only double quotes as &quot;. Attribute-taking methods have length one; the others have length zero. |
| Annex B String.prototype.substr | Supported | `tests/Jroc.Test262.Tests/annexB/built-ins/String/prototype/substr/RemainingConformanceExecutionTests.cs` |  | Coerces start before length, propagates coercion errors, and clamps the result to the string before converting indexes to CLR integers. |

### 22.1.3.1 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.at))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.at | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js)<br>[`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/at/ExecutionTests.cs` | suite `built_ins.String.prototype.at`<br>`test/built-ins/String/prototype/at/length.js`<br>`test/built-ins/String/prototype/at/name.js`<br>`test/built-ins/String/prototype/at/returns-item.js`<br>`test/built-ins/String/prototype/at/returns-item-relative-index.js` | Implemented in JavaScriptRuntime.String.At with negative-index support and exposed both through string fast paths and String.prototype. Out-of-range results surface as jroc's undefined/null representation rather than a boxed wrapper value. |

### 22.1.3.2 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.charat))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.charAt | Supported with Limitations | [`String_CharAt_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_CharAt_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/charAt/ExecutionTests.cs` | suite `built_ins.String.prototype.charAt`<br>`test/built-ins/String/prototype/charAt/name.js`<br>`test/built-ins/String/prototype/charAt/not-a-constructor.js`<br>`test/built-ins/String/prototype/charAt/pos-coerce-err.js`<br>`test/built-ins/String/prototype/charAt/S15.5.4.4_A10.js`<br>`test/built-ins/String/prototype/charAt/S15.5.4.4_A6.js`<br>`test/built-ins/String/prototype/charAt/S15.5.4.4_A7.js`<br>`test/built-ins/String/prototype/charAt/S15.5.4.4_A8.js`<br>`test/built-ins/String/prototype/charAt/S15.5.4.4_A9.js`<br>`test/built-ins/String/prototype/charAt/S9.4_A2.js`<br>`test/built-ins/String/prototype/charAt/this-value-not-obj-coercible.js` | Implemented via JavaScriptRuntime.String.CharAt and exposed on the shared String.prototype surface through ordinary property dispatch. Covered test262 cases exercise metadata, receiver validation, and abrupt position coercion. The upstream eval-dependent fixture remains unsupported, and boxed String wrapper semantics and full exotic-property observability remain limited. |

### 22.1.3.3 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.charcodeat))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.charCodeAt | Supported with Limitations | [`String_CharCodeAt_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_CharCodeAt_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/charCodeAt/ExecutionTests.cs` | suite `built_ins.String.prototype.charCodeAt`<br>`test/built-ins/String/prototype/charCodeAt/name.js`<br>`test/built-ins/String/prototype/charCodeAt/not-a-constructor.js`<br>`test/built-ins/String/prototype/charCodeAt/pos-coerce-err.js`<br>`test/built-ins/String/prototype/charCodeAt/S15.5.4.5_A10.js`<br>`test/built-ins/String/prototype/charCodeAt/S15.5.4.5_A6.js`<br>`test/built-ins/String/prototype/charCodeAt/S15.5.4.5_A7.js`<br>`test/built-ins/String/prototype/charCodeAt/S15.5.4.5_A8.js`<br>`test/built-ins/String/prototype/charCodeAt/S15.5.4.5_A9.js`<br>`test/built-ins/String/prototype/charCodeAt/this-value-not-obj-coercible.js` | Implemented in JavaScriptRuntime.String.CharCodeAt and exposed on the shared String.prototype surface. Covered test262 cases exercise metadata, receiver validation, and abrupt position coercion. The upstream eval-dependent fixture remains unsupported, and boxed String wrapper semantics remain limited. |

### 22.1.3.4 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.codepointat))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.codePointAt | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js) |  | Implemented in JavaScriptRuntime.String.CodePointAt with surrogate-pair decoding for valid leading surrogates. Out-of-range results use jroc's undefined/null representation and boxed String wrapper edge cases remain unsupported. |

### 22.1.3.5 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.concat))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.concat | Supported with Limitations |  | suite `built_ins.String.prototype.concat`<br>`test/built-ins/String/prototype/concat/name.js`<br>`test/built-ins/String/prototype/concat/not-a-constructor.js`<br>`test/built-ins/String/prototype/concat/this-value-not-obj-coercible.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T1.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T2.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T4.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T5.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T6.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T7.js`<br>`test/built-ins/String/prototype/concat/S15.5.4.6_A1_T8.js` | Implemented with a generic receiver and left-to-right argument string coercion. Ten upstream test262 cases cover built-in metadata, receiver validation, no-argument behavior, and common primitive coercions. |

### 22.1.3.6 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.constructor))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.constructor | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | String.prototype.constructor is exposed and points at the shared GlobalThis.String constructor value. Since jroc still treats new String(x) as primitive-string sugar, boxed constructor behaviors remain limited. |

### 22.1.3.7 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.endswith))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.endsWith | Supported with Limitations | [`Require_Path_Parse_And_Format.js`](../../../tests/Jroc.Tests/Node/Path/JavaScript/Require_Path_Parse_And_Format.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/endsWith/ExecutionTests.cs` | suite `built_ins.String.prototype.endsWith`<br>`test/built-ins/String/prototype/endsWith/coerced-values-of-position.js`<br>`test/built-ins/String/prototype/endsWith/length.js`<br>`test/built-ins/String/prototype/endsWith/name.js`<br>`test/built-ins/String/prototype/endsWith/not-a-constructor.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-position-as-symbol.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-position.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-searchstring-as-symbol.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-searchstring-regexp-test.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-searchstring.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-this-as-symbol.js`<br>`test/built-ins/String/prototype/endsWith/return-abrupt-from-this.js`<br>`test/built-ins/String/prototype/endsWith/return-false-if-search-start-is-less-than-zero.js`<br>`test/built-ins/String/prototype/endsWith/return-true-if-searchstring-is-empty.js`<br>`test/built-ins/String/prototype/endsWith/searchstring-found-with-position.js`<br>`test/built-ins/String/prototype/endsWith/searchstring-found-without-position.js`<br>`test/built-ins/String/prototype/endsWith/searchstring-is-regexp-throws.js`<br>`test/built-ins/String/prototype/endsWith/searchstring-not-found-with-position.js`<br>`test/built-ins/String/prototype/endsWith/searchstring-not-found-without-position.js`<br>`test/built-ins/String/prototype/endsWith/this-is-null-throws.js`<br>`test/built-ins/String/prototype/endsWith/this-is-undefined-throws.js` | Implemented in JavaScriptRuntime.String.EndsWith and exposed through ordinary String.prototype property dispatch. The covered test262 cases exercise metadata, receiver validation, RegExp and Symbol rejection, Symbol.match lookup abrupt completion, string/position coercion, bounds, and empty searches. Boxed String wrapper and other exotic-object behavior remain limited. |

### 22.1.3.8 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.includes))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.includes | Supported with Limitations | [`String_MemberCall_FastPath_CommonMethods.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MemberCall_FastPath_CommonMethods.js)<br>[`FSPromises_Realpath.js`](../../../tests/Jroc.Tests/Node/FS/JavaScript/FSPromises_Realpath.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/includes/ExecutionTests.cs` | suite `built_ins.String.prototype.includes`<br>`test/built-ins/String/prototype/includes/coerced-values-of-position.js`<br>`test/built-ins/String/prototype/includes/length.js`<br>`test/built-ins/String/prototype/includes/name.js`<br>`test/built-ins/String/prototype/includes/not-a-constructor.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-position-as-symbol.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-position.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-searchstring-as-symbol.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-searchstring-regexp-test.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-searchstring.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-this-as-symbol.js`<br>`test/built-ins/String/prototype/includes/return-abrupt-from-this.js`<br>`test/built-ins/String/prototype/includes/return-false-with-out-of-bounds-position.js`<br>`test/built-ins/String/prototype/includes/return-true-if-searchstring-is-empty.js`<br>`test/built-ins/String/prototype/includes/searchstring-found-with-position.js`<br>`test/built-ins/String/prototype/includes/searchstring-found-without-position.js`<br>`test/built-ins/String/prototype/includes/searchstring-is-regexp-throws.js`<br>`test/built-ins/String/prototype/includes/searchstring-not-found-with-position.js`<br>`test/built-ins/String/prototype/includes/searchstring-not-found-without-position.js`<br>`test/built-ins/String/prototype/includes/this-is-null-throws.js`<br>`test/built-ins/String/prototype/includes/this-is-undefined-throws.js` | Implemented in JavaScriptRuntime.String.Includes and exposed through ordinary String.prototype property dispatch. The covered test262 cases exercise metadata, receiver validation, RegExp and Symbol rejection, Symbol.match lookup abrupt completion, string/position coercion, bounds, and empty searches. Boxed String wrapper and other exotic-object behavior remain limited. |

### 22.1.3.9 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.indexof))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.indexOf | Supported with Limitations | [`String_MemberCall_FastPath_CommonMethods.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MemberCall_FastPath_CommonMethods.js)<br>[`Function_Prototype_ToString_Basic.js`](../../../tests/Jroc.Tests/Function/JavaScript/Function_Prototype_ToString_Basic.js)<br>[`position-tointeger.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/indexOf/JavaScript/position-tointeger.js)<br>[`S15.5.4.7_A3_T1.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/indexOf/JavaScript/S15.5.4.7_A3_T1.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/indexOf/ExecutionTests.cs` | suite `built_ins.String.prototype.indexOf`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A1_T1.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A1_T4.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A1_T8.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A1_T9.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A1_T10.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A10.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A11.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A2_T1.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A2_T2.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A2_T3.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A2_T4.js`<br>`test/built-ins/String/prototype/indexOf/position-tointeger.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A3_T1.js`<br>`test/built-ins/String/prototype/indexOf/not-a-constructor.js`<br>`test/built-ins/String/prototype/indexOf/position-tointeger-bigint.js`<br>`test/built-ins/String/prototype/indexOf/position-tointeger-errors.js`<br>`test/built-ins/String/prototype/indexOf/position-tointeger-toprimitive.js`<br>`test/built-ins/String/prototype/indexOf/position-tointeger-wrapped-values.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A3_T3.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A4_T1.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A4_T2.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A4_T3.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A4_T4.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A4_T5.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A5_T1.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A5_T2.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A5_T3.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A5_T4.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A5_T5.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A5_T6.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A6.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A7.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A8.js`<br>`test/built-ins/String/prototype/indexOf/S15.5.4.7_A9.js`<br>`test/built-ins/String/prototype/indexOf/searchstring-tostring-bigint.js`<br>`test/built-ins/String/prototype/indexOf/searchstring-tostring-errors.js`<br>`test/built-ins/String/prototype/indexOf/searchstring-tostring-toprimitive.js`<br>`test/built-ins/String/prototype/indexOf/searchstring-tostring-wrapped-values.js`<br>`test/built-ins/String/prototype/indexOf/searchstring-tostring.js`<br>`test/built-ins/String/prototype/indexOf/this-value-not-obj-coercible.js` | Implemented in JavaScriptRuntime.String.IndexOf and routed via JavaScriptRuntime.Object string member-call fast paths. Covered test262 cases exercise receiver validation, metadata, full search-string and position coercion including BigInt and Symbol rejection, and legacy positional behavior. The pre-existing upstream eval-dependent fixture remains unsupported, and boxed String wrapper behavior remains limited. |

### 22.1.3.10 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.iswellformed))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.isWellFormed | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js) |  | Implemented in JavaScriptRuntime.String.IsWellFormed for UTF-16 surrogate validation. The helper reflects string primitive contents only; there is no separate boxed String data slot model. |

### 22.1.3.11 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.lastindexof))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.lastIndexOf | Supported with Limitations | [`String_LastIndexOf_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_LastIndexOf_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/lastIndexOf/ExecutionTests.cs` | suite `built_ins.String.prototype.lastIndexOf`<br>`test/built-ins/String/prototype/lastIndexOf/name.js`<br>`test/built-ins/String/prototype/lastIndexOf/not-a-constructor.js`<br>`test/built-ins/String/prototype/lastIndexOf/not-a-substring.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T1.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T10.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T12.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T2.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T4.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T5.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T6.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T7.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T8.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A1_T9.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A10.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A11.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A4_T1.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A4_T2.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A4_T3.js`<br>`test/built-ins/String/prototype/lastIndexOf/S15.5.4.8_A4_T4.js`<br>`test/built-ins/String/prototype/lastIndexOf/this-value-not-obj-coercible.js` | Implemented in JavaScriptRuntime.String.LastIndexOf with ordinal search and exposed through ordinary String.prototype property dispatch. The covered test262 cases exercise metadata, receiver validation, search-string and position coercion, zero-argument undefined coercion, bounds, and empty searches. Boxed String wrapper and other exotic-object behavior remain limited. |

### 22.1.3.12 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.localecompare))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.localeCompare (numeric compare) | Supported with Limitations | [`String_LocaleCompare_Numeric.js`](../../../tests/Jroc.Tests/String/JavaScript/String_LocaleCompare_Numeric.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/localeCompare/ExecutionTests.Batch.cs` | suite `built_ins.String.prototype.localeCompare`<br>`test/built-ins/String/prototype/localeCompare/15.5.4.9_CE.js` | Returns a number (boxed double) consistent with ECMAScript compare semantics; numeric comparison and canonical-equivalence normalization are supported. Broader locale-sensitive collation remains limited. |

### 22.1.3.13 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.match))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.match | Supported with Limitations | [`String_Match_NonGlobal.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Match_NonGlobal.js)<br>[`String_Match_Global.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Match_Global.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/match/ExecutionTests.cs` | `test/built-ins/String/prototype/match/cstm-matcher-on-bigint-primitive.js`<br>`test/built-ins/String/prototype/match/cstm-matcher-on-boolean-primitive.js`<br>`test/built-ins/String/prototype/match/cstm-matcher-on-number-primitive.js`<br>`test/built-ins/String/prototype/match/cstm-matcher-on-string-primitive.js` | Implemented via JavaScriptRuntime.String.Match. For /g, returns an Array of full-match substrings (or null). For non-global, returns an exec-like Array with .index, .input, and null-prototype named .groups metadata. Symbol.match dispatch, receiver coercion, and built-in invocation ordering cover the checked-in legacy and modern test262 cases; broader RegExp exotic behavior remains limited. |

### 22.1.3.14 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.matchall))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.matchAll | Supported with Limitations | [`String_MatchAll_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MatchAll_Basic.js)<br>[`String_RegExp_NamedGroups_Indices.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_NamedGroups_Indices.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/matchAll/ExecutionTests.cs` | `test/built-ins/String/prototype/matchAll/cstm-matchall-on-bigint-primitive.js`<br>`test/built-ins/String/prototype/matchAll/cstm-matchall-on-number-primitive.js`<br>`test/built-ins/String/prototype/matchAll/cstm-matchall-on-string-primitive.js`<br>`test/built-ins/String/prototype/matchAll/regexp-prototype-has-no-matchAll.js`<br>`test/built-ins/String/prototype/matchAll/regexp-prototype-matchAll-invocation.js`<br>`test/built-ins/String/prototype/matchAll/regexp-prototype-matchAll-throws.js`<br>`test/built-ins/String/prototype/matchAll/regexp-matchAll-throws.js`<br>`test/built-ins/String/prototype/matchAll/regexp-get-matchAll-throws.js`<br>`test/built-ins/String/prototype/matchAll/flags-undefined-throws.js`<br>`test/built-ins/String/prototype/matchAll/regexp-is-null.js`<br>`test/built-ins/String/prototype/matchAll/regexp-is-undefined-or-null-invokes-matchAll.js`<br>`test/built-ins/String/prototype/matchAll/regexp-is-undefined.js`<br>`test/built-ins/String/prototype/matchAll/toString-this-val.js` | Implemented in JavaScriptRuntime.String.MatchAll through Symbol.matchAll delegation. Global RegExp inputs validate their flags before receiver coercion and return a lazy RegExp String Iterator; custom Symbol.matchAll methods and abrupt property access are forwarded. Null and undefined fall back through RegExpCreate, including empty-match iterator advancement. Broader RegExp exotic behavior remains limited. |

### 22.1.3.15 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.normalize))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.normalize | Supported with Limitations |  | suite `built_ins.String.prototype.normalize`<br>`test/built-ins/String/prototype/normalize/form-is-not-valid-throws.js`<br>`test/built-ins/String/prototype/normalize/length.js`<br>`test/built-ins/String/prototype/normalize/name.js`<br>`test/built-ins/String/prototype/normalize/normalize.js`<br>`test/built-ins/String/prototype/normalize/not-a-constructor.js`<br>`test/built-ins/String/prototype/normalize/return-abrupt-from-form-as-symbol.js`<br>`test/built-ins/String/prototype/normalize/return-abrupt-from-form.js`<br>`test/built-ins/String/prototype/normalize/return-normalized-string-from-coerced-form.js`<br>`test/built-ins/String/prototype/normalize/return-normalized-string-using-default-parameter.js`<br>`test/built-ins/String/prototype/normalize/return-normalized-string.js` | Implemented through .NET Unicode normalization forms with ECMA-262 NFC defaulting, form coercion, invalid-form RangeError behavior, and Symbol rejection. The exact Unicode data version follows the hosted .NET runtime. |

### 22.1.3.16 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.padend))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.padEnd | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js) | suite `built_ins.String.prototype.padEnd`<br>`test/built-ins/String/prototype/padEnd/exception-fill-string-symbol.js`<br>`test/built-ins/String/prototype/padEnd/exception-not-object-coercible.js`<br>`test/built-ins/String/prototype/padEnd/exception-symbol.js`<br>`test/built-ins/String/prototype/padEnd/fill-string-empty.js`<br>`test/built-ins/String/prototype/padEnd/fill-string-non-strings.js`<br>`test/built-ins/String/prototype/padEnd/fill-string-omitted.js`<br>`test/built-ins/String/prototype/padEnd/function-length.js`<br>`test/built-ins/String/prototype/padEnd/function-name.js`<br>`test/built-ins/String/prototype/padEnd/function-property-descriptor.js`<br>`test/built-ins/String/prototype/padEnd/normal-operation.js` | Implemented by the shared JavaScriptRuntime.String padding helper, including UTF-16 code-unit truncation, default and empty fillers, primitive filler coercion, Symbol rejection, receiver validation, and built-in metadata. Boxed String wrapper and other exotic-object edge cases remain limited. |

### 22.1.3.17 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.padstart))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.padStart | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js) | suite `built_ins.String.prototype.padStart`<br>`test/built-ins/String/prototype/padStart/exception-fill-string-symbol.js`<br>`test/built-ins/String/prototype/padStart/exception-not-object-coercible.js`<br>`test/built-ins/String/prototype/padStart/exception-symbol.js`<br>`test/built-ins/String/prototype/padStart/fill-string-empty.js`<br>`test/built-ins/String/prototype/padStart/fill-string-non-strings.js`<br>`test/built-ins/String/prototype/padStart/fill-string-omitted.js`<br>`test/built-ins/String/prototype/padStart/function-length.js`<br>`test/built-ins/String/prototype/padStart/function-name.js`<br>`test/built-ins/String/prototype/padStart/function-property-descriptor.js`<br>`test/built-ins/String/prototype/padStart/normal-operation.js` | Implemented by the shared JavaScriptRuntime.String padding helper, including UTF-16 code-unit truncation, default and empty fillers, primitive filler coercion, Symbol rejection, receiver validation, and built-in metadata. Boxed String wrapper and other exotic-object edge cases remain limited. |

### 22.1.3.17.1 ([tc39.es](https://tc39.es/ecma262/#sec-stringpaddingbuiltinsimpl))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| StringPaddingBuiltinsImpl | Supported with Limitations |  |  | Implemented by the shared JavaScriptRuntime.String.Pad helper for String.prototype.padStart and String.prototype.padEnd. It does not expose the abstract operation independently. |

### 22.1.3.17.2 ([tc39.es](https://tc39.es/ecma262/#sec-stringpad))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| StringPad | Supported with Limitations |  |  | Implemented by JavaScriptRuntime.String.BuildPadding with repeated filler truncation measured in UTF-16 code units. It is used internally by the shared padding helper. |

### 22.1.3.17.3 ([tc39.es](https://tc39.es/ecma262/#sec-tozeropaddeddecimalstring))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| ToZeroPaddedDecimalString | Not Yet Supported |  |  | Helper algorithm for formatting numbers during padding is not implemented. |

### 22.1.3.18 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.repeat))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.repeat | Supported | [`String_Repeat_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Repeat_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/repeat/ExecutionTests.cs` | suite `built_ins.String.prototype.repeat` | Implemented in JavaScriptRuntime.String.Repeat with RangeError for negative / non-finite counts, abrupt count coercion propagation, and a guard against extremely large outputs. Sixteen upstream test262 cases cover metadata, receiver validation, coercion, and normal behavior. |

### 22.1.3.19 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.replace))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.replace | Supported with Limitations | [`String_Replace_Regex_Global.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Replace_Regex_Global.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/replace/ExecutionTests.cs` |  | Implemented for string and RegExp search values, callable and string replacements, object @@replace dispatch, generic receivers, replacement-value coercion, and indexed capture substitutions. Named-capture replacement templates remain unsupported. |

### 22.1.3.19.1 ([tc39.es](https://tc39.es/ecma262/#sec-getsubstitution))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| GetSubstitution | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/String/prototype/replace/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/replaceAll/ExecutionTests.cs` |  | Implements $$, $&, $`, $', and indexed $n/$nn substitutions, including leading-zero, out-of-range, and unmatched-capture behavior. Named-capture $<name> substitutions remain unsupported. |

### 22.1.3.20 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.replaceall))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.replaceAll | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/replaceAll/ExecutionTests.cs` | `test/built-ins/String/prototype/replaceAll/cstm-replaceall-on-bigint-primitive.js`<br>`test/built-ins/String/prototype/replaceAll/cstm-replaceall-on-boolean-primitive.js`<br>`test/built-ins/String/prototype/replaceAll/cstm-replaceall-on-number-primitive.js`<br>`test/built-ins/String/prototype/replaceAll/cstm-replaceall-on-string-primitive.js`<br>`test/built-ins/String/prototype/replaceAll/replaceValue-call-abrupt.js`<br>`test/built-ins/String/prototype/replaceAll/replaceValue-call-each-match-position.js`<br>`test/built-ins/String/prototype/replaceAll/replaceValue-call-matching-empty.js`<br>`test/built-ins/String/prototype/replaceAll/replaceValue-call-tostring-abrupt.js`<br>`test/built-ins/String/prototype/replaceAll/replaceValue-fn-skip-toString.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-flags-no-g-throws.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-flags-null-undefined-throws.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-flags-toString-abrupt.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-get-flags-abrupt.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-isRegExp-abrupt.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-replacer-before-tostring.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-replacer-call-abrupt.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-replacer-call.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-replacer-is-null.js`<br>`test/built-ins/String/prototype/replaceAll/searchValue-replacer-method-abrupt.js` | Implemented for literal-string search values, callable and string replacements, global RegExp inputs, and object @@replace dispatch. RegExp detection and global-flag validation precede receiver and replacement coercion; callable replacements receive each match, position, and input, and abrupt completions propagate. Primitive search values do not observe prototype @@replace hooks. Named-capture $<name> substitutions remain unsupported. |

### 22.1.3.21 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.search))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.search | Supported with Limitations | [`String_Search_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Search_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/search/ExecutionTests.cs` | `test/built-ins/String/prototype/search/cstm-search-on-bigint-primitive.js`<br>`test/built-ins/String/prototype/search/cstm-search-on-boolean-primitive.js`<br>`test/built-ins/String/prototype/search/cstm-search-on-number-primitive.js`<br>`test/built-ins/String/prototype/search/cstm-search-on-string-primitive.js`<br>`test/built-ins/String/prototype/search/invoke-builtin-search.js`<br>`test/built-ins/String/prototype/search/invoke-builtin-search-searcher-undef.js` | Implemented via JavaScriptRuntime.String.Search for string and RegExp inputs and routed through string member-call fast paths when receiver typing is stable. Receiver coercion, built-in search invocation, observable @@search dispatch, and lastIndex preservation follow the covered test262 cases. Broader RegExp exotic behavior remains limited. |

### 22.1.3.22 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.slice))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.slice | Supported with Limitations | [`String_MemberCall_FastPath_CommonMethods.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MemberCall_FastPath_CommonMethods.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/slice/ExecutionTests.cs` | `test/built-ins/String/prototype/slice/S15.5.4.13_A1_T1.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T2.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T5.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T6.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T7.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T8.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T9.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T10.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A1_T15.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A10.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A11.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T1.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T2.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T3.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T4.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T5.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T6.js`<br>`test/built-ins/String/prototype/slice/S15.5.4.13_A2_T7.js` | Implemented in JavaScriptRuntime.String.Slice with ToIntegerOrInfinity-style coercion, negative index handling, and abrupt-completion propagation from object start/end coercions. Current bounded test262 coverage exercises boxed receivers, function-object receivers, metadata attributes, empty-string cases, and representative negative/omitted bound cases. |

### 22.1.3.23 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.split))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.split | Supported with Limitations | [`String_Split_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Split_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/split/ExecutionTests.cs` | `test/built-ins/String/prototype/split/argument-is-undefined-and-instance-is-string.js`<br>`test/built-ins/String/prototype/split/argument-is-void-0-and-instance-is-string-object-object-have-overrided-to-string-function.js`<br>`test/built-ins/String/prototype/split/argument-is-new-reg-exp-and-instance-is-string-hello.js`<br>`test/built-ins/String/prototype/split/argument-is-regexp-and-instance-is-number.js`<br>`test/built-ins/String/prototype/split/argument-is-regexp-a-z-and-instance-is-string-abc.js`<br>`test/built-ins/String/prototype/split/argument-is-regexp-d-and-instance-is-string-dfe23iu-34-65.js`<br>`test/built-ins/String/prototype/split/arguments-are-new-reg-exp-and-0-and-instance-is-string-hello.js`<br>`test/built-ins/String/prototype/split/arguments-are-new-reg-exp-and-1-and-instance-is-string-hello.js`<br>`test/built-ins/String/prototype/split/arguments-are-false-and-true-and-instance-is-object.js`<br>`test/built-ins/String/prototype/split/call-split-1-instance-is-number.js`<br>`test/built-ins/String/prototype/split/call-split-1-void-0-instance-is-number.js`<br>`test/built-ins/String/prototype/split/call-split-1-100-instance-is-number.js` | Implemented via JavaScriptRuntime.String.Split and returned as JavaScriptRuntime.Array. Separator omitted or undefined returns [input], empty-string and empty-RegExp separators split into individual UTF-16 code units, common built-in RegExp separators plus ToUint32 limit coercion are covered by bounded test262 evidence, and borrowed calls convert boxed Number receivers through their numeric primitive value. split still relies on JROC's pragmatic RegExp/@@split integration and does not yet claim full spec fidelity for capture insertion and other exotic separator cases. |

### 22.1.3.24 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.startswith))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.startsWith | Supported with Limitations | [`String_StartsWith_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_StartsWith_Basic.js)<br>[`String_StartsWith_NestedParam.js`](../../../tests/Jroc.Tests/String/JavaScript/String_StartsWith_NestedParam.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/startsWith/ExecutionTests.cs` | suite `built_ins.String.prototype.startsWith`<br>`test/built-ins/String/prototype/startsWith/coerced-values-of-position.js`<br>`test/built-ins/String/prototype/startsWith/length.js`<br>`test/built-ins/String/prototype/startsWith/name.js`<br>`test/built-ins/String/prototype/startsWith/not-a-constructor.js`<br>`test/built-ins/String/prototype/startsWith/out-of-bounds-position.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-position-as-symbol.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-position.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-searchstring-as-symbol.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-searchstring-regexp-test.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-searchstring.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-this-as-symbol.js`<br>`test/built-ins/String/prototype/startsWith/return-abrupt-from-this.js`<br>`test/built-ins/String/prototype/startsWith/return-true-if-searchstring-is-empty.js`<br>`test/built-ins/String/prototype/startsWith/searchstring-found-with-position.js`<br>`test/built-ins/String/prototype/startsWith/searchstring-found-without-position.js`<br>`test/built-ins/String/prototype/startsWith/searchstring-is-regexp-throws.js`<br>`test/built-ins/String/prototype/startsWith/searchstring-not-found-with-position.js`<br>`test/built-ins/String/prototype/startsWith/searchstring-not-found-without-position.js`<br>`test/built-ins/String/prototype/startsWith/this-is-null-throws.js`<br>`test/built-ins/String/prototype/startsWith/this-is-undefined-throws.js` | Implemented in JavaScriptRuntime.String.StartsWith and exposed through ordinary String.prototype property dispatch. The covered test262 cases exercise metadata, receiver validation, RegExp and Symbol rejection, Symbol.match lookup abrupt completion, string/position coercion, bounds, and empty searches. Boxed String wrapper and other exotic-object behavior remain limited. |

### 22.1.3.25 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.substring))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.substring | Supported with Limitations | [`String_Substring.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Substring.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/substring/ExecutionTests.cs` | suite `built_ins.String.prototype.substring` | Implemented in JavaScriptRuntime.String.Substring. Forty-six upstream test262 cases cover metadata, receiver conversion, boxed String length, abrupt ToPrimitive and argument coercion, clamping, truncation, and argument swapping. Broader exotic receiver behavior remains limited. |

### 22.1.3.26 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tolocalelowercase))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.toLocaleLowerCase | Supported with Limitations |  | suite `built_ins.String.prototype.toLocaleLowerCase`<br>`test/built-ins/String/prototype/toLocaleLowerCase/name.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/not-a-constructor.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/this-value-not-obj-coercible.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A10.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A11.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T1.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T2.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A6.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T4.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T5.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T6.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T7.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T8.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T9.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T10.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T11.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T12.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T13.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A1_T14.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/S15.5.4.17_A2_T1.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/Final_Sigma_U180E.js`<br>`test/built-ins/String/prototype/toLocaleLowerCase/special_casing_conditional.js` | Implemented in JavaScriptRuntime.String.ToLocaleLowerCase with the host current culture, Unicode full lowercase mapping for capital I with dot, context-sensitive final sigma handling, and standard String receiver validation. Twenty-two upstream test262 cases cover built-in metadata, non-constructibility, nullish receivers, legacy Unicode casing behavior, and conditional special casing. Locale-list argument validation and additional locale-specific casing requirements remain limited. |

### 22.1.3.27 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tolocaleuppercase))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.toLocaleUpperCase | Supported with Limitations |  | suite `built_ins.String.prototype.toLocaleUpperCase`<br>`test/built-ins/String/prototype/toLocaleUpperCase/name.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/not-a-constructor.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/this-value-not-obj-coercible.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A10.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A11.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T1.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T2.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A6.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T4.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T5.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T6.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T7.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T8.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T9.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T10.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T11.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T12.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T13.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A1_T14.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/S15.5.4.19_A2_T1.js`<br>`test/built-ins/String/prototype/toLocaleUpperCase/special_casing.js` | Implemented in JavaScriptRuntime.String.ToLocaleUpperCase with the host current culture, Unicode 16.0 full-uppercase special-casing mappings, and standard String receiver validation. Twenty-one upstream test262 cases cover built-in metadata, non-constructibility, nullish receivers, legacy Unicode casing behavior, and multi-code-point special casing. Locale-list argument validation and additional locale-specific casing requirements remain limited. |

### 22.1.3.28 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tolowercase))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.toLowerCase | Supported with Limitations | [`String_ToLowerCase_ToUpperCase_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_ToLowerCase_ToUpperCase_Basic.js) | suite `built_ins.String.prototype.toLowerCase`<br>`test/built-ins/String/prototype/toLowerCase/Final_Sigma_U180E.js`<br>`test/built-ins/String/prototype/toLowerCase/special_casing.js`<br>`test/built-ins/String/prototype/toLowerCase/special_casing_conditional.js` | Implemented in JavaScriptRuntime.String.ToLowerCase for definite string receivers, including the pinned Unicode full lowercase mapping for capital I with dot and context-sensitive final sigma behavior. |

### 22.1.3.29 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.tostring))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.toString | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | String.prototype.toString returns a primitive string only for primitive-string or boxed-String receivers. Incompatible receivers, including other primitive wrappers and arbitrary objects, are rejected even by borrowed functions from another realm. Preserved non-generic fixtures cover this behavior; broader boxed-object fidelity remains limited. |

### 22.1.3.30 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.touppercase))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.toUpperCase | Supported with Limitations | [`String_ToLowerCase_ToUpperCase_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_ToLowerCase_ToUpperCase_Basic.js) | suite `built_ins.String.prototype.toUpperCase`<br>`test/built-ins/String/prototype/toUpperCase/special_casing.js` | Implemented in JavaScriptRuntime.String.ToUpperCase for definite string receivers, including Unicode 16.0 full-uppercase special-casing mappings and multi-code-point expansions. |

### 22.1.3.31 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.towellformed))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.toWellFormed | Supported with Limitations | [`String_NewApis_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_NewApis_Basic.js) |  | Implemented in JavaScriptRuntime.String.ToWellFormed by replacing lone surrogates with U+FFFD. The helper targets primitive string contents rather than a spec-observable boxed String instance. |

### 22.1.3.32 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.trim))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.trim | Supported with Limitations | [`String_MemberCall_FastPath_CommonMethods.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MemberCall_FastPath_CommonMethods.js) |  | Implemented in JavaScriptRuntime.String.Trim via TrimEcma (explicit ECMAScript whitespace set). Not exhaustively validated against all edge-case observable behaviors (e.g., exotic receivers / property attributes). |

### 22.1.3.32.1 ([tc39.es](https://tc39.es/ecma262/#sec-trimstring))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| TrimString | Supported | `tests/Jroc.Test262.Tests/built-ins/String/prototype/trim/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/trimEnd/ExecutionTests.cs` | suite `built_ins.String.prototype.trim`<br>suite `built_ins.String.prototype.trimEnd` | Implemented by the shared JavaScriptRuntime.String trimming helpers. Fifty upstream test262 cases cover ECMAScript whitespace, generic receiver conversion, primitive-conversion precedence, abrupt completion, and Symbol rejection. |

### 22.1.3.33 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.trimend))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.trimEnd | Supported | [`String_MemberCall_FastPath_CommonMethods.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MemberCall_FastPath_CommonMethods.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/trimEnd/ExecutionTests.cs` | suite `built_ins.String.prototype.trimEnd` | Implemented in JavaScriptRuntime.String.TrimEnd (and TrimRight alias) via TrimEndEcma (explicit ECMAScript whitespace set). All twenty-three upstream test262 cases cover metadata, property descriptors, receiver validation, whitespace, Symbol rejection, and abrupt primitive coercion. |

### 22.1.3.34 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.trimstart))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.trimStart | Supported | [`String_MemberCall_FastPath_CommonMethods.js`](../../../tests/Jroc.Tests/String/JavaScript/String_MemberCall_FastPath_CommonMethods.js)<br>`tests/Jroc.Test262.Tests/built-ins/String/prototype/trimStart/ExecutionTests.cs` | suite `built_ins.String.prototype.trimStart` | Implemented in JavaScriptRuntime.String.TrimStart (and TrimLeft alias) via TrimStartEcma (explicit ECMAScript whitespace set). Twenty-three upstream test262 cases cover metadata, property descriptors, receiver validation, and abrupt primitive coercion. |

### 22.1.3.35 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype.valueof))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype.valueOf | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | String.prototype.valueOf requires primitive-string or boxed-String data and rejects incompatible receivers without invoking their conversion hooks. Native non-generic and cross-realm fixtures cover this brand-sensitive behavior; broader boxed-object fidelity remains limited. |

### 22.1.3.35.1 ([tc39.es](https://tc39.es/ecma262/#sec-thisstringvalue))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| ThisStringValue | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | Brand-sensitive toString and valueOf use ThisStringPrimitiveValue to return primitive-string or boxed-String data without generic receiver conversion. Other generic String methods retain their existing object-coercion paths. Broader internal-slot fidelity remains limited. |

### 22.1.3.36 ([tc39.es](https://tc39.es/ecma262/#sec-string.prototype-%symbol.iterator%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String.prototype[@@iterator] | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/Symbol.iterator/JavaScript/name.js)<br>[`not-a-constructor.js`](../../../tests/Jroc.Test262.Tests/built-ins/String/prototype/Symbol.iterator/JavaScript/not-a-constructor.js) | `test/built-ins/String/prototype/Symbol.iterator/name.js`<br>`test/built-ins/String/prototype/Symbol.iterator/not-a-constructor.js` | String.prototype[@@iterator] is exposed as a non-constructible built-in and returns public string iterator objects that iterate Unicode code points (surrogate pairs stay intact). Name/descriptor metadata for the method is now aligned with [Symbol.iterator] expectations in the covered test262 slice. |

### 22.1.4 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-string-instances))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String instance exotic object | Supported with Limitations | [`String_FromCharCode_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_FromCharCode_Basic.js) |  | String values remain primitives; property access relies on intrinsic fast paths rather than creating String objects with indexed exotic behaviors. Length and known member dispatch work, but property descriptors/boxing semantics are not implemented. |

### 22.1.4.1 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-string-instances-length))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String length property | Supported with Limitations | [`String_FromCharCode_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_FromCharCode_Basic.js) |  | Length is taken from the underlying .NET string (UTF-16 code units). Because strings are not boxed, property attributes (non-writable, non-enumerable) are not modeled. |

### 22.1.5 ([tc39.es](https://tc39.es/ecma262/#sec-string-iterator-objects))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| String iterator objects | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | Public string iterator objects are now created by String.prototype[@@iterator] and by the internal fast path used for for..of/Array.from. They preserve code-point iteration but do not yet implement every spec-visible internal slot or helper abstraction. |

### 22.1.5.1 ([tc39.es](https://tc39.es/ecma262/#sec-%stringiteratorprototype%-object))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| %StringIteratorPrototype% | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | The runtime now exposes a shared %StringIteratorPrototype% object and uses it as the prototype for returned string iterators. It is observable through Object.getPrototypeOf on iterator instances. |

### 22.1.5.1.1 ([tc39.es](https://tc39.es/ecma262/#sec-%stringiteratorprototype%.next))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| %StringIteratorPrototype%.next | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | The public %StringIteratorPrototype%.next implementation advances through Unicode code points and returns iterator result objects. Iterator closing/return semantics stay aligned with jroc's broader iterator model rather than the full spec algorithm text. |

### 22.1.5.1.2 ([tc39.es](https://tc39.es/ecma262/#sec-%stringiteratorprototype%-%symbol.tostringtag%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| %StringIteratorPrototype% [ %Symbol.toStringTag% ] | Supported with Limitations | [`String_Prototype_Iterator_Surface.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Prototype_Iterator_Surface.js) |  | The shared %StringIteratorPrototype% now exposes Symbol.toStringTag as "String Iterator". |

