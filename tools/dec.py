#!/usr/bin/env python3
"""Decision lines: list the ones another line replaces, or print only those about one feature.

python tools/dec.py stale [file.md ...]        decisions named as replaced whose own line does not say so
python tools/dec.py find "<regex>" [file ...]  matching lines; a replaced one is prefixed with REPLACED? BY <ids>
Reads proj_guides/_4.2_TileStories_Lab/design_review/decisions/*.md and domains/*/arquivo/decisions.md. Writes nothing.
A replacement can be partial, so this flags lines for a person or the domain lead; it never deletes.
"""
import re
import sys
from pathlib import Path

GUIDES = Path(__file__).resolve().parent.parent / "proj_guides"
HOME = GUIDES / "_4.2_TileStories_Lab/design_review/decisions"
ROW = re.compile(r"\s*- \[(.)\] ([A-Z]{2}-\w+)")
VERB = re.compile(r"\b(?:supersedes?|replaces|substitui)\b([^.;]{0,160})", re.I)
ID = re.compile(r"\b[A-Z]{2}-\d+\b")
MARK = re.compile(r"❌|superseded|substitu[ií]d|replaced by|vencid|dropped", re.I)


def load(names):
    files = [Path(n) if Path(n).is_file() else HOME / n for n in names]
    files = files or sorted(HOME.glob("*.md")) + sorted(GUIDES.glob("domains/*/arquivo/decisions.md"))
    rows = {}
    for f in files:
        for n, line in enumerate(f.read_text(encoding="utf-8").splitlines(), 1):
            m = ROW.match(line)
            if m:
                name = f.parent.parent.name if f.name == "decisions.md" else f.name
                rows.setdefault(m.group(2), (name, n, line))
    return rows


def replaced(rows):
    by = {}
    for rid, (_, _, line) in rows.items():
        for m in VERB.finditer(line):
            for target in ID.findall(m.group(1)):
                if target != rid and target in rows:
                    by.setdefault(target, set()).add(rid)
    return by


def main():
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    if len(sys.argv) < 2 or sys.argv[1] not in ("stale", "find") or (sys.argv[1] == "find" and len(sys.argv) < 3):
        print(__doc__)
        return 2
    mode = sys.argv[1]
    rows = load(sys.argv[2:] if mode == "stale" else sys.argv[3:])
    by = replaced(rows)
    if mode == "stale":
        bad = 0
        for rid in sorted(by):
            name, n, line = rows[rid]
            if not MARK.search(line) and not any(re.search(rf"\b{k}\b", line) for k in by[rid]):
                bad += 1
                print(f"{name}:{n}: {rid} replaced (all or part) by {', '.join(sorted(by[rid]))}, not marked")
        print(f"dec: {bad} unmarked of {len(by)} replaced, {len(rows)} decisions")
        return 1 if bad else 0
    rx = re.compile(sys.argv[2], re.I)
    hits = [(r, v) for r, v in rows.items() if rx.search(v[2])]
    for rid, (_, _, line) in hits:
        print((f"REPLACED? BY {', '.join(sorted(by[rid]))} | " if rid in by else "") + line.strip())
    print(f"dec: {len(hits)} of {len(rows)} decisions, {sum(len(v[2]) for _, v in hits)} chars")
    return 0


if __name__ == "__main__":
    sys.exit(main())
