"""S-WL-BREAK Â· draft: one building of the LivingRoom face v2-A breaks into course-blocks, falls and settles as rubble ($0).
2.5D on purpose: what the tablet would play is exactly this, a baked (x, y, angle) track per piece over a picture atlas.
python wl_break_draft.py <face_print_v2_a.png> <out_dir>
Writes break_strip.jpg (6 frames), rebuild_strip.jpg (4 frames, the same pieces by courses), pieces.json (the track).
"""
import sys, os, json, math
import numpy as np, cv2

FACE, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(1755)
face = cv2.imread(FACE, cv2.IMREAD_COLOR)                     # 5280 x 2508, 22 px/cm
WX0, WY0, WX1, WY1 = 3330, 760, 3930, 1260                       # the window of the strip, face px
win = face[WY0:WY1, WX0:WX1].copy()
H, W = win.shape[:2]
# the building (church + domed tower), traced by hand on the face, face px
poly = np.array([(3448, 1142), (3448, 1020), (3470, 1000), (3560, 998), (3560, 940), (3558, 900), (3580, 860),
                 (3618, 818), (3655, 860), (3668, 900), (3666, 940), (3700, 942), (3745, 960), (3748, 1142)]) - (WX0, WY0)
mask = np.zeros((H, W), np.uint8); cv2.fillPoly(mask, [poly.astype(np.int32)], 255)
BASE = 1142 - WY0                                                # the street line under the building
STUMP = 1100 - WY0                                               # below this, the ground floor stays

# fracture: brick-like courses (seeds on a staggered grid, anisotropic Voronoi) so the same pieces build by courses
seeds = []
y = BASE
row = 0
while y > 818 - WY0 - 10:
    h = rng.uniform(24, 34)
    off = rng.uniform(0, 30) + (row % 2) * 25
    x = 3440 - WX0 - off
    while x < 3760 - WX0:
        w = rng.uniform(38, 64)
        seeds.append((x + w / 2 + rng.uniform(-6, 6), y - h / 2 + rng.uniform(-4, 4), row))
        x += w
    y -= h; row += 1
seeds = np.array(seeds)
yy, xx = np.mgrid[0:H, 0:W]
d = np.full((H, W), 1e9); lab = np.full((H, W), -1)
for i, (sx, sy, _) in enumerate(seeds):
    di = (xx - sx) ** 2 * 0.55 + (yy - sy) ** 2 * 2.2
    m = di < d; d[m] = di[m]; lab[m] = i
# the tile joint at face y ~943 cuts the tower: pieces never cross a joint (the wall breaks at joints first)
JOINT = 943 - WY0
lab = np.where(yy < JOINT, lab + 10000, lab)
lab[mask == 0] = -1

