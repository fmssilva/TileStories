#!/usr/bin/env python3
"""Round check: proves each acceptance row of a round file and writes its State; exit 0 only when nothing is open.

python tools/round_check.py <id> [--no-write] [--compile]   reads proj_guides/rounds/<id>.md
Round file lines it uses:
  Base: <commit>                 the code the round started from
  Paths: <glob>; <glob>          what the round may change under TileStories/Assets
  | # | Dimension | Acceptance | Proof | Expected | State |
Proof cell, one kind per row:
  img: a.jpg, b.png              each exists and is newer than the round's last .cs/.uss change
  test: FixtureA, FixtureB       each passed in TestEvidence/rounds/<id>/*.xml (copied TestResults.xml), newer than the code
  run: python tools/x.py args    exit 0 (only python scripts of this repo)
  file: path                     exists
  n/a: reason
Every run also runs the fast checks (tools/kit_lint.py, token_lint.py, theme_values.py, kit_catalog.py --check: seconds, no Unity)
and the structure checks (ctx.py --round <id> --verify: context.md fresh; ctx.py --links --since <Base>: registry and headers); `--compile` adds tools/compile.py
(dotnet build of Unity's .csproj files, ~1 min). A red fast check is a problem of the round.
State: the script writes `done` or `open: why`. The worker may only write `blocked: why`; it is reported as NOT VERIFIED.
"""
import argparse
import fnmatch
import glob
import re
import shlex
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
ASSETS = "TileStories/Assets"
CODE = (".cs", ".uss", ".uxml")
DIMENSIONS = ("design", "code", "editor", "data")
KINDS = ("img", "test", "run", "file", "n/a")
TIMEOUT = 600


def git(root, *args):
    out = subprocess.run(["git", "-c", "core.quotepath=off", *args], cwd=root, capture_output=True, text=True,
                         encoding="utf-8", errors="replace")
    if out.returncode:
        raise SystemExit(f"round_check: git {' '.join(args)} failed: {out.stderr.strip()[:200]}")
    return [x for x in out.stdout.splitlines() if x.strip()]


def changed(root, base):
    tracked = git(root, "diff", "--name-only", base, "--", ASSETS)
    fresh = git(root, "ls-files", "--others", "--exclude-standard", "--", ASSETS)
    return sorted(set(tracked + fresh))


def cells(line):
    return [c.strip().replace("\\|", "|") for c in re.split(r"(?<!\\)\|", line.strip())[1:-1]]


def field(text, name):
    m = re.search(rf"^{name}:[ \t]*(.*)$", text, re.M)
    return m.group(1).strip().strip("`") if m else ""


def path_globs(paths):
    """The globs of a `Paths:` line; words after a glob (`x.json (Editor rows)`) are a note, not part of it."""
    return [g.strip().split(" ")[0] for g in paths.split(";") if g.strip()]


def others(root, rid):
    """Paths of the other rounds being built now: glob -> round id."""
    found = {}
    for p in sorted((root / "proj_guides" / "rounds").glob("*.md")):
        text = p.read_text(encoding="utf-8")
        if p.stem not in (rid, "_TEMPLATE") and re.search(r"^Stage:\s*build\b", text, re.M):
            found.update({g: p.stem for g in path_globs(field(text, "Paths"))})
    return found


def newest(root, files):
    return max((( root / f).stat().st_mtime for f in files if f.endswith(CODE) and (root / f).exists()), default=0)


def check_img(root, arg, code_time, _):
    for p in [x.strip() for x in arg.split(",") if x.strip()]:
        f = root / p
        if not f.is_file():
            return f"missing {p}"
        if f.stat().st_mtime < code_time:
            return f"older than the code: {p}"
    return None if arg.strip() else "no image named"


def check_test(root, arg, code_time, rid):
    names = [x.strip() for x in arg.split(",") if x.strip()]
    files = sorted(glob.glob(str(root / "TestEvidence" / "rounds" / rid / "*.xml")))
    files += sorted(glob.glob(str(root / "TileStories" / "TestEvidence" / "rounds" / rid / "*.xml")))
    live = [f for f in files if Path(f).stat().st_mtime >= code_time]
    if not names:
        return "no fixture named"
    if not live:
        return "no results newer than the code in TestEvidence/rounds/" + rid
    last = {}
    for f in sorted(live, key=lambda x: Path(x).stat().st_mtime):
        try:
            tree = ET.parse(f)
        except ET.ParseError:
            return f"unreadable {Path(f).name}"
        for case in tree.iter("test-case"):
            last[case.get("fullname", "")] = case.get("result", "")
    for n in names:
        rx = re.compile(rf"(?:^|[.+]){re.escape(n)}(?:$|[.+(])")
        hits = {k: v for k, v in last.items() if rx.search(k)}
        if not hits:
            return f"{n} did not run"
        bad = [k for k, v in hits.items() if v == "Failed"]
        if bad:
            return f"{n}: {len(bad)} failed, first {bad[0][-80:]}"
        if "Passed" not in hits.values():
            return f"{n}: nothing passed"
    return None


