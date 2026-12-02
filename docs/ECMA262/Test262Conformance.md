# JROC Test262 Coverage Summary

[ECMA-262 Coverage Index](Index.md) | [History and runner notes](Test262ConformanceHistory.md)

Coverage for the current development branch. Counts and percentages are per standalone test, not execution variant.

[Language](#language-areas) | [Expressions](#expression-features) | [Statements](#statement-and-declaration-features) | [Built-ins](#built-in-objects-and-apis) | [Annex B](#annex-b-features)

## Overall ECMA-262 Areas

| Area | Verified passing | Known unsupported | No published result | Applicable tests | Verified |
|---|---:|---:|---:|---:|---:|
| Annex B | 615 | 471 | 0 | 1,086 | **56.63%** |
| Built-in objects and APIs | 23,448 | 64 | 0 | 23,512 | **99.73%** |
| Language syntax and semantics | 22,645 | 998 | 0 | 23,643 | **95.78%** |
| **Total** | 46,708 | 1,533 | 0 | 48,241 | **96.82%** |

## Language Areas

| Feature | Verified passing | Known unsupported | No published result | Applicable tests | Verified |
|---|---:|---:|---:|---:|---:|
| `arguments-object` | 261 | 2 | 0 | 263 | **99.24%** |
| `asi` | 102 | 0 | 0 | 102 | **100.00%** |
| `block-scope` | 144 | 1 | 0 | 145 | **99.31%** |
| `comments` | 46 | 6 | 0 | 52 | **88.46%** |
| `computed-property-names` | 48 | 0 | 0 | 48 | **100.00%** |
| `destructuring` | 19 | 0 | 0 | 19 | **100.00%** |
| `directive-prologue` | 55 | 7 | 0 | 62 | **88.71%** |
| `eval-code` | 0 | 347 | 0 | 347 | **0.00%** |
| `export` | 3 | 0 | 0 | 3 | **100.00%** |
| `expressions` | 10,790 | 248 | 0 | 11,038 | **97.75%** |
| `function-code` | 204 | 13 | 0 | 217 | **94.01%** |
| `future-reserved-words` | 55 | 0 | 0 | 55 | **100.00%** |
| `global-code` | 41 | 1 | 0 | 42 | **97.62%** |
| `identifier-resolution` | 14 | 0 | 0 | 14 | **100.00%** |
| `identifiers` | 268 | 0 | 0 | 268 | **100.00%** |
| `import` | 127 | 0 | 0 | 127 | **100.00%** |
| `keywords` | 25 | 0 | 0 | 25 | **100.00%** |
| `line-terminators` | 32 | 9 | 0 | 41 | **78.05%** |
| `literals` | 507 | 27 | 0 | 534 | **94.94%** |
| `module-code` | 594 | 0 | 0 | 594 | **100.00%** |
| `punctuators` | 11 | 0 | 0 | 11 | **100.00%** |
| `reserved-words` | 27 | 0 | 0 | 27 | **100.00%** |
| `rest-parameters` | 11 | 0 | 0 | 11 | **100.00%** |
| `source-text` | 1 | 0 | 0 | 1 | **100.00%** |
| `statementList` | 40 | 40 | 0 | 80 | **50.00%** |
| `statements` | 9,063 | 274 | 0 | 9,337 | **97.07%** |
| `types` | 106 | 7 | 0 | 113 | **93.81%** |
| `white-space` | 51 | 16 | 0 | 67 | **76.12%** |

## Expression Features

| Feature | Verified passing | Known unsupported | No published result | Applicable tests | Verified |
|---|---:|---:|---:|---:|---:|
| `addition` | 47 | 1 | 0 | 48 | **97.92%** |
| `array` | 52 | 0 | 0 | 52 | **100.00%** |
| `arrow-function` | 341 | 2 | 0 | 343 | **99.42%** |
| `assignment` | 483 | 2 | 0 | 485 | **99.59%** |
| `assignmenttargettype` | 324 | 0 | 0 | 324 | **100.00%** |
| `async-arrow-function` | 59 | 1 | 0 | 60 | **98.33%** |
| `async-function` | 89 | 4 | 0 | 93 | **95.70%** |
| `async-generator` | 618 | 5 | 0 | 623 | **99.20%** |
| `await` | 22 | 0 | 0 | 22 | **100.00%** |
| `bitwise-and` | 29 | 1 | 0 | 30 | **96.67%** |
| `bitwise-not` | 15 | 1 | 0 | 16 | **93.75%** |
| `bitwise-or` | 29 | 1 | 0 | 30 | **96.67%** |
| `bitwise-xor` | 29 | 1 | 0 | 30 | **96.67%** |
| `call` | 76 | 16 | 0 | 92 | **82.61%** |
| `class` | 3,955 | 104 | 0 | 4,059 | **97.44%** |
| `coalesce` | 24 | 0 | 0 | 24 | **100.00%** |
| `comma` | 5 | 1 | 0 | 6 | **83.33%** |
| `compound-assignment` | 434 | 20 | 0 | 454 | **95.59%** |
| `concatenation` | 4 | 1 | 0 | 5 | **80.00%** |
| `conditional` | 21 | 1 | 0 | 22 | **95.45%** |
| `delete` | 68 | 1 | 0 | 69 | **98.55%** |
| `division` | 43 | 2 | 0 | 45 | **95.56%** |
| `does-not-equals` | 36 | 2 | 0 | 38 | **94.74%** |
| `dynamic-import` | 940 | 1 | 0 | 941 | **99.89%** |
| `equals` | 45 | 2 | 0 | 47 | **95.74%** |
| `exponentiation` | 44 | 0 | 0 | 44 | **100.00%** |
| `function` | 258 | 6 | 0 | 264 | **97.73%** |
| `generators` | 285 | 5 | 0 | 290 | **98.28%** |
| `greater-than-or-equal` | 42 | 1 | 0 | 43 | **97.67%** |
| `greater-than` | 48 | 1 | 0 | 49 | **97.96%** |
| `grouping` | 8 | 1 | 0 | 9 | **88.89%** |
| `import.meta` | 21 | 1 | 0 | 22 | **95.45%** |
| `in` | 35 | 1 | 0 | 36 | **97.22%** |
| `instanceof` | 42 | 1 | 0 | 43 | **97.67%** |
| `left-shift` | 44 | 1 | 0 | 45 | **97.78%** |
| `less-than-or-equal` | 46 | 1 | 0 | 47 | **97.87%** |
| `less-than` | 44 | 1 | 0 | 45 | **97.78%** |
| `logical-and` | 17 | 1 | 0 | 18 | **94.44%** |
| `logical-assignment` | 78 | 0 | 0 | 78 | **100.00%** |
| `logical-not` | 17 | 2 | 0 | 19 | **89.47%** |
| `logical-or` | 17 | 1 | 0 | 18 | **94.44%** |
| `member-expression` | 1 | 0 | 0 | 1 | **100.00%** |
| `modulus` | 39 | 1 | 0 | 40 | **97.50%** |
| `multiplication` | 39 | 1 | 0 | 40 | **97.50%** |
| `new.target` | 14 | 0 | 0 | 14 | **100.00%** |
| `new` | 57 | 2 | 0 | 59 | **96.61%** |
| `object` | 1,148 | 22 | 0 | 1,170 | **98.12%** |
| `optional-chaining` | 37 | 1 | 0 | 38 | **97.37%** |
| `postfix-decrement` | 37 | 0 | 0 | 37 | **100.00%** |
| `postfix-increment` | 38 | 0 | 0 | 38 | **100.00%** |
| `prefix-decrement` | 34 | 0 | 0 | 34 | **100.00%** |
| `prefix-increment` | 33 | 0 | 0 | 33 | **100.00%** |
| `property-accessors` | 19 | 2 | 0 | 21 | **90.48%** |
| `relational` | 1 | 0 | 0 | 1 | **100.00%** |
| `right-shift` | 36 | 1 | 0 | 37 | **97.30%** |
| `strict-does-not-equals` | 28 | 2 | 0 | 30 | **93.33%** |
| `strict-equals` | 28 | 2 | 0 | 30 | **93.33%** |
| `subtraction` | 37 | 1 | 0 | 38 | **97.37%** |
| `super` | 90 | 4 | 0 | 94 | **95.74%** |
| `tagged-template` | 23 | 4 | 0 | 27 | **85.19%** |
| `tco-pos.js` | 1 | 0 | 0 | 1 | **100.00%** |
| `template-literal` | 56 | 1 | 0 | 57 | **98.25%** |
| `this` | 2 | 4 | 0 | 6 | **33.33%** |
| `typeof` | 15 | 1 | 0 | 16 | **93.75%** |
| `unary-minus` | 13 | 1 | 0 | 14 | **92.86%** |
| `unary-plus` | 15 | 2 | 0 | 17 | **88.24%** |
| `unsigned-right-shift` | 44 | 1 | 0 | 45 | **97.78%** |
| `void` | 8 | 1 | 0 | 9 | **88.89%** |
| `yield` | 63 | 0 | 0 | 63 | **100.00%** |

## Statement and Declaration Features

| Feature | Verified passing | Known unsupported | No published result | Applicable tests | Verified |
|---|---:|---:|---:|---:|---:|
| `async-function` | 72 | 2 | 0 | 74 | **97.30%** |
| `async-generator` | 300 | 1 | 0 | 301 | **99.67%** |
| `await-using` | 93 | 1 | 0 | 94 | **98.94%** |
| `block` | 21 | 0 | 0 | 21 | **100.00%** |
| `break` | 19 | 1 | 0 | 20 | **95.00%** |
| `class` | 4,261 | 106 | 0 | 4,367 | **97.57%** |
| `const` | 135 | 1 | 0 | 136 | **99.26%** |
| `continue` | 23 | 1 | 0 | 24 | **95.83%** |
| `debugger` | 2 | 0 | 0 | 2 | **100.00%** |
| `do-while` | 30 | 6 | 0 | 36 | **83.33%** |
| `empty` | 1 | 1 | 0 | 2 | **50.00%** |
| `expression` | 1 | 2 | 0 | 3 | **33.33%** |
| `for-await-of` | 1,234 | 0 | 0 | 1,234 | **100.00%** |
| `for-in` | 102 | 13 | 0 | 115 | **88.70%** |
| `for-of` | 744 | 7 | 0 | 751 | **99.07%** |
| `for` | 376 | 9 | 0 | 385 | **97.66%** |
| `function` | 422 | 29 | 0 | 451 | **93.57%** |
| `generators` | 263 | 3 | 0 | 266 | **98.87%** |
| `if` | 60 | 9 | 0 | 69 | **86.96%** |
| `labeled` | 22 | 2 | 0 | 24 | **91.67%** |
| `let` | 144 | 1 | 0 | 145 | **99.31%** |
| `return` | 16 | 0 | 0 | 16 | **100.00%** |
| `switch` | 88 | 23 | 0 | 111 | **79.28%** |
| `throw` | 14 | 0 | 0 | 14 | **100.00%** |
| `try` | 186 | 15 | 0 | 201 | **92.54%** |
| `using` | 76 | 2 | 0 | 78 | **97.44%** |
| `variable` | 163 | 15 | 0 | 178 | **91.57%** |
| `while` | 31 | 7 | 0 | 38 | **81.58%** |
| `with` | 164 | 17 | 0 | 181 | **90.61%** |

## Built-in Objects and APIs

| Feature | Verified passing | Known unsupported | No published result | Applicable tests | Verified |
|---|---:|---:|---:|---:|---:|
| `AbstractModuleSource` | 8 | 0 | 0 | 8 | **100.00%** |
| `AggregateError` | 25 | 0 | 0 | 25 | **100.00%** |
| `Array` | 3,081 | 0 | 0 | 3,081 | **100.00%** |
| `ArrayBuffer` | 196 | 0 | 0 | 196 | **100.00%** |
| `ArrayIteratorPrototype` | 27 | 0 | 0 | 27 | **100.00%** |
| `AsyncDisposableStack` | 104 | 0 | 0 | 104 | **100.00%** |
| `AsyncFromSyncIteratorPrototype` | 38 | 0 | 0 | 38 | **100.00%** |
| `AsyncFunction` | 17 | 1 | 0 | 18 | **94.44%** |
| `AsyncGeneratorFunction` | 21 | 2 | 0 | 23 | **91.30%** |
| `AsyncGeneratorPrototype` | 48 | 0 | 0 | 48 | **100.00%** |
| `AsyncIteratorPrototype` | 13 | 0 | 0 | 13 | **100.00%** |
| `Atomics` | 382 | 0 | 0 | 382 | **100.00%** |
| `BigInt` | 77 | 0 | 0 | 77 | **100.00%** |
| `Boolean` | 50 | 1 | 0 | 51 | **98.04%** |
| `DataView` | 561 | 0 | 0 | 561 | **100.00%** |
| `Date` | 594 | 0 | 0 | 594 | **100.00%** |
| `decodeURI` | 55 | 0 | 0 | 55 | **100.00%** |
| `decodeURIComponent` | 56 | 0 | 0 | 56 | **100.00%** |
| `DisposableStack` | 93 | 0 | 0 | 93 | **100.00%** |
| `encodeURI` | 31 | 0 | 0 | 31 | **100.00%** |
| `encodeURIComponent` | 31 | 0 | 0 | 31 | **100.00%** |
| `Error` | 58 | 0 | 0 | 58 | **100.00%** |
| `eval` | 0 | 10 | 0 | 10 | **0.00%** |
| `FinalizationRegistry` | 47 | 0 | 0 | 47 | **100.00%** |
| `Function` | 496 | 13 | 0 | 509 | **97.45%** |
| `GeneratorFunction` | 21 | 2 | 0 | 23 | **91.30%** |
| `GeneratorPrototype` | 61 | 0 | 0 | 61 | **100.00%** |
| `global` | 19 | 10 | 0 | 29 | **65.52%** |
| `Infinity` | 6 | 0 | 0 | 6 | **100.00%** |
| `isFinite` | 15 | 0 | 0 | 15 | **100.00%** |
| `isNaN` | 15 | 0 | 0 | 15 | **100.00%** |
| `Iterator` | 510 | 0 | 0 | 510 | **100.00%** |
| `JSON` | 165 | 0 | 0 | 165 | **100.00%** |
| `Map` | 204 | 0 | 0 | 204 | **100.00%** |
| `MapIteratorPrototype` | 11 | 0 | 0 | 11 | **100.00%** |
| `Math` | 327 | 0 | 0 | 327 | **100.00%** |
| `NaN` | 6 | 0 | 0 | 6 | **100.00%** |
| `NativeErrors` | 94 | 0 | 0 | 94 | **100.00%** |
| `Number` | 338 | 0 | 0 | 338 | **100.00%** |
| `Object` | 3,410 | 1 | 0 | 3,411 | **99.97%** |
| `parseFloat` | 54 | 0 | 0 | 54 | **100.00%** |
| `parseInt` | 55 | 0 | 0 | 55 | **100.00%** |
| `Promise` | 677 | 0 | 0 | 677 | **100.00%** |
| `Proxy` | 308 | 3 | 0 | 311 | **99.04%** |
| `Reflect` | 153 | 0 | 0 | 153 | **100.00%** |
| `RegExp` | 1,872 | 7 | 0 | 1,879 | **99.63%** |
| `RegExpStringIteratorPrototype` | 17 | 0 | 0 | 17 | **100.00%** |
| `Set` | 383 | 0 | 0 | 383 | **100.00%** |
| `SetIteratorPrototype` | 11 | 0 | 0 | 11 | **100.00%** |
| `ShadowRealm` | 63 | 1 | 0 | 64 | **98.44%** |
| `SharedArrayBuffer` | 104 | 0 | 0 | 104 | **100.00%** |
| `String` | 1,211 | 12 | 0 | 1,223 | **99.02%** |
| `StringIteratorPrototype` | 7 | 0 | 0 | 7 | **100.00%** |
| `SuppressedError` | 22 | 0 | 0 | 22 | **100.00%** |
| `Symbol` | 98 | 0 | 0 | 98 | **100.00%** |
| `Temporal` | 4,584 | 0 | 0 | 4,584 | **100.00%** |
| `ThrowTypeError` | 14 | 0 | 0 | 14 | **100.00%** |
| `TypedArray` | 1,438 | 0 | 0 | 1,438 | **100.00%** |
| `TypedArrayConstructors` | 736 | 0 | 0 | 736 | **100.00%** |
| `Uint8Array` | 68 | 0 | 0 | 68 | **100.00%** |
| `undefined` | 7 | 1 | 0 | 8 | **87.50%** |
| `WeakMap` | 141 | 0 | 0 | 141 | **100.00%** |
| `WeakRef` | 29 | 0 | 0 | 29 | **100.00%** |
| `WeakSet` | 85 | 0 | 0 | 85 | **100.00%** |

## Annex B Features

| Feature | Verified passing | Known unsupported | No published result | Applicable tests | Verified |
|---|---:|---:|---:|---:|---:|
| `built-ins/Array` | 1 | 0 | 0 | 1 | **100.00%** |
| `built-ins/Date` | 24 | 0 | 0 | 24 | **100.00%** |
| `built-ins/escape` | 16 | 0 | 0 | 16 | **100.00%** |
| `built-ins/Function` | 6 | 0 | 0 | 6 | **100.00%** |
| `built-ins/Object` | 1 | 0 | 0 | 1 | **100.00%** |
| `built-ins/RegExp` | 60 | 2 | 0 | 62 | **96.77%** |
| `built-ins/String` | 111 | 0 | 0 | 111 | **100.00%** |
| `built-ins/TypedArrayConstructors` | 1 | 0 | 0 | 1 | **100.00%** |
| `built-ins/unescape` | 19 | 0 | 0 | 19 | **100.00%** |
| `language/comments` | 8 | 0 | 0 | 8 | **100.00%** |
| `language/eval-code` | 0 | 469 | 0 | 469 | **0.00%** |
| `language/expressions` | 26 | 0 | 0 | 26 | **100.00%** |
| `language/function-code` | 159 | 0 | 0 | 159 | **100.00%** |
| `language/global-code` | 153 | 0 | 0 | 153 | **100.00%** |
| `language/literals` | 8 | 0 | 0 | 8 | **100.00%** |
| `language/statements` | 22 | 0 | 0 | 22 | **100.00%** |

## Reading the Tables

- **Verified passing**: the native harness confirms the expected outcome, including expected errors for negative tests.
- **Known unsupported**: explicitly excluded behavior, primarily `eval`.
- **No published result**: no published conformance result; does not imply support or failure.
- **Verified**: verified passing divided by applicable tests.

## Scope and Source

Counts cover unique standalone tests under `test/annexB`, `test/built-ins`, and `test/language` at the [pinned Test262 revision](https://github.com/tc39/test262/tree/2b2ecead6e828dd9af13a9ec72065e645724a50f/test). ECMA-402, staging, harness self-tests, and `_FIXTURE.js` support files are excluded.

Feature names follow upstream directories. Language-area totals overlap their expression and statement drill-downs; do not add them together. Native results include branch-local validation, not a claim of central trusted acceptance.
