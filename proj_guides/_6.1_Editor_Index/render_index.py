"""render_index.py: writes the tree section of EDITOR_INDEX.md from EditorIndex.json (the source).

EditorIndex.json is the POI Editor's one tree (tabs, nodes, rows). EDITOR_INDEX.md holds a short hand-written head, §1.4 (the cell
model) and §5.8 (the developer switches) written by hand, and between the two GENERATED markers the tree, rendered here. Never edit
the generated section by hand: change the JSON (Unity owns it from M1) and run this script.

Usage (plain Python 3, no packages, no network):
    python render_index.py                 # rewrite the generated section of EDITOR_INDEX.md in place
    python render_index.py --check         # exit 1 if EDITOR_INDEX.md is not what the JSON renders (for a test or CI)
Every run first checks the index, and writes nothing when a check fails (each a named error):
  - the data keys (a node's and a row's) against the Lab's model: a D./P. path no Lab module defines (an assignment, an object literal's
    key; a path under a value the code makes is open);
  - the schema (`_6.1_Editor_Index/README.md`, "The JSON's shape"): a field or a row kind outside it; a node without its `scope`; a `check`
    outside the Publish nodes' ids / warn · blocks-build; a `to` or `until` that names no node or row (an old id resolves through `moved`); a retired
    number used again; `counts` that disagree with the tree;
  - Unity's generic rows: `builtBlocks` and `indexParts` at the top level; a decided, editable value row of an index part without its
    `cell` and its `options`, `range` or `source` (index_part_problems);
  - the scope: a row whose data root disagrees with its node's scope (root -> scope: SCOPE_ROOTS; a ref, view, passive or action stores
    nothing and is not checked; P, the visitor's, sits on app nodes; the Editor's own state, ui and LAB, on any node) is an error in blocks M2.0 and M2, a printed list elsewhere;
  - `shown` (nodes, tabs, counts.shown) is GENERATED from the C# sources (scan_sources, derive_shown: EditorShownRule is its twin):
    the plain run rewrites it in the JSON, `--check` fails once on a stale value.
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
ASSETS = os.path.join(HERE, "..", "..", "TileStories", "Assets")
BEGIN = "<!-- BEGIN GENERATED: render_index.py from PoiEditor/EditorIndex.json. Do not edit by hand. -->"
END = "<!-- END GENERATED -->"

KIND_MARK = {"view": " [V]", "list": " (list)", "words": " (Aa)", "action": " (button)", "passive": " (read only)", "itemList": " (item list)",
             "pick": " (pick)", "preset": " (preset)", "cue": " (cue)", "media": " (media)"}
SCOPE_NAME = {"app": "App", "wall": "Wall", "editor": "Editor"}

# the schema (_5.2 §5, _6.1 README): the row families and every field a tab, a node, a part or a row may carry
KINDS = {"row", "pick", "ref", "passive", "itemList", "list", "preset", "words", "cue", "media", "action", "group", "view"}
TAB_FIELDS = {"id", "number", "name", "labTab", "owner", "block", "shown", "line", "help", "nodes"}
NODE_FIELDS = {"id", "number", "name", "role", "owner", "status", "sub", "help", "block", "shown", "data", "unity", "test", "lab", "parts", "rows",
               "note", "unityTool", "flag", "never", "nodes", "list", "was", "scope"}
PART_FIELDS = {"id", "name", "status", "lab", "block", "flag", "owner", "was", "inline", "drawnInside"}
ROW_FIELDS = {"id", "name", "kind", "status", "data", "part", "help", "block", "note", "mark", "flag", "addedFromLog", "rows", "to", "owner", "unity",
              "registry", "scope", "max", "pending", "check", "until", "when", "effect", "options", "range", "cell", "default", "source", "shows",
              "reads", "does", "asks", "element", "keys", "show", "item", "usedBy", "deleteAsks", "presets", "parts", "link", "cascade",
              "mediaKind", "addInPlace", "defaultBy", "perItem", "field"}
SCOPES = {"app", "wall", "editor"}
CELLS = {"none", "theme", "theme-mode", "audience", "depth", "audience-depth", "language", "language-audience"}
PUBLISH_TAB = "publish"
# a node's number by its id (filled by main): the rendered page shows a Publish line's node by its number
NODE_NUMBER = {}
CHECK_SEVERITY = {"warn", "blocks-build"}
# a data root's scope (the longest prefix wins); P is the visitor's (allowed on app nodes); other roots (Unity's field names) are not checked
SCOPE_ROOTS = [("D.effects.looks", "app"), ("D.effects.picks", "wall"), ("D.words.tx", "app"), ("D.app", "app"), ("D.theme", "app"),
               ("D.card", "app"), ("D.blocks", "app"), ("D.guide", "app"), ("D.agent", "app"), ("D.guidance", "app"), ("D.authoring", "app"),
               ("D.wall", "wall"), ("D.poi", "wall"), ("D.tour", "wall"), ("D.media", "wall"), ("P", "visitor"), ("ui", "editor"),
               ("LAB", "editor"), ("history", "editor")]
STRICT_BLOCKS = {"M2.0", "M2", "M2a", "M2b", "M2c", "M2a1", "M2a2", "M2a3", "M2a4", "M2a5", "M2a6", "M2b1", "M2b2", "M2b3", "M2b4", "M2b5", "M2b6", "M2b7", "M2b8",
                 "M3a", "M3b", "M3c", "M3d", "M3e", "M3f", "M3g", "M3h", "M3i", "M3j", "M3k"}
# the blocks whose decided editable rows must carry their family's fields (F0b reads them): M2 now, the next block's at its Lab round
FIELD_BLOCKS = {"M2", "M2a1", "M2a2", "M2a3", "M2a4", "M2a5", "M2a6", "M2b1", "M2b2", "M2b3", "M2b4", "M2b5", "M2b6", "M2b7", "M2b8"}
VALUE_KINDS = {"row", "pick", "cue", "media"}
LIST_KINDS = {"list", "itemList", "words", "preset"}
STORES_NOTHING = {"ref", "view", "passive", "action"}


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


def row_marks(r):
    """A row's schema marks after its help: what replaces it, when it applies, an unproven effect, its Publish line, its source, its fields."""
    m = []
    if r.get("until"):
        m.append("until " + r["until"])
    if r.get("when"):
        m.append("when " + r["when"])
    if r.get("effect"):
        m.append("effect: " + r["effect"])
    if r.get("check"):
        m.append("Publish " + NODE_NUMBER.get(r["check"].get("group", "?"), r["check"].get("group", "?")) + " (" + r["check"].get("severity", "?") + ")")
    if r.get("field"):
        m.append("field " + r["field"])
    if r.get("source"):
        m.append("source " + r["source"])
    if r.get("reads"):
        m.append("reads " + ", ".join(r["reads"]))
    if r.get("cell") and r["cell"] != "none":
        m.append("cell " + r["cell"])
    if r.get("options"):
        m.append("options " + " · ".join(o.get("name", o.get("key", "")) for o in r["options"]))
    if r.get("range"):
        g = r["range"]
        m.append("range %s-%s%s" % (g.get("min"), g.get("max"), (" " + g["unit"]) if g.get("unit") else ""))
    if "default" in r:
        m.append("default " + json.dumps(r["default"], ensure_ascii=False))
    return (" *" + "; ".join(m) + ".*") if m else ""


