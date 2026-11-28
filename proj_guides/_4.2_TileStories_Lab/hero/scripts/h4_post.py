"""H4 post (run 2): the judge's measures for each take, then the finish of the best one.

measure <work> <take.mp4> ...   -> <work>/h4_measures.json (merged), one row per take
finish  <work> <take.mp4>       -> hero/H4/: quay_living_draft_stacked.mp4, quay_living_draft_first.png, quay_grout_overlay.png, quay_mask.png

The frame (16:9, 1280 x 720) is study 6's quay crop from the mosaic: Lab x 380-800, y 646.75-883 (h4m_window.json); the quay band
(the living region) is Lab y 760-883, the frame's y 345-720.

Measures (each take decoded at 640 x 360; the wall = the uploaded frame, h4m_first_frame.jpg):
- frame0_dE / last_dE: dE76 mean, frame 0 (and the last frame) against the wall (no jump at the start, first = last asked);
- drift_px: the largest whole-frame shift of any frame against frame 0 (phase correlation; a locked-off camera stays ~0);
- grid_dL: the tile joints' steadiness: the mean |dL| on the joints (found on the wall: long thin dark lines) between each frame and
  frame 0, its worst frame (low = the grid holds);
- motion_band / motion_above: the mean per-pixel std of L over time inside the quay band and above it (the ask: the quay moves,
  the rest holds), and their ratio;
- palette_dE: the moving pixels' mean dE76 to the nearest of the wall's 10 palette colours (k-means on the wall), raw take;
- seam: dE76 of the last frame against frame 0 over the mean frame-to-frame dE76 (1 = no more a jump than a frame step).
"""
import sys, os, json, subprocess, re
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, cv2, np

MODE, WORK = sys.argv[1], sys.argv[2]
FF = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "..", "..")  # unused placeholder
FF = os.environ.get("HERO_FFMPEG")
win = json.load(open(os.path.join(WORK, "h4m_window.json")))
X0, Y0, X1, Y1 = win["window_lab_px"]
S = win["px_per_lab_px"]
BAND_Y = int(round((760 - Y0) * S))            # 345 at 720p
wall = cv2.imread(os.path.join(WORK, "h4m_first_frame.jpg"))


def decode(p, w, h):
    info = subprocess.run([FF, "-hide_banner", "-i", p], capture_output=True, text=True).stderr
    fps = float(re.search(r"([\d.]+) fps", info).group(1))
    raw = subprocess.run([FF, "-v", "error", "-i", p, "-an", "-f", "rawvideo", "-pix_fmt", "bgr24", "-s", "%dx%d" % (w, h), "-"],
                         capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.uint8).reshape(-1, h, w, 3), fps


def lab(im):
    return cv2.cvtColor(im.astype(np.float32) / 255, cv2.COLOR_BGR2LAB)


def de(a, b):
    return np.sqrt(((lab(a) - lab(b)) ** 2).sum(axis=-1))


def joints(im):
    """the tile joints: long thin dark lines (black-hat, then opened along each axis)"""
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


def measure(p):
    fr, fps = decode(p, 640, 360)
    w0 = cv2.resize(wall, (640, 360), interpolation=cv2.INTER_AREA)
    band = int(BAND_Y / 2)
    Ls = np.stack([lab(f)[..., 0] for f in fr])
    std = Ls.std(axis=0)
    g0 = cv2.cvtColor(fr[0], cv2.COLOR_BGR2GRAY).astype(np.float32)
    drift = max(np.hypot(*cv2.phaseCorrelate(g0, cv2.cvtColor(f, cv2.COLOR_BGR2GRAY).astype(np.float32))[0]) for f in fr[1:])
    J = joints(w0)
    gdl = [float(np.abs(Ls[i][J] - Ls[0][J]).mean()) for i in range(1, len(fr))]
    steps = [float(de(fr[i], fr[i - 1]).mean()) for i in range(1, len(fr))]
    pal = palette(w0)
    moving = std > 3
    if moving.sum() < 50:
        moving = std >= np.percentile(std, 95)
    pd = []
    for f in fr[::6]:
        L = lab(f)[moving]
        pd.append(float(np.sqrt(((L[:, None, :] - pal[None]) ** 2).sum(-1)).min(1).mean()))
    boats = {}
    bm = os.path.join(WORK, "h5_boat_mask.png")
    if os.path.exists(bm):   # H5's chip "only the boats move": the motion inside SAM 3's boats (dilated) against the rest of the quay band
        B = cv2.resize(cv2.imread(bm, cv2.IMREAD_GRAYSCALE), (640, 360), interpolation=cv2.INTER_NEAREST) > 127
        rest = np.zeros_like(B); rest[band:] = True; rest &= ~B
        boats = {"motion_boats": round(float(std[B].mean()), 2), "motion_band_not_boats": round(float(std[rest].mean()), 2),
                 "boats_only_ratio": round(float(std[B].mean() / (std[rest].mean() + 1e-6)), 2),
                 "moving_outside_boats_share": round(float(((std > 3) & ~B).mean()), 3)}
    return dict({"file": os.path.basename(p), "frames": int(len(fr)), "fps": fps, "seconds": round(len(fr) / fps, 2),
            "frame0_dE": round(float(de(fr[0], w0).mean()), 2), "last_dE": round(float(de(fr[-1], w0).mean()), 2),
            "drift_px_720p": round(float(drift) * 2, 2), "grid_dL_mean": round(float(np.mean(gdl)), 2), "grid_dL_worst": round(float(np.max(gdl)), 2),
            "motion_band": round(float(std[band:].mean()), 2), "motion_above": round(float(std[:band].mean()), 2),
            "motion_ratio": round(float(std[band:].mean() / (std[:band].mean() + 1e-6)), 2),
            "palette_dE_moving": round(float(np.mean(pd)), 2),
            "seam_ratio": round(float(de(fr[-1], fr[0]).mean() / (np.mean(steps) + 1e-6)), 2), "frame_step_dE": round(float(np.mean(steps)), 2)}, **boats)