edge_d = cv2.distanceTransform(mask, cv2.DIST_L2, 5)
pieces = []
for L in np.unique(lab):
    if L < 0: continue
    pm = (lab == L).astype(np.uint8)
    if pm.sum() < 120: continue
    ys, xs = np.nonzero(pm)
    cx, cy = xs.mean(), ys.mean()
    x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1
    rgba = np.dstack([win[y0:y1, x0:x1], pm[y0:y1, x0:x1] * 255])
    cnts, _ = cv2.findContours(pm, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
    pts = max(cnts, key=cv2.contourArea)[:, 0, :].astype(float) - (cx, cy)
    pieces.append(dict(L=int(L), cx=cx, cy=cy, box=(x0, y0, x1, y1), rgba=rgba, pts=pts, stays=bool(cy > STUMP or (edge_d[int(cy), int(cx)] < 24 and cy > 960 - WY0 and rng.random() < 0.55)), mask=pm))
    # a ruin keeps some of its outer wall standing (edge pieces below the roof line): a jagged silhouette, not a cut-out
print("pieces:", len(pieces), "falling:", sum(not p["stays"] for p in pieces))

# ---- the cover: what shows where the pieces left (the biscuit, darker in the hole, a soft inner shadow)
fall_mask = np.zeros((H, W), np.uint8)
for p in pieces:
    if not p["stays"]: fall_mask |= p["mask"]
# mosaic end: the tile is gone, the mortar bed shows (grey-beige, mottled), with a dark broken rim (the shard-hole token)
biscuit = np.zeros_like(win, np.float32); biscuit[:] = (150, 168, 182)
dist = cv2.distanceTransform(fall_mask, cv2.DIST_L2, 5)
rim = 0.55 + 0.45 * np.clip(dist / 7.0, 0, 1)
noise = cv2.GaussianBlur(rng.uniform(0.7, 1.2, (H, W)).astype(np.float32), (0, 0), 1.6) * \
        cv2.GaussianBlur(rng.uniform(0.85, 1.1, (H, W)).astype(np.float32), (0, 0), 9)
hole = (biscuit * (rim * noise)[..., None]).clip(0, 255).astype(np.uint8)
# cinema end: the painting goes on behind the building (draft = inpaint; final = an AI cover plate «ruins, same hand»)
paint_cover = cv2.inpaint(win, cv2.dilate(fall_mask, np.ones((5, 5), np.uint8)) * 255, 12, cv2.INPAINT_TELEA)

# ---- the simulation (2D rigid pieces, a rubble heightfield that grows as pieces land)
DEPTH_SHARE = 0.3
REPOSE = 0.7                    # the rubble's angle of repose (~35 deg): steeper than this, a landing piece slides on
G = 227.0                       # px/s^2 = 10.3 cm/s^2 at 22 px/cm, the H2 scale (1 cm ~ 1 m of the city)
FPS, T = 30, 4.0
N = int(FPS * T)
ground = np.full(W, float(BASE))
top_y = min(p["cy"] for p in pieces)
for p in pieces:
    p["x"], p["y"], p["a"] = p["cx"], p["cy"], 0.0
    p["vx"], p["vy"], p["w"] = 0.0, 0.0, 0.0
    # the crack reaches the top first: release from the top down, the tower before the church
    hfrac = (BASE - p["cy"]) / (BASE - top_y)
    p["rel"] = 0.35 + (1 - hfrac) * 0.9 + rng.uniform(0, 0.25)
    p["state"] = "held" if not p["stays"] else "stays"
    p["track"] = []

def world_pts(p):
    c, s = math.cos(p["a"]), math.sin(p["a"])
    P = p["pts"]
    return np.stack([P[:, 0] * c - P[:, 1] * s + p["x"], P[:, 0] * s + P[:, 1] * c + p["y"]], 1)

def stamp_ground(p):
    wp = world_pts(p)
    m = np.zeros((H, W), np.uint8); cv2.fillPoly(m, [wp.astype(np.int32)], 1)
    cols = np.nonzero(m.any(0))[0]
    # 2.5D: rubble pieces overlap in depth (each lies at its own z in front of the wall), so a resting piece
    # raises the pile by only DEPTH_SHARE of its height; the pile keeps a low cone, not a tower of the building's area
    for cxi in cols:
        col = np.nonzero(m[:, cxi])[0]
        top = col.max() - (col.max() - col.min()) * DEPTH_SHARE
        ground[cxi] = min(ground[cxi], top)

for f in range(N):
    t = f / FPS
    shake = 3.0 * math.sin(2 * math.pi * 3.1 * t) * math.exp(-max(0, t - 1.8) * 2) if t < 3 else 0.0
    for p in sorted(pieces, key=lambda q: -q["y"]):
        if p["state"] == "held" and t >= p["rel"]:
            p["state"] = "fall"
            side = 1 if p["cx"] > 3600 - WX0 else -1
            p["vx"] = side * rng.uniform(15, 60) + rng.uniform(-10, 10)
            p["vy"] = rng.uniform(-25, 5)
            p["w"] = rng.uniform(-2.5, 2.5)
        if p["state"] == "fall":
            p["vy"] += G / FPS
            p["x"] += p["vx"] / FPS; p["y"] += p["vy"] / FPS; p["a"] += p["w"] / FPS
            wp = world_pts(p)
            xi = np.clip(wp[:, 0].astype(int), 0, W - 1)
            pen = wp[:, 1] - ground[xi]
            if pen.max() > 0 and pen.max() > p["vy"] / FPS + 4:   # a side hit on the pile's flank: back off, never climb it
                p["x"] -= p["vx"] / FPS; p["vx"] *= -0.3; p["a"] -= p["w"] / FPS
                p["y"] -= max(0.0, pen.max() - 12)
            elif pen.max() > 0:
                p["y"] -= pen.max()
                if p["vy"] > 70:                       # a hard hit: a small bounce, a spin, it slides on
                    p["vy"] *= -0.18; p["vx"] = p["vx"] * 0.5 + rng.uniform(-15, 15); p["w"] = rng.uniform(-3, 3)
                else:
                    hw = max(8, int(np.ptp(wp[:, 0]) / 2))
                    xc = int(np.clip(p["x"], hw, W - 1 - hw))
                    gl, gr = ground[xc - hw] - ground[xc], ground[xc + hw] - ground[xc]
                    if max(gl, gr) > REPOSE * hw and p.get("slides", 0) < 400:   # on a steep flank: slide down it
                        p["slides"] = p.get("slides", 0) + 1
                        p["vx"] = (-1 if gl > gr else 1) * 70; p["vy"] = 0; p["w"] *= 0.5
                    else:                              # at rest: it becomes part of the rubble
                        p["state"] = "rest"; p["rest_t"] = t; stamp_ground(p)
        p["track"].append((round(p["x"] - p["cx"], 2), round(p["y"] - p["cy"], 2), round(p["a"], 4), shake if p["state"] in ("held", "stays") else 0))
for p in pieces:
    if p["state"] == "fall":
        p["state"] = "rest"; p["rest_t"] = T
print("rest y (highest 6):", sorted(round(p["y"]) for p in pieces if not p["stays"])[:6], "ground min:", int(ground.min()))
print("settled by:", round(max(p.get("rest_t", 0) for p in pieces), 2), "s")

# ---- draw a frame from the tracks (what the tablet player does: one quad per piece, its own UV box)
def put(canvas, p, dx, dy, a, shadow=True, alpha=1.0):
    x0, y0, x1, y1 = p["box"]
    cx, cy = p["cx"], p["cy"]
    M = cv2.getRotationMatrix2D((cx - x0, cy - y0), -math.degrees(a), 1.0)
    M[0, 2] += x0 + dx; M[1, 2] += y0 + dy
    tile = cv2.warpAffine(p["rgba"], M, (W, H), flags=cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0))
    al = tile[..., 3:4].astype(np.float32) / 255 * alpha
    lift = min(1.0, abs(dy) / 40)
    if shadow:          # contact shadow: offset down-right, grows with the lift off the wall (on-wall elevation)
        S = np.float32([[1, 0, 2 + 5 * lift], [0, 1, 3 + 7 * lift]])
        sh = cv2.warpAffine(al, S, (W, H))
        sh = cv2.GaussianBlur(sh, (0, 0), 1.5 + 3 * lift)[..., None] * 0.45
        canvas[:] = (canvas * (1 - sh)).astype(canvas.dtype)
    rgb = tile[..., :3].astype(np.float32) * (0.92 + 0.08 * math.cos(a * 2))  # a turning piece catches less light
    canvas[:] = (canvas * (1 - al) + rgb * al).clip(0, 255).astype(canvas.dtype)

