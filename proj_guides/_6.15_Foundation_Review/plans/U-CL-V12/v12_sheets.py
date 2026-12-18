# U-CL V12: the V12 sheets -- mockup 2x | Unity 2x | |diff| x3 per frame x look, a numbered diff list (boxes vs the mock's parts, face means)
# usage: python v12_sheets.py [run=after] [frame ...]
import json, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageChops

S = os.path.dirname(os.path.abspath(__file__))
RUN = sys.argv[1] if len(sys.argv) > 1 else "after"
ONLY = sys.argv[2:]
EV = r"C:/Users/franc/Desktop/TileStories/TileStories/TestEvidence/U-CL/v12/" + RUN
OUT = r"C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl"
LOOKS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
SHORT = {"premium_light": "pl", "premium_dark": "pd", "playful_light": "yl", "playful_dark": "yd"}
TITLES = {"premium_light": "Premium light", "premium_dark": "Premium dark", "playful_light": "Playful light", "playful_dark": "Playful dark"}
# frame -> (mock key prefix, Unity page, height, crop top (the mock shows only the strip below it))
FRAMES = {
    "item": ("item_0", "DemoV12Item", 844, 0), "alerts": ("alerts_0", "DemoV12Alerts", 720, 0), "controls": ("controls_0", "DemoV12Controls", 720, 0),
    "cards": ("cards_0", "DemoV12Cards", 730, 0), "downloads": ("cards_1", "DemoV12Downloads", 390, 0), "cardbar": ("bars_0", "DemoV12CardBar", 130, 0),
    "homebar": ("bars_1", "DemoV12HomeBar", 720, 580), "subrow": ("bars_2", "DemoV12SubRow", 200, 0), "media1": ("media_0", "DemoV12Media1", 844, 0),
    "media2": ("media_1", "DemoV12Media2", 844, 0), "ontap": ("ontap_0", "DemoV12OnTap", 720, 0), "parts": ("parts_0", "DemoV12Parts", 620, 0),
}
NOTES = json.load(open(os.path.join(S, "v12_notes.json"), encoding="utf-8")) if os.path.exists(os.path.join(S, "v12_notes.json")) else {}
MAP = NOTES.get("_map", {})      # frame -> {unity part name: [mock data-m or class, nth]}
PROBES = NOTES.get("_probes", {})  # frame -> [[name, unity part, [fx0, fy0, fx1, fy1]]]
try:
    F = ImageFont.truetype("arial.ttf", 24); FS = ImageFont.truetype("arial.ttf", 20); FB = ImageFont.truetype("arialbd.ttf", 30)
except OSError:
    F = FS = FB = ImageFont.load_default()


def bounds(look, page):
    i = LOOKS.index(look)
    b = {}
    p = os.path.join(EV, "bounds.txt")
    if not os.path.exists(p):
        return b
    for line in open(p, encoding="utf-8"):
        w = line.split()
        if len(w) > 3 and int(w[0]) == i and w[1] == page and w[2] != "part":
            kind = w[8] if w[8] != "layers" else ""
            b.setdefault(w[2], dict(box=tuple(float(x) for x in w[3:7]), kind=kind, layers=int(w[-1])))
    return b


def mock_box(parts, key):
    name, nth = key
    hits = [p for p in parts if p[0] == name or (" " + name + " ") in (" " + p[0] + " ")]
    return tuple(hits[nth][1:5]) if len(hits) > nth else None


def mean(a, box, f):
    x, y, w, h = box
    x0, y0, x1, y1 = [int(round(2 * v)) for v in (x + f[0] * w, y + f[1] * h, x + f[2] * w, y + f[3] * h)]
    return a[y0:max(y0 + 1, y1), x0:max(x0 + 1, x1)].reshape(-1, 3).mean(0)


