"""ctx_levels.py -- the project by levels, the round's context file and the links check (spec: tools/ctx_spec.md).

Called by ctx.py, never alone; Python 3 standard library only; every card is built from disk each time it runs.
  --level L0                    the project: 5 dimensions, one line a node
  --level L1 <Domain>           one domain: its folders, Editor nodes, data families, settings, kit parts it uses
  --level L2 <id>               one node: code:<folder|file> ed:<number>[/<row words>] kit:<Part|L1..L5> data:<family> set:<key>
  --round <id> [--verify]       writes TestEvidence/rounds/<id>/context.md (L0 + L1 + an L2 card per owner the pack names);
                                --verify: exit 1 when the pack or a source it names changed since (round_check runs it)
  --links [--since <c>] [--round <id>]  every owner a domain doc names resolves; every folder has a registry row, no row is stale
                                or over its limit; with --since, every code file added or changed since then has its
                                header line, line 1 at most LEAF_WORDS words
Lines: a file = its header's first sentence, at most LEAF_WORDS words; a folder = its registry row (tools/notes/<Domain>.tsv):
what it holds + what does not go there, within ctx.word_limit (the table of 10-structure §0). Over a card's budget the
tool says so and exits 1: the node is too big (split it), it is never cut silently.
"""

import fnmatch
import glob
import hashlib
import json
import os
import re
import subprocess
import unicodedata

import ctx as C

BUDGET = {"L0": 6000, "L1": 6000, "L2": 3000, "kit": 5000, "round": 22000, "round_section": 2500}
LEAF_WORDS = C.LEAF_WORDS
FW = "TileStories/Assets/Framework"
KIT_MD = "proj_guides/domains/app-tab/kit.md"
APP_TAB_MD = "proj_guides/domains/app-tab/_app-tab.md"
APP_TAB_RULES = "Regras de todos os ecr"  # the «Regras de todos os ecrãs» heading: every visible round reads it
ONTOLOGY = "proj_guides/domains/settings/settings_ontology.md"
SETTINGS_REGISTRY_GLOB = FW + "/**/SettingsRegistry*.cs"  # U-SETTINGS: the one registry of visitor choices
UI_ROOT = FW + "/Services/Runtime/Ui"
GENERATED = {KIT_MD}  # sources a generator writes (their own --check guards them): never stale for a round
OWNER_LINE = re.compile(r"^\s*- \*\*(Pe\w*as|C\w+digo|Editor|Dados|Settings|Parts|Code|Data):\*\*(.*)$")
DIM_OF = {"pe": "kit", "pa": "kit", "c": "code", "ed": "ed", "da": "data", "se": "set"}
DOC_SKIP = ("_archive", "arquivo", "/plans/", "_exemplo", "_todo")
PLANNED = "novo:"  # a doc's owner name for a thing planned, not built yet: `novo:TsDialog` (--links lists it apart)
KIT_CAP = 8  # kit parts the round's Paths files use: full rows for the most used, the rest by name
KIT_NAMES = 24  # ... and at most this many names
FIXTURE_CAP = 8  # test fixtures of the round's domains: a line each for the first ones, the rest by name


def words(s, n):
    w = " ".join((s or "").split()).split(" ")
    return " ".join(w[:n]) + ("..." if len(w) > n else "")


def fold(s):
    return unicodedata.normalize("NFKD", s or "").encode("ascii", "ignore").decode().lower()


def sha(text):
    return hashlib.sha1(text.encode("utf-8")).hexdigest()[:12]


class LevelError(Exception):
    pass


class Model:
    """The five dimensions' sources, read once: the tree (code + registry), EditorIndex, kit.md, families, ontology."""

    def __init__(self, repo, tree, eidx):
        self.repo, self.tree, self.eidx = repo, tree, eidx
        self.levels, _ = C.read_levels(repo)
        self.kit = self._kit()
        self.families = self._families()
        self.groups = self._ontology()
        self.registry = bool(glob.glob(repo.p(SETTINGS_REGISTRY_GLOB), recursive=True))
        self.numbers = {str(t.get("number")): t for t in eidx.tabs if t.get("number") is not None}
        self.numbers.update({n["number"]: n for n in eidx.nodes if n.get("number")})
        self.types = {}
        fw = tree.find(FW)
        for n in (fw.files() if fw else []):
            if n.ext == ".cs":
                for name in {n.name[:-3].split(".")[0]} | {t[0] for t in n.itypes}:
                    self.types.setdefault(name, n)
        self._tokens = None

    # -- sources ------------------------------------------------------------------------------------------------------
    def _kit(self):
        parts, levels = {}, {}
        path = self.repo.p(KIT_MD)
        if not os.path.exists(path):
            self.repo.warnings.append("kit.md not found: no design cards")
            return {"parts": parts, "levels": levels}
        level = None
        for line in C._read(path).split("\n"):
            m = re.match(r"^## (L\d) (.*?) \((\d+)\)", line)
            if m:
                level = m.group(1)
                levels[level] = (m.group(2), int(m.group(3)), [])
                continue
            if line.startswith("## "):
                level = None
            if level and line.startswith("| ") and not line.startswith("| part") and not line.startswith("|---"):
                c = [x.strip() for x in re.split(r"(?<!\\)\|", line.strip())[1:-1]]
                if len(c) >= 6:
                    name = c[0].rstrip("*")
                    parts[name] = {"level": level, "row": c, "line": line}
                    levels[level][2].append(name)
        return {"parts": parts, "levels": levels}

    def _families(self):
        """[(id, path, record type, owner domain, scope)] from every *Registrations.cs and the wall's node files."""
        out = []
        rx = re.compile(r'new WallDocumentFamily<(\w+)>\(\s*"([^"]+)",\s*"([^"]+)",\s*\d+,\s*(\w+|"[^"]+"),\s*'
                        r'WallDocumentScope\.(\w+)')
        for root, _, files in os.walk(self.repo.p(FW)):
            if os.sep + "Tests" in root:
                continue
            for f in files:
                if f.endswith("Registrations.cs"):
                    dom = self.repo.rel(root)[len(FW) + 1:].split("/")[0]
                    for m in rx.finditer(C._read(os.path.join(root, f))):
                        owner = m.group(4).strip('"')
                        out.append((m.group(2), m.group(3), m.group(1), dom if owner == "Owner" else owner, m.group(5)))
        fmap = self.repo.p(FW + "/Wall/Runtime/WallData/WallDataFileMap.cs")
        if os.path.exists(fmap):
            for m in re.finditer(r'new WallDataNodeFile\((\w+|"[^"]+"),\s*"([^"]+)"', C._read(fmap)):
                f = m.group(1).strip('"')
                out.append((m.group(2), "wall.json" if f == "WallFile" else f, "WallConfigData node", "Wall", "Wall"))
            out.append(("place", "places/<id>.json", "WallConfigData place item", "Wall", "Wall"))
        return sorted(set(out))

    def _ontology(self):
        """[(number, title, owners text, [bullet lines])] of the settings ontology (until the registry exists)."""
        path = self.repo.p(ONTOLOGY)
        groups, cur = [], None
        if not os.path.exists(path):
            return groups
        for line in C._read(path).split("\n"):
            m = re.match(r"^## (\d+) \S (.*)$", line)
            if m:
                bits = re.split(r"\s*\S\s*donos?:\s*", m.group(2), maxsplit=1)
                cur = (m.group(1), bits[0].strip(), bits[1].strip() if len(bits) > 1 else "", [])
                groups.append(cur)
            elif line.startswith("## "):
                cur = None
            elif cur and line.strip():
                cur[3].append(line.strip())
        return groups

    def data_keys(self):
        """Every JSON key the data records declare: the lower-case public fields of each Runtime/Data*, WallData file."""
        if getattr(self, "_keys", None) is None:
            self._keys = set()
            fw = self.tree.find(FW)
            for n in (fw.files() if fw else []):
                if n.ext == ".cs" and re.search(r"/Runtime/(\w+/)*(Data|WallData)/", n.rel):
                    self._keys.update(re.findall(r"\bpublic\s+[\w<>\[\],.? ]+?\s+([a-z_][a-z0-9_]*)\s*[;=]",
                                                 C._read(self.repo.p(n.rel))))
        return self._keys

    def tokens(self):
        if self._tokens is None:
            self._tokens = [t[0] for t in C.parse_tokens(os.path.join(self.repo.assets, "Framework", *C.THEME_USS.split("/")))]
        return self._tokens

    # -- helpers ------------------------------------------------------------------------------------------------------
    def domains(self):
        fw = self.tree.find(FW)
        return [c for c in fw.children if c.is_dir] if fw else []

    def domain_node(self, name):
        d = self.repo.domain(name)
        rel = "TileStories/Assets/" + d.folder if d and d.folder else FW + "/" + name
        n = self.tree.find(rel)
        if n is None:
            n = next((c for c in self.domains() if c.name.lower() == name.lower()), None)
        if n is None:
            raise LevelError("unknown domain %r (Framework/<Domain> or a DOMAINS.md name)" % name)
        return n, d

    def asm_line(self, dom_node):
        mine = [a for a in self.tree.asmdefs if a["dir"] == dom_node.rel or a["dir"].startswith(dom_node.rel + "/")]
        asm = next((a for a in mine if a["dir"] == dom_node.rel + "/Runtime"), mine[0] if mine else None)
        if not asm:
            return ""
        level = self.levels.get(asm["name"])
        refs = [C.short_asm(self.tree.ref_name(r)) for r in asm["refs"]]
        return "asm %s%s -> %s" % (C.short_asm(asm["name"]), " L%d" % level if level is not None else "",
                                   ", ".join(r for r in refs if not r.startswith("Unity")) or "nothing")

    def folder_line(self, n):
        if n.note:
            return n.note
        return n.desc or "?"

    def file_line(self, n):
        own = (n.desc or "").split(" [note: ")[0]
        return words(own, LEAF_WORDS) if own else ("?" if n.ext == ".cs" else "")

    def editor_owner_keys(self, dom):
        d = self.repo.domain(dom)
        return [o for o in (d.owners if d else []) if not o.startswith("node:")], \
               [o[5:] for o in (d.owners if d else []) if o.startswith("node:")]


