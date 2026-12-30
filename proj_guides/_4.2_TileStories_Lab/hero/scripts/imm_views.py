# S-WL-IMMERSIVE mock: one act (1756 rebuild, S3 plate) on the LivingRoom face v2-A, seen from 5 m, 2 m, 0.5 m, 45° side, lying, high.
# Reuses the S-WL-CINEMA plate (img/cinema/r1756_cinema.jpg) and its Depth Anything V2 Small map (img/cinema/peek_depth.jpg, inferno, inverted here).
# Geometry = cin_peek.py (re-projection from the painter's eye, ground flush with the panel's bottom edge, backdrop 14 m) + the ladder's options:
#   L0 flat plate · L1 parallel cards only · L2 diorama window + cards (+ depth eased by distance) · L3 L2 + river skirt in front of the wall (boat, fish).
# Point splats with a z-buffer (a mock of the displaced grid mesh); the real joints are drawn on the wall plane last. $0, local only.
import cv2, numpy as np, os, sys
ROOT = sys.argv[1]                     # proj_guides/domains/wall-life/study/img
OUT = os.path.join(ROOT, 'immersive'); os.makedirs(OUT, exist_ok=True)
WW, WH, HB = 2.40, 1.14, 0.80          # panel width, height, bottom above the floor (m)
D0, YH = 2.0, 0.18                     # painter's eye distance, horizon above panel centre
ZB = float(os.environ.get('IMM_ZB', 4))   # backdrop depth behind the wall: 4 m = the compressed stage (recommended), 14 m = the true panorama
SUF = '' if ZB == 4 else '_zb%d' % ZB
SKY = ZB == 4                          # the window's clear colour = the plate's sky (else purple = nothing painted there)
PW, PH = 1600, 760
COLS = [18,112,208,299,394,490,585,680,765,851,947,1041,1138,1232,1327,1422,1516,1599]; ROWS = [0,94,190,285,380,476,571,665,759]

# ---- plate without the baked joints, depth from the inferno map ----
plate = cv2.imread(os.path.join(ROOT, 'cinema', 'r1756_cinema.jpg'))[140:]
jm = np.zeros((PH, PW), np.uint8)
for c in COLS: cv2.line(jm, (c, 0), (c, PH), 255, 9)
for r in ROWS: cv2.line(jm, (0, r), (PW, r), 255, 9)
plate = cv2.inpaint(plate, jm, 5, cv2.INPAINT_TELEA)
dimg = cv2.imread(os.path.join(ROOT, 'cinema', 'peek_depth.jpg')).astype(np.float32)
lut = cv2.applyColorMap(np.arange(256, dtype=np.uint8).reshape(-1, 1), cv2.COLORMAP_INFERNO).reshape(256, 3).astype(np.float32)
flat = dimg.reshape(-1, 3); d = np.empty(len(flat), np.float32)
for i in range(0, len(flat), 60000):
    blk = flat[i:i + 60000]; d[i:i + 60000] = np.argmin(((blk[:, None, :] - lut[None]) ** 2).sum(-1), 1) / 255.0
d = d.reshape(PH, PW)
d = cv2.inpaint((d * 255).astype(np.uint8), jm, 5, cv2.INPAINT_TELEA)
d = cv2.GaussianBlur(cv2.medianBlur(d, 11).astype(np.float32) / 255, (0, 0), 1.5)

# ---- cards: tall near things lifted onto their own fronto-parallel plane at their foot (2-6 per act) ----
CARDS = {'tower': (150, 290, 480, 660), 'ships': (1380, 470, 1600, 670), 'boat': (830, 590, 990, 760)}   # x0,y0,x1,y1 in panel px
rowmed = np.median(d, 1, keepdims=True)
cardmask = {}
for k, (x0, y0, x1, y1) in CARDS.items():
    m = np.zeros((PH, PW), np.uint8); sub = (d[y0:y1, x0:x1] > rowmed[y0:y1] + 0.06)
    if k != 'tower':   # boats sit on water: cut what is not water (water is blue-ish: B >= R)
        b, g_, r_ = [plate[y0:y1, x0:x1, i].astype(int) for i in range(3)]; sub = (r_ > b + 12)
    m[y0:y1, x0:x1] = sub * 255
    m = cv2.morphologyEx(m, cv2.MORPH_OPEN, np.ones((5, 5), np.uint8)); m = cv2.dilate(m, np.ones((5, 5), np.uint8))
    cardmask[k] = m