def dust(canvas, t, amount):
    if amount <= 0: return
    layer = np.zeros((H, W), np.float32)
    for k in range(14):
        r = np.random.default_rng(k)
        x = r.uniform(3440, 3760) - WX0 + (t * r.uniform(-20, 20))
        y = BASE - r.uniform(0, 120) * min(1, t / 1.5) - t * 10
        cv2.circle(layer, (int(x), int(y)), int(25 + 30 * min(1, t / 2)), 1.0, -1)
    layer = cv2.GaussianBlur(layer, (0, 0), 18) * amount * 0.55
    col = np.array([150, 185, 210], np.float32)          # warm dust, BGR
    canvas[:] = (canvas * (1 - layer[..., None]) + col * layer[..., None]).astype(canvas.dtype)

def frame(t, cracks=0.0, dust_amt=0.0, cover="mosaic"):
    f = min(N - 1, int(t * FPS))
    cv = win.copy().astype(np.float32)
    gone = np.zeros((H, W), np.uint8)
    for p in pieces:
        if not p["stays"] and t >= p["rel"]: gone |= p["mask"]
    g = gone.astype(np.float32)[..., None]
    cv = cv * (1 - g) + (hole if cover == "mosaic" else paint_cover).astype(np.float32) * g
    if cracks > 0:     # the cut lines show first, as dark cracks (the crack token), before anything moves
        edges = cv2.Canny((lab + 2).astype(np.uint8) * 3, 1, 2)
        edges = cv2.dilate(edges, np.ones((2, 2), np.uint8)) * (mask > 0)
        rev = (yy < BASE - (BASE - top_y + 30) * (1 - cracks))
        e = ((edges > 0) & rev & (gone == 0)).astype(np.float32)[..., None] * 0.8
        cv = cv * (1 - e) + np.array([60, 45, 35], np.float32) * e
    for p in pieces:            # held and stump pieces are the wall itself; only released ones are drawn as quads
        if not p["stays"] and t >= p["rel"]:
            dx, dy, a, _ = p["track"][f]
            put(cv, p, dx, dy, a)
    dust(cv, t, dust_amt)
    return cv.clip(0, 255).astype(np.uint8)

