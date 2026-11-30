#!/usr/bin/env python3
"""The LivingRoom data split: M1's reference implementation of Split / Assemble and of the canonical writer (_6.3_M1_Data_Kit).

Reads today's Apps/LivingRoom/config.json and writes the wall's authored tree (Data/: one file per Editor node, one file per place)
into an OUTPUT folder given as an argument. It never writes into Assets.

    python livingroom_split.py OUTPUT                 write OUTPUT/Data/..., OUTPUT/editor_state_seed.json, OUTPUT/SIZES.md
    python livingroom_split.py OUTPUT --check         also prove assemble(split(c)) == c (dropped defaults ignored, and restored),
                                                      that the split is idempotent, that OUTPUT matches it byte for byte, and that
                                                      every file validates against its schema (when --schemas-dir is given)
    python livingroom_split.py OUTPUT --fixtures      also write the v1 -> v2 migration fixture pairs into OUTPUT/_fixtures/
    python livingroom_split.py --schemas DIR          (re)generate the model-backed schemas (wall, markers, card, card-library,
                                                      terms, place, words) from the C# model into DIR

The model (field names, types, initializers = the defaults JsonUtility restores) is read from the C# sources, never copied here:
WallConfigData.cs, CardConfigData.cs, SelectFilterSearchSettings.cs, SynonymGroup.cs, and ElementOptions.cs for one constant.

Canonical form (the C# CanonicalJsonWriter must produce the same bytes; sample_output/ is its golden file):
- UTF-8 without BOM, LF, 2-space indent, one key or element per line, a trailing newline; non-ASCII written as is;
- the header first (format, version, then id for items), every other key sorted (ordinal);
- a field equal to its C# initializer (or its type's default) is dropped, recursively; list elements keep their position;
- a float field in the shortest decimal that parses back to the same float32, positional (never an exponent), ".0" when integral.
"""
import argparse
import json
import os
import re
import struct
import sys
from decimal import Decimal

HERE = os.path.dirname(os.path.abspath(__file__))
ASSETS = os.path.normpath(os.path.join(HERE, "..", "..", "TileStories", "Assets"))
CONFIG = os.path.join(ASSETS, "Apps", "LivingRoom", "config.json")
MODEL_FILES = [
    os.path.join(ASSETS, "Framework", "Runtime", "Core", "WallConfigData.cs"),
    os.path.join(ASSETS, "Framework", "Runtime", "Core", "CardConfigData.cs"),
    os.path.join(ASSETS, "Framework", "Runtime", "Core", "SelectFilterSearchSettings.cs"),
    os.path.join(ASSETS, "Framework", "Runtime", "POI", "SynonymGroup.cs"),
]
CONST_FILES = MODEL_FILES + [os.path.join(ASSETS, "Framework", "Runtime", "Blocks", "Elements", "ElementOptions.cs")]

FORMAT_VERSION = 1          # what the split writes: today's model shapes, regrouped (data documents v1)
AUDIENCES = ["expert", "fun"]  # 1.1 Profiles' options (Lab core/profile.js D.app.audiences); the v1 -> v2 step takes them as input

# ---------------------------------------------------------------------------------------------------------------------------------
# The file map: every WallConfigData path has exactly ONE home. (file, family, [(file key, model path)]). Paths are dotted.
# ---------------------------------------------------------------------------------------------------------------------------------
NODE_FILES = [
    ("wall.json", "wall", [
        ("wall_id", "wall_id"), ("wall_name", "wall_name"), ("immersal_map_id", "immersal_map_id"),
        ("languages", "card_settings.languages"),
        ("media_resources_path", "card_settings.media_resources_path"),
        ("default_media_library_resources_path", "card_settings.default_media_library_resources_path"),
    ]),
    ("markers.json", "markers", [(k, k) for k in [
        "marker_shape", "badge_shape", "marker_outline_mode", "outline_uniform_color_hex", "marker_use_badge", "badge_corner",
        "badge_size_ratio", "ring_size_ratio", "icon_color_hex", "icon_size_ratio", "label_gap_ratio", "label_font_size_ratio",
        "label_font_key", "label_font_library_resources_path", "contour_spin_deg_per_s", "marker_icon_library_resources_path",
        "category_styles", "badge_categories", "outline_levels", "hierarchy_levels", "effect_defaults", "lod_settings",
        "zoom_settings", "displacement_settings", "orientation_settings", "select_filter_search", "search_fields"]]),
    ("card.json", "card", [(k, "card_settings." + k) for k in
        ["enabled", "container", "navigation", "components", "sections", "locate", "default_mode"]]),
    ("card-library.json", "card-library", [("kinds", "card_settings.kinds"), ("block_templates", "card_settings.block_templates")]),
    ("terms.json", "terms", [("glossary", "card_settings.glossary"), ("synonym_groups", "synonym_groups")]),
    ("words/card.json", "words", [("strings", "card_settings.strings")]),
]
PLACES_PATH = "pois"                      # each element -> places/<id>.json (family "place"); the order -> wall.json place_order
PLACE_ORDER_KEY = "place_order"           # new key (data.md §3.5: order is data at the list's owner)
# The developer switches: Editor-only state (verdict_structure §2.3, EDITOR_INDEX §5.8), never in a wall's data
EDITOR_STATE = ["outline_preview", "demo_field", "displacement_demo", "search_demo", "effect_defaults.preview",
                "orientation_settings.edit_mode_preview_enabled", "card_settings.demo_card", "card_settings.preview_language"]
HEADER_KEYS = ["format", "version", "id"]

# The model's localized lists, by kind (Lab core/scope.js SCOPE_KINDS): words = Language x Audience ("en|fun"); lang = Language ("en")
CELL_KINDS = {
    ("BlockFieldValue", "text"): "words", ("BlockItemFieldValue", "text"): "words", ("GlossaryEntry", "definition"): "words",
    ("CardNavBarItem", "label"): "words",
    ("BlockFieldValue", "asset_by_language"): "lang", ("BlockItemFieldValue", "asset_by_language"): "lang",
    ("CategoryStyleEntry", "label_by_language"): "lang", ("CardStringEntry", "text"): "lang",
}

UNKNOWN = object()  # an initializer this parser cannot evaluate: the field is then never dropped (always safe)


