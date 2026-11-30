"""Validate the kit's JSON against the M1 kit's schemas (proj_guides/_6.3_M1_Data_Kit/schemas), plus the kit's own checks:
id = file name, every place in wall.json place_order once, positions inside their section. Needs jsonschema + referencing."""
import glob, json, os, sys
from jsonschema import Draft202012Validator
from referencing import Registry, Resource

KIT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SCH = os.path.join(os.path.dirname(KIT), "_6.3_M1_Data_Kit", "schemas")
reg = Registry()
schemas = {}
for p in glob.glob(os.path.join(SCH, "*.schema.json")):
    s = json.load(open(p, encoding="utf-8"))
    reg = reg.with_resource(os.path.basename(p), Resource.from_contents(s))
    schemas[os.path.basename(p)] = s
bad = 0


def check(path, schema):
    global bad
    d = json.load(open(path, encoding="utf-8"))
    errs = sorted(Draft202012Validator(schemas[schema], registry=reg).iter_errors(d), key=lambda e: list(e.absolute_path))
    for e in errs[:8]:
        print(f"  {os.path.relpath(path, KIT)}: {'/'.join(map(str, e.absolute_path))}: {e.message[:160]}")
    bad += len(errs)
    return d


wall = check(os.path.join(KIT, "wall.json"), "wall.schema.json")
secs = {}
for p in glob.glob(os.path.join(KIT, "zones", "*.json")):
    z = check(p, "zone.schema.json")
    assert z["id"] == os.path.basename(p)[:-5]
    secs[z["id"]] = z["shape"]["knots"]
ids = []
for p in sorted(glob.glob(os.path.join(KIT, "places", "*.json"))):
    d = check(p, "place.schema.json")
    assert d["id"] == os.path.basename(p)[:-5], p
    ids.append(d["id"])
    x, y = d["position"]["x"], d["position"]["y"]
    assert any(k[0][0] <= x <= k[1][0] and 0 <= y <= 114 for k in secs.values()), (p, x, y)
check(os.path.join(KIT, "fallback_v1", "places", "paco_da_ribeira.json"), "place.schema.json")
check(os.path.join(KIT, "media", "pois", "paco_da_ribeira.json"), "media.schema.json")
assert sorted(ids) == sorted(wall["place_order"]) and len(set(wall["place_order"])) == len(ids)
print(f"{len(ids)} places, {len(secs)} sections; schema errors: {bad}")
sys.exit(1 if bad else 0)
