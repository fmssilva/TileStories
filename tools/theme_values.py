#!/usr/bin/env python3
"""Theme values check without Unity: the theme asset and its generated USS equal valores.md, cell by cell, in the 4 looks.

python tools/theme_values.py        exit 0 green, 1 red (one line per difference)

Mirrors ThemeValuesMatchTests (Services/Tests/EditMode) and SurfaceValues (Editor/Theme): the same rows, the same readings of a cell
(colour, length, number, shadow, line gradient, fade stops, pick). «—» = the look has none, not compared.
Extra, asset-only table (Nivel = `asset`): cells the Unity reader leaves alone; compared here the same way, in the look's set or else in the
asset's shared set (one value in 4 looks, KitTheme's; U-LIFE-KIT-1).
The asset is read by a tiny reader of the Unity YAML subset the theme uses (no PyYAML: stdlib only).
The USS is compared for a literal colour/length/number; a `var(...)` value is followed one hop.
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
VALORES = ROOT / "proj_guides/domains/app-tab/valores.md"
ASSET = ROOT / "TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset"
USS = ROOT / "TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss"
LOOKS = [("glass", "light"), ("glass", "dark"), ("balloons", "light"), ("balloons", "dark")]
NAMES = {"glass": "Premium", "balloons": "Playful"}
PICK_PREFIXES = ("--ts-el-", "--ts-cmp-")
BAR_PREFIXES = ("--ts-navbar-", "--ts-commands-", "--ts-topbar-")
BAR_NUMBERS = {"--ts-navbar-height", "--ts-navbar-chosen", "--ts-navbar-bump-half", "--ts-navbar-hi-rise", "--ts-navbar-hi-size"}
SUNK_WIDTH = {"--ts-surf-sunk-edge": "--ts-surf-sunk-edge-width", "--ts-surf-sunk-ring": "--ts-surf-sunk-ring-width",
              "--ts-surf-sunk-lip": "--ts-surf-sunk-lip-width", "--ts-surf-sunk-lip-out": "--ts-surf-sunk-lip-out-width"}

ROW = re.compile(r"^\|\s*`(--ts-[a-z0-9-]+)`\s*\|\s*([1-4]|asset)\s*\|([^|]*)\|(.*)\|\s*$")
TOP_FADE = re.compile(r"^\|\s*--ts-surf-top-fade-height\s*\u00b7\s*--ts-surf-top-blur-mask\s*\|\s*(\d+)\s*px;.*?m\u00e1scara\s*(\d+)\s*%")
DISC_MEASURE = re.compile(r"^\|\s*(--ts-(?:disc|navbar|commands|topbar)-[^|]*?)\s*\|\s*([^|;]*?)\s*(?:;[^|]*)?\|[^|]*\|\s*$")


# ---------- the asset: a tiny Unity YAML reader ----------
def _scalar(text):
    t = text.strip()
    if t.startswith("{"):
        out = {}
        for part in t[1:-1].split(","):
            if ":" in part:
                k, v = part.split(":", 1)
                out[k.strip()] = _scalar(v)
        return out
    if t == "[]":
        return []
    if t[:1] == "'" and t[-1:] == "'" and len(t) > 1:
        return t[1:-1].replace("''", "'")
    if t[:1] == '"' and t[-1:] == '"' and len(t) > 1:
        return t[1:-1]
    try:
        return float(t) if re.fullmatch(r"-?\d+(?:\.\d+)?(?:[eE][-+]?\d+)?", t) else t
    except ValueError:
        return t


def _quote_open(rest):
    """True when a quoted scalar starts here and does not close on this line."""
    if rest[:1] not in ("'", '"'):
        return False
    q, i = rest[0], 1
    while i < len(rest):
        if rest[i] == q:
            if q == "'" and rest[i + 1:i + 2] == "'":
                i += 2
                continue
            return False
        i += 1
    return True


def read_yaml(path):
    raw = path.read_text(encoding="utf-8").split("\n")
    lines = []  # [indent, text]
    i = 0
    while i < len(raw):
        s = raw[i].rstrip("\r")
        i += 1
        if not s.strip() or s.startswith(("%", "---")):
            continue
        text = s.lstrip(" ")
        indent = len(s) - len(text)
        m = re.match(r"([^:]+:) (.*)$", text)
        rest = m.group(2) if m else text if text.startswith("- ") else ""
        if text.startswith("- ") and ": " in text:
            rest = text.split(": ", 1)[1]
        while _quote_open(rest):
            text += " " + raw[i].strip()
            rest += " " + raw[i].strip()
            i += 1
        key_at = indent + (2 if text.startswith("- ") else 0)
        if rest and rest[:1] not in ("{", "[", "'", '"'):
            while i < len(raw) and raw[i].strip() and len(raw[i]) - len(raw[i].lstrip(" ")) > key_at:
                text += " " + raw[i].strip()
                i += 1
        lines.append([indent, text])
    pos = [0]

    def block(indent):
        text = lines[pos[0]][1]
        return listing(indent) if text.startswith("- ") or text == "-" else mapping(indent)

    def listing(indent):
        out = []
        while pos[0] < len(lines) and lines[pos[0]][0] == indent and lines[pos[0]][1].startswith("- "):
            rest = lines[pos[0]][1][2:]
            if rest.startswith("{") or not re.match(r"[A-Za-z_][\w-]*:(?: |$)", rest):
                out.append(_scalar(rest))
                pos[0] += 1
            else:
                lines[pos[0]] = [indent + 2, rest]
                out.append(mapping(indent + 2))
        return out

    def mapping(indent):
        out = {}
        while pos[0] < len(lines) and lines[pos[0]][0] == indent and not lines[pos[0]][1].startswith("- "):
            text = lines[pos[0]][1]
            m = re.match(r"([^:]+?):(?: (.*))?$", text)
            pos[0] += 1
            if not m:
                continue
            key, rest = m.group(1), (m.group(2) or "").strip()
            if rest:
                out[key] = _scalar(rest)
            elif pos[0] < len(lines) and (lines[pos[0]][0] > indent or (lines[pos[0]][0] == indent and lines[pos[0]][1].startswith("- "))):
                out[key] = block(lines[pos[0]][0])
            else:
                out[key] = ""
        return out

    doc = block(lines[0][0]) if lines else {}
    return doc.get("MonoBehaviour", doc)


# ---------- valores.md ----------
class Cell:
    def __init__(self, token, look, text, kind, where, level=""):
        self.token, self.look, self.text, self.kind, self.where, self.level = token, look, text, kind, where, level


def kind_of(v):
    if re.fullmatch(r"-?[\d.]+ -?[\d.]+(?:, -?[\d.]+ -?[\d.]+)*", v):
        return "fade"
    if "," in v and "px" in v:
        return "shadow"
    if v.startswith(("rgb", "#")):
        return "colour"
    if v.endswith("px"):
        return "length"
    return "number"


def split_top(s, by):
    parts, depth, cur = [], 0, ""
    for ch in s:
        if ch == "(":
            depth += 1
        elif ch == ")":
            depth -= 1
        if ch == by and depth == 0:
            if cur.strip():
                parts.append(cur.strip())
            cur = ""
        else:
            cur += ch
    if cur.strip():
        parts.append(cur.strip())
    return parts


def gradient_stops(text):
    stops = []
    for p in split_top(text[len("linear-gradient("):-1], ","):
        if p.endswith("deg"):
            continue
        sp = p.rfind(" ")
        if sp > 0 and p.endswith("%") and p.find(")") < sp:
            try:
                stops.append((p[:sp].strip(), float(p[sp + 1:-1]) / 100))
                continue
            except ValueError:
                pass
        stops.append((p, None))
    return stops


def num(s):
    return ("%.3f" % float(s)).rstrip("0").rstrip(".")


def read_valores(text):
    cells, lineno = [], 0
    for raw in text.split("\n"):
        lineno += 1
        line = raw.rstrip("\r")
        m = ROW.match(line)
        where = f"valores.md:{lineno}"
        if m:
            token, level, about = m.group(1), m.group(2), m.group(3)
            values = [v.strip().strip("`") for v in m.group(4).split("|")]
            if len(values) != 4:
                raise SystemExit(f"{where}: {token}: {len(values)} looks, not 4")
            for i, v in enumerate(values):
                if v == "\u2014":
                    continue
                look = LOOKS[i]
                if token.startswith(PICK_PREFIXES):
                    cells.append(Cell(token, look, v, "pick", where))
                elif v.startswith("linear-gradient("):
                    stops = gradient_stops(v)
                    cells.append(Cell(token + "-top", look, stops[0][0], "colour", where))
                    if len(stops) == 3:
                        cells.append(Cell(token + "-mid", look, stops[1][0], "colour", where))
                        cells.append(Cell(token + "-mid-at", look, num(stops[1][1] if stops[1][1] is not None else 0.5), "number", where))
                    cells.append(Cell(token + "-bottom", look, stops[-1][0], "colour", where))
                else:
                    cells.append(Cell(token, look, v, kind_of(v), where, level))
            each = lambda t, v, k: [cells.append(Cell(t, lk, v, k, where)) for lk in LOOKS]
            if token == "--ts-surf-sunk-shadow-blur":
                each("--ts-surf-sunk-shadow-spread", "-" + re.search(r"spread\s*[\u2212-]\s*([\d,]+)\s*px", about).group(1).replace(",", ".") + "px", "length")
            if token == "--ts-surf-gradient":
                each("--ts-surf-gradient-reach", num(float(re.search(r"0\s*\u2192\s*(\d+)\s*%", about).group(1)) / 100), "number")
            if token in SUNK_WIDTH:
                each(SUNK_WIDTH[token], re.search(r"\(?(-?\d+(?:,\d+)?)\s*px", about).group(1).replace(",", ".") + "px", "length")
        f = TOP_FADE.match(line)
        if f:
            a = lambda g: num(float(f.group(g)) / 100)
            for lk in LOOKS:
                cells.append(Cell("--ts-surf-top-fade-height", lk, f.group(1) + "px", "length", where))
                cells.append(Cell("--ts-surf-top-blur-mask", lk, a(2), "number", where))
        d = DISC_MEASURE.match(line)
        if d:
            names = [x.strip() for x in d.group(1).split("\u00b7")]
            vals = [x.strip().replace(",", ".") for x in d.group(2).replace("px", "").split("\u00b7")]
            if len(names) != len(vals):
                raise SystemExit(f"{where}: {d.group(1)}: {len(names)} names, {len(vals)} values")
            stem = names[0][:names[0].rfind("-")]
            for n, v in zip(names, vals):
                token = n if n.startswith("--") else stem + n
                if token.startswith(BAR_PREFIXES):
                    number = token in BAR_NUMBERS
                elif token.startswith("--ts-disc-"):
                    number = token.endswith("stroke")
                else:
                    continue
                for lk in LOOKS:
                    cells.append(Cell(token, lk, v if number else v + "px", "number" if number else "length", where))
    return glassed(cells)


GLASS_WORDS = ("glass", "solid", "inverse")


def other_mode(look):
    style, mode = look
    return style, "dark" if mode == "light" else "light"


def glassed(cells):
    """ONE GLASS: a face cell «glass» is --ts-surf-glass-tint at --ts-surf-glass-a in its look, «solid» the tint opaque, «inverse» the other
    mode's tint, opaque (the system notice's inverse tone: its face is that tint at the look's --ts-surf-glass-a, SurfaceRule.TryGlass;
    U-KIT-ONE-LOOK: the glass opacity is written only in its token)."""
    tint = {c.look: colour_of(c.text) for c in cells if c.token == "--ts-surf-glass-tint"}
    alpha = {c.look: float(c.text) for c in cells if c.token == "--ts-surf-glass-a"}
    for c in cells:
        if c.text in GLASS_WORDS:
            tinted = other_mode(c.look) if c.text == "inverse" else c.look
            if tinted not in tint or c.look not in alpha:
                raise SystemExit(f"{c.where}: {c.token}: «{c.text}» needs --ts-surf-glass-tint and --ts-surf-glass-a in that look")
            r, g, b, _ = tint[tinted]
            a = alpha[c.look] if c.text == "glass" else 1.0
            c.text, c.kind = f"rgba({r:g},{g:g},{b:g},{a:g})", "colour"
    return cells


# ---------- comparing ----------
def colour_of(text):
    t = text.strip()
    if t == "transparent":
        return (0, 0, 0, 0.0)
    if t.startswith("#"):
        h = t[1:]
        if len(h) in (3, 4):
            h = "".join(c * 2 for c in h)
        if len(h) not in (6, 8):
            return None
        a = int(h[6:8], 16) / 255 if len(h) == 8 else 1.0
        return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)
    m = re.match(r"rgba?\(([^)]*)\)", t)
    if not m:
        return None
    p = [x.strip() for x in m.group(1).split(",")]
    try:
        v = [float(x) for x in p]
    except ValueError:
        return None
    return (v[0], v[1], v[2], v[3] if len(v) > 3 else 1.0)


def same_colour(a, b):
    return a and b and all(abs(x - y) <= 0.6 for x, y in zip(a[:3], b[:3])) and abs(a[3] - b[3]) <= 0.006


def px_of(text):
    try:
        return float(text.replace("px", ""))
    except ValueError:
        return None


def close(a, b):
    return a is not None and b is not None and abs(a - b) <= 0.0006


def asset_colour(v):
    return (v["r"] * 255, v["g"] * 255, v["b"] * 255, v["a"])


def find(items, token):
    for t in items or []:
        if t.get("name") == token:
            return t
    return None


def shadow_layers(text):
    out = []
    for part in split_top(text, ","):
        words = re.findall(r"[^\s(]+(?:\([^)]*\))?|\S+", part)
        layer = {"inset": False, "n": [], "colour": None}
        if words and (words[-1].startswith(("#", "rgb")) or words[-1] == "transparent"):
            layer["colour"] = colour_of(words.pop())
        for w in words:
            if w == "inset":
                layer["inset"] = True
            else:
                layer["n"].append(px_of(w))
        out.append(layer)
    return out


def compare_cell(cell, tokens, shared):
    """An asset-level row may live once in the asset's shared set (one value in the 4 looks, read by KitTheme): its look's set first, then
    shared; a token in neither is still «asset missing». Other rows: the look's set only."""
    why = compare_asset(cell, tokens)
    if why == "asset missing" and cell.level == "asset":
        return compare_asset(cell, shared or {})
    return why


