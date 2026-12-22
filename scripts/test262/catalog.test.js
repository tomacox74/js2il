'use strict';

const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const { test } = require('node:test');
const { classify, inventory } = require('./catalogBridge');

const artifacts = path.resolve(__dirname, '../../artifacts/test262/catalog-tests');
fs.mkdirSync(artifacts, { recursive: true });

function pythonTest(name, body) {
  test(name, () => {
    const directory = fs.mkdtempSync(path.join(artifacts, 'case-'));
    try {
      execFileSync('python3', ['-B', '-c', `
import sys, json, shutil
from pathlib import Path
from types import SimpleNamespace
sys.path.insert(0, str(Path("scripts/test262").resolve()))
import catalog as c
root = Path(sys.argv[1])
db = c.connect(root / "catalog.sqlite")
def fixture(p, name="test/built-ins/A/name.js", variants=("non-strict", "strict"), state="runnable"):
    db.execute("INSERT OR IGNORE INTO provenance VALUES(?,?)", (p, "{}"))
    db.execute("INSERT OR REPLACE INTO fixtures VALUES(?,?,?,?,?,?)",
               (p, name, "hash", c.canonical(variants), state, "[]"))
    db.execute("INSERT OR REPLACE INTO settings VALUES('current',?)", (p,))
    db.commit()
def result(p, v, verdict="matched", name="test/built-ins/A/name.js", finished=1):
    c.record(db, p, name, v, {"classification":{"verdict":verdict,"kind":"pass" if verdict=="matched" else "runtime-mismatch"}}, finished)
${body}
db.close()
`, directory], { cwd: path.resolve(__dirname, '../..'), stdio: 'pipe' });
    } finally {
      fs.rmSync(directory, { recursive: true, force: true });
    }
  });
}

pythonTest('requires every variant; missing and failed variants never pass', `
fixture("current")
result("current", "non-strict")
s = c.export(db, root / "export")
assert s["passing_unported"] == 0 and s["incomplete_files"] == 1
result("current", "strict", "unexpected")
s = c.export(db, root / "export")
assert s["passing_unported"] == 0 and s["incomplete_files"] == 0
assert s["runnable_scan_complete"]
result("current", "strict")
assert c.export(db, root / "export")["passing_unported"] == 1
`);

pythonTest('scan rejects nonexistent and changed compiler entry points before execution', `
fixture("current")
compiler = root / "Jroc.dll"
compiler.write_bytes(b"compiler")
db.execute("UPDATE provenance SET document=? WHERE id='current'",
           (c.canonical({"compiler_entry": "Jroc.dll"}),))
db.execute("INSERT INTO settings VALUES('root',?)", (str(root),))
db.commit()
for name, message in (("missing.dll", "existing compiler DLL"),
                      ("other.dll", "entry point changed")):
    candidate = root / name
    if name == "other.dll":
        candidate.write_bytes(b"compiler")
    try:
        c.scan(db, SimpleNamespace(jroc=str(candidate), root=str(root)))
    except ValueError as error:
        assert message in str(error), str(error)
    else:
        raise AssertionError("Invalid compiler accepted")
assert db.execute("SELECT COUNT(*) FROM results").fetchone()[0] == 0
`);

