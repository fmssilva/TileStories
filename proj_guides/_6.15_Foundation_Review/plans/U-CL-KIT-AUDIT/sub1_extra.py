# Sub-domain 1 extras: hand_line / rim / glint strips (Unity only) from the fresh demo prints, by element name; rows = instance, cols = pl|pd|yl|yd
import json, os
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "unity_after")
OUT = os.path.join(HERE, "..", "..", "..", "_4.2_TileStories_Lab", "design_review", "kit_sub1")
LOOKS = ["pl", "pd", "yl", "yd"]
NAMES = {"pl": "Premium light", "pd": "Premium dark", "yl": "Playful light", "yd": "Playful dark"}
PAGES = ["DemoSub1", "DemoSub1b", "DemoV12Controls"]
FONT = ImageFont.truetype("arial.ttf", 18)
cache = {}
def shot(pg, lk):
    if (pg, lk) not in cache:
        cache[(pg, lk)] = (Image.open(os.path.join(SRC, "%s_%s.png" % (pg, lk))).convert("RGB"), {r["name"]: r for r in json.load(open(os.path.join(SRC, "%s_%s.json" % (pg, lk)), encoding="utf-8")) if r.get("name")})
    return cache[(pg, lk)]
def crop(name, lk, pad=14, zoom=1, part=None):
    for pg in PAGES:
        img, rs = shot(pg, lk)
        r = rs.get(name)
        if r:
            x, y, w, h = r["x"], r["y"], r["w"], r["h"]
            if part == "left": w = min(w, h * 1.4)
            c = img.crop((max(0, x - pad), max(0, y - pad), min(img.width, x + w + pad), min(img.height, y + h + pad)))
            return c.resize((c.width * zoom, c.height * zoom), Image.LANCZOS) if zoom > 1 else c
    return None
def sheet(file, title, rows):
    cells = [[crop(n, lk, **kw) for lk in LOOKS] for _, n, kw in rows]
    cw = max(c.width for r in cells for c in r if c); lab = 260
    hs = [max((c.height for c in r if c), default=20) for r in cells]
    im = Image.new("RGB", (lab + 4 * (cw + 8), 56 + sum(h + 8 for h in hs)), "white"); d = ImageDraw.Draw(im)
    d.text((4, 6), title, fill="black", font=FONT)
    for j, lk in enumerate(LOOKS): d.text((lab + j * (cw + 8), 30), NAMES[lk], fill="black", font=FONT)
    y = 56
    for (label, _, _), r, h in zip(rows, cells, hs):
        d.text((4, y + h // 2 - 10), label, fill="black", font=FONT)
        for j, c in enumerate(r):
            if c: im.paste(c, (lab + j * (cw + 8), y))
        y += h + 8
    im.save(os.path.join(OUT, file)); print(file, im.size)
sheet("hand_line.png", "hand line: one painter (TsRoughFrame > HandShapeRule > HandPenRule pen), Unity only", [
    ("pill (button glass)", "sub1-btn-glass", {}), ("disc (glass)", "sub1-disc-glass", {}),
    ("plate (panel glass)", "sub1-surface-glass", {}), ("nested (thin weight)", "sub1-surface-nested", {}),
    ("cta disc (cta weight)", "sub1-disc-cta", {}),
    ("pill x3 (left end)", "sub1-btn-glass", {"zoom": 3, "pad": 8, "part": "left"}), ("disc x3", "sub1-disc-glass", {"zoom": 3, "pad": 8})])
sheet("rim.png", "rim + volume (TsVolume --vol kinds), one instance each, Unity only", [
    ("glass (panel)", "sub1-surface-glass", {}), ("solid (panel)", "sub1-surface-solid", {}), ("nested", "sub1-surface-nested", {}),
    ("well", "sub1-surface-well", {}), ("control (button)", "sub1-btn-glass", {}), ("cta (disc)", "sub1-disc-cta", {}),
    ("chosen (segment on)", "v12-seg-look", {}), ("track (switch)", "v12-switch-on", {}), ("track-floor (slider)", "v12-slider", {})])
sheet("glint.png", "glint (TsGlint inside TsVolume): Panel / Button / Disc forms, Unity only", [
    ("Panel (panel glass)", "sub1-surface-glass", {}), ("Button (button glass)", "sub1-btn-glass", {}), ("Disc (disc glass)", "sub1-disc-glass", {}),
    ("Disc chosen (main)", "sub1-disc-main", {}), ("None (plain)", "sub1-disc-plain", {})])