def render_rows(rows, out, depth=0):
    for r in rows:
        out.append("| " + " | ".join([
            cell(row_name(r, depth)),
            cell(status_of(r)),
            cell(code(r.get("data"))),
            cell(code(r.get("part"))),
            cell((r.get("help") or "") + item_list(r) + row_marks(r) + (" *Note: " + r["note"] + "*" if r.get("note") else "")),
        ]) + " |")
        render_rows(r.get("rows", []), out, depth + 1)


def render_node(n, domains, out, level, shown):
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
    facts = ["**Scope:** " + SCOPE_NAME.get(n.get("scope"), "?"), "**Owner:** " + domains.get(n["owner"], n["owner"]), "**Status:** " + n["status"],
             "**Block:** " + n.get("block", ""), "**Shown:** " + shown.get(n["number"], n.get("shown", ""))]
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
        render_node(c, domains, out, level + 1, shown)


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


def render(data, shown):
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
            render_node(n, domains, out, 4, shown)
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
    out.append("### 4.9.1 · Lab keys with no row yet")
    out.append("")
    out.append("Keys the Lab's code defines that no row names yet, each with the Lab round that gives it its row.")
    out.append("")
    out.append("| Keys | Its round |")
    out.append("|---|---|")
    for k in data.get("keysWithoutRow", []):
        out.append("| " + cell(code(k["key"])) + " | " + cell(k["round"]) + " |")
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


