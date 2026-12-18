# U-CL GUIDE: the V11 sheets -- mockup 2x | Unity 2x | |diff| x3, a numbered diff list (boxes, face means, layers, notes)
# usage: python v11_sheets.py [run=after] [notes.json]
import json, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageChops

S = os.path.dirname(os.path.abspath(__file__))
RUN = sys.argv[1] if len(sys.argv) > 1 else "after"
EV = r"C:/Users/franc/Desktop/TileStories/TileStories/TestEvidence/U-CL/guide/v11/" + RUN
OUT = r"C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl"
LOOKS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
SHORT = {"premium_light": "pl", "premium_dark": "pd", "playful_light": "yl", "playful_dark": "yd"}
TITLES = {"premium_light": "Premium light", "premium_dark": "Premium dark", "playful_light": "Playful light", "playful_dark": "Playful dark"}
NOTES = json.load(open(sys.argv[2], encoding="utf-8")) if len(sys.argv) > 2 else {}
H = {"card": 720, "chat": 844, "cta": 270}
PAGE = {"card": "demov11card", "chat": "demov11chat", "cta": "demov11cta"}
# Unity part -> the mock's box indices (their union)
MAP = {
    "card": {"v11-plate": [0], "v11-guide": [4], "guide-panel-avatar": [5], "guide-panel-line": [6], "guide-panel-try": [8], "guide-panel-chips": [9, 10],
             "guide-panel-ask": [11], "v11-chips": [14, 15, 16], "v11-cardbar": [17]},
    "chat": {"v11-search-row": [0, 3, 4], "v11-chat-guide": [6], "guide-panel-avatar": [7], "guide-panel-line": [8], "guide-panel-context": [12, 13],
             "guide-panel-ask": [21], "v11-mainbar": [24]},
    "cta": {"v11-avatar": [0], "v11-cta-button": [1], "v11-cta-cardbar": [2], "v11-cta-mainbar": [5]},
}
# face probes: (name, part, share box inside the part) -- the mean colour mock vs Unity
PROBES = {
    "card": [("plate face", "v11-plate", (0.80, 0.15, 0.97, 0.45)), ("Guide panel ground, lower right", "v11-guide", (0.70, 0.80, 0.95, 0.95)),
             ("Guide panel ground, under the ask bar", "v11-guide", (0.30, 0.935, 0.70, 0.975)), ("ask bar face", "guide-panel-ask", (0.55, 0.2, 0.75, 0.8)),
             ("card bar face", "v11-cardbar", (0.30, 0.08, 0.36, 0.25))],
    "chat": [("chat ground, under the thread", "v11-chat-guide", (0.82, 0.30, 0.95, 0.42)), ("chat ground, lower left", "v11-chat-guide", (0.02, 0.90, 0.10, 0.98)),
             ("search bar face", "v11-search-row", (0.025, 0.3, 0.045, 0.7)), ("main bar face", "v11-mainbar", (0.30, 0.6, 0.40, 0.85))],
    "cta": [("lit button face", "v11-cta-button", (0.06, 0.35, 0.11, 0.65)), ("card bar face", "v11-cta-cardbar", (0.55, 0.1, 0.65, 0.3))],
}
try:
    F = ImageFont.truetype("arial.ttf", 24); FS = ImageFont.truetype("arial.ttf", 20); FB = ImageFont.truetype("arialbd.ttf", 30)
except OSError:
    F = FS = FB = ImageFont.load_default()


def bounds(look, frame):
    i = LOOKS.index(look)
    b = {}
    for line in open(os.path.join(EV, "bounds.txt"), encoding="utf-8"):
        w = line.split()
        if len(w) > 3 and int(w[0]) == i and w[1] == "v11-" + frame:
            if w[3] == "missing":
                b[w[2]] = None
            elif w[2] == "part":  # AT-257 edge dump (edge_sheets.py reads it)
                continue
            elif w[2] == "live":
                b.setdefault("_live", []).append((w[3], float(w[5])))
            else:
                b[w[2]] = dict(box=tuple(float(x) for x in w[3:7]), kind=w[8], layers=int(w[10]), shown=w[12])
    return b


def union(boxes, idx):
    xs = [boxes[k][1] for k in idx]; ys = [boxes[k][2] for k in idx]
    xe = [boxes[k][1] + boxes[k][3] for k in idx]; ye = [boxes[k][2] + boxes[k][4] for k in idx]
    return (min(xs), min(ys), max(xe) - min(xs), max(ye) - min(ys))


def mean(a, box, f):
    x, y, w, h = box
    x0, y0, x1, y1 = [int(round(2 * v)) for v in (x + f[0] * w, y + f[1] * h, x + f[2] * w, y + f[3] * h)]
    return a[y0:y1, x0:x1].reshape(-1, 3).mean(0)


