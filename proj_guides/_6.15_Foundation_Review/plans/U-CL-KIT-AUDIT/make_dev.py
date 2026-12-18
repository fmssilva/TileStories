"""ontology_dev.md: the developer's file, one section per kit type (consts/parts/variants folded in) and per token-family group.
Each section: the mockup image first, the Unity image second (the SAME instances, from mock_map.tsv / crops/map), then the verdict.
Verdict sources: review/types/verdicts_*.tsv (Sonnet reviewers briefed with the map, one row per type), dev_verdicts.tsv (mine: overrides,
the 🔴 options, notes), parity_after.tsv (token values against the mock's TK tables).  A type in onscreen_types.tsv is drawn on a final
mock screen and is never «sem maquete»; a type outside it is «sem maquete» (judged against the code, its demo page and the plan only).
Writes review/dev/*.png and ontology_dev.md."""
import csv, json, os, collections, re
from PIL import Image, ImageDraw
OUT = os.path.dirname(os.path.abspath(__file__))
DEV = os.path.join(OUT, "review", "dev"); os.makedirs(DEV, exist_ok=True)
LOOKS = ("pl", "pd", "yl", "yd"); W, H = 220, 120

rows = {r["row"]: r for r in csv.DictReader(open(os.path.join(OUT, "mock_map.tsv"), encoding="utf-8"), delimiter="\t")}
idx = {l.split("\t")[0]: l.split("\t")[3].split(",") for l in open(os.path.join(OUT, "review", "types", "index.tsv"), encoding="utf-8").read().split("\n")[1:] if l.strip()}
onscreen = {l.split("\t")[0] for l in open(os.path.join(OUT, "onscreen_types.tsv"), encoding="utf-8").read().split("\n")[1:] if l.strip()}
rev = {}
for i in range(4):
    p = os.path.join(OUT, "review", "types", f"verdicts_{i}.tsv")
    for r in csv.DictReader(open(p, encoding="utf-8"), delimiter="\t"): rev[r["type"]] = r
mine = {r["id"]: r for r in csv.DictReader(open(os.path.join(OUT, "dev_verdicts.tsv"), encoding="utf-8"), delimiter="\t")}
onto = json.load(open(os.path.join(OUT, "ontology.json"), encoding="utf-8"))["code"]["elements"]
kids = collections.defaultdict(list)
for e in onto:
    if "/" in e["id"]: kids[e["id"].split("/")[0]].append(e["id"].split("/", 1)[1])
# USS classes fold into the type whose code names their block (ts-x__part / ts-x--mod -> ts-x); the rest by hand below.
ROOT = os.path.abspath(os.path.join(OUT, "..", "..", "..", ".."))
BLK = {}
for e in onto:
    if e["id"].startswith("type:") and "/" not in e["id"]:
        for mm in re.finditer(r'"(ts-[a-z0-9-]+)"', open(os.path.join(ROOT, e["file"]), encoding="utf-8").read()):
            BLK.setdefault(re.sub(r"--.*", "", mm.group(1).split("__")[0]), e["id"])
BLK.update({"ts-subrow": "type:SubRowView", "ts-full-balloon": "type:FullBalloonView", "ts-field-group": "type:TsField",
            "ts-edge-indicator": "tokgroup:wall", "ts-celebrate": "tokgroup:glint", "ts-pageview": "tokgroup:surfaces2"})
USSF = collections.defaultdict(list)
for e in onto:
    if e["id"].startswith("uss:"):
        USSF[BLK.get(re.sub(r"--.*", "", e["name"].split("__")[0]), "looks")].append(e["id"])

def crop(rid, lk, sfx):
    r = rows.get(rid)
    if not r: return None
    p = os.path.join(OUT, "crops", "map", f"{rid}_{lk}_{sfx}.png")
    if not os.path.exists(p):
        alt = [q for q in rows.values() if q["phone"] == r["phone"] and q["mock_key"] == r["mock_key"] and q["look"] == lk and q["mock_rect"] == r["mock_rect"]]
        if alt: p = os.path.join(OUT, "crops", "map", f"{alt[0]['row']}_{lk}_{sfx}.png")
    return p if os.path.exists(p) else None

