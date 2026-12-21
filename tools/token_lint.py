#!/usr/bin/env python3
"""Token-name lint without Unity: every `--ts-*` defined once, only allowed prefixes, the old (pre-level) names still in use.

python tools/token_lint.py              exit 0 green, 1 red (file:line); the full lists go to stdout
python tools/token_lint.py --baseline   rewrite tools/token_lint.baseline (today's off-prefix names; it may only shrink)

Definitions: the theme asset (every token list of every set) and the declarations in the hand-written .uss files (the generated sheet is never read).
RED  - a name defined twice in the same set of the asset, twice in one rule of a sheet, or in two hand-written sheets;
     - a name whose first word is not an allowed prefix (LEVELS + BASE) and is not in the baseline file (a new off-level name).
     - an old (pre-level) name of valores.md's «Nome antigo -> nome novo» table defined or read anywhere (U-KIT-CLEAN: deleted, never kept);
       a family row (`--ts-role-*`) bans every name with that prefix unless valores.md's rows still hold names of it (`--ts-glint-*`).
       Not read: the Lab importer's lists and the guards' banned lists (OLD_LIST_FILES), which name the old names to keep them out.
INFO - names defined and never read anywhere else (candidates: a name built in C# from a prefix reads as unused).
"""
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import theme_values  # noqa: E402  (the tiny Unity YAML reader)

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "TileStories" / "Assets"
BASELINE = ROOT / "tools" / "token_lint.baseline"
VALORES = theme_values.VALORES
TOKEN = re.compile(r"--ts-[a-z0-9]+(?:-[a-z0-9]+)*")
# the levels of AT-272: material, surface, line, element pick, component pick
LEVELS = {"mat", "surf", "line", "el", "cmp"}
# the base groups the theme already uses (global colours, ink, type, space, motion, palette)
BASE = {"family", "pal", "ink", "accent", "cta", "gold", "status", "system", "positive", "on", "clear", "hair", "line", "text", "font", "size", "space", "radius",
        "duration", "ease", "icon", "disc", "tint", "fmt"}
LISTS = ("colours", "lengths", "numbers", "durations", "easings", "fontStyles", "tints", "shadows", "fadeStops", "gradients", "picks")
SKIP_DIRS = ("Generated", "Library", "Temp")
TEXT = (".cs", ".uss", ".uxml", ".asset", ".tss")
# the files that name the old names on purpose: the Lab importer (Retired, Lab lists), the retired-name guard's own lists, the Lab sheet compare
OLD_LIST_FILES = ("ThemeTableImport.cs", "ThemeTokenGuardTests.cs", "GeneratedSheetSpecTests.cs")


def files():
    for p in sorted(ASSETS.rglob("*")):
        if p.suffix in TEXT and not any(d in p.relative_to(ASSETS).parts for d in SKIP_DIRS):
            yield p


def rel(p):
    return p.relative_to(ROOT).as_posix()


def walk_sets(node, trail, out):
    """Every dict that holds token lists, with the names in it."""
    if isinstance(node, dict):
        names = [(k, t.get("name")) for k in LISTS for t in (node.get(k) if isinstance(node.get(k), list) else []) if isinstance(t, dict) and t.get("name")]
        if names:
            out.append((trail, names))
        for k, v in node.items():
            walk_sets(v, trail + [k], out)
    elif isinstance(node, list):
        for i, v in enumerate(node):
            label = v.get("key") or v.get("knob") if isinstance(v, dict) else None
            walk_sets(v, trail + [str(label or i)], out)


def asset_lines(text_lines):
    first = {}
    for i, ln in enumerate(text_lines, 1):
        m = re.search(r"name: (--ts-[a-z0-9-]+)\s*$", ln)
        if m:
            first.setdefault(m.group(1), i)
    return first


def scan(problems):
    defined = {}   # name -> [(file, line)]
    asset = theme_values.ASSET
    lines_of = asset_lines(asset.read_text(encoding="utf-8").split("\n"))
    sets = []
    walk_sets(theme_values.read_yaml(asset), [], sets)
    for trail, names in sets:
        seen = {}
        for kind, n in names:
            defined.setdefault(n, []).append((rel(asset), lines_of.get(n, 1)))
            if n in seen:
                problems.append(f"{rel(asset)}:{lines_of.get(n, 1)}: {n} defined twice in {'/'.join(trail)} ({seen[n]} and {kind})")
            seen.setdefault(n, kind)
    uss_files = {}
    for p in files():
        if p.suffix != ".uss":
            continue
        text = re.sub(r"/\*.*?\*/", lambda m: re.sub(r"[^\n]", " ", m.group(0)), p.read_text(encoding="utf-8", errors="replace"), flags=re.S)
        for rule in re.finditer(r"([^{}]+)\{([^{}]*)\}", text):
            sel = " ".join(rule.group(1).split())
            seen = set()
            for d in re.finditer(r"(?<![\w(-])(--ts-[a-z0-9-]+)\s*:", rule.group(2)):
                n = d.group(1)
                line = text.count("\n", 0, rule.start(2) + d.start()) + 1
                if n in seen:
                    problems.append(f"{rel(p)}:{line}: {n} declared twice in {sel}")
                seen.add(n)
                defined.setdefault(n, []).append((rel(p), line))
                uss_files.setdefault((sel, n), {}).setdefault(rel(p) + ":" + str(line), line)
    for (sel, n), where in uss_files.items():
        if len(where) > 1:
            first = sorted(where)[0]
            problems.append(f"{first}: {n} declared {len(where)} times in {sel}: {', '.join(sorted(where))}")
    return defined