def compare_asset(cell, tokens):
    """Returns '' when equal, else a words difference."""
    kind, t = cell.kind, cell.text
    if kind == "pick":
        item = find(tokens.get("picks"), cell.token)
        has = item["value"] if item else "missing"
        return "" if has == t else f"asset {has}, valores {t}"
    if kind == "colour":
        item = find(tokens.get("colours"), cell.token)
        want = colour_of(t)
        if not item:
            return "asset missing"
        return "" if same_colour(asset_colour(item["value"]), want) else f"asset {fmt_colour(asset_colour(item['value']))}, valores {t}"
    if kind == "length":
        item = find(tokens.get("lengths"), cell.token)
        if not item:
            return "asset missing"
        return "" if close(item["value"]["value"], px_of(t)) else f"asset {item['value']['value']:g}px, valores {t}"
    if kind == "number":
        item = find(tokens.get("numbers"), cell.token)
        if not item:
            return "asset missing"
        return "" if close(item["value"], float(t)) else f"asset {item['value']:g}, valores {t}"
    if kind == "fade":
        item = find(tokens.get("fadeStops"), cell.token)
        if not item:
            return "asset missing"
        has = [(s["x"], s["y"]) for s in item["value"]["stops"]]
        want = [tuple(float(x) for x in p.split()) for p in t.split(",")]
        ok = len(has) == len(want) and all(close(a[0], b[0]) and close(a[1], b[1]) for a, b in zip(has, want))
        return "" if ok else f"asset {has}, valores {t}"
    if kind == "shadow":
        item = find(tokens.get("shadows"), cell.token)
        if not item:
            return "asset missing"
        layers = item["value"].get("layers") or []
        want = shadow_layers(t)
        if len(layers) != len(want):
            return f"asset {len(layers)} layers, valores {len(want)}"
        for a, b in zip(layers, want):
            xs = [a["x"], a["y"], a["blur"], a["spread"]][:int(a["lengths"])]
            if bool(a["inset"]) != b["inset"] or len(xs) != len(b["n"]) or not all(close(x, y) for x, y in zip(xs, b["n"])) \
               or not same_colour(asset_colour(a["colour"]), b["colour"]):
                return f"asset layer differs from valores {t}"
        return ""
    return f"no slot for {kind}"


