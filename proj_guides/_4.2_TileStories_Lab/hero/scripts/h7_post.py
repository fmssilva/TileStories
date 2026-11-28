"""H7 post: fit each act-3 and act-4 candidate to the palace's region and build the contact sheet.

The region = H6's palace crop: Lab x 560-1000, y 546.25-793.75 (16:9), at 4 px per Lab px (1760 x 990); the wall's pixels are
H6/inputs/h6_palace_mosaic.jpg (the registered mosaic, local only).

Act 3 (a repaint in the panel's own look), per candidate:
  1 the crop: a hand-picked 16:9 box in the source (fractions of its width and height; frontal views framed so the square's
    buildings sit in the region's middle band and the river in its lower part); resized to 1760 x 990;
  2 the palette lock: an edge-keeping smooth (paintings, engravings), local contrast (CLAHE), the tones mostly by lightness rank
    (65 % rank, so the repaint has the wall's share of cobalt, 35 % a plain stretch), four soft tone steps, and each tone given the wall's own colour at that lightness rank (a 256-bin LUT of the
    wall's pixels sorted by L: its cobalt darks and cream whites);
  3 the glaze: the wall's white level over about a tile (a max filter, smoothed) multiplied in, clipped to +-4 %;
  4 the grout: H4's method (the wall's own joints, joints(): black-hat opened along each axis) joined by H3's traced grid for this
    crop, as one RGBA overlay in the joints' own tone (H7/palace_grout_overlay.png), composited on top, never moved.
  The AI drafts get step 2 as a chroma lock only (a and b pulled 70 % onto the wall's cobalt axis; they are already cobalt on white)
  and step 4.
Act 4 (today's photo, a crossfade): the crop and a gentle grade only (saturation 0.88, a soft S-curve, the white point moved 25 % of
  the way to the wall's glaze white).

Usage: python -I h7_post.py   (writes hero/H7/: act3_*.jpg, act4_*.jpg, palace_grout_overlay.png, contact.png, h7_post.json)
"""
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, SRC, cv2, np

H7 = os.path.join(HERO, "H7")
BOX = (560.0, 546.25, 1000.0, 793.75)
S = 4
W, H = 1760, 990
wall = cv2.imread(os.path.join(HERO, "H6", "inputs", "h6_palace_mosaic.jpg"))
assert wall.shape[:2] == (H, W)


def lab(im):
    return cv2.cvtColor(im.astype(np.float32) / 255, cv2.COLOR_BGR2LAB)


def bgr(L):
    return (np.clip(cv2.cvtColor(L.astype(np.float32), cv2.COLOR_LAB2BGR), 0, 1) * 255).round().astype(np.uint8)


def joints(im):
    """H4's joints(): long thin dark lines (black-hat, then opened along each axis)"""
    g = cv2.cvtColor(im, cv2.COLOR_BGR2GRAY)
    s = im.shape[1] / 1280
    bh = cv2.morphologyEx(g, cv2.MORPH_BLACKHAT, cv2.getStructuringElement(cv2.MORPH_RECT, (max(3, int(9 * s)), max(3, int(9 * s)))))
    t = bh > max(18, np.percentile(bh, 90))
    L = max(15, int(120 * s))
    hz = cv2.morphologyEx(t.astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_RECT, (L, 1)))
    vt = cv2.morphologyEx(t.astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_RECT, (1, L)))
    return (hz | vt) > 0


def palette(im, k=10):
    Z = lab(im).reshape(-1, 3)[::7].astype(np.float32)
    _, _, c = cv2.kmeans(Z, k, None, (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_MAX_ITER, 50, 0.1), 3, cv2.KMEANS_PP_CENTERS)
    return c


