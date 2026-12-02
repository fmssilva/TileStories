"""render_index.py: writes the tree section of EDITOR_INDEX.md from EditorIndex.json (the source).

EditorIndex.json is the POI Editor's one tree (tabs, nodes, rows). EDITOR_INDEX.md holds a short hand-written head, §1.4 (the cell
model) and §5.8 (the developer switches) written by hand, and between the two GENERATED markers the tree, rendered here. Never edit
the generated section by hand: change the JSON (Unity owns it from M1) and run this script.

Usage (plain Python 3, no packages, no network):
    python render_index.py                 # rewrite the generated section of EDITOR_INDEX.md in place
    python render_index.py --check         # exit 1 if EDITOR_INDEX.md is not what the JSON renders (for a test or CI)
Every run first checks each data key (a node's and a row's) against the Lab's model: a D./P. path no Lab module defines (an assignment, an
object literal's key; a path under a value the code makes is open) is a named error, and nothing is written.
    python render_index.py --stdout        # print the generated section only
    python render_index.py --json PATH --md PATH   # other locations (default: Unity's PoiEditor/EditorIndex.json, the Lab's EDITOR_INDEX.md)
"""
import argparse
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_JSON = os.path.join(HERE, "..", "..", "TileStories", "Assets", "Framework", "PoiEditor", "EditorIndex.json")
DEFAULT_MD = os.path.join(HERE, "..", "_4.2_TileStories_Lab", "lab_src", "EDITOR_INDEX.md")
LAB_SRC = os.path.join(HERE, "..", "_4.2_TileStories_Lab", "lab_src", "src")
BEGIN = "<!-- BEGIN GENERATED: render_index.py from PoiEditor/EditorIndex.json. Do not edit by hand. -->"
END = "<!-- END GENERATED -->"

KIND_MARK = {"view": " [V]", "list": " (list)", "words": " (Aa)", "action": " (button)", "passive": " (read only)", "itemList": " (item list)"}


def cell(s):
    """One table cell: no newline, no unescaped pipe."""
    return ("" if s is None else str(s)).replace("\n", " ").replace("|", "\\|").strip()


def code(s):
    return "`" + s + "`" if s else ""


def status_of(x):
    st = x.get("status", "decided")
    if st != "decided" and x.get("block"):
        st += " · " + x["block"]
    if x.get("pending"):
        st += " · pending the " + x["pending"]
    return st


def row_name(r, depth):
    name = r["name"]
    if r.get("kind") == "group":
        name = "**" + name + "**"
    name += KIND_MARK.get(r.get("kind"), "")
    if r.get("kind") == "ref" and r.get("to"):
        name += " → " + r["to"]
    if r.get("flag"):
        name += " **" + r["flag"] + "**"
    return ("› " * depth) + name


def item_list(r):
    """An item list's registry, scope and cap, after its help."""
    if r.get("kind") != "itemList":
        return ""
    s = " *Item list: " + r.get("registry", "?") + ", scope " + r.get("scope", "?")
    return s + (", at most " + str(r["max"]) if r.get("max") else "") + ".*"


def render_rows(rows, out, depth=0):
    for r in rows:
        out.append("| " + " | ".join([
            cell(row_name(r, depth)),
            cell(status_of(r)),
            cell(code(r.get("data"))),
            cell(code(r.get("part"))),
            cell((r.get("help") or "") + item_list(r) + (" *Note: " + r["note"] + "*" if r.get("note") else "")),
        ]) + " |")
        render_rows(r.get("rows", []), out, depth + 1)


