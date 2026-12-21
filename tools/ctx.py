#!/usr/bin/env python3
"""ctx.py -- the TileStories project map, generated from disk each time it runs (spec: tools/ctx_spec.md).

Replaces the hand-written tree of .clinerules/10-structure.md section 5 and reading EDITOR_INDEX.md in full.
Python 3 standard library only; ASCII markdown on stdout; any exception -> a message and exit 2 (a GATE item:
fall back to `--tree`, then the archived tree, then Glob, as 10 section 0 says).

  ctx.py <Domain> [--focus <folder>...] [--node <id>...]   the round context (budget 70 k chars)
  ctx.py --find "<words>" [--in code,editor,tokens,guides] every match, path:line -- description
  ctx.py --tree [<path>]                                   the whole generated map
  ctx.py --check                                           missing descriptions, stale notes, missing DOMAINS.md paths
  ctx.py --budget [--rules-root <dir>]                     always-read chars per role vs the caps
  ctx.py --domains                                         the DOMAINS.md rows
  ctx.py --level L0 | L1 <Domain> | L2 <id> | kit            one card of the project by levels (tools/ctx_levels.py)
  ctx.py --round <id> [--verify]                           the round's context.md (L0 + L1 + its owners' L2 cards)
  ctx.py --links [--since <commit>]                        owners named by domain docs resolve; registry rows match disk
"""

import argparse
import fnmatch
import glob
import json
import os
import re
import sys
import time
import unicodedata

# ----------------------------------------------------------------------------------------------------------------------
# ASCII output
# ----------------------------------------------------------------------------------------------------------------------

_ASCII = {
    "·": ".", "›": ">", "‹": "<", "→": "->", "←": "<-", "↔": "<->", "⇒": "=>",
    "—": "--", "–": "-", "−": "-", "‘": "'", "’": "'", "“": '"', "”": '"',
    "…": "...", "×": "x", "≤": "<=", "≥": ">=", "≠": "!=", "⚠": "(!)", "↺": "(reset)",
    "▶": ">", "▸": ">", "◀": "<", "§": "S", "°": " deg", "±": "+/-", "•": "*",
    "✓": "ok", "✔": "ok", "✗": "x", "✕": "x", " ": " ", " ": " ", " ": " ",
    "½": "1/2", "¼": "1/4", "¾": "3/4", "★": "*", "☆": "*", "≈": "~", "«": '"',
    "»": '"', "↑": "^", "↓": "v", "↵": "<-", "✕": "x", "²": "2", "³": "3",
}


def ascii_text(s):
    """Any text -> printable ASCII (common symbols mapped, accents stripped, the rest dropped)."""
    if s is None:
        return ""
    s = str(s)
    if s.isascii():
        return s
    out = []
    for ch in s:
        if ch.isascii():
            out.append(ch)
        elif ch in _ASCII:
            out.append(_ASCII[ch])
        else:
            dec = unicodedata.normalize("NFKD", ch)
            out.append("".join(c for c in dec if c.isascii()))
    return "".join(out)