# ----------------------------------------------------------------------------------------------------------------------
# Cards
# ----------------------------------------------------------------------------------------------------------------------

def count_cs(n):
    return sum(1 for f in n.files() if f.ext == ".cs")


def card_L0(m):
    o = ["# L0 project (always; 5 dimensions, one line a node; descend: `ctx.py --level L1 <Domain>`, "
         "`--level L2 <id>`)", ""]
    o.append("## code `TileStories/Assets/Framework/<Domain>` (.cs files; ids `code:<path>`)")
    for d in m.domains():
        level = m.asm_line(d).split(" -> ")[0].replace("asm ", "")
        o.append("- %s (%d; %s) %s" % (d.name, count_cs(d), level or "no asm", C.first_sentence(m.folder_line(d), 110)))
    apps = m.tree.find("TileStories/Assets/Apps")
    if apps:
        o.append("- Apps/: " + " · ".join("%s %s" % (c.name, words(m.folder_line(c), 8)) for c in apps.children if c.is_dir))
    o += ["", "## editor tabs (ids `ed:<number>`; EditorIndex.json, rules: skill editor-rows)"]
    for t in m.eidx.tabs:
        o.append("- %s %s: %s" % (t.get("number"), t.get("name"), words(t.get("line", ""), 10)))
    o += ["", "## design: the App tab kit (ids `kit:<Part>` or `kit:L<n>`; kit.md; Editor 1.2.2-1.2.6 = L1-L5)"]
    o.append("- " + " · ".join("%s %s %d" % (lv, name, n) for lv, (name, n, _) in sorted(m.kit["levels"].items(), reverse=True)))
    o.append("- a page = an L5 skeleton + the largest parts + data; only L1-L2 hold look values (tokens); "
             "a missing part goes into the kit first")
    o += ["", "## data families (ids `data:<family>`; one JSON a document under `Apps/<Wall>/Data/`; [owner])"]
    o.append("- " + (" · ".join("%s=%s [%s]" % (f[0], f[1], f[3]) for f in m.families) or "none found"))
    o += ["", "## settings (ids `set:<key>`; %s)" % (
        "the registry" if m.registry else "no registry yet (U-SETTINGS): groups from settings_ontology.md, keys planned")]
    for num, title, owners, _ in m.groups:
        o.append("- %s %s%s" % (num, words(title, 8), " [%s]" % words(owners, 4) if owners else ""))
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_L1(m, name):
    dn, d = m.domain_node(name)
    o = ["# L1 %s (`%s`; %s)" % (dn.name, dn.rel[len("TileStories/Assets/"):], m.asm_line(dn) or "no assembly"), ""]
    o.append(m.folder_line(dn))
    o += ["", "## code folders (.cs files; line = what it holds, what does not go there; ids `code:%s/<folder>`)" % dn.name]
    missing = []
    for top in [c for c in dn.children if c.is_dir]:
        for n in [top] + [c for c in top.children if c.is_dir]:
            line = m.folder_line(n)
            if line == "?":
                missing.append(n.rel)
            subs = [c.name for c in n.children if c.is_dir] if n is not top else []
            o.append("- %s/ (%d) %s%s" % (n.rel[len(dn.rel) + 1:], count_cs(n), line,
                                         " [sub: %s]" % ", ".join(subs) if subs else ""))
    owners, explicit = m.editor_owner_keys(name)
    o += ["", "## editor nodes it owns (`ed:<number>`)"]
    for n in m.eidx.nodes:
        if n.get("number") and (n.get("owner") in owners or n.get("number") in explicit):
            rows = sum(1 for r, _ in C.all_rows(n) if r.get("kind") == "row")
            o.append("- %s %s (%d rows, %s): %s" % (n["number"], n.get("name"), rows, n.get("status", ""),
                                                   words(n.get("sub") or n.get("help", ""), 14)))
    o += ["", "## data families (`data:<family>`)"]
    own = [f for f in m.families if f[3] == dn.name]
    o += ["- owns %s = %s (%s, %s)" % (f[0], f[1], f[2], f[4]) for f in own] or ["- owns none"]
    code = " ".join(C._read(m.repo.p(f.rel)) for f in dn.files() if f.ext == ".cs" and "/Tests/" not in f.rel)
    reads = [f for f in m.families if f not in own and " " not in f[2] and re.search(r"\b%s\b" % re.escape(f[2]), code)]
    if reads:
        o.append("- reads " + " · ".join("%s=%s [%s]" % (f[0], f[1], f[3]) for f in reads))
    o += ["", "## settings (`set:<key>`)"]
    mine = [g for g in m.groups if fold(dn.name) in fold(g[2]) or (d and fold(d.name) in fold(g[2]))]
    if mine:
        o += ["- %s %s [%s]%s" % (g[0], words(g[1], 10), words(g[2], 6), "" if m.registry else " (keys planned, U-SETTINGS)")
              for g in mine]
    else:
        o.append("- none owned")
    used = sorted(p for p in m.kit["parts"] if re.search(r"\b%s\b" % re.escape(p), code))
    o += ["", "## kit parts its code uses (`kit:<Part>`)", "- " + (", ".join(used) or "none")]
    return "\n".join(C.ascii_text(x) for x in o) + "\n", missing


