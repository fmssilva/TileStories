# U-CL PROPAGATE sheets: per client page, before | after in the 4 looks, and the floors read off the after prints.
# Usage: python propagate_sheets.py [snap before|after] | [sheets] | [floors]
#   snap <run> <epoch>: copies (files written since <epoch>) the print folders the page drivers write into TestEvidence/U-CL/propagate/<run>/<src>/ (png, tsv, tree, text)
#   sheets:     one sheet per page -> design_review/at1/u_cl/propagate/<page>.jpg (rows before / after, columns pl pd yl yd)
#   floors:     census off boxes, text contrast (ink vs the box's own background pixels), tree diff before | after -> floors.md
import os, re, shutil, sys, statistics
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..', '..'))
EVID = os.path.join(ROOT, 'TileStories', 'TestEvidence')
OUT = os.path.join(ROOT, 'proj_guides', '_4.2_TileStories_Lab', 'design_review', 'at1', 'u_cl', 'propagate')
SRC = ['U-CL/sweep/{run}', 'U-CL/sweep/{run}', 'U-DC28', 'U-MD4b', 'U-CL/C7', 'U-MD6b/part2', 'U-DC24', 'St1', 'ArScreen', 'U-CL/c2p2_{run}', 'Formats']
SRC = list(dict.fromkeys(SRC))
LOOKS = ['pl', 'pd', 'yl', 'yd']
ALIAS = {'premium_light': 'pl', 'premium_dark': 'pd', 'playful_light': 'yl', 'playful_dark': 'yd'}
LOOK_RE = re.compile(r'_(premium_light|premium_dark|playful_light|playful_dark|pl|pd|yl|yd)(?=_|$)|(premium|playful)(light|dark)$')


def split(stem):
    """page key + look of a print stem; DC prints in Premium light carry no suffix."""
    m = None
    for m in LOOK_RE.finditer(stem):
        pass
    if not m:
        return stem, 'pl'
    if m.group(1):
        look = ALIAS.get(m.group(1), m.group(1))
        return (stem[:m.start()] + stem[m.end():]).strip('_'), look
    look = {'premiumlight': 'pl', 'premiumdark': 'pd', 'playfullight': 'yl', 'playfuldark': 'yd'}[m.group(2) + m.group(3)]
    return stem[:m.start()].strip('_'), look


def folders(run):
    for s in SRC:
        d = os.path.join(EVID, *s.format(run=run).split('/'))
        if os.path.isdir(d):
            yield s.format(run=run).split('/')[-1], d


def snap(run, since):
    dst = os.path.join(EVID, 'U-CL', 'propagate', run)
    for name, d in folders(run):
        to = os.path.join(dst, {'part2': 'item', 'C7': 'timeline', 'c2p2_' + run: 'topbar', run: 'sweep'}.get(name, name))
        os.makedirs(to, exist_ok=True)
        n = 0
        for f in os.listdir(d):
            if f.endswith(('.png', '.tsv', '.tree', '.text')) and os.path.getmtime(os.path.join(d, f)) >= since:
                shutil.copy2(os.path.join(d, f), os.path.join(to, f))
                n += 1
        print(run, name, n)


def pages(run):
    base = os.path.join(EVID, 'U-CL', 'propagate', run)
    out = {}
    if not os.path.isdir(base):
        return out
    for src in sorted(os.listdir(base)):
        for f in os.listdir(os.path.join(base, src)):
            if f.endswith('.png'):
                key, look = split(f[:-4])
                out.setdefault(src + '/' + key, {})[look] = os.path.join(base, src, f)
    return out


