"""H3 · the palace column in four filled depth layers.
usage: python -I h3_layers.py <hero_dir> <work_dir>
Boundaries are hand polylines (Lab px relative to the crop), the skyline snapped to the ink per column; holes behind
each layer are filled by mirroring the layer's own painting across its lower edge, then OpenCV inpainting (Telea) for
what the mirror cannot reach; the fill's seam is blended.
"""
import cv2, numpy as np, sys, os, json
from scipy.ndimage import median_filter
HERO, WORK = sys.argv[1:3]
OUT = os.path.join(HERO, "H3"); os.makedirs(OUT, exist_ok=True)
S = 2
CROP = dict(x0=560, y0=200, x1=1000, y1=883)
crop = cv2.imread(os.path.join(WORK, "crop_2x.png"))
H, W = crop.shape[:2]
xs = np.arange(W) / S  # Lab px rel. the crop, per 2x column

# ---- the tile grid stays on the wall: find the grout lines, take them out of the layers, give them back as one overlay
g0 = cv2.cvtColor(crop, cv2.COLOR_BGR2GRAY)
def grout_paths(axis):
    # axis 0: vertical lines (x positions), 1: horizontal lines
    k = (17, 1) if axis == 0 else (1, 17)
    bh = cv2.morphologyEx(g0, cv2.MORPH_BLACKHAT, cv2.getStructuringElement(cv2.MORPH_RECT, k)).astype(np.float32)
    prof = bh.mean(axis=0 if axis == 0 else 1)
    prof = cv2.GaussianBlur(prof.reshape(1, -1), (0, 0), 2).ravel()
    n = len(prof); peaks = []
    for i in np.argsort(-prof):
        if prof[i] < prof.mean() + 1.2 * prof.std(): break
        if all(abs(i - p) > 150 for p in peaks):
            peaks.append(int(i))
    paths = []
    L = H if axis == 0 else W
    for p in sorted(peaks):
        path = np.zeros(L, np.float32)
        for t in range(L):
            a, b = max(p - 9, 0), min(p + 10, n)
            seg = bh[t, a:b] if axis == 0 else bh[a:b, t]
            path[t] = a + np.argmax(seg) if seg.max() > 6 else p
        path = cv2.GaussianBlur(median_filter(path, 31, mode='nearest').reshape(1, -1).astype(np.float32), (0, 0), 6).ravel()
        paths.append(path)
    return paths, bh
vpaths, bhv = grout_paths(0)
hpaths, bhh = grout_paths(1)
gm = np.zeros((H, W), np.float32)
yyg, xxg = np.mgrid[0:H, 0:W].astype(np.float32)
for pth in vpaths:
    d = np.abs(xxg - pth[:, None]); gm = np.maximum(gm, np.clip(1 - (d - 2.5) / 1.5, 0, 1))
for pth in hpaths:
    d = np.abs(yyg - pth[None, :]); gm = np.maximum(gm, np.clip(1 - (d - 2.5) / 1.5, 0, 1))
grout_alpha = gm
crop_orig = crop.copy()
crop = cv2.inpaint(crop, (gm > 0.05).astype(np.uint8) * 255, 4, cv2.INPAINT_TELEA)
go_ = np.dstack([crop_orig, (grout_alpha * 255).astype(np.uint8)]); go_[go_[..., 3] == 0] = 0
cv2.imwrite(os.path.join(OUT, "grout_overlay.png"), go_, [cv2.IMWRITE_PNG_COMPRESSION, 9])
cv2.imwrite(os.path.join(WORK, "crop_clean_2x.png"), crop)
print("grout lines: vertical", len(vpaths), "horizontal", len(hpaths))

def poly_y(pts):
    p = np.array(pts, np.float32)
    return np.interp(xs, p[:, 0], p[:, 1]) * S

SKY = [(0, 140), (20, 148), (60, 145), (100, 165), (125, 170), (160, 160), (200, 172), (222, 195), (228, 150), (245, 110),
       (270, 85), (310, 75), (335, 55), (345, 35), (440, 30)]
B2 = [(0, 414), (60, 414), (70, 418), (120, 416), (160, 410), (230, 404), (236, 396), (320, 398), (330, 418), (345, 412),
      (395, 410), (400, 402), (440, 402)]
B3 = [(0, 484), (440, 484)]

# ink density (blue strokes on the glaze), for snapping the skyline to the roofs
g = cv2.cvtColor(crop, cv2.COLOR_BGR2GRAY).astype(np.float32)
bgl = cv2.GaussianBlur(cv2.morphologyEx(g, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (25, 25))), (0, 0), 6)
ink = np.clip((bgl - g) / 50.0, 0, 1)
dens = cv2.GaussianBlur(ink, (0, 0), 3)
sky = poly_y(SKY)
snap = sky.copy()
for x in range(W):
    a, b = int(max(sky[x] - 24, 0)), int(min(sky[x] + 18, H - 1))
    col = dens[a:b, x]
    hit = np.where(col > 0.18)[0]
    if len(hit):
        snap[x] = a + hit[0]
snap = cv2.GaussianBlur(cv2.medianBlur(snap.astype(np.float32).reshape(1, -1), 5), (0, 0), 1.2).ravel()
bnds = [snap, poly_y(B2), poly_y(B3)]

yy = np.arange(H)[:, None].astype(np.float32)
def below(b, soft=1.2):   # 1 below the boundary, a soft edge
    return np.clip((yy - b[None, :]) / soft + 0.5, 0, 1)

