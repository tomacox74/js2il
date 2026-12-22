"""Offline source inventory, pinned identities, and stale native batches."""
from collections import Counter
from contextlib import redirect_stderr, redirect_stdout
from dataclasses import asdict
import hashlib
from io import StringIO
import json
import os
from pathlib import Path
import sys
import shutil
import tempfile
from types import SimpleNamespace
import unittest
from unittest.mock import patch

from scripts.test262 import nativeRegistrations as native
from scripts.test262.central import cli, commands, inventory
from scripts.test262.central.client import identity
from test_native_scope import Coordinator


CONST = "test/language/statements/const/dstr/"
ASSIGN = "test/language/expressions/assignment/dstr/"
LEGACY = "language/expressions/assignment/destructuring"
INCIDENT = sorted(
    [CONST + name + ".js" for name in (
        "ary-init-iter-no-close", "ary-name-iter-val",
        "ary-ptrn-elem-ary-elem-init", "ary-ptrn-elem-ary-elem-iter",
        "ary-ptrn-elem-ary-elision-init", "ary-ptrn-elem-ary-elision-iter",
        "ary-ptrn-elem-ary-empty-init", "ary-ptrn-elem-ary-empty-iter",
        "ary-ptrn-elem-ary-rest-init", "ary-ptrn-elem-ary-rest-iter",
        "ary-init-iter-close", "ary-init-iter-get-err-array-prototype",
    )]
    + [f"{ASSIGN}array-{shape}-val-{kind}.js"
       for shape in ("elision", "empty") for kind in ("array", "bool", "num", "string", "undef")]
)


def write(root, relative, data):
    path = root / relative
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(data)
    return path


def generate(repo, upstream, pin, paths):
    class SealedCoordinator(Coordinator):
        def read(self, table, filters=None):
            if table == "batch_evidence":
                fixture_id = filters["fixture_id"]
                return [{"fixture_id": fixture_id, "variant": variant, "observation_id": f"{fixture_id}-{variant}"}
                        for variant in ("non-strict", "strict")]
            return super().read(table, filters)

    fixtures = {
        identity("corpus", path): {"upstream_path": path, "content_sha256": "\\x" + digest(upstream / path)}
        for path in paths
    }
    client = SealedCoordinator(fixtures)
    context = {"revision": "source", "run": "run", "provenance": "provenance",
               "identity": {"upstream": {"commit": pin}, "binaries": {}, "harness": {},
                            "environment_identity": {}, "capabilities": {}}}
    with tempfile.TemporaryDirectory() as directory:
        args = SimpleNamespace(cache=str(Path(directory) / "generation.sqlite"), root=str(upstream), output=None)
        with patch.object(commands, "git", return_value="source"), patch.object(commands, "REPO", repo):
            generated = commands.generate_from_view(client, args, context, "01ed210e-f463-51e7-81cc-c4483d7afbcb")
    if client.tables:
        raise AssertionError("Generation modified the sealed catalogue evidence")
    return generated


class NativeRegistrationTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.repo = Path(tmp.name)
        self.root = self.repo / native.NATIVE_ROOT

    def test_literal_calls_comments_skips_and_bad_local_paths(self):
        source = r'''
class Examples
{
    [Fact] Task Ordinary() => ExecutionTestFromFile("nested\\ordinary");
    [Fact] Task Verbatim() => ExecutionTest(@"nested\verbatim");
    [Fact] Task Quoted() => ExecutionTest(@"nested/with""quote");
    [Fact] Task Negative() => CompilationFailureTest("nested/negative", "quoted // text");
    [Fact(Skip = "why")] Task Skipped() => ExecutionTest("skipped");
    // [Fact] Task Ignored() => ExecutionTest("line-comment");
    /* [Fact] Task Block() => ExecutionTest(@"block-comment"); */
    [Fact] Task Missing() => ExecutionTest("absent");
    [Fact] Task Invalid() => ExecutionTest(@"..\outside");
    [Fact] Task Dynamic() => ExecutionTest(name);
}
'''
        write(self.root, "built-ins/Examples/Examples.cs", source.encode())
        for name in ("nested/ordinary", "nested/verbatim", 'nested/with"quote', "nested/negative", "skipped", "module_FIXTURE"):
            write(self.root, f"built-ins/Examples/JavaScript/{name}.js", b"data")
        records, errors = native.inventory(self.root)
        self.assertEqual({(r.upstream_path, r.kind) for r in records}, {
            (f"test/built-ins/Examples/{name}.js", kind)
            for name, kind in [
                ("nested/ordinary", "native"), ("nested/verbatim", "native"), ('nested/with"quote', "native"),
                ("nested/negative", "native"), ("skipped", "native-skipped"),
            ]
        })
        self.assertEqual(len(errors), 3)
        self.assertTrue(any("missing-local:" in e and "absent.js" in e for e in errors))
        self.assertTrue(any("invalid local fixture path" in e for e in errors))
        self.assertTrue(any("nonliteral native registration" in e for e in errors))

    def test_alias_requires_full_path_exact_bytes_and_unambiguous_pin(self):
        call = native.Call(f"{LEGACY}/ExecutionTests.cs", "name", False)
        unknown = native.Call("language/expressions/assignment/destructuring-other/Tests.cs", "name", False)
        local = write(self.root, f"{LEGACY}/JavaScript/name.js", b"expected")
        write(self.root, "language/expressions/assignment/destructuring-other/JavaScript/name.js", b"expected")
        path = ASSIGN + "name.js"
        direct = f"test/{LEGACY}/name.js"
        blob = native.git_blob(b"expected")
        for case, tree, caller, diagnostic in (
            ("missing", {}, call, "missing-upstream"),
            ("ambiguous", {path: blob, direct: blob}, call, "ambiguous-alias"),
            ("basename", {"test/elsewhere/name.js": blob}, call, "missing-upstream"),
            ("unknown", {path: blob}, unknown, "missing-upstream"),
            ("different-bytes", {path: native.git_blob(b"actual")}, call, "content-mismatch"),
        ):
            with self.subTest(case=case):
                records, errors = native.inventory(self.root, tree, calls=[caller])
                self.assertEqual(records, [])
                self.assertRegex(errors[0], f"^{diagnostic}: .*name.js")
        rows, errors = native.inventory(self.root, {path: blob}, calls=[call])
        self.assertEqual(errors, [])
        self.assertEqual([(r.upstream_path, r.local_path, r.sha256) for r in rows], [
            (path, local.relative_to(self.root).as_posix(), hashlib.sha256(b"expected").hexdigest())
        ])
        local_key = local.relative_to(self.root).as_posix()
        other_blob = native.git_blob(b"actual")
        reviewed, errors = native.inventory(self.root, {path: other_blob},
                                           {local_key: (path, digest(local), other_blob)}, calls=[call])
        self.assertEqual(errors, [])
        self.assertEqual([r.kind for r in reviewed], ["local-only"])
        self.assertEqual(inventory.registration_records(reviewed, self.repo, {}, "corpus", {}, {}), [])

    def test_central_projection_rejects_unverified_fixture_id_and_digest(self):
        path = ASSIGN + "name.js"
        row = native.Registration("caller.cs", f"{LEGACY}/JavaScript/name.js", path, "digest", "native")
        fixture_id = identity("corpus", path)
        for case, ids, digests in (
            ("missing-id", {}, {path: "digest"}),
            ("wrong-id", {path: "wrong"}, {path: "digest"}),
            ("wrong-digest", {path: fixture_id}, {path: "mismatch"}),
        ):
            with self.subTest(case=case), self.assertRaisesRegex(ValueError, "corpus-identity-mismatch: caller.cs"):
                inventory.registration_records([row], self.repo, {}, "corpus", ids, digests)

    def test_explicit_module_dependency_is_not_a_standalone_registration(self):
        call = native.Call("language/module-code/Tests.cs", "sibling_FIXTURE", False)
        path = "test/language/module-code/sibling_FIXTURE.js"
        write(self.root, "language/module-code/JavaScript/sibling_FIXTURE.js", b"export {};")
        rows, errors = native.inventory(self.root, {path: native.git_blob(b"export {};")}, calls=[call])
        self.assertEqual(rows, [])
        self.assertEqual(errors, [f"dependency-registered-as-test: {call.source}: "
                                  f"language/module-code/JavaScript/sibling_FIXTURE.js -> {path}"])

    def test_mixed_generation_only_counts_new_and_conflict_never_writes(self):
        parent = "language/statements/const"
        existing, new = [f"test/{parent}/{name}.js" for name in ("existing", "added")]
        upstream = self.repo / "upstream"
        for path in (existing, new):
            write(upstream, path, b"assert.sameValue(1, 1);\n")
        source = write(self.root, f"{parent}/JavaScript/existing.js", b"conflicting bytes")
        write(self.root, f"{parent}/ExecutionTests.cs", b'[Fact] Task Existing() => ExecutionTest("existing");')
        with self.assertRaisesRegex(ValueError, "existing-registration-conflict:.*ExecutionTests.cs.*existing.js"):
            generate(self.repo, upstream, "pin", [existing, new])
        self.assertFalse((self.root / parent / "JavaScript/added.js").exists())
        source.write_bytes((upstream / existing).read_bytes())
        conformance = write(self.repo, "docs/ECMA262/Test262Conformance.md", b"""\
| **Total** | 10 | 1 | 0 | 11 | **90.91%** |
| Language syntax and semantics | 10 | 1 | 0 | 11 | **90.91%** |
| `statements` | 10 | 1 | 0 | 11 | **90.91%** |
## Statement and Declaration Features
| `const` | 10 | 1 | 0 | 11 | **90.91%** |
""")
        before = conformance.read_bytes()
        with self.assertRaisesRegex(ValueError, r"Coverage row would become inconsistent: \*\*Total\*\*"):
            generate(self.repo, upstream, "pin", [existing, new])
        self.assertEqual(conformance.read_bytes(), before)
        self.assertFalse((self.root / parent / "JavaScript/added.js").exists())
        conformance.write_bytes(before.replace(b"1 | 0 | 11 | **90.91%", b"1 | 1 | 12 | **83.33%"))
        write(self.repo, "docs/ECMA262/Index.md", b"""\
| Verified passing | 10 | **83.33%** |
| Known unsupported | 1 | 8.33% |
| No published result | 1 | 8.33% |
| **Total applicable ECMA-262 tests** | **12** | **100.00%** |
""")
        write(self.repo, "CHANGELOG.md", b"## Unreleased\n\n")
        result = generate(self.repo, upstream, "pin", [existing, new])
        self.assertEqual(result["accepted"], [new])
        self.assertEqual(result["already_registered"], [existing])
        self.assertIn(b"| **Total** | 11 | 1 | 0 | 12 | **91.67%** |", conformance.read_bytes())
        self.assertEqual((self.root / parent / "JavaScript/added.js").read_bytes(), (upstream / new).read_bytes())


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