# ---------------------------------------------------------------------------------------------------------------------------------
# 1 · The C# model
# ---------------------------------------------------------------------------------------------------------------------------------
def strip_comments(src):
    out, i, n = [], 0, len(src)
    while i < n:
        c = src[i]
        if c == '"':                                   # a string literal, kept whole
            j = i + 1
            while j < n and src[j] != '"':
                j += 2 if src[j] == "\\" else 1
            out.append(src[i:j + 1]); i = j + 1
        elif c == "'":
            j = i + 1
            while j < n and src[j] != "'":
                j += 2 if src[j] == "\\" else 1
            out.append(src[i:j + 1]); i = j + 1
        elif src.startswith("//", i):
            j = src.find("\n", i); i = n if j < 0 else j
        elif src.startswith("/*", i):
            j = src.find("*/", i + 2); i = n if j < 0 else j + 2
        else:
            out.append(c); i += 1
    return "".join(out)


def match_brace(src, i):
    """src[i] == '{' -> the index of its closing brace (strings skipped)."""
    depth, n = 0, len(src)
    while i < n:
        c = src[i]
        if c == '"':
            i += 1
            while i < n and src[i] != '"':
                i += 2 if src[i] == "\\" else 1
        elif c == "{":
            depth += 1
        elif c == "}":
            depth -= 1
            if depth == 0:
                return i
        i += 1
    raise ValueError("unbalanced braces")


def split_top(s, sep=","):
    parts, depth, cur, i = [], 0, [], 0
    while i < len(s):
        c = s[i]
        if c == '"':
            j = i + 1
            while j < len(s) and s[j] != '"':
                j += 2 if s[j] == "\\" else 1
            cur.append(s[i:j + 1]); i = j + 1; continue
        if c in "({[<":
            depth += 1
        elif c in ")}]>":
            depth -= 1
        if c == sep and depth == 0:
            parts.append("".join(cur)); cur = []
        else:
            cur.append(c)
        i += 1
    if "".join(cur).strip():
        parts.append("".join(cur))
    return [p.strip() for p in parts]


class Model:
    def __init__(self):
        self.classes = {}    # name -> {"fields": [(name, type, init_expr|None)], "statics": {name: expr}}
        self.consts = {}     # "Class.Name" and "Name@Class" -> value
        self._defaults = {}
        self.unresolved = []

    # -- parsing
    def load(self, class_files, const_files):
        for path in const_files:
            src = strip_comments(open(path, encoding="utf-8").read())
            for cname, body in self._class_bodies(src):
                for m in re.finditer(r'\bconst\s+(string|float|int|bool|double)\s+(\w+)\s*=\s*([^;]+);', body):
                    v = self._literal(m.group(3).strip())
                    if v is not UNKNOWN:
                        self.consts[cname + "." + m.group(2)] = v
        for path in class_files:
            src = strip_comments(open(path, encoding="utf-8").read())
            for cname, body in self._class_bodies(src):
                self.classes[cname] = self._members(body)

    def _class_bodies(self, src):
        for m in re.finditer(r'\b(?:class|struct)\s+(\w+)[^{;=()]*\{', src):
            start = m.end() - 1
            yield m.group(1), src[start + 1:match_brace(src, start)]

    def _members(self, body):
        fields, statics, buf, depth, i, n = [], {}, [], 0, 0, len(body)
        while i < n:
            c = body[i]
            if c == '"':
                j = i + 1
                while j < n and body[j] != '"':
                    j += 2 if body[j] == "\\" else 1
                buf.append(body[i:j + 1]); i = j + 1; continue
            if c == "{":
                text = "".join(buf)
                end = match_brace(body, i)
                if "=>" in text or ("=" in text and "(" not in text.split("=", 1)[0]):  # an initializer's or expression body's braces
                    buf.append(body[i:end + 1])
                else:                            # a method, constructor, property or nested class body: skipped
                    buf = []
                i = end + 1; continue
            if c == ";":
                self._statement("".join(buf).strip(), fields, statics)
                buf = []
            else:
                buf.append(c)
            i += 1
        return {"fields": fields, "statics": statics}

    def _statement(self, st, fields, statics):
        serialize_field = "[SerializeField]" in st
        st = re.sub(r'\[[^\[\]]*\]', " ", st).strip()
        st = re.sub(r'\s+', " ", st)
        if not st:
            return
        m = re.match(r'(?:public\s+)?static\s+[\w<>\[\], \.]+?\s+(\w+)\s*\(\s*\)\s*=>\s*(.+)$', st, re.S)
        if m:
            statics[m.group(1)] = m.group(2); return
        if "=>" in st or re.search(r'\b(static|const|readonly|override|abstract|event)\b', st):
            return
        if not (st.startswith("public ") or serialize_field):
            return
        st = re.sub(r'^(public|private|protected|internal)\s+', "", st)
        lhs = st.split("=", 1)[0]
        if "(" in lhs:
            return
        m = re.match(r'([\w\.]+(?:\s*<[^=]*?>)?(?:\[\])?)\s+(\w.*)$', st, re.S)
        if not m:
            return
        ftype = re.sub(r'\s+', "", m.group(1))
        for decl in split_top(m.group(2)):
            if "=" in decl:
                name, init = decl.split("=", 1)
                fields.append((name.strip(), ftype, init.strip()))
            else:
                fields.append((decl.strip(), ftype, None))

    # -- types
    @staticmethod
    def parse_type(t):
        m = re.match(r'(?:System\.Collections\.Generic\.)?List<(.+)>$', t)
        if m:
            return ("list", m.group(1))
        if t.endswith("[]"):
            return ("list", t[:-2])
        if t in ("int", "long", "short", "byte", "uint"):
            return ("int", None)
        if t in ("float", "double"):
            return ("float", None)
        if t == "bool":
            return ("bool", None)
        if t == "string":
            return ("string", None)
        if t in ("Vector3", "Vector2"):
            return ("vector", t)
        return ("class", t.split(".")[-1])

    def type_default(self, t):
        kind, arg = self.parse_type(t)
        if kind == "list":
            return []
        if kind == "int":
            return 0
        if kind == "float":
            return 0.0
        if kind == "bool":
            return False
        if kind == "string":
            return ""                    # JsonUtility writes a null string as ""
        if kind == "vector":
            return {k: 0.0 for k in ("x", "y", "z")[:3 if arg == "Vector3" else 2]}
        if arg in self.classes:
            return self.default_instance(arg)  # JsonUtility never stores null for a [Serializable] class
        return 0                         # an enum: JsonUtility writes its int

    def field_type(self, cls, name):
        for f, t, _ in self.classes.get(cls, {"fields": []})["fields"]:
            if f == name:
                return t
        return None

    def default_instance(self, cls):
        if cls in self._defaults:
            return self._defaults[cls]
        obj = {}
        self._defaults[cls] = obj        # (a cycle would see the partial object; the model has none)
        for name, t, init in self.classes[cls]["fields"]:
            v = self.type_default(t) if init is None else self.eval_init(init, t, cls)
            if v is UNKNOWN:
                self.unresolved.append(f"{cls}.{name} = {init}")
            obj[name] = v
        return obj

    # -- initializers
    def _literal(self, e):
        if re.fullmatch(r'-?\d+(\.\d+)?([eE][-+]?\d+)?[fFdDmM]?', e) or re.fullmatch(r'-?\.\d+[fF]?', e):
            s = e.rstrip("fFdDmM")
            return float(s) if ("." in s or "e" in s.lower() or e[-1] in "fFdDmM") else int(s)
        if re.fullmatch(r'"(?:[^"\\]|\\.)*"', e):
            return json.loads(e)
        if e in ("true", "false"):
            return e == "true"
        if e in ("string.Empty", "String.Empty"):
            return ""
        return UNKNOWN

    def eval_init(self, e, t, cls):
        e = e.strip()
        kind, arg = self.parse_type(t)
        v = self._literal(e)
        if v is not UNKNOWN:
            return float(v) if kind == "float" and isinstance(v, (int, float)) and not isinstance(v, bool) else v
        m = re.fullmatch(r'new\s*([\w\.<>\[\]]*)\s*\(\s*\)\s*(\{(.*)\})?', e, re.S) or \
            re.fullmatch(r'new\s+([\w\.<>]+)\s*(\{(.*)\})', e, re.S)
        if m:
            ntype = m.group(1) or t
            nkind, narg = self.parse_type(ntype)
            inner = (m.group(3) or "").strip()
            if nkind == "list":
                return [self.eval_init(x, narg, cls) for x in split_top(inner)] if inner else []
            if nkind == "class" and narg in self.classes:
                obj = json.loads(json.dumps(self.default_instance(narg)))
                for assign in split_top(inner):
                    k, ex = assign.split("=", 1)
                    obj[k.strip()] = self.eval_init(ex, self.field_type(narg, k.strip()) or "string", narg)
                return obj
            if nkind == "vector":
                return self.type_default(ntype)
            return UNKNOWN
        m = re.fullmatch(r'(\w+)\s*\(\s*\)', e)
        if m and m.group(1) in self.classes[cls]["statics"]:
            return self.eval_init(self.classes[cls]["statics"][m.group(1)], t, cls)
        if re.fullmatch(r'[\w\.]+', e):
            key = e if "." in e else cls + "." + e
            if key in self.consts:
                v = self.consts[key]
                return float(v) if kind == "float" and not isinstance(v, bool) else v
        return UNKNOWN


