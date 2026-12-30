# -*- coding: utf-8 -*-
"""S-WL-BREAK · draft: the fire life (D10 takes b + d) on the LivingRoom face v2-A, with its curve under it ($0).
One life value u (0 = start moment, 1 = end moment) drives everything: fire F(u), smoke S(u), the spread front,
the b -> d look, the amber light. The atlases are split into a flame layer and a smoke layer by colour (draft only;
the final art ships the two as separate atlases, so the curve drives them apart).
python wl_fire_life_draft.py <face_print_v2_a.png> <F1/takes dir> <out_dir>
"""
import sys, os, math
import numpy as np, cv2

FACE, TAKES, OUT = sys.argv[1], sys.argv[2], sys.argv[3]
os.makedirs(OUT, exist_ok=True)
face = cv2.imread(FACE)
WX0, WY0, WX1, WY1 = 3020, 640, 3580, 1140
win = face[WY0:WY1, WX0:WX1].astype(np.float32)
H, W = win.shape[:2]
ROOF = 1000 - WY0                         # the palace roof line, window px
AX0, AX1 = 3140 - WX0, 3440 - WX0         # the area (the palace façade); the fire starts at its left end
IGN = AX0 + 20

# the life curve (the developer's words, 30 Dec): (u, fire, smoke)
KEYS = [(0.00, 0.00, 0.00), (0.05, 0.15, 0.08), (0.22, 0.60, 0.35), (0.40, 1.00, 0.55), (0.58, 0.50, 1.00),
        (0.74, 0.10, 0.60), (0.86, 0.00, 0.30), (1.00, 0.00, 0.00)]
def curve(u, k):
    for (u0, *a), (u1, *b) in zip(KEYS, KEYS[1:]):
        if u0 <= u <= u1:
            x = (u - u0) / (u1 - u0); x = x * x * (3 - 2 * x)
            return a[k] + (b[k] - a[k]) * x
    return 0.0
F = lambda u: curve(u, 0)
S = lambda u: curve(u, 1)
SPREAD_END = 0.40                         # the front reaches the far end of the area at the peak

def load(t):
    a = cv2.imread(os.path.join(TAKES, t, "atlas_%s.png" % t), cv2.IMREAD_UNCHANGED).astype(np.float32)
    bgr, al = a[..., :3], a[..., 3] / 255
    hsv = cv2.cvtColor(a[..., :3].astype(np.uint8), cv2.COLOR_BGR2HSV).astype(np.float32)
    sat, val = hsv[..., 1] / 255, hsv[..., 2] / 255
    flame = np.clip((sat - 0.45) / 0.25, 0, 1) * np.clip((val - 0.45) / 0.2, 0, 1)
    flame = cv2.GaussianBlur(flame, (0, 0), 1.2)
    return bgr, al * flame, al * (1 - flame)
ATL = {t: load(t) for t in "bd"}
CELL, COLS, ROWS = 256, 8, 4
_v = np.minimum(np.arange(CELL), np.arange(CELL)[::-1]).astype(np.float32)
VIGN = np.outer(np.clip(_v / 60, 0, 1), np.clip(_v / 40, 0, 1))   # no card edge may ever show (the cell's own border)

def cell(t, layer, i):
    bgr, fa, sa = ATL[t]
    r, c = divmod(i % (COLS * ROWS), COLS)
    sl = (slice(r * CELL, (r + 1) * CELL), slice(c * CELL, (c + 1) * CELL))
    return bgr[sl], (fa if layer == "fire" else sa)[sl] * VIGN

def blit(cv, rgb, a, cx, base_y, w, alpha, add_light=False):
    if alpha <= 0.01 or w < 4: return
    h = w
    rgb = cv2.resize(rgb, (int(w), int(h)), interpolation=cv2.INTER_AREA)
    a = cv2.resize(a, (int(w), int(h)), interpolation=cv2.INTER_AREA) * alpha
    x0, y0 = int(cx - w / 2), int(base_y - h)
    xs0, ys0 = max(0, -x0), max(0, -y0)
    x1, y1 = min(W, x0 + int(w)), min(H, y0 + int(h))
    if x1 <= max(0, x0) or y1 <= max(0, y0): return
    sub = cv[max(0, y0):y1, max(0, x0):x1]
    rr = rgb[ys0:ys0 + sub.shape[0], xs0:xs0 + sub.shape[1]]
    aa = a[ys0:ys0 + sub.shape[0], xs0:xs0 + sub.shape[1]][..., None]
    if add_light:   # flame: screen-like, it lights rather than covers
        sub[:] = sub + (rr - sub * 0.5) * aa
    else:
        sub[:] = sub * (1 - aa) + rr * aa