def check_run(root, arg, *_):
    parts = shlex.split(arg.replace("\\", "/"))
    if len(parts) < 2 or parts[0] not in ("python", "python3"):
        return "only `python <repo script>` is allowed"
    script = (root / parts[1]).resolve()
    if root.resolve() not in script.parents or not script.is_file():
        return f"not a script of this repo: {parts[1]}"
    if script == Path(__file__).resolve():
        return "round_check cannot prove itself"
    try:
        out = subprocess.run([sys.executable, str(script), *parts[2:]], cwd=root, capture_output=True, text=True,
                             encoding="utf-8", errors="replace", timeout=TIMEOUT)
    except subprocess.TimeoutExpired:
        return f"over {TIMEOUT} s"
    tail = (out.stdout + out.stderr).strip().splitlines()[-1:] or [""]
    return f"exit {out.returncode}: {tail[0][:120]}" if out.returncode else None


def check_file(root, arg, *_):
    return None if arg.strip() and (root / arg.strip()).exists() else f"missing {arg.strip()}"


def check_na(_root, arg, *_):
    return None if len(arg.strip()) >= 8 else "n/a needs a reason"


CHECKS = {"img": check_img, "test": check_test, "run": check_run, "file": check_file, "n/a": check_na}


def judge(root, rid, text, files):
    """Returns [(line index, cells, state)] for the acceptance rows."""
    code_time, out, inside = newest(root, files), [], False
    for i, line in enumerate(text.splitlines()):
        if not line.lstrip().startswith("|"):
            inside = False
            continue
        c = cells(line)
        if len(c) >= 6 and c[1].lower() == "dimension" and c[3].lower() == "proof":
            inside = True
            continue
        if not inside or len(c) < 6 or set("".join(c)) <= set("-: "):
            continue
        if c[5].lower().startswith("blocked:") and len(c[5]) > 15:
            out.append((i, c, c[5]))
            continue
        m = re.match(r"(n/a|[a-z]+):\s*(.*)$", c[3].strip("` "), re.S)
        if not m or m.group(1) not in KINDS:
            state = "open: proof must start with " + " / ".join(k + ":" for k in KINDS)
        elif not c[2]:
            state = "open: no acceptance written"
        else:
            why = CHECKS[m.group(1)](root, m.group(2).strip("` "), code_time, rid)
            state = "open: " + why.replace("|", "/") if why else "done"
        out.append((i, c, state))
    return out


FAST_CHECKS = ("kit_lint", "token_lint", "theme_values", "kit_catalog")
FAST_ARGS = {"kit_catalog": ["--check"]}  # kit.md is what the code gives


def fast_checks(root, with_compile):
    """The Unity-free checks of tools/: [(name, problem or None)]; a check whose script is not in this root is not run."""
    names = list(FAST_CHECKS) + (["compile"] if with_compile else [])
    results = []
    for name in names:
        script = root / "tools" / f"{name}.py"
        if not script.is_file():
            continue
        try:
            out = subprocess.run([sys.executable, str(script), *FAST_ARGS.get(name, [])], cwd=root, capture_output=True, text=True, encoding="utf-8", errors="replace",
                                 timeout=TIMEOUT)
        except subprocess.TimeoutExpired:
            results.append((name, f"over {TIMEOUT} s"))
            continue
        lines = [x for x in (out.stdout + out.stderr).splitlines() if x.strip()]
        if out.returncode:
            red = [x for x in lines if not x.startswith(("  known", "  ", "kit_lint:", "token_lint:", "theme_values:", "compile:"))] or lines
            results.append((name, f"{name} red ({len(red)} lines), first: " + " | ".join(x.strip()[:140] for x in red[:3])))
        else:
            results.append((name, None))
    return results