# ---------------------------------------------------------------------------------------------------------------------------------
# 2 · Typed walks: floats, defaults dropped, defaults restored
# ---------------------------------------------------------------------------------------------------------------------------------
def f32(x):
    """The shortest decimal that parses back to the same float32 (lossless for a C# float)."""
    x = float(x)
    if x == 0:
        return 0.0
    try:
        bits = struct.pack("<f", x)
    except OverflowError:
        return x
    target = struct.unpack("<f", bits)[0]
    for p in range(1, 10):
        s = "%.*g" % (p, target)
        if struct.unpack("<f", struct.pack("<f", float(s)))[0] == target:
            return float(s)
    return target


class Walker:
    def __init__(self, model):
        self.m = model
        self.unknown_keys = set()

    def norm(self, v, t):
        """Round every float-typed value to float32-shortest (in place of a copy)."""
        kind, arg = self.m.parse_type(t)
        if kind == "float" and isinstance(v, (int, float)) and not isinstance(v, bool):
            return f32(v)
        if kind == "vector" and isinstance(v, dict):
            return {k: f32(x) if isinstance(x, (int, float)) else x for k, x in v.items()}
        if kind == "list" and isinstance(v, list):
            return [self.norm(x, arg) for x in v]
        if kind == "class" and isinstance(v, dict) and arg in self.m.classes:
            out = {}
            for k, x in v.items():
                ft = self.m.field_type(arg, k)
                if ft is None:
                    self.unknown_keys.add(f"{arg}.{k}")
                    out[k] = x
                else:
                    out[k] = self.norm(x, ft)
            return out
        return v

    def drop(self, v, t, default):
        """v without the fields equal to their default (v already normalised). Returns (value, is_default)."""
        kind, arg = self.m.parse_type(t)
        if default is not UNKNOWN and v == self.norm(default, t):
            return v, True
        if kind == "class" and isinstance(v, dict) and arg in self.m.classes:
            out = {}
            for k, x in v.items():
                ft = self.m.field_type(arg, k)
                if ft is None:
                    out[k] = x; continue
                fd = default.get(k, UNKNOWN) if isinstance(default, dict) else self.m.default_instance(arg).get(k, UNKNOWN)
                nx, is_def = self.drop(x, ft, fd)
                if not is_def:
                    out[k] = nx
            return out, False
        if kind == "list" and isinstance(v, list):
            ek, ea = self.m.parse_type(arg)
            if ek == "class" and ea in self.m.classes:
                return [self.drop(x, arg, self.m.default_instance(ea))[0] for x in v], False
        return v, False

    def fill(self, v, t):
        """The inverse: every dropped field restored from its default (what JsonUtility does on read)."""
        kind, arg = self.m.parse_type(t)
        if kind == "class" and isinstance(v, dict) and arg in self.m.classes:
            out = {}
            for name, ft, _ in self.m.classes[arg]["fields"]:
                if name in v:
                    out[name] = self.fill(v[name], ft)
                else:
                    out[name] = self.norm(json.loads(json.dumps(self.m.default_instance(arg)[name])), ft)
            for k, x in v.items():
                if k not in out:
                    out[k] = x
            return out
        if kind == "list" and isinstance(v, list):
            return [self.fill(x, arg) for x in v]
        return v

    def cells(self, v, t, cell_kind, langs_order, audiences):
        """v1 -> v2 for one localized list: [{lang, value}] -> [{key, value}] (Lab core/scope.js cell keys)."""
        out = []
        for lang in langs_order + sorted({e.get("lang", "") for e in v} - set(langs_order)):
            for e in v:
                if e.get("lang") != lang or not e.get("value"):
                    continue
                if cell_kind == "words":
                    out += [{"key": f"{lang}|{a}", "value": e["value"]} for a in audiences]
                else:
                    out.append({"key": lang, "value": e["value"]})
        return out

    def to_v2(self, v, t, langs, audiences):
        kind, arg = self.m.parse_type(t)
        if kind == "class" and isinstance(v, dict) and arg in self.m.classes:
            out = {}
            for k, x in v.items():
                ft = self.m.field_type(arg, k)
                ck = CELL_KINDS.get((arg, k))
                if ck and isinstance(x, list):
                    out[k] = self.cells(x, ft, ck, langs, audiences)
                else:
                    out[k] = self.to_v2(x, ft, langs, audiences) if ft else x
            return out
        if kind == "list" and isinstance(v, list):
            return [self.to_v2(x, arg, langs, audiences) for x in v]
        return v