# ---- the wall's measures
WL = lab(wall)
Lw = WL[..., 0]
fa = np.polyfit(Lw.ravel()[::5], WL[..., 1].ravel()[::5], 1)
fb = np.polyfit(Lw.ravel()[::5], WL[..., 2].ravel()[::5], 1)
J = joints(wall)
# the grid: H4's method (the wall's own joints as an RGBA overlay of the wall's pixels), with H3's traced grid for this crop added
# (H3/grout_overlay.png, Lab x 560-1000, y 200-883 at 2 px per Lab px: rows 692.5-1187.5, upscaled x2), since joints() alone
# finds only parts of the joints here
g3 = cv2.imread(os.path.join(HERO, "H3", "grout_overlay.png"), cv2.IMREAD_UNCHANGED)
a3 = g3[692:1188, :, 3].astype(np.float32) / 255
a3 = cv2.resize(a3, (W, H), interpolation=cv2.INTER_LINEAR)
Jgrid = a3 > 0.5
Jsoft = np.maximum(np.clip(cv2.GaussianBlur(J.astype(np.float32), (0, 0), 1.2) * 1.5, 0, 1), np.clip(cv2.GaussianBlur(a3, (0, 0), 1.0), 0, 1))
_light = Jgrid & (cv2.cvtColor(wall, cv2.COLOR_BGR2GRAY) > 150)
GROUT = np.median(wall[_light].astype(np.float32), axis=0) * 0.8          # the joints' own tone where they cross white glaze
grout_rgb = np.broadcast_to(GROUT, wall.shape).astype(np.float32)
cv2.imwrite(os.path.join(H7, "palace_grout_overlay.png"), np.dstack([grout_rgb.round().astype(np.uint8), (Jsoft * 255).round().astype(np.uint8)]))
# the glaze's white level: the 95th percentile of L in ~1/2-tile windows (approximated by a max filter on a blurred L), smoothed
Lb = cv2.GaussianBlur(Lw, (0, 0), 3)
white = cv2.dilate(Lb, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (181, 181)))
white = cv2.GaussianBlur(white, (0, 0), 60)
glaze = np.clip(white / np.median(white), 0.96, 1.04)
wall_white = np.percentile(WL.reshape(-1, 3), 95, axis=0)
pal = palette(wall)
Lsorted = np.sort(Lw.ravel())
# the wall's colour by lightness rank: 256 bins of the wall's pixels sorted by L, each bin's mean Lab (its own cobalt and cream)
_o = np.argsort(Lw.ravel())
LUT = np.stack([c.mean(0) for c in np.array_split(WL.reshape(-1, 3)[_o], 256)])


def match_L(L):
    """L's histogram matched to the wall's"""
    r = np.argsort(np.argsort(L.ravel()))
    q = (r / (r.size - 1) * (Lsorted.size - 1)).round().astype(np.int64)
    return Lsorted[q].reshape(L.shape)


def crop(src, fx0, fy0, fx1):
    """a 16:9 box from x fx0..fx1 (fractions of the width), top at fy0 (fraction of the height)"""
    h, w = src.shape[:2]
    x0, x1 = int(round(fx0 * w)), int(round(fx1 * w))
    ch = int(round((x1 - x0) * H / W))
    y0 = int(round(fy0 * h))
    assert y0 + ch <= h + 1, (fx0, fy0, fx1, y0 + ch, h)
    c = src[y0:y0 + ch, x0:x1]
    interp = cv2.INTER_AREA if c.shape[1] > W else cv2.INTER_CUBIC
    return cv2.resize(c, (W, H), interpolation=interp), [x0, y0, x1, y0 + ch]


def grout(im):
    return (im.astype(np.float32) * (1 - Jsoft[..., None]) + grout_rgb * Jsoft[..., None]).round().astype(np.uint8)


def azulejo(im, smooth=True):
    """the source as a painter would put it on tiles: local contrast, mid-tones lifted toward the glaze, four soft tone steps,
    each tone the wall's own colour at that lightness rank (LUT), the wall's glaze light, then the grout"""
    if smooth:   # a brush, not an engraver's hatching: an edge-keeping smooth first
        im = cv2.bilateralFilter(im, 9, 40, 5)
    L = lab(im)[..., 0]
    L8 = np.clip(L * 2.55, 0, 255).astype(np.uint8)
    L = cv2.createCLAHE(clipLimit=2.0, tileGridSize=(6, 6)).apply(L8).astype(np.float32) / 2.55
    p1, p99 = np.percentile(L, [1, 99.5])
    xs = np.clip((L - p1) / (p99 - p1), 0, 1)
    rk = np.argsort(np.argsort(L.ravel())).reshape(L.shape) / (L.size - 1)   # the lightness rank = the wall's tone share
    x = 0.65 * rk + 0.35 * xs
    n = 4
    k = np.minimum(np.floor(x * n), n - 1)
    f = x * n - k
    sm = np.clip((f - 0.3) / 0.4, 0, 1)
    xq = (k + sm * sm * (3 - 2 * sm)) / n
    q = np.clip((0.02 + 0.96 * xq) * 255, 0, 255)
    i0 = np.floor(q).astype(np.int32); i1 = np.minimum(i0 + 1, 255); t = (q - i0)[..., None]
    out = LUT[i0] * (1 - t) + LUT[i1] * t
    out[..., 0] = np.clip(out[..., 0] * glaze, 0, 100)
    return grout(bgr(out))