names = ["sky", "far_city", "palace", "quay"]
# from Depth Anything V2 Small on the grout-free, light-flattened crop: band means 0.463 / 0.580 / 0.714 / 0.853, mapped linearly to 0-4 cm
depth_cm = [0.0, 1.2, 2.6, 4.0]
cover = [None] * 4
BAND = 40 * S  # how far each layer is filled under its lower edge (Lab 40 px ~ 5 cm; the widest reveal at 3.6 cm is far less)
layers = []
for i in range(4):
    top = below(bnds[i - 1]) if i > 0 else np.ones((H, W), np.float32)
    if i < 3:
        lo = bnds[i]
        own = top * (1 - below(lo))
        # fill under the lower edge: mirror the layer's own pixels across the edge, per column
        fill = crop.copy()
        ext = np.zeros((H, W), np.float32)
        for x in range(W):
            e = int(round(lo[x]))
            for d in range(0, BAND):
                yd, ys_ = e + d, e - 1 - d
                if yd >= H: break
                if ys_ < 0: ys_ = 0
                fill[yd, x] = crop[ys_, x]
                ext[yd, x] = 1.0
        # where the mirror pulled pixels from a layer above this one (thin layers), let inpainting take over
        src_bad = np.zeros((H, W), np.uint8)
        if i > 0:
            up = bnds[i - 1]
            for x in range(W):
                e = int(round(lo[x])); thick = e - up[x]
                if thick < BAND:
                    a = int(e + max(thick, 0)); src_bad[a:min(e + BAND, H), x] = 255
        if src_bad.any():
            fill = cv2.inpaint(fill, src_bad, 5, cv2.INPAINT_TELEA)
        # soften the mirrored band a touch so it reads as the layer continuing, not a reflection
        blur = cv2.GaussianBlur(fill, (0, 0), 1.0)
        fade = np.clip((yy - lo[None, :]) / (BAND * 0.6), 0, 1)[..., None]
        fill = (fill * (1 - 0.5 * fade) + blur * (0.5 * fade)).astype(np.uint8)
        col = np.where((below(lo) > 0.5)[..., None], fill, crop)
        alpha = np.clip(own + ext * top * (below(lo) > 0.01), 0, 1)
        if i == 0:
            alpha = np.ones((H, W), np.float32)   # the back layer is the whole crop (the wall itself, 0 cm)
    else:
        col = crop.copy(); alpha = top
    rgba = np.dstack([col, (alpha * 255).astype(np.uint8)])
    ys_, xs_ = np.where(alpha > 0.004)
    y0, y1 = int(ys_.min()), int(ys_.max()) + 1
    y0 -= y0 % S; y1 += (-y1) % S
    rgba = rgba[y0:y1]
    rgba[rgba[..., 3] == 0] = 0
    fn = "layer_%d_%s.png" % (i, names[i])
    cv2.imwrite(os.path.join(OUT, fn), rgba, [cv2.IMWRITE_PNG_COMPRESSION, 9])
    layers.append(dict(order=i, name=names[i], file=fn, depth_cm=depth_cm[i],
                       box_lab_px=dict(x0=CROP["x0"], y0=CROP["y0"] + y0 / S, x1=CROP["x1"], y1=CROP["y0"] + y1 / S),
                       size_px=[int(rgba.shape[1]), int(rgba.shape[0])], bytes=os.path.getsize(os.path.join(OUT, fn))))
    print(fn, rgba.shape, layers[-1]["box_lab_px"])

# review: the layers pulled apart (each offset by its depth as if seen from 35 degrees left and above), and the boundaries
def comp(shift_px_per_cm):
    acc = np.zeros((H, W, 3), np.float32)
    for L in layers:
        im = cv2.imread(os.path.join(OUT, L["file"]), cv2.IMREAD_UNCHANGED).astype(np.float32)
        y0 = int((L["box_lab_px"]["y0"] - CROP["y0"]) * S)
        full = np.zeros((H, W, 4), np.float32); full[y0:y0 + im.shape[0]] = im
        dx = L["depth_cm"] * shift_px_per_cm
        M = np.float32([[1, 0, dx], [0, 1, dx * 0.6]])
        full = cv2.warpAffine(full, M, (W, H), borderMode=cv2.BORDER_CONSTANT)
        a = full[..., 3:4] / 255
        acc = full[..., :3] * a + acc * (1 - a)
    go = cv2.imread(os.path.join(OUT, "grout_overlay.png"), cv2.IMREAD_UNCHANGED).astype(np.float32)
    a = go[..., 3:4] / 255
    acc = go[..., :3] * a + acc * (1 - a)
    return acc.astype(np.uint8)
lines = crop.copy()
for b, c in zip(bnds, [(0, 0, 255), (0, 200, 0), (255, 0, 0)]):
    pts = np.int32(np.c_[np.arange(W), b])
    cv2.polylines(lines, [pts], False, c, 2)
px_cm = 7.6 * S
rev = np.hstack([lines, comp(-px_cm * 0.5), comp(px_cm * 0.5)])
cv2.imwrite(os.path.join(WORK, "layers_review.png"), cv2.resize(rev, None, fx=0.5, fy=0.5, interpolation=cv2.INTER_AREA))
json.dump(dict(crop_lab_px=CROP, px_per_lab_px=S, layers=layers,
               grout_overlay=dict(file="grout_overlay.png", box_lab_px=CROP, size_px=[W, H], draw="last, on top of every layer, never offset: the tile grid stays fixed on the wall while the painting moves behind the glaze", lines=dict(vertical=len(vpaths), horizontal=len(hpaths))),
               note="order 0 = back. Every layer spans the crop's full width; its box gives the rows it covers. depth_cm = how far in front of the wall plane the layer floats; the back layer (sky) is the wall itself at 0 cm and is opaque. Each upper layer is filled 40 Lab px under its lower edge, so offsets up to the layers' 4 cm never open a hole."),
          open(os.path.join(OUT, "layers.json"), "w"), indent=1)
print("layers done")