# ---------------------------------------------------------------------------------------------------------------------------------
# 3 · Paths, Split, Assemble
# ---------------------------------------------------------------------------------------------------------------------------------
def get_path(obj, path):
    for p in path.split("."):
        if not isinstance(obj, dict) or p not in obj:
            return UNKNOWN
        obj = obj[p]
    return obj


def set_path(obj, path, v):
    ps = path.split(".")
    for p in ps[:-1]:
        obj = obj.setdefault(p, {})
    obj[ps[-1]] = v


def del_path(obj, path):
    ps = path.split(".")
    for p in ps[:-1]:
        if p not in obj:
            return
        obj = obj[p]
    obj.pop(ps[-1], None)


def path_type(model, path, root="WallConfigData"):
    t = root
    for p in path.split("."):
        kind, arg = model.parse_type(t)
        t = model.field_type(arg, p)
        if t is None:
            raise KeyError(path)
    return t


def path_default(model, path, root="WallConfigData"):
    obj = model.default_instance(root)
    for p in path.split("."):
        obj = obj[p]
    return obj


def split(config, model, walker):
    """config (raw dict) -> ({relative file path: document dict}, editor_state_seed dict). Pure."""
    c = walker.norm(json.loads(json.dumps(config)), "WallConfigData")
    seed = {}
    for p in EDITOR_STATE:
        v = get_path(c, p)
        if v is UNKNOWN:
            continue
        nv, is_def = walker.drop(v, path_type(model, p), path_default(model, p))
        if not is_def:
            seed[p] = nv
        del_path(c, p)
    docs = {}
    for fname, family, keys in NODE_FILES:
        doc = {}
        for fkey, mpath in keys:
            v = get_path(c, mpath)
            if v is UNKNOWN:
                continue
            nv, is_def = walker.drop(v, path_type(model, mpath), path_default(model, mpath))
            if not is_def:
                doc[fkey] = nv
            del_path(c, mpath)
        if fname == "wall.json":
            doc[PLACE_ORDER_KEY] = [p["id"] for p in c.get(PLACES_PATH, [])]
        if doc:
            doc.update({"format": family, "version": FORMAT_VERSION})
            docs[fname] = doc
    for poi in c.pop(PLACES_PATH, []):
        pid = poi["id"]
        if not re.fullmatch(r"[a-z0-9][a-z0-9_]*", pid or ""):
            raise ValueError(f"place id {pid!r} is not a file-safe slug")
        body, _ = walker.drop(poi, "POIData", model.default_instance("POIData"))
        body.update({"format": "place", "version": FORMAT_VERSION, "id": pid})
        docs[f"places/{pid}.json"] = body
    # Every path of the model has one home: whatever is left must be empty containers
    leftovers = [k for k, v in flatten(c).items() if v not in ({}, [])]
    if leftovers:
        raise ValueError(f"keys with no home in the file map: {leftovers}")
    return docs, seed


def flatten(d, prefix=""):
    out = {}
    for k, v in d.items():
        if isinstance(v, dict) and v:
            out.update(flatten(v, prefix + k + "."))
        else:
            out[prefix + k] = v
    return out


def assemble(docs, seed=None):
    """{file: document} -> the config dict (defaults NOT restored: the reader restores them). Pure (the documents are copied)."""
    docs = json.loads(json.dumps(docs))
    c = {}
    for fname, family, keys in NODE_FILES:
        doc = docs.get(fname, {})
        for fkey, mpath in keys:
            if fkey in doc:
                set_path(c, mpath, doc[fkey])
    order = docs.get("wall.json", {}).get(PLACE_ORDER_KEY, [])
    places = {k[len("places/"):-len(".json")]: v for k, v in docs.items() if k.startswith("places/")}
    missing = [p for p in order if p not in places]
    orphans = [p for p in places if p not in order]
    if missing or orphans:
        raise ValueError(f"place_order mismatch: missing files {missing}, files not in the order {orphans}")
    c[PLACES_PATH] = [{k: v for k, v in places[p].items() if k not in ("format", "version")} for p in order]
    for p, v in (seed or {}).items():
        set_path(c, p, v)
    return c


# ---------------------------------------------------------------------------------------------------------------------------------
# 4 · The canonical writer
# ---------------------------------------------------------------------------------------------------------------------------------
def fmt_number(v):
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, int):
        return str(v)
    if v == 0:
        return "0.0"
    s = format(Decimal(repr(v)), "f")
    return s if "." in s else s + ".0"


def jstr(s):
    out = ['"']
    for ch in s:
        if ch == '"':
            out.append('\\"')
        elif ch == "\\":
            out.append("\\\\")
        elif ch == "\n":
            out.append("\\n")
        elif ch == "\r":
            out.append("\\r")
        elif ch == "\t":
            out.append("\\t")
        elif ord(ch) < 0x20:
            out.append("\\u%04x" % ord(ch))
        else:
            out.append(ch)
    out.append('"')
    return "".join(out)


def key_order(keys):
    head = [k for k in HEADER_KEYS if k in keys]
    return head + sorted(k for k in keys if k not in HEADER_KEYS)


