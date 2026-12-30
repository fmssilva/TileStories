"""H2c: the 1755 quake's cracks as an asset, registered to the Lab photo.
Finds the panel's tile joints in the Lab photo (DP along each joint near D.wall.tiles' grid), grows a crack network along them
from the Ribeira Palace (the roofline's foot), adds fractal cracks across tiles and glaze chips, renders at 4 px per Lab px and
downsamples to the 2x outputs:
  crack_mask_2x.png   RGBA, straight alpha: the dark crack core, the light chipped-glaze edge, the chips' biscuit
  crack_reveal_2x.png grey: each pixel the time its nearest crack appears, 0 = first .. 255 = last
usage: python -I h2c_cracks.py <lab_photo> <out_dir> <work_dir> [params.json]
  another wall: params.json sets pitch, x0, y0, seed_xy (F1/H2c-face: face_print_v2_a at 7.6 px/cm, h2c_face.json)
"""
import cv2, numpy as np, sys, os, json, math, heapq
LAB, OUT, WORK = sys.argv[1:4]
P = {"w_joint": 0.6, "w_main": 1.15, "w_tile": 0.5, "edge_px": 0.55, "seed": 1755, "hug": 0.55, "chip": 1.0,
     # the wall: tile pitch and first joints (px of the input), the seed point, the band where horizontal joints count
     "pitch": 14.1 * 3.8 * 2, "x0": 21.5 * 2, "y0": 10 * 2, "seed_xy": [772.0, 636.0], "hy_top": 60, "hy_bottom": 40}
if len(sys.argv) > 4: P.update(json.load(open(sys.argv[4])))
os.makedirs(OUT, exist_ok=True); os.makedirs(WORK, exist_ok=True)
rng = np.random.default_rng(P["seed"])
img = cv2.imread(LAB); H, W = img.shape[:2]
G = cv2.cvtColor(img, cv2.COLOR_BGR2GRAY).astype(np.float32)

# ---------- 1 Â· the panel's extent (dark border above and below) ----------
lit = cv2.GaussianBlur(G, (0, 0), 1.5) > 60
top = np.array([np.argmax(lit[:60, x]) for x in range(W)], np.float32)
bot = np.array([H - 1 - np.argmax(lit[::-1, x][:60]) for x in range(W)], np.float32)
top = cv2.GaussianBlur(top[None], (0, 0), 6).ravel() + 1.0
bot = cv2.GaussianBlur(bot[None], (0, 0), 6).ravel() - 1.0

# ---------- 2 Â· the joints: thin dark lines near the grid, found by DP ----------
def resp(G):  # vertical thin-dark-line response
    Gb = cv2.GaussianBlur(G, (0, 0), sigmaX=0.7, sigmaY=4)
    return np.maximum(0, np.minimum(np.roll(Gb, 3, 1), np.roll(Gb, -3, 1)) - Gb)
Rv = resp(G); Rh = resp(G.T).T
g = P["pitch"]  # Lab photo: D.wall.tiles 14.1 cm x 3.8 plane units per cm x 2 Lab px per unit
def find_peaks(p, o):
    out = []
    for n in range(-1, int(len(p) / g) + 2):
        c = o + n * g
        a, b = int(c - 14), int(c + 15)
        if a < 4 or b > len(p) - 4: continue
        out.append(a + int(np.argmax(p[a:b])))
    return out
