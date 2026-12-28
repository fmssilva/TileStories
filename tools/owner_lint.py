#!/usr/bin/env python3
"""Owner lint: one owner per function (tools/owners.json); code outside it that re-implements the function is red.

python tools/owner_lint.py                      exit 0 green, 1 red (file:line); about 1 s
python tools/owner_lint.py --who "video player" the owner of a function (the worker's «Owner first» search); exit 1: none listed

owners.json: `scan` folders and `skip` globs (tests, dev demos), then one entry per owned function: `function`, `owner` (the
files that do it), `words` (what --who matches), `signatures` (regexes over the code, comments cut), `allowed` (glob +
reason: the owner's own code, or a hit that is not a copy; never an inline exemption). Paths are relative to TileStories/.
tools/owner_lint.baseline holds the copies of today, one line a file and function, tagged with the round that removes it:
`Assets/<file>.cs: <function> = <hits> | <round>`. More hits than its line = red; fewer (or none) = red until the line is
lowered or deleted (shrink only). A file a round touches that still has a line is open in round_check (`Baseline: kept`).
The list grows from each domain's «Código» line when the domain closes (skill domain-review).
"""
import argparse
import collections
import fnmatch
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PROJECT = "TileStories/"
OWNERS = "tools/owners.json"
BASELINE = "tools/owner_lint.baseline"
BASELINE_LINE = re.compile(r"^(Assets/[^:]+?\.cs): (.+?) = (\d+) \| (\S.*)$")
# a line up to its `//` comment; a `//` inside a string stays
CODE_PART = re.compile(r'^((?:@?"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])\'|[^"\'/]|/(?!/))*)//.*$')


def load(root):
    return json.loads((root / OWNERS).read_text(encoding="utf-8"))


def scan(root, config):
    """{(file, function): [line numbers]} of the signature hits outside each function's allowed globs."""
    rules = [(e["function"], [a["glob"] for a in e.get("allowed", [])], re.compile("|".join(e["signatures"])))
             for e in config["owners"]]
    hits = collections.defaultdict(list)
    for folder in config["scan"]:
        for path in sorted((root / PROJECT / folder).rglob("*.cs")):
            rel = path.relative_to(root / PROJECT).as_posix()
            if any(fnmatch.fnmatchcase(rel, g) for g in config.get("skip", [])):
                continue
            mine = [(name, rx) for name, allowed, rx in rules if not any(fnmatch.fnmatchcase(rel, g) for g in allowed)]
            for n, line in enumerate(path.read_text(encoding="utf-8-sig", errors="replace").splitlines(), 1):
                code = CODE_PART.sub(r"\1", line)
                for name, rx in mine:
                    if rx.search(code):
                        hits[(rel, name)].append(n)
    return hits


def baseline(root):
    """({(file, function): (hits, round)}, [lines that do not read])."""
    known, bad = {}, []
    path = root / BASELINE
    for line in path.read_text(encoding="utf-8").splitlines() if path.is_file() else []:
        if not line.strip() or line.startswith("#"):
            continue
        m = BASELINE_LINE.match(line.strip())
        if m:
            known[(m.group(1), m.group(2))] = (int(m.group(3)), m.group(4))
        else:
            bad.append(line.strip())
    return known, bad


def owner_text(entry):
    return ", ".join(PROJECT + p for p in entry["owner"])


def who(config, query):
    """The entries whose function or words hold the most words of the query."""
    asked = set(re.findall(r"\w+", query.lower()))
    scored = [(len(asked & set(re.findall(r"\w+", (e["function"] + " " + e["words"]).lower()))), e) for e in config["owners"]]
    best = max((s for s, _ in scored), default=0)
    return [e for s, e in scored if best and s == best]


def judge(root, config):
    """(red lines, {round: known hits})."""
    hits, (known, bad) = scan(root, config), baseline(root)
    owners = {e["function"]: owner_text(e) for e in config["owners"]}
    red = [f"owner_lint: baseline line does not read: {x}" for x in bad]
    rounds = collections.Counter()
    for key in sorted(set(hits) | set(known)):
        (rel, name), lines = key, hits.get(key, [])
        allowed, tag = known.get(key, (0, ""))
        if len(lines) > allowed:
            over = f" ({len(lines)} hits, baseline {allowed})" if allowed else ""
            red += [f"owner_lint: {PROJECT}{rel}:{n} re-implements «{name}»; owner {owners[name]}{over}" for n in lines]
        elif len(lines) < allowed:
            red.append(f"owner_lint: stale baseline, lower or delete: {rel}: {name} = {allowed} (found {len(lines)})")
        else:
            rounds[tag] += allowed
    return red, rounds


def main(argv=None, root=ROOT):
    try:
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except AttributeError:
        pass
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--who", metavar="WORDS", help="name the owner of a function")
    a = ap.parse_args(argv)
    config = load(root)
    if a.who is not None:
        found = who(config, a.who)
        for e in found:
            print(f"{e['function']}: {owner_text(e)}")
        if not found:
            print(f"owner: none listed for «{a.who}» (search on: ctx.py --find, the domain docs)")
        return 0 if found else 1
    red, rounds = judge(root, config)
    for line in red:
        print(line)
    left = ", ".join(f"{r} {n}" for r, n in sorted(rounds.items()))
    print(f"owner_lint: {len(red)} red" if red else f"owner_lint: green; copies still in the baseline: {left or 'none'}")
    return 1 if red else 0


if __name__ == "__main__":
    sys.exit(main())