def canon(v, ind=0):
    pad, pad1 = "  " * ind, "  " * (ind + 1)
    if isinstance(v, dict):
        if not v:
            return "{}"
        return "{\n" + ",\n".join(f"{pad1}{jstr(k)}: {canon(v[k], ind + 1)}" for k in key_order(v)) + "\n" + pad + "}"
    if isinstance(v, list):
        if not v:
            return "[]"
        return "[\n" + ",\n".join(pad1 + canon(x, ind + 1) for x in v) + "\n" + pad + "]"
    if isinstance(v, str):
        return jstr(v)
    if v is None:
        return "null"
    return fmt_number(v)


def canon_text(doc):
    return canon(doc) + "\n"


# ---------------------------------------------------------------------------------------------------------------------------------
# 5 · Schemas (model-backed families), and a small validator for the subset they use
# ---------------------------------------------------------------------------------------------------------------------------------
NODE_OF = {  # EditorIndex.json node of each file key (x-editor-node annotation)
    "wall_id": "3.1.1", "wall_name": "3.1.1", "immersal_map_id": "3.1.2", "languages": "8.1", "media_resources_path": "3.1.1",
    "default_media_library_resources_path": "3.1.1", "place_order": "3.3",
    "category_styles": "2.1", "hierarchy_levels": "2.2", "badge_categories": "2.4", "outline_levels": "2.4", "effect_defaults": "2.4",
    "lod_settings": "2.5", "zoom_settings": "2.5", "displacement_settings": "2.5", "orientation_settings": "2.5",
    "select_filter_search": "2.6", "search_fields": "2.6",
    "enabled": "4.1", "container": "4.1", "navigation": "4.2", "components": "4.6", "sections": "4.2", "locate": "4.6",
    "default_mode": "1.2", "kinds": "4.3", "block_templates": "4.5", "glossary": "8.2", "synonym_groups": "8.2", "strings": "4.6",
}
C = "common.schema.json#/$defs/"
_LIST = {"type": "array", "items": {"type": "object"}}
# The keys a v1 family gains when its block is built (draft shapes, _4.11 §3 / data.md §5): optional, never written by the split
NEW_KEYS = {
    "wall": {
        "name": ({"$ref": C + "T"}, "3.1.1", "_4.11 §3 Wall.name (supersedes wall_name in that block's migration)"),
        "plane": ({"type": "object", "properties": {"w": {"type": "number"}, "h": {"type": "number"},
                                                    "cm_per_unit": {"type": "number"}}, "additionalProperties": False},
                  "3.1.2", "_4.11 §3 Wall.plane"),
        "faces": (_LIST, "3.1.2", "_6.0 §1 the U's faces (M3)"),
        "picture": ({"$ref": C + "Id", "x-ref": "media"}, "3.1.1", "_4.11 §3 Wall.picture"),
        "tracking": ({"type": "object"}, "3.1.2", "data.md §5 tracking {immersal_map_ids, reference_photos, gps_unlock_m, qr}"),
        "standing_spots": (_LIST, "3.1.3", "data.md §5 (Lab D.wall.spots, standM, leashM, tooCloseM)"),
        "budget": ({"type": "object"}, "3.1.5", "data.md §5 (Lab D.wall.budget)"),
        "rights": ({"type": "object"}, "3.1.1", "data.md §5 rights {artwork_licence, scanning_permission}"),
        "theme": ({"type": "array", "items": {"$ref": C + "DesignCell"}}, "3.1.1", "EDITOR_INDEX §1.4 D.wall.theme.* (design cells, M2)"),
        "sections_count": ({"type": "integer", "minimum": 1}, "3.1", "_4.11 §3 Wall.sectionsN"),
        "zone_order": ({"type": "array", "items": {"$ref": C + "Id"}, "uniqueItems": True}, "3.2", "data.md §3.5"),
        "label_numbers": ({"type": "boolean"}, "2.3", "_4.11 §3 D.wall.labelNumbers"),
        "under_river": ({"type": "object"}, "3.1.5", "_4.11 §3 D.wall.underRiver"),
        "topic_rank": ({"type": "array", "items": {"type": "string"}}, "2.6", "_4.11 §3 D.wall.topicRank"),
        "captions": (_LIST, "3.1.5", "_4.11 §3 caption anchors {id, name, at, place, stand}"),
    },
    "place": {
        "regions": (_LIST, "3.3.2", "_4.11 §3 Place.shapes/regions {key, name, type, look, role, knots}"),
        "also": ({"type": "array", "items": {"type": "string"}, "maxItems": 2}, "3.3.1", "_4.11 §3 Place.also (categories <= 2)"),
        "built": ({"type": "array", "items": {"type": "string"}}, "3.3.1", "_4.11 §3 Place.built"),
        "lost_in": ({"type": "string"}, "3.3.1", "_4.11 §3 Place.lostIn"),
        "today": ({"type": "object", "properties": {"state": {"enum": ["standing", "altered", "gone", "ruin"]},
                                                     "at": {"$ref": C + "LatLon"}, "from": {"type": "string"},
                                                     "wikidata": {"type": "string"}, "name": {"$ref": C + "T"}},
                   "additionalProperties": False}, "3.3.1", "_4.11 §3 Place.today (the one home of the place's today spot)"),
        "facts": ({"type": "object"}, "3.3.1", "_4.11 §3 Place.facts {people[], styles[], functions[], motifs[]} -> terms"),
        "interests": ({"type": "array", "items": {"$ref": C + "Id"}}, "3.3.1", "_4.11 §3 Place.ints -> terms (kind interest)"),
        "links": (_LIST, "3.3.1", "_4.11 §3 Place.links {place, why: TA, state}"),
        "on_wall": ({"type": "array", "items": {"$ref": C + "EffectUse"}}, "3.3.5", "_4.11 §3 Place.world.onWall"),
        "buttons_on_tap": (_LIST, "3.3.3", "data.md §5 (on_tap.tap_layout)"),
        "soon": ({"type": "boolean"}, "3.3.1", "_4.11 §3 Place.soon"),
        "tags": ({"$ref": C + "ShownTags"}, "3.3.1", "EDITOR_INDEX §1.4 the tags (M2)"),
        "tour": ({"type": "object", "properties": {"source": {"enum": ["written", "from_card"]}, "steps": _LIST, "quiz": _LIST,
                                                    "guess": _LIST, "word": _LIST, "find": _LIST, "jokes": _LIST, "asks": _LIST},
                  "additionalProperties": False}, "3.3.7",
                 "data.md §5 the place's guide script (GuideTour; Lab D.tour.*): M1's one voiced tour step is its first user"),
        "learn_more": (_LIST, "3.3.6", "_4.11 §3 LearnMore {kind, title: T, url}"),
        "note": ({"type": "string", "x-author-only": True}, "3.3.1", "data.md §5 (author-only: dropped by the bake)"),
    },
}
MARKER_LOOK_KEYS = {"marker_shape", "badge_shape", "marker_outline_mode", "outline_uniform_color_hex", "marker_use_badge",
                    "badge_corner", "badge_size_ratio", "ring_size_ratio", "icon_color_hex", "icon_size_ratio", "contour_spin_deg_per_s",
                    "marker_icon_library_resources_path"}
