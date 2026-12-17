# U-CL SWEEP sheets: per page, the V8 frame | the page in 4 looks (off boxes red, kit-flat amber), census counts and the off list with owners.
# Usage: python sweep_sheets.py <run>  -> design_review/at1/u_cl/sweep_<page>_<run>.jpg + off_list_<run>.md beside this script.
import csv, glob, os, re, sys, collections
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..', '..'))
UNITY = os.path.join(ROOT, 'TileStories')
OUT = os.path.join(ROOT, 'proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl')
LOOKS = ['premium_light', 'premium_dark', 'playful_light', 'playful_dark']
PAGES = [('entry', ['entry_start', 'entry_consent', 'entry_choose', 'entry_hello', 'entry_camera']),
         ('world', ['world_home', 'world_arstatus', 'world_ontap', 'world_explore']),
         ('card', ['card_half', 'card_full']), ('guide', ['guide_panel']),
         ('media', ['media_item', 'media_gallery']), ('settings', ['settings_demo', 'settings_downloads'])]
GUARDS = ['TileStories/Assets/Framework/TestKit/EditMode/Guards/GlobalSkinGuardTests.cs', 'TileStories/Assets/Framework/TestKit/EditMode/Guards/PanelGuardTests.cs']
W = 300


def font(n):
    try:
        return ImageFont.truetype('arial.ttf', n)
    except OSError:
        return ImageFont.load_default()


def owners():
    own = {}
    for g in GUARDS:
        t = open(os.path.join(ROOT, g), encoding='utf-8').read()
        for path, who in re.findall(r'\["(?:\w+ )?(Assets/[^" ]+)[^"]*"\]\s*=\s*\(?\d*,?\s*"([^"]+)"', t):
            own.setdefault(path, who.split(':')[0])
    return own


def uss_index():
    idx = collections.defaultdict(set)
    for p in glob.glob(os.path.join(UNITY, 'Assets/Framework/**/*.uss'), recursive=True):
        rel = os.path.relpath(p, UNITY).replace('\\', '/')
        if '/Generated/' in rel or '/Dev/' in rel:
            continue
        for c in set(re.findall(r'\.([a-z][a-z0-9_-]+)', open(p, encoding='utf-8', errors='replace').read())):
            idx[c].add(rel)
    return idx


def owner_of(row, idx, own):
    classes = row['classes'].split()
    domain = [c for c in classes if not c.startswith(('ts-', 'unity-'))]
    files = sorted({f for c in domain for f in idx.get(c, ())}) or sorted({f for c in classes for f in idx.get(c, ())})
    who = sorted({own[f] for f in files if f in own})
    where = files[0] if files else '(C# inline style)'
    kit = all(c.startswith(('ts-', 'unity-')) for c in classes) and classes
    return where, (', '.join(who) if who else ('kit owner (this round)' if kit else 'unowned')), bool(kit)


def read(run, shot, look):
    p = os.path.join(UNITY, 'TestEvidence/U-CL/sweep', run, shot + '_' + look + '.tsv')
    if not os.path.exists(p):
        return None
    with open(p, encoding='utf-8') as f:
        return list(csv.DictReader(f, delimiter='\t'))


def tile(run, shot, look, rows):
    p = os.path.join(UNITY, 'TestEvidence/U-CL/sweep', run, shot + '_' + look + '.png')
    if not os.path.exists(p):
        return Image.new('RGB', (W, int(W * 844 / 390)), (60, 60, 60))
    im = Image.open(p).convert('RGB')
    s = im.width / 390.0
    d = ImageDraw.Draw(im)
    for r in rows or []:
        if r['verdict'] in ('off', 'kit-flat') and r['doc'] == 'screen':
            x, y, w, h = (float(r[k]) * s for k in ('x', 'y', 'w', 'h'))
            d.rectangle([x, y, x + w, y + h], outline=(230, 30, 30) if r['verdict'] == 'off' else (240, 160, 0), width=max(2, int(2 * s)))
    return im.resize((W, int(im.height * W / im.width)))