if MODE == "measure":
    out = os.path.join(WORK, "h4_measures.json")
    M = json.load(open(out)) if os.path.exists(out) else {}
    for p in sys.argv[3:]:
        M[os.path.basename(p)] = measure(p)
        print(json.dumps(M[os.path.basename(p)]))
    json.dump(M, open(out, "w"), indent=1)
    sys.exit(0)

# ---------------- finish ----------------
OUT = os.path.join(HERO, "H4")
os.makedirs(OUT, exist_ok=True)
p = sys.argv[3]
fr, fps = decode(p, 1280, 720)
bw = wall[BAND_Y:].copy()                     # the wall's quay band (1280 x 375)
fb = fr[:, BAND_Y:]
hB = bw.shape[0]
# 1 palette lock, step 1: the colour map frame 0 -> the wall (2nd-order RGB polynomial, least squares), on every frame
A = fb[0].reshape(-1, 3).astype(np.float64) / 255
B = bw.reshape(-1, 3).astype(np.float64) / 255
feat = lambda A: np.hstack([A, A ** 2, A[:, [0]] * A[:, [1]], A[:, [1]] * A[:, [2]], A[:, [0]] * A[:, [2]], np.ones((len(A), 1))])
coef, *_ = np.linalg.lstsq(feat(A), B, rcond=None)
cmap = lambda im: (np.clip(feat(im.reshape(-1, 3).astype(np.float64) / 255) @ coef, 0, 1).reshape(im.shape) * 255).round().astype(np.uint8)
# step 2: the chroma held to the wall's cobalt-white axis: a and b as linear functions of L fitted on the wall, the residual halved
# and clipped to 2 sd of the wall's own residual
WL = lab(bw).reshape(-1, 3)
fa = np.polyfit(WL[:, 0], WL[:, 1], 1)
fbb = np.polyfit(WL[:, 0], WL[:, 2], 1)
ra = 2 * (WL[:, 1] - np.polyval(fa, WL[:, 0])).std()
rb = 2 * (WL[:, 2] - np.polyval(fbb, WL[:, 0])).std()


def lock(im):
    L = lab(cmap(im))
    a0 = np.polyval(fa, L[..., 0]); b0 = np.polyval(fbb, L[..., 0])
    L[..., 1] = a0 + np.clip(0.5 * (L[..., 1] - a0), -ra, ra)
    L[..., 2] = b0 + np.clip(0.5 * (L[..., 2] - b0), -rb, rb)
    return (np.clip(cv2.cvtColor(L, cv2.COLOR_LAB2BGR), 0, 1) * 255).round().astype(np.uint8)


