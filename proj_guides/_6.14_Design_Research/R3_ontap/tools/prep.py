# R3 sandbox assets (run from R3_ontap/): assets/fonts.css (the Lab's embedded faces, OFL 1.1), assets/wall_strip.jpg
# (the Lab's wall photo, black bands cropped, mirrored left and right so the wall covers a 60-degree view), assets/arch_model.png
# (the Lab's 3D-model still, the palace's stand-in, cropped to its pixels).
from PIL import Image, ImageOps

L = '../../_4.2_TileStories_Lab/lab_src/'
FACES = [('Fraunces', 600, 'FRAUNCES', 'truetype'), ('Atkinson Hyperlegible Next', 400, 'ATK400', 'truetype'),
         ('Atkinson Hyperlegible Next', 600, 'ATK600', 'truetype'), ('Atkinson Hyperlegible Next', 700, 'ATK700', 'truetype'),
         ('Fredoka', 600, 'FREDOKA', 'woff2')]
out = ["/* R3 sandbox faces: the Lab's media/FONT_*.txt data URLs (OFL 1.1), written by tools/prep.py */"]
for fam, w, k, fmt in FACES:
    d = open(L + 'media/FONT_' + k + '.txt', encoding='utf-8').read().strip()
    out.append('@font-face{font-family:"%s";font-weight:%d;font-style:normal;src:url(%s) format("%s")}' % (fam, w, d, fmt))
open('assets/fonts.css', 'w', encoding='utf-8').write('\n'.join(out))
im = Image.open(L + 'assets/wall/lisbon_1755.jpg').convert('RGB').crop((0, 14, 1280, 868))
m = ImageOps.mirror(im)
s = Image.new('RGB', (3840, 854))
for x, part in ((0, m), (1280, im), (2560, m)):
    s.paste(part, (x, 0))
s.save('assets/wall_strip.jpg', quality=84)
a = Image.open(L + 'assets/azulejo_arch_still.png').convert('RGBA')
a.crop(a.getbbox()).save('assets/arch_model.png')