def walk_index(data):
    """Every node (depth first) with its tab, and every row with its node and its parent row."""
    nodes, rows = [], []

    def walk_rows(rs, n, parent):
        for r in rs:
            rows.append((n, r, parent))
            walk_rows(r.get("rows", []), n, r)

    def walk_node(n, t):
        nodes.append((t, n))
        walk_rows(n.get("rows", []), n, None)
        for c in n.get("nodes", []):
            walk_node(c, t)

    for t in data["tabs"]:
        for n in t["nodes"]:
            walk_node(n, t)
    return nodes, rows


def root_scope(key):
    """The scope of a data key's root (SCOPE_ROOTS, the longest prefix), or None (a Unity field name: not checked)."""
    key = (key or "").strip()
    best = None
    for pre, sc in SCOPE_ROOTS:
        if (key == pre or key.startswith(pre + ".") or key.startswith(pre + "[")) and (best is None or len(pre) > len(best[0])):
            best = (pre, sc)
    return best[1] if best else None


def row_block(n, r):
    return r.get("block") or n.get("block") or ""


def row_block_of(n, part_id, r):
    """The block that builds a row (Node.BlockOf(row)): its own, else its part's, else its node's."""
    part = next((p for p in n.get("parts", []) if p["id"] == part_id), {})
    return r.get("block") or part.get("block") or n.get("block") or ""


def index_part_problems(data):
    """Unity's generic rows: `builtBlocks` (the blocks whose parts Unity must draw) and `indexParts` (the parts Unity draws from
    their rows, with no hand drawer). A decided, editable, unflagged value row with a D.* root of an index part names its `cell`
    and its `options`, `range` or `source` (the C# owner of a list that is never copied; never beside `options`), and a typed
    `default` is one of its options. A nested row with no part is its parent's. A row of a block not in `builtBlocks` is one dimmed
    line in Unity and needs none of it."""
    bad = []
    built, parts = data.get("builtBlocks"), data.get("indexParts")
    if not isinstance(built, list) or not all(isinstance(b, str) for b in built):
        bad.append("builtBlocks: a list of block ids is missing")
    if not isinstance(parts, list):
        return bad + ["indexParts: a list of part ids is missing"]
    nodes, _rows = walk_index(data)
    known = {p["id"] for _t, n in nodes for p in n.get("parts", [])}
    for x in parts:
        if x not in known:
            bad.append("indexParts: %s is no part of the index" % x)

    def walk(rs, part, n):
        for r in rs:
            mine = r.get("part") or part
            if mine in parts and row_block_of(n, mine, r) in (built or []):
                if r.get("options") and r.get("source"):
                    bad.append("row %s (%s, part %s): options and source, never both" % (r["id"], r["name"], mine))
                if (r["status"] == "decided" and not r.get("flag") and r.get("kind") in VALUE_KINDS
                        and (r.get("data") or "").startswith("D.")):
                    miss = [] if r.get("cell") else ["cell"]
                    if not (r.get("options") or r.get("range") or r.get("source")):
                        miss.append("options, range or source")
                    if miss:
                        bad.append("row %s (%s, index part %s): missing %s" % (r["id"], r["name"], mine, ", ".join(miss)))
                    if r.get("options") and "default" in r and r["default"] not in [o.get("key") for o in r["options"]]:
                        bad.append("row %s: its default %r is none of its options" % (r["id"], r["default"]))
            walk(r.get("rows", []), mine, n)

    for _t, n in nodes:
        walk(n.get("rows", []), None, n)
    return bad


def same_name(a, b):
    """Two titles the same to a reader: case, a leading The / A / Its and a final s ignored (the inline rule)."""
    f = lambda x: re.sub(r"s$", "", re.sub(r"^(the|a|its) ", "", x.strip().lower()))
    return f(a) == f(b)


