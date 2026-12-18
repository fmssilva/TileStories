"""mock_map_draft.tsv: a first guess for mock_map.tsv (hand-checked after): every painted part of the 16 final phones (Premium light
phone, Playful light where the screen has no Premium) -> the Unity element of the SAME screen's demo page with the best overlap
(rects in css pt; one vertical offset per phone, the one that overlaps most) -> its kit owner (type, part, variant classes)."""
import json, os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitlib import *
from pair_pages import PAIRS

SKIP_T = {"TsGlint", "TsVolume", "TsScreen", "TsRoughFrame"}
def owners():
    els = load()["code"]["elements"]; block = {}
    for e in els:
        if e.get("sub_kind") == "const" and e["name"] in ("Block", "UssClass", "ItemClass") and e.get("value", "").startswith('"ts-'):
            block.setdefault(e["value"].strip('"'), e["parent"].split(":")[1])
    return block
BLOCK = owners()
def owner(u):
    cls = u["classes"].split()
    if u["type"].startswith("Ts") and u["type"] not in ("TsText", "TsIcon", "TsPressable"):
        return u["type"], "", " ".join(c for c in cls if c.startswith("ts-") and "--" in c)[:80]
    for c in cls:
        m = re.match(r"(ts-[a-z0-9-]+?)__([a-z0-9-]+)$", c)
        if m and m.group(1) in BLOCK: return BLOCK[m.group(1)], m.group(2), " ".join(x for x in cls if x.startswith(c + "--"))
    for c in cls:
        if c in BLOCK: return BLOCK[c], "", " ".join(x for x in cls if x.startswith(c + "--"))
    if u["type"] in ("TsText", "TsIcon", "TsPressable"):
        return u["type"], "", " ".join(c for c in cls if c.startswith("ts-type--") or c.startswith("ts-surface--"))[:80]
    return "?", "", " ".join(c for c in cls if c.startswith("ts-"))[:80]
def iou(a, b):
    x0, y0 = max(a[0], b[0]), max(a[1], b[1]); x1, y1 = min(a[0] + a[2], b[0] + b[2]), min(a[1] + a[3], b[1] + b[3])
    i = max(0, x1 - x0) * max(0, y1 - y0); u = a[2] * a[3] + b[2] * b[3] - i
    return i / u if u > 0 else 0
def main():
    rows = []
    for (fr, k), page in PAIRS.items():
      base = "pl" if os.path.exists(f"{OUT}/phones/mock_{fr}_{k}_pl.json") else "yl"
      seen = set(); n0 = 0
      for lk in [base] + [x for x in ("pl", "pd", "yl", "yd") if x != base]:   # parts drawn only in another look (a look's own notice, track) get their own rows
        if not os.path.exists(f"{OUT}/phones/mock_{fr}_{k}_{lk}.json"): continue
        m = [e for e in json.load(open(f"{OUT}/phones/mock_{fr}_{k}_{lk}.json", encoding="utf-8"))["elements"] if e["w"] * e["h"] >= 64]
        if lk != base: m = [e for e in m if e["key"] not in seen]
        seen |= {e["key"] for e in m}
        if not m: continue
        full = json.load(open(f"{OUT}/unity_after/{page}_{lk}.json"))
        for i_, u in enumerate(full): u["_nth"] = sum(1 for v in full[:i_] if v["type"] == u["type"] and v["name"] == u["name"])
        us = [u for u in full if u["type"] not in SKIP_T and "ts-app" not in u["classes"]
              and (u["type"].startswith("Ts") or "ts-" in u["classes"])]
        U = [(u, [u["x"] / 2, u["y"] / 2, u["w"] / 2, u["h"] / 2]) for u in us]
        best = (0, -1)
        for dy in sorted({0} | {round(r[1] - e["ry"]) for u, r in U for e in m[:6]}):
            s = sum(max((iou([e["rx"], e["ry"] + dy, e["w"], e["h"]], r) for u, r in U), default=0) for e in m)
            if s > best[1]: best = (dy, s)
        dy = best[0]
        for i, e in enumerate(m):
            mr = [e["rx"], e["ry"] + dy, e["w"], e["h"]]
            cand = sorted(((iou(mr, r), j) for j, (u, r) in enumerate(U)), reverse=True)
            sc, j = cand[0] if cand else (0, -1)
            if sc < 0.3:                         # a few pt off: the nearest centre of a like size
                cx, cy = mr[0] + mr[2] / 2, mr[1] + mr[3] / 2; near = []
                for jj, (uu, rr) in enumerate(U):
                    d = ((rr[0] + rr[2] / 2 - cx) ** 2 + (rr[1] + rr[3] / 2 - cy) ** 2) ** 0.5
                    ok = 0.6 <= (rr[2] * rr[3] + 1) / (mr[2] * mr[3] + 1) <= 1.7
                    if ok and d <= max(10, 0.35 * max(mr[2], mr[3])): near.append((d, jj))
                if near: j = min(near)[1]; sc = max(0.3, iou(mr, U[j][1]))
            u, r = U[j] if j >= 0 else ({"type": "", "name": "", "classes": ""}, [0, 0, 0, 0])
            t, part, var = owner(u) if sc >= 0.3 else ("UNMATCHED", "", "")
            nth = u.get("_nth", 0)
            rows.append([f"{fr}{k}-{n0 + i:03d}", f"{fr}/{k}", lk, e["key"], (e["text"] or "")[:30].replace("\t", " "),
                         ",".join(str(round(v)) for v in (e["rx"], e["ry"], e["w"], e["h"])), t, part, var, page, u["type"], u["name"], str(nth),
                         ",".join(str(round(v)) for v in r), f"{sc:.2f}", str(dy)])
        n0 += len(m)
    hdr = ["row", "phone", "look", "mock_key", "mock_text", "mock_rect", "kit_type", "part", "variant", "unity_page", "unity_type", "unity_name", "unity_nth", "unity_rect", "iou", "dy"]
    with open(os.path.join(OUT, "mock_map_draft.tsv"), "w", encoding="utf-8") as f:
        f.write("\t".join(hdr) + "\n"); [f.write("\t".join(r) + "\n") for r in rows]
    import collections
    print(len(rows), collections.Counter(r[6] == "UNMATCHED" for r in rows), {r[1]: r[15] for r in rows})
if __name__ == "__main__": main()
