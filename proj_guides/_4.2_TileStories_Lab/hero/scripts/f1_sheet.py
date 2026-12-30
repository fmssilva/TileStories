"""F1 · the D10 fire sheet: three fire/smoke flipbook takes, each made into a 12 fps atlas and played over the wall crop.
  a · CC0 remapped      Martin Jelinek «Fire FX - Burning Fire Animation» (OpenGameArt, CC0), 40 frames 81 x 123, amber LUT
  b · Mantaflow         f1_mantaflow.py frames (24 fps) -> 12 fps on twos, posterised + a brush pass
  c · AI-painted        f1_ai.py video (Omni 1.2 Flash 360p, on black) -> 12 fps, soft luma key, the smoke carried up as a thinning tail
  d · a + c             a's flame seated in c's smoke (c's flame keyed out), the same soft edges
usage: python f1_sheet.py <a_frames_dir> <b_frames_dir> <c_video> <out_dir F1/>
Writes F1/takes/<t>/atlas_<t>.png (8 x 4 cells of 256 px, 32 frames, RGBA straight), F1/takes/<t>/strip_<t>.png and F1/contact.png:
the references (dev04, BF-2 c) and each take composited on the wall crop at BF-2 c's three fire spots (frame 8 of 32).
"""
import sys, os, glob, re
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont

A_DIR, B_DIR, C_VID, OUT = sys.argv[1:5]
REPO = r"c:\Users\franc\Desktop\TileStories"
STUDY = os.path.join(REPO, "proj_guides", "domains", "wall-life", "study")
WALL = os.path.join(STUDY, "img", "bf", "bf_wall_crop.jpg")          # face_print_v2_a crop, 1600 x 900 (BF frames' base)
BF2C = os.path.join(STUDY, "img", "bf", "bf2_c.jpg")
DEV04 = os.path.join(STUDY, "refs_dev_30dez", "ref04.png")
CELL, COLS, ROWS, NF = 256, 8, 4, 32
# BF-2 c's fires (its 1376 px frame scaled to the 1600 px crop): base x, base y, flame height px
SPOTS = [(425, 505, 300), (975, 492, 340), (1160, 490, 260)]   # bases on the burning roofs; h = the spot's size
AMBER = np.array([255, 179, 71], np.float32)                          # the life token amber #FFB347 (valores.md)


def lut_fire(v):
    """v 0..1 -> deep ember red -> amber -> hot cream (RGB float 0..255)"""
    stops = [(0.0, (60, 14, 6)), (0.35, (170, 52, 14)), (0.65, tuple(AMBER)), (1.0, (255, 244, 214))]
    out = np.zeros(v.shape + (3,), np.float32)
    for (t0, c0), (t1, c1) in zip(stops, stops[1:]):
        m = (v >= t0) & (v <= t1)
        k = ((v - t0) / (t1 - t0))[m][:, None]
        out[m] = np.array(c0, np.float32) * (1 - k) + np.array(c1, np.float32) * k
    return out


def fit_cell(rgba):
    """RGBA uint8 -> a 256 x 256 cell, bottom-centred, scaled to fit"""
    h, w = rgba.shape[:2]; s = min(CELL / w, CELL / h)
    r = cv2.resize(rgba, (max(1, int(w * s)), max(1, int(h * s))), interpolation=cv2.INTER_LANCZOS4 if s > 1 else cv2.INTER_AREA)
    cell = np.zeros((CELL, CELL, 4), np.uint8)
    y0 = CELL - r.shape[0]; x0 = (CELL - r.shape[1]) // 2
    cell[y0:, x0:x0 + r.shape[1]] = r
    return cell