LABEL_KEYS = {"label_gap_ratio", "label_font_size_ratio", "label_font_key", "label_font_library_resources_path"}


def schema_of_type(model, t, defs, owner=None, fname=None):
    kind, arg = model.parse_type(t)
    if owner and (owner, fname) in CELL_KINDS:
        return {"$ref": "common.schema.json#/$defs/" + ("Words" if CELL_KINDS[(owner, fname)] == "words" else "LangWords")}
    if kind == "list":
        return {"type": "array", "items": schema_of_type(model, arg, defs)}
    if kind == "int":
        return {"type": "integer"}
    if kind == "float":
        return {"type": "number"}
    if kind == "bool":
        return {"type": "boolean"}
    if kind == "string":
        return {"type": "string"}
    if kind == "vector":
        return {"$ref": "common.schema.json#/$defs/Vector3"}
    if arg in model.classes:
        if arg not in defs:
            defs[arg] = {}
            props = {}
            for name, ft, _ in model.classes[arg]["fields"]:
                s = schema_of_type(model, ft, defs, arg, name)
                d = model.default_instance(arg)[name]
                if d is not UNKNOWN and not isinstance(d, (dict, list)):
                    s = dict(s, default=d)
                props[name] = s
            defs[arg] = {"type": "object", "x-csharp": arg, "properties": props, "additionalProperties": False}
        return {"$ref": "#/$defs/" + arg}
    return {"type": "integer", "x-csharp-enum": arg}


def make_schemas(model):
    out = {}
    for fname, family, keys in NODE_FILES:
        defs, props = {}, {}
        for fkey, mpath in keys:
            parent = mpath.rsplit(".", 1)
            owner = path_type(model, parent[0]) if len(parent) == 2 else "WallConfigData"
            s = schema_of_type(model, path_type(model, mpath), defs, Model.parse_type(owner)[1], parent[-1])
            node = NODE_OF.get(fkey) or ("2.4" if fkey in MARKER_LOOK_KEYS else "2.3" if fkey in LABEL_KEYS else None)
            s = dict(s, **{"x-from": "WallConfigData." + mpath, "x-editor-node": node})
            props[fkey] = s
        if family == "wall":
            props[PLACE_ORDER_KEY] = {"type": "array", "items": {"$ref": "common.schema.json#/$defs/Id"}, "uniqueItems": True,
                                      "x-from": "new (data.md §3.5; _4.11 §3 Wall.pois order)", "x-editor-node": "3.3"}
        for k, (s, node, src) in NEW_KEYS.get(family, {}).items():
            props[k] = dict(s, **{"x-from": "new (" + src + ")", "x-editor-node": node, "x-status": "draft"})
        # the developer switches are never in a wall's data (verdict_structure §2.3): strip them from the generated classes
        for p in EDITOR_STATE:
            if "." in p:
                owner_t = path_type(model, p.rsplit(".", 1)[0])
                cls = Model.parse_type(owner_t)[1]
                if cls in defs:
                    defs[cls]["properties"].pop(p.rsplit(".", 1)[1], None)
        props = {"format": {"const": family}, "version": {"$ref": "common.schema.json#/$defs/Version"}, **props}
        out[family] = {
            "$schema": "https://json-schema.org/draft/2020-12/schema", "$id": f"{family}.schema.json",
            "title": f"Apps/<Wall>/Data/{fname}", "x-generated": "livingroom_split.py --schemas, from the C# model; do not edit by hand",
            "type": "object", "required": ["format", "version"], "properties": props, "additionalProperties": False, "$defs": defs}
    defs = {}
    schema_of_type(model, "POIData", defs)
    pd = defs["POIData"]
    pd["properties"] = {"format": {"const": "place"}, "version": {"$ref": "common.schema.json#/$defs/Version"},
                        "id": {"$ref": "common.schema.json#/$defs/Id", "x-equals-file-name": True},
                        **{k: dict(v, **{"x-from": "WallConfigData.pois[i]." + k}) for k, v in pd["properties"].items() if k != "id"},
                        **{k: dict(s, **{"x-from": "new (" + src + ")", "x-editor-node": node, "x-status": "draft"})
                           for k, (s, node, src) in NEW_KEYS["place"].items()}}
    pd["required"] = ["format", "version", "id"]
    out["place"] = {"$schema": "https://json-schema.org/draft/2020-12/schema", "$id": "place.schema.json",
                    "title": "Apps/<Wall>/Data/places/<id>.json (one place: identity, position, marker picks, its card)",
                    "x-generated": "livingroom_split.py --schemas, from the C# model; do not edit by hand",
                    "x-from": "WallConfigData.pois[i] (POIData)", "x-editor-node": "3.3",
                    "$ref": "#/$defs/POIData", "$defs": defs}
    return out


