"""ontology.json part "code": the kit's code-side elements and sub-elements.  Read-only on Assets/.

Elements (id -> what):
  type:<Ts*>                      public Ts* class/struct/enum/interface under Ui/Components (partials merged)
    /enum:<Name>                  public nested enum (values listed)
    /const:<Name>                 public const string / static readonly string(s) (kind strings, class-name constants)
    /variant:<Name> | <Nested>.<Name>   public settable field/property of the type or of a public nested non-Ts type (Look, ItemLook ...)
    /part:<Name>                  public get-only property / readonly field of a UI type (a sub-element the type exposes)
  uss:<ts-block>                  BEM block class in the kit USS (Components/**/*.uss)
  uss:<ts-block>__<part>, uss:<ts-block>--<mod>, uss:<ts-block>__<part>--<mod>   sub-elements, parent = the block
  tok:--ts-<word>-*               token family = names in Theme.default.uss grouped by the first word after --ts- ("2nd dash-word");
                                  the 3rd-word groups are listed in `groups` (not separate elements)
  page:<Name>                     ComponentGalleryHarness.Page enum value (a demo page), builder = where it is built
Subdomain: kitlib.subdomain / kitlib.token_subdomain: keyword rules on the lower-cased name (bars, notices, buttons, controls, guide,
  surfaces in that order, first hit wins), then the default of the Components folder, then surfaces+tokens.
clients: count of whole-word / exact-class-token uses in .cs/.uss/.uxml under Assets/Framework and Assets/Apps, excluding any path with
  /Services/, /Tests/ or /Dev/ (the declaring files are in Services/, so a hit is always a real client).  null for pages / sub-elements
  that cannot be grepped by name.
"""
import collections, glob, os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitlib import *

# ---------------------------------------------------------------- C# parsing
def blank(text):
    """comments and string/char contents -> spaces (same offsets, newlines kept)"""
    out = list(text); i = 0; n = len(text)
    while i < n:
        c = text[i]
        if c == "/" and i + 1 < n and text[i + 1] == "/":
            while i < n and text[i] != "\n": out[i] = " "; i += 1
        elif c == "/" and i + 1 < n and text[i + 1] == "*":
            while i < n and not (text[i] == "*" and i + 1 < n and text[i + 1] == "/"):
                if text[i] != "\n": out[i] = " "
                i += 1
            for k in (i, i + 1):
                if k < n: out[k] = " "
            i += 2
        elif c in "\"'":
            verb = c == '"' and i > 0 and text[i - 1] in "@" or (c == '"' and i > 1 and text[i - 2:i] in ("$@", "@$"))
            j = i + 1
            while j < n:
                if verb:
                    if text[j] == '"' and j + 1 < n and text[j + 1] == '"': j += 2; continue
                    if text[j] == '"': break
                else:
                    if text[j] == "\\": j += 2; continue
                    if text[j] == c or text[j] == "\n": break
                j += 1
            for k in range(i + 1, min(j, n)):
                if text[k] != "\n": out[k] = " "
            i = j + 1
        else: i += 1
    return "".join(out)

def match_brace(t, i):
    d = 0
    while i < len(t):
        if t[i] == "{": d += 1
        elif t[i] == "}":
            d -= 1
            if d == 0: return i
        i += 1
    return len(t) - 1

def outer(s):                       # drop (...) and [...] groups
    o = ""; d = 0
    for c in s:
        if c in "([": d += 1
        elif c in ")]": d = max(0, d - 1)
        elif d == 0: o += c
    return o

TYPE_RX = re.compile(r"\b(class|struct|enum|interface)\s+(\w+)")
UI_PART_RX = re.compile(r"^(Ts\w+|VisualElement|Button|Label|TextElement|Image|ScrollView|Toggle|TextField|Slider|IconButton|Texture2D)\b")

class Scan:
    def __init__(self): self.types = {}; self.subs = []

    def type_el(self, name, kind, rel_, line, base):
        t = self.types.setdefault(name, {"name": name, "kind": kind, "decls": [], "base": base, "members": []})
        t["decls"].append((rel_, line))
        if base and not t["base"]: t["base"] = base
        return t