def card_code(m, rel, only=None):
    n = m.tree.resolve(rel)
    if n is None:
        raise LevelError("code:%s: no such file or folder" % rel)
    short = n.rel[len("TileStories/Assets/"):]
    if not n.is_dir:
        o = ["# L2 code: %s (%s)" % (short, m.tree.owner_of(n) or "no assembly"), "", n.header.strip() or n.desc or "?"]
        if n.types:
            o += ["", "types: " + ", ".join(t[0] for t in n.types)]
        return "\n".join(C.ascii_text(x) for x in o) + "\n"
    o = ["# L2 code: %s/ (%d .cs; %s)" % (short, count_cs(n), m.tree.owner_of(n) or "no assembly"), m.folder_line(n), ""]
    kids = [c for c in n.children if not only or c.name in only or os.path.splitext(c.name)[0] in only]
    for c in kids:
        if c.is_dir:
            o.append("- %s/ (%d) %s" % (c.name, count_cs(c), m.folder_line(c)))
        elif c.ext in (".cs", ".uss", ".uxml"):
            o.append("- %s -- %s" % (c.name, m.file_line(c)))
    rest = len([c for c in n.children if c.is_dir or c.ext in (".cs", ".uss", ".uxml")]) - len(kids)
    if only and rest > 0:
        o.append("- (%d more: `ctx.py --level L2 code:%s`)" % (rest, short))
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_editor(m, number, filt=None, top_only=False):
    n = m.numbers.get(number)
    if n is None:
        raise LevelError("ed:%s: no such Editor node or tab" % number)
    o = ["# L2 editor: %s %s [%s]%s" % (number, n.get("name"), n.get("status", ""), " -- " + words(n.get("sub") or n.get("line", ""), 16)),
         "unity: " + words(n.get("unity", "-"), 24), ""]
    for sub in n.get("nodes") or []:
        o.append("- node %s %s [%s] -- %s" % (sub.get("number"), sub.get("name"), sub.get("status", ""), words(sub.get("sub", ""), 10)))
    rows = C.all_rows(n)
    if filt:
        keys = [fold(k.strip()) for k in re.split(r"[›>/·;]", filt) if k.strip()]
        hit = [(r, d) for r, d in rows if any(k in fold(r.get("name", "")) or k in fold(r.get("id", "")) for k in keys)]
        if hit:
            keep = set()
            for r, d in hit:
                keep.add(id(r))
                keep.update(id(x) for x, _ in C.all_rows(r))
            rows = [(r, d) for r, d in rows if id(r) in keep]
        else:
            o.append("(no row named %r: all rows shown)" % filt)
    hidden = 0
    for r, d in rows:
        if r.get("kind") in ("passive", "words", "ref"):
            continue
        if top_only and d > 0:
            hidden += 1
            continue
        if top_only and r.get("rows"):
            o.append("- %s [%s, %s] -- %d rows (`ctx.py --level L2 ed:%s/%s`)" % (
                r.get("name"), r.get("kind", "row"), r.get("status", ""), len(C.all_rows(r)), number,
                r.get("name")))
            continue
        data = " data `%s`" % r["data"] if r.get("data") and isinstance(r.get("data"), str) else ""
        o.append("%s- %s [%s, %s]%s -- %s" % ("  " * d, r.get("name"), r.get("kind", "row"), r.get("status", ""), data,
                                              words(r.get("help", ""), LEAF_WORDS)))
    if hidden:
        o.append("- (cut to its groups: %d rows not shown; a group in full: `ctx.py --level L2 ed:%s/<group>`)" % (hidden, number))
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_kit(m, name):
    if re.fullmatch(r"L\d", name):
        title, n, parts = m.kit["levels"].get(name, ("?", 0, []))
        o = ["# L2 design: kit %s %s (%d; full rows: kit.md)" % (name, title, n), ""]
        o += ["- %s -- %s" % (p, words(m.kit["parts"][p]["row"][3], LEAF_WORDS)) for p in parts]
        return "\n".join(C.ascii_text(x) for x in o) + "\n"
    p = m.kit["parts"].get(name)
    if p is None:
        raise LevelError("kit:%s: not in kit.md" % name)
    c = p["row"]
    o = ["# L2 design: kit %s (%s)" % (c[0], p["level"]), "- file `%s` · block %s" % (c[2], c[1]), "- " + c[3],
         "- options: %s" % c[4], "- demo pages: %s" % c[5]]
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def kit_card(m):
    o = ["# Kit card (visible work): L5 + L4 name -- what, L3 names (`kit:<Part>` for a full row; L2/L1: `kit:L2`, `kit:L1`)", ""]
    for lv in ("L5", "L4", "L3"):
        if lv not in m.kit["levels"]:
            continue
        title, n, parts = m.kit["levels"][lv]
        o.append("## %s %s (%d)" % (lv, title, n))
        if lv == "L3":
            o.append("- " + ", ".join(parts))
        else:
            o += ["- %s -- %s" % (p, words(m.kit["parts"][p]["row"][3], 9)) for p in parts]
    o.append("- L2 %d, L1 %d: lines, type and surfaces (look values live only there)" % (
        m.kit["levels"].get("L2", ("", 0))[1], m.kit["levels"].get("L1", ("", 0))[1]))
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_data(m, fid, key=None):
    f = next((f for f in m.families if f[0] == fid), None)
    if f is None:
        raise LevelError("data:%s: no such family (L0 lists them)" % fid)
    o = ["# L2 data: %s = `Apps/<Wall>/Data/%s` (record %s; owner %s; scope %s)%s" % (f[0], f[1], f[2], f[3], f[4],
                                                                                     " › " + key if key else ""), ""]
    t = m.types.get(f[2].split()[0])
    if t is not None:
        text = C._read(m.repo.p(t.rel))
        fields = re.findall(r"^\s*public\s+(?!class|struct|enum|static|const|override|abstract|interface)[\w<>\[\],. ?]+?\s+(\w+)\s*(?:;|=|\{)",
                            text, re.M)
        o.append("- type `%s` (%s): fields %s" % (f[2], t.rel[len(FW) + 1:], ", ".join(fields[:30]) or "-"))
    rows = [(n, r) for n in m.eidx.nodes for r, _ in C.all_rows(n)
            if isinstance(r.get("data"), str) and (fid in r["data"] or f[1].split("/")[0] in r["data"])
            and (not key or fold(key) in fold(r["data"]))]
    if rows:
        o.append("- Editor rows on it: " + "; ".join("%s %s (`%s`)" % (n.get("number"), r.get("name"), r["data"]) for n, r in rows[:12])
                 + (" (+%d)" % (len(rows) - 12) if len(rows) > 12 else ""))
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_set(m, key):
    o = ["# L2 settings: %s" % key, ""]
    if not m.registry:
        o.append("- planned: no registry of visitor choices yet (U-SETTINGS); a page reads «visitor value ?? app default».")
    hits = [(g, ln) for g in m.groups for ln in g[3] if fold(key.rstrip(".*")) in fold(ln) or fold(key) == fold(g[0])]
    groups = [g for g in m.groups if fold(key) == fold(g[0])] or sorted({g for g, _ in hits}, key=lambda g: g[0])
    for g in groups[:2]:
        o.append("- ontology %s %s [%s]:" % (g[0], words(g[1], 10), words(g[2], 6)))
        o += ["  " + words(ln.lstrip("- "), 24) for ln in g[3] if ln.startswith(("-", "|")) and not set(ln) <= set("|-: ")][:10]
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_L2(m, ident):
    dim, _, rest = ident.partition(":")
    if not rest:
        dim, rest = guess_dim(m, ident), ident
    if dim == "code":
        return card_code(m, rest)
    if dim == "ed":
        num, _, filt = rest.partition("/")
        return card_editor(m, num, filt or None)
    if dim == "kit":
        return card_kit(m, rest)
    if dim == "data":
        fid, _, key = rest.partition(">")
        return card_data(m, fid.strip(), key.strip() or None)
    if dim == "set":
        return card_set(m, rest)
    raise LevelError("L2 id %r: give code:, ed:, kit:, data: or set:" % ident)


