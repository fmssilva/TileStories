# U-DOCK-WORLD-STUDY montage: python montage.py -> dock_world.jpg (rows = state, columns = the 4 looks), beside this file.
import os
from PIL import Image, ImageDraw, ImageFont
D = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(D, '..', '..', '..'))
W, H = 300, 650
LOOKS = [('pl', 'premium light'), ('pd', 'premium dark'), ('yl', 'playful light'), ('yd', 'playful dark')]
ROWS = [('c_closed', 'C RECOMENDADO · fechado (= hoje)'), ('c_open', 'C RECOMENDADO · filtros abertos'),
        ('a_closed', 'A · fechado'), ('a_open', 'A · filtros abertos'), ('b_closed', 'B · fechado'), ('b_open', 'B · filtros abertos'),
        ('t_open', 'Hoje · filtros abertos (do código)')]
font = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 20)
small = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 16)

def unity_row():
    """Unity today, two real prints: the tall dock (md-04, 4 looks side by side) and the strip dock (U-TOPBAR-PRINTS dock_open)."""
    md = Image.open(os.path.join(ROOT, 'proj_guides', 'domains', 'media', 'unity', 'md-04.jpg'))
    q = md.width // 4
    return [md.crop((i * q, 0, (i + 1) * q, md.height)) for i in range(4)]

LW = 250
rows = [('unity', 'Unity hoje · doca alta (md-04.jpg)', unity_row())]
for rid, label in ROWS:
    rows.append((rid, label, [Image.open(os.path.join(D, '%s_%s.jpg' % (rid, k))) for k, _ in LOOKS]))
out = Image.new('RGB', (LW + 4 * (W + 10) + 10, 40 + len(rows) * (H + 14)), (34, 34, 34))
d = ImageDraw.Draw(out)
for i, (_, name) in enumerate(LOOKS):
    d.text((LW + 10 + i * (W + 10), 8), name, fill=(235, 235, 235), font=font)
y = 40
for rid, label, ims in rows:
    words, line = label.split(' · ', 1) if ' · ' in label else (label, '')
    d.text((12, y + 6), words, fill=(240, 200, 90) if 'RECOMENDADO' in words else (235, 235, 235), font=font)
    d.text((12, y + 34), line, fill=(200, 200, 200), font=small)
    for i, im in enumerate(ims):
        im = im.convert('RGB').copy()
        im.thumbnail((W, H))
        out.paste(im, (LW + 10 + i * (W + 10), y))
    y += H + 14
out.save(os.path.join(D, 'dock_world.jpg'), quality=85)
print('dock_world.jpg', out.size)
