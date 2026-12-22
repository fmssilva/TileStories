#!/usr/bin/env python3
"""Check a domain doc's features tables: every row is done (✓ or n/a) and every ✓ names a proof that holds.

python tools/feature_check.py <domain> [A-B|A,B,..]   e.g. media 1-5   (sections «## N. Title» of proj_guides/domains/<d>/_<d>.md)
python tools/feature_check.py --selftest              a planted ✓ with a missing test must turn red

A features table is the one whose header has «Unity» and «Prova» (or «Proof»). Per row:
  - the Unity cell is ✓ or n/a; anything else (~ ✗ ?) is red: the section is not done;
  - a ✓ row names at least one proof in backticks: a test (a method name with an underscore, e.g. `TheGallery_NoClipNoOverlap`)
    or a print (a path ending .jpg/.png, relative to the domain folder or the repo);
  - a test must exist as a method in TileStories/Assets and its newest result in TestEvidence/**/*.xml must be Passed;
  - a print must exist on disk.
Other backticked words (class names, tokens, keys) are context, not proof. Exit 0 = green.
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "TileStories" / "Assets"
EVIDENCE = ROOT / "TestEvidence"
SECTION = re.compile(r"^## (\d+)\. ", re.M)
TICK = re.compile(r"`([^`]+)`")
TEST = re.compile(r"^[A-Z][A-Za-z0-9]*(?:_[A-Za-z0-9]+)+$")
PRINT = re.compile(r"\.(?:jpg|jpeg|png)$", re.I)
CASE = re.compile(r'<test-case\b[^>]*?\bname="([^"]+)"[^>]*?\bresult="([A-Za-z]+)"')
DONE = {"✓", "n/a"}

_methods = None
_results = None


def methods():
    global _methods
    if _methods is None:
        names = set()
        for f in ASSETS.rglob("*.cs"):
            if "/Tests/" not in f.as_posix() and "/TestKit/" not in f.as_posix():
                continue
            names.update(re.findall(r"public\s+(?:void|IEnumerator|async\s+Task)\s+(\w+)\s*\(", f.read_text(encoding="utf-8", errors="ignore")))
        _methods = names
    return _methods


def results():
    """test name (no parameters) -> (mtime, Passed?) of the newest results file that ran it."""
    global _results
    if _results is None:
        _results = {}
        for x in EVIDENCE.rglob("*.xml"):
            try:
                text = x.read_text(encoding="utf-8", errors="ignore")
            except OSError:
                continue
            if "<test-case" not in text:
                continue
            t = x.stat().st_mtime
            seen = {}
            for name, result in CASE.findall(text):
                base = name.split("(")[0]
                seen[base] = seen.get(base, True) and result == "Passed"
            for base, ok in seen.items():
                if base not in _results or _results[base][0] < t:
                    _results[base] = (t, ok, x.relative_to(ROOT).as_posix())
    return _results


def sections(text, pick):
    marks = list(SECTION.finditer(text))
    out = []
    for i, m in enumerate(marks):
        n = int(m.group(1))
        if pick and n not in pick:
            continue
        end = marks[i + 1].start() if i + 1 < len(marks) else len(text)
        end = min([end] + [j for j in [text.find("\n## ", m.end())] if j > 0])
        out.append((n, text[m.start():end]))
    return out


def table_rows(body):
    lines = body.splitlines()
    for i, line in enumerate(lines):
        if line.startswith("|") and "Unity" in line and ("Prova" in line or "Proof" in line):
            head = [c.strip() for c in line.strip().strip("|").split("|")]
            u, p = head.index("Unity"), head.index("Prova") if "Prova" in head else head.index("Proof")
            for row in lines[i + 2:]:
                if not row.startswith("|"):
                    return
                cells = [c.strip() for c in row.strip().strip("|").split("|")]
                if len(cells) >= len(head):
                    yield cells[0], cells[u], cells[p]
            return


def check_row(domain_dir, feature, unity, proof):
    bad = []
    if unity not in DONE:
        return [f"«{feature}»: Unity = {unity or '(empty)'}, not done"]
    if unity == "n/a":
        return []
    named = [t.strip() for t in TICK.findall(proof)]
    tests = [t for t in named if TEST.match(t)]
    prints = [t for t in named if PRINT.search(t)]
    if not tests and not prints:
        return [f"«{feature}»: ✓ with no test or print in backticks"]
    for t in tests:
        if t not in methods():
            bad.append(f"«{feature}»: test {t} is not a method under Assets/**/Tests")
            continue
        r = results().get(t)
        if r is None:
            bad.append(f"«{feature}»: test {t} has no result in TestEvidence/**/*.xml")
        elif not r[1]:
            bad.append(f"«{feature}»: test {t} did not pass in {r[2]}")
    for p in prints:
        if not ((domain_dir / p).is_file() or (ROOT / p).is_file()):
            bad.append(f"«{feature}»: print {p} not on disk")
    return bad


def parse_pick(arg):
    pick = set()
    for part in (arg or "").split(","):
        if "-" in part:
            a, b = part.split("-", 1)
            pick.update(range(int(a), int(b) + 1))
        elif part.strip():
            pick.add(int(part))
    return pick


def run(domain, pick_arg, text=None):
    domain_dir = ROOT / "proj_guides" / "domains" / domain
    doc = domain_dir / f"_{domain}.md"
    if text is None:
        if not doc.is_file():
            return [f"no doc {doc.relative_to(ROOT).as_posix()}"], 0
        text = doc.read_text(encoding="utf-8")
    pick = parse_pick(pick_arg)
    found = sections(text, pick)
    bad, rows = [], 0
    for n, body in found:
        got = list(table_rows(body))
        if not got:
            bad.append(f"§{n}: no features table (header with «Unity» and «Prova»)")
        for feature, unity, proof in got:
            rows += 1
            bad += [f"§{n} {b}" for b in check_row(domain_dir, feature, unity, proof)]
    if pick and {n for n, _ in found} != pick:
        bad.append("sections not found: " + ", ".join(str(n) for n in sorted(pick - {n for n, _ in found})))
    return bad, rows


def selftest():
    good = "## 1. A\n| Funcionalidade | Unity | Prova |\n|---|---|---|\n| x | n/a | — |\n"
    planted = good + "| y | ✓ | `NoSuch_TestEverWritten` |\n"
    partial = good + "| z | ~ | `TheGallery_NoClipNoOverlap` |\n"
    ok = run("media", "1", good)[0] == [] and len(run("media", "1", planted)[0]) == 1 and len(run("media", "1", partial)[0]) == 1
    print("feature_check selftest:", "green" if ok else "RED")
    return 0 if ok else 1


def main(argv):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    if argv[:1] == ["--selftest"]:
        return selftest()
    if not argv:
        print(__doc__)
        return 1
    bad, rows = run(argv[0], argv[1] if len(argv) > 1 else "")
    for b in bad:
        print("  " + b)
    print(f"feature_check {argv[0]} {argv[1] if len(argv) > 1 else 'all'}: {rows} rows, {len(bad)} problems")
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
