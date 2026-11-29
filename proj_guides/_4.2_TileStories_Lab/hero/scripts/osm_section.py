"""The Lab section's open map data, for the drafts drawn from it (round 80 % . The map, _4.10 M6 a, M13, M14): the streets fixture
lab_src/src/world/geo-osm-lab.js (one Overpass query, (c) OpenStreetMap contributors, ODbL 1.0) read as data, its local metric frame,
and two pure-Python tools on a raster of it (PIL only):
- land_streets(mpp): the land north of today's coastline with today's streets cut out (each class its width), one pixel mpp metres;
- blocks(mpp): the city blocks between today's streets (each an outer ring in latitude and longitude, simplified): the plain massing's
  footprints for H8 when building footprints are not in the fixture (they are blocks, never buildings: the H8 README says so).
Used by hero/scripts/m13_static_maps.py (the static maps) and hero/H8/h8_blocks.py (the massing). No network.
"""
import io, json, math, os
from collections import deque
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
LAB = os.path.normpath(os.path.join(HERE, '..', '..'))
FIXTURE = os.path.join(LAB, 'lab_src', 'src', 'world', 'geo-osm-lab.js')
BBOX = (38.7035, -9.1570, 38.7150, -9.1395)  # south, west, north, east: the fixture's query box
R = 6371000.0
STREET_M = {1: 16.0, 2: 12.0, 3: 9.0}  # a street's width on the raster by its class (primary, secondary, tertiary)


# the fixture as data: {query, osm_base, shore [[lat, lon]], streets [{id, n, c, p}], places [{id, n, at, wd, k}]}
def load_fixture():
    s = io.open(FIXTURE, encoding='utf-8').read()
    i = s.index('var GEO_OSM_LAB=') + len('var GEO_OSM_LAB=')
    j = s.rindex('}') + 1
    return json.loads(s[i:j])


# metres per degree in the section's frame (equirectangular: a section is a couple of km)
def mpd():
    lat0 = (BBOX[0] + BBOX[2]) / 2
    k = R * math.pi / 180
    return k * math.cos(math.radians(lat0)), k


def size_m():
    ke, kn = mpd()
    return (BBOX[3] - BBOX[1]) * ke, (BBOX[2] - BBOX[0]) * kn


# a spot's pixel on a raster of the box (mpp metres a pixel); y down from the north edge
def to_px(lat, lon, mpp):
    ke, kn = mpd()
    return (lon - BBOX[1]) * ke / mpp, (BBOX[2] - lat) * kn / mpp


def from_px(x, y, mpp):
    ke, kn = mpd()
    return BBOX[2] - y * mpp / kn, BBOX[1] + x * mpp / ke


# today's land (north of the coastline), its polygon on the raster: the coastline west to east, closed along the box's north edge
def land_poly(fx, mpp):
    w, h = size_m()
    W, H = w / mpp, h / mpp
    sh = [to_px(a, b, mpp) for a, b in fx['shore']]
    return [(-50, sh[0][1])] + sh + [(W + 50, sh[-1][1]), (W + 50, -50), (-50, -50)]


# the land with the streets cut out: 255 land, 0 water or street
def land_streets(fx, mpp, widths=None):
    w, h = size_m()
    W, H = int(math.ceil(w / mpp)), int(math.ceil(h / mpp))
    im = Image.new('L', (W, H), 0)
    d = ImageDraw.Draw(im)
    d.polygon(land_poly(fx, mpp), fill=255)
    wd = widths or STREET_M
    for st in fx['streets']:
        pts = [to_px(a, b, mpp) for a, b in st['p']]
        if len(pts) > 1:
            d.line(pts, fill=0, width=max(1, int(round(wd.get(st['c'], 9.0) / mpp))), joint='curve')
    return im


# the connected regions of land between the streets (4-connected), each its pixels' list
def regions(im, min_px):
    W, H = im.size
    px = im.load()
    seen = bytearray(W * H)
    out = []
    for y0 in range(H):
        for x0 in range(W):
            i0 = y0 * W + x0
            if seen[i0] or px[x0, y0] < 128:
                continue
            q = deque([(x0, y0)])
            seen[i0] = 1
            cells = []
            while q:
                x, y = q.popleft()
                cells.append((x, y))
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < W and 0 <= ny < H:
                        j = ny * W + nx
                        if not seen[j] and px[nx, ny] >= 128:
                            seen[j] = 1
                            q.append((nx, ny))
            if len(cells) >= min_px:
                out.append(cells)
    return out


# a region's outer boundary (Moore-neighbour tracing, Jacob's stop) as pixel corners, clockwise
def trace(cells):
    S = set(cells)
    start = min(cells, key=lambda c: (c[1], c[0]))
    nb = [(-1, 0), (-1, -1), (0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1)]
    ring = [start]
    cur, back = start, 0  # we entered the start from the west
    for _ in range(len(cells) * 8 + 8):
        found = False
        for k in range(8):
            d = (back + 1 + k) % 8
            c = (cur[0] + nb[d][0], cur[1] + nb[d][1])
            if c in S:
                back = (d + 4) % 8
                cur = c
                found = True
                break
        if not found or (cur == start and len(ring) > 2):
            break
        ring.append(cur)
    return ring


# Ramer-Douglas-Peucker on a closed ring (tolerance in pixels)
def simplify(ring, tol):
    def rdp(p):
        if len(p) < 3:
            return p
        a, b = p[0], p[-1]
        dx, dy = b[0] - a[0], b[1] - a[1]
        L = math.hypot(dx, dy) or 1e-9
        k, dm = 0, -1
        for i in range(1, len(p) - 1):
            d = abs(dy * (p[i][0] - a[0]) - dx * (p[i][1] - a[1])) / L
            if d > dm:
                k, dm = i, d
        if dm <= tol:
            return [a, b]
        return rdp(p[:k + 1])[:-1] + rdp(p[k:])
    if len(ring) < 4:
        return ring
    far = max(range(len(ring)), key=lambda i: (ring[i][0] - ring[0][0]) ** 2 + (ring[i][1] - ring[0][1]) ** 2)
    return rdp(ring[:far + 1])[:-1] + rdp(ring[far:] + [ring[0]])[:-1]


# the city blocks between today's streets: [{ring [[lat, lon]], area_m2}], each block's outer ring simplified to about tol_m
def blocks(fx, mpp=2.0, min_m2=400.0, tol_m=2.5):
    im = land_streets(fx, mpp)
    out = []
    for cells in regions(im, int(min_m2 / (mpp * mpp))):
        ring = simplify(trace(cells), tol_m / mpp)
        if len(ring) < 3:
            continue
        out.append({'ring': [[round(v, 6) for v in from_px(x + 0.5, y + 0.5, mpp)] for x, y in ring], 'area_m2': round(len(cells) * mpp * mpp)})
    return out
