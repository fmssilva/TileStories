# AT-254 glint option sheets: one sheet per look, columns A (recommended) | B | today, 2x crops of the card's plate, the Guide panel's
# chips and ask bar, the filter chips, the chat's search row and ask bar (prints: TestEvidence/U-CL/guide/glint, GuideV11GalleryTests.Prints_GlintOptions)
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..', '..'))
SRC = os.path.join(ROOT, 'TileStories', 'TestEvidence', 'U-CL', 'guide', 'glint')
OUT = os.path.join(ROOT, 'proj_guides', '_4.2_TileStories_Lab', 'design_review', 'at1', 'u_cl')
S = 2
LOOKS = [('pl', 0, 'Premium light'), ('pd', 1, 'Premium dark'), ('yl', 2, 'Playful light'), ('yd', 3, 'Playful dark')]
COLS = [('a', 'A (recommended): no points; one soft band of light along the top edge'),
        ('b', 'B: small soft points (half star, faint halo) + a thinner soft top line'),
        ('today', 'today: the V8 glints (Playful stars + halo; Premium crisp line)')]
# (page, y0, y1, label) in points
CROPS = [('v11card', 216, 330, 'card plate'), ('v11card', 428, 548, 'Guide panel chips + ask bar'), ('v11card', 568, 658, 'filter chips'),
         ('v11chat', 44, 110, 'chat search row'), ('v11chat', 688, 764, 'chat ask bar')]


def font(size):
    for f in ('arial.ttf', 'DejaVuSans.ttf'):
        try:
            return ImageFont.truetype(f, size)
        except OSError:
            pass
    return ImageFont.load_default()


def cell(key, look):
    parts = []
    for page, y0, y1, label in CROPS:
        p = os.path.join(SRC, 'g54%s_%s_%d_camera.png' % (key, page, look))
        im = Image.open(p).convert('RGB')
        parts.append((label, im.crop((0, y0 * S, im.width, y1 * S))))
    w = max(i.width for _, i in parts)
    h = sum(i.height + 34 for _, i in parts)
    c = Image.new('RGB', (w, h), (250, 249, 246))
    d = ImageDraw.Draw(c)
    y = 0
    for label, i in parts:
        d.text((6, y + 6), label, fill=(90, 90, 90), font=font(20))
        c.paste(i, (0, y + 34))
        y += i.height + 34
    return c


for tag, look, name in LOOKS:
    cells = [cell(k, look) for k, _ in COLS]
    w = sum(c.width for c in cells) + 16 * (len(cells) - 1)
    h = max(c.height for c in cells) + 120
    sheet = Image.new('RGB', (w, h), (250, 249, 246))
    d = ImageDraw.Draw(sheet)
    d.text((8, 8), '%s - AT-254 glass glints: options on the DemoV11 card + chat (Unity 2x), recommended first' % name, fill=(0, 0, 0), font=font(30))
    x = 0
    for (k, label), c in zip(COLS, cells):
        d.text((x + 6, 56), label, fill=(20, 60, 140) if k == 'a' else (40, 40, 40), font=font(20))
        sheet.paste(c, (x, 120))
        x += c.width + 16
    out = os.path.join(OUT, 'v11_glint_options_%s.jpg' % tag)
    sheet.save(out, quality=90)
    print(out, sheet.size)
