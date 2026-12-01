# R3 print matrix: python tools/jobs.py <jobs.json>  -> the capture jobs for tools/shoot.js (names = frame files)
import json, sys

C = ['panel', 'const', 'ring', 'fan', 'object']
L = ['pl', 'pd', 'yl', 'yd']
J = []
add = lambda n, s, **k: J.append(dict(name=n, state=s, **k))
for c in C:
    for l in L:
        for y in (0, 45):
            add('%s_%s_%d' % (c, l, y), {'c': c, 'look': l, 'yaw': y})
        add('%s_%s_sun' % (c, l), {'c': c, 'look': l, 'sun': 1}, contrast=True)
    for l in ('pl', 'yd'):
        add('media_%s_%s' % (c, l), {'c': c, 'look': l, 'media': 1}, wait=900)
    for l, t in (('pl', .4), ('yl', .45)):
        add('mid_%s_%s' % (c, l), {'c': c, 'look': l, 't': t})
for c, l in (('panel', 'pl'), ('object', 'yl')):
    for t in (.08, .2, .35, .5, 9):
        add('ent_%s_%s_%s' % (c, l, t), {'c': c, 'look': l, 't': t})
for c, l in (('panel', 'pl'), ('panel', 'yd'), ('object', 'yl')):
    for y, st in ((0, 0), (30, 0), (45, 0), (60, 0), (0, -30), (30, 30)):
        add('turn_%s_%s_%d_%d' % (c, l, y, st), {'c': c, 'look': l, 'yaw': y, 'step': st})
for m in ('show', 'dot', 'hide'):
    add('opt_marker_%s' % m, {'c': 'panel', 'look': 'pd', 'marker': m})
for r in ('auto', 'direct'):
    add('opt_route_%s' % r, {'c': 'panel', 'look': 'pl', 'route': r})
for k in ('straight', 'string', 'spring'):
    add('opt_line_%s' % k, {'c': 'panel', 'look': 'yl', 'line': k})
for o in ('sign', 'note'):
    for l in ('yl', 'yd'):
        add('opt_obj_%s_%s' % (o, l), {'c': 'object', 'look': l, 'obj': o})
json.dump(J, open(sys.argv[1], 'w'))
print(len(J), 'jobs')
