# U-TOPBAR-D-STUDY2: builds the 3 AR camera crops (assets/ar1..3.jpg) from the repo's tile wall photos. python make_ar.py
import os, random
from PIL import Image, ImageFilter, ImageDraw, ImageEnhance
R = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'assets')
W, H = 900, 600

def coeffs(src, dst):
    import numpy as np
    A = []
    for (x, y), (u, v) in zip(dst, src):
        A += [[x, y, 1, 0, 0, 0, -u * x, -u * y], [0, 0, 0, x, y, 1, -v * x, -v * y]]
    b = [c for p in src for c in p]
    return list(np.linalg.solve(np.array(A, float), np.array(b, float)))

def camera(im, dark=1.0, warm=(1.0, 1.0, 1.0), seed=1):
    im = im.filter(ImageFilter.GaussianBlur(0.6))
    im = ImageEnhance.Brightness(im).enhance(dark)
    r, g, b = im.split()
    im = Image.merge('RGB', [c.point(lambda v, k=k: min(255, int(v * k))) for c, k in zip((r, g, b), warm)])
    # lens vignette
    vg = Image.new('L', im.size, 0); d = ImageDraw.Draw(vg)
    for i in range(60):
        a = int(255 * (i / 60) ** 1.6)
        d.ellipse([-W * .35 + i * 6, -H * .45 + i * 5, W * 1.35 - i * 6, H * 1.45 - i * 5], fill=a)
    vg = vg.filter(ImageFilter.GaussianBlur(40))
    im = Image.composite(im, Image.new('RGB', im.size, (10, 10, 14)), vg.point(lambda v: 90 + int(v * 165 / 255)))
    # sensor noise
    random.seed(seed); n = Image.effect_noise(im.size, 18).convert('RGB')
    return Image.blend(im, n, 0.05)

# ar1: the Lisbon panorama wall (glass_panels v8 mock), dense rooftops, phone held a little tilted
a = Image.open(os.path.join(R, 'proj_guides/design_examples/glass_panels/v8_mock/wall.jpg')).convert('RGB')
a = a.crop((120, 250, 780, 690)).resize((W + 60, H + 40), Image.LANCZOS).rotate(-2.2, Image.BICUBIC, expand=False).crop((30, 20, 30 + W, 20 + H))
camera(a, 0.92, (1.0, 0.99, 0.97), 1).save(os.path.join(OUT, 'ar1.jpg'), quality=92)

# ar2: close-up of the harbour tiles (azulejo_detail), indoor exposure, dark grout and windows under the bar
b = Image.open(os.path.join(R, 'proj_guides/detail_card/content/images/azulejo_detail.jpg')).convert('RGB')
b = b.crop((60, 120, 1260, 920)).resize((W, H), Image.LANCZOS)
b = b.transform((W, H), Image.PERSPECTIVE, coeffs([(30, 20), (W - 20, 0), (W - 10, H), (15, H - 25)], [(0, 0), (W, 0), (W, H), (0, H)]), Image.BICUBIC)
b = ImageEnhance.Contrast(b).enhance(1.35)
camera(b, 0.78, (1.04, 0.98, 0.9), 2).save(os.path.join(OUT, 'ar2.jpg'), quality=92)

# ar3: a room corner: shadowed plaster wall at the left, the tile wall receding at the right (KIT-HELPERS wall.jpg)
c = Image.open(os.path.join(R, 'TestEvidence/rounds/U-KIT-HELPERS/assets/wall.jpg')).convert('RGB')
c = c.crop((0, 380, 805, 917)).resize((W, H), Image.LANCZOS)
cx = int(W * 0.36)
wall = c.transform((W, H), Image.PERSPECTIVE, coeffs([(0, 0), (W, 0), (W, H), (0, H)], [(cx, 40), (W + 120, -60), (W + 120, H + 70), (cx, H - 30)]), Image.BICUBIC)
room = Image.new('RGB', (W, H), (52, 44, 38)); d = ImageDraw.Draw(room)
for x in range(cx + 1):  # plaster in shadow, darker towards the corner
    k = 0.55 + 0.45 * (1 - x / cx) ** 0.7
    d.line([(x, 0), (x, H)], fill=(int(70 * k), int(60 * k), int(52 * k)))
random.seed(3); tex = Image.effect_noise((W, H), 40).convert('RGB').filter(ImageFilter.GaussianBlur(1.2))
room = Image.blend(room, tex, 0.06)
mask = Image.new('L', (W, H), 0); ImageDraw.Draw(mask).polygon([(cx, 40), (W, -60), (W, H + 70), (cx, H - 30)], fill=255)
shade = Image.new('L', (W, H), 0); ds = ImageDraw.Draw(shade)
for x in range(cx, W):
    ds.line([(x, 0), (x, H)], fill=int(255 * max(0.0, 1 - (x - cx) / 160) * 0.55))
wall = Image.composite(Image.new('RGB', (W, H), (20, 16, 14)), wall, shade)
room.paste(wall, (0, 0), mask)
ImageDraw.Draw(room).line([(cx, 0), (cx, H)], fill=(30, 25, 22), width=2)
camera(room, 0.9, (1.03, 0.99, 0.93), 3).save(os.path.join(OUT, 'ar3.jpg'), quality=92)
print('ok')