pythonTest('environment identity allows Node minor drift and ignores unrelated dotnet runtimes', `
jroc = root / "Jroc.dll"
jroc.write_bytes(b"compiler")
(root / "Jroc.runtimeconfig.json").write_text(json.dumps({
    "runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": "10.0.0"}}
}))
node_version = "v24.20.0"
runtime_list = "Microsoft.AspNetCore.App 10.0.1 [/dotnet/shared/Microsoft.AspNetCore.App]\\nMicrosoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
def fake_command(*args):
    if args == ("node", "--version"):
        return node_version
    if args == ("dotnet", "--list-runtimes"):
        return runtime_list
    raise AssertionError(args)
c.command = fake_command
release = {"ID": "ubuntu", "VERSION_ID": "24.04", "PRETTY_NAME": "Ubuntu 24.04 runner A"}
c.platform.freedesktop_os_release = lambda: release
first = c.environment(jroc)["identity"]
node_version = "v24.21.0"
runtime_list = "Microsoft.AspNetCore.App 10.0.99 [/dotnet/shared/Microsoft.AspNetCore.App]\\nMicrosoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
release = {"ID": "ubuntu", "VERSION_ID": "24.04", "PRETTY_NAME": "Ubuntu 24.04 runner B"}
assert c.environment(jroc)["identity"] == first
assert first["os_release"] == {"id": "ubuntu", "version_id": "24.04"}
release = {"ID": "ubuntu", "VERSION_ID": "22.04"}
assert c.environment(jroc)["identity"]["os_release"] != first["os_release"]
release = {"ID": "debian", "VERSION_ID": "24.04"}
assert c.environment(jroc)["identity"]["os_release"] != first["os_release"]
release = {"ID": "ubuntu", "VERSION_ID": "24.04"}
node_version = "v25.0.0"
assert c.environment(jroc)["identity"]["node"]["major"] == 25
node_version = "v24.21.0"
runtime_list = "Microsoft.AspNetCore.App 10.0.99 [/dotnet/shared/Microsoft.AspNetCore.App]\\nMicrosoft.NETCore.App 10.0.13 [/dotnet/shared/Microsoft.NETCore.App]"
assert c.environment(jroc)["identity"]["dotnet_runtime"]["selected"] == "10.0.13"
`);

pythonTest('scan compares normalized identity with useful mismatch fields', `
fixture("current")
(root / "test/built-ins/A").mkdir(parents=True)
(root / "test/built-ins/A/name.js").write_text("source")
jroc = root / "Jroc.dll"
jroc.write_bytes(b"compiler")
(root / "Jroc.runtimeconfig.json").write_text(json.dumps({
    "runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": "10.0.0"}}
}))
node_version = "v24.20.0"
runtime_list = "Microsoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
def fake_command(*args):
    if args == ("node", "--version"):
        return node_version
    if args == ("dotnet", "--list-runtimes"):
        return runtime_list
    raise AssertionError(args)
c.command = fake_command
release = {"ID": "ubuntu", "VERSION_ID": "24.04"}
c.platform.freedesktop_os_release = lambda: release
info = {"compiler_entry": "Jroc.dll",
        "binaries": c.hash_files(root, ["*.dll", "*.deps.json", "*.runtimeconfig.json"]),
        "harness": {}, "tooling": {},
        "environment_identity": c.environment(jroc)["identity"],
        "timeouts": {"runtime":1, "compile":1}}
db.execute("UPDATE provenance SET document=? WHERE id='current'", (c.canonical(info),))
for k,v in {"root":str(root), "jroc":str(jroc)}.items():
    db.execute("INSERT OR REPLACE INTO settings VALUES(?,?)", (k,v))
db.commit()
args = SimpleNamespace(db=str(root / "catalog.sqlite"), root=None, jroc=None,
                       shard=0, shards=1, limit=0, seconds=30, filter="", retry=False)
node_version = "v24.21.0"
c.scan(db,args)
node_version = "v25.0.0"
try:
    c.scan(db,args)
except ValueError as error:
    assert "node.major" in str(error), str(error)
else:
    raise AssertionError("Node major mismatch accepted")
node_version = "v24.21.0"
runtime_list = "Microsoft.NETCore.App 10.0.13 [/dotnet/shared/Microsoft.NETCore.App]"
try:
    c.scan(db,args)
except ValueError as error:
    assert "dotnet_runtime.selected" in str(error), str(error)
else:
    raise AssertionError("selected dotnet runtime mismatch accepted")
runtime_list = "Microsoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
release = {"ID": "ubuntu", "VERSION_ID": "22.04"}
try:
    c.scan(db,args)
except ValueError as error:
    assert "os_release.version_id" in str(error), str(error)
else:
    raise AssertionError("OS release mismatch accepted")
release = {"ID": "debian", "VERSION_ID": "24.04"}
try:
    c.scan(db,args)
except ValueError as error:
    assert "os_release.id" in str(error), str(error)
else:
    raise AssertionError("OS distribution mismatch accepted")
assert db.execute("SELECT COUNT(*) FROM results").fetchone()[0] == 0
`);