def main(run):
    own, idx = owners(), uss_index()
    off_md = ['# U-CL SWEEP · off list (run %s)' % run, 'Every box the census did not find on the V8 glass, per page; owner = the guard allowance that holds its file, or the kit owner.', '',
              '| page | look(s) | verdict | box (name · classes) | size | paints it | owner | fixed here? |', '|---|---|---|---|---|---|---|---|']
    for page, shots in PAGES:
        blocks = []
        for shot in shots:
            data = {l: read(run, shot, l) for l in LOOKS}
            if not any(data.values()):
                continue
            tiles = [tile(run, shot, l, data[l]) for l in LOOKS]
            ref = os.path.join(UNITY, 'TestEvidence/U-CL/sweep', run, 'v8_demo_premium_light.png')
            refs = [tile(run, 'v8_demo', l, None) for l in LOOKS] if os.path.exists(ref) else []
            counts = []
            seen = collections.OrderedDict()
            for l in LOOKS:
                c = collections.Counter(r['verdict'] for r in data[l] or [])
                counts.append('%s: v8 %d · flat %d · design %d · off %d · gold %d' % (l, c['kit-v8'], c['kit-flat'], c['by-design'], c['off'], sum(int(r['gold']) for r in data[l] or [])))
                for r in data[l] or []:
                    if r['verdict'] in ('off', 'kit-flat'):
                        key = (r['verdict'], r['name'], r['classes'])
                        seen.setdefault(key, [r, []])[1].append(l)
            lines = []
            for (verdict, name, classes), (r, looks) in seen.items():
                where, who, kit = owner_of(r, idx, own)
                lines.append('%s %s · %s · %sx%s · %s · %s [%s]' % (verdict, name or '-', classes[:70], r['w'], r['h'], where.split('/')[-1], who, ','.join(x[:2] + x.split('_')[1][0] for x in looks)))
                off_md.append('| %s | %s | %s | %s · `%s` | %sx%s | `%s` | %s | %s |' % (shot, ' '.join(looks), verdict, name or '-', classes, r['w'], r['h'], where, who, 'see report' if kit else 'no (domain, A-round)'))
            blocks.append((shot, refs, tiles, counts, lines))
        if not blocks:
            continue
        f, fs = font(20), font(13)
        h = 50
        for shot, refs, tiles, counts, lines in blocks:
            h += 30 + tiles[0].height + 20 + 18 * (len(counts) + min(len(lines), 40)) + 20
        sheet = Image.new('RGB', (W * 5 + 60, h), (250, 249, 246))
        d = ImageDraw.Draw(sheet)
        d.text((10, 10), 'U-CL SWEEP · %s · V8 frame (Unity, accepted AT-241) | Pl | Pd | Yl | Yd · red = off, amber = kit part without V8 volume' % page, fill=(20, 20, 20), font=f)
        y = 50
        for shot, refs, tiles, counts, lines in blocks:
            d.text((10, y), shot, fill=(20, 20, 20), font=f)
            y += 30
            if refs:
                sheet.paste(refs[0], (10, y))
            for i, t in enumerate(tiles):
                sheet.paste(t, (10 + (i + 1) * (W + 10), y))
            y += tiles[0].height + 20
            for n, line in enumerate(counts + lines[:40], 1):
                d.text((10, y), '%d. %s' % (n, line), fill=(150, 20, 20) if line.startswith('off') else (20, 20, 20), font=fs)
                y += 18
            y += 20
        sheet.save(os.path.join(OUT, 'sweep_%s_%s.jpg' % (page, run)), quality=88)
        print('wrote sweep_%s_%s.jpg' % (page, run))
    open(os.path.join(HERE, 'off_list_%s.md' % run), 'w', encoding='utf-8').write('\n'.join(off_md) + '\n')


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'before')