def sheet(frame, look):
    key, page, H, top = FRAMES[frame]
    mp = os.path.join(S, "mock", "%s_%s.png" % (key, SHORT[look]))
    up = os.path.join(EV, "%s_%s_phone.png" % (page.lower(), look))
    if not os.path.exists(mp) or not os.path.exists(up):
        return None
    mock = Image.open(mp).convert("RGB").crop((0, 2 * top, 780, 2 * H))
    uni = Image.open(up).convert("RGB").crop((0, 2 * top, 780, 2 * H))
    diff = ImageChops.difference(mock, uni).point(lambda v: min(255, v * 3))
    m, u = np.asarray(mock, dtype=float), np.asarray(uni, dtype=float)
    parts = json.load(open(os.path.join(S, "mock", "mock_boxes.json")))["%s_%s" % (key, SHORT[look])]["parts"]
    b = bounds(look, page)
    lines = []
    for n, mk in MAP.get(frame, {}).items():
        mb = mock_box(parts, mk)
        if mb is None:
            lines.append(("note", "%s: no mock part %s" % (n, mk))); continue
        if b.get(n) is None:
            lines.append(("diff", "%s missing in Unity" % n)); continue
        ub = b[n]["box"]
        d = max(abs(mb[j] - ub[j]) for j in range(4))
        why = NOTES.get(frame, {}).get("why", {}).get(n, "") if d > 2 else ""
        lines.append(("ok" if d <= 2 or why else "diff", "%s box mock %s | Unity %s (max %.1f pt)%s" % (n, "/".join("%.0f" % v for v in mb), "/".join("%.0f" % v for v in ub), d, (" -- " + why) if why else "")))
    for name, n, f, mk in PROBES.get(frame, []):
        mb = mock_box(parts, mk)
        if b.get(n) is None or mb is None:
            continue
        mb = (mb[0], mb[1] - top, mb[2], mb[3]); ub = b[n]["box"]; ub = (ub[0], ub[1] - top, ub[2], ub[3])
        mm, um = mean(m, mb, f), mean(u, ub, f)
        dm = np.abs(mm - um).mean()
        why = NOTES.get(frame, {}).get("why", {}).get(name, "") if dm > 6 else ""
        lines.append(("ok" if dm <= 6 or why else "diff", "%s: mean mock rgb(%s) | Unity rgb(%s): |d| %.1f /255%s" % (name, ",".join("%.0f" % v for v in mm), ",".join("%.0f" % v for v in um), dm, (" -- " + why) if why else "")))
    for n, e in b.items():
        if e["kind"] != "-" and n in MAP.get(frame, {}):
            lines.append(("note", "layers %s: volume %s, %d shadow layers" % (n, e["kind"], e["layers"])))
    for t in NOTES.get(frame, {}).get(SHORT[look], []) + NOTES.get(frame, {}).get("all", []):
        lines.append(("diff" if t.startswith("!") else "note", t.lstrip("!")))
    h2 = 2 * (H - top)
    W = 780 * 3 + 40
    head = 60
    c = Image.new("RGB", (W, head + h2 + 40 + 36 * len(lines) + 30), (250, 248, 244))
    d = ImageDraw.Draw(c)
    d.text((10, 12), "%s - V12 %s: mockup 2x | Unity 2x | |diff| x3" % (TITLES[look], frame), fill=(20, 20, 20), font=FB)
    for i, (im, t) in enumerate(((mock, "mockup v12_mock.html?final=1"), (uni, "Unity %s page" % page), (diff, "|mock - Unity| x3"))):
        c.paste(im, (i * 790, head + 40))
        d.text((i * 790 + 6, head + 8), t, fill=(20, 20, 20), font=F)
    y = head + h2 + 50
    for k, (tag, t) in enumerate(lines, 1):
        col = {"ok": (20, 110, 40), "diff": (170, 40, 20), "note": (60, 60, 60)}[tag]
        d.text((14, y), "%2d. [%s] %s" % (k, tag, t), fill=col, font=FS)
        y += 36
    path = os.path.join(OUT, "v12_unity_%s_%s.jpg" % (frame, SHORT[look]))
    c.save(path, quality=88)
    print(path)
    for k, (tag, t) in enumerate(lines, 1):
        print("  %2d [%s] %s" % (k, tag, t))
    return path


for frame in (ONLY or FRAMES):
    for look in LOOKS:
        sheet(frame, look)
