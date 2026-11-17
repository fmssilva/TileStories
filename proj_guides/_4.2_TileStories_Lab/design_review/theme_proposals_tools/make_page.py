# Builds theme-proposals.html (the P3 theme approval page) from the values read in core/theme.js (HEAD),
# Unity's Theme.default.uss and CardTokens.uss. Contrast is WCAG relative luminance, see-through colours
# composed in linear light first (as core/theme.js themeContrast and Unity's ThemeContrastTests do).
import html, math, sys

OUT = sys.argv[1]

def rgba(v):
    v = v.strip()
    a = 1.0
    if '@' in v:
        v, a = v.split('@'); a = float(a)
    n = int(v[1:], 16)
    return [n >> 16 & 255, n >> 8 & 255, n & 255, a]

def lin(c):
    c /= 255
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4

def gam(l):
    c = l * 12.92 if l <= 0.0031308 else 1.055 * l ** (1 / 2.4) - 0.055
    return round(max(0, min(1, c)) * 255)

def lum(c):
    return 0.2126 * lin(c[0]) + 0.7152 * lin(c[1]) + 0.0722 * lin(c[2])

def over(top, under):
    a = top[3]
    return [gam(lin(under[i]) * (1 - a) + lin(top[i]) * a) for i in range(3)] + [1]

def contrast(fg, bg, base='#FFFFFF'):
    f, b, B = rgba(fg), rgba(bg), rgba(base)
    if b[3] < 1: b = over(b, B)
    if f[3] < 1: f = over(f, b)
    l1, l2 = lum(f), lum(b)
    return (max(l1, l2) + 0.05) / (min(l1, l2) + 0.05)

def css(v):
    r, g, b, a = rgba(v)
    if a >= 1: return 'rgb(%d,%d,%d)' % (r, g, b)
    return 'rgba(%d,%d,%d,%s)' % (r, g, b, ('%.3f' % a).rstrip('0').rstrip('.'))

def show(v):
    if '@' in v:
        h, a = v.split('@')
        return '%s at %d%%' % (h.upper(), round(float(a) * 100))
    return v.upper()

E = html.escape

# ---------- the resolved grounds and inks the checks use ----------
PL = dict(ink='#14110D', ink2='#3D362D', ink3='#4F473C', acc='#1E3A8A', surface='#FFFFFF', surface2='#F4F0E8', bg='#F4F0E8', sheet='#F8F6F2', bar='#FFFFFF', panel='#F8F6F2', tonal='#E9E3D8')
PD = dict(ink='#F6F1E8', ink2='#D9D1C3', ink3='#C2B9A8', acc='#F2B544', surface='#26231F', surface2='#302D28', bg='#100F0D', sheet='#1C1A17', bar='#1C1A17', panel='#1C1A17', tonal='#302D28')
UD = dict(ink='#F6F1E8', ink2='#D9D1C3', surface='#1C1A17', surface2='#26231F', sheet='#0F1012', bar='#1C1A17', bg='#100F0D', hair='#3A362F')
YL = dict(ink='#1B1446', ink2='#3B3272', ink3='#4F473C', acc='#2638B8', surface='#FFFFFF', surface2='#F4F0E8', bg='#F7F2E7', sheet='#FFF8EC', bar='#FFFFFF', panel='#FFF8EC', tonal='#FFFDF8')
YD = dict(ink='#FFF8EC', ink2='#DCD6F5', ink3='#C2B9A8', acc='#FFC83D', surface='#263070', surface2='#263070', bg='#10173A', sheet='#182050', bar='#263070', panel='#182050', tonal='#263070')
WHITE, BLACK = '#FFFFFF', '#000000'

def c(label, fg, bg, bar=None, base=WHITE):
    return (label, contrast(fg, bg, base), bar)

def cglass(label, fg, glass, bar):
    # worst of the glass over a white and a black camera pixel
    w, b = contrast(fg, glass, WHITE), contrast(fg, glass, BLACK)
    return (label + ' (over white / black camera)', min(w, b), bar, (w, b))

def cmin(label, fg, grounds, bar):
    vals = [contrast(fg, g) for g in grounds]
    return (label + ' (worst ground)', min(vals), bar)

# ---------- samples ----------
def sw(v, fg=None, txt='Aa', over_=None, note=None):
    """A colour swatch. over_: list of backings for a see-through colour."""
    if v is None:
        return '<div class="sw sw-none"><span>not in Unity</span></div>'
    t = '<span class="sw-t" style="color:%s">%s</span>' % (css(fg), txt) if fg else ''
    if over_ is None and rgba(v)[3] < 1:
        over_ = [WHITE, BLACK]
    if over_:
        parts = ''.join('<div class="sw-half" style="background:%s"><div class="sw-fill" style="background:%s">%s</div></div>' % (css(o), css(v), t) for o in over_)
        return '<div class="sw sw-split">%s</div>' % parts
    return '<div class="sw" style="background:%s">%s</div>' % (css(v), t)

def typesample(px, family='body', caps=False, weight=None):
    fam = {'body': 'var(--f-body)', 'display': 'var(--f-display)', 'fredoka': 'var(--f-fredoka)'}[family]
    st = 'font-family:%s;font-size:%spx;' % (fam, px)
    if caps: st += 'text-transform:uppercase;letter-spacing:.08em;font-weight:700;'
    if weight: st += 'font-weight:%s;' % weight
    word = 'Azulejo' if not caps else 'Section'
    return '<div class="smp smp-type"><span style="%s">%s</span></div>' % (st, word)

def radiussample(r):
    rr = r if r.endswith('%') else r
    return '<div class="smp"><div class="rbox" style="border-radius:%s"></div></div>' % rr

def spacesample(px):
    return '<div class="smp"><div class="sbar" style="width:%dpx"></div></div>' % px

def boxsample(w, h, radius=None, label=None):
    r = 'border-radius:%s;' % radius if radius else ''
    return '<div class="smp"><div class="cbox" style="width:%dpx;height:%dpx;%s"></div></div>' % (w, h, r)

def disc(d):
    return '<div class="smp"><div class="tgt"><div class="cbox" style="width:%dpx;height:%dpx;border-radius:50%%"></div></div></div>' % (d, d)

