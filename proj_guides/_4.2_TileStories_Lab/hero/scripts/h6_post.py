"""H6 post (run 2): the repaints' measures, the cover patch file, the contact sheets.

Colour back (Nano Banana Pro, 6 takes; input = study 6's palace crop from the mosaic, Lab x 560-1000, y 546.25-793.75 at 4 px/Lab px):
- each take resized to the input's frame; registration = edge recall: the share of the input's ink edges (Canny) with a take edge
  within 3 px (1 = every line kept in place), plus the ECC translation that best aligns them;
- changed: the share of pixels whose colour moved by dE76 > 20 (how much was repainted), and inside the palace band (Lab y 596-724).
Cover patch (Nano Banana 2.1, 4 takes; input = the Commons crop round the church's Door shape, Lab x 988-1148, y 636-756 at 4 px/Lab px):
- each take aligned to the input by ECC (affine) on the area outside the door; kept: dE76 outside the door (dilated 12 px) between the
  aligned take and the input (small = nothing else changed); door gone: the door area's mean lightness against the ring round it
  (0 = as light as the wall); the patch is colour-mapped onto the wall (a 2nd-order RGB fit on the area outside the door, take -> the
  mosaic) and cut to the door + 3 Lab px, feathered 2 Lab px: seam = the mean dE76 across the patch's edge on the wall.
Usage: python -I h6_post.py <work_dir> [<best cover take, e.g. take3>]
"""
import sys, os, json, glob
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, mosaic_crop, cv2, np

WORK = sys.argv[1]
OUT = os.path.join(HERO, "H6")
TK = os.path.join(OUT, "takes")
os.makedirs(TK, exist_ok=True)


def lab(im):
    return cv2.cvtColor(im.astype(np.float32) / 255, cv2.COLOR_BGR2LAB)


def de(a, b):
    return np.sqrt(((lab(a) - lab(b)) ** 2).sum(axis=2))


def edges(im):
    g = cv2.GaussianBlur(cv2.cvtColor(im, cv2.COLOR_BGR2GRAY), (0, 0), 1.5)
    return cv2.Canny(g, 40, 110) > 0


def recall(e_in, e_tk, tol=3):
    d = cv2.dilate(e_tk.astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * tol + 1, 2 * tol + 1))) > 0
    return float((e_in & d).sum() / max(1, e_in.sum()))


def polyfit(src, dst, m):
    A = src[m].astype(np.float64) / 255
    B = dst[m].astype(np.float64) / 255
    f = lambda A: np.hstack([A, A ** 2, A[:, [0]] * A[:, [1]], A[:, [1]] * A[:, [2]], A[:, [0]] * A[:, [2]], np.ones((len(A), 1))])
    c, *_ = np.linalg.lstsq(f(A), B, rcond=None)
    return lambda im: (np.clip(f(im.reshape(-1, 3).astype(np.float64) / 255) @ c, 0, 1).reshape(im.shape) * 255).round().astype(np.uint8)


def label(im, t, col=(0, 0, 0)):
    bar = np.full((28, im.shape[1], 3), 255, np.uint8)
    cv2.putText(bar, t, (6, 20), cv2.FONT_HERSHEY_SIMPLEX, 0.5, col, 1, cv2.LINE_AA)
    return np.vstack([bar, im])


inp = json.load(open(os.path.join(WORK, "h6_inputs.json")))
res = {"colour": {}, "cover": {}}

# ---------- colour back ----------
P2 = inp["palace_mosaic_lab_px"]
cin = cv2.imread(os.path.join(WORK, "h6_palace_mosaic.jpg"))
H, W = cin.shape[:2]
e_in = edges(cin)
band = slice(int((596 - P2[1]) * 4), int((724 - P2[1]) * 4))
tiles = []
for f in sorted(glob.glob(os.path.join(WORK, "h6_colour_take*.jpg"))):
    t = int(f.split("take")[1].split(".")[0])
    raw = cv2.imread(f)
    cv2.imwrite(os.path.join(TK, "colour_take%d.jpg" % t), raw, [cv2.IMWRITE_JPEG_QUALITY, 92])
    tk = cv2.resize(raw, (W, H), interpolation=cv2.INTER_AREA)
    e_tk = edges(tk)
    g0 = cv2.GaussianBlur(cv2.cvtColor(cin, cv2.COLOR_BGR2GRAY), (0, 0), 2).astype(np.float32)
    g1 = cv2.GaussianBlur(cv2.cvtColor(tk, cv2.COLOR_BGR2GRAY), (0, 0), 2).astype(np.float32)
    sh, rs = cv2.phaseCorrelate(g0, g1)
    d = de(tk, cin)
    r = {"file": "H6/takes/colour_take%d.jpg" % t, "size_px": [raw.shape[1], raw.shape[0]],
         "edge_recall_3px": round(recall(e_in, e_tk), 3), "edge_recall_3px_palace_band": round(recall(e_in[band], e_tk[band]), 3),
         "shift_px_at_4x": [round(sh[0], 1), round(sh[1], 1)], "repainted_share_dE20": round(float((d > 20).mean()), 3),
         "repainted_share_dE20_palace_band": round(float((d[band] > 20).mean()), 3)}
    res["colour"]["take%d" % t] = r
    small = cv2.resize(tk, (560, 315), interpolation=cv2.INTER_AREA)
    tiles.append(label(small, "take %d: lines kept %.0f %% (band %.0f %%), repainted %.0f %%" % (
        t, 100 * r["edge_recall_3px"], 100 * r["edge_recall_3px_palace_band"], 100 * r["repainted_share_dE20"])))