def guess_dim(m, ident):
    if re.fullmatch(r"\d+(\.\d+)*", ident):
        return "ed"
    if ident in m.kit["parts"] or re.fullmatch(r"L\d", ident):
        return "kit"
    if any(f[0] == ident for f in m.families):
        return "data"
    return "code"


# ----------------------------------------------------------------------------------------------------------------------
# Owner names -> L2 ids (the feature rows' owner lines; free text with `names`, or prefixed ids `kit:X`)
# ----------------------------------------------------------------------------------------------------------------------

def resolve(m, token, dim, domain=None):
    """A name an owner line gives -> (L2 id, filter) or ("planned", key) or None when it names nothing on disk."""
    t = token.strip().strip("`").strip()
    if t.startswith(PLANNED):  # «planned, not built yet»: named on purpose, listed apart, never red
        return ("planned", t)
    if re.match(r"^(kit|code|ed|data|set):", t):
        dim, t = t.split(":", 1)
    if not t:
        return None
    if dim == "ed" or re.fullmatch(r"\d+(?:\.\d+)+", t):
        return ("ed:" + t, None) if t in m.numbers else None
    if t.startswith("--ts-"):
        pat = t.rstrip("*").rstrip("-")
        return ("tokens:" + t, None) if any(x.startswith(pat) for x in m.tokens()) else None
    if dim == "set":  # until U-SETTINGS there is no registry to check a key against
        return ("set:" + t, None) if m.registry else ("planned", t)
    lv = re.match(r"^(\d)_([A-Za-z]+)/?(.*)$", t)  # a kit level folder as _app-tab.md names it: 1_Surfaces/Light/
    if lv:
        rest = lv.group(3).strip("/")
        if not rest:
            return ("kit:L%s" % lv.group(1), None)
        for base in ("%s/Components/%s/" % (UI_ROOT, lv.group(2)), UI_ROOT + "/Components/", UI_ROOT + "/"):
            n = find_code(m, base + rest)
            if n is not None:
                return ("code:" + n.rel, None)
        return None
    if "/" in t or ".json" in t:
        path, _, key = _path_key(t)
        fam = next((f for f in m.families if f[1] == path or f[1].endswith("/" + path)), None)
        if fam:
            return ("data:%s" % fam[0], key or None)
        bases = ["", "Framework/", FW + "/Services/Runtime/", UI_ROOT + "/", UI_ROOT + "/Components/"]
        bases += ["Framework/%s/Runtime/" % domain] if domain else []
        for base in bases:
            n = find_code(m, base + path.rstrip("/"))
            if n is not None:
                return ("code:" + n.rel, None)
        return None
    name = re.match(r"[A-Za-z_]\w*", t)
    if not name:
        return None
    for cand in [name.group(0)] + t.split(".")[1:2]:
        if cand in m.kit["parts"]:
            return ("kit:" + cand, None)
        n = m.types.get(cand) or m.tree.find(FW + "/" + cand)
        if n is not None:
            return ("code:" + n.rel, None)
    if dim == "data" and re.fullmatch(r"[a-z][a-z0-9_]*(\.[a-z0-9_]+)*(\[\])?", t):
        if all(k in m.data_keys() for k in t.rstrip("[]").split(".")):
            return ("datakey:" + t, None)
    return None


def _path_key(t):
    """`places/<id>.json › media` -> ("places/<id>.json", "media")."""
    bits = re.split(r"\s*›\s*|\s+>\s+", t, maxsplit=1)
    return bits[0].strip(), "", (bits[1].strip() if len(bits) > 1 else "")


def find_code(m, rel):
    """A path as a doc writes it: with or without .cs, relative to TileStories/Assets/Framework or the repo."""
    return m.tree.resolve(rel) or m.tree.resolve(rel + ".cs")


def owner_names(line):
    """(dimension, [names]) of one owner line: `backticked` names, Editor numbers and prefixed ids."""
    mm = OWNER_LINE.match(line)
    if not mm:
        return None, []
    label = fold(mm.group(1))
    dim = next(v for k, v in DIM_OF.items() if label.startswith(k))
    text = mm.group(2)
    names = re.findall(r"`([^`]+)`", text)
    names += [x for x in re.findall(r"\b(?:kit|code|ed|data|set|novo):[^\s,;()·`]+", re.sub(r"`[^`]*`", "", text))]
    if dim == "ed":
        for chunk in re.split(r"\s·\s|;", re.sub(r"`[^`]*`", "", text)):
            num = re.search(r"(?<![\w.])(\d+(?:\.\d+)+)(?![\w.])", chunk)
            if num:
                filt = chunk.split("›", 1)[1].strip() if "›" in chunk else ""
                names.append(num.group(1) + ("/" + filt if filt else ""))
    return dim, names


def section_owner_ids(m, text, domain):
    """{L2 id: filter} and [missing (dim, name)] and [planned keys] of the owner lines in a doc section."""
    ids, missing, planned = {}, [], []
    for line in text.split("\n"):
        dim, names = owner_names(line)
        for nm in names:
            filt = None
            if dim == "ed" and "/" in nm and re.match(r"\d", nm):
                nm, filt = nm.split("/", 1)
            r = resolve(m, nm, dim, domain)
            if r is None:
                missing.append((dim, nm))
            elif r[0] == "planned":
                planned.append(r[1])
            elif not r[0].startswith("tokens:"):
                merge(ids, r[0], filt or r[1])
    return ids, missing, planned


def merge(ids, key, filt):
    """Adds an owner id; its filter (Editor row words, a data key) narrows the card, None = the whole node."""
    if key in ids and ids[key] is None:
        return
    if key in ids and filt is None:
        ids[key] = None
        return
    ids[key] = ";".join(x for x in (ids.get(key), filt) if x) or None


# ----------------------------------------------------------------------------------------------------------------------
# --round: the round's context file
# ----------------------------------------------------------------------------------------------------------------------

def md_section(text, number):
    """The '## <n>.' section of a domain doc, heading included."""
    out, keep = [], False
    for line in text.split("\n"):
        if line.startswith("## "):
            keep = bool(re.match(r"^## %s\b[.\s]" % re.escape(number), line))
        if keep:
            out.append(line)
    return "\n".join(out)


