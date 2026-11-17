# Builds component-options.html: the P3 component-options approval page, the companion of the approved
# theme page (design_review/theme_proposals.html). Its look is that page's (same tokens, fonts, cards, pills);
# the mock-ups add their own --m-* tokens: Premium light in light, Premium dark (call 10, B16) in dark.
# Read from HEAD a8351ed (git archive): COMPONENT_MAP 2.3, BLOCKS_MAP, SCREENS_MAP, DESIGN_REVIEW, the merge
# plan section 5, core/theme.js; Unity's Framework/Runtime/UI (read only); W's js/32_design.js and css/ds.css.
# Contrast: WCAG relative luminance, see-through colours composed in linear light (as the theme page does).
# Usage: python make_options_page.py <out.html>
import html, sys

OUT = sys.argv[1] if len(sys.argv) > 1 else 'component-options.html'
E = html.escape

# ---------- contrast (the theme page's method) ----------
def rgba(v):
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
def worst(fg, glass):
    return min(contrast(fg, glass, '#FFFFFF'), contrast(fg, glass, '#000000'))
def fmt(r):
    return '%.1f:1' % r if r < 10 else '%.0f:1' % r

# Premium light / dark, as approved (theme page A1-A4, B16 changed)
L = dict(ink='#14110D', ink2='#3D362D', ink3='#4F473C', surface='#FFFFFF', surface2='#F4F0E8', sheet='#F8F6F2', accent='#1E3A8A', onacc='#FFFFFF',
         tonal='#E9E3D8', correct='#17541B', wrong='#8E1B12', hair='#D9D2C6', tag='#FFFFFF@0.94')
D = dict(ink='#F6F1E8', ink2='#D9D1C3', ink3='#C2B9A8', surface='#26231F', surface2='#302D28', sheet='#1C1A17', accent='#F2B544', onacc='#1A1206',
         tonal='#3A3631', correct='#8FD19E', wrong='#F2A38F', hair='#3C3A37', tag='#1C1A17@0.96')
HERO_GLASS, ON_SCRIM = '#0A0806@0.92', '#FFFFFF'

def m(label, r, bar):
    ok = r >= bar
    return '%s <span class="num cr">%s</span> <span class="pf %s">%s %g:1</span>' % (E(label), fmt(r), 'pf-ok' if ok else 'pf-bad', 'passes' if ok else 'below', bar)

# ---------- icons (24 grid, line) ----------
def ic(name, s=20, w=2):
    P = {
        'play': '<path d="M8 5.5v13l10.5-6.5z" fill="currentColor" stroke="none"/>',
        'x': '<path d="M6.5 6.5l11 11M17.5 6.5l-11 11"/>',
        'chev': '<path d="M9.5 6l6 6-6 6"/>',
        'back': '<path d="M14.5 6l-6 6 6 6"/>',
        'check': '<path d="M5 12.5l4.5 4.5L19 7.5"/>',
        'more': '<circle cx="6" cy="12" r="1.3" fill="currentColor"/><circle cx="12" cy="12" r="1.3" fill="currentColor"/><circle cx="18" cy="12" r="1.3" fill="currentColor"/>',
        'pin': '<path d="M12 21s-6.5-6.2-6.5-11a6.5 6.5 0 0 1 13 0c0 4.8-6.5 11-6.5 11z"/><circle cx="12" cy="10" r="2.3"/>',
        'info': '<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7.5v.5"/>',
        'ask': '<path d="M5 18.5V7a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v7a2 2 0 0 1-2 2H8.5z"/>',
        'add': '<path d="M12 5v14M5 12h14"/>',
        'book': '<path d="M5 5.5h5.5a2 2 0 0 1 2 2V19a2 2 0 0 0-2-2H5zM19 5.5h-5.5a2 2 0 0 0-2 2V19a2 2 0 0 1 2-2H19z"/>',
        'cloud': '<path d="M7 18h10a4 4 0 0 0 .5-8A5.5 5.5 0 0 0 7 9.5 4.3 4.3 0 0 0 7 18z"/>',
        'cube': '<path d="M12 3l8 4.5v9L12 21l-8-4.5v-9z"/><path d="M4 7.5l8 4.5 8-4.5M12 12v9"/>',
    }
    return ('<svg width="%d" height="%d" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="%s" stroke-linecap="round" '
            'stroke-linejoin="round" aria-hidden="true">%s</svg>') % (s, s, w, P[name])

PIC = "<div class='pic'%s></div>"
def pic(h=None, w=None, extra=''):
    st = []
    if h: st.append('height:%dpx' % h)
    if w: st.append('width:%dpx' % w)
    return "<div class='pic'%s>%s</div>" % ((" style='%s'" % ';'.join(st)) if st else '', extra)

def ring(pct, size=48, sw=4):
    r = (size - sw) / 2
    c = 2 * 3.14159 * r
    return ("<svg width='%d' height='%d' viewBox='0 0 %d %d' aria-hidden='true'><circle cx='%g' cy='%g' r='%g' fill='none' stroke='var(--m-hair)' stroke-width='%d'/>"
            "<circle cx='%g' cy='%g' r='%g' fill='none' stroke='var(--m-accent)' stroke-width='%d' stroke-linecap='round' stroke-dasharray='%.1f %.1f' "
            "transform='rotate(-90 %g %g)'/></svg>") % (size, size, size, size, size / 2, size / 2, r, sw, size / 2, size / 2, r, sw, c * pct, c, size / 2, size / 2)

def statusring(i, cur=False):
    dash = ['', "stroke-dasharray='7 3'", "stroke-dasharray='4.5 3'", "stroke-dasharray='2 3'", "stroke-dasharray='0.1 3.6'"][i]
    s = 30 if cur else 22
    return ("<svg width='%d' height='%d' viewBox='0 0 24 24' aria-hidden='true'><circle cx='12' cy='12' r='9' fill='none' stroke='var(--m-st%d)' stroke-width='%s' "
            "stroke-linecap='round' %s/></svg>") % (s, s, i, '3' if cur else '2.5', dash)

# ---------- items ----------
# choice: (label, mock html, default?, path, path class)  path class: nat / bld / imp
N, B_, I_ = 'nat', 'bld', 'imp'
items = []
def item(id_, name, comp, key, choices, uses, unity, why, rec, recnote=None, added=False, measured=None, note=None, dflt=None):
    items.append(dict(id=id_, name=name, comp=comp, key=key, choices=choices, uses=uses, unity=unity, why=why, rec=rec,
                      recnote=recnote, added=added, measured=measured or [], note=note, dflt=dflt))

# ===== Button =====
item('F1', 'A button that fills the row', 'Button', 'width: fit / full',
     [('Fit its words', "<div class='ph'><span class='mb main'>Read the story</span></div>", True, 'Native: Unity’s <code>.card-pill</code>', N),
      ('Full width', "<div class='ph st'><span class='mb main full'>Put it on the wall</span></div>", False, 'Native: <code>align-self: stretch</code>, as Unity’s <code>sticky_cta</code> already does', N)],
     'Blocks: Actions (Sticky), Place In AR, the block pages’ buttons. Screens: the first-launch pages, Coming soon’s Save (its sticky foot, issue I5), the tour’s stop banner (Continue).',
     'Has it, per block: <code>.card-actions--sticky_cta</code> stretches its buttons (About.uss). PROPOSED: the option on the new <code>ButtonView</code>.',
     'B’s sticky action and the pages’ buttons span the sheet; W’s button only fits its words.', 'approve')

item('F2', 'A button that turns into “Added ✓”', 'Button', 'state: done',
     [('Normal', "<div class='ph'><span class='mb main'>" + ic('add', 20) + "Add to my album</span></div>", True, 'Native', N),
      ('Done (the map’s draft: a green fill)', "<div class='ph'><span class='mb done-g'>" + ic('check', 20, 2.5) + "Added</span></div>", False, 'Native: a colour swap to <code>--ts-correct</code>, with white words in light (B’s <code>.st-morph.done</code>)', N),
      ('Done (recommended: Unity’s look)', "<div class='ph'><span class='mb tonal'><span class='acc'>" + ic('check', 20, 2.5) + "</span>Added</span></div>", False, 'Native: a class swap (Unity’s <code>card-collect--collected</code>); the words slide with a USS transition, Reduced: a 0.2 s fade', N)],
     'Blocks: Collect (Add to my album → Added, BLOCKS_MAP decision 6). The card’s done state (<code>.st-morph</code>). Feedback’s Thank you uses the toast or the done state.',
     'Has it, per block: Collect’s pill turns to the grouped-box ground with an accent ✓ and the done words (<code>card-collect__add-mark</code>, Play.uss). PROPOSED: the state on <code>ButtonView</code>.',
     'One press, one visible trace (round 23’s M2): the button itself says it worked.',
     'change', 'Keep the state, but draw it as Unity already does for Collect: the soft (tonal) ground, an accent ✓ and the done words. A green fill is a second strong fill beside the view’s one accent (call 7, M12), and green means “a right answer” elsewhere (F18, F25).',
     measured=[m('Done words on the tonal ground, light', contrast(L['ink'], L['tonal']), 7), m('Done words, dark (B16’s #3A3631)', contrast(D['ink'], D['tonal']), 7),
               m('The ✓ against the tonal ground, light', contrast(L['accent'], L['tonal']), 3), m('The ✓, dark', contrast(D['accent'], D['tonal']), 3)])

