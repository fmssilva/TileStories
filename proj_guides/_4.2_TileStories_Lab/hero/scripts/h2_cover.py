"""H2 cover patch v2: what shows in the Roofline box once its shards have fallen. The panel's own painting one tile row up (the same
place in the tile above, so the tile joints line up), Poisson-blended (OpenCV seamlessClone) into the Lab photo round the box, its
edge feathered over 4 px: no visible rectangle.
usage: python -I h2_cover.py <lab_photo> <work_dir> [review_dir]
"""
import cv2, numpy as np, sys, os
LAB, WORK = sys.argv[1:3]
REV = sys.argv[3] if len(sys.argv) > 3 else WORK
L = cv2.imread(LAB)
S = 2
B2 = cv2.resize(L, None, fx=S, fy=S, interpolation=cv2.INTER_CUBIC)
x0, y0, x1, y1 = 712, 588, 832, 636          # the Roofline box, Lab px (places.js box x 2)
DY = -103                                     # one tile row up: the box's row starts at the joint y 554, the row above at 451
M = 10                                        # the blend's margin round the box (2x px)
X0, Y0, X1, Y1 = x0 * S, y0 * S, x1 * S, y1 * S
src = B2[Y0 + DY * S - M:Y1 + DY * S + M, X0 - M:X1 + M].copy()
# matched by tile: right of the vertical joint at x 791 the tile above is the hill's bare slope, so that part comes from the tile
# above and one to the left (its own left edge at the joint x 680), houses in both
JX, DX = 793, -111
src[:, (JX * S - (X0 - M)):] = B2[Y0 + DY * S - M:Y1 + DY * S + M, JX * S + DX * S:X1 + M + DX * S]
mask = np.zeros(src.shape[:2], np.uint8); mask[2:-2, 2:-2] = 255
centre = ((X0 + X1) // 2, (Y0 + Y1) // 2)
out = cv2.seamlessClone(src, B2, mask, centre, cv2.NORMAL_CLONE)
patch = out[Y0:Y1, X0:X1]
# alpha: opaque inside, feathered over the outer 4 px (the content there is already the wall's own, so any offset melts in)
h, w = patch.shape[:2]
d = np.minimum.reduce([np.arange(h)[:, None] + 0.5 + np.zeros((1, w)), (h - 0.5 - np.arange(h))[:, None] + np.zeros((1, w)),
                       np.arange(w)[None, :] + 0.5 + np.zeros((h, 1)), (w - 0.5 - np.arange(w))[None, :] + np.zeros((h, 1))])
a = np.clip(d / 4.0, 0, 1)
rgba = np.dstack([patch, (a * 255).round().astype(np.uint8)])
cv2.imwrite(os.path.join(WORK, "cover_patch_2x.png"), rgba)
# review: the wall round the box, before / with the patch, 3x
ctx = lambda im: cv2.resize(im[Y0 - 120:Y1 + 120, X0 - 120:X1 + 120], None, fx=1.5, fy=1.5, interpolation=cv2.INTER_CUBIC)
comp = B2.astype(np.float32).copy(); af = a[..., None]
comp[Y0:Y1, X0:X1] = patch * af + comp[Y0:Y1, X0:X1] * (1 - af)
cv2.imwrite(os.path.join(REV, "cover_patch_review.png"), np.hstack([ctx(B2), np.full((ctx(B2).shape[0], 8, 3), 255, np.uint8), ctx(comp.astype(np.uint8))]))
print("patch", rgba.shape)