def chroma_lock(im):
    L = lab(im)
    a0 = np.polyval(fa, L[..., 0]); b0 = np.polyval(fb, L[..., 0])
    L[..., 1] = a0 + 0.3 * (L[..., 1] - a0)
    L[..., 2] = b0 + 0.3 * (L[..., 2] - b0)
    return grout(bgr(L))


def grade(im):
    L = lab(im)
    # saturation 0.88
    L[..., 1:] *= 0.88
    # a soft S-curve on L
    x = L[..., 0] / 100
    L[..., 0] = 100 * (x + 0.3 * x * (1 - x) * (2 * x - 1))
    # the white point 25 % toward the wall's glaze white (weighted by lightness)
    k = np.clip((L[..., 0] - 50) / 50, 0, 1)[..., None] * 0.25
    hi = np.percentile(L.reshape(-1, 3), 97, axis=0)
    L += k * (wall_white - hi)
    return bgr(L)


def palette_dE(im):
    Z = lab(im).reshape(-1, 3)[::11]
    return round(float(np.sqrt(((Z[:, None, :] - pal[None]) ** 2).sum(-1)).min(1).mean()), 2)


def joint_recall(im):
    """the share of the wall's traced grid (H3) with a joint line in the image within 6 px (4 px = 1 Lab px), before the overlay"""
    Ji = joints(im)
    Jd = cv2.dilate(Ji.astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_RECT, (13, 13))) > 0
    return round(float((Jgrid & Jd).sum() / max(1, Jgrid.sum())), 3)


ACT3 = [   # name, source, crop (fx0, fy0, fx1), the source's own look
    ("vista_terreiro", "sources/a3_vista_terreiro.jpg", (0.04, 0.0, 0.96), "painting"),
    ("illustration_1862", "sources/a3_illustration_1862.jpg", (0.0, 0.13, 0.62), "engraving"),
    ("festejos_1858", "sources/a3_festejos_1858.jpg", (0.0, 0.015, 0.985), "engraving"),
    ("plan_1756", "sources/a3_plan_1756.jpg", (0.27, 0.50, 0.78), "plan"),
    ("arrival_statue_1775", "sources/a3_arrival_statue_1775.jpg", (0.06, 0.15, 0.96), "drawing"),
]
AI = [("ai_take1", "takes/act3_ai_take1.jpg"), ("ai_take2", "takes/act3_ai_take2.jpg")]
ACT4 = [
    ("today_halun_9656", "sources/a4_today_halun_9656.jpg", (0.0, 0.20, 0.60)),
    ("today_halun_9660", "sources/a4_today_halun_9660.jpg", (0.0, 0.27, 0.70)),
    ("today_simoes_2010", "sources/a4_today_simoes_2010.jpg", (0.0, 0.43, 0.52)),
]

report = {"box_lab_px": list(BOX), "px_per_lab_px": S, "size_px": [W, H], "wall_palette_dE_self": palette_dE(wall),
          "wall_joint_px": int(J.sum()), "wall_grid_kept_6px_self": joint_recall(wall), "act3": {}, "act4": {}}
outs3, outs4 = [], []
for name, path, box, look in ACT3:
    src = cv2.imread(os.path.join(H7, path))
    c, px = crop(src, *box)
    o = azulejo(c, smooth=look in ("painting", "engraving", "drawing"))
    f = "act3_%s.jpg" % name
    cv2.imwrite(os.path.join(H7, f), o, [cv2.IMWRITE_JPEG_QUALITY, 92])
    report["act3"][name] = {"file": "H7/" + f, "from": "H7/" + path, "crop_src_px": px, "kind": "library",
                            "palette_dE_to_wall": palette_dE(o)}
    outs3.append((name, o))