def inline_warnings(data):
    """A built node whose only part is not inline (its options sit one fold deeper than they need)."""
    nodes, _rows = walk_index(data)
    return ["node %s %s: its only part %s is not inline" % (n["number"], n["name"], n["parts"][0]["id"])
            for _t, n in nodes if str(n.get("shown", "")).startswith("built") and len(n.get("parts", [])) == 1 and not n["parts"][0].get("inline")]


def schema_problems(data):
    """The schema's named errors, and the scope list for the blocks outside STRICT_BLOCKS (printed, never an error)."""
    bad, loose = [], []
    nodes, rows = walk_index(data)
    for t in data["tabs"]:
        for k in t:
            if k not in TAB_FIELDS:
                bad.append("tab %s: unknown field %s" % (t.get("id"), k))
    check_groups = {n["id"] for t, n in nodes if t.get("id") == PUBLISH_TAB}
    ids = {}
    for t, n in nodes:
        for k in n:
            if k not in NODE_FIELDS:
                bad.append("node %s: unknown field %s" % (n["number"], k))
        if n.get("scope") not in SCOPES:
            bad.append("node %s: scope %r is not app, wall or editor" % (n["number"], n.get("scope")))
        for p in n.get("parts", []):
            for k in p:
                if k not in PART_FIELDS:
                    bad.append("part %s: unknown field %s" % (p["id"], k))
            if not p.get("inline") and not n.get("list") and same_name(p.get("name", ""), n["name"]):   # a list node's items part is the list itself
                bad.append("part %s of node %s: named as its node (%s): mark it inline or rename it" % (p["id"], n["number"], p.get("name")))
        if sum(1 for p in n.get("parts", []) if p.get("inline")) > 1:
            bad.append("node %s: more than one inline part" % n["number"])
        ids[n["id"]] = n
        ids[n["number"]] = n
    for n, r, _ in rows:
        ids[r["id"]] = r
    moved = {m["fromId"]: m["id"] for m in data.get("moved", []) if m.get("fromId")}
    retired_nums = set(data.get("retiredNumbers", []))
    for t, n in nodes:
        if n["number"] in retired_nums:
            bad.append("node %s: a retired number used again" % n["number"])

    def resolves(x):
        """A node or row id, a node number, or an old id: through `moved` (a node's old id carries its rows' ids with it)."""
        seen = 0
        while x not in ids and seen < 9:
            old = next((o for o in moved if x == o or x.startswith(o + ".")), None)
            if old is None:
                break
            x, seen = moved[old] + x[len(old):], seen + 1
        return x in ids

    for m in data.get("moved", []):
        if m.get("fromId") and not resolves(m["id"]):
            bad.append("moved %s -> %s: the new id is no node or row" % (m["fromId"], m["id"]))
    for n, r, parent in rows:
        for k in r:
            if k not in ROW_FIELDS:
                bad.append("row %s: unknown field %s" % (r["id"], k))
        if r.get("kind") not in KINDS:
            bad.append("row %s: unknown kind %r" % (r["id"], r.get("kind")))
        for k in ("to", "until"):
            if r.get(k) and not resolves(r[k]):
                bad.append("row %s: %s %s names no node or row" % (r["id"], k, r[k]))
        c = r.get("check")
        if c is not None and (not isinstance(c, dict) or c.get("group") not in check_groups or c.get("severity") not in CHECK_SEVERITY):
            bad.append("row %s: check %r needs a group (a Publish node's id) and a severity warn or blocks-build" % (r["id"], c))
        if r.get("cell") is not None and r["cell"] not in CELLS:
            bad.append("row %s: unknown cell %r" % (r["id"], r["cell"]))
        if r.get("kind") in STORES_NOTHING or r.get("flag") == "LAB" or not r.get("data"):
            continue
        for key in re.split(r",\s*", r["data"]):
            sc = root_scope(key)
            if sc is None or sc == n.get("scope") or sc == "editor" or (sc == "visitor" and n.get("scope") in ("app", "editor")):
                continue
            line = "row %s (%s, block %s): data %s is %s, its node %s is %s" % (r["id"], r["name"], row_block(n, r), key, sc, n["number"], n.get("scope"))
            (bad if row_block(n, r) in STRICT_BLOCKS else loose).append(line)
    # the family's fields: a decided, editable, shipped row of a FIELD_BLOCKS block names its exact key (unique), its options, range or source (a list its C# owner gives), its
    # cell and its default (one of its options); a list its key and cell. The Lab's and the Editor's own (a flag, a LAB or ui root) are not shipped; a words row is named by its keys
    seen = {}
    for n, r, parent in rows:
        if r["status"] != "decided" or r.get("flag") or row_block(n, r) not in FIELD_BLOCKS or r.get("kind") not in VALUE_KINDS | LIST_KINDS:
            continue
        key = r.get("data") or ""
        if key.split(".")[0] in ("LAB", "ui"):
            continue
        miss = [k for k in ("data", "cell") if not r.get(k)]
        if r["kind"] in VALUE_KINDS:
            if r["kind"] == "row" and not r.get("options") and not r.get("range") and not r.get("source"):
                miss.append("options, range or source")
            if "default" not in r:
                miss.append("default")
            elif r.get("options") and r["default"] not in [o.get("key") for o in r["options"]]:
                bad.append("row %s: its default %r is none of its options" % (r["id"], r["default"]))
        if "," in key:
            bad.append("row %s: one key per row (%s)" % (r["id"], key))
        if miss:
            bad.append("row %s (%s, block %s): missing %s" % (r["id"], r["name"], row_block(n, r), ", ".join(miss)))
        if key and key in seen and r["kind"] != "words":
            bad.append("row %s: its key %s is also %s's" % (r["id"], key, seen[key]))
        seen[key] = r["id"]
    bad.extend(index_part_problems(data))
    # tab 9 Publish stores nothing: each line a home row whose check names its node
    for t, n in nodes:
        if t.get("id") != PUBLISH_TAB:
            continue
        for r, _p in [(r, p) for nn, r, p in rows if nn is n]:
            if r.get("data") or r.get("kind") not in STORES_NOTHING:
                bad.append("row %s: tab 9 stores nothing (a view, a passive line or an action, no data)" % r["id"])
            for x in r.get("reads", []):
                home = ids.get(x)
                if not home or not isinstance(home.get("check"), dict) or home["check"].get("group") != n["id"]:
                    bad.append("row %s: its line %s is no home row whose check names %s" % (r["id"], x, n["id"]))
    c = data.get("counts", {})
    real = {"tabs": len(data["tabs"]), "nodes": len(nodes), "rows": len(rows), "decided": sum(1 for _, r, _ in rows if r["status"] == "decided"),
            "unityOnly": sum(1 for _, r, _ in rows if r["status"] == "Unity-only"), "later": sum(1 for _, r, _ in rows if r["status"] == "later"),
            "itemLists": sum(1 for _, r, _ in rows if r.get("kind") == "itemList")}
    for k, v in real.items():
        if c.get(k) != v:
            bad.append("counts.%s is %r, the tree holds %d" % (k, c.get(k), v))
    return bad, loose