def scan_file(path, S):
    raw = open(path, encoding="utf-8-sig", errors="replace").read()
    t = blank(raw); rp = rel(path)
    line_of = lambda off: raw.count("\n", 0, off) + 1

    def body(i, owner, nested, enum_name=None):
        """parse statements of a block body starting after '{' at i; returns index after the matching '}'"""
        buf = ""; bstart = i; n = len(t)
        while i < n:
            c = t[i]
            if c == "}": return i + 1
            if c == ";":
                stmt(buf, None, bstart, owner, nested); buf = ""; i += 1; bstart = i; continue
            if c == "=" and i + 1 < n and t[i + 1] == ">":          # expression body: skip to ';' (braces inside kept)
                j = i; d = 0
                while j < n and not (t[j] == ";" and d == 0):
                    d += t[j] == "{"; d -= t[j] == "}"; j += 1
                stmt(buf + "=>", None, bstart, owner, nested); buf = ""; i = j + 1; bstart = i; continue
            if c == "{":
                j = match_brace(t, i); head = " ".join(buf.split()); o = outer(head)
                m = TYPE_RX.search(o)
                if m and not re.search(r"[=]", o.split(m.group(0))[0]):
                    kind, name = m.groups(); public = re.search(r"\bpublic\b", o.split(m.group(0))[0]) is not None
                    ts = name.startswith("Ts"); own = owner
                    off = bstart + (len(buf) - len(buf.lstrip()))
                    if public and (ts or owner):
                        base = re.search(r":\s*([\w\.<>, ]+)", o[o.find(name) + len(name):])
                        if ts:
                            S.type_el(name, kind, rp, line_of(bstart + len(buf) - len(buf.lstrip())), base.group(1).strip() if base else "")
                            own = name; npath = ""
                        else: npath = (nested + "." if nested else "") + name
                        if kind == "enum":
                            vals = [re.sub(r"\s*=.*", "", v).strip() for v in t[i + 1:j].split(",")]
                            vals = [v for v in vals if re.fullmatch(r"\w+", v)]
                            S.subs.append({"owner": own, "sub_kind": "enum", "name": name if not ts else name, "values": vals, "file": rp, "line": line_of(i), "ts_enum": ts})
                        elif kind != "interface":
                            body(i + 1, own, npath if not ts else "")
                    buf = ""; i = j + 1; bstart = i; continue
                if "=>" in o or re.search(r"(?<![=!<>])=(?![=>])", o):   # initializer: keep going to ';'
                    buf += t[i:j + 1]; i = j + 1; continue
                stmt(buf, t[i + 1:j], bstart, owner, nested); buf = ""; i = j + 1; bstart = i; continue
            buf += c; i += 1
        return i

    def stmt(buf, blk, off, owner, nested):
        if not owner: return
        h = " ".join(re.sub(r"\[[^\]]*\]", " ", buf).split())
        if not h.startswith("public") or "(" in outer(h).split("=")[0]: return      # methods, ctors, operators
        h = re.sub(r"^public\s+", "", h)
        mods = []
        while True:
            m = re.match(r"(static|readonly|const|virtual|override|abstract|sealed|new|volatile|unsafe)\s+", h)
            if not m: break
            mods.append(m.group(1)); h = h[m.end():]
        if h.startswith(("event ", "delegate ", "implicit ", "explicit ")): return
        line = line_of(off + (len(buf) - len(buf.lstrip())))
        lhs, _, rhs = h.partition("=")
        if mods and "const" in mods or (("readonly" in mods) and "static" in mods and re.match(r"string(\[\])?\s", lhs)):
            m = re.match(r"(string(?:\[\])?)\s+(\w+)", lhs)
            if not m: return
            if m.group(1).startswith("string"):
                # names of "public const string A = "x", B = "y";" : the rhs text is blanked, read it from raw
                S.subs.append({"owner": owner, "sub_kind": "const", "name": (nested + "." if nested else "") + m.group(2), "file": rp, "line": line,
                               "value": raw_value(off, buf, m.group(2))})
                for extra in re.findall(r",\s*(\w+)\s*=", h):
                    S.subs.append({"owner": owner, "sub_kind": "const", "name": (nested + "." if nested else "") + extra, "file": rp, "line": line,
                                   "value": raw_value(off, buf, extra)})
            return
        m = re.match(r"([\w<>\[\],\.\?]+(?:\s*<[^>]*>)?)\s+(\w+)$", lhs.strip()) if True else None
        if not m: return
        typ, name = m.groups(); nm = (nested + "." if nested else "") + name
        if "static" in mods and "readonly" not in mods and blk is None and "=>" in h: return
        if blk is not None:                                   # property with accessors
            b = blk
            has_set = re.search(r"(?<![\w])(?<!private )(?<!protected )(?<!internal )set\s*[;{]", b) or re.search(r"\binit\s*[;{]", b)
            if re.search(r"\b(private|protected|internal)\s+set", b) and not re.search(r"\bpublic\s+set", b): has_set = None
            kind = "variant" if has_set else ("part" if UI_PART_RX.match(typ) else None)
        elif h.rstrip().endswith("=>"): return
        else:                                                 # field
            kind = "part" if "readonly" in mods and UI_PART_RX.match(typ) else ("variant" if "readonly" not in mods else None)
        if kind and "static" in mods and kind == "variant" and blk is None and not nested and False: return
        if kind: S.subs.append({"owner": owner, "sub_kind": kind, "name": nm, "type": typ, "file": rp, "line": line})

    def raw_value(off, buf, name):
        seg = raw[off:off + len(buf) + 1]
        m = re.search(r"\b" + re.escape(name) + r"\s*=\s*(\"(?:[^\"\\]|\\.)*\"|\{[^}]*\}|[^,;]+)", seg)
        return " ".join(m.group(1).split()) if m else ""

    # top-level: namespaces are containers; anything else handled by body() with owner=None
    def top(i, end):
        buf = ""; bstart = i
        while i < end:
            c = t[i]
            if c == ";": buf = ""; i += 1; bstart = i; continue
            if c == "{":
                head = " ".join(buf.split())
                if re.match(r"namespace\b", head): top(i + 1, match_brace(t, i)); i = match_brace(t, i) + 1; buf = ""; bstart = i; continue
                # a type at file level: reuse body() on a synthetic wrapper
                j = match_brace(t, i); m = TYPE_RX.search(outer(head))
                if m:
                    kind, name = m.groups(); public = re.search(r"\bpublic\b", head.split(m.group(0))[0]) is not None
                    if public and name.startswith("Ts"):
                        S.type_el(name, kind, rp, line_of(bstart + len(buf) - len(buf.lstrip())), "")
                        if kind == "enum":
                            vals = [re.sub(r"\s*=.*", "", v).strip() for v in t[i + 1:j].split(",")]
                            S.types[name]["values"] = [v for v in vals if re.fullmatch(r"\w+", v)]
                        elif kind != "interface": body(i + 1, name, "")
                    elif public and kind != "enum":
                        pass
                buf = ""; i = j + 1; bstart = i; continue
            buf += c; i += 1
    # file-scoped namespace or plain: run top over whole text
    top(0, len(t))