allc = np.maximum.reduce(list(cardmask.values()))
# background behind the cards: a shifted copy of the neighbouring plate (mock of the AI fill: Qwen-Image-Layered / an edit take)
SHIFT = {'tower': 340, 'ships': -200, 'boat': -170}
bg, dbg = plate.copy(), d.copy()
for k, m in cardmask.items():
    mm = cv2.dilate(m, np.ones((9, 9), np.uint8)) > 0
    bg[mm] = np.roll(plate, -SHIFT[k], axis=1)[mm]; dbg[mm] = np.roll(d, -SHIFT[k], axis=1)[mm]
# outpaint mock: the plate and its depth mirrored beyond the panel (sides 320 px, sky 240 px); hidden by the stencil from the painter's eye
PX, PT = 320, 240
def pad(a, mode=cv2.BORDER_REFLECT): return cv2.copyMakeBorder(a, PT, 0, PX, PX, mode)
plate, bg, d, dbg = pad(plate), pad(bg), pad(d), pad(dbg)
cardmask = {k: pad(m, cv2.BORDER_CONSTANT) for k, m in cardmask.items()}; allc = pad(allc, cv2.BORDER_CONSTANT)
if not SUF: cv2.imwrite(os.path.join(OUT, 'layers_masks.jpg'), np.hstack([cv2.addWeighted(plate, 0.5, cv2.merge([allc] * 3), 0.5, 0), bg]))

UP = 1.5
QW, QH = PW + 2 * PX, PH + PT
def grid(w, h):
    xs = ((np.arange(w) + 0.5) / w * QW - PX) / PW * WW - WW / 2; ys = HB + WH - ((np.arange(h) + 0.5) / h * QH - PT) / PH * WH
    return np.meshgrid(xs, ys)
e0 = np.array([0, HB + WH / 2 + YH, -D0])
def s_of(dm, X, Y):
    dy = Y - e0[1]; s_ground = np.where(dy < -1e-4, (HB - e0[1]) / np.minimum(dy, -1e-4), 1e9); s_back = (ZB + D0) / D0
    s_geo = np.minimum(s_ground, s_back)
    rows = np.where(Y[:, 0] < e0[1] - 0.03)[0]
    dr = np.array([np.median(dm[r]) for r in rows]); sr = s_geo[rows, 0]
    o = np.argsort(dr); dr, sr = dr[o], np.maximum.accumulate(sr[o][::-1])[::-1]
    s = np.interp(dm, dr, sr, left=s_back, right=1.0)
    return np.clip(np.minimum(s, s_geo), 1.0, s_back), s_ground
def up(a, interp=cv2.INTER_CUBIC): return cv2.resize(a, (int(QW * UP), int(QH * UP)), interpolation=interp)
X, Y = grid(int(QW * UP), int(QH * UP))
S_bg, S_gr = s_of(up(dbg), X, Y)
S_full, _ = s_of(up(d), X, Y)
BG, PL = up(bg), up(plate)
Mk = {k: up(m, cv2.INTER_NEAREST) > 127 for k, m in cardmask.items()}

def reproj(s, k):        # k = depth amount: 1 = the diorama, 0 = the flat plate
    s = 1 + k * (s - 1)
    return np.stack([e0[0] + s * (X - e0[0]), e0[1] + s * (Y - e0[1]), e0[2] + s * (0 - e0[2])], -1)

