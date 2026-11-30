"""The static maps of today's city (round 80 % . The map, _4.10 M13, M14), drawn ourselves from the open map data (no tiles, no key, no
network): the Lab section's streets, coastline and named places (lab_src/src/world/geo-osm-lab.js, one Overpass query, (c) OpenStreetMap
contributors, ODbL 1.0), plus the building footprints when hero/H8/source/osm_buildings.json exists. Each map carries its credit.
- map_city_lab.png (light), _dark, _treasure (Fun's treasure map), _treasure_dark (its dark form): the whole section and the strip east
  of it to the Praca do Comercio (CITY_BOX), for Today's city screen (M13), with no street names: the page draws Expert's names and Fun's
  three big ones over it (world/city-screen.js), from the same fixture;
- map_today_<place>.png (light), _dark: a window around each place's spot today, for the card's Today Map (M14).
The pins, You and the band are drawn by the page over the image (world/geo-way-plan.js geoMapPx reads each record's bbox and size).
    python hero/scripts/m13_static_maps.py      (writes lab_src/assets/media/map_*.png and prints each map's bbox)
"""
import io, json, math, os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import osm_section as O

OUT = os.path.join(O.LAB, 'lab_src', 'assets', 'media')
BUILDINGS = [os.path.join(O.LAB, 'hero', 'H8', 'source', f) for f in ('osm_buildings.json', 'osm_buildings_east.json')]
CITY_BOX = (38.6995, -9.1570, 38.7150, -9.1320)  # the section's box and the strip east of it (the fixture's second query), and the river
# south of it to keep the phone's map tall enough for its pins, names and band (only water there)
SS = 2  # drawn at twice the size, then reduced (smooth edges)
FONT = 'C:/Windows/Fonts/segoeui.ttf'
FONT_B = 'C:/Windows/Fonts/segoeuib.ttf'
FONT_T = 'C:/Windows/Fonts/georgiai.ttf'
# the looks: land, water, buildings, a street's casing and fill (by class), the places' names, the credit's backing
LOOKS = {
    'light': dict(land=(242, 238, 230), water=(180, 210, 230), bld=(226, 219, 207), cas=(206, 198, 186), st={1: (247, 226, 160), 2: (255, 255, 255), 3: (255, 255, 255)}, txt=(96, 100, 110), plate=(255, 255, 255, 200)),
    'dark': dict(land=(30, 35, 46), water=(34, 62, 88), bld=(44, 50, 63), cas=(18, 22, 30), st={1: (110, 96, 58), 2: (74, 84, 101), 3: (66, 75, 90)}, txt=(170, 180, 195), plate=(20, 24, 32, 200)),
    'treasure': dict(land=(239, 222, 178), water=(160, 192, 180), bld=(226, 204, 152), cas=(150, 108, 60), st={1: (122, 82, 48), 2: (140, 98, 58), 3: (150, 108, 64)}, txt=(108, 70, 38), plate=(239, 222, 178, 220)),
    # the treasure map at night: dark parchment, the inked lines light (its rose and frame the same ink)
    'treasure_dark': dict(land=(54, 42, 30), water=(30, 50, 56), bld=(70, 55, 38), cas=(196, 156, 98), st={1: (214, 176, 112), 2: (190, 152, 96), 3: (172, 138, 88)}, txt=(226, 200, 150), plate=(54, 42, 30, 220)),
}


# the places' spots (each Lab place's spot today and its painted spot), from the Lab's own fit
def spots():
    js = subprocess.run(['node', os.path.join(os.path.dirname(os.path.abspath(__file__)), 'm13_spots.js')], capture_output=True, text=True, check=True).stdout
    return json.loads(js)


def buildings():
    out = []
    for f in BUILDINGS:
        if os.path.exists(f):
            out += json.load(io.open(f, encoding='utf-8')).get('buildings', [])
    return out


