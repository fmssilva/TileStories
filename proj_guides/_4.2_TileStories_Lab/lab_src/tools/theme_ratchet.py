"""The theme's ratchet (merge P1b.1, THEME_MAP.md section 1.2; P3.4b3 brought it to zero): a literal anywhere outside a marked region
fails the build, and the regions are counted per file, a count that only goes down.
  colours     colour literals (#hex, rgb(), rgba(), hsl()) outside core/theme.js: a colour comes from the theme's tokens (var(--ts-*))
  small_type  phone font sizes under 13 px (the 13 pt floor, .clinerules/30-ui-content.md; _4.1.7 section 2): a size comes from the type
              tokens (--ts-size-*) and is never under 13
  durations   duration literals (0.3s, 200ms, an animate()'s duration:200): a length comes from the duration tokens (--ts-duration*, the
              motion service's motionMs; LANG_MOTION_MAP.md section 2.3)
  curves      easing curves written by hand (cubic-bezier(), an animate()'s easing:"..."): a curve comes from the easings (--ts-ease*, the
              motion service's motionEase)
  regions     the marked regions a file holds (below): tools/theme_ratchet.json holds each file's count; a new one is an increase, so
              it shows in review
  style_selectors  .ts-style-* selectors outside components/ (and the theme): a style's look lives in its components and materials
              (V7 block 12, the placement rule); each file's count only goes down
  style_checks     a domain's script asking which style it is in (round V7d3: classList.contains("ts-style-..."), profileNow().style,
              profileNow().theme compared, themeStyleOf()) outside components/, the theme and the scope's resolver (core/scope.js): a
              domain uses a component, a material (materialWornNow) or a role token, and the style decides; each file's count only goes down
  domain_tokens    a domain's own token declared outside the theme (--ts-ontap-*, --ts-tap-*: a value a domain keeps to itself);
              a material or a role instead; each file's count only goes down
The four literal kinds are 0 in every file: one of them anywhere fails the build (the json never holds them: nothing re-allows one).
The Editor (src/editor/: its skin is the Lab's, never themed) is left out, and so are two marked regions of a file: a Lab-only part
(between the comments `LAB ONLY {` and `} LAB ONLY`: what never ships in the app: the Editor, the Lab page around the phone, the device's
case, developer-only screens and marks, the stand-ins for the phone's own OS UI; anything a visitor sees on the phone is never LAB ONLY)
and data (between `DATA {` and `} DATA`: art, not styling: the mascot's palette, drawings and reactions, the swatches' sample colours,
the Today Map's drawn water). Comments are not counted (a literal in a comment styles nothing); a zero duration (0s, 0ms) is no
duration; an animate()'s easing:"cubic-bezier(...)" is one curve. A region marker left open, or closing nothing, fails.
tools/theme_ratchet.json holds each file's regions. A count going up, or a file the json does not name having one, fails the build: at
{} any region anywhere fails. The json is written only when the FILE is missing (the first run); --lower only lowers: per file the
smaller of now and the json, a file at 0 leaves, no file is added, and an increase still fails.
python tools/theme_ratchet.py [--lower]   (build.py's checks run it after the structure check and the Unity lint)"""
import io, json, os, re, sys
LAB = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(LAB, 'src')
JSON = os.path.join(LAB, 'tools', 'theme_ratchet.json')
SKIP_DIRS = ('editor',)
SKIP_FILES = ('core/theme.js',)
# a colour literal: a #hex of 3, 4, 6 or 8 digits (not an HTML entity &#9790; nor longer, nor a "#fade#" string marker), or a colour function
COLOUR = re.compile(r'(?<![&\w#])#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})(?![\w#-])|\b(?:rgba?|hsla?)\(')
# a font size in px: font-size:Npx (or calc(Npx*var(--ts-text-step,1)), the text step over a size not on a token yet), or the size
# of a font: shorthand (its first px)
# a duration literal: a number with ms or s (not inside a word, a colour or a variable name), or an animate() option's duration:N. Not a
# duration: a decade ("the 1580s": four digits ending 0s), an SVG path's s command ("M12 20s-7-4.4": a number or a sign follows), a
# word key's "g:10s"; a zero (0s, .0s, 0ms, duration:0): no duration
DURATION = re.compile(r'(?<![\w.#$-])(?<!\bg:)(?!\d{3}0s\b)(?!0*\.?0+m?s\b)(?:\d+\.?\d*|\.\d+)m?s\b(?![-\d.])|\bduration\s*:\s*(?!0*\.?0+(?![\d.]))\d')
# the regions left out: a Lab-only part, data
REGIONS = re.compile(r'/\*\s*LAB ONLY \{.*?\}\s*LAB ONLY\s*\*/|/\*\s*DATA \{.*?\}\s*DATA\s*\*/', re.S)
# a region's markers one by one (each opening one has its closing one), and a comment (stripped after the regions)
MARKS = re.compile(r'/\*\s*(LAB ONLY|DATA) \{|\}\s*(LAB ONLY|DATA)\s*\*/')
COMMENT = re.compile(r'/\*.*?\*/', re.S)
# an easing curve written by hand: cubic-bezier(), or an animate() option's easing:"..." (easing:"cubic-bezier(...)" is one curve)
CURVE = re.compile(r'''cubic-bezier\(|\beasing\s*:\s*["'](?!cubic-bezier)''')
# V7a's guard (the placement rule): a style selector outside components/, a domain token declared outside the theme
STYLE_SEL = re.compile(r'\.ts-style-[a-z]+')
STYLE_CHECK = re.compile(r'''classList\.contains\(\s*["']ts-style-|profileNow\(\)\.style\b|profileNow\(\)\.theme\s*[!=]==?|themeStyleOf\(''')
STYLE_CHECK_FREE = ('core/scope.js',)
DOMAIN_TOKEN = re.compile(r'--ts-(?:ontap|tap)-[a-z0-9-]+\s*:')
SIZE = re.compile(r'font-size:\s*(?:calc\()?([0-9.]+)px|font:[^;{}"\'<>]*?\b([0-9.]+)px')