def read_everywhere():
    """name -> {file: count} over every hand-written text file (definitions included)."""
    use = {}
    for p in files():
        text = p.read_text(encoding="utf-8", errors="replace")
        for m in TOKEN.finditer(text):
            # `--ts-x-*` / `--ts-x-<part>` names a family (kept as the prefix `--ts-x-`), not the token `--ts-x`
            name = m.group(0) + "-" if text[m.end():m.end() + 2] in ("-*", "-<") else m.group(0)
            use.setdefault(name, {})
            use[name][rel(p)] = use[name].get(rel(p), 0) + 1
    return use


def old_names():
    """(names, families): the old names of valores.md's «Nome antigo» table, and the `--ts-x-*` family prefixes no valores row still uses."""
    text = VALORES.read_text(encoding="utf-8")
    sect = text.split("## Nome antigo", 1)[1] if "## Nome antigo" in text else ""
    rows = set(m.group(1) for m in re.finditer(r"^\|\s*`(--ts-[a-z0-9-]+)`", text.split("## Nome antigo", 1)[0], re.M))
    old, new, families = set(), set(), set()
    for line in sect.split("\n"):
        cols = [c.strip() for c in line.strip().strip("|").split("|")]
        if len(cols) != 2 or cols[0] in ("Hoje", "---"):
            continue
        new.update(m for m in TOKEN.findall(cols[1]))
        old.update(m for m in TOKEN.findall(cols[0]))
        families.update(m.group(1) + "-" for m in re.finditer(r"(--ts-[a-z0-9-]+)-\*", cols[0]))
    families = {f for f in families if not any(r.startswith(f) for r in rows | new)}
    return sorted(old - new - {f[:-1] for f in families}), sorted(families)


def old_uses(use):
    """[(old name or family, {file: count})] outside OLD_LIST_FILES."""
    names, families = old_names()
    out = []
    for n in names + families:
        hits = {}
        for name, where in use.items():
            if name == n or (n.endswith("-") and (name.startswith(n) or name == n[:-1])):
                for f, c in where.items():
                    if f.rsplit("/", 1)[-1] not in OLD_LIST_FILES:
                        hits[f] = hits.get(f, 0) + c
        if hits:
            out.append((n + ("*" if n.endswith("-") else ""), hits))
    return out


def allowed(name):
    first = name.split("-")[3] if name.count("-") >= 3 else name[len("--ts-"):]
    return first in LEVELS or first in BASE


def main():
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    problems = []
    defined = scan(problems)
    if len(defined) < 500:
        print(f"token_lint: only {len(defined)} defined names read (precondition)")
        return 1
    use = read_everywhere()
    off = sorted(n for n in defined if not allowed(n))
    if "--baseline" in sys.argv:
        BASELINE.write_text("# off-prefix --ts-* names accepted today; shrink only (python tools/token_lint.py --baseline)\n" + "\n".join(off) + "\n", encoding="utf-8")
        print(f"token_lint: baseline written, {len(off)} names")
        return 0
    base = {x for x in BASELINE.read_text(encoding="utf-8").split("\n") if x.startswith("--ts-")} if BASELINE.is_file() else set()
    for n in off:
        if n not in base:
            f, line = defined[n][0]
            problems.append(f"{f}:{line}: {n} has no allowed prefix (levels: {', '.join(sorted(LEVELS))}; base groups in tools/token_lint.py)")
    gone = sorted(n for n in base if n.startswith("--ts-") and n not in defined)
    for n in gone:
        problems.append(f"tools/token_lint.baseline: {n} is no longer defined: run `python tools/token_lint.py --baseline`")
    unused = sorted(n for n in defined if sum(use.get(n, {}).values()) <= len(defined[n]))
    olds = old_uses(use)
    for n, where in olds:
        problems.append(f"{n}: an old (pre-level) name, deleted (valores.md «Nome antigo»): " + ", ".join(f"{f} x{c}" for f, c in sorted(where.items())[:4]))
    for p in sorted(set(problems)):
        print(p)
    print(f"\ntoken_lint: {len(defined)} names defined, {len(off)} off-prefix ({len(base)} in the baseline), {len(unused)} defined and never read")
    print(f"old (pre-level) names still in use: {len(olds)}")
    for n, where in olds:
        print(f"  {n}: " + ", ".join(f"{f} x{c}" for f, c in sorted(where.items())[:6]) + (" ..." if len(where) > 6 else ""))
    print("never read (candidates):")
    for n in unused:
        print(f"  {n}  {defined[n][0][0]}:{defined[n][0][1]}")
    print(f"token_lint: {len(set(problems))} problems")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