def render_node(n, domains, out, level):
    h = "#" * level
    title = n["number"] + " · " + n["name"] + (" " + n["role"] if n.get("role") else "")
    if n.get("flag"):
        title += " " + n["flag"]
    out.append(h + " " + title)
    out.append("")
    if n.get("sub"):
        out.append("*" + n["sub"] + "*")
        out.append("")
    if n.get("help"):
        out.append(n["help"])
        out.append("")
    facts = ["**Owner:** " + domains.get(n["owner"], n["owner"]), "**Status:** " + n["status"], "**Block:** " + n.get("block", ""),
             "**Shown:** " + n.get("shown", "")]
    if n.get("was"):
        facts.append("**Was:** " + n["was"])
    if n.get("list"):
        facts.append("**A list:** " + n["list"]["heading"] + " (" + ", ".join(n["list"]["counts"]) + ")")
    out.append("- " + " · ".join(facts))
    if n.get("data"):
        out.append("- **Data:** " + ", ".join(code(d) for d in n["data"]))
    if n.get("parts"):
        ps = []
        for p in n["parts"]:
            s = code(p["id"]) + " " + p["name"]
            extra = []
            if p.get("lab") and p["lab"] != [p["id"]]:
                extra.append("Lab: " + ", ".join(code(x) for x in p["lab"]))
            if not p.get("lab"):
                extra.append("new")
            if p.get("was"):
                extra.append("was on " + p["was"])
            if p.get("status") and p["status"] != "decided":
                extra.append(p["status"])
            if p.get("flag"):
                extra.append(p["flag"])
            if p.get("block"):
                extra.append(p["block"])
            if p.get("owner"):
                extra.append(domains.get(p["owner"], p["owner"]))
            if extra:
                s += " (" + "; ".join(extra) + ")"
            ps.append(s)
        out.append("- **Parts, in order:** " + " · ".join(ps))
    if n.get("unity"):
        out.append("- **Unity:** " + n["unity"])
    if n.get("unityTool"):
        out.append("- **Unity tool:** " + n["unityTool"])
    if n.get("test"):
        out.append("- **Test:** " + n["test"])
    if n.get("note"):
        out.append("- **Note (for the developer):** " + n["note"])
    if n.get("never"):
        out.append("- **Never owns:** " + "; ".join(n["never"]))
    out.append("")
    if n.get("rows"):
        out.append("| Row | Status | Data | Part | What it is |")
        out.append("|---|---|---|---|---|")
        render_rows(n["rows"], out)
        out.append("")
    for c in n.get("nodes", []):
        render_node(c, domains, out, level + 1)


def row_index(data):
    idx = {}

    def walk_rows(rows, num):
        for r in rows:
            idx[r["id"]] = num + " › " + r["name"] + " (" + status_of(r) + ")"
            walk_rows(r.get("rows", []), num)

    def walk_node(n):
        walk_rows(n.get("rows", []), n["number"])
        for c in n.get("nodes", []):
            walk_node(c)

    for t in data["tabs"]:
        for n in t["nodes"]:
            walk_node(n)
    return idx


def render(data):
    domains = data["legend"]["owner"]
    c = data["counts"]
    out = [BEGIN, "", "## 4 · The tree", ""]
    out.append("Generated from `PoiEditor/EditorIndex.json` (index version " + data["indexVersion"] + ", " + data["date"] + "): "
               + "%d tabs, %d nodes, %d rows (%d decided, %d Unity-only, %d later; %d item lists). " % (c["tabs"], c["nodes"], c["rows"], c["decided"], c["unityOnly"], c["later"], c.get("itemLists", 0))
               + "Nodes shown: " + ", ".join("%d %s" % (v, k) for k, v in c.get("shown", {}).items()) + ".")
    out.append("Status: **decided** = " + data["legend"]["status"]["decided"] + "; **Unity-only** = " + data["legend"]["status"]["Unity-only"]
               + "; **later** = " + data["legend"]["status"]["later"] + ". A row's **Part** is the id of the hand-written part that draws it (§5.8).")
    sh = data["legend"].get("shown", {})
    if sh:
        out.append("Shown: " + "; ".join("**" + k + "** = " + v for k, v in sh.items() if k != "rule") + ". " + sh.get("rule", "") + ".")
    out.append("Block: " + data["legend"]["block"] + ".")
    out.append("")
    out.append("### 4.0 · The tree at a glance")
    out.append("")

    def glance(n):
        s = n["number"] + " " + n["name"] + " (" + n.get("block", "") + ", " + n.get("shown", n["status"]) + ")"
        if n.get("nodes"):
            s += " [" + " · ".join(glance(x) for x in n["nodes"]) + "]"
        return s

    for t in data["tabs"]:
        out.append("- **" + t["number"] + " · " + t["name"] + "**: " + " · ".join(glance(n) for n in t["nodes"]))
    out.append("")
    out.append("### 4.0.1 · Each tab's first line")
    out.append("")
    out.append("| Tab | Its first line |")
    out.append("|---|---|")
    for t in data["tabs"]:
        out.append("| " + t["number"] + " " + t["name"] + " | " + cell(t["line"]) + " |")
    out.append("")
    for t in data["tabs"]:
        out.append("### Tab " + t["number"] + " · " + t["name"])
        out.append("")
        if t.get("block"):
            out.append("**Block:** " + t["block"] + " · **Shown:** " + t.get("shown", ""))
            out.append("")
        out.append("> " + t["line"])
        out.append("")
        if t.get("help"):
            out.append(t["help"])
            out.append("")
        for n in t["nodes"]:
            render_node(n, domains, out, 4)
    out.append("### 4.9 · The clean-ups' record")
    out.append("")
    out.append("What the clean-ups retired, renamed and moved: version 0 from the Lab's tree and the old index (`_6.0_Unity_Plan_Inputs/editor.md`), "
               + "version 1 the final app's index (`_6.12_Plan_Audit/G_index_changes.md`, proposal G).")
    out.append("")
    out.append("**Retired**")
    out.append("")
    out.append("| What | Was on | Why | Proposal |")
    out.append("|---|---|---|---|")
    for r in data["retired"]:
        out.append("| " + " | ".join(cell(x) for x in [r["name"], r.get("was"), r["why"], r.get("proposal")]) + " |")
    out.append("")
    out.append("**Renamed**")
    out.append("")
    out.append("| From | To | Note | Proposal |")
    out.append("|---|---|---|---|")
    for r in data["renamed"]:
        out.append("| " + " | ".join(cell(x) for x in [r["from"], r["to"], r.get("note"), r.get("proposal")]) + " |")
    out.append("")
    out.append("**Moved**")
    out.append("")
    out.append("| What | From | To | Proposal |")
    out.append("|---|---|---|---|")
    for r in data["moved"]:
        out.append("| " + " | ".join(cell(x) for x in [r["what"], r["from"], r["to"], r.get("proposal")]) + " |")
    out.append("")
    out.append("### 4.10 · The Lab's TODO lines, retagged")
    out.append("")
    out.append("Each TODO line of the Lab's `tree.js` with the round it named (rounds that will not run) and what it is now: a row of this tree, with its status and block, or a retired entry (4.9).")
    out.append("")
    out.append("| Lab node | The Lab's TODO | Its round | Now |")
    out.append("|---|---|---|---|")
    idx = row_index(data)
    retired = {r["id"]: r["name"] for r in data["retired"]}
    for t in data["labTodos"]:
        now = t["now"] or ""
        if now.startswith("retired:"):
            now = "retired: " + retired.get(now[8:], now[8:])
        else:
            now = idx.get(now, now)
        out.append("| " + " | ".join(cell(x) for x in [t["labNode"], t["text"], t["labRound"], now]) + " |")
    out.append("")
    out.append(END)
    return "\n".join(out) + "\n"