pythonTest('init reuses provenance across Node 24 minor changes', `
source_root = root / "upstream"
source_root.mkdir()
jroc = root / "Jroc.dll"
jroc.write_bytes(b"compiler")
(root / "Jroc.runtimeconfig.json").write_text(json.dumps({
    "runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": "10.0.0"}}
}))
node_version = "v24.20.0"
runtime_list = "Microsoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
def fake_command(*args):
    if args == ("node", "--version"):
        return node_version
    if args == ("dotnet", "--list-runtimes"):
        return runtime_list
    if args[:3] == ("git", "-C", str(source_root)) and args[3] == "status":
        return ""
    if args == ("git", "rev-parse", "HEAD"):
        return "compiler-commit"
    raise AssertionError(args)
c.command = fake_command
release = {"ID": "ubuntu", "VERSION_ID": "24.04", "IMAGE_REVISION": "old"}
c.platform.freedesktop_os_release = lambda: release
c.bridge = lambda request, timeout=None: [{
    "path": "test/built-ins/A/name.js", "sha256": "hash",
    "variants": ["default"], "state": "runnable", "reasons": []
}]
c.refresh_registrations = lambda db: None
args = SimpleNamespace(root=str(source_root), expand=False, jroc=str(jroc), timeout=1, compile_timeout=1)
c.initialize(db, args)
first = c.current(db)
c.record(db, first, "test/built-ins/A/name.js", "default",
         {"classification":{"verdict":"matched","kind":"pass"}}, 1)
node_version = "v24.21.0"
release = {"ID": "ubuntu", "VERSION_ID": "24.04", "IMAGE_REVISION": "new"}
c.initialize(db, args)
assert c.current(db) == first
assert db.execute("SELECT COUNT(*) FROM results WHERE provenance=?", (first,)).fetchone()[0] == 1
release = {"ID": "ubuntu", "VERSION_ID": "22.04", "IMAGE_REVISION": "new"}
c.initialize(db, args)
assert c.current(db) != first
assert db.execute("SELECT COUNT(*) FROM results WHERE provenance=?", (first,)).fetchone()[0] == 1
assert db.execute("SELECT COUNT(*) FROM results WHERE provenance=?", (c.current(db),)).fetchone()[0] == 0
second = c.current(db)
release = {"ID": "debian", "VERSION_ID": "24.04", "IMAGE_REVISION": "new"}
c.initialize(db, args)
assert c.current(db) not in (first, second)
assert db.execute("SELECT COUNT(*) FROM results WHERE provenance=?", (first,)).fetchone()[0] == 1
assert db.execute("SELECT COUNT(*) FROM provenance").fetchone()[0] == 3
`);