# ---------------------------------------------------------------- repo grep (clients)
def client_corpus():
    files = []
    for base in ("Framework", "Apps"):
        for ext in ("cs", "uss", "uxml"):
            files += glob.glob(os.path.join(ASSETS, base, "**", "*." + ext), recursive=True)
    keep = []
    for f in sorted(files):
        p = f.replace("\\", "/")
        if "/Services/" in p or "/Tests/" in p or "/Dev/" in p: continue
        keep.append(f)
    word = collections.Counter(); cls = collections.Counter(); tok = collections.Counter()
    where = collections.defaultdict(collections.Counter)
    for f in keep:
        txt = open(f, encoding="utf-8-sig", errors="replace").read(); short = os.path.basename(f)
        for w in re.findall(r"\bTs[A-Za-z0-9_]+\b", txt): word[w] += 1; where[w][short] += 1
        for w in re.findall(r"(?<![\w-])ts-[A-Za-z0-9_-]+", txt): cls[w] += 1; where[w][short] += 1
        for w in re.findall(r"--ts-[A-Za-z0-9-]+", txt): tok[w] += 1
    return len(keep), word, cls, tok, where

# ---------------------------------------------------------------- USS
BEM_RX = re.compile(r"^(ts-[a-z0-9-]+?)(__[a-z0-9-]+?)?(--[a-z0-9-]+)?$")