SHOWN_ORDER = ["built", "built (part)", "planned", "later", "LAB"]
EDITOR_PART = re.compile(r'\[EditorPart\(\s*"([^"<]+)"(.*?)\)\]')
EDITOR_ROW = re.compile(r'\[EditorRow\(\s*"([^"<]+)"\s*\)\]')


def scan_sources():
    """What the C# registries find: every [EditorPart] id, the ids it covers and every [EditorRow] id, over the project's Editor/
    folders (TileStories.Editor by asmref), tests excluded, comment lines skipped. Returns (drawers, covered, row drawers, files)."""
    drawers, covered, rows, files = set(), set(), set(), 0
    for dp, _dn, fn in os.walk(ASSETS):
        parts = dp.replace(os.sep, "/").split("/")
        if "Editor" not in parts or "Tests" in parts:
            continue
        for f in fn:
            if not f.endswith(".cs"):
                continue
            files += 1
            with open(os.path.join(dp, f), encoding="utf-8-sig") as h:
                text = "\n".join(l for l in h.read().split("\n") if not l.lstrip().startswith("//"))
            for m in EDITOR_PART.finditer(text):
                drawers.add(m.group(1))
                covered.update(re.findall(r'"([^"]+)"', m.group(2)))
            rows.update(m.group(1) for m in EDITOR_ROW.finditer(text))
            rows.update(const_rows(text))
            drawers.update(const_rows(text, EDITOR_PART_EXPR))
    return drawers, covered, rows, files


