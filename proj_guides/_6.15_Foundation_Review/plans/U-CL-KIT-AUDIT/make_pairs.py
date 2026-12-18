"""map_sheets/pair_<frame>_<k>.png: each final mock phone (top) over the Unity demo page that builds the same screen (bottom), 4 looks."""
import os, sys
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pair_pages import PAIRS
OUT = os.path.dirname(os.path.abspath(__file__))
def fit(im, h): return im.resize((int(im.width * h / im.height), h))
only = sys.argv[1:]
for (frame, k), page in PAIRS.items():
    tag = f"{frame}_{k}"
    if only and tag not in only: continue
    row_m, row_u = [], []
    for lk in ("pl", "pd", "yl", "yd"):
        mp = os.path.join(OUT, "phones", f"mock_{frame}_{k}_{lk}.png"); up = os.path.join(OUT, "unity_after", f"{page}_{lk}.png")
        if not os.path.exists(mp) or not os.path.exists(up): continue
        row_m.append(fit(Image.open(mp).convert("RGB"), 700)); row_u.append(fit(Image.open(up).convert("RGB"), 700))
    if not row_m: continue
    w = sum(i.width for i in row_m) + 10 * len(row_m); sheet = Image.new("RGB", (w, 1420), "white")
    x = 0
    for m, u in zip(row_m, row_u):
        sheet.paste(m, (x, 0)); sheet.paste(u.crop((0, 0, m.width, 700)) if u.width >= m.width else u, (x, 720)); x += m.width + 10
    sheet.save(os.path.join(OUT, "map_sheets", f"pair_{tag}.png")); print(tag)
