<!-- AUTO-GENERATED: generateEcma262SectionMarkdown.js -->

# Section 22.2: RegExp (Regular Expression) Objects

[Back to Section22](Section22.md) | [Back to Index](../Index.md)

> Last generated (UTC): 2026-12-02T00:17:11Z

| Clause | Title | Status | Link |
|---:|---|---|---|
| 22.2 | RegExp (Regular Expression) Objects | Incomplete | [tc39.es](https://tc39.es/ecma262/#sec-regexp-regular-expression-objects) |

## Subclauses

| Clause | Title | Status | Spec |
|---:|---|---|---|
| 22.2.1 | Patterns | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-patterns) |
| 22.2.1.1 | Static Semantics: Early Errors | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-patterns-static-semantics-early-errors) |
| 22.2.1.2 | Static Semantics: CountLeftCapturingParensWithin ( node ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-countleftcapturingparenswithin) |
| 22.2.1.3 | Static Semantics: CountLeftCapturingParensBefore ( node ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-countleftcapturingparensbefore) |
| 22.2.1.4 | Static Semantics: MightBothParticipate ( x , y ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-mightbothparticipate) |
| 22.2.1.5 | Static Semantics: CapturingGroupNumber | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-patterns-static-semantics-capturing-group-number) |
| 22.2.1.6 | Static Semantics: IsCharacterClass | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-patterns-static-semantics-is-character-class) |
| 22.2.1.7 | Static Semantics: CharacterValue | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-patterns-static-semantics-character-value) |
| 22.2.1.8 | Static Semantics: MayContainStrings | Supported | [tc39.es](https://tc39.es/ecma262/#sec-static-semantics-maycontainstrings) |
| 22.2.1.9 | Static Semantics: GroupSpecifiersThatMatch ( thisGroupName ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-groupspecifiersthatmatch) |
| 22.2.1.10 | Static Semantics: CapturingGroupName | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-static-semantics-capturinggroupname) |
| 22.2.1.11 | Static Semantics: RegExpIdentifierCodePoints | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpidentifiercodepoints) |
| 22.2.1.12 | Static Semantics: RegExpIdentifierCodePoint | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpidentifiercodepoint) |
| 22.2.2 | Pattern Semantics | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-pattern-semantics) |
| 22.2.2.1 | Notation | N/A (informational) | [tc39.es](https://tc39.es/ecma262/#sec-pattern-notation) |
| 22.2.2.1.1 | RegExp Records | N/A (informational) | [tc39.es](https://tc39.es/ecma262/#sec-regexp-records) |
| 22.2.2.2 | Runtime Semantics: CompilePattern | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compilepattern) |
| 22.2.2.3 | Runtime Semantics: CompileSubpattern | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compilesubpattern) |
| 22.2.2.3.1 | RepeatMatcher ( m , min , max , greedy , x , c , parenIndex , parenCount ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-repeatmatcher-abstract-operation) |
| 22.2.2.3.2 | EmptyMatcher ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-emptymatcher) |
| 22.2.2.3.3 | MatchTwoAlternatives ( m1 , m2 ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-matchtwoalternatives) |
| 22.2.2.3.4 | MatchSequence ( m1 , m2 , direction ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-matchsequence) |
| 22.2.2.4 | Runtime Semantics: CompileAssertion | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compileassertion) |
| 22.2.2.4.1 | IsWordChar ( rer , Input , e ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-iswordchar-abstract-operation) |
| 22.2.2.5 | Runtime Semantics: CompileQuantifier | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compilequantifier) |
| 22.2.2.6 | Runtime Semantics: CompileQuantifierPrefix | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compilequantifierprefix) |
| 22.2.2.7 | Runtime Semantics: CompileAtom | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compileatom) |
| 22.2.2.7.1 | CharacterSetMatcher ( rer , A , invert , direction ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-charactersetmatcher-abstract-operation) |
| 22.2.2.7.2 | BackreferenceMatcher ( rer , ns , direction ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-backreference-matcher) |
| 22.2.2.7.3 | Canonicalize ( rer , ch ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-canonicalize-ch) |
| 22.2.2.7.4 | UpdateModifiers ( rer , add , remove ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-updatemodifiers) |
| 22.2.2.8 | Runtime Semantics: CompileCharacterClass | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compilecharacterclass) |
| 22.2.2.9 | Runtime Semantics: CompileToCharSet | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-compiletocharset) |
| 22.2.2.9.1 | CharacterRange ( A , B ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-characterrange-abstract-operation) |
| 22.2.2.9.2 | HasEitherUnicodeFlag ( rer ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-haseitherunicodeflag-abstract-operation) |
| 22.2.2.9.3 | WordCharacters ( rer ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-wordcharacters) |
| 22.2.2.9.4 | AllCharacters ( rer ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-allcharacters) |
| 22.2.2.9.5 | MaybeSimpleCaseFolding ( rer , A ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-maybesimplecasefolding) |
| 22.2.2.9.6 | CharacterComplement ( rer , S ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-charactercomplement) |
| 22.2.2.9.7 | UnicodeMatchProperty ( rer , p ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-unicodematchproperty-p) |
| 22.2.2.9.8 | UnicodeMatchPropertyValue ( p , v ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-unicodematchpropertyvalue-p-v) |
| 22.2.2.10 | Runtime Semantics: CompileClassSetString | Not Yet Supported | [tc39.es](https://tc39.es/ecma262/#sec-compileclasssetstring) |
| 22.2.3 | Abstract Operations for RegExp Creation | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-abstract-operations-for-regexp-creation) |
| 22.2.3.1 | RegExpCreate ( P , F ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpcreate) |
| 22.2.3.2 | RegExpAlloc ( newTarget ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpalloc) |
| 22.2.3.3 | RegExpInitialize ( obj , pattern , flags ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpinitialize) |
| 22.2.3.4 | Static Semantics: ParsePattern ( patternText , u , v ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-parsepattern) |
| 22.2.4 | The RegExp Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp-constructor) |
| 22.2.4.1 | RegExp ( pattern , flags ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp-pattern-flags) |
| 22.2.5 | Properties of the RegExp Constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-regexp-constructor) |
| 22.2.5.1 | RegExp.escape ( S ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-regexp.escape) |
| 22.2.5.1.1 | EncodeForRegExpEscape ( cp ) | Supported | [tc39.es](https://tc39.es/ecma262/#sec-encodeforregexpescape) |
| 22.2.5.2 | RegExp.prototype | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype) |
| 22.2.5.3 | get RegExp [ %Symbol.species% ] | Supported | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp-%symbol.species%) |
| 22.2.6 | Properties of the RegExp Prototype Object | Incomplete | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-regexp-prototype-object) |
| 22.2.6.1 | RegExp.prototype.constructor | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.constructor) |
| 22.2.6.2 | RegExp.prototype.exec ( string ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.exec) |
| 22.2.6.3 | get RegExp.prototype.dotAll | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.dotAll) |
| 22.2.6.4 | get RegExp.prototype.flags | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.flags) |
| 22.2.6.4.1 | RegExpHasFlag ( R , codeUnit ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexphasflag) |
| 22.2.6.5 | get RegExp.prototype.global | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.global) |
| 22.2.6.6 | get RegExp.prototype.hasIndices | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.hasIndices) |
| 22.2.6.7 | get RegExp.prototype.ignoreCase | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.ignorecase) |
| 22.2.6.8 | RegExp.prototype [ %Symbol.match% ] ( string ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.match%) |
| 22.2.6.9 | RegExp.prototype [ %Symbol.matchAll% ] ( string ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp-prototype-%symbol.matchall%) |
| 22.2.6.10 | get RegExp.prototype.multiline | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.multiline) |
| 22.2.6.11 | RegExp.prototype [ %Symbol.replace% ] ( string , replaceValue ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.replace%) |
| 22.2.6.12 | RegExp.prototype [ %Symbol.search% ] ( string ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.search%) |
| 22.2.6.13 | get RegExp.prototype.source | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.source) |
| 22.2.6.13.1 | EscapeRegExpPattern ( P , F ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-escaperegexppattern) |
| 22.2.6.14 | RegExp.prototype [ %Symbol.split% ] ( string , limit ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.split%) |
| 22.2.6.15 | get RegExp.prototype.sticky | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.sticky) |
| 22.2.6.16 | RegExp.prototype.test ( S ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.test) |
| 22.2.6.17 | RegExp.prototype.toString ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.tostring) |
| 22.2.6.18 | get RegExp.prototype.unicode | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.unicode) |
| 22.2.6.19 | get RegExp.prototype.unicodeSets | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.unicodesets) |
| 22.2.7 | Abstract Operations for RegExp Matching | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-abstract-operations-for-regexp-matching) |
| 22.2.7.1 | RegExpExec ( R , S ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpexec) |
| 22.2.7.2 | RegExpBuiltinExec ( R , S ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexpbuiltinexec) |
| 22.2.7.3 | AdvanceStringIndex ( S , index , unicode ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-advancestringindex) |
| 22.2.7.4 | GetStringIndex ( S , codePointIndex ) | Not Yet Supported | [tc39.es](https://tc39.es/ecma262/#sec-getstringindex) |
| 22.2.7.5 | Match Records | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-match-records) |
| 22.2.7.6 | GetMatchString ( S , match ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-getmatchstring) |
| 22.2.7.7 | GetMatchIndexPair ( S , match ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-getmatchindexpair) |
| 22.2.7.8 | MakeMatchIndicesIndexPairArray ( S , indices , groupNames , hasGroups ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-makematchindicesindexpairarray) |
| 22.2.8 | Properties of RegExp Instances | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-regexp-instances) |
| 22.2.8.1 | lastIndex | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-lastindex) |
| 22.2.9 | RegExp String Iterator Objects | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-regexp-string-iterator-objects) |
| 22.2.9.1 | CreateRegExpStringIterator ( R , S , global , fullUnicode ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-createregexpstringiterator) |
| 22.2.9.2 | The %RegExpStringIteratorPrototype% Object | Supported | [tc39.es](https://tc39.es/ecma262/#sec-%regexpstringiteratorprototype%-object) |
| 22.2.9.2.1 | %RegExpStringIteratorPrototype%.next ( ) | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-%regexpstringiteratorprototype%.next) |
| 22.2.9.2.2 | %RegExpStringIteratorPrototype% [ %Symbol.toStringTag% ] | Supported | [tc39.es](https://tc39.es/ecma262/#sec-%regexpstringiteratorprototype%-%symbol.tostringtag%) |
| 22.2.9.3 | Properties of RegExp String Iterator Instances | Supported with Limitations | [tc39.es](https://tc39.es/ecma262/#sec-properties-of-regexp-string-iterator-instances) |

## Support

Feature-level support tracking with repo test references and optional test262 evidence.

### 22.2.1 ([tc39.es](https://tc39.es/ecma262/#sec-patterns))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Annex B non-Unicode escape syntax | Supported with Limitations | `tests/Jroc.Test262.Tests/annexB/language/literals/regexp/RemainingConformanceExecutionTests.cs` |  | Non-Unicode patterns distinguish valid numeric backreferences from legacy octal and identity escapes, and apply legacy control-character rules inside and outside character classes. Original pattern text is preserved. |

### 22.2.1.1 ([tc39.es](https://tc39.es/ecma262/#sec-patterns-static-semantics-early-errors))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp pattern early errors | Supported with Limitations | [`breaking-change-from-u-to-v-01.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-01.js)<br>[`breaking-change-from-u-to-v-02.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-02.js)<br>[`breaking-change-from-u-to-v-03.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-03.js)<br>[`breaking-change-from-u-to-v-04.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-04.js)<br>[`breaking-change-from-u-to-v-05.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-05.js)<br>[`breaking-change-from-u-to-v-06.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-06.js)<br>[`breaking-change-from-u-to-v-07.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-07.js)<br>[`breaking-change-from-u-to-v-08.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-08.js)<br>[`breaking-change-from-u-to-v-09.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-09.js)<br>[`breaking-change-from-u-to-v-10.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/breaking-change-from-u-to-v-10.js) |  | Invalid ECMAScript RegExp literals are rejected during parsing before runtime execution, so negative syntax fixtures never evaluate $DONOTEVALUATE(). RegExp constructor patterns are independently validated with the same JavaScript grammar before translation to CLR syntax, including Unicode escapes, named groups, scoped modifiers, and v-set restrictions. |

### 22.2.2.3.1 ([tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-repeatmatcher-abstract-operation))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Quantified capture resets and nullable repetitions | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/RegExpRemainingExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/named-groups/RegExpRemainingExecutionTests.cs`<br>`tests/Jroc.Tests/RegExpObjectRepresentationTests.cs` | `test/built-ins/RegExp/nullable-quantifier.js`<br>`test/built-ins/RegExp/lookahead-quantifier-match-groups.js`<br>`test/built-ins/RegExp/quantifier-integer-limit.js`<br>`test/built-ins/RegExp/named-groups/duplicate-names-exec.js` | Capture reset prefixes cover every quantified alternative and cannot backtrack to resurrect a previous iteration's capture. Optional zero-length iterations are rejected while mandatory empty iterations retain their captures. Nullable optional bodies use engine-private suffix/prefix position guards; helpers never appear in match arrays, indices, named groups, or replacement arguments. Large quantifier bounds are represented by equivalent nested CLR-sized repetitions rather than rejected or silently clamped. Execution remains subject to the regex timeout; nullable-body guards can add input scanning costs on pathological repetitions. |

### 22.2.2.7.4 ([tc39.es](https://tc39.es/ecma262/#sec-updatemodifiers))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp modifiers | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/regexp-modifiers/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/regexp-modifiers/syntax/valid/ExecutionTests.cs` | suite `built_ins.RegExp.regexp_modifiers`<br>suite `built_ins.RegExp.regexp_modifiers.syntax.valid` | Scoped s, i, and m additions and removals are tracked independently across groups and alternatives. Dot, line anchors, word boundaries, character-class escapes, and explicit Unicode/legacy case mappings preserve JavaScript behavior rather than inheriting CLR character categories or final-newline anchor behavior. |

### 22.2.2.9 ([tc39.es](https://tc39.es/ecma262/#sec-compiletocharset))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Unicode v-mode sets and properties of strings | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/unicodeSets/generated/RegExpRemainingExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/property-escapes/generated/strings/RegExpRemainingExecutionTests.cs` | `test/built-ins/RegExp/unicodeSets/generated/character-class-difference-string-literal.js`<br>`test/built-ins/RegExp/property-escapes/generated/strings/Basic_Emoji.js`<br>`test/built-ins/RegExp/property-escapes/generated/strings/RGI_Emoji.js` | Unicode sets support nested classes, union, intersection, subtraction, and q string disjunctions. Case folding precedes v-set operations, and syntactic MayContainStrings rules govern negation. All seven properties of strings use independently checksum-pinned official Unicode 17 emoji sequence/ZWJ data; RGI_Emoji is their union. Matching prefers longer strings and preserves complete-code-point and lone-surrogate behavior. The final core batch verifies 294 cases across all 588 required variants; seven direct-eval cases are explicitly excluded. Across the pinned core RegExp corpus, 1,872 cases are verified and seven are known unsupported. Annex B is tracked separately. |

### 22.2.2.9.8 ([tc39.es](https://tc39.es/ecma262/#sec-runtime-semantics-unicodematchpropertyvalue-p-v))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Unicode General_Category and binary property escapes | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/property-escapes/generated/RegExpUnicodeProperties200ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/property-escapes/generated/RegExpRemainingExecutionTests.cs`<br>`tests/Jroc.Tests/RegExpObjectRepresentationTests.cs` | `test/built-ins/RegExp/property-escapes/generated/General_Category_-_Unassigned.js`<br>`test/built-ins/RegExp/property-escapes/generated/General_Category_-_Surrogate.js`<br>`test/built-ins/RegExp/property-escapes/generated/General_Category_-_Cased_Letter.js`<br>`test/built-ins/RegExp/property-escapes/generated/Alphabetic.js`<br>`test/built-ins/RegExp/property-escapes/generated/Changes_When_Casefolded.js` | All 38 General_Category values, including composite categories, accept exact Unicode long and short aliases through General_Category=, gc=, and bare category escapes. All ECMA-262-listed binary character properties and their exact aliases are supported, including the remaining case-change, identifier, whitespace, punctuation, and emoji character properties. Ranges and simple/legacy case mappings come from independently checksum-pinned Unicode 17 UCD files, not Test262 assertions. Matching covers astral code points and lone surrogates, with u-mode complement-before-folding and v-mode folding-before-complement, including scoped i modifiers. |
| Unicode Script and Script_Extensions property escapes | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/property-escapes/generated/RegExpUnicodeScripts200ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/property-escapes/generated/RegExpUnicodeProperties200ExecutionTests.cs`<br>`tests/Jroc.Tests/RegExpObjectRepresentationTests.cs` | `test/built-ins/RegExp/property-escapes/generated/Script_-_Adlam.js`<br>`test/built-ins/RegExp/property-escapes/generated/Script_-_Greek.js`<br>`test/built-ins/RegExp/property-escapes/generated/Script_-_Han.js`<br>`test/built-ins/RegExp/property-escapes/generated/Script_-_Unknown.js`<br>`test/built-ins/RegExp/property-escapes/generated/Script_Extensions_-_Arabic.js` | Script/sc and Script_Extensions/scx accept exact Unicode 17 long and short value aliases. Composite ISO 15924 aliases such as Hrkt are rejected. Tables are generated from independently checksum-pinned Unicode Character Database files, including default Unknown ranges and explicit Script_Extensions overrides. Positive and negative escapes match complete code points while preserving lone surrogates. Unicode simple-case-folding deltas preserve u-mode complement-before-folding and v-mode folding-before-complement, including scoped i modifiers. The two property-escape batches cover all 175 generated Script and all 175 generated Script_Extensions cases. Binary properties, properties of strings, and v-set operations are documented separately; execution remains backed by .NET Regex rather than a complete standalone ECMAScript matcher. |

### 22.2.4.1 ([tc39.es](https://tc39.es/ecma262/#sec-regexp-pattern-flags))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Cross-realm RegExp constructor default prototype | Supported | [`proto-from-ctor-realm.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/JavaScript/proto-from-ctor-realm.js) | `test/built-ins/RegExp/proto-from-ctor-realm.js` | When the new target's prototype is not an object, construction uses the RegExp.prototype intrinsic from the new target's realm. |
| RegExp ( pattern , flags ) | Supported with Limitations | [`IntrinsicCallables_RegExp_Callable_CreatesRegex.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Callable_CreatesRegex.js)<br>[`IntrinsicCallables_RegExp_Flags_Getter.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Flags_Getter.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js)<br>[`IntrinsicCallables_RegExp_Sticky_Getters.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Sticky_Getters.js)<br>[`IntrinsicCallables_RegExp_ToString_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ToString_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/ExecutionTests.RegExpSyntaxBatch.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/lookBehind/ExecutionTests.RegExpSyntaxBatch.cs`<br>`tests/Jroc.Tests/RegExp/CompiledPatternCacheTests.cs`<br>`tests/Jroc.Tests/RegExp/AdaptiveCompilationTests.cs` | suite `built_ins.RegExp`<br>suite `built_ins.RegExp.lookBehind` | Constructor-like calls and CreateLiteral evaluations share source/compilation-option artifacts while preserving fresh RegExp identity and independent lastIndex. Patterns start interpreted; the 64th dynamic or literal construction attempts one compiled-tier promotion, with at most 256 cached/in-flight compiled entries. Concurrent constructors may keep using the interpreted tier; eviction retires compiled cache references, and failed promotion reports a Trace warning and permanently retains the interpreted tier. Runtimes without dynamic code remain interpreted. Matching does not increment construction counts. All g, i, m, s, u, v, d, and y flags are parsed and reflected. Construction observes IsRegExp once, reads source/flags in specification order, distinguishes omitted flags from null, and rejects Symbol string coercions. Callable identity return additionally requires IsRegExp and the original constructor. Constructor length is 2. Unicode capture names, including escaped identifiers, are validated by the JavaScript grammar and decoded independently of CLR Unicode versions. The implementation remains .NET Regex-backed, not a claim of complete standalone ECMAScript matcher parity. |

### 22.2.5 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-regexp-constructor))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Annex B RegExp constructor match accessors | Supported with Limitations | `tests/Jroc.Test262.Tests/annexB/built-ins/RegExp/legacy-accessors/index/RemainingConformanceExecutionTests.cs`<br>`tests/Jroc.Tests/RegExp/BuiltinAdapterRuntimeTests.cs` |  | The deprecated input, match, capture, and context accessors expose realm-local information from successful matches. The original constructor is required as the accessor receiver, including for aliases and the input setter. |

### 22.2.5.1 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.escape))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.escape(S) | Supported | `tests/Jroc.Test262.Tests/built-ins/RegExp/escape/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/escape/ExecutionTests.RegExpSyntaxBatch.cs` | suite `built_ins.RegExp.escape`<br>`test/built-ins/RegExp/escape/escaped-control-characters.js`<br>`test/built-ins/RegExp/escape/escaped-lineterminator.js`<br>`test/built-ins/RegExp/escape/escaped-solidus-character-mixed.js`<br>`test/built-ins/RegExp/escape/escaped-surrogates.js`<br>`test/built-ins/RegExp/escape/escaped-syntax-characters-mixed.js`<br>`test/built-ins/RegExp/escape/escaped-utf16encodecodepoint.js`<br>`test/built-ins/RegExp/escape/escaped-whitespace.js`<br>`test/built-ins/RegExp/escape/initial-char-escape.js`<br>`test/built-ins/RegExp/escape/non-string-inputs.js`<br>`test/built-ins/RegExp/escape/prop-desc.js` | RegExp.escape is a non-constructible static function with the specified configurable, non-enumerable, writable descriptor. It requires a primitive string and escapes leading ASCII letters/digits, syntax characters and solidus, controls, whitespace/line terminators, and lone surrogates while preserving other Unicode code points. Additional Test262 coverage exercises input coercion, leading-character escaping, punctuation, controls, whitespace, and Unicode code points. |

### 22.2.5.2 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/ExecutionTests.cs` | suite `built_ins.RegExp.prototype` | RegExp.prototype is exposed as an ordinary object with the required non-writable, non-enumerable, non-configurable constructor prototype property. It remains incomplete for the full RegExp exotic-object surface. |

### 22.2.5.3 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp-%symbol.species%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp Symbol.species accessor | Supported | [`length.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/Symbol.species/JavaScript/length.js)<br>[`symbol-species-name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/Symbol.species/JavaScript/symbol-species-name.js) | `test/built-ins/RegExp/Symbol.species/length.js`<br>`test/built-ins/RegExp/Symbol.species/symbol-species-name.js` | RegExp exposes a configurable, non-enumerable Symbol.species accessor whose getter returns its receiver unchanged. The getter has length 0 and the configurable, non-writable, non-enumerable name get [Symbol.species]. |

### 22.2.6 ([tc39.es](https://tc39.es/ecma262/#sec-properties-of-the-regexp-prototype-object))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Annex B RegExp.prototype.compile | Supported | `tests/Jroc.Test262.Tests/annexB/built-ins/RegExp/prototype/compile/RemainingConformanceExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/annexB/built-ins/RegExp/prototype/Symbol.split/RemainingConformanceExecutionTests.cs` |  | Reinitializes a same-realm RegExp in place using coerced strings or another RegExp's internal source and flags. Rejects subclass instances, checks syntax before replacing the matcher, and resets lastIndex after updating the matcher. |
| RegExp prototype getter function names | Supported | [`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/dotAll/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/flags/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/global/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/hasIndices/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/ignoreCase/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/multiline/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/source/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/sticky/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicode/JavaScript/name.js)<br>[`name.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/name.js) | `test/built-ins/RegExp/prototype/dotAll/name.js`<br>`test/built-ins/RegExp/prototype/flags/name.js`<br>`test/built-ins/RegExp/prototype/global/name.js`<br>`test/built-ins/RegExp/prototype/hasIndices/name.js`<br>`test/built-ins/RegExp/prototype/ignoreCase/name.js`<br>`test/built-ins/RegExp/prototype/multiline/name.js`<br>`test/built-ins/RegExp/prototype/source/name.js`<br>`test/built-ins/RegExp/prototype/sticky/name.js`<br>`test/built-ins/RegExp/prototype/unicode/name.js`<br>`test/built-ins/RegExp/prototype/unicodeSets/name.js` | Each intrinsic RegExp prototype getter is initialized as a zero-argument built-in function named get followed by its property name, with the required configurable, non-writable, non-enumerable name descriptor. The unicodeSets getter reflects the distinct stored v flag; supported v-flag patterns are described separately. |

### 22.2.6.1 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.constructor))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype.constructor | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/ExecutionTests.cs` | suite `built_ins.RegExp.prototype` | The prototype constructor links to the RegExp constructor and constructs RegExp instances. The remaining RegExp prototype and exotic-object semantics are incomplete. |

### 22.2.6.2 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.exec))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype.exec | Supported with Limitations | [`String_RegExp_Exec_LastIndex_Global.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_Exec_LastIndex_Global.js)<br>[`String_RegExp_Exec_LastIndex_Sticky.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_Exec_LastIndex_Sticky.js)<br>[`IntrinsicCallables_RegExp_Indices_Exec.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Indices_Exec.js)<br>[`String_RegExp_NamedGroups_Indices.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_NamedGroups_Indices.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/named-groups/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/match-indices/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/exec/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/named-groups/ExecutionTests.RegExpSyntaxBatch.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/match-indices/ExecutionTests.RegExpSyntaxBatch.cs` | suite `built_ins.RegExp.named-groups`<br>suite `built_ins.RegExp.match-indices` | Implemented in JavaScriptRuntime.RegExp.exec. Returns an Array of captures with default data properties for .index, .input, .groups, and optional .indices; honors observable lastIndex coercion, update, and failure-reset rules for /g and /y regexes. Explicit capture numbering preserves JavaScript order and keeps duplicate named capture occurrences distinct. Named group properties retain first-source order and select participating alternatives, including indices. Quantified backreferences reset prior captures and unset references match the empty string. Full RegExp exotic object semantics and complete Unicode mode parity remain limited. |

### 22.2.6.3 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.dotAll))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.dotAll | Supported with Limitations | [`IntrinsicCallables_RegExp_Getters_Extended.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Getters_Extended.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/dotall/ExecutionTests.RegExpSyntaxBatch.cs` | suite `built_ins.RegExp.dotall` | Implemented in JavaScriptRuntime.RegExp.dotAll from the stored s flag. Backed by .NET Regex Singleline for the non-unicode path and by the runtime's limited unicode-pattern rewriting when /su is used. Additional Test262 coverage validates the dotAll accessor surface and supported matching behavior. |

### 22.2.6.4 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.flags))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.flags | Supported with Limitations | [`IntrinsicCallables_RegExp_Flags_Getter.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Flags_Getter.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js)<br>[`IntrinsicCallables_RegExp_Sticky_Getters.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Sticky_Getters.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/flags/ExecutionTests.cs` | suite `built_ins.RegExp.prototype.flags` | The intrinsic flags getter reads and boolean-coerces properties on any object receiver in canonical order (dgimsuvy), propagating accessor errors. The g, i, m, s, u, d, y, and distinct v flags are reflected; v patterns retain the separately documented UnicodeSets limitations. |

### 22.2.6.4.1 ([tc39.es](https://tc39.es/ecma262/#sec-regexphasflag))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp flag getter intrinsic-prototype receivers | Supported | [`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/dotAll/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/global/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/hasIndices/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/ignoreCase/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/multiline/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/sticky/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicode/JavaScript/this-val-regexp-prototype.js)<br>[`this-val-regexp-prototype.js`](../../../tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/unicodeSets/JavaScript/this-val-regexp-prototype.js) | `test/built-ins/RegExp/prototype/dotAll/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/global/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/hasIndices/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/ignoreCase/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/multiline/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/sticky/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/unicode/this-val-regexp-prototype.js`<br>`test/built-ins/RegExp/prototype/unicodeSets/this-val-regexp-prototype.js` | The dotAll, global, hasIndices, ignoreCase, multiline, sticky, unicode, and unicodeSets getters return undefined when their receiver is their own realm's intrinsic RegExp.prototype. Ordinary RegExp instances retain their stored flag values, unrelated receivers still fail brand checks, and the source getter's intrinsic-prototype value remains (?:). |

### 22.2.6.5 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.global))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.global | Supported with Limitations | [`IntrinsicCallables_RegExp_Prototype_Getters_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Prototype_Getters_Basic.js) |  | Implemented in JavaScriptRuntime.RegExp based on stored flags. Full RegExp exotic object semantics and cross-realm behaviors are not implemented. |

### 22.2.6.6 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.hasIndices))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.hasIndices | Supported with Limitations | [`IntrinsicCallables_RegExp_Getters_Extended.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Getters_Extended.js)<br>[`IntrinsicCallables_RegExp_Indices_Exec.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Indices_Exec.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/match-indices/ExecutionTests.RegExpSyntaxBatch.cs` | suite `built_ins.RegExp.match-indices` | Implemented in JavaScriptRuntime.RegExp.hasIndices from the stored d flag. exec() attaches .indices containing [start, end] pairs for the overall match and each capture; unmatched captures are undefined. Named captures are exposed through a null-prototype .indices.groups JsObject with source-order keys and default data-property descriptors. Additional Test262 coverage validates the hasIndices accessor alongside indexed match results. |

### 22.2.6.7 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.ignorecase))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.ignoreCase | Supported with Limitations | [`IntrinsicCallables_RegExp_Prototype_Getters_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Prototype_Getters_Basic.js) |  | Implemented in JavaScriptRuntime.RegExp based on stored flags. |

### 22.2.6.8 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.match%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype [ %Symbol.match% ] | Supported with Limitations | [`String_Match_Global.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Match_Global.js)<br>[`String_Match_NonGlobal.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Match_NonGlobal.js)<br>[`String_RegExp_SymbolDispatch_Custom.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_SymbolDispatch_Custom.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/Symbol.match/ExecutionTests.cs` |  | RegExp.prototype Symbol.match and String.prototype.match delegation now honor overridden exec, observable global and unicode flag access, lastIndex updates, borrowed object receivers, and empty-match advancement. Twenty additional pinned native Test262 cases verify these behaviors. Full Unicode pattern support and other RegExp exotic or cross-realm semantics remain limited. |

### 22.2.6.9 ([tc39.es](https://tc39.es/ecma262/#sec-regexp-prototype-%symbol.matchall%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype [ %Symbol.matchAll% ] | Supported with Limitations | `tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/Symbol.matchAll/ExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExpStringIteratorPrototype/RemainingCoreExecutionTests.cs`<br>`tests/Jroc.Test262.Tests/built-ins/RegExpStringIteratorPrototype/next/ExecutionTests.cs`<br>`tests/Jroc.Tests/RegExp/FreshRealmTests.cs` | `test/built-ins/RegExp/prototype/Symbol.matchAll/species-constructor.js`<br>`test/built-ins/RegExp/prototype/Symbol.matchAll/species-constructor-species-is-null-or-undefined.js`<br>`test/built-ins/RegExp/prototype/Symbol.matchAll/species-regexp-get-global-throws.js`<br>`test/built-ins/RegExp/prototype/Symbol.matchAll/this-lastindex-cached.js`<br>`test/built-ins/RegExp/prototype/Symbol.matchAll/this-tostring-flags.js`<br>`test/built-ins/RegExpStringIteratorPrototype/next/next-iteration.js`<br>`test/built-ins/RegExpStringIteratorPrototype/next/next-iteration-global.js`<br>`test/built-ins/RegExpStringIteratorPrototype/next/custom-regexpexec.js`<br>`test/built-ins/RegExpStringIteratorPrototype/next/custom-regexpexec-get-throws.js`<br>`test/built-ins/RegExpStringIteratorPrototype/next/custom-regexpexec-not-callable.js`<br>`test/built-ins/RegExpStringIteratorPrototype/ancestry.js`<br>`test/built-ins/RegExpStringIteratorPrototype/Symbol.toStringTag.js` | Creates lazy RegExp String Iterators with cached lastIndex and species construction. Default intrinsic constructor access bootstraps the current realm when needed, including fresh hosted execution without prior globalThis access. Iterator prototypes inherit the realm's Iterator.prototype and expose the RegExp String Iterator toStringTag. Full RegExp exotic, cross-realm, and Unicode behavior remains limited. |

### 22.2.6.10 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.multiline))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.multiline | Supported with Limitations | [`IntrinsicCallables_RegExp_Prototype_Getters_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Prototype_Getters_Basic.js) |  | Implemented in JavaScriptRuntime.RegExp based on stored flags. |

### 22.2.6.11 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.replace%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype [ %Symbol.replace% ] | Supported with Limitations | [`String_Replace_Regex_Global.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Replace_Regex_Global.js)<br>[`String_RegExp_SymbolDispatch_Custom.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_SymbolDispatch_Custom.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/Symbol.replace/ExecutionTests.cs`<br>`tests/Jroc.Tests/String/RegExpFastPathRuntimeTests.cs` |  | RegExp.prototype Symbol.replace and String.prototype.replace delegation now honor overridden exec, observable flags and lastIndex, replacement callbacks, match-result coercion, and replacement-string substitutions. No-match replacement returns the original input without copying after replacement coercion and required exec/lastIndex observations. Forty-five additional pinned native Test262 cases verify these behaviors. Broader Unicode and uncommon replacement-token behavior remain limited. |

### 22.2.6.12 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.search%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype [ %Symbol.search% ] | Supported with Limitations | [`String_Search_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Search_Basic.js)<br>[`String_RegExp_SymbolDispatch_Custom.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_SymbolDispatch_Custom.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/Symbol.search/ExecutionTests.cs` |  | RegExp.prototype Symbol.search and String.prototype.search delegation support borrowed object receivers, overridden exec, observable lastIndex reads and restoration, and abrupt completion. Thirteen additional pinned native Test262 cases verify these behaviors. Full RegExp exotic and cross-realm semantics remain limited. |

### 22.2.6.13 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.source))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.source | Supported with Limitations | [`IntrinsicCallables_RegExp_Prototype_Getters_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Prototype_Getters_Basic.js) |  | Implemented in JavaScriptRuntime.RegExp using the original pattern text. Does not attempt to normalize/escape patterns exactly per spec. |

### 22.2.6.14 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype-%symbol.split%))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype [ %Symbol.split% ] | Supported with Limitations | [`String_Split_Regex_Basic.js`](../../../tests/Jroc.Tests/String/JavaScript/String_Split_Regex_Basic.js)<br>[`String_RegExp_SymbolDispatch_Custom.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_SymbolDispatch_Custom.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/Symbol.split/ExecutionTests.cs`<br>`tests/Jroc.Tests/RegExp/FreshRealmTests.cs`<br>`tests/Jroc.Tests/ArrayDenseConstructionTests.cs`<br>`tests/Jroc.Tests/String/RegExpFastPathRuntimeTests.cs` |  | RegExp.prototype Symbol.split and String.prototype.split delegation support borrowed object receivers, species construction, observable flags and lastIndex, abrupt completion, and capture insertion for the covered patterns. Guarded fast paths recognize the intrinsic constructor returned by the default species getter only after species construction and limit coercion, retaining custom species/exec fallbacks. Empty separators bulk-fill exact dense storage and set length once, reusing cached single-code-unit strings while preserving Unicode surrogate pairs and split limits. Direct runtime tests verify dense descriptors, subsequent mutations, and Unicode/limit boundaries beyond the ordinary capacity hint. Non-Unicode separators without captures enumerate match bounds without allocating JavaScript exec results. Default intrinsic constructor access bootstraps the current realm when needed; fresh hosted regressions cover empty and nonempty separators and both unchanged Dromaeo regexp workloads. Seventeen additional pinned native Test262 cases verify these behaviors. Full Unicode and RegExp exotic behavior remains limited. |

### 22.2.6.15 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.sticky))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.sticky | Supported with Limitations | [`IntrinsicCallables_RegExp_Sticky_Getters.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Sticky_Getters.js) |  | Implemented in JavaScriptRuntime.RegExp.sticky from the stored y flag. Sticky regexes use lastIndex-constrained matching in exec() and test(); matchAll and some broader RegExp exotic semantics remain incomplete. |

### 22.2.6.16 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.test))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype.test | Supported with Limitations | [`IntrinsicCallables_RegExp_Test_LastIndex_Global.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Test_LastIndex_Global.js)<br>[`IntrinsicCallables_RegExp_Test_LastIndex_Sticky.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Test_LastIndex_Sticky.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js)<br>`tests/Jroc.Test262.Tests/built-ins/RegExp/prototype/test/ExecutionTests.cs` |  | Implemented in JavaScriptRuntime.RegExp.test. Uses the same observable lastIndex coercion, success update, failure reset, sticky matching, and Unicode code-point boundary rules as exec(). Complete Unicode mode parity is still not implemented. |

### 22.2.6.17 ([tc39.es](https://tc39.es/ecma262/#sec-regexp.prototype.tostring))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp.prototype.toString | Supported with Limitations | [`IntrinsicCallables_RegExp_ToString_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ToString_Basic.js) |  | Implemented in JavaScriptRuntime.RegExp.toString returning /source/flags format. Does not handle all exotic object semantics. |

### 22.2.6.18 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.unicode))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.unicode | Supported with Limitations | [`IntrinsicCallables_RegExp_Getters_Extended.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Getters_Extended.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js) |  | Implemented in JavaScriptRuntime.RegExp.unicode from the stored u flag; it remains false for v-only patterns. Common code-point escapes, code-point-aware dots and ordinary character classes, and ASCII/Any plus Unicode 17 Script/Script_Extensions property escapes are translated before compiling with .NET Regex. Lone surrogates remain distinct from valid pairs. Supported property escapes use Unicode simple-case-folding data and preserve u-mode complement ordering, including scoped i modifiers. Broader Unicode property and case-folding coverage is not complete. |

### 22.2.6.19 ([tc39.es](https://tc39.es/ecma262/#sec-get-regexp.prototype.unicodesets))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| get RegExp.prototype.unicodeSets | Supported with Limitations | [`IntrinsicCallables_RegExp_Getters_Extended.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Getters_Extended.js)<br>[`IntrinsicCallables_RegExp_ModernFlags_Basic.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_ModernFlags_Basic.js) | `test/built-ins/String/prototype/match/regexp-prototype-match-v-u-flag.js`<br>`test/built-ins/String/prototype/matchAll/regexp-prototype-matchAll-v-u-flag.js`<br>`test/built-ins/String/prototype/replace/regexp-prototype-replace-v-u-flag.js`<br>`test/built-ins/String/prototype/search/regexp-prototype-search-v-flag.js`<br>`test/built-ins/String/prototype/search/regexp-prototype-search-v-u-flag.js` | The distinct v flag sets unicodeSets, does not set unicode, and cannot coexist with u. Both Unicode modes use code-point-aware matching and empty-match advancement, including matchAll iterators. Supported v syntax includes literals, dots, ordinary character classes/ranges, and ASCII, Any, and Unicode 17 Script/Script_Extensions property escapes and complements. Supported property escapes preserve v-mode folding-before-complement and scoped i modifiers. Nested sets, intersection, subtraction, q string sets, and properties of strings are explicitly rejected with SyntaxError; other Unicode properties and complete Unicode case-folding parity remain limited. This is not complete UnicodeSets support. |

### 22.2.8.1 ([tc39.es](https://tc39.es/ecma262/#sec-lastindex))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| RegExp instance lastIndex | Supported with Limitations | [`String_RegExp_Exec_LastIndex_Global.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_Exec_LastIndex_Global.js)<br>[`String_RegExp_Exec_LastIndex_Sticky.js`](../../../tests/Jroc.Tests/String/JavaScript/String_RegExp_Exec_LastIndex_Sticky.js)<br>[`IntrinsicCallables_RegExp_Test_LastIndex_Sticky.js`](../../../tests/Jroc.Tests/IntrinsicCallables/JavaScript/IntrinsicCallables_RegExp_Test_LastIndex_Sticky.js) |  | Implemented in JavaScriptRuntime.RegExp as a numeric property. Participates in exec() and test() for both /g and /y regexes, and resets to 0 after failed sticky/global matches or when the stored start position is past the end of the input. |

