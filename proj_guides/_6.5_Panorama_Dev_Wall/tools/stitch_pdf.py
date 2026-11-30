"""Verification only: rebuild each zone at 22 px/cm from its v3 PDF (cells without bleed) and measure the seams.
Geometry from make_a3.py / make_a3_v3.py: DPI 150, CELL 40 x 28.5 cm, MX 1.0, MY 0.6, BLEED 0.2, page 1 = map."""
import sys, json, os
from PIL import Image, ImageChops, ImageStat
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import pdfjpeg  # tools/pdfjpeg.py: reads the JPEG of each page of a Pillow-written PDF (no PyMuPDF / pdf2image on this computer)

SRC = "C:/Users/franc/Desktop/TileStories/TileStories/SourceMedia/Panorama/wall_photos/TileStories_impressao/v3/"
OUT = sys.argv[1]
DPI = 150; CM = DPI / 2.54; px = lambda cm: round(cm * CM)
CELL_W, CELL_H, MX, MY, BLEED, PXCM, ROWS = 40.0, 28.5, 1.0, 0.6, 0.2, 22.0, 4
ZONES = [("1", 9, "TileStories_v3_Zona1_A3_36folhas.pdf"), ("2", 7, "TileStories_v3_Zona2_A3_28folhas.pdf"),
         ("3", 8, "TileStories_v3_Zona3_A3_32folhas.pdf")]
cw, ch = round(CELL_W * PXCM), round(CELL_H * PXCM)          # 880 x 627
pw, ph = px(CELL_W + 2 * BLEED), px(CELL_H + 2 * BLEED)      # pasted size on the page
ox, oy = px(MX - BLEED), px(MY - BLEED)
sx, sy = pw / (CELL_W + 2 * BLEED), ph / (CELL_H + 2 * BLEED)
box = (ox + BLEED * sx, oy + BLEED * sy, ox + (BLEED + CELL_W) * sx, oy + (BLEED + CELL_H) * sy)
report = {}
for z, cols, f in ZONES:
    js = pdfjpeg.pages(SRC + f)
    assert len(js) == 1 + ROWS * cols, (z, len(js))
    im = Image.new("RGB", (cols * cw, ROWS * ch), "white")
    for r in range(ROWS):
        for c in range(cols):
            pg = pdfjpeg.page_image(js[1 + r * cols + c])
            cell = pg.resize((cw, ch), Image.LANCZOS, box=box)
            im.paste(cell, (c * cw, r * ch))
    im.save(f"{OUT}/pdf_zone_{z}.png")
    # seams: mean abs difference across each seam vs inside the cells (adjacent columns / rows)
    g = im.convert("L")
    def coldiff(x):
        return ImageStat.Stat(ImageChops.difference(g.crop((x - 1, 0, x, g.height)), g.crop((x, 0, x + 1, g.height)))).mean[0]
    def rowdiff(y):
        return ImageStat.Stat(ImageChops.difference(g.crop((0, y - 1, g.width, y)), g.crop((0, y, g.width, y + 1)))).mean[0]
    vs = [coldiff(c * cw) for c in range(1, cols)]
    vin = [coldiff(c * cw + cw // 2) for c in range(cols)] + [coldiff(c * cw + 7) for c in range(cols)]
    hs = [rowdiff(r * ch) for r in range(1, ROWS)]
    hin = [rowdiff(r * ch + ch // 2) for r in range(ROWS)] + [rowdiff(r * ch + 7) for r in range(ROWS)]
    report[z] = dict(size=im.size, v_seams=[round(v, 2) for v in vs], v_inside=round(sum(vin) / len(vin), 2),
                     h_seams=[round(v, 2) for v in hs], h_inside=round(sum(hin) / len(hin), 2))
    print(z, report[z], flush=True)
json.dump(report, open(f"{OUT}/pdf_seams.json", "w"), indent=1)