def sheets():
    os.makedirs(OUT, exist_ok=True)
    before, after = pages('before'), pages('after')
    for key in sorted(set(before) | set(after)):
        rows = [('before', before.get(key, {})), ('after', after.get(key, {}))]
        w, h = 390 // 2 * 2, 844 // 2 * 2
        sheet = Image.new('RGB', (4 * (w // 2) + 60, 2 * (h // 2) + 40), (40, 40, 40))
        d = ImageDraw.Draw(sheet)
        d.text((4, 4), key, fill=(255, 255, 255))
        for r, (name, shots) in enumerate(rows):
            d.text((4, 24 + r * (h // 2) + 4), name[0].upper(), fill=(255, 220, 120))
            for c, look in enumerate(LOOKS):
                if look in shots:
                    im = Image.open(shots[look]).convert('RGB')
                    im = im.resize((w // 2, int(im.height * (w // 2) / im.width)))
                    sheet.paste(im.crop((0, 0, w // 2, h // 2)), (40 + c * (w // 2 + 5), 24 + r * (h // 2)))
        sheet.save(os.path.join(OUT, key.replace('/', '__') + '.jpg'), quality=85)
    print('sheets', len(set(before) | set(after)), '->', OUT)


def lum(p):
    def ch(c):
        c = c / 255.0
        return c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4
    return 0.2126 * ch(p[0]) + 0.7152 * ch(p[1]) + 0.0722 * ch(p[2])


def ratio(a, b):
    hi, lo = max(a, b), min(a, b)
    return (hi + 0.05) / (lo + 0.05)


def text_floor(png, text):
    """each visible words box: its ink against the box's own background (the pixels far from the ink's colour)."""
    im = Image.open(png).convert('RGB')
    sx = im.width / 390.0
    bad = []
    for line in open(text, encoding='utf-8'):
        p = line.rstrip('\n').split('\t')
        if len(p) < 7 or p[0] == 'x':
            continue
        x, y, w, h = [float(v) * sx for v in p[:4]]
        ink = tuple(int(p[4][i:i + 2], 16) for i in (1, 3, 5))
        need = float(p[5])
        words = p[6]
        if w < 4 or h < 4 or x < 0 or y < 0 or x + w > im.width or y + h > im.height:
            continue
        px = list(im.crop((int(x), int(y), int(x + w), int(y + h))).getdata())
        far = [q for q in px if sum(abs(q[i] - ink[i]) for i in range(3)) > 120]
        if len(far) < 10:
            continue
        il = lum(ink)
        bg = [lum(q) for q in far]
        bg.sort()
        # the worst tenth of the background next to the ink (a light ink: the brightest; a dark ink: the darkest)
        worst = bg[int(len(bg) * 0.9)] if il < 0.5 else bg[int(len(bg) * 0.1)]
        r = ratio(il, worst)
        if r < need:
            bad.append('%.1f<%.1f «%s»' % (r, need, words[:28]))
    return bad


def floors():
    before, after = pages('before'), pages('after') or pages('before')
    lines = ['# U-CL PROPAGATE · floors read off the prints', '', '| page | look | census off | text under its floor | tree vs before |', '|---|---|---|---|---|']
    tot_off = tot_txt = tot_tree = 0
    for key in sorted(after):
        for look in LOOKS:
            png = after[key].get(look)
            if not png:
                continue
            stem = png[:-4]
            off = []
            if os.path.exists(stem + '.tsv'):
                for l in open(stem + '.tsv', encoding='utf-8').readlines()[1:]:
                    c = l.split('\t')
                    if len(c) > 5 and c[2] == 'off':
                        off.append(c[4] + '·' + c[5].split(' ')[0])
            txt = text_floor(png, stem + '.text') if os.path.exists(stem + '.text') else []
            tree = ''
            b = before.get(key, {}).get(look)
            if b and os.path.exists(b[:-4] + '.tree') and os.path.exists(stem + '.tree') and b != png:
                tb = [l.strip() for l in open(b[:-4] + '.tree', encoding='utf-8')]
                ta = [l.strip() for l in open(stem + '.tree', encoding='utf-8')]
                gone = len(set(tb) - set(ta))
                new = len(set(ta) - set(tb))
                tree = '-%d +%d' % (gone, new) if gone or new else 'same'
                tot_tree += 1 if gone or new else 0
            tot_off += len(off)
            tot_txt += len(txt)
            if off or txt or (tree and tree != 'same'):
                lines.append('| %s | %s | %s | %s | %s |' % (key, look, ', '.join(off) or '0', '; '.join(txt[:6]) or '0', tree or '-'))
    lines.insert(1, 'Totals: census off %d · text under floor %d · pages whose tree moved %d' % (tot_off, tot_txt, tot_tree))
    open(os.path.join(HERE, 'floors.md'), 'w', encoding='utf-8').write('\n'.join(lines) + '\n')
    print(lines[1])


if __name__ == '__main__':
    cmd = sys.argv[1] if len(sys.argv) > 1 else 'sheets'
    if cmd == 'snap':
        snap(sys.argv[2], float(sys.argv[3]))
    elif cmd == 'floors':
        floors()
    else:
        sheets()