# AT-261 r3: the rows a section shows, where the index's first rows crop a different element on one side (mock sheet text, a chip the
# FitChipsRule hides, a sub-page the mock phone does not show); every pick shows the same element on both sides.
PICK = {"TsChevron": ["item0-007", "controls0-004", "media0-006"], "TsChip": ["card0-024", "card0-026", "chat0-039"],
        "TsChipRow": ["card0-054"], "TsGlint": ["bars2-027", "bars2-000"], "FullBalloonView": ["ontap0-043", "ontap0-044", "ontap0-046"],
        "TsSlider": ["controls0-024", "controls0-022", "controls0-025"]}

def strip(name, rids, sfx):
    rids = [r for r in (PICK.get(name) or rids) if r in rows][:3]
    im = Image.new("RGB", (4 * (W + 4), max(1, len(rids)) * (H + 16)), "white"); d = ImageDraw.Draw(im)
    for i, rid in enumerate(rids):
        d.text((2, i * (H + 16)), f"{rid} · {rows[rid]['mock_key'][:20]} · {'mockup' if sfx == 'm' else 'Unity ' + rows[rid]['unity_page']}", fill="black")
        for j, lk in enumerate(LOOKS):
            p = crop(rid, lk, sfx); x, y = j * (W + 4), i * (H + 16) + 14
            if p:
                c = Image.open(p).convert("RGB"); c.thumbnail((W, H)); im.paste(c, (x, y))
            else:
                d.rectangle((x, y, x + W - 1, y + H - 1), outline="red")
                d.text((x + 6, y + 6), "no mock in this look" if sfx == "m" else ("not built" if rows[rid]["status"] == "not built" else "-"), fill="red")
    f = f"{name}_{'mock' if sfx == 'm' else 'unity'}.png"; im.save(os.path.join(DEV, f)); return "review/dev/" + f

def placeholder(name, text):
    im = Image.new("RGB", (4 * (W + 4), 60), (245, 245, 245)); ImageDraw.Draw(im).text((10, 22), text, fill="black")
    f = f"{name}_mock.png"; im.save(os.path.join(DEV, f)); return "review/dev/" + f

def options(o):
    if not o: return ""
    out = ["", "| Opção | O que muda | Recomendação |", "|---|---|---|"]
    for part in o.split(" || "):
        k, what, rec = (part.split(" ¦ ") + ["", ""])[:3]
        out.append(f"| {k} | {what} | {rec} |")
    return "\n".join(out)

SECTIONS = []
types = sorted({e["id"][5:] for e in onto if e["id"].startswith("type:") and "/" not in e["id"]} | {"SubRowView", "FullBalloonView", "GuidePanelView"} | {t for t in onscreen if t.startswith("Ts") or t.endswith("View")})
for t in types:
    tid = "type:" + t; m = mine.get(tid, {}); safe = re.sub(r"[^A-Za-z0-9]", "_", t)
    folded = kids.get(tid, [])
    if t in onscreen:
        rids = idx.get(t, [])
        mi, ui = strip(safe, rids, "m"), strip(safe, rids, "u")
        r = rev.get(t)
        verdict = m.get("verdict") or (r["verdict"] if r else "")
        diffs = m.get("diffs") or (r["diffs"] if r else "")
        how = "compared: the same instances (map rows " + ", ".join(rids[:8]) + "), mockup row over Unity row, 4 looks" + (" — Sonnet reviewer briefed with the map" if r and not m.get("verdict") else "")
    else:
        mi = placeholder(safe, f"{t}: sem maquete — no part of the 11 final screens is this type (onscreen_types.tsv)")
        up = os.path.join(OUT, "crops", "sheets", f"type_{t}_unity.png")
        ui = "crops/sheets/" + os.path.basename(up) if os.path.exists(up) else placeholder(safe + "_u", "no Unity demo crop")
        verdict = m.get("verdict") or "sem maquete"; diffs = m.get("diffs", ""); how = "no mockup instance: judged on the code (clients), the demo page and the plan"
    SECTIONS.append((tid, t, mi, ui, verdict, diffs, m.get("note", ""), options(m.get("options", "")), how, folded + USSF.get(tid, [])))

