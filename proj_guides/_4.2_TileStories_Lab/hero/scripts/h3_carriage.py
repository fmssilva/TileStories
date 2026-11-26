"""H3 · the carriage: cut-out from the registered 2x mosaic, a cover patch, a 4-frame hand-warped wobble sprite sheet.
usage: python -I h3_carriage.py <hero_dir> <work_dir>
All coordinates below are 2x px inside the study's carriage crop (Lab x 40-140, y 660-705).
"""
import cv2, numpy as np, sys, os, json
HERO, WORK = sys.argv[1:3]
OUT = os.path.join(HERO, "H3"); os.makedirs(OUT, exist_ok=True); os.makedirs(WORK, exist_ok=True)
S = 2
CX0, CY0, CX1, CY1 = 40, 660, 140, 705                 # the study's crop, Lab px
m = cv2.imread(os.path.join(HERO, "source", "registered_2x.jpg"))
crop = m[CY0 * S:CY1 * S, CX0 * S:CX1 * S].copy()      # 200 x 90
h, w = crop.shape[:2]

# ---- the ink: darker than the glaze around it and blue (the grout is grey-brown)
g = cv2.cvtColor(crop, cv2.COLOR_BGR2GRAY).astype(np.float32)
bgl = cv2.morphologyEx(g, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (21, 21)))
bgl = cv2.GaussianBlur(bgl, (0, 0), 4)
dark = np.clip((bgl - g) / 60.0, 0, 1)
b, gg, r = [crop[..., i].astype(np.float32) for i in range(3)]
blue = np.clip((b - r - 8) / 40.0, 0, 1)
ink = dark * (0.35 + 0.65 * blue)
# keep the figure's zone only (the grout lines at the crop's top and left edge are out)
zone = np.zeros((h, w), np.uint8)
cv2.fillPoly(zone, [np.int32([[16, 30], [70, 26], [92, 18], [150, 16], [168, 40], [172, 70], [168, 84], [100, 86], [20, 86], [14, 60]])], 255)
sil = ((ink > 0.30) & (zone > 0)).astype(np.uint8) * 255
sil = cv2.morphologyEx(sil, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5)))
# fill only the coach's enclosed panels (holes inside its outline, x > 88), never the glaze between the horse's legs
ff = sil.copy(); msk = np.zeros((h + 2, w + 2), np.uint8)
cv2.floodFill(ff, msk, (0, 0), 255)
holes = cv2.bitwise_not(ff)
nh, hl, hs, _ = cv2.connectedComponentsWithStats(holes)
for i in range(1, nh):
    cx = hs[i, cv2.CC_STAT_LEFT] + hs[i, cv2.CC_STAT_WIDTH] / 2
    if cx > 88 and hs[i, cv2.CC_STAT_AREA] < 900:
        sil[hl == i] = 255
# the coach's body is solid (its white panels are painted glaze): its outline's convex hull, above the wheels' ground
coach_zone = np.zeros_like(sil); cv2.fillPoly(coach_zone, [np.int32([[92, 20], [148, 18], [162, 44], [166, 72], [100, 76], [94, 50]])], 255)
cz = sil & coach_zone
cnts, _ = cv2.findContours(cz, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
if cnts:
    hull = cv2.convexHull(np.vstack(cnts)); cv2.fillPoly(sil, [hull], 255)
n, lab, st, _ = cv2.connectedComponentsWithStats(sil)
keep = np.zeros_like(sil)
for i in range(1, n):
    if st[i, cv2.CC_STAT_AREA] > 60:
        keep[lab == i] = 255
sil = cv2.dilate(keep, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3)))
# the auto mask follows the bluish haze around the soft painting, so the silhouette is a hand polygon (2x crop px),
# trimmed to the ink found near it
poly = np.int32([[15,38],[22,35],[30,40],[55,42],[62,46],[78,44],[80,30],[88,27],[90,22],[118,20],[142,20],[146,30],[150,48],
                 [162,52],[167,62],[164,74],[150,77],[110,76],[98,72],[92,60],[80,56],[64,58],[62,70],[62,82],[56,82],[54,66],
                 [40,64],[36,72],[34,80],[28,80],[26,66],[20,60],[16,52]])
hand = np.zeros_like(sil); cv2.fillPoly(hand, [poly], 255)
near = cv2.dilate(sil, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (7, 7)))
sil = hand & near
alpha = cv2.GaussianBlur(sil.astype(np.float32) / 255, (0, 0), 1.3)
alpha = np.clip(alpha * 1.15, 0, 1)
cv2.imwrite(os.path.join(WORK, 'carriage_mask.png'), np.hstack([crop, cv2.cvtColor((alpha*255).astype(np.uint8), cv2.COLOR_GRAY2BGR)]))
ys, xs = np.where(alpha > 0.02)
bx0, by0, bx1, by1 = max(xs.min() - 3, 0), max(ys.min() - 6, 0), min(xs.max() + 4, w), min(ys.max() + 3, h)

