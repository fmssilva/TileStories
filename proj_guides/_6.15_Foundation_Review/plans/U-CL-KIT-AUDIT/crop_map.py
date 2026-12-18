"""crops/map/<row>_<look>_m.png / _u.png for every mock_map.tsv row (the mock part on its phone; the SAME instance on the demo page,
looked up by type + name + nth in that look's rects), and map_sheets/<phone>_<n>.png: 10 rows a sheet, mock 4 looks over Unity 4 looks."""
import csv, json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image, ImageDraw
from kitlib import *

PAD = 6
def main():
    rows = list(csv.DictReader(open(os.path.join(OUT, "mock_map.tsv"), encoding="utf-8"), delimiter="\t"))
    cdir = os.path.join(OUT, "crops", "map"); os.makedirs(cdir, exist_ok=True)
    js = {}
    def U(page, lk):
        k = (page, lk)
        if k not in js:
            p = os.path.join(OUT, "unity_after", f"{page}_{lk}.json"); js[k] = json.load(open(p)) if os.path.exists(p) else []
        return js[k]
    imgs = {}
    def I(p):
        if p not in imgs: imgs[p] = Image.open(p).convert("RGB") if os.path.exists(p) else None
        return imgs[p]
    for r in rows:
        fr, k = r["phone"].split("/")
        mr = [float(v) for v in r["mock_rect"].split(",")]
        for lk in LOOKS:
            m = I(os.path.join(OUT, "phones", f"mock_{fr}_{k}_{lk}.png"))
            if m:
                box = [int(2 * (mr[0] - PAD)), int(2 * (mr[1] - PAD)), int(2 * (mr[0] + mr[2] + PAD)), int(2 * (mr[1] + mr[3] + PAD))]
                box = [max(0, box[0]), max(0, box[1]), min(m.width, box[2]), min(m.height, box[3])]
                if box[2] > box[0] and box[3] > box[1]: m.crop(box).save(os.path.join(cdir, f"{r['row']}_{lk}_m.png"))
            out = os.path.join(cdir, f"{r['row']}_{lk}_u.png")
            if os.path.exists(out): os.remove(out)
            if r["status"] == "not built" or not r["unity_type"]: continue
            same = [u for u in U(r["unity_page"], lk) if u["type"] == r["unity_type"] and u["name"] == r["unity_name"]]
            n = int(r["unity_nth"] or 0)
            if n >= len(same): continue
            u = same[n]; ui = I(os.path.join(OUT, "unity_after", f"{r['unity_page']}_{lk}.png"))
            if not ui: continue
            box = [max(0, u["x"] - 2 * PAD), max(0, u["y"] - 2 * PAD), min(ui.width, u["x"] + u["w"] + 2 * PAD), min(ui.height, u["y"] + u["h"] + 2 * PAD)]
            if box[2] > box[0] and box[3] > box[1]: ui.crop(box).save(out)
    sdir = os.path.join(OUT, "map_sheets"); os.makedirs(sdir, exist_ok=True)
    byphone = {}
    for r in rows: byphone.setdefault(r["phone"], []).append(r)
    H, W = 90, 150
    for ph, rs in byphone.items():
        for c in range(0, len(rs), 10):
            chunk = rs[c:c + 10]
            sheet = Image.new("RGB", (260 + 8 * (W + 6), len(chunk) * (2 * H + 14) + 10), "white"); d = ImageDraw.Draw(sheet)
            for i, r in enumerate(chunk):
                y = 6 + i * (2 * H + 14)
                d.text((4, y), f"{r['row']}\n{r['owner']}\n{r['mock_key'][:24]}\n{r['mock_text'][:24]}\n{r['status']}\n{r['unity_type']} {r['unity_name'][:18]}", fill="black")
                for j, lk in enumerate(LOOKS):
                    for side, dy in (("m", 0), ("u", H + 4)):
                        p = os.path.join(cdir, f"{r['row']}_{lk}_{side}.png")
                        if os.path.exists(p):
                            im = Image.open(p); im.thumbnail((W * 2, H)); sheet.paste(im, (260 + j * 2 * (W + 6) // 2 * 1 + j * 0, y + dy)) if False else sheet.paste(im, (260 + j * 2 * (W + 6), y + dy))
                        else: d.text((260 + j * 2 * (W + 6), y + dy + 30), "-" if side == "m" else "(no Unity)", fill="red")
            sheet.save(os.path.join(sdir, f"{ph.replace('/', '')}_{c // 10:02d}.png"))
    print("ok", len(rows))
if __name__ == "__main__": main()
