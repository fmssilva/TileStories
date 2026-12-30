"""U-WL-ART-1755 · the light atlas (act 1 dusk, act 2 the dust shaft): soft light cards drawn in numpy ($0), one 1024 atlas of 4 x 4
cells of 256 px, RGBA straight alpha, white-to-amber (the player tints by the amber token; no colour is final here).
Rows: 0 window glows (4 widths) · 1 lamp and candle halos (4 sizes) · 2 light shafts (4 spreads) · 3 ember and spark dots (4)
usage: python art_light.py <out_png>
"""
import sys
import numpy as np, cv2

C = 256
yy, xx = np.mgrid[0:C, 0:C].astype(np.float32) / (C - 1) * 2 - 1        # -1..1


def card(a, warm):
    col = np.dstack([np.ones_like(a), 0.86 - 0.16 * warm * (1 - a), 0.70 - 0.35 * warm * (1 - a)])   # hotter = whiter at the core
    return np.dstack([np.clip(col, 0, 1) * 255, np.clip(a, 0, 1) * 255]).astype(np.uint8)


cells = []
for wdt in (0.18, 0.28, 0.40, 0.55):                                     # a lit window: a soft rectangle and its bloom
    core = np.exp(-((xx / wdt) ** 8 + (yy / 0.35) ** 8))
    bloom = np.exp(-((xx / (wdt * 2.2)) ** 2 + (yy / 0.75) ** 2)) * 0.45
    cells.append(card(np.maximum(core, bloom), 1))
for r in (0.15, 0.3, 0.5, 0.8):                                           # a halo: a bright point in a wide falloff
    d = np.sqrt(xx ** 2 + yy ** 2)
    cells.append(card(np.exp(-(d / r) ** 2) + 0.5 * np.exp(-(d / (r * 0.25)) ** 2), 1))
for spread in (0.10, 0.18, 0.28, 0.40):                                  # a shaft from the top, widening down, fading at both ends
    t = (yy + 1) / 2
    half = 0.08 + spread * t
    a = np.exp(-(xx / half) ** 2) * np.clip(t / 0.15, 0, 1) * (1 - t) ** 0.7 * 0.85
    cells.append(card(a, 0.6))
rng = np.random.default_rng(1755)
for n in (1, 3, 8, 20):                                                   # embers: hot dots with a short glow
    a = np.zeros((C, C), np.float32)
    for _ in range(n):
        cx, cy, s = rng.uniform(-0.7, 0.7), rng.uniform(-0.7, 0.7), rng.uniform(0.02, 0.06)
        a = np.maximum(a, np.exp(-(((xx - cx) ** 2 + (yy - cy) ** 2) / s ** 2)))
    cells.append(card(a, 1))
atlas = np.zeros((4 * C, 4 * C, 4), np.uint8)
for k, c in enumerate(cells):
    atlas[(k // 4) * C:(k // 4 + 1) * C, (k % 4) * C:(k % 4 + 1) * C] = c
cv2.imwrite(sys.argv[1], cv2.cvtColor(atlas, cv2.COLOR_RGBA2BGRA))
print("light atlas", atlas.shape)