def take_a():
    files = sorted(glob.glob(os.path.join(A_DIR, "fire_1b_40_*.png")), key=lambda p: int(re.findall(r"_(\d+)\.png", p)[0]))
    idx = np.round(np.arange(NF) * (len(files) / NF)).astype(int) % len(files)   # 40 frames at 30 fps over 32 cells, looped
    ims = [np.array(Image.open(f).convert("RGBA")).astype(np.float32) for f in files]
    ys, xs = np.nonzero(np.max([im[..., 3] for im in ims], 0) > 10)            # the union box of every frame: the flame's base on the cell's floor
    cells = []
    for i in idx:
        im = ims[i][ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        lum = (im[..., :3] @ np.array([0.3, 0.55, 0.15], np.float32)) / 255
        rgb = lut_fire(np.clip(lum ** 1.6 * 0.9, 0, 1))                       # most of it amber and ember, the hot cream only at the core
        cells.append(fit_cell(np.dstack([rgb, np.clip(im[..., 3] * 1.7, 0, 255)]).clip(0, 255).astype(np.uint8)))
    return cells


def posterise(rgba, levels=5):
    rgb = rgba[..., :3].astype(np.float32); a = rgba[..., 3].astype(np.float32) / 255
    rgb = cv2.edgePreservingFilter(rgb.clip(0, 255).astype(np.uint8), flags=1, sigma_s=12, sigma_r=0.35).astype(np.float32)
    lum = rgb.max(2) / 255
    hot = np.maximum(np.clip((rgb[..., 0] - rgb[..., 2]) / 60, 0, 1), np.clip((lum - 0.5) / 0.2, 0, 1))   # flame: red over blue, or bright
    q = np.round(lum * levels) / levels
    heat = np.round(np.clip(rgb[..., 2] / 255 * 1.25, 0, 1) * levels) / levels   # the sim's flame saturates red and green: blue carries the heat
    fire = lut_fire(np.clip(heat * 0.85, 0, 1))                            # ember tips, an amber body, a little cream at the hottest
    smoke = np.dstack([q * 70 + 40, q * 62 + 36, q * 58 + 36])             # warm dark grey, lit from below
    col = fire * hot[..., None] + smoke * (1 - hot[..., None])
    a = np.maximum(a * hot, np.clip(a - 0.04, 0, 1) ** 0.45 * (1 - hot))   # thin sim smoke made dense enough to read on the glaze; its noise floor dropped
    aq = np.round(cv2.GaussianBlur(a, (0, 0), 1.2) * 6) / 6
    aq = cv2.GaussianBlur(aq, (0, 0), 0.8)                                 # soft step edges: the brush
    aq = aq * np.clip(np.linspace(0, 1, aq.shape[0])[:, None] / 0.2, 0, 1)  # the domain's top: faded, never a cut
    return np.dstack([col, aq * 255]).clip(0, 255).astype(np.uint8)


def take_b():
    files = sorted(glob.glob(os.path.join(B_DIR, "f_*.png")))
    files = files[::2][:NF]                                                 # 24 fps -> 12 fps on twos
    cells = []
    for f in files:
        im = np.array(Image.open(f).convert("RGBA"))
        cells.append(fit_cell(posterise(im)))
    return cells


def smooth(t):
    t = np.clip(t, 0, 1); return t * t * (3 - 2 * t)


def over_rgba(dst, src, cx, by, hpx):
    """straight-alpha 'over' of src onto dst (both float RGBA 0..255), src bottom centre at (cx, by), scaled to hpx tall"""
    s = hpx / src.shape[0]
    r = cv2.resize(src, (max(1, int(src.shape[1] * s)), max(1, int(hpx))), interpolation=cv2.INTER_AREA if s < 1 else cv2.INTER_LANCZOS4)
    x0, y0 = int(cx - r.shape[1] / 2), int(by - r.shape[0]); H, W = dst.shape[:2]
    xa, ya, xb, yb = max(0, x0), max(0, y0), min(W, x0 + r.shape[1]), min(H, y0 + r.shape[0])
    sub = r[ya - y0:yb - y0, xa - x0:xb - x0].clip(0, 255); d = dst[ya:yb, xa:xb]
    sa, da = sub[..., 3:4] / 255, d[..., 3:4] / 255
    oa = sa + da * (1 - sa)
    d[..., :3] = np.where(oa > 1e-4, (sub[..., :3] * sa + d[..., :3] * da * (1 - sa)) / np.maximum(oa, 1e-4), 0)
    d[..., 3:4] = oa * 255


def c_frames():
    """the Omni take at 12 fps, looped (the first 8 cells cross-fade from the frames after the end), BGR"""
    cap = cv2.VideoCapture(C_VID); fr = []
    while True:
        ok, f = cap.read()
        if not ok: break
        fr.append(f)
    fr = fr[::2]                                                            # 24 fps -> 12 fps: 48 frames
    L = min(8, len(fr) - NF)
    return [f if i >= L else (f * (i / L) + fr[NF + i] * (1 - i / L)).astype(np.uint8) for i, f in enumerate(fr[:NF])]


def c_canvas(f, smoke_only=False):
    """one Omni frame keyed (black = transparent), its painted roof dropped, its smoke carried up past the video's top as a
    blurred, stretched tail that thins to nothing, and every edge a soft radial falloff (no box). Returns float RGBA, the roof
    line on the bottom row."""
    h, w = f.shape[:2]; f = f[:int(h * 0.80), int(w * 0.18):int(w * 0.82)]
    rgb = cv2.cvtColor(f, cv2.COLOR_BGR2RGB).astype(np.float32)
    a = np.clip((rgb.max(2) - 10) / 255 * 3.2, 0, 1)
    hot = np.clip((rgb[..., 0] - rgb[..., 2] - 70) / 60, 0, 1)             # flame: orange far over blue; smoke: brown, close to grey
    if smoke_only: a = a * (1 - hot)
    nx = cv2.GaussianBlur(np.random.default_rng(1755).random((1, a.shape[1])).astype(np.float32), (0, 0), 9).ravel()
    fade = 0.05 + 0.22 * (nx - nx.min()) / (np.ptp(nx) + 1e-6)              # a ragged base, never a straight cut: the fire rises out of the roof
    a = a * smooth((1.0 - np.linspace(0, 1, a.shape[0])[:, None]) / fade[None, :])
    a = np.where(a < 0.06, 0, a)
    col = np.where(a[..., None] > 1e-3, rgb / np.maximum(a[..., None], 1e-3), 0)
    F = np.dstack([col, a * 255]).clip(0, 255)
    fh, fw = F.shape[:2]
    band = F[int(fh * 0.02):int(fh * 0.40)]                                 # the smoke under the video's cut top
    tail = cv2.GaussianBlur(cv2.resize(band, (fw, int(fh * 0.95))), (0, 0), 7)
    ty = np.linspace(0, 1, tail.shape[0])[:, None]
    tail[..., 3] *= smooth(ty * 1.2) * smooth((1 - ty) / 0.35)              # thins out upward to nothing; no edge where it meets the video
    canvas = np.zeros((int(fh * 1.55), fw, 4), np.float32)
    over_rgba(canvas, tail, fw / 2, tail.shape[0], tail.shape[0])
    Fs = F.copy(); Fs[..., 3] *= smooth(np.linspace(0, 1, fh)[:, None] / 0.40)   # the video's top dissolves into the tail
    over_rgba(canvas, Fs, fw / 2, canvas.shape[0], fh)
    yy = np.linspace(0, 1, canvas.shape[0])[:, None]; xx = np.linspace(-1, 1, fw)[None, :]
    r = np.sqrt(xx ** 2 + ((1 - yy) * 0.55) ** 2)                            # radial from the roof's centre, wider than tall
    canvas[..., 3] *= 1 - smooth((r - 0.55) / 0.45)
    return canvas


def take_c():
    return [fit_cell(c_canvas(f).astype(np.uint8)) for f in c_frames()]


def take_d(a_cells):
    """a's flame (the finer detail) seated in c's painted smoke, the same soft edges"""
    cells = []
    for k, f in enumerate(c_frames()):
        cv_ = c_canvas(f, smoke_only=True)
        fl = a_cells[k].astype(np.float32)
        ys, xs = np.nonzero(fl[..., 3] > 8)
        fl = fl[ys.min():, xs.min():xs.max() + 1]
        over_rgba(cv_, fl, cv_.shape[1] / 2, cv_.shape[0], cv_.shape[0] * 0.42)
        cells.append(fit_cell(cv_.clip(0, 255).astype(np.uint8)))
    return cells


def atlas(cells):
    at = np.zeros((ROWS * CELL, COLS * CELL, 4), np.uint8)
    for k, c in enumerate(cells[:NF]):
        at[(k // COLS) * CELL:(k // COLS + 1) * CELL, (k % COLS) * CELL:(k % COLS + 1) * CELL] = c
    return at


def over(base, rgba, cx, by, hpx):
    """draw rgba (straight alpha) on base (RGB float) with its bottom centre at (cx, by), scaled to hpx tall; clipped"""
    s = hpx / rgba.shape[0]
    r = cv2.resize(rgba, (int(rgba.shape[1] * s), int(rgba.shape[0] * s)), interpolation=cv2.INTER_LANCZOS4).astype(np.float32)
    x0, y0 = int(cx - r.shape[1] / 2), int(by - r.shape[0])
    H, W = base.shape[:2]
    xa, ya, xb, yb = max(0, x0), max(0, y0), min(W, x0 + r.shape[1]), min(H, y0 + r.shape[0])
    if xb <= xa or yb <= ya: return
    sub = r[ya - y0:yb - y0, xa - x0:xb - x0]; al = sub[..., 3:4] / 255
    base[ya:yb, xa:xb] = base[ya:yb, xa:xb] * (1 - al) + sub[..., :3] * al


def on_wall(cells, k, tall):
    """the takes at BF-2 c's spots, seated on the roofs, an amber glow on the tiles under each (the same for every take)"""
    base = np.array(Image.open(WALL).convert("RGB")).astype(np.float32)
    H, W = base.shape[:2]; yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    for x, y, h in SPOTS:
        g = np.exp(-(((xx - x) / (h * 0.55)) ** 2 + ((yy - y + h * 0.10) / (h * 0.38)) ** 2))
        base = base * (1 - 0.38 * g[..., None]) + AMBER * (0.38 * g[..., None])   # warm light thrown on the glaze
    for j, (x, y, h) in enumerate(SPOTS):
        over(base, cells[(k + 7 * j) % len(cells)], x, y, h * tall)          # each spot at its own phase
    return base.clip(0, 255).astype(np.uint8)


def label(img, text, size=34):
    d = ImageDraw.Draw(img)
    try: f = ImageFont.truetype("arial.ttf", size)
    except OSError: f = ImageFont.load_default()
    d.rectangle([0, 0, d.textlength(text, font=f) + 24, size + 18], fill=(20, 20, 26))
    d.text((12, 8), text, fill=(255, 235, 200), font=f)
    return img


A = take_a()
takes = {"a": ("a · CC0 remapped (Jelinek Fire FX, amber LUT) — fire only, no smoke in the pack", A, 0.6),
         "b": ("b · Mantaflow res 64, 12 fps on twos, posterised + brush — $0", take_b(), 1.25),
         "c": ("c · AI-painted (Omni 1.2 Flash 360p on black, soft key, smoke tail, looped) — $0.10", take_c(), 1.5),
         "d": ("d · a's flame in c's painted smoke, soft edges — $0", take_d(A), 1.5)}
W, H = 1600, 900
rows = []
ref = Image.new("RGB", (W * 2 + 20, H), (14, 14, 18))
d4 = Image.open(DEV04).convert("RGB"); d4 = d4.resize((W, int(d4.height * W / d4.width)))
ref.paste(d4, (0, (H - d4.height) // 2)); label(ref, "dev04 (target)")
b2 = Image.open(BF2C).convert("RGB").resize((W, int(768 * W / 1376)))
pane = Image.new("RGB", (W, H), (14, 14, 18)); pane.paste(b2, (0, (H - b2.height) // 2)); label(pane, "BF-2 c (default target)")
ref.paste(pane, (W + 20, 0)); rows.append(ref)
for t, (name, cells, tall) in takes.items():
    d = os.path.join(OUT, "takes", t); os.makedirs(d, exist_ok=True)
    Image.fromarray(atlas(cells), "RGBA").save(os.path.join(d, "atlas_%s.png" % t), optimize=True)
    row = Image.new("RGB", (W * 2 + 20, H), (14, 14, 18))
    row.paste(label(Image.fromarray(on_wall(cells, 8, tall)), name), (0, 0))
    strip = Image.new("RGB", (W, H), (34, 30, 30))                        # 8 frames on a dark ground, 2 rows of 4
    for i, k in enumerate(range(0, NF, 4)):
        c = Image.fromarray(cells[k], "RGBA").resize((380, 380))
        strip.paste(c, (10 + (i % 4) * 397, 60 + (i // 4) * 420), c)
    label(strip, "%s · frames 0, 4 … 28 of 32 (12 fps)" % t)
    strip.save(os.path.join(d, "strip_%s.png" % t))
    row.paste(strip, (W + 20, 0)); rows.append(row)
sheet = Image.new("RGB", (W * 2 + 20, len(rows) * (H + 20)), (8, 8, 10))
for i, r in enumerate(rows): sheet.paste(r, (0, i * (H + 20)))
sheet = sheet.resize((sheet.width // 2, sheet.height // 2), Image.LANCZOS)
sheet.save(os.path.join(OUT, "contact.png"), optimize=True)
print("F1 contact", sheet.size)