for name, path in AI:
    src = cv2.imread(os.path.join(H7, path))
    c = cv2.resize(src, (W, H), interpolation=cv2.INTER_CUBIC)   # 1376 x 768 -> 1760 x 990 (the same 16:9 within 0.3 %)
    o = chroma_lock(c)
    f = "act3_%s.jpg" % name
    cv2.imwrite(os.path.join(H7, f), o, [cv2.IMWRITE_JPEG_QUALITY, 92])
    report["act3"][name] = {"file": "H7/" + f, "from": "H7/" + path, "kind": "ai", "palette_dE_to_wall": palette_dE(o),
                            "raw_palette_dE_to_wall": palette_dE(c), "wall_grid_kept_6px": joint_recall(c)}
    outs3.append((name, o))
for name, path, box in ACT4:
    src = cv2.imread(os.path.join(H7, path))
    c, px = crop(src, *box)
    o = grade(c)
    f = "act4_%s.jpg" % name
    cv2.imwrite(os.path.join(H7, f), o, [cv2.IMWRITE_JPEG_QUALITY, 92])
    report["act4"][name] = {"file": "H7/" + f, "from": "H7/" + path, "crop_src_px": px}
    outs4.append((name, o))
json.dump(report, open(os.path.join(H7, "h7_post.json"), "w"), indent=1)
print(json.dumps(report, indent=1))

# ---------------- the contact sheet: each candidate on the wall (the box pasted into the wall round it) ----------------
from PIL import Image, ImageDraw, ImageFont
CTX = (440.0, 470.0, 1120.0, 870.0)          # Lab px round the box, from the registered mosaic (2 px per Lab px)
mos = cv2.imread(os.path.join(SRC, "registered_2x.jpg"))
ctx = mos[int(CTX[1] * 2):int(CTX[3] * 2), int(CTX[0] * 2):int(CTX[2] * 2)].copy()
bx0, by0 = int(round((BOX[0] - CTX[0]) * 2)), int(round((BOX[1] - CTX[1]) * 2))
bw_, bh_ = int(round((BOX[2] - BOX[0]) * 2)), int(round((BOX[3] - BOX[1]) * 2))
feather = np.ones((bh_, bw_), np.float32)
e = 8
ramp = np.linspace(0, 1, e)
feather[:e] *= ramp[:, None]; feather[-e:] *= ramp[::-1, None]; feather[:, :e] *= ramp[None]; feather[:, -e:] *= ramp[None, ::-1]


def on_wall(im, outline=False):
    c = ctx.copy()
    p = cv2.resize(im, (bw_, bh_), interpolation=cv2.INTER_AREA).astype(np.float32)
    r = c[by0:by0 + bh_, bx0:bx0 + bw_].astype(np.float32)
    c[by0:by0 + bh_, bx0:bx0 + bw_] = (r * (1 - feather[..., None]) + p * feather[..., None]).round().astype(np.uint8)
    if outline:
        cv2.rectangle(c, (bx0, by0), (bx0 + bw_, by0 + bh_), (0, 200, 255), 3)
    return c


PICK3, ALT3, PICK4 = "ai_take1", "vista_terreiro", "today_halun_9656"
SRCJ = json.load(open(os.path.join(H7, "sources", "SOURCES.json"), encoding="utf-8"))
lic = {os.path.basename(f["file"]): f for f in SRCJ["files"]}
TW, TH, LH = 680, 400, 124
try:
    F1 = ImageFont.truetype(r"C:\Windows\Fonts\arialbd.ttf", 19); F2 = ImageFont.truetype(r"C:\Windows\Fonts\arial.ttf", 15)
    F0 = ImageFont.truetype(r"C:\Windows\Fonts\arialbd.ttf", 30)
except OSError:
    F1 = F2 = F0 = ImageFont.load_default()


def tile(im, title, lines, mark=None):
    t = Image.new("RGB", (TW, TH + LH), (250, 248, 244))
    t.paste(Image.fromarray(cv2.cvtColor(cv2.resize(im, (TW, TH), interpolation=cv2.INTER_AREA), cv2.COLOR_BGR2RGB)), (0, 0))
    d = ImageDraw.Draw(t)
    if mark:
        d.rectangle([0, 0, TW - 1, TH + LH - 1], outline=(214, 150, 0), width=8)
        d.rectangle([0, 0, 16 + d.textlength(mark, font=F1), 34], fill=(214, 150, 0))
        d.text((8, 6), mark, font=F1, fill=(255, 255, 255))
    d.text((10, TH + 6), title, font=F1, fill=(20, 30, 60))
    import textwrap
    out = []
    for l in lines:
        out += textwrap.wrap(l, 86) or [""]
    for i, l in enumerate(out[:5]):
        d.text((10, TH + 32 + i * 18), l, font=F2, fill=(60, 60, 70))
    return t