base = cv2.resize(cin, (560, 315), interpolation=cv2.INTER_AREA)
ref = cv2.imread(os.path.join(WORK, "paco_hero.jpg"))
ref = cv2.resize(ref, (560, 315), interpolation=cv2.INTER_AREA)
tiles = [label(base, "the wall: Lab x 560-1000, y 546-794 (the input)"), label(ref, "reference: paco_hero (Dirk Stoop, c. 1662)")] + tiles
while len(tiles) % 2:
    tiles.append(np.full_like(tiles[0], 255))
gap = lambda h: np.full((h, 10, 3), 255, np.uint8)
rows = [np.hstack([tiles[i], gap(tiles[i].shape[0]), tiles[i + 1]]) for i in range(0, len(tiles), 2)]
sheet_colour = np.vstack([np.vstack([r, np.full((8, r.shape[1], 3), 255, np.uint8)]) for r in rows])

# ---------- cover patch ----------
D = inp["door_crop_lab_px"]
din = cv2.imread(os.path.join(WORK, "h6_door.jpg"))
dm = cv2.imread(os.path.join(WORK, "h6_door_mask.png"), cv2.IMREAD_GRAYSCALE) > 127
h, w = din.shape[:2]
k = lambda r: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))
outside = ~(cv2.dilate(dm.astype(np.uint8), k(12)) > 0)
ring = (cv2.dilate(dm.astype(np.uint8), k(24)) > 0) & outside
wall4 = mosaic_crop(*D, 4)
cut = cv2.dilate(dm.astype(np.uint8), k(12)).astype(np.float32)                 # door + 3 Lab px
alpha = cv2.GaussianBlur(cut, (0, 0), 4)                                          # feather ~2 Lab px
alpha = np.clip(alpha * 1.6, 0, 1)
ctiles = [label(cv2.resize(wall4, (400, 300)), "the wall round the church's Door"), label(cv2.resize(din, (400, 300)), "input (Commons crop)")]
best_cover = None
for f in sorted(glob.glob(os.path.join(WORK, "h6_cover_take*.jpg"))):
    t = int(f.split("take")[1].split(".")[0])
    raw = cv2.imread(f)
    cv2.imwrite(os.path.join(TK, "cover_take%d.jpg" % t), raw, [cv2.IMWRITE_JPEG_QUALITY, 92])
    tk = cv2.resize(raw, (w, h), interpolation=cv2.INTER_AREA)
    warp = np.eye(2, 3, dtype=np.float32)
    try:
        _, warp = cv2.findTransformECC(cv2.cvtColor(din, cv2.COLOR_BGR2GRAY).astype(np.float32), cv2.cvtColor(tk, cv2.COLOR_BGR2GRAY).astype(np.float32),
                                       warp, cv2.MOTION_AFFINE, (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 200, 1e-5), outside.astype(np.uint8), 5)
    except cv2.error:
        pass
    al = cv2.warpAffine(tk, warp, (w, h), flags=cv2.INTER_LINEAR | cv2.WARP_INVERSE_MAP, borderMode=cv2.BORDER_REPLICATE)
    d_out = de(al, din)[outside]
    L_al = lab(al)[..., 0]
    gone = float(abs(L_al[dm].mean() - L_al[ring].mean()))
    gone0 = float(abs(lab(din)[..., 0][dm].mean() - lab(din)[..., 0][ring].mean()))
    m = polyfit(al, wall4, outside)
    mapped = m(al)
    comp = (wall4 * (1 - alpha[..., None]) + mapped * alpha[..., None]).round().astype(np.uint8)
    edge = (cv2.dilate(cut.astype(np.uint8), k(3)) > 0) & ~(cv2.erode(cut.astype(np.uint8), k(3)) > 0)
    gx = cv2.Sobel(cv2.cvtColor(comp, cv2.COLOR_BGR2GRAY).astype(np.float32), cv2.CV_32F, 1, 0)
    gy = cv2.Sobel(cv2.cvtColor(comp, cv2.COLOR_BGR2GRAY).astype(np.float32), cv2.CV_32F, 0, 1)
    gm = np.hypot(gx, gy)
    seam = float(gm[edge].mean() / (gm[ring].mean() + 1e-6))
    inside_vs_ring_dE = float(np.linalg.norm(lab(comp)[dm].mean(0) - lab(comp)[ring].mean(0)))
    r = {"file": "H6/takes/cover_take%d.jpg" % t, "kept_outside_dE76_mean": round(float(d_out.mean()), 2),
         "kept_outside_dE76_p95": round(float(np.percentile(d_out, 95)), 2), "door_gone_L_gap": round(gone, 1), "door_L_gap_before": round(gone0, 1),
         "on_wall_patch_vs_ring_dE76": round(inside_vs_ring_dE, 2), "on_wall_seam_gradient_ratio": round(seam, 2),
         "ecc_affine": [[round(float(v), 4) for v in row] for row in warp]}
    res["cover"]["take%d" % t] = r
    np.save(os.path.join(WORK, "cover_comp%d.npy" % t), comp)
    ctiles.append(label(cv2.resize(comp, (400, 300)), "take %d on the wall: gap %.1f, seam %.2f" % (t, gone, seam)))
