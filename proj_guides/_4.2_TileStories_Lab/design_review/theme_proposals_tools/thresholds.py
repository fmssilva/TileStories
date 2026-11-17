import importlib.util, sys
sys.argv = ['x', 'NUL', 'NUL']
# reuse the helpers without running the page build
src = open(__file__.replace('thresholds.py', 'make_page.py'), encoding='utf-8').read().split('E = html.escape')[0]
ns = {}
exec(src, ns)
contrast = ns['contrast']
def maxalpha(fg, col, ground, bar):
    best = 0
    for i in range(0, 101):
        a = i / 100
        if contrast(fg, '%s@%s' % (col, a), ground) >= bar: best = a
        else: break
    return best
print('highlight dark ink 7:1 max alpha', maxalpha('#F6F1E8', '#F2B544', '#1C1A17', 7))
print('highlight dark ink at 0.24', contrast('#F6F1E8', '#F2B544@0.24', '#1C1A17'))
print('highlight dark ink2? n/a')
print('aurora violet ink2 7:1', maxalpha('#D9D1C3', '#8B5CF6', '#1C1A17', 7), 'ink', contrast('#F6F1E8', '#8B5CF6@0.22', '#1C1A17'))
print('aurora sky ink2 7:1', maxalpha('#D9D1C3', '#38BDF8', '#1C1A17', 7), 'ink', contrast('#F6F1E8', '#38BDF8@0.16', '#1C1A17'))
print('ink on #3A3631', contrast('#F6F1E8', '#3A3631'), 'vs box', contrast('#3A3631', '#302D28'))
print('ink2 on #3A3631', contrast('#D9D1C3', '#3A3631'))
print('playful outline', contrast('#060A22', '#263070'))
print('highlight light', contrast('#14110D', '#FFD98A@0.62', '#F8F6F2'))
for a in (0.12, 0.14, 0.16):
    print('hl dark', a, contrast('#F6F1E8', '#F2B544@%s' % a, '#1C1A17'))