def find_doc(repo, name):
    name = name.strip("`").split("#")[0]
    for cand in (name, "proj_guides/" + name):
        if os.path.isfile(repo.p(cand)):
            return cand
    base = os.path.basename(name)
    hits = [repo.rel(h) for h in glob.glob(repo.p("proj_guides") + "/**/" + base, recursive=True)]
    hits = [h for h in hits if not any(s in h for s in DOC_SKIP)]
    return hits[0] if hits else None


def section_numbers(text):
    """«§6», «§6, 7, 9», «§1–5» -> the section numbers; «§6 lines 238–281» -> 6 (a line range is not a section list)."""
    nums = []
    for mm in re.finditer(r"§\s*(\d+)(?:\s*[–-]\s*(\d+)\b)?((?:\s*,\s*\d+(?![\d–-]))*)", text):
        a, b = int(mm.group(1)), int(mm.group(2) or mm.group(1))
        nums += [str(x) for x in range(a, b + 1)] if b - a < 30 else [str(a)]
        nums += re.findall(r"\d+", mm.group(3))
    return nums


def round_pack(repo, rid):
    path = rid if rid.endswith(".md") and os.path.isfile(rid) else repo.p("proj_guides/rounds/%s.md" % rid)
    if not os.path.isfile(path):
        raise LevelError("no round file proj_guides/rounds/%s.md" % rid)
    text = C._read(path).replace("\r\n", "\n")
    m = re.search(r"^## Pack\b.*?\n(.*?)(?=^## |^\| # \||\Z)", text, re.S | re.M)  # never the acceptance table
    pack = m.group(1).strip() if m else ""
    look = re.search(r"^Look:\s*(.*)$", text, re.M)
    paths = re.search(r"^Paths:\s*(.*)$", text, re.M)
    return text, pack, (look.group(1).strip() if look else ""), (paths.group(1).strip() if paths else "")


def round_sources(repo, pack, look):
    """[(doc rel, section number or 'a-b' line range or None)] the pack names, in order."""
    out, doc = [], None
    for bullet in re.split(r"\n(?=- )", pack + "\n- Look: " + look):
        named = [d for d in (find_doc(repo, x) for x in re.findall(r"`?([\w./-]+\.md)`?", bullet)) if d]
        named = [d for d in named if not re.search(r"(kit\.md|__AI_|/rounds/|SKILL\.md)$", d)]
        if named:
            doc = named[0]
        if not doc:
            continue
        nums = section_numbers(bullet)
        rng = re.search(r"lines?\s+(\d+)\s*[–-]\s*(\d+)", bullet)
        if nums:
            out += [(doc, n) for n in nums]
        elif rng and named:
            out.append((doc, "%s-%s" % rng.groups()))
        elif named and (doc, None) not in out:
            out.append((doc, None))
    seen, uniq = set(), []
    with_sections = {d for d, part in out if part}
    for s in out:
        if s[1] is None and s[0] in with_sections:
            continue  # a doc named with its sections too: only those sections are its sources
        if s not in seen:
            seen.add(s)
            uniq.append(s)
    return uniq


def source_text(repo, doc, part):
    text = C._read(repo.p(doc)).replace("\r\n", "\n")
    if part is None:
        return text
    if "-" in part:
        a, b = (int(x) for x in part.split("-"))
        return "\n".join(text.split("\n")[a - 1:b])
    return md_section(text, part)


def round_domains(m, sources, paths):
    names = []
    for doc, _ in sources:
        for d in m.repo.domains:
            if any(doc.endswith(g) for g in d.guide) and d.folder.startswith("Framework/") and d.name not in names:
                names.append(d.name)
    for g in paths.split(";"):  # a glob over a domain's folder (one named file is not the round's domain)
        g = g.strip().split(" ")[0]
        single = not g.endswith("*") and os.path.isfile(m.repo.p(g))
        mm = None if single or "/Tests/" in g or "/Dev/" in g else re.search(r"Framework/(\w+)/", g)
        if mm and mm.group(1) not in names and mm.group(1) != "Services" and m.tree.find(FW + "/" + mm.group(1)):
            names.append(mm.group(1))
    return names


def fingerprint(repo, rid):
    """{key: hash}: the pack (+ Look and Paths) and each source section it names; what --verify compares."""
    _, pack, look, paths = round_pack(repo, rid)
    fp = {"pack": sha(" ".join((pack + "\n" + look + "\n" + paths).split()))}
    for doc, part in round_sources(repo, pack, look):
        fp["%s#%s" % (doc, part or "all")] = sha(source_text(repo, doc, part))
    return fp


def context_path(repo, rid):
    stem = os.path.splitext(os.path.basename(rid))[0]
    return repo.p("TestEvidence/rounds/%s/context.md" % stem)


def round_parts(m, rid):
    """(cards [(key, text)], owner ids, unresolved [(doc, section, dim, name)], sources used): what --round writes."""
    repo = m.repo
    _, pack, look, paths = round_pack(repo, rid)
    sources = round_sources(repo, pack, look)
    domains = round_domains(m, sources, paths)
    ids, missing, planned, used = {}, [], [], []
    for doc, part in sources:
        if part is None:
            continue
        text = source_text(repo, doc, part)
        got, miss, plan = section_owner_ids(m, text, domains[0] if domains else None)
        for k, v in got.items():
            merge(ids, k, v)
        missing += [(doc, part, d, n) for d, n in miss]
        planned += [p for p in plan if p not in planned]
        used.append("%s %s" % (doc, "§" + part if "-" not in part else "lines " + part))
    for name in sorted(set(re.findall(r"\b(Ts[A-Z]\w+|PageView|SubRowView)\b", pack))):
        if name in m.kit["parts"] and "kit:" + name not in ids:
            ids["kit:" + name] = None
    visible = bool(look) and not look.lower().startswith("n/a")
    parts = [("L0", card_L0(m))]
    for d in domains:
        parts.append(("L1 " + d, card_L1(m, d)[0]))
    if visible:
        parts.append(("kit", kit_card(m)))
        rules = app_tab_rules(repo)
        if rules:
            parts.append(("app-tab rules", rules))
    code_by_folder, folders = {}, []
    for key in sorted(ids):
        dim, _, rest = key.partition(":")
        if dim == "code":
            n = m.tree.find(rest)
            if n is not None and not n.is_dir:
                code_by_folder.setdefault(n.parent.rel, []).append(n.name)
            else:
                folders.append(rest)
    for g in paths.split(";"):  # a Paths folder below a domain's Runtime: its card (the domain's L1 covers the rest)
        rel = g.strip().split(" ")[0].rstrip("*").rstrip("/")
        n = m.tree.find(rel) if rel.startswith(FW + "/") and "/Tests/" not in rel and "/Dev/" not in rel else None
        if n is not None and n.is_dir and rel.count("/") >= 5 and rel not in folders:
            folders.append(rel)
    for folder in folders:  # a folder named with some of its files: the card lists those files (the rest: one line)
        parts.append(("code:" + folder, card_code(m, folder, only=set(code_by_folder.pop(folder, [])) or None)))
    for folder, names in sorted(code_by_folder.items()):
        parts.append(("code:" + folder, card_code(m, folder, only=set(names))))
    kits = [k[4:] for k in sorted(ids) if k.startswith("kit:") and not re.fullmatch(r"kit:L\d", k)]
    if kits:
        parts.append(("kit parts", "# L2 design: the pack's kit parts (kit.md rows)\n\n" + "".join(
            card_kit(m, k).split("\n", 1)[1].replace("- file", "- %s: file" % k, 1) for k in kits)))
    for key in sorted(ids):
        dim, _, rest = key.partition(":")
        if dim == "ed":
            parts.append((key, card_editor(m, rest, ids[key])))
        elif dim == "data":
            parts.append((key, card_data(m, rest, ids[key])))
        elif dim == "set" or (dim == "kit" and re.fullmatch(r"L\d", rest)):
            parts.append((key, card_L2(m, key)))
    paths_kit = paths_kit_card(m, paths, ids)
    if paths_kit:
        parts.append(("kit parts in Paths", paths_kit))
    fixtures = fixtures_card(m, domains)
    if fixtures:
        parts.append(("test fixtures", fixtures))
    if planned:
        parts.append(("planned", "# Planned, named by the pack (not on disk yet: `novo:` names; settings keys until "
                      "U-SETTINGS)\n\n- " + " · ".join(planned) + "\n"))
    parts.insert(1, ("rules", rules_card(paths)))
    return parts, ids, missing, used