def section(title, tiles):
    rows = (len(tiles) + 2) // 3
    sec = Image.new("RGB", (3 * TW + 40, 56 + rows * (TH + LH + 10)), (255, 255, 255))
    ImageDraw.Draw(sec).text((10, 12), title, font=F0, fill=(20, 30, 60))
    for i, t in enumerate(tiles):
        sec.paste(t, (10 + (i % 3) * (TW + 10), 56 + (i // 3) * (TH + LH + 10)))
    return sec


why3 = "keeps the panel's own tile grid, crack and figures in place: the wall itself seems rebuilt (Pombaline arcades, arch, statue)"
why3b = "best library view: frontal from the river, the whole arcaded square, arch and domed towers; free (public domain)"
why4 = "sharpest frontal view from the river; the arch, the statue and the arcades fill the box at the act-3 framing"
T0 = [tile(on_wall(wall, outline=True), "The wall now (the palace's region outlined)", ["Lab x 560-1000, y 546.25-793.75 (16:9); the act-3 and act-4 box",
       "act 1 = this; the candidates below replace the box"]),
      tile(wall, "The palace crop itself (H6/inputs/h6_palace_mosaic.jpg)", ["1760 x 990 (4 px per Lab px)"])]
T3 = []
for name, path, box, look in ACT3:
    f = lic[os.path.basename(path)]
    m = "ALTERNATIVE · best library" if name == ALT3 else None
    T3.append(tile(on_wall(outs3[[n for n, _ in outs3].index(name)][1]), "Library · " + f["title"][:52],
                   [f["licence"] + " · " + f["author"][:40] + " · " + f["date"][:24],
                    ("why: " + why3b) if m else "recoloured by code (palette lock to the wall + its grout)",
                    "palette dE to the wall %.2f (the wall's own 6.54)" % report["act3"][name]["palette_dE_to_wall"]], m))
for name, path in AI:
    m = "MOST STRIKING · act 3" if name == PICK3 else None
    r = report["act3"][name]
    T3.append(tile(on_wall(outs3[[n for n, _ in outs3].index(name)][1]), "AI draft · Nano Banana 2.1, 1K · %s" % name.replace("ai_", ""),
                   [("why: " + why3) if m else ("the palace crop + the library Vista as a layout reference" if name == "ai_take2" else "the palace crop alone"),
                    ("" if m else "its own finer tile grid: doubles the wall's grout" if name == "ai_take2" else ""),
                    "grid kept %.0f %% (the wall's own %.0f %%) · palette dE %.2f" % (100 * r["wall_grid_kept_6px"], 100 * report["wall_grid_kept_6px_self"], r["palette_dE_to_wall"])], m))
T4 = []
for name, path, box in ACT4:
    f = lic[os.path.basename(path)]
    m = "MOST STRIKING · act 4" if name == PICK4 else None
    T4.append(tile(on_wall(outs4[[n for n, _ in outs4].index(name)][1]), "Photo · " + f["title"][:56],
                   [f["licence"] + " · " + f["author"][:44], ("why: " + why4) if m else f["note"],
                    "a gentle grade only (sat 0.88, soft S-curve, white 25 % to the glaze)"], m))
secs = [section("H7 · the city through time at the palace's region (E3 acts 3-4) · drafts, 2026-11-28", T0),
        section("Act 3 · the Pombaline rebuilding (a repaint in the panel's look)", T3),
        section("Act 4 · today (a photo crossfade)", T4)]
sheet = Image.new("RGB", (secs[0].width, sum(s.height for s in secs)), (255, 255, 255))
y = 0
for s_ in secs:
    sheet.paste(s_, (0, y)); y += s_.height
sheet.save(os.path.join(H7, "contact.png"), optimize=True)
report["contact"] = {"file": "H7/contact.png", "size_px": list(sheet.size), "picks": {"act3": PICK3, "act3_library": ALT3, "act4": PICK4}}
json.dump(report, open(os.path.join(H7, "h7_post.json"), "w"), indent=1)
print("contact", sheet.size)