pythonTest('init rejects missing or unusable JROC runtime configs without storing provenance', `
from unittest.mock import patch
source_root = root / "upstream"
source_root.mkdir()
jroc = root / "Jroc.dll"
jroc.write_bytes(b"compiler")
config = root / "Jroc.runtimeconfig.json"
def fake_command(*args):
    if args == ("node", "--version"):
        return "v24.20.0"
    if args == ("dotnet", "--list-runtimes"):
        return "Microsoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
    if args[:3] == ("git", "-C", str(source_root)) and args[3] == "status":
        return ""
    if args == ("git", "rev-parse", "HEAD"):
        return "compiler-commit"
    raise AssertionError(args)
c.command = fake_command
c.bridge = lambda request, timeout=None: []
c.refresh_registrations = lambda db: None
args = SimpleNamespace(root=str(source_root), expand=False, jroc=str(jroc), timeout=1, compile_timeout=1)
cases = [
    (None, "missing"),
    ("{not json", "malformed"),
    ("[]", "runtimeOptions"),
    (json.dumps({"runtimeOptions": {"frameworks": [{"name": "Microsoft.AspNetCore.App", "version": "10.0.0"}]}}), "Microsoft.NETCore.App"),
    (json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": "not-a-version"}}}), "version"),
]
for content, message in cases:
    if content is None:
        config.unlink(missing_ok=True)
    else:
        config.write_text(content)
    try:
        c.initialize(db, args)
    except ValueError as error:
        assert "Jroc.runtimeconfig.json" in str(error) and message in str(error), str(error)
    else:
        raise AssertionError(f"Invalid runtime config accepted: {content!r}")
    assert db.execute("SELECT COUNT(*) FROM provenance").fetchone()[0] == 0
    assert db.execute("SELECT COUNT(*) FROM settings WHERE key='current'").fetchone()[0] == 0
config.write_text("{}")
original_read = Path.read_text
def unreadable(self, *args, **kwargs):
    if self == config:
        raise PermissionError("access denied")
    return original_read(self, *args, **kwargs)
with patch.object(Path, "read_text", unreadable):
    try:
        c.initialize(db, args)
    except ValueError as error:
        assert "Jroc.runtimeconfig.json" in str(error) and "read" in str(error), str(error)
    else:
        raise AssertionError("Unreadable runtime config accepted")
assert db.execute("SELECT COUNT(*) FROM provenance").fetchone()[0] == 0
config.write_text(json.dumps({"runtimeOptions": {"frameworks": [
    {"name": "Microsoft.AspNetCore.App", "version": "10.0.0"},
    {"name": "Microsoft.NETCore.App", "version": "10.0.0"}
]}}))
c.initialize(db, args)
assert db.execute("SELECT COUNT(*) FROM provenance").fetchone()[0] == 1
assert json.loads(db.execute("SELECT document FROM provenance").fetchone()[0])["environment_identity"]["dotnet_runtime"] == {
    "name": "Microsoft.NETCore.App", "requested": "10.0.0", "selected": "10.0.12"}
scan_args = SimpleNamespace(db=str(root / "catalog.sqlite"), root=None, jroc=None,
                            shard=0, shards=1, limit=0, seconds=30, filter="", retry=False)
c.scan(db, scan_args)
for content, message in cases:
    if content is None:
        config.unlink(missing_ok=True)
    else:
        config.write_text(content)
    try:
        c.scan(db, scan_args)
    except ValueError as error:
        assert "Jroc.runtimeconfig.json" in str(error) and message in str(error), str(error)
    else:
        raise AssertionError(f"Scan accepted invalid runtime config: {content!r}")
config.write_text(json.dumps({"runtimeOptions": {"framework": {
    "name": "Microsoft.NETCore.App", "version": "10.0.0"}}}))
try:
    c.scan(db, scan_args)
except ValueError as error:
    assert "Compiler/runtime fingerprint changed" in str(error), str(error)
else:
    raise AssertionError("Scan accepted changed runtime config")
`);

pythonTest('never combines variants across provenance; historical passes stay historical', `
fixture("old")
result("old", "non-strict")
fixture("current")
result("current", "strict")
s = c.export(db, root / "export")
assert s["passing_unported"] == s["historical_passing_unported"] == 0
result("old", "strict")
s = c.export(db, root / "export")
assert s["passing_unported"] == 0 and s["historical_passing_unported"] == 1
assert not s["complete_passing_unported_list"]
`);

pythonTest('blocked and metadata-error fixtures remain incomplete even with misleading evidence', `
fixture("current", state="blocked")
result("current", "strict")
result("current", "non-strict")
fixture("current", name="test/bad.js", variants=(), state="metadata-error")
s = c.export(db, root / "export")
assert s["incomplete_files"] == 2 and s["passing_files"] == 0
assert "metadata-error" in (root / "export/failures.csv").read_text()
`);