def clip(s, n):
    """One line, at most n chars, cut at a word with '...'."""
    s = " ".join(str(s).split())
    if n is None or len(s) <= n:
        return s
    cut = s[: max(0, n - 3)]
    if " " in cut[n // 2:]:
        cut = cut[: cut.rfind(" ")]
    return cut.rstrip(" ,;:-") + "..."


_ABBREV = ("e.g", "i.e", "vs", "etc", "no", "cf", "approx", "fig", "st", "mr", "dr")


def first_sentence(text, cap=160):
    """The first sentence of a comment block (a period, ! or ? followed by a space or the end), at most cap chars."""
    t = " ".join(text.split())
    if not t:
        return ""
    for m in re.finditer(r"[.!?](?=\s|$)", t):
        before = t[: m.start()]
        word = before.split(" ")[-1].lower().lstrip("(")
        if word in _ABBREV or (len(word) == 1 and word.isalpha()):
            continue
        t = t[: m.end()]
        break
    return clip(t, cap)


# ----------------------------------------------------------------------------------------------------------------------
# Settings: DOMAINS.md, notes.tsv
# ----------------------------------------------------------------------------------------------------------------------

MEDIA_EXT = {".png", ".jpg", ".jpeg", ".avif", ".webp", ".gif", ".tga", ".psd", ".exr", ".mp3", ".wav", ".ogg", ".mp4",
             ".webm", ".mov", ".vtt", ".ttf", ".otf", ".glb", ".gltf", ".fbx", ".obj", ".bytes", ".svg"}
CODE_EXT = {".cs", ".uss", ".uxml", ".tss", ".py", ".js", ".java"}
DEFAULT_COLLAPSED = ["TextMesh Pro", "XR", "Settings", "Plugins", "UI Toolkit", "AddressableAssetsData"]
DEFAULT_CAPS = {"ctx": 70000, "bigpicture": 4000, "worker": 66000, "architect": 86000, "claude": 2000}
NOTES_DIR = "tools/notes"  # the registry: one <Domain>.tsv per Framework domain, Apps.tsv, _project.tsv
DEFAULT_INDEX = ["TileStories/Assets/Framework/PoiEditor/EditorIndex.json",
                 "TileStories/Assets/Framework/PoiEditor/Editor/EditorIndex.json",
                 "proj_guides/_6.1_Editor_Index/EditorIndex.json"]
DEFAULT_HEAD = ["TileStories/Assets/Framework/PoiEditor/EDITOR_INDEX.md",
                "proj_guides/_6.1_Editor_Index/EDITOR_INDEX.md",
                "proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md"]
THEME_USS = "Services/Runtime/Ui/Theme/Generated/Theme.default.uss"
SKIP_DIRS = {"Library", "Temp", "Logs", "obj", "node_modules", "__pycache__", ".git"}


class Domain:
    def __init__(self, row):
        g = lambda k: row.get(k, "").strip()
        self.name = g("domain")
        self.folder = g("folder").strip("`").rstrip("/")
        self.level = g("level")
        self.status = g("status") or "built"
        self.owners = [o.strip().strip("`") for o in re.split(r"[,;]", g("editor owners")) if o.strip() not in ("", "-")]
        self.guide = _cells(g("guide"))
        self.kit = _cells(g("kit"))
        self.sheet = g("sheet").strip("`")
        self.lab = _cells(g("lab files"))
        self.tokens = _cells(g("token sheets"))
        self.row = row

    @property
    def planned(self):
        return self.status.lower().startswith("planned")


def _cells(v):
    return [c.strip().strip("`") for c in re.split(r";|,(?![^()]*\))", v) if c.strip().strip("`") not in ("", "-")]


class Repo:
    """Every input ctx.py reads, found once; warnings collect for the footer."""

    def __init__(self, root):
        self.root = os.path.abspath(root)
        self.unity = os.path.join(self.root, "TileStories")
        self.assets = os.path.join(self.unity, "Assets")
        self.warnings = []
        self.settings, self.domains, self.domains_rel = self._read_domains()
        self.caps = dict(DEFAULT_CAPS)
        for part in re.split(r"[,;]", self.settings.get("caps", "")):
            m = re.match(r"\s*(\w+)\s*~?\s*(\d+)\s*(k?)", part)
            if m:
                self.caps[m.group(1).lower()] = int(m.group(2)) * (1000 if m.group(3) else 1)
        self.strict = self.settings.get("strict", "off").strip().lower() in ("on", "true", "yes", "1")
        self.collapsed = [c.strip() for c in self.settings.get("collapsed", "").split(",") if c.strip()] or DEFAULT_COLLAPSED
        self.big = [b.strip() for b in self.settings.get("big", "Card, PoiEditor").split(",") if b.strip()]
        self.note_globs = []
        self.notes, self.notes_rel = self._read_notes()

    def p(self, rel):
        return os.path.join(self.root, *rel.split("/"))

    def rel(self, path):
        return os.path.relpath(path, self.root).replace(os.sep, "/")

    def first_existing(self, rels):
        for r in rels:
            if r and os.path.exists(self.p(r)):
                return r
        return None

    def _read_domains(self):
        rel = self.first_existing(["proj_guides/DOMAINS.md", "DOMAINS.md"])
        settings, domains = {}, []
        if not rel:
            self.warnings.append("DOMAINS.md not found (proj_guides/DOMAINS.md or ./DOMAINS.md): no owners, guides or caps")
            return settings, domains, None
        section, header = "", None
        with open(self.p(rel), encoding="utf-8") as f:
            for line in f:
                s = line.rstrip("\n")
                if s.startswith("## "):
                    section, header = s[3:].strip().lower(), None
                    continue
                if section.startswith("settings"):
                    m = re.match(r"^- \*{0,2}([\w ]+?)\*{0,2}:\s*(.*)$", s)
                    if m:
                        settings[m.group(1).strip().lower()] = m.group(2).strip()
                elif section.startswith("domains") and s.startswith("|"):
                    cells = [c.strip() for c in s.strip().strip("|").split("|")]
                    if header is None:
                        header = [c.lower() for c in cells]
                    elif not set(s) <= set("|-: "):
                        domains.append(Domain(dict(zip(header, cells))))
        return settings, domains, rel

    def _read_notes(self):
        cands = [c.strip("` ") for c in re.split(r"[;,]", self.settings.get("notes", ""))]
        cands = [NOTES_DIR] + cands + ["tools/structure/notes.tsv", "tools/notes.tsv"]
        rel = self.first_existing(cands)
        notes = {}
        self.notes_file = {}  # path -> the registry file that holds its row
        if not rel:
            self.warnings.append("no registry (%s/*.tsv or tools/notes.tsv): folders undescribed" % NOTES_DIR)
            return notes, None
        files = sorted(glob.glob(os.path.join(self.p(rel), "*.tsv"))) if os.path.isdir(self.p(rel)) else [self.p(rel)]
        for fp in files:
            frel = self.rel(fp)
            with open(fp, encoding="utf-8") as f:
                for no, line in enumerate(f, 1):
                    line = line.rstrip("\n")
                    if not line.strip() or line.startswith("#") or "\t" not in line:
                        continue
                    path, text = line.split("\t", 1)
                    path = path.strip().rstrip("/")
                    notes[path] = (text.strip(), no)
                    self.notes_file[path] = frel
        self.note_globs = [(p, v) for p, v in notes.items() if "*" in p or "?" in p]
        return notes, rel

    def note_where(self, path):
        """`<registry file>:<line>` of a path's row."""
        return "%s:%d" % (self.notes_file.get(path, self.notes_rel), self.notes.get(path, ("", 0))[1])

    def note_for(self, rel):
        """A path's notes.tsv row: its own, else the first glob row that matches it (e.g. `Data/places/*.json`)."""
        if rel in self.notes:
            return self.notes[rel]
        for pat, v in self.note_globs:
            if fnmatch.fnmatchcase(rel, pat):
                return v
        return None

    def domain(self, name):
        n = name.strip().strip("/").lower()
        for d in self.domains:
            if d.name.lower() == n or d.folder.lower() == n or d.folder.lower().split("/")[-1] == n:
                return d
        return None

    def index_rel(self):
        cands = [c.strip("` ") for c in re.split(r"[;,]", self.settings.get("editorindex", ""))] + DEFAULT_INDEX
        return self.first_existing(cands), [c for c in cands if c]

    def head_rel(self):
        cands = [c.strip("` ") for c in re.split(r"[;,]", self.settings.get("editorindexhead", ""))] + DEFAULT_HEAD
        return self.first_existing(cands)


# ----------------------------------------------------------------------------------------------------------------------
# The tree: every file and folder under TileStories/Assets, with its description
# ----------------------------------------------------------------------------------------------------------------------

TYPE_RE = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*((?:(?:public|internal|private|protected|static|sealed|abstract|readonly|partial|"
                     r"unsafe|new|ref|file)\s+)*)(class|struct|enum|interface|record)\s+(?:struct\s+|class\s+)?(\w+)")
MEMBER_RE = re.compile(r"^\s*(public|internal)\s+(?:(?:static|override|virtual|abstract|sealed|async|new|unsafe|extern|"
                       r"partial|readonly)\s+)*(?!class\b|struct\b|enum\b|interface\b|record\b|event\b|delegate\b)"
                       r"[\w<>\[\],.?() ]*?[\w>\]?]\s+(\w+)\s*(?:<[^>()]*>)?\s*\(")


class Node:
    __slots__ = ("name", "rel", "is_dir", "children", "parent", "desc", "src", "note", "types", "itypes", "members",
                 "header", "header_line", "collapsed", "ext", "nfiles", "inner_notes")

    def __init__(self, name, rel, is_dir, parent=None):
        self.name, self.rel, self.is_dir, self.parent = name, rel, is_dir, parent
        self.children = []
        self.desc, self.src, self.note = "", "none", ""
        self.types, self.itypes, self.members = [], [], []
        self.header, self.header_line = "", 0
        self.collapsed = False
        self.inner_notes = []
        self.ext = "" if is_dir else os.path.splitext(name)[1].lower()
        self.nfiles = 0

    @property
    def label(self):
        return self.name + ("/" if self.is_dir else "")

    def walk(self):
        yield self
        for c in self.children:
            yield from c.walk()

    def files(self):
        return [n for n in self.walk() if not n.is_dir]


def _read(path):
    with open(path, encoding="utf-8-sig", errors="replace") as f:
        return f.read()


def parse_cs(text, stem=None):
    """(header block, its first line number, public types, public+internal types, members) of a C# file."""
    lines = text.split("\n")
    first_type, types, itypes, members, alltypes = None, [], [], [], []
    in_block = False
    for i, line in enumerate(lines):
        st = line.strip()
        if in_block:
            if "*/" in st:
                in_block = False
            continue
        if st.startswith("/*"):
            in_block = "*/" not in st
            continue
        if st.startswith("//") or not st:
            continue
        m = TYPE_RE.match(line)
        if m:
            mods = m.group(1).split()
            if first_type is None:
                first_type = i
            doc, doc_line = _comment_above(lines, i)
            alltypes.append((m.group(3), doc, doc_line))
            if "public" in mods:
                types.append((m.group(3), i + 1, m.group(2), doc))
            if "public" in mods or "internal" in mods:
                itypes.append((m.group(3), i + 1, m.group(2), doc))
            continue
        mm = MEMBER_RE.match(line)
        if mm:
            sig = st.split("{")[0].split("=>")[0].strip()
            members.append((mm.group(2), i + 1, clip(sig, 110)))
    # the file's own type (named like the file, "A.B.cs" -> A) speaks for the file when its comment exists
    main = next(((d, ln) for name, d, ln in alltypes if stem and name == stem.split(".")[0] and d), None)
    block, start = main if main else _comment_above(lines, first_type)
    if not block:
        block, start = _first_comment(lines, first_type if first_type is not None else len(lines))
    if not block:  # no file header: the first documented type, else the first comment anywhere (a partial's)
        doc = next(((t[3], t[1]) for t in itypes if t[3]), None)
        block, start = doc if doc else _first_comment(lines, len(lines))
        block = block.strip(" -")
    return block, start, types, itypes, members


def _strip_comment(st):
    st = st.strip()
    for p in ("///", "//", "/**", "/*", "*/", "*"):
        if st.startswith(p):
            st = st[len(p):]
            break
    if st.endswith("*/"):
        st = st[:-2]
    st = re.sub(r"</?(summary|remarks|para|c|code|see[^>]*)/?>", "", st)
    return st.strip()


def _comment_above(lines, idx):
    if idx is None:
        return "", 0
    j = idx - 1
    while j >= 0 and (lines[j].strip().startswith("[") or not lines[j].strip() or lines[j].strip().startswith("#")):
        if not lines[j].strip() and j < idx - 3:
            break
        j -= 1
    got = []
    if j >= 0 and lines[j].strip().endswith("*/"):
        k = j
        while k >= 0 and "/*" not in lines[k]:
            k -= 1
        got = [_strip_comment(l) for l in lines[max(k, 0): j + 1]]
        return " ".join(g for g in got if g), max(k, 0) + 1
    while j >= 0 and lines[j].strip().startswith("//"):
        got.insert(0, _strip_comment(lines[j]))
        j -= 1
    return " ".join(g for g in got if g), j + 2


def _first_comment(lines, limit):
    i = 0
    while i < min(limit, len(lines)):
        st = lines[i].strip()
        if st.startswith("//"):
            got, start = [], i + 1
            while i < len(lines) and lines[i].strip().startswith("//"):
                got.append(_strip_comment(lines[i]))
                i += 1
            text = " ".join(g for g in got if g)
            if text:
                return text, start
            continue
        if st.startswith("/*"):
            got, start = [], i + 1
            while i < len(lines):
                got.append(_strip_comment(lines[i]))
                if "*/" in lines[i]:
                    break
                i += 1
            return " ".join(g for g in got if g), start
        i += 1
    return "", 0


def parse_other(path, ext):
    """(header block, line) of a .uss/.tss/.uxml/.py/.js/.java file: its first comment or docstring."""
    try:
        text = _read(path)
    except OSError:
        return "", 0
    lines = text.split("\n")
    if ext == ".uxml":
        m = re.search(r"<!--(.*?)-->", text, re.S)
        if m:
            return " ".join(m.group(1).split()), text[: m.start()].count("\n") + 1
        return "", 0
    if ext == ".py":
        m = re.match(r'(?:\s*#[^\n]*\n)*\s*[rubRUB]?("""|\'\'\')(.*?)\1', text, re.S)
        if m:
            return " ".join(m.group(2).split()), text[: m.start(2)].count("\n") + 1
        for i, line in enumerate(lines):
            st = line.strip()
            if st.startswith("#") and not st.startswith("#!") and "coding" not in st:
                return st.lstrip("# "), i + 1
            if st and not st.startswith("#"):
                break
        return "", 0
    return _first_comment(lines, len(lines))


class Tree:
    def __init__(self, repo):
        self.repo = repo
        self.asm_guid, self.asmdefs, self.asmrefs = {}, [], []
        self.by_rel = {}
        self.root = self._build()

    def _build(self):
        r = self.repo
        root = Node("Assets", "TileStories/Assets", True)
        self.by_rel[root.rel] = root
        if not os.path.isdir(r.assets):
            r.warnings.append("TileStories/Assets not found: the project tree is empty")
            return root
        self._scan(root, r.assets, 0)
        for n in root.walk():
            if n.ext == ".asmdef":
                self._asmdef(n)
        for n in root.walk():
            self._describe(n)
        self._count(root)
        return root

    def _scan(self, node, path, depth):
        try:
            entries = sorted(os.scandir(path), key=lambda e: e.name.lower())
        except OSError:
            return
        for e in entries:
            if e.name.endswith(".meta") or e.name.startswith(".") or e.name in SKIP_DIRS:
                continue
            if e.name.startswith("InitTestScene") and e.name.endswith(".unity"):
                continue
            is_dir = e.is_dir()
            child = Node(e.name, node.rel + "/" + e.name, is_dir, node)
            node.children.append(child)
            self.by_rel[child.rel] = child
            if is_dir:
                if depth == 0 and e.name in self.repo.collapsed:
                    child.collapsed = True
                    pre = child.rel + "/"
                    child.inner_notes = sorted((k[len(pre):], v[0]) for k, v in self.repo.notes.items() if k.startswith(pre))
                    continue
                self._scan(child, e.path, depth + 1)

    def _count(self, node):
        if not node.is_dir:
            return 1
        node.nfiles = sum(self._count(c) for c in node.children)
        return node.nfiles

    def _asmdef(self, n):
        try:
            data = json.loads(_read(self.repo.p(n.rel)))
        except (OSError, ValueError):
            self.repo.warnings.append("unreadable asmdef: " + n.rel)
            return
        guid = ""
        try:
            m = re.search(r"guid:\s*([0-9a-f]{32})", _read(self.repo.p(n.rel) + ".meta"))
            guid = m.group(1) if m else ""
        except OSError:
            pass
        info = {"node": n, "name": data.get("name", n.name[:-7]), "refs": data.get("references", []),
                "defines": data.get("defineConstraints", []), "guid": guid, "dir": n.parent.rel}
        if guid:
            self.asm_guid[guid] = info["name"]
        self.asmdefs.append(info)

    def ref_name(self, ref):
        if ref.startswith("GUID:"):
            return self.asm_guid.get(ref[5:], ref)
        return ref

    def _describe(self, n):
        r = self.repo
        note = r.note_for(n.rel)
        n.note = note[0] if note else ""
        if n.is_dir:
            n.desc, n.src = (n.note, "notes") if n.note else (self._auto_folder(n), "auto")
            if not n.desc:
                n.src = "none"
            return
        if n.ext == ".cs":
            try:
                block, line, types, itypes, members = parse_cs(_read(r.p(n.rel)), os.path.splitext(n.name)[0])
            except OSError:
                block, line, types, itypes, members = "", 0, [], [], []
            n.header, n.header_line, n.types, n.itypes, n.members = block, line, types, itypes, members
        elif n.ext in CODE_EXT:
            n.header, n.header_line = parse_other(r.p(n.rel), n.ext)
        elif n.ext == ".asmref":
            try:
                ref = json.loads(_read(r.p(n.rel))).get("reference", "")
                self.asmrefs.append({"node": n, "ref": self.ref_name(ref), "dir": n.parent.rel})
                n.header = "joins this folder to %s (by GUID)" % self.ref_name(ref)
            except (OSError, ValueError):
                pass
        elif n.ext == ".asmdef":
            info = next((a for a in self.asmdefs if a["node"] is n), None)
            if info:
                refs = [short_asm(self.ref_name(x)) for x in info["refs"]]
                n.header = "assembly %s: references %s" % (info["name"], ", ".join(refs) or "nothing")
        if n.header:
            n.desc, n.src = first_sentence(n.header), "header"
            if n.note:
                n.desc += " [note: %s]" % n.note
        elif n.note:
            n.desc, n.src = n.note, "notes"
        elif n.parent is not None and n.parent.note and (n.name in n.parent.note or
                                                         os.path.splitext(n.name)[0] in n.parent.note):
            n.src = "folder"  # named in its folder's note (the old tree's "Folder/ -- a.mat, b.mat: ..." lines)

    def _auto_folder(self, n):
        """A folder with no notes row, described by the domain shape (10 S1.4) or by the assembly file it holds."""
        asm = next((c for c in n.children if c.ext in (".asmdef", ".asmref")), None)
        if asm is not None and asm.ext == ".asmref":
            try:
                ref = self.ref_name(json.loads(_read(self.repo.p(asm.rel))).get("reference", ""))
                owner = n.parent.parent.name if n.parent.name in ("Tests", "Runtime") and n.parent.parent else n.parent.name
                return "%s's %s (joins %s by .asmref)" % (owner, n.name, ref)
            except (OSError, ValueError):
                return ""
        if n.parent is not None and n.parent.name == "Rules":
            return "pure rules: %s (Rules/<Feature>/, 10 S1.4)" % n.name
        if n.name == "Screen":
            return "%s's screen-space views (UI Toolkit: .cs, .uss, .uxml)" % n.parent.name
        if n.name == "World":
            return "%s's world-space views (uGUI on the wall)" % n.parent.name
        return ""

    def find(self, rel):
        return self.by_rel.get(rel.rstrip("/"))

    def resolve(self, path):
        """A user's path (repo-relative, Assets-relative or Framework-relative) -> its node."""
        p = path.replace("\\", "/").strip("/")
        for cand in (p, "TileStories/" + p, "TileStories/Assets/" + p, "TileStories/Assets/Framework/" + p,
                     "TileStories/Assets/Apps/" + p):
            if cand in self.by_rel:
                return self.by_rel[cand]
        return None

    def owner_of(self, node):
        """The assembly a node compiles into: the nearest .asmdef or .asmref above it."""
        dirs = {a["dir"]: a["name"] for a in self.asmdefs}
        dirs.update({a["dir"]: a["ref"] for a in self.asmrefs})
        n = node if node.is_dir else node.parent
        while n is not None:
            if n.rel in dirs:
                return dirs[n.rel]
            n = n.parent
        return None


def short_asm(name):
    return name[len("TileStories."):] if name.startswith("TileStories.") else name


def child_order(node):
    """Assembly files first, then Data/, Rules/, Screen/, World/, then the other files, then the other folders."""
    first = {"Data": 0, "Rules": 1, "Screen": 2, "World": 3}

    def key(c):
        if c.ext in (".asmdef", ".asmref"):
            return (0, 0, c.name.lower())
        if c.is_dir and c.name in first:
            return (1, first[c.name], "")
        return (2 if not c.is_dir else 3, 0, c.name.lower())

    return sorted(node.children, key=key)


def is_media(n):
    return (not n.is_dir) and n.ext in MEDIA_EXT and not n.note


def type_names(n):
    stem = os.path.splitext(n.name)[0]
    extra = [t[0] for t in n.types if t[0] != stem]
    seen = []
    for t in extra:
        if t not in seen:
            seen.append(t)
    return seen


def file_label(n):
    extra = type_names(n)
    return n.name + (" (%s)" % ", ".join(extra[:6]) + ("" if len(extra) <= 6 else " +%d" % (len(extra) - 6)) if extra else "")


def render(node, depth=0, cap=160, names_only=lambda n: False, counts_only=lambda n: False, out=None, stats=None):
    """The tree under node as '-' bullets, two-space indentation, ' -- ' descriptions (the old tree's format)."""
    out = [] if out is None else out
    stats = {"undescribed": 0, "hidden": 0} if stats is None else stats
    pad = "  " * depth
    tag = ""
    if node.is_dir and node.collapsed:
        tag = " [third-party: folder level only]"
    elif node.is_dir and node.nfiles == 0:
        tag = " [empty]"
    own_files = [c for c in node.children if not c.is_dir] if node.is_dir and not node.collapsed else []
    if own_files and counts_only(node):
        tag += " (%d file%s)" % (len(own_files), "" if len(own_files) == 1 else "s")
    line = pad + "- " + node.label + tag
    if node.desc:
        line += " -- " + clip(node.desc, cap)
    out.append(line)
    if not node.is_dir:
        return out
    if node.collapsed:
        for relp, note in node.inner_notes:
            out.append(pad + "  - " + relp + " -- " + clip(note, cap))
        return out
    kids = child_order(node)
    files = [c for c in kids if not c.is_dir]
    dirs = [c for c in kids if c.is_dir]
    if counts_only(node) and files:
        stats["hidden"] += len(files)  # the count sits on the folder's own line
    elif names_only(node) and files:
        out.append(pad + "  - " + ", ".join(file_label(f) for f in files))
        stats["undescribed"] += len(files)
    else:
        media = [f for f in files if is_media(f)]
        for f in files:
            if f in media:
                continue
            fl = pad + "  - " + f.name
            if f.desc:
                fl += " -- " + clip(f.desc, cap)
            elif type_names(f):
                fl += " (" + ", ".join(type_names(f)) + ")"
            out.append(fl)
        if media:
            shown = ", ".join(m.name for m in media[:10]) + (", +%d more" % (len(media) - 10) if len(media) > 10 else "")
            out.append(pad + "  - (media) " + shown)
    for d in dirs:
        render(d, depth + 1, cap, names_only, counts_only, out, stats)
    return out


# ----------------------------------------------------------------------------------------------------------------------
# The Editor index (JSON) and its hand-written head
# ----------------------------------------------------------------------------------------------------------------------

class EditorIndex:
    def __init__(self, repo):
        self.repo = repo
        self.rel, self.cands = repo.index_rel()
        self.tabs, self.nodes = [], []
        self.data = None
        if not self.rel:
            repo.warnings.append("EditorIndex.json not found (looked in: %s): Editor nodes and rows left out"
                                 % ", ".join(self.cands))
            return
        try:
            self.data = json.loads(_read(repo.p(self.rel)))
        except (OSError, ValueError) as e:
            repo.warnings.append("EditorIndex.json unreadable (%s): %s" % (self.rel, e))
            return
        self.tabs = self.data.get("tabs", [])
        for t in self.tabs:
            self._walk(t, t.get("nodes", []), 0)

    def _walk(self, tab, nodes, depth):
        for n in nodes:
            n["_tab"], n["_depth"] = tab, depth
            self.nodes.append(n)
            self._walk(tab, n.get("nodes", []) or [], depth + 1)

    def node(self, key):
        for n in self.nodes:
            if n.get("id") == key or n.get("number") == key:
                return n
        return None

    def head(self):
        """(the 'Before you add an Editor row' rules, the cell model section) from EDITOR_INDEX.md, verbatim."""
        rel = self.repo.head_rel()
        if not rel:
            self.repo.warnings.append("EDITOR_INDEX.md head not found: the rules 1-7 and the cell model are left out")
            return None, None, None
        text = _read(self.repo.p(rel))
        rules = re.search(r"^\*\*Before you add an Editor row:?\*\*.*?(?=\n\s*\n)", text, re.S | re.M)
        cell = re.search(r"^### 1\.4 .*?(?=^---|^## |^<!--)", text, re.S | re.M)
        if not rules or not cell:
            self.repo.warnings.append("EDITOR_INDEX.md (%s): the rules or the cell model section not found" % rel)
        return rel, rules.group(0).strip() if rules else None, cell.group(0).strip() if cell else None


def all_rows(node):
    """Every row of a node, sub-rows included, as (row, depth)."""
    out = []

    def rec(rows, d):
        for r in rows or []:
            out.append((r, d))
            rec(r.get("rows"), d + 1)

    rec(node.get("rows"), 0)
    return out


def node_tag(n):
    bits = [n.get("status", "")]
    if n.get("flag"):
        bits.append(n["flag"])
    if n.get("block"):
        bits.append("block " + n["block"])
    return ", ".join(b for b in bits if b)


def row_line(r, depth, help_cap, data=True):
    bits = [r.get("kind", "row"), r.get("status", "")]
    if r.get("flag"):
        bits.append(r["flag"])
    if r.get("owner"):
        bits.append("owner " + r["owner"])
    if r.get("part"):
        bits.append("part `%s`" % r["part"])
    if r.get("data") and data:
        bits.append("data `%s`" % r["data"])
    if r.get("block"):
        bits.append("block " + r["block"])
    if r.get("to"):
        bits.append("-> " + str(r["to"]))
    line = "  " * depth + "- " + r.get("name", "?") + " [" + ", ".join(b for b in bits if b) + "]"
    if r.get("help") and help_cap:
        line += " -- " + clip(r["help"], help_cap)
    return ascii_text(line)


# ----------------------------------------------------------------------------------------------------------------------
# Tokens
# ----------------------------------------------------------------------------------------------------------------------

def parse_tokens(path):
    """[(name, role, line)] of every --ts-* a USS file defines, first definition wins, in file order."""
    try:
        text = _read(path)
    except OSError:
        return []
    out, seen = [], set()
    comment, last_line_was_token = "", False
    lines = text.split("\n")
    i = 0
    while i < len(lines):
        st = lines[i].strip()
        if st.startswith("/*"):
            buf = [st]
            while "*/" not in lines[i] and i + 1 < len(lines):
                i += 1
                buf.append(lines[i].strip())
            comment = " ".join(_strip_comment(b) for b in buf)
            last_line_was_token = False
            i += 1
            continue
        m = re.match(r"(--ts-[\w-]+)\s*:", st)
        if m:
            name = m.group(1)
            if name not in seen:
                seen.add(name)
                out.append((name, first_sentence(comment, 100) if comment else "", i + 1))
            last_line_was_token = True
        elif not st or st.endswith("{") or st == "}":
            comment = "" if (not st or st == "}") else comment
            if st.endswith("{"):
                comment = ""
            last_line_was_token = False
        i += 1
    return out


def token_prefix(name):
    rest = name[len("--ts-"):]
    return rest.split("-")[0]


# ----------------------------------------------------------------------------------------------------------------------
# The round context
# ----------------------------------------------------------------------------------------------------------------------

def big_picture(repo, tree, eidx):
    cap_total = repo.caps.get("bigpicture", 4000)
    for cap in (110, 90, 75, 60, 50, 40, 30, 20):
        lines = ["## 1 Big picture", "", "### Project (levels 1-2)"]
        a = tree.root
        lines.append("- TileStories/Assets/" + (" -- " + clip(a.desc, cap) if a.desc else ""))
        for c in child_order(a):
            lines.append(_bp_line(c, 1, cap))
            if c.is_dir and c.name in ("Framework", "Apps") and not c.collapsed:
                for d in child_order(c):
                    if d.is_dir:
                        lines.append(_bp_line(d, 2, cap))
        for rel in ("TileStories/TestEvidence", "tools", "proj_guides", ".clinerules"):
            if os.path.exists(repo.p(rel)):
                note = repo.notes.get(rel, ("", 0))[0]
                lines.append("- %s/%s" % (rel, " -- " + clip(note, cap) if note else ""))
        lines += ["", "### Editor (tabs, first lines, nodes)"]
        if not eidx.tabs:
            lines.append("- (no EditorIndex.json: see the footer)")
        for t in eidx.tabs:
            nodes = []
            for n in t.get("nodes", []):
                nodes.append(_bp_node(n))
                subs = n.get("nodes") or []
                if subs:
                    nodes[-1] += " [" + " . ".join(_bp_node(s) for s in subs) + "]"
            first = first_sentence(t.get("line", ""), max(cap, 40))
            lines.append(ascii_text("- %s %s -- %s: %s" % (t.get("number"), t.get("name"), first, " . ".join(nodes))))
        text = "\n".join(lines)
        if len(text) <= cap_total:
            return text
    return text


def _bp_line(n, depth, cap):
    tag = " [third-party]" if n.collapsed else (" [empty]" if n.is_dir and n.nfiles == 0 else "")
    s = "  " * depth + "- " + n.label + tag
    if n.desc:
        s += " -- " + clip(n.desc, cap)
    return s


def _bp_node(n):
    st = n.get("status", "")
    tag = "" if st == "decided" else " (%s)" % st
    if n.get("flag") == "LAB":
        tag += " LAB"
    return "%s %s%s" % (n.get("number"), n.get("name"), tag)


class Context:
    """One round context. Built at compression level 0 (everything) and, while over the budget (70 k), at the next level:
    the shared ground and the lower domains first, then the token role lines, then the Editor help texts, and only then
    the descriptions inside the domain -- shortened, never removed. Step 2 (the domain's subtree) and the Editor rules 1-7
    and cell model are never truncated (the Architect's decision of 2026-12-01)."""

    # (what the level cuts, the parameters it sets); each level keeps the cuts of the levels before it
    LEVELS = [
        ("full detail", {}),
        ("step 4: public type names dropped", {"s4_types": False}),
        ("step 3: descriptions cut to 80 chars; the shared tests as file counts", {"s3_cap": 80, "s3_tests_names": True}),
        ("step 4: folders with file counts only", {"s4_counts": True}),
        ("step 3: Services/Runtime outside Ui/ as folder lines with file counts", {"s3_runtime_names": True}),
        ("step 3: descriptions cut to 50 chars", {"s3_cap": 50}),
        ("step 3: folder lines with file counts only", {"s3_counts": True}),
        ("step 7: role lines cut to 60 chars; component token names dropped", {"tok_cap": 60, "tok_comp_names": False}),
        ("step 7: role lines cut to 40 chars", {"tok_cap": 40}),
        ("step 7: token names only (the roles: --find <token>)", {"tok_roles": False}),
        ("step 6: other nodes' rows naming the domain as names only (--node for the rest)", {"named_names": True}),
        ("step 6: Editor help cut to 120 chars", {"help_cap": 120}),
        ("step 6: help cut to 70 chars, the Unity line to 80", {"help_cap": 70, "unity_cap": 80}),
        ("step 6: row help dropped (names, kinds, parts and data keys kept; --node or --find for the help)", {"help_cap": 0}),
        ("step 6: the nodes' Data / Parts / Unity lines and the rows' data keys dropped",
         {"node_meta": False, "row_data": False}),
        ("step 2: descriptions shortened to 120 chars", {"s2_cap": 120}),
        ("step 2: descriptions shortened to 100 chars", {"s2_cap": 100}),
        ("step 2: descriptions shortened to 80 chars", {"s2_cap": 80}),
        ("step 2: descriptions shortened to 60 chars (--tree <folder> or --find for the whole line)", {"s2_cap": 60}),
    ]
    BASE = {"s2_counts": False, "s2_cap": 160, "s2_tests_names": False, "s4_types": True, "s4_counts": False, "s3_cap": 120,
            "s3_tests_names": False, "s3_runtime_names": False, "s3_counts": False, "tok_cap": 100, "tok_comp_names": True,
            "tok_roles": True, "help_cap": 300, "unity_cap": 200, "named_names": False, "node_meta": True, "row_data": True}

    def __init__(self, repo, tree, eidx, dom, focus, nodes_extra, round_file=None):
        self.repo, self.tree, self.eidx, self.dom = repo, tree, eidx, dom
        self.focus, self.nodes_extra = list(focus or []), list(nodes_extra or [])
        self.warn = []
        self.round_folders = []
        self.root = tree.find("TileStories/Assets/" + dom.folder) if dom.folder and not dom.planned else None
        if dom.folder and not dom.planned and self.root is None:
            self.warn.append("the domain's folder TileStories/Assets/%s is missing" % dom.folder)
        self.focus_nodes = []
        for f in self.focus:
            n = None
            if self.root is not None:
                n = tree.find(self.root.rel + "/" + f.strip("/"))
            n = n or tree.resolve(f)
            if n is None or not n.is_dir:
                self.warn.append("--focus %s: no such folder in %s" % (f, dom.folder or dom.name))
            else:
                self.focus_nodes.append(n)
        if round_file and self.root is not None:
            try:
                txt = _read(round_file)
                for n in self.root.walk():
                    if n.is_dir and n is not self.root:
                        relp = n.rel[len(self.root.rel) + 1:]
                        if relp.count("/") >= 1 and relp in txt:
                            self.round_folders.append(n)
            except OSError:
                self.warn.append("--round %s unreadable" % round_file)

    @classmethod
    def params(cls, level):
        p = dict(cls.BASE)
        for _, change in cls.LEVELS[1:level + 1]:
            p.update(change)
        return p

    # -- step 2 ---------------------------------------------------------------------------------------------------------
    def step2(self, P):
        d = self.dom
        lines = ["## 2 The domain: %s" % d.name, ""]
        if d.planned or self.root is None:
            lines.append("- Not born yet: `TileStories/Assets/%s/` is created with its first file (planned level %s)."
                         % (d.folder or "Framework/" + d.name, d.level or "?"))
            return "\n".join(lines)
        chain = []
        n = self.root
        while n is not None:
            chain.insert(0, n)
            n = n.parent
        lines.append("Path to root (levels 1-2 and their siblings, with descriptions, are in section 1):")
        lines.append("- " + " > ".join(a.label for a in chain))
        for a in chain[3:]:
            sib = [s.label for s in a.parent.children if s is not a and s.is_dir]
            lines.append("  - %s%s%s" % (a.label, " -- " + clip(a.desc, 120) if a.desc else "",
                                         " (siblings: %s)" % ", ".join(sib) if sib else ""))
        big = d.name in self.repo.big
        described = set()
        for f in self.focus_nodes + self.round_folders:
            described.update(x for x in f.walk() if x.is_dir)
        tests = set()
        if P["s2_tests_names"]:
            for top in self.root.children:
                if top.is_dir and top.name in ("Tests", "Dev"):
                    tests.update(x for x in top.walk() if x.is_dir)
        if big:
            names_only = lambda n: n not in described or n in tests
            counts_only = (lambda n: n not in described) if P["s2_counts"] else (lambda n: False)
        else:
            names_only = lambda n: n in tests
            counts_only = lambda n: False
        if big:
            which = ", ".join(f.rel[len(self.root.rel) + 1:] for f in self.focus_nodes + self.round_folders)
            lines += ["", "Subtree of `TileStories/Assets/%s/` (big domain: descriptions for %s; elsewhere file names + "
                          "public types%s):" % (d.folder, which or "no --focus folder",
                                                ", cut to counts for the budget" if P["s2_counts"] else "")]
        else:
            lines += ["", "Subtree of `TileStories/Assets/%s/`:" % d.folder]
        lines += render(self.root, 0, P["s2_cap"], names_only, counts_only)
        undesc = [f.rel for f in self.root.files() if not f.desc and not is_media(f) and f.src != "folder"]
        if undesc:
            self.warn.append("%d file(s) without a description in %s (ctx.py --check lists them)" % (len(undesc), d.name))
        undir = [x.rel for x in self.root.walk() if x.is_dir and not x.desc and x.nfiles]
        if undir:
            self.warn.append("%d folder(s) without a description in %s (ctx.py --check lists them)" % (len(undir), d.name))
        return "\n".join(lines)

    # -- step 3 ---------------------------------------------------------------------------------------------------------
    def step3(self, P):
        lines = ["## 3 Shared ground", ""]
        for rel in ("Framework/Services", "Framework/TestKit"):
            node = self.tree.find("TileStories/Assets/" + rel)
            if node is None:
                lines.append("- %s/ (missing)" % rel)
                continue
            if self.root is not None and (node is self.root or node.rel.startswith(self.root.rel + "/")):
                lines.append("- %s/ -- the domain itself: see section 2" % rel)
                continue
            plain = set()
            for x in node.walk():
                if not x.is_dir:
                    continue
                sub = x.rel[len(node.rel):]
                if P["s3_tests_names"] and ("/Tests" in sub or (rel.endswith("TestKit") and sub.startswith("/EditMode"))):
                    plain.add(x)
                if P["s3_runtime_names"] and sub.startswith("/Runtime") and not sub.startswith("/Runtime/Ui"):
                    plain.add(x)
            if P["s3_counts"]:
                lines += render(node, 0, P["s3_cap"], counts_only=lambda n: True)
            else:
                lines += render(node, 0, P["s3_cap"], counts_only=lambda n: n in plain)
        return "\n".join(lines)

    # -- step 4 ---------------------------------------------------------------------------------------------------------
    def lower_assemblies(self):
        shared = {"TileStories.Services", "TileStories.Services.Ui", "TileStories.LookKit"}
        mine = [a for a in self.tree.asmdefs if self.root is not None and
                (a["dir"] == self.root.rel or a["dir"].startswith(self.root.rel + "/"))]
        names = {a["name"] for a in mine}
        refs = []
        for a in mine:
            for r in a["refs"]:
                rn = self.tree.ref_name(r)
                if rn.startswith("TileStories.") and rn not in names and rn not in shared and rn not in refs:
                    refs.append(rn)
        return mine, refs

    def step4(self, P):
        lines = ["## 4 Lower domains it may reference", ""]
        mine, refs = self.lower_assemblies()
        if self.root is None:
            lower = [x.name for x in self.repo.domains if not x.planned and _lvl(x.level) is not None and
                     _lvl(self.dom.level) is not None and _lvl(x.level) < _lvl(self.dom.level)]
            lines.append("- No asmdef yet; by level it may reference: %s" % (", ".join(lower) or "-"))
            return "\n".join(lines)
        if not refs:
            lines.append("- None beyond the shared ground (asmdefs: %s)." % (", ".join(a["name"] for a in mine) or "none"))
            return "\n".join(lines)
        lines.append("From the domain's asmdef references (the shared ground left out): %s. Runtime folders, file names%s:" %
                     (", ".join(short_asm(r) for r in refs), " and public types" if P["s4_types"] else ""))
        for asm in refs:
            folders = self.assembly_folders(asm)
            if not folders:
                lines.append("- %s: (not in this project: a package or a test assembly)" % asm)
                continue
            lines.append("### %s" % asm)
            for fnode in folders:
                for x in fnode.walk():
                    if not x.is_dir or self.tree.owner_of(x) != asm:
                        continue
                    files = [c for c in child_order(x) if not c.is_dir and not is_media(c)]
                    if not files:
                        continue
                    relp = x.rel[len("TileStories/Assets/Framework/"):] if "/Framework/" in x.rel else x.rel
                    if P["s4_counts"]:
                        lines.append("- %s/ (%d files)" % (relp, len(files)))
                    else:
                        lab = file_label if P["s4_types"] else (lambda f: f.name)
                        lines.append("- %s/: %s" % (relp, ", ".join(lab(f) for f in files)))
        return "\n".join(lines)

    def assembly_folders(self, asm):
        out = [self.tree.find(a["dir"]) for a in self.tree.asmdefs if a["name"] == asm]
        out += [self.tree.find(a["dir"]) for a in self.tree.asmrefs if a["ref"] == asm]
        return [o for o in out if o is not None]

    # -- step 6 ---------------------------------------------------------------------------------------------------------
    def domain_nodes(self):
        owners = [o for o in self.dom.owners if not o.startswith("node:")]
        explicit = [o[5:] for o in self.dom.owners if o.startswith("node:")]
        own, named = [], []
        for n in self.eidx.nodes:
            if n.get("owner") in owners or n.get("number") in explicit or n.get("id") in explicit:
                own.append(n)
        for n in self.eidx.nodes:
            if n in own:
                continue
            rows = [(r, dpt) for r, dpt in all_rows(n) if r.get("owner") in owners]
            if rows:
                named.append((n, rows))
        extra = []
        for key in self.nodes_extra:
            n = self.eidx.node(key)
            if n is None:
                self.warn.append("--node %s: no such node in EditorIndex.json" % key)
            elif n not in own and n not in extra:
                extra.append(n)
        return owners + ["node:" + e for e in explicit], own, named, extra

    def head6(self):
        rel, rules, cell = self.eidx.head()
        lines = []
        if rules:
            lines += ["### Before you add an Editor row (verbatim, `%s`)" % rel, "", ascii_text(rules), ""]
        if cell:
            lines += ["### The cell model (verbatim, `%s` S1.4)" % rel, "", ascii_text(re.sub(r"^### ", "#### ", cell)), ""]
        return lines

    def step6(self, P):
        lines = ["## 6 Editor", ""] + self.head6()
        if not self.eidx.tabs:
            lines.append("- No EditorIndex.json: the domain's nodes and rows are left out (see the footer).")
            return "\n".join(lines)
        owners, own, named, extra = self.domain_nodes()
        lines.append("### The domain's nodes (owners: %s; source `%s`)" % (", ".join(owners) or "none", self.eidx.rel))
        if not own and not named and not extra:
            lines.append("- No node is owned by or names this domain.")
        for n in own + extra:
            lines += self.node_block(n, all_rows(n), P["help_cap"], unity_cap=P["unity_cap"], P=P)
        if named:
            lines += ["", "### Rows naming the domain in other nodes"]
            for n, rows in named:
                total = len(all_rows(n))
                note = "%d of %d rows; --node %s for all" % (len(rows), total, n.get("number"))
                lines += self.node_block(n, rows, 0 if P["named_names"] else P["help_cap"], note=note, unity_cap=P["unity_cap"],
                                         P=P)
        return "\n".join(lines)

    def node_block(self, n, rows, help_cap, note=None, unity_cap=200, P=None):
        P = P or self.BASE
        t = n["_tab"]
        head = "#### %s %s %s (tab %s %s; owner %s; %s)" % (n.get("number"), n.get("name"), n.get("role", ""),
                                                             t.get("number"), t.get("name"), n.get("owner"), node_tag(n))
        out = ["", ascii_text(head)]
        if note:
            out.append("(%s)" % note)
        else:
            bits = []
            if n.get("sub"):
                bits.append("*%s*" % n["sub"])
            if n.get("help") and help_cap:
                bits.append(clip(n["help"], help_cap))
            if bits:
                out.append(ascii_text(" ".join(bits)))
            meta = []
            if n.get("data"):
                meta.append("Data: " + ", ".join("`%s`" % x for x in n["data"]))
            if n.get("parts"):
                meta.append("Parts: " + ", ".join("`%s`%s" % (p.get("id"), " (%s)" % p.get("status")
                                                               if p.get("status") not in (None, "decided") else "")
                                                   for p in n["parts"]))
            if n.get("unity"):
                meta.append("Unity: " + clip(n["unity"], unity_cap))
            if meta and P["node_meta"]:
                out.append(ascii_text(" | ".join(meta)))
        min_d = min((dpt for _, dpt in rows), default=0)
        for r, dpt in rows:
            out.append(row_line(r, dpt - min_d, help_cap, data=P["row_data"]))
        return out

    # -- step 7 ---------------------------------------------------------------------------------------------------------
    def step7(self, P):
        lines = ["## 7 Tokens", ""]
        path = self.repo.p("TileStories/Assets/Framework/" + THEME_USS)
        toks = parse_tokens(path)
        if not toks:
            self.warn.append("no --ts-* tokens read from %s" % THEME_USS)
            lines.append("- (no tokens: %s missing)" % THEME_USS)
        else:
            lines.append("From `Framework/%s` (each name repeats per mode%s):" % (
                THEME_USS, "; role = the first sentence of its comment" if P["tok_roles"] else "; role lines cut for the budget"))
            groups, order = {}, []
            for name, role, line in toks:
                p = token_prefix(name)
                if p not in groups:
                    groups[p] = []
                    order.append(p)
                groups[p].append((name, role))
            for p in order:
                items = groups[p]
                if not P["tok_roles"]:
                    lines.append("- **%s**: %s" % (p, ", ".join(nm for nm, _ in items)))
                    continue
                merged = []
                for name, role in items:
                    if merged and (not role or role == merged[-1][1]):
                        merged[-1][0].append(name)
                    else:
                        merged.append(([name], role))
                if len(merged) == 1:
                    names, role = merged[0]
                    lines.append("- **%s**: %s%s" % (p, ", ".join(names), " -- " + clip(ascii_text(role), P["tok_cap"])
                                                     if role else ""))
                    continue
                lines.append("- **%s**:" % p)
                for names, role in merged:
                    lines.append("  - %s%s" % (", ".join(names), " -- " + clip(ascii_text(role), P["tok_cap"]) if role else ""))
        comps = sorted(glob.glob(os.path.join(self.repo.assets, "Framework", "**", "*Tokens.uss"), recursive=True))
        comps = [c for c in comps if os.sep + "Tests" + os.sep not in c]
        if comps:
            lines += ["", "Component token sheets:"]
            for c in comps:
                rel = self.repo.rel(c)
                block, _ = parse_other(c, ".uss")
                names = [t[0] for t in parse_tokens(c)]
                s = "- `%s` (%d tokens) -- %s" % (rel[len("TileStories/Assets/"):], len(names), first_sentence(block, 160))
                lines.append(ascii_text(s))
                if P["tok_comp_names"] and names:
                    lines.append("  - " + ", ".join(names))
        return "\n".join(lines)

    # -- step 5, 8 ------------------------------------------------------------------------------------------------------
    def step8(self):
        return "\n".join(["## 8 Domain material", ""] + material_lines(self.repo, self.dom))

    # -- assembly -------------------------------------------------------------------------------------------------------
    def sections(self, level):
        P = self.params(level)
        self.warn_mark = len(self.warn)
        out = [("1", self._bp), ("2", self.step2(P)), ("3", self.step3(P)), ("4", self.step4(P)), ("5", self._s5),
               ("6", self.step6(P)), ("7", self.step7(P)), ("8", self._s8)]
        return [(k, ascii_text(t)) for k, t in out]

    def compose(self, head, secs, level, cut_note):
        cap = self.repo.caps.get("ctx", 70000)
        body = "\n\n".join(t for _, t in secs)
        foot = ["## 9 Footer", ""]
        foot.append("- Chars per section: %s" % ", ".join("%s %d" % (k, len(t)) for k, t in secs))
        if level:
            labels = [lbl for lbl, _ in self.LEVELS[1:level + 1]]
            shown = labels if len(labels) <= 4 else ["%d earlier cuts (Context.LEVELS in ctx.py), the first: %s" % (
                len(labels) - 3, labels[0])] + labels[-3:]
            foot.append("- Budget: over %d chars at full detail, so compression level %d of %d: %s." % (
                cap, level, len(self.LEVELS) - 1, "; ".join(shown)))
        for c in cut_note:
            foot.append("- Budget: " + c)
        warns = self.warn + self.repo.warnings
        if not self.eidx.tabs:
            warns.append("fallback: the Editor nodes are left out (no EditorIndex.json); read EDITOR_INDEX.md S4 instead")
        for w in dict.fromkeys(warns):
            foot.append("- WARNING: " + ascii_text(w))
        text = head + "\n\n" + body + "\n\n" + "\n".join(foot) + "\n"
        n = len(text) + len("- Total: 00000 chars (cap 00000)\n") + len("- Built in 0.00 s\n")
        return text + "- Total: %d chars (cap %d)\n" % (n, cap)

    def alert(self, text, level, cut_note):
        """Nothing is lost in silence: any compression or cut puts an alert at the top (and on stderr, see main)."""
        if not level and not cut_note:
            return text
        cap = self.repo.caps.get("ctx", 70000)
        worst = any(c.startswith("still over") for c in cut_note)
        what = "%d compression step(s)" % level + (", %d listing(s) cut" % len([c for c in cut_note if c.startswith("section")])
                                                      if cut_note else "")
        head = ["> CTX ALERT%s: %s over its %d-char cap at full detail; %s (listed in section 9)." % (
                    " (SEVERE)" if worst else "", self.dom.name, cap, what),
                "> Nothing is gone: --find, --node or --tree give every full line. The domain's subtree and the Editor rules"
                " are never cut.",
                "> Worker: copy this alert into your final report. Architect: decide (raise `ctx` in DOMAINS.md, --focus,"
                " or split the domain).", ""]
        return "\n".join(head) + "\n" + text

    def build(self):
        cap = self.repo.caps.get("ctx", 70000)
        head = "# ctx %s%s%s" % (self.dom.name, (" --focus " + " ".join(self.focus)) if self.focus else "",
                                 (" --node " + " ".join(self.nodes_extra)) if self.nodes_extra else "")
        self._bp = big_picture(self.repo, self.tree, self.eidx)
        self._s5 = assembly_levels(self.repo, self.tree)
        self._s8 = self.step8()
        start_warn = list(self.warn)
        room = cap - len("- Built in 0.00 s\n")
        for level in range(len(self.LEVELS)):
            self.warn = list(start_warn)
            secs = self.sections(level)
            text = self.compose(head, secs, level, [])
            text = self.alert(text, level, [])
            if len(text) <= room:
                return text
        # last resort: cut whole listings from their ends, the least needed first. Never step 2 (the domain's subtree),
        # never section 6's head (rules 1-7 and the cell model): only the node rows after it.
        secs = self.sections(level)
        room -= len(self.alert("", level, ["still over", "section 3", "section 4", "section 7", "section 6"]))
        cut_note = []
        floor6 = len(ascii_text("\n".join(["## 6 Editor", ""] + self.head6())))
        for key in ("3", "4", "7", "6"):
            over = len(self.compose(head, secs, level, cut_note + ["section %s cut at its end (00000 chars)" % key])) - room
            if over <= 0:
                break
            i = [k for k, _ in secs].index(key)
            text = secs[i][1]
            keep = max(len(text.split("\n", 1)[0]), floor6 if key == "6" else 0, len(text) - over - 120)
            if keep >= len(text):
                continue
            secs[i] = (key, text[:keep].rsplit("\n", 1)[0] +
                       "\n- [cut: %d chars over the budget; ctx.py --find, --node or --tree for the rest]" % (len(text) - keep))
            cut_note.append("section %s cut at its end (%d chars)" % (key, len(text) - keep))
        text = self.compose(head, secs, level, cut_note)
        if len(text) > room:
            cut_note.append("still over the cap: the domain's subtree and the Editor rules are never cut")
            text = self.compose(head, secs, level, cut_note)
        return self.alert(text, level, cut_note)


def _lvl(v):
    m = re.match(r"\s*L?(\d+)", v or "")
    return int(m.group(1)) if m else None


def read_levels(repo):
    """The assembly levels from AssemblyLevelTests (their one owner), else empty."""
    hits = glob.glob(os.path.join(repo.assets, "Framework", "**", "AssemblyLevelTests.cs"), recursive=True)
    levels = {}
    if hits:
        for m in re.finditer(r'\["(TileStories\.[\w.]+)"\]\s*=\s*(\d+)', _read(hits[0])):
            levels[m.group(1)] = int(m.group(2))
    return levels, (repo.rel(hits[0]) if hits else None)


def planned_line(repo):
    rel = repo.first_existing([".clinerules/10-structure.md"])
    if not rel:
        return None
    for line in _read(repo.p(rel)).split("\n"):
        st = line.strip()
        if "Planned:" in st or "born later" in st:
            return " ".join(st[st.find("Planned:"):].split()) if "Planned:" in st else " ".join(st.lstrip("- ").split())
    return None


def assembly_levels(repo, tree):
    levels, src = read_levels(repo)
    lines = ["## 5 Assembly levels", ""]
    lines.append("From every .asmdef on disk%s (an assembly references only lower levels):" %
                 (" + the level table of `%s`" % src if src else ""))
    rows = []
    for a in tree.asmdefs:
        refs = [tree.ref_name(r) for r in a["refs"]]
        own = [short_asm(r) for r in refs if r.startswith("TileStories.")]
        ext = [r for r in refs if not r.startswith("TileStories.")]
        lvl = levels.get(a["name"])
        where = a["dir"][len("TileStories/Assets/"):]
        s = "- %s %s (`%s`) -> %s" % ("L%d" % lvl if lvl is not None else "--", short_asm(a["name"]), where,
                                      ", ".join(own) or "nothing of ours")
        if ext:
            s += " (+ %s)" % ", ".join(e.replace("GUID:", "guid ") for e in ext)
        if a["defines"]:
            s += " [only %s]" % " ".join(a["defines"])
        rows.append((lvl if lvl is not None else 99, s))
    lines += [s for _, s in sorted(rows, key=lambda x: (x[0], x[1]))]
    feeds = {}
    for r in tree.asmrefs:
        feeds.setdefault(short_asm(r["ref"]), []).append(r["dir"][len("TileStories/Assets/Framework/"):]
                                                         if "/Framework/" in r["dir"] else r["dir"])
    if feeds:
        lines.append("- Fed by .asmref: " + "; ".join("%s <- %s" % (k, ", ".join(sorted(v))) for k, v in sorted(feeds.items())))
    born = {a["name"] for a in tree.asmdefs}
    planned = ["%s %d" % (short_asm(k), v) for k, v in sorted(levels.items(), key=lambda kv: kv[1]) if k not in born]
    if planned:
        lines.append("- Planned (in the level table, no asmdef yet): " + ", ".join(planned))
    pl = planned_line(repo)
    if pl:
        lines.append("- 10-structure: " + clip(ascii_text(pl), 300))
    return "\n".join(lines)


def material_lines(repo, d):
    out = []
    out.append("- Folder: %s%s; level %s; status %s" % (
        "`TileStories/Assets/%s/`" % d.folder if d.folder else "-", " (not born yet)" if d.planned else "",
        d.level or "-", d.status))
    out.append("- Editor owners: %s" % (", ".join(d.owners) or "-"))
    out.append("- Guide: %s" % (", ".join("`proj_guides/%s`" % g for g in d.guide) or "-"))
    out.append("- Kit: %s" % (", ".join("`proj_guides/%s`" % k for k in d.kit) or "-"))
    out.append("- Decision sheet: %s" % sheet_heading(repo, d.sheet))
    out.append("- Lab files (`proj_guides/_4.2_TileStories_Lab/lab_src/`): %s" % (", ".join(d.lab) or "-"))
    out.append("- Token sheets: %s" % (", ".join("`Framework/%s`" % t for t in d.tokens) or "-"))
    return [ascii_text(o) for o in out]


SHEET = "proj_guides/_4.12_Decision_Sheets.md"


def sheet_heading(repo, sheet):
    if not sheet or sheet == "-":
        return "-"
    m = re.search(r"(\d+)", sheet)
    if not m or not os.path.exists(repo.p(SHEET)):
        return sheet
    for no, line in enumerate(_read(repo.p(SHEET)).split("\n"), 1):
        if re.match(r"^## %s\b" % m.group(1), line):
            return "`%s:%d` %s" % (SHEET, no, ascii_text(line.strip()))
    return sheet + " (heading not found in _4.12)"


# ----------------------------------------------------------------------------------------------------------------------
# --find
# ----------------------------------------------------------------------------------------------------------------------

class Item:
    __slots__ = ("source", "name", "text", "display", "kind", "path")

    def __init__(self, source, name, text, display, kind, path=""):
        self.source, self.name, self.text, self.display, self.kind, self.path = source, name, text, display, kind, path


KIND_RANK = {"file": 0, "folder": 0, "note": 1, "node": 0, "tab": 0, "row": 1, "token": 0, "guide": 0, "heading": 1,
             "type": 2, "member": 3}


def code_items(repo, tree):
    items = []
    noted = set()
    for n in tree.root.walk():
        noted.add(n.rel)
        line = n.header_line or 1
        desc = n.desc or ("(%s)" % ", ".join(type_names(n)) if type_names(n) else "")
        text = " ".join([n.rel, n.desc, n.header, n.note])
        items.append(Item("code", n.name, text, "%s%s:%d -- %s" % (n.rel, "/" if n.is_dir else "", line, desc or "(no description)"),
                          "folder" if n.is_dir else "file", n.rel))
        for name, ln, kind, doc in n.itypes:
            if name == os.path.splitext(n.name)[0].split(".")[0] and doc == n.header:
                continue  # the file's own line says it
            items.append(Item("code", name, " ".join([n.rel, kind, doc]), "%s:%d -- %s %s: %s" % (
                n.rel, ln, kind, name, first_sentence(doc, 140) if doc else "(in %s)" % n.name), "type", n.rel))
        for name, ln, sig in n.members:
            items.append(Item("code", name, n.rel + " " + sig, "%s:%d -- %s" % (n.rel, ln, sig), "member", n.rel))
    for rel, (text, no) in repo.notes.items():
        if rel not in noted:
            items.append(Item("code", rel.split("/")[-1], rel + " " + text, "%s:%d (notes.tsv) -- %s" % (rel, no, text), "note", rel))
    return items


def editor_items(eidx):
    items = []
    for t in eidx.tabs:
        items.append(Item("editor", t.get("name", ""), " ".join([t.get("line", ""), t.get("help", "")]),
                          "tab %s %s -- %s" % (t.get("number"), t.get("name"), t.get("line", "")), "tab"))
    for n in eidx.nodes:
        parts = " ".join(p.get("id", "") + " " + p.get("name", "") for p in n.get("parts", []))
        text = " ".join([n.get("id", ""), n.get("sub", ""), n.get("help", ""), " ".join(n.get("data", []) or []), parts,
                         n.get("unity", "") or ""])
        items.append(Item("editor", n.get("name", ""), text, "node %s %s -- %s" % (n.get("number"), n.get("name"),
                                                                               n.get("sub") or n.get("help", "")), "node"))
        for r, _ in all_rows(n):
            text = " ".join([r.get("id", ""), r.get("help", ""), r.get("data", "") or "", r.get("part", "") or ""])
            items.append(Item("editor", r.get("name", ""), text, "node %s > %s -- %s" % (
                n.get("number"), r.get("name"), r.get("help", "")), "row"))
    return items


def token_items(repo):
    items = []
    sheets = [os.path.join(repo.assets, "Framework", *THEME_USS.split("/"))]
    sheets += [c for c in glob.glob(os.path.join(repo.assets, "Framework", "**", "*.uss"), recursive=True)
               if os.path.normpath(c) != os.path.normpath(sheets[0])]
    for s in sheets:
        rel = repo.rel(s)
        for name, role, line in parse_tokens(s):
            items.append(Item("tokens", name, role, "%s:%d -- %s%s" % (rel, line, name, " -- " + role if role else ""), "token", rel))
    return items


def guide_items(repo):
    items = []
    base = repo.p("proj_guides")
    for dirpath, dirnames, filenames in os.walk(base):
        dirnames[:] = [d for d in dirnames if d not in SKIP_DIRS and d != "_archive"]
        for fn in sorted(filenames):
            if not fn.endswith(".md"):
                continue
            path = os.path.join(dirpath, fn)
            rel = repo.rel(path)
            first = ""
            try:
                lines = _read(path).split("\n")
            except OSError:
                continue
            for no, line in enumerate(lines, 1):
                if line.startswith("# ") and not first:
                    first = line[2:].strip()
                if line.startswith("## ") or line.startswith("### "):
                    h = line.strip()
                    items.append(Item("guides", h.lstrip("# "), rel, "%s:%d -- %s" % (rel, no, h), "heading", rel))
            items.append(Item("guides", fn, rel + " " + first, "%s:1 -- %s" % (rel, first or fn), "guide", rel))
    return items


def find(repo, tree, eidx, words, sources, limit=60):
    words = [w.lower() for w in re.findall(r"[^\s\"']+", ascii_text(words)) if w]
    if not words:
        return "# find: no words given\n", 0
    pools = []
    if "code" in sources:
        pools += code_items(repo, tree)
    if "editor" in sources:
        pools += editor_items(eidx)
    if "tokens" in sources:
        pools += token_items(repo)
    if "guides" in sources:
        pools += guide_items(repo)
    hits = []
    for it in pools:
        name = ascii_text(it.name).lower()
        text = ascii_text(it.text).lower()
        score = 0
        ok = True
        for w in words:
            if w in name:
                score += 2
            elif w in text:
                score += 1
            else:
                ok = False
                break
        if ok:
            exact = 1 if name in words or os.path.splitext(name)[0] in words else 0
            hits.append((-score, -exact, KIND_RANK.get(it.kind, 5), len(it.name), it.display, it))
    hits.sort(key=lambda h: h[:5])
    total = len(hits)
    # every source with matches keeps its best few (so code members never crowd out a token or a node); the rest by rank
    floor = 8 if limit >= 40 else 2
    keep = set()
    for src in ("code", "editor", "tokens", "guides"):
        keep.update(id(h) for h in [h for h in hits if h[5].source == src][:floor])
    for h in hits:
        if len(keep) >= limit:
            break
        keep.add(id(h))
    shown = [h for h in hits if id(h) in keep][:max(limit, 0)]
    counts = {}
    for h in hits:
        counts[h[5].source] = counts.get(h[5].source, 0) + 1
    out = ['# find "%s": %d match(es)%s (%s)' % (" ".join(words), total, ", the best %d shown" % limit if total > limit else "",
                                                  ", ".join("%s %d" % (k, v) for k, v in counts.items()) or "none")]
    out.append("Ranked: all words in the name > some in the name > only in the description; grouped by source.")
    for src in ("code", "editor", "tokens", "guides"):
        group = [h for h in shown if h[5].source == src]
        if group:
            out += ["", "## %s" % src]
            out += ["- " + clip(ascii_text(h[5].display), 220) for h in group]
    if eidx.data is None and "editor" in sources:
        out += ["", "WARNING: EditorIndex.json not found: the Editor source was not searched"]
    return "\n".join(out) + "\n", total


# ----------------------------------------------------------------------------------------------------------------------
# --tree, --check, --budget, --domains
# ----------------------------------------------------------------------------------------------------------------------

def tree_mode(repo, tree, path):
    if path:
        node = tree.resolve(path)
        if node is None:
            raise CtxError("--tree %s: no such file or folder under TileStories/Assets" % path)
        lines = ["# ctx --tree %s" % node.rel, ""] + render(node, 0, None)
    else:
        lines = ["# ctx --tree (the whole generated map)", ""]
        for rel in ("proj_guides", "tools", ".clinerules", "report", "TileStories/TestEvidence"):
            if os.path.exists(repo.p(rel)):
                note = repo.notes.get(rel, ("", 0))[0]
                lines.append("- %s/%s" % (rel, " -- " + note if note else ""))
                for nrel, (text, _) in sorted(repo.notes.items()):
                    if nrel.startswith(rel + "/") and not nrel.startswith("TileStories/Assets"):
                        lines.append("  - %s -- %s" % (nrel[len(rel) + 1:], text))
        lines += render(tree.root, 0, None)
    for w in repo.warnings:
        lines.append("- WARNING: " + w)
    return ascii_text("\n".join(lines)) + "\n"


DESC_WORDS = 15  # a file's description (a header's line 1, a registry row): what it is, at most this many words


def check_mode(repo, tree):
    files, folders, long_ = [], [], []
    for n in tree.root.walk():
        if n is tree.root or any(n.rel == c.rel or n.rel.startswith(c.rel + "/") for c in tree.root.children if c.collapsed):
            continue
        if n.is_dir:
            if not n.desc and n.nfiles > 0:  # an empty scaffold folder is tagged [empty] by the tree instead
                folders.append(n.rel)
        if n.desc and n.src in ("header", "notes"):
            own = n.desc.split(" [note: ")[0].rstrip(".")
            # a folder's registry row: what it holds + what does not go there (40 words; a domain's root 80)
            limit = (80 if n.rel.count("/") == 3 else 40) if n.is_dir else DESC_WORDS
            for d in (own, n.note) if n.src == "header" and n.note else (own,):
                if len(d.split()) > limit:
                    long_.append("%s (%d words)" % (n.rel, len(d.split())))
                    break
        if n.is_dir:
            continue
        if not n.desc and n.src != "folder":
            if is_media(n):
                if not n.parent.desc:
                    files.append(n.rel + "  (media: its folder has no note either)")
            else:
                files.append(n.rel)
    gone = [(repo.note_where(rel), rel) for rel, (_, no) in repo.notes.items()
            if not (glob.glob(repo.p(rel)) if ("*" in rel or "?" in rel) else os.path.exists(repo.p(rel)))]
    missing = []
    eidx_rel, cands = repo.index_rel()
    if not eidx_rel:
        missing.append("EditorIndex.json (none of: %s)" % ", ".join(cands))
    if not repo.head_rel():
        missing.append("EDITOR_INDEX.md head")
    for d in repo.domains:
        if d.folder and not d.planned and not os.path.isdir(os.path.join(repo.assets, *d.folder.split("/"))):
            missing.append("%s: folder TileStories/Assets/%s" % (d.name, d.folder))
        if d.planned and d.folder and os.path.isdir(os.path.join(repo.assets, *d.folder.split("/"))):
            missing.append("%s: marked planned but TileStories/Assets/%s exists (set its status to built)" % (d.name, d.folder))
        for g in d.guide + d.kit:
            if not os.path.exists(repo.p("proj_guides/" + g)):
                missing.append("%s: proj_guides/%s" % (d.name, g))
        for lab in d.lab:
            if not glob.glob(repo.p("proj_guides/_4.2_TileStories_Lab/lab_src/" + lab)):
                missing.append("%s: Lab files %s" % (d.name, lab))
        for t in d.tokens:
            if not os.path.exists(os.path.join(repo.assets, "Framework", *t.split("/"))):
                missing.append("%s: token sheet Framework/%s" % (d.name, t))
        if d.sheet and d.sheet != "-" and "not found" in sheet_heading(repo, d.sheet):
            missing.append("%s: decision sheet section %s" % (d.name, d.sheet))
    out = ["# ctx --check", ""]
    out.append("## Files without a description (%d)" % len(files))
    out += ["- " + f for f in files]
    out += ["", "## Folders without a description (%d)" % len(folders)]
    out += ["- " + f for f in folders]
    out += ["", "## Descriptions over %d words (%d): line 1 says what it is; detail goes on the header's next lines"
            % (DESC_WORDS, len(long_))]
    out += ["- " + f for f in long_]
    out += ["", "## notes.tsv rows whose path is gone (%d)" % len(gone)]
    out += ["- %s %s" % g for g in gone]
    out += ["", "## DOMAINS.md and source paths missing (%d)" % len(missing)]
    out += ["- " + m for m in missing]
    n = len(files) + len(folders) + len(long_) + len(gone) + len(missing)
    for w in repo.warnings:
        out.append("- WARNING: " + w)
    if n == 0:
        out += ["", "Result: OK"]
        code = 0
    elif repo.strict:
        out += ["", "Result: FAIL (%d findings; STRICT is on in DOMAINS.md)" % n]
        code = 1
    else:
        out += ["", "Result: WARN (%d findings; STRICT is off in DOMAINS.md until the migration block lands: exit 0)" % n]
        code = 0
    return ascii_text("\n".join(out)) + "\n", code


def md_sections(text, numbers):
    """The '## <n>' sections of a markdown text whose number is in numbers."""
    out, keep = [], False
    for line in text.split("\n"):
        m = re.match(r"^## (\d+)\b", line)
        if line.startswith("## "):
            keep = bool(m and m.group(1) in numbers)
        if keep:
            out.append(line)
    return "\n".join(out)


def budget_mode(repo, rules_root=None):
    base = os.path.abspath(rules_root) if rules_root else repo.root

    def size(rel):
        p = os.path.join(base, *rel.split("/"))
        return len(_read(p)) if os.path.exists(p) else None

    rules = sorted(glob.glob(os.path.join(base, ".clinerules", "*.md")))
    rules = [r for r in rules if "archive" not in os.path.basename(r)]
    rules_chars = sum(len(_read(r)) for r in rules)
    claude = size("CLAUDE.md")
    worker = size("proj_guides/__AI_worker.md")
    arch = size("proj_guides/__AI_Architect.md")
    w18 = len(md_sections(_read(os.path.join(base, "proj_guides", "__AI_worker.md")), {"1", "8"})) if worker else 0
    rows = [("CLAUDE.md", claude or 0, repo.caps.get("claude")),
            ("worker = CLAUDE.md + worker packet + .clinerules/*", (claude or 0) + (worker or 0) + rules_chars,
             repo.caps.get("worker")),
            ("Architect = CLAUDE.md + Architect packet + .clinerules/* + worker S1 + S8",
             (claude or 0) + (arch or 0) + rules_chars + w18, repo.caps.get("architect"))]
    out = ["# ctx --budget (%s)" % (repo.rel(base) if rules_root else "the repo's own rules"), "",
           "| Set | Chars | Cap | |", "|---|---|---|---|"]
    for name, chars, cap in rows:
        out.append("| %s | %d | %s | %s |" % (name, chars, cap or "-", "over" if cap and chars > cap else "ok"))
    out.append("")
    out.append("- .clinerules: " + ", ".join("%s %d" % (os.path.basename(r), len(_read(r))) for r in rules))
    for name, v in (("CLAUDE.md", claude), ("proj_guides/__AI_worker.md", worker), ("proj_guides/__AI_Architect.md", arch)):
        if v is None:
            out.append("- WARNING: %s missing under %s" % (name, base))
    out.append("- Warns only (exit 0); only the Architect raises a cap, in DOMAINS.md's Settings.")
    return ascii_text("\n".join(out)) + "\n"


def domains_mode(repo):
    out = ["# ctx --domains (%s)" % (repo.domains_rel or "no DOMAINS.md"), ""]
    for d in repo.domains:
        out.append("## %s" % d.name)
        out += material_lines(repo, d)
        out.append("")
    if repo.settings:
        out.append("Settings: " + "; ".join("%s = %s" % kv for kv in repo.settings.items()))
    return ascii_text("\n".join(out)) + "\n"


# ----------------------------------------------------------------------------------------------------------------------
# main
# ----------------------------------------------------------------------------------------------------------------------

class CtxError(Exception):
    pass


def default_root():
    return os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def run(argv, out=None):
    """Runs one command; returns (text, exit code). Raises on a bug (main turns it into exit 2)."""
    ap = argparse.ArgumentParser(prog="ctx.py", description="The TileStories project map, generated from disk.")
    ap.add_argument("domain", nargs="?", help="the round's domain (DOMAINS.md name or folder)")
    ap.add_argument("--focus", nargs="+", action="extend", default=[], help="folders of the domain to describe in full")
    ap.add_argument("--node", nargs="+", action="extend", default=[], help="Editor node ids or numbers to add")
    ap.add_argument("--round", help="with a domain: the round section's file (its folders in full); alone: <id> writes "
                                    "TestEvidence/rounds/<id>/context.md")
    ap.add_argument("--verify", action="store_true", help="--round <id>: exit 1 if context.md is stale")
    ap.add_argument("--out", help=argparse.SUPPRESS)
    ap.add_argument("--level", nargs="+", help="L0 | L1 <Domain> | L2 <id> | kit: one card of the project by levels")
    ap.add_argument("--links", action="store_true", help="owners named by domain docs, registry rows, new files' headers")
    ap.add_argument("--since", help="--links: also check the headers of code files added since this commit")
    ap.add_argument("--find", help="words to find (all of them, any case)")
    ap.add_argument("--in", dest="sources", default="code,editor,tokens,guides", help="sources for --find")
    ap.add_argument("--limit", type=int, default=60, help="--find results shown (default 60)")
    ap.add_argument("--tree", nargs="?", const="", default=None, help="the whole map, or the subtree of a path")
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--budget", action="store_true")
    ap.add_argument("--rules-root", help="--budget: measure the rules under this folder instead (a staged set)")
    ap.add_argument("--domains", action="store_true")
    ap.add_argument("--root", default=None, help=argparse.SUPPRESS)
    a = ap.parse_args(argv)
    t0 = time.time()
    repo = Repo(a.root or default_root())
    if a.budget:
        return budget_mode(repo, a.rules_root), 0
    if a.domains:
        return domains_mode(repo), 0
    if a.round and not a.domain and a.verify:
        import ctx_levels as L
        return L.verify_round(repo, a.round)
    tree = Tree(repo)
    if a.level or a.links or (a.round and not a.domain):
        import ctx_levels as L
        model = L.Model(repo, tree, EditorIndex(repo))
        try:
            if a.level:
                return L.level(model, a.level)
            if a.links:
                return L.links(model, a.since)
            return L.round_context(model, a.round, a.out)
        except L.LevelError as e:
            raise CtxError(str(e))
    if a.check:
        return check_mode(repo, tree)
    if a.tree is not None:
        return tree_mode(repo, tree, a.tree), 0
    eidx = EditorIndex(repo)
    if a.find is not None:
        sources = {s.strip() for s in a.sources.split(",") if s.strip()}
        bad = sources - {"code", "editor", "tokens", "guides"}
        if bad:
            raise CtxError("--in: unknown source(s) %s (code, editor, tokens, guides)" % ", ".join(sorted(bad)))
        text, _ = find(repo, tree, eidx, a.find, sources, a.limit)
        return text, 0
    if not a.domain:
        raise CtxError("give a domain, or one of --find, --tree, --check, --budget, --domains (ctx.py -h)")
    dom = repo.domain(a.domain)
    if dom is None:
        raise CtxError("unknown domain %r; DOMAINS.md has: %s" % (a.domain, ", ".join(d.name for d in repo.domains) or "none"))
    text = Context(repo, tree, eidx, dom, a.focus, a.node, a.round).build()
    return text + "- Built in %.2f s\n" % (time.time() - t0), 0


def emit(text):
    """ASCII with LF line ends on every platform (Windows text mode would add CRs and change the measured size)."""
    data = ascii_text(text).encode("ascii", "replace")
    out = getattr(sys.stdout, "buffer", None)
    if out is None:
        sys.stdout.write(data.decode("ascii"))
    else:
        sys.stdout.flush()
        out.write(data)
    sys.stdout.flush()


def main(argv=None):
    try:
        text, code = run(sys.argv[1:] if argv is None else argv)
        emit(text)
        if text.startswith("> CTX ALERT"):
            sys.stderr.write(text.split("\n", 1)[0] + "\n")
        return code
    except SystemExit:
        raise
    except BrokenPipeError:  # the reader stopped early (| head): not an error
        try:
            sys.stdout = open(os.devnull, "w")
        except OSError:
            pass
        return 0
    except CtxError as e:
        emit("ctx.py ERROR: %s\n" % e)
        return 2
    except Exception as e:  # any bug: a GATE item, never a silent pass (10 section 0 fallback)
        import traceback
        emit("ctx.py ERROR (a GATE item; fall back to --tree, then the archived tree, then Glob): %s: %s\n"
             % (type(e).__name__, e))
        sys.stderr.write(traceback.format_exc())
        return 2


if __name__ == "__main__":
    sys.exit(main())