# one map: the box (south, west, north, east) at w px wide, in a look -> an RGB image (the credit drawn on it)
def draw(fx, blds, box, w, look, names=True):
    L = LOOKS[look]
    tr = look.startswith('treasure')
    lat0 = (box[0] + box[2]) / 2
    ke = O.R * math.pi / 180 * math.cos(math.radians(lat0))
    kn = O.R * math.pi / 180
    wm, hm = (box[3] - box[1]) * ke, (box[2] - box[0]) * kn
    h = int(round(w * hm / wm))
    W, H, mpp = w * SS, h * SS, wm / (w * SS)
    px = lambda lat, lon: ((lon - box[1]) * ke / mpp, (box[2] - lat) * kn / mpp)
    im = Image.new('RGB', (W, H), L['water'])
    d = ImageDraw.Draw(im, 'RGBA')
    sh = [px(a, b) for a, b in fx['shore']]
    # the land: north of today's coastline (extended past the box's sides along the coast's ends)
    d.polygon([(-W, sh[0][1])] + sh + [(2 * W, sh[-1][1]), (2 * W, -H), (-W, -H)], fill=L['land'])
    for b in blds:
        d.polygon([px(a, c) for a, c in b['r']], fill=L['bld'])
    for k, extra in ((3, 0), (2, 0), (1, 0)):
        for st in fx['streets']:
            if st['c'] != k:
                continue
            p = [px(a, b) for a, b in st['p']]
            if len(p) > 1:
                d.line(p, fill=L['cas'], width=int(O.STREET_M[k] / mpp * 0.9 + 2 * SS), joint='curve')
    for k in (3, 2, 1):
        for st in fx['streets']:
            if st['c'] != k:
                continue
            p = [px(a, b) for a, b in st['p']]
            if len(p) > 1:
                d.line(p, fill=L['st'][k], width=max(SS, int(O.STREET_M[k] / mpp * 0.9)), joint='curve')
    # the streets' names, along each named street's longest straight stretch on the map (the main ones first, each name once)
    fs = ImageFont.truetype(FONT_T if tr else FONT_B, 11 * SS)
    seen, boxes = set(), []
    best = {}
    for st in fx['streets']:
        p = [px(a, b) for a, b in st['p']]
        for i in range(len(p) - 1):
            (x0, y0), (x1, y1) = p[i], p[i + 1]
            L0 = math.hypot(x1 - x0, y1 - y0)
            mx, my = (x0 + x1) / 2, (y0 + y1) / 2
            if 40 * SS < mx < W - 40 * SS and 20 * SS < my < H - 30 * SS and L0 > best.get(st['n'], (0,))[0]:
                best[st['n']] = (L0, st['c'], x0, y0, x1, y1)
    for n, (L0, c, x0, y0, x1, y1) in (sorted(best.items(), key=lambda kv: (kv[1][1], -kv[1][0])) if names else []):
        tw = d.textlength(n, font=fs)
        if not n or tw > L0 * 1.6:
            continue
        ang = math.degrees(math.atan2(y1 - y0, x1 - x0))
        if ang > 90: ang -= 180
        if ang < -90: ang += 180
        mx, my = (x0 + x1) / 2, (y0 + y1) / 2
        bx = (mx - tw / 2 - 4, my - 10 * SS, mx + tw / 2 + 4, my + 10 * SS)
        if any(not (bx[2] < q[0] or bx[0] > q[2] or bx[3] < q[1] or bx[1] > q[3]) for q in boxes):
            continue
        boxes.append(bx)
        t = Image.new('RGBA', (int(tw) + 8 * SS, 20 * SS), (0, 0, 0, 0))
        td = ImageDraw.Draw(t)
        td.text((4 * SS, 2 * SS), n, font=fs, fill=L['txt'], stroke_width=2 * SS, stroke_fill=L['land'])
        t = t.rotate(-ang, expand=True, resample=Image.BICUBIC)
        im.paste(t, (int(mx - t.width / 2), int(my - t.height / 2)), t)
    d = ImageDraw.Draw(im, 'RGBA')
    # the named places (lookouts, churches): a small dot and the name, the map's own landmarks; a name that would cross another (or a
    # street's) is left out, so a busy corner stays readable
    f = ImageFont.truetype(FONT_T if tr else FONT, 11 * SS)
    for q in fx['places']:
        x, y = px(q['at'][0], q['at'][1])
        if 0 <= x < W and 0 <= y < H and q.get('n'):
            bx = (x - 3 * SS, y - 8 * SS, x + 8 * SS + d.textlength(q['n'], font=f), y + 8 * SS)
            if bx[2] > W - 4 * SS or any(not (bx[2] < o[0] or bx[0] > o[2] or bx[3] < o[1] or bx[1] > o[3]) for o in boxes):
                continue
            boxes.append(bx)
            d.ellipse((x - 2.5 * SS, y - 2.5 * SS, x + 2.5 * SS, y + 2.5 * SS), fill=L['txt'])
            d.text((x + 5 * SS, y - 7 * SS), q['n'], font=f, fill=L['txt'])
    if tr:
        # Fun's treasure map: an inked frame and a compass rose
        d.rectangle((6 * SS, 6 * SS, W - 6 * SS, H - 6 * SS), outline=L['cas'], width=3 * SS)
        cx0, cy0, r = 46 * SS, 52 * SS, 26 * SS
        for a in range(4):
            t = a * math.pi / 2
            d.polygon([(cx0 + r * math.sin(t), cy0 - r * math.cos(t)), (cx0 + 6 * SS * math.sin(t + math.pi / 2), cy0 - 6 * SS * math.cos(t + math.pi / 2)),
                       (cx0, cy0), (cx0 + 6 * SS * math.sin(t - math.pi / 2), cy0 - 6 * SS * math.cos(t - math.pi / 2))], fill=L['cas'] if a else (170, 50, 40))
        d.text((cx0 - 5 * SS, cy0 - r - 18 * SS), 'N', font=ImageFont.truetype(FONT_B, 13 * SS), fill=L['cas'])
    # the credit, on the image (ODbL)
    fc = ImageFont.truetype(FONT, 11 * SS)
    cr = '(c) OpenStreetMap contributors'.replace('(c)', '\u00a9')
    tw = d.textlength(cr, font=fc)
    d.rectangle((W - tw - 14 * SS, H - 20 * SS, W, H), fill=L['plate'])
    d.text((W - tw - 7 * SS, H - 18 * SS), cr, font=fc, fill=L['txt'])
    return im.resize((w, h), Image.LANCZOS), h