class MiniValidator:
    """JSON Schema subset: type, const, properties, additionalProperties false, required, items, $ref (local + common), oneOf,
    pattern, minimum, maximum, uniqueItems, enum. Enough for the generated schemas; the real validator is WallDataValidator."""

    def __init__(self, schema_dir):
        self.docs = {f: json.load(open(os.path.join(schema_dir, f), encoding="utf-8"))
                     for f in os.listdir(schema_dir) if f.endswith(".schema.json")}

    def resolve(self, ref, base):
        f, _, frag = ref.partition("#")
        doc = self.docs[f] if f else base
        node = doc
        for p in [x for x in frag.split("/") if x]:
            node = node[p]
        return node, doc

    def errors(self, v, s, base, path="$"):
        errs = []
        if "$ref" in s:
            t, b = self.resolve(s["$ref"], base)
            errs += self.errors(v, t, b, path)
        types = {"object": dict, "array": list, "string": str, "boolean": bool}
        if "type" in s:
            ok = (isinstance(v, types[s["type"]]) if s["type"] in types else
                  isinstance(v, int) and not isinstance(v, bool) if s["type"] == "integer" else
                  isinstance(v, (int, float)) and not isinstance(v, bool))
            if not ok:
                return errs + [f"{path}: expected {s['type']}"]
        if "const" in s and v != s["const"]:
            errs.append(f"{path}: expected {s['const']!r}")
        if "enum" in s and v not in s["enum"]:
            errs.append(f"{path}: {v!r} not in {s['enum']}")
        if "pattern" in s and isinstance(v, str) and not re.search(s["pattern"], v):
            errs.append(f"{path}: {v!r} does not match {s['pattern']}")
        if "minimum" in s and isinstance(v, (int, float)) and v < s["minimum"]:
            errs.append(f"{path}: below {s['minimum']}")
        if "maximum" in s and isinstance(v, (int, float)) and v > s["maximum"]:
            errs.append(f"{path}: above {s['maximum']}")
        if isinstance(v, dict):
            props = s.get("properties", {})
            for k in s.get("required", []):
                if k not in v:
                    errs.append(f"{path}: missing {k}")
            for k, x in v.items():
                if k in props:
                    errs += self.errors(x, props[k], base, f"{path}.{k}")
                elif s.get("additionalProperties") is False:
                    errs.append(f"{path}: unknown key {k}")
        if isinstance(v, list):
            if "items" in s:
                for i, x in enumerate(v):
                    errs += self.errors(x, s["items"], base, f"{path}[{i}]")
            if s.get("uniqueItems") and len({json.dumps(x, sort_keys=True) for x in v}) != len(v):
                errs.append(f"{path}: repeated items")
        if "oneOf" in s:
            n = sum(1 for o in s["oneOf"] if not self.errors(v, o, base, path))
            if n != 1:
                errs.append(f"{path}: matches {n} of oneOf")
        if "anyOf" in s and not any(not self.errors(v, o, base, path) for o in s["anyOf"]):
            errs.append(f"{path}: matches none of anyOf")
        return errs


# ---------------------------------------------------------------------------------------------------------------------------------
# 6 · The command
# ---------------------------------------------------------------------------------------------------------------------------------
def family_of(rel):
    if rel.startswith("places/"):
        return "place"
    for fname, family, _ in NODE_FILES:
        if fname == rel:
            return family
    return None


