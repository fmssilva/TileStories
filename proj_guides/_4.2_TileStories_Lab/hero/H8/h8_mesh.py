"""H8 step 2: the plain massing of today's city as one height-field mesh on a 4 m grid (pure Python, PIL only).

The built cells: the building footprints of source/osm_buildings.json (h8_fetch.py; each cell its building's height) when that file exists;
otherwise, a fallback from the streets fixture alone: each city block's edge, 22 m deep along its streets, at a default 14 m (perimeter
blocks round courtyards, as Lisbon's are). The fallback is a draft of the massing's look, never the buildings: the README and the record
say which one a render used.

The mesh: a roof quad a built cell (at its height), a wall quad on each edge where a cell meets a lower one; corners shared. Written as
source/massing_geo.json: the corners (latitude, longitude, height above the ground), the faces (corner indices), the source used.
    python h8_mesh.py
"""
import io, json, math, os, sys
from collections import deque
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', 'scripts'))
import osm_section as O

CELL = 4.0          # metres a cell
DEPTH_M = 22.0      # the fallback's built band along a block's streets
DEFAULT_H = 14.0    # the fallback's height


# the built cells and their heights: {(i, j): h}; and which source made them
def built_cells(fx):
    w, h = O.size_m()
    W, H = int(math.ceil(w / CELL)), int(math.ceil(h / CELL))
    src = os.path.join(HERE, 'source', 'osm_buildings.json')
    if os.path.exists(src):
        doc = json.load(io.open(src, encoding='utf-8'))
        hm = Image.new('F', (W, H), 0.0)
        d = ImageDraw.Draw(hm)
        for b in sorted(doc['buildings'], key=lambda b: b['h']):
            d.polygon([O.to_px(a, c, CELL) for a, c in b['r']], fill=float(b['h']))
        px = hm.load()
        return {(i, j): round(px[i, j], 1) for j in range(H) for i in range(W) if px[i, j] > 0}, 'footprints', len(doc['buildings'])
    # the fallback: the land between today's streets, within DEPTH_M of a street or the shore (a breadth-first distance on the grid)
    im = O.land_streets(fx, CELL)
    px = im.load()
    dist = {}
    q = deque()
    for j in range(H):
        for i in range(W):
            if px[i, j] >= 128:
                for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    ii, jj = i + a, j + b
                    if 0 <= ii < W and 0 <= jj < H and px[ii, jj] < 128:
                        dist[(i, j)] = 1
                        q.append((i, j))
                        break
    lim = int(DEPTH_M / CELL)
    while q:
        i, j = q.popleft()
        k = dist[(i, j)]
        if k >= lim:
            continue
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            c = (i + a, j + b)
            if 0 <= c[0] < W and 0 <= c[1] < H and c not in dist and px[c[0], c[1]] >= 128:
                dist[c] = k + 1
                q.append(c)
    return {c: DEFAULT_H for c in dist}, 'blocks', 0


def main():
    fx = O.load_fixture()
    cells, used, nb = built_cells(fx)
    verts, index, faces = [], {}, []

    def v(i, j, z):
        k = (i, j, z)
        if k not in index:
            lat, lon = O.from_px(i, j, CELL)
            index[k] = len(verts)
            verts.append([round(lat, 6), round(lon, 6), z])
        return index[k]
    for (i, j), hh in cells.items():
        faces.append([v(i, j, hh), v(i + 1, j, hh), v(i + 1, j + 1, hh), v(i, j + 1, hh)])
        # a wall on each edge where the neighbour is lower (its two corners at both heights)
        for (a, b), (c0, c1) in (((0, -1), ((i, j), (i + 1, j))), ((1, 0), ((i + 1, j), (i + 1, j + 1))), ((0, 1), ((i + 1, j + 1), (i, j + 1))), ((-1, 0), ((i, j + 1), (i, j)))):
            hn = cells.get((i + a, j + b), 0.0)
            if hn < hh:
                faces.append([v(c0[0], c0[1], hh), v(c1[0], c1[1], hh), v(c1[0], c1[1], hn), v(c0[0], c0[1], hn)])
    out = {'source': used, 'buildings': nb, 'cell_m': CELL, 'credit': '(c) OpenStreetMap contributors, ODbL 1.0',
           'heights': 'footprints: OSM height, else levels x 3.2 m, else 12 m' if used == 'footprints' else 'blocks: a %.0f m band along the streets at %.0f m (a draft of the look, not the buildings)' % (DEPTH_M, DEFAULT_H),
           'verts': verts, 'faces': faces}
    with io.open(os.path.join(HERE, 'source', 'massing_geo.json'), 'w', encoding='utf-8') as f:
        json.dump(out, f, separators=(',', ':'))
    print('[H8] massing from %s: %d cells, %d corners, %d faces' % (used, len(cells), len(verts), len(faces)))


if __name__ == '__main__':
    os.makedirs(os.path.join(HERE, 'source'), exist_ok=True)
    main()