pythonTest('canonical and legacy registrations resolve full caller-relative paths', `
suite = root / "native/built-ins/A"
(suite / "JavaScript/nested").mkdir(parents=True)
(suite / "JavaScript/name.js").write_text("ok")
(suite / "JavaScript/nested/legacy.js").write_text("ok")
(suite / "ExecutionTests.cs").write_text('''
class ExecutionTests {
    [Fact] Task Canonical() => ExecutionTestFromFile("name");
    [Fact] Task Verbatim() => ExecutionTest(@"nested\\\\legacy");
    [Fact] Task Negative() => CompilationFailureTest("name", "error");
    // [Fact] Task Commented() => ExecutionTest("not-registered");
    [Fact] Task Missing() => ExecutionTest("missing");
}
''')
registered, warnings = c.registration_inventory(root / "native")
assert set(registered) == {"test/built-ins/A/name.js", "test/built-ins/A/nested/legacy.js"}
assert len(warnings) == 1
fixture("current")
fixture("current", name="test/built-ins/B/name.js")
for name in ("test/built-ins/A/name.js", "test/built-ins/B/name.js"):
    for v in ("strict", "non-strict"): result("current", v, name=name)
c.refresh_registrations(db, root / "native")
assert c.export(db, root / "export")["passing_unported"] == 1
assert (root / "export/passing-unported.txt").read_text() == "test/built-ins/B/name.js\\n"
`);

pythonTest('checkpoints survive reopen, deterministic sharding and exports', `
fixture("current")
result("current", "non-strict")
db.close()
db = c.connect(root / "catalog.sqlite")
assert [v for f,v in c.pending(db, "current", 0, 1)] == ["strict"]
for i in range(40): fixture("current", name=f"test/example/{i:02}.js")
shards = [{(f["path"],v) for f,v in c.pending(db, "current", i, 4)} for i in range(4)]
assert len(set.union(*shards)) == sum(map(len, shards)) == 81
c.export(db, root / "one")
c.export(db, root / "two")
assert {p.name:p.read_bytes() for p in (root / "one").iterdir()} == {p.name:p.read_bytes() for p in (root / "two").iterdir()}
`);

pythonTest('new provenance keeps global discovery cursor and never mixes current evidence', `
fixture("old", name="test/built-ins/A/name.js")
fixture("old", name="test/language/B/name.js", variants=("default",))
result("old", "non-strict", name="test/built-ins/A/name.js")
result("old", "strict", name="test/built-ins/A/name.js")
result("old", "default", name="test/language/B/name.js")
fixture("current", name="test/built-ins/A/name.js")
fixture("current", name="test/language/B/name.js", variants=("default",))
fixture("current", name="test/intl402/C/name.js", variants=("default",))
pending = [(f["path"], v) for f,v in c.pending(db, "current", 0, 1)]
assert pending[0] == ("test/intl402/C/name.js", "default")
assert ("test/built-ins/A/name.js", "non-strict") in pending[1:]
s = c.export(db, root / "export")
assert s["globally_observed_variants"] == 3
assert s["globally_unobserved_variants"] == 1
assert s["current_provenance_recorded_variants"] == 0
assert s["current_provenance_missing_variants"] == 4
assert not s["global_discovery_complete"]
assert not s["current_provenance_scan_complete"]
assert s["passing_unported"] == 0
assert s["historical_passing_unported"] == 2
`);

