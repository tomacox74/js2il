"""Resolve native registration callers and reconcile them with the pinned corpus."""

import argparse
from collections import Counter
from dataclasses import dataclass
import hashlib
import json
from pathlib import Path
import re
import subprocess


REPO = Path(__file__).resolve().parents[2]
NATIVE_ROOT = Path("tests/Jroc.Test262.Tests")
PIN = Path("tests/test262/test262.pin.json")
EXCEPTIONS = Path("scripts/test262/nativeRegistrationExceptions.tsv")
ALIASES = {
    "test/language/expressions/assignment/destructuring/": "test/language/expressions/assignment/dstr/",
}
METHODS = r"ExecutionTestFromFile|ExecutionTest|CompilationFailureTest"
LEXEMES = re.compile(
    r'//[^\n]*|/\*[\s\S]*?\*/'
    r'|(?P<raw>\$*(?P<quotes>"{3,})[\s\S]*?(?P=quotes))'
    r'|(?P<verbatim>@\"(?:\"\"|[^\"])*\")'
    r'|(?P<ordinary>"(?:\\[^\n]|[^"\\\n])*")'
    r"|'(?:\\[^\n]|[^'\\\n])*'"
)
ESCAPE = re.compile(r"\\(?:u[0-9a-fA-F]{4}|U[0-9a-fA-F]{8}|x[0-9a-fA-F]{1,4}|.)")
ESCAPES = dict(zip("'\"\\0abefnrtv", "'\"\\\0\a\b\x1b\f\n\r\t\v"))
FACT = re.compile(r"\[\s*(?:Fact|Theory)(?:Attribute)?\b(?P<options>[^]]*)\]")
CALL = re.compile(rf"\b(?:{METHODS})\s*\(\s*(?:testName\s*:\s*)?(?P<argument>.)", re.S)
DECLARATION = re.compile(r"string\s+testName\b")
ARGUMENT_END = re.compile(r"\s*[,)]")
SUPPORT = re.compile(r"[^/]*_FIXTURE\.js$", re.I)


@dataclass(frozen=True, order=True)
class Call:
    source: str
    name: str
    skipped: bool


@dataclass(frozen=True)
class Registration:
    caller: str
    local_path: str
    upstream_path: str
    sha256: str
    kind: str

    @property
    def location(self):
        return f"{self.caller}: {self.local_path} -> {self.upstream_path}"


def decode_literal(token):
    if token.startswith('@'):
        return token[2:-1].replace('""', '"')

    def unescape(match):
        code = match[0][1:]
        if code[0] in "uUx":
            return chr(int(code[1:], 16))
        return ESCAPES[code]

    return ESCAPE.sub(unescape, token[1:-1])


def discover(root):
    calls, errors = [], []
    for source in sorted(root.rglob("*.cs")):
        relative = source.relative_to(root)
        if (relative.as_posix() == "Test262FolderAssemblyCacheTests.cs" or relative.parts[0] == "Integration"
                or {"bin", "obj"}.intersection(relative.parts)):
            continue
        text = source.read_text(encoding="utf-8-sig")
        strings = {}

        def mask(match):
            if match.lastgroup in ("verbatim", "ordinary") and not (match.start() and text[match.start() - 1] == "$"):
                strings[match.start()] = match[0]
                return "@" + " " * (len(match[0]) - 1)
            return " " * len(match[0])

        code = LEXEMES.sub(mask, text)
        facts = iter(FACT.finditer(code))
        next_fact = next(facts, None)
        fact = None
        for call in CALL.finditer(code):
            while next_fact and next_fact.end() <= call.start():
                fact, next_fact = next_fact, next(facts, None)
            if fact is None:
                continue
            pos = call.start("argument")
            token = strings.get(pos)
            if token is None and DECLARATION.match(code, pos):
                continue  # A fixture helper declaration, not an invocation.
            if token is None or not ARGUMENT_END.match(code, pos + len(token)):
                errors.append(f"{relative}:{text.count(chr(10), 0, pos) + 1}: nonliteral native registration")
                continue
            try:
                name = decode_literal(token)
            except (KeyError, ValueError):
                errors.append(f"{relative}: invalid C# fixture literal {token!r}")
                continue
            skipped = bool(re.search(r"\bSkip\s*=\s*(?!\s|null\b)", fact["options"]))
            calls.append(Call(relative.as_posix(), name, skipped))
    return calls, errors


def path_parts(call, tree):
    name = call.name.replace("\\", "/")
    if any(part in ("", ".", "..") for part in name.split("/")) or re.search(r'[:\x00-\x1f]', name):
        raise ValueError(f"{call.source}: invalid local fixture path {call.name!r}")
    parent = Path(call.source).parent
    local = (parent / "JavaScript" / (name + ".js")).as_posix()
    logical = "test/" + (parent / (name + ".js")).as_posix()
    alias = next((target + logical[len(prefix):] for prefix, target in ALIASES.items()
                  if logical.startswith(prefix)), logical)
    if tree is None or alias == logical:
        return local, logical, logical
    if logical in tree:
        if alias in tree:
            raise ValueError(f"ambiguous-alias: {call.source}: {local} -> {alias} (also pinned at {logical})")
        return local, logical, logical
    return local, logical, alias