def scene(opt, k=1.0):
    """point layers: (P, C, behind_window)"""
    L = []
    if opt == 'L0':
        L.append((reproj(S_full, 0).reshape(-1, 3), PL.reshape(-1, 3), True)); return L
    if opt == 'L1':   # layered parallax: a full back plane + 2 bands + the cards, each a flat plane parallel to the wall (4-6 layers)
        sback = (ZB + D0) / D0; smid = 1 + 0.45 * (sback - 1); snear = 1 + 0.12 * (sback - 1)
        L.append((reproj(np.full_like(S_full, sback), k).reshape(-1, 3), BG.reshape(-1, 3), True))
        for lim, sv in ((smid + 0.3, smid), (snear + 0.15, snear)):
            mm = (S_bg <= lim).reshape(-1); L.append((reproj(np.full_like(S_full, sv), k).reshape(-1, 3)[mm], BG.reshape(-1, 3)[mm], True))
        opt = 'cards'
    if opt != 'cards': L.append((reproj(S_bg, k).reshape(-1, 3), BG.reshape(-1, 3), True))
    for name, m in Mk.items():
        if opt == 'L3' and name == 'boat': continue
        foot = np.max(np.where(m.any(1))[0]); sf = np.median(S_gr[foot - 2, m[foot - 2]]) if m[foot - 2].any() else 1.2
        sc = np.full(m.sum(), min(max(sf, 1.02), (ZB + D0) / D0))
        P = np.stack([e0[0] + sc * (X[m] - e0[0]), e0[1] + sc * (Y[m] - e0[1]), e0[2] + sc * (0 - e0[2])], -1)
        L.append((np.stack([X[m], Y[m], np.zeros(m.sum())], -1) * (1 - k) + P * k - [0, 0, 0.003], PL[m], True))   # 3 mm toward the eye: never z-fights its background
    if opt == 'L3':   # the river skirt: water plane at the panel's bottom edge, 45 cm in front of the wall; the boat sails out on it; fish below
        nx, nz = 480, 90
        xs = np.linspace(-WW / 2, WW / 2, nx); zs = np.linspace(-0.45, 0, nz); XX, ZZ = np.meshgrid(xs, zs)
        hh, ww_ = PL.shape[:2]; water = cv2.resize(PL[hh - 110:hh - 8, ww_ - int(PX * UP) - 650:ww_ - int(PX * UP) - 80], (nx, nz))
        fade = np.clip((ZZ + 0.45) / 0.2, 0, 1)[..., None]           # the skirt fades into the room at its front edge (wall-through)
        L.append((np.stack([XX, np.full_like(XX, HB), ZZ], -1).reshape(-1, 3), water.reshape(-1, 3).astype(np.float32), ('water', fade.reshape(-1))))
        m = Mk['boat']; bx, by = X[m], Y[m]
        P = np.stack([bx + 0.25, by - by.min() + HB - 0.02, np.full(m.sum(), -0.22)], -1)
        L.append((P, PL[m], False))
        rng = np.random.default_rng(3); F = []; FC = []
        for i in range(7):   # placeholder fish under the skirt (study mock, not art)
            cx, cz, cy = rng.uniform(-1.0, 1.0), rng.uniform(-0.4, -0.05), HB - rng.uniform(0.04, 0.14)
            t = np.linspace(0, 1, 40)[:, None]; a = np.linspace(0, 2 * np.pi, 40)[None]
            r = np.sqrt(t) * 0.05
            F.append(np.stack([cx + r * np.cos(a) * 1.6, np.full((40, 40), cy), cz + r * np.sin(a) * 0.5], -1).reshape(-1, 3)); FC.append(np.tile([[120, 110, 60]], (1600, 1)))
        L.append((np.vstack(F), np.vstack(FC).astype(np.float32), 'fish'))
    return L