# ===== Icon button =====
OVER = "<div class='ph pic-bg'>%s</div>"
item('F3', 'Round buttons on top of a picture', 'Icon button', 'surface: glass / solid / hero',
     [('Glass', "<div class='ph'><span class='mi glass'>" + ic('x') + "</span><span class='mi glass'>" + ic('more') + "</span></div>", True, 'Native: the dense tint <code>--ts-chrome-glass</code>; the blurred camera later (Build)', N),
      ('Solid', "<div class='ph'><span class='mi solid'>" + ic('x') + "</span><span class='mi solid'>" + ic('more') + "</span></div>", False, 'Native', N),
      ('Over a picture (new)', OVER % ("<span class='mi om'>" + ic('x') + "</span><span class='mi om'>" + ic('more') + "</span>"), False, 'Native: Unity’s <code>poi-card--bars-on-hero</code> rule (<code>--ts-chrome-glass-hero</code>, <code>--ts-on-scrim</code>)', N)],
     'Card chrome over the hero (close, settings, menu), the picture viewer’s top buttons, Header’s buttons on the picture. Screens: the card at half and full while the hero shows.',
     'Has it: <code>.poi-card__mark-disc</code> on a dark glass disc with a light rim over the hero (PoiCard.uss), switched by the host. PROPOSED: the surface on the new <code>IconButtonView</code>.',
     'With no backdrop blur in UI Toolkit, a white mark keeps its contrast over a white sky only on a dark disc (Unity measured it).',
     'change', 'Approve the surface, but name it <code>over-media</code>, the same name as the tag’s (F20) and the button’s and chip’s (F29): one rule for anything sitting on a picture, chosen by the host when the part is on a picture, not by the author.',
     measured=[m('White mark on the dark disc (worst of a white / black pixel)', worst(ON_SCRIM, HERO_GLASS), 4.5)])

item('F4', 'The one accent round button (Play)', 'Icon button', 'kind: plain / main',
     [('Plain', "<div class='ph'><span class='mi solid'>" + ic('back') + "</span><span class='mi solid'>" + ic('chev') + "</span></div>", True, 'Native', N),
      ('Main (accent disc)', "<div class='ph'><span class='mi main l'>" + ic('play', 24) + "</span></div>", False, 'Native: Unity’s <code>card-audio__play</code> (accent ground, <code>--ts-on-accent</code> glyph)', N)],
     'Blocks: Audio Guide (Play, large), Video (Play). Screens: the dock’s Play, Ask about the view’s mic (its blue gradient goes).',
     'Has it, per block: <code>.card-audio__play</code> (Guides.uss). PROPOSED: the kind on <code>IconButtonView</code>.',
     'The Play is the one focal control of its view, so it takes the one accent fill.', 'approve')

# ===== Chip =====
item('F5', 'Chips you tap to ask or act (not to filter)', 'Chip', 'kind: filter / suggestion',
     [('Filter (W’s)', "<div class='ph'><span class='mc on'>" + ic('check', 16, 2.5) + "Family</span><span class='mc'>History</span><span class='mc'>Art</span></div>", True, 'Native: a <code>Toggle</code> (Unity’s <code>facet-chip</code>)', N),
      ('Suggestion', "<div class='ph'><span class='mc sug'>Who built it?</span><span class='mc sug'>Tell me more</span></div>", False, 'Native: a <code>Button</code> (Unity’s <code>card-audio__chip</code>)', N)],
     'Blocks: Video’s and Audio Guide’s chapters, Up next. Screens: the dock’s question chips, Ask about the view, Tell me more, the tour end’s questions, the beats’ answers, the agent’s chips; filters: See it as, page chips, Contents’ filter chips.',
     'Has it: <code>facet-chip</code> (a Toggle, Search) and <code>card-audio__chip</code> (a Button). PROPOSED: one <code>ChipView</code> with the kind.',
     'W has only filter chips; B’s questions and answers act on a tap and have no selected state (COMPONENT_MAP decision 2).', 'approve')

item('F6', 'A chip that shows its value (speed 1.25×)', 'Chip', 'value',
     [('Words only', "<div class='ph'><span class='mc sug'>Captions</span></div>", True, 'Native', N),
      ('With its value', "<div class='ph'><span class='mc sug'>Speed <b>1.25×</b></span></div>", False, 'Native: Unity’s <code>SpeedChip</code> text from <code>AudioSpeedRule.Label</code>', N)],
     'Blocks: Audio Guide’s speed (round 23’s H3). Screens: the dock’s speed chip.',
     'Has it, per block: <code>AudioGuideBlockView.SpeedChip</code>, stepping <code>AudioSpeedRule</code>’s presets (call 12). PROPOSED: <code>value</code> on <code>ChipView</code>.',
     'A tap steps the value, so the chip must say where it stands.', 'approve')

item('F7', 'A row of chips that wraps instead of scrolling', 'Chip row', 'layout: scroll / wrap',
     [('Scroll, with an edge fade (W’s)', "<div class='ph'><div class='crow-s'><span class='mc on'>Story</span><span class='mc'>Media</span><span class='mc'>Listen</span><span class='mc'>Play</span><span class='mc'>Visit</span></div></div>", True, 'Native: Unity’s <code>NavStrip</code> + <code>FadePainter</code> edge (both exist)', N),
      ('Wrap onto a second line', "<div class='ph'><div class='crow-w'><span class='mc sug'>Who built it?</span><span class='mc sug'>Why tiles?</span><span class='mc sug'>What fell in 1755?</span></div></div>", False, 'Native: <code>flex-wrap: wrap</code> (Unity’s <code>.facet-chips</code>)', N)],
     'Scroll: See it as, page chips, Ask about the view, W’s lens row. Wrap: the dock’s and the beats’ question chips (two or three, never squeezed: issue I3).',
     'Has both: <code>NavStrip</code> scrolls, <code>.facet-chips</code> wraps (SearchUI.uss). PROPOSED: the option on the chip row.',
     'Two or three questions read better whole than half hidden behind a fade.', 'approve')

# ===== Slider =====
item('F8', 'A slider with words at its ends and the answer’s pin', 'Slider', 'marks',
     [('Plain', "<div class='ph st'><div class='sl'><div class='tr'><i class='fi' style='width:60%'></i><i class='th' style='left:60%'></i></div></div></div>", True, 'Native: Unity’s <code>AudioScrubber</code>', N),
      ('With marks', "<div class='ph st'><div class='sl'><div class='tr'><i class='fi' style='width:46%'></i><i class='pinm' style='left:62%'><em>1755</em></i><i class='th' style='left:46%'></i></div><div class='ends'><span>1500</span><span>1900</span></div></div></div>", False, 'Build: the end words and the pin as children of the track; negligible', B_)],
     'Screens: the beat “Guess the year” (the ends and the answer). Not Before and After: its handle stays the block’s own.',
     'PROPOSED: no Unity slider has marks; <code>AudioScrubber</code> lifted into <code>Components/</code> gains them.',
     'The guess needs a scale to read against, and the verdict needs the right year on it.', 'approve')

# ===== List and row =====
ROWS = "<div class='ph st rows'>%s</div>"
def row(lead, title, line=None, trail=None, cls=''):
    return "<div class='mr %s'>%s<div class='tt'><b>%s</b>%s</div>%s</div>" % (cls, lead, title, ('<small>%s</small>' % line) if line else '', trail or '')
TILE = "<span class='lt'>" + ic('book', 18) + "</span>"
CHEV = "<span class='trl'>" + ic('chev', 18) + "</span>"
item('F9', 'A picture at the start of a list row', 'List and row', 'leading: icon tile / dot / picture',
     [('Icon tile (W’s)', ROWS % row(TILE, 'Tours', 'Three walks along the wall', CHEV), True, 'Native', N),
      ('Dot', ROWS % row("<span class='ldot'></span>", 'Stories', '6 blocks', CHEV), False, 'Native', N),
      ('Picture', ROWS % row(pic(52, 52), 'Ribeira Palace', '1511–1755', CHEV), False, 'Native: an <code>Image</code> in the row; Unity’s result list rows grow from 56 to 72; one small texture a row (memory, guess)', N)],
     'Screens: Explore › Places (SCREENS_MAP 1.10, DESIGN_REVIEW S9), You’s saved places (guess). Blocks: Related’s “Next along” (guess).',
     'PROPOSED: <code>result-row</code> (ResultsListView, 56 high) has a name and a subtitle, no picture. Pictures exist on Related’s cards (<code>card-related__picture</code>).',
     'A place reads as a place by its picture, not by an icon (the design review’s best-of-both for Explore).', 'approve')

item('F10', 'Small words at the end of a row (“4 min”)', 'List and row', 'trailing: chevron / switch / badge / meta',
     [('Chevron (W’s)', ROWS % row(TILE, 'The palace before 1755', None, CHEV), True, 'Native', N),
      ('Meta words', ROWS % row(TILE, 'The palace before 1755', None, "<span class='trl'>4 min</span>"), False, 'Native: Unity’s <code>nav-contents__minutes</code>', N)],
     'Blocks: Contents (the minutes). Screens: the card’s Contents sheet.',
     'Has it: <code>.nav-contents__minutes</code> (Navigation.uss). PROPOSED: <code>meta</code> on the lifted <code>ListRowView</code>.',
     'Contents tells the visitor how long each part takes; W’s row has no slot for it.', 'approve')

TICK0 = "<span class='tick'></span>"
TICK1 = "<span class='tick on'>" + ic('check', 14, 3) + "</span>"
item('F11', 'A read tick on a row', 'List and row', 'tick',
     [('Off', ROWS % (row(TILE, 'The palace', None, "<span class='trl'>4 min</span>")), True, 'Native', N),
      ('At the start (Unity’s ring that fills)', ROWS % (row(TICK1, 'The palace', None, "<span class='trl'>4 min</span>") + row(TICK0, 'The earthquake', None, "<span class='trl'>3 min</span>")), False, 'Native: Unity’s <code>nav-contents__marker</code> + <code>__tick</code>', N),
      ('At the end (B’s Contents)', ROWS % (row(TILE, 'The palace', None, "<span class='trl'>4 min" + TICK1 + "</span>") + row(TILE, 'The earthquake', None, "<span class='trl'>3 min" + TICK0 + "</span>")), False, 'Native: the same element placed last', N)],
     'Blocks: Contents (Read ticks; round 23 kept “n of m read”). Screens: the Contents sheet, Things to try (done rows).',
     'Has it: Contents draws an empty ring at the row’s start that fills with the accent once read (<code>nav-contents__marker</code>, <code>--read</code>). PROPOSED: <code>tick</code> on <code>ListRowView</code>.',
     'Ticks show what is left; the shape changes (empty ring, filled ✓), so it never rests on colour alone.',
     'change', 'Approve the tick with a place: <strong>start</strong> (default, Unity’s ring that fills, and B’s Things to try) or <strong>end</strong> (B’s Contents). The map’s “trailing tick” would move Unity’s ring to the other side.',
     measured=[m('The ✓ on the accent, light', contrast(L['onacc'], L['accent']), 4.5), m('The ✓ on the accent, dark', contrast(D['onacc'], D['accent']), 4.5),
               m('The empty ring against the sheet, light (ink-3)', contrast(L['ink3'], L['sheet']), 3), m('The empty ring, dark', contrast(D['ink3'], D['sheet']), 3)])

