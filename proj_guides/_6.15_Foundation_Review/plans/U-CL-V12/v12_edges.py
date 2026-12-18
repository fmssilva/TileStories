# U-CL V12 edge sheets (G-A item 4): per look, mock | Unity 2x crops of the bars, discs, panels and controls, and each element's edge
# contrast vs its parent on the top, bottom, left and right (WCAG ratio, gate >= 3:1). The measure is plans/U-CL-GUIDE/edge_sheets.py's.
# usage: python v12_edges.py [run=after]
import os, sys, json
from statistics import median
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
RUN = sys.argv[1] if len(sys.argv) > 1 else 'after'
EV = r'C:/Users/franc/Desktop/TileStories/TileStories/TestEvidence/U-CL/v12/' + RUN
OUT = r'C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl'
S = 2
LOOKS = [('pl', 'premium_light', 0, 'Premium light'), ('pd', 'premium_dark', 1, 'Premium dark'),
         ('yl', 'playful_light', 2, 'Playful light'), ('yd', 'playful_dark', 3, 'Playful dark')]
# (label, mock key, mock class, nth, Unity page, Unity name or 'part:<class>', nth)
ELEMENTS = [
    ('head bar', 'controls_0', 'v bar abs flex', 0, 'DemoV12Controls', 'v12-head-band', 0),
    ('settings panel', 'controls_0', 'v glass abs', 0, 'DemoV12Controls', 'v12-settings', 0),
    ('switch knob on', 'controls_0', 'v disc knob', 0, 'DemoV12Controls', 'part:ts-switch__knob', 0),
    ('slider knob', 'controls_0', 'v disc knob', 2, 'DemoV12Controls', 'part:ts-slider__knob', 0),
    ('nested panel', 'controls_0', 'v nested abs', 0, 'DemoV12Controls', 'part:ts-panel--raised', 0),
    ('seg chosen', 'controls_0', 'seg chosen', 0, 'DemoV12Controls', 'part:ts-seg__item--on', 0),
    ('search bar', 'alerts_0', 'v bar abs flex', 0, 'DemoV12Alerts', 'part:ts-field--search', 0),
    ('gear disc', 'alerts_0', 'v disc abs', 0, 'DemoV12Alerts', 'v12-alerts-gear', 0),
    ('Through time', 'alerts_0', 'v bar abs flex', 1, 'DemoV12Alerts', 'v12-alerts-through-time', 0),
    ('main bar', 'alerts_0', 'v bar abs flex', 3, 'DemoV12Alerts', 'part:ts-navbar__body', 0),
    ('main bar Guide disc', 'alerts_0', 'v disc ctaA', 0, 'DemoV12Alerts', 'part:ts-navbar__hi-face', 0),
    ('choice card', 'cards_0', 'v nested', 0, 'DemoV12Cards', 'part:ts-surface--nested', 0),
    ('item panel', 'item_0', 'v glass abs', 0, 'DemoV12Item', 'v12-item-panel', 0),
    ('item text panel', 'item_0', 'v glass abs', 1, 'DemoV12Item', 'v12-item-text', 0),
    # - cycle 3 (G-A D70): the notice, the sub-row (panel, a kind, the well), the cards, the downloads card, the card bar and the item
    #   bar; a part the mock draws without a box of its own (the notice plate, the well, the card bar's svg body) by its measured box
    ('notice', 'alerts_0', {'pl': [14, 74, 362, 72.5], 'pd': [14, 74, 362, 122.5], 'yl': [14, 74, 362, 105.6], 'yd': [14, 74, 362, 55.6]}, 0, 'DemoV12Alerts', 'v12-alert', 0),
    ('sub-row panel', 'bars_2', 'v glass abs', 0, 'DemoV12SubRow', 'part:ts-subrow__row', 0),
    ('sub-row kind', 'bars_2', 'v disc ', 0, 'DemoV12SubRow', 'part:ts-ibtn__disc', 0),
    ('sub-row well', 'bars_2', {'pl': [22, 108, 346, 66], 'pd': [22, 108, 346, 66], 'yl': [22, 108, 346, 66], 'yd': [22, 108, 346, 66]}, 0, 'DemoV12SubRow', 'part:ts-subrow__periods', 0),
    ('Guide me card', 'cards_0', 'v nested abs flex', 0, 'DemoV12Cards', 'part:ts-surface--nested', 2),
    ('downloads card', 'cards_1', 'v glass abs', 0, 'DemoV12Downloads', 'v12-downloads-0', 0),
    ('card bar', 'bars_0', {'pl': [10, 48, 370, 66], 'pd': [10, 48, 370, 66], 'yl': [10, 48, 370, 66], 'yd': [10, 48, 370, 66]}, 0, 'DemoV12CardBar', 'part:ts-navbar__body', 0),
    ('item bar', 'item_0', 'v bar abs flex', 1, 'DemoV12Item', 'v12-itembar', 0),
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
            def at(d):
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
    for line in open(os.path.join(EV, 'bounds.txt'), encoding='utf-8'):
        p = line.split()
        if len(p) < 7 or p[0] != str(look):
            continue
        key = (p[1], 'part:' + p[3]) if p[2] == 'part' else (p[1], p[2])
        at = 4 if p[2] == 'part' else 3
        rows.setdefault(key, []).append(tuple(float(v) for v in p[at:at + 4]))
    return rows


def crop(im, b, m=10):
    x, y, w, h = b
    return im.crop((int((x - m) * S), int((y - m) * S), int((x + w + m) * S), int((y + h + m) * S)))


def main():
    boxes = json.load(open(os.path.join(HERE, 'mock', 'mock_boxes.json'), encoding='utf-8'))
    report = []
    for key, look, li, name in LOOKS:
        ub = unity_boxes(li)
        tiles = []
        for label, mkey, mcls, mi, page, uname, ui in ELEMENTS:
            mm = [['box'] + mcls[key]] if isinstance(mcls, dict) else [p for p in boxes['%s_%s' % (mkey, key)]['parts'] if p[0] == mcls]
            uu = ub.get((page, uname), [])
            if mi >= len(mm) or ui >= len(uu):
                report.append('%s | %s | missing (mock %d, Unity %d)' % (key, label, len(mm), len(uu)))
                continue
            mock = Image.open(os.path.join(HERE, 'mock', '%s_%s.png' % (mkey, key))).convert('RGB')
            uni = Image.open(os.path.join(EV, '%s_%s_phone.png' % (page.lower(), look))).convert('RGB')
            mb, bu = mm[mi][1:5], uu[ui]
            em, eu = edges(mock, mb), edges(uni, bu)
            tiles.append((label, crop(mock, mb), crop(uni, bu), em, eu))
            fmt = lambda e: ' '.join('%s %.1f' % (k[0].upper(), v) for k, v in e.items())
            report.append('%s | %s | mock %s | Unity %s%s' % (key, label, fmt(em), fmt(eu), '' if min(eu.values()) >= 3.0 else '  < 3:1'))
        sheet(key, name, tiles)
    open(os.path.join(HERE, 'edge_measures_%s.txt' % RUN), 'w', encoding='utf-8').write('\n'.join(report) + '\n')
    print('\n'.join(report))


def sheet(key, name, tiles):
    f, fs = font(26), font(20)
    scale = [min(1.0, 700.0 / max(a.width, b.width)) for _, a, b, _, _ in tiles]
    tiles = [(l, a.resize((int(a.width * s), int(a.height * s))), b.resize((int(b.width * s), int(b.height * s))), em, eu) for (l, a, b, em, eu), s in zip(tiles, scale)]
    colw = max(max(a.width, b.width) for _, a, b, _, _ in tiles) + 20
    height = 70 + sum(max(a.height, b.height) + 80 for _, a, b, _, _ in tiles)
    c = Image.new('RGB', (colw * 2 + 20, height), (250, 249, 246))
    d = ImageDraw.Draw(c)
    d.text((10, 10), '%s - V12 edges: mock v12_mock.html?final=1 | Unity DemoV12; edge vs parent T/B/L/R (gate >= 3:1)' % name, fill=(20, 20, 20), font=f)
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
    c.save(os.path.join(OUT, 'v12_edges_%s.jpg' % key), quality=90)


if __name__ == '__main__':
    main()