def scan_uss(corpus_cls, where):
    els = {}
    for f in sorted(glob.glob(os.path.join(COMPONENTS, "**", "*.uss"), recursive=True)):
        raw = open(f, encoding="utf-8-sig", errors="replace").read()
        txt = re.sub(r"/\*.*?\*/", lambda m: re.sub(r"[^\n]", " ", m.group(0)), raw, flags=re.S)
        folder = os.path.relpath(f, COMPONENTS).replace("\\", "/").split("/")[0]
        for sm in re.finditer(r"([^{}]+)\{", txt):
            sel = sm.group(1)
            for cm in re.finditer(r"\.(ts-[A-Za-z0-9_-]+)", sel):
                c = cm.group(1); off = sm.start(1) + cm.start(1) - 0
                if c in els: continue
                els[c] = {"file": rel(f), "line": raw.count("\n", 0, sm.start(1) + cm.start()) + 1, "folder": folder if folder.endswith(".uss") is False else ""}
    out = []
    for c in sorted(els):
        e = els[c]; m = BEM_RX.match(c)
        if c.startswith("ts--") or not m: block, part, mod = "ts-(state)", None, c[3:] if c.startswith("ts--") else c
        else: block, part, mod = m.group(1), m.group(2), m.group(3)
        out.append((c, block, part, mod, e))
    return out