item('F12', 'Rows set in under their section', 'List and row', 'indent',
     [('None', ROWS % (row("<span class='ldot'></span>", 'Stories') + row(TICK0, 'The palace')), True, 'Native', N),
      ('Indented', ROWS % (row("<span class='ldot'></span>", 'Stories') + row(TICK0, 'The palace', None, None, 'ind') + row(TICK0, 'The earthquake', None, None, 'ind')), False, 'Native: a left padding', N)],
     'Blocks: Contents › Sections first (its block rows). Screens: the Contents sheet.',
     'PROPOSED. Unity’s sections-first rows start at the list’s edge under a section header (Navigation.uss).',
     'With every block listed under its section, the indent tells a section row from a block row at a glance.', 'approve',
     note='With the tick at the start (F11), the ring already sets the rows apart; keep Off as the default.')

# ===== Panel =====
item('F13', 'The always-dark panel (Ink glass)', 'Panel', 'kind: glass / solid / photo / ink',
     [('Glass (W’s)', "<div class='ph'><div class='mp glass'><b>Azu</b><br>The palace stood here for 250 years.</div></div>", True, 'Native: the dense tint (<code>--ts-app-glass</code>); the blurred camera later (Build, about 0.3-0.6 ms a frame)', N),
      ('Solid (W’s)', "<div class='ph'><div class='mp solid'><b>Azu</b><br>The palace stood here for 250 years.</div></div>", False, 'Native', N),
      ('Ink (always dark)', "<div class='ph'><div class='mp ink'><b>Azu</b><br>The palace stood here for 250 years.</div></div>", False, 'Native: one fixed dark ground (<code>--ts-chrome-glass-hero</code>) and <code>--ts-on-scrim</code>', N)],
     'Screens: the Guide Dock’s Ink style (COMPONENT_MAP decision 3), and every panel that follows the dock’s style (beat cards, the tour end).',
     'PROPOSED. Unity has no guide UI yet (the dock is new in <code>UI/Screen/Guide/</code>); its panels are <code>card-menu__panel</code> and <code>.search-panel</code>.',
     'B’s Ink glass is a taste-dependent look W has no part for; it stays an option (call 7 keeps what W lacks).', 'approve')

item('F14', 'A slow coloured light on dark panels (Aurora)', 'Panel', 'light: none / aurora',
     [('None', "<div class='ph dk'><div class='mp ink'>Ask me about the tiles.</div></div>", True, 'Native', N),
      ('Aurora (dark mode only)', "<div class='ph dk'><div class='mp aur'>Ask me about the tiles.</div></div>", False, 'Build: a shader on the panel’s background image (like <code>SectionGlass</code>); cheap (guess). Calm and Reduced: the light stands still', B_)],
     'Screens: the dark panels: the dock (Ink, and Glass in dark), the beat cards, the tour end.',
     'PROPOSED. Its two light tokens were approved with caps on the theme page (B27 at 20 %, B28 at 9 %).',
     'The one “living light” B has and W lacks; off in light mode, where it would only tint.', 'approve',
     note='Approve with the theme gate’s caps, so secondary text keeps 7:1 where the lights peak.')

item('F15', 'A panel that points at the word or part it explains', 'Panel', 'anchor',
     [('Free (placed by its screen)', "<div class='ph st'><div class='mp solid'>Azulejo: a painted, glazed tile.</div></div>", True, 'Native', N),
      ('Anchored to a part', "<div class='ph st'><p class='para'>The walls were lined with <u>azulejos</u> from Seville.</p><div class='mp solid anc'>Azulejo: a painted, glazed tile.</div></div>", False, 'Native: absolute position from the part’s <code>worldBound</code>, as Unity’s <code>CardMenuOverlay</code> anchors its lists', N)],
     'Blocks: Hotspot Image’s note (BLOCKS_MAP). Screens: the term popup (Words: popup), the ✦ menu, the guide’s small popups (<code>.gpop</code>).',
     'Has the mechanism: <code>CardMenuOverlay</code> opens an anchored list or a popover with a clear scrim. Unity’s glossary opens under the paragraph instead (<code>CardTextView.ToggleTerm</code>), which is B’s “under” choice. PROPOSED: <code>anchor</code> on <code>PanelView</code>.',
     'A popup that points at its word keeps the reader’s place.', 'approve')

# ===== Toast and banner =====
item('F16', 'A banner with two buttons (Continue, Start again)', 'Banner', 'actions: 1 / 2',
     [('One action (W’s)', "<div class='ph st'><div class='mbn'><span class='bi'>" + ic('cloud', 20) + "</span><span class='bt'>You are offline. Pictures will load later.</span><span class='act'>Retry</span></div></div>", True, 'Build: the new <code>ToastView</code> layer; small', B_),
      ('Two actions', "<div class='ph st'><div class='mbn'><span class='bt'>Tour paused at stop 3 of 7.</span><span class='act'>Start again</span><span class='act'>Continue</span></div></div>", False, 'Build: the same view, a second text button', B_)],
     'Screens: the tour’s stop question (COMPONENT_MAP decision 8: a banner, the tour waiting under it), the offline banner, the card states’ banner.',
     'PROPOSED: Unity has no toast or banner (a new <code>Components/ToastView</code> on its own layer).',
     'Stopping a tour has two honest answers; a third quiet button was dropped (the banner times out or is swiped away).', 'approve')

def screen(toast_top):
    t = "<span class='mt'>" + ic('info', 16) + "Tip: tap a tile to hear its story</span>"
    return ("<div class='ph st'><div class='scr'>%s<div class='scr-bar'></div></div></div>") % (
        ("<div class='scr-t top'>%s</div>" if toast_top else "<div class='scr-t bot'>%s</div>") % t)
item('F17', 'Where short messages appear (top or bottom)', 'Toast', 'place: bottom / top',
     [('Bottom, above the bar', screen(False), True, 'Build: the toast layer; negligible', B_),
      ('Top', screen(True), False, 'Build: the same layer, its other edge', B_)],
     'Screens: the tips toast (B shows it at the top), the stop toast, the card’s done toast, Feedback’s Thank you, W’s “coming later” toast on On tap (P4).',
     'PROPOSED (no toast in Unity).',
     'When the dock or the sheet holds the bottom, a toast there would cover it.', 'approve',
     note='The default is a guess: bottom (W’s), with top for screens whose bottom is taken by the dock.')

# ===== Badge and tag =====
item('F18', 'A green “right answer” badge', 'Badge', 'tone: accent / soft / correct',
     [('Accent (W’s)', "<div class='ph'><span class='bd acc'>Verified</span><span class='bd acc'>3</span></div>", True, 'Native: Unity’s <code>card-sources__chip--verified</code>', N),
      ('Soft (W’s)', "<div class='ph'><span class='bd soft'>Draft</span><span class='bd soft'>New</span></div>", False, 'Native: Unity’s <code>card-sources__chip--draft</code>', N),
      ('Correct', "<div class='ph'><span class='bd cor'>" + ic('check', 14, 3) + "Right</span><span class='bd cor'>" + ic('check', 14, 3) + "3 of 3</span></div>", False, 'Native: <code>--ts-correct</code> exists in both modes; drawn as a ring and a ✓ so no new on-colour token is needed', N)],
     'Blocks: Knowledge Check’s score. Screens: the tour end’s ✓ (<code>.te-ok</code>), the beats’ verdict.',
     'Has the tones it needs: Sources draws Verified with the accent and Draft soft (Meta.uss); <code>--ts-correct</code> / <code>--ts-wrong</code> exist. PROPOSED: <code>correct</code> on the new <code>BadgeView</code>.',
     'A right answer is told by a ✓ and the correct colour, the same as the Choice’s marks (F25).',
     'change', 'Approve <code>correct</code> for answers only (the quiz, the beats, the tour end’s ✓). The map also gives it to Sources’ “Verified”; Unity draws Verified with the accent badge, and that stays.',
     measured=[m('Correct words and ring on a card, light', contrast(L['correct'], L['surface']), 4.5), m('On a grouped box, light', contrast(L['correct'], L['surface2']), 4.5),
               m('Correct words on a card, dark', contrast(D['correct'], D['surface']), 4.5), m('On a grouped box, dark', contrast(D['correct'], D['surface2']), 4.5)])

item('F19', 'An amber “draft” badge', 'Badge', 'tone: status',
     [('Status (B’s amber, the map’s proposal)', "<div class='ph'><span class='bd sta'>Draft</span></div>", False, 'Native, but a colour outside the theme (B’s <code>#6B5313</code>)', N),
      ('Soft (W’s, Unity’s Draft today)', "<div class='ph'><span class='bd soft'>Draft</span></div>", True, 'Native: <code>card-sources__chip--draft</code>', N)],
     'Blocks: Sources › With confidence (Draft).',
     'Has it as the soft badge: <code>.card-sources__chip--draft</code> is the grouped-box ground with ink words (Meta.uss). B’s two status colours (<code>#1F4A2A</code>, <code>#6B5313</code>) were already dropped by the map.',
     'Draft is a quiet state; W’s soft badge already says it, and Unity already draws it that way.',
     'drop', 'Drop the extra tone. Draft is W’s <code>soft</code> badge, which Unity already uses. A status tone would need two new colours per mode for one block.')