# ---- the cover patch: the carriage's place inpainted (the wall without it)
reg = m[(CY0 - 20) * S:(CY1 + 20) * S, (CX0 - 20) * S:(CX1 + 20) * S].copy()
mk = np.zeros(reg.shape[:2], np.uint8)
mk[40:40 + h, 40:40 + w] = cv2.dilate(sil, np.ones((7, 7), np.uint8))
cover = cv2.inpaint(reg, mk, 7, cv2.INPAINT_TELEA)[40:40 + h, 40:40 + w]

# ---- the wobble: four hand warps (displacement fields from soft masks), a painted bob, not a rig
def soft(cx, cy, rx, ry):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    return np.exp(-(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2))
yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
coach = soft(124, 46, 34, 34)
horse_body = soft(42, 52, 26, 14)
legs_f = soft(30, 76, 9, 8)     # front legs
legs_b = soft(60, 76, 9, 8)     # hind legs
head = soft(20, 44, 9, 9)
wheel_r = soft(152, 62, 12, 12)
wheel_f = soft(106, 68, 10, 10)
frames = []
for k in range(4):
    ph = k * np.pi / 2
    dx = np.zeros((h, w), np.float32); dy = np.zeros((h, w), np.float32)
    # the coach rocks on its springs: up/down and a little pitch about the rear wheel
    bob = 1.2 * np.sin(ph)
    pitch = np.deg2rad(1.1 * np.sin(ph + 0.6))
    rx_, ry_ = xx - 152, yy - 70
    dx += coach * (-(rx_ * np.cos(pitch) - ry_ * np.sin(pitch) - rx_))
    dy += coach * (-(rx_ * np.sin(pitch) + ry_ * np.cos(pitch) - ry_) - bob)
    # the horse trots: legs swing in opposite phases, the body and head nod
    dx += legs_f * 2.4 * np.sin(ph) + legs_b * -2.4 * np.sin(ph)
    dy += horse_body * -0.8 * np.abs(np.sin(ph)) + head * -1.2 * np.sin(ph + 0.8)
    # the wheels turn a few degrees (the spokes shift)
    for wm, cx, cy in ((wheel_r, 152, 62), (wheel_f, 106, 68)):
        a = np.deg2rad(12 * k)
        ux, uy = xx - cx, yy - cy
        dx += wm * (ux * np.cos(a) - uy * np.sin(a) - ux) * 0.6
        dy += wm * (ux * np.sin(a) + uy * np.cos(a) - uy) * 0.6
    mapx, mapy = xx + dx, yy + dy
    col = cv2.remap(crop, mapx, mapy, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)
    al = cv2.remap(alpha, mapx, mapy, cv2.INTER_LINEAR, borderValue=0)
    rgba = np.dstack([col, (al * 255).astype(np.uint8)])
    frames.append(rgba[by0:by1, bx0:bx1])
fw, fh = bx1 - bx0, by1 - by0
sheet = np.hstack(frames)
cutout = np.dstack([crop, (alpha * 255).astype(np.uint8)])[by0:by1, bx0:bx1]
cv2.imwrite(os.path.join(OUT, "carriage_cutout.png"), cutout)
cv2.imwrite(os.path.join(OUT, "carriage_sheet.png"), sheet)
cv2.imwrite(os.path.join(OUT, "carriage_cover.png"), cover[by0:by1, bx0:bx1])
box = dict(x0=CX0 + bx0 / S, y0=CY0 + by0 / S, x1=CX0 + bx1 / S, y1=CY0 + by1 / S)
sprite = {
    "sheet": "carriage_sheet.png", "layout": "frames left to right in one row", "frames": 4,
    "frame_size_px": [int(fw), int(fh)], "px_per_lab_px": S, "fps": 8, "loop": True,
    "box_lab_px": {k: round(float(v), 1) for k, v in box.items()},
    "cutout": "carriage_cutout.png", "cover": "carriage_cover.png",
    "cover_note": "the wall with the carriage inpainted away (OpenCV Telea); draw it over the box while the sprite travels, so the carriage is not seen twice",
    "anchor": "frame px (0,0) = box top-left; the wheels' ground line is at about y = %d px of the frame" % int(80 - by0),
    "facing": "left (the horse leads to the left): move it along the quay toward -x",
    "how": "four hand warps of the cut-out (soft displacement fields: the coach rocks on its springs, the horse's legs swing in opposite phases, the head nods, the wheels turn 12 degrees a frame); painted pixels only, nothing generated"
}
json.dump(sprite, open(os.path.join(OUT, "sprite.json"), "w"), indent=1)
# review: the four frames large over the glaze colour, and the cut-out over a dark ground
big = cv2.resize(sheet, None, fx=3, fy=3, interpolation=cv2.INTER_CUBIC)
glaze = np.full(big.shape[:2] + (3,), (205, 222, 232), np.uint8)
a = big[..., 3:4].astype(np.float32) / 255
rev = (big[..., :3] * a + glaze * (1 - a)).astype(np.uint8)
dk = (big[..., :3] * a + np.full_like(rev, 40) * (1 - a)).astype(np.uint8)
cv2.imwrite(os.path.join(WORK, "carriage_review.png"), np.vstack([rev, dk]))
print("carriage", fw, fh, box)
