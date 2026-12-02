<!-- AUTO-GENERATED: generateEcma262SectionMarkdown.js -->

# Section 14.16: The debugger Statement

[Back to Section14](Section14.md) | [Back to Index](../Index.md)

> Last generated (UTC): 2026-12-02T00:17:11Z

| Clause | Title | Status | Link |
|---:|---|---|---|
| 14.16 | The debugger Statement | Supported | [tc39.es](https://tc39.es/ecma262/#sec-debugger-statement) |

## Subclauses

| Clause | Title | Status | Spec |
|---:|---|---|---|
| 14.16.1 | Runtime Semantics: Evaluation | Supported | [tc39.es](https://tc39.es/ecma262/#sec-debugger-statement-runtime-semantics-evaluation) |

## Support

Feature-level support tracking with repo test references and optional test262 evidence.

### 14.16 ([tc39.es](https://tc39.es/ecma262/#sec-debugger-statement))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| Statement syntax parse-negative conformance expansion | Supported with Limitations | `tests/Jroc.Test262.Tests/language/statements/StatementSyntaxConformance8BatchParseTests.cs` | `test/language/statements/debugger/expression.js` | The native Test262 harness verifies 1 additional pinned parse-negative statement fixtures (1 `debugger`). All 2 metadata-selected variants passed the catalog preflight under one current compiler provenance; no compiler, runtime, or harness changes were required. |

### 14.16.1 ([tc39.es](https://tc39.es/ecma262/#sec-debugger-statement-runtime-semantics-evaluation))

| Feature name | Status | Test scripts | test262 evidence | Notes |
|---|---|---|---|---|
| debugger statement | Supported |  | `test/language/statements/debugger/statement.js` | The statement parses in statement position and completes normally. JROC does not provide a host debugger hook for this statement. |