TAGPIC = "<div class='ph pic-bg tagph'>%s</div>"
item('F20', 'Small labels on a picture (“3D”, “2:10”, “Then / Now”)', 'Tag', 'surface: over-media',
     [('Plate (W’s <code>--ts-tag</code>, follows the mode)', TAGPIC % "<span class='tag pl tl'>Then</span><span class='tag pl tr'>Now</span><span class='tag pl br'>2:10</span>", True, 'Native: Unity’s labels today (<code>--ts-surface</code> + <code>--ts-ink</code>) take <code>--ts-tag</code>', N),
      ('Dark glass (fixed, the map’s proposal)', TAGPIC % "<span class='tag dg tl'>Then</span><span class='tag dg tr'>Now</span><span class='tag dg br'>2:10</span>", False, 'Native: <code>--ts-chrome-glass-hero</code> + <code>--ts-on-scrim</code>', N)],
     'Blocks: Header’s tags (“3D”, “loop”, Then / Now), Before and After’s labels, Video’s length, 3D Model’s rotate badge, 360’s hint. Screens: Coming soon’s badge on the photo (SCREENS_MAP 1.13).',
     'Has it, five times: <code>card-hero__label</code>, <code>card-before-after__label</code>, <code>card-video__length</code>, <code>ts-el-video__badge</code> all draw a small plate in <code>--ts-surface</code> with <code>--ts-ink</code> words. PROPOSED: one <code>over-media</code> surface on <code>BadgeView</code>.',
     'One rule replaces B’s seven dark labels at 55-78 % black, which fade on dark pictures.',
     'change', 'Approve one surface rule, with two choices: the <strong>plate</strong> as default (W’s approved <code>--ts-tag</code>, B20; it is what Unity draws today, and it follows the mode) and the <strong>dark glass</strong> for tags that sit on the hero’s shade. The map proposed the dark glass alone, which would repaint Unity’s five existing labels. The reach test’s fixed list then names only the dark-glass choice.',
     measured=[m('Plate, light: ink words (worst pixel)', worst(L['ink'], L['tag']), 4.5), m('Plate, dark: ink words (worst pixel)', worst(D['ink'], D['tag']), 4.5),
               m('Dark glass: white words (worst pixel)', worst(ON_SCRIM, HERO_GLASS), 4.5)])

# ===== Progress =====
item('F21', 'Progress as dots', 'Progress', 'form: dots',
     [('Bar (W’s)', "<div class='ph st'><div class='pb'><i style='width:40%'></i></div></div>", True, 'Native', N),
      ('Dots', "<div class='ph'><div class='dots'><i></i><i class='on'></i><i></i><i></i></div></div>", False, 'Native: Unity’s <code>card-gallery__dot</code> (<code>--ts-dot-size</code> 8)', N)],
     'Blocks: Gallery (P5’s Gallery component). Screens: the first-launch pages, the picture viewer.',
     'Has it, per block: <code>card-gallery__dot</code> / <code>--current</code> (Media.uss). PROPOSED: the form on the new <code>ProgressView</code>.',
     'A few pages read as dots; the current dot is longer as well as accent, so it is not colour alone.', 'approve', dflt='the bar (one option, form: bar / dots / segments / ring / countdown / count)')

item('F22', 'Progress as segments', 'Progress', 'form: segments',
     [('Segments', "<div class='ph st'><div class='segs'><i class='on'></i><i class='on'></i><i class='cur'></i><i></i><i></i></div><div class='segl'>Chapter 3 of 5</div></div>", False, 'Native: Unity’s <code>card-story__segment</code> and the progress map’s segments', N)],
     'Blocks: Story’s chapters (<code>.chapbar</code>). Screens: the tour’s steps (<code>.gseg</code>), the dock’s seek in one panel style.',
     'Has it, twice: <code>card-story__segment</code> / <code>--read</code> (Stories.uss) and <code>nav-progress__segment</code> (ProgressMapNavView). PROPOSED: the form on <code>ProgressView</code>.',
     'Chapters and stops are counted things; segments show how many and which one.', 'approve', dflt='the bar (one option, form: bar / dots / segments / ring / countdown / count)')

item('F23', 'Progress as a ring', 'Progress', 'form: ring',
     [('Ring', "<div class='ph'><span class='ringwrap'>" + ring(0.6, 52, 4) + "<span class='mi s main ringc'>✦</span></span><span class='segl'>Tour: 4 of 7</span></div>", False, 'Build: a <code>Painter2D</code> arc in <code>generateVisualContent</code>; negligible', B_),
      ('Not for Status / Compare: Unity’s condition rings', "<div class='ph'>" + statusring(0) + statusring(2) + statusring(4) + "<span class='segl'>the marker’s ring</span></div>", False, 'Native: Unity’s ring pictures (<code>Rings/*.png</code>, <code>CardStatusRule</code>)', N)],
     'Screens: the ✦ guide button’s tour ring, the dock’s ring (<code>.gd-ring</code>, <code>.gb-ring</code>). BLOCKS_MAP also names Status and Compare Points.',
     'PROPOSED as a progress form. Unity’s Status and Compare “rings” are something else: each point’s marker ring (its line style: solid, dashes, dots) in the marker’s colour, drawn by the status block’s painter so they always match the wall (StatusBlockView, ComparePointsBlockView).',
     'The tour’s ring around ✦ shows how far the tour has gone without taking any room.',
     'change', 'Approve the ring for progress (the tour, the dock). Keep it off Status and Compare: there Unity draws the marker’s condition ring, a category, not a percentage, and that must match the wall. See F30 and the open question in the summary.', dflt='the bar (one option, form: bar / dots / segments / ring / countdown / count)')

item('F24', 'A bar that empties (a countdown)', 'Progress', 'form: countdown',
     [('Countdown', "<div class='ph st'><div class='cdw'><span>Answer before the bar runs out</span><b>3 s</b></div><div class='pb cd'><i style='width:40%'></i></div></div>", False, 'Build: a C# tween of the width (USS has no keyframes); negligible', B_)],
     'Screens: the beats’ timer (<code>.bt-bar</code>) and the game layer’s (<code>.ga-bar</code>, merged into one).',
     'PROPOSED (the guide is new in Unity).',
     'A game beat gives a few seconds to answer; the bar shows how many are left.', 'approve',
     note='Under Reduce Motion it still tells the time: the seconds as words beside a bar that steps (guess). It never ends a turn the visitor cannot see coming.', dflt='the bar (one option, form: bar / dots / segments / ring / countdown / count)')

# ===== Choice =====
CH = "<div class='ph st'>%s</div>"
def opt(t, cls='', mark=''):
    return "<div class='opt %s'><span>%s</span>%s</div>" % (cls, t, mark)
OK = "<span class='mk ok'>" + ic('check', 20, 2.8) + "</span>"
NO = "<span class='mk no'>" + ic('x', 18, 2.8) + "</span>"
SEL = "<span class='mk sel'>" + ic('check', 14, 3) + "</span>"
item('F25', 'Answers that show right and wrong, pictures as answers, and poll results', 'Choice', 'result marks · picture · result fill (one item)',
     [('a. Selected (W’s option card)', CH % (opt('King Manuel I', 'sel', SEL) + opt('King João V')), True, 'Native', N),
      ('a. Result marks ✓ / ✗ and the line', CH % (opt('King João V', 'no', NO) + opt('King Manuel I', 'ok', OK) + "<p class='expl'>Not quite: it was Manuel I, in 1511.</p>"), False, 'Native: Unity’s <code>card-quiz__choice--correct / --wrong</code>, <code>__mark--tick / --cross</code>, <code>__explanation</code>', N),
      ('b. Picture answers', CH % ("<div class='popts'><div class='popt sel'>" + pic(54) + "<span>1700</span></div><div class='popt'>" + pic(54) + "<span>1800</span></div></div>"), False, 'Native: Unity’s <code>image_choice</code> variant', N),
      ('c. Result fill and percent', CH % ("<div class='opt fill' style='--p:64%'><i></i><span>Rebuild it</span><b>64%</b>" + "<span class='mk acc'>" + ic('check', 16, 3) + "</span></div><div class='opt fill' style='--p:36%'><i></i><span>Leave the ruin</span><b>36%</b></div>"), False, 'Native: Unity’s <code>card-poll__fill</code> (<code>--ts-result-fill</code>), <code>__percent</code>, <code>__mark</code>', N)],
     'Blocks: Knowledge Check (round 23’s H4), Poll (M2), Dialogue’s replies and Feedback’s thumbs (selected only). Screens: the beats’ quiz, Who’s exploring (W’s audience option cards).',
     'Has all three, per block: the quiz’s correct / wrong borders, ✓ / ✗ marks and explanation (Play.uss); the poll’s fill, percent and chosen tick. PROPOSED: one <code>ChoiceView</code> that carries them.',
     'An answer is told by a mark and a line, never by colour alone (H4).', 'approve',
     note='Approve a, b and c together, or answer them separately as F25a, F25b, F25c.',
     measured=[m('The correct ring against a card, light (non-text)', contrast(L['correct'], L['surface']), 3), m('The wrong ring, light', contrast(L['wrong'], L['surface']), 3),
               m('The correct ring, dark', contrast(D['correct'], D['surface']), 3), m('The wrong ring, dark', contrast(D['wrong'], D['surface']), 3)])

# ===== Added =====
item('F26', 'How the answers are laid out', 'Choice', 'layout: list / grid / true-false',
     [('List', CH % (opt('King Manuel I') + opt('King João V') + opt('King Sebastião')), True, 'Native: Unity’s <code>multiple_choice</code>', N),
      ('Grid (two per row)', CH % "<div class='popts'><div class='opt'>1511</div><div class='opt'>1640</div><div class='opt'>1755</div><div class='opt'>1807</div></div>", False, 'Native: Unity’s <code>image_choice</code> (<code>flex-basis: 45%</code>)', N),
      ('True / false', CH % "<div class='popts'><div class='opt tf'>True</div><div class='opt tf'>False</div></div>", False, 'Native: Unity’s <code>true_false_swipe</code> (pill answers); the swipe follows the finger, Reduced: buttons only (guess)', N)],
     'Blocks: Knowledge Check’s question types (multiple_choice / image_choice / true_false_swipe). Screens: the beats’ quiz.',
     'Has it: <code>card-quiz--multiple_choice / --image_choice / --true_false_swipe</code> (Play.uss). PROPOSED: <code>layout</code> on <code>ChoiceView</code>.',
     'COMPONENT_MAP’s Choice row lists this layout as proposed, but §2.3’s count of 25 leaves it out; BLOCKS_MAP’s Knowledge Check needs it.', 'approve', added=True)