vx = find_peaks(Rv.mean(0), P["x0"]); hy = find_peaks(Rh[:, 60:-60].mean(1), P["y0"])
hy = [y for y in hy if y > P["hy_top"] and y < H - P["hy_bottom"]]
def fit_seg(R, c0, lo, hi, B=9.0):
    """a straight joint (a tile's edge) in R (joint vertical: rows = along) near column c0 over rows lo..hi: x = c0 + a + b (y - yc),
    the line with the strongest mean response"""
    ys = np.arange(int(lo), int(hi)); yc = (lo + hi) / 2
    A = np.arange(-B, B + 0.01, 0.5); Bs = np.arange(-0.045, 0.0451, 0.0075)
    best = (-1, 0, 0)
    for b in Bs:
        X = c0 + A[:, None] + b * (ys[None, :] - yc); x0 = np.floor(X).astype(int); f = X - x0
        x0 = np.clip(x0, 0, R.shape[1] - 2)
        v = (R[ys[None, :], x0] * (1 - f) + R[ys[None, :], x0 + 1] * f).mean(1) - 0.04 * np.abs(A)
        k = int(np.argmax(v))
        if v[k] > best[0]: best = (float(v[k]), float(A[k]), float(b))
    return (c0, best[1], best[2], yc)
def seg_at(L, y): c0, a, b, yc = L; return c0 + a + b * (np.asarray(y, float) - yc)
NI, NJ = len(vx), len(hy)
ybounds = lambda i: [float(top[int(vx[i])])] + [float(h) for h in hy] + [float(bot[int(vx[i])])]
xbounds = [0.0] + [float(v) for v in vx] + [W - 1.0]
VS = {(i, r): fit_seg(Rv, vx[i], ybounds(i)[r] + 10, ybounds(i)[r + 1] - 10) for i in range(NI) for r in range(NJ + 1)}
HS = {(j, c): fit_seg(Rh.T, hy[j], xbounds[c] + 10, xbounds[c + 1] - 10) for j in range(NJ) for c in range(NI + 1)}
def inter(vl, hl):
    x = float(vl[0]); y = float(hl[0])
    for _ in range(6): y = float(seg_at(hl, x)); x = float(seg_at(vl, y))
    return x, y
def cross(i, j):
    Q = [inter(VS[(i, r)], HS[(j, c)]) for r in (j, j + 1) for c in (i, i + 1)]
    return tuple(np.mean(Q, 0))

# ---------- 3 · the graph: crossings + joint segments, the image's sides as end nodes ----------
nodes = []; nid = {}
def node(key, xy):
    if key not in nid: nid[key] = len(nodes); nodes.append(np.array(xy, np.float64))
    return nid[key]
for i in range(NI):
    for j in range(NJ): node(("c", i, j), cross(i, j))
for j in range(NJ):
    node(("L", j), (0.0, float(seg_at(HS[(j, 0)], 0.0)))); node(("R", j), (W - 1.0, float(seg_at(HS[(j, NI)], W - 1.0))))
for i in range(NI):
    yt, yb = ybounds(i)[0], ybounds(i)[-1]
    node(("T", i), (float(seg_at(VS[(i, 0)], yt)), yt)); node(("B", i), (float(seg_at(VS[(i, NJ)], yb)), yb))
edges = []  # (a, b, polyline Nx2 Lab px, kind)
def seg_poly(L, pa, pb, vertical):
    """the fitted straight line between two nodes, eased onto each node over its last 8 px"""
    u0, u1 = (pa[1], pb[1]) if vertical else (pa[0], pb[0])
    us = np.linspace(u0, u1, max(2, int(abs(u1 - u0) * 2))); v = seg_at(L, us)
    da = (pa[0] if vertical else pa[1]) - seg_at(L, u0); db = (pb[0] if vertical else pb[1]) - seg_at(L, u1)
    v = v + da * np.clip(1 - np.abs(us - u0) / 8, 0, 1) + db * np.clip(1 - np.abs(u1 - us) / 8, 0, 1)
    return np.c_[v, us] if vertical else np.c_[us, v]
for j in range(NJ):
    keys = [("L", j)] + [("c", i, j) for i in range(NI)] + [("R", j)]
    for c, (a, b) in enumerate(zip(keys[:-1], keys[1:])):
        A, Bn = nid[a], nid[b]; edges.append([A, Bn, seg_poly(HS[(j, c)], nodes[A], nodes[Bn], False), "joint"])