pythonTest('pending prefers globally unseen variants, balances areas, and shards are disjoint', `
areas = ["built-ins", "language", "intl402"]
for area in areas:
    for i in range(3):
        fixture("current", name=f"test/{area}/{i}.js", variants=("default",))
fixture("old", name="test/built-ins/0.js", variants=("default",))
fixture("old", name="test/language/0.js", variants=("default",))
result("old", "default", name="test/built-ins/0.js")
result("old", "default", name="test/language/0.js")
single = [(f["path"], v) for f,v in c.pending(db, "current", 0, 1)]
assert single[:5] == [
    ("test/built-ins/1.js", "default"),
    ("test/intl402/0.js", "default"),
    ("test/language/1.js", "default"),
    ("test/built-ins/2.js", "default"),
    ("test/built-ins/0.js", "default"),
]
assert single[-1] == ("test/language/0.js", "default")
assert single == [(f["path"], v) for f,v in c.pending(db, "current", 0, 1)]
shards = [{(f["path"], v) for f,v in c.pending(db, "current", i, 4)} for i in range(4)]
assert len(set.union(*shards)) == sum(map(len, shards)) == len(single)
`);

pythonTest('global discovery only counts matching fixture content', `
fixture("old")
result("old", "non-strict")
result("old", "strict")
db.execute("UPDATE fixtures SET sha256='old-hash' WHERE provenance='old'")
fixture("current")
db.execute("UPDATE fixtures SET sha256='current-hash' WHERE provenance='current'")
db.commit()
pending = [(f["path"], v) for f,v in c.pending(db, "current", 0, 1)]
assert pending == [("test/built-ins/A/name.js", "non-strict"), ("test/built-ins/A/name.js", "strict")]
s = c.export(db, root / "export")
assert s["globally_observed_variants"] == 0
assert s["globally_unobserved_variants"] == 2
assert not s["global_discovery_complete"]
assert s["historical_passing_unported"] == 0
`);

pythonTest('after global discovery completes pending refreshes stale current-provenance work', `
fixture("old")
result("old", "non-strict")
result("old", "strict")
fixture("current")
pending = [(f["path"], v) for f,v in c.pending(db, "current", 0, 1)]
assert pending == [("test/built-ins/A/name.js", "non-strict"), ("test/built-ins/A/name.js", "strict")]
s = c.export(db, root / "export")
assert s["global_discovery_complete"]
assert not s["current_provenance_scan_complete"]
result("current", "non-strict")
result("current", "strict")
s = c.export(db, root / "export")
assert s["current_provenance_scan_complete"]
assert s["recorded_variants"] == s["current_provenance_recorded_variants"] == 2
`);

pythonTest('merges checkpointed shards idempotently and rejects incompatible provenance', `
fixture("current")
result("current", "non-strict")
db.commit()
shutil.copyfile(root / "catalog.sqlite", root / "shard.sqlite")
other = c.connect(root / "shard.sqlite")
c.record(other, "current", "test/built-ins/A/name.js", "strict",
         {"classification":{"verdict":"matched","kind":"pass"}}, 2)
other.close()
c.merge(db, [root / "shard.sqlite"])
c.merge(db, [root / "shard.sqlite"])
assert c.export(db, root / "export")["passing_unported"] == 1
other = c.connect(root / "shard.sqlite")
other.execute("UPDATE settings SET value='wrong' WHERE key='current'")
other.commit()
other.close()
try: c.merge(db, [root / "shard.sqlite"])
except ValueError: pass
else: raise AssertionError("incompatible merge accepted")
`);

