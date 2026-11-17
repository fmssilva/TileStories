p = __file__.replace('patch1.py', 'make_page.py')
s = open(p, encoding='utf-8').read()

def rep(a, b):
    global s
    assert a in s, a[:80]
    s = s.replace(a, b, 1)

rep("""def a(*args, **kw):
    item(*args, **kw); A.append(items[-1])""", """def a(*args, **kw):
    kw.setdefault('caps', ('Unity now', 'Approved') if args[0] in ('A1', 'A2', 'A3', 'A4') else PLAYCAP)
    item(*args, **kw); A.append(items[-1])""")
rep("The panel token itself is new (B5).", "The panel token itself is new (B15).")
rep("The dark value is its own item (C10).", "The dark value is its own item (C11).")
rep("""made a fifth measured option of the closed accent list (left: heritage, the default). "Unity" shows heritage.', 'approve')""",
    """made a fifth measured option of the closed accent list.', 'approve', caps=('Heritage, the default', 'Cobalt'))""")
rep("""is the least that keeps it above. "Unity" here shows W\\'s value.', 'approve')""",
    """is the least that keeps it above.', 'approve', caps=('W\\'s 0.80', 'Proposed 0.92'))""")
rep("""'<figure class="side"><figcaption>Unity now</figcaption>%s<div class="val">%s</div></figure>'""",
    """'<figure class="side"><figcaption>%s</figcaption>%s<div class="val">%s</div></figure>'""")
rep("""'<figure class="side"><figcaption>Proposed</figcaption>%s<div class="val">%s</div></figure></div>'
                    % (E(mode), us""", """'<figure class="side"><figcaption>%s</figcaption>%s<div class="val">%s</div></figure></div>'
                    % (E(mode), E(it['caps'][0]), us""")
rep("""ut or '&nbsp;', ps, pt))""", """ut or '&nbsp;', E(it['caps'][1]), ps, pt))""")
rep("""    out.append(''.join(item_html(i) for i in gl))""", """    out.append('<div class="items">' + ''.join(item_html(i) for i in gl) + '</div>')""")
rep("""    short = i['recnote'].split('. ')[0].replace('<code>', '').replace('</code>', '')
    out.append('<li><a href="#%s" class="num">%s</a> <span class="rec %s">%s</span> %s <span class="dim">(%s)</span>. %s.</li>' % (i['id'], i['id'], rc, rl, E(i['name']), E(i['token']), E(short.rstrip('.'))))""",
    """    out.append('<li><a href="#%s" class="num">%s</a> <span class="rec %s">%s</span> <strong>%s</strong> <span class="dim">(%s)</span>: %s.</li>' % (i['id'], i['id'], rc, rl, E(i['name']), E(i['token']), E(SHORT[i['id']])))""")