GROUPS = [("faces", "Faces: glass, panel, sheet, stack, nested, well, surface, card, scrim, veil", "glass panel sheet surface nested well bg app card clear scrim tint veil result"),
 ("accent", "Accent and role colours", "accent action role tonal positive danger warning correct wrong system gold cta"),
 ("ink", "Ink and text colours", "ink on text label link highlight eyebrow display"),
 ("read", "Read-along", "read readalong"),
 ("type", "Type: fonts, families, sizes, formats", "font family size fmt"),
 ("space", "Space, radius, pill, rows, sections", "space radius pill row section block head top touch"),
 ("motion", "Motion: durations, easing, springs, stagger", "duration ease spring stagger wow gone fade scrub press tap"),
 ("volume", "Volume and relief: elevation, shadow, depth, lip, rim", "elevation shadow depth lip rim"),
 ("glint", "Glints, shine, glow, halo, light", "glint shine glow halo light live aurora"),
 ("hand", "Playful hand line: hand, outline, wobble, line, hair, tilt", "hand outline wobble line hair tilt"),
 ("bars", "Bars: bar, navbar, topbar, panelbar, itembar, tab, statusrow, chrome", "bar navbar topbar panelbar itembar tab statusrow commands chrome"),
 ("subrow", "Sub-row, periods, era keys, timeline", "subrow period era timeline"),
 ("buttons", "Buttons and chips", "button chip choice tag chevron chosen focus state"),
 ("controls", "Controls: switch, slider, segmented, track, field, handle", "control seg segment switch slider track field handle grabber"),
 ("guide", "Guide and talk: avatar, bubble, wave, recorder, comet", "guide avatar talk bubble wave recorder comet"),
 ("wall", "Wall, world, on-tap balloons, tape", "wall world ontap balloon fullballoon tape mat point locate map minimap path edge arch contact best hills"),
 ("media", "Media: picture, video, thumb, tile, compare, show frame", "media picture video thumb tile compare show frame illustration audio time"),
 ("messages", "Messages: progress, dots, status, notice", "progress dot status notice notify"),
 ("surfaces2", "Backdrop, hero, entry, dock, drawer, open, lean, alpha", "backdrop hero demo entry dock drawer open lean alpha icon textpanel scroll"),
 ("palette", "The palette (--ts-pal-*)", "pal")]
par = list(csv.DictReader(open(os.path.join(OUT, "parity_after.tsv"), encoding="utf-8"), delimiter="\t"))
fams = [e["id"][4:] for e in onto if e["id"].startswith("tok:")]
used = set()
def family(tok):
    m = re.match(r"--ts-([a-z0-9]+)", tok); return m.group(1) if m else ""
for gid, title, words in GROUPS:
    ws = words.split(); fs = [f for f in fams if family(f) in ws]; used.update(fs)
    tid = "tokgroup:" + gid; m = mine.get(tid, {})
    pr = [r for r in par if family(r["token"]) in ws]
    st = collections.Counter(r["state"].split(" ")[0] for r in pr)
    imgs = []
    for sfx in ("mock", "unity"):
        ps = [os.path.join(OUT, "crops", "sheets", f"tok_{f.replace('*', '')}_{sfx}.png") for f in fs]
        ps = [p for p in ps if os.path.exists(p)][:4]
        im = Image.new("RGB", (900, max(1, len(ps)) * 150), "white")
        y = 0
        for p in ps:
            c = Image.open(p).convert("RGB"); c.thumbnail((900, 145)); im.paste(c, (0, y)); y += 150
        f = f"tok_{gid}_{sfx}.png"; im.save(os.path.join(DEV, f)); imgs.append("review/dev/" + f)
    compared = sum(v for k, v in st.items() if k in ("equal", "=s", "=d", "differs"))
    if m.get("verdict"): verdict = m["verdict"]
    elif compared == 0: verdict = "sem maquete"
    elif st.get("differs", 0): verdict = "≠ corrigir"
    else: verdict = "✓ igual"
    diffs = m.get("diffs") or ("parity_after.tsv: " + ", ".join(f"{k} {v}" for k, v in sorted(st.items())) if pr else "no token of the group is in parity_after.tsv (colour/face families only)")
    if pr and not m.get("diffs"):
        if st.get("size"): diffs += " · size = AT-260 decided: sizes are not targets"
        if st.get("retired"): diffs += " · retired = token retired by AT-261 (one token per role)"
        if st.get("no-mock"): diffs += " · no-mock = token without a mock TK value (judged on the type sections)"
    how = "compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)" if compared else "no mock value for these tokens"
    SECTIONS.append((tid, title, imgs[0], imgs[1], verdict, diffs, m.get("note", ""), options(m.get("options", "")), how, fs + USSF.get(tid, [])))