pythonTest('bounded scan resumes and cleans per-case outputs; runner errors are checkpointed', `
fixture("current")
(root / "test/built-ins/A").mkdir(parents=True)
(root / "test/built-ins/A/name.js").write_text("source")
(root / "Jroc.dll").write_text("binary")
(root / "Jroc.runtimeconfig.json").write_text(json.dumps({
    "runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": "10.0.0"}}
}))
db.execute("UPDATE fixtures SET sha256=?", (c.digest(b"source"),))
info = {"compiler_entry": "Jroc.dll", "binaries": c.hash_files(root, ["*.dll", "*.deps.json", "*.runtimeconfig.json"]), "harness": {}, "tooling": {},
        "environment": {}, "timeouts": {"runtime":1, "compile":1}}
db.execute("UPDATE provenance SET document=?", (c.canonical(info),))
for k,v in {"root":str(root), "jroc":str(root / "Jroc.dll")}.items():
    db.execute("INSERT INTO settings VALUES(?,?)", (k,v))
db.commit()
c.environment = lambda jroc=None: {}
c.command = lambda *args: "Microsoft.NETCore.App 10.0.12 [/dotnet/shared/Microsoft.NETCore.App]"
calls = []
def fake(request, timeout):
    calls.append(request["variant"])
    output = Path(request["output"])
    output.mkdir()
    (output / "large.dll").write_text("compiled")
    if request["variant"] == "strict": raise RuntimeError("synthetic failure")
    return {"classification":{"verdict":"matched","kind":"pass"}}
c.bridge = fake
args = SimpleNamespace(db=str(root / "catalog.sqlite"), root=None, jroc=None,
                       shard=0, shards=1, limit=1, seconds=30, filter="", retry=False)
c.scan(db,args)
c.scan(db,args)
c.scan(db,args)
assert calls == ["non-strict", "strict"]
assert db.execute("SELECT count(*) FROM results").fetchone()[0] == 2
assert not list(root.glob("catalog-work-*"))
assert c.export(db, root / "export")["passing_unported"] == 0
`);

test('metadata parser errors are per fixture, without changing source semantics', () => {
  const directory = fs.mkdtempSync(path.join(artifacts, 'metadata-'));
  try {
    const bad = '/*---\nnot yaml\n---*/\n';
    const good = '/*---\ndescription: valid\n---*/\nassert.sameValue(1, 1);\n';
    fs.writeFileSync(path.join(directory, 'bad.js'), bad);
    fs.writeFileSync(path.join(directory, 'good.js'), good);
    assert.equal(classify(directory, 'bad.js', {}).state, 'metadata-error');
    assert.deepEqual(classify(directory, 'good.js', {}).variants, ['non-strict', 'strict']);
    assert.equal(fs.readFileSync(path.join(directory, 'good.js'), 'utf8'), good);
  } finally {
    fs.rmSync(directory, { recursive: true, force: true });
  }
});

test('full tracked inventory includes excluded areas and refuses missing sparse files', () => {
  const directory = fs.mkdtempSync(path.join(artifacts, 'inventory-'));
  const git = (...args) => execFileSync('git', ['-C', directory, ...args], { encoding: 'utf8' }).trim();
  try {
    for (const [area, reference] of [
      ['built-ins', 'esid: null'], ['annexB', 'es5id: 19.1'], ['intl402', 'es6id: false'],
    ]) {
      fs.mkdirSync(path.join(directory, 'test', area), { recursive: true });
      fs.writeFileSync(path.join(directory, 'test', area, 'example.js'),
        `/*---\ndescription: inventory\n${reference}\n---*/`);
    }
    git('init', '--quiet');
    git('add', 'test');
    git('-c', 'user.name=Catalog test', '-c', 'user.email=catalog@example.invalid',
      '-c', 'commit.gpgsign=false', 'commit', '--quiet', '-m', 'Synthetic pinned inventory');
    const pin = { upstream: { commit: git('rev-parse', 'HEAD') }, excludedFromMvp: ['test/annexB/**'] };
    const rows = inventory(directory, pin);
    assert.equal(rows.length, 3);
    assert.equal(rows.find(r => r.path.includes('annexB')).state, 'blocked');
    assert.deepEqual(rows.map(r => r.metadata.specification.raw_identifiers),
      [{ es5id: 19.1 }, { esid: null }, { es6id: false }]);
    assert.ok(rows.every(r => r.metadata.specification.reference_state === 'ambiguous'));
    assert.throws(() => inventory(directory, { ...pin, upstream: { commit: 'wrong' } }), /pinned/);
    fs.unlinkSync(path.join(directory, 'test/intl402/example.js'));
    assert.throws(() => inventory(directory, pin), /ENOENT/);
  } finally {
    fs.rmSync(directory, { recursive: true, force: true });
  }
});
