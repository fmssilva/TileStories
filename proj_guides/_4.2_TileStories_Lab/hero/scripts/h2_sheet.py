"""Contact sheet of H2 frames composited over the registered wall. usage: h2_sheet.py <hero_dir> <out.png> frame.png..."""
import cv2, numpy as np, sys
HERO, OUT = sys.argv[1:3]
files = sys.argv[3:]
m = cv2.imread(HERO + "/source/registered_2x.jpg")
bgf = m[2 * 575:2 * 755, 2 * 682:2 * 862]
patch = cv2.imread(HERO + "/../hero_tmp_patch.png") if False else None
tiles = []
for fn in files:
    f = cv2.imread(fn, cv2.IMREAD_UNCHANGED)
    s = f.shape[0]
    bg = cv2.resize(bgf, (s, s), interpolation=cv2.INTER_CUBIC).astype(np.float32)
    a = f[..., 3:4].astype(np.float32) / 255
    o = f[..., :3].astype(np.float32) * a + bg * (1 - a)
    o = cv2.resize(o.astype(np.uint8), (300, 300), interpolation=cv2.INTER_AREA)
    cv2.putText(o, fn[-6:-4], (6, 20), cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 0, 255), 2)
    tiles.append(o)
while len(tiles) % 3: tiles.append(np.zeros_like(tiles[0]))
rows = [np.hstack(tiles[i:i + 3]) for i in range(0, len(tiles), 3)]
cv2.imwrite(OUT, np.vstack(rows))
