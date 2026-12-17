import json, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageChops

S = os.path.dirname(os.path.abspath(__file__))
EV = r"C:/Users/franc/Desktop/TileStories/TileStories/TestEvidence/U-CL/vol/v8/after"
OUT = r"C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl"
LOOKS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
TITLES = {"premium_light": "Premium light", "premium_dark": "Premium dark", "playful_light": "Playful light", "playful_dark": "Playful dark"}
INK = {"premium_light": ("#14110D", "#3D362D"), "premium_dark": ("#F6F1E8", "#D9D1C3"),
       "playful_light": ("#14110D", "#3D362D"), "playful_dark": ("#FFF8EC", "#DCD6F5")}
AT238 = {"premium_light": (9.4, 5.9), "premium_dark": (6.5, 4.8), "playful_light": (9.4, 5.9), "playful_dark": (6.0, 4.5)}
MOCKNAMES = ["v8-panel", "v8-chevron", "v8-nested", "v8-nested-disc", "v8-row", "v8-key-eye", None, "v8-key-map", None, "v8-main", "v8-secondary", "v8-back"]
EXTRA = sys.argv[1:] and json.load(open(sys.argv[1], encoding="utf-8")) or {}
try:
    F = ImageFont.truetype("arial.ttf", 24); FS = ImageFont.truetype("arial.ttf", 20); FB = ImageFont.truetype("arialbd.ttf", 30)
except OSError:
    F = FS = FB = ImageFont.load_default()


def hexrgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))


def lum(p):
    c = np.asarray(p, dtype=float) / 255.0
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    return c[..., 0] * 0.2126 + c[..., 1] * 0.7152 + c[..., 2] * 0.0722


def worst(pix, ink):
    li, lp = lum(hexrgb(ink)), lum(pix)
    r = (np.maximum(li, lp) + 0.05) / (np.minimum(li, lp) + 0.05)
    return float(r.min())


FACE = {"premium_light": ((251, 250, 247), .72), "premium_dark": ((26, 27, 30), .74), "playful_light": ((251, 250, 247), .72), "playful_dark": ((38, 46, 107), .78)}
SEEN = {"premium_light": .645, "premium_dark": .92, "playful_light": .645, "playful_dark": .915}
WALL = Image.open(r"C:/Users/franc/Desktop/TileStories/proj_guides/design_examples/glass_panels/v8_mock/wall.jpg").convert("RGB")


def over(face, a, blend):
    sc = WALL.height / 1180
    ox, oy = (390 - WALL.width / sc) * .36, (540 - 1180) * .46
    g = np.asarray(WALL.crop((int((16 - ox) * sc), int((24 - oy) * sc), int((374 - ox) * sc), int((320 - oy) * sc))), dtype=float).reshape(-1, 3) / 255
    f = np.array(face) / 255
    if blend == "srgb":
        return (a * f + (1 - a) * g) * 255
    li = lambda c: np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    sr = lambda c: np.where(c <= 0.0031308, c * 12.92, 1.055 * np.power(np.clip(c, 0, 1), 1 / 2.4) - 0.055)
    return sr(a * li(f) + (1 - a) * li(g)) * 255


def strips(a):
    s = [a[2 * 40:2 * 180, 2 * 22:2 * 32], a[2 * 60:2 * 180, 2 * 362:2 * 369]]
    return np.concatenate([x.reshape(-1, 3) for x in s])


def bounds(look):
    i = LOOKS.index(look)
    b = {}
    for line in open(os.path.join(EV, "bounds.txt")):
        w = line.split()
        if w and int(w[0]) == i:
            b[w[1]] = dict(box=tuple(float(x) for x in w[2:6]), kind=w[7], layers=int(w[9]), form=w[11], shape=w[13])
    return b


