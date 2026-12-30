"""Prototype for U-CTX-LEVELS (proposal only): prints level cards from disk, to measure bytes.
Usage: python levels_proto.py <repo> <out_dir>"""
import json, os, re, sys

REPO, OUT = sys.argv[1], sys.argv[2]
sys.path.insert(0, os.path.join(REPO, "tools"))
import ctx  # reuse its C# header parser

FW = "TileStories/Assets/Framework"
NOTES = {}
for ln in open(os.path.join(REPO, "tools/notes.tsv"), encoding="utf-8"):
    if "\t" in ln:
        p, t = ln.rstrip("\n").split("\t", 1)
        NOTES[p.rstrip("/")] = t


def words(s, n=12):
    s = re.sub(r"\s+", " ", (s or "").strip())
    w = s.split(" ")
    return " ".join(w[:n]) + ("..." if len(w) > n else "")


def cs_line(path):
    try:
        txt = open(os.path.join(REPO, path), encoding="utf-8-sig").read()
    except OSError:
        return ""
    block = ctx.parse_cs(txt, os.path.basename(path)[:-3])[0]
    return words(ctx.first_sentence(block or "", 200), 14)


def count_cs(d):
    n = 0
    for _, _, fs in os.walk(os.path.join(REPO, d)):
        n += sum(f.endswith(".cs") for f in fs)
    return n


EI = json.load(open(os.path.join(REPO, FW, "PoiEditor/EditorIndex.json"), encoding="utf-8"))


def walk(n):
    yield n
    for k in ("nodes", "rows"):
        for c in n.get(k) or []:
            if isinstance(c, dict):
                yield from walk(c)


def node(num):
    for t in EI["tabs"]:
        for n in walk(t):
            if n.get("number") == num:
                return n


def families():
    out = []
    rx = re.compile(r'new WallDocumentFamily<(\w+)>\("([^"]+)",\s*"([^"]+)",\s*\d+,\s*(\w+|"[^"]+"),\s*WallDocumentScope\.(\w+)')
    for root, _, fs in os.walk(os.path.join(REPO, FW)):
        if "Tests" in root:
            continue
        for f in fs:
            if f.endswith("Registrations.cs"):
                txt = open(os.path.join(root, f), encoding="utf-8-sig").read()
                dom = f[: -len("Registrations.cs")]
                for m in rx.finditer(txt):
                    owner = m.group(4).strip('"')
                    out.append((m.group(2), m.group(3), m.group(1), dom if owner == "Owner" else owner, m.group(5)))
    fm = open(os.path.join(REPO, FW, "Wall/Runtime/WallData/WallDataFileMap.cs"), encoding="utf-8").read()
    for m in re.finditer(r'new WallDataNodeFile\((\w+|"[^"]+"),\s*"([^"]+)"', fm):
        f = m.group(1).strip('"')
        out.append((m.group(2), "wall.json" if f == "WallFile" else f, "WallConfigData node", "Wall", "Wall"))
    out.append(("place", "places/<id>.json", "WallConfigData place item", "Wall", "Wall"))
    return sorted(set(out))


def card_L0():
    o = ["# L0 project card (always; 5 dimensions, one line a node; descend with `--level <id>`)", ""]
    o.append("## code `Assets/Framework/<Domain>` (asm level · .cs files · purpose)")
    lv = {}
    for name, path, level in []:
        pass
    for d in sorted(os.listdir(os.path.join(REPO, FW))):
        p = f"{FW}/{d}"
        if os.path.isdir(os.path.join(REPO, p)):
            o.append(f"- {d} ({count_cs(p)}) {words(NOTES.get(p, '?'), 10)}")
    o.append("- Apps/LivingRoom: the only real wall · Apps/Panorama: kept scaffold")
    o.append("")
    o.append("## editor tabs (`ed:<n>`)")
    for t in EI["tabs"]:
        o.append(f"- {t['number']} {t['name']}: {words(t.get('line', ''), 9)}")
    o.append("")
    o.append("## design: kit levels (`kit:<Part>`; kit.md)")
    o.append("- L5 skeletons 2 · L4 components 45 · L3 elements 17 · L2 lines/type 10 · L1 surfaces 15; only L1-L2 hold look values; a page picks parts")
    o.append("")
    o.append("## data families (`data:<family>`; one JSON per document, `Apps/<Wall>/Data/`)")
    fams = families()
    o.append("- " + " · ".join(f"{fid}={path} [{own}]" for fid, path, _, own, _ in fams))
    o.append("")
    o.append("## settings groups (`set:<key>`; owner; registry after U-SETTINGS, today `settings_ontology.md`)")
    for ln in open(os.path.join(REPO, "proj_guides/domains/settings/settings_ontology.md"), encoding="utf-8"):
        m = re.match(r"## (\d+) · (.*)", ln)
        if m:
            o.append(f"- {m.group(1)} {words(m.group(2), 10)}")
    return "\n".join(o) + "\n"