def unclosed(s):
    """the region markers of a text that do not pair up: an opening one never closed (or opened inside another), a closing one that
    closes nothing"""
    bad, open_ = [], None
    for m in MARKS.finditer(s):
        if m.group(1):
            if open_:
                bad.append('%s { opened inside %s' % (m.group(1), open_))
            open_ = m.group(1)
        elif open_ != m.group(2):
            bad.append('} %s closes nothing' % m.group(2))
        else:
            open_ = None
    return bad + (['%s { never closed' % open_] if open_ else [])


def count(errors=None):
    out = {}
    for root, _, files in os.walk(SRC):
        rel_root = os.path.relpath(root, SRC).replace('\\', '/')
        if rel_root.split('/')[0] in SKIP_DIRS:
            continue
        for f in sorted(files):
            if not f.endswith(('.js', '.css')):
                continue
            rel = (rel_root + '/' + f).lstrip('./')
            if rel in SKIP_FILES:
                continue
            raw = io.open(os.path.join(root, f), encoding='utf-8').read()
            if errors is not None:
                errors += ['%s: %s' % (rel, b) for b in unclosed(raw)]
            r = len(REGIONS.findall(raw))
            s = COMMENT.sub('', REGIONS.sub('', raw))
            c = len(COLOUR.findall(s))
            t = sum(1 for m in SIZE.finditer(s) if float(m.group(1) or m.group(2)) < 13)
            d = len(DURATION.findall(s))
            e = len(CURVE.findall(s))
            y = 0 if rel.startswith('components/') else len(STYLE_SEL.findall(s))
            k = len(DOMAIN_TOKEN.findall(s))
            j = 0 if rel.startswith('components/') or rel in STYLE_CHECK_FREE or not f.endswith('.js') else len(STYLE_CHECK.findall(s))
            if c or t or d or e or r or y or k or j:
                out[rel] = {'colours': c, 'small_type': t, 'durations': d, 'curves': e, 'regions': r, 'style_selectors': y, 'domain_tokens': k, 'style_checks': j}
    return out


LITERALS = ('colours', 'small_type', 'durations', 'curves')
RATCHETED = ('regions', 'style_selectors', 'domain_tokens', 'style_checks')
KINDS = LITERALS + RATCHETED


def regions_of(now):
    """the json's shape: each file's regions (the literal kinds are never held: they are 0 everywhere)"""
    return {f: {k: c[k] for k in RATCHETED if c[k]} for f, c in now.items() if any(c[k] for k in RATCHETED)}


def lowered(now, base):
    """--lower: per file the smaller of now's regions and base's; a file at 0 leaves; a file base does not name is never added"""
    out = {}
    for f, b in base.items():
        r = {k: min(now.get(f, {}).get(k, 0), b.get(k, 0)) for k in RATCHETED}
        r = {k: v for k, v in r.items() if v}
        if r:
            out[f] = r
    return out


def main():
    errors = []
    now = count(errors)
    if not os.path.exists(JSON):
        json.dump(regions_of(now), io.open(JSON, 'w', encoding='utf-8', newline='\n'), indent=1, sort_keys=True)
        print('theme ratchet: %s was missing: written from today\'s counts' % os.path.relpath(JSON, LAB))
    base = json.load(io.open(JSON, encoding='utf-8'))
    if '--lower' in sys.argv:
        base = lowered(now, base)
        json.dump(base, io.open(JSON, 'w', encoding='utf-8', newline='\n'), indent=1, sort_keys=True)
    up, down, lit = [], [], []
    for f, c in now.items():
        lit += ['%s %s %d' % (f, k, c[k]) for k in LITERALS if c[k]]
        for k in RATCHETED:
            was = base.get(f, {}).get(k, 0)
            if c[k] > was:
                up.append('%s %s %d (allowed %d)' % (f, k, c[k], was))
            elif c[k] < was:
                down.append('%s %s %d (was %d)' % (f, k, c[k], was))
    for f, c in base.items():
        if f not in now:
            down.append('%s gone (was %s)' % (f, c))
    tot = lambda d, k: sum(v.get(k, 0) for v in d.values())
    bad = up or errors or lit
    print('%s   theme ratchet: %d colour literals, %d phone sizes under 13 px, %d duration literals, %d easing curves (allowed 0 each) and %d marked regions in %d files (allowed %d), %d style selectors outside components/ (allowed %d), %d style checks in domain scripts (allowed %d), %d domain tokens outside the theme (allowed %d); %d literals, %d increases, %d counts to lower%s' % (
        'FAIL' if bad else 'ok', tot(now, 'colours'), tot(now, 'small_type'), tot(now, 'durations'), tot(now, 'curves'), tot(now, 'regions'), len(now),
        tot(base, 'regions'), tot(now, 'style_selectors'), tot(base, 'style_selectors'), tot(now, 'style_checks'), tot(base, 'style_checks'), tot(now, 'domain_tokens'), tot(base, 'domain_tokens'), len(lit), len(up), len(down), ' (python tools/theme_ratchet.py --lower)' if down else ''))
    for x in lit:
        print('  literal: ' + x + ' (outside a region: a token, or a LAB ONLY / DATA region when it is the Lab\'s or art)')
    for u in up:
        print('  up: ' + u)
    for e in errors:
        print('  region marker: ' + e)
    return 1 if bad else 0


if __name__ == '__main__':
    sys.exit(main())
