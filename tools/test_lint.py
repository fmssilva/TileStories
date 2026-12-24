#!/usr/bin/env python3
"""Test lint without Unity: a print walk runs only when named, so a domain's suite never re-takes its prints.

python tools/test_lint.py --prints      exit 1 on a finding (U-TEST-SPEED)

A print walk = a `[Test]`/`[UnityTest]` under Framework/**/Tests/ named `Prints_*`, `PrintWalk_*` or `Print_*`, or one whose
body writes captures (a Print/Shot/Capture helper, ScreenCapture, EncodeToPNG) and asserts nothing (`Assert.Pass` is not an
assert). It carries `[Explicit("print walk")]` (any Explicit reason passes); its behaviour asserts live in a normal test.
"""
import argparse
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
FW = ROOT / "TileStories" / "Assets" / "Framework"

METHOD = re.compile(r"^[ \t]*(?:(?:public|private|internal|protected|static|async)\s+)*(?:IEnumerator|void|Task)\s+(\w+)\s*\(", re.M)
TEST_ATTR = re.compile(r"\b(?:Test|UnityTest|TestCase|TestCaseSource)\b")
EXPLICIT = re.compile(r"\bExplicit\b")
PRINT_NAME = re.compile(r"^Print(?:s|Walk)?_")
CAPTURE = re.compile(r"\b(?:Print|PrintLooks|PrintAll|Shot|Capture|Snapshot)\s*\(|\bScreenCapture\.|\.EncodeToPNG\s*\(")
ASSERT = re.compile(r"\b(?:Assert\.(?!Pass\b)\w+|StringAssert\.|CollectionAssert\.|LogAssert\.|Expect\s*\()")


def strip_comments(src):
    """The source with // and /* */ comments blanked (line count kept), strings left alone."""
    out, i, n = [], 0, len(src)
    while i < n:
        c = src[i]
        if c == '"':
            j = i + 1
            while j < n and src[j] != '"':
                j += 2 if src[j] == "\\" else 1
            out.append(src[i:j + 1])
            i = j + 1
        elif src.startswith("//", i):
            j = src.find("\n", i)
            j = n if j < 0 else j
            i = j
        elif src.startswith("/*", i):
            j = src.find("*/", i + 2)
            j = n if j < 0 else j + 2
            out.append("\n" * src.count("\n", i, j))
            i = j
        else:
            out.append(c)
            i += 1
    return "".join(out)


def attributes_above(src, at):
    """The attribute lines right above the method starting at offset `at`, joined."""
    lines = src[:src.rfind("\n", 0, at) + 1].split("\n")[:-1]
    got = []
    for line in reversed(lines):
        s = line.strip()
        if s.startswith("["):
            got.append(s)
        elif s == "" and not got:
            continue
        else:
            break
    return " ".join(reversed(got))


def body_of(src, at):
    """The method's body from its first `{` to the matching `}`."""
    i = src.find("{", at)
    if i < 0:
        return ""
    depth = 0
    for j in range(i, len(src)):
        if src[j] == "{":
            depth += 1
        elif src[j] == "}":
            depth -= 1
            if depth == 0:
                return src[i:j + 1]
    return src[i:]


def print_walks(src):
    """[(line, name, explicit)] for every print walk test in one C# file."""
    clean = strip_comments(src)
    found = []
    for m in METHOD.finditer(clean):
        attrs = attributes_above(clean, m.start())
        if not TEST_ATTR.search(attrs):
            continue
        name = m.group(1)
        body = body_of(clean, m.end())
        if PRINT_NAME.match(name) or (CAPTURE.search(body) and not ASSERT.search(body)):
            found.append((clean.count("\n", 0, m.start()) + 1, name, bool(EXPLICIT.search(attrs))))
    return found


def lint(files=None):
    """[finding]: files = {rel path: C# source} (every .cs under Framework/**/Tests/ when None)."""
    if files is None:
        files = {p.relative_to(FW).as_posix(): p.read_text(encoding="utf-8", errors="replace")
                 for p in sorted(FW.rglob("*.cs")) if "/Tests/" in p.as_posix()}
    red = []
    for rel, src in sorted(files.items()):
        for line, name, explicit in print_walks(src):
            if not explicit:
                red.append('%s:%d %s: a print walk runs only by name: [Explicit("print walk")]' % (rel, line, name))
    return red


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--prints", action="store_true", help="every print walk is [Explicit] (the default check)")
    ap.parse_args()
    red = lint()
    for r in red:
        print("test_lint: " + r)
    print("test_lint: %d non-Explicit print walk(s)" % len(red))
    return 1 if red else 0


if __name__ == "__main__":
    sys.exit(main())