def fmt_colour(c):
    return "rgba(%d,%d,%d,%.2f)" % (round(c[0]), round(c[1]), round(c[2]), c[3])


# ---------- the USS ----------
def read_uss():
    text = re.sub(r"/\*.*?\*/", "", USS.read_text(encoding="utf-8"), flags=re.S)
    blocks = []
    for n, m in enumerate(re.finditer(r"([^{}]+)\{([^}]*)\}", text)):
        sel = m.group(1).strip()
        classes = set(re.findall(r"\.([\w-]+)", sel))
        decls = dict(re.findall(r"(--[\w-]+)\s*:\s*([^;]+);", m.group(2)))
        blocks.append((classes, n, decls))
    return blocks


def uss_for(blocks, style, mode):
    have = {"ts-app", "ts-theme-default", f"ts-style-{style}", f"ts-mode-{mode}"}
    chosen = sorted((b for b in blocks if b[0] <= have and "ts-theme-default" in b[0]), key=lambda b: (len(b[0]), b[1]))
    merged = {}
    for _, _, decls in chosen:
        merged.update(decls)
    return merged


def resolve(vars_, value, depth=0):
    m = re.fullmatch(r"var\((--[\w-]+)\)", value.strip())
    if m and depth < 6 and m.group(1) in vars_:
        return resolve(vars_, vars_[m.group(1)], depth + 1)
    return value.strip()