def card_L1_media():
    o = ["# L1 domain card: Media (asm L7 -> WallTime, Wall, Data, Services, Services.Ui, LookKit)", ""]
    o.append("## code folders (.cs files · purpose)")
    base = f"{FW}/Media"
    for sub in ["Runtime", "Editor", "Tests/EditMode", "Tests/PlayMode", "Dev"]:
        p = f"{base}/{sub}"
        if sub == "Runtime":
            for s2 in sorted(os.listdir(os.path.join(REPO, p))):
                q = f"{p}/{s2}"
                if os.path.isdir(os.path.join(REPO, q)):
                    o.append(f"- Runtime/{s2}/ ({count_cs(q)}) {words(NOTES.get(q, '?'), 10)}")
        else:
            o.append(f"- {sub}/ ({count_cs(p)}) {words(NOTES.get(p, ''), 8)}")
    o.append("")
    o.append("## editor nodes owned (`ed:`)")
    for t in EI["tabs"]:
        for n in walk(t):
            if n.get("number") and n.get("owner") == "media":
                rows = sum(1 for r in walk(n) if r.get("kind") == "row")
                o.append(f"- {n['number']} {n['name']} ({rows} rows): {words(n.get('sub', ''), 10)}")
    o.append("")
    o.append("## data families owned")
    for fid, path, typ, own, scope in families():
        if own == "Media":
            o.append(f"- {fid} = {path} ({typ}, {scope})")
    o.append("- reads: place = places/<id>.json > media (PlaceMediaSet); records: media/<id>.json (MediaRecord)")
    o.append("")
    o.append("## settings it reads (ontology §5, owner Media): visitor.view.* (planned, U-SETTINGS)")
    o.append("")
    o.append("## kit parts used (from code: `new Ts*` / `: Ts*` in Media)")
    used = set()
    for root, _, fs in os.walk(os.path.join(REPO, base, "Runtime")):
        for f in fs:
            if f.endswith(".cs"):
                used |= set(re.findall(r"\b(Ts[A-Z]\w+|PageView)\b", open(os.path.join(root, f), encoding="utf-8-sig").read()))
    kit = open(os.path.join(REPO, "proj_guides/domains/app-tab/kit.md"), encoding="utf-8").read()
    used = sorted(u for u in used if f"| {u} |" in kit or f"| {u}* |" in kit)
    o.append("- " + ", ".join(used))
    return "\n".join(o) + "\n"


def card_L2_page():
    p = f"{FW}/Media/Runtime/Page"
    o = [f"# L2 code: Media/Runtime/Page/ -- {words(NOTES.get(p, ''), 14)}", ""]
    for f in sorted(os.listdir(os.path.join(REPO, p))):
        if f.endswith(".cs"):
            o.append(f"- {f} -- {cs_line(p + '/' + f)}")
        elif os.path.isdir(os.path.join(REPO, p, f)):
            o.append(f"- {f}/ ({count_cs(p + '/' + f)}) {words(NOTES.get(p + '/' + f, ''), 10)}")
    return "\n".join(o) + "\n"


def card_L2_rules(names):
    o = ["# L2 code: Media/Runtime/Rules/ (the round's rules; the rest via `--level`)", ""]
    for n in names:
        o.append(f"- {n}.cs -- {cs_line(f'{FW}/Media/Runtime/Rules/{n}.cs')}")
    return "\n".join(o) + "\n"


def card_L2_editor(num, group=None):
    n = node(num)
    o = [f"# L2 editor: {num} {n['name']} [{n.get('status')}] -- {words(n.get('sub', ''), 12)}", f"unity: {words(n.get('unity', ''), 16)}", ""]
    for r in walk(n):
        if r is n or r.get("kind") not in ("row", "list", "group"):
            continue
        if group and group not in r.get("name", "") and group not in r.get("id", ""):
            continue
        data = r.get("data", "")
        o.append(f"- {r['name']} [{r.get('kind')}, {r.get('status')}] data `{data}` -- {words(r.get('help', ''), 12)}")
    return "\n".join(o) + "\n"


def card_L2_kit(parts):
    kit = open(os.path.join(REPO, "proj_guides/domains/app-tab/kit.md"), encoding="utf-8").read().split("\n")
    o = ["# L2 design: the round's kit parts (kit.md rows)", ""]
    for p in parts:
        for ln in kit:
            if ln.startswith(f"| {p} |") or ln.startswith(f"| {p}* |"):
                c = [x.strip() for x in ln.strip("|").split("|")]
                o.append(f"- {c[0]} `{c[2]}` -- {words(c[3], 16)} options: {words(c[4], 10)} · demo: {c[5]}")
    return "\n".join(o) + "\n"


def kit_card():
    kit = open(os.path.join(REPO, "proj_guides/domains/app-tab/kit.md"), encoding="utf-8").read().split("\n")
    o = ["# Kit card (always for visible work): L5 + L4, name -- what (full rows: kit.md)", ""]
    sec = None
    for ln in kit:
        if ln.startswith("## "):
            sec = ln
            if "L5" in ln or "L4" in ln or "L3" in ln:
                o.append(ln.replace("## ", "## "))
            continue
        if sec and ("L5" in sec or "L4" in sec or "L3" in sec) and ln.startswith("| ") and not ln.startswith("| part") and not ln.startswith("|---"):
            c = [x.strip() for x in ln.strip("|").split("|")]
            o.append(f"- {c[0]} -- {words(c[3], 9)}")
    return "\n".join(o) + "\n"


os.makedirs(OUT, exist_ok=True)
cards = {
    "L0_project.md": card_L0(),
    "L1_media.md": card_L1_media(),
    "kit_card.md": kit_card(),
    "L2_code_page.md": card_L2_page(),
    "L2_code_rules.md": card_L2_rules(["ItemFrameRule", "KindCommandsRule", "CommonSlotsRule", "FullViewRule", "PointTapRule", "MediaPointRule"]),
    "L2_editor_1.2.9.md": card_L2_editor("1.2.9", "item"),
    "L2_editor_1.2.6.md": card_L2_editor("1.2.6", "item"),
    "L2_kit_parts.md": card_L2_kit(["PageView", "TsPanelBar", "TsMediaFrame", "TsCommandRows", "TsPanel", "TsItemBar", "TsMini"]),
}
tot = 0
for k, v in cards.items():
    open(os.path.join(OUT, k), "w", encoding="utf-8").write(v)
    b = len(v.encode("utf-8"))
    tot += b
    print(f"{b:6d} {k}")
print(f"{tot:6d} total")
