# The buildings' corners for the Editor's snapping (round 80 -> 100 % . The map, part 3; study _4.10 5.5): reads the OSM footprints
# of hero/H8/source (osm_buildings.json, osm_buildings_east.json: one Overpass query each, ODbL), keeps each footprint's corners (its
# ring simplified to 1.5 m, then the vertices where the outline turns by more than 25 degrees), one corner per metre, and writes
# lab_src/src/world/geo-corners-lab.js: GEO_CORNERS_LAB = {credit, osm_base, origin, step, c: "dlat,dlon;..."} (each corner in 1e-5
# degrees from the origin, so the file stays small). Run: python hero/scripts/geo_corners.py
import json, math, os
H = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = [os.path.join(H, 'H8', 'source', f) for f in ('osm_buildings.json', 'osm_buildings_east.json')]
OUT = os.path.join(H, '..', 'lab_src', 'src', 'world', 'geo-corners-lab.js')
O = (38.70, -9.16)
K = 6371000 * math.pi / 180
def local(p):  # metres east, north of the origin
    return ((p[1] - O[1]) * K * math.cos(math.radians(38.71)), (p[0] - O[0]) * K)
def dp(P, eps):  # Douglas-Peucker on metres
    if len(P) < 3: return P
    a, b = P[0], P[-1]; dx, dy = b[0] - a[0], b[1] - a[1]; L = math.hypot(dx, dy) or 1e-9
    best, bi = 0, 0
    for i in range(1, len(P) - 1):
        d = abs((P[i][0] - a[0]) * dy - (P[i][1] - a[1]) * dx) / L
        if d > best: best, bi = d, i
    if best < eps: return [a, b]
    return dp(P[:bi + 1], eps)[:-1] + dp(P[bi:], eps)
seen, out, base = set(), [], []
for f in SRC:
    if not os.path.exists(f): continue
    d = json.load(open(f, encoding='utf-8')); base.append(d.get('osm_base', ''))
    for b in d['buildings']:
        r = b['r']
        if len(r) < 4: continue
        M = [local(p) for p in r]
        # a closed ring: split at its point farthest from the first, simplify each half
        if M[0] == M[-1]: M = M[:-1]
        far = max(range(len(M)), key=lambda i: math.hypot(M[i][0] - M[0][0], M[i][1] - M[0][1]))
        S = dp(M[:far + 1], 1.5)[:-1] + dp(M[far:] + [M[0]], 1.5)[:-1]
        n = len(S)
        for i in range(n):
            a, c, e = S[i - 1], S[i], S[(i + 1) % n]
            u, v = (c[0] - a[0], c[1] - a[1]), (e[0] - c[0], e[1] - c[1])
            lu, lv = math.hypot(*u), math.hypot(*v)
            if lu < 0.5 or lv < 0.5: continue
            ang = math.degrees(math.acos(max(-1, min(1, (u[0] * v[0] + u[1] * v[1]) / (lu * lv)))))
            if ang < 25: continue
            key = (round(c[0]), round(c[1]))
            if key in seen: continue
            seen.add(key)
            lat, lon = O[0] + c[1] / K, O[1] + c[0] / (K * math.cos(math.radians(38.71)))
            out.append('%d,%d' % (round((lat - O[0]) * 1e5), round((lon - O[1]) * 1e5)))
js = ('/* The Lab section\'s buildings\' corners (round 80 → 100 % · The map, part 3): written by hero/scripts/geo_corners.py from the\n'
      '   OSM footprints of hero/H8/source (their outlines simplified to 1.5 m, the vertices where they turn by more than 25°, one per metre).\n'
      '   © OpenStreetMap contributors, ODbL 1.0. Data only: world/geo-pick.js snaps a control point\'s map spot to the nearest one. Unity: the\n'
      '   Editor\'s snapping reads the same footprints (GeoSnap). */\n'
      'var GEO_CORNERS_LAB=' + json.dumps({'credit': '© OpenStreetMap contributors', 'osm_base': ' '.join(x for x in base if x), 'origin': list(O), 'step': 1e-5, 'n': len(out), 'c': ';'.join(out)}, ensure_ascii=False, separators=(',', ':')) + ';\n')
open(OUT, 'w', encoding='utf-8', newline='\n').write(js)
print('corners', len(out), 'bytes', len(js))