SKYC = np.median(plate[PT:PT + 40, PX:-PX].reshape(-1, 3), 0)
def render(layers, eye, look, fov=62, OW=1200, OH=700, joints=0.45, void=(70, 40, 120)):
    eye = np.array(eye, float); f = np.array(look, float) - eye; f /= np.linalg.norm(f)
    r = np.cross([0, 1, 0], f); r /= np.linalg.norm(r); u = np.cross(f, r)
    fl = OW / 2 / np.tan(np.radians(fov / 2))
    def proj(P): v = P - eye; z = v @ f; return OW / 2 + fl * (v @ r) / z, OH / 2 - fl * (v @ u) / z, z
    out = np.zeros((OH, OW, 3), np.float32); zb = np.full((OH, OW), 1e9, np.float32)
    # the room: floor and the wall around the panel
    yy, xx = np.mgrid[0:OH, 0:OW]; dirs = (xx[..., None] - OW / 2) / fl * r + (OH / 2 - yy[..., None]) / fl * u + f
    tw = (0 - eye[2]) / np.where(np.abs(dirs[..., 2]) < 1e-6, 1e-6, dirs[..., 2]); tf = (0 - eye[1]) / np.where(np.abs(dirs[..., 1]) < 1e-6, 1e-6, dirs[..., 1])
    tw = np.where(tw > 0, tw, 1e9); tf = np.where(tf > 0, tf, 1e9)
    out[:] = (40, 36, 34); out[tf < tw] = (58, 66, 74); out[tw <= tf] = (150, 146, 140)
    hit = eye + tw[..., None] * dirs
    inwin = (tw <= tf) & (np.abs(hit[..., 0]) <= WW / 2) & (hit[..., 1] >= HB) & (hit[..., 1] <= HB + WH)
    out[inwin] = SKYC if SKY else void; zb[:] = np.where(tw <= tf, tw * np.linalg.norm(dirs, axis=-1), tf * np.linalg.norm(dirs, axis=-1))
    zb[inwin] = 1e9
    under = eye[1] < HB
    if not under: layers = [x for x in layers if not isinstance(x[2], tuple)] + [x for x in layers if isinstance(x[2], tuple)]
    filled = np.zeros((OH, OW), np.uint8)
    for P, C, tag in layers:
        if tag == 'fish' and not under: continue   # fish are seen from below, through the water ceiling
        px, py, z = proj(P); C = C.astype(np.float32)
        ok = (z > 0.05) & (px >= 1) & (px < OW - 2) & (py >= 1) & (py < OH - 2)
        if tag is True and eye[2] < 0:   # behind the wall: only through the window (the stencil)
            t = (0 - eye[2]) / (P[:, 2] - eye[2] + 1e-9); hx = eye[0] + t * (P[:, 0] - eye[0]); hy = eye[1] + t * (P[:, 1] - eye[1])
            ok &= (np.abs(hx) <= WW / 2) & (hy >= HB) & (hy <= HB + WH) & (P[:, 2] >= -5e-3)
        if isinstance(tag, tuple):   # the water skirt: from below it is a lit ceiling of water, from above the river
            a = tag[1] * (0.55 if under else 0.85)
            C = C * (np.array([1.15, 0.95, 0.65]) if under else 1.0)
        else: a = None
        ix = px[ok].astype(int); iy = py[ok].astype(int); zz = (z[ok] * np.linalg.norm((P[ok] - eye), axis=1) / np.maximum(z[ok], 1e-6)); cc = C[ok]
        aa = a[ok] if a is not None else None
        o = np.argsort(-zz); ix, iy, zz, cc = ix[o], iy[o], zz[o], cc[o]; aa = aa[o] if aa is not None else None
        sz = np.where(zz < 0.9, 3, 2)
        for dx in (0, 1, 2):
            for dy in (0, 1, 2):
                sel = (sz > max(dx, dy)); jx, jy = ix[sel] + dx, iy[sel] + dy; jx = np.clip(jx, 0, OW - 1); jy = np.clip(jy, 0, OH - 1)
                vis = zz[sel] < zb[jy, jx]
                if aa is None:
                    out[jy[vis], jx[vis]] = cc[sel][vis]; zb[jy[vis], jx[vis]] = zz[sel][vis]; filled[jy[vis], jx[vis]] = 255
                else:
                    al = aa[sel][vis][:, None]; out[jy[vis], jx[vis]] = out[jy[vis], jx[vis]] * (1 - al) + cc[sel][vis] * al
    out = out.clip(0, 255).astype(np.uint8)
    holes = (cv2.morphologyEx(filled, cv2.MORPH_CLOSE, np.ones((9, 9), np.uint8)) > 0) & (filled == 0) & inwin
    out = cv2.inpaint(out, holes.astype(np.uint8) * 255, 3, cv2.INPAINT_TELEA)
    # the real joints, on the wall plane (mullions in front of the city)
    lay = out.copy()
    def wline(a, b):
        A, B = np.array(a) - eye, np.array(b) - eye; za, zb_ = A @ f, B @ f
        if za < 0.05 or zb_ < 0.05: return
        p = (int(OW / 2 + fl * (A @ r) / za), int(OH / 2 - fl * (A @ u) / za)); q = (int(OW / 2 + fl * (B @ r) / zb_), int(OH / 2 - fl * (B @ u) / zb_))
        cv2.line(lay, p, q, (196, 206, 212), 2 if np.linalg.norm(eye) < 1.2 else 1, cv2.LINE_AA)
    for c in COLS: X0 = c / PW * WW - WW / 2; wline([X0, HB + WH, 0], [X0, HB, 0])
    for rr in ROWS: Y0 = HB + WH - rr / PH * WH; wline([-WW / 2, Y0, 0], [WW / 2, Y0, 0])
    if joints: out = cv2.addWeighted(lay, joints, out, 1 - joints, 0)
    cor = np.array([[-WW / 2, HB + WH, 0], [WW / 2, HB + WH, 0], [WW / 2, HB, 0], [-WW / 2, HB, 0]]) - eye; zc = cor @ f
    if (zc > 0.05).all():
        poly = np.stack([OW / 2 + fl * (cor @ r) / zc, OH / 2 - fl * (cor @ u) / zc], 1).astype(np.int32); cv2.polylines(out, [poly], True, (205, 220, 235), 2, cv2.LINE_AA)
    return out

