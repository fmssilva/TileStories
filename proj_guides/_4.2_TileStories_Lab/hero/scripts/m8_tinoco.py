# M8's draft (round 80 -> 100 % . The map, part 3; study _4.10 M8): Tinoco's 1650 plan of Lisbon as a drape for the wall, from the
# Biblioteca Nacional de Portugal's public copy of the 1853 lithograph (purl.pt/4503, C.C. 1081 A; public domain by age: Tinoco died in
# 1689, the print is of 1853). Cuts the plan's west part (the Bairro Alto, the Chiado, the Paco da Ribeira: the part that reaches the Lab
# painting's section), takes the paper away (each pixel's darkness against its blurred paper, so the creases and the browning go) and
# keeps the ink as a dark sepia with its alpha: lab_src/assets/tinoco_1650_plan.png. The control points are marked by hand on the scan
# (its pixels; core/media.js's record holds them in the draft's pixels: (x - CROP[0]) * K).
# Run: python hero/scripts/m8_tinoco.py <the scan's path>
import sys, os
from PIL import Image, ImageFilter, ImageOps
H = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(H, '..', 'lab_src', 'assets', 'tinoco_1650_plan.png')
CROP = (150, 100, 1650, 2400)   # the scan's pixels: x0, y0, x1, y1
K = 0.6                          # the draft's scale
INK = (52, 32, 18)               # a dark sepia ink
im = Image.open(sys.argv[1]).convert('L').crop(CROP)
im = im.resize((round(im.width * K), round(im.height * K)), Image.LANCZOS)
paper = im.filter(ImageFilter.GaussianBlur(18))
a = Image.new('L', im.size)
px, pp, pa = im.load(), paper.load(), a.load()
for y in range(im.height):
    for x in range(im.width):
        d = (pp[x, y] - px[x, y]) / max(1, pp[x, y])   # darker than its paper
        pa[x, y] = max(0, min(255, int((d - 0.12) * 520)))
out = Image.new('RGBA', im.size, INK + (0,))
out.putalpha(a)
out.save(OUT, optimize=True)
print('tinoco', out.size, os.path.getsize(OUT), 'bytes')