def sheet(look):
    mock = Image.open(os.path.join(S, "v8", "mock_%s.png" % look)).convert("RGB").crop((0, 0, 780, 1080))
    uni = Image.open(os.path.join(EV, "demov8_%s_phone.png" % look)).convert("RGB").crop((0, 0, 780, 1080))
    diff = ImageChops.difference(mock, uni).point(lambda v: min(255, v * 3))
    m, u = np.asarray(mock, dtype=float), np.asarray(uni, dtype=float)
    boxes = json.load(open(os.path.join(S, "v8", "mock_boxes.json")))[look]
    b = bounds(look)
    lines = []
    for k, n in enumerate(MOCKNAMES):
        if n is None:
            continue
        mb, ub = boxes[k][1:], b[n]["box"]
        d = max(abs(mb[j] - ub[j]) for j in range(4))
        lines.append(("ok" if d <= 2 else "diff", "%s box mock %s | Unity %s (max %.0f px)" % (n[3:], "/".join("%.0f" % v for v in mb), "/".join("%.0f" % v for v in ub), d)))
    mb = {n: boxes[k][1:] for k, n in enumerate(MOCKNAMES) if n}
    def rel(box, fx0, fy0, fx1, fy1):
        x, y, w, h = box
        return (x + fx0 * w, y + fy0 * h, x + fx1 * w, y + fy1 * h)
    probes = {"panel face (padding strips)": None, "nested face (left of picture)": ("v8-nested", (0.012, 0.3, 0.035, 0.7)),
              "row face (between discs 1-2)": ("v8-row", (0.27, 0.15, 0.31, 0.5)), "main button face": ("v8-main", (0.03, 0.35, 0.07, 0.65))}
    for name, pr in probes.items():
        if pr is None:
            dm = np.abs(strips(m) - strips(u)).mean()
        else:
            n, f = pr
            a0 = [int(round(2 * v)) for v in rel(mb[n], *f)]
            a1 = [int(round(2 * v)) for v in rel(b[n]["box"], *f)]
            dm = np.abs(m[a0[1]:a0[3], a0[0]:a0[2]].reshape(-1, 3).mean(0) - u[a1[1]:a1[3], a1[0]:a1[2]].reshape(-1, 3).mean(0)).mean()
        lines.append(("ok" if dm <= 6 else "diff", "%s: |mean mock - mean Unity| %.1f /255" % (name, dm)))
    for who, (fa, blend) in (("mock", (FACE[look][1], "srgb")), ("Unity", (SEEN[look], "linear"))):
        p = over(FACE[look][0], fa, blend)
        c1, c2 = worst(p, INK[look][0]), worst(p, INK[look][1])
        t1, t2 = AT238[look]
        lines.append(("ok" if c1 >= 4.5 and c2 >= 4.5 and c1 >= t1 - .4 and c2 >= t2 - .4 else "diff", "contrast %s (panel face %.3f %s blend over the worst wall pixel under the panel): main %.1f | secondary %.1f (AT-238 %.1f | %.1f)" % (who, fa, blend, c1, c2, t1, t2)))
    top, bot = (u[2 * 40:2 * 70, 2 * 22:2 * 32] - m[2 * 40:2 * 70, 2 * 22:2 * 32]).mean(), (u[2 * 150:2 * 180, 2 * 22:2 * 32] - m[2 * 150:2 * 180, 2 * 22:2 * 32]).mean()
    lines.append(("ok" if abs(top - bot) <= 5.1 else "diff", "flat face: (Unity - mock) top %.1f, bottom %.1f -> drift %.1f%% (<= 2%%)" % (top, bot, abs(top - bot) / 2.55)))
    for n in ("v8-panel", "v8-nested", "v8-row", "v8-main", "v8-key-eye"):
        e = b[n]
        sh = [int(x) for x in e["shape"].split("/")]
        lay = e["layers"] + (1 if sum(sh) else 0)
        lines.append(("ok" if lay <= 5 else "diff", "layers %s (%s): %d shadow layers + glint %s (lines/blobs/strokes %s)" % (n[3:], e["kind"], e["layers"], "on" if sum(sh) else "off", e["shape"])))
    for t in EXTRA.get(look, []) + EXTRA.get("all", []):
        lines.append(("diff" if t.startswith("!") else "note", t.lstrip("!")))
    W = 780 * 3 + 40
    head = 60
    text_h = 36 * len(lines) + 30
    c = Image.new("RGB", (W, head + 1080 + 40 + text_h), (250, 248, 244))
    d = ImageDraw.Draw(c)
    d.text((10, 12), "%s - V8 demo frame: mockup 2x | Unity 2x | |diff| x3" % TITLES[look], fill=(20, 20, 20), font=FB)
    for i, (im, t) in enumerate(((mock, "mockup v8_mock/mock.html?r=3"), (uni, "Unity DemoV8 page"), (diff, "|mock - Unity| x3"))):
        c.paste(im, (i * 790, head + 40))
        d.text((i * 790 + 6, head + 8), t, fill=(20, 20, 20), font=F)
    y = head + 1080 + 50
    for k, (tag, t) in enumerate(lines, 1):
        col = {"ok": (20, 110, 40), "diff": (170, 40, 20), "note": (60, 60, 60)}[tag]
        d.text((14, y), "%2d. [%s] %s" % (k, tag, t), fill=col, font=FS)
        y += 36
    path = os.path.join(OUT, "v8_unity_%s.jpg" % look)
    c.save(path, quality=90)
    print(path)
    for k, (tag, t) in enumerate(lines, 1):
        print("  %2d [%s] %s" % (k, tag, t))


for look in LOOKS:
    sheet(look)