IDENT = r"[A-Za-z_$][\w$]*"
# an assignment to a path of the Lab's roots: D, P or D.x.y (a computed member after it: [k])
ASSIGN = re.compile(r"(?<![\w$.])([DP](?:\." + IDENT + r")*)\s*(\[[^\]]*\])?\s*=(?!=)")
KEY = re.compile(r'"([^"]*)"|\'([^\']*)\'|(' + IDENT + r'|\d+)')


def skip_ws(s, i):
    """Skip blanks, commas and comments."""
    while i < len(s):
        if s[i] in " \t\r\n,":
            i += 1
        elif s.startswith("/*", i):
            j = s.find("*/", i + 2)
            i = len(s) if j < 0 else j + 2
        elif s.startswith("//", i):
            j = s.find("\n", i)
            i = len(s) if j < 0 else j + 1
        else:
            break
    return i


def skip_str(s, i):
    q = s[i]
    i += 1
    while i < len(s) and s[i] != q:
        i += 2 if s[i] == "\\" else 1
    return i + 1


def obj_keys(s, i, base, out, opened):
    """The object literal at s[i] ('{'): each key's path under base (nested literals too). A value that is not a plain literal (a call,
    a variable, an array) leaves its path open: anything under it is the code's to make."""
    i += 1
    while i < len(s):
        i = skip_ws(s, i)
        if i >= len(s) or s[i] == "}":
            return i + 1
        if s[i] in ")]":
            return i
        start = i
        if s.startswith("...", i):
            opened.add(base)
        m = KEY.match(s, i)
        if m:
            j = skip_ws(s, m.end())
            if j < len(s) and s[j] == ":":
                key = base + "." + (m.group(1) or m.group(2) or m.group(3))
                out.add(key)
                i = skip_ws(s, j + 1)
                if i < len(s) and s[i] == "{":
                    i = obj_keys(s, i, key, out, opened)
                    continue
                if not re.match(r'[-\d"\'tfn]', s[i:i + 1]):
                    opened.add(key)
        depth = 0
        while i < len(s):
            if s.startswith("/*", i) or s.startswith("//", i):
                i = skip_ws(s, i)
                continue
            c = s[i]
            if c in "\"'`":
                i = skip_str(s, i)
                continue
            if c in "([{":
                depth += 1
            elif c in ")]}":
                if depth == 0:
                    break
                depth -= 1
            elif c == "," and depth == 0:
                break
            i += 1
        if i == start:
            return i
    return i