DIMPH = "<div class='ph dimph' style='background:%s'>%s</div>"
item('F27', 'Pictures dimmed a little in dark mode', 'Theme token', '--ts-picture-dim',
     [('Light: 0 (no dim)', DIMPH % ('#F8F6F2', pic(64, 96)), True, 'Native', N),
      ('Dark: full brightness', DIMPH % ('#1C1A17', pic(64, 96)), False, 'Native', N),
      ('Dark: 8 % black over each picture', DIMPH % ('#1C1A17', pic(64, 96, "<i class='dim8'></i>")), True, 'Native: the same tint on the image (<code>-unity-background-image-tint-color</code>) or a child plate; negligible', N)],
     'Blocks: every block picture in dark mode: Gallery, Story, media frames, Timeline’s and Related’s tiles (round 23’s M10). The hero keeps its own shade (guess: not dimmed twice).',
     'PROPOSED: a new theme token (0 in light, black at 8 % in dark).',
     'BLOCKS_MAP decision 8: one token, so no gallery glares beside a dimmed one; the theme gate did not list it.', 'approve', added=True)

item('F28', 'Progress as words (“2 of 4”)', 'Progress', 'form: count',
     [('Count', "<div class='ph'><span class='cnt'>2 of 4</span><span class='cnt'>Question 1 of 3</span></div>", False, 'Native: a <code>Label</code> (Unity’s <code>card-quiz__counter</code>, Collect’s “3 of 12 collected”)', N),
      ('Dots and count together', "<div class='ph'><div class='dots'><i></i><i class='on'></i><i></i><i></i></div><span class='cnt'>2 of 4</span></div>", False, 'Native', N)],
     'Blocks: Gallery’s counter (“dots / count”), Knowledge Check’s “1 of 3”, Collect’s “3 of 12”, Contents’ “n of m read”. Screens: the picture viewer’s counter.',
     'Has it, per block: <code>card-quiz__counter</code> (Play.uss), Collect’s progress line. PROPOSED: the form on <code>ProgressView</code>.',
     'BLOCKS_MAP names “Progress (“1 of 3”)” and “dots / count” in four blocks; §2.3 has no words form. It is also what a screen reader says for the dots.', 'approve', added=True, dflt='the bar (one option, form: bar / dots / segments / ring / countdown / count)')

item('F29', 'Buttons and chips on top of a picture', 'Button, Chip', 'surface: over-media',
     [('Dark glass (W’s glass button over the photo)', OVER % "<span class='mb l og'>Start the guide · 3 min</span>", True, 'Native: <code>--ts-chrome-glass-hero</code> + <code>--ts-on-scrim</code> + <code>--ts-chrome-line-hero</code> (the dense tint; no blur in UI Toolkit)', N),
      ('Outline over the shade (Unity’s hero today)', OVER % "<span class='mb l ol'>Start the guide · 3 min</span>", False, 'Native: Unity’s <code>card-hero__primary</code> (an <code>--ts-on-scrim</code> outline on <code>--ts-hero-glow</code>, a text halo)', N),
      ('A chip on the picture (Audio Guide’s hero chip)', OVER % ("<span class='mc om'>" + ic('play', 14) + "Listen · 2 min</span>"), False, 'Native: the same surface as the first choice', N)],
     'Blocks: Header’s Start / Continue (glass L over the hero, DESIGN_REVIEW S5), Audio Guide’s hero chip (BLOCKS_MAP decision 10: “the glass style, not the accent”).',
     'Has it, its own way: <code>.card-hero__primary .card-action</code> (Media.uss). On the plain plate (no picture) the focal action keeps the accent fill, a fixed rule Unity has. PROPOSED: <code>over-media</code> on <code>ButtonView</code> and <code>ChipView</code>.',
     'F3 and F20 give the icon button and the tag a surface for pictures; the hero’s button and the hero chip need the same rule.', 'approve', added=True,
     measured=[m('White words on the dark glass (worst pixel)', worst(ON_SCRIM, HERO_GLASS), 4.5)])

SCALE_U = "<div class='ph'><div class='scale'>" + ''.join("<span class='stp%s'>%s</span>" % (' cur' if i == 3 else '', statusring(i, i == 3)) for i in range(5)) + "</div><span class='segl'><b>Ruin</b></span></div>"
SCALE_B = "<div class='ph'><div class='wscale'><span>Intact</span><span>Altered</span><span>Damaged</span><span class='on'>Ruin</span><span>Lost</span></div></div>"
item('F30', 'The five-step condition scale', 'Status block (not a component)', 'look: scale',
     [('Unity’s scale: the markers’ rings, this point’s marked', SCALE_U, True, 'Native: Unity’s <code>card-status__scale</code> / <code>__step--current</code> with the ring pictures', N),
      ('B’s word scale', SCALE_B, False, 'Native: five labels, one marked', N)],
     'Blocks: Status (BLOCKS_MAP decision 4: the scale is the default), Compare Points (the same scale, a caption from <code>axis</code>).',
     'Has it: StatusBlockView’s scale draws every Outline Types row as a small ring in order of damage, this point’s row marked; the colours are <code>--ts-status-0…4</code> only when the wall draws no ring.',
     'BLOCKS_MAP guesses this scale is a component (“a segmented-looking scale … Badge row, guess”); Unity already draws it inside the Status block, from the wall’s own markers.',
     'change', 'Not a new component option. Build it as the Status block’s own part, on Unity’s scale (it reads the wall’s marker rings, so card and wall can never disagree), with the step’s name in words beside it. B’s word scale can stay a block look if you want it.', added=True)

# ---------- groups ----------
groups = [
    ('btn', 'Buttons', ['F1', 'F2']),
    ('ibtn', 'Round icon buttons', ['F3', 'F4']),
    ('chip', 'Chips and chip rows', ['F5', 'F6', 'F7']),
    ('sld', 'Slider', ['F8']),
    ('row', 'List rows', ['F9', 'F10', 'F11', 'F12']),
    ('pnl', 'Panels', ['F13', 'F14', 'F15']),
    ('tst', 'Banners and toasts', ['F16', 'F17']),
    ('bdg', 'Badges and tags', ['F18', 'F19', 'F20']),
    ('prg', 'Progress', ['F21', 'F22', 'F23', 'F24']),
    ('chc', 'Choices', ['F25']),
    ('add', 'Added: what BLOCKS_MAP’s decisions need and §2.3 lacks', ['F26', 'F27', 'F28', 'F29', 'F30']),
]
GDESC = {
    'add': 'Not in COMPONENT_MAP §2.3’s 25. Each one is named by a BLOCKS_MAP decision or kind row. Marked “Added”.',
    'chc': '§2.3 counts the Choice’s result marks, picture answers and result fill as one option (the quiz’s needs). They are shown as F25a-c so you can answer them apart.',
}
BYID = {i['id']: i for i in items}
SHORT = {
    'F2': 'keep the state, but draw it as Unity’s Collect does (tonal ground, accent ✓, the done words), not with a green fill beside the view’s one accent',
    'F3': 'approve, but call the surface <code>over-media</code>, the same name as the tag’s and the button’s, chosen by the host whenever the part is on a picture',
    'F11': 'give the tick a place: at the start (default: Unity’s ring that fills, B’s Things to try) or at the end (B’s Contents); “trailing” alone moves Unity’s ring',
    'F18': '<code>correct</code> for answers only; Sources’ “Verified” keeps Unity’s accent badge',
    'F19': 'Draft is W’s soft badge, which Unity already draws; a status tone adds two colours per mode for one block',
    'F20': 'default to the plate (W’s approved <code>--ts-tag</code>, what Unity draws today, follows the mode); the fixed dark glass becomes the choice for the hero’s shade',
    'F23': 'approve the ring for progress only; Status and Compare keep Unity’s marker condition ring, which is a category, not a percentage',
    'F30': 'not a component option: the Status block draws Unity’s scale from the wall’s marker rings',
}
REC = {'approve': ('Approve', 'r-ok'), 'change': ('Change', 'r-warn'), 'drop': ('Drop', 'r-bad')}

