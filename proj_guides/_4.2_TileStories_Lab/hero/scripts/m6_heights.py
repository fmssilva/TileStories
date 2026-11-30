"""The buildings' heights for Expert's tap on today's city in 3D (round 80 -> 100 % . The map, part 2, _4.10 M6: "the heights on tap"):
from the H8 footprints (hero/H8/source/osm_buildings.json, one Overpass query, (c) OpenStreetMap contributors, ODbL 1.0), only those
whose height is on record in OSM (`height`, or `building:levels` x 3.2 m; never the 12 m default), each as its footprint's centre, its
height in metres and where the height came from. Writes lab_src/src/world/geo-heights-lab.js (data only; world/geo-rise.js reads it).
    python hero/scripts/m6_heights.py
"""
import io, json, os

HERE = os.path.dirname(os.path.abspath(__file__))
LAB = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(LAB, 'hero', 'H8', 'source', 'osm_buildings.json')
OUT = os.path.join(LAB, 'lab_src', 'src', 'world', 'geo-heights-lab.js')


def main():
    d = json.load(io.open(SRC, encoding='utf-8'))
    rows = []
    for b in d['buildings']:
        if b['hs'] == 'default':
            continue
        r = b['r'][:-1] if b['r'][0] == b['r'][-1] else b['r']
        la = sum(p[0] for p in r) / len(r)
        lo = sum(p[1] for p in r) / len(r)
        rows.append([round(la, 5), round(lo, 5), b['h'], 'h' if b['hs'] == 'height' else 'l'])
    doc = {'source': 'H8 footprints: ' + d['query'], 'osm_base': d['osm_base'], 'rule': d['heights'] + ' (the 12 m default left out)', 'b': rows}
    js = ('/* The Lab section\'s buildings with a height on record (round 80 -> 100 % . The map, part 2, _4.10 M6: Expert\'s heights on tap),\n'
          '   written by hero/scripts/m6_heights.py from the H8 footprints (one Overpass query, (c) OpenStreetMap contributors, ODbL 1.0): each\n'
          '   [lat, lon, height m, "h" OSM height or "l" levels x 3.2 m]. Data only: world/geo-rise.js reads it. Unity: the heights come with the\n'
          '   massing meshes (MapLayerAsset), later from the DGT LiDAR. */\n'
          'var GEO_HEIGHTS_LAB=' + json.dumps(doc, ensure_ascii=False, separators=(',', ':')) + ';\n')
    io.open(OUT, 'w', encoding='utf-8', newline='\n').write(js)
    print('[M6] %d buildings with a height on record, %d bytes' % (len(rows), len(js)))


if __name__ == '__main__':
    main()
