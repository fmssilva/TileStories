# AT-257 edge sheets: one sheet per Playful look, mock | Unity for each element (ask bar, search bar, chips, discs, bars), 2x crops,
# and the edge's contrast vs its parent on the top, bottom, left and right (WCAG ratio, gate >= 3:1).
# Mock: plans/U-CL-GUIDE/mock/<page>_playful_<mode>.png (2x) + mock_boxes.json; Unity: TestEvidence/U-CL/guide/v11/after (Prints_V11) + bounds.txt.
# Edge measure per side: along the middle of the side, the strongest contrast of a pixel in the band from 4 pt inside to 2 pt outside the box
# against the parent (the median of the ground 4-7 pt outside); the side's value = the median along the side (a wobbling hand line counts
# where it is, a gap counts as a gap).
import os, sys, json
from statistics import median
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..', '..'))
UNITY = os.path.join(ROOT, 'TileStories', 'TestEvidence', 'U-CL', 'guide', 'v11', sys.argv[1] if len(sys.argv) > 1 else 'after')
OUT = os.path.join(ROOT, 'proj_guides', '_4.2_TileStories_Lab', 'design_review', 'at1', 'u_cl')
S = 2
LOOKS = [('yl', 'light', 2, 'Playful light'), ('yd', 'dark', 3, 'Playful dark')]
# (label, page, mock box index in mock_boxes, unity part (class, nth) from bounds.txt)
ELEMENTS = [
    ('card ask bar', 'card', 'v nested flex', 0, 'v11-card', 'ts-field--search', 0),
    ('card ask mic disc', 'card', 'v disc', 0, 'v11-card', 'ts-ibtn__disc', 0),
    ('suggestion chip', 'card', 'chip', 0, 'v11-card', 'ts-chip--suggestion', 0),
    ('filter chip, chosen', 'card', 'v sel chip', 0, 'v11-card', 'ts-chip--filter', 0),
    ('filter chip', 'card', 'v nested chip', 1, 'v11-card', 'ts-chip--filter', 1),
    ('card bar', 'card', 'v bar abs flex', 0, 'v11-card', 'ts-navbar__body', 0),
    ('search bar', 'chat', 'v bar abs flex', 0, 'v11-chat', 'ts-field--search', 0),
    ('search mic disc', 'chat', 'v disc', 0, 'v11-chat', 'ts-ibtn__disc', 0),
    ('search filter disc', 'chat', 'v disc', 1, 'v11-chat', 'ts-ibtn__disc', 1),
    ('gear disc', 'chat', 'v disc abs', 0, 'v11-chat', 'ts-ibtn__disc', 2),
    ('AR disc', 'chat', 'v disc abs', 1, 'v11-chat', 'ts-ibtn__disc', 3),
    ('chat ask bar', 'chat', 'v nested abs flex', 0, 'v11-chat', 'ts-field--search', 1),
    ('chat ask mic disc', 'chat', 'v disc', 4, 'v11-chat', 'ts-ibtn__disc', 5),
    ('main bar', 'chat', 'v bar abs flex', 1, 'v11-chat', 'ts-navbar--floating', 0),
]


def font(size):
    for f in ('arial.ttf', 'DejaVuSans.ttf'):
        try:
            return ImageFont.truetype(f, size)
        except OSError:
            pass
    return ImageFont.load_default()


def lum(p):
    def ch(c):
        c = c / 255.0
        return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
    return 0.2126 * ch(p[0]) + 0.7152 * ch(p[1]) + 0.0722 * ch(p[2])


def ratio(a, b):
    hi, lo = max(a, b), min(a, b)
    return (hi + 0.05) / (lo + 0.05)


def edges(im, box):
    x, y, w, h = [v * S for v in box]
    px = im.load()
    W, H = im.size
    out = {}
    for side in ('top', 'bottom', 'left', 'right'):
        vals = []
        along = range(int(x + w * 0.3), int(x + w * 0.7)) if side in ('top', 'bottom') else range(int(y + h * 0.3), int(y + h * 0.7))
        for a in along:
            def at(d):  # d: px from the edge, + outward
                if side == 'top': p = (a, int(y - d))
                elif side == 'bottom': p = (a, int(y + h - 1 + d))
                elif side == 'left': p = (int(x - d), a)
                else: p = (int(x + w - 1 + d), a)
                return lum(px[max(0, min(W - 1, p[0])), max(0, min(H - 1, p[1]))])
            ground = median([at(d) for d in range(4 * S, 7 * S + 1)])
            band = [at(d) for d in range(-4 * S, 2 * S + 1)]
            vals.append(max(ratio(b, ground) for b in band))
        out[side] = median(vals) if vals else 0.0
    return out


