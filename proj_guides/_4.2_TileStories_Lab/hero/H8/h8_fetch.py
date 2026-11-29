"""H8 step 1: today's building footprints of the Lab section, from one Overpass API query (OpenStreetMap, ODbL 1.0).

The section is the Lab photo's (the riverfront round the Igreja de Sao Paulo, Santos to the Corpo Santo): the same bounding box as the
streets fixture (lab_src/src/world/geo-osm-lab.js). One query, made once; its answer is kept simplified in source/osm_buildings.json
(each footprint's ring at five decimals, its height in metres: OSM `height`, else `building:levels` x 3.2 m, else 12 m, marked).

No key, no account, no paid service. A polite generic User-Agent, no personal details. Run again only when the section changes:
    python h8_fetch.py [endpoint]  (writes source/osm_buildings.json; the main endpoint, or a mirror when it answers 502)
"""
import io, json, os, sys, time, urllib.parse, urllib.request

HERE = os.path.dirname(os.path.abspath(__file__))
BBOX = (38.7035, -9.1570, 38.7150, -9.1395)  # south, west, north, east: the streets fixture's own box
QUERY = '[out:json][timeout:90];way[building](%s,%s,%s,%s);out tags geom;' % BBOX
URL = sys.argv[1] if len(sys.argv) > 1 else 'https://overpass-api.de/api/interpreter'  # a mirror may be named when the main server is busy
LEVEL_M, UNKNOWN_M = 3.2, 12.0


# the height of a footprint in metres and where it came from (height, levels or the default)
def height_of(tags):
    h = str(tags.get('height', '')).replace('m', '').replace(',', '.').strip()
    try:
        if h:
            return round(float(h), 1), 'height'
    except ValueError:
        pass
    lv = str(tags.get('building:levels', '')).replace(',', '.').strip()
    try:
        if lv:
            return round(float(lv) * LEVEL_M, 1), 'levels'
    except ValueError:
        pass
    return UNKNOWN_M, 'default'


def main():
    req = urllib.request.Request(URL, data=urllib.parse.urlencode({'data': QUERY}).encode(),
                                 headers={'User-Agent': 'TileStories-Lab-prototype/1.0 (museum research prototype)'})
    t0 = time.time()
    raw = urllib.request.urlopen(req, timeout=120).read()
    js = json.loads(raw)
    out = []
    for el in js.get('elements', []):
        g = el.get('geometry') or []
        if el.get('type') != 'way' or len(g) < 4:
            continue
        h, src = height_of(el.get('tags', {}))
        out.append({'id': 'way/%d' % el['id'], 'h': h, 'hs': src, 'r': [[round(p['lat'], 5), round(p['lon'], 5)] for p in g]})
    doc = {'query': 'Overpass API, one query: ' + QUERY, 'osm_base': js.get('osm3s', {}).get('timestamp_osm_base', ''),
           'credit': '(c) OpenStreetMap contributors, ODbL 1.0 (openstreetmap.org/copyright)', 'bbox': BBOX,
           'heights': 'height, else building:levels x %.1f m, else %.0f m' % (LEVEL_M, UNKNOWN_M), 'buildings': out}
    os.makedirs(os.path.join(HERE, 'source'), exist_ok=True)
    with io.open(os.path.join(HERE, 'source', 'osm_buildings.json'), 'w', encoding='utf-8') as f:
        json.dump(doc, f, separators=(',', ':'))
    n = {k: sum(1 for b in out if b['hs'] == k) for k in ('height', 'levels', 'default')}
    print('[H8] %d footprints (%d KB raw, %.1f s): heights %s' % (len(out), len(raw) // 1024, time.time() - t0, n))


if __name__ == '__main__':
    sys.exit(main())
