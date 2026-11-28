"""H6 prep: the inputs for the two repaints, from the Commons photo only (no Lab-photo pixel is uploaded).

- colour back: the palace front, study 6's crop Lab x 560-1000, y 560-780 moved onto the Commons photo's full cover (x >= 576)
  and made 16:9: Lab x 580-1000, y 556-792, at 4 px per Lab px (1680 x 944); the reference is lab_src/assets/paco_hero.jpg
  (Dirk Stoop, c. 1662, public domain);
- cover patch: the Door shape (D.wall.pois twin_tower_church shape_2: the only "Door" shape on the wall; the palace has none),
  wall units x 525-543, y 334-362 = Lab px x 1050-1086, y 668-724; the crop round it Lab x 988-1148, y 636-756 (4:3) at 4 px per
  Lab px (640 x 480), plus a guide image with the door outlined.
Usage: python -I h6_prep.py <out_dir>
"""
import sys, os, json, shutil
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import commons_crop, mosaic_crop, REPO, cv2, np

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
P = (580.0, 556.0, 1000.0, 792.0)
img, v = commons_crop(*P, 4)
assert v.min() > 0
cv2.imwrite(os.path.join(OUT, "h6_palace.jpg"), img, [cv2.IMWRITE_JPEG_QUALITY, 95])
cv2.imwrite(os.path.join(OUT, "h6_palace_wall.png"), mosaic_crop(*P, 4))
shutil.copy(os.path.join(REPO, "proj_guides", "_4.2_TileStories_Lab", "lab_src", "assets", "paco_hero.jpg"), os.path.join(OUT, "paco_hero.jpg"))

# run 2 (2026-11-28, the developer: in the prototype any photo may be used, inputRights "prototype"): the colour back's input is
# study 6's own crop from the registered mosaic (the wall as the Lab shows it), Lab x 560-1000 made 16:9 round y 560-780
P2 = (560.0, 670.0 - 123.75, 1000.0, 670.0 + 123.75)
cv2.imwrite(os.path.join(OUT, "h6_palace_mosaic.jpg"), mosaic_crop(*P2, 4), [cv2.IMWRITE_JPEG_QUALITY, 95])

D = (988.0, 636.0, 1148.0, 756.0)
door_wu = [(525, 362), (525, 342), (534, 334), (543, 342), (543, 362)]   # the arch knot is "smooth": drawn as a round top below
img2, v2 = commons_crop(*D, 4)
assert v2.min() > 0
cv2.imwrite(os.path.join(OUT, "h6_door.jpg"), img2, [cv2.IMWRITE_JPEG_QUALITY, 95])
cv2.imwrite(os.path.join(OUT, "h6_door_wall.png"), mosaic_crop(*D, 4))
# the door's polygon in the crop's px (wall units x2 = Lab px, minus the crop's origin, x4)
def to_px(x, y):
    return ((x * 2 - D[0]) * 4, (y * 2 - D[1]) * 4)
mask = np.zeros(img2.shape[:2], np.uint8)
x0, y0 = to_px(525, 362); x1, _ = to_px(543, 362); _, ys = to_px(525, 342); _, yt = to_px(534, 334)
cx, r = (x0 + x1) / 2, (x1 - x0) / 2
pts = [(x0, y0), (x0, ys)] + [(cx - r * np.cos(a), ys - (ys - yt) * np.sin(a)) for a in np.linspace(0, np.pi, 24)] + [(x1, ys), (x1, y0)]
cv2.fillPoly(mask, [np.round(np.array(pts)).astype(np.int32)], 255)
cv2.imwrite(os.path.join(OUT, "h6_door_mask.png"), mask)
guide = img2.copy()
cnt, _ = cv2.findContours(mask, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE)
cv2.drawContours(guide, cnt, -1, (0, 0, 255), 3)
cv2.imwrite(os.path.join(OUT, "h6_door_guide.jpg"), guide, [cv2.IMWRITE_JPEG_QUALITY, 95])
json.dump({"palace_lab_px": P, "palace_mosaic_lab_px": P2, "door_crop_lab_px": D, "px_per_lab_px": 4, "door_shape_wall_units": door_wu,
           "door_box_lab_px": [1050, 668, 1086, 724]}, open(os.path.join(OUT, "h6_inputs.json"), "w"), indent=1)
print("ok", img.shape, img2.shape, int((mask > 0).sum()))
