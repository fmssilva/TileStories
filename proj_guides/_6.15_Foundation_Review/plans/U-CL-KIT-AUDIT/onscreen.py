"""onscreen_types.tsv: every Unity type that is drawn inside a mapped mock part's instance on its paired demo page (the part itself and
everything inside it), with the map rows that show it.  A type listed here appears on a final mock screen: its verdict may never be «sem maquete»."""
import csv, json, os, collections
OUT = os.path.dirname(os.path.abspath(__file__))
rows = list(csv.DictReader(open(os.path.join(OUT, "mock_map.tsv"), encoding="utf-8"), delimiter="\t"))
cache = {}
def U(page, lk):
    k = (page, lk)
    if k not in cache:
        p = os.path.join(OUT, "unity_after", f"{page}_{lk}.json"); cache[k] = json.load(open(p)) if os.path.exists(p) else []
    return cache[k]
def inside(a, b, s=2): return a[0] >= b[0] - s and a[1] >= b[1] - s and a[0] + a[2] <= b[0] + b[2] + s and a[1] + a[3] <= b[1] + b[3] + s
types = collections.defaultdict(set)
for r in rows:
    if r["status"] not in ("matched", "inside") or not r["unity_rect"]: continue
    ur = [float(v) for v in r["unity_rect"].split(",")]
    for u in U(r["unity_page"], r["look"]):
        if u["w"] < 2 or u["h"] < 2: continue
        if inside([u["x"], u["y"], u["w"], u["h"]], ur): types[u["type"]].add(r["row"])
    types[r["owner"]].add(r["row"]); types[r["kit_type"]].add(r["row"])
EXTRA = {"TsRoughFrame": "the Playful hand line on every yl/yd final phone (the rect list records few frames)",
         "TsReadAlong": "chat0-037 read-along (drawn inside the TsBubble words)", "TsMediaFrame": "item0/1 thumbs (TsMediaFrame.Thumb, static)",
         "TsBadge": "parts0-004, chat0-011 place tag (not built)", "TsShowFrame": "parts0-019 corner marks (not built)",
         "TsPeriodKey": "bars2 / media era keys (SubRowView keys wear it)", "TsChipRow": "chat0-038 the suggestion strip (V11 chat demo cell uses TsChipRow)"}
SHOWN_IN = {"TsRoughFrame": ["bars0-000", "item0-028", "cards0-030", "alerts0-013"], "TsReadAlong": ["chat0-037"], "TsMediaFrame": ["item0-034", "item1-034"],
            "TsPeriodKey": ["bars2-019", "bars2-020", "bars2-021"], "TsBadge": ["parts0-004", "chat0-011"], "TsShowFrame": ["parts0-019"], "TsChipRow": ["chat0-038", "chat0-039", "chat0-043"]}
for t, why in EXTRA.items():
    types[t].add("(" + why + ")")
    for i in SHOWN_IN.get(t, []): types[t].add(i)
with open(os.path.join(OUT, "onscreen_types.tsv"), "w", encoding="utf-8") as f:
    f.write("type\tparts\texample_rows\n")
    for t, s in sorted(types.items()):
        if t and t != "?": f.write(f"{t}\t{len(s)}\t{','.join(sorted(s)[:6])}\n")
print(len(types)); print(sorted(t for t in types))