@unittest.skipUnless(os.getenv("TEST262_REGISTRATION_ROOT") and os.getenv("TEST262_REGISTRATION_MANIFEST"),
                     "requires the full pinned upstream checkout and Roslyn manifest")
class ActualNativeRegistrationTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root = native.REPO / native.NATIVE_ROOT
        cls.upstream = Path(os.environ["TEST262_REGISTRATION_ROOT"])
        cls.pin = json.loads((native.REPO / native.PIN).read_text())["upstream"]["commit"]
        cls.tree = native.pinned_tree(cls.upstream, cls.pin)
        cls.calls, errors = native.discover(cls.root)
        cls.expected = [native.Call(**r) for r in json.loads(Path(os.environ["TEST262_REGISTRATION_MANIFEST"]).read_text())]
        cls.rows, issues = native.inventory(cls.root, cls.tree, native.load_exceptions(native.REPO), calls=cls.calls)
        if errors or issues:
            raise AssertionError("\n".join(errors + issues))
        cls.incident_rows = [r for r in cls.rows if r.upstream_path in INCIDENT]

    def test_actual_22_reconcile_with_pinned_digests_and_are_not_selected(self):
        self.assertEqual(native.reconcile(self.calls, self.expected, self.rows, self.tree), [])
        self.assertEqual(Counter(r.upstream_path for r in self.incident_rows), Counter(INCIDENT))
        for row in self.incident_rows:
            self.assertEqual(row.kind, "native")
            expected_dir = LEGACY if row.upstream_path.startswith(ASSIGN) else "language/statements/const"
            self.assertTrue(row.local_path.startswith(expected_dir + "/JavaScript/"), row.location)
            self.assertEqual(row.sha256, digest(self.upstream / row.upstream_path), row.location)

        new = "test/language/statements/const/new.js"
        paths = INCIDENT + [new]
        ids = {path: identity("corpus", path) for path in paths}
        digests = {r.upstream_path: digest(self.upstream / r.upstream_path) for r in self.incident_rows}
        client = Coordinator()
        records = inventory.registration_records(self.incident_rows, self.upstream, self.tree, "corpus", ids, digests)
        snapshot = inventory.registrations(client, "repo", "source", records)
        self.assertEqual({r["fixture_id"] for r in records}, {ids[path] for path in INCIDENT})
        self.assertEqual(inventory.registrations(Coordinator(), "repo", "source", records), snapshot)
        normalized = [{"path": path, "sha256": digests.get(path, "new-digest"),
                       "variants": [{"variant": v} for v in ("non-strict", "strict")]} for path in paths]
        prepared = dict(source="source", corpus="corpus", ids=ids, snapshot=snapshot, pid="provenance", doc={},
                        normalized=normalized, eligibility=[{"fixture_id": ids[p], "eligibility": "runnable"} for p in paths])
        with tempfile.TemporaryDirectory() as directory:
            args = cli.parser().parse_args(["--repository", "repo", "--producer", "producer", "prepare", "--kind", "native",
                                           "--root", str(self.upstream), "--revision", "source", "--run-key", "run",
                                           "--budget-key", "run", "--output", str(Path(directory) / "context.json")])
            with patch.object(commands, "start_run", return_value="run"), patch.object(commands, "git", return_value=""), \
                    patch.object(commands, "github_validation", return_value={"id": 1}), \
                    patch.object(commands, "current_master", return_value="source"):
                result = commands.prepare_from_inventory(client, args, prepared)
        self.assertEqual(result["candidate_ids"], [ids[new]])
        self.assertEqual(result["recovery"]["queued_variants"], 2)

    def test_actual_omitted_call_and_altered_fixture_fail_reconciliation(self):
        row = next(r for r in self.incident_rows if r.upstream_path.startswith(ASSIGN))
        calls = [c for c in self.calls if native.path_parts(c, self.tree)[0] != row.local_path]
        rows = [r for r in self.rows if r != row]
        diagnostics = native.reconcile(calls, self.expected, rows, self.tree)
        self.assertIn(f"omitted-call: {row.location}", diagnostics)
        self.assertIn(f"missing-registration: {row.location}", diagnostics)
        with tempfile.TemporaryDirectory() as directory:
            repo = Path(directory)
            dest = repo / native.NATIVE_ROOT
            original = self.root / row.local_path
            call = next(c for c in self.expected if native.path_parts(c, self.tree)[0] == row.local_path)
            write(dest, call.source, f'[Fact] Task Fixture() => ExecutionTest("{call.name}");'.encode())
            fixture = write(dest, row.local_path, original.read_bytes())
            write(repo, native.PIN, (native.REPO / native.PIN).read_bytes())
            manifest = write(repo, "manifest.json", json.dumps([asdict(call)]).encode())
            argv = ["nativeRegistrations.py", "--upstream", str(self.upstream), "--manifest", str(manifest)]
            diagnostics = StringIO()
            with patch.object(native, "REPO", repo), patch.object(sys, "argv", argv), \
                    redirect_stdout(StringIO()), redirect_stderr(diagnostics):
                native.main()
                fixture.write_bytes(original.read_bytes() + b"\n")
                with self.assertRaises(SystemExit) as caught:
                    native.main()
            self.assertEqual(caught.exception.code, 1)
            self.assertIn(f"content-mismatch: {row.location}", diagnostics.getvalue())

    def test_actual_sealed_batch_dry_run_preserves_published_totals(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        repo = Path(directory.name)
        root = repo / native.NATIVE_ROOT
        by_caller = {}
        for row in self.incident_rows:
            local = self.root / row.local_path
            write(root, row.local_path, local.read_bytes())
            name = local.relative_to((self.root / row.caller).parent / "JavaScript").as_posix().removesuffix(".js")
            tests = by_caller.setdefault(row.caller, [])
            tests.append(f'[Fact] Task Test{len(tests)}() => ExecutionTest("{name}");')
        for caller, tests in by_caller.items():
            write(root, caller, "\n".join(tests).encode())
        for relative in (native.PIN, Path("docs/ECMA262/Index.md"), Path("CHANGELOG.md")):
            write(repo, relative, (native.REPO / relative).read_bytes())
        write(repo, "docs/ECMA262/Test262Conformance.md",
              b"| **Total** | 46,708 | 1,533 | 0 | 48,241 | **96.82%** |\n")
        before = {p: digest(p) for p in repo.rglob("*") if p.is_file()}
        first = generate(repo, self.upstream, self.pin, INCIDENT)
        self.assertEqual(first, generate(repo, self.upstream, self.pin, INCIDENT))
        self.assertEqual(first["already_registered"], INCIDENT)
        self.assertEqual(first["accepted"], [])
        self.assertEqual(first["copied"], [])
        self.assertEqual(first["file_hashes"], {})
        self.assertEqual({p: digest(p) for p in repo.rglob("*") if p.is_file()}, before)
