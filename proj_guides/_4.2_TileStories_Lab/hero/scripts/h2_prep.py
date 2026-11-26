"""H2 prep: the Roofline texture (4x Lab px) and an optional cover patch, from the registered 2x mosaic.
usage: python -I h2_prep.py <hero_dir> <work_dir>
"""
import cv2, numpy as np, sys, os, json
HERO, WORK = sys.argv[1:3]
os.makedirs(WORK, exist_ok=True)
m = cv2.imread(os.path.join(HERO, "source", "registered_2x.jpg"))
S = 2
x0, y0, x1, y1 = 712, 588, 832, 636  # Roofline part, Lab photo px (places.js box * 2)
crop = m[y0 * S:y1 * S, x0 * S:x1 * S]
tex = cv2.resize(crop, None, fx=2, fy=2, interpolation=cv2.INTER_LANCZOS4)  # 4x Lab px
bl = cv2.GaussianBlur(tex, (0, 0), 1.2)
tex = cv2.addWeighted(tex, 1.35, bl, -0.35, 0)
cv2.imwrite(os.path.join(WORK, "roofline_tex.png"), tex)
# cover patch (what shows once the roofline has gone): the band of houses just above the box, as the buildings behind it,
# feathered into the box's edges (Telea inpainting smeared a 120 x 48 px hole)
hgt = (y1 - y0) * S
band = m[y0 * S - hgt:y0 * S, x0 * S:x1 * S].astype(np.float32)
orig = m[y0 * S:y1 * S, x0 * S:x1 * S].astype(np.float32)
patch = band.copy()
cv2.imwrite(os.path.join(WORK, "cover_patch_2x.png"), patch.astype(np.uint8))
print(tex.shape, patch.shape)