# ---------------------------------------------------------------- build
def main():
    nfiles, word, cls, tok, where = client_corpus()
    S = Scan()
    for f in sorted(glob.glob(os.path.join(COMPONENTS, "**", "*.cs"), recursive=True)):
        scan_file(f, S)
    elements = []
    def add(**kw): elements.append(kw)
    folder_of = lambda p: p.split("Components/")[1].split("/")[0] if "Components/" in p else None

    # types
    for name in sorted(S.types):
        t = S.types[name]
        prim = sorted(t["decls"], key=lambda d: (os.path.basename(d[0]) != name + ".cs", d))[0]
        folder = folder_of(prim[0]); tid = "type:" + name
        add(id=tid, kind="type", name=name, type_kind=t["kind"], file=prim[0], line=prim[1], files=[f"{a}:{b}" for a, b in sorted(t["decls"])],
            base=t["base"], subdomain=subdomain(name, folder), clients=word.get(name, 0), clients_in=[f for f, _ in where[name].most_common(3)], parent=None, level=1)
        if t["kind"] == "enum":
            elements[-1]["values"] = t.get("values", [])
        seen = set()
        for s in [s for s in S.subs if s["owner"] == name]:
            sid = f"{tid}/{s['sub_kind']}:{s['name']}"
            if sid in seen: continue
            seen.add(sid)
            e = dict(id=sid, kind="type-sub", sub_kind=s["sub_kind"], name=s["name"], file=s["file"], line=s["line"], subdomain=subdomain(name, folder),
                     clients=None, parent=tid, level=2)
            for k in ("values", "value", "type"):
                if k in s: e[k] = s[k]
            add(**e)
    # uss
    uss = scan_uss(cls, where); blocks = {}
    for c, block, part, mod, e in uss:
        folder = e["file"].split("Components/")[1].split("/")[0]
        if block not in blocks:
            bid = "uss:" + block
            own = next((x for x in uss if x[0] == block), None)
            f_, l_ = (own[4]["file"], own[4]["line"]) if own else (e["file"], e["line"])
            blocks[block] = bid
            add(id=bid, kind="uss", name=block, file=f_, line=l_, subdomain=subdomain(block, folder), clients=cls.get(block, 0),
                clients_in=[f for f, _ in where[block].most_common(3)], parent=None, level=1, implicit=own is None)
        if c == block: continue
        add(id="uss:" + c, kind="uss-sub", sub_kind="part" if part and not mod else ("modifier" if not part else "part-modifier"), name=c, part=part[2:] if part else None,
            modifier=mod[2:] if mod and mod.startswith("--") else (mod or None), file=e["file"], line=e["line"], subdomain=subdomain(block, folder), clients=cls.get(c, 0),
            clients_in=[f for f, _ in where[c].most_common(3)], parent=blocks[block], level=2)
    # tokens
    raw = open(THEME_USS, encoding="utf-8-sig").read(); fam = collections.OrderedDict()
    for i, ln in enumerate(raw.split("\n"), 1):
        m = re.match(r"\s*(--ts-[a-z0-9-]+)\s*:", ln)
        if not m: continue
        n = m.group(1); words = n[5:].split("-"); w = words[0]
        f = fam.setdefault(w, {"line": i, "names": collections.OrderedDict()}); f["names"].setdefault(n, i)
    for w in sorted(fam):
        f = fam[w]; names = list(f["names"]); groups = collections.Counter()
        for n in names:
            ws = n[5:].split("-"); groups["--ts-" + "-".join(ws[:2]) + ("-*" if len(ws) > 2 else "")] += 1
        n_cl = sum(c for k, c in tok.items() if k == "--ts-" + w or k.startswith("--ts-" + w + "-"))
        add(id=f"tok:--ts-{w}-*", kind="tok", name=f"--ts-{w}-*", file=rel(THEME_USS), line=f["line"], subdomain=token_subdomain(w), clients=n_cl,
            count=len(names), groups=dict(groups.most_common()), examples=names[:6], parent=None, level=1)
    # pages
    harness = open(os.path.join(GALLERY, "ComponentGalleryHarness.cs"), encoding="utf-8-sig").read()
    em = re.search(r"enum Page\s*\{(.*?)\}", harness, re.S)
    gal = {p: open(p, encoding="utf-8-sig").read() for p in sorted(glob.glob(os.path.join(GALLERY, "*.cs")))}
    hline = harness.count("\n", 0, em.start()) + 1
    for name in [x.strip() for x in em.group(1).split(",") if x.strip()]:
        builder = None
        for p, txt in gal.items():
            m = re.search(r"Page\." + name + r"\b\s*(?:=>|:)\s*([^,;\n]+)", txt)
            if m: builder = f"{os.path.basename(p)}: {' '.join(m.group(1).split())[:90]}"; break
        if builder is None:
            for p, txt in gal.items():
                for k, ln in enumerate(txt.split("\n"), 1):
                    if re.search(r"Page\." + name + r"\b", ln) and "enum Page" not in ln and "{ Page." not in ln:
                        builder = f"{os.path.basename(p)}:{k}: {' '.join(ln.split())[:90]}"; break
                if builder: break
        if builder is None and name == "Kit": builder = "ComponentGalleryPages.cs: default -> Kit()"
        add(id="page:" + name, kind="page", name=name, file=rel(os.path.join(GALLERY, "ComponentGalleryHarness.cs")), line=hline, builder=builder,
            subdomain=page_subdomain(name), clients=None, parent=None, level=1)
    ids = [e["id"] for e in elements]; assert len(ids) == len(set(ids)), [i for i, c in collections.Counter(ids).items() if c > 1]
    sids = collections.Counter(safe_id(i) for i in ids); assert max(sids.values()) == 1, [i for i, c in sids.items() if c > 1]
    save_part("code", {"note": "see header of ontology_code.py", "client_files_scanned": nfiles, "elements": elements})
    cnt = collections.Counter((e["subdomain"], e["level"]) for e in elements)
    print("code elements:", len(elements), "clients corpus files:", nfiles)
    for sd in SUBDOMAINS: print(f"  {sd:36s} elements {cnt[(sd, 1)]:4d}  sub-elements {cnt[(sd, 2)]:4d}")
    print("  by kind:", dict(collections.Counter(e["kind"] for e in elements)))
    print("  0-client top-level types/uss:", sum(1 for e in elements if e["kind"] in ("type", "uss") and e["clients"] == 0))

PAGE_RULES = [(S_BARS, r"nav|bars|subrow|commands|timeline|pagebar|v12(cardbar|homebar|subrow)"),
              (S_NOTE, r"media|alerts|downloads|states|marks|pagemarks|v12parts|explore"),
              (S_CTRL, r"controls|fields|lists|choose|hello$|cards|settings|consent|guardian|assent|camera|start|tpl"),
              (S_GUIDE, r"talk|overlays|recorder|read|guide|ontap|v11|avatar|effects"),
              (S_SURF, r"kit|globals|sheet|v8|world|gallery|item")]
def page_subdomain(name):
    n = name.lower()
    for sd, rx in PAGE_RULES:
        if re.search(rx, n): return sd
    return S_SURF

if __name__ == "__main__": main()