def rules_card(paths):
    """«Rules you will be checked on»: round_check's touched-file rules that concern the round's Paths, generated."""
    import round_check as R
    o = ["# Rules you will be checked on (round_check, on every file the round changes; generated from its checks)", ""]
    o += ["- %s: %s" % (check, text) for check, text in R.touched_rules(paths)]
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def paths_files(m, paths):
    """The code files (.cs, .uss, .uxml) of the tree that the round's Paths globs cover."""
    globs = [g.strip().split(" ")[0] for g in paths.split(";") if g.strip()]
    globs = [g for g in globs if g.startswith("TileStories/Assets/")]
    if not globs:
        return []
    root = m.tree.find("TileStories/Assets")
    return [n for n in (root.files() if root else []) if n.ext in HEADED
            and any(fnmatch.fnmatch(n.rel, g) or fnmatch.fnmatch(n.rel, g.rstrip("/") + "/*") for g in globs)]


def paths_kit_card(m, paths, ids):
    """The kit parts the files in Paths already use, the pack's own left out: full rows for the KIT_CAP most used."""
    names = [p for p in m.kit["parts"] if "kit:" + p not in ids]
    if not names:
        return ""
    rx = re.compile(r"\b(%s)\b" % "|".join(re.escape(p) for p in sorted(names, key=len, reverse=True)))
    count = {}
    for n in paths_files(m, paths):
        if n.rel.startswith(UI_ROOT + "/"):
            continue  # the kit's own files name themselves; the parts a page uses are what counts
        for hit in rx.findall(C._read(m.repo.p(n.rel))):
            count[hit] = count.get(hit, 0) + 1
    if not count:
        return ""
    order = sorted(count, key=lambda p: (-count[p], p))
    full, rest = order[:KIT_CAP], order[KIT_CAP:]
    o = ["# L2 design: kit parts the Paths files use (%d, most used first; reuse them, never copy)" % len(order), "",
         "- %s%s%s" % (", ".join(order[:KIT_NAMES]), " (+%d more)" % (len(order) - KIT_NAMES) if len(order) > KIT_NAMES else "",
                       "; the full rows of the first %d below, the rest `--level L2 kit:<Part>`" % len(full) if rest else "")]
    text = "\n".join(C.ascii_text(x) for x in o) + "\n"
    return text + "".join(card_kit(m, k).split("\n", 1)[1].replace("- file", "- %s: file" % k, 1) for k in full)


def fixtures_card(m, domains):
    """A round domain's test fixtures (reuse, never copy): its print tests (`<Domain>*Print*`) and the static helper
    classes of its tests (in its Tests/ folder, or in any Tests/ folder named `<Domain>*`)."""
    fw = m.tree.find(FW)
    if not domains or fw is None:
        return ""
    found = []
    for n in fw.files():
        if n.ext != ".cs" or "/Tests/" not in n.rel:
            continue
        stem = n.name[:-3]
        mine = [d for d in domains if stem.startswith(d) or n.rel.startswith("%s/%s/Tests/" % (FW, d))]
        if not mine:
            continue
        if stem.startswith(tuple(domains)) and "Print" in stem:
            found.append(n)
            continue
        text = C._read(m.repo.p(n.rel))
        if re.search(r"\bstatic\s+class\s+\w+", text) and not re.search(r"\[(Unity)?Test\b", text):
            found.append(n)
    if not found:
        return ""
    found.sort(key=lambda n: ("Print" not in n.name, n.name))
    o = ["# L2 test fixtures of %s: print harnesses and helpers (reuse them, never copy)" % ", ".join(domains), "",
         "- " + ", ".join("%s (%s)" % (n.name[:-3], n.rel[len(FW) + 1:].split("/")[0]) for n in found)]
    for n in found[:FIXTURE_CAP]:
        pub = [x[0] for x in n.members][:8]
        o.append("- %s (%s) -- %s%s" % (n.name, n.rel[len(FW) + 1:].rsplit("/", 1)[0], words(C.first_sentence(n.desc or "?", 200), 16).rstrip("."),
                                       "; members: " + ", ".join(dict.fromkeys(pub)) if pub else ""))
    return "\n".join(C.ascii_text(x) for x in o) + "\n"


def card_source(m, key):
    """The path a named owner's card is read from: a code folder, EditorIndex.json, the kit's code; None for no L2 card."""
    dim, _, rest = key.partition(":")
    if dim == "code":
        return rest
    if dim == "ed":
        return m.repo.index_rel()[0] or "EditorIndex.json"
    if key == "kit parts":
        return UI_ROOT
    if dim in ("data", "set"):
        return "data:" + rest
    return None


def card_prints(m, parts):
    """{"card:<key>": hash} of each owner card (not L0, L1, the kit card or rules): a renamed or moved node = a new hash."""
    return {"card:" + k: sha(v) for k, v in parts if card_source(m, k)}


FIXED = ("L0", "rules", "kit", "app-tab rules")  # cards never cut: the project, the rules, the kit card and its rules
CUT_FLOOR = 600  # a cut card keeps at least this many bytes: its head and first lines


def nbytes(text):
    return len(C.ascii_text(text).encode("ascii", "replace"))


def card_limit(key):
    return BUDGET["kit"] if key.startswith("kit parts") else BUDGET["L2"]


def cut_card(m, key, text, limit, filt=None):
    """A card cut to `limit` bytes, never silently: an Editor node to its groups first, then whole lines off its end
    with a line saying how many and where the full card is."""
    if nbytes(text) <= limit:
        return text
    if key.startswith("ed:") and not filt:
        text = card_editor(m, key[3:], None, top_only=True)
        if nbytes(text) <= limit:
            return text
    if key.startswith("kit parts"):  # a part keeps its file and what it is; its options and demo pages go first
        text = "\n".join(x for x in text.split("\n") if not x.startswith(("- options:", "- demo pages:"))) + "\n"
        if nbytes(text) <= limit:
            return text
    full = "`ctx.py --level L2 %s`" % key if ":" in key else "`ctx.py --level L2 kit:<Part>`" if "kit" in key else \
        "`ctx.py --level L2 code:<file>`"
    lines, keep = text.rstrip("\n").split("\n"), []
    for i, line in enumerate(lines):
        foot = "- (cut: %d more lines over this card's %d bytes; in full: %s)" % (len(lines) - i, limit, full)
        if nbytes("\n".join(keep + [line, foot])) > limit and i >= 3:  # a card keeps its head and first line
            return "\n".join(keep + [foot]) + "\n"
        keep.append(line)
    return text


CUT_ORDER = ("ed:", "data:", "set:", "code:", "test fixtures", "planned", "kit parts in Paths", "kit parts")