# The look switches (style, mode, format, motif classes on the root): they carry the 4 looks every section is printed in.
m = mine.get("looks:switches", {})
SECTIONS.append(("looks:switches", "Look switches: style, mode, format, motif, buttons classes", "map_sheets/pair_cards_0.png", "map_sheets/pair_controls_0.png",
    m.get("verdict", ""), m.get("diffs", ""), m.get("note", ""), options(m.get("options", "")), "every map row is printed in the 4 looks these switches set; the pair sheets show mockup phone over Unity page", USSF.get("looks", [])))
# The demo pages: the Unity side of the map (the 14 V-pages) and the kit's catalogue pages.
pages = [e for e in onto if e["id"].startswith("page:")]
mpages = sorted({r["unity_page"] for r in rows.values() if r["unity_page"]})
m = mine.get("pages:demo", {})
SECTIONS.append(("pages:demo", "The App tab's demo pages", "map_sheets/pair_media_0.png", "map_sheets/pair_item_0.png",
    m.get("verdict", ""), m.get("diffs", "") or ("pages holding mapped instances: " + ", ".join(mpages)), m.get("note", ""), options(m.get("options", "")),
    "pair sheets (map_sheets/pair_*.png): each mock phone over its Unity page", [e["id"] for e in pages]))
left = [f for f in fams if f not in used]

with open(os.path.join(OUT, "ontology_dev.md"), "w", encoding="utf-8") as f:
    c = collections.Counter(s[4].split(":")[0].split(" — ")[0] for s in SECTIONS)
    f.write("# U-CL KIT-AUDIT · ontology for the developer (type and token-family level)\n\n")
    f.write("Each section: **mockup first, Unity second** (the same instance on the paired demo page, 4 looks: Premium light, Premium dark, Playful light, Playful dark), then the verdict.\n")
    f.write("«sem maquete» = the type is drawn on none of the 11 final screens (`onscreen_types.tsv`); «não construído» = the mock draws it, the demo page does not build it. ✓ only where both images show the same element and they were compared.\n\n")
    f.write(f"Sections: {len(SECTIONS)} · " + " · ".join(f"{k} {v}" for k, v in c.most_common()) + "\n\n")
    if left: f.write("Token families outside a group: " + ", ".join(left) + "\n\n")
    for tid, title, mi, ui, verdict, diffs, note, opts, how, folded in SECTIONS:
        f.write(f"## {tid} · {title}\n")
        if tid.startswith("tokgroup:"):
            f.write("\n")
            if verdict.startswith("✓"): verdict = "✓ por valor (parity_after.tsv)"
        else: f.write(f"![mockup]({mi})\n\n![unity]({ui})\n\n")
        f.write(f"Verdict: {verdict}\n")
        if diffs: f.write(f"Diferenças: {diffs}\n")
        if opts: f.write(opts + "\n")
        if note: f.write(f"Nota: {note}\n")
        f.write(f"Como: {how}\n")
        if folded: f.write(f"Inclui ({len(folded)}): {', '.join(folded)}\n")
        f.write("\n")
print(len(SECTIONS), collections.Counter(s[4].split(":")[0] for s in SECTIONS), "left", left)
