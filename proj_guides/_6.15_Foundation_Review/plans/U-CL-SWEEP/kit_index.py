# Draft of domains/app-tab/_kit_index.md: one row per App-tab kit part (file, header, demo pages, decision IDs, its print).
# Usage: python kit_index.py > draft.md (rows checked by hand before _kit_index.md); python kit_index.py prints -> u_cl/kit/<Page>.jpg (4 looks).
import os, re, sys, collections

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..', '..'))
KIT = os.path.join(ROOT, 'TileStories/Assets/Framework/Services/Runtime/Ui/Components')
EFFECTS = os.path.join(ROOT, 'TileStories/Assets/Framework/Services/Runtime/Ui/Effects')
GAL = os.path.join(ROOT, 'TileStories/Assets/Framework/Services/Dev/ComponentGallery')
DEC = os.path.join(ROOT, 'proj_guides/_4.2_TileStories_Lab/design_review/decisions')
PART = re.compile(r'public (?:sealed |abstract |static )?(?:partial )?class (\w+)\s*(?::\s*(\w+))?')
ID = re.compile(r'\b(AT|DC|MD|NB|OT|ST|WP|AR|SE|LY|CA|PR|ED)-\d+\b')
SKIP = {'TsParts', 'KitPaint', 'KitOptions', 'UiIcons', 'MiniDriver', 'AvatarSlots', 'ButtonStates', 'SheetDrag', 'SheetMotion', 'ScrollPaper', 'SubRowArc', 'TsRing', 'TsLoader'}


def read(p):
    with open(p, encoding='utf-8', errors='replace') as f:
        return f.read()


def parts():
    out = []
    for base in (KIT, EFFECTS):
        for d, _, files in os.walk(base):
            for n in sorted(files):
                if not n.endswith('.cs') or n.endswith('Rule.cs'):
                    continue
                p = os.path.join(d, n)
                t = read(p)
                lines = [l.strip() for l in t.splitlines()[:20]]
                first = next((i for i, l in enumerate(lines) if l.startswith('//')), None)
                head = '' if first is None else ' '.join(l[2:].strip() for l in lines[first:first + 2] if l.startswith('//'))
                for m in PART.finditer(t):
                    name = m.group(1)
                    if name in SKIP or not (name.startswith('Ts') or name.endswith('View') or name == 'TsSurface'):
                        continue
                    out.append((name, os.path.relpath(p, ROOT).replace('\\', '/'), head))
    return out


def pages():
    src = read(os.path.join(GAL, 'ComponentGalleryPages.cs'))
    cases = re.findall(r'case ComponentGalleryHarness\.Page\.(\w+): return ([\w.]+)\(', src) + [('Kit', 'Kit')]
    bodies = {}
    for n in os.listdir(GAL):
        if n.endswith('.cs'):
            t = read(os.path.join(GAL, n))
            cls = n[:-3]
            for m in re.finditer(r'static [\w<>\[\], ]+ (\w+)\(', t):
                i = t.find('{', m.end())
                depth, j = 0, i
                while j < len(t):
                    depth += t[j] == '{'
                    depth -= t[j] == '}'
                    j += 1
                    if depth == 0:
                        break
                bodies.setdefault(m.group(1), '')
                bodies[m.group(1)] += t[i:j]
                bodies.setdefault(cls + '.' + m.group(1), '')
                bodies[cls + '.' + m.group(1)] += t[i:j]
    def deep(fn, seen):
        body = bodies.get(fn, bodies.get(fn.split('.')[-1], ''))
        out = body
        for call in set(re.findall(r'\b([A-Z]\w+)\(', body)):
            if call in bodies and call not in seen and len(seen) < 60:
                seen.add(call)
                out += deep(call, seen)
        return out

    used = collections.defaultdict(list)
    for page, fn in cases:
        body = deep(fn, {fn})
        for name in set(re.findall(r'\b(Ts\w+|\w+View)\b', body)):
            used[name].append(page)
    return used


def ids():
    found = collections.defaultdict(list)
    for n in sorted(os.listdir(DEC)):
        if not n.endswith('.md'):
            continue
        for line in read(os.path.join(DEC, n)).splitlines():
            m = re.match(r'- \[.\] (?:~~)?((?:[A-Z]{2,3})-\d+)', line)
            if not m:
                continue
            for name in set(re.findall(r'\b(Ts\w+|\w+View)\b', line)):
                found[name].append(m.group(1))
    return found


LOOKS = ('premium_light', 'premium_dark', 'playful_light', 'playful_dark')