def lab_paths():
    """Every D./P. path the Lab's modules define (an assignment, an object literal's keys, each prefix) and the open ones (a value the code
    makes: a call, a variable, an array, a computed member, a declared field's cells)."""
    defined, opened = set(), set()
    for dirpath, _, files in os.walk(LAB_SRC):
        for f in files:
            if not f.endswith(".js"):
                continue
            with open(os.path.join(dirpath, f), encoding="utf-8") as fh:
                s = fh.read()
            for m in ASSIGN.finditer(s):
                p = m.group(1)
                defined.add(p)
                if m.group(2):
                    opened.add(p)
                    continue
                j = skip_ws(s, m.end())
                if j < len(s) and s[j] == "{":
                    obj_keys(s, j, p, defined, opened)
                elif not re.match(r'[-\d"\'tfn]', s[j:j + 1]):
                    opened.add(p)
            for m in re.finditer(r'Object\.assign\(([DP](?:\.' + IDENT + r')*)\s*,\s*(?=\{)', s):
                obj_keys(s, m.end(), m.group(1), defined, opened)
            for m in re.finditer(r'scopeDeclare\("([DP]\.[^"]+)"', s):
                opened.add(m.group(1))
    for p in list(defined):
        q = p.split(".")
        for k in range(2, len(q)):
            defined.add(".".join(q[:k]))
    return defined, opened


def key_found(key, defined, opened):
    """A data key the Lab's model holds: defined, or under an open path ("*" or "[]" a list's item)."""
    key = key.replace("[]", ".*")
    if key in defined:
        return True
    q = key.split(".")
    for k in range(len(q) - 1, 0, -1):
        pre = ".".join(q[:k])
        if pre in opened or (pre in defined and q[k] == "*"):
            return True
    return False


def bad_data_keys(data):
    """Every data key (a node's or a row's; a list of keys separated by commas) that names a D./P. path the Lab's model lacks, by name."""
    if not os.path.isdir(LAB_SRC):
        return ["the Lab's src was not found: " + LAB_SRC]
    defined, opened = lab_paths()
    bad = []

    def check(where, keys):
        for key in re.split(r",\s*", keys or ""):
            key = key.strip()
            if re.match(r"^[DP]\.", key) and not key_found(key, defined, opened):
                bad.append(where + ": " + key)

    def walk_rows(rows):
        for r in rows:
            check(r["id"], r.get("data"))
            walk_rows(r.get("rows", []))

    def walk_node(n):
        for k in n.get("data") or []:
            check(n["id"], k)
        walk_rows(n.get("rows", []))
        for c in n.get("nodes", []):
            walk_node(c)

    for t in data["tabs"]:
        for n in t["nodes"]:
            walk_node(n)
    return bad


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("--json", default=DEFAULT_JSON)
    ap.add_argument("--md", default=DEFAULT_MD)
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--stdout", action="store_true")
    a = ap.parse_args()
    with open(a.json, encoding="utf-8") as f:
        data = json.load(f)
    bad = bad_data_keys(data)
    if bad:
        sys.stderr.write("data keys the Lab's D/P model lacks (%d; a row's key must name a path a Lab module defines):\n  " % len(bad) + "\n  ".join(bad) + "\n")
        return 1
    gen = render(data)
    if a.stdout:
        sys.stdout.buffer.write(gen.encode("utf-8"))
        return 0
    with open(a.md, encoding="utf-8", newline="") as f:
        md = f.read()
    i, j = md.find(BEGIN), md.find(END)
    if i < 0 or j < 0 or j < i:
        sys.stderr.write("EDITOR_INDEX.md has no GENERATED markers\n")
        return 2
    new = md[:i] + gen.rstrip("\n") + md[j + len(END):]
    if a.check:
        if new != md:
            sys.stderr.write("EDITOR_INDEX.md is out of date: run python render_index.py\n")
            return 1
        print("EDITOR_INDEX.md matches EditorIndex.json")
        return 0
    if new != md:
        with open(a.md, "w", encoding="utf-8", newline="") as f:
            f.write(new)
        print("EDITOR_INDEX.md: tree section rewritten from EditorIndex.json")
    else:
        print("EDITOR_INDEX.md: already current")
    return 0


if __name__ == "__main__":
    sys.exit(main())