CONST_DECL = re.compile(r'const\s+string\s+([^;]+);')
EDITOR_ROW_EXPR = re.compile(r'\[EditorRow\(\s*([^)"]*?[A-Za-z_][^)]*?)\s*\)\]')
EDITOR_PART_EXPR = re.compile(r'\[EditorPart\(\s*([A-Za-z_][\w.]*)\s*[,)]')


def const_rows(text, pattern=EDITOR_ROW_EXPR):
    """[EditorRow(Name)] / [EditorRow(Name + ".x")] (or, with EDITOR_PART_EXPR, [EditorPart(PartId)]) over the file's own `const string`
    declarations (WorldRows' row ids, EraTermRows' part id): each resolved by joining its literals and constants; an expression it
    cannot resolve (a method call) is left out"""
    consts = {}
    for m in CONST_DECL.finditer(text):
        for part in re.split(r',(?=\s*\w+\s*=)', m.group(1)):
            if "=" in part:
                name, expr = part.split("=", 1)
                consts[name.strip()] = expr.strip()

    def value(expr, depth=0):
        out = ""
        for tok in (t.strip() for t in expr.split("+")):
            if len(tok) >= 2 and tok[0] == tok[-1] == '"':
                out += tok[1:-1]
            elif tok in consts and depth < 8:
                v = value(consts[tok], depth + 1)
                if v is None:
                    return None
                out += v
            else:
                return None
        return out

    found = set()
    for m in pattern.finditer(text):
        v = value(m.group(1))
        if v:
            found.add(v)
    return found


def row_live(built, n, r, part_id, row_drawers):
    """EditorRowDispatch.IsLive: bound by `field` or a drawer, or a decided reference / passive line of a built block."""
    if r.get("flag") == "LAB":
        return False
    part_id = r.get("part") or part_id
    if r["kind"] == "group":
        return r["id"] in row_drawers or any(row_live(built, n, x, part_id, row_drawers) for x in r.get("rows", []))
    if r.get("field") or r["id"] in row_drawers:
        return True
    return (r["kind"] in ("ref", "passive") and r["status"] in ("decided", "Unity-only")
            and row_block_of(n, part_id, r) in built)


def node_units(data, n, src):
    """EditorShownRule.UnitsOf: one bool per unit (a list's items, a non-LAB part, each sub-node's), true when drawn."""
    drawers, covered, row_drawers, _files = src
    built = data["builtBlocks"]
    units = []
    if (n.get("list") or {}).get("items"):
        units.append(n["list"]["items"] in drawers)
    for p in n.get("parts", []):
        if p.get("flag") == "LAB":
            continue
        units.append(p["id"] in drawers or p["id"] in covered
                     or any(row_live(built, n, r, None, row_drawers) for r in n.get("rows", []) if r.get("part") == p["id"])
                     or (bool(n.get("unityTool")) and p.get("status") == "Unity-only"))
    for c in n.get("nodes", []):
        units += node_units(data, c, src)
    return units


def decide(units, later):
    done = sum(1 for u in units if u)
    if units and done == len(units):
        return "built", done, len(units)
    if done:
        return "built (part)", done, len(units)
    return ("later" if later else "planned"), done, len(units)


def derive_shown(data, src):
    """The `shown` of every node (by number) and tab (by id): (state, drawn, units). The twin of EditorShownRule."""
    nodes, tabs = {}, {}

    def walk(n):
        if n.get("block") == "none":
            nodes[n["number"]] = ("LAB", 0, 0)
        else:
            nodes[n["number"]] = decide(node_units(data, n, src), n.get("status") == "later")
        for c in n.get("nodes", []):
            walk(c)

    for t in data["tabs"]:
        live = [n for n in t["nodes"] if n.get("block") != "none"]
        units = [u for n in live for u in node_units(data, n, src)]
        tabs[t["id"]] = decide(units, bool(live) and all(n.get("status") == "later" for n in live))
        for n in t["nodes"]:
            walk(n)
    return nodes, tabs


def shown_counts(nodes):
    return {k: sum(1 for v in nodes.values() if v[0] == k) for k in SHOWN_ORDER}