for i in range(NI):
    keys = [("T", i)] + [("c", i, j) for j in range(NJ)] + [("B", i)]
    for r, (a, b) in enumerate(zip(keys[:-1], keys[1:])):
        A, Bn = nid[a], nid[b]; edges.append([A, Bn, seg_poly(VS[(i, r)], nodes[A], nodes[Bn], True), "joint"])
def plen(p): return float(np.sum(np.hypot(*np.diff(p, axis=0).T)))

# ---------- 4 Â· the seed: the roofline's foot; its first cracks run across its tile to the joints ----------
S = np.array(P["seed_xy"], float)  # Lab photo default: the Ribeira Palace's roofline foot (places.js roofline box x 356-416, y1 318, plane units x 2)
def fractal(p0, p1, rough=0.16, lv=6):
    pts = [np.array(p0, float), np.array(p1, float)]
    amp = rough
    for _ in range(lv):
        out = [pts[0]]
        for a, b in zip(pts[:-1], pts[1:]):
            d = b - a; L = np.hypot(*d) + 1e-9; nrm = np.array([-d[1], d[0]]) / L
            out += [(a + b) / 2 + nrm * rng.normal() * amp * L, b]
        pts = out; amp *= 0.5
    return np.array(pts)
def split_edge_at(e_idx, pt):
    a, b, pl, kind = edges[e_idx]
    k = int(np.argmin(np.hypot(*(pl - pt).T))); k = min(max(k, 1), len(pl) - 2)
    n = len(nodes); nodes.append(pl[k].copy())
    edges[e_idx] = [a, n, pl[:k + 1], kind]; edges.append([n, b, pl[k:], kind])
    return n
def nearest_edge(pt, pred=lambda e: True):
    best = None
    for ei, e in enumerate(edges):
        if not pred(e): continue
        d = np.min(np.hypot(*(e[2] - pt).T))
        if best is None or d < best[0]: best = (d, ei)
    return best[1]
seed_nodes = []; tile_cracks = []  # tile crack: (polyline, t0 node or None, t_offset, taper)
# the seed's tile: its four sides; the first cracks hit the bottom, the left and the right joint
for ang in (math.radians(100), math.radians(195), math.radians(-15), math.radians(-80)):
    d = np.array([math.cos(ang), math.sin(ang)])
    # walk until a joint is near
    hit = None
    for s in np.arange(4, 140, 1.0):
        q = S + d * s
        ei = nearest_edge(q, lambda e: e[3] == "joint")
        if np.min(np.hypot(*(edges[ei][2] - q).T)) < 1.5: hit = (q, ei); break
    if hit is None: continue
    n = split_edge_at(hit[1], hit[0])
    pl = fractal(S, nodes[n], rough=0.13)
    tile_cracks.append({"pl": pl, "from": None, "to": n, "w": 1.0, "seed": True})
    seed_nodes.append((n, plen(pl)))

# ---------- 5 Â· the network: a weighted random tree from the seed, targets denser near the palace ----------
adj = {}
for ei, (a, b, pl, kind) in enumerate(edges):
    L = plen(pl); wgt = L * rng.uniform(0.55, 1.9)
    adj.setdefault(a, []).append((b, wgt, ei)); adj.setdefault(b, []).append((a, wgt, ei))
dist = {}; par = {}; pq = []
for n, L in seed_nodes: heapq.heappush(pq, (L, n, None, None))
while pq:
    d, n, p, ei = heapq.heappop(pq)
    if n in dist: continue
    dist[n] = d; par[n] = (p, ei)
    for m, w, e2 in adj.get(n, []):
        if m not in dist: heapq.heappush(pq, (d + w, m, n, e2))
def r_of(n): return float(np.hypot(*(nodes[n] - S)))
targets = []
for n in range(len(nodes)):
    r = r_of(n); p = 0.92 * math.exp(-r / 330.0) + 0.10
    if rng.random() < p: targets.append(n)