CARDS = np.linspace(AX0 + 25, AX1 - 25, 5)
def render(u, t_s):
    cv = win.copy()
    f_all, s_all = F(u), S(u)
    front = IGN + (AX1 - IGN) * min(1, u / SPREAD_END)
    w_d = float(np.clip((u - 0.08) / 0.25, 0, 1))          # take b while small, take d from the spread on
    # amber light on the wall (the light element): grows with the fire actually burning
    lit = np.zeros((H, W), np.float32)
    for k, x in enumerate(CARDS):
        if x > front: continue
        age = min(1, (front - x) / 60 + 0.2)
        cv2.circle(lit, (int(x), ROOF - 20), 60, f_all * age, -1)
    lit = cv2.GaussianBlur(lit, (0, 0), 30)[..., None]
    cv[:] = cv * (1 - 0.35 * lit) + np.array([71, 179, 255], np.float32) * 0.35 * lit   # #FFB347, the amber token
    fr = int(t_s * 12)
    for layer in ("smoke", "fire"):
        for k, x in enumerate(CARDS):
            if x > front + 10: continue
            age = float(np.clip((front - x) / 50 + 0.25, 0, 1))  # a card just reached by the front is small
            if layer == "smoke":
                a = min(1, (s_all * min(1, age + 0.3)) ** 0.7 * 1.8)
                rise = 90 * (1 - f_all) * s_all                      # smoke lifts off the roof once the fire drops
                for t, wt in (("b", 1 - w_d), ("d", w_d)):
                    rgb, al = cell(t, "smoke", fr + 5 * k)
                    grey = np.array([128, 124, 122], np.float32)    # cool grey away from the fire, warm under it
                    rgb = rgb * 0.4 + grey * 0.6 * (0.8 + 0.4 * f_all)
                    blit(cv, rgb, al, x + 12 * math.sin(k * 2.1), ROOF + 20 - rise, 150 + 170 * s_all, a * wt)
            else:
                a = min(1, (f_all * age) ** 0.6 * 1.6)
                for t, wt in (("b", 1 - w_d), ("d", w_d)):
                    rgb, al = cell(t, "fire", fr + 7 * k)
                    blit(cv, rgb, al, x + 10 * math.sin(k * 1.7), ROOF + 40, 100 + 190 * f_all * age * (0.8 + 0.3 * math.cos(k)), a * wt, add_light=True)
    return cv.clip(0, 255).astype(np.uint8)

def label(img, text):
    out = img.copy()
    cv2.rectangle(out, (0, 0), (W, 26), (30, 26, 24), -1)
    cv2.putText(out, text, (8, 18), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (235, 235, 235), 1, cv2.LINE_AA)
    return out

SHOTS = [(0.05, "small fire, light smoke (b)"), (0.22, "spreads, more smoke"), (0.40, "peak fire, smoke mid (d)"),
         (0.58, "fire 50 %, smoke max"), (0.74, "fire 10 %, smoke mid"), (0.86, "smoke only 30 %"), (1.00, "gone")]
LIFE_S = 40.0
frames = [label(render(u, u * LIFE_S), "u %.2f  %s" % (u, s)) for u, s in SHOTS]
gap = np.full((H, 6, 3), 20, np.uint8)
strip = np.hstack(sum([[f, gap] for f in frames], [])[:-1])

# the curve under the strip, the same u axis as the frames
CW, CH, PAD = strip.shape[1], 220, 40
plot = np.full((CH, CW, 3), 24, np.uint8)
def px(u): return int(PAD + u * (CW - 2 * PAD))
def py(v): return int(CH - 40 - v * (CH - 80))
cv2.line(plot, (px(0), py(0)), (px(1), py(0)), (90, 90, 90), 1)
cv2.rectangle(plot, (px(0.22), py(1.05)), (px(0.58), py(0)), (60, 52, 44), -1)                 # a client's slice of the life
cv2.putText(plot, "client range example: 'only burning' u 0.22-0.58", (px(0.22) + 6, py(1.05) + 16), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (200, 200, 200), 1, cv2.LINE_AA)
for (u, _), fr_i in zip(SHOTS, range(len(SHOTS))):
    xc = (fr_i + 0.5) * (W + 6)
    cv2.line(plot, (px(u), py(0)), (int(xc), 0), (80, 80, 80), 1, cv2.LINE_AA)                   # which frame is which u
for k, col, name in ((0, (71, 179, 255), "fire F(u)"), (1, (200, 200, 200), "smoke S(u)")):
    pts = np.array([(px(u), py(curve(u, k))) for u in np.linspace(0, 1, 400)], np.int32)
    cv2.polylines(plot, [pts], False, col, 3, cv2.LINE_AA)
    for u, *v in KEYS:
        cv2.circle(plot, (px(u), py(v[k])), 5, col, -1, cv2.LINE_AA)
    cv2.putText(plot, name, (CW - 260, 40 + 26 * k), cv2.FONT_HERSHEY_SIMPLEX, 0.65, col, 2, cv2.LINE_AA)
cv2.line(plot, (px(0), py(0)), (px(SPREAD_END), py(0)), (71, 179, 255), 6)
cv2.putText(plot, "spread front crosses the area", (px(0.02), py(0) + 24), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (71, 179, 255), 1, cv2.LINE_AA)
cv2.putText(plot, "start moment (u 0)", (px(0) - 30, CH - 4), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (220, 220, 220), 1, cv2.LINE_AA)
cv2.putText(plot, "end moment (u 1)", (px(1) - 150, CH - 4), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (220, 220, 220), 1, cv2.LINE_AA)
cv2.imwrite(os.path.join(OUT, "fire_life_strip.jpg"), np.vstack([strip, plot]), [cv2.IMWRITE_JPEG_QUALITY, 88])
print("wrote", OUT)