def cut_rank(key):
    """Which cards a pack over budget cuts first: the Editor nodes (they fold to their groups), the pack's own kit
    parts last."""
    return next((i for i, k in enumerate(CUT_ORDER) if key == k or (k.endswith(":") and key.startswith(k))), 0)


def fit_parts(m, parts, ids, budget, fixed_bytes):
    """Cuts each card over its own limit, then the biggest cut-able cards until the whole file fits `budget`
    (`fixed_bytes`: the head and the foot); returns the parts and {key: bytes before the cut}."""
    filt = lambda k: ids.get(k)
    cut, out = {}, []
    for k, v in parts:
        if k in FIXED or k.startswith("L1 "):
            out.append([k, v])
            continue
        w = cut_card(m, k, v, card_limit(k), filt(k))
        if w != v:
            cut[k] = nbytes(v)
        out.append([k, w])
    stuck = set()
    total = lambda: fixed_bytes + sum(nbytes(v) + 1 for _, v in out)
    while total() > budget:
        movable = [p for p in out if p[0] not in FIXED and not p[0].startswith("L1 ") and p[0] not in stuck
                   and nbytes(p[1]) > CUT_FLOOR]
        if not movable:
            break
        p = min(movable, key=lambda p: (cut_rank(p[0]), -nbytes(p[1])))
        before = nbytes(p[1])
        w = cut_card(m, p[0], p[1], max(CUT_FLOOR, before - (total() - budget)), filt(p[0]))  # only what is over
        if nbytes(w) >= before:
            stuck.add(p[0])
            continue
        cut.setdefault(p[0], nbytes(dict(parts)[p[0]]))
        p[1] = w
    return [tuple(p) for p in out], cut


def round_context(m, rid, out=None):
    repo = m.repo
    parts, ids, missing, used = round_parts(m, rid)
    fp = dict(fingerprint(repo, rid), **card_prints(m, parts))  # the prints of the cards in full, before any cut
    stem = os.path.splitext(os.path.basename(rid))[0]
    head = ["# Context: %s (generated: `python tools/ctx.py --round %s`; never edit by hand)" % (stem, stem),
            "<!-- ctx-fingerprint %s -->" % json.dumps(fp, sort_keys=True),
            "",
            "- The floor, not the ceiling: plan from these cards, and descend with `ctx.py --level L2 <id>` (or L1 of any "
            "domain) wherever the plan needs more. The plan lists the nodes it read and any owner missing here (= a question).",
            "- Sources: " + ("; ".join(used) or "none named with a section") + ".",
            "- Owners named: %d; names that resolve to nothing: %d%s." % (
                len(ids), len(missing), "".join("\n  - %s §%s %s `%s`" % x for x in missing))]
    budget = BUDGET["round"] + BUDGET["round_section"] * max(0, len([u for u in used if " S" in C.ascii_text(u)]) - 1)
    budget += nbytes(dict(parts).get("rules", ""))  # the rules block is always there: on top of the pack's budget
    head_bytes = nbytes("\n".join(head)) + sum(len(k) + 20 for k, _ in parts) + 160  # the head, the sizes line, the foot
    parts, cut = fit_parts(m, parts, ids, budget, head_bytes)
    sizes = ", ".join("%s %d%s" % (k.replace("TileStories/Assets/", ""), nbytes(v),
                                   " CUT from %d" % cut[k] if k in cut else "") for k, v in parts)
    body = "\n".join(head) + "\n- Bytes per card: " + sizes + "\n\n" + "\n".join(v for _, v in parts)
    body = C.ascii_text(body)
    total = len(body.encode("ascii", "replace"))
    over = total > budget
    body += "\n- Total %d bytes (budget %d: one section %d, each more %d, + the rules block)%s\n" % (
        total, budget, BUDGET["round"], BUDGET["round_section"],
        ": OVER even with every card cut, the pack names too much" if over else
        (": %d card(s) cut to fit, each says where its full card is" % len(cut) if cut else ""))
    dest = out or context_path(repo, rid)
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    with open(dest, "w", encoding="ascii", errors="replace", newline="\n") as f:
        f.write(body)
    report = "ctx --round %s: wrote %s (%d bytes of %d; %d owners; %d unresolved; %d card(s) cut)%s\n" % (
        stem, repo.rel(dest), total, budget, len(ids), len(missing), len(cut),
        ": OVER, the pack names too much: name fewer owners or narrow them (`ed:<n>/<group>`)" if over else "")
    return report, 1 if over else 0


def app_tab_rules(repo):
    path = repo.p(APP_TAB_MD)
    if not os.path.exists(path):
        return ""
    out, keep = [], False
    for line in C._read(path).split("\n"):
        if line.startswith("## ") or line.startswith("### "):
            if keep and (line.startswith("## ") or line.startswith("### ")):
                break
            keep = APP_TAB_RULES in line
        if keep:
            out.append(line)
    return "\n".join(out).strip() + "\n" if out else ""


def verify_round(repo, rid, model=None):
    """Exit 1 when context.md is missing, stale (the pack, a source section or an owner card changed since it was written)
    or names owners that resolve to nothing. `model()` builds the Model the owner cards are compared on."""
    dest = context_path(repo, rid)
    stem = os.path.splitext(os.path.basename(rid))[0]
    fix = "run `python tools/ctx.py --round %s`" % stem
    if not os.path.exists(dest):
        return "ctx --round %s --verify: no %s: %s\n" % (stem, repo.rel(dest), fix), 1
    mm = re.search(r"<!-- ctx-fingerprint (\{.*?\}) -->", C._read(dest))
    if not mm:
        return "ctx --round %s --verify: %s has no fingerprint: %s\n" % (stem, repo.rel(dest), fix), 1
    old, new = json.loads(mm.group(1)), fingerprint(repo, rid)
    _, _, _, paths = round_pack(repo, rid)
    globs = [g.strip().split(" ")[0] for g in paths.split(";") if g.strip()]
    own = lambda path: any(fnmatch.fnmatch(path, g) or fnmatch.fnmatch(path + "/", g) for g in globs)
    m, unresolved = (model() if model else None), []
    if m is not None:
        parts, _, unresolved, _ = round_parts(m, rid)
        new.update(card_prints(m, parts))
    stale = []
    for key in sorted(set(old) | set(new)):
        if key.startswith("card:"):
            if m is None or not any(k.startswith("card:") for k in old):
                continue  # a context.md written before owner cards had prints: its next rewrite adds them
            src = card_source(m, key[5:]) or ""
            if own(src):
                continue  # an owner card inside the round's own Paths: its own work
        else:
            doc = key.split("#")[0]
            if key != "pack" and (doc in GENERATED or own(doc)):
                continue  # the round's own work, or a generated file its own check guards
        if old.get(key) != new.get(key):
            stale.append(key)
    if stale:
        return "ctx --round %s --verify: context.md is stale (%s changed): %s\n" % (stem, ", ".join(stale), fix), 1
    if unresolved:
        names = "; ".join("%s §%s %s `%s`" % x for x in unresolved[:5])
        return ("ctx --round %s --verify: the pack names %d owner(s) that resolve to nothing (%s): fix the names in the "
                "pack's sections, or add the owner first\n" % (stem, len(unresolved), names)), 1
    return "ctx --round %s --verify: context.md is fresh\n" % stem, 0


# ----------------------------------------------------------------------------------------------------------------------
# --links
# ----------------------------------------------------------------------------------------------------------------------