# ---------- CSS ----------
CSS = r'''
:root{
  --bg:#F6F5F2;--card:#FFFFFF;--fg:#1B1A18;--muted:#5D5A54;--line:#D8D4CC;--soft:#ECE9E3;--link:#1E4E8C;
  --ok:#1D6331;--ok-bg:#E2F0E5;--warn:#7E4A00;--warn-bg:#FAEBD2;--bad:#9C2318;--bad-bg:#F7DFDB;--ref:#454B58;--ref-bg:#E4E7ED;
  --code:#EDEAE4;--add:#5A3E8C;--add-bg:#ECE6F6;
  --m-sheet:#F8F6F2;--m-surface:#FFFFFF;--m-surface2:#F4F0E8;--m-ink:#14110D;--m-ink2:#3D362D;--m-ink3:#4F473C;--m-hair:#D9D2C6;--m-line:#6F665A;
  --m-accent:#1E3A8A;--m-on-accent:#FFFFFF;--m-accent-text:#1E3A8A;--m-tonal:#E9E3D8;--m-correct:#17541B;--m-wrong:#8E1B12;
  --m-wash:rgba(30,58,138,.12);--m-result:rgba(30,58,138,.14);--m-tag:rgba(255,255,255,.94);--m-soft:rgba(20,17,13,.10);
  --m-panel:#F8F6F2;--m-chrome-glass:rgba(250,248,244,.72);--m-glass-edge:rgba(20,17,13,.12);--m-bg:#F4F0E8;--m-bar:#FFFFFF;
  --m-hero-glass:rgba(10,8,6,.92);--m-hero-line:rgba(255,255,255,.32);--m-on-scrim:#FFFFFF;--m-shadow:rgba(20,17,13,.20);
  --m-st0:#2E7D32;--m-st1:#7A6200;--m-st2:#A35400;--m-st3:#A62B1F;--m-st4:#6B6B6B;
  --f-body:"Atkinson Hyperlegible Next","Segoe UI",system-ui,-apple-system,Roboto,sans-serif;
  --f-display:"Fraunces",Georgia,"Times New Roman",serif;
  color-scheme:light;
}
@media (prefers-color-scheme: dark){:root:not([data-theme="light"]){
  --bg:#131312;--card:#1D1C1B;--fg:#ECE9E3;--muted:#A9A49A;--line:#3B3936;--soft:#292826;--link:#8DB8EA;
  --ok:#8FD19E;--ok-bg:#1B3122;--warn:#F2B544;--warn-bg:#382B12;--bad:#F2A38F;--bad-bg:#3C1D18;--ref:#C4C9D5;--ref-bg:#292C34;
  --code:#292826;--add:#CBB8F0;--add-bg:#2C2440;
  --m-sheet:#1C1A17;--m-surface:#26231F;--m-surface2:#302D28;--m-ink:#F6F1E8;--m-ink2:#D9D1C3;--m-ink3:#C2B9A8;--m-hair:#3C3A37;--m-line:#9A9181;
  --m-accent:#F2B544;--m-on-accent:#1A1206;--m-accent-text:#F2B544;--m-tonal:#3A3631;--m-correct:#8FD19E;--m-wrong:#F2A38F;
  --m-wash:rgba(242,181,68,.12);--m-result:rgba(242,181,68,.10);--m-tag:rgba(28,26,23,.96);--m-soft:rgba(246,241,232,.16);
  --m-panel:#1C1A17;--m-chrome-glass:rgba(26,27,30,.72);--m-glass-edge:rgba(255,255,255,.14);--m-bg:#100F0D;--m-bar:#1C1A17;
  --m-hero-glass:rgba(10,8,6,.92);--m-hero-line:rgba(255,255,255,.32);--m-on-scrim:#FFFFFF;--m-shadow:rgba(0,0,0,0);
  --m-st0:#6FBF73;--m-st1:#C9B458;--m-st2:#E0913A;--m-st3:#E2735C;--m-st4:#8E8E8E;
  color-scheme:dark}}
:root[data-theme="dark"]{
  --bg:#131312;--card:#1D1C1B;--fg:#ECE9E3;--muted:#A9A49A;--line:#3B3936;--soft:#292826;--link:#8DB8EA;
  --ok:#8FD19E;--ok-bg:#1B3122;--warn:#F2B544;--warn-bg:#382B12;--bad:#F2A38F;--bad-bg:#3C1D18;--ref:#C4C9D5;--ref-bg:#292C34;
  --code:#292826;--add:#CBB8F0;--add-bg:#2C2440;
  --m-sheet:#1C1A17;--m-surface:#26231F;--m-surface2:#302D28;--m-ink:#F6F1E8;--m-ink2:#D9D1C3;--m-ink3:#C2B9A8;--m-hair:#3C3A37;--m-line:#9A9181;
  --m-accent:#F2B544;--m-on-accent:#1A1206;--m-accent-text:#F2B544;--m-tonal:#3A3631;--m-correct:#8FD19E;--m-wrong:#F2A38F;
  --m-wash:rgba(242,181,68,.12);--m-result:rgba(242,181,68,.10);--m-tag:rgba(28,26,23,.96);--m-soft:rgba(246,241,232,.16);
  --m-panel:#1C1A17;--m-chrome-glass:rgba(26,27,30,.72);--m-glass-edge:rgba(255,255,255,.14);--m-bg:#100F0D;--m-bar:#1C1A17;
  --m-hero-glass:rgba(10,8,6,.92);--m-hero-line:rgba(255,255,255,.32);--m-on-scrim:#FFFFFF;--m-shadow:rgba(0,0,0,0);
  --m-st0:#6FBF73;--m-st1:#C9B458;--m-st2:#E0913A;--m-st3:#E2735C;--m-st4:#8E8E8E;
  color-scheme:dark}
*{box-sizing:border-box}
html,body{margin:0;overflow-x:hidden}
body{background:var(--bg);color:var(--fg);font-family:var(--f-body);font-size:15px;line-height:1.5;-webkit-text-size-adjust:100%}
a{color:var(--link)}
code,q{overflow-wrap:anywhere}
code{font-family:ui-monospace,"Cascadia Mono",Consolas,Menlo,monospace;font-size:.88em;background:var(--code);padding:0 .3em;border-radius:4px}
.num,table,.stat{font-variant-numeric:tabular-nums}
.wrap{max-width:1040px;margin:0 auto;padding-left:max(16px, env(safe-area-inset-left, 0px));padding-right:max(16px, env(safe-area-inset-right, 0px));padding-block:28px 56px}
.top{margin-bottom:20px}
.kicker{margin:0 0 4px;font-size:13px;font-weight:700;letter-spacing:.06em;text-transform:uppercase;color:var(--muted)}
h1{font-family:var(--f-display);font-weight:600;font-size:clamp(26px,5vw,34px);line-height:1.15;margin:0 0 8px}
.lede{margin:0 0 8px;max-width:72ch;color:var(--muted)}
h2{font-size:20px;line-height:1.25;margin:36px 0 6px}
.h2s{font-size:16px;margin:22px 0 8px}
.summary{background:var(--card);border:1px solid var(--line);border-radius:12px;padding:16px}
.stats{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,130px),1fr));gap:10px;margin-bottom:14px}
.stat{background:var(--soft);border-radius:8px;padding:10px 12px}
.sv{font-size:26px;font-weight:700;line-height:1.1}
.sl{font-size:13px;color:var(--muted)}
.tbl{overflow-x:auto;-webkit-overflow-scrolling:touch;border:1px solid var(--line);border-radius:8px;background:var(--card)}
table{border-collapse:collapse;width:100%;font-size:14px}
th,td{text-align:left;padding:7px 10px;border-bottom:1px solid var(--line);vertical-align:top;white-space:nowrap}
.idx td:nth-child(2){white-space:normal;min-width:220px}
.idx td:nth-child(4){white-space:normal;min-width:150px}
th{font-size:12px;text-transform:uppercase;letter-spacing:.05em;color:var(--muted);font-weight:700;background:var(--soft)}
tbody tr:last-child td{border-bottom:0}
.notok{margin:0;padding-left:18px}
.notok li{margin:6px 0}
.note{font-size:13px;color:var(--muted);margin:14px 0 0;max-width:90ch}
.dim{color:var(--muted)}
.gd{margin:0 0 14px;color:var(--muted);max-width:80ch}
.items{display:flex;flex-direction:column;gap:14px}
.item{background:var(--card);border:1px solid var(--line);border-radius:12px;padding:14px 16px;min-width:0;scroll-margin-top:12px}
.item:target{outline:2px solid var(--link);outline-offset:2px}
.ih{display:flex;gap:10px;align-items:flex-start;margin-bottom:12px;flex-wrap:wrap}
.iid{font-weight:700;min-width:2.6em;padding-top:1px}
.it{flex:1 1 240px;min-width:0}
.it h3{font-size:17px;line-height:1.3;margin:0 0 2px}
.tok{font-size:12px;color:var(--muted);background:none;padding:0}
.pills{display:flex;gap:6px;flex-wrap:wrap}
.rec{display:inline-block;font-size:12px;font-weight:700;padding:2px 9px;border-radius:999px;white-space:nowrap}
.r-ok{color:var(--ok);background:var(--ok-bg)}
.r-warn{color:var(--warn);background:var(--warn-bg)}
.r-bad{color:var(--bad);background:var(--bad-bg)}
.r-ref{color:var(--ref);background:var(--ref-bg)}
.r-add{color:var(--add);background:var(--add-bg)}
.chs{display:grid;grid-template-columns:repeat(auto-fill,minmax(min(100%,230px),1fr));gap:12px;margin-bottom:12px}
.ch{margin:0;min-width:0;display:flex;flex-direction:column;gap:6px}
.ch figcaption{font-size:13px;font-weight:700;display:flex;gap:6px;align-items:center;flex-wrap:wrap}
.ch.def .ph{outline:2px solid var(--ok);outline-offset:2px}
.def-b{font-size:11px;font-weight:700;padding:1px 7px;border-radius:999px;color:var(--ok);background:var(--ok-bg)}
.path{font-size:12px;color:var(--muted);line-height:1.4}
.pt{font-weight:700;font-size:11px;padding:1px 6px;border-radius:999px;margin-right:4px;white-space:nowrap}
.pt-nat{color:var(--ok);background:var(--ok-bg)}
.pt-bld{color:var(--warn);background:var(--warn-bg)}
.pt-imp{color:var(--ref);background:var(--ref-bg)}
.facts{display:grid;grid-template-columns:minmax(0,110px) minmax(0,1fr);gap:6px 12px;margin:0;font-size:14px}
.facts dt{font-weight:700;color:var(--muted);font-size:13px}
.facts dd{margin:0;min-width:0}
.meas{list-style:none;margin:0;padding:0}
.meas li{margin:2px 0}
.cr{font-weight:700}
.pf{font-size:11px;font-weight:700;padding:1px 7px;border-radius:999px;white-space:nowrap}
.pf-ok{color:var(--ok);background:var(--ok-bg)}
.pf-bad{color:var(--bad);background:var(--bad-bg)}
.recnote{margin:10px 0 0;font-size:14px;padding:8px 10px;border-radius:8px;background:var(--soft)}
.foot{margin-top:36px;font-size:13px;color:var(--muted)}
.foot ul{padding-left:18px}
/* ---- the mock-ups: Premium light in light, Premium dark in dark (literal theme values) ---- */
.ph{background:var(--m-sheet);color:var(--m-ink);border:1px solid var(--line);border-radius:10px;padding:12px;min-height:92px;display:flex;flex-wrap:wrap;align-items:center;justify-content:center;gap:8px;font-family:var(--f-body);font-size:15px;line-height:1.3;overflow:hidden;position:relative}
.ph.st{flex-direction:column;align-items:stretch;flex-wrap:nowrap}
.ph.rows{padding:2px 12px;gap:0}
.ph.dk{background:#1C1A17}
.pic,.pic-bg{background:linear-gradient(180deg,#E6D6B4 0 40%,#B48A5C 40% 74%,#2F4F7F 74% 86%,#7D9BC1 86%)}
.pic{border-radius:8px;width:100%;height:60px;flex:none;position:relative;overflow:hidden}
.pic-bg{border-color:var(--line)}
.dim8{position:absolute;inset:0;background:rgba(0,0,0,.08)}
.dimph{flex-direction:column}
.mb{display:inline-flex;align-items:center;justify-content:center;gap:8px;height:48px;padding:0 24px;border-radius:24px;font:700 16px/1 var(--f-body);white-space:nowrap;max-width:100%}
.mb.main{background:var(--m-accent);color:var(--m-on-accent)}
.mb.tonal{background:var(--m-tonal);color:var(--m-ink)}
.mb.full{width:100%}
.mb.l{height:56px;padding:0 24px;font-size:17px}
.mb .acc{color:var(--m-accent);display:inline-flex}
.mb.done-g{background:#1F6B3A;color:#FFFFFF}
.mb.og{background:rgba(10,8,6,.92);color:#FFFFFF;box-shadow:inset 0 0 0 1px rgba(255,255,255,.32)}
.mb.ol{background:rgba(10,8,6,.35);color:#FFFFFF;box-shadow:inset 0 0 0 1px #FFFFFF;text-shadow:0 1px 4px rgba(0,0,0,.6)}
.mi{width:44px;height:44px;border-radius:50%;display:inline-grid;place-items:center;flex:none;font-size:18px;font-weight:700}
.mi.s{width:36px;height:36px}
.mi.l{width:52px;height:52px}
.mi.glass{background:var(--m-chrome-glass);box-shadow:inset 0 0 0 1px var(--m-hair);color:var(--m-ink)}
.mi.solid{background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair);color:var(--m-ink)}
.mi.main{background:var(--m-accent);color:var(--m-on-accent)}
.mi.om{background:rgba(10,8,6,.92);box-shadow:inset 0 0 0 1px rgba(255,255,255,.32);color:#FFFFFF}
.mc{display:inline-flex;align-items:center;gap:6px;height:32px;padding:0 12px;border-radius:16px;font:500 15px/1 var(--f-body);background:var(--m-surface2);color:var(--m-ink);white-space:nowrap;flex:none}
.mc.on{background:var(--m-wash);box-shadow:inset 0 0 0 1.5px var(--m-accent);font-weight:700}
.mc.sug{background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair)}
.mc.om{background:rgba(10,8,6,.92);box-shadow:inset 0 0 0 1px rgba(255,255,255,.32);color:#FFFFFF}
.crow-s{display:flex;gap:8px;flex-wrap:nowrap;overflow:hidden;width:100%;position:relative}
.crow-s::after{content:"";position:absolute;right:0;top:0;bottom:0;width:40px;background:linear-gradient(90deg,transparent,var(--m-sheet))}
.crow-w{display:flex;gap:8px;flex-wrap:wrap;width:100%}
.sl{width:100%;padding:22px 4px 2px}
.sl .tr{height:6px;border-radius:3px;background:var(--m-hair);position:relative}
.sl .fi{position:absolute;left:0;top:0;bottom:0;border-radius:3px;background:var(--m-accent)}
.sl .th{position:absolute;top:50%;width:28px;height:28px;border-radius:50%;background:var(--m-surface);box-shadow:0 1px 3px var(--m-shadow),inset 0 0 0 1px var(--m-hair);transform:translate(-50%,-50%)}
.sl .pinm{position:absolute;top:-12px;width:2px;height:30px;background:var(--m-correct);transform:translateX(-1px)}
.sl .pinm em{position:absolute;bottom:100%;left:50%;transform:translateX(-50%);font:700 13px/1.2 var(--f-body);font-style:normal;color:var(--m-correct)}
.sl .ends{display:flex;justify-content:space-between;font-size:13px;color:var(--m-ink2);margin-top:12px}
.mr{display:flex;align-items:center;gap:12px;min-height:56px;padding:8px 0;width:100%;border-top:1px solid var(--m-hair)}
.mr:first-child{border-top:0}
.mr.ind{padding-left:28px}
.mr .tt{flex:1;min-width:0;display:flex;flex-direction:column;gap:2px}
.mr .tt b{font:600 16px/1.2 var(--f-body);overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.mr .tt small{font-size:13px;color:var(--m-ink2)}
.mr .pic{width:52px;height:52px}
.lt{flex:none;width:36px;height:36px;border-radius:10px;background:var(--m-surface2);display:grid;place-items:center;color:var(--m-ink)}
.ldot{flex:none;width:12px;height:12px;border-radius:50%;background:var(--m-accent);margin:0 12px}
.trl{flex:none;display:flex;align-items:center;gap:8px;color:var(--m-ink2);font-size:13px}
.tick{flex:none;width:22px;height:22px;border-radius:50%;box-shadow:inset 0 0 0 2px var(--m-ink3);display:grid;place-items:center}
.tick.on{background:var(--m-accent);box-shadow:none;color:var(--m-on-accent)}
.mp{border-radius:16px;padding:12px 14px;font-size:14px;width:100%;line-height:1.4}
.mp.glass{background:var(--m-chrome-glass);box-shadow:inset 0 0 0 1px var(--m-glass-edge)}
.mp.solid{background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair)}
.mp.ink{background:#0A0806;color:#FFFFFF;box-shadow:inset 0 0 0 1px rgba(255,255,255,.14)}
.mp.aur{background:radial-gradient(120% 90% at 15% 0%,rgba(139,92,246,.20),transparent 60%),radial-gradient(90% 80% at 95% 100%,rgba(56,189,248,.09),transparent 60%),#1C1A17;color:#F6F1E8;box-shadow:inset 0 0 0 1px rgba(255,255,255,.14)}
.mp.anc{position:relative;margin-top:8px}
.mp.anc::before{content:"";position:absolute;top:-7px;left:150px;width:12px;height:12px;background:var(--m-surface);box-shadow:-1px -1px 0 var(--m-hair);transform:rotate(45deg)}
.para{margin:0;font-size:14px}
.mbn{display:flex;align-items:center;gap:10px;flex-wrap:wrap;padding:10px 12px;border-radius:16px;background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair);width:100%;font-size:14px}
.mbn .bi{display:inline-flex;color:var(--m-accent)}
.mbn .bt{flex:1 1 140px}
.mbn .act{font-weight:700;color:var(--m-accent-text)}
.mt{display:inline-flex;align-items:center;gap:6px;padding:8px 12px;border-radius:20px;background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair),0 4px 12px var(--m-shadow);font-size:13px;color:var(--m-ink);max-width:100%}
.scr{position:relative;height:130px;border-radius:8px;background:var(--m-bg);overflow:hidden}
.scr-t{position:absolute;left:8px;right:8px;display:flex;justify-content:center}
.scr-t.top{top:8px}
.scr-t.bot{bottom:40px}
.scr-bar{position:absolute;left:24px;right:24px;bottom:8px;height:24px;border-radius:12px;background:var(--m-bar);box-shadow:inset 0 0 0 1px var(--m-hair)}
.bd{display:inline-flex;align-items:center;gap:4px;height:24px;padding:0 9px;border-radius:12px;font:700 13px/1 var(--f-body)}
.bd.acc{background:var(--m-accent);color:var(--m-on-accent)}
.bd.soft{background:var(--m-soft);color:var(--m-ink)}
.bd.cor{box-shadow:inset 0 0 0 1.5px var(--m-correct);color:var(--m-correct)}
.bd.sta{background:#FFFFFF;color:#6B5313;box-shadow:inset 0 0 0 1px #6B5313}
.tagph{min-height:120px}
.tag{position:absolute;padding:4px 8px;border-radius:6px;font:700 13px/1.1 var(--f-body)}
.tag.tl{left:8px;top:8px}.tag.tr{right:8px;top:8px}.tag.br{right:8px;bottom:8px}
.tag.pl{background:var(--m-tag);color:var(--m-ink)}
.tag.dg{background:rgba(10,8,6,.92);color:#FFFFFF}
.pb{height:6px;border-radius:3px;background:var(--m-hair);width:100%;overflow:hidden}
.pb i{display:block;height:100%;background:var(--m-accent);border-radius:3px}
.dots{display:flex;gap:6px;align-items:center}
.dots i{width:8px;height:8px;border-radius:4px;background:var(--m-line);opacity:.55}
.dots i.on{width:20px;background:var(--m-accent);opacity:1}
.segs{display:flex;gap:4px;width:100%;align-items:center}
.segs i{flex:1;height:4px;border-radius:2px;background:var(--m-hair)}
.segs i.on{background:var(--m-accent)}
.segs i.cur{background:var(--m-accent);height:6px;border-radius:3px}
.segl,.cnt{font-size:13px;color:var(--m-ink2)}
.cnt{font-weight:700}
.ringwrap{position:relative;width:52px;height:52px;display:inline-grid;place-items:center}
.ringwrap svg{position:absolute;inset:0}
.ringc{position:relative}
.cdw{display:flex;justify-content:space-between;gap:8px;font-size:13px;color:var(--m-ink2)}
.cdw b{color:var(--m-ink)}
.opt{display:flex;align-items:center;gap:10px;min-height:48px;padding:8px 12px;border-radius:12px;background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair);font-size:15px;position:relative;overflow:hidden}
.opt>span:first-child{flex:1}
.opt.sel{box-shadow:inset 0 0 0 2px var(--m-accent)}
.opt.ok{box-shadow:inset 0 0 0 2px var(--m-correct)}
.opt.no{box-shadow:inset 0 0 0 2px var(--m-wrong)}
.opt.tf{justify-content:center;border-radius:24px;font-weight:700}
.opt .mk{flex:none;display:inline-flex}
.mk.ok{color:var(--m-correct)}
.mk.no{color:var(--m-wrong)}
.mk.acc{color:var(--m-accent)}
.mk.sel{width:22px;height:22px;border-radius:50%;background:var(--m-accent);color:var(--m-on-accent);display:grid;place-items:center}
.opt.fill i{position:absolute;left:0;top:0;bottom:0;width:var(--p);background:var(--m-result)}
.opt.fill span,.opt.fill b{position:relative}
.expl{margin:2px 2px 0;font-size:14px;color:var(--m-ink2)}
.popts{display:grid;grid-template-columns:1fr 1fr;gap:8px}
.popt{display:flex;flex-direction:column;gap:6px;padding:6px;border-radius:12px;background:var(--m-surface);box-shadow:inset 0 0 0 1px var(--m-hair);font-size:14px;text-align:center}
.popt.sel{box-shadow:inset 0 0 0 2px var(--m-accent)}
.ph.st .opt+.opt{margin-top:8px}
.popts .opt+.opt{margin-top:0}
.scale{display:flex;align-items:center;gap:6px}
.stp{display:inline-flex}
.wscale{display:flex;gap:4px;flex-wrap:wrap;justify-content:center}
.wscale span{font-size:13px;padding:4px 8px;border-radius:12px;color:var(--m-ink2)}
.wscale span.on{color:var(--m-ink);font-weight:700;box-shadow:inset 0 0 0 1.5px var(--m-ink)}
@media (max-width:520px){.facts{grid-template-columns:1fr}.facts dt{margin-top:4px}}
'''