def prints():
    from PIL import Image, ImageDraw
    src = os.path.join(ROOT, 'TileStories/TestEvidence/U-CL/sweep/kit')
    out = os.path.join(ROOT, 'proj_guides/_4.2_TileStories_Lab/design_review/at1/u_cl/kit')
    os.makedirs(out, exist_ok=True)
    for page in sorted({n.split('_')[0] for n in os.listdir(src) if n.endswith('.png')}):
        tiles = [Image.open(os.path.join(src, '%s_%s.png' % (page, l))).convert('RGB') for l in LOOKS]
        w, h = 300, int(300 * tiles[0].height / tiles[0].width)
        strip = Image.new('RGB', (4 * w + 30, h + 28), (40, 40, 40))
        d = ImageDraw.Draw(strip)
        for i, (t, l) in enumerate(zip(tiles, LOOKS)):
            strip.paste(t.resize((w, h)), (6 + i * (w + 6), 26))
            d.text((8 + i * (w + 6), 6), '%s  %s' % (page, l), fill=(240, 240, 240))
        strip.save(os.path.join(out, page + '.jpg'), quality=85)


INSIDE = {
    'TsSurface': ('every panel, sheet, card and chip (Wear: the kind, its TsVolume)', 'DemoV8'),
    'TsVolume': ('every worn surface and button (the V8 volume; one TsGlint)', 'DemoV8'),
    'TsGlint': ('every TsVolume (the V8 glints, --ts-glint-*)', 'DemoV8'),
    'TsRoughFrame': ('every Playful surface and button (the hand line)', 'DemoV8'),
    'TsPressable': ('every button, disc, chip and row (their tap base)', 'Globals'),
    'TsDivider': ('TsList, TsField, TsMini (the line between)', 'Kit'),
    'TsHalo': ('every lit (CTA) part: TsButton, TsIconButton, TsAvatarButton, TsPanel', 'Globals'),
    'TsLight': ('the Guide panel Live state (LiveStateRule) and the card light', 'DemoGuide'),
    'TsVoiceWave': ('TsVoiceRecorder, the card audio (AudioPiece), the guide strip', 'Recorder'),
    'TsGrabber': ('TsSheet, TsMini, the media item panel', 'Sheet'),
    'TsPeriodHead': ('TsTimeline (gallery by periods)', 'Timeline'),
    'TsMediaGrid': ('the media gallery page (MediaGalleryPage)', 'Timeline'),
    'TsScroll': ('every page body (TsScreen), the media gallery', 'Start'),
    'TsIllustration': ('TsEmptyState, the camera page, the card audio', 'Camera'),
    'TsShowFrame': ('the card show mark, the chosen-place guide (real pages only)', None),
    'TsHills': ('the Playful backdrop (Start, Hello)', 'Start'),
    'TsMini': ('the card (CardOwners; card gallery harness)', None),
    'TsOpenRow': ('the card composed block (ComposedBlockView)', None),
    'TsAnimatedIcon': ('the media gallery look (GalleryMediaLook)', None),
    'TsDemoArc': ('the media tile motion (MediaTileMotion)', None),
    'TsComet': ('the guide world (AzuWorldView); the Effects page draws CometRule', 'Effects'),
    'FullBalloonView': ('On tap, Playful (OnTapView)', None),
    'EdgeIndicatorView': ('the wall panel, the chosen-place guide', None),
}
PRINTS = '../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/'


def main():
    if sys.argv[1:] == ['prints']:
        return prints()
    sys.stdout.reconfigure(encoding='utf-8')
    used, dec = pages(), ids()
    group = None
    for name, path, head in parts():
        folder = path.split('/')[-2]
        if folder != group:
            group = folder
            print('\n## %s\n' % folder)
            print('| part | file | what | demo page (V8 print, 4 looks) | decision IDs |')
            print('|---|---|---|---|---|')
        ds = sorted(set(dec.get(name, [])), key=lambda s: (s.split('-')[0], int(s.split('-')[1])))
        shown = sorted(set(used.get(name, [])))
        if name in INSIDE:
            where, page = INSIDE[name]
            shown = ([page] if page else []) + [p for p in shown if p != page]
            note = 'inside ' + where
        else:
            note = ''
        demo = ' · '.join(x for x in (', '.join('[%s](%s%s.jpg)' % (p, PRINTS, p) for p in shown[:4]), note) if x)
        if not shown:
            demo += ' · **no demo page**'
        short = head.split('. ')[0].rstrip('.')[:150]
        print('| %s | `%s` | %s | %s | %s |' % (name, path.replace('TileStories/Assets/Framework/Services/Runtime/Ui/', 'Ui/'), short,
                                         demo, ', '.join(ds[-8:]) or '-'))


if __name__ == '__main__':
    sys.exit(main())