def domain_docs(repo):
    docs = sorted(glob.glob(repo.p("proj_guides/domains") + "/*/_*.md"))
    return [repo.rel(d) for d in docs if not any(s in repo.rel(d) for s in DOC_SKIP)]


def strict_domains(repo):
    """Domains whose registry head says `# links: strict`: their docs' unresolved owner names are red, not warnings."""
    out = set()
    for f in glob.glob(repo.p(C.NOTES_DIR) + "/*.tsv"):
        if re.search(r"^# links: strict\b", C._read(f), re.M):
            out.add(os.path.splitext(os.path.basename(f))[0].lower())
    return out


def changed_since(repo, base):
    """Files under TileStories/Assets added or changed since `base` (committed, staged, in the working copy, untracked)."""
    def git(*args):
        r = subprocess.run(["git", "-c", "core.quotepath=off", *args], cwd=repo.root, capture_output=True, text=True,
                           encoding="utf-8", errors="replace")
        if r.returncode:
            raise LevelError("git %s: %s" % (" ".join(args), r.stderr.strip()[:200]))
        return [x for x in r.stdout.splitlines() if x.strip()]
    return sorted(set(git("diff", "--name-only", "--diff-filter=ACMR", base, "--", "TileStories/Assets")
                      + git("ls-files", "--others", "--exclude-standard", "--", "TileStories/Assets")))


HEADED = (".cs", ".uss", ".uxml")  # code files whose header line 1 is their line in the map


def header_line1(repo, n):
    """Line 1 of a code file's header comment, its comment markers stripped ("" when it has none)."""
    if not n.header or not n.header_line:
        return ""
    try:
        lines = C._read(repo.p(n.rel)).split("\n")
    except OSError:
        return ""
    for raw in lines[n.header_line - 1: n.header_line + 3]:
        st = C._strip_comment(raw.strip().replace("<!--", "").replace("-->", "")).strip(" -")
        if st:
            return st
    return ""


def registry_file(rel):
    """The registry file a path's row belongs in: tools/notes/<Domain>.tsv, Apps.tsv or _project.tsv."""
    bits = rel.split("/")
    if bits[:3] == ["TileStories", "Assets", "Framework"] and len(bits) > 3:
        return "%s/%s.tsv" % (C.NOTES_DIR, bits[3])
    return "%s/%s.tsv" % (C.NOTES_DIR, "Apps" if bits[:3] == ["TileStories", "Assets", "Apps"] else "_project")


def links(m, since=None, rid=None):
    repo, tree = m.repo, m.tree
    missing, loose, warn, planned = [], [], [], []
    collapsed = [c.rel for c in tree.root.children if c.collapsed]
    for n in tree.root.walk():
        if not n.is_dir or n is tree.root or any(n.rel == c or n.rel.startswith(c + "/") for c in collapsed):
            continue
        if n.src != "notes" and n.nfiles > 0:  # a folder described only by its shape or assembly still needs its row
            loose.append("folder without a registry row: %s (add it to %s)" % (n.rel, registry_file(n.rel)))
        if n.note and n.src == "notes":
            limit = C.word_limit(n.rel, True)
            if len(n.note.split()) > limit:
                loose.append("registry row over %d words (%d): %s %s" % (limit, len(n.note.split()), repo.note_where(n.rel), n.rel))
    for rel in repo.notes:
        if not (glob.glob(repo.p(rel)) if ("*" in rel or "?" in rel) else os.path.exists(repo.p(rel))):
            loose.append("registry row whose path is gone: %s %s" % (repo.note_where(rel), rel))
        elif rel.startswith(FW + "/") and os.path.isdir(repo.p(rel)):
            for num in re.findall(r"(?<![\w.])(\d+\.\d+(?:\.\d+)*)(?![\w.])", repo.notes[rel][0]):
                if num not in m.numbers:
                    loose.append("registry row names Editor %s, which does not exist: %s %s" % (num, repo.note_where(rel), rel))
    strict = strict_domains(repo)
    for doc in domain_docs(repo):
        dom = next((d.name for d in repo.domains if any(doc.endswith(g) for g in d.guide)), None)
        lines = C._read(repo.p(doc)).split("\n")
        for no, line in enumerate(lines, 1):
            dim, names = owner_names(line)
            for nm in names:
                look = nm.split("/", 1)[0] if dim == "ed" and re.match(r"\d", nm) else nm
                if look.startswith(PLANNED):
                    built = resolve(m, look[len(PLANNED):], dim, dom) not in (None, ("planned", look[len(PLANNED):]))
                    planned.append("%s:%d %s `%s`%s" % (doc, no, dim, look[len(PLANNED):],
                                                        " exists now: drop the `novo:`" if built else ""))
                elif resolve(m, look, dim, dom) is None:
                    item = "%s:%d %s `%s` names nothing on disk" % (doc, no, dim, nm)
                    (missing if dom and dom.lower() in strict else warn).append(item)
    if rid:
        missing += ["the round's pack names an owner that resolves to nothing: %s §%s %s `%s`" % x
                    for x in round_parts(m, rid)[2]]
    if since:
        for rel in changed_since(repo, since):
            n = tree.find(rel)
            if n is None or n.is_dir or n.ext not in HEADED:
                continue
            line1 = header_line1(repo, n)
            if not line1:
                missing.append("new or changed file without its header line: " + rel)
            elif len(line1.split()) > LEAF_WORDS:
                missing.append("header line 1 over %d words (%d): %s" % (LEAF_WORDS, len(line1.split()), rel))
    out = ["# ctx --links%s" % (" --since " + since if since else ""), ""]
    for title, items in (("Missing (an owner or a header that is not there)", missing),
                         ("Loose (a folder, row or number the registry does not match)", loose),
                         ("Warnings (not red: docs not yet strict)", warn),
                         ("Planned (named `novo:<name>`: not built yet, not red)", planned)):
        out.append("## %s (%d)" % (title, len(items)))
        out += ["- " + x for x in items]
        out.append("")
    code = 1 if missing or loose else 0
    out.append("Result: %s (%d missing, %d loose, %d warnings, %d planned)" % (
        "OK" if not code else "FAIL", len(missing), len(loose), len(warn), len(planned)))
    return C.ascii_text("\n".join(out)) + "\n", code


# ----------------------------------------------------------------------------------------------------------------------
# --level
# ----------------------------------------------------------------------------------------------------------------------

def level(m, args):
    if not args:
        raise LevelError("--level L0 | L1 <Domain> | L2 <id>")
    lv = args[0].upper()
    if lv == "L0":
        text, missing, budget = card_L0(m), [], BUDGET["L0"]
    elif lv == "L1":
        if len(args) < 2:
            raise LevelError("--level L1 <Domain>")
        text, missing = card_L1(m, args[1])
        budget = BUDGET["L1"]
    elif lv == "L2":
        if len(args) < 2:
            raise LevelError("--level L2 <id> (code:<path> ed:<number> kit:<Part> data:<family> set:<key>)")
        text, missing, budget = card_L2(m, args[1]), [], BUDGET["L2"]
    elif lv == "KIT":
        text, missing, budget = kit_card(m), [], BUDGET["kit"]
    else:
        raise LevelError("--level: L0, L1, L2 or kit")
    size = len(text.encode("utf-8"))
    over = size > budget
    foot = "- %d bytes (budget %d)%s%s\n" % (size, budget, ": OVER, split the node" if over else "",
                                             "; folders without a registry row: " + ", ".join(missing) if missing else "")
    return text + "\n" + foot, 1 if over or missing else 0