def switch(w, h, t):
    pad = (h - t) / 2
    return ('<div class="smp"><div class="swt" style="width:%dpx;height:%dpx;border-radius:%dpx">'
            '<div class="swk" style="width:%dpx;height:%dpx;left:%spx;top:%spx"></div></div></div>') % (w, h, h // 2, t, t, w - t - pad, pad)

def tail(px):
    return '<div class="smp"><div class="bub"><div class="bub-tail" style="border-width:%dpx %dpx 0 %dpx"></div></div></div>' % (px, px, px)

def outlinesample(px):
    return '<div class="smp"><div class="rbox" style="border:%s solid var(--fg);border-radius:12px"></div></div>' % px

def strokesample(w, scale=1):
    return ('<div class="smp"><svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="%s" '
            'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="9"/><path d="M8 12h8M12 8v8"/></svg></div>') % w

def dursample(s):
    ms = round(float(s) * 1000)
    return '<div class="smp"><div class="dbar" style="width:%dpx"></div><span class="num">%d ms</span></div>' % (max(2, ms // 4), ms)

def easesample(x1, y1, x2, y2):
    W, H, P = 72, 48, 6
    def pt(x, y): return '%.1f,%.1f' % (P + x * (W - 2 * P), H - P - y * (H - 2 * P))
    d = 'M%s C%s %s %s' % (pt(0, 0), pt(x1, y1), pt(x2, y2), pt(1, 1))
    return ('<div class="smp"><svg width="%d" height="%d" viewBox="0 0 %d %d" aria-hidden="true">'
            '<rect x="%d" y="%d" width="%d" height="%d" fill="none" stroke="var(--line)" stroke-dasharray="2 3"/>'
            '<path d="%s" fill="none" stroke="var(--fg)" stroke-width="2"/></svg></div>') % (W, H, W, H, P, P, W - 2 * P, H - 2 * P, d)

def textsample(t):
    return '<div class="smp smp-text">%s</div>' % t

def gbar(w, h):
    return '<div class="smp"><div class="cbox" style="width:%dpx;height:%dpx;border-radius:%spx"></div></div>' % (w, h, h / 2)

def navsample(h):
    return '<div class="smp"><div class="nbar" style="height:%dpx"></div></div>' % h

NONE = None

# ---------- items ----------
# row: (mode label, unity sample html, unity value text, proposed sample html, proposed value text)
items = []
def item(id_, name, token, rows, checks, why, rec, recnote=None, caps=('Unity now', 'Proposed'), short=None):
    items.append(dict(id=id_, name=name, token=token, rows=rows, checks=checks, why=why, rec=rec, recnote=recnote, caps=caps, short=short))
PLAYCAP = ('Unity dark today', 'Approved')

def colrow(mode, u, p, fgu=None, fgp=None, txt='Aa', overu=None, overp=None):
    return (mode, sw(u, fgu, txt, overu), show(u) if u else 'none', sw(p, fgp, txt, overp), show(p))

# ===== A: call 10, approved =====
A = []
def a(*args, **kw):
    kw.setdefault('caps', ('Unity now', 'Approved') if args[0] in ('A1', 'A2', 'A3', 'A4') else PLAYCAP)
    item(*args, **kw); A.append(items[-1])

a('A1', 'Cards and blocks, dark', '--ts-surface',
  [colrow('Dark', UD['surface'], PD['surface'], UD['ink'], PD['ink'])],
  [c('Text on it, Unity', UD['ink'], UD['surface'], 7), c('Text on it, now', PD['ink'], PD['surface'], 7), c('Secondary text, now', PD['ink2'], PD['surface'], 7), c('Gold accent words, now', PD['acc'], PD['surface'], 4.5)],
  'W\'s layered dark: the card sits one step above the sheet (#1C1A17) instead of being the sheet.', 'approved')
a('A2', 'Grouped boxes, wells and chips, dark', '--ts-surface-2',
  [colrow('Dark', UD['surface2'], PD['surface2'], UD['ink'], PD['ink'])],
  [c('Text on it, Unity', UD['ink'], UD['surface2'], 7), c('Text on it, now', PD['ink'], PD['surface2'], 7), c('Secondary text, now', PD['ink2'], PD['surface2'], 7)],
  'The grouped boxes a step lighter again than the cards, so the three levels read.', 'approved')
a('A3', 'Thin divider lines, dark', '--ts-hair',
  [colrow('Dark', UD['hair'], '#3C3A37', None, None)],
  [('Line against the sheet, Unity (decorative, no minimum)', contrast(UD['hair'], UD['sheet']), None), ('Line against the sheet, now (decorative)', contrast('#3C3A37', PD['sheet']), None)],
  'W\'s neutral hairline; it stays visible on the lighter warm sheet.', 'approved')
a('A4', 'The story sheet\'s background, dark', '--ts-sheet-open',
  [colrow('Dark', UD['sheet'], PD['sheet'], UD['ink'], PD['ink'])],
  [c('Text on it, Unity', UD['ink'], UD['sheet'], 7), c('Text on it, now', PD['ink'], PD['sheet'], 7), c('Secondary text, now', PD['ink2'], PD['sheet'], 7)],
  'The heart of call 10: Unity\'s cool flat #0F1012 becomes W\'s warm near-black.', 'approved')
pl_note = 'Unity has no Playful look; "Unity" shows what its dark mode draws there today.'
a('A5', 'Playful dark: cards and blocks', '--ts-surface',
  [colrow('Dark', UD['surface'], YD['surface'], UD['ink'], YD['ink'])],
  [c('Text on it', YD['ink'], YD['surface'], 7), c('Secondary text', YD['ink2'], YD['surface'], 7), c('Faint text (ink-3, not set by Playful)', YD['ink3'], YD['surface'], 4.5)],
  'Playful\'s azulejo navy instead of B\'s violet indigo. ' + pl_note, 'approved')
a('A6', 'Playful dark: grouped boxes', '--ts-surface-2',
  [colrow('Dark', UD['surface2'], YD['surface2'], UD['ink'], YD['ink'])],
  [c('Text on it', YD['ink'], YD['surface2'], 7)],
  'Same navy as the cards (#263070): in Playful the boxes are told apart by the 2 px outline, not by a tone step.', 'approved')
a('A7', 'Playful dark: the bottom bar', '--ts-bar',
  [colrow('Dark', UD['bar'], YD['bar'], UD['ink'], YD['ink'])],
  [c('Labels on it', YD['ink'], YD['bar'], 7)],
  'The bar takes the same navy as the cards.', 'approved')
a('A8', 'Playful dark: the story sheet', '--ts-sheet-open',
  [colrow('Dark', UD['sheet'], YD['sheet'], UD['ink'], YD['ink'])],
  [c('Text on it', YD['ink'], YD['sheet'], 7), c('Secondary text', YD['ink2'], YD['sheet'], 7)],
  'A deeper navy under the cards, so the sheet sits below them.', 'approved')
a('A9', 'Playful dark: panels', '--ts-panel',
  [colrow('Dark', None, YD['panel'], None, YD['ink'])],
  [c('Text on it', YD['ink'], YD['panel'], 7)],
  'Panels match the sheet. The panel token itself is new (B15).', 'approved')
a('A10', 'Playful dark: frosted glass over the camera', '--ts-app-glass',
  [colrow('Dark', None, '#182050@0.97', None, YD['ink'])],
  [cglass('Text on it', YD['ink'], '#182050@0.97', 4.5), cglass('Secondary text on it', YD['ink2'], '#182050@0.97', 4.5)],
  'Navy glass for Playful. As built it never shows: Playful also picks Glass: solid, whose tint is laid after the look and paints over this value (see C10).', 'approved')
a('A11', 'Playful dark: the glass\'s rim', '--ts-app-glass-edge',
  [colrow('Dark', None, '#060A22', None, None)],
  [('Rim against the navy glass (decorative)', contrast('#060A22', '#182050'), None)],
  'A near-black navy rim, like Playful\'s outline. Glass: solid does not touch the rim, so this one does show.', 'approved')
a('A12', 'Playful dark: outlines', '--ts-outline',
  [colrow('Dark', None, '#060A22', None, None)],
  [('Outline against the cards (decorative edge)', contrast('#060A22', YD['surface']), None)],
  'Playful\'s 2 px outline in dark: a darker line than the navy, read as a cut-out edge. Worth knowing: at 1.6:1 it is soft against the navy cards, so in dark the edge comes mostly from the hard shadow and the tone of the sheet.', 'approved')
a('A13', 'Playful dark: round buttons over the camera', '--ts-action-button',
  [colrow('Dark', None, YD['surface'], None, YD['ink'])],
  [c('Icon and label on it', YD['ink'], YD['surface'], 4.5)],
  'Solid navy discs, like the cards.', 'approved')
a('A14', 'Playful dark: small tags', '--ts-tag',
  [colrow('Dark', None, YD['surface'], None, YD['ink'])],
  [c('Words on it', YD['ink'], YD['surface'], 4.5)],
  'Tags in the same navy.', 'approved')
a('A15', 'Playful dark: place labels on the wall', '--ts-wall-label',
  [colrow('Dark', None, '#10173A@0.94', None, '#FFFFFF')],
  [cglass('White words on it', '#FFFFFF', '#10173A@0.94', 4.5)],
  'The page navy at 94 % over the camera.', 'approved')

# ===== B: tokens flagged proposed =====
B = []
def b(*args, **kw):
    item(*args, **kw); B.append(items[-1])

b('B1', 'The touch target (48 pt)', '--ts-space-7',
  [('Both', textsample('<code>--ts-touch-target</code> 48px<br><small>CardTokens.uss, card only</small>'), '48px (card level)', spacesample(48), '48px')],
  [], 'W\'s 48 pt target as a spacing step; the compact density keeps it.',
  'change', 'Unity already has this rule as <code>--ts-touch-target: 48px</code> in CardTokens.uss. Move that name up into the theme (same value) and use it, instead of a second name, <code>--ts-space-7</code>, for the same 48.')
b('B2', 'Big screen titles (Display)', '--ts-size-display',
  [('Both', '', 'none', typesample(28, 'display'), '28px')], [],
  'W\'s Display role: the Explore title and the onboarding titles; between the 24 px title and the 34 px narrow hero.', 'approve')
b('B3', 'Chip text', '--ts-size-chip',
  [('Both', '', 'none', typesample(15), '15px')], [],
  'W\'s chip size, and B already uses 15 px 50 times. It is above the 13 pt floor.', 'approve')
b('B4', 'Small capital labels (eyebrows)', '--ts-size-eyebrow',
  [('Both', '', 'none', typesample(13, caps=True), '13px')], [],
  'The 13 pt floor as a token. Every eyebrow and every nav label B draws at 10-12 px moves up to it.', 'approve')
b('B5', 'Large page titles', '--ts-size-title-large',
  [('Both', '', 'none', typesample(32, 'display'), '32px')], [],
  'W\'s large title on a page\'s top bar (Settings, You).', 'approve')
b('B6', 'Fully round pill ends', '--ts-radius-pill',
  [('Both', radiussample('24px'), '<code>--ts-pill-radius</code> 24px', radiussample('999px'), '999px')], [],
  'B draws 61 pills and W rounds its chips fully; the map hoped UI Toolkit would clamp 999 to half the height.',
  'drop', 'Unity\'s own CardTokens.uss says a radius larger than half the height is shrunk unevenly, so a pill becomes an egg. Use Unity\'s existing <code>--ts-pill-radius</code> 24px (half the touch target) and <code>--ts-chip-radius</code> 16px instead.')
b('B7', 'Outline thickness', '--ts-outline-width',
  [('Premium', '', 'none', outlinesample('0px'), '0px'), ('Playful', '', 'none', outlinesample('2px'), '2px (C2)')], [],
  'Premium has no outline. The token exists so Playful can draw its 2 pt outline.', 'approve')
b('B8', 'Icon line weight', '--ts-icon-stroke',
  [('Premium', strokesample(2), '2px (CardTokens)', strokesample(1.5), '1.5'), ('Playful', strokesample(2), '2px', strokesample(2.25), '2.25')], [],
  'W draws icons at 1.5, and Playful at 2.25.',
  'change', 'The name is already taken. CardTokens.uss has <code>--ts-icon-stroke: 2px</code>, a length that 45 rules use (CardParts.uss, Navigation.uss, PoiCard.uss: the close X and the line icons). A unitless 1.5 with the same name would break those. Reuse Unity\'s token: Premium keeps 2px (call 9: no fixed rule asks for 1.5), and Playful lays a heavier value over it (W\'s ratio, 2 x 1.5 = 3px).')
b('B9', 'Quick animation', '--ts-duration-fast',
  [('Both', dursample('0.22'), '0.22s (the one Unity has)', dursample('0.12'), '0.12s')], [],
  'W\'s fast step, for presses and chip ticks. B\'s ~45 private durations map to the nearest of the four.', 'approve')
b('B10', 'Slow animation', '--ts-duration-slow',
  [('Both', '', 'none', dursample('0.36'), '0.36s')], [],
  'W\'s slow step, for sheets moving between stops and the shared photo move (X8).', 'approve')
b('B11', 'Slowest animation', '--ts-duration-slower',
  [('Both', '', 'none', dursample('0.5'), '0.5s')], [],
  'W\'s slowest step, for entrances and the light sweep (X5).', 'approve')
b('B12', 'The bouncy ease (springs)', '--ts-ease-emphasis',
  [('Both', easesample(.33, 1, .68, 1), 'ease-out-cubic (Unity\'s only one)', easesample(.34, 1.56, .64, 1), 'ease-out-back')], [],
  'W\'s expressive spring, for Family and Playful. UI Toolkit has EaseOutBack natively, and a custom curve cannot be written in USS.', 'approve')
b('B13', 'Frosted glass over the camera', '--ts-app-glass',
  [colrow('Light', None, '#FBFAF7@0.78', None, PL['ink']), colrow('Dark', None, '#1A1B1E@0.92', None, PD['ink'])],
  [cglass('Text on it, light', PL['ink'], '#FBFAF7@0.78', 4.5), cglass('Secondary text, light', PL['ink2'], '#FBFAF7@0.78', 4.5)],
  'W\'s app glass for the search, the bar, tips and panels over the camera. The dark value is its own item (C11).', 'approve')
b('B14', 'The glass\'s rim', '--ts-app-glass-edge',
  [colrow('Light', None, '#14110D@0.12', None, None), colrow('Dark', None, '#FFFFFF@0.14', None, None)],
  [], 'W\'s rim: a faint ink line in light and a faint white line in dark. The card\'s own glass rim keeps <code>--ts-glass-edge</code>.', 'approve')
b('B15', 'Panels and app sheets', '--ts-panel',
  [colrow('Light', None, '#F8F6F2', None, PL['ink']), colrow('Dark', None, '#1C1A17', None, PD['ink'])],
  [c('Text, light', PL['ink'], '#F8F6F2', 7), c('Secondary text, light', PL['ink2'], '#F8F6F2', 7), c('Text, dark', PD['ink'], '#1C1A17', 7), c('Secondary text, dark', PD['ink2'], '#1C1A17', 7)],
  'W\'s panel ground. It equals the story sheet in both modes, but it is its own role so a look can split them (Playful does).', 'approve')
b('B16', 'Soft (tonal) buttons', '--ts-tonal',
  [colrow('Light', None, '#E9E3D8', None, PL['ink']), colrow('Dark', None, '#302D28', None, PD['ink'])],
  [c('Text, light', PL['ink'], '#E9E3D8', 7), c('Text, dark', PD['ink'], '#302D28', 7),
   ('Button against a grouped box, light (non-text)', contrast('#E9E3D8', PL['surface2']), None), ('Button against a grouped box, dark (identical colours)', contrast('#302D28', PD['surface2']), None)],
  'W\'s tonal button (#E9E3D8 / #302D28).',
  'change', 'After call 10 the dark grouped box (A2) is also #302D28, so a soft button inside a grouped box has no edge in dark. Take it one step lighter in dark, for example #3A3631, the same step as between the dark levels (text on it %.1f:1, secondary text %.1f:1). Light is fine.' % (contrast(PD['ink'], '#3A3631'), contrast(PD['ink2'], '#3A3631')))
b('B17', 'The notification dot', '--ts-notify',
  [colrow('Light', None, '#A1201A', None, '#FFFFFF', '3'), colrow('Dark', None, '#F2B8B5', None, '#3A0A08', '3')],
  [c('Number in it, light', '#FFFFFF', '#A1201A', 4.5), c('Number in it, dark', '#3A0A08', '#F2B8B5', 4.5),
   ('Dot against a white card, light (non-text)', contrast('#A1201A', '#FFFFFF'), 3), ('Dot against the dark panel (non-text)', contrast('#F2B8B5', PD['panel']), 3)],
  'W\'s red dot (a pale rose in dark). Red is not on the accent list, but a notification is a state, not an accent.', 'approve')
b('B18', 'The number inside the dot', '--ts-on-notify',
  [colrow('Light', None, '#FFFFFF', None, None), colrow('Dark', None, '#3A0A08', None, None)],
  [c('On the dot, light', '#FFFFFF', '#A1201A', 4.5), c('On the dot, dark', '#3A0A08', '#F2B8B5', 4.5)],
  'Its pair; measured above.', 'approve')
b('B19', 'Round buttons over the camera', '--ts-action-button',
  [colrow('Light', None, '#FFFFFF@0.94', None, PL['ink']), colrow('Dark', None, '#1C1A17@0.94', None, PD['ink'])],
  [cglass('Icon and label, light', PL['ink'], '#FFFFFF@0.94', 4.5), cglass('Icon and label, dark', PD['ink'], '#1C1A17@0.94', 4.5)],
  'W\'s action buttons; their ink is the mode\'s ink. The label pill under each button uses the same ground.', 'approve')
b('B20', 'Small tags', '--ts-tag',
  [colrow('Light', None, '#FFFFFF@0.94', None, PL['ink']), colrow('Dark', None, '#1C1A17@0.96', None, PD['ink'])],
  [cglass('Words, light', PL['ink'], '#FFFFFF@0.94', 4.5), cglass('Words, dark', PD['ink'], '#1C1A17@0.96', 4.5)],
  'W\'s tags (Coming soon, minutes, a place\'s kind).', 'approve')
b('B21', 'Place labels on the wall', '--ts-wall-label',
  [colrow('Light', None, '#FAF8F4@0.94', None, '#14110D'), colrow('Dark', None, '#0A0806@0.92', None, '#FFFFFF')],
  [cglass('Words, light', '#14110D', '#FAF8F4@0.94', 4.5), cglass('Words, dark', '#FFFFFF', '#0A0806@0.92', 4.5)],
  'W\'s wall labels: light paper in light mode, near-black in dark.', 'approve')
b('B22', 'Words on the wall labels', '--ts-wall-label-ink',
  [colrow('Light', None, '#14110D', None, None), colrow('Dark', None, '#FFFFFF', None, None)],
  [cglass('On the label, light', '#14110D', '#FAF8F4@0.94', 4.5), cglass('On the label, dark', '#FFFFFF', '#0A0806@0.92', 4.5)],
  'Its pair; a token of its own because Playful sets it to its navy ink.', 'approve')
b('B23', 'Shadow under overlays', '--ts-elevation-3',
  [colrow('Light', None, '#14110D@0.4', None, None, overp=[PL['surface']]), colrow('Dark', None, '#000000@0', None, None)],
  [], 'W\'s third depth level, for dialogs and menus. None on dark panels (W\'s rule): depth comes from the tone steps. In Unity it tints the 9-sliced shadow sprite.', 'approve')
b('B24', 'Outline colour', '--ts-outline',
  [colrow('Light', None, '#14110D', None, None), colrow('Dark', None, '#F6F1E8', None, None)],
  [('Against a card, light (non-text)', contrast('#14110D', PL['surface']), 3), ('Against a card, dark (non-text)', contrast('#F6F1E8', PD['surface']), 3)],
  'The outline\'s colour. Premium draws it at width 0, so it only shows under Playful, which sets its own navy ink.', 'approve')
b('B25', 'Playful\'s hard shadow', '--ts-shadow-hard',
  [colrow('Light', None, '#000000@0', None, None), colrow('Dark', None, '#000000@0', None, None)],
  [], 'Transparent in Premium; Playful sets #0E2466 / #060A22 (C2). The token exists for the look.', 'approve')
b('B26', 'The read-along highlight', '--ts-highlight',
  [colrow('Light', None, '#FFD98A@0.62', None, PL['ink'], overp=[PL['sheet']]), colrow('Dark', None, '#F2B544@0.24', None, PD['ink'], overp=[PD['sheet']])],
  [('Text on the wash over the sheet, light', contrast(PL['ink'], '#FFD98A@0.62', PL['sheet']), 7), ('Text on the wash over the sheet, dark', contrast(PD['ink'], '#F2B544@0.24', PD['sheet']), 7)],
  'One wash for B\'s four read-along recipes; its moving line is the accent. The two golds B used become one.',
  'change', 'Light is fine (%.0f:1). In dark, the gold wash at 24 %% brings the words being read down to %.1f:1, under the 7:1 bar for body text. At 14 %% they keep %.1f:1 (12 %% gives %.1f:1).' % (contrast(PL['ink'], '#FFD98A@0.62', PL['sheet']), contrast(PD['ink'], '#F2B544@0.24', PD['sheet']), contrast(PD['ink'], '#F2B544@0.14', PD['sheet']), contrast(PD['ink'], '#F2B544@0.12', PD['sheet'])))
b('B27', 'Aurora: the dark panels\' moving light', '--ts-aurora-light',
  [colrow('Light', None, '#000000@0', None, None), colrow('Dark', None, '#8B5CF6@0.22', None, PD['ink2'], overp=[PD['panel']])],
  [('Secondary text on the glow over a dark panel', contrast(PD['ink2'], '#8B5CF6@0.22', PD['panel']), 7)],
  'B\'s Aurora, kept as the one "living light" option of the dark panels (call 7: W has no part for it). None in light. In Unity it is a shader on the panel (Build).',
  'change', 'Where the violet glow peaks, secondary text drops to %.1f:1, under 7:1 (main text keeps %.1f:1). Cap it at 20 %% (%.1f:1), and less where it overlaps the second light.' % (contrast(PD['ink2'], '#8B5CF6@0.22', PD['panel']), contrast(PD['ink'], '#8B5CF6@0.22', PD['panel']), contrast(PD['ink2'], '#8B5CF6@0.20', PD['panel'])))
b('B28', 'Aurora: its second light', '--ts-aurora-light-2',
  [colrow('Light', None, '#000000@0', None, None), colrow('Dark', None, '#38BDF8@0.16', None, PD['ink2'], overp=[PD['panel']])],
  [('Secondary text on the glow over a dark panel', contrast(PD['ink2'], '#38BDF8@0.16', PD['panel']), 7)],
  'The sky-blue partner of B27. Aurora\'s mint accent is dropped: its accent is the app\'s.',
  'change', 'The sky blue is light, so at 16 %% secondary text drops to %.1f:1 where it peaks. Cap it at 9 %% (%.1f:1).' % (contrast(PD['ink2'], '#38BDF8@0.16', PD['panel']), contrast(PD['ink2'], '#38BDF8@0.09', PD['panel'])))
b('B29', 'How much the camera is blurred under the glass', '--ts-app-glass-blur',
  [('Light', '', 'none', textsample('<span class="num">28</span> px'), '28'), ('Dark', '', 'none', textsample('<span class="num">24</span> px'), '24')],
  [], 'W\'s blur radius. In Unity it is the camera-blur shader\'s radius (a 1/8 render texture, about 0.3-0.6 ms a frame, guess); Glass: solid sets it to 0.', 'approve')
b('B30', 'Playful\'s rounded title font', 'fredoka_semibold (font key)',
  [('Playful', typesample(24, 'display'), 'Fraunces SemiBold', typesample(24, 'fredoka', weight=600), 'Fredoka SemiBold')], [],
  'W\'s Playful titles. It is a key in the ThemeAsset\'s font library that Playful swaps the display face to, not a new token (SIL Open Font License).', 'approve')

# ===== C: knob options =====
C = []
def k(*args, **kw):
    item(*args, **kw); C.append(items[-1])

def yl_checks():
    out = []
    gl, gd = [YL[g] for g in ('surface', 'surface2', 'bg', 'sheet', 'panel', 'tonal', 'bar')], [YD[g] for g in ('surface', 'surface2', 'bg', 'sheet', 'panel', 'tonal', 'bar')]
    out.append(cmin('Light: text', YL['ink'], gl, 7)); out.append(cmin('Light: secondary text', YL['ink2'], gl, 7)); out.append(cmin('Light: faint text', YL['ink3'], gl, 4.5))
    out.append(cmin('Light: cobalt accent words', YL['acc'], gl, 4.5))
    out.append(cmin('Dark: text', YD['ink'], gd, 7)); out.append(cmin('Dark: secondary text', YD['ink2'], gd, 7)); out.append(cmin('Dark: faint text (ink-3, Premium\'s)', YD['ink3'], gd, 4.5))
    out.append(cmin('Dark: yellow accent words', YD['acc'], gd, 4.5))
    out.append(cglass('Light: wall label words', '#1B1446', '#FFFFFF@0.96', 4.5)); out.append(cglass('Dark: wall label words', '#FFFFFF', '#10173A@0.94', 4.5))
    return out

play_rows = [
    colrow('Light page', PL['bg'], YL['bg'], PL['ink'], YL['ink']),
    colrow('Light sheet, panel', PL['sheet'], YL['sheet'], PL['ink'], YL['ink']),
    colrow('Light tonal', PL['tonal'], YL['tonal'], PL['ink'], YL['ink']),
    colrow('Light ink', '#14110D', '#1B1446', None, None),
    colrow('Light outline, rim', None, '#1B1446', None, None),
    colrow('Light hard shadow', None, '#0E2466', None, None),
    colrow('Dark page', PD['bg'], YD['bg'], PD['ink'], YD['ink']),
    colrow('Dark ink', '#F6F1E8', '#FFF8EC', None, None),
    colrow('Dark hard shadow', None, '#060A22', None, None),
    ('Sizes', typesample(16), 'body 16, title 24, hero 40', typesample(17), 'x 1.0625: body 17, title 25.5, hero 42.5'),
    ('Outline, icons', outlinesample('0px'), 'outline 0, icon line 1.5', outlinesample('2px'), 'outline 2px, icon line 2.25'),
]
k('C1', 'Look: Premium (the base)', 'look: premium',
  [('Both', textsample('the theme as Unity has it'), '', textsample('nothing laid over it'), 'no values')], [],
  'The default look. It is Unity\'s theme with no option laid over it, so it needs no new values.', 'approve')
k('C2', 'Look: Playful', 'look: playful',
  play_rows, yl_checks(),
  'W\'s Playful as one option of the look knob: its colours per mode (the navy dark is A5-A15), text x 1.0625 (precomputed, USS has no calc), a 2 px outline, hard shadows, Fredoka titles; it picks cobalt, round and solid. Dropped: its own scrims (0.88, 0.45) and its 1.1 density.', 'approve')
k('C3', 'Wall accent: cobalt', 'accent: cobalt',
  [colrow('Light', '#1E3A8A', '#2638B8', None, None), colrow('Dark', '#F2B544', '#FFC83D', None, None),
   colrow('Light button', '#1E3A8A', '#2638B8', '#FFFFFF', '#FFFFFF', 'Go'), colrow('Dark button', '#F2B544', '#FFC83D', '#1A1206', '#1B1446', 'Go')],
  [cmin('Light: accent words (Premium grounds)', '#2638B8', [PL[g] for g in ('surface', 'surface2', 'bg', 'sheet', 'panel', 'tonal')], 4.5),
   cmin('Dark: accent words (Premium grounds)', '#FFC83D', [PD[g] for g in ('surface', 'surface2', 'bg', 'sheet', 'panel', 'tonal')], 4.5),
   c('Light: words on the accent', '#FFFFFF', '#2638B8', 4.5), c('Dark: words on the accent', '#1B1446', '#FFC83D', 4.5)],
  'Playful\'s pinned blue and yellow, made a fifth measured option of the closed accent list.', 'approve', caps=('Heritage, the default', 'Cobalt'))
k('C4', 'Corners: sharp', 'roundness: sharp',
  [('Both', radiussample('12px'), 's 6, m 12, l 20, xl 30', radiussample('8px'), 's 4, m 8, l 12, xl 16')], [],
  'The _4.1.7 sharp set, laid over the four radii. The card\'s corners key on it.', 'approve')
k('C5', 'Corners: soft (default)', 'roundness: soft',
  [('Both', radiussample('12px'), 's 6, m 12, l 20, xl 30', radiussample('12px'), 'the same: no values')], [],
  'The theme\'s own radii, named so a wall can pick it back.', 'approve')
k('C6', 'Corners: round', 'roundness: round',
  [('Both', radiussample('12px'), 's 6, m 12, l 20, xl 30', radiussample('16px'), 's 8, m 16, l 24, xl 32')], [],
  'The round set; Playful picks it.', 'approve')
k('C7', 'Spacing: comfortable (default)', 'density: comfortable',
  [('Both', spacesample(16), '4, 8, 12, 16, 24, 32', spacesample(16), 'the same: no values')], [],
  'The theme\'s own spaces.', 'approve')
k('C8', 'Spacing: compact', 'density: compact',
  [('Both', spacesample(16), '8, 12, 16, 24, 32', spacesample(12), '6, 8, 12, 16, 24')], [],
  'Inner paddings one step down for Expert; the 48 pt target stays. W\'s free multiplier was dropped (USS has no calc). The 6 px is the one value off the 4 pt grid, a half step.', 'approve')
k('C9', 'Glass: blurred camera (default)', 'glass: blur',
  [('Both', textsample('no blur in UI Toolkit'), '', textsample('the camera blurred under the tint'), 'no values')], [],
  'The target look over the camera. In Unity it needs the camera-blur render texture (Build, _4.1.7 3.2); the Lab draws it as the target, labelled.', 'approve')
k('C10', 'Glass: solid', 'glass: solid',
  [colrow('Light', None, '#FBFAF7@0.84', None, PL['ink']), colrow('Dark', None, '#1A1B1E@0.98', None, PD['ink'])],
  [cglass('Secondary text, light', PL['ink2'], '#FBFAF7@0.84', 4.5), cglass('Secondary text, dark', PD['ink2'], '#1A1B1E@0.98', 4.5)],
  'The tint alone, denser, with the blur at 0: the fallback and the Reduce Transparency look. Playful picks it.',
  'change', 'As built, Solid is laid after the look, so under Playful its warm-grey tint paints over Playful\'s own glass: the approved navy #182050 at 97 % (A10) and the light #FFF8EC at 96 % never show. Solid should set the blur to 0 and leave the colour to the look (or carry a value per look).')
k('C11', 'The dark glass at 92 % (not W\'s 80 %)', '--ts-app-glass, dark',
  [colrow('Dark', '#1A1B1E@0.80', '#1A1B1E@0.92', PD['ink'], PD['ink'])],
  [cglass('Text, W\'s 0.80', PD['ink'], '#1A1B1E@0.80', 4.5), cglass('Secondary text, W\'s 0.80', PD['ink2'], '#1A1B1E@0.80', 4.5),
   cglass('Text, 0.92', PD['ink'], '#1A1B1E@0.92', 4.5), cglass('Secondary text, 0.92', PD['ink2'], '#1A1B1E@0.92', 4.5)],
  'Over a white pixel of the camera, W\'s 0.80 lets the text (3.6:1) and the secondary text (2.7:1) drop under 4.5:1 once composed in linear light, as the phone renders. At 0.92 both stay above it (6.6:1 and 4.9:1).', 'approve', caps=('W\'s 0.80', 'Proposed 0.92'))
k('C12', 'Motion: follow the phone (default)', 'motion: follow',
  [('Both', textsample('Reduce Motion read by C#'), '', textsample('the phone\'s setting decides'), 'no values')], [],
  'The phone\'s Reduce Motion decides (a fixed rule: the phone always wins).', 'approve')
k('C13', 'Motion: reduced for everyone', 'motion: reduced',
  [('Both', dursample('0.22'), '0.22s', textsample('<span class="num">0</span> s, all four'), 'every duration 0s')], [],
  'A wall can make the app still for every visitor; all four durations go to 0.',
  'change', 'Call 13 says that under Reduce Motion a transition fades (0.2 s) by default and only the Cuts option is instant. Setting all four durations to 0 makes every transition a cut. Keep a 0.2 s fade for opacity, and leave the all-zero set to Cuts.')
k('C14', 'Motion: calm', 'motion: calm',
  [('Both', textsample('<code>reduce_motion</code> bool (card)'), '', textsample('no loops the visitor did not start'), 'no token values')], [],
  'Added by call 13 (LANG_MOTION_MAP decision 6); it replaces Unity\'s CardContainerSettings.reduce_motion. Not in the table yet (P2.3b). Listed for reference.', 'approved')

# ===== D: new roles P3 needs =====
D = []
def d(*args, **kw):
    item(*args, **kw); D.append(items[-1])

d('D1', 'Small round icon button', '--ts-icon-button-s',
  [('Both', disc(36), '<code>--ts-chrome-disc</code> 36', disc(32), '32px')], [],
  'W\'s small icon button (close, back) in a 48 pt target.',
  'change', 'Call 9 keeps Unity\'s close disc at 36: no fixed rule asks for 32. Use 36, which is Unity\'s <code>--ts-chrome-disc</code>. If that is the only small size, reuse that token.')
d('D2', 'Medium round icon button', '--ts-icon-button-m',
  [('Both', '', 'none', disc(44), '44px')], [], 'W\'s default icon button: the dock\'s controls, the camera\'s buttons.', 'approve')
d('D3', 'Large round icon button', '--ts-icon-button-l',
  [('Both', '', 'none', disc(52), '52px')], [], 'W\'s large disc: the one Play in view, the talk button.', 'approve')
d('D4', 'Switch: width', '--ts-switch-width',
  [('Both', '', 'none', switch(52, 32, 24), '52px')], [], 'W\'s switch for the visitor\'s Settings (On / Off as one control, not two pills).', 'approve')
d('D5', 'Switch: height', '--ts-switch-height',
  [('Both', '', 'none', switch(52, 32, 24), '32px')], [], 'Its height; the whole row is the target.', 'approve')
d('D6', 'Switch: knob', '--ts-switch-thumb',
  [('Both', '', 'none', switch(52, 32, 24), '24px')], [], 'Its knob.', 'approve')
d('D7', 'Slider knob', '--ts-slider-thumb',
  [('Both', boxsample(16, 16, '50%'), '<code>--ts-audio-knob</code> 16 (audio block only)', boxsample(28, 28, '50%'), '28px')], [],
  'W\'s slider knob for the generic slider (Guess the year, the dock\'s seek). The audio block keeps its own 16.', 'approve')
d('D8', 'Speech bubble tail', '--ts-bubble-tail',
  [('Both', '', 'none', tail(12), '12px (guess)')], [], 'One tail size for B\'s five bubble styles.', 'approve')
d('D9', 'Draw order of the layers (Lab only)', '--ts-layer-*',
  [('Both', textsample('child order in UI Toolkit'), '', textsample('one z-index scale in core/theme'), 'Lab only')], [],
  'UI Toolkit has no z-index; Unity draws by child order. The Lab needs one scale for the same order. It never goes to the ThemeAsset.', 'approve')
d('D10', 'A lighter dim behind sheets (0.60)', '--ts-sheet-dim',
  [colrow('Both', '#000000@0.7', '#000000@0.6', None, None, overu=[PL['surface']], overp=[PL['surface']])], [],
  'The optional token THEME_MAP offered if you wanted _4.1.7\'s 0.60 for sheets.',
  'drop', 'One measured scrim (<code>--ts-scrim</code> 0.7, Unity\'s) behind anything modal is simpler and already passes. A second dim adds a value to test in every look and mode.')

# ===== E: call 9 card sizes =====
EE = []
def e(*args, **kw):
    item(*args, **kw); EE.append(items[-1])
e('E1', 'Bottom bar height', '--ts-navbar-height',
  [('Both', navsample(62), '62', navsample(64), '64')], [], 'W\'s 64 pt bar, which _4.1.7 section 6 already lists as Unity work.', 'approve')
e('E2', 'The bar\'s raised centre disc', '--ts-navbar-disc-raised',
  [('Both', disc(40), '40', disc(48), '48')], [], 'The 48 pt target rule: the bar\'s main control is a full target.', 'approve')
e('E3', 'Bottom bar labels', '--ts-navbar-label',
  [('Both', typesample(11), '11px', typesample(13), '13px')], [], 'The 13 pt floor.', 'approve')
e('E4', 'The sheet\'s grab handle', '--ts-grabber-width / -height',
  [('Both', gbar(40, 4), '40 x 4', gbar(36, 5), '36 x 5')], [], 'W\'s handle, which _4.1.7 section 6 lists as Unity work (shorter, thicker: easier to see on glass).', 'approve')
e('E5', 'The hero\'s small label above the title', '--ts-hero-eyebrow-size',
  [('Both', typesample(12, caps=True), '12px', typesample(13, caps=True), '13px')], [], 'The 13 pt floor (the design review, S5).', 'approve')
e('E6', 'A section opener\'s small label', '--ts-open-eyebrow',
  [('Both', typesample(12, caps=True), '12px', typesample(13, caps=True), '13px')], [], 'The 13 pt floor.', 'approve')

groups = [
    ('A', 'Already approved: the warm dark and the azulejo navy (call 10)', 'You approved these on 2026-11-17. They are listed so the page is complete; nothing to answer. The token test pins each one to W\'s value until Unity takes it.', A),
    ('B', 'New tokens for the ThemeAsset', 'Every token core/theme.js flags as proposed: 29 values and one font key. Unity has none of them yet (where it has a related token, it is shown).', B),
    ('C', 'Knob options: the looks and the wall\'s choices', 'The 12 knob options core/theme.js flags as proposed (the four Unity accents are not repeated), plus the 0.92 dark glass and call 13\'s Calm.', C),
    ('D', 'New roles P3 needs', 'Roles the component map names for parts B and W draw with no theme role today (COMPONENT_MAP 2.3 and 3.2, THEME_MAP 5.5). Its chip text is the same as B3, so it is not listed again.', D),
    ('E', 'Card sizes that change in Unity (call 9)', 'Not new roles: these are W\'s sizes that call 9\'s rule makes win over CardTokens.uss (13 pt text, 48 pt targets, _4.1.7 section 6). They go to Unity as proposed CardTokens changes. The close disc stays at Unity\'s 36 (see D1).', EE),
]

GSHORT = {'A': 'The approved dark (call 10)', 'B': 'New tokens', 'C': 'Knob options', 'D': 'New roles for P3', 'E': 'Card sizes (call 9)'}
SHORT = {
 'B1': "Unity already has the 48 pt target as --ts-touch-target (CardTokens); move that name into the theme instead of adding a second name",
 'B6': "Unity notes that a radius over half the height is shrunk unevenly (an egg); use its --ts-pill-radius 24 and --ts-chip-radius 16",
 'B8': "the name clashes with CardTokens' --ts-icon-stroke: 2px (a length, 45 uses in the card USS); reuse it: Premium 2px, Playful heavier",
 'B16': "in dark it equals the grouped box (#302D28 after call 10), so a soft button in a box has no edge; one step lighter in dark",
 'B26': "in dark, text on the wash is 5.1:1, under the 7:1 body bar; the wash at 14 % or less keeps 7:1",
 'B27': "secondary text on the violet glow is 6.8:1 at its peak, under 7:1; cap it at 20 %",
 'B28': "secondary text on the sky glow is 5.4:1 at its peak, under 7:1; cap it at 9 %",
 'C10': "laid after the look, Solid's tint paints over Playful's own glass, so the approved navy glass (A10) never shows",
 'C13': "all durations at 0 make every transition a cut; call 13 wants a 0.2 s fade under Reduce Motion, cuts only as an option",
 'D1': "call 9 keeps Unity's close disc at 36 (--ts-chrome-disc); 32 has no fixed rule behind it",
 'D10': "one measured scrim (0.7) behind anything modal; a second dim is one more value to test in every look and mode",
}
REC = {'approve': ('Approve', 'r-ok'), 'change': ('Change', 'r-warn'), 'drop': ('Drop', 'r-bad'), 'approved': ('Approved', 'r-ref')}

def fmt(r): return '%.1f:1' % r if r < 10 else '%.0f:1' % r

def check_html(ch):
    label, r, bar = ch[0], ch[1], ch[2]
    extra = ''
    if len(ch) > 3:
        extra = ' <span class="dim">(%s / %s)</span>' % (fmt(ch[3][0]), fmt(ch[3][1]))
    if bar:
        ok = r >= bar
        tag = '<span class="pf %s">%s %s:1</span>' % ('pf-ok' if ok else 'pf-bad', 'passes' if ok else 'below', ('%g' % bar))
    else:
        tag = ''
    return '<li><span class="cl">%s</span> <span class="num cr">%s</span>%s %s</li>' % (E(label), fmt(r), extra, tag)

def item_html(it):
    rl, rc = REC[it['rec']]
    rows = []
    for mode, us, ut, ps, pt in it['rows']:
        rows.append('<div class="row"><div class="mode">%s</div>'
                    '<figure class="side"><figcaption>%s</figcaption>%s<div class="val">%s</div></figure>'
                    '<div class="arr" aria-hidden="true">&rarr;</div>'
                    '<figure class="side"><figcaption>%s</figcaption>%s<div class="val">%s</div></figure></div>'
                    % (E(mode), E(it['caps'][0]), us or '<div class="sw sw-none"><span>not in Unity</span></div>', ut or '&nbsp;', E(it['caps'][1]), ps, pt))
    checks = ''
    if it['checks']:
        checks = '<ul class="checks">%s</ul>' % ''.join(check_html(ch) for ch in it['checks'])
    rn = '<p class="recnote"><strong>%s:</strong> %s</p>' % (rl, it['recnote']) if it['recnote'] else ''
    return ('<article class="item" id="%s"><header class="ih"><span class="iid num">%s</span><div class="it"><h3>%s</h3><code class="tok">%s</code></div>'
            '<span class="rec %s">%s</span></header><div class="rows">%s</div>%s<p class="why">%s</p>%s</article>'
            % (it['id'], it['id'], E(it['name']), E(it['token']), rc, rl, ''.join(rows), checks, it['why'] if '<code>' in it['why'] else E(it['why']), rn))

# ---------- counts ----------
allit = [i for g in groups for i in g[3]]
n_all = len(allit)
n_ref = sum(1 for i in allit if i['rec'] == 'approved')
n_ask = n_all - n_ref
n_ok = sum(1 for i in allit if i['rec'] == 'approve')
not_ok = [i for i in allit if i['rec'] in ('change', 'drop')]

# ---------- page ----------
CSS = open(sys.argv[2], encoding='utf-8').read()
out = []
out.append('<title>Theme Proposals for P3</title>\n<meta name="claude:viewport-fit-sides" content="cover">\n')
out.append('<style>\n' + CSS + '\n</style>\n')
out.append('<link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>'
           '<link href="https://fonts.googleapis.com/css2?family=Atkinson+Hyperlegible+Next:wght@400;700&family=Fraunces:opsz,wght@9..144,600&family=Fredoka:wght@600&display=swap" rel="stylesheet">\n')
out.append('<div class="wrap">')
out.append('<header class="top"><p class="kicker">Merge P3 &middot; the theme gate</p><h1>Theme proposals to approve</h1>'
           '<p class="lede">Every theme value P3 adds or changes, with Unity\'s value beside it. Answer in chat by number, for example '
           '<q>approve all but B6 and C13</q>. Read from the committed Lab (HEAD <code>e0e452c</code>), Unity\'s <code>Theme.default.uss</code> and <code>CardTokens.uss</code>.</p></header>')
# summary
out.append('<section class="summary" aria-label="Summary"><div class="stats">'
           '<div class="stat"><div class="sv num">%d</div><div class="sl">items in all</div></div>'
           '<div class="stat"><div class="sv num">%d</div><div class="sl">need your answer</div></div>'
           '<div class="stat"><div class="sv num">%d</div><div class="sl">I recommend approving</div></div>'
           '<div class="stat"><div class="sv num">%d</div><div class="sl">change or drop</div></div>'
           '<div class="stat"><div class="sv num">%d</div><div class="sl">already approved</div></div></div>' % (n_all, n_ask, n_ok, len(not_ok), n_ref))
out.append('<div class="tbl"><table><thead><tr><th>Group</th><th class="n">Items</th><th class="n">Approve</th><th class="n">Change</th><th class="n">Drop</th><th class="n">Already approved</th></tr></thead><tbody>')
for gid, gt, gd, gl in groups:
    cnt = lambda r: sum(1 for i in gl if i['rec'] == r)
    out.append('<tr><td><a href="#g%s">%s</a> &middot; %s</td><td class="n num">%d</td><td class="n num">%d</td><td class="n num">%d</td><td class="n num">%d</td><td class="n num">%d</td></tr>'
               % (gid, gid, E(GSHORT[gid]), len(gl), cnt('approve'), cnt('change'), cnt('drop'), cnt('approved')))
out.append('</tbody></table></div>')
out.append('<h2 class="h2s">What I would not approve as it stands</h2><ul class="notok">')
for i in not_ok:
    rl, rc = REC[i['rec']]
    out.append('<li><a href="#%s" class="num">%s</a> <span class="rec %s">%s</span> <strong>%s</strong> <span class="dim">(%s)</span>: %s.</li>' % (i['id'], i['id'], rc, rl, E(i['name']), E(i['token']), E(SHORT[i['id']])))
out.append('</ul>')
out.append('<p class="note">Contrast is the WCAG ratio from relative luminance. See-through colours are first composed in linear light, as the phone renders and as the token test and Unity\'s ThemeContrastTests do; glass over the camera shows the worse of a white and a black camera pixel. The bars are the project\'s: 7:1 for body text, 4.5:1 for other text, 3:1 for the edge of a control. The swatches on this page blend in sRGB, so see-through ones look a little lighter here than on the phone.</p>')
out.append('</section>')
# index
out.append('<section aria-label="Index"><h2>All items at a glance</h2><div class="tbl"><table class="idx"><thead><tr><th>#</th><th>What</th><th>Token</th><th>Recommendation</th></tr></thead><tbody>')
for i in allit:
    rl, rc = REC[i['rec']]
    out.append('<tr><td class="num"><a href="#%s">%s</a></td><td>%s</td><td><code>%s</code></td><td><span class="rec %s">%s</span></td></tr>' % (i['id'], i['id'], E(i['name']), E(i['token']), rc, rl))
out.append('</tbody></table></div></section>')
for gid, gt, gd, gl in groups:
    out.append('<section class="grp" id="g%s"><h2><span class="gid">%s</span> %s</h2><p class="gd">%s</p>' % (gid, gid, E(gt), E(gd)))
    out.append('<div class="items">' + ''.join(item_html(i) for i in gl) + '</div>')
    out.append('</section>')
out.append('<footer class="foot"><p>Not on this page: the component map\'s 25 proposed component options (button width full, chip kind suggestion, panel kind ink and the rest, COMPONENT_MAP 2.3). They are options of parts, not theme values, and need their own list.</p></footer>')
out.append('</div>')
open(OUT, 'w', encoding='utf-8').write(''.join(out))
print('items', n_all, 'ask', n_ask, 'approve', n_ok, 'notok', [i['id'] for i in not_ok], 'ref', n_ref)
for gid, gt, gd, gl in groups: print(gid, len(gl))
# every check with its value, for the report
for i in allit:
    for ch in i['checks']:
        if ch[2] and ch[1] < ch[2]: print('BELOW', i['id'], ch[0], round(ch[1], 2), ch[2])
