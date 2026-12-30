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
  test: tools/tests/test_x.py    a Python test file of this repo: run now with unittest, every test passes
  run: python tools/x.py args    exit 0 (only python scripts of this repo)
  file: path                     exists
  n/a: reason
Every round needs a row per dimension: design, code, editor, data, settings, navigation, time (a proof, or `n/a: <reason>`).
Every run also runs the fast checks (tools/kit_lint.py, token_lint.py, theme_values.py, kit_catalog.py --check, settings_lint.py,
owner_lint.py: seconds, no Unity)
and the structure checks (ctx.py --round <id> --verify: context.md fresh, its owners resolve; ctx.py --links --since <Base>
--round <id>: registry rows, header lines and their limits); `--compile` adds tools/compile.py
(dotnet build of Unity's .csproj files, ~1 min). These checks and the acceptance proofs run in parallel; the output keeps
its order and each check line ends with its time `[12.3 s]`. A red fast check is a problem of the round, unless none of the round's
changed files is one of its inputs and another open round's Paths own changed ones: then it is a note «other round: <id>»
(comments_check and the links lines: per file).
Baselines: a file the round changed that tools/kit_lint.baseline, owner_lint.baseline or token_lint.baseline still holds (kit_lint and
owner_lint: the file's lines;
token_lint: an off-prefix name the file names) is open until its lines are gone, unless the round file has a line
`Baseline: kept <file> — <reason>` whose reason names another round (U-…, with a file in proj_guides/rounds/ or a row in a domain
plan) or a decision id (MD-123, AT-275): then a note; a reason naming neither is open.
State: the script writes `done` or `open: why`. The worker may only write `blocked: why`; it is reported as NOT VERIFIED.
"""
import argparse
import collections
import concurrent.futures
import fnmatch
import glob
import re
import shlex
import subprocess
import sys
import time
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
ASSETS = "TileStories/Assets"
CODE = (".cs", ".uss", ".uxml")
DIMENSIONS = ("design", "code", "editor", "data", "settings", "navigation", "time")
# Rounds written before the time dimension (30 Dec) need only the first six.
BEFORE_TIME = frozenset(['U-CARD-AUDIO-MINI', 'U-CARD-ELEMENT-TAPS', 'U-CL-CARD-3', 'U-KIT-GLASS-SEEN', 'U-KIT-LAYERS', 'U-KIT-ONE-LOOK-CLIENTS', 'U-KIT-ONE-LOOK', 'U-LIFE-KIT-1', 'U-ONE-SURFACE', 'U-TIME-CONTROL', '_TEMPLATE'])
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


def check_py_tests(root, names):
    """`test: tools/tests/test_x.py`: the repo's Python test file runs (unittest, seconds) and passes."""
    for n in names:
        script = (root / n).resolve()
        if root.resolve() / "tools" / "tests" not in script.parents or not script.is_file():
            return f"not a test file of tools/tests: {n}"
        try:
            out = subprocess.run([sys.executable, str(script)], cwd=root, capture_output=True, text=True, encoding="utf-8",
                                 errors="replace", timeout=TIMEOUT)
        except subprocess.TimeoutExpired:
            return f"{n}: over {TIMEOUT} s"
        if out.returncode:
            tail = [x for x in (out.stdout + out.stderr).splitlines() if x.strip()][-1:] or [""]
            return f"{n}: exit {out.returncode}: {tail[0][:120]}"
    return None


def check_test(root, arg, code_time, rid):
    names = [x.strip() for x in arg.split(",") if x.strip()]
    if names and all(n.endswith(".py") for n in names):
        return check_py_tests(root, names)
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


def changed_anywhere(root, base):
    """Every file changed since `base` in the whole repo (committed, staged, working copy, untracked)."""
    return sorted(set(git(root, "diff", "--name-only", base) + git(root, "ls-files", "--others", "--exclude-standard")))


def split_changes(root, base, globs, owner):
    """(this round's changed files, {file: other round} for changes another open round's Paths own)."""
    own, foreign = [], {}
    for f in changed_anywhere(root, base):
        if any(fnmatch.fnmatch(f, g) for g in globs):
            own.append(f)
        else:
            other = next((owner[g] for g in owner if fnmatch.fnmatch(f, g)), None)
            if other:
                foreign[f] = other
    return own, foreign


KIT_MD = "proj_guides/domains/app-tab/kit.md"
CHECK_INPUTS = {"kit_lint": [ASSETS + "/*"], "token_lint": [ASSETS + "/*"],
                "theme_values": [ASSETS + "/*", "proj_guides/domains/app-tab/valores.md"],
                "kit_catalog": [ASSETS + "/*", KIT_MD], "compile": [ASSETS + "/*"],
                "owner_lint": [ASSETS + "/*", "tools/owners.json"],
                "settings_lint": [ASSETS + "/*", "proj_guides/domains/settings/keys.md", "tools/settings_catalog.py"]}


def other_rounds_cause(name, own, foreign):
    """The other open rounds whose changes alone can have turned a repo-wide check red: none of this round's changed
    files is one of the check's inputs (its sources, its script, its baseline) and another round changed some."""
    inputs = CHECK_INPUTS.get(name, [ASSETS + "/*"]) + [f"tools/{name}.py", f"tools/{name}.baseline"]
    hit = lambda f: any(fnmatch.fnmatch(f, g) for g in inputs)
    if any(hit(f) for f in own):
        return []
    return sorted({r for f, r in foreign.items() if hit(f)})


def comment_findings(root, base, foreign):
    """comments_check's stray lines, split: (this round's, {other round: count})."""
    out = subprocess.run([sys.executable, str(root / "tools" / "comments_check.py"), base], cwd=root, capture_output=True,
                         text=True, encoding="utf-8", errors="replace", timeout=TIMEOUT)
    mine, theirs = [], {}
    for line in out.stdout.splitlines():
        m = re.match(r"(\S+\.cs):\d+:", line.strip())
        if not m:
            continue
        other = foreign.get(m.group(1).replace("\\", "/"))
        if other:
            theirs[other] = theirs.get(other, 0) + 1
        else:
            mine.append(line.strip())
    return mine, theirs


FAST_CHECKS = ("kit_lint", "token_lint", "theme_values", "kit_catalog", "settings_lint", "test_lint", "owner_lint")
FAST_ARGS = {"kit_catalog": ["--check"], "test_lint": ["--prints"]}  # kit.md is what the code gives

# The rules a round's changed files are judged on, one line each: (the check that judges it, the Paths it concerns: a
# prefix, "" = every round). ctx.py --round prints them in context.md («Rules you will be checked on»), so a worker reads
# them before the first red. {leaf} {folder} {root} {header} are the checks' own numbers; a fast check's line is its
# script's docstring line 1.
TOUCHED_RULES = (
    ("paths", "", "every file changed since Base sits inside the round's Paths (a .meta is free; a file another open "
                  "round's Paths own is a note)"),
    ("links", ASSETS + "/", "a code file (.cs, .uss, .uxml) added or changed since Base: a header comment, its line 1 "
                            "at most {leaf} words (its line in the map)"),
    ("links", ASSETS + "/", "a new folder with files: its row in tools/notes/<Domain>.tsv (what it holds + what does not "
                            "go there), at most {folder} words ({root} for a domain or wall root); a deleted folder: its "
                            "row deleted"),
    ("comments_check", ASSETS + "/", "a .cs file changed since Base: comments only in its header (at most {header} "
                                     "lines, before the first type); none after code on a line; `// EXTERNAL:` lines "
                                     "are the one exception"),
    ("kit_lint", ASSETS + "/", None),
    ("token_lint", ASSETS + "/", None),
    ("theme_values", ASSETS + "/", None),
    ("settings_lint", ASSETS + "/", None),
    ("owner_lint", ASSETS + "/", None),
    ("baseline", ASSETS + "/", "a file the round changes that tools/kit_lint.baseline, owner_lint.baseline or token_lint.baseline still holds: its lines go, "
                               "or the round file says `Baseline: kept <file> — <reason>`"),
    ("kit_catalog", ASSETS + "/Framework/Services/Runtime/Ui", "kit.md is what the code gives: after changing a kit "
                                                               "part run `python tools/kit_catalog.py`"),
    ("img", "", "an `img:` proof: each print newer than the round's last .cs/.uss change"),
    ("test", "", "a `test:` fixture proof: its TestResults .xml in TestEvidence/rounds/<id>/, newer than the code"),
)


def docstring_line(root, name):
    """Line 1 of a tools script's docstring ("" when it has none)."""
    path = root / "tools" / f"{name}.py"
    if not path.is_file():
        return ""
    m = re.search(r'"""(.*?)(?:\n|""")', path.read_text(encoding="utf-8", errors="replace"))
    return m.group(1).strip() if m else ""


def concerns(prefix, globs):
    """A rule concerns a round when one of its Paths globs can hold a file under the rule's prefix."""
    if not prefix:
        return True
    for g in globs:
        fixed = re.split(r"[*?\[]", g, maxsplit=1)[0]
        if fixed.startswith(prefix) or prefix.startswith(fixed):
            return True
    return False


def touched_rules(paths, root=ROOT):
    """[(check, rule text)] of TOUCHED_RULES that concern a round with this `Paths:` line, numbers filled from the checks."""
    import ctx
    import comments_check
    nums = {"leaf": ctx.LEAF_WORDS, "folder": ctx.FOLDER_WORDS, "root": ctx.ROOT_WORDS, "header": comments_check.HEADER_LINES}
    globs = path_globs(paths)
    out = []
    for check, prefix, text in TOUCHED_RULES:
        if concerns(prefix, globs):
            line = text.format(**nums) if text else docstring_line(root, check)
            if line:
                out.append((check, line))
    return out


Result = collections.namedtuple("Result", "name why secs notes", defaults=(0.0, ()))  # a check: problem or None, seconds


def parallel(jobs):
    """Runs the callables at once (each starts subprocesses, so threads suffice); their results in the given order."""
    if not jobs:
        return []
    with concurrent.futures.ThreadPoolExecutor(max_workers=len(jobs)) as pool:
        return [f.result() for f in [pool.submit(j) for j in jobs]]


def fast_check(root, name):
    """One Unity-free check of tools/ as a Result; None when its script is not in this root."""
    script = root / "tools" / f"{name}.py"
    if not script.is_file():
        return None
    start = time.monotonic()
    try:
        out = subprocess.run([sys.executable, str(script), *FAST_ARGS.get(name, [])], cwd=root, capture_output=True, text=True,
                             encoding="utf-8", errors="replace", timeout=TIMEOUT)
    except subprocess.TimeoutExpired:
        return Result(name, f"over {TIMEOUT} s", time.monotonic() - start)
    secs = time.monotonic() - start
    if not out.returncode:
        return Result(name, None, secs)
    lines = [x for x in (out.stdout + out.stderr).splitlines() if x.strip()]
    red = [x for x in lines if not x.startswith(("  known", "  ", "kit_lint:", "token_lint:", "theme_values:", "compile:", "settings_lint:"))] or lines
    return Result(name, f"{name} red ({len(red)} lines), first: " + " | ".join(x.strip()[:140] for x in red[:3]), secs)


def fast_checks(root, with_compile):
    """The Unity-free checks of tools/, run in parallel: [Result] in FAST_CHECKS order; a check whose script is not in this
    root is not run."""
    names = list(FAST_CHECKS) + (["compile"] if with_compile else [])
    return [r for r in parallel([lambda n=n: fast_check(root, n) for n in names]) if r]


KEPT = re.compile(r"^Baseline:[ \t]*kept[ \t]+`?([^`\s]+)`?[ \t]+(?:—|–|--?)[ \t]*(\S.{6,})$", re.M)
BASELINE_FILE = re.compile(r"^(Assets/[^:]+?\.(?:cs|uss|uxml))(?::| \()")


def baseline_lines(root):
    """{TileStories/<file>: {baseline name: [its lines]}} of the kit_lint and owner_lint baselines, and the token_lint baseline's names."""
    files, names = {}, []
    for source in ("kit_lint", "owner_lint"):
        held = root / "tools" / f"{source}.baseline"
        for line in held.read_text(encoding="utf-8").splitlines() if held.is_file() else []:
            m = BASELINE_FILE.match(line) if line and not line.startswith("#") else None
            if m:
                files.setdefault("TileStories/" + m.group(1), {}).setdefault(source, []).append(line.split(" | why: ")[0])
    tok = root / "tools" / "token_lint.baseline"
    if tok.is_file():
        names = [x.strip() for x in tok.read_text(encoding="utf-8").splitlines() if x.strip().startswith("--ts-")]
    return files, names


ROUND_ID = re.compile(r"(?<![\w-])U-[A-Za-z0-9]+(?:-[A-Za-z0-9]+)*")
DECISION_ID = re.compile(r"(?<![\w-])[A-Z]{2,5}-\d+[a-z]?(?![\w-])")


def round_known(root, rid):
    """A round id has a file in proj_guides/rounds/ or a table row in a domain plan (proj_guides/domains/**/*.md)."""
    if (root / "proj_guides" / "rounds" / f"{rid}.md").is_file():
        return True
    word = re.compile(r"(?<![\w-])" + re.escape(rid) + r"(?![\w-])")
    for p in (root / "proj_guides" / "domains").rglob("*.md"):
        if any(line.startswith("|") and word.search(line) for line in p.read_text(encoding="utf-8", errors="replace").splitlines()):
            return True
    return False


def kept_owner(root, why, own_id):
    """The other round or decision a `Baseline: kept` reason names, or None. A round id may carry a trailing word
    (`U-ICONS-2-follow`): its shorter prefixes are tried too."""
    if DECISION_ID.search(why):
        return DECISION_ID.search(why).group(0)
    for m in ROUND_ID.finditer(why):
        parts = m.group(0).split("-")
        for n in range(len(parts), 1, -1):
            rid = "-".join(parts[:n])
            if rid != own_id and round_known(root, rid):
                return rid
    return None


def baseline_debt(root, own, text, own_id=None):
    """([(file, what)] still owed, [(file, reason)] kept): the round's changed files under TileStories/Assets that a baseline still
    holds; a `Baseline: kept <file> — <reason>` line of the round file keeps one (a note, not open) when the reason names another
    round or a decision (`kept_owner`); a reason naming neither leaves the file owed."""
    files, names = baseline_lines(root)
    kept = {k: why for k, why in KEPT.findall(text)}
    owed, noted = [], []
    for f in sorted(x for x in own if x.startswith(ASSETS + "/")):
        what = []
        for source, lines in files.get(f, {}).items():
            what.append(f"{len(lines)} {source}.baseline line(s), first: {lines[0][len(f) - len('TileStories/'):][:90]}")
        path = root / f
        if names and path.is_file() and f.endswith((".cs", ".uss", ".uxml", ".asset")):
            body = path.read_text(encoding="utf-8", errors="replace")
            used = [n for n in names if re.search(re.escape(n) + r"(?![\w-])", body)]
            if used:
                what.append(f"{len(used)} token_lint.baseline name(s): {', '.join(used[:3])}")
        if not what:
            continue
        why = next((w for k, w in kept.items() if f == k or f.endswith("/" + k.lstrip("/"))), None)
        if why and kept_owner(root, why, own_id):
            noted.append((f, why))
        elif why:
            owed.append((f, "; ".join(what) + f" — its `Baseline: kept` reason names no other round (U-… with a file in "
                         "proj_guides/rounds/ or a row in a domain plan) nor a decision id (MD-123): «" + why[:80] + "»"))
        else:
            owed.append((f, "; ".join(what)))
    return owed, noted


def red_lines(text):
    """The items of ctx's red sections (`## Missing`, `## Loose`), else its one-line verdict."""
    items, red = [], False
    for line in text.splitlines():
        if line.startswith("## "):
            red = line.startswith(("## Missing", "## Loose"))
        elif red and line.startswith("- "):
            items.append(line[2:].strip())
    return items or [x.strip() for x in text.splitlines() if x.strip()][-1:]


def structure_checks(root, rid, base, owner=None):
    """The project-by-levels checks (tools/ctx.py; red when this repo's own ctx.py is missing, skipped in other roots), in
    parallel, as [Result]:
    context = the round's context.md is fresh and every owner it names resolves;
    links   = every folder has its registry row within its limit, no row is stale, the round's pack names only owners
              that exist, every code file added or changed since Base has its header line within its limit.
    A red line about a file another round in build owns is a note (Result.notes), not this round's red."""
    script = root / "tools" / "ctx.py"
    if not script.is_file():
        return [Result("structure", "tools/ctx.py is missing")] if root.resolve() == ROOT.resolve() else []
    owner = owner or {}

    def one(name, args):
        start = time.monotonic()
        try:
            out = subprocess.run([sys.executable, str(script), *args], cwd=root, capture_output=True, text=True,
                                 encoding="utf-8", errors="replace", timeout=TIMEOUT)
        except subprocess.TimeoutExpired:
            return Result(name, f"over {TIMEOUT} s", time.monotonic() - start)
        secs = time.monotonic() - start
        if not out.returncode:
            return Result(name, None, secs)
        red, notes = [], []
        for item in red_lines(out.stdout + out.stderr):
            path = item.rsplit(" ", 1)[-1]
            other = next((owner[g] for g in owner if fnmatch.fnmatch(path, g)), None)
            if other:
                notes.append(f"{path} belongs to {other}, not judged here: {item[:120]}")
            else:
                red.append(item)
        return Result(name, f"{name} red ({len(red)}): " + " | ".join(x[:160] for x in red[:3]) if red else None, secs, notes)

    return parallel([lambda: one("context", ["--round", rid, "--verify"]),
                     lambda: one("links", ["--links", "--since", base, "--round", rid])])


def write_states(path, rows):
    """Writes each judged row's State into the round file as it is NOW (re-read: the file may have changed while the
    checks ran, e.g. a row added); a row is found by its # and acceptance, rows it does not know are left as they are."""
    raw = path.read_bytes().decode("utf-8")
    eol = "\r\n" if "\r\n" in raw else "\n"
    states = {(c[0], c[2]): state for _, c, state in rows}
    lines = raw.replace("\r\n", "\n").split("\n")
    for i, line in enumerate(lines):
        c = cells(line) if line.lstrip().startswith("|") else []
        if len(c) >= 6 and (c[0], c[2]) in states:
            lines[i] = "| " + " | ".join([x.replace("|", "\\|") for x in c[:5]] + [states[(c[0], c[2])]]) + " |"
    path.write_bytes("\n".join(lines).replace("\n", eol).encode("utf-8"))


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
    start = time.monotonic()
    path = root / "proj_guides" / "rounds" / f"{a.id}.md"
    if not path.is_file():
        print(f"round_check: no {path.relative_to(root).as_posix()}")
        return 2
    text = path.read_bytes().decode("utf-8").replace("\r\n", "\n")
    base, globs = field(text, "Base"), path_globs(field(text, "Paths"))
    if not re.fullmatch(r"[0-9a-f]{7,40}", base):
        print("round_check: the round file needs `Base: <commit>`")
        return 2
    files = changed(root, base)
    owner = others(root, a.id)
    own, foreign = split_changes(root, base, globs, owner)
    with_comments = any(f.endswith(".cs") for f in files) and (root / "tools" / "comments_check.py").is_file()

    def comments():
        t = time.monotonic()
        return comment_findings(root, base, foreign), time.monotonic() - t

    rows, (findings, comment_secs), fast, structure = parallel([
        lambda: judge(root, a.id, text, files), lambda: comments() if with_comments else (None, 0.0),
        lambda: fast_checks(root, a.compile), lambda: structure_checks(root, a.id, base, owner)])
    problems = [] if rows else ["no acceptance rows"]
    present = {c[1].lower() for _, c, _ in rows}
    problems += [f"no row for {d} (use n/a: reason)" for d in DIMENSIONS if d not in present and not (d == "time" and a.id in BEFORE_TIME)]
    if files and not globs:
        problems.append("no `Paths:` line")
    outside = [f for f in files if globs and not f.endswith(".meta") and not any(fnmatch.fnmatch(f, g) for g in globs)]
    for f in [f for f in outside if any(fnmatch.fnmatch(f, g) for g in owner)]:
        print(f"note         {f} belongs to {next(owner[g] for g in owner if fnmatch.fnmatch(f, g))}, not judged here")
        outside.remove(f)
    if outside:
        problems.append(f"{len(outside)} changed file(s) outside Paths: " + ", ".join(outside[:5]))
    owed, noted = baseline_debt(root, own, text, a.id)
    for f, why in noted:
        print(f"note         baseline kept: {f} — {why}")
    for f, what in owed:
        problems.append(f"baseline: {f} is touched and still owes {what}: clear its lines, or `Baseline: kept {f} — <reason naming the other round or decision>`")
    if findings is not None:
        mine, theirs = findings
        for other, n in sorted(theirs.items()):
            print(f"note         comments_check: {n} stray comment line(s) in files of other round: {other}")
        print(f"{'OPEN' if mine else 'ok':12} fast check comments_check  [{comment_secs:.1f} s]")
        if mine:
            problems.append(f"comments_check: {len(mine)} stray comment line(s), first: {mine[0][:140]}")
    for r in fast:
        ids = other_rounds_cause(r.name, own, foreign) if r.why else []
        if ids:
            print(f"{'note':12} fast check {r.name}  <- other round: {', '.join(ids)} ({r.why[:160]})  [{r.secs:.1f} s]")
            continue
        print(f"{'ok' if not r.why else 'OPEN':12} fast check {r.name}" + (f"  <- {r.why}" if r.why else "") + f"  [{r.secs:.1f} s]")
        if r.why:
            problems.append(r.why)
    for r in structure:
        for note in r.notes:
            print(f"note         {note}")
        print(f"{'ok' if not r.why else 'OPEN':12} fast check {r.name}" + (f"  <- {r.why}" if r.why else "") + f"  [{r.secs:.1f} s]")
        if r.why:
            problems.append(r.why)
    for i, c, state in rows:
        tag = "NOT VERIFIED" if state.startswith("blocked") else ("ok" if state == "done" else "OPEN")
        print(f"{tag:12} {c[0]} {c[1]}: {c[2][:70]}" + ("" if state == "done" else f"  <- {state}"))
    for p in problems:
        print("OPEN         " + p)
    if not a.no_write and rows:
        write_states(path, rows)
    n_open = sum(s.startswith("open") for _, _, s in rows) + len(problems)
    n_blocked = sum(s.startswith("blocked") for _, _, s in rows)
    print(f"round_check {a.id}: {sum(s == 'done' for _, _, s in rows)} done, {n_open} open, {n_blocked} not verified"
          f"  [{time.monotonic() - start:.1f} s]")
    return 1 if n_open else 0


if __name__ == "__main__":
    sys.exit(main())
