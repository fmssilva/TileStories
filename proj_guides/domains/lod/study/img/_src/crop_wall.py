# LOD study: crops of the real Panorama wall (TileStories/Assets/Apps/Panorama/Content/PanoramaWall/Tiles, 22 px/cm) for the mockups.
# Run from the repo root: python proj_guides/domains/lod/study/img/_src/crop_wall.py
import glob, os, re
from PIL import Image
Image.MAX_IMAGE_PIXELS = None
T = 'TileStories/Assets/Apps/Panorama/Content/PanoramaWall/Tiles/'
tiles = [(f, float(re.search(r'_x([\d.]+)-', f).group(1))) for f in sorted(glob.glob(T + '*.png'))]
def crop(x0, x1, ppc, out):
    W = round((x1 - x0) * ppc); H = round(114 * ppc)
    canvas = Image.new('RGB', (W, H))
    for name, tx in tiles:
        im = Image.open(name); tw = im.size[0] / 22.0
        a, b = max(x0, tx), min(x1, tx + tw)
        if a >= b: continue
        part = im.crop((round((a - tx) * 22), 0, round((b - tx) * 22), im.size[1])).convert('RGB')
        part = part.resize((round((b - a) * ppc), H), Image.LANCZOS)
        canvas.paste(part, (round((a - x0) * ppc), 0))
    canvas.save(out, quality=84); print(out, canvas.size)
A = os.path.join(os.path.dirname(__file__), 'assets') + '/'
crop(1000, 2391.5, 3, A + 'wall_far.jpg')
crop(1700, 2200, 8, A + 'wall_mid.jpg')
crop(1880, 2100, 18, A + 'wall_near.jpg')
