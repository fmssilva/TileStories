"""review/types/<Type>.png: per kit type (the map's owner), up to 8 mock parts of that type: for each part, the mock crop in the 4 looks
(row a) over the Unity crop of the SAME instance on the paired demo page (row b).  Also writes review/types/index.tsv (type, rows shown, all rows)."""
import csv, os, sys, collections
from PIL import Image, ImageDraw
OUT = os.path.dirname(os.path.abspath(__file__))
rows = list(csv.DictReader(open(os.path.join(OUT, "mock_map.tsv"), encoding="utf-8"), delimiter="\t"))
by = collections.defaultdict(list)
for r in rows:
    if r["look"] != "pl" and not r["phone"].startswith("ontap"): continue    # one row per part (ontap has yl/yd only)
    if r["phone"].startswith("ontap") and r["look"] != "yl": continue
    by[r["owner"]].append(r)
for ln in open(os.path.join(OUT, "onscreen_types.tsv"), encoding="utf-8").read().split("\n")[1:]:   # parts drawn inside another owner's part
    if not ln.strip(): continue
    t, n, ex = ln.split("\t")
    if t in by or t in ("VisualElement", "TsPressable"): continue
    ids = [i for i in ex.split(",") if not i.startswith("(")]
    by[t] = [r for r in rows if r["row"] in ids]
LOOKS = ("pl", "pd", "yl", "yd"); W, H = 230, 150
d = os.path.join(OUT, "review", "types"); os.makedirs(d, exist_ok=True)
idx = open(os.path.join(d, "index.tsv"), "w", encoding="utf-8"); idx.write("type\tshown\tall\trows\n")
def area(r):
    try: x, y, w, h = [float(v) for v in r["mock_rect"].split(",")]; return w * h
    except Exception: return 0
for t, rs in sorted(by.items()):
    seen, pick = set(), []
    for r in sorted(rs, key=lambda r: (r["status"] != "matched", -area(r))):
        key = (r["phone"], r["mock_key"], r["mock_text"][:20])
        if key in seen: continue
        seen.add(key); pick.append(r)
        if len(pick) == 8: break
    sheet = Image.new("RGB", (250 + 4 * (W + 6), len(pick) * (2 * H + 18) + 6), "white"); dr = ImageDraw.Draw(sheet)
    y = 4
    for r in pick:
        dr.text((4, y + 4), f"{r['row']} {r['status']}", fill="black"); dr.text((4, y + 20), f"mock: {r['mock_key'][:28]}", fill="black")
        dr.text((4, y + 36), (r["mock_text"] or "")[:30], fill="gray"); dr.text((4, y + 52), f"unity: {r['unity_type']} {r['unity_name'][:18]}", fill="black")
        dr.text((4, y + 68), f"page {r['unity_page']}", fill="gray"); dr.text((4, y + H + 8), "a = mock / b = Unity", fill="gray")
        for j, lk in enumerate(LOOKS):
            for k, sfx in enumerate(("m", "u")):
                p = os.path.join(OUT, "crops", "map", f"{r['row'].replace(r['phone'].replace('/', ''), r['phone'].replace('/', ''))}_{lk}_{sfx}.png")
                rid = r["row"]
                p = os.path.join(OUT, "crops", "map", f"{rid}_{lk}_{sfx}.png")
                if not os.path.exists(p):
                    # ontap rows are keyed per look; the crop file uses the row id of that look's row
                    alt = [q for q in rows if q["phone"] == r["phone"] and q["mock_key"] == r["mock_key"] and q["look"] == lk and q["mock_rect"] == r["mock_rect"]]
                    if alt: p = os.path.join(OUT, "crops", "map", f"{alt[0]['row']}_{lk}_{sfx}.png")
                x0 = 250 + j * (W + 6); y0 = y + k * (H + 8)
                if os.path.exists(p):
                    im = Image.open(p).convert("RGB"); im.thumbnail((W, H)); sheet.paste(im, (x0, y0))
                else: dr.rectangle((x0, y0, x0 + W, y0 + H), outline="red"); dr.text((x0 + 6, y0 + 6), "not built" if sfx == "u" else "-", fill="red")
        y += 2 * H + 18
    name = t.replace("(", "").replace(")", "").replace(" ", "_")
    sheet.save(os.path.join(d, f"{name}.png"))
    idx.write(f"{t}\t{len(pick)}\t{len(rs)}\t{','.join(r['row'] for r in pick)}\n")
print(len(by), "types")