def compare_uss(cell, vars_):
    if cell.kind not in ("colour", "length", "number") or cell.token not in vars_:
        return "" if cell.kind not in ("colour", "length", "number") else "uss missing"
    v = resolve(vars_, vars_[cell.token])
    if v.startswith("var("):
        return ""
    if cell.kind == "colour":
        has = colour_of(v)
        return "" if same_colour(has, colour_of(cell.text)) else f"uss {v}, valores {cell.text}"
    if cell.kind == "length":
        return "" if close(px_of(v), px_of(cell.text)) else f"uss {v}, valores {cell.text}"
    try:
        return "" if close(float(v), float(cell.text)) else f"uss {v}, valores {cell.text}"
    except ValueError:
        return f"uss {v}, valores {cell.text}"


def main():
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    cells = read_valores(VALORES.read_text(encoding="utf-8"))
    if len(cells) < 500:
        print(f"theme_values: only {len(cells)} cells read from valores.md (precondition)")
        return 1
    doc = read_yaml(ASSET)
    sets = {}
    for st in doc.get("styles", []):
        for md in st.get("modes", []):
            sets[(st["key"], md["key"])] = md["tokens"]
    blocks = read_uss()
    uss = {lk: uss_for(blocks, *lk) for lk in LOOKS}
    problems = []
    for c in cells:
        tokens = sets.get(c.look)
        if tokens is None:
            problems.append(f"{c.where}: no {c.look[0]}/{c.look[1]} set in the theme asset")
            continue
        label = f"{NAMES[c.look[0]]} {c.look[1]} {c.token}"
        why = compare_cell(c, tokens, doc.get("shared"))
        if why:
            problems.append(f"{c.where}: {label}: {why}")
        why = compare_uss(c, uss[c.look])
        if why:
            problems.append(f"{c.where}: {label}: {why} (generated USS)")
    for p in sorted(set(problems)):
        print(p)
    print(f"theme_values: {len(cells)} cells in 4 looks, {len(set(problems))} differences")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