def git_blob(data):
    return hashlib.sha1(f"blob {len(data)}\0".encode() + data).hexdigest()


def pinned_tree(upstream, pin):
    def git(*args):
        return subprocess.check_output(["git", "-C", str(upstream), *args])

    if git("rev-parse", "HEAD").decode().strip() != pin:
        raise ValueError(f"Upstream checkout must be at pinned revision {pin}: {upstream}")
    entries = (entry.split(b"\t", 1) for entry in git("ls-tree", "-rz", pin, "--", "test").split(b"\0") if entry)
    tree = {path.decode(): info.split()[2].decode() for info, path in entries if info.startswith(b"100")}
    if not tree:
        raise ValueError(f"Empty pinned Test262 tree at {pin}")
    return tree


def load_exceptions(root):
    path = root / EXCEPTIONS
    if not path.is_file():
        return {}
    result = {}
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        if line and not line.startswith("#"):
            columns = line.split("\t")
            if len(columns) != 4:
                raise ValueError(f"{path}:{number}: expected four tab-separated columns")
            local, upstream, digest, blob = columns
            if not re.fullmatch(r"[0-9a-f]{64}", digest) or not re.fullmatch(r"[0-9a-f]{40}|-", blob):
                raise ValueError(f"{path}:{number}: invalid exception digests for {local} -> {upstream}")
            if local in result:
                raise ValueError(f"Duplicate native registration exception: {local}")
            result[local] = (upstream, digest, blob)
    return result


def inventory(root, tree=None, exceptions=None, *, calls=None):
    """Return registration facts and diagnostics; tree=None is for partial MVP caches."""
    calls, errors = discover(root) if calls is None else (calls, [])
    if exceptions is None:
        exceptions = {}
    records = {}
    for call in sorted(set(calls)):
        try:
            local, logical, expected = path_parts(call, tree)
        except ValueError as error:
            errors.append(str(error))
            continue
        location = f"{call.source}: {local} -> {expected}"
        file = root / local
        if not file.is_file():
            errors.append(f"missing-local: {location}")
            continue
        if not file.resolve().is_relative_to(root.resolve()):
            errors.append(f"invalid-local: {location} (outside native suite)")
            continue
        data = file.read_bytes()
        digest = hashlib.sha256(data).hexdigest()
        kind = "native-skipped" if call.skipped else "native"
        if tree is not None:
            blob = tree.get(expected, "-")
            if SUPPORT.fullmatch(Path(expected).name):
                errors.append(f"dependency-registered-as-test: {location}")
                continue
            if (not call.skipped or logical != expected) and git_blob(data) != blob:
                if call.skipped or exceptions.get(local) != (expected, digest, blob):
                    category = "missing-upstream" if blob == "-" else "content-mismatch"
                    errors.append(f"{category}: {location} (local SHA256 {digest}, pinned blob {blob})")
                    continue
                # Preserve direct-path adaptations, but never match a move on name alone.
                kind = "local-only" if blob == "-" or logical != expected else "native-adapted"
        row = Registration(call.source, local, expected, digest, kind)
        key = (expected, call.source, kind)
        if key in records and records[key] != row:
            errors.append(f"ambiguous-local: {location} (also registered from {records[key].local_path})")
            continue
        records[key] = row
    return list(records.values()), errors


def reconcile(calls, expected_calls, records, tree):
    """Compare the independent source manifest, then require one inventory fact per caller/path."""
    actual = Counter(calls)
    expected = Counter(expected_calls)
    errors = []
    for category, missing in (("omitted-call", expected - actual), ("unexpected-call", actual - expected)):
        for call in sorted(missing):
            try:
                local, _, path = path_parts(call, tree)
                errors.append(f"{category}: {call.source}: {local} -> {path}")
            except ValueError as error:
                errors.append(f"{category}: {error}")
    keys = {(r.caller, r.local_path, r.upstream_path, r.kind == "native-skipped") for r in records}
    for call in sorted(expected):
        try:
            local, _, path = path_parts(call, tree)
        except ValueError:
            continue  # Reported by inventory.
        if (call.source, local, path, call.skipped) not in keys:
            errors.append(f"missing-registration: {call.source}: {local} -> {path}")
    return errors


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--upstream", required=True, type=Path)
    parser.add_argument("--manifest", required=True, type=Path, help="Independent Roslyn source manifest")
    args = parser.parse_args()
    root = REPO / NATIVE_ROOT
    pin = json.loads((REPO / PIN).read_text())["upstream"]["commit"]
    tree = pinned_tree(args.upstream, pin)
    calls, discovery_errors = discover(root)
    records, errors = inventory(root, tree, load_exceptions(REPO), calls=calls)
    expected = [Call(**row) for row in json.loads(args.manifest.read_text())]
    errors = discovery_errors + errors + reconcile(calls, expected, records, tree)
    if errors:
        parser.exit(1, "\n".join(errors) + "\n")
    print(f"Reconciled {len(calls):,} native calls against {pin}: {dict(sorted(Counter(r.kind for r in records).items()))}")


if __name__ == "__main__":
    main()