def write_tree(out_dir, texts, seed_text):
    for rel, text in texts.items():
        path = os.path.join(out_dir, "Data", *rel.split("/"))
        os.makedirs(os.path.dirname(path), exist_ok=True)
        with open(path, "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
    with open(os.path.join(out_dir, "editor_state_seed.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write(seed_text)


def read_tree(out_dir):
    root, texts = os.path.join(out_dir, "Data"), {}
    for d, _, files in os.walk(root):
        for f in files:
            p = os.path.join(d, f)
            texts[os.path.relpath(p, root).replace(os.sep, "/")] = open(p, encoding="utf-8", newline="").read()
    return texts


def sizes_md(config_bytes, compact_bytes, texts, seed_text, baked):
    total = sum(len(t.encode("utf-8")) for t in texts.values())
    lines = ["# The LivingRoom split: files and sizes", "",
             "Generated by `livingroom_split.py`. Bytes are UTF-8 on disk (LF).", "",
             "| | Bytes |", "|---|---:|",
             f"| Before: `Apps/LivingRoom/config.json` (JsonUtility, 4-space pretty, every default) | {config_bytes:,} |",
             f"| Before, compact (no indent) | {compact_bytes:,} |",
             f"| **After: `Data/` canonical ({len(texts)} files)** | **{total:,}** |",
             f"| `editor_state_seed.json` (developer switches -> Editor state; not wall data) | {len(seed_text.encode('utf-8')):,} |",
             f"| Runtime preview: one compact `index.json` with everything (the first bake) | {baked['all']:,} |",
             f"| Runtime preview: `index.json` with place heads only (cards moved to section files) | {baked['heads']:,} |",
             f"| Runtime preview: the cards alone (what `sections/<n>.json` would hold) | {baked['cards']:,} |",
             "", "| File | Bytes |", "|---|---:|"]
    for rel in sorted(texts, key=lambda r: (r.count("/"), r)):
        lines.append(f"| `Data/{rel}` | {len(texts[rel].encode('utf-8')):,} |")
    return "\n".join(lines) + "\n"


def compact(v):
    return json.dumps(v, ensure_ascii=False, separators=(",", ":"))


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("output", nargs="?", help="the OUTPUT folder (never inside Assets)")
    ap.add_argument("--config", default=CONFIG)
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--fixtures", action="store_true")
    ap.add_argument("--schemas", metavar="DIR", help="write the model-backed schemas into DIR")
    ap.add_argument("--schemas-dir", default=os.path.join(HERE, "schemas"), help="validate against the schemas in this folder")
    a = ap.parse_args()

    model = Model()
    model.load(MODEL_FILES, CONST_FILES)
    model.default_instance("WallConfigData")
    walker = Walker(model)

    if a.schemas:
        os.makedirs(a.schemas, exist_ok=True)
        for family, s in make_schemas(model).items():
            with open(os.path.join(a.schemas, f"{family}.schema.json"), "w", encoding="utf-8", newline="\n") as f:
                f.write(canon_text(s))
        print(f"schemas: {len(make_schemas(model))} written to {a.schemas}")
        if not a.output:
            return 0
    if not a.output:
        ap.error("OUTPUT is required")
    out_dir = os.path.abspath(a.output)
    if os.path.commonpath([out_dir, os.path.abspath(ASSETS)]) == os.path.abspath(ASSETS):
        ap.error("OUTPUT must not be inside Assets")

    raw_text = open(a.config, encoding="utf-8-sig").read()
    config = json.loads(raw_text)
    docs, seed = split(config, model, walker)
    texts = {rel: canon_text(d) for rel, d in docs.items()}
    seed_text = canon_text({"about": "the developer switches of the old config.json: M1's import writes them into EditorPrefs / "
                                     "SessionState once (EDITOR_INDEX §5.8); never wall data, never committed", **seed})

    full = walker.norm(json.loads(json.dumps(config)), "WallConfigData")
    for p in EDITOR_STATE:
        del_path(full, p)
    heads = json.loads(json.dumps(full))
    for poi in heads["pois"]:
        poi.pop("card", None)
    baked = {"all": len(compact(walker.drop(full, "WallConfigData", model.default_instance("WallConfigData"))[0]).encode()),
             "heads": len(compact(walker.drop(heads, "WallConfigData", model.default_instance("WallConfigData"))[0]).encode()),
             "cards": len(compact([walker.drop(p.get("card", {}), "POICardData", model.default_instance("POICardData"))[0]
                                   for p in full["pois"]]).encode())}

    write_tree(out_dir, texts, seed_text)
    with open(os.path.join(out_dir, "SIZES.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write(sizes_md(len(raw_text.encode("utf-8")), len(compact(config).encode()), texts, seed_text, baked))

    if a.fixtures:
        langs = docs["wall.json"].get("languages") or model.default_instance("CardSettings")["languages"]
        fx = os.path.join(out_dir, "_fixtures", "migrations")
        os.makedirs(fx, exist_ok=True)
        picks = [("places/lamp.json", "place", "POIData"), ("terms.json", "terms", None), ("markers.json", "markers", None),
                 ("card.json", "card", None)]
        for rel, family, cls in picks:
            if rel not in docs:
                continue
            v1 = docs[rel]
            if cls:
                v2 = walker.to_v2(v1, cls, langs, AUDIENCES)
            else:
                keys = next(k for f, _, k in NODE_FILES if f == rel)
                v2 = {k: (walker.to_v2(x, path_type(model, dict(keys)[k]), langs, AUDIENCES) if k in dict(keys) else x)
                      for k, x in v1.items()}
            v2["version"] = 2
            name = rel.replace("/", "_").replace(".json", "")
            for tag, d in (("v1", v1), ("v2", v2)):
                with open(os.path.join(fx, f"{name}_{tag}.json"), "w", encoding="utf-8", newline="\n") as f:
                    f.write(canon_text(d))
        print(f"fixtures: v1/v2 pairs written to {fx}")

    unknown = sorted(walker.unknown_keys)
    print(f"model: {len(model.classes)} classes, {len(model.consts)} constants; unresolved initializers: {model.unresolved or 'none'}")
    print(f"config keys not in the model: {unknown or 'none'}")
    print(f"split: {len(texts)} files, {sum(len(t.encode('utf-8')) for t in texts.values()):,} bytes "
          f"(config.json {len(raw_text.encode('utf-8')):,} bytes); editor state seed: {sorted(seed) or 'empty'}")

    if not a.check:
        return 0

    ok = True
    # (1) assemble(split(c)) == c with the dropped defaults ignored (both sides without defaults and without the Editor state)
    parsed = {rel: json.loads(t) for rel, t in texts.items()}
    back = assemble(parsed)
    ref = json.loads(json.dumps(full))
    lhs = walker.drop(walker.norm(back, "WallConfigData"), "WallConfigData", model.default_instance("WallConfigData"))[0]
    rhs = walker.drop(ref, "WallConfigData", model.default_instance("WallConfigData"))[0]
    r1 = lhs == rhs
    # (2) the stronger form: with the defaults restored (JsonUtility's read) and the Editor state seed merged back, the config is
    #     exactly today's (every float compared as the same float32)
    restored = walker.fill(assemble(parsed, seed), "WallConfigData")
    r2 = restored == full_with_state(config, walker)
    # (3) idempotent: split(assemble(split(c))) writes the same bytes
    docs2, seed2 = split(walker.fill(assemble(parsed, seed), "WallConfigData"), model, walker)
    r3 = {rel: canon_text(d) for rel, d in docs2.items()} == texts and seed2 == seed
    # (4) the tree on disk is byte-identical to the canonical text
    r4 = read_tree(out_dir) == texts
    print(f"check 1  assemble(split(c)) == c, dropped defaults ignored ......... {'PASS' if r1 else 'FAIL'}")
    print(f"check 2  defaults restored + Editor state merged == c (float32) ...... {'PASS' if r2 else 'FAIL'}")
    print(f"check 3  split is idempotent (same bytes) ............................ {'PASS' if r3 else 'FAIL'}")
    print(f"check 4  OUTPUT/Data is byte-identical to the canonical text ......... {'PASS' if r4 else 'FAIL'}")
    if not r2:
        diff_report(restored, full_with_state(config, walker))
    ok = r1 and r2 and r3 and r4
    if os.path.isdir(a.schemas_dir) and os.path.exists(os.path.join(a.schemas_dir, "common.schema.json")):
        v = MiniValidator(a.schemas_dir)
        bad = []
        for rel, d in parsed.items():
            fam = family_of(rel)
            sname = f"{fam}.schema.json"
            if sname not in v.docs:
                bad.append(f"{rel}: no schema {sname}"); continue
            errs = v.errors(d, v.docs[sname], v.docs[sname])
            if fam == "place" and d.get("id") != rel[len("places/"):-len(".json")]:
                errs.append("$.id: not the file name")
            bad += [f"{rel} {e}" for e in errs]
        if a.fixtures:
            fx = os.path.join(out_dir, "_fixtures", "migrations")
            for f in sorted(os.listdir(fx)):
                d = json.load(open(os.path.join(fx, f), encoding="utf-8"))
                sname = f"{d['format']}.schema.json"
                bad += [f"_fixtures/{f} {e}" for e in v.errors(d, v.docs[sname], v.docs[sname])]
        r5 = not bad
        ok = ok and r5
        print(f"check 5  every file validates against its schema ..................... {'PASS' if r5 else 'FAIL'}")
        for b in bad[:20]:
            print("   ", b)
    return 0 if ok else 1


def full_with_state(config, walker):
    return walker.norm(json.loads(json.dumps(config)), "WallConfigData")


def diff_report(a, b, path="$", limit=[20]):
    if limit[0] <= 0:
        return
    if isinstance(a, dict) and isinstance(b, dict):
        for k in sorted(set(a) | set(b)):
            if a.get(k, UNKNOWN) != b.get(k, UNKNOWN):
                diff_report(a.get(k), b.get(k), f"{path}.{k}", limit)
    elif isinstance(a, list) and isinstance(b, list) and len(a) == len(b):
        for i, (x, y) in enumerate(zip(a, b)):
            if x != y:
                diff_report(x, y, f"{path}[{i}]", limit)
    else:
        limit[0] -= 1
        print(f"    differs at {path}: {str(a)[:120]!s} != {str(b)[:120]!s}")


if __name__ == "__main__":
    sys.exit(main())