# ---------- page ----------
def choice_html(ch):
    label, mock, default, path, pc = ch
    ptxt = {'nat': 'Native', 'bld': 'Build', 'imp': 'Import'}[pc]
    pathrest = path[len(ptxt):].lstrip(':').strip() if path.startswith(ptxt) else path
    return ("<figure class='ch%s'>\n<figcaption>%s%s</figcaption>\n%s\n<div class='path'><span class='pt pt-%s'>%s</span>%s</div>\n</figure>"
            % (' def' if default else '', label, " <span class='def-b'>Default</span>" if default else '', mock, pc, ptxt, pathrest))

def item_html(it):
    rl, rc = REC[it['rec']]
    pills = "<span class='rec %s'>%s</span>" % (rc, rl)
    if it['added']:
        pills = "<span class='rec r-add'>Added</span>" + pills
    out = ["<article class='item' id='%s'>" % it['id'],
           "<header class='ih'><span class='iid num'>%s</span><div class='it'><h3>%s</h3><code class='tok'>%s · %s</code></div><div class='pills'>%s</div></header>"
           % (it['id'], it['name'], E(it['comp']), it['key'], pills),
           "<div class='chs'>", '\n'.join(choice_html(c) for c in it['choices']), "</div>",
           "<dl class='facts'>",
           "<dt>Used by</dt><dd>%s</dd>" % it['uses'],
           "<dt>Unity</dt><dd>%s</dd>" % it['unity'],
           "<dt>Why</dt><dd>%s</dd>" % it['why']]
    if it['measured']:
        out.append("<dt>Measured</dt><dd><ul class='meas'>%s</ul></dd>" % ''.join('<li>%s</li>' % x for x in it['measured']))
    if it['note']:
        out.append("<dt>Note</dt><dd>%s</dd>" % it['note'])
    out.append("</dl>")
    if it['recnote']:
        out.append("<p class='recnote'><strong>%s:</strong> %s</p>" % (rl, it['recnote']))
    out.append("</article>")
    return '\n'.join(out)