def unity_boxes(look):
    rows = {}
    for line in open(os.path.join(UNITY, 'bounds.txt'), encoding='utf-8'):
        p = line.split()
        if len(p) < 9 or p[0] != str(look) or p[2] != 'part' or p[-1] != 'hand':
            continue
        rows.setdefault((p[1], p[3]), []).append(tuple(float(v) for v in p[4:8]))
    return rows


def main():
    boxes = json.load(open(os.path.join(HERE, 'mock', 'mock_boxes.json'), encoding='utf-8'))
    report = []
    for key, mode, look, name in LOOKS:
        ub = unity_boxes(look)
        rows = []
        for label, page, mcls, mi, uphone, ucls, ui in ELEMENTS:
            mock = Image.open(os.path.join(HERE, 'mock', '%s_playful_%s.png' % (page, mode))).convert('RGB')
            uni = Image.open(os.path.join(UNITY, 'demov11%s_playful_%s_phone.png' % (page, mode))).convert('RGB')
            mb = [b for b in boxes['%s_playful_%s' % (page, mode)] if b[0] == mcls][mi][1:]
            u = ub.get((uphone, ucls), [])
            if ucls == 'ts-navbar--floating':  # the bar's body under its raised disc's 28 pt room
                u = [(b[0], b[1] + 28, b[2], b[3] - 28) for b in u]
            if ui >= len(u):
                rows.append((label, None, None, None, None)); continue
            bu = u[ui]
            em, eu = edges(mock, mb), edges(uni, bu)
            rows.append((label, mock, mb, uni, bu, em, eu))
            report.append('%s | %s | mock %s | Unity %s' % (key, label, ' '.join('%s %.1f' % (k[0].upper(), v) for k, v in em.items()),
                                                         ' '.join('%s %.1f' % (k[0].upper(), v) for k, v in eu.items())))
        sheet(key, name, rows)
    open(os.path.join(HERE, 'edge_measures.txt'), 'w', encoding='utf-8').write('\n'.join(report) + '\n')
    print('\n'.join(report))


def crop(im, b, m=10):
    x, y, w, h = b
    return im.crop((int((x - m) * S), int((y - m) * S), int((x + w + m) * S), int((y + h + m) * S)))


def sheet(key, name, rows):
    f, fs = font(26), font(20)
    tiles = []
    for r in rows:
        if r[1] is None:
            continue
        label, mock, mb, uni, bu, em, eu = r
        a, b = crop(mock, mb), crop(uni, bu)
        tiles.append((label, a, b, em, eu))
    colw = max(max(a.width, b.width) for _, a, b, _, _ in tiles) + 20
    height = 70 + sum(max(a.height, b.height) + 80 for _, a, b, _, _ in tiles)
    c = Image.new('RGB', (colw * 2 + 20, height), (250, 249, 246))
    d = ImageDraw.Draw(c)
    d.text((10, 10), '%s - AT-257 edges: mock v11_mock.html 2x | Unity DemoV11 2x; edge vs parent T/B/L/R (gate >= 3:1)' % name, fill=(20, 20, 20), font=f)
    y = 60
    for label, a, b, em, eu in tiles:
        d.text((10, y), label, fill=(60, 60, 60), font=fs)
        y += 28
        c.paste(a, (10, y)); c.paste(b, (colw + 10, y))
        hh = max(a.height, b.height)
        for x0, e in ((10, em), (colw + 10, eu)):
            ok = all(v >= 3.0 for v in e.values())
            d.text((x0, y + hh + 4), ' '.join('%s %.1f' % (k[0].upper(), v) for k, v in e.items()) + ('  ok' if ok else '  < 3:1'),
                   fill=(20, 120, 40) if ok else (190, 40, 30), font=fs)
        y += hh + 52
    c.save(os.path.join(OUT, 'v11_edges_%s.jpg' % key), quality=90)


if __name__ == '__main__':
    main()
