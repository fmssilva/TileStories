"""List each literal theme_ratchet.py counts, with file:line, kind, the match and the selector/property context.
Read-only: reads the Lab's src/, writes nothing (prints to stdout)."""
import io, os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import theme_ratchet as tr

SRC = tr.SRC


def blank_regions(s):
    # keep line numbers: replace each skipped region by its newlines only
    return tr.REGIONS.sub(lambda m: '\n' * m.group(0).count('\n'), s)


def selector_at(s, pos):
    # the CSS selector of the rule around pos (best effort): the text after the last } or ; before the last { before pos
    o = s.rfind('{', 0, pos)
    c = s.rfind('}', 0, pos)
    if o < 0 or c > o:
        return ''
    start = max(s.rfind('}', 0, o), s.rfind('*/', 0, o) + 1 if s.rfind('*/', 0, o) >= 0 else -1)
    return re.sub(r'\s+', ' ', s[start + 1:o]).strip()[-70:]


def prop_at(s, pos):
    a = max(s.rfind(';', 0, pos), s.rfind('{', 0, pos), s.rfind('\n', 0, pos))
    seg = s[a + 1:pos]
    m = re.search(r'([-\w]+)\s*:[^:]*$', seg)
    return m.group(1) if m else ''


def items(rel):
    s = blank_regions(io.open(os.path.join(SRC, rel), encoding='utf-8').read())
    out = []
    ln = lambda p: s.count('\n', 0, p) + 1
    for m in tr.COLOUR.finditer(s):
        txt = m.group(0)
        if txt.endswith('('):
            e = s.find(')', m.end())
            txt = s[m.start():e + 1]
        out.append((ln(m.start()), 'colour', txt, prop_at(s, m.start()), selector_at(s, m.start())))
    for m in tr.SIZE.finditer(s):
        v = float(m.group(1) or m.group(2))
        if v < 13:
            out.append((ln(m.start()), 'small_type', m.group(0)[:40], 'font-size', selector_at(s, m.start())))
    for m in tr.DURATION.finditer(s):
        out.append((ln(m.start()), 'duration', m.group(0), prop_at(s, m.start()), selector_at(s, m.start())))
    for m in tr.CURVE.finditer(s):
        e = s.find(')', m.end())
        out.append((ln(m.start()), 'curve', s[m.start():e + 1][:40] if 'cubic' in m.group(0) else s[m.start():m.start() + 30], prop_at(s, m.start()), selector_at(s, m.start())))
    return sorted(out)


if __name__ == '__main__':
    for rel in sys.argv[1:]:
        for it in items(rel):
            print('%s:%d\t%s\t%s\t%s\t%s' % ((rel,) + it))