rep("""E(gt.split(':')[0].split(' (')[0])""", """E(GSHORT[gid])""")
rep("REC = {", '''GSHORT = {'A': 'The approved dark (call 10)', 'B': 'New tokens', 'C': 'Knob options', 'D': 'New roles for P3', 'E': 'Card sizes (call 9)'}
SHORT = {
 'B1': "Unity already has the 48 pt target as --ts-touch-target (CardTokens); move that name into the theme instead of adding a second name",
 'B6': "Unity notes that a radius over half the height is shrunk unevenly (an egg); use its --ts-pill-radius 24 and --ts-chip-radius 16",
 'B8': "the name clashes with CardTokens' --ts-icon-stroke: 2px (a length, 10 uses in CardParts.uss); reuse it: Premium 2px, Playful heavier",
 'B16': "in dark it equals the grouped box (#302D28 after call 10), so a soft button in a box has no edge; one step lighter in dark",
 'B26': "in dark, text on the wash is 5.1:1, under the 7:1 body bar; the wash at 14 % or less keeps 7:1",
 'B27': "secondary text on the violet glow is 6.8:1 at its peak, under 7:1; cap it at 20 %",
 'B28': "secondary text on the sky glow is 5.4:1 at its peak, under 7:1; cap it at 9 %",
 'C10': "laid after the look, Solid's tint paints over Playful's own glass, so the approved navy glass (A10, A11) never shows",
 'C13': "all durations at 0 make every transition a cut; call 13 wants a 0.2 s fade under Reduce Motion, cuts only as an option",
 'D1': "call 9 keeps Unity's close disc at 36 (--ts-chrome-disc); 32 has no fixed rule behind it",
 'D10': "one measured scrim (0.7) behind anything modal; a second dim is one more value to test in every look and mode",
}
REC = {''')
# A12: no pass/fail bar; say it in words
rep("""  [('Outline against the cards (non-text, 3:1 is the WCAG bar for control edges)', contrast('#060A22', YD['surface']), 3)],
  'Playful\\'s 2 px outline in dark: a darker line than the navy, read as a cut-out edge.', 'approved')""",
    """  [('Outline against the cards (decorative edge)', contrast('#060A22', YD['surface']), None)],
  'Playful\\'s 2 px outline in dark: a darker line than the navy, read as a cut-out edge. Worth knowing: at 1.6:1 it is soft against the navy cards, so in dark the edge comes mostly from the hard shadow and the tone of the sheet.', 'approved')""")
# B26 highlight: change
rep("""  'One wash for B\\'s four read-along recipes; its moving line is the accent. The two golds B used become one.', 'approve')""",
    """  'One wash for B\\'s four read-along recipes; its moving line is the accent. The two golds B used become one.',
  'change', 'Light is fine (%.0f:1). In dark, the gold wash at 24 %% brings the words being read down to %.1f:1, under the 7:1 bar for body text. At 14 %% they keep %.1f:1 (12 %% gives %.1f:1).' % (contrast(PL['ink'], '#FFD98A@0.62', PL['sheet']), contrast(PD['ink'], '#F2B544@0.24', PD['sheet']), contrast(PD['ink'], '#F2B544@0.14', PD['sheet']), contrast(PD['ink'], '#F2B544@0.12', PD['sheet'])))""")
rep("""  'B\\'s Aurora, kept as the one "living light" option of the dark panels (call 7: W has no part for it). None in light. In Unity it is a shader on the panel (Build).', 'approve')""",
    """  'B\\'s Aurora, kept as the one "living light" option of the dark panels (call 7: W has no part for it). None in light. In Unity it is a shader on the panel (Build).',
  'change', 'Where the violet glow peaks, secondary text drops to %.1f:1, under 7:1 (main text keeps %.1f:1). Cap it at 20 %% (%.1f:1), and less where it overlaps the second light.' % (contrast(PD['ink2'], '#8B5CF6@0.22', PD['panel']), contrast(PD['ink'], '#8B5CF6@0.22', PD['panel']), contrast(PD['ink2'], '#8B5CF6@0.20', PD['panel'])))""")
rep("""  'The sky-blue partner of B27. Aurora\\'s mint accent is dropped: its accent is the app\\'s.', 'approve')""",
    """  'The sky-blue partner of B27. Aurora\\'s mint accent is dropped: its accent is the app\\'s.',
  'change', 'The sky blue is light, so at 16 %% secondary text drops to %.1f:1 where it peaks. Cap it at 9 %% (%.1f:1).' % (contrast(PD['ink2'], '#38BDF8@0.16', PD['panel']), contrast(PD['ink2'], '#38BDF8@0.09', PD['panel'])))""")
rep("""Take it one step lighter in dark, for example #3A3631 (text on it %.1f:1). Light is fine.' % contrast(PD['ink'], '#3A3631'))""",
    """Take it one step lighter in dark, for example #3A3631, the same step as between the dark levels (text on it %.1f:1, secondary text %.1f:1). Light is fine.' % (contrast(PD['ink'], '#3A3631'), contrast(PD['ink2'], '#3A3631')))""")
open(p, 'w', encoding='utf-8').write(s)
print('patched')