def structure_checks(root, rid, base):
    """The project-by-levels checks (tools/ctx.py; not run when this root has no ctx.py):
    context = the round's context.md is fresh (its pack and the sources it names did not change since it was written);
    links   = every folder has a registry row, no row is stale, every code file added since Base has its header line."""
    script = root / "tools" / "ctx.py"
    if not script.is_file():
        return []
    results = []
    for name, args in (("context", ["--round", rid, "--verify"]), ("links", ["--links", "--since", base])):
        try:
            out = subprocess.run([sys.executable, str(script), *args], cwd=root, capture_output=True, text=True,
                                 encoding="utf-8", errors="replace", timeout=TIMEOUT)
        except subprocess.TimeoutExpired:
            results.append((name, f"over {TIMEOUT} s"))
            continue
        lines = [x for x in (out.stdout + out.stderr).splitlines() if x.strip()]
        if out.returncode:
            red = [x for x in lines if x.startswith(("- ", "ctx")) and not x.startswith("- proj_guides")] or lines
            results.append((name, f"{name} red: " + " | ".join(x.strip()[:160] for x in red[:3])))
        else:
            results.append((name, None))
    return results


def main(argv=None, root=ROOT):
    try:
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except AttributeError:
        pass
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("id")
    ap.add_argument("--no-write", action="store_true")
    ap.add_argument("--compile", action="store_true", help="also dotnet-build Unity's .csproj files (tools/compile.py)")
    a = ap.parse_args(argv)
    path = root / "proj_guides" / "rounds" / f"{a.id}.md"
    if not path.is_file():
        print(f"round_check: no {path.relative_to(root).as_posix()}")
        return 2
    raw = path.read_bytes().decode("utf-8")
    eol = "\r\n" if "\r\n" in raw else "\n"
    text = raw.replace("\r\n", "\n")
    base, globs = field(text, "Base"), path_globs(field(text, "Paths"))
    if not re.fullmatch(r"[0-9a-f]{7,40}", base):
        print("round_check: the round file needs `Base: <commit>`")
        return 2
    files = changed(root, base)
    rows, problems = judge(root, a.id, text, files), []
    if not rows:
        problems.append("no acceptance rows")
    present = {c[1].lower() for _, c, _ in rows}
    problems += [f"no row for {d} (use n/a: reason)" for d in DIMENSIONS if d not in present]
    if files and not globs:
        problems.append("no `Paths:` line")
    outside = [f for f in files if globs and not f.endswith(".meta") and not any(fnmatch.fnmatch(f, g) for g in globs)]
    owner = others(root, a.id)
    for f in [f for f in outside if any(fnmatch.fnmatch(f, g) for g in owner)]:
        print(f"note         {f} belongs to {next(owner[g] for g in owner if fnmatch.fnmatch(f, g))}, not judged here")
        outside.remove(f)
    if outside:
        problems.append(f"{len(outside)} changed file(s) outside Paths: " + ", ".join(outside[:5]))
    if any(f.endswith(".cs") for f in files) and (root / "tools" / "comments_check.py").is_file():
        why = check_run(root, f"python tools/comments_check.py {base}")
        if why:
            problems.append("comments_check " + why)
    for name, why in fast_checks(root, a.compile) + structure_checks(root, a.id, base):
        print(f"{'ok' if not why else 'OPEN':12} fast check {name}" + (f"  <- {why}" if why else ""))
        if why:
            problems.append(why)
    lines = text.split("\n")
    for i, c, state in rows:
        lines[i] = "| " + " | ".join([x.replace("|", "\\|") for x in c[:5]] + [state]) + " |"
        tag = "NOT VERIFIED" if state.startswith("blocked") else ("ok" if state == "done" else "OPEN")
        print(f"{tag:12} {c[0]} {c[1]}: {c[2][:70]}" + ("" if state == "done" else f"  <- {state}"))
    for p in problems:
        print("OPEN         " + p)
    if not a.no_write and rows:
        path.write_bytes("\n".join(lines).replace("\n", eol).encode("utf-8"))
    n_open = sum(s.startswith("open") for _, _, s in rows) + len(problems)
    n_blocked = sum(s.startswith("blocked") for _, _, s in rows)
    print(f"round_check {a.id}: {sum(s == 'done' for _, _, s in rows)} done, {n_open} open, {n_blocked} not verified")
    return 1 if n_open else 0


if __name__ == "__main__":
    sys.exit(main())
