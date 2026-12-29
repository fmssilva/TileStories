# U-MARK-STUDY: crops of the Panorama wall (panel frame, 22 px/cm tiles) for the mockups.
import sys
from PIL import Image
Image.MAX_IMAGE_PIXELS = None
T = 'TileStories/Assets/Apps/Panorama/Content/PanoramaWall/Tiles/'
tiles = [('panorama_panel_05_x1489.5-1861.8cm.png', 1489.5), ('panorama_panel_06_x1861.8-2234.2cm.png', 1861.8), ('panorama_panel_07_x2234.2-2391.5cm.png', 2234.2)]
def crop(x0, x1, ppc, out):
    W = round((x1 - x0) * ppc); H = round(114 * ppc)
    canvas = Image.new('RGB', (W, H))
    for name, tx in tiles:
        im = Image.open(T + name).convert('RGB'); tw = im.size[0] / 22.0
        a, b = max(x0, tx), min(x1, tx + tw)
        if a >= b: continue
        part = im.crop((round((a - tx) * 22), 0, round((b - tx) * 22), im.size[1]))
        part = part.resize((round((b - a) * ppc), H), Image.LANCZOS)
        canvas.paste(part, (round((a - x0) * ppc), 0))
    canvas.save(out, quality=84); print(out, canvas.size)
M = 'proj_guides/domains/markers/study/mockups/assets/'
crop(1830, 2070, 20, M + 'wall_hi.jpg')
crop(1490, 2391.5, 8, M + 'wall_mid.jpg')
