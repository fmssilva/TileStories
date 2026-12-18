# Sub-domain 1 (surfaces, lines, buttons): one Unity-only strip per element, every variant side by side, 4 looks (pl|pd|yl|yd).
# Reads unity_after/DemoSub1_<look>.png + .json (Prints_KitAudit("demo")); writes subdomain_1/<element>.png
import json, os, sys
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "unity_after")
OUT = os.path.join(HERE, "subdomain_1")
LOOKS = ["pl", "pd", "yl", "yd"]
NAMES = {"pl": "Premium light", "pd": "Premium dark", "yl": "Playful light", "yd": "Playful dark"}
GROUPS = [("icon_disc", "sub1-disc-"), ("button", "sub1-btn-"), ("surface", "sub1-surface-"), ("line", "sub1-line-"), ("halo", "sub1-halo-"),
          ("avatar", "sub1-avatar-"), ("status_dot", "sub1-dot-"), ("button_stack", "sub1-stack-")]
PAGES = ["DemoSub1", "DemoSub1b"]
PAD = 14

try:
    FONT = ImageFont.truetype("arial.ttf", 18)
except OSError:
    FONT = ImageFont.load_default()

os.makedirs(OUT, exist_ok=True)
data = {}
for lk in LOOKS:
    shots = []
    for pg in PAGES:
        rects = json.load(open(os.path.join(SRC, "%s_%s.json" % (pg, lk)), encoding="utf-8"))
        img = Image.open(os.path.join(SRC, "%s_%s.png" % (pg, lk))).convert("RGB")
        shots.append((img, {r["name"]: r for r in rects if r.get("name", "").startswith("sub1-")}))
    data[lk] = shots

def find(lk, n):
    for img, rs in data[lk]:
        if n in rs:
            return img, rs[n]
    return None, None

for group, prefix in GROUPS:
    names = [n for _, rs in data["pl"] for n in rs if n.startswith(prefix)]
    if not names:
        continue
    crops = {}
    for lk in LOOKS:
        for n in names:
            img, r = find(lk, n)
            if not r or r["w"] <= 0 or r["h"] <= 0:
                continue
            box = (max(0, r["x"] - PAD), max(0, r["y"] - PAD), min(img.width, r["x"] + r["w"] + PAD), min(img.height, r["y"] + r["h"] + PAD))
            crops[(n, lk)] = img.crop(box)
    cw = max(c.width for c in crops.values())
    ch = max(c.height for c in crops.values())
    lab = 200
    head = 56
    sheet = Image.new("RGB", (lab + len(LOOKS) * (cw + 8), head + len(names) * (ch + 8)), "white")
    d = ImageDraw.Draw(sheet)
    d.text((4, 6 + 0), "%s (Unity only, DemoSub1/1b)" % group, fill="black", font=FONT)
    for j, lk in enumerate(LOOKS):
        d.text((lab + j * (cw + 8), 30), NAMES[lk], fill="black", font=FONT)
    for i, n in enumerate(names):
        y = head + i * (ch + 8)
        d.text((4, y + ch // 2 - 10), n[len(prefix):], fill="black", font=FONT)
        for j, lk in enumerate(LOOKS):
            c = crops.get((n, lk))
            if c:
                sheet.paste(c, (lab + j * (cw + 8), y))
    sheet.save(os.path.join(OUT, group + ".png"))
    print(group, len(names), sheet.size)
