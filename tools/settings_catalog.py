#!/usr/bin/env python3
"""Settings catalogue: writes proj_guides/domains/settings/keys.md from the code's setting keys, the one readable list of visitor choices.

python tools/settings_catalog.py           write keys.md
python tools/settings_catalog.py --check   exit 1 when keys.md is not what the code gives (settings_lint runs it)

Reads every `new SettingKey(...)` in the Framework's runtime code (each domain declares its keys in its Registrations: U-SET1), resolves
the const ids, and lists the keys by area: id, kind, options, default, scope, store, Editor node, reader. Never edited by hand.
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
FW = ROOT / "TileStories/Assets/Framework"
KEYS_MD = ROOT / "proj_guides/domains/settings/keys.md"
AREAS = {"Look": (1, "Look and reading"), "Guide": (2, "The guide"), "Wall": (3, "The wall"), "Sound": (4, "Sound and motion"),
         "Media": (5, "Media (remembered on their screen)"), "Visit": (6, "Your visit")}
PARAMS = ["id", "owner", "area", "kind", "default", "options", "optionsFrom", "range", "scope", "field", "oldKeys", "editorRow", "reader",
          "inSettings"]
CONST = re.compile(r'\b(\w+)\s*=\s*((?:"[^"]*"|\w+(?:\.\w+)*)(?:\s*\+\s*(?:"[^"]*"|\w+(?:\.\w+)*))*)\s*(?=[,;])')


def runtime_files():
    for p in sorted(FW.rglob("*.cs")):
        rel = p.relative_to(FW).as_posix()
        if "/Tests/" in rel or "/Editor/" in rel or rel.startswith(("TestKit/", "PoiEditor/")):
            continue
        yield p


def strip_comments(text):
    return re.sub(r"//[^\n]*", "", text)


def consts(texts):
    """[file's resolver]: each resolves a const name as C# does here: the file's own first, then Class.Name, then a unique name."""
    files, qualified, by_name = [], {}, {}
    for t in texts:
        own = {}
        for decl in re.finditer(r"const\s+string\s+([^;]+);", t):
            cls = re.findall(r"\bclass\s+(\w+)", t[:decl.start()])
            for m in CONST.finditer(decl.group(1) + ";"):
                own[m.group(1)] = m.group(2)
                if cls:
                    qualified[cls[-1] + "." + m.group(1)] = m.group(2)
                by_name.setdefault(m.group(1), []).append(m.group(2))
        files.append(own)

    def resolver(own):
        def val(name, depth=0):
            short = ".".join(name.split(".")[-2:])
            expr = own.get(name) if "." not in name else qualified.get(short)
            if expr is None and len(set(by_name.get(name.split(".")[-1], []))) == 1:
                expr = by_name[name.split(".")[-1]][0]
            if expr is None or depth > 8:
                return None
            out = ""
            for part in re.split(r"\s*\+\s*", expr):
                if part.startswith('"'):
                    out += part[1:-1]
                else:
                    v = val(part, depth + 1)
                    if v is None:
                        return None
                    out += v
            return out
        return val

    return [resolver(own) for own in files]


def split_args(s):
    out, depth, cur, quote = [], 0, "", False
    for ch in s:
        if ch == '"':
            quote = not quote
        if not quote and ch in "([{":
            depth += 1
        if not quote and ch in ")]}":
            depth -= 1
        if not quote and depth == 0 and ch == ",":
            out.append(cur.strip())
            cur = ""
            continue
        cur += ch
    if cur.strip():
        out.append(cur.strip())
    return out


def declarations(texts=None):
    """[{param: value}] of every setting key the code declares."""
    texts = texts if texts is not None else [strip_comments(p.read_text(encoding="utf-8-sig")) for p in runtime_files()]
    keys = []
    for t, val in zip(texts, consts(texts)):
        locals_ = {m.group(1): m.group(2) for m in re.finditer(r"const\s+SettingScope\s+(\w+)\s*=\s*([^;]+);", t)}
        for m in re.finditer(r"new\s+SettingKey\(", t):
            i, depth = m.end(), 1
            while depth and i < len(t):
                depth += {"(": 1, ")": -1}.get(t[i], 0)
                i += 1
            args = split_args(t[m.end():i - 1])
            k = {}
            for n, a in enumerate(args):
                name, value = (a.split(":", 1) if re.match(r"^@?\w+\s*:", a) else (PARAMS[n] if n < len(PARAMS) else "?", a))
                name, value = name.strip().lstrip("@"), value.strip()
                value = locals_.get(value, value)
                if value.startswith('"'):
                    value = value[1:-1]
                elif re.fullmatch(r"\w+(\.\w+)*", value) and not value.startswith(("Setting", "true", "false")):
                    value = val(value) if val(value) is not None else value
                k[name] = value
            keys.append(k)
    return keys


def enum_name(v):
    return v.split(".")[-1]


def scope_text(v):
    parts = [enum_name(p).lower() for p in re.split(r"\s*\|\s*", v or "SettingScope.Visitor")]
    return ", ".join(parts)


def store_text(k):
    scope = k.get("scope", "SettingScope.Visitor")
    if "Visitor" not in scope:
        return "— (author only)"
    return "P `ts.profile.%s`" % k["field"] if k.get("field") else "R"


def render(keys):
    o = ["# Setting keys (generated by `python tools/settings_catalog.py` from each domain's Registrations; never edit by hand)", "",
         "One row = one `SettingKey`. A reader asks `AppSettings.Service` by the id, never the store. **store**: P = the profile slice "
         "(`ts.profile.<field>`), R = the prefs slice (`ts.prefs.<id>`); both cleared by New visitor. **scope**: visitor = the visitor's "
         "pick over the author's default; wall = the author's default may differ per wall. In force: visitor ?? wall ?? app (Editor) ?? "
         "the default here. Old names are read once and removed.", ""]
    by_area = {}
    for k in keys:
        by_area.setdefault(enum_name(k.get("area", "?")), []).append(k)
    for area in sorted(by_area, key=lambda a: AREAS.get(a, (9, a))[0]):
        num, title = AREAS.get(area, (9, area))
        owners = sorted({k.get("owner", "?") for k in by_area[area]})
        o += ["## %d · %s · donos: %s" % (num, title, ", ".join(owners)), "",
              "| id | kind | options | default | scope | store | Editor | reader | old names | in Settings |", "|---|---|---|---|---|---|---|---|---|---|"]
        for k in sorted(by_area[area], key=lambda k: k["id"]):
            opts = k.get("options", "").replace("|", " · ") or k.get("optionsFrom", "") or (k.get("range", "") if k.get("range") else "")
            o.append("| %s | %s | %s | %s | %s | %s | %s | %s | %s | %s |" % (
                k["id"], enum_name(k.get("kind", "")).lower(), opts or "—", k.get("default", "") or "—", scope_text(k.get("scope")),
                store_text(k), k.get("editorRow", "") or "—", k.get("reader", "") or "—",
                k.get("oldKeys", "").replace("|", " · ") or "—", "no" if k.get("inSettings") == "false" else "yes"))
        o.append("")
    o.append("Count: %d keys (%d stored for the visitor, %d the author's only)." % (
        len(keys), sum("Visitor" in k.get("scope", "SettingScope.Visitor") for k in keys),
        sum("Visitor" not in k.get("scope", "SettingScope.Visitor") for k in keys)))
    return "\n".join(o) + "\n"


def main(argv):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    text = render(declarations())
    if "--check" in argv:
        now = KEYS_MD.read_text(encoding="utf-8") if KEYS_MD.is_file() else ""
        if now.replace("\r\n", "\n") != text:
            print("settings_catalog: keys.md is not what the code gives: run `python tools/settings_catalog.py`")
            return 1
        print("settings_catalog: keys.md fresh")
        return 0
    KEYS_MD.parent.mkdir(parents=True, exist_ok=True)
    KEYS_MD.write_text(text, encoding="utf-8", newline="\n")
    print("settings_catalog: wrote %s (%d keys)" % (KEYS_MD.relative_to(ROOT).as_posix(), text.count("\n| ") - text.count("\n|---")))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
