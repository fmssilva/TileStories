# Contrast of the words on a picture over the wall (DemoGuide "See it as"): ink against the worst wall pixel next to it (2 px round the strokes),
# as drawn (halo or plate included; ink = brighter than the ink-clear shot) and bare (the same ring with the label hidden).
# Usage: python label_contrast.py <run> (reads TestEvidence/U-CL/sweep/label/<run>/<look>_{on,clear,off}.png + <look>.txt; writes a zoom sheet)
import os, sys
from PIL import Image, ImageDraw

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..', '..'))
LOOKS = ('premium_light', 'premium_dark', 'playful_light', 'playful_dark')


def lum(p):
    def ch(c):
        c = c / 255.0
        return c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4
    return 0.2126 * ch(p[0]) + 0.7152 * ch(p[1]) + 0.0722 * ch(p[2])


def ratio(a, b):
    hi, lo = max(a, b), min(a, b)
    return (hi + 0.05) / (lo + 0.05)


def measure(folder, look):
    x, y, w, h = [float(v) for v in open(os.path.join(folder, look + '.txt')).read().split()]
    box = (int(x), int(y), int(x + w + 1), int(y + h + 1))
    on, clear, off = [Image.open(os.path.join(folder, '%s_%s.png' % (look, s))).convert('RGB') for s in ('on', 'clear', 'off')]
    ink, mask, lit = [], [], set()
    for j in range(box[1] - 3, box[3] + 3):
        for i in range(box[0] - 3, box[2] + 3):
            lo, lc = lum(on.getpixel((i, j))), lum(clear.getpixel((i, j)))
            if lo - lc > 0.03:
                lit.add((i, j))
            if lo - lc > 0.15 and lo > 0.5:
                mask.append((i, j))
                ink.append(lo)
    ink_l = sorted(ink)[len(ink) // 2]
    ring = {(i + di, j + dj) for i, j in mask for di in range(-2, 3) for dj in range(-2, 3)} - lit
    halo_bg = max(lum(on.getpixel(p)) for p in ring)
    wall_bg = max(lum(off.getpixel(p)) for p in ring)
    return box, len(mask), ink_l, ratio(ink_l, halo_bg), ratio(ink_l, wall_bg), on


def main(run):
    folder = os.path.join(ROOT, 'TileStories/TestEvidence/U-CL/sweep/label', run)
    rows, crops = [], []
    for look in LOOKS:
        box, n, ink_l, with_halo, bare, on = measure(folder, look)
        rows.append('%s: %d ink px, ink L %.2f, contrast on the worst pixel round the ink, as drawn %.2f (bare wall %.2f) -> %s'
                    % (look, n, ink_l, with_halo, bare, 'PASS' if with_halo >= 4.5 else 'FAIL'))
        pad = (box[0] - 8, box[1] - 8, box[2] + 40, box[3] + 8)
        crops.append(on.crop(pad).resize(((pad[2] - pad[0]) * 5, (pad[3] - pad[1]) * 5), Image.NEAREST))
    W = max(c.width for c in crops)
    sheet = Image.new('RGB', (W, sum(c.height + 22 for c in crops)), (40, 40, 40))
    d, yy = ImageDraw.Draw(sheet), 0
    for c, r in zip(crops, rows):
        d.text((6, yy + 5), r, fill=(240, 240, 240))
        sheet.paste(c, (0, yy + 22))
        yy += c.height + 22
    out = os.path.join(ROOT, 'proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl/see_it_as_%s.jpg' % run)
    sheet.save(out, quality=90)
    print('\n'.join(rows))
    print('wrote', out)


if __name__ == '__main__':
    main(sys.argv[1])