def stale_shown(data, nodes, tabs):
    """A line per typed `shown` that is not what the sources say (nodes, tabs, counts.shown)."""
    bad = []
    for t in data["tabs"]:
        if t.get("shown") != tabs[t["id"]][0]:
            bad.append("tab %s %s: stored %r, the sources say %r" % (t["number"], t["name"], t.get("shown"), tabs[t["id"]][0]))
        for n in walk_nodes(t["nodes"]):
            if n.get("shown") != nodes[n["number"]][0]:
                bad.append("node %s %s: stored %r, the sources say %r" % (n["number"], n["name"], n.get("shown"), nodes[n["number"]][0]))
    if data["counts"].get("shown") != shown_counts(nodes):
        bad.append("counts.shown: stored %r, the sources say %r" % (data["counts"].get("shown"), shown_counts(nodes)))
    return bad


def walk_nodes(nodes):
    for n in nodes:
        yield n
        yield from walk_nodes(n.get("nodes", []))


def apply_shown(data, nodes, tabs):
    for t in data["tabs"]:
        t["shown"] = tabs[t["id"]][0]
        for n in walk_nodes(t["nodes"]):
            n["shown"] = nodes[n["number"]][0]
    data["counts"]["shown"] = shown_counts(nodes)


def shown_text(nodes):
    """A node's `shown` as the readable index prints it: built (part) says how many of its units are drawn."""
    return {num: (s + " %d of %d" % (d, t) if s == "built (part)" else s) for num, (s, d, t) in nodes.items()}


def dump_json(data):
    return json.dumps(data, indent=1, ensure_ascii=False) + "\n"


def write_shown(path, src):
    """Re-read the index NOW, set its generated `shown` and write it back (nothing else changes); the Lab's rounds write the same
    file: never write a copy read earlier. Refuses a file that is not in the canonical form (a rewrite would reformat it)."""
    with open(path, "rb") as f:
        raw = f.read().decode("utf-8")
    fresh = json.loads(raw)
    if dump_json(fresh) != raw:
        sys.stderr.write("EditorIndex.json is not in the canonical form (json.dumps indent=1): refusing to rewrite it\n")
        return None
    nodes, tabs = derive_shown(fresh, src)
    apply_shown(fresh, nodes, tabs)
    out = dump_json(fresh)
    if out != raw:
        with open(path, "wb") as f:
            f.write(out.encode("utf-8"))
        print("EditorIndex.json: `shown` regenerated from the sources")
    return fresh


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("--json", default=DEFAULT_JSON)
    ap.add_argument("--md", default=DEFAULT_MD)
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--stdout", action="store_true")
    a = ap.parse_args()
    with open(a.json, encoding="utf-8") as f:
        data = json.load(f)
    NODE_NUMBER.update({n["id"]: n["number"] for _t, n in walk_index(data)[0]})
    bad = bad_data_keys(data)
    if bad:
        sys.stderr.write("data keys the Lab's D/P model lacks (%d; a row's key must name a path a Lab module defines):\n  " % len(bad) + "\n  ".join(bad) + "\n")
        return 1
    bad, loose = schema_problems(data)
    if bad:
        sys.stderr.write("the index breaks its schema (%d; _6.1_Editor_Index/README.md, \"The JSON's shape\"):\n  " % len(bad) + "\n  ".join(bad) + "\n")
        return 1
    src = scan_sources()
    if src[3] == 0 or not src[0]:
        sys.stderr.write("no Editor source found under %s: `shown` cannot be derived\n" % ASSETS)
        return 1
    nodes, tabs = derive_shown(data, src)
    stale = stale_shown(data, nodes, tabs)
    if stale and a.check:
        sys.stderr.write("`shown` is generated, never typed: %d stale value(s) (run python render_index.py):\n  " % len(stale) + "\n  ".join(stale) + "\n")
        return 1
    if stale and not a.stdout:
        data = write_shown(a.json, src)
        if data is None:
            return 1
        nodes, tabs = derive_shown(data, src)
    print("keys with no row yet: %d lines, each with its round (EDITOR_INDEX.md 4.9.1)" % len(data.get("keysWithoutRow", [])))
    for x in inline_warnings(data):
        print("warn inline: " + x)
    if loose:
        print("scope: %d rows outside blocks M2.0 / M2 whose data root disagrees with their node's scope (their blocks move them):" % len(loose))
        for x in loose:
            print("  " + x)
    gen = render(data, shown_text(nodes))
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