locked = np.stack([lock(f) for f in fb])
# 2 the mask of what moves: the per-pixel std of L over the locked frames, thresholded, closed, opened, feathered ~4 Lab px
Ls = np.stack([lab(f)[..., 0] for f in locked])
std = Ls.std(axis=0)
thr = max(2.5, float(np.percentile(std, 60)) * 2)
m = (std > thr).astype(np.uint8)
m = cv2.morphologyEx(m, cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5)))
m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (41, 41)))
m = cv2.dilate(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (15, 15)))
alpha = np.clip(cv2.GaussianBlur(m.astype(np.float32), (0, 0), 6) * 1.3, 0, 1)
# the band's top 12 px fade in, so nothing above the quay band ever moves
alpha[:12] *= np.linspace(0, 1, 12)[:, None]
# 3 the grout: the wall's own joints in this band, drawn over every frame (an RGBA overlay; also cut out of the alpha so the
# wall's joints show through the video)
J = joints(bw)
Jsoft = np.clip(cv2.GaussianBlur(J.astype(np.float32), (0, 0), 1.0) * 1.5, 0, 1)
alpha_out = alpha * (1 - Jsoft)
cv2.imwrite(os.path.join(OUT, "quay_grout_overlay.png"), np.dstack([bw, (Jsoft * 255).round().astype(np.uint8)]))
cv2.imwrite(os.path.join(OUT, "quay_mask.png"), (alpha_out * 255).round().astype(np.uint8))
# 4 frame 0 = the wall: inside the alpha, frame t is laid over the wall; frame 0 of the output is the wall + (locked frame 0 - its own
# difference): the host draws frame 0 from the wall, so the colour track's first frame is made the wall where alpha > 0
d0 = locked[0].astype(np.float32) - bw.astype(np.float32)
fade = np.linspace(1, 0, min(12, len(locked)))           # the first half second eases from the wall into the take
col = []
for i, f in enumerate(locked):
    k = fade[i] if i < len(fade) else 0.0
    g = np.clip(f.astype(np.float32) - k * d0, 0, 255)
    col.append(g.round().astype(np.uint8))
# 5 ping-pong: 0..N-1, N-2..1
seq = col + col[-2:0:-1]
# H.264 needs even sizes: the band is 375 px tall -> pad one row of the wall
pad = lambda im: np.vstack([im, im[-1:]]) if im.shape[0] % 2 else im
a8 = pad((alpha_out * 255).round().astype(np.uint8))
mp4 = os.path.join(OUT, "quay_living_draft_stacked.mp4")
proc = subprocess.Popen([FF, "-y", "-v", "error", "-f", "rawvideo", "-pix_fmt", "bgr24", "-s", "1280x%d" % (2 * a8.shape[0]), "-r", "%g" % fps, "-i", "-",
                         "-vf", "scale=out_color_matrix=bt709:out_range=tv,format=yuv420p", "-c:v", "libx264", "-preset", "slow", "-crf", "20",
                         "-profile:v", "high", "-colorspace", "bt709", "-color_primaries", "bt709", "-color_trc", "bt709", "-color_range", "tv",
                         "-movflags", "+faststart", "-an", mp4], stdin=subprocess.PIPE)
am = cv2.cvtColor(a8, cv2.COLOR_GRAY2BGR)
for f in seq:
    c = (pad(f).astype(np.float32) * (a8[..., None] / 255.0)).round().astype(np.uint8)   # straight colour, black where transparent
    proc.stdin.write(np.vstack([c, am]).tobytes())
proc.stdin.close()
proc.wait()
cv2.imwrite(os.path.join(OUT, "quay_living_draft_first.png"), np.dstack([bw, (alpha_out * 255).round().astype(np.uint8)]))
# the finished measures: frame 0 on the wall, palette after the lock, the ping-pong seam, the grid in the output
comp = lambda f: (bw * (1 - alpha_out[..., None]) + f * alpha_out[..., None]).round().astype(np.uint8)
c0 = comp(seq[0])
steps = [float(de(comp(seq[i]), comp(seq[i - 1])).mean()) for i in range(1, len(seq), 3)]
pal = palette(bw)
mv = alpha_out > 0.5
pdl = []
for f in seq[::8]:
    L = lab(comp(f))[mv]
    pdl.append(float(np.sqrt(((L[:, None, :] - pal[None]) ** 2).sum(-1)).min(1).mean()) if len(L) else 0.0)
Jm = J & (alpha > 0.2)
gd = [float(np.abs(lab(comp(f))[..., 0][J] - lab(bw)[..., 0][J]).mean()) for f in seq[::8]]
fin = {"file": "H4/quay_living_draft_stacked.mp4", "bytes": os.path.getsize(mp4), "size_px": [1280, 2 * a8.shape[0]], "fps": fps,
       "frames": len(seq), "seconds": round(len(seq) / fps, 2), "loop": "pingpong", "from": os.path.basename(p),
       "frame0_on_wall_dE": round(float(de(c0, bw).mean()), 3), "palette_dE_moving_after_lock": round(float(np.mean(pdl)), 2),
       "seam_ratio_pingpong": round(float(de(comp(seq[-1]), comp(seq[0])).mean() / (np.mean(steps) + 1e-6)), 2),
       "grid_dL_on_wall_joints": round(float(np.mean(gd)), 2), "moving_share_of_band": round(float(mv.mean()), 3),
       "mask_threshold_std_L": round(thr, 2), "colour_map_fit": "2nd-order RGB, frame 0 -> the wall", "band_lab_px": [X0, 760, X1, 883]}
json.dump(fin, open(os.path.join(WORK, "h4_finish.json"), "w"), indent=1)
print(json.dumps(fin, indent=1))