def sheet(frame, look, suffix="", mock_key=None):
    h2 = 2 * H[frame]
    mock = Image.open(os.path.join(S, "mock", "%s_%s%s.png" % (frame, look, suffix))).convert("RGB").crop((0, 0, 780, h2))
    uni = Image.open(os.path.join(EV, "%s_%s_phone%s.png" % (PAGE[frame], look, suffix))).convert("RGB").crop((0, 0, 780, h2))
    diff = ImageChops.difference(mock, uni).point(lambda v: min(255, v * 3))
    m, u = np.asarray(mock, dtype=float), np.asarray(uni, dtype=float)
    boxes = json.load(open(os.path.join(S, "mock", "mock_boxes.json")))[mock_key or "%s_%s%s" % (frame, look, suffix)]
    b = bounds(look, frame)
    lines = []
    if not suffix:
        for n, idx in MAP[frame].items():
            mb = union(boxes, idx)
            if b.get(n) is None:
                lines.append(("diff", "%s missing in Unity" % n)); continue
            ub = b[n]["box"]
            d = max(abs(mb[j] - ub[j]) for j in range(4))
            # - NIGHT-18DEC G-A: a part is within 2 pt of the mock, or its line names the decision that sets it (notes "why")
            why = NOTES.get(frame, {}).get("why", {}).get(n, "") if d > 2 else ""
            lines.append(("ok" if d <= 2 else "diff", "%s box mock %s | Unity %s (max %.0f pt)%s" % (n, "/".join("%.0f" % v for v in mb), "/".join("%.0f" % v for v in ub), d, (" -- " + why) if why else "")))
    for name, n, f in PROBES[frame]:
        if b.get(n) is None:
            continue
        mi = [k for k in MAP[frame][n]]
        mm, um = mean(m, union(boxes, mi), f), mean(u, b[n]["box"], f)
        dm = np.abs(mm - um).mean()
        why = NOTES.get(frame, {}).get("why", {}).get(name, "") if dm > 6 else ""
        lines.append(("ok" if dm <= 6 else "diff", "%s: mean mock rgb(%s) | Unity rgb(%s): |d| %.1f /255%s" % (name, ",".join("%.0f" % v for v in mm), ",".join("%.0f" % v for v in um), dm, (" -- " + why) if why else "")))
    if not suffix:
        for n in MAP[frame]:
            e = b.get(n)
            if e and e["kind"] != "-":
                lines.append(("note", "layers %s: volume %s, %d shadow layers" % (n, e["kind"], e["layers"])))
        for name, head in b.get("_live", []):
            lines.append(("note", "Live %s: comet head at %.3f of the turn" % (name, head)))
    for t in NOTES.get(frame, {}).get(look, []) + NOTES.get(frame, {}).get("all", []):
        lines.append(("diff" if t.startswith("!") else "note", t.lstrip("!")))
    W = 780 * 3 + 40
    head = 60
    c = Image.new("RGB", (W, head + h2 + 40 + 36 * len(lines) + 30), (250, 248, 244))
    d = ImageDraw.Draw(c)
    d.text((10, 12), "%s - V11 %s%s: mockup 2x | Unity 2x | |diff| x3" % (TITLES[look], frame, suffix), fill=(20, 20, 20), font=FB)
    for i, (im, t) in enumerate(((mock, "mockup v11_mock.html"), (uni, "Unity DemoV11 page"), (diff, "|mock - Unity| x3"))):
        c.paste(im, (i * 790, head + 40))
        d.text((i * 790 + 6, head + 8), t, fill=(20, 20, 20), font=F)
    y = head + h2 + 50
    for k, (tag, t) in enumerate(lines, 1):
        col = {"ok": (20, 110, 40), "diff": (170, 40, 20), "note": (60, 60, 60)}[tag]
        d.text((14, y), "%2d. [%s] %s" % (k, tag, t), fill=col, font=FS)
        y += 36
    path = os.path.join(OUT, "v11_unity_%s%s_%s.jpg" % (frame, suffix, SHORT[look]))
    c.save(path, quality=88)
    print(path)
    for k, (tag, t) in enumerate(lines, 1):
        print("  %2d [%s] %s" % (k, tag, t))


def motion():
    # the strip: card Guide panel at t 0/6/12/18, mock above Unity, per look
    for look in LOOKS:
        tiles = []
        for t in (0, 6, 12, 18):
            mk = Image.open(os.path.join(S, "mock", "card_%s_t%d.png" % (look, t))).convert("RGB").crop((0, 620, 780, 1150))
            un = Image.open(os.path.join(EV, "demov11card_%s_phone_t%d.png" % (look, t))).convert("RGB").crop((0, 620, 780, 1150))
            tiles.append((t, mk, un))
        extra = []
        for s in ("_think", "_reduce"):
            p = os.path.join(EV, "demov11card_%s_phone%s.png" % (look, s))
            if os.path.exists(p):
                extra.append((s[1:], Image.open(p).convert("RGB").crop((0, 620, 780, 1150))))
        W = 790 * (4 + len(extra)) + 10
        c = Image.new("RGB", (W, 60 + 2 * 570), (250, 248, 244))
        d = ImageDraw.Draw(c)
        d.text((10, 12), "%s - V11 Guide panel in motion: mockup (top) | Unity (bottom), t = 0/6/12/18 s; Unity think and Reduce Motion at the right" % TITLES[look], fill=(20, 20, 20), font=FB)
        for i, (t, mk, un) in enumerate(tiles):
            c.paste(mk, (10 + i * 790, 90)); c.paste(un, (10 + i * 790, 90 + 570))
            d.text((10 + i * 790, 60), "t = %d s" % t, fill=(20, 20, 20), font=F)
        for j, (name, im) in enumerate(extra):
            c.paste(im, (10 + (4 + j) * 790, 90 + 570))
            d.text((10 + (4 + j) * 790, 60), "Unity " + name, fill=(20, 20, 20), font=F)
        path = os.path.join(OUT, "v11_unity_motion_%s.jpg" % SHORT[look])
        c.save(path, quality=85)
        print(path)


for frame in ("card", "chat", "cta"):
    for look in LOOKS:
        sheet(frame, look)
motion()
