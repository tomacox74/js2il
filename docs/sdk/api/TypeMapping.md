# API: JavaScript to .NET type mapping

These projections apply to generated imports from MSBuild-compiled assemblies
and to values returned by the in-memory compilation workflow.

The mapping depends on how the script is consumed:

| Workflow | Mapping source |
|---|---|
| MSBuild-generated `Import()` | JROC emits CLR signatures and generated contracts into the compiled JavaScript assembly. Use those generated signatures as the authoritative mapping. |
| In-memory compilation | Primitive exports become CLR values; functions become `JsCallable`; other objects use dynamic proxies unless the host supplies an optional contract. |

## Primitive values

| JavaScript value | Typical .NET projection |
|---|---|
| `number` | `double` (the runtime represents numbers as `System.Double`) |
| `bigint` | `System.Numerics.BigInteger`, including when boxed as `object` |
| `string` | `string` |
| `boolean` | `bool` |
| `undefined` | `null` |
| `null` | An opaque dynamic proxy when projected as `object`; `null` when a more specific generated reference contract permits no value |

## Objects / functions

MSBuild-generated contracts:

- Known exported JavaScript functions and arrows are generated as C# methods.
- Exported classes are generated as constructor contracts with `Construct(...)`.
- Exported object, array, constructor, and instance contracts implement
  `IDisposable`; they do not expose runtime marker interfaces.
- When analysis cannot determine a narrower public type, a signature may use
  `object` or a generated fallback contract. A strongly typed facade does not
  imply every JavaScript parameter and return value has a concrete CLR type.
  For example, a JavaScript function returning `a + b` for untyped parameters
  uses `object` because the result can be a number, a string, or a bigint.
- Methods with default, rest, or destructured parameters can expose
  `params object[]`. Each supplied element is a JavaScript argument; supplying
  no elements lets JavaScript apply its parameter defaults.
- Generator and custom iterable results use `IEnumerable<object>`; async
  generator and async iterable results use `IAsyncEnumerable<object>`.
- Date, RegExp, Error, Symbol, Map/Set/weak collections, ArrayBuffer,
  SharedArrayBuffer, DataView, and supported typed arrays use generated
  `IDisposable` contracts. Their nested values use the same projection rules.

In-memory module exports:

- Primitives are returned as normal CLR values.
- Function values are returned as stable `JsCallable` wrappers.
- Other non-primitive values are wrapped in a dynamic proxy so that:
  - member access (`obj.foo`)
  - member invocation (`obj.foo(1,2)`)
  - invocation of function values (`fn(123)`)

  are all marshalled onto the script thread and use JS calling conventions.

## Passing options from .NET

String-keyed `IDictionary<string, object?>` values are copied into JavaScript
objects at the hosting boundary. Entries, including entries in nested
dictionaries, use the same conversion as direct arguments: CLR numeric values
such as `long` and `decimal` become JavaScript numbers, `char` becomes a string,
delegates become callable, and JavaScript handles resolve to their original
values. CLR `null` represents `undefined`; use a JavaScript `null` value from
the same runtime for an explicit `null` entry. Repeated references and cycles
are preserved within one conversion. JavaScript writes do not change the
original dictionary; use a JavaScript object handle when the object needs to
retain identity across calls.

## Async

- A JS `Promise` can be projected as `Task`/`Task<T>`.
- Generated async functions/arrows use `Task`/`Task<T>` directly.
- `JsCallable.CallAsync<T>(...)` bridges a callable's Promise result to
  `Task<T>`.
- If the contract expects `Task<T>` and the JS side returns a non-promise value, it is treated as an already-completed task with that value.
- A CLR delegate callback result of type `Task`/`Task<T>`
  is exposed to JavaScript as a Promise. Faults and cancellation reject it.
- Disposing the owning runtime faults still-pending Promise-to-Task bridges
  with `ObjectDisposedException`.
