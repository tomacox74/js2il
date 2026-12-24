# Changelog

All notable changes to this project are documented here.

For older release lines, browse [`docs/archive/changelog/Index.md`](docs/archive/changelog/Index.md). `CHANGELOG.md` remains the active changelog file.

## Unreleased

- **Breaking (generated C# facades):** Binary expressions can now generate
  `object` or `BigInteger` instead of `double` when the result is not guaranteed
  to be a JavaScript `number`. Async return types can change accordingly (for
  example, `Task<double>` to `Task<object>`). Update callers to use the new
  signature or pattern-match an `object` result.
- interop: unpack arguments for generated object and instance methods with
  default, rest, or destructured parameters; normalize nested dictionary
  options; and preserve `BigInteger` and polymorphic binary results across
  generated C# facades (#2526, #2527, #2528, #2529).
- compiler: fix a stack overflow when a bitwise initializer reads the
  parameter it redeclares, as seen when compiling Cheerio 1.2.0.
- compiler: restrict CLR type inference for `new` to explicitly registered
  instance types, and honor shadowed constructors. This prevents invalid casts
  for class fields initialized with `new Object()`.
- packaging: embed Source Link symbols in `Jroc.Core`, `Jroc.Runtime`, and
  `Jroc.SDK` assemblies so debuggers can load symbols directly from NuGet
  packages without a separate symbol download (#2478).

## v0.12.41 - 2026-12-02

- test262: verify 786 more pinned cases and record 85
  unsupported `eval` cases. Add legacy string and percent-escape helpers and
  Annex B HTMLDDA semantics; fix realm-owned restricted accessors, live Map
  traversal, Promise.try rejection values, and the Reflect prototype.
  Add legacy RegExp.compile, match accessors, and non-Unicode escape handling.
  Support sloppy Annex B function bindings and for-in initializers, preserve
  reference evaluation order, and reject missing exports of empty ES modules.
  Add opt-in hosted dynamic Function and ShadowRealm support, preserve
  computed object method source, extend proper tail calls, correct cyclic
  module function availability and primitive top-level await, and use host
  time-zone rules for Temporal ISO-relative calculations. All 871 cases
  previously without a published result now have a passing or documented
  unsupported outcome.
- test262: add 500 pinned cases: 72 passing Object, Proxy, and Symbol cases
  and 428 explicit `eval` skips, including 417 Annex B cases. Fix Object
  subclass construction and Symbol constructor behavior, and use same-agent
  realms in the native Test262 harness.
- test262: add 500 pinned cases: 143 passing cases and 357 explicit skips
  for unsupported `eval`. Honor Map entry getters and preserve the original
  exception when closing an iterator, correct Map prototype metadata, and wire
  RegExp string iterator ancestry and its `Symbol.toStringTag`.
- test262: verify 500 more pinned Temporal cases. Add `Temporal.Now` and
  Instant/ZonedDateTime conversion for UTC and fixed offsets, and correct
  rounding and conversion at Temporal's supported date and instant limits.
- test262: verify 500 more pinned Temporal cases. Add ISO-relative Duration
  rounding, comparison and totals, plus UTC and fixed-offset ZonedDateTime
  arithmetic, field replacement and PlainDate/PlainDateTime conversion.
- test262: verify 500 more pinned Temporal cases. Add ISO PlainDateTime
  field replacement and differences, and expand UTC and fixed-offset
  ZonedDateTime conversion, comparison, and projections.
- test262: verify 500 more pinned Temporal cases covering ISO PlainYearMonth
  conversion and arithmetic, PlainMonthDay leap-day handling, and PlainDate
  replacement and projections.
- test262: verify 500 more pinned Temporal cases. Implement ISO PlainDate
  differences and PlainDateTime arithmetic, rounding, date/time projections,
  and calendar/time replacement. Expand UTC and fixed-offset ZonedDateTime
  coverage.
- test262: verify 500 additional pinned Temporal calendar cases. Add ISO week
  accessors to PlainDate and PlainDateTime, and add PlainDateTime conversion,
  comparison, equality, and ISO calendar field accessors.

## v0.12.40 - 2026-11-20

- test262: port 300 new pinned Temporal.PlainDate cases with byte-identical
  upstream assertions. Add ISO date construction, from/compare/equals, branded
  Gregorian field accessors, calendar-aware add/subtract with exact whole-day
  balancing, and ISO string/JSON formatting. Preserve calendar conversion,
  field-validation and option-access order, date limits, month-code typing,
  overflow rules and intrinsic result prototypes. Add native PlainDate
  assertions and the complete five-type calendar-slot helper matrix. Supply the
  ISO constructor/field-accessor subset of PlainDateTime, PlainMonthDay,
  PlainYearMonth and UTC/fixed-offset ZonedDateTime needed by that matrix,
  with their type-specific limits, ISO toString/toJSON formatting and
  primitive-conversion TypeErrors. PlainDate.from coerces object month codes
  to strings. Broader operations on those types, non-ISO calendars, named-zone rules,
  PlainDate differences and Intl-aware formatting remain unsupported.
  No selected cases require eval, so this batch adds no skips.
- test262: port 300 additional pinned Temporal cases with byte-identical
  upstream assertions: 158 PlainTime and 142 Instant cases. Implement
  PlainTime.since/until, sharing exact nanosecond difference rounding and
  Duration balancing with Instant while preserving each type's default
  largest unit, signed rounding, option access order and positive-zero fields.
  Expand Instant difference, formatting, coercion and metadata coverage.
  Date/calendar interoperation remains unsupported. No selected cases require
  eval, so this batch adds no skips.

## v0.12.39 - 2026-11-15

- test262: port 300 additional pinned Temporal.Instant cases with byte-identical
  upstream assertions. Add ISO instant parsing, epoch factories and milliseconds,
  comparison and equality, exact time-unit arithmetic, since/until differences,
  timeline-directed rounding and UTC ISO/JSON formatting. Preserve conversion
  and option access order, range checks, extended Gregorian years, immutable
  intrinsic result prototypes and correctly rounded binary64 Duration slots.
  Normalize zero difference fields, reject non-string primitive conversions,
  and preserve unit-name versus unit-group validation order. Support UTC and
  minute-precision fixed-offset time zones in toString, including date rollover.
  Extend native Instant equality assertions and plural-unit checks. Broader
  date/calendar interoperation, other named time zones and Intl-aware formatting
  remain unsupported. No selected cases require eval; this batch adds no skips.
- perf(compiler): reuse lexical capture facts and index scope roots during
  symbol-table analysis instead of rebuilding ancestor sets and searching
  child scopes for every binding and AST node. Index identifier writes to
  avoid rescanning large modules for unchanged captured bindings and numeric
  provenance, and reject incompatible array-element candidates before their
  write walks. Preserve shadowing, hoisted closure TDZ checks and fixed-point
  type inference.
- test262: port 300 additional pinned Temporal.Duration cases with unchanged
  upstream assertions. Add abs, negated, with, day/time add and subtract,
  numeric compare, fixed-unit total and ISO-fallback toLocaleString.
  Preserve exact nanosecond arithmetic, correctly rounded numeric results,
  observable conversion order and intrinsic result prototypes. Fix boxed
  BigInt arithmetic lowering and explicit Number(BigInt) conversion; extend
  native Duration assertions and subclass checks. Calendar-relative operations,
  Duration.round and Intl-aware formatting remain unsupported. No selected
  cases require eval, so this batch adds no skips.
- test262: port 300 additional pinned Temporal.PlainTime cases with unchanged
  upstream assertions and no skips. Add core time construction, conversion,
  branded accessors, comparison, immutable updates, exact duration arithmetic,
  rounding and ISO formatting, plus the supporting Duration constructor/from,
  ISO string/JSON formatting and numeric-coercion rejection surface.
  Preserve coercion and option access order, constructor realms and
  subclass prototypes. Fix superclass construction of runtime function objects
  and captured/shadowing array-destructured parameters; reject invalid ISO signs
  and annotation syntax. Extend the native Temporal
  assertion and option-observer helpers. Full Temporal date/calendar APIs,
  general Duration operations and Intl-aware formatting remain unsupported.
- fix: keep duplicate-named function declaration scopes distinct and bind
  captured array/object rest patterns. Preserve native superclass replacement
  prototypes, public/private fields and private-method receivers, evaluating
  receivers once before arguments. Read Temporal newTarget prototypes exactly
  once after validation, reject invalid IANA annotation components and enforce
  exact boolean assertions in the native Temporal helpers. Generate lazy ISO
  regexes and share Temporal parsing, unit and rounding helpers.
- test262: port 300 additional pinned module-goal cases without skips or
  upstream source changes: 130 expected SyntaxError cases and 170 top-level
  await syntax-acceptance cases. Verify restricted bindings, declaration
  placement, private names and await operands across module statement contexts.
  Syntax acceptance does not imply coverage of awaited values or scheduling.
- test262: port 200 additional pinned primitive-conversion and binary-memory
  cases with unchanged upstream assertions and no skips. Fix TypedArray and
  ArrayBuffer call-versus-construction checks, TypedArray ToIndex and
  array-like length validation, observable iterator methods, buffer allocation
  and prototype ordering, DataView detachment checks, and Atomics.notify
  detached-buffer validation. Preserve custom TypedArray prototypes and
  cross-realm Array iterator prototypes.
- test262: port 200 additional pinned object, callable, and iterator protocol
  cases without changing upstream assertions or adding skips. Fix generator
  reentrancy and nested exception unwinding, async-generator receiver and
  return rejection handling, async-from-sync iterator closing, constructor
  realm/prototype selection, Date calls through bound functions, and permanent
  Map iterator exhaustion. Extend guarded ahead-of-time Function source
  discovery and the native observation harness; general runtime code generation
  and full function source reconstruction remain unsupported.

## v0.12.38 - 2026-11-13

- chore(release): build coordinated packages with stable SDK 11 while retaining
  net10.0 targets and the .NET 10 minimum. Gate publication on isolated CLI
  and SDK consumer checks, then publish the exact validated artifacts without
  rebuilding or repacking.
- fix(build): compile the net10.0 MSBuild task against pinned, private MSBuild
  reference packages instead of the executing SDK's assemblies. Add an
  SDK 11 coordinated-package trial with isolated .NET 10/11 CLI and Basic SDK
  consumers, without changing the release SDK.

## v0.12.37 - 2026-11-12

- docs(packaging): audit published NuGet metadata, branding, source debugging,
  legacy migration, and framework compatibility. Correct package README links,
  add complete examples and migration guidance, clarify compiler versus generated
  target requirements, and expose package homepage/release-history metadata.
- feat(cli): add `--target-framework net10.0|net11.0` for standalone output.
  Explicit targeting requires the matching .NET targeting pack. JROC can find
  an installed pack, or you can specify one with `--targeting-pack`. To build
  on .NET 11 and deploy to .NET 10, select `--target-framework net10.0` and
  provide a .NET 10 targeting pack. The default follows the compiler runtime.
- chore(build): adopt NuGet Central Package Management for third-party
  dependencies without changing versions. Keep packaged samples self-contained
  and preserve published-benchmark version selection and ingestion metadata.
- fix(cli): report argument-parsing failures on stderr and exit with status 1
  instead of returning success. Preserve successful explicit help and show
  the supported output flag for module-id compilation.
- fix(sdk): use the consuming project's targeting-pack assembly identities and
  runtime configuration when compiling JavaScript during MSBuild. Support
  .NET 11 SDK builds of `net10.0` hosts that execute on .NET 10-only runtimes,
  with packaged Basic-sample coverage for same-major and cross-major builds.
- fix(benchmarks): compare the same classic, non-strict Kraken source on JROC,
  Jint, Okojo, YantraJS, and SharpTS, preserving setup-only initialization and
  persistent timed workloads. Keep JROC hosting glue outside the workload and
  add cross-runtime preparation controls plus JROC/Jint audio smoke coverage.

## v0.12.36 - 2026-11-12

- fix(modules): preserve live default imports, indirect export identity, exported
  var initialization and destructuring updates; omit ambiguous star bindings.
  Enforce strict module namespace mutation and descriptor/TDZ semantics, name
  anonymous default declarations correctly, and await asynchronous module
  cycles without blocking dynamic imports. Port 200 pinned module-code cases
  with their sibling dependencies; none require eval.
- fix(runtime): preserve Promise rejection when then handlers are non-callable,
  make finally's thrower throw the original reason directly, and select the
  default Promise prototype from newTarget's realm. Port 200 pinned Promise
  cases covering combinators, reactions, and settlement ordering; none require
  eval. Correct one duplicate in the published Promise coverage count.
- test262: verify 100 additional pinned URI-decoding cases: 45 decodeURI and
  55 decodeURIComponent tests, covering malformed UTF-8, multibyte decoding,
  reserved characters, string coercion, and function metadata. All 200 required
  strict/non-strict variants pass without product changes or eval exclusions.
- fix(runtime): return valid native-function syntax from Function.prototype.toString
  for private methods without changing their names. Port ten pinned Test262
  Function failures: four private-method cases now pass, and six eval-dependent
  caller cases are explicitly skipped.
- test262: verify 1 additional pinned fixtures from native batch `c9ff873a-2c94-531e-a278-b041ee41b95a`.
- perf(compiler): preserve tagged property and array values through deferred
  numeric coercion and relational comparisons, avoiding numeric boxing without
  moving getters or coercions or changing dynamic fallback semantics.
- perf(compiler): retain early-bound intrinsics for contained local `this`
  aliases, including closure captures, while preserving per-global invalidation,
  conservative escape handling, and the unmodified-host-globals contract.
- fix(ci): find release publication runs through paginated workflow-specific
  history, match exact release tags, and allow cross-platform validation to
  complete before Linux/Windows smoke and BenchmarkDotNet/Mitata runs proceed.
- fix(compiler): preserve undefined when let/const initializers, assignments, or
  aliases read a hoisted numeric var before initialization, without inferring
  numeric return signatures for those values.
- perf(runtime): keep ordinary numeric property reads and existing-property
  assignments unboxed, and select numeric property helpers in generated IL while
  preserving conversion, descriptor, accessor, and exotic-object fallbacks.
- perf(runtime): streamline ordinary own-property reads and skip unrelated
  boxed-string metadata probes for named properties while preserving descriptor,
  accessor, prototype, and exotic-object fallbacks.

## v0.12.35 - 2026-11-04

- test262: complete the remaining 132 literals, line-terminators,
  reserved-words, rest-parameters, statementList, types, and white-space cases:
  33 verified passing additions and 99 explicit eval skips. All 873 pinned
  cases now have outcomes: 774 verified passing and 99 eval exclusions.
- fix(runtime): quantify literal Unicode RegExp surrogate pairs as scalar
  atoms, and preserve primitive receivers and inherited Proxy/accessor behavior
  when assigning properties on primitive values.
- fix(test262): validate runtime-negative exception types automatically and
  require parser SyntaxErrors at the declared strictness and parse goal for
  syntax-negative cases. Restore four original let/const temporal-dead-zone
  fixtures so their expected ReferenceErrors escape as declared by metadata.
- test262: complete the remaining 141 labeled, let, return, switch, try, and
  using cases: 100 verified passing additions and 41 explicit eval skips.
  All 575 pinned cases now have outcomes: 532 verified passing and 43 eval
  exclusions, including two restored original labeled completion scenarios.
- fix(compiler): check captured let assignments for temporal-dead-zone access,
  discover catch-pattern defaults and initialize their distinct lexical
  environments, and preserve proper tail returns from catch/finally without
  bypassing pending handlers or placing CLR tail calls inside handlers.
- test262: complete the remaining 74 classic-for, function-declaration,
  generator-declaration and if-statement cases: 38 verified passing additions
  and 36 explicit eval skips. All 1,171 pinned cases in these areas now have
  outcomes: 1,121 verified passing and 50 unsupported eval dependencies.
- fix(compiler): create the first captured for-loop let environment before
  testing the condition, initialize implicit arguments for `var arguments`,
  and prepare statically discoverable `Function.call` constructor sources
  while preserving receiver evaluation and replacement-call behavior.
- fix(test262): insert strict-only directives before the first source token
  without splitting leading string-valued expressions.

## v0.12.34 - 2026-10-26

- test262: resolve the remaining 154 class-statement, await-using and
  async-function results with 149 verified passing cases and explicit exclusions
  for three eval dependencies and two obsolete nonextensible-private proposals.
- feat(resources): implement lexical using/await-using lifetimes, reverse
  disposal, asynchronous ordering and suppressed errors across abrupt completion.
  Preserve callable resources and cleanup after exceptions across await/yield.
- fix(classes): preserve private-element ownership, initialization and brands,
  class heritage and TDZ, built-in subclass construction, static initialization
  and async super semantics. Support decorators on noncomputed public elements;
  computed/private decorated elements remain unsupported.
- fix(compiler): unwind destructuring iterator-close handlers before routing
  async-loop exceptions, preserve prepared constructor property names, and
  avoid private-element restrictions for classes without private methods.
- docs(ecma262): align section 9 environment, private-name, realm, execution
  context, agent and weak-reference coverage with the current implementation.
  Retain the missing agent-wide asynchronous module evaluation counter as an
  explicit gap rather than claiming complete execution-model support.
- docs(ecma262): restore subsection index tables with rolled-up section status.
  Keep nested indexes, section hubs and root statuses synchronized across the
  JSON generation and legacy split commands.
- ci(release): require Windows x64 and macOS ARM64 native CI suites and
  coordinated package validation before NuGet publication. Reuse existing
  shards, freeze the release tag's commit for testing and publishing, and keep
  publication credentials out of validation jobs.
- fix(portability): preserve fixture bytes across checkouts, normalize only
  project-source paths in IL snapshots, avoid Windows test-assembly file locks,
  and make cwd/socket-option assertions independent of OS path aliases and native
  boolean encodings. CLI help no longer invokes an interactive renderer under
  redirected output, and synchronous Atomics waits enforce a monotonic timeout.
- tooling(node): add a provenance-backed first public-API corpus with 19 original
  path, buffer, events and CommonJS/ESM scenarios, 32 pinned upstream discovery
  leads, explicit applicability/eligibility triage and offline-verified retained
  first-slice reports. Preserve known product gaps, raw diagnostic bytes and
  independent fixture/target/attempt identities without claiming whole-Node
  compatibility or introducing catalogue infrastructure.
- tooling(node): extend the differential harness with opt-in pinned-reference,
  public-CLI execution evidence, isolated bounded processes, typed observable
  comparisons and immutable offline bundles. Preserve paired observations and
  retries, distinguish product/reference/harness failures and record source,
  profile, policy and binary provenance without claiming trusted catalogue
  acceptance or a whole-Node compatibility score.
- tooling(node): define a pinned Node 24.22.1 compatibility measurement scope
  with a public API inventory, separate contract/implementation/behavior evidence,
  explicit outcome and denominator policies, and a strict reference-environment
  provenance check. Validate typed offline artifacts and separate target,
  implementation-evidence and reference-profile identities for future catalogue
  ingestion without introducing database dependencies. Pending registrations
  have their own digest, not an executable-corpus revision. This establishes
  measurement inputs, not a compatibility score.
- perf(compiler): share immutable LIR definition/use and ordered operand analysis
  across stack-scheduler stages; reuse private residency/ownership buffers and
  unchanged region/liveness layouts while retaining independent validation and
  fresh identity fallback.
- compiler: specialize stable parameters for closed-world local function
  expressions, extending callsite-driven typed signatures beyond declarations
  and arrows while preserving generic fallback for escapes, mixed callsites,
  and unresolved recursion. Keep strict ordinary function expressions
  direct-only when their invocation context is unobservable, avoiding function
  object construction and argument boxing at typed callsites. Audit expression
  value escapes as well as binding references so numeric self-calls cannot
  incorrectly specialize returned, stored, or callback function expressions.
- fix(test262): preserve YAML null, numeric and boolean specification identifiers
  and distinguish quoted strings in catalogue ingestion, enrichment and exports.
  Keep runner eligibility unchanged and reject conflicting immutable annotations
  rather than silently rewriting earlier evidence.
- perf(compiler): replace reflection-driven async/await and generator validation
  with typed child visits while preserving validation order, nesting state,
  shared-node protection, and malformed-AST handling. Add exhaustive parser-node
  coverage and same-host Stopwatch compile profiles.
- fix(test262): retain upstream specification identifiers and descriptive metadata
  in catalogue ingestion and exports. Add source-verified immutable enrichment for
  existing sealed corpora and a reporting view that preserves revision/path/digest
  provenance without interpreting legacy references as current-edition clauses.
- test262: complete the pinned variable and with statement areas with 148
  exact upstream fixtures: 116 verified cases and 32 explicit direct/indirect
  eval skips. Revalidate all 327 supported cases across 453 native variants;
  all 359 applicable cases now have a documented outcome.
- fix(compiler): preserve captured outer variables referenced in with
  expressions and bodies, box the environment once, and keep undefined,
  NaN, and Infinity dynamically shadowable in active and captured with scopes.
- fix(runtime): preserve the separate HasBinding, GetBindingValue, and
  SetMutableBinding steps for with environments, including Proxy trap order,
  strict-mode reads after unscopables deletes a binding, and sloppy var
  initializer writes. Preserve the symbol-valued unscopables key in Proxy
  traps on first use, without depending on earlier Symbol property access.
  Keep existing runtime helper overloads for compatibility.
- test262: register 339 more exact pinned class-definition fixtures: 265
  verified cases across all 505 required native variants and 74 explicit
  eval skips. Cover computed names, method restrictions, fields, subclass
  initialization, and class grammar. Separate private-brand, inheritance,
  decorator, and metadata-parser gaps remain deferred.
- fix(compiler): keep static-block var bindings inside their own block,
  including declarations nested in ordinary blocks. Accept new.target in
  class static blocks and lower it to undefined, including through lexical
  arrows, without changing ordinary nested function behavior.
- test262: verify 400 more pinned async class-method and element cases
  across all 790 required native variants. Cover private/static async
  methods, async-generator delegation and rejection, default parameters,
  lexical arguments/new.target, restricted caller/arguments properties,
  and class-element names, separators, and private-member forms. All
  cases pass without product or harness changes; none requires eval.
- test262: verify 400 more pinned class-generator method cases across all
  790 required native variants: 266 parameter-destructuring cases and 134
  async-generator method cases. Cover private/static methods, defaults,
  rest and nested patterns, iterator cleanup, promise rejection, delegated
  iteration, and restricted caller/arguments properties. All cases pass
  without product or harness changes; none requires eval.
- test262: verify 352 more pinned class-declaration method cases across all
  704 required native variants: 350 async-generator method parameter
  destructuring cases and both computed-accessor function-name cases.
  Cover defaults, rest, nested patterns, iterator cleanup, static methods,
  and private methods. No selected case requires eval.
- fix(runtime): assign specification-compliant names to computed class
  getters and setters, including static accessors and Symbol keys.
  Preserve the get/set prefix and trailing space for undescribed Symbols,
  and bracket described Symbol names, using the shared accessor-name helper.
- test262: port 339 exact pinned class-declaration element fixtures: 309
  verified cases across all 618 required native variants, plus 30 explicit
  eval skips. Cover private/public fields, private methods/accessors,
  computed names, initialization, and valid class-element syntax.
- fix(compiler): lower private field and accessor assignment targets in
  destructuring and for-in/for-of loop heads. Resolve receivers before
  property reads and rest copying, but defer private-brand checks until
  storing the extracted value. Preserve getter side effects, setter
  dispatch, readonly-member errors, and existing iterator cleanup.
  Separate class-definition, private-brand lifecycle, computed-name private
  scope, and indirect-super initialization gaps remain outside this batch.
- test262: verify 2 additional pinned fixtures from native batch `35ae23bc-1df9-5e1d-acb7-1f40b6d77cf3`.
- test262: complete the pinned core built-in RegExp inventory with 301 exact
  upstream fixtures: 294 verified cases across all 588 required native
  variants, plus seven explicit direct-eval skips. The core area now has
  1,872 verified cases and seven known unsupported cases out of 1,879;
  separately tracked Annex B RegExp cases are unchanged.
- fix(regexp): support the remaining binary properties, all seven Unicode
  string properties, and nested v-mode union/intersection/subtraction and
  string disjunctions using independently checksum-pinned Unicode 17 UCD
  and emoji data. Preserve JavaScript character-class escapes, word
  boundaries, scoped i/m/s modifiers, exact anchors, and mode-specific folding.
  Validate constructor patterns with the JavaScript parser, preserve
  constructor coercion/identity and escaped capture names, reset captures
  across every quantified alternative, reject optional empty iterations,
  and lower large quantifier bounds without the CLR integer syntax limit.
  Keep repetition-helper captures out of JavaScript results and replacements.
  Add native string-property harness helpers and the standard print binding.
- fix(compiler): traverse each canonical AST child once during symbol-table
  construction instead of visiting both reflected properties and ChildNodes.
  This removes exponential compilation of long concatenation chains exposed
  by three RegExp execution fixtures without increasing execution timeouts.
- test262: verify 200 more pinned built-in RegExp cases: the remaining 150
  generated Script_Extensions cases, all 38 generated General_Category cases,
  and twelve binary-property cases. All 400 required native variants pass;
  the selected cases do not require eval. Replace incomplete CLR category
  handling with independently checksum-pinned Unicode 17 ranges and exact
  aliases, and support ASCII, ASCII_Hex_Digit, Alphabetic, Any, Assigned,
  Bidi_Control, Bidi_Mirrored, Case_Ignorable, Cased,
  Changes_When_Casefolded, Changes_When_Casemapped, and Changes_When_Lowercased.
  Preserve complete-code-point matching, lone surrogates, scoped ignoreCase,
  and distinct u/v case-folding complement order for these properties.
  Remaining properties and v-set operations are covered by the final batch above.
- fix(perf): make the missing SharpTS hosting abstraction dependency available
  to BenchmarkDotNet's generated child executables as well as both benchmark
  hosts, fixing all eleven SharpTS Dromaeo/Kraken release benchmark failures.
  Disable unused native interop build generation and add child-process smoke
  coverage for source, published-package, and previous-host configurations.
  Pass package-selection properties through the environment so generated
  benchmark children use the requested current or previous published release.
- test262: verify 200 additional pinned built-in RegExp cases: 175 Unicode
  Script and 25 Script_Extensions property-escape cases, with all 400 required
  native variants passing and no eval-dependent cases in the selected batch.
  Generate Unicode 17 script ranges, exact aliases, extension overrides, and
  case-folding deltas from the independently checksum-pinned Unicode database.
  Preserve astral characters and lone surrogates, distinguish u/v complement
  ordering under ignoreCase, and honor scoped i modifiers. Add native
  buildString/testPropertyEscapes helpers without rewriting upstream assertions.
  Prioritize dense, disjoint code-point intervals so full Unknown-script checks
  stay within the normal execution budget without raising test timeouts.
  Weakly retain cold CLR regex instances so Unicode-wide matching does not pin
  input-sized backtracking buffers in the process-wide compilation cache.
  Remaining Unicode properties and v-set operations are covered by the later batches above.

## v0.12.33 - 2026-10-17

- test262: complete pinned identifiers and static-import coverage with 233
  newly verified exact fixtures: 116 identifier syntax negatives and 117
  import cases, with no eval-related skips. All 395 cases across both areas
  pass their 668 required native variants. Support static JSON/text/immutable
  byte imports and typed re-exports, preserving resource bytes and distinct
  request identities. Correct deferred evaluation, asynchronous dependency
  ordering, readiness checks, cached failures, and live star re-exports.
  Preserve computed class field keys for exotic superclass returns, reject
  namespace field definitions/private additions, and keep private-brand checks
  false after failed namespace initialization. Extend native deep equality,
  phase-checked resolution negatives, and binary/extensionless fixture support.
- test262: add 16 exact pinned expression fixtures: ten verified passing and
  six explicit eval-related skips. Preserve direct tail calls through nullish
  coalescing and final comma operands at the full upstream recursion depth,
  and cover seven additional template-literal syntax errors. General dynamic
  and tagged-template proper tail calls remain unsupported.
- test262: add 200 exact pinned language-expression fixtures: 147 verified
  passing and 53 explicit eval skips. Fix super reference ordering, compound
  and logical writes, updates and dynamic superclass construction; preserve
  tagged-template and with-bound call receivers, cooked/raw template values,
  frozen template descriptors and call-site identity. Correct import.meta
  identity and null prototypes, method new.target, parenthesized assignment
  name inference, and dynamic function-constructor grammar rejection. Separate
  CLR storage initialization from JavaScript super() while preserving
  inherited fields and verifiable constructor IL. Retain escaped super-call
  arrow contexts and built-in constructor invocation state; preserve native
  intrinsic prototype fallback and SuppressedError subclass storage.
- test262: verify 21 additional pinned fixtures from native batch `9b9d1107-5ce4-5b29-a78d-e2fe23f33aff`.
- test262: complete pinned dynamic-import coverage with 629 newly added exact
  fixtures and 301 existing parse-negative cases moved to canonical paths.
  All 940 non-eval cases pass 1,776 required native variants; explicitly skip
  the remaining eval-dependent case. Fix import options and coercion,
  asynchronous loading and cached failures, module namespace descriptors,
  default export names and escaped class metadata, JSON/text imports, and
  deferred evaluation with asynchronous dependencies. Add the in-memory
  `AdditionalModulePaths` option for ahead-of-time computed import targets.
- test262: complete pinned yield-expression coverage with 36 exact upstream
  fixtures; all 63 cases pass all 123 required native variants, with no
  eval-dependent cases in this area. Preserve delegated iterator receivers,
  argument counts and next values, forward return/throw with null-method and
  missing-method semantics, validate iterator results, and route operand and
  protocol errors plus delegated return completions through catch/finally.
- fix(ci): skip Test262 central validation and publication when native screening
  produces no patch, avoiding a missing validation artifact failure for empty batches.
- perf(compiler): reuse immutable boxed boolean and null primitives for
  object-valued constants, captured writes, calls, and resumable spills.
  Preserve typed boolean operations, null/undefined distinctions, and fresh
  JavaScript wrapper objects. Read mutable variable slots dynamically and load
  shared constant boxes directly where stack scheduling permits; reduce Stopwatch
  execution allocation by about 6 MB per invocation without changing either
  workload (#2308).
- perf(runtime): bulk-fill empty-RegExp split results directly in their final
  dense storage, setting array length once instead of growing per character.
  Preserve cached character strings, Unicode surrogate pairs, limits, and
  observable species/exec fallbacks (#746).
- perf(runtime): adaptively promote cached RegExp patterns after 64 dynamic or
  literal constructions, with at most 256 cached/in-flight compiled tiers.
  Preserve independent instance state, permanently retain the interpreted tier
  after promotion failure, and release compiled cache references on eviction.
  Cold patterns and runtimes without dynamic code stay interpreted (#2151).
- perf(runtime): recognize intrinsic RegExp species in guarded split fast paths,
  enumerate bounds for non-Unicode separators without captures, and build empty
  splits directly in pre-sized storage with cached character strings. Return the
  original input for no-match regexp replacements after observable work (#746).

## v0.12.32 - 2026-10-15

- perf(runtime): replace reflective dynamic Math dispatch with fixed-arity,
  receiver-independent built-ins; preserve member selection before argument
  evaluation, JavaScript coercion and mutable globals. Skip compiled static-field
  scans for runtime-owned types and correct oscillator profiling inputs (#2301).
- fix(runtime): initialize the realm's intrinsic RegExp constructor on first
  access so split and matchAll work in fresh hosted realms, including both
  unchanged Dromaeo regexp workloads with unmodified host globals (#2299).

## v0.12.31 - 2026-10-15

- test262: complete pinned new-expression, property-accessor, and this-keyword
  registration with 51 exact upstream fixtures: 43 verified passing (including
  two parse-negative cases) and eight explicit eval skips. Preserve spread
  arguments in HIR for every new-expression callee form, expand constructor
  arguments through the existing iterator-aware runtime dispatch, and retain
  constructor values across argument-side reassignment.
- test262: port 197 pinned core-expression cases: 181 verified passing,
  including 54 parse-negative cases, and 16 explicit eval skips. Reconcile
  existing operator coverage against the pinned corpus. Support short-circuit
  logical assignment to property/index targets, preserve computed update
  reference evaluation and key-coercion order, and dispatch instanceof through
  Symbol.hasInstance with the original receiver and boolean-coerced result.
  Proper-tail-call cases in coalesce and comma remain unverified.
- test262: complete async-arrow-function, async-function, await, and delete
  expression coverage with 73 exact pinned fixtures: 67 runnable cases and
  six explicit eval skips. Reconcile 53 already-registered delete cases omitted
  from the prior report. Preserve identifier references when deleting global
  constants, honor active and captured with-environments, and reject super
  deletion after this/key evaluation without property-key coercion or base
  access. Protected async throws now reach catch/finally before rejection,
  allowing finally throws to override the original completion.
- test262: complete Array, Date, and String registration with 76 exact pinned
  fixtures: 65 verified passing and eleven explicitly skipped for unsupported
  eval. Reconcile an existing three-case Array report overcount. Fix Array
  constructor length, Proxy spreadability keys, generic reduceRight safe-integer
  bounds, intrinsic toString fallback, String receiver brands and Symbol
  construction, Date default-hint coercion and full-range local timezone
  conversion, computed class-method home objects and super calls with spread,
  and duplicate named RegExp captures/backreferences. Add limited v-flag
  code-point matching and ASCII/Any/Han property escapes; advanced Unicode set
  operations remain unsupported. Date.toTemporalInstant returns exact branded,
  realm-owned Temporal.Instant values; other Temporal types and Instant
  arithmetic/parsing/formatting remain unimplemented.
- test262: verify 11 additional pinned fixtures from native batch `1dd3f7c7-0cc1-5787-a3c6-a181ccae9c87`.
- test262: complete pinned object-expression coverage with 341 new fixtures:
  325 verified passing and 16 explicitly skipped for unsupported eval.
  Reconcile 15 already-registered cases from the published remaining count;
  all 1,170 unique cases now have passing or known-unsupported results.
  Coerce computed keys before values, preserve discarded literal reads,
  infer anonymous definition names without renaming reused or spread values,
  honor Proxy spread trap order/enumerability, and omit legacy own
  caller/arguments properties from methods. Execute explicit Module-goal
  sources as ES modules even without imports/exports, including top-level
  await and undefined top-level this.
- test262: complete the remaining 391 async-generator expression cases:
  386 verified passing and five explicitly skipped for unsupported eval.
  Preserve named generator-expression self-bindings across deferred body
  execution and resumption by initializing them once at call time, before
  parameter defaults, instead of overwriting them on subsequent steps.
- test262: complete the remaining 212 async-generator statement/declaration
  cases: 211 verified passing and one explicitly skipped for unsupported eval.
  Await explicit return expressions and return-resumption values with the
  required promise-job ordering, preserve raw yielded values from manual async
  iterators, and route synchronous delegated-protocol exceptions into the
  generator's catch/finally handlers. Align await-field planning across callable
  forms with these implicit suspension points.
- test262: complete the remaining three addition, eight arrow-function, and six
  assignment-target cases: 14 verified passing and three explicitly skipped for
  unsupported eval. Fix addition's abrupt Symbol.toPrimitive conversions,
  recursively bind arrow destructuring targets without binding property keys,
  and honor Symbol.unscopables in active and captured with environments.
- test262: complete 21 function-code, 17 global-code, and one destructuring
  fixture: 25 verified passing and 14 explicitly skipped for direct or indirect
  eval. Add an explicit Script compilation goal and realm-owned global
  declaration/lexical binding semantics, native host-compiled `$262.evalScript`,
  and parse-negative SyntaxError screening. Fix duplicate parameter resolution
  and hoisted functions shadowing parameters or surviving var redeclarations.
  Verify resizable-buffer TypedArray destructuring without additional product changes.
- test262: reconcile 38 previously registered array-expression cases missing
  from the published conformance report. All 52 cases now have verified passing
  results; the reconciled fixtures pass all 76 default/strict variants and
  require no eval exclusions or compiler/runtime fixes.
- test262: complete the remaining 75 pinned compound-assignment cases: 55
  verified passing and 20 explicitly skipped because eval is unsupported.
  Preserve the resolved with-environment binding through getter/RHS side effects,
  enforce strict deleted-binding ReferenceError behavior, and evaluate computed
  compound-assignment bases and property keys only once.
- fix(runtime): enforce monotonic Atomics.waitAsync timeout deadlines instead
  of relying on fixed timer padding, preserving notification and cancellation.
- test262: complete the remaining 148 pinned class-expression fixtures: 87
  verified passing and 61 explicitly skipped because eval is unsupported.
  Fix repeated class identities/private brands, computed field evaluation,
  static initialization, optional private chains, lexical arrow receivers,
  async method failures and restricted method properties. Support guarded
  statically discoverable Function sources and their constructor realms.
  Preserve assignment-inferred class names before static initialization,
  distinguish global references from implicit arguments bindings in prepared
  Function factories, and keep function descriptor overrides in their owning realm.
- fix(compiler): lower public auto-accessors to private-backed getter/setter
  pairs, preserve source locations and initializer order, and reject
  unimplemented computed, private and decorated auto-accessor forms explicitly.
- feat(compiler): execute class decorators in source evaluation/reverse application
  order, with class contexts, validated replacements and added initializers.
  Preserve original class lexical bindings and reject unimplemented element decorators.
- test262: verify 23 additional pinned fixtures from native batch `2ff9167d-ea5d-5a2e-8341-83ec65c872b0`.
- fix(runtime): honor legacy Object accessor/prototype proxy traps, initialize
  Object prototype method metadata, and apply ordered toString brand and
  Symbol.toStringTag lookup without synthetic primitive/Date tags. String
  iterators inherit from Iterator.prototype. Port 20 pinned Object Test262
  cases: 19 verified passing and one explicitly skipped because eval is unsupported.
- test262: verify 5 additional pinned fixtures from native batch `8c13b2ba-4ccf-5ce1-a465-b4aad7a0e645`.
- fix(runtime): honor proxy prototype traps in Object.prototype.isPrototypeOf
  and legacy accessor lookup, check non-object arguments before coercing the
  isPrototypeOf receiver, expose its standard function metadata, and box
  primitive valueOf receivers; verify 10 previously failing pinned Test262 cases.
- fix(runtime): reject hashbang prefixes in dynamic Function-family parameter
  and body source after ordered, single argument coercion. Parse `.mjs` sources
  and Test262 module fixtures using the Module goal, including hashbang-only
  modules. Complete the remaining 30 pinned comments Test262 cases: 24 verified
  passing and six explicitly skipped because eval is unsupported.
- feat(compiler): add opt-in compilation-mode coverage with source locations,
  reasons, counts and percentages, text/JSON CLI and SDK analysis, partial
  unsupported reports, Test262 aggregation independent of correctness, and
  retained bounded CI artifacts.
- test262: verify 41 additional pinned fixtures from native batch `02bf3372-c399-58f9-994f-d0066e480749`.
- test262: verify 3 additional pinned fixtures from native batch `5583f6ad-630a-5ee6-b8ac-0041fd606eab`.
- fix(runtime): coerce computed property keys once, preserve class constructor
  metadata and property ordering, reject static prototype redefinitions, and
  resolve duplicate class accessors through their JavaScript descriptors.
  Complete all 48 pinned computed-property-names Test262 cases without skips.
- fix(runtime): give mapped and unmapped arguments objects an own
  Symbol.iterator property with the realm's original Array values function,
  preserving identity after Array.prototype mutation. Complete the remaining
  64 pinned arguments-object Test262 cases: 62 passing and two explicitly
  skipped because eval is unsupported.
- fix(runtime): expose legacy String anchor, blink, fixed, fontcolor, fontsize,
  and italics methods using shared receiver-first HTML construction and
  double-quote attribute escaping; verify 30 previously failing pinned
  Test262 cases.
- fix(runtime): implement Annex B Date getYear/setYear and the toGMTString
  alias, retain captured date values during year coercion, support local getters
  outside the CLR date range, and expose String big/bold HTML wrappers; verify
  30 previously failing pinned Test262 cases.
- refactor(runtime): move intrinsic metadata and prototype configuration from
  GlobalThis into the owning runtime implementations; keep realm bootstrap
  orchestration and shared Object, TypedArray, and NativeError setup centralized
  only at their appropriate family boundaries.
- fix(runtime): expose TypedArray reduce metadata and shared Array toString
  identity, validate toReversed receivers and post-coercion with indices, and
  implement Uint8Array Base64 decoding options, bounded chunk consumption,
  partial writes, and detached-buffer checks; verify 30 previously failing
  pinned Test262 cases.
- fix(compiler): enforce derived-constructor completion checks even when the
  result is discarded, preserve object return overrides and pre-super captured
  scopes, and check primitive returns after iterator cleanup; verify 30
  previously failing pinned Test262 constructor cases.
- fix(runtime): initialize RegExp getter names and metadata, return undefined
  for intrinsic-prototype flag receivers, and expose RegExp Symbol.species;
  verify 20 previously failing pinned Test262 cases.
- fix(runtime): select concrete TypedArray default prototypes from the new
  target's realm across numeric and BigInt constructors; verify 10 previously
  failing pinned Test262 cases covering no arguments, length, array-like,
  typed-array copy, and buffer construction.
- fix(runtime): complete cross-realm default-prototype selection for NativeError,
  Number, String, WeakRef, and FinalizationRegistry constructors; treat null
  Number/String prototypes as intrinsic fallbacks and verify 10 previously
  failing pinned Test262 cases.
- fix(runtime): use the new target's realm for built-in constructor default
  prototypes, including reflective Boolean wrappers; verify 10 previously
  failing pinned Test262 cases across Boolean, RegExp, collections, buffers,
  and DataView.
- feat(runtime): implement async iterator `Symbol.asyncDispose` with awaited
  return-method completion and promise rejection semantics; correct the
  `Symbol.asyncIterator` function name and verify 10 previously failing pinned
  Test262 AsyncIteratorPrototype cases.
- fix(runtime): correct async-generator intrinsic prototype metadata and
  dynamic-constructor function identity; port 10 previously failing pinned
  Test262 AsyncGeneratorFunction and AsyncGeneratorPrototype cases.
- fix(runtime): complete the synchronous generator intrinsic metadata surface;
  port 10 previously failing pinned Test262 GeneratorFunction and
  GeneratorPrototype cases.
- fix(runtime): preserve constructor realm ownership for cross-realm default
  prototypes and Array species creation; verify 10 previously failing pinned
  Test262 Array and AggregateError cases.
- fix(runtime): retain a reachable function's defining intrinsic graph across GC,
  preventing borrowed `Iterator.from` calls from switching realms; keep intrinsic
  caches collectible by storing long-lived CLR identities in realm-owned
  dictionaries rather than dependent handles (#2234).
- test262: add deterministic native-porting automation for the initial
  computed-property-name basics area, with killable native-harness workers,
  streamed and versioned resumable SQLite evidence, active-build provenance
  checks, byte-faithful registration and coverage generation, and exact patch
  manifests. GitHub App draft-PR publication remains staged pending a
  default-branch acceptance run.
- test262: prioritize current and historical MVP failure hints after validated
  master ranges with a durable post-upload reconciliation cursor, persistent
  pending work, component-aware 80/20 rotating intake and generated-merge
  recursion suppression; expose and verify native screening for async, agent,
  supported helper, module dependency, failure-cleanup and timeout shapes.

## v0.12.30 - 2026-09-30

- fix(compiler): support private receiver field loads and stores when private
  members are accessed from nested class callables and constructors; verify
  28 pinned class-expression cases.
- test262: retain 43 pinned class-expression cases requiring unsupported
  `eval` as skipped tests, ready to enable when `eval` support lands.
- test262: verify 370 additional pinned class-expression cases, primarily
  async methods and private class elements.
- test262: verify another 500 pinned class-expression cases covering class
  methods and related semantics.
- perf(compiler/runtime): pass proven numeric arguments unboxed to guarded
  String `charAt`, `charCodeAt`, `slice`, `substr`, and `substring` intrinsics;
  retain object coercion and prototype-override fallbacks.
- perf(benchmark): prototype scalar and Vector128 repeating-mask blocks for
  Prime's large-step marking path; keep production Prime code unchanged
  pending repeatable crossover and end-to-end Prime measurements.
- test262: verify 500 additional pinned class-expression cases covering class
  elements and parameter destructuring.
- perf(compiler): vectorize canonical local-const Int32Array OR loops with
  literal or immutable numeric bounds, preserving the scalar loop for
  dynamic properties, side-effecting bodies, and unsupported storage.
- perf(compiler/runtime): add guarded portable `Vector128<int>` OR-range
  infrastructure for contiguous `Int32Array` loops, with scalar edges,
  fallback, and disabled-intrinsics benchmark coverage.
- fix(runtime): implement observable RegExp.prototype symbol operations for
  match, matchAll, replace, search, and split, including overridden exec,
  lastIndex and flag access, generic receivers, species construction, and
  method metadata; verify 100 previously failing pinned Test262 cases.
- perf(compiler/runtime): recognize compatible Int32Array-backed bitset count
  loops and count clear bits in whole words with `BitOperations.PopCount`,
  preserving the scalar loop for dynamic bounds and backing storage.
- perf(compiler/runtime): recognize canonical Int32Array-backed first-zero-bit
  loops and search fixed, non-shared words with trailing-zero count; retain the
  original per-bit loop for dynamic indices and detachable/resizable buffers.
- perf(compiler): retain proven signed bitwise values and Int32Array reads in
  native `int32` locals, using numeric conversions only at JavaScript-number
  boundaries; preserve full-width unsigned shifts and dynamic loop arithmetic.
- perf(runtime): use a guarded contiguous `int` view for indexed Int32Array
  reads and writes on fixed backing storage, retaining the byte-oriented path
  for detached, resizable, and growable buffers.

## v0.12.29 - 2026-09-26

- test262: support the native `$262.agent` host and `atomicsHelper.js` for
  worker-based shared-memory tests; port 100 previously failing pinned Atomics
  wait, waitAsync, and notify cases.
- feat(runtime): coordinate synchronous and asynchronous Atomics waits with
  notifications, support BigInt64 waits, and add growable SharedArrayBuffers
  with species-aware slicing; port 100 previously failing pinned Test262 cases.
- fix(compiler): observe mutable global callable and constructor bindings,
  including replacements installed by a host, without disabling intrinsic
  fast paths. Add an explicit AOT host contract for guard-free global calls
  when source and host bindings are stable. Keep BigInt literals independent
  of the mutable `BigInt` global, and expose supported Promise and Uint8Array
  static methods through dynamic member lookup. Preserve direct calls when
  the only use of the global object is a strict identity comparison.
- fix(compiler/runtime): preserve compound operations on private fields and
  accessors, discover nested class callables, keep private accessors off public
  prototypes, initialize public static field descriptors, and invoke private
  static setters with brand checks. Preserve Promise rejection reasons and
  reject invalid `Promise.resolve` receivers; port 100 previously failing
  pinned Test262 cases.
- fix(runtime): allow public class methods on unbound or borrowed receivers and
  make Promise.race constructor-aware with proper capability, resolve, and
  iterator-close semantics; port 110 previously failing pinned Test262 cases.
- fix(compiler): bind synchronous generator parameters when the generator
  function is called, preserving initialized locals until the first resume;
  port 100 previously failing pinned Test262 generator-destructuring cases.
- perf(test262): compile and load one in-memory assembly per runnable
  JavaScript fixture folder during each xUnit run, retaining independent
  test cases and separate compilation for expected failures.
- feat(runtime): implement `Iterator.concat`, `Iterator.zip`, and
  `Iterator.zipKeyed` with iterable acquisition, padding, closing, and
  completion handling; port 100 previously failing pinned Test262 cases.
- feat(runtime): add Atomics integer typed-array read, write, and read-modify-write
  operations, plus isLockFree and pause; port 100 previously failing pinned
  Test262 cases across Number and BigInt typed arrays.
- feat(compiler): compile multiple independent JavaScript entry sources into
  one assembly via a public in-memory API or repeatable CLI inputs, preserving
  separate entry facades, a selected default entry, and per-entry source paths.
- fix(compiler): access static private class fields through their static storage
  in class methods and initializers; port 100 previously failing pinned
  Test262 class-expression and class-declaration cases.
- fix(runtime): implement canonical numeric-index get, has, define, and set
  semantics for Number and BigInt typed arrays, including receiver-aware writes,
  detached buffers, and coercion ordering. Correct ToIndex conversion for
  buffer-backed typed-array constructor offsets and explicit null lengths;
  verify 100 additional pinned Test262 typed-array cases.
- fix(compiler): support literal-named class accessors and fields and
  callable-expression computed class method and accessor names; port 100
  previously failing Test262 class expression and declaration cases.

## v0.12.28 - 2026-09-24

- test262: verify 102 additional pinned block-scope syntax cases covering
  redeclarations, for-in lexical bindings, and function-declaration positions.
- fix(runtime): add DataView Float16 reads and writes, reject writes to immutable
  ArrayBuffers before argument coercion, and correct resizable-view accessors
  and explicit-null byte lengths; port 50 previously failing Test262 DataView
  and ArrayBuffer cases.
- fix(runtime): preserve Date setter argument count and conversion order,
  including invalid-date snapshot behavior, full-year recovery, and TimeClip
  at extended-year limits; port 50 previously failing Test262 Date setter
  cases across local and UTC methods.
- fix(runtime): expose `Function.prototype[Symbol.hasInstance]` with its
  specified metadata and descriptor, including bound-function prototype checks
  and Symbol-as-primitive handling; port 10 previously failing Test262 cases.
- fix(runtime): make the `RegExp.prototype.flags` getter work on arbitrary
  object receivers, reading flag properties in specification order and
  propagating getter errors; port 10 previously failing Test262 cases.
- fix(runtime): snapshot `Array.prototype.reduce` length and dynamically probe
  each index, respecting holes, inherited elements, getters, deletions, and
  length changes; port 10 previously failing native Test262 cases.
- fix(runtime): treat `null` and `undefined` as already frozen or sealed in
  `Object.isFrozen` and `Object.isSealed`; port 10 pinned Test262 `Object` cases
  covering integrity checks, argument-object accessor descriptors, and
  observable `entries`/`values` operations.

## v0.12.27 - 2026-09-23

- perf/tooling: upgrade both benchmark hosts to BenchmarkDotNet
  `0.16.0-preview.2` and add a manual same-runner .NET 10 versus .NET 11 RC1
  JROC comparison workflow with per-child CLR telemetry and a shared
  benchmark profile. Regular benchmark and production targets remain .NET 10.
- fix(runtime): expose compiler-marked public class fields through exact-name
  own-property descriptors with current values and JavaScript class-field
  attributes, without reflecting unrelated CLR fields; port 10 upstream
  Test262 private-method/class-field sequencing cases.
- fix(compiler): recursively register only binding targets from nested
  destructuring parameters in class methods, preventing object property keys
  from leaking into method scope; port 10 corresponding upstream Test262 cases.
- fix(runtime): make `Array.prototype.reduceRight` dynamically probe indexed
  properties across its captured length, correctly handling sparse arrays,
  inherited values, accessors, deletions, and length mutation; port 10
  corresponding upstream Test262 cases.
- test(test262): port 516 upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering `Array`/`Array.prototype` iteration and sorting methods,
  `Iterator`/`Iterator.prototype` helper methods, `Map`/`Map.prototype`,
  `GeneratorPrototype`, `Error`/`Error.prototype`, `Boolean`, `BigInt`,
  `FinalizationRegistry`, `ArrayIteratorPrototype`, `Function.prototype.bind`,
  `MapIteratorPrototype`, `Date`, `NativeErrors`, and several other built-ins.
  Extended the native harness with `dateConstants.js` support so ported `Date`
  fixtures relying on the upstream date-constant helper values run natively.
- test(test262): port 591 more upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering `TypedArray`/`TypedArray.prototype`, `TypedArrayConstructors`,
  `Proxy`, `Reflect`, `NativeErrors`, `WeakMap.prototype`, `Number.prototype`,
  `Symbol`, `Object.prototype`, and `Promise`. No product or harness changes
  were required; all fixtures already passed under the existing runtime.
- test(test262): port 223 more upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering `String`/`String.prototype`, `Object`/`Object.prototype`, `Proxy`,
  `StringIteratorPrototype`, and additional `TypedArray` cases. No product or
  harness changes were required; all fixtures already passed under the
  existing runtime.
- test(test262): port 343 more upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering `language/statements` (`variable`, `with`, `try`, `for`, `using`),
  `language/identifiers`, `language/expressions` (`object`, `dynamic-import`),
  `language/arguments-object`, and `language/block-scope`. This is the first
  round to draw candidates primarily from `test/language` rather than
  `test/built-ins`. No product or harness changes were required; all
  fixtures already passed under the existing runtime.
- test(test262): port 433 more upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering language expression operators, template literals, language types,
  and additional `RegExp`, `WeakRef`, and `WeakSet` cases. No product or
  harness changes were required; all fixtures already passed under the
  existing runtime.
- test(test262): port 208 more upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering `language/function-code`, `Number` numeric-literal string
  conversions, `RegExpStringIteratorPrototype`, additional `RegExp`, and one
  `Set` case. No product or harness changes were required; all fixtures
  already passed under the existing runtime.
- test(test262): port 37 more upstream `test262` cases to `tests/Jroc.Test262.Tests`,
  covering `language/statements/let`, `language/expressions/object`,
  `language/expressions/assignmenttargettype`, and additional
  `language/expressions/assignment` cases. No product or harness changes
  were required; all fixtures already passed under the existing runtime.

## v0.12.26 - 2026-09-19

- perf(runtime): cache the compiled `Regex`, named-group table, and
  capture-reset metadata derived from a JavaScript pattern so re-evaluating the
  same regular expression literal or `new RegExp(source, flags)` no longer
  re-parses and re-compiles the pattern. Re-creating `emoji-regex`'s 14 KB
  literal drops from about 1 ms to 0.6 us, which is the dominant cost in the
  `string-width` mitata scenario (for example `npm ascii 25,000` improves from
  8,761 ms to 200 ms). The cache is keyed by pattern source plus the flags that
  affect compilation, is culture-invariant and atomic under concurrent misses,
  and incrementally evicts entries within both count and source-size limits.
- perf(compiler): lower regular expression literals through weak-keyed,
  immutable templates. Each evaluation still creates a distinct JavaScript
  `RegExp` with independent `lastIndex`, but skips repeated flag parsing and
  compiled-artifact lookup and does not observe a rebound global `RegExp`.
  A literal that fails at runtime (for example an unsupported flag) throws a
  fresh `SyntaxError` on every evaluation rather than replaying one instance.
- perf(compiler): early-bind `String.prototype.codePointAt` and
  `String.prototype.at` to their guarded string intrinsics, matching
  `charAt`/`charCodeAt`. `"世".codePointAt(0)` in a hot loop improves from about
  373 ns to 50 ns per call while preserving the pristine-prototype guard and the
  dynamic fallback.
- perf(compiler): use guarded fast paths for `RegExp.prototype.test` and
  `Number.isSafeInteger`, falling back to ordinary JavaScript dispatch after
  receiver, prototype, method, or global-binding mutation.
- perf(compiler): permit unmodified `let` and `var` function expressions to use
  stable direct calls after proven initialization, including calls reached
  through safely activated hoisted functions, and infer typed leading
  parameters when later parameters use destructuring.
- perf(runtime): iterate `Intl.Segmenter` results lazily with fresh iterators and
  allocation-light segment records instead of eagerly materializing an Array.
  Segment records support `delete` and re-add with ordinary key ordering, and
  the segment iterator prototype exposes `next` plus the
  `"Segmenter String Iterator"` toStringTag while inheriting `[Symbol.iterator]`.
- feat(node): expose the realm-owned `performance` global with
  `performance.now()`, identical to `require("node:perf_hooks").performance`;
  `now` is non-enumerable so `Object.keys(performance)` matches Node.
  The mitata managed runner now warms each case and uses this monotonic,
  high-resolution clock.
- fix(runtime): pack JavaScript arguments into CLR `params` arrays during
  dynamic static-class dispatch, including zero-argument and fixed-prefix
  calls. Remove the temporary JROC-only `string-width` benchmark rewrite so
  every runtime uses the common upstream-derived scenario source.

## v0.12.25 - 2026-09-18

- perf(mitata): measure simple-runner benchmarks in batches lasting at least
  10 ms so JROC and other runtimes cannot round sub-millisecond scenarios down
  to zero. Restore the bundled JROC path for `string-width` so the suite does
  not compile Mitata's unsupported optional dynamic import, and avoid a
  spread-to-variadic setup expression that JROC cannot lower correctly yet.

## v0.12.24 - 2026-09-18

- perf(mitata): use a shared monotonic high-resolution host clock for
  ClearScript, Jint, YantraJS, and Okojo benchmark timing instead of the
  millisecond-resolution `Date.now()`, preventing short scenarios from being
  recorded as zero-duration results.

## v0.12.23 - 2026-09-16

- perf/runtime: restore the `dromaeo-object-string` lead over Jint with
  vectorized ASCII detection before Unicode case conversion and guarded dense
  Array `join` reads. Preserve culture-specific casing, Unicode 16.0 mappings,
  indexed getters, inherited values, and mutation during coercion. The exact
  local scenario improves from 29.35 ms to 24.90-25.01 ms, versus
  Jint 4.16.2 at 26.50-27.18 ms in the corresponding runs.
- perf(compiler): extend the `+=` string concatenation builder to non-captured
  locals whose initializer is not statically a string (for example
  `var s = new String(); s += "a"`). The first append applies the full `+`
  operator (ToPrimitive, Symbol TypeError) and later appends reuse a
  compiler-private accumulator that every JavaScript-visible read
  materializes. `dromaeo-object-string` allocations fall from 46.7 MB to
  21.7 MB per operation and the mean improves to 20.16 ms versus Jint at
  26.58 ms in the same run.

## v0.12.22 - 2026-09-16

- perf/dependencies: update benchmark comparison runtimes to Jint 4.16.2,
  YantraJS.Core 1.2.476, and ClearScript V8 7.5.1.1. Keep Okojo on its
  latest published package, 0.1.2-preview.1, because no stable release is
  available.
- test262/runtime/docs: port 10 previously failing pinned Array and String
  fixtures. Correct Array `length` coercion order, canonical-equivalent
  `localeCompare` results, and Unicode 16.0 full/context-sensitive case
  conversion.
  Optimize Array length validation with an inline-friendly numeric fast path
  and single-pass primitive coercion while retaining both object coercions.
- test262/docs: verify 500 additional current-provenance pinned
  destructuring-binding fixtures: 75 `const`, 258 `for`, 87 `let`, 63
  `try`, and 17 `var` declaration cases. All 1,000 metadata-selected
  strict/non-strict variants and all 500 native fixtures pass without
  compiler, runtime, or harness changes.
- test262/docs: verify 500 additional current-provenance pinned language
  fixtures: 161 arguments-object, 165 class-expression, 53 call-expression,
  42 `super`, 32 `new`, 12 function-expression, 11 `new.target`, 11 `yield`,
  six `await`, two arrow-function, one async-function, and four
  function-code cases. All 934 metadata-selected variants and all 500 native
  fixtures pass without compiler, runtime, or harness changes.
- test262/runtime/docs: port 100 previously failing pinned Object and Proxy
  fixtures covering internal-method forwarding, trap invariants, own-key
  ordering, descriptor transitions, extensibility, sealing, and freezing.
  Correct the associated object-property and Proxy runtime behavior.
- test262/runtime/docs: port 100 previously failing pinned Iterator fixtures
  covering helper protocol validation, callback ordering, iterator closing,
  lazy return forwarding, reentrancy, flatMap flattening, subclassing, and
  intrinsic descriptors. Align iterator records and helper state transitions
  with ECMA-262.
- test262/docs: verify 500 additional current-provenance pinned generator and
  method-definition fixtures: 181 generator expressions, 165 generator
  declarations, 61 async-generator declaration/expression cases, and 93
  object method-definition cases. All 952 metadata-selected variants and all
  500 native fixtures pass; the native Test262 language harness now correctly
  registers parse-negative fixtures alongside execution cases.
- test262/docs: verify 500 additional positive pinned class-declaration
  fixtures: 209 method-parameter-destructuring cases, including static and
  private methods, plus 291 class-element cases covering private names, class
  fields, line-terminator separation, computed Symbol names, and static element
  grammar. All 1,000 metadata-selected strict/non-strict variants and all 500
  native fixtures pass without compiler, runtime, or harness changes.
- test262/docs: verify 500 additional positive pinned class-declaration
  method-parameter-destructuring fixtures: 236 private generator methods, 116
  private static methods, 87 static methods with default parameters, and 61
  private methods with default parameters. All 1,000 metadata-selected
  strict/non-strict variants and all 500 native fixtures pass without compiler,
  runtime, or harness changes.
- test262/runtime/docs: port 100 pinned Promise fixtures covering constructor
  capabilities, combinators, static methods, species, and prototype methods.
  Make Promise.reject constructor-generic so custom constructors receive and
  validate the NewPromiseCapability executor and rejection function.
- test262/docs: verify 100 additional pinned Number fixtures covering
  constructor/static property descriptors and Number.prototype formatting,
  coercion, receiver validation, radix conversion, and callable metadata. All
  200 metadata-selected variants and all 100 native fixtures pass without
  compiler, runtime, or harness changes.
- test262/docs: verify 100 additional explicit-resource-management and Symbol
  fixtures: 88 DisposableStack cases and 12 well-known Symbol descriptor and
  Symbol.prototype cases. All 100 native fixtures pass without compiler,
  runtime, or harness changes.
- test262/docs: verify 500 additional pinned statement syntax parse-negative
  fixtures: 145 class, 66 switch, 49 for, 33 async-generator, 32 generator,
  29 if, 27 let, 26 const, 25 await-using, 21 using, and 47 other
  async-function, block, break, continue, debugger, do-while, labelled, and
  try grammar cases. All 965 metadata-selected variants and all 500 native
  fixtures pass without compiler, runtime, or harness changes.
- test262/runtime/docs: port 100 Test262 fixtures: 66 Array, 30 TypedArray,
  and four DisposableStack cases. Align direct Array calls with the generic
  algorithms for coercion, holes, species, sparse lengths, and resizable views;
  make Array.prototype an Array exotic object; preserve Proxy `has` traps in
  prototype lookup; and return `undefined` for invalid TypedArray indexed
  property reads. Referencing the global `eval` value is now supported while
  invoking unsupported direct eval remains rejected.
- test262/docs: verify 500 additional pinned expression parse-negative fixtures:
  301 dynamic-import, 91 assignment-target, 48 async-generator, 46 class, and
  14 other assignment, call, coalesce, conditional, and delete grammar cases.
  All 960 metadata-selected variants and all 500 native fixtures pass without
  compiler, runtime, or harness changes.
- runtime: correct Array/TypedArray review edge cases: ordered array-like `set`
  reads and overlap handling, species-aware bit-preserving `slice`, permanently
  completed iterators, explicit `lastIndexOf` arguments, empty `join` coercion,
  and observable element `toLocaleString` calls. Expose the affected TypedArray
  methods on the shared prototype and honor custom Object `toString` methods
  from `Object.prototype.toLocaleString`.
- test262/runtime/docs: port 100 Array and TypedArray fixtures covering
  resizable and detached ArrayBuffer views. Harden generic Array iteration,
  search, and locale-string behavior; preserve TypedArray validation, species,
  coercion, and write semantics across buffer state transitions.
- test262/runtime/docs: port 100 previously failing TypedArray fixtures. Add
  TypedArray prototype intrinsic dispatch for `forEach`, `includes`, and
  `subarray`; support RAB/detached-buffer validation and iteration, BigInt
  subarray species construction, and native RAB test helpers.
- test262/docs: verify 412 additional indexed-collection and shared-memory API
  fixtures: 328 TypedArray-family, one ArrayBuffer, 32 SharedArrayBuffer, and
  51 Atomics cases. The native Test262 helper now preserves typed-array
  constructor identity and supplies Uint8Clamped byte-conversion expectations;
  all 412 fixtures pass in the native harness.
- test262/docs: verify 500 additional positive class-declaration fixtures: 409
  class-method parameter-destructuring cases and 91 declaration, computed-name,
  accessor, async-generator, and definition cases. All 1,000 metadata-selected
  strict/non-strict variants and all 500 native fixtures pass without compiler,
  runtime, or harness changes.
- test262/docs: verify 500 additional class-expression fixtures: 236 private
  method-destructuring cases and 264 class-element cases covering private names,
  field initializers, line-terminator separation, and valid or invalid static
  class-element grammar. The group contains 444 positive and 56 parse-negative
  fixtures; all 1,000 metadata-selected variants and all 500 native fixtures pass
  without compiler, runtime, or harness changes.
- test262/runtime/docs: port 100 previously failing `AsyncDisposableStack`
  fixtures. Add the constructible global and its intrinsic prototype surface,
  synchronous/asynchronous disposable-resource registration, ordered asynchronous
  disposal, error suppression, and stack transfer via `move()`.
- runtime/test262: harden explicit resource management beyond the initial batch:
  preserve required await boundaries, ignore synchronous disposer return values,
  reject invalid async receivers, release resource storage, and preserve
  suppressed-error descriptors and thrown values. Complete the synchronous
  `DisposableStack` API and schedule thenable assimilation as Promise jobs.
- compiler: preserve rest-argument constructor arity and generated class
  field/method storage and private brands when a built-in superclass supplies
  the actual receiver.
- test262: track asynchronous completion and assertion failures per execution,
  including missing or repeated `$DONE` and native `assert.throwsAsync`
  semantics, while preserving the pinned harness's falsy `$DONE` convention.
  Previously swallowed asynchronous assertions are now surfaced. Promise
  resolving functions share a first-resolution guard
  even while adopted thenables remain pending.
- runtime: preserve observable Promise constructor lookups in `await`, await
  async-from-sync iterator values, keep explicit async iterators unwrapped, and
  defer iterator `return` lookup until closing. Preserve throw completions over
  close errors and avoid closing or extra awaits after iterator-step failures.
- compiler/runtime: propagate exceptions from resumed async code to the original
  promise. Serialize async-generator requests, await yielded values, support
  asynchronous `yield*` delegation, and retain destructuring TDZ checks across
  suspension.
- test262: provide the native Temporal observation helpers used by
  `Array.fromAsync` evaluation-order fixtures.
- test262/docs: verify 500 class-expression fixtures: 452 method
  destructuring cases and 48 class-element cases covering private names,
  line-terminator separation, computed Symbol names, and field
  initialization. All 1,000 metadata-selected variants and all 500 native
  fixtures pass without compiler, runtime, or harness changes.

## v0.12.21 - 2026-09-09

- runtime/performance: reduce `JSON.parse` execution time and allocations by
  omitting source records without a callable reviver, filling pre-sized property
  stores with unboxed values, and reusing bounded thread-local property layouts.
  Cached layouts contain no parsed values or realm objects and do not intern JSON
  property names. Preserve duplicate-key ordering, descriptors, and reviver sources.
- test262/compiler/runtime/docs: port 100 Promise combinator cases: 57
  `Promise.all` and 43 `Promise.allSettled` fixtures. Make generated Promise
  subclasses constructible, including rest/excess constructor arguments and
  implicit derived constructors.
- test262/runtime/docs: port 100 catalog-failing Array and Promise cases.
  Add `Array.fromAsync` with ordered sync/async iteration, thenable awaiting,
  mapper and `thisArg` handling, custom constructors, and abrupt iterator
  closing semantics. Capture iterator `next` before constructing the result,
  await final sync-iterator values, preserve async-from-sync microtask ordering,
  and distinguish asynchronous wrapper closing from synchronous closing on
  yielded-value rejection.
- test262/docs: verify four Array static-method cases for `Array.from` and
  `Array.of`, covering mutation during mapping, alternate constructors,
  non-constructibility, and abrupt proxy property definition. All four native
  fixtures pass without compiler, runtime, or harness changes.
- test262/docs: complete this branch's 500-fixture conformance batch with 496
  class-expression fixtures, alongside the four Array static-method cases above. The
  class fixtures cover computed accessor/method/field names and generator or
  async-generator method parameter destructuring. All metadata-selected variants
  and all 500 native fixtures pass without compiler, runtime, or harness changes.
- test262/docs: verify 500 lexical grammar and source-code cases: 360 positive
  execution fixtures and 140 parse-negative fixtures cover automatic semicolon
  insertion, comments, whitespace, line terminators, Unicode identifiers,
  keywords and reserved words, directive prologues, statement lists, and
  script-code parsing. All 500 native fixtures pass without compiler, runtime,
  or harness changes.

## v0.12.20 - 2026-09-08

- benchmarks: add Kraken 1.1 `json-parse-financial` with the pinned upstream
  dataset and 1,000 parses per invocation, enabled by default for jroc and Jint.
- runtime: move Promise constructor descriptor initialization and static-method
  adapters into Promise, preserving realm bootstrap order and property metadata.
- test262/runtime/docs: port 100 Promise and AggregateError cases from a
  failure-focused batch (87 initially failing in the native harness).
  Promise combinators now use constructor-aware capabilities, ordered
  per-element resolution, guarded callbacks, and specification-compliant
  iterator closing; add Promise.allKeyed and Promise.allSettledKeyed, apply
  species constructors in then/finally, and support AggregateError cause
  options.
- test262/docs: verify 500 expression syntax and operator cases: 253 positive
  execution fixtures and 247 parse-negative fixtures cover assignment targets,
  object-initializer grammar, compound and logical assignment, arithmetic and
  shift operators, and strict equality. All 500 native fixtures pass without
  compiler, runtime, or harness changes.
- test262/compiler/runtime/docs: port 100 failing `%TypedArray%.prototype`
  cases across `copyWithin`, `entries`, `every`, `fill`, `filter`, `find`, and
  `findIndex`. Add resizable-buffer and detachment semantics, complete
  `filter` species construction, materialize block-scoped function
  declarations, and box value-type results returned through object-typed
  callable ABIs.
- test262/docs: verify 300 compound-assignment cases: 276 positive execution
  fixtures and 24 parse-negative fixtures cover arithmetic, bitwise, and shift
  operators, primitive coercion, strict-mode early errors, and private-field
  targets. All 300 native fixtures pass without compiler, runtime, or harness
  changes.

## v0.12.19 - 2026-09-08

- test262/docs: verify 500 binary and logical operator-expression cases: all
  are positive execution fixtures spanning additive, multiplicative, shifts,
  relational comparisons, equality, bitwise, and logical operators. All
  metadata-selected variants and all 500 native fixtures pass without compiler,
  runtime, or harness changes.
- test262/runtime/docs: port 20 failing Array every/some and TypedArray
  find/findIndex cases. All Array predicate direct-call overloads now share the
  receiver-aware algorithms, preserving thisArg, sparse/inherited indices,
  captured ToLength bounds, short-circuiting, and empty-array callback validation.
  TypedArray find/findIndex expose standard intrinsic metadata and receiver-aware
  adapters with initial buffer validation and current-length capture.
  Public CLR signatures remain unchanged.
- test262/runtime/docs: port 20 failing Array map and TypedArray every/some cases.
  Array map direct and receiver-aware calls now share species-aware mapping,
  preserve thisArg and sparse indices, and create own data properties.
  TypedArray every/some expose receiver-aware methods with standard metadata,
  initial buffer validation, current-length capture, and short-circuit behavior.
  The CLR `Array.map` helper now returns `object` to allow non-Array species
  results; recompile older artifacts that call this helper against the matching
  compiler/runtime.
- test262/runtime/docs: port 20 failing Array and TypedArray cases. Array filter
  direct and receiver-aware calls now share species-aware filtering, preserve
  thisArg and sparse-array behavior, and define selected elements as own data
  properties. TypedArray map/filter expose receiver-aware intrinsic methods with
  standard metadata, initial buffer validation, and current-length capture.
  The CLR `Array.filter` helper now returns `object` to allow non-Array species
  results; recompile older artifacts that call this helper against the matching
  compiler/runtime.
- test262/docs: verify 500 function-expression cases: 333 positive execution
  and 167 parse-negative cases spanning ordinary, arrow, async, and async-arrow
  function expressions. Coverage includes parameter destructuring/defaults,
  iterator closing, lexical bindings, restricted properties, and grammar/early
  errors. All 960 metadata-selected variants and all 500 native fixtures pass
  without compiler, runtime, or harness changes.
- test262/docs: verify 500 object-initializer cases: 458 positive execution
  and 42 parse-negative cases covering computed and accessor property names,
  method definitions, property-name normalization, and object-pattern
  destructuring/default semantics. All metadata-selected variants and native
  fixtures pass without compiler, runtime, or harness changes.
- test262/runtime/docs: port 10 failing TypedArray constructor `from`/`of` cases.
  Validate constructor-result brand, bounds, and minimum length; reject null
  mappers, preserve iterable and array-like evaluation order, and use the target's
  Number or BigInt conversion when writing elements. Direct and receiver-aware
  `from` calls share the same algorithm.
- runtime: move typed-array intrinsic property initialization and receiver-aware
  adapters from `GlobalThis` into `TypedArrayBase`, preserving behavior and
  subclass-owned APIs.
- test262/runtime/docs: port 10 failing Array, String, and Number cases.
  Add Array constructor name and receiver-aware species metadata; support the
  full unsigned 32-bit sparse length range, including derived-array initialization.
  Correct `String.fromCharCode` error propagation and unsigned 16-bit wrapping.
  Accept octal numeric strings with exact accumulation and correctly rounded
  Number conversion.
- test262/docs: verify 500 RegExp cases: 318 positive execution and 182
  parse-negative cases covering prototype APIs, symbol-keyed matching,
  Unicode property-escape errors, UnicodeSets early errors, and scoped
  modifiers. All metadata-selected variants and native fixtures pass without
  compiler, runtime, or harness changes.
- test262/runtime/docs: port 10 failing String constructor-method cases.
  Correct `String.raw` variadic binding, array-like length access, and ordered
  segment/substitution coercion; preserve `String.fromCodePoint` conversion
  exceptions and support surrogate code units. The runtime `String.Raw` helper
  now takes one argument array; recompile older artifacts against the matching
  compiler/runtime.
- test262/runtime/docs: port 10 failing Number cases. Correct digit coercion
  ordering, negative-zero formatting, and omitted-digit shortest exponential
  output; reject precision values that coerce to NaN. Accept binary numeric
  strings with exact accumulation and correctly rounded Number conversion.
- test262/docs: verify 500 assignment-expression cases: 344 positive execution cases and 156 parse-negative early-error cases across assignment expressions and AssignmentTargetType. All selected metadata variants and all 500 native tests pass without compiler, runtime, or harness changes.
- test262/runtime/docs: port 10 failing `Array.from` cases. Honor custom
  constructors for iterable and array-like sources, validate mappers, prefer
  the iterator protocol, define own indexed properties, and close iterators on
  mapper or property-definition errors while preserving the original exception.
  Objects without a length or iterator now produce empty arrays.
- test262/runtime/docs: port 10 failing `Array.of` cases. Expose the
  receiver-aware built-in with standard name, length, and property descriptors;
  honor custom constructors, define own indexed data properties, and propagate
  constructor and length-setter errors.
- test262/docs: verify 500 additional function-definition cases: 357 function-statement and 143 async-generator-expression cases covering parameter binding, destructuring, closures, strict-mode early errors, and static syntax validation. All 500 native tests pass without compiler, runtime, or harness changes.
- test262/docs: verify 500 additional class-declaration parse-negative and early-error
  cases, covering async/generator method parameters, destructuring, class fields,
  private identifiers, constructors, and invalid `super` usage. All 988
  metadata-selected variants and all 500 native tests pass without compiler, runtime,
  or harness changes.
- test262/docs: verify 500 additional class-expression syntax and early-error
  cases, covering async/generator method parameters, destructuring, class
  fields, private identifiers, constructors, and invalid `super` usage.
  All 988 metadata-selected variants and all 500 native tests pass without
  compiler, runtime, or harness changes.
- test262/docs: port 428 language-literal cases from the complete remaining
  463-fixture literals intake, covering numeric, BigInt, string, regular
  expression, and template literal lexical syntax and early errors.
- test262/docs: port 98 additional TypedArray cases from a deterministic
  500-fixture follow-up intake, covering reduce/reduceRight, reverse, and set
  behavior across numeric and BigInt families. Resizable-buffer, cross-realm,
  proxy, and four native typed-array helper-dependent conversion cases remain
  deferred.
- test262/compiler/docs: port the seven Set subclass-receiver cases for the
  ES2025 algebra methods, bringing pinned Set coverage to 382 of 383 cases.
  Lower spread arguments in `super.method(...args)` calls through the shared
  argument-array path for both intrinsic and user-defined base classes.
- test262/docs: port 159 additional TypedArray cases from a deterministic
  500-fixture follow-up intake, covering prototype lookup, length, iterator,
  join, map, and reduce behavior across numeric and BigInt families.
  Resizable-buffer, cross-realm, proxy, and three native typed-array
  helper-dependent conversion cases remain deferred.
- test262/runtime/docs: port five failing Set cases covering live traversal
  after deletion and re-addition, iterator closing when the constructor's
  adder throws, and built-in function metadata. Preserve EMPTY slots in Set
  data so active callbacks and iterators observe subsequent mutations without
  allowing completed iterators to resume, canonicalize negative zero before
  storage, and keep `difference()` traversal isolated from receiver mutations.
- test262/docs: port 390 additional TypedArray constructor cases from a
  deterministic 500-fixture intake, covering concrete numeric and BigInt
  constructor metadata, prototype properties, length and buffer coercion, and
  indexed internal behavior. Detached/resizable/shared buffers, cross-realm,
  proxy, and one native typed-array helper-dependent conversion case remain
  deferred.
- test262/runtime/docs: port all 177 remaining Math cases, bringing the pinned
  327-case Math corpus to complete published coverage. Fix `Math.min` to
  coerce every argument and preserve negative zero, and implement
  `Math.sumPrecise` exact finite summation, special-value handling, strict
  Number validation, and iterator closing on invalid values. Complete the
  native `byteConversionValues.js` Float16 conversion matrix.
- test262/docs: port 297 additional TypedArray cases from a deterministic
  500-fixture intake, covering static from/of behavior, shared prototype
  metadata and accessors, iterators, copying, callback/search methods, and
  numeric and BigInt mutation behavior. Resizable-buffer, cross-realm, proxy,
  and two native typed-array helper-dependent conversion cases remain deferred.

## v0.12.18 - 2026-09-02

- perf(compiler/runtime): lower unmodified intrinsic `new Object(...)` calls
  directly while preserving dynamic dispatch for shadowed, reassigned, or
  `globalThis`-exposed constructors. Add fixed-arity `Array.Construct`
  overloads and avoid undersized backing storage for short arrays. The local
  paired guardrail improves classic
  `dromaeo-3d-cube` from 9.12 ms / 3.92 MiB to 4.37 ms / 2.52 MiB,
  outperforming Jint's 5.23 ms while also benefiting ordinary constructor use.
- test262/docs: port 274 additional Set cases from the complete 287-fixture
  unported intake, covering construction, species/iterator metadata, core
  mutation/access methods, and Set composition and relation operations.
  Remaining constructor iterator-close, proxy, and cross-realm cases remain
  deferred.
- test262/harness/docs: port 232 additional DataView cases from the complete
  291-fixture unported intake, covering constructor validation, accessors, and
  numeric read/write conversions. Complete the native
  `byteConversionValues.js` expected numeric conversion tables. SharedArrayBuffer,
  resizable-buffer, cross-realm, and remaining exotic DataView cases remain
  deferred.
- test262/docs: port 186 additional Array cases from a deterministic
  500-fixture intake, covering Array construction, length, Array.isArray,
  iterator metadata, and core prototype callback, search, flattening, and join
  behavior. Async, Proxy/species, cross-realm, resizable-buffer, and remaining
  exotic-array cases remain deferred.

## v0.12.17 - 2026-09-02

- perf(runtime/compiler): cut boxing on dynamic numeric hot paths. Cache boxed
  small integral doubles (`BoxedNumber`) for arithmetic results, `ToNumeric`,
  and `++`/`--`; stop boxing the increment flag in `ApplyNumericUpdate`; add
  `Operators` overloads for mixed unboxed-double/`object` subtraction and
  relational comparison so the compiler no longer boxes a known-number operand;
  fast-path `CompareRelational` for two doubles. Fix `Array` index-append
  over-counting holes, which permanently disabled dense fast paths for arrays
  built with `a[a.length] = v`. Classic `dromaeo-3d-cube` allocates ~25% less.
- fix(compiler): a numeric coercion of a variable read (for example `b - a`)
  no longer refines the variable to a Number for later reads in the same
  block, so `a + b` on string arguments concatenates, `typeof` is preserved,
  and `valueOf` is invoked for every use as required.
- runtime/test262/docs: enforce deletion of String exotic indexed properties
  through nested Proxy targets and port 32 Proxy `defineProperty` and
  `deleteProperty` trap, forwarding, abrupt-completion, and invariant cases.
  Nine cross-realm cases remain deferred.
- runtime/test262/docs: make `JSON.parse` use ECMAScript string coercion and
  Proxy-aware reviver traversal, including observable array lengths and
  CreateDataProperty traps; port the final 36 pinned parse cases.
- test262/docs: port 208 additional Iterator cases from a deterministic
  500-fixture intake, covering Iterator.from, lazy helper pipelines, terminal
  helper behavior, iterator protocol/error paths, coercion, and metadata.
  Iterator.concat/zip/zipKeyed behavior, cross-realm cases, and remaining
  iterator close/reentrancy edges remain deferred.
- test262/harness/docs: port 348 additional Function object cases from the
  complete 464-fixture unported intake, covering constructor and instance
  attributes, callable and construct internals, restricted properties,
  apply/bind/call, and native-source-style `toString`. Add narrowly scoped
  native `nativeFunctionMatcher.js` and `wellKnownIntrinsicObjects.js` helper
  support and recognize CR-only Test262 frontmatter. Dynamic source,
  cross-realm, and remaining exotic/proxy cases remain deferred.
- test262/docs: port 363 additional Date cases from a 436-fixture intake,
  covering construction, UTC/local accessors and mutators, formatting, JSON,
  and primitive conversion. Setter coercion/time-clip behavior, temporal
  conversion, realm edges, and four `dateConstants.js` harness cases remain
  deferred.
- runtime/test262/docs: align `JSON.stringify` replacer filtering, boxed
  primitive coercion, nested Proxy array/object traversal, abrupt length
  handling, and lone-surrogate escaping; port 36 additional pinned cases.
- runtime/test262/docs: make `Array.prototype.toSpliced` cache the source length
  while observable indexed getters run, and port the final 24 pinned Array
  change-by-copy cases across `toSorted`, `toSpliced`, and `with`.
- test262/docs: port 388 additional RegExp constructor, syntax, and intrinsic
  cases from a 500-fixture intake, covering core behavior, dotAll,
  `RegExp.escape`, lookbehind, match indices, and named groups. Character
  class and property escapes, species/constructor semantics, and remaining
  error-path behavior stay deferred.

## v0.12.16 - 2026-09-01

- runtime/test262/harness/docs: implement DataView BigInt64 and BigUint64
  getters/setters with endian-aware modulo-2^64 conversion, standard prototype
  functions, and native `byteConversionValues.js` data; port 67 previously
  failing Test262 cases. Two immutable-buffer cases remain deferred.
- test262/docs: port 460 additional Object descriptor and integrity cases:
  `Object.defineProperties`, `Object.getOwnPropertyDescriptor`, `freeze`,
  `seal`, extensibility/frozen/sealed predicates, and
  `Object.preventExtensions`. Proxy invariants, resizable typed-array
  receivers, abrupt-completion/error-object behavior, and specialized
  descriptor-reflection edges remain deferred.
- runtime/test262/docs: expose all 16 supported numeric DataView getters and
  setters as standard receiver-aware, non-constructible prototype methods with
  correct function metadata; port 48 previously failing Test262 cases covering
  `name`, `length`, and constructibility.
- test262/harness/docs: port 423 additional Object own-property model cases
  across descriptor definition and reflection, own-key enumeration, prototype
  access, `hasOwn`, `is`, and Object.prototype operations. Add native
  `proxyTrapsHelper.js` support so upstream Proxy trap-order cases preserve
  their original assertions. Arguments exotic-object, Proxy-invariant, and
  specialized object-brand edge cases remain deferred.
- runtime/test262/docs: enforce DataView setter offset coercion before value
  conversion, preserve detachment checks after observable coercions, and port
  69 previously failing Test262 cases covering detached constructors,
  accessors, numeric getters/setters, and setter coercion order.
- test262/docs: port 480 additional `Object.defineProperty` cases covering
  ordinary-object descriptor creation and redefinition, attribute defaults,
  data/accessor transitions, primitive targets, property-key coercion, and
  non-extensible/sealed/frozen interactions. Twenty mapped/unmapped Arguments
  exotic-object descriptor cases remain deferred.
- runtime/test262/docs: implement `ArrayBuffer.prototype.transfer` and
  `transferToFixedLength` with copy-and-detach semantics, resizability
  preservation, length coercion, standard metadata, and receiver validation;
  port 44 previously failing Test262 cases. Immutable ArrayBuffer variants
  remain deferred.
- runtime/test262/docs: implement ArrayBuffer detachment state and the
  `ArrayBuffer.prototype.detached` accessor, add native
  `$262.detachArrayBuffer`/`$DETACHBUFFER` harness support, invalidate typed
  array and DataView views after detachment, and port 19 previously failing
  Test262 cases covering accessors, metadata, receiver validation, and resize
  detachment checks.
- runtime/test262/docs: implement `ArrayBuffer.prototype.slice` species
  construction and port eight previously failing Test262 cases covering
  constructor validation, custom result buffers, capacity checks, and source
  buffer reuse. The immutable-ArrayBuffer species case remains deferred.
- test262/docs: port 498 additional Object descriptor-model cases: 303 for
  `Object.create` and 195 for `Object.getOwnPropertyDescriptor`, covering
  prototype creation, descriptor bags, property-key normalization, descriptor
  reflection, and ordinary/built-in receivers. Two specialized descriptor
  reflection edges remain deferred.
- test262/docs: port 496 additional `Object.defineProperties` cases covering
  descriptor-bag validation, data/accessor/generic descriptors, property-key
  coercion, attribute defaults, and ordinary-object definitions. Four
  specialized redefinition edge cases remain deferred.
- runtime/test262/docs: expose `ArrayBuffer.prototype.resize` as a standard
  receiver-aware, non-constructible built-in method and port 15 previously
  failing Test262 cases covering metadata, resizing, and receiver validation.
  Detachment and immutable-buffer cases remain deferred.
- test262/docs: port 500 additional `Object.defineProperty` cases covering
  descriptor creation, data/accessor/generic attribute defaults, property-key
  coercion, descriptor conflicts, and non-configurable redefinition
  invariants for ordinary objects.
- test262/docs: port 66 additional `ArrayBuffer` cases covering construction,
  `isView`, byte-length and resizability accessors, resizing, slicing, and
  shared-buffer rejection by transfer APIs. Ninety-four detachment, transfer,
  species, custom-constructor, and remaining resize edge cases stay deferred.
- test262/docs: port 458 additional `String.prototype` cases covering `at`,
  character access, concatenation, searching, Unicode well-formedness,
  matching, replacement, slicing, splitting, case conversion, trimming, and
  `valueOf`. Thirty cases requiring direct `eval`, RegExp `v` or duplicate
  named-group support, cross-realm host APIs, Unicode canonical-equivalence
  collation, specialized casing, or replacement-callable lowering remain
  deferred.
- test262/docs: port 41 additional static Array method cases: 26 for
  `Array.from`, 14 for `Array.isArray`, and one for `Array.of`, covering
  iterator and mapper behavior, array-like sources, metadata, abrupt
  completion, and ordinary array classification. Custom-constructor, Proxy,
  cross-realm, and remaining `Array.of` semantics stay deferred.
- test262/docs: port 44 additional `Array.prototype.concat` cases covering
  spreadable primitive wrappers and array-like inputs, arguments objects,
  typed arrays, species creation, proxy access ordering, metadata,
  safe-integer limits, and abrupt completion. Two cross-realm cases and one
  revoked-proxy edge case remain deferred.
- test262/docs: port 222 additional generic Array copying and mutation cases:
  copyWithin, fill, flatMap, pop, push, reverse, shift, slice, splice,
  toReversed, toSpliced, and unshift. The coverage spans coercion, sparse and
  inherited indexed properties, primitive and array-like receivers, mutation,
  metadata, safe-integer limits, and abrupt completion. Thirty-five
  proxy/species/descriptor-order, resizable-buffer, cross-realm, and
  extreme-length cases plus one proxy-helper harness gap remain deferred.
- runtime/performance: restore guarded dense storage paths for
  `Array.prototype.shift`, `unshift`, `slice`, and `splice`, while preserving
  generic array-like, sparse, descriptor, prototype-setter, and species
  behavior.
- test262/docs: port 439 additional Array reduction cases: 219 for
  `Array.prototype.reduce` and 220 for `Array.prototype.reduceRight`,
  covering callback arguments, accumulator initialization, sparse and
  inherited indexed properties, array-like and primitive receivers, length
  snapshotting, mutation during iteration, metadata, and abrupt completion.
  Thirty-nine exotic property/prototype and resizable-buffer cases plus one
  extreme-length case remain deferred for focused follow-up work.
- test262/docs: port 183 additional `Array.prototype.some` cases covering
  callback arguments and `thisArg`, sparse and inherited indexed properties,
  array-like and primitive receivers, short-circuiting, length snapshotting,
  mutation during iteration, metadata, and abrupt completion. Twenty-five
  exotic property/prototype, resizable-buffer, and direct-`eval` cases remain
  deferred for focused follow-up work.
- test262/docs: port 134 additional `Array.prototype.map` cases covering
  callback arguments and `thisArg`, sparse and inherited indexed properties,
  array-like and primitive receivers, length snapshotting, mutation during
  iteration, metadata, and abrupt completion. Forty-four species/proxy,
  exotic property/prototype, resizable-buffer, realm, extreme-length, and
  direct-`eval` cases remain deferred for focused follow-up work.
- test262/docs: port 101 additional Array search-method cases: 91 for
  `Array.prototype.lastIndexOf` and 10 for `Array.prototype.includes`,
  covering ordinary and array-like receivers, sparse and inherited indexed
  properties, index coercion, primitive boxing, metadata, and abrupt
  completion. Twenty-three resizable-buffer, exotic property/prototype,
  direct-`eval`, and comparison edge cases remain deferred.
- test262/docs: port 185 additional `Array.prototype.indexOf` cases covering
  ordinary and array-like receivers, sparse and inherited indexed properties,
  `fromIndex` coercion, length snapshotting, primitive boxing, and abrupt
  completion. Thirteen resizable-buffer, exotic prototype/descriptor, and
  extreme-length cases remain deferred for focused follow-up work.
- test262/docs: port 147 additional `Array.prototype.forEach` cases covering
  callback arguments and `thisArg`, sparse and inherited indexed properties,
  array-like and primitive receivers, length snapshotting, mutation during
  iteration, and abrupt completion. Four resizable-ArrayBuffer cases and one
  direct-`eval` case remain deferred for focused follow-up work.
- runtime/performance: restore Prime sieve throughput by using direct integer
  casts for in-range numeric `ToInt32`/`ToUint32` conversions while preserving
  the ECMA-262 modulo path for exceptional and out-of-range values.
- test262/docs: port 119 additional `Array.prototype.filter` cases covering
  callback arguments and `thisArg`, sparse and inherited indexed properties,
  array-like and primitive receivers, length snapshotting, mutation during
  iteration, and abrupt completion. Twenty-one descriptor/prototype edge cases
  and one direct-`eval` case remain deferred for focused follow-up work.
- test262/docs: port 167 additional `Array.prototype.every` cases covering
  callback arguments and `thisArg`, sparse and inherited indexed properties,
  array-like receivers, length snapshotting, mutation during iteration, and
  primitive receiver boxing. Twenty-one descriptor/prototype edge cases and
  one direct-`eval` case remain deferred for focused follow-up work.

## v0.12.15 - 2026-08-30

- runtime/test262/docs: port 125 previously failing Array conformance tests
  covering generic non-array receivers for `copyWithin`, `fill`, `flatMap`,
  `join`, `lastIndexOf`, `pop`, `push`, `toReversed`, `toSpliced`, and
  `toString`; preserve fast paths for true arrays while adding specification
  property access, mutation, coercion, and safe-integer length behavior.
  Three resizable-ArrayBuffer `join` cases remain deferred with that unsupported
  feature.
- compiler/runtime/test262/docs: port 200 additional ES2025 tests covering
  comparison and BigInt coercion, logical assignment, try/finally completion
  routing, class/function semantics, generic Array mutation methods, RegExp and
  String matching, Object and JSON operations, Promise.all, Error subclasses,
  and BigInt TypedArrays; implement the shared specification fixes required by
  the complete batch.
- compiler/runtime/test262/docs: port 200 additional previously failing ES2025
  tests across generic Array methods, numeric and string coercion, Object and
  Reflect descriptors, Function invocation, BigInt, Promise, WeakMap upsert,
  ArrayBuffer, TypedArray, and Iterator surfaces; implement the shared
  specification fixes required for the complete batch.
- sdk/hosting/samples/docs: complete Phase 5 of #1917 and issues #1948 through
  #1953. `Jroc.SDK` now references and deploys the compatible runtime
  transitively, validates runtime assets with `JROCSDK1001`-`JROCSDK1004`, and
  supports multiple generated assembly references through build and publish.
  Basic, Typed, Picocolors, NpmRunAll2, and Domino now consume generated
  facades without direct runtime references, reflection, module-id strings, or
  `dynamic`. A deterministic public API snapshot and recursive
  implementation-leak audit gate the supported facade boundary.
- compiler/hosting/samples: use package `types` / `typings` metadata to enrich
  generated facades for actual JavaScript package entrypoints, including
  imported declaration interfaces, function aliases, nested object returns,
  and standard Window/Document/HTMLCollection projections. Picocolors and
  Domino now run through generated facades without runtime APIs, reflection,
  module-id strings, conversions, or `dynamic`.
- compiler/runtime/test262/docs: port 100 previously failing ES2025
  compatibility tests covering collection method metadata, Symbol and
  TypedArray prototype behavior, Array concat/species semantics, Boolean and
  Error receivers, JSON BigInt handling, numeric shift coercion, update
  expressions, and computed property keys; implement the shared runtime and
  lowering fixes required for all 100 cases.
- compiler/runtime/hosting/docs: implement Phase 4 iterable and built-in
  generated facades for #1917 and issues #1943, #1944, #1945, #1946, and
  #1947. Generator and custom iterator values now project through
  `IEnumerable<T>`/`IAsyncEnumerable<T>` with JavaScript `return()` cleanup,
  cancellation, contextual failures, root-disposal integration, and preserved
  single-use/independent-iterator behavior. Generated contracts now cover Date,
  RegExp, Error subclasses, opaque Symbols, Map/Set/weak collections,
  ArrayBuffer/SharedArrayBuffer, DataView, and every currently supported typed
  array while preserving identity, ordered iteration, backing-store sharing,
  offsets, mutation, and BCL/generated-only public signatures. Async iterator
  thenables, runtime-thread disposal, async-generator await rejection routing,
  inherited class iterables, nested control-flow return inference, collection
  alias identity, shared-buffer slicing, and mutated constructor helpers retain
  their JavaScript semantics at the facade boundary. Callable collection
  aliases now share generated-handle identity, primitive async iterator results
  are rejected, and concurrent enumerator/root disposal awaits one in-flight
  iterator close operation.
- compiler/runtime/hosting/docs: implement Phase 3 rich generated export
  facades for #1917 and issues #1938, #1939, #1940, #1941, and #1942.
  Generated public contracts now avoid runtime types in bases, generic
  arguments, constructor/instance handles, and export metadata; class exports
  use generated constructor/instance contracts, object/array projections keep
  identity and mutation on the owning import runtime, exported functions preserve
  receiver/arrow/callback semantics, and async exports surface as
  `Task`/`Task<T>` with contextual rejection and disposal behavior.

## v0.12.14 - 2026-08-23

- perf(validation): add the issue #1964 Phase 6 closure gate for Kraken
  `ai-astar`. The exact workflow runs JROC, Jint, Okojo, and YantraJS from one
  BenchmarkDotNet job, records raw timing/allocation/GC provenance, validates
  the generated `findGraphNode` IL, and fails unless JROC beats Jint and Okojo,
  allocates under 100 MB/op, retains cached arity-1 dispatch, and uses guarded
  constructor fields without generic `Array.length` reads. The final
  same-run result was 4.356 s for JROC versus 5.968 s for YantraJS, 7.582 s
  for Jint, and 7.624 s for Okojo, with 56,971,416 B/op allocated by JROC.
- compiler/runtime/hosting/docs: implement Phase 2 generated `Import` facades
  for #1917 and issues #1934, #1935, #1936, and #1937. The compiler now shares
  one ESM/CommonJS export-shape model, emits `Import()` only for exported or
  unknown modules, supports direct/default/unknown fallback contracts, and
  routes each import through an isolated disposable runtime. Each module
  contract is exposed as `IExports` nested under that module's static facade.
- perf(compiler/runtime): implement issue #1965 (Phase 5 of #1958) with
  conservative ES5 constructor-layout inference, generated `JsObject`
  subclasses, specialized static `new` allocation, direct typed reads, and
  `isinst`-guarded getters with full dynamic fallback. Generated fields mirror
  ordinary storage, and live descriptor/value validation preserves delete,
  accessor, plain-write, prototype, dynamic-addition, enumeration, `new.target`,
  and constructor-return semantics. The exact Kraken A* guardrail now reports
  two guarded `GraphNode.pos` reads and zero `DynamicLookupInlineCache.GetItem`
  reads in `findGraphNode`.
- perf(compiler/runtime): implement issue #1958 Phase 4 with shape-keyed
  `CallMember1` caches for own methods and direct prototype methods, including
  the hot `Array.prototype.findGraphNode` path. Generated sites use fixed-arity
  cached invocation with terminal generic fallback, while own shadowing,
  accessors, reassignment, prototype mutation, proxies, symbols, and unsupported
  exotic receivers preserve full dynamic semantics.
- perf(runtime): implement issue #1958 Phase 3 by replacing exact-receiver
  dynamic property-read cache entries with weak shape-and-slot entries.
  Distinct ordinary objects with the same `JsShape` now share one monomorphic
  entry, every hit reads the receiver's live value, and structural or
  descriptor changes retain exact generic fallback semantics.
- compiler/runtime/hosting/docs: implement the Phase 1 generated `Run` facade
  for #1917 and close #1930, #1931, #1932, and #1933. Compiled assemblies now
  expose deterministic assembly-root and nested script `Run(params string[])`
  methods, share entry execution with `Program.Main`, map arguments to isolated
  Node-compatible `process.argv`, drain asynchronous work, translate failures,
  and keep `process.exit` from terminating the host.
- perf(compiler/runtime): implement issue #1958 Phase 2 by propagating an
  uncertain Array receiver candidate into ordinary functions assigned to the
  intrinsic `Array.prototype`. Loop-hot numeric `length` and indexed reads now
  use guarded helpers with generic fallback, keep `length` unboxed through
  comparisons, and preserve the original per-iteration evaluation point.
- perf(compiler/runtime): recover the identity-cache megamorphic regression
  from issue #1958 Phase 1. Generated property-read and zero-argument member
  call sites now publish a bounded terminal deoptimization flag and branch
  directly to the generic operation after the fifth receiver, while
  realm-owned entries remain isolated and weak. Runtime context mirroring,
  recent-site lookup, and intrinsic prototype markers also remove ambient
  realm and `%Function.prototype%` discovery from active property-read paths.
- compiler/sdk/hosting: establish the Phase 0 generated-host-API contracts for
  #1917. Explicit assembly identities now drive PE and artifact names, compiled
  manifests identify one canonical entry module separately from aliases,
  hosting APIs expose that identity, and deterministic future facade naming
  rejects ordinal and case-insensitive CLR path collisions. Add an external
  C# consumer harness for compile, reflection, execution, diagnostics, runtime
  reference policing, and cleanup.
- runtime/test262/docs: port 200 test262 fixtures across Date, DataView, and
  JSON.parse. DataView index coercion now truncates negative fractional
  offsets before range validation, and `Date.prototype[@@toPrimitive]` now
  implements generic object receivers and exact string-hint validation.
- perf(tooling): add the exact `kracken-ai-astar` Phase 0 guardrail for issue
  #1958, including same-host raw-artifact comparison with provenance, focused
  cache-state and boxed Array-length controls, and generated `findGraphNode`
  IL counters.
- runtime/test262/docs: port 200 test262 fixtures across Number, WeakMap,
  WeakSet, and ArrayBuffer views. Number now accepts BigInt arguments with
  correctly rounded IEEE-754 conversion, exposes `Number.isSafeInteger`, and
  preserves constructor wrapper values. Weak collection constructors now use
  JavaScript property access for iterable entries and close iterators while
  preserving abrupt completions.
- runtime/test262/docs: port 100 test262 fixtures for `parseInt`, `parseFloat`,
  `Reflect`, Symbol registry APIs, and `BigInt.asIntN`/`BigInt.asUintN`.
  `BigInt` width helpers now perform the required number-hint primitive
  coercion, `Reflect.has` preserves symbol property keys, and `Symbol.for`
  rejects Symbol keys while propagating string-conversion errors.

## v0.12.13 - 2026-08-21

- perf(compiler/runtime): add realm-owned per-call-site inline-cache
  prototypes for ordinary-object string property reads and zero-argument
  member calls (issue #1893). Exact receiver and prototype lookup versions
  preserve descriptor, accessor, proxy, prototype, and realm semantics;
  weak entries do not retain otherwise unreachable objects, cache hits
  allocate zero bytes, and polymorphic sites fall back after four identities.
- perf(compiler): hoist realm-owned String and typed-array prototype epoch
  checks out of conservative hot-loop/straight-line regions (issue #1897).
  Deterministic callable effects propagate through known calls and lexical
  scopes; unknown calls, accessors, mutation, suspension, exception regions,
  and coercion-capable arguments retain per-call guards. The
  `dromaeo-object-string` control reduces dynamic epoch checks from 37 to 11
  and improved 9.95% in one same-runner comparison while preserving exact
  generic fallback semantics.

## v0.12.12 - 2026-08-21

- perf(compiler): run receiver candidate inference once after core type
  convergence and skip full receiver-flow solving unless an eligible
  specialization has a backward-reachable candidate source (issue #1898).
  This removes an approximately 11% compile-time regression on the 466 KB
  `ai-astar-data.js` control while preserving broad opt-in diagnostics and
  byte-identical optimized Dromaeo IL.
- perf(compiler/runtime): consume String receiver candidates for loop-hot
  numeric element reads with exact generic fallback, and extend guarded String
  method calls to safe same-realm boxed Strings (issue #1898). Five hot reads
  in `dromaeo-object-string` now use the specialized element helper; three
  local post-change runs averaged about 1.1% faster than the pre-change run,
  while the focused boxed-String guard improved 183.714 ns / 32 B to
  34.894 ns / 0 B.
- compiler: record receiver candidate sets across assignments and
  captured/deferred closures, then compute per-program-point receiver facts
  across SSA copies, mutable slots, branches, loop back edges, and captured
  field writes. Direct-only callable summaries now propagate candidate unions
  through parameters, stable returns, and ordering-proven captured closure
  entries (issue #1898). Facts distinguish unknown/non-candidate paths from
  observed reference types, invalidate across opaque property access and
  unsupported LIR barriers, and reject host-exposed callable summaries. They
  now drive guarded Array and typed-array fixed-arity calls with exact generic
  fallback only at natural-loop sites, avoiding guard/fallback IL expansion at
  cold calls. Verbose and diagnostic-file output explain receiver fact merges,
  invalidations, retained candidates, and guarded-versus-cold specialization
  decisions without tracing overhead in normal compilation. Object-literal
  shapes and generated user-class metadata keep their existing specialized
  identity domains.
- perf(runtime): add realm-owned Array and typed-array prototype mutation
  epochs. Their compiler guards also reject own member overrides and custom
  per-instance prototype chains before calling runtime instance methods.
- perf(compiler): emit realm-epoch-guarded fixed-arity String intrinsic calls
  with exact `CallMember0..5` fallbacks (issue #1891). Proven receivers skip
  the type test, uncertain receivers use `isinst string`, and the guarded
  `String.trim` microbenchmark improves 193.275 ns / 88 B to 7.835 ns / 0 B.
- perf(runtime): add a realm-owned String prototype mutation epoch for guarded
  compiler specialization (issue #1892). Assignment, descriptor definition and
  deletion, accessors, default-callable replacement, and prototype-link changes
  on `String.prototype` or `Object.prototype` invalidate only the owning realm;
  reads and validation allocate zero bytes.

## v0.12.11 - 2026-08-19

- perf(runtime/docs): evaluate a reusable thread-static compatibility frame
  (issue #1890). The benchmark control reaches 0 B/call, but production retains
  the 200 B/call immutable `AsyncLocal` fallback because residual state must
  preserve point-in-time snapshots across arbitrary task/thread hops.
- perf(runtime): collapse residual ambient invocation state into one immutable
  `AsyncLocal` frame (issue #1887). Compatibility calls now publish and restore
  `this`, arguments, callee, `new.target`, and lexical-super state with one
  slot update per boundary, while explicit-context calls continue to avoid
  ambient state entirely.

## v0.12.10 - 2026-08-18

- perf(compiler/runtime): pass AOT-planned invocation requirements through a
  stack-only generated-call context (issue #1896). Synchronous generated
  functions now read `this`, strict `arguments`, rest arguments, and
  `new.target` from explicit entry parameters where their ABI supports it;
  remaining named-callee, lexical-super, and resumable paths publish only the
  ambient values they require. Explicit `this` calls allocate no steady-state
  invocation context.
- runtime/test262/docs: port 22 Object/Number `test262` fixtures for
  `Object.getPrototypeOf`, `Object.hasOwn`, `Object.prototype.hasOwnProperty`,
  `Object.prototype.propertyIsEnumerable`, and `Number.prototype.toFixed`.
  The runtime now exposes correct `hasOwn`/prototype-method builtin metadata,
  preserves Symbol-valued `ToPropertyKey` coercions plus the
  `ToPropertyKey`-before-`ToObject` ordering for `hasOwnProperty`, and wires
  default prototype coverage for `Math`, `globalThis`, and `Object.prototype`
  through `Object.getPrototypeOf`.
- runtime/tests/docs: port 28 Array.prototype `test262` cases across
  `every`/`filter`/`map`/`some`/`reduce`/`reduceRight`/`find`/`findIndex`/`includes`,
  fix generic receiver boxing plus `length`/`fromIndex` coercion and callback
  ordering semantics, and refresh the Section 23.1 ECMA-262 support evidence.
- perf(runtime): migrate the remaining runtime-owned Array, RegExp,
  collection, iterator, generator, Function, Promise, Abort, primitive,
  typed-array, Date, Object, and selected Node built-ins to the
  explicit-receiver ABI (issue #1895). Fixed-arity calls now bypass ambient
  invocation state and argument-array allocation, while generated callables
  that require lexical, callee, or `new.target` state remain on an explicit
  source-audited allowlist.

## v0.12.9 - 2026-08-18

- runtime/tests/docs: add 20 test262 String regressions for `replaceAll` and
  `matchAll`. `replaceAll` now validates RegExp flags before coercion,
  preserves custom `@@replace` dispatch ordering, and invokes functional
  replacements with the required match arguments. Empty global-RegExp matches
  retain the correct `lastIndex` for `matchAll` iteration.
- perf(runtime): migrate `String.prototype` and String iterator built-ins to
  the explicit-receiver ABI (issue #1889). Fixed arities zero through five no
  longer publish ambient invocation state or allocate argument arrays,
  `concat` retains a receiver-aware variadic path, trim aliases share their
  canonical function objects, and the legacy `substr` surface is now exposed.
- perf(runtime): add an internal explicit-receiver built-in ABI for fixed
  arities zero through five and a variadic fallback (issue #1888).
  Receiver-aware adapters now bypass ambient invocation state and invoke
  directly from `JsCallArguments`, eliminating per-call context and
  fixed-arity argument-array allocation while legacy built-in delegates remain
  compatible.
- compiler/runtime: preserve observable `String.prototype` lookup for
  primitive-string method calls (issue #1894). The compiler and runtime no
  longer early-bind String helpers that bypass replacement, deletion,
  accessors, or inherited overrides; guarded specialization remains tracked
  separately.

## v0.12.8 - 2026-08-17

- perf(runtime): restore fixed-buffer typed-array element access performance
  (issue #1882). Views over non-resizable `ArrayBuffer`s now use a cached
  element length, so indexed reads and writes no longer recompute resizable
  buffer state per access, and `RuntimeArrayBufferStorage.Bytes` no longer pays
  a never-overridden virtual call and a volatile read on every element access.
  Views over resizable buffers keep the full dynamic path, so shrink,
  out-of-bounds, and regrow behavior is unchanged. This recovers the
  PrimeJavaScript throughput regression introduced in v0.12.5 by issue #1800
  and improves on the prior baseline.

## v0.12.7 - 2026-08-16

- runtime: complete the realm migration with an executable mutable-static
  ownership audit and repeated parallel isolation/unload gates (issue #1829).
  Generated-type metadata and symbol-key caches are now weak-keyed, while
  `dns` default order, `fs.constants`, and `path.posix`/`path.win32` are owned
  by realm-local Node module instances.
- runtime: unify standalone `Engine`, hosted `JsRuntimeInstance`, and future
  worker bootstrap under an exception-safe `RuntimeLifecycle` (issue #1828).
  The lifecycle explicitly creates or joins a cluster, creates the agent and
  realm, enters a root execution frame, pumps work, and tears down in reverse
  order. Hosted runtimes suppress inherited ambient frames, use agent shutdown
  as their single cancellation source, and publish startup failures only after
  partial agent/realm state has been released.
- runtime: make agent and agent-cluster shared services explicit (issue #1827).
  `Symbol.for`/`Symbol.keyFor` identity is now owned by `RuntimeAgent`, while
  opaque MessagePort transport queues, BroadcastChannel routing, shared buffer
  backing stores, and the Atomics waiter domain are owned by
  `RuntimeAgentCluster`. Realm wrappers remain distinct, cross-cluster sharing
  is rejected, and agent/last-agent disposal unregisters endpoints and waiters
  and releases cluster resources.
- runtime: move timers, queues, pending I/O, event-loop pumping, async-hooks
  context, finalization jobs, wake-up signaling, and cooperative cancellation
  into `RuntimeAgentSchedulingState` (issue #1826). Realms in one agent share
  one scheduling graph, separate agents run independently, external producers
  only enqueue work for the receiver executor, and agent disposal clears all
  referenced handles and queued work without affecting another agent.
- runtime: move tagged-template objects, materialized class constructor values,
  and lazy class-method metadata containing captured scopes into a disposable
  `RuntimeRealmValueCacheState` (issue #1825). Repeated execution preserves
  required identity within one realm, while identical call sites and generated
  types in another realm receive distinct JavaScript values. Realm disposal
  clears the caches so captured scopes and collectible generated assemblies are
  not retained.
- runtime: begin #1580's incremental built-in representation migration by
  moving Boolean wrappers to `JsObject` inline property/prototype storage.
  Add a JavaScript-visible representation inventory guard, Boolean allocation
  coverage, and a prototype-storage benchmark.
- runtime/tests/docs: resolve #1862 and #1863 by deliberately retaining Error
  as `System.Exception` rather than `JsObject` for CLR throw/catch and host
  exception translation, and Proxy as a non-`JsObject` exotic so target/trap
  dispatch and invariant checks cannot be bypassed by shape/slot fast paths.
- runtime: continue #1580's incremental built-in representation migration by
  moving Date wrappers to `JsObject` inline property/prototype storage.
- runtime: continue #1580's incremental built-in representation migration by
  moving RegExp wrappers to `JsObject` inline property/prototype storage.
- runtime: continue #1580's incremental built-in representation migration by
  moving Map and MapIterator wrappers to `JsObject` inline property/prototype storage.
- runtime: continue #1580's incremental built-in representation migration by
  moving Set and SetIterator wrappers to `JsObject` inline property/prototype storage.
- runtime: continue #1580's incremental built-in representation migration by
  moving WeakMap and WeakSet wrappers to `JsObject` inline property/prototype storage.
- runtime: continue #1580's incremental built-in representation migration by
  moving Promise, generator, and async-generator wrappers to `JsObject` inline
  property/prototype storage.
- runtime: continue #1580's incremental built-in representation migration by
  moving typed-array views, Arguments objects, and Buffer wrappers to
  `JsObject` inline property/prototype storage while retaining their exotic
  indexed and mapped-parameter slots.
- runtime: continue #1580's incremental built-in representation migration by
  moving URL, URLSearchParams, and URLSearchParams iterators to `JsObject`
  inline property/prototype storage while retaining their CLR state and live
  search parameter behavior (issue #1859).
- runtime: continue #1580's incremental built-in representation migration by
  moving AbortController and AbortSignal to `JsObject` inline
  property/prototype storage while retaining private CLR abort state and
  listeners (issue #1860).
- runtime: continue #1580's incremental built-in representation migration by
  moving iterator helpers and iterator result objects to `JsObject` inline
  property/prototype storage while retaining iterator cleanup, exhaustion, and
  result `value`/`done` behavior (issue #1861).
- runtime/test262: expose SharedArrayBuffer as a first-class global constructor
  with standard constructor/prototype metadata and receiver-checked
  `byteLength`, `maxByteLength`, and `growable` accessors. Activates twenty
  corresponding pinned test262 fixtures.
- runtime/test262: expose ArrayBuffer as a first-class global constructor with
  standard constructor/prototype metadata, `isView`, and receiver-checked
  `byteLength`, `maxByteLength`, and `resizable` accessors. Activates twenty
  corresponding pinned test262 fixtures.
- runtime: make globals, intrinsics, descriptors, and prototypes realm-owned
  (issue #1824). Every `RuntimeRealm` now owns a `RuntimeIntrinsics` graph that
  holds the whole ECMA-262 Realm Record `[[Intrinsics]]` surface:
  `Object.prototype` and every other built-in prototype (`Function`, `Array`,
  `String`, `Number`, `Boolean`, `BigInt`, `Symbol`, the `Error` family, `Map`,
  `Set`, `WeakMap`, `WeakSet`, `WeakRef`, `FinalizationRegistry`, `Promise`,
  `RegExp`, `Date`, `DataView`, `ArrayBuffer`/`SharedArrayBuffer`, the typed
  arrays, the iterator/generator/async-function prototypes and the Node `URL`
  prototypes), the `JSON`/`Intl`/`Atomics` namespace objects, the
  `BuiltinDelegateFunctionAdapter` identities behind every built-in constructor
  and method, the global built-in function values exposed by
  `GlobalThis.GetFunctionValue`, the intrinsic descriptor baseline for
  non-`JsObject` targets, and the `[[Prototype]]` fallback slots for values that
  are not `JsObject` instances. Two realms therefore observe distinct global,
  constructor, prototype, and built-in function identities, and descriptor or
  prototype mutation in one realm is invisible to the other. Only immutable CLR
  metadata (the static delegates, method handles, and the `Type` handles used as
  markers for `Math`, `Reflect`, `Date`, `AbortController`, `AbortSignal`, and
  the `Intl` constructors) stays process-wide.
- runtime: remove the process-wide `PrototypeChain._enabled` behavior switch.
  Prototype-chain semantics are now always active (`Enabled`/`Enable()` remain
  as no-op/always-true compatibility shims); the switch previously let one
  realm's intrinsic bootstrap permanently change `__proto__` and
  prototype-lookup behavior observed by every other realm/program sharing the
  process.
- runtime: intrinsic bootstrap (`GlobalThis.InitializeIntrinsics`) and every
  lazily created intrinsic now run exactly once per realm under per-slot
  initialization coordination, so concurrent realm creation is deterministic and
  realms cannot corrupt each other's intrinsic surface. A second thread blocks
  until an intrinsic is fully wired instead of observing a half-built prototype,
  a failed initializer leaves the slot retryable, and the built-in adapter
  initialization lock is a leaf lock (required intrinsics are materialized before
  it is taken), so intrinsic creation and built-in function initialization can no
  longer deadlock on inverted lock order. `RuntimeIntrinsics.Current` always
  answers with the ambient realm, and context-less callers get one deterministic
  process-default graph. Realm disposal releases the realm's intrinsic object
  graph, adapter identities, and global function values.
- runtime/test262: expose DataView as a first-class global constructor with
  standard constructor/prototype metadata and buffer, byteLength, and
  byteOffset accessors. Activates twenty corresponding pinned test262 fixtures.
- runtime/test262: expose FinalizationRegistry as a first-class global
  constructor with standard constructor/prototype metadata plus prototype-owned
  register() and unregister() methods. Activates twenty corresponding pinned
  test262 fixtures.
- runtime: move CommonJS and ESM graph state into `RuntimeRealm`, including
  module instances, live bindings, namespace caches, `import.meta`,
  module-scoped require delegates, and compiled assembly ownership. Active
  module paths and require parent state now follow nested execution frames,
  while realm disposal releases the complete module graph.
- runtime/test262: expose WeakRef as a first-class global constructor with
  standard constructor/prototype metadata and `deref()` behavior. Weak-target
  eligibility now correctly rejects registered symbols. Activates twenty
  corresponding pinned test262 fixtures.
- compiler/runtime/test262: add the ES2024 SuppressedError global with standard
  constructor/prototype metadata and ordered own `message`, `error`, and
  `suppressed` properties. Activates twenty corresponding pinned test262
  fixtures.
- runtime/test262: add the ES2021 AggregateError global, iterable error-list
  construction, standard constructor/prototype metadata, and message-property
  behavior. Activates twenty corresponding pinned test262 fixtures.
- runtime: replace thread-local runtime discovery with balanced,
  async-flow-safe execution frames. Engine and hosted entry points now enter
  explicit realm/agent scopes; service-provider, descriptor-store, module-path,
  global-object, and bootstrap-override lookup follow the active frame. Root
  entry suppresses inherited JavaScript invocation state for worker-safe
  bootstrap.
- runtime: introduce explicit `RuntimeAgentCluster`, `RuntimeAgent`, and
  `RuntimeRealm` lifetime owners. Every runtime service container now belongs
  to exactly one realm and exposes the ownership graph through constructor
  injection, with deterministic child-first disposal and disposed-state
  guards. Existing observable runtime state remains in place for the follow-up
  migration stages tracked by #1805.
- runtime/test262: add ES2025 JSON.rawJSON and JSON.isRawJSON support with
  validated frozen marker objects, raw primitive serialization, root reviver
  source context, and standard builtin metadata. JSON.stringify now creates
  its wrapper as an own data property, preserves its key list while getters
  mutate objects, and applies observable coercion to boxed space values.
  Activates twenty corresponding pinned test262 fixtures.
- compiler/runtime/test262: complete String well-known-symbol dispatch for
  primitive match/search/replaceAll inputs, invoke observable @@search hooks
  on internally created RegExps, preserve JavaScript number-string precision
  for large integral values, and coerce boxed Number receivers for borrowed
  String methods. Activates twenty corresponding pinned test262 fixtures.
- compiler/test262: close #1782 by inferring names for anonymous function,
  generator, arrow, and class defaults in `for-of` and `for-await-of`
  destructuring bindings. This also builds default-initializer scopes for
  `var` loop heads. Activates 195 corresponding pinned test262 fixtures.
- compiler/test262: close #1783 by lowering parenthesized function-expression
  callees in nested destructuring defaults. This preserves nested iterator
  acquisition, elision, rest, and abrupt initializer completion in sync,
  async, generator, and async-generator loops. Activates 54 corresponding
  pinned test262 fixtures.
- compiler/test262: close #1785 by enforcing the `Yield` grammar parameter
  throughout nested `for-in`, `for-of`, and `for-await-of` destructuring
  assignment patterns. Strict `yield` identifier references now fail before
  lowering without rejecting static `yield` property names. Activates twenty-
  seven corresponding pinned parse-negative test262 fixtures.
- compiler/test262: close #1784 by preserving captured default-initializer
  evaluation in object-pattern `for-of` and `for-await-of` bindings. The
  symbol-table free-variable pass now traverses destructuring loop heads, so
  property getter and default-expression throws reach the existing iterator
  close paths for var, let, const, async functions, and async generators.
- compiler/test262: close #1786 by enforcing strict-mode early errors for
  `for-in`, `for-of`, and `for-await-of` loop heads. Strict `eval` and
  `arguments` bindings or assignment targets, plus invalid strict `yield`
  targets, now fail before lowering. Statement parse-negative test262 fixtures
  now also receive their `onlyStrict` directive before compilation.
- compiler/runtime/test262: fix #1787 so generator-local iterator state
  survives suspension in `for-of` loops. `yield` and `yield*` now resume
  iteration correctly, including through try/catch/finally and nested
  destructuring assignment/binding expressions. Activates twenty corresponding
  pinned test262 fixtures.

## v0.12.6 - 2026-08-14

- compiler/runtime/test262: close #1789 by completing supported `for-of`
  destructuring assignment heads. Object-literal member targets now plan their
  accessor scopes before lowering, assignment to an uninitialized captured
  `let` binding preserves its temporal-dead-zone `ReferenceError`, and
  object-rest from strings copies their enumerable indexed own properties.
  Activates the eleven corresponding pinned test262 fixtures.
- compiler/runtime/test262: close #1788 by completing `for-of` iterator
  abrupt-completion precedence. Iterator `next` validation is deferred until
  its first use, plain JavaScript objects no longer enter the .NET enumerable
  fallback, and a `null` iterator `return` is correctly absent. Lowering now
  avoids closing iterators after `next`/`value` failures while destructuring
  tracks completed iterator steps before applying `IteratorClose`.
- runtime: reorganize the module runtime library by module standard. Types now
  live under `src/JavaScriptRuntime/Modules/` in three namespaces:
  `JavaScriptRuntime.Modules.CommonJS` (CommonJS `Module`, `Require`,
  `ModuleExecutor`, `ModuleParameters`, `RequireFunctionTarget`,
  `ModuleNotFoundError`, `ModuleCache`, `ModuleContext`),
  `JavaScriptRuntime.Modules.ESM` (`EsModuleLinker`, `EsModuleBinding`,
  `DynamicImport`), and `JavaScriptRuntime.Modules.Shared` (neutral
  infrastructure `ModuleName` and `LocalModulesAssembly`, plus the cross-standard
  `EsModuleInterop` bridge). Cross-standard translation lives in
  `Shared`; standard-specific code stays in its own directory. Behavior is
  unchanged, but embedders referencing the previous `JavaScriptRuntime.CommonJS`
  namespace must update to the new namespaces.
- compiler/runtime: close issue #1796 by lowering **all** supported static ES
  module syntax natively instead of injecting JavaScript. Every static
  `import`/`export` module — including indirect exports (`export { x as y }
  from`), star exports (`export * from`), namespace re-exports (`export * as ns
  from`), and named/anonymous `export default` function, class, and expression
  forms — now keeps its original source and is linked through runtime binding
  cells and direct `EsModuleLinker` calls. This removes the five injected
  `__jroc_esm_*` helper functions, the interop prelude, and every per-export
  getter closure from generated assemblies; no implementation-generated
  JavaScript is appended before a static ESM module's final compilation. Imports
  resolve as live reads, exported writes mirror into their binding cell, and
  module namespace/`for-in` enumeration enforces temporal dead-zone
  `ReferenceError`s for uninitialized live bindings (activating the
  `enumerate-binding-uninit.js` test262 case). Binding cells and namespace
  markers are scoped to each runtime instance, preventing scripts with matching
  module ids from sharing live state or retaining one another after disposal.
  CommonJS interop, module resolution, evaluation order, live re-exports, and
  debug source locations are preserved. Adds focused execution and generated-IL
  coverage asserting no `__jroc_esm` function/type overhead remains for every
  supported static ESM form.
- compiler/test262: close #1790 by separating the lexical environment used for
  `for-in`/`for-of` head evaluation from each iteration environment. Closures
  created by the RHS retain the loop binding's TDZ, body/default closures see
  the initialized iteration binding, and `var` declarations remain in their
  surrounding variable environment.
- compiler/test262: close #1791 by traversing object-literal accessor callables
  during async/generator analysis and resolving their declaring scope during
  lowering. Object-rest patterns in `for-of` and `for-await-of` now preserve
  getter evaluation and own-property copy order for assignment, `var`, `let`,
  and `const` heads in sync, async, generator, and async-generator functions.

## v0.12.5 - 2026-08-13

- runtime/test262: close #1792 by adding resizable `ArrayBuffer` support for
  length-tracking and fixed-length typed-array views. Typed-array iteration and
  indexed enumeration now observe growth and shrinkage, including
  shrink-to-zero and out-of-bounds fixed views.
- compiler/test262: upgrade Acornima to 1.7.0 and support `using` and
  `await using` declarations in `for-of` heads as lexical bindings, including
  TDZ checks and fresh captured bindings per iteration.
- compiler/runtime/test262: fix #1794 by preserving an uninitialized default
  export's live binding across a self import. Enumerating that namespace with
  `for-in` now throws the required `ReferenceError` before the default export
  initializes.
- tests/docs/test262: port the remaining pinned ECMA-262 14.7.5
  `for-in`, `for-of`, and `for-await-of` corpus. Keep 1,600 newly passing cases
  active and record 397 unsupported cases as focused skips, with documentation
  of the early-error, destructuring, iterator-closing, async, module, resource
  management, resizable ArrayBuffer, and eval gaps that still block full
  section support.
- tests: replace the remaining inlined test262 JavaScript harness helpers with
  native C# host intrinsics, preserving property-descriptor, typed-array,
  Atomics, encoding, NaN, promise, and tail-call helper coverage while reducing
  per-fixture compiler input and test execution overhead.
- compiler/runtime: close issue #1763 by aligning dynamic variable,
  expression-valued, named-member, computed-member, and construction lowering
  with the zero-through-five `JsCallArguments` inline ABI. Calls and `new`
  within that common range no longer build argument arrays; spread and arity
  six or greater retain the arbitrary-arity array fallback. Add execution and
  generated-IL guardrails plus paired loaded-module allocation benchmarks. No
  timing improvement is claimed without same-host benchmark evidence.
- compiler: compile Cheerio 1.2.0 and its nested Undici dependency without
  blocking on unresolved optional CommonJS modules. Improve large-AST
  traversal, nested package metadata identity, class-field callable discovery,
  computed destructuring captures, constructor argument compatibility,
  conditional `super()` lowering, private brand/receiver fields, identifier
  `??=`, and `Error` cause options.
- compiler/runtime: defer unresolved literal CommonJS `require()` targets to
  runtime with compiler warnings, allowing unexecuted optional code paths to
  compile. Unknown `node:` built-ins now throw Node-compatible
  `ERR_UNKNOWN_BUILTIN_MODULE` errors when executed.
- runtime: close issue #1764 by keying stable built-in adapters by CLR method
  identity instead of transient `MethodInfo` object identity and by completing
  deferred `Function.prototype` links after cyclic intrinsic startup. This
  keeps built-in `.call` available across concurrent/full-suite runtime
  initialization and adds a deterministic Array iterator/prototype regression.
- compiler/runtime: close issue #1762 by materializing class declarations and
  class expressions as their canonical generated `JsFunctionObject`
  subclasses. Add `JsClassConstructorObject` for shared class-only call and
  construction semantics, retain declaration identity while keeping class
  expression evaluation fresh, and remove the separate
  `ClassConstructorValue` representation. Preserve inheritance, `new.target`,
  static initialization, reflection, proxies, bound construction, class
  metadata, and constructor return behavior with execution, IL, and
  architecture guardrails.
- runtime/node: add `diagnostics_channel` and `node:diagnostics_channel` with
  a complete generated Node.js 24.18.1 contract. Named channels reuse
  identity within a runtime, provide the low-overhead `hasSubscribers` guard
  used by Undici, and synchronously deliver module-level or instance
  subscriptions. Tracing and AsyncLocalStorage store APIs remain explicit
  unavailable contract members.
- compiler/runtime: close issue #1722 by retiring CLR delegates as the
  representation of materialized compiled JavaScript functions. Ordinary,
  arrow, method/accessor, async, generator, and async-generator values now
  require generated `JsFunctionObject` subclasses; exact calls retain
  canonical typed MethodDefs, while spread/rest/`arguments` boundaries use
  generated static array adapters instead of temporary delegates. Those
  adapters receive the actual generated function object and preserve
  `arguments.callee`, receiver, `new.target`, lexical-super, and nested
  invocation state around the typed call; proven direct-only rest callables
  install arguments-only state without materializing an unobservable object.
  Remove the
  compiled binders, expression-tree/DynamicMethod materialization,
  delegate-type resolver, and compiled-function delegate metadata paths;
  centralize raw built-in/host delegate handling in explicit adapters. Keep
  only documented CommonJS bootstrap delegates and private resumable step
  delegates enclosed by non-callable `CompiledContinuation` objects. Add
  source/IL architecture guardrails, callable-family/hosting/repeated-load
  coverage, and focused deterministic benchmark phases. No performance
  improvement is claimed without same-host compatible measurements.
- runtime/node: add `dns` and `node:dns` with a complete generated Node.js
  24.18.1 contract. `lookup()` supports the callback forms required by Undici,
  including asynchronous error-first completion, `family`, `all`, `order`, and
  `verbatim` options; `getDefaultResultOrder()` and
  `setDefaultResultOrder()` are also supported. Other DNS query APIs,
  resolver instances, server configuration, constants, error codes, and the
  `dns.promises` namespace remain explicit unavailable contract members.
- runtime/node: add `async_hooks` and `node:async_hooks` with a complete
  Node.js 24.18.1 contract, constructable and subclassable `AsyncResource`,
  runtime-scoped async IDs and hooks, Promise lifecycle events, and
  `AsyncLocalStorage` propagation through Promise, next-tick, timer, immediate,
  and filesystem callback boundaries. Keep context capture pay-for-play with a
  zero-allocation inactive scheduler path and add separate enabled-context
  benchmarks. A same-host short-run microbenchmark measured direct callbacks at
  13.07 ns/24 B, explicit `AsyncResource` calls at 355.09 ns/256 B, and active
  `AsyncLocalStorage` calls at 383.70 ns/296 B per operation.
- runtime/node: add callable `assert` and `node:assert` support with core scalar,
  regular-expression, synchronous exception, strict-mode, and Node-style
  `AssertionError` behavior. Generate the complete public Node.js 24.18.1
  module contract. Use it for test262 assertions through a compatibility
  adapter, validate expected exception constructors, and replace assertion
  output snapshots with thrown test failures.
- compiler/perf: close issue #1721 with conservative callable-use analysis in
  symbol/HIR lowering. Direct-only `const` arrows and anonymous function
  expressions now retain their planned callable bodies and typed direct calls
  without allocating, initializing, storing, or reserving a local for an
  unobservable function object. Identity-observable and uncertain uses
  (exports, aliases, returns, storage, unknown arguments, reflection,
  `call`/`apply`/`bind`, recursion/SCCs, optional/spread calls, async/generator,
  and captured value reads) continue to materialize. Add deterministic
  classification diagnostics, identity/capture execution coverage, IL
  allocation assertions, and an exact PrimeJavaScript guardrail that removes
  the unused `main` arrow object while retaining
  `ArrowFunction_L229C14::__js_call__`. A same-host Prime execute benchmark
  reduced managed allocation from 410.78 KB to 408.86 KB per module execution;
  measured execution time remained within noise.
- compiler/perf: close issue #768 by generalizing stable `const` function-call
  lowering from arrows to safe arrow/function-expression initializers, using
  canonical Phase 1 callable IDs and direct `MethodDef` calls while retaining
  function-object identity. Add conservative post-initialization/TDZ proofs
  and context-sensitive fallbacks for strict/ordinary receivers, lexical
  `this`/`new.target`/`super`/`arguments`, named self identity, spread,
  async/generator, and `with` cases. Add exact classic/modern
  `dromaeo-object-regexp` IL guardrails; the modern hot calls were already
  direct before this change and remain 5/5 (`randomChar`) and 34/34
  (`generateTestStrings`), so no benchmark improvement is claimed.
- runtime/hosting: close issue #1720 by projecting generated function exports
  through the public runtime-owned `JsCallable` API, preserving per-module
  identity and callback round trips across dynamic, typed, object-return, and
  nested-value boundaries. Route host calls, construction, CLR delegate/method
  adapters, receiver/argument normalization, and Promise-to-Task bridging
  through centralized callable operations; add explicit `JsHostFunction`
  metadata/constructability, Task-to-Promise callback results, packed
  `object[]` host arguments, constructable `newTarget` validation, and
  deterministic disposed-runtime behavior. Preserve the binary-compatible
  `IDisposable` return type of non-generic `LoadModule(...)` and add
  `LoadDynamicModule(...)` for the strongly typed dynamic surface, while
  retaining `ModuleMainDelegate`/`RequireDelegate` only as internal CommonJS
  bootstrap ABIs.
- runtime/node: close issue #1719 by routing Promise, iterator, timer-promise,
  events, stream, util, and Node callback boundaries through
  `CallableOperations`; preserve generated callback identity for listener
  removal, retain host-only scheduler/listener adapters, and support generated
  ordinary, async, and generator function objects without common-arity
  argument-array allocation.
- compiler/IL: complete the final scheduler migration audit by consolidating
  canonical LIR def/use metadata, deleting the legacy allocator overload and
  materialization mask, and documenting the retained fusion, spill, fallback,
  async/generator, and PDB owners.
- compiler/IL: reuse the class type throughout straight-line class element
  initialization, eliminating redundant `RunClassConstructor` calls for
  private accessors and method metadata.
- compiler/IL: nest generated function-object wrappers under their canonical
  callable or class owner type, eliminating detached `FunctionObjects.*`
  namespaces for ordinary functions and class methods.
- compiler/IL: emit each generated arrow function wrapper as a readable
  `FunctionObject` nested under its canonical `ArrowFunction_*` owner instead
  of a standalone hashed `FunctionObjects.*` type.
- compiler/runtime: close issue #1712 by materializing synchronous ordinary function declarations and
  expressions as generated `JsFunctionObject` instances, preserving typed
  direct calls, shared captures, recursion, identity, strict/sloppy `this`,
  function metadata, and existing construction behavior without per-instance
  delegate or dynamic-method creation. Route affected ECMAScript and Node.js
  callback consumers through the centralized callable ABI while retaining
  inferred typed entry points for statically known calls.
- compiler/runtime: close issue #1713 by giving generated ordinary function
  objects their own `[[Construct]]` body adapters, mutable prototype objects,
  receiver allocation, return-override handling, and explicit `new.target`
  propagation. Preserve alternate `Reflect.construct` targets, bound
  constructors, derived classes with function-valued bases, and
  non-constructability for arrows and methods.
- compiler/runtime: close issue #1714 by materializing synchronous class
  methods, static methods, object-literal methods, getters, and setters as
  generated `JsFunctionObject` instances. Preserve method identity,
  descriptor identity, receiver and `super` behavior, computed names,
  per-evaluation private brands, and non-constructability while retaining
  direct typed dispatch for statically known calls.
- runtime: close issue #1715 by representing every `Function.prototype.bind`
  result as an explicit bound function object across generated functions,
  classes, methods, arrows, and transitional host/delegate callables. Route
  `call`, `apply`, `bind`, and `toString` through centralized callable
  operations; preserve chained binding, metadata, construction/new-target
  forwarding, and common-arity argument transport without expression-tree
  compilation or bound-function delegate metadata tables.
- runtime: close issue #1716 by routing callable classification, strict
  identity, `instanceof`, descriptor accessors, host construction adapters,
  and proxy apply/construct/trap invocation through centralized callable
  operations. Preserve function-object properties, own keys, spread, JSON
  omission, prototype mutation, integrity state, and proxy extensibility
  invariants without generic object fast paths bypassing callable/proxy
  semantics.
- compiler/runtime: close issue #1717 by materializing async function
  declarations, expressions, and arrows as generated `JsFunctionObject`
  instances backed by the existing Promise/state-machine implementation.
  Preserve captures, ordinary/lexical receivers, metadata, identity,
  properties, non-constructability, overlapping calls, and dynamic
  invocation; generated async adapters convert synchronous parameter/setup
  failures into rejected Promises.
- compiler/runtime: close issue #1718 by materializing generator and
  async-generator declarations, expressions, object methods, and class methods
  as generated `JsFunctionObject` instances. Preserve generator-family
  prototypes, metadata, identity, captures, receivers, non-constructability,
  and isolated per-invocation iterator state.
- runtime/compiler: centralize generated async-function exception conversion in
  `JsAsyncFunctionObject`, whose sealed `CallCore` converts synchronous setup
  failures to rejected Promises while generated types provide only their
  callable-specific, `Promise`-typed `CallCoreAsync` implementation.

## v0.12.4 - 2026-08-06

- runtime: add the `JsFunctionObject : JsObject` foundation, centralized
  callable/constructor operations, and an explicit transitional adapter for
  delegate-backed functions. Function objects now share ordinary object,
  descriptor, prototype, proxy, and integrity behavior without storing mutable
  per-invocation receiver or argument state.
- runtime/perf: define the `JsFunctionObject` dynamic invocation ABI with
  inline arities 0-5, array-backed arbitrary/spread arguments, lazy
  `arguments` materialization, separate construction entry points, and a
  context-free generated-adapter path. Add arity analysis and allocation
  benchmarks comparing the new ABI with `Closure.InvokeWithArgs`.
- compiler: plan and emit deterministic callee-shaped `JsFunctionObject`
  subclasses keyed by `CallableId`, with typed environment captures,
  conditional lexical state, inferred typed canonical entry points, dynamic
  adapter thunks, constructability/return-family metadata, and reserved
  construction entry points for the staged callable-family migrations.
- compiler/runtime/perf: materialize compiled arrows as generated
  `JsFunctionObject` instances instead of compiling an expression-tree
  `DynamicMethod` per evaluation. Preserve lexical `this`, `new.target`,
  `super`, async/rest/callback semantics and route callable runtime consumers
  through the common ABI. Modern cube execution improves from 9.658 ms to
  5.437 ms on the same host and emits no `Closure.BindArrow` sites.

## v0.12.3 - 2026-08-05

- sdk/runtime: add shared generated nested Node contract support with stable
  type identity, JavaScript-value host adapters, and promise/callback/iterator
  payload metadata. `node:perf_hooks.performance` and focused `node:fs`
  options/FileHandle flows now use the generated contracts and direct adapters.

## v0.12.2 - 2026-08-05

- sdk/runtime: add a proof-of-concept generated `node:fs` host contract from
  the pinned official Node.js 24.18.1 API documentation, including canonical
  module/member metadata and deterministic source generation. Add
  `IJavaScriptArray` as the public array ABI implemented by the built-in
  JavaScript `Array`, and make the intrinsic `node:fs` module implement the
  generated contract with explicit not-implemented fallbacks.
- sdk/runtime: add a generated `node:fs/promises` host contract from the same
  pinned Node.js 24.18.1 documentation and make the intrinsic promises module
  implement it with explicit not-implemented fallbacks. Add
  `IJavaScriptPromise` as the public promise ABI implemented by the built-in
  JavaScript `Promise`.
- runtime: replace reflection-based generated `node:fs` and `node:fs/promises`
  intrinsic contract delegation with compile-time-bound calls.
- sdk/runtime: add a generated `node:console` host contract from the pinned
  official Node.js 24.18.1 documentation, including optional and rest
  parameter mappings, direct intrinsic delegation for available members, and
  explicit not-implemented fallbacks.
- sdk/runtime: add a generated `node:path` host contract from the pinned
  official Node.js 24.18.1 documentation, with direct intrinsic delegation
  and an explicit fallback for the unavailable `matchesGlob` method. Align
  intrinsic join, basename, dirname, normalize, parse, and format edge behavior
  with Node.js.
- sdk/runtime: add a generated `node:child_process` host contract from the
  pinned official Node.js 24.18.1 documentation. Bind all seven implemented
  top-level process-creation functions directly through generated adapters and
  retain an explicit fallback for the unavailable exported constructor.
- sdk/runtime: add a generated `node:perf_hooks` host contract from the pinned
  official Node.js 24.18.1 documentation. Bind the implemented `performance`
  export directly and retain explicit fallbacks for unavailable functions and
  constructors.
- sdk/runtime: add a generated `node:process` host contract from the pinned
  official Node.js 24.18.1 documentation. Preserve writable property metadata,
  normalize nested `process.features` and `process.finalization` surfaces, bind
  implemented members directly, and retain explicit fallbacks for unavailable
  APIs.
- sdk/runtime: add generated `node:buffer`, `node:events`, and `node:os` host
  contracts from pinned official Node.js 24.18.1 documentation. Bind existing
  intrinsic members directly, retain explicit fallbacks for unavailable APIs,
  and centralize contract modes in a shared manifest with aggregate
  generation/check commands.
- sdk/runtime: add generated `node:stream`, `node:stream/promises`, `node:util`,
  and `node:util/types` host contracts from pinned official Node.js 24.18.1
  documentation. Preserve complete top-level export rosters across nested and
  malformed documentation layouts, bind existing intrinsic members directly,
  and retain explicit fallbacks for unavailable APIs.
- sdk/runtime: add generated `node:zlib`, `node:string_decoder`, `node:timers`,
  and `node:timers/promises` host contracts from pinned official Node.js
  24.18.1 documentation. Preserve deprecated zlib constants and split timer
  sections, bind implemented intrinsic members directly, and retain explicit
  fallbacks for unavailable APIs.
- sdk/runtime: add generated `node:url`, `node:querystring`, `node:net`,
  `node:tls`, `node:http`, `node:https`, and `node:crypto` host contracts from
  pinned official Node.js 24.18.1 documentation. Preserve complete overload and
  constructor-export rosters, including callback-sensitive crypto returns,
  bind implemented intrinsic members directly, and retain explicit fallbacks
  for unavailable APIs.
- compiler/runtime: strongly type literal CommonJS requires for generated Node
  module contracts. Calls such as `require("fs").readFileSync(...)` now use
  `RequireObject<IFsModule>` and direct interface dispatch, including typed
  parameters, contract properties, overloads, rest arguments, and `node:`
  aliases. Whole-program escape and mutation analysis also removes the
  property-override guard for pristine direct destructuring requires and keeps
  their nested contract types through captured scope fields and direct member
  calls, while preserving dynamic fallback after aliasing, mutation, deletion,
  reflection, or escape; dynamic and non-contract requires retain the existing
  dispatcher.
- compiler: preserve all proven-stable CLR reference types when reading
  bindings, extending existing string and array specialization to captured
  strings and other safe reference values instead of widening them to
  `object`.
- compiler: preserve known reference types through
  `RequireObjectCoercible`, eliminating redundant casts before typed member
  calls such as `String.Trim`.
- compiler/runtime: emit rest-parameter collection with an unboxed `double`
  start index and a typed JavaScript `Array` result.
- compiler: omit JavaScript-to-.NET string conversion when a built-in Error
  constructor receives a value already known to be a CLR `string`.
- compiler: preserve concrete built-in Error types through construction and
  throw slots instead of widening them to `object`.
- compiler: omit member-call object-coercibility guards for receivers proven
  non-null by object construction, preserving their concrete CLR types for
  direct instance calls.
- compiler: preserve `DynamicImport.Import` results as concrete JavaScript
  `Promise` values instead of widening them to `object`.
- compiler/runtime: preserve Error constructor semantics for `undefined`
  messages and throw `TypeError` when abstract string conversion receives a
  Symbol. Directly invoke typed dynamic-import `Promise.then` calls while
  retaining property-override fallback behavior.

## v0.12.1 - 2026-08-02

- compiler: infer typed callable parameters from conservative binary-expression
  call arguments and numeric update-only parameters, removing boxing and numeric
  coercion from hot loops. Propagate safe captured primitive `const` bindings
  across callable boundaries, fold supported constant arithmetic, and eliminate
  their unused scope fields while preserving TDZ, shadowing, and assignment
  semantics.

## v0.12.0 - 2026-08-01

- compiler: retire the legacy Stackify scheduling/adjacency pass. The validated
  LIR scheduler is now the only stack-residency owner, while
  `LIRRematerializationPolicy` explicitly governs safe re-emission and
  `TempLocalAllocator` retains ordinary spills and compatible-slot reuse.
  Removes the duplicate stack-effect inventory, generic stack simulation,
  typed-numeric adjacency guard, and Stackify-specific call deferral; updates
  ownership tests and contributor guidance for default-deny effects, canonical
  metadata, residency, validation, and symbol preservation. Scope and getter
  reads now remain materialized unless the scheduler proves residency, fixing
  legacy getter/setter evaluation order. Single-use scope reads can now remain
  stack-resident when they are the leading operand of a validated receiver
  operation; adjacent call argument/scope arrays use scheduler-inline
  construction, and normalization removes unused compiler-internal scope-array
  producers. Immutable local binary operands no longer receive redundant
  pre-RHS snapshot copies.
- runtime: make `ArgumentsObject` inherit `Object.prototype`, restoring ordinary inherited-property behavior and correct prototype identity. Ports ten upstream test262 arguments-object cases covering mapped and unmapped parameter aliasing, indexed property mutation/deletion and descriptors, `length`, and non-strict `callee` descriptors.
- compiler: generalize LIR scheduling into a deterministic consumer-rooted topological planner within validated straight-line/source regions. Complete contiguous single-use DAGs built from previously proven arithmetic, comparison, conversion, stable-load, literal, and call producers can now execute inside nested construction/argument roots, eliminating residual locals in mixed Math trees and nested array/object/call values. Explicit data, effect/may-throw, region, variable-slot, operand-order, and supported-family checks preserve JavaScript evaluation and allocation order; alias-sensitive getters/stores, fallback/dynamic calls, spread/computed forms, multi-use/non-contiguous trees, and every control/sequence/EH/suspend/scope/unknown boundary fail closed. Adds deterministic plan, acceptance/rejection/residual metrics, hard-boundary, exact IL, effect/alias order, PDB, stack-trace, and IL-verification coverage.
- compiler: keep supported single-use call results on the CLR evaluation stack. Normalized intrinsic-static, immediate typed-member, and direct user-class calls now execute exactly once at their source operation and can feed arithmetic, comparisons, conversions, nested direct calls, or synchronous returns without `stloc`/`ldloc`; ordered non-spread `Math.max`/`min`/`hypot` argument calls use scheduler-inline params-array construction to avoid invalid values below `newarr`. Multi-use, fallback, spread, non-contiguous, variable-backed, sequence-point/control/EH, and async/generator shapes fail closed. Retires Stackify's typed-call deferral and adds exact IL, effect order, exception, maxstack, PDB/stack-trace, fluent typed-call, and materialization-negative coverage.
- compiler: add the first non-identity LIR schedule for literal and intrinsic argument construction. Supported single-use producer trees are emitted exactly once inside ordered `object[]`, `Array`, and object-literal construction units, eliminating position-dependent spills in calls such as `Math.max(a * 2, b + 3)` and in array/object values while preserving left-to-right evaluation, allocation identity, exception order, source intervals, and final empty-stack validation. Adds explicit scheduler-inline residency, schedule-effective effect ordering/liveness, linear operation reconstruction, exact IL and nested-construction coverage, and fail-closed handling for calls/getters, computed/effectful properties, spread/iterator lowering, TDZ/mutable loads, and non-contiguous trees.
- compiler: extend cumulative LIR stack scheduling to numeric/object conversions, string concatenation, and statically proven string, `Array`, and `Int32Array` length/element loads. Covered single-use definitions now execute once at their source position and feed supported operations or synchronous returns without intermediate locals, while generic getters, mutable variable slots, TDZ-checked loads, calls, allocations, and async/generator return shapes remain legacy-owned. Extracts allocator and Stackify reproduction decisions behind `LIRRematerializationPolicy`, making stack residency, rematerialization, and local materialization explicit and mutually exclusive. Adds exact IL and execution coverage for conversions, concat, typed loads, repeated constants, postfix snapshots, getter counts, and TDZ behavior.
- compiler: extend cumulative LIR stack scheduling to typed numeric unary operations and number/Boolean comparisons. Covered negation, bitwise-not, `<`, `>`, `<=`, `>=`, `==`, and `!=` results execute once at their source position and can feed numeric/comparison trees, synchronous returns, or immediate branches without intermediate locals. Scheduler-owned branch comparisons bypass legacy inline branch fusion, while unsupported shapes remain legacy-owned. Adds exact no-local IL, branch-stack, scheduler-ownership, NaN/infinity/equality, signed-zero negation, call-order, TDZ, PDB, and IL verification coverage.
- compiler: enable the first optimizing LIR stack-scheduler mode for single-use typed numeric `+`, `-`, `*`, `/`, `%`, and `**` expression trees. Numeric producers execute once at their original LIR position, remain on the CLR evaluation stack, and feed nested numeric operations or safe terminal consumers without intermediate `stloc`/`ldloc` or rematerialization. Candidate selection preserves source order, expression grouping, operand position, IEEE-754 behavior, sequence-point/control boundaries, call order, postfix snapshots, and legacy fallback for unsupported shapes. Adds exact IL, scheduler-metric, NaN, signed-zero, non-commutative, call-order, and snapshot coverage; promotes the intentional IL improvements across existing generator snapshots. Temp-local release is now idempotent per temp/instruction, preventing duplicate operands such as `x + x` from freeing one slot twice and aliasing later overlapping live ranges.
- compiler: complete the scheduler Stage 0 Portable PDB gate. Each scheduling region now records its active sequence-point ordinal and source span, and validation rejects instructions moved outside that source interval. Adds disabled-versus-identity decoded PDB equivalence for documents, ordered spans, source locals, and final `LocalScope` lengths; verifies async/generator statement lines, source-mapped arithmetic exceptions, and compilation with or without PDBs. Scheduler decisions remain independent of `EmitPdb`, while final symbol registration continues to use actual emitted IL offsets, local signature, method length, and stable source-local indexes.
- compiler: make temp residency ownership and local allocation schedule-aware. A new `TempMaterializationPlan` gives each temp exactly one owner across the scheduler, branch-condition fusion, legacy Stackify, rematerialization, variable slots, snapshot barriers, await/yield resume results, catch results, and constructor-return overrides. Branch fusion and Stackify now exclude already-owned scheduler temps; `TempLocalAllocator` walks validated schedule order, uses canonical effective last uses for optimized modes, and preserves legacy identity allocation byte-for-byte. Compatible slots are reused only for non-overlapping scheduled ranges, stack-resident temps receive no local, and async/generator spill/restore continues to use the final slot mapping. Adds local-persistence regressions across `await` and `yield`.
- compiler: add independent LIR stack-schedule validation and schedule-aware maxstack accounting. Plans now prove exact LIR ownership, atomic fusion ownership, effect order, conservative region membership, scheduler/temp ownership, single-def/single-use stack residency, LIFO operand order, boundary stack emptiness, catch-handler exception input, and materialized await/yield resume results before IL emission. Validated carried depth is added to the existing instruction-internal peak estimator; Debug/test mode fails strictly, while Release can record a rejection and fall back to a freshly validated identity schedule. Restores arbitrary-value try/catch/finally to the IL verification corpus and adds a deep arithmetic verifier fixture.
- compiler: add exhaustive scheduler-facing metadata for every concrete LIR instruction, including ordered def/use access, semantic stack signatures, conservative mutable-state/call/throw/allocation effects, catch-entry stack input, await/yield resume-result definitions, hidden-control-flow classification, and fail-closed unknown handling. Identity scheduling now discovers straight-line candidate regions split by control flow, EH, sequence points, suspension, scope replacement, internal control flow, and unsupported instructions without changing emission order, Stackify, allocation, method IL, or PDB output. Final LIR validation now also runs after all normalization passes at the actual pre-scheduler boundary.
- compiler: add the identity-mode foundation for the incremental LIR stack scheduler. The IL backend now emits through an explicit source-order schedule with temp residency, instruction disposition, atomic operation, metrics, and cumulative coverage models, while preserving legacy Stackify/local allocation decisions and byte-identical method bodies, local signatures, maxstack, exception regions, and Portable PDB mappings. Existing user-class and intrinsic constructor/field-store peepholes are represented as atomic schedule operations with their prior eligibility checks and ordinary-emission fallback unchanged.

## v0.11.40 - 2026-07-30

- runtime: implement the ES2025 set-like protocol (`GetSetRecord`) for `Set.prototype.union`, `intersection`, `difference`, `symmetricDifference`, `isSubsetOf`, `isSupersetOf`, and `isDisjointFrom`. The argument's `size` is coerced once and must not be `NaN` or negative, `has` and `keys` must be callable, and each method now picks between calling `has` and draining the `keys` iterator based on the relative sizes so neither is observed where the spec forbids it. Plain objects and classes exposing `size`/`has`/`keys` are accepted, arrays and other bare iterables are correctly rejected with a `TypeError`, and results are copied from the receiver's set data instead of going through `Set.prototype.add`. Ports twelve upstream test262 cases.
- runtime: implement `Reflect.apply`, `deleteProperty`, `get`, `getOwnPropertyDescriptor`, `getPrototypeOf`, `has`, `isExtensible`, `preventExtensions`, and `setPrototypeOf`, completing the `Reflect` namespace. Includes `CreateListFromArrayLike` argument handling for `Reflect.apply`, receiver-aware `OrdinaryGet` so accessors run with the supplied receiver as `this`, and `OrdinarySetPrototypeOf` failure reported as a Boolean including non-extensible targets and cyclic prototype chains. Ports ten upstream test262 cases.
- runtime: `Object.setPrototypeOf` now throws a `TypeError` when the target is non-extensible and the prototype would actually change, instead of silently mutating it.
- runtime: fix intrinsic static method dispatch so JavaScript calls that omit trailing optional arguments no longer throw `TargetParameterCountException`. Missing arguments now honor declared CLR defaults and overload selection prefers a signature that can receive every supplied argument.
- perf/benchmarks: port the Kraken 1.1 `audio-dft` scenario from the upstream `mozilla-it/krakenbenchmark.mozilla.org` repository. The Discrete Fourier Transform workload joins `ai-astar`, `audio-beat-detection`, and `audio-fft` in the local Kraken suite and is picked up automatically by scenario discovery; run it with `dotnet run -c Release -- --kracken --scenario audio-dft`.
- perf/compiler: coalesce redundant LIR temp-to-variable-slot copies. The HIR-to-LIR lowerer materializes every variable assignment as a producer temp followed by a `LIRCopyTemp` into a slot-pinned temp, which forced the IL emitter to allocate a throwaway local and emit a `stloc`/`ldloc`/`stloc` shuffle for each one. A new `LIRVariableSlotCoalescing` pass pins the producer's result directly to the destination variable slot when the copy is adjacent to its single definition, both temps are single-use/single-def, and their storage representations match exactly, so the degenerate copy disappears. Callable creation, `let`/`const`/`var` initializers, and assignment expressions all shed a local and two IL instructions apiece.
- perf/compiler: extend unboxed numeric local specialization to uninitialized `let` declarations. Previously only `var` bindings were rescued by the definite-initialization pass, so uninitialized `let` fell back to boxed `object` locals and round-tripped every arithmetic and comparison through `ToNumber`/box. Modern `let`-based code such as the `dromaeo-3d-cube-modern` hot pixel loop now compiles to native `float64` locals. Temporal dead zone, conditional initialization, type-transition, captured-binding, and block-shadowing semantics are unchanged.

## v0.11.39 - 2026-07-29

- runtime: add `%TypedArray%.prototype.with` for supported non-BigInt TypedArray families, with immutable same-type copying, index and replacement coercion ordering, negative indexing, standard metadata, concrete prototype wiring, and covered default-species observation. Ports twenty-five upstream test262 cases.
- runtime: add stable numeric `%TypedArray%.prototype.sort` and immutable `%TypedArray%.prototype.toSorted` for supported TypedArray families, including comparator coercion, abrupt-completion propagation, NaN and signed-zero ordering, receiver validation, and standard built-in metadata. Ports twenty-five upstream test262 cases.

## v0.11.38 - 2026-07-28

- perf/runtime: inline `JsObject` property descriptors with shape-indexed compact metadata, leaving default data properties allocation-free while preserving lazy accessors, Array exotic overrides, shared-intrinsic realm overlays, and weak-table fallback storage for non-`JsObject` targets.
- runtime: add `%TypedArray%.prototype.findLast` and `findLastIndex` for supported typed-array families, including reverse callback traversal, typed receiver validation, and standard built-in metadata. Ports ten upstream test262 cases.
- runtime: add `Uint8Array.prototype.setFromHex`, including bounded writes, subarray offsets, read/written result records, partial writes before invalid input, strict validation, and standard built-in metadata. Ports ten upstream test262 cases.
- runtime: add bit-preserving `%TypedArray%.prototype.copyWithin`, implement `Uint16Array` and `Uint32Array`, and preserve dynamic TypedArray constructor argument lists and iterable sources. Ports twenty-five upstream test262 cases.
- runtime: add `Uint8Array.prototype.toBase64` with base64/base64url alphabets and optional padding, plus default `setFromBase64` decoding with result records and metadata. Ports ten upstream test262 cases.
- runtime: add `%TypedArray%.prototype.reduceRight` and `toReversed`, including callback binding and mutation visibility, immutable same-type copies, and built-in metadata; add limited `Reflect.set`. Ports twenty-five upstream test262 cases.

## v0.11.37 - 2026-07-27

- runtime: implement `Map.prototype.getOrInsert` and `Map.prototype.getOrInsertComputed`, including SameValueZero lookup, negative-zero canonicalization, callback validation and ordering, mutation overwrite semantics, and built-in metadata. Ports ten upstream test262 cases.
- runtime/hosting: remove DLR participation from `JsObject`; C# `dynamic` access remains available through hosting proxies, including object-typed contract returns.
- runtime: implement global `decodeURI`, including strict UTF-8 percent decoding, malformed-escape `URIError`s, and reserved-character escape preservation. Ports ten upstream test262 cases.
- runtime: implement global `encodeURI`, including covered UTF-8 percent encoding, reserved-character preservation, and malformed-surrogate `URIError`s. Ports ten upstream test262 cases.
- tests/test262: port fifty non-eval numeric-literal conformance cases, covering decimal integer, decimal-point, and exponent forms.
- tests/test262: port fifty non-eval ECMA-262 conformance cases across tail-position call semantics, fixed-length SharedArrayBuffer construction and prototype behavior, and Atomics validation/error paths. Proper tail-call optimization and multi-agent shared-memory semantics remain unsupported.
- perf/runtime: store initialized prototype state directly in `JsObject` while retaining weak-table fallback storage for delegates, CLR types, and other targets. Prototype-bearing ordinary objects now allocate 48 B instead of 94 B, and Arrays allocate 80 B instead of 126 B. Hosted `array-stress`, `constructed-object`, and `dromaeo-object-array-modern` runs reduced allocation by 18.92%, 0.38%, and 21.13% respectively; a four-pair `plain-object` rerun reduced median allocation by 0.38% and median execution time by 1.81%, confirming no repeatable execution regression.

## v0.11.36 - 2026-07-23

- runtime: implement covered `GetSubstitution` replacement-template semantics for `String.prototype.replace` and `replaceAll`, including special replacement tokens, indexed captures, protocol dispatch, and coercion ordering. Ports fifty upstream test262 cases; named-capture `$<name>` substitutions remain unsupported.
- runtime: implement the documented `TrimString` abstract operation through shared ECMAScript trimming helpers, complete `String.prototype.trimEnd` coverage, and correct Number-to-String decimal formatting at the `1e-6` threshold. Ports fifty upstream test262 cases.
- runtime: complete covered `String.prototype.repeat`, `trimStart`, and `trimEnd` behavior, including abrupt count coercion and distinct trim-alias metadata. Ports fifty upstream test262 cases.
- runtime: complete covered `String.prototype.substring` behavior and constructed String wrapper `length` semantics, including abrupt receiver and argument coercion. Ports fifty upstream test262 cases across `substring` and `slice`.
- runtime: complete covered String indexing behavior for `String.prototype.indexOf`, `charAt`, `charCodeAt`, and `at`, including search-string coercion, Symbol rejection, and invalid object numeric coercion. Ports fifty upstream test262 cases.
- runtime: complete covered `String.prototype.includes` and `String.prototype.lastIndexOf` behavior for dynamic search-string conversion, RegExp and Symbol handling, position coercion, zero-argument `undefined` coercion, and bounded ordinal searches. Ports forty upstream test262 cases.
- runtime: complete covered `String.prototype.startsWith` and `String.prototype.endsWith` behavior for RegExp rejection, `Symbol.match` lookup, Symbol rejection, `ToIntegerOrInfinity` position coercion, and zero-argument `undefined` coercion. Ports forty upstream test262 cases.
- runtime: add `String.prototype.toLocaleLowerCase` and `String.prototype.toLocaleUpperCase` using host-current-culture casing, with standard String receiver validation and built-in metadata. Ports forty upstream test262 cases; locale-list validation and exact ECMAScript locale-specific Unicode casing remain limited.
- runtime: complete covered `Array.prototype.findLast` and `findLastIndex` behavior for generic receivers, callback invocation, built-in metadata, and safe-integer lengths. Ports twenty upstream test262 cases.
- runtime: complete covered `String.prototype.padStart` and `String.prototype.padEnd` behavior, including Symbol fill-string rejection. Ports twenty upstream test262 cases for padding behavior and built-in metadata.
- runtime: add standards-compatible `Map.groupBy` and complete covered `Object.groupBy` behavior for null-prototype results, iterator closing, property-key coercion, and built-in metadata. Ports twenty upstream test262 cases.
- runtime: add standards-compatible `RegExp.escape` for primitive strings, including leading alphanumeric, syntax, solidus, control, whitespace, and surrogate escaping. Ports ten upstream test262 cases.
- runtime: add standards-compatible Map/Set iterator prototypes and `Symbol.toStringTag` metadata for Map, Set, WeakMap, and WeakSet. Ports ten upstream test262 cases covering descriptors and `Object.prototype.toString` behavior.
- runtime: add `String.prototype.normalize` with NFC defaulting, all four ECMA-262 normalization forms, form coercion, Symbol rejection, and invalid-form `RangeError`s. Ports ten upstream test262 cases.
- runtime: add `String.prototype.concat` with generic receiver coercion and ordered argument conversion. Ports ten upstream test262 cases for built-in metadata, invalid receivers, and primitive arguments.
- runtime: add standards-compatible `Uint8Array.fromHex` and `Uint8Array.prototype.toHex`, including strict input validation, lowercase hexadecimal output, non-constructible built-in metadata, property descriptors, and typed receiver validation. Ports ten test262 cases for hexadecimal Uint8Array conversion.

## v0.11.35 - 2026-07-21

- perf/compiler: elide block lexical-environment allocations when every binding is stored in an IL local, while retaining runtime scope instances for captured bindings and block-level functions.

## v0.11.34 - 2026-07-21

- perf/compiler: preserve proven generated-class receiver types through `RequireObjectCoercible<T>`, including single-definition locals initialized by `new`, eliminating redundant boxing, casts, and guarded dynamic-call fallbacks while retaining object fallback for reassigned bindings.
- perf/compiler: infer class instance field CLR types from stable constructor and method parameter bindings, allowing assignments such as `this.sieveSize = sieveSize` to retain unboxed `double` storage.

## v0.11.33 - 2026-07-20

- perf/compiler: infer stable primitive class-constructor parameters from closed-world direct `new ClassName(...)` call sites. Parameter inference can now retain safe leading identifier parameters when a callable has later defaulted parameters, allowing numeric evidence to propagate through `main` and `runSieveBatch` into the `PrimeSieve` constructor.
- compiler: replace the manually repeated type-inference sequence with convergence-driven fixed-point iteration across variables, definite initialization, class fields, callable parameters/returns, and object-literal shapes. Long dependency chains now infer to completion without a pass-count limit, while repeated-state detection prevents non-converging cycles.
- perf/compiler: keep eligible object literals specialized when passed to closed-world callables with simple object-destructuring parameters, and infer stable primitive CLR types for extracted bindings when every call site agrees on the corresponding member type.

## v0.11.32 - 2026-07-20
- perf/compiler/runtime: keep packed dense numeric Arrays in unboxed `double` storage and transition once to generic object storage for mixed values, holes, or descriptor semantics. Numeric literals now populate typed storage directly, predictable lengths use bounded capacity hints without materializing holes, and guarded numeric reads/writes avoid result, index, and discarded-assignment boxing while preserving prototype, descriptor, sparse, integrity, and typed-array coercion behavior. Hosted comparisons reduced allocation by 11.07% for `audio-beat-detection`, 11.54% for `audio-fft`, and 10.64% for `array-stress`, while execution improved 7.95%, 15.07%, and 9.36% respectively. Both cube scenarios ran 4-7% faster with allocation effectively unchanged (+0.17-0.19%). (#1320, #1321, #1323, #1535)
- perf/runtime: replace per-shape `FrozenDictionary` slot storage with canonical ordered property-name arrays, using allocation-free linear lookup through two properties and promoting to an ordinal dictionary above that hosted-measured crossover. Ordered-name enumeration no longer allocates or reconstructs slot order, uncached leaves do not retain intermediate shapes, and deletion compacts/demotes the representation. Hosted shape microbenchmarks reduced construction allocation from 536 B to 112 B at one property, 1,016 B to 192 B at two, 2,264 B to 1,088 B at four, and 27,304 B to 9,592 B at sixteen; enumeration fell from 32-152 B to 0 B. `dromaeo-object-array` improved 2.16% with allocation effectively unchanged, while `dromaeo-object-regexp` allocation fell by 817,659 B/op (-0.548%) with timing effectively flat (+0.21%); `ai-astar` allocation was unchanged with a +0.82% timing difference. (#1533, #1534)
- perf/runtime: capture ordered shape names once per `GetOwnProperties` and dictionary enumeration, avoiding repeated per-property reconstruction while preserving mutation-safe snapshots. Public value snapshots and property deletion also avoid LINQ iterator allocations. (#1534)
- perf/runtime: lazily allocate `JsShape` transition dictionaries so leaf shapes and uncached transitions avoid an empty dictionary allocation while cached property sequences still reuse live child shapes. (#1531)

## v0.11.31 - 2026-07-19

- perf/runtime: restore geometric growth for dense Array backing storage instead of reallocating `Object[]` to the exact next size on every sequential indexed write. Focused allocation coverage now guards 1,024 writes below 512 KB versus 4,253,216 bytes before the fix while preserving holes, sparse jumps, truncation, descriptors, prototypes, and integrity constraints. Hosted comparisons reduced `audio-beat-detection` allocation from 14,205,274,808 to 1,568,118,488 bytes/op (-88.96%) and execution time from 6.491 s to 4.715 s (-27.36%); `audio-fft` allocation fell from 14,006,722,200 to 1,387,380,800 bytes/op (-90.09%) and time from 5.908 s to 4.059 s (-31.30%). Two `array-stress` comparisons kept allocation effectively unchanged (+124 and +215 bytes/op), with timing differences narrowing from +5.39% to +1.57% on rerun. (#1535)
- perf/runtime: store `JsPropertyDescriptor` as a value type so descriptor snapshots and synthesized descriptors no longer allocate a separate descriptor object. Descriptor reads return independent copies while snapshot publication, accessor identity, and runtime-local overrides preserve existing semantics. Field ordering keeps the descriptor at 32 bytes on 64-bit runtimes. Repeated hosted comparisons found no repeatable execution-time regression: `ai-astar` consistently allocated 4,361,400 fewer bytes/op (-0.35%), `array-stress` allocated about 5.8 KB more/op (+0.35%), and `audio-beat-detection` allocated 1,008,000 fewer bytes/op (-0.007%). Compact-layout reruns produced the same allocation results as the original 40-byte struct layout.

## v0.11.30 - 2026-07-18

- perf/runtime: separate exotic-object value reads from descriptor introspection. Array `length`, dense indices, and named values now use backing storage without synthesizing `JsPropertyDescriptor` instances, while stored accessors, data overrides, tombstones, and descriptor APIs retain their existing semantics. A same-runner `ai-astar` comparison reduced mean execution time from 11.663 s to 8.119 s (30.4%) and allocation from 3326.39 MB to 1172.04 MB (64.8%). (#1523)
- runtime: centralize `JsObject` own-property reads behind the virtual `TryGetBoxedValue` contract. Descriptor/accessor handling, delete tombstones, lazy class methods, and exotic subclass dispatch now stay within `JsObject`, while `Object.GetProperty` retains proxy, primitive, and prototype traversal. This behavior-preserving refactor prepares per-instance read optimizations without intentionally changing performance. (#1522)

## v0.11.29 - 2026-07-17

- ci/benchmarks: run the BenchmarkDotNet suite on three parallel hosted runners, independently executing `KrackenExecutionBenchmarks`, `DromaeoExecutionBenchmarks`, and `JavaScriptRuntimeBenchmarks`.

## v0.11.28 - 2026-07-17

- runtime: complete the `Array : JsObject` migration. `Array.prototype`, its runtime-local overlay, and `Array.prototype[Symbol.unscopables]` now use ordinary `JsObject` storage, removing the final runtime `ExpandoObject` representation while preserving prototype isolation, descriptors, subclass construction, compiler array intrinsics, reflection, Node inspection, JSON, and dense/sparse array semantics. Runtime architecture documentation now defines `JsObject` as the shared ordinary/exotic object substrate. Hosted comparisons measured precompiled `array-stress` execution 3.6% faster with 1.0% lower allocation and `dromaeo-object-array` execution 0.7% faster with 0.7% higher allocation. Compilation timing was 8.8% and 6.9% slower respectively despite no compiler/codegen changes; compiler allocation changed by less than 1%. (#1448, closes #1443)
- perf/compiler: specialize provably initialized, uncaptured top-level numeric `var` bindings into unboxed `double` locals. Module-loop arithmetic and comparisons now avoid repeated numeric coercion and boxing, while hoisted reads, incompatible writes, captures, uninitialized declarations, and any `globalThis` observation retain object storage. (#1511, parent #1322)
- runtime: consolidate generic `JsObject` get/set/has/delete/descriptor/own-key dispatch through virtual internal-operation hooks, removing obsolete parallel `Array` branches while retaining allocation-free numeric index paths. Own-key merging is centralized for ordinary and exotic objects, Array reflection/proxy/`for-in` behavior shares that path, and `Reflect.ownKeys` now exposes ordered string and symbol keys. (#1447, parent #1443)
- runtime: complete Array exotic index and `length` semantics. Canonical indices now preserve data/accessor descriptors through dense-to-sparse promotion, grow `length` through `2^32 - 2`, and keep `2^32 - 1` as an ordinary key. `ArraySetLength` now enforces UInt32 validation, non-writable length, highest-to-lowest truncation with partial failure at non-configurable elements, and strict/sloppy assignment behavior. Array writes and mutating methods honor prototypes, extensibility, sealing, and freezing, while `Reflect.defineProperty` returns `false` for rejected definitions. (#1446, parent #1443)
- runtime: make `Array` inherit `JsObject` and opt into the exotic internal-operation contract. Array instances now keep ordinary named and symbol properties in inherited shape/slot storage while canonical indices remain in dedicated element storage and `length` remains specialized. Descriptor, prototype, proxy, integrity, weak-map identity, sparse/hole behavior, derived-array construction, JSON, console inspection, and ordered own-key behavior continue to operate on the single array identity. Same-machine short-run microbenchmarks measured dense indexed reads at 11.547 us versus 13.417 us on `master`, with 0 B allocated in both cases; construction measured 5.343 us versus 5.642 us, with the inherited object state adding 24 B per 256-element array (2,218 B versus 2,194 B). (#1445, parent #1443)
- runtime: add an explicit, opt-in internal object-operation contract for exotic `JsObject` subclasses, covering own descriptors, values, definitions, writes, deletion, and complete ordered keys while preserving direct hot paths for ordinary/generated objects. Descriptor-store reads retain their shared no-clone contract, canonical array-index parsing is centralized, and focused ordinary-object read/write benchmarks plus an exotic-storage test double prepare the runtime for the phased `Array : JsObject` migration. (#1444, parent #1443)
- modules: add the Node `util/types` / `node:util/types` subpath as an alias of `util.types`, including Undici-required `isUint8Array` and `isArrayBuffer` predicates for Fetch byte validation and WebSocket ArrayBuffer handling. (#1496)
- perf/benchmarks: add Jint and YantraJS execution measurements to the Kraken 1.1 `ai-astar` suite. The data and test scripts load during benchmark setup, so each runtime measures only the prepared `runTest()` invocation alongside the existing jroc and Okojo cases.
- perf/benchmarks: add Kraken 1.1 audio beat-detection and FFT scenarios, using a shared callback-registration harness so each engine measures the registered workload alone. Kraken runs now honor `--scenario`, including branch-comparison workflow dispatches.

## v0.11.27 - 2026-07-16

- modules: add the Node `timers` / `node:timers` module with `setTimeout` and `clearTimeout` exports. One-shot timeout handles now support Node-compatible `refresh()` rescheduling, enabling Undici's snapshot-recorder auto-flush path. (#1495)
- modules: add Node-compatible `buffer` / `node:buffer` module resolution. The module exports the existing `Buffer` constructor plus `isUtf8` and `resolveObjectURL`, enabling Undici's llhttp WASM decoding, SOCKS5 binary protocol handling, and WebSocket UTF-8 validation paths. Buffer views now expose `buffer`, `byteOffset`, and `byteLength` metadata. (#1487)
- modules: add the Node `console` / `node:console` module with a constructible `Console` export that routes `log`, `warn`, `error`, and `table` output to JROC writable streams. This covers Undici's pending-interceptor table formatter. (#1490)
- modules: support Node-compatible CommonJS `require()` of JSON modules, including explicit and extensionless `.json` paths plus package `main` entries. JSON source is validated at compile time and initialized through `JSON.parse` so ordinary JSON object semantics and CommonJS module caching are retained. (#1486)
- compiler/runtime: support lexical `super` property access and constructor calls from nested arrow functions, including derived-constructor `this` initialization and repeated-`super()` errors. Ports four upstream test262 scenarios for lexical `super` in arrows. (#1498)
- perf/compiler: specialize proven numeric function-local `var` bindings and loop induction variables into unboxed `double` locals after a flow-sensitive initialization/write proof. Hoisted reads, conditional and optional writes, mixed types, captures, shadowing, destructuring, and abrupt loop control retain object storage. Legacy `dromaeo-3d-cube` generated IL now has 44 fewer double boxes, 38 fewer `TypeUtilities.ToNumber` calls, and 4 fewer dynamic `Operators.*` calls; a same-runner comparison improved precompiled execution from 12.151 ms to 11.593 ms (-4.6%) and runtime allocation from 5,137.69 KB to 4,850.26 KB (-5.6%). Compile time changed from 79.525 ms to 75.792 ms (-4.7%) while compiler allocation increased from 12,596.37 KB to 13,060.09 KB (+3.7%). The modern lexical-declaration control remained allocation-neutral; its timing varied +3.7% in this run. (#1476, parent #1322)

## v0.11.26 - 2026-07-14

- perf/compiler: replace allocating LIR temp-use iterator traversal with a struct-visitor API across local allocation, stackification, normalization, branch analysis, and IL emission. A warmed seven-sample `dromaeo-3d-cube` compiler measurement reduced median allocated bytes from 84.06 MB to 16.16 MB (-80.8%). (#1481)

## v0.11.25 - 2026-07-14

- perf/benchmarks: add YantraJS to the standard BenchmarkDotNet cross-runtime suite. YantraJS evaluates each scenario in a fresh `JSContext`, so its reported result covers the same cold runtime creation and source evaluation path as the existing Jint, Okojo, ClearScript, and `jroc (compile+execute)` comparisons.

## v0.11.24 - 2026-07-13




## v0.11.23 - 2026-07-13

- perf/compiler: elide runtime lexical-environment creation for empty ordinary and `switch` block scopes while retaining scope instances for blocks with direct bindings. This removes unnecessary per-execution allocations from hot control-flow bodies such as Kraken `ai-astar`'s `findGraphNode` loop and conditional blocks. A same-runner `ai-astar` comparison improved jroc execution from 8.752 s to 8.007 s (-8.5%), while measured allocation remained effectively unchanged (2,242.94 MB to 2,246.64 MB).

## v0.11.22 - 2026-07-13

- runtime: complete the ordinary-object `ExpandoObject` migration (issue #1456, parent #1426). Core dispatch now recognizes only `JsObject` as the runtime-owned ordinary representation; compiler metadata, import metadata, proxy revocation records, bound class constructors, runtime descriptor records, test262 host records, and test helpers no longer construct or rely on `ExpandoObject`. External CLR dictionaries remain host objects. The only remaining runtime `ExpandoObject` uses are Array exotic-prototype storage, explicitly tracked by #1443; DLR isolation from core `JsObject` remains tracked by #1461.
  - Two full phased `dromaeo-3d-cube` BenchmarkDotNet runs on this machine measured precompiled execution at 60.421 ms before and 38.204 ms after (-36.8%), with allocation effectively unchanged (5,143 KB to 5,149 KB). Compile time improved from 700.412 ms to 600.509 ms for the legacy scenario, while the modern scenario varied in the opposite direction (591.132 ms to 660.353 ms), so no general compile-time claim is made.
- runtime: migrate process version/environment snapshots, synchronous child-process result records, and network address records from `ExpandoObject` to `JsObject` (issue #1455, parent #1426). Process environment snapshots use uncached shape transitions so host-controlled environment variable names are neither globally interned nor retained by shared shape caches; child-process and network option reads now use the shared property API, preserving accessor-backed options.
- runtime: migrate lower-coupling Node.js path, query-string, util, timers/promises, and filesystem ordinary result/helper objects from `ExpandoObject` to `JsObject` (issue #1454, parent #1426). Path and query-string result ordering, `util.types` and synthesized inheritance prototypes, `fs.constants`, promise-based file-handle read/write records, and `fs`/timer option reads retain their existing Node-visible behavior through shared property APIs. Higher-risk process, child-process, network, stream, and IPC objects remain deferred.
- runtime: migrate CommonJS default `module.exports` plus ESM dynamic-import namespace, primitive-namespace, and namespace-cache descriptor records from `ExpandoObject` to `JsObject` (issue #1453, parent #1426). CommonJS export aliasing/replacement and circular-require identity, ESM accessor-backed live bindings, namespace cache identity (including non-extensible exports), and hosted `JsEngine.LoadModule` export resolution remain preserved.
- runtime: migrate the per-realm global object and the shared `String`, string-iterator, `RegExp`, `Map`, and `Set` intrinsic prototypes from `ExpandoObject` to `JsObject` (issue #1452, parent #1426). Constructor/prototype identity cycles, intrinsic descriptors, prototype hierarchies, symbol properties, and runtime-store mutation isolation are preserved. `JsObject` now supplies DynamicObject member access and complete dictionary collection copy/removal behavior so the global-object migration retains its existing hosted DLR and collection surface. Array prototype representation remains unchanged under #1443.
- runtime: migrate built-in-created ordinary result/helper records to `JsObject` (issue #1451, parent #1426). `JSON.parse` now creates parsed objects and reviver root holders as ordinary `JsObject` instances with descriptor-free shape slots; reviver traversal preserves child-holder `this`, deletion, replacement, and property-order semantics. RegExp exec/String match/matchAll results now expose null-prototype `JsObject` records for named `groups` and `indices.groups`, preserve source-order keys and present-`undefined` unmatched captures, and create `groups`, `index`, `input`, and `indices` as default data properties without invoking inherited setters. Unmatched entries in the indices array are now JavaScript `undefined` rather than `null`.
  - `IteratorResultObject` already avoided `ExpandoObject`, so iterator methods continue returning it directly; the earlier POCO-to-`JsObject` conversion and its extra allocation were removed. Map/Set iterator records likewise required no representation migration. Remaining `ExpandoObject` sites in these files are excluded global prototypes or `import.meta` module state, not short-lived ordinary result/helper records.
  - Correct `Object.getOwnPropertyDescriptor` result key order to `value`/`writable`/`enumerable`/`configurable` (or `get`/`set` first), and include enumerable descriptor-backed custom Array properties in `for-in`, as required by RegExp result metadata.
  - Short-run precompiled `dromaeo-object-regexp` measurements found no material allocation change versus `master` (within 0.5% across the legacy and modern scenarios) and no execution-time regression; timing results were favorable but too variable for a stronger performance claim.
- perf/runtime: normalize core ordinary-object dispatch around direct `JsObject`-first backing operations in `ObjectRuntime`, isolating transitional `ExpandoObject` compatibility across property reads/writes/deletes, descriptors, ordered keys, prototype checks, `for-in`, spread, iterator close, `in`, and proxy fallback. Deleted intrinsic properties now remain masked consistently even when their compatibility backing slot is retained. Adds representation-parity regressions and a plain-object read benchmark; local precompiled execution improved from 20.32 ms to 19.85 ms for literals and from 38.36 ms to 35.05 ms for constructed objects, with effectively unchanged allocations. (#1450, parent #1426)
- perf/runtime: ordinary receivers allocated by `new Fn()` and the shared ordinary `Function.prototype` / restricted-function prototype objects now use shape-backed `JsObject` storage instead of `ExpandoObject`. Constructor assignments therefore use the descriptor-free own-read path while preserving prototype lookup, bound/dynamic constructors, constructor return overrides, restricted `caller` / `arguments` thrower identity, and mixed-runtime `ExpandoObject` compatibility. A constructed-object benchmark (1,000 instances, 100 repeated read passes) improved precompiled execution from 38.6 ms to 25.8 ms (~33%); current `JsObject` setup/storage increased allocations from 6.95 MB to 11.51 MB, leaving allocation reduction for the core-dispatch/storage follow-up (#1450). (#1449, parent #1426)

## v0.11.21 - 2026-07-11

- compiler/analysis+codegen: object literal inference phase 6 (issue #1434, parent #1428). Specialized object-literal shapes now propagate across call boundaries: a literal passed into a closed-world callable lets the receiving parameter reuse the generated specialized type, so member reads and same-type member writes/updates on the parameter (e.g. `a.b` in `function c(o){console.log(o.b);} c(a);`) lower through the inferred-member field/accessor path instead of dynamic `ObjectRuntime.GetItem`/`SetItem`. Propagation is a coupled, monotone fixed point with cascading invalidation and no iteration cap, so arbitrarily long multi-hop chains and mutual recursion converge deterministically; structurally identical literals canonicalize onto one shared generated CLR type (the structural signature is normalized by member name, so reordered same-shape literals join) and can join at a parameter. A same-type parameter member write is early-bound through the generated setter; conflicting-type writes, method calls through the parameter, conflicting shapes/member types, spread or missing arguments, escaping/aliased callables, and any other unsafe callee use (returns, stores, aliasing, computed/`delete`, unknown calls) conservatively fall back to the generic path.
- compiler/validation+docs: object literal inference phase 5 (issue #1433, parent #1428). Adds compatibility parity coverage for enumeration order, `Object.keys/values/entries`, integer-key ordering, `JSON.stringify`, descriptor-observing APIs (`getOwnPropertyDescriptor`/`defineProperty`), `delete`/`freeze`/`seal`/`in` fallback behavior, and closure-capture/aliasing scenarios (closure capture keeps early binding; aliasing and escapes fall back with identical behavior). Documents the feature, eligibility rules, and remaining conservative exclusions in `docs/compiler/ObjectLiteralTypeInference.md`. Measured locally: literal-heavy read loops ~5× faster with ~44% fewer allocations versus the dynamic path (mirror elision for fully early-bound shapes tracked by #1439).
- compiler/codegen: early-bound object-literal property access (issue #1432, parent #1428). Property reads and writes on eligible object-literal bindings now compile to direct `callvirt` calls on the generated type's typed accessors (`get_<name>`/`set_<name>`) instead of dynamic `ObjectRuntime.GetItem`/`SetItem`, covering plain reads, simple assignments, compound assignments, `??=`, and `++`/`--` update expressions; the accessor setters keep the `JsObject` mirror in sync, so any remaining dynamic path stays correct. Shape analysis now also disqualifies literals whose members are used as destructuring or `for-in`/`for-of` assignment targets so those writes never bypass the typed backing fields.
- compiler/codegen: emit specialized construction for eligible object literals (issue #1431, parent #1428). The LIR lowering now creates generated object-literal instances directly, populates typed CLR fields, and mirrors those values back into `JsObject` storage so existing property reads, descriptors, and enumeration behavior remain compatible; ineligible literals continue to use the existing `CreateObjectLiteral()` path.
- compiler/metadata: add object literal type-generation groundwork (issue #1430, parent #1428). Eligible `ObjectLiteralShapeInfo` instances now get deterministic generated CLR helper TypeDefs nested inside their module type under an `ObjectLiterals` container type (a sibling of `Scope`), with public fields registered in `VariableRegistry` for later construction/direct-access phases; `JsObject` is unsealed so generated literal types can derive from it while preserving dictionary, descriptor, enumeration, and JSON behavior through base-storage mirroring.
- compiler/analysis: add object literal shape eligibility analysis (issue #1429, parent #1428). `SymbolTableBuilder` now records an `ObjectLiteralShapeInfo` on bindings declared with object literal initializers, conservatively proving whether every use of the binding is safe for future early-bound, strongly-typed CLR member access (any escape, reassignment, `delete`, computed access, spread, enumeration, export, or unresolvable member operation disqualifies). Analysis only; no codegen consumes the result yet.
- compiler/fix: `AstWalker` now traverses into `SpreadElement` arguments (previously identifiers inside `...expr` in object/array literals and call arguments were invisible to AST analyses).

## v0.11.20 - 2026-07-10

- perf/runtime: skip the descriptor-store probe (`ConditionalWeakTable` lookup) entirely for plain object literal reads; `JsObject` now tracks a sticky `HasNonDataDescriptors` flag (set by accessors, `delete` tombstones, non-default `defineProperty` attributes, `seal`/`freeze`, intrinsic descriptors, and class-prototype mirror writes), and while it is clear `Object.GetProperty` answers own reads directly from the object's shape/slot dictionary. Object-literal property read loops run ~32% faster locally (10.9s → 7.4s microbenchmark). (#1418 follow-up)

## v0.11.19 - 2026-07-10

- perf/runtime: add fast property lookup dispatch to `Object.GetProperty`; plain JS objects (`JsObject` literals and function-constructed `ExpandoObject` instances) now resolve own reads with a single unified descriptor-store probe (`PropertyDescriptorStore.GetOwnLookup` answering deleted/descriptor/none at once) before the full dispatch ladder, and `TryGetOwnPropertyValue`/`TryGetFastDictionaryOwnValue` use the same single probe instead of separate `IsDeleted` + `TryGetOwn` calls. Kraken `ai-astar` warmed execution drops ~23% (71.5s → 55.1s locally). (#1418)
- perf/runtime: make `PropertyDescriptorStore` reads lock-free; descriptor and override slots now publish immutable copy-on-write snapshots that hot read paths (`TryGetOwn`, `HasAny`, `TryGetOverride`, own-key enumeration) access via a volatile read while writers serialize on a per-slot write lock, removing `Monitor.Enter_Slowpath` as the dominant remaining hotspot in the Kraken `ai-astar` execution trace. (#1417)

## v0.11.18 - 2026-07-09

- perf/runtime: stop cloning property descriptors on every property read (`PropertyDescriptorStore.TryGetOwn` intrinsic + runtime-store paths); descriptors are still cloned on write and by the few callers that mutate a read descriptor (`Object.seal`, `Object.freeze`, `SetProperty` accessor/data update). Cuts Kraken `ai-astar` execution time roughly in half (136s → 69s locally). (#1415)
- perf/compiler: replace repeated O(N) LIR instruction scans with cached def-instruction/use lookups in `LIRToILCompiler` (`TryFindDefInstruction`, `HasAnyUses`) and build the def map once per method in `TempLocalAllocator`; compiling the Kraken `ai-astar` scenario (50k-line data literal) drops from ~65s to ~9.5s locally. (#1415)

## v0.11.17 - 2026-07-09




## v0.11.16 - 2026-07-08

- runtime/hosting/tests: fix ES module named exports (e.g. `export function runTest() {}`) resolving to `null` through the hosting exports layer (`JsEngine.LoadModule` dynamic/typed proxies); `ExportMemberResolver` now reads exports through the runtime property path so ESM export getters are evaluated instead of returning the raw backing slot.
- compiler/tests: fix `InvalidProgramException` when a deeply nested array/object literal is stored into a scope field (e.g. Kraken ai-astar's top-level `var g1 = [[{...}]]` data table); the maxstack estimator now accounts for the receiver slot(s) pushed by scope/parameter/user-class field stores before the inlined value is constructed.
- runtime/tests: pass RegExp capture arguments to `String.prototype.replace` callback replacers, fixing captured replacement callbacks such as Dromaeo's regexp benchmark `capture.toUpperCase()` path.
- perf/benchmarks: report benchmark failures with the underlying exception details (root-cause `TypeError` etc.) in the final stdout summary, emit GitHub Actions error annotations, and stop printing "Benchmark execution complete!" after failed runs, so CI failures like the dromaeo-object-regexp crash are diagnosable without scanning the full log.

## v0.11.15 - 2026-07-08

- compiler/tests: stop early-binding arbitrary method names on typed `JavaScriptRuntime.Array` and `JavaScriptRuntime.Console` receivers; unknown members like custom `Array.prototype.removeGraphNode(...)` now stay on the normal JS member-dispatch path instead of crashing compilation.
- perf/benchmarks: drain pending collectible in-memory load-context unloads between `jroc (compile+execute)` BenchmarkDotNet iterations so the published-package regexp scenarios stop failing mid-run; benchmark adapter failures now also preserve the full exception text for diagnosis.

## v0.11.14 - 2026-07-07

- docs/ecma262: reclassify ECMA-262 Section 8.6 Miscellaneous to `Supported with Limitations`, documenting the current function-instantiation, binding-initialization, iterator-binding, assignment-target, and property-name evaluation coverage and rolling Section 8 up to `Supported with Limitations`.
- docs/ecma262: reclassify ECMA-262 Sections 8.2 Scope Analysis and 8.4 Function Name Inference to `Supported with Limitations`, documenting the current scope-building, hoisting, lexical-environment, and observable SetFunctionName / NamedEvaluation coverage against existing compiler/runtime behavior and focused evidence.
- docs/ecma262: reclassify ECMA-262 Section 8.1 Runtime Semantics: Evaluation to `Supported with Limitations`, documenting the current HIR/LIR/IL evaluation pipeline coverage across expressions, control flow, generators, async evaluation, and evaluation-order semantics while keeping general `eval` unsupported by design.
- docs/ecma262: reclassify ECMA-262 Section 7.4 Operations on Iterator Objects to `Supported with Limitations`, documenting the current sync/async iterator acquisition, step/value, close-on-abrupt-completion, helper cleanup, and iterator-to-list style materialization coverage against existing runtime behavior and focused evidence.
- docs/ecma262: reclassify ECMA-262 Section 7.3 Operations on Objects to `Supported with Limitations`, documenting the current integrity-level, apply/construct argument normalization, species accessor, private method/accessor, grouping, and class-field own-property coverage against existing runtime behavior and targeted evidence.
- docs/ecma262: reclassify ECMA-262 Section 7.2 Testing and Comparison Operations to `Supported with Limitations`, documenting the current `RequireObjectCoercible`, `IsExtensible`, `isWellFormed`, identity, and comparison coverage against existing runtime behavior and targeted evidence.
- runtime/tests/docs/test262: reclassify ECMA-262 Section 7.1 Type Conversion to `Supported with Limitations`, add shared `ToInt8` / `ToInt16` / `ToUint8` / `ToUint16` / `ToUint8Clamp` runtime helpers, implement `Uint8ClampedArray`, port new `for..of` test262 coverage for `Uint8ClampedArray`, and refresh the Section 7.1 support notes.
- docs/ecma262: reclassify Section 6.2 ECMAScript Specification Types so every clause/subclause is now tracked as `Supported with Limitations` or `N/A (informational)`, documenting environment records, abstract closures, data blocks, and class static block records against current implementation evidence and rolling Section 6 up to `Supported with Limitations`.
- runtime/tests/docs/test262: raise the Section 6.1.7 object-model coverage floor by fixing strict `NaN` equality for boxed doubles, preserving NaN across repeated ordinary-property updates, and enforcing the newly ported Proxy `[[GetOwnProperty]]` forwarding/invariant cases; refresh the Section 6.1 docs and roll-ups.
- runtime/tests/docs/test262: expand ECMA-262 Section 21.2 BigInt coverage with newly ported prototype, prototype-method, branding, and wrapper-object test262 cases; add the covered `BigInt.prototype` surface (`toString`, `toLocaleString`, `valueOf`, `@@toStringTag`, and wrapper integration) and refresh the Section 21.2 support docs.
- runtime/tests/docs/test262: expand ECMA-262 Section 21.3 Math coverage with new test262 ports across the previously untracked Math intrinsics, add ES2025 `Math.f16round` / `Math.sumPrecise` callable surface, fix `Math.pow(..., NaN)`, preserve signed zero in `Math.expm1` / `Math.log1p`, correct `ToUint32`-driven `Math.clz32` behavior for large negative inputs, and refresh the Section 21.3 support docs.

## v0.11.13 - 2026-07-07

- perf/compiler: infer stable parameter CLR types from statically-resolved constructor calls (`new Identifier(...)`) and from numeric/boolean/typeof unary arguments (e.g. `-CubeSize`), so constructors like `CreateP(X, Y, Z)` in dromaeo-3d-cube compile with typed float64 parameters; also fixed AST walker traversal to descend into `new` expression callees and arguments so escaped function references in constructor arguments are detected (fixes #1334).
- perf/compiler: extend stable CLR type inference to block scopes at module top level (for-loop head scopes and block statements), so top-level `let`/`const` loop variables like `x`/`y` in `stopwatch-modern.js` compile to unboxed float64 locals instead of boxed objects.
- tests/docs/test262: expand ECMA-262 Section 21.1 Number coverage with newly ported constructor, constructor-property, prototype, prototype-method, and instance-shape test262 cases; implement the covered Number prototype method surface and refresh the Section 21.1 support docs.

## v0.11.12 - 2026-07-06

- perf/runtime: cut jroc-execute allocations for array/property hot paths (dromaeo-3d-cube: ~12.9 MB → ~4.9 MB per op, ~40% faster steady-state): allocation-free `PropertyDescriptorStore.HasAny`, cached small-integer number-to-string conversions, numeric fast path in `ObjectRuntime.GetItem(object, object)`, lazy index-key materialization in the `Array` double indexer, and allocation-free prototype-chain cycle detection in property stores.
- test262: migrated `tests/Jroc.Test262.Tests` execution fixtures to the shared in-memory assert harness, removed copied per-fixture assert/helper blocks across the suite, and restored fixture files toward their upstream `test262` sources.

## v0.11.11 - 2026-07-05

- perf/compiler/tests: support partial stable parameter type inference so unknown or conflicting evidence disables only the affected parameter instead of the whole callable, allowing Dromaeo 3D cube helpers like `Translate(M, Dx, Dy, Dz)` and downstream `MMulti(...)` calls to keep stable array parameter signatures.
- runtime/tests/docs/nodejs: add `fs.unlinkSync(path)` support so compiled tooling like `scripts/release.js` can delete temporary `pr-body.md` / `release-notes.md` artifacts after `gh pr create` and `gh release create`; cover the release-style cleanup flow with focused Node `fs` execution/generator tests and document the new API in the Node module docs.

## v0.11.10 - 2026-07-05

- perf/compiler/tests: restore direct `JavaScriptRuntime.Array` call lowering for proven array receivers in hot paths, including `push`, `pop`, `shift`, `unshift`, `slice`, and `splice`; limit `with`-binding fallback emission to callables created inside `with` bodies so unrelated scope-field reads keep their concrete receiver types.
- runtime/tests/docs/test262: expand ECMA-262 Section 21.4 Date coverage with newly ported test262 cases, implement the covered Date constructor/prototype/static surface, move Date intrinsic descriptor setup into `Date`, normalize local timezone edge cases, and refresh the Section 21.4 support docs.

## v0.11.9 - 2026-07-04

- runtime/tests/docs/nodejs: add minimal `SharedArrayBuffer` and `Atomics.wait(...)` global support so the compiled `scripts/release.js` canary can execute unchanged; cover the canary path with focused typed-array execution/generator tests and document the intentionally partial global support.
- compiler/tests/docs/test262: support named class expression lexical bindings so heritage-created closures and class methods observe the immutable internal class name while same-named outer bindings remain unchanged.
- compiler/runtime/tests/test262: fix the newly ported language test262 cases by aligning strict/bound `this`, destructuring default function-name inference, class field data-property descriptors, computed/private class element handling, derived constructor primitive returns, and generator/async-generator parameter initialization timing.
- compiler/tests/docs/test262: fix assignment-expression evaluation order for computed member targets, add explicit strict-mode prologues for the strict-only assignment ports that rely on read-only-property TypeErrors, and refresh the ECMA-262 assignment-operator coverage notes.
- runtime/tests/docs/test262: align `Array.prototype.at` with spec `ToIntegerOrInfinity` coercion and builtin callable metadata so object indexes coerce via `valueOf()`, `Symbol()` indexes throw `TypeError`, and the method exposes the expected `name` descriptor.
- compiler/tests/docs/test262: preserve strict bare-call `this` semantics by routing strict direct function calls through the normal function-value invocation path, fixing the newly split `language/function-code` strict nested function cases.

## v0.11.8 - 2026-07-02

- runtime/tooling/tests: fix Windows `child_process.execSync` shell execution to preserve quoted arguments when running through `cmd.exe`, add `child_process.execSync` quoted-command regression coverage, and add a `scripts/release.js` Node-only escape hatch (`--node-only` / `JROC_RELEASE_NODE_ONLY=1`) so releases can proceed even if compiled-script execution regresses.
- perf/benchmarks/tooling: add `scripts/runCubePhasedGuardrails.js` plus npm scripts (`perf:phased:cube*`) to run only the Dromaeo cube phased scenarios and report `jroc-execute` vs `jint-execute-prepared` vs `okojo-execute` time/allocation counters, with optional generated-IL smell counting for allocation/codegen guardrails; add phased benchmark `--scenario` filtering so script selection happens in benchmark setup instead of via BenchmarkDotNet `--filter`.
- perf/compiler/runtime: add numeric fast paths for `Math.abs`, `Math.ceil`, `Math.round`, `Math.sqrt`, `Math.sin`, and `Math.cos` when arguments are already unboxed doubles, plus safe `Math.PI` constant lowering (`Math.PI / 180` fold) when the global `Math` binding has not been written; preserve dynamic dispatch when `Math` is written/replaced.
- perf/compiler/tests: infer stable `JavaScriptRuntime.Array` parameter types for direct function and arrow callsites, including the Dromaeo cube `RotateX`/`RotateY`/`RotateZ` helpers, while keeping escaped callables on the object ABI.

## v0.11.7 - 2026-06-30

- perf/benchmarks: add Okojo execution-only coverage to phased BenchmarkDotNet runs with a dedicated `okojo-execute` counter.

## v0.11.6 - 2026-06-30

- compiler/runtime/tests/docs/nodejs: fix npm-run-all2 module-id compilation by materializing regular `for (let/const ...)` loop-head scopes for nested closures, resolving nested arrow callable IDs from loop-body scopes, and adding legacy `new Buffer(...)` constructor support required by transitive dependencies such as `memorystream`; update Buffer docs.
- runtime/tests/docs/nodejs: add `process.stdout` and `process.stderr` writable stream support (including `write(...)`) so CLI-style scripts can report errors through process stdio; add Node Process regressions and update process docs.

## v0.11.5 - 2026-06-29

- runtime/tests/docs/nodejs: add `child_process.execFileSync(file[, args][, options])` support — runs a file directly without a shell, returns stdout as a string, and throws a `ChildProcessError` (with `status`/`code`/`stdout`/`stderr` properties) on non-zero exit; update Node docs.
- runtime/tests/docs/nodejs: add `string_decoder` support with utf8/utf-8 decoding, `node:` prefix resolution, and a stream-style decoder test; update the node support docs/index for the new module.
- sdk/samples/ci: add `NpmRunAll2` sample — compiles `npm-run-all2` and its transitive dependencies into a .NET assembly via `Jroc.SDK`, then calls `createHeader` (task-header formatting) and a `filterTasks` glob helper from C#; add smoke-test steps to `windows-smoke.yml` and `linux-smoke.yml`.
- sdk/samples/ci: add `Picocolors` sample — compiles the `picocolors` npm package to a .NET assembly via `Jroc.SDK` and calls color/style functions from C#; add smoke-test steps to `windows-smoke.yml` and `linux-smoke.yml`.
- sdk/samples/ci: rename all samples to drop the `Hosting.` prefix (`Hosting.Basic` → `Basic`, `Hosting.Domino` → `Domino`, `Hosting.Picocolors` → `Picocolors`, `Hosting.Typed` → `Typed`); update CI workflows, test assertions, and docs.
- runtime/tests/docs/test262: implement `Array.prototype.some` using the existing array-like callback method pipeline, and port 10 failing `built-ins/Array/prototype/some` test262 cases covering primitive wrappers, built-in objects, and arguments-object receivers.

## v0.11.4 - 2026-06-29

- sdk/samples/tests/ci: flatten `samples/Hosting.Domino` by moving host assets out of the nested `host/` folder, update smoke/package validation paths, and derive module-id compile outputs using normalized module names (for example `@mixmark-io/domino` -> `mixmark-io.domino.dll`).
- tests/docs/test262: port 10 RegExp `regexp-v-flag` negative parse cases under `built-ins/RegExp/prototype/unicodeSets`, wiring them as compilation-failure tests so `$DONOTEVALUATE()` is never evaluated, and document the current UnicodeSets limitation.
- compiler/tests: keep stable no-scope zero-arg numeric function returns unboxed (including `NumericInference_ExponentiationLoop_NoBoxing`), threading callable return-type metadata through direct-call lowering and only boxing at object call boundaries.

## v0.11.3 - 2026-06-28

- runtime/tests/docs/test262: add `Map[Symbol.species]` and `Set[Symbol.species]` accessor support with spec-shaped getter metadata (`name`/`length` + configurable/non-enumerable descriptor), and port 5 new test262 cases under `built-ins/Map/Symbol.species` and `built-ins/Set/Symbol.species`.
- runtime/tests/docs/test262: add BigInt constructor static methods `BigInt.asIntN` / `BigInt.asUintN` (including global exposure and callable metadata), and port 10 new `built-ins/BigInt/asIntN` + `built-ins/BigInt/asUintN` test262 cases.

## v0.11.2 - 2026-06-27

- compiler/tests: reduce redundant object materialization when typed numeric temps flow into user-class method calls, trimming boxing in prime/class-method generator snapshots.

## v0.11.1 - 2026-06-27

- runtime/tests/docs/test262: implement `Array.prototype[Symbol.unscopables]` with the covered baseline plus `findLast`/`findLastIndex` and change-array-by-copy entries, mark `Array.prototype[Symbol.iterator]` as non-constructible, and port 5 new built-ins/Array prototype test262 cases.
- runtime/tests/docs/test262: align `String.prototype` legacy-object behavior and `String.prototype[Symbol.iterator]` callable metadata (`name` + non-constructibility), and port 5 new built-ins/String prototype test262 cases (`S15.5.4_A1`, `S15.5.4_A2`, `S15.5.4_A3`, `Symbol.iterator/name`, `Symbol.iterator/not-a-constructor`).

## v0.11.0 - 2026-06-26

- compiler/tests: extract a reusable compiled-assembly artifact for in-memory PE/PDB emission, keep file-backed output as a consumer of that artifact, and add regression coverage for artifact-only compilation without writing generated output files.
- compiler/tests: add a public `Jroc.Core` compile-to-memory API that creates a fresh compiler service provider per request, supports source-text or file-backed input, and returns `JrocCompiledAssemblyArtifact` with focused success/failure coverage.
- hosting/tests: add a collectible in-memory assembly loader for compiled artifacts, loading PE/PDB bytes through `AssemblyLoadContext.LoadFromStream(...)`, sharing the already-loaded runtime assembly, and covering deterministic unload boundaries.
- hosting/tests: add `CompileAndLoadModule(...)` in-memory hosting APIs for typed and dynamic exports, returning disposable module handles that own both the hosted runtime proxy and the collectible assembly-load boundary.
- hosting/tests: define the path-dependent in-memory hosting contract by keeping `Assembly.Location` empty, documenting that pure in-memory hosting never writes files implicitly, and covering the explicit `child_process.fork` configuration error when no launchable compiled assembly path is supplied.
- hosting/tests: expand in-memory coverage to include an `EmitPdb=true` compile-and-load path so the first-cut optional PDB behavior stays covered end-to-end.
- runtime/hosting/tests: unregister module require delegates during runtime shutdown so in-memory generated assemblies and full compile-and-load modules can release their collectible load contexts after disposal.
- runtime/tests: keep the Array prototype built-ins on an immutable singleton template while using per-thread prototype overrides for engine mutations, with regression coverage for parallel engine-thread isolation and serial in-memory descriptor isolation.
- docs/sdk: rename the user-facing Hosting documentation to SDK documentation, keep the API/tutorial structure, and add coverage for the `JrocCompile` MSBuild task plus the in-memory compile-and-run APIs.
- test262/tests: switch the built-ins Array test slice to in-memory compilation/execution, including a collectible load-context unload regression for representative Array fixtures.
- runtime/tests/docs/test262: fix Object/String/Date compatibility gaps for Object constructor prototype relationships, Date `getFullYear`/`getMonth`, String coercion of arrays and `-0`, and string `NaN` index reads; add 5 new built-ins/Object and built-ins/String test262 ports.

## v0.10.1 - 2026-06-23

- runtime/tests/docs/test262: implement `Array.prototype.at` method for accessing array elements by index with support for negative indices, and add 10 new non-`eval` test262 ports covering basic usage, negative indices, parameter coercion, descriptor validation, and error handling.
- runtime/tests/docs/test262: harden `Object.fromEntries` iterator-closing semantics so abrupt entry/key/value failures close iterators correctly without overwriting the original throw completion, and add 5 new non-`eval` Object.fromEntries iterator-edge test262 ports.
- runtime/tests/docs/test262: align `Object()` / `Object(null)` / `Object(undefined)` callable semantics with ordinary-object creation so the new built-ins/Object constructor ports inherit `Object.prototype` methods and match `new Object(...)`.
- runtime/tests/docs/test262: unskip the remaining non-`eval` global-object/value-property ports, mirroring top-level `var` bindings onto `globalThis` and enforcing strict assignment errors for `NaN`/`undefined`.
- runtime/tests/docs/test262: implement `Number.MAX_SAFE_INTEGER` and `Number.MIN_SAFE_INTEGER` constructor properties and unskip the new non-`eval` Number constructor/value-property ports (`S15.7.1.1_A1`, `MAX_SAFE_INTEGER`, `MIN_SAFE_INTEGER`).
- runtime/tests/docs/test262: align Math value-property descriptors by exposing constant data properties (`E`, `LN10`, `LN2`, `LOG10E`, `LOG2E`, `PI`, `SQRT1_2`, `SQRT2`) and add the new non-`eval` `prop-desc` ports for `E`, `LN10`, and `LN2`.
- runtime/tests/docs/test262: align non-writable `@@toStringTag` descriptors for Math/JSON/Reflect and add the new non-`eval` `Symbol.toStringTag` ports for those built-ins.

## v0.10.0 - 2026-06-21




## v0.9.32 - 2026-06-20

- runtime/tests/docs: add `Promise.try` support, including constructor-aware capability creation, callback invocation with forwarded arguments, and Promise resolve/reject wiring; enable the new non-`eval` test262 `Promise.try` metadata ports and refresh ECMA-262 Promise docs.
- runtime/tests/docs/test262: improve `JSON.stringify` support for string `space` gap formatting plus replacer/toJSON return-value serialization, enabling the newly ported non-`eval` JSON.stringify test262 cases and refreshing ECMA-262 JSON docs.

## v0.9.31 - 2026-06-20

- compiler/runtime/perf: reduce `dromaeo-object-string` execution allocations below Jint while keeping jroc faster by expanding direct string intrinsic lowering, caching single-code-unit string results, avoiding intermediate `Array.join` string lists, presizing literal string split results, and reusing repeated substring/slice/substr outputs through a bounded runtime cache.

## v0.9.30 - 2026-06-19

- compiler/runtime/tests/perf: optimize the `dromaeo-string-base64` scenario by fusing numeric `charCodeAt` calls and lowering eligible local string `+=` accumulators through an internal `StringBuilder`, with regression coverage for preserving plain assignment types after string accumulation.

## v0.9.29 - 2026-06-19

- ci/workflows: switch NuGet publishing to trusted publishing (OIDC) and harden release-following benchmark/smoke workflow gating so reruns wait for a successful `publish-tool.yml` run by release version instead of failing on an earlier failed publish attempt.

## v0.9.28 - 2026-06-14

- repo/tooling/docs/tests: rename project identity from `js2il` to `jroc` across source, solution/tests/docs paths, and runtime-visible naming surfaces; keep `.config/dotnet-tools.json` on published `js2il` until the tool package rename is released.
## v0.9.27 - 2026-06-05

- compiler/runtime/tests/perf: fix issue #1196 by restoring the mitata `string-width` benchmark under jroc, including awaited import-binding rewriting, verifier-safe async `for..of` lowering, destructuring/capture/runtime gaps uncovered by the port (`Intl`, `Number.isSafeInteger`, `node:process`), and a jroc-safe benchmark runner path with focused regression coverage.

## v0.9.26 - 2026-05-29

- tests/docs/test262: record the additional expression/operator `test262` slice in the active changelog, covering conditional, nullish-coalescing, equality/relational, unary-plus, update-expression, and addition cases alongside the refreshed ECMA-262 operator docs.
- tests/docs/test262: port 40 additional statement/control-flow test262 cases across `if`, `switch`, `while`, `do-while`, `break`, `continue`, `try`, and labeled statements, expanding the checked-in slice with additional early-error, switch-lexical-environment, catch-scope, and loop-control coverage while refreshing the linked ECMA-262 statement docs.
- tests/docs/test262: port 40 additional expression/operator `test262` cases across addition, relational comparison, equality, logical, nullish-coalescing, conditional, unary-plus, and update-expression areas, and refresh the linked ECMA-262 operator coverage docs for the expanded checked-in slice.
- tests/docs/test262: port 40 additional function, parameter, arrow-function, rest-parameter, and closure-adjacent execution cases across function expressions/declarations, arrow bodies, strict caller/arguments restrictions, function-call this binding, and parameter/rest binding patterns while refreshing the linked ECMA-262 support notes.
- tests/docs/test262: port 40 additional class/inheritance `test262` cases across declaration/expression computed elements, instance/static accessors, derived-constructor/prototype behavior, heritage validation, and `super` property reads; refresh the linked ECMA-262 support notes for class definitions and `super`.
- tests/docs/test262: port 40 additional object/property/prototype `test262` execution cases under `built-ins/Object/{create,getOwnPropertyDescriptor,getOwnPropertyNames,getPrototypeOf,setPrototypeOf}` and `language/expressions/object`, covering object-literal property-name forms, `Object.create` property-bag behavior, own-property descriptor lookup, own-name reflection, prototype queries, and the supported `Object.setPrototypeOf` surface while refreshing the linked ECMA-262 support evidence.
- tests/docs/test262: port 40 additional Array and TypedArray upstream execution cases into `tests/Jroc.Test262.Tests`, covering array indexing/holes/core prototype methods plus supported typed-array iterator and `%TypedArray%.from` basics, and refresh the linked ECMA-262 evidence.
- tests/docs/test262: port 40 additional String and RegExp execution cases covering String constructor coercion plus `charAt`/`charCodeAt`/`search`/`replace`, and RegExp constructor plus `exec`/`test` match-result behavior; refresh the linked ECMA-262 support evidence.
- runtime/tests/docs/test262: port 40 additional Number/Math/BigInt/Date test262 execution cases covering Number coercion plus `Number.isFinite`/`Number.isNaN`, Math value properties and `sqrt`, BigInt string construction, and additional Date constructor arities.
- compiler/runtime/tests/docs/test262: fix the newly ported collection/iteration cases across Map/Set/WeakMap/WeakSet and `for-of`, including iterable constructor adder semantics, constructor/global metadata, and generator IteratorClose paths.
- compiler/runtime/tests/docs/test262: port 40 additional Promise/async/generator `test262` cases covering Promise.prototype.catch/finally callable/metadata semantics, async-function default/trailing-comma/finally ordering behavior, generator yielded-value flow and string delegation, async-generator `yield`/`await` operand ordering, and `for await..of` destructuring iteration.
- compiler/runtime/tests/docs: add top-level `await` support by parsing awaits outside functions, lowering async module bodies through the existing Promise state-machine pipeline, waiting for the top-level Promise in the generated module wrapper, and covering resolved, pending, and caught-rejection execution paths.

## v0.9.25 - 2026-05-24

- compiler/runtime/tests/docs/test262: fix issue #1101 by aligning arrow/class callable prototype metadata, restricted `caller`/`arguments` accessors, class heritage validation, object literal `__proto__` mutation semantics, and BigInt literal property-name normalization with the newly unskipped expression test262 cases.
- compiler/runtime/tests/docs/test262: fix reference evaluation and coercion semantics for expression cases, including member/identifier GetValue and PutValue behavior plus the covered equality and relational coercion paths.
- compiler/runtime/tests/docs/test262: fix try/labeled/throw completion handling by routing finally-return overrides correctly, preserving indirect-call global `this` for non-strict function values, materializing thrown expression values across short-circuit branches, and unskipping the related supported statement ports.
- runtime/tests/docs/test262: expose the covered intrinsic async/generator constructor objects with the expected callable metadata and extensibility surface, unskipping the corresponding built-in constructor tests while leaving the advanced construction cases tracked separately.
- compiler/tests/docs/test262: support additional statement-level array destructuring cases, including the newly unskipped variable/const, `for`, and `catch` iterator-semantics coverage.
- runtime/tests/docs/test262: align Proxy constructor and callable proxy apply semantics with the newly unskipped test262 coverage, including the covered validation and trap-dispatch cases.
- compiler/tests/docs/test262: fix lexical scope handling for expression forms so arrow functions, class elements, and function expressions capture the correct bindings in the newly unskipped test262 cases.
- runtime/tests/docs/test262: unskip supported Object and JSON built-in coverage for `Object.assign`, `Object.keys`, `Object.values`, and `JSON.stringify`, including the newly fixed primitive-target and ordinary-object serialization cases.
- compiler/tests/docs/test262: support tail-position conditional and logical expression lowering in return paths, unskipping the related expression test262 coverage.
- runtime/tests/docs/test262: align Promise constructor executor and resolve semantics with the newly unskipped test262 coverage, including strict/sloppy executor call context and the covered Promise surface ordering cases.
- runtime/tests/docs/test262: fix Math built-in function metadata for static intrinsic methods, unskipping the related `Math.abs`, `Math.acos`, `Math.floor`, and `Math.max` test262 coverage.
- runtime/tests/docs/test262: support `WeakMap(iterable)` and `WeakSet(iterable)` constructor initialization, unskipping the related weak-collection test262 coverage while keeping broader weak-collection edge cases tracked separately.
- compiler/runtime/tests/docs/test262: fix issue #1097 by unskipping supported `for-in`/`for-of` statement ports, including loop-head TDZ binding checks, inherited array-index setters during `for-in`, typed-array iteration for `Float32Array`, `Int16Array`, and `Int8Array`, and iterator-close semantics for destructuring and generator `for-of` paths while leaving eval-only cases skipped.
- runtime/tests/docs/test262: fix issue #1104 by unskipping supported Array/String built-in ports, including `Array.from` metadata, `Array.isArray(Array.prototype)`, inherited array-index lookup for `reduce`, and array object-to-primitive coercion needed by `String.prototype.indexOf`, `isFinite`, and `isNaN`, while keeping the eval-dependent `indexOf` case explicitly skipped.
- compiler/runtime/tests/docs/test262: fix issue #1107 by unskipping Date, Number, and RegExp built-in test262 ports; Date constructor metadata now matches `name`/`length`, `new Date(date)` copies the Date value without user coercion, Number exposes `EPSILON`, `parseFloat`, and `parseInt`, and discarded `Number(value)` calls still perform abrupt `ToNumber` coercion.
- compiler/runtime/tests/docs/test262: unskip supported non-eval test262 ports covering Date constructor visibility, strict assignment to read-only intrinsic data properties, named function-expression self bindings, and generator method construction/call semantics while keeping eval-dependent cases explicitly skipped.

## v0.9.24 - 2026-05-22

- compiler/runtime/perf: reduce stopwatch benchmark execution overhead by tagging generated functions that do not need ambient invocation context, skipping unnecessary runtime context writes on hot delegate calls, adding zero/one-argument Date constructor overloads, and exposing Date `valueOf()` through the standard object-to-primitive path.

## v0.9.23 - 2026-05-22

- runtime/tests/docs/test262: close issue #1046 by unskipping the remaining `String.prototype.indexOf`, `slice`, and `split` test262 ports, fixing boxed primitive/string coercion, callable metadata/prototype wiring for String built-ins, object-to-primitive ordering, split limit coercion, and empty `RegExp` split behavior.
- tests/test262: close issue #1048 by keeping the class-family test262 ports unskipped and running the duplicate-basename computed-yield class statement ports out-of-process so the full class slice no longer races on generated assembly identity.
- compiler/runtime/tests/test262: fix issue #1049 by supporting computed object destructuring keys, iterator-protocol array destructuring close ordering, Proxy-aware object rest copy semantics, and with-environment binding probes needed by the related test262 destructuring ports.
- runtime/tests/docs/test262: fix issue #1045 by unskipping supported Function constructor and `Function.prototype.call` ports, adding null/undefined global-this substitution for `call`/`apply`, wiring function objects through inherited Object.prototype helpers, preserving non-enumerable Function.prototype method metadata, and keeping eval-only cases tracked in issue #1079.

## v0.9.22 - 2026-05-22




## v0.9.21 - 2026-05-20

- compiler/tests/docs/test262: close issue #1051 by fixing statement-condition truthiness for falsy strings, correcting stale stable-type inference that broke `for..of` `array-expand`, supporting assignment-form destructuring loop heads like `[x.attr]`, unskipping the related supported `test262` ports, refreshing the affected generator snapshots, and tracking the remaining unsupported `eval`-blocked skips separately in issue #1079.
- compiler/runtime/tests/test262: fix issue #1050 by restoring const TDZ behavior for self-references and closed-over bindings, inferring names for const-bound anonymous functions/arrows/generators, respecting static `name` members on anonymous classes, and unskipping the related supported `test262` const cases while leaving the `eval`-blocked `cptn-value` case tracked separately.

## v0.9.20 - 2026-05-17

- compiler/runtime/tests/docs: fix issue #1059 by supporting `super()` calls to regular function-valued class bases, preserving returned replacement objects/proxies as the derived receiver, routing public field initialization through proxy-observable define-property semantics for replacement receivers, and unskipping the related test262 class tests.

## v0.9.19 - 2026-05-17

- tooling/perf/docs: replace the default BenchmarkDotNet direct Node.js process-per-iteration comparison with ClearScript hosted V8, so the .NET benchmark suite compares in-process JavaScript execution paths instead of mixing Node process startup into runtime timings.

## v0.9.18 - 2026-05-16

- tooling/perf/docs: expand the BenchmarkDotNet scenario catalog, make phased jroc benchmark failures surface explicitly instead of being skipped, and make benchmark runs exit non-zero when any benchmark case fails so broken perf scripts are not misreported as successful timings.
- compiler/tests/perf: fix issue #1068 by allowing unknown global constructor identifiers in `new` expressions to lower through the dynamic `ConstructValue` path, restoring `linq-js` benchmark compilation and adding focused try/catch regression coverage for the parser gap.
- compiler/tests/perf: fix issue #1067 by requiring native numeric compound-assignment lowering to operate only on proven unboxed doubles, so boxed loop counters fall back through numeric coercion instead of corrupting `+=` updates; this restores the `dromaeo-string-base64*` benchmarks and adds focused compound-assignment regression coverage.

## v0.9.17 - 2026-05-14

- tooling/perf/docs: add Okojo to the prime benchmark comparison harness, build the new comparison project in the Linux/Windows smoke and performance workflows, and refresh the performance comparison docs.

## v0.9.16 - 2026-05-12

- compiler/runtime/tests/docs: close issue #1058 by modeling derived-constructor `this` as a mutable TDZ binding that stays uninitialized until `super()` completes, so arrows created before `super()` observe the initialized receiver during instance field initializers while non-derived/simple constructor paths keep their direct fast path behavior.

## v0.9.15 - 2026-05-10

- compiler/runtime/tests/docs: fix issue #1048 - class static method ABI now uses the correct CLR-static calling convention, fixing parameter-index misalignment for static class methods with parameters. `Object.getOwnPropertyDescriptor()` correctly identifies getter/setter descriptors on class prototypes and static class objects. Class static block declaration order is fixed by using SSA-map lookups (avoiding spurious TDZ sentinel reads during static initialization). Nested classes that extend a globally-scoped parent class now compile correctly. Net improvement: 618→622 Test262 passing, 17→13 failing.
- runtime/tests/docs/test262: close issue #1047 by fixing JSON.stringify array-replacer/property-order semantics, ordinary-object key ordering after assignment/delete/defineProperty mutations, function-object Object.entries enumeration, and numeric -0 property-key normalization, unskipping the related JSON/Object test262 ports and refreshing ECMA-262 support docs.

## v0.9.14 - 2026-05-08

- compiler/cli/sdk/tests/docs: remove the top-level `"use strict"` requirement and its configurable warning/error flag so JROC accepts both strict and non-strict scripts by default.
- tests/docs: port 400 additional crosscutting `test262` cases into `tests/Jroc.Test262.Tests`, fix the newly added collection/iteration coverage so the PR does not add explicit skips, sync the linked ECMA-262 evidence docs for the newly strengthened areas, and remove stray PR-1010 function snapshot files that should never have been added.
- compiler/runtime/tests/test262: follow PR #1043 by fixing and unskipping 138 previously skipped `test262` ports across arrays/functions, JSON/string/object built-ins, control-flow/binding semantics, and class/expression semantics, reducing the remaining checked-in skip count to 135.

## v0.9.13 - 2026-05-04

- compiler/tests: infer stable primitive parameter types (`number`, `boolean`, and `string`) for direct class method calls when all visible call sites agree, allowing generated IL to use typed parameters and direct primitive operations while keeping delegate-backed callables on the object ABI.

## v0.9.12 - 2026-05-04

- compiler/runtime/tests: fix the prime benchmark regression by restoring direct `Int32Array` numeric-index hot paths (including boxed numeric indexes) instead of falling back to generic item helpers, repairing the corresponding inline typed-array IL emission for verifier-safe direct reads, and adding a boxed-double `TypeUtilities.ToNumber(...)` fast path to reduce coercion overhead in hot loops.

## v0.9.11 - 2026-05-03

- compiler/runtime/tests/test262: remove the remaining skipped representative `test262` execution ports by fixing block/function scope materialization, hosted global service resolution, sloppy assignment and unary lowering edge cases, and several built-in/runtime semantics gaps (including `Object.values`, `Number.isInteger`, `parseInt`, `isNaN`, `isFinite`, `Array.isArray`, loose BigInt equality, and non-constructible intrinsics), bringing the checked-in `Jroc.Test262.Tests` slice to 326 passing tests with 0 skips.

## v0.9.10 - 2026-04-30

- compiler/runtime/node/tests/docs: remove the remaining skipped `Jroc.Test262.Tests` ports by fixing block/switch lexical-scope materialization and block-scope type visibility, constructor `_scopes` initialization/insertion rules, sloppy assignment `ThrowOnError` behavior, Number wrapper / `RegExp.prototype.toString` gaps, and hosted `child_process.fork()` IPC ordering; refresh the affected generator snapshots, add an on-demand Copilot skill for porting individual `test262` cases, and bring the checked-in `test262` slice to 121 passing tests with 0 skips.

## v0.9.9 - 2026-04-27

- compiler/packaging/tests: fix the v0.9.8 Linux and Windows release smoke regression by capturing module-local bindings that shadow runtime global intrinsic names (for example `URL`) when nested CommonJS function expressions close over them, restoring the packaged Hosting.Domino sample build.

## v0.9.8 - 2026-04-27

- runtime/spec/tests: align arrow-function restricted `caller` / `arguments` access by exposing `TypeError` globally and wiring function prototypes.
- tooling/tests/docs: close issue #934 and umbrella #927 by replacing the single post-MVP `test262` expansion bucket with a checked-in rollout plan plus ADR, creating dedicated follow-on issues for modules, async/Promise, raw+harness-heavy, agent/CanBlock, and Intl/environment-sensitive suites so future conformance work lands in bounded slices instead of one vague umbrella.
- tooling/tests/docs: close issue #933 by mapping bounded test262 MVP results back to ECMA-262 support docs and backlog ownership through a checked-in linkage manifest, annotating `summary.json` with clause/doc linkage, surfacing test262 evidence in the relevant ECMA-262 section docs, and documenting when linked failures should update docs vs attach to or create issues.
- tooling/tests/docs: close issue #932 by adding named bounded test262 MVP suites for PR vs nightly runs, exposing local npm entrypoints for those suites, publishing `summary.json` artifacts from a dedicated GitHub Actions workflow, and reusing the repository's scheduled-failure issue pattern for nightly regressions while extending focused runner integration coverage.
- tooling/tests/docs: close issue #931 by formalizing test262 MVP result kinds/verdicts, classifying parse/runtime negatives plus policy skips vs unsupported requirements, emitting a stable `summary.json` baseline artifact for each runner invocation, documenting the contract in a new ADR, and extending focused runner integration coverage.
- tooling/tests: close issue #930 by adding a plain synchronous script MVP test262 runner that resolves the pinned checkout, filters unsupported/module/async/agent cases, executes strict/non-strict variants plus parse/runtime negatives through jroc, emits per-test outcomes with repro commands, and adds focused runner integration coverage.
- tooling/tests: close issue #929 by adding a test262 frontmatter parser with a normalized runner-facing metadata model, explicit MVP blocker/unsupported metadata reporting, and focused integration coverage for representative strict/module/async/negative/fixture cases.
- tooling/tests/docs: close issue #928 by adopting a pinned sparse-checkout intake model for upstream `tc39/test262`, adding the bootstrap CLI + pin metadata used by local/CI acquisition, recording the licensing/update policy in a new ADR, and adding focused integration coverage for the bootstrap describe flow.
- node/http/https/tests/docs: fix WHATWG `URL` + second-argument request-option interop for `http.request(...)` / `https.request(...)` so URL-derived path/query and TLS/client overrides stay aligned with Node call shapes, add focused HTTPS regression coverage plus end-to-end `--url` / `--auto` smoke tests for the ECMA-262 extractor network workflow, and refresh the HTTPS docs.

## v0.9.7 - 2026-04-07

- node/child_process/tests: treat expected fork IPC transport shutdowns from `process.disconnect()` / normal child exit as plain `disconnect` teardown instead of surfacing unhandled socket errors, keeping `fork(..., { silent })` behavior aligned with Node during shutdown.
- node/url/compiler/tests/docs: close issue #946 by exposing `URL` / `URLSearchParams` as shared global constructor values, wiring their constructor/prototype surfaces and `new`-required behavior to match the existing built-in function-object model, teaching bare `new <GlobalThisCtor>(...)` lowering to accept constructible `GlobalThis` properties, adding focused global URL execution/generator coverage, and refreshing the Node url/global docs.
- node/stream/tests/docs: close issue #955 by adding constructor-level stream object-mode flags (`readableObjectMode` / `writableObjectMode`), a focused `node:stream/promises` baseline for Promise-oriented `finished(...)` / `pipeline(...)`, AbortSignal-aware helper cancellation, focused execution/generator coverage, and refreshed Node stream docs.
- node/crypto/tests/docs: close issue #954 by adding a focused `crypto.pbkdf2Sync(...)` baseline over .NET PBKDF2 for string and binary inputs with explicit sha1/sha256/sha384/sha512 support, extending Node crypto error-path coverage for invalid digest/input/range handling, and refreshing the Node crypto docs while keeping broader cipher/asymmetric/Web Crypto gaps explicit.
- node/loader/tests/docs: expand the documented post-#869 package-loader slice by allowing package.json `imports` aliases to target bare package specifiers (including patterned subpaths) in addition to package-local `./...` paths, add focused resolver plus Node module execution/manifest coverage, and clarify the remaining unsupported loader/runtime-probing boundaries.
- node/child_process/tests/docs: expand the post-baseline `fork(...)` slice with explicit `options.silent` stdio control (`true` piped, `false` inherited while keeping IPC), make detached async child-process requests fail with targeted diagnostics instead of being silently approximated, add focused execution/generator coverage, and refresh the Node child_process docs.
- node/timers/tests/docs: complete issue #875's follow-on by implementing the `node:timers/promises.setInterval(...)` async-iterator contract with queued tick/backpressure handling, `AbortSignal` rejection for active iterators, deterministic teardown on `return()` / `for await ... break`, focused execution/generator/runtime coverage, and refreshed Node module docs.
- compiler/tests: fix resumable async/generator scope-array slot mapping for captured outer function bindings, add focused async regression coverage for module-level helper calls that suspend across `await`, and refresh the affected generator snapshot uncovered while investigating issue #842.
- compiler/debug/tests/docs: fix rewritten ES module Portable PDB sequence points by mapping both top-level rewrites and nested user-authored callable bodies back to the original source coordinates, hiding generated interop helper code, extending source-mapped stack-trace coverage for rewritten import/export flows, and documenting the remaining debugger limitations.
- runtime/spec/tests: close issue #935 by wiring keyed-collection constructor values into the `Function.prototype` / `Object.prototype` chain like real built-in function objects, preserving their constructor/prototype descriptor surface, extending focused Map/Set/WeakMap/WeakSet reflective coverage, and documenting that broader constructor-object fidelity for other built-ins remains follow-up work.
- node/fs/tests/docs: advance issue #953 by enriching `fs` / `fs.promises` Stats results with mode, timestamp, and type-predicate metadata across sync/callback/promise stat helpers, adding focused Node fs regression coverage, and documenting that watch APIs plus raw numeric-fd callback parity remain follow-up work.

## v0.9.6 - 2026-04-02

- compiler/runtime/tests: close issue #740 by keeping prime hot-path member-call results in typed locals until true object consumers, teaching the IL emitter/temp allocator to respect materialized destination storage for pinned temps and direct user-class instance calls, adding safe typed-array Int32Array/index fast paths for sieve-heavy loops, and refreshing the affected generator snapshots.
- runtime/spec/tests/docs: close issue #861 by exposing `Map`, `Set`, `WeakMap`, and `WeakSet` as global constructor values, wiring keyed-collection constructor/prototype back-references plus instance prototype stamping, requiring `new` across first-class constructor call paths, tightening built-in `.prototype` descriptor flags, adding focused execution/generator coverage, and refreshing keyed-collection ECMA-262 tracking; broader built-in constructor-function object fidelity remains tracked separately in issue #935.
- node/child_process/hosting/tests/docs: close issue #914 by adding hosted `JsEngine` support for `child_process.fork()` through explicit `JsModuleLoadOptions.CompiledAssemblyPath` configuration, host-overridable `IChildProcessLauncher` process creation, deterministic hosted misconfiguration errors instead of implicit launch-path fallback, focused hosting/child_process regression coverage, and refreshed hosting plus Node child_process docs.
- runtime/spec/tests/docs: close issue #864 by exposing the public `String.prototype` / `%StringIteratorPrototype%` surface, wiring `String.prototype[Symbol.iterator]`, adding `String.fromCodePoint`, `String.raw`, `at`, `codePointAt`, `matchAll`, `padStart`, `padEnd`, `replaceAll`, `isWellFormed`, and `toWellFormed`, tightening the `String.prototype` constructor descriptor flags, fixing `String.raw` final-segment substitution handling, adding focused execution/generator coverage, and refreshing ECMA-262 string tracking/backlog docs.
- runtime/spec/tests/docs: close issue #862 by completing `Map`/`Set` iterable construction, `Map.prototype.forEach`, `Map.prototype[Symbol.iterator]`, the missing `Set.prototype` core methods, and the ES2025 Set algebra surface; align iterable-constructor closing semantics with normal-vs-abrupt completion, reject primitive `Map` entry values while preserving short object entries as `undefined`, add focused constructor regression coverage, and refresh the keyed-collection ECMA-262 tracking/backlog docs.
- runtime/spec/tests/docs: close issue #863 by extending Proxy support with `deleteProperty`, `ownKeys`, `apply`, `construct`, `getPrototypeOf`, `setPrototypeOf`, and `Proxy.revocable`, while tightening supported-surface semantics around object target/handler validation, callable/constructible target gating, and `ownKeys` / `getPrototypeOf` / `construct` trap result checks; add focused Proxy regression coverage and refresh the ECMA-262 backlog/docs.

## v0.9.5 - 2026-03-29

- packaging/hosting/samples/tests: support npm/module-id entrypoints in `Jroc.SDK` with Node-style package resolution, keep `ModuleResolutionBaseDirectory` / `JrocModuleResolutionBaseDirectory` available only for non-default layouts, and simplify `Hosting.Domino` so the host project restores domino in place without a separate `compiler/` directory.
- compiler/perf/tests: refine captured lexical TDZ lowering by separating semantic TDZ participation from runtime field guards so safe captured `let`/`const` bindings keep typed scope fields and direct loads, while conservatively preserving runtime guards for captures that can still be observed before initialization; this recovers the PR #909 benchmark-adjacent regressions and refreshes the affected generator coverage.
- tests/node/child_process: stabilize the `fork(...)` message-passing coverage under full-suite load by widening the child fallback exit window and refreshing the paired execution/generator expectations.

## v0.9.4 - 2026-03-16

- compiler/runtime/tests: fix computed class elements follow-up gaps by treating non-literal computed names as runtime keys, preserving receiver semantics for `obj[key]()`, and aligning private accessor edge cases for class expressions plus getter-only/setter-only access.
- compiler/runtime/spec/tests/docs: close issue #772 by lowering dynamic `import()` against canonical compiled-module ids, aligning the entry-module `require` context with the emitted module manifest, returning the same pragmatic ESM/CJS namespace-default projection from dynamic `import()` as the static ESM lowering, adding focused Import execution/generator coverage, and refreshing ECMA-262 tracking while leaving full module-record semantics to issue #857.
- compiler/spec/tests: finish the issue #857 follow-up on the PR #908 module-record work by restricting `RequestedModules` and evaluation planning to static ESM imports/re-exports (instead of mixed runtime dependencies), preventing `.js` source-text modules with static syntax from silently falling back to dynamic CommonJS export validation, marking evaluation metadata as planned rather than already evaluated, and adding focused ModuleLoader/import regressions for the corrected graph semantics.
- node/net/tests/docs: close issue #874 by emitting `Buffer` socket reads by default, keeping UTF-8 text mode opt-in via `setEncoding()`, adding `setTimeout()` / `setKeepAlive()` baselines plus `allowHalfOpen` delayed-response handling, keeping `setNoDelay()` as a compatibility no-op, and refreshing focused Node `net` coverage and tracking docs.
- node/http/tests/docs: close issue #871 by streaming `IncomingMessage` bodies incrementally as `Buffer` chunks, adding chunked transfer encoding/decoding for request and response flows, introducing a sequential keep-alive `http.Agent` baseline plus forwarded server `connection` events, surfacing explicit diagnostics for deferred CONNECT/upgrade/Expect behavior, and refreshing focused Node HTTP coverage/tracking docs.
- node/zlib/tests/docs: close issue #876 by adding a focused `node:zlib` baseline with `gzipSync(...)` / `gunzipSync(...)`, `createGzip(...)` / `createGunzip(...)` stream composition over the current Transform implementation, Node-like `level` coercion in the `-1..9` range, corrected finish/end ordering for the delivered gzip/gunzip pipeline, explicit deferred-option diagnostics, focused execution/generator coverage, and refreshed Node tracking/docs.
- node/timers/tests/docs: close issue #875 by adding a `node:timers/promises` baseline with Promise-based `setTimeout(...)` / `setImmediate(...)`, `options.signal` cancellation that rejects with `AbortError`, focused ordering coverage against `process.nextTick` and Promise microtasks, and explicit deferred `setInterval(...)` diagnostics plus module docs/tracking updates.
- node/https/tls/tests/docs: close issue #870 by adding a PEM-backed loopback/local TLS baseline over `SslStream` (`tls.createSecureContext`, `tls.createServer`, `tls.connect`, `TLSSocket`) plus HTTPS client/server flows (`https.createServer`, `https.request`, `https.get`) reusing the existing streamed/chunked HTTP pipeline, with focused execution/generator coverage and explicit diagnostics for deferred advanced TLS options.
- node/crypto/tests/docs: complete issue #790 by adding `createHmac(...)` plus a practical `webcrypto.subtle` HMAC slice (`digest`, `importKey`, `sign`, `verify`), tightening Node/WebCrypto input validation, extending focused execution/generator coverage, and refreshing the Node crypto docs.
- node/fs/tests/docs: close issue #873 by adding a documented `fs.open(...)` / `fs.promises.open(...)` `FileHandle` baseline, `createReadStream(...)` / `createWriteStream(...)`, `appendFile(...)` / `rename(...)` / `unlink(...)`, Node-like Windows sharing and explicit-position parity fixes, focused execution/generator coverage, and refreshed Node fs tracking docs.
- node/child_process/hosting/tests/docs: harden the `fork(...)` baseline from issue #877 by authenticating the loopback IPC channel, stopping the listener after the intended child connects, emitting `disconnect` before `exit`/`close`, replacing the brittle fixed IPC connect timeout with child-exit-aware waiting, and throwing an explicit hosted-`JsEngine` `fork()` diagnostic while hosted support is tracked separately in issue #914.
- compiler/tests: optimize branch-only `typeof x === "function"` / `!== "function"` checks by lowering them to direct `isinst Delegate` tests in the LIR/IL pipeline, with focused BinaryOperator and normalization coverage for bound and CommonJS callable shapes.

## v0.9.3 - 2026-03-15

- node/stream/tests/docs: close issue #872 by expanding the stream baseline with `pause()` / `resume()`, UTF-8 `setEncoding()`, `destroy()` / `destroyed`, callback-oriented `pipeline(...)` / `finished(...)`, deterministic writable drain/finish teardown, and focused execution/generator coverage plus refreshed Node tracking.
- compiler/runtime/spec/tests/docs: close issue #858 by supporting getter/setter method definitions in object literals and classes, lowering complex object literals through descriptor-backed property helpers, dispatching class instance/static accessors through the existing runtime property surface with correct `this` binding, adding focused execution/generator/validator coverage, and refreshing ECMA-262 tracking.
- docs/samples/workflows: close issue #850 and umbrella #439 by aligning the hosting sample docs and release smoke workflows with the `Jroc.Runtime` package name and documenting the coordinated restore/build/post-publish validation matrix for the packaged hosting flow.
- node/esm/tests/docs: close issue #869 by resolving static ESM package requests with import-aware `package.json` `exports` / `imports` conditions, preserving require-mode package aliases for CommonJS parity, adding mixed CJS/ESM `node_modules` coverage plus resolver diagnostics, and refreshing the Node loader docs/triage snapshot (PR #888).

## v0.9.2 - 2026-03-14

- packaging/runtime/docs/tests: rename the runtime NuGet package from `JavaScriptRuntime` to `Jroc.Runtime`, add first-class package metadata/readme coverage for its package page, and update the SDK samples/docs/workflow/package tests to reference the new package ID while keeping the runtime assembly name `JavaScriptRuntime.dll`.

## v0.9.1 - 2026-03-14

- packaging/hosting/tests/docs: add the new `Jroc.SDK` NuGet package for issue #846, shipping an in-process MSBuild task plus `build\Jroc.SDK.props` / `.targets` so host projects can declare `JrocCompile` items, compile JavaScript during `dotnet build`, and consume the generated module assembly without shelling out to the `jroc` tool.
- packaging/hosting/samples/docs: migrate the hosting samples for issue #847 from the legacy `compiler\*.proj` shell-out flow onto direct `Jroc.SDK` usage, move packaged sample content from the `jroc` tool nupkg into the `Jroc.SDK` nupkg, and clarify when to use `jroc`, `Jroc.Core`, and `Jroc.SDK`.
- release/tooling/docs: close issue #848 by teaching tagged release builds to pack and publish coordinated `JavaScriptRuntime`, `jroc`, `Jroc.Core`, and `Jroc.SDK` packages, adding a `npm run release:validate` gate that pairs packed-tool canaries with local SDK package-consumption tests, and staging `samples/Directory.Build.props` so release commits preserve aligned package versions.
- packaging/nuget/docs/tests: close issue #849 by expanding the packaged `Jroc.Core` / `Jroc.SDK` README copy, cross-linking the `jroc`, `Jroc.Core`, and `Jroc.SDK` package pages, adding package-project URLs/tags for discoverability, and asserting the shipped nuspec/readme metadata in focused package tests before first publish.
- release/tooling: fix `scripts/bumpVersion.js` so release cuts still update `samples/Directory.Build.props` after the shared `JrocPackageVersion` property gained a `Condition=...` attribute.

## v0.9.0 - 2026-03-13

- packaging/compiler/layout: implement issue #845 by extracting the reusable compiler into `Jroc.Compiler.dll`, adding the referenceable `Jroc.Core` package, wiring the `jroc` tool to consume the new compiler assembly while staying self-contained, splitting the repo layout into `src\Compiler\` sources plus a thin `src\Cli\` tool project, and updating solution/tests/workflows/scripts/samples to follow the new paths.
- release/tooling/workflows: strengthen pre-release confidence for the repackaged `jroc` tool by teaching version bumps to update `Jroc.Core`, adding packaged-tool canary commands that pack and locally install `jroc` before running smoke suites, and wiring the release automation plus `canary-smoke` workflow to validate the actual nupkg instead of a source-run build.
- hosting/runtime/tests/docs: add issue #419 mutable CommonJS exports support by making typed and dynamic hosting exports proxies write through to `module.exports` on the owning script thread, adding focused hosting coverage for root-exports mutation, and updating the hosting docs to reflect the new read/write behavior.
- runtime/spec/tests/docs: complete the issue #728 bound-function baseline by tracking `Function.prototype.bind` metadata for `length` / `name`, routing `new` on bound constructors through target/new-target semantics and target prototypes, suppressing bound-function own `prototype`, adding focused Function execution/generator coverage, and refreshing ECMA-262 tracking.
- runtime/spec/tests/docs: make delegate-backed function `length`/`name` behave as descriptor-backed own properties for issue #727 so direct reads, `Object.getOwnPropertyDescriptor(...)`, and `Object.hasOwn(...)` share the same metadata path; add focused Function execution/generator coverage and refresh ECMA-262 §20.2 tracking.
- runtime/tests/docs: add the issue #791 Node ESM interop baseline by normalizing compiled-module `import.meta.url` to deterministic `file://` URLs, adding focused CommonJS/Import coverage for cross-module URL resolution, and refreshing the related Node and ECMA-262 tracking docs (PR #839).
- runtime/tests/docs: add the issue #792 networking baseline by implementing minimal `node:net` TCP loopback primitives (`createServer`, `connect`, `Socket`/`Server`) plus a narrow `node:http` HTTP/1.1 server/client slice (`createServer`, `request`, `get`, `IncomingMessage`, `ServerResponse`) with focused execution/generator coverage and explicit `node:https` / `node:tls` runtime diagnostics.