def label(img, text):
    out = img.copy()
    cv2.rectangle(out, (0, 0), (W, 26), (30, 26, 24), -1)
    cv2.putText(out, text, (8, 18), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (235, 235, 235), 1, cv2.LINE_AA)
    return out

shots = [(0.0, 0.0, 0.0, "0.0 s  intact"), (0.3, 1.0, 0.0, "0.3 s  cracks run (cut lines)"),
         (0.8, 1.0, 0.25, "0.8 s  the dome goes"), (1.4, 1.0, 0.6, "1.4 s  courses fall"),
         (2.2, 1.0, 0.8, "2.2 s  pile grows"), (3.9, 1.0, 0.35, "3.9 s  rest · mosaic end: mortar shows")]
frames = [label(frame(t, c, dsa), s) for t, c, dsa, s in shots]
frames.append(label(frame(3.9, 1.0, 0.35, cover="paint"), "3.9 s  rest · cinema end: city behind"))
gap = np.full((H, 6, 3), 20, np.uint8)
strip = np.hstack(sum([[fr, gap] for fr in frames], [])[:-1])
cv2.imwrite(os.path.join(OUT, "break_strip.jpg"), strip, [cv2.IMWRITE_JPEG_QUALITY, 88])

# ---- reverse construction: the same pieces, from the rubble back to their place, by courses (bottom first), eased
def rebuild(u):
    cv = win.copy().astype(np.float32)
    rows = sorted(set(int(seeds[p["L"] % 10000][2]) for p in pieces if not p["stays"]))
    gone = np.zeros((H, W), np.uint8)
    for p in pieces:
        if not p["stays"]: gone |= p["mask"]
    g = gone.astype(np.float32)[..., None]
    cv = cv * (1 - g) + hole.astype(np.float32) * g
    nrow = max(rows) + 1
    for p in sorted(pieces, key=lambda q: seeds[q["L"] % 10000][2]):
        if p["stays"]: continue
        r = seeds[p["L"] % 10000][2]
        s0 = (r / nrow) * 0.75; k = np.clip((u - s0) / 0.25, 0, 1)
        k = 1 - (1 - k) ** 3                                 # ease out: each block lands softly in its course
        dx, dy, a, _ = p["track"][-1]
        put(cv, p, dx * (1 - k), dy * (1 - k) - 18 * math.sin(math.pi * k), a * (1 - k), shadow=k < 1)
    return cv.clip(0, 255).astype(np.uint8)
rshots = [(0.0, "rebuild 0 %  rubble (= break end)"), (0.35, "35 %  lower courses rise"),
          (0.7, "70 %  tower courses"), (1.0, "100 %  whole again (= break start)")]
rstrip = np.hstack(sum([[label(rebuild(u), s), gap] for u, s in rshots], [])[:-1])
cv2.imwrite(os.path.join(OUT, "rebuild_strip.jpg"), rstrip, [cv2.IMWRITE_JPEG_QUALITY, 88])
json.dump(dict(fps=FPS, frames=N, window_face_px=[WX0, WY0, WX1, WY1], px_per_cm=22,
               pieces=[dict(id=i, box=[int(v) for v in p["box"]], pivot=[round(p["cx"], 1), round(p["cy"], 1)],
                            course=int(seeds[p["L"] % 10000][2]), stays=bool(p["stays"]), release_s=round(p["rel"], 2),
                            track=p["track"][::3]) for i, p in enumerate(pieces)]),
          open(os.path.join(OUT, "pieces.json"), "w"))
print("wrote", OUT)