C = HB + WH / 2
VIEWS = {   # eye (x, height above floor, z = -distance), look-at, fov
    '5m':    ([0.0, 1.60, -5.0], [0, C, 0], 50),
    '2m':    ([0.25, 1.60, -2.0], [0, C, 0.5], 62),
    '05m':   ([0.15, 1.50, -0.5], [0.0, HB + 0.2, 1.2], 70),
    'side45':([-1.75, 1.50, -1.55], [0.1, C - 0.15, 0.2], 62),
    'low':   ([0.20, 0.30, -1.20], [0.0, C + 0.1, 0.6], 70),
    'high':  ([0.0, 2.45, -0.90], [0.0, HB, 0.9], 66),
}
def ease_angle(eye):   # depth amount by the view angle off the wall's normal: full <= 30°, 0.35 at >= 65° (keeps the eye in the diorama's good cone)
    v = np.array([0, C, 0]) - np.array(eye); a = np.degrees(np.arccos(abs(v[2]) / np.linalg.norm(v)))
    return float(np.interp(a, [30, 65], [1.0, 0.35]))
def ease(dist):   # depth amount by the eye's distance: full at <= 2.5 m, a painting (0.15) at >= 5 m
    return float(np.interp(dist, [2.5, 5.0], [1.0, 0.15]))
def lab(img, t, red=False):
    cv2.rectangle(img, (0, 0), (img.shape[1], 34), (20, 20, 20), -1)
    cv2.putText(img, t, (10, 24), cv2.FONT_HERSHEY_SIMPLEX, 0.62, (80, 80, 255) if red else (235, 235, 235), 1, cv2.LINE_AA); return img
jobs = sys.argv[2:] or ['all']
if 'all' in jobs or 'rec' in jobs:   # the recommended option (L3 = L2 + skirt) at the six eyes, depth eased by distance
    for v, (e, l, fov) in VIEWS.items():
        k = ease(abs(e[2])) * ease_angle(e); cv2.imwrite(os.path.join(OUT, 'rec_%s%s.jpg' % (v, SUF)), render(scene('L3', k), e, l, fov))
        if v in ('side45', 'high'): cv2.imwrite(os.path.join(OUT, 'raw_%s_no_ease%s.jpg' % (v, SUF)), render(scene('L3', ease(abs(e[2]))), e, l, fov))
    e, l, fov = VIEWS['5m']; cv2.imwrite(os.path.join(OUT, 'raw_5m_no_ease%s.jpg' % SUF), render(scene('L3', 1.0), e, l, fov))
if 'all' in jobs or 'ladder' in jobs:   # the ladder at one eye (2 m, a bit to the side and up)
    e, l, fov = [-1.1, 1.75, -1.7], [0.1, C - 0.1, 0.3], 62
    for o in ('L0', 'L1', 'L2', 'L3'): cv2.imwrite(os.path.join(OUT, 'ladder_%s%s.jpg' % (o, SUF)), render(scene(o), e, l, fov))
if 'all' in jobs or 'open' in jobs:     # the wall opens: depth 0 -> 0.5 -> 1 after the S3 front has arrived
    e, l, fov = VIEWS['side45']
    for k in (0.0, 0.5, 1.0): cv2.imwrite(os.path.join(OUT, 'open_%02d%s.jpg' % (int(k * 10), SUF)), render(scene('L2', k), e, l, fov))
if 'all' in jobs or 'joints' in jobs:   # SP6 at 0.5 m: joints on / off
    e, l, fov = VIEWS['05m']
    cv2.imwrite(os.path.join(OUT, 'joints_off_05m%s.jpg' % SUF), render(scene('L3'), e, l, fov, joints=0))
if 'all' in jobs or 'enter' in jobs:    # the limit: an eye inside the diorama (behind the wall, at quay level)
    cv2.imwrite(os.path.join(OUT, 'enter_inside%s.jpg' % SUF), render(scene('L2'), [-0.3, HB + 0.25, 1.2], [-0.6, HB + 0.3, 6.0], 70))
    cv2.imwrite(os.path.join(OUT, 'nocards_05m%s.jpg' % SUF), render([(reproj(S_full, 1).reshape(-1, 3), PL.reshape(-1, 3), True)], *VIEWS['05m']))
if 'all' in jobs or 'parallax' in jobs:  # «parallax = cheap wow?»: the same act from 2 eyes 0.8 m apart at 1.8 m, L1 layered planes vs L2 depth mesh
    for o in ('L1', 'L2'):
        for side, x in (('left', -0.4), ('right', 0.4)):
            cv2.imwrite(os.path.join(OUT, 'parallax_%s_%s%s.jpg' % (o, side, SUF)), render(scene(o), [x, 1.60, -1.8], [0, C, 0.4], 62))
print('ok')