# reach the wall's sides: a few far nodes always crack (the shock runs across the whole panel)
for key in [("L", 1), ("L", 4), ("L", 6), ("R", 2), ("R", 5), ("T", 2), ("T", 9), ("B", 1), ("B", 4), ("B", 10)]:
    if key in nid: targets.append(nid[key])
flow = {}  # edge index -> number of targets downstream
used = set()
for tnode in targets:
    n = tnode
    while n in par and par[n][0] is not None:
        p, ei = par[n]; flow[ei] = flow.get(ei, 0) + 1; used.add(ei); n = p
# a few loops near the palace: joints between two cracked nodes, cracked too
cracked_nodes = set()
for ei in used: cracked_nodes.add(edges[ei][0]); cracked_nodes.add(edges[ei][1])
for ei, (a, b, pl, kind) in enumerate(edges):
    if ei in used or a not in cracked_nodes or b not in cracked_nodes: continue
    r = r_of(a) * 0.5 + r_of(b) * 0.5
    if rng.random() < 0.55 * math.exp(-r / 260.0): used.add(ei); flow[ei] = 1
# true geodesic times on the cracked subgraph (actual lengths)
adj2 = {}
for ei in used:
    a, b, pl, _ = edges[ei]; L = plen(pl)
    adj2.setdefault(a, []).append((b, L)); adj2.setdefault(b, []).append((a, L))
T = {}; pq = [(L, n) for n, L in seed_nodes]; heapq.heapify(pq)
while pq:
    d, n = heapq.heappop(pq)
    if n in T: continue
    T[n] = d
    for m, L in adj2.get(n, []):
        if m not in T: heapq.heappush(pq, (d + L, m))
maxflow = max(flow.values())
JP = [edges[ei][2] for ei in used]
import pickle; pickle.dump({'used': JP, 'all': [e[2] for e in edges]}, open(os.path.join(WORK, 'edges.pkl'), 'wb'))

# ---------- 6 Â· cracks across tiles: tiles beside cracked joints break, some forks, some spurs dying out ----------
def point_on_edge(ei, u):
    pl = edges[ei][2]; k = int(u * (len(pl) - 1)); return pl[k], k
def t_on_edge(ei, k):
    a, b, pl, _ = edges[ei]; s = plen(pl[:k + 1]) if k > 0 else 0.0; L = plen(pl)
    return min(T.get(a, 1e9) + s, T.get(b, 1e9) + L - s)