def defaults_of(it):
    if it['dflt']: return it['dflt']
    d = [c[0] for c in it['choices'] if c[2]]
    return ', '.join(d) if d else 'off (the part’s plain form)'

n_all = len(items)
n_map = sum(1 for i in items if not i['added'])
n_add = n_all - n_map
cnt = lambda r: sum(1 for i in items if i['rec'] == r)
not_ok = [i for i in items if i['rec'] in ('change', 'drop')]
assert all(i['id'] in SHORT for i in not_ok), [i['id'] for i in not_ok if i['id'] not in SHORT]
assert sorted(sum((g[2] for g in groups), []), key=lambda s: int(s[1:])) == [i['id'] for i in items]

o = []
o.append("<title>Component Options for P3</title>")
o.append('<meta name="claude:viewport-fit-sides" content="cover">')
o.append("<style>" + CSS + "</style>")
o.append("<link rel='preconnect' href='https://fonts.googleapis.com'><link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>")
o.append("<link href='https://fonts.googleapis.com/css2?family=Atkinson+Hyperlegible+Next:wght@400;500;700&family=Fraunces:opsz,wght@9..144,600&display=swap' rel='stylesheet'>")
o.append("<div class='wrap'>")
o.append("<header class='top'>")
o.append("<p class='kicker'>Merge P3 · the component gate</p>")
o.append("<h1>Component options to approve</h1>")
o.append("<p class='lede'>The companion of the theme page you approved (call 15). Each item is one Editor option of a P3 component: its choices drawn small, "
         "the default ringed, where it is used, what Unity already has, and how each choice is built in Unity. Answer in chat by number, "
         "for example <q>approve all but F2 and F20</q>.</p>")
o.append("<p class='lede'>Read from the committed Lab (HEAD <code>a8351ed</code>): COMPONENT_MAP §2.3, BLOCKS_MAP, SCREENS_MAP, DESIGN_REVIEW, the merge plan §5; "
         "Unity’s <code>Framework/Runtime/UI</code> and W’s design kit, read only. The mock-ups use the approved Premium values: light here in light mode, "
         "the warm dark (call 10) in dark mode.</p>")
o.append("</header>")
# summary
o.append("<section class='summary' aria-label='Summary'>")
o.append("<div class='stats'>")
for v, l in [(n_all, 'options in all'), (n_map, 'from COMPONENT_MAP §2.3'), (n_add, 'added from BLOCKS_MAP'),
             (cnt('approve'), 'I recommend approving'), (cnt('change'), 'approve with a change'), (cnt('drop'), 'drop')]:
    o.append("<div class='stat'><div class='sv num'>%d</div><div class='sl'>%s</div></div>" % (v, l))
o.append("</div>")
o.append("<h2 class='h2s'>What I would not approve as it stands</h2>")
o.append("<ul class='notok'>")
for i in not_ok:
    rl, rc = REC[i['rec']]
    o.append("<li><a href='#%s' class='num'>%s</a> <span class='rec %s'>%s</span> <strong>%s</strong>: %s.</li>" % (i['id'], i['id'], rc, rl, i['name'], SHORT[i['id']]))
o.append("</ul>")
o.append("<h2 class='h2s'>One question I could not settle from the maps</h2>")
o.append("<p class='note' style='margin-top:0'><strong>Status and Compare Points:</strong> round 23 (H6) and BLOCKS_MAP want a ring that “counts what survives” (B draws a 100 % ring). "
         "Unity’s Status and Compare draw each point’s <em>marker ring</em>, its line style by condition, so the card always matches the wall. A percentage is not in Unity’s data. "
         "My recommendation (F23, F30) keeps Unity’s rings and the scale; if you do want a survival percentage, it needs a new Unity field per point first.</p>")
o.append("<p class='note'>Paths: <span class='pt pt-nat'>Native</span> a Unity feature as it is · <span class='pt pt-bld'>Build</span> code or a shader we write, with a rough mobile cost (guess, unmeasured) · "
         "<span class='pt pt-imp'>Import</span> an asset from another tool. No choice on this page is browser-only. Contrast is the theme page’s method: WCAG ratios, see-through colours composed "
         "in linear light, glass over a picture judged on its worst (white or black) pixel; 7:1 body text, 4.5:1 other text, 3:1 a control’s edge.</p>")
o.append("</section>")
# index
o.append("<section aria-label='Index'>")
o.append("<h2>All options at a glance</h2>")
o.append("<div class='tbl'><table class='idx'><thead><tr><th>#</th><th>What</th><th>Component · option</th><th>Default</th><th>Recommendation</th></tr></thead><tbody>")
for i in items:
    rl, rc = REC[i['rec']]
    add = " <span class='rec r-add'>Added</span>" if i['added'] else ''
    o.append("<tr><td class='num'><a href='#%s'>%s</a></td><td>%s</td><td><code>%s</code> · <code>%s</code></td><td>%s</td><td><span class='rec %s'>%s</span>%s</td></tr>"
             % (i['id'], i['id'], i['name'], E(i['comp']), i['key'], defaults_of(i), rc, rl, add))
o.append("</tbody></table></div>")
o.append("</section>")
for gid, gt, ids in groups:
    o.append("<section id='g-%s'>" % gid)
    o.append("<h2>%s</h2>" % gt)
    if gid in GDESC:
        o.append("<p class='gd'>%s</p>" % GDESC[gid])
    o.append("<div class='items'>")
    for x in ids:
        o.append(item_html(BYID[x]))
    o.append("</div>")
    o.append("</section>")
o.append("<footer class='foot'>")
o.append("<p>Not on this page:</p>")
o.append("<ul>")
o.append("<li>COMPONENT_MAP’s 8 proposed component tokens (icon button sizes, the switch, the slider knob, the bubble’s tail): they were on the theme page (D1-D8) and are approved.</li>")
o.append("<li>B’s options merged into W components that Unity already has or that are not new: the bubble’s tail, anchor, ✦ signature and actions; the nav bar’s B options (in <code>NavBarView</code>).</li>")
o.append("<li>BLOCKS_MAP’s own decisions that are block options, not component options (the Inline kind, the gesture tap default, the Header, Wall Locator, Timeline and Audio Guide defaults, Collect and the album, the quiz’s after-an-answer, the label row): they go with P6’s list.</li>")
o.append("</ul>")
o.append("<p>Generated by <code>make_options_page.py</code> beside this page.</p>")
o.append("</footer>")
o.append("</div>")
open(OUT, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
print('items', n_all, 'map', n_map, 'added', n_add, 'approve', cnt('approve'), 'change', cnt('change'), 'drop', cnt('drop'))
print('not ok', [(i['id'], i['rec']) for i in not_ok])
for i in items:
    for x in i['measured']:
        if 'pf-bad' in x: print('BELOW', i['id'], x)