def main():
    fx = O.load_fixture()
    blds = buildings()
    sp = spots()
    os.makedirs(OUT, exist_ok=True)
    made = {}
    box = CITY_BOX
    for look in ('light', 'dark', 'treasure', 'treasure_dark'):
        im, h = draw(fx, blds, box, 1200, look, names=False)
        name = 'map_city_lab' + ('' if look == 'light' else '_' + look) + '.png'
        im.save(os.path.join(OUT, name), optimize=True)
        made[name] = {'bbox': list(box), 'w': 1200, 'h': h, 'bytes': os.path.getsize(os.path.join(OUT, name))}
    # a place's window: 640 m by 400 m round its spot today
    for p in sp['places']:
        lat, lon = p['today']['lat'], p['today']['lon']
        dl, dn = 320 / (O.R * math.pi / 180 * math.cos(math.radians(lat))), 200 / (O.R * math.pi / 180)
        b = [round(lat - dn, 6), round(lon - dl, 6), round(lat + dn, 6), round(lon + dl, 6)]
        for look in ('light', 'dark'):
            im, h = draw(fx, blds, b, 720, look)
            name = 'map_today_' + p['id'] + ('' if look == 'light' else '_dark') + '.png'
            im.save(os.path.join(OUT, name), optimize=True)
            made[name] = {'bbox': b, 'w': 720, 'h': h, 'bytes': os.path.getsize(os.path.join(OUT, name))}
    print(json.dumps(made, indent=1))
    print('[M13] %d maps, %d footprints' % (len(made), len(blds)))


if __name__ == '__main__':
    main()