tile_edges = {}  # tile (c, r) -> list of edge indices on its sides
# map each edge to the tiles on either side by its midpoint
cx = [0.0] + [float(v) for v in vx] + [W - 1.0]; cy = [float(top.mean())] + [float(h) for h in hy] + [float(bot.mean())]
for ei, (a, b, pl, kind) in enumerate(edges):
    m = pl[len(pl) // 2]; d = pl[-1] - pl[0]; nrm = np.array([-d[1], d[0]]) / (np.hypot(*d) + 1e-9)
    for sgn in (-1, 1):
        q = m + nrm * sgn * 8
        c = int(np.searchsorted(cx, q[0])) - 1; r = int(np.searchsorted(cy, q[1])) - 1
        tile_edges.setdefault((c, r), []).append(ei)
for (c, r), es in tile_edges.items():
    ce = [ei for ei in es if ei in used]
    if not ce: continue
    ctr = np.mean([edges[ei][2][len(edges[ei][2]) // 2] for ei in es], 0); rr = float(np.hypot(*(ctr - S)))
    p = 0.97 * math.exp(-rr / 280.0) + 0.07
    if rng.random() > p: continue
    ncr = 1 + int(rng.random() < 0.7 * math.exp(-rr / 220.0)) + int(rng.random() < 0.5 * math.exp(-rr / 160.0))
    for _ in range(ncr):
        e0 = ce[rng.integers(len(ce))]; others = [ei for ei in es if ei != e0]
        if not others: continue
        e1 = others[rng.integers(len(others))]
        p0, k0 = point_on_edge(e0, rng.uniform(0.2, 0.8)); p1, k1 = point_on_edge(e1, rng.uniform(0.15, 0.85))
        t0 = t_on_edge(e0, k0)
        if t0 >= 1e9: continue
        dies = rng.random() < 0.3
        pl = fractal(p0, p1, rough=rng.uniform(0.08, 0.16))
        if dies: pl = pl[: int(len(pl) * rng.uniform(0.45, 0.8))]
        tile_cracks.append({"pl": pl, "t0": t0, "w": 0.8 if not dies else 0.7, "taper": dies})
        if rng.random() < 0.35:  # a fork off it, dying out
            k = int(len(pl) * rng.uniform(0.3, 0.6)); q0 = pl[k]
            d = pl[min(k + 4, len(pl) - 1)] - pl[max(k - 4, 0)]; ang = math.atan2(d[1], d[0]) + rng.choice([-1, 1]) * rng.uniform(0.5, 1.1)
            q1 = q0 + np.array([math.cos(ang), math.sin(ang)]) * rng.uniform(12, 40)
            tile_cracks.append({"pl": fractal(q0, q1, rough=0.14, lv=5), "t0": t0 + plen(pl[:k + 1]), "w": 0.55, "taper": True})
# spurs: short cracks from cracked crossings into a tile, dying out
for n in list(cracked_nodes):
    if n >= NI * NJ: continue
    if rng.random() > 0.6 * math.exp(-r_of(n) / 260.0) + 0.08: continue
    ang = rng.uniform(0, 2 * math.pi); q0 = nodes[n] + np.array([math.cos(ang), math.sin(ang)]) * 2.5
    q1 = q0 + np.array([math.cos(ang), math.sin(ang)]) * rng.uniform(8, 26)
    tile_cracks.append({"pl": fractal(q0, q1, rough=0.15, lv=5), "t0": T.get(n, 0), "w": 0.5, "taper": True})

# ---------- 7 Â· the chips: glaze flaked off at cracked crossings and along cracked joints ----------
chips = []  # (polygon Nx2 Lab px, t)
def chip_poly(c, side_n, size):
    """an irregular flake on one side of a joint (side_n: unit normal into the tile), its straight side on the joint"""
    # a few straight facets (glaze breaks in short straight runs), flat side along the joint
    k = 7; th = np.sort(rng.uniform(-1.25, 1.25, k)); th[0], th[-1] = -1.45, 1.45
    base = math.atan2(side_n[1], side_n[0]); along = np.array([-side_n[1], side_n[0]])
    rad = size * (0.7 + 0.3 * rng.random(k)) * np.cos(th * 0.75) ** 0.6
    pts = [c + np.array([math.cos(base + a), math.sin(base + a)]) * r for a, r in zip(th, rad)]
    pts = [c + along * size * 0.75 - side_n * 0.4] + pts[::-1] + [c - along * size * 0.75 - side_n * 0.4]
    return np.array(pts)
for n in cracked_nodes:
    if n >= NI * NJ: continue
    rr = r_of(n)
    if rng.random() > 0.75 * math.exp(-rr / 380.0) + 0.18: continue
    for _ in range(1 + int(rng.random() < 0.4)):
        q = rng.integers(4); dvec = np.array([[1, 1], [-1, 1], [1, -1], [-1, -1]][q], float) / math.sqrt(2)
        chips.append((chip_poly(nodes[n] + dvec * 0.8, dvec, P['chip'] * rng.uniform(3.0, 7.0) * (1.1 - 0.4 * min(1, rr / 900))), T.get(n, 0) + rng.uniform(3, 25)))
for ei in used:
    a, b, pl, _ = edges[ei]; L = plen(pl); nexp = L / 55.0 * (1.2 * math.exp(-r_of(a) / 350.0) + 0.25)
    for _ in range(rng.poisson(nexp)):
        k = int(rng.uniform(0.1, 0.9) * (len(pl) - 1)); d = pl[min(k + 3, len(pl) - 1)] - pl[max(k - 3, 0)]
        nrm = np.array([-d[1], d[0]]) / (np.hypot(*d) + 1e-9) * rng.choice([-1, 1])
        chips.append((chip_poly(pl[k] + nrm * 0.6, nrm, P['chip'] * rng.uniform(2.0, 5.0)), t_on_edge(ei, k) + rng.uniform(2, 15)))

# ---------- 8 Â· render: centrelines at 4 px per Lab px, a distance field, the layers ----------
SS = 4; HW, WW = H * SS, W * SS
def noise1(n, scale, oct=3):
    out = np.zeros(n)
    for o in range(oct):
        st = max(2, int(scale / 2 ** o)); kn = rng.uniform(-1, 1, n // st + 3)
        xs = np.arange(n) / st; i = xs.astype(int); f = xs - i; f = f * f * (3 - 2 * f)
        out += (kn[i] * (1 - f) + kn[i + 1] * f) / 2 ** o
    return out / 1.75
def resample(pl, step=0.25):
    d = np.r_[0, np.cumsum(np.hypot(*np.diff(pl, axis=0).T))]
    if d[-1] < step: return pl, d
    s = np.arange(0, d[-1], step); return np.c_[np.interp(s, d, pl[:, 0]), np.interp(s, d, pl[:, 1])], s
CL_t = np.full((HW, WW), np.inf, np.float32); CL_w = np.zeros((HW, WW), np.float32); CL_a = np.zeros((HW, WW), np.float32)
def put(pl, t, w, al=0.93):
    xi = np.clip(np.round(pl[:, 0] * SS).astype(int), 0, WW - 1); yi = np.clip(np.round(pl[:, 1] * SS).astype(int), 0, HW - 1)
    old = CL_t[yi, xi]; CL_t[yi, xi] = np.minimum(old, t); CL_w[yi, xi] = np.maximum(CL_w[yi, xi], w); CL_a[yi, xi] = np.maximum(CL_a[yi, xi], al)
def far_fac(p): return 1.0 - 0.38 * np.clip(np.hypot(p[:, 0] - S[0], p[:, 1] - S[1]) / 900.0, 0, 1)
for ei in used:
    a, b, pl, _ = edges[ei]
    q, s = resample(pl); L = s[-1] if len(s) else 0
    if len(q) < 2: continue
    d = np.gradient(q, axis=0); nrm = np.c_[-d[:, 1], d[:, 0]] / (np.hypot(d[:, 0], d[:, 1])[:, None] + 1e-9)
    # the crack hugs one tile's edge, then the other (low-frequency offset), with a fine raggedness
    off = P['hug'] * noise1(len(q), 120, 2) + 0.15 * noise1(len(q), 6, 2)
    q = q + nrm * off[:, None]
    t = np.minimum(T.get(a, 1e9) + s, T.get(b, 1e9) + (L - s))
    fl = (flow.get(ei, 1) / maxflow) ** 0.45
    w = (P["w_joint"] + (P["w_main"] - P["w_joint"]) * fl) * (0.5 + 0.5 * (1 + noise1(len(q), 40, 3))) * far_fac(q)
    put(q, t, w, 0.84)
for c in tile_cracks:
    q, s = resample(c["pl"])
    if len(q) < 2: continue
    if c.get("seed"):
        t = s  # from the seed point outward
        w = np.full(len(q), P["w_main"] * 0.95)
    else:
        t = c["t0"] + s; w = np.full(len(q), P["w_tile"] * c["w"] / 0.8)
    w = w * (0.75 + 0.25 * (1 + noise1(len(q), 30, 3))) * far_fac(q)
    if c.get("taper"): w = w * np.clip((len(q) - np.arange(len(q))) / (0.35 * len(q)), 0.25, 1.0)
    put(q, t, w)
src = np.isfinite(CL_t)
inv = np.where(src, 0, 255).astype(np.uint8)
dist_, lab = cv2.distanceTransformWithLabels(inv, cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
ys, xs = np.nonzero(src)
lut_t = np.zeros(lab.max() + 1, np.float32); lut_w = np.zeros(lab.max() + 1, np.float32); lut_a = np.zeros(lab.max() + 1, np.float32)
lut_x = np.zeros(lab.max() + 1, np.float32); lut_y = np.zeros(lab.max() + 1, np.float32)
L0 = lab[ys, xs]; lut_t[L0] = CL_t[ys, xs]; lut_w[L0] = CL_w[ys, xs]; lut_a[L0] = CL_a[ys, xs]; lut_x[L0] = xs; lut_y[L0] = ys
del CL_w, inv, CL_a
wpx = lut_w[lab] * SS / 1.0  # half-width in SS px (w is the full core width in Lab px / 2 ... see below)
hw = wpx * 0.5 + 0.35          # half-width: w is the full width in Lab px
core = np.clip(hw - dist_ + 0.5, 0, 1); core_al = lut_a[lab]
# which side of the crack this pixel is on (light from the upper left)
ox = np.arange(WW, dtype=np.float32)[None, :] - lut_x[lab]; oy = np.arange(HW, dtype=np.float32)[:, None] - lut_y[lab]
side = (ox * -0.6 + oy * -0.8) / (dist_ + 1e-3)
del ox, oy
e = P["edge_px"] * SS
band = np.clip(hw + e - dist_ + 0.5, 0, 1) - core
nz = cv2.resize(rng.random((HW // 24 + 1, WW // 24 + 1)).astype(np.float32), (WW, HW), interpolation=cv2.INTER_CUBIC)
light = band * np.clip((side - 0.1) * 2.5, 0, 1) * np.clip((nz - 0.25) * 2.2, 0, 1) * 0.7
shade = band * np.clip((-side - 0.1) * 2.5, 0, 1) * 0.35
del band, side
reveal_src_t = lut_t[lab]
del lab, lut_t, lut_w, lut_x, lut_y, lut_a
# chips at SS
chipm = np.zeros((HW, WW), np.uint8); chip_t = np.full((HW, WW), np.inf, np.float32)
for poly, t in sorted(chips, key=lambda c: -c[1]):
    pts = np.round(poly * SS).astype(np.int32)
    x0, y0 = np.maximum(pts.min(0) - 2, 0); x1, y1 = np.minimum(pts.max(0) + 3, [WW, HW])
    if x1 <= x0 or y1 <= y0: continue
    sub = np.zeros((y1 - y0, x1 - x0), np.uint8); cv2.fillPoly(sub, [pts - [x0, y0]], 255, lineType=cv2.LINE_AA)
    chipm[y0:y1, x0:x1] = np.maximum(chipm[y0:y1, x0:x1], sub)
    sel = sub > 0; ct = chip_t[y0:y1, x0:x1]; ct[sel] = np.minimum(ct[sel], t)
chipa = chipm.astype(np.float32) / 255.0
# the chip's shading: its rim is the glaze's broken edge, dark where it faces away from the light
cb = cv2.GaussianBlur(chipa, (0, 0), 1.2 * SS / 2)
gy, gx = np.gradient(cb)
facing = (gx * -0.6 + gy * -0.8) / (np.hypot(gx, gy) + 1e-4)
rim = np.clip(chipa - cv2.GaussianBlur(cv2.erode(chipa, np.ones((3, 3), np.uint8), iterations=int(SS * 0.4) + 1), (0, 0), 0.8), 0, 1)
del gx, gy, cb
# layers, premultiplied, back to front: shade, light edge, chip body, chip rim, core
DARK = np.array([34, 30, 33], np.float32) / 255; EDGE = np.array([236, 230, 214], np.float32) / 255
BISC = np.array([222, 204, 182], np.float32) / 255; RIM = np.array([70, 58, 52], np.float32) / 255
RGB = np.zeros((HW, WW, 3), np.float32); A = np.zeros((HW, WW), np.float32)
def over(c, a):
    global RGB, A
    a = a.astype(np.float32)
    if np.ndim(c) == 1: RGB *= (1 - a)[..., None]; RGB += a[..., None] * c[None, None, :]
    else: RGB *= (1 - a)[..., None]; RGB += a[..., None] * c
    A *= (1 - a); A += a
over(DARK, shade); over(EDGE, light)
bnz = (0.94 + 0.12 * nz)[..., None] * BISC[None, None, :]
over(bnz, chipa * 0.92); del bnz
over(RIM, rim * np.clip(0.45 + 0.55 * np.clip(-facing, 0, 1), 0, 1) * 0.92)
over(EDGE, rim * np.clip(facing, 0, 1) * 0.5)
coreA = core * core_al
over(DARK, coreA)
del core, rim, facing, shade, light
# the panel's dark border: no cracks there
yy = np.arange(HW, dtype=np.float32)[:, None] / SS
inpanel = ((yy >= np.repeat(top, SS)[None, :]) & (yy <= np.repeat(bot, SS)[None, :])).astype(np.float32)
RGB *= inpanel[..., None]; A *= inpanel
# downsample to 2x (premultiplied area average), un-premultiply
RGB2 = cv2.resize(RGB, (W * 2, H * 2), interpolation=cv2.INTER_AREA); A2 = cv2.resize(A, (W * 2, H * 2), interpolation=cv2.INTER_AREA)
del RGB, A
col = np.where(A2[..., None] > 1e-4, RGB2 / np.maximum(A2[..., None], 1e-4), 0)
rgba = np.dstack([np.clip(col, 0, 1) * 255, np.clip(A2, 0, 1) * 255]).round().astype(np.uint8)
cv2.imwrite(os.path.join(OUT, "crack_mask_2x.png"), cv2.cvtColor(rgba, cv2.COLOR_RGBA2BGRA), [cv2.IMWRITE_PNG_COMPRESSION, 9])
# ---------- 9 Â· the reveal map: the time of the nearest crack or chip, normalised ----------
tt = np.where(np.isfinite(chip_t) & (chipa > 0), np.minimum(chip_t, np.where(dist_ < hw + e + 1, reveal_src_t, np.inf)), reveal_src_t)
del chip_t, dist_
fin = np.isfinite(tt); tmax = float(tt[fin].max())
tn = np.where(fin, tt / tmax, 1.0).astype(np.float32)
tn2 = np.minimum(np.minimum(tn[0::2, 0::2], tn[1::2, 0::2]), np.minimum(tn[0::2, 1::2], tn[1::2, 1::2]))
rev = np.clip(np.round(tn2 * 255), 0, 255).astype(np.uint8)
# never revealed before its own pixel's neighbours: fill pixels where no crack is with the nearest crack's time (already so)
cv2.imwrite(os.path.join(OUT, "crack_reveal_2x.png"), rev, [cv2.IMWRITE_PNG_COMPRESSION, 9])
info = {"vx": vx, "hy": hy, "nodes": len(nodes), "edges": len(edges), "cracked_joints": len(used), "tile_cracks": len(tile_cracks),
        "chips": len(chips), "targets": len(targets), "tmax_lab_px": tmax, "maxflow": maxflow, "params": P,
        "cracked_joint_length_lab_px": sum(plen(edges[ei][2]) for ei in used)}
json.dump(info, open(os.path.join(WORK, "h2c_info.json"), "w"), indent=1)
print(json.dumps(info))