# the best cover: the door gone (small L gap), nothing else changed, the smallest seam
sc = {k_: v["door_gone_L_gap"] / 10 + v["kept_outside_dE76_mean"] / 5 + abs(v["on_wall_seam_gradient_ratio"] - 1) + v["on_wall_patch_vs_ring_dE76"] / 10
      for k_, v in res["cover"].items()}
best_cover = min(sc, key=sc.get)
res["cover_best_by_score"] = best_cover
if len(sys.argv) > 2:                     # the eye overrides the score (named in READY.json with why)
    best_cover = sys.argv[2]
res["cover_score"] = {k_: round(v, 3) for k_, v in sc.items()}
res["cover_best"] = best_cover
bt = int(best_cover[4:])
comp = np.load(os.path.join(WORK, "cover_comp%d.npy" % bt))
# the patch file: RGBA at 2x Lab px over the Door box + 4 Lab px (Lab x 1046-1090, y 664-728)
bx = (1046, 664, 1090, 728)
x0, y0, x1, y1 = [int(round((v - o) * 4)) for v, o in zip(bx, (D[0], D[1], D[0], D[1]))]
pc = cv2.resize(comp[y0:y1, x0:x1], ((bx[2] - bx[0]) * 2, (bx[3] - bx[1]) * 2), interpolation=cv2.INTER_AREA)
pa = cv2.resize(alpha[y0:y1, x0:x1], ((bx[2] - bx[0]) * 2, (bx[3] - bx[1]) * 2), interpolation=cv2.INTER_AREA)
cv2.imwrite(os.path.join(OUT, "door_cover.png"), np.dstack([pc, (pa * 255).round().astype(np.uint8)]))
res["cover_file"] = {"path": "H6/door_cover.png", "box_lab_px": list(bx), "size_px": [pc.shape[1], pc.shape[0]], "from": best_cover}
while len(ctiles) % 3:
    ctiles.append(np.full_like(ctiles[0], 255))
crow = [np.hstack([ctiles[i], gap(ctiles[i].shape[0]), ctiles[i + 1], gap(ctiles[i].shape[0]), ctiles[i + 2]]) for i in range(0, len(ctiles), 3)]
sheet_cover = np.vstack([np.vstack([r, np.full((8, r.shape[1], 3), 255, np.uint8)]) for r in crow])

Wd = max(sheet_colour.shape[1], sheet_cover.shape[1])
padw = lambda im: np.hstack([im, np.full((im.shape[0], Wd - im.shape[1], 3), 255, np.uint8)]) if im.shape[1] < Wd else im
head = lambda t: label(np.full((4, Wd, 3), 255, np.uint8), t)
snd = cv2.imread(os.path.join(OUT, "contact_sound.png"))
snd = padw(snd) if snd.shape[1] <= Wd else cv2.resize(snd, (Wd, int(snd.shape[0] * Wd / snd.shape[1])))
cv2.imwrite(os.path.join(OUT, "contact.png"), np.vstack([head("H6 colour back: Nano Banana Pro, 6 takes (resized to the input's frame)"), padw(sheet_colour),
                                                          head("H6 cover patch: Nano Banana 2.1, 4 takes, each colour-mapped and cut into the wall"), padw(sheet_cover),
                                                          head("H6 sound beds"), snd]))
json.dump(res, open(os.path.join(WORK, "h6_measures.json"), "w"), indent=1)
print(json.dumps(res, indent=1))
