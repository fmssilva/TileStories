"""mock_map.tsv = mock_map_draft.tsv + the owner component of every part (the smallest kit component around the matched Unity element)
+ parts the draft left unmatched take their enclosing mapped part's Unity instance ("inside") + the hand rows of mock_map_hand.tsv
(row -> unity_type/unity_name/unity_nth/kit_type/status/note; status "not built" = the demo page builds no such instance)."""
import csv, json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitlib import *

LEAF = {"TsText", "TsIcon", "TsPressable", "VisualElement", "TsGlint", "TsVolume", "TsRoughFrame", "TsScreen", "Label", "Image", "TsHalo", "TsRing", "TsVeil", "TsLight"}
def rect(s): return [float(v) for v in s.split(",")]
def inside(a, b, slack=3): return a[0] >= b[0] - slack and a[1] >= b[1] - slack and a[0] + a[2] <= b[0] + b[2] + slack and a[1] + a[3] <= b[1] + b[3] + slack
def main():
    rows = list(csv.DictReader(open(os.path.join(OUT, "mock_map_draft.tsv"), encoding="utf-8"), delimiter="\t"))
    hand = {}
    hp = os.path.join(OUT, "mock_map_hand.tsv")
    if os.path.exists(hp):
        for h in csv.DictReader(open(hp, encoding="utf-8"), delimiter="\t"): hand[h["row"]] = h
    cache = {}
    def U(page, lk):
        k = (page, lk)
        if k not in cache: cache[k] = json.load(open(os.path.join(OUT, "unity_after", f"{page}_{lk}.json")))
        return cache[k]
    def find(page, lk, t, n, nth):
        same = [u for u in U(page, lk) if u["type"] == t and u["name"] == n]
        return same[int(nth)] if same and int(nth) < len(same) else None
    for r in rows:
        r["status"] = "matched" if r["kit_type"] != "UNMATCHED" else ""
        r["note"] = ""
    for r in rows:                                   # unmatched: the enclosing matched mock part's Unity instance
        if r["status"]: continue
        mr = rect(r["mock_rect"]); par = None
        for q in rows:
            if q is r or q["phone"] != r["phone"] or q["status"] != "matched": continue
            qr = rect(q["mock_rect"])
            if inside(mr, qr) and (par is None or qr[2] * qr[3] < rect(par["mock_rect"])[2] * rect(par["mock_rect"])[3]): par = q
        if par:
            for k in ("unity_type", "unity_name", "unity_nth", "unity_rect", "kit_type", "variant"): r[k] = par[k]
            r["part"] = "(inside " + par["row"] + ")"; r["status"] = "inside"
        else: r["status"] = "not built"; r["kit_type"] = "?"
    for r in rows:
        h = hand.get(r["row"])
        if h:
            for k, v in h.items():
                if k not in ("row", "owner") and v != "": r[k] = v
            if h.get("status") == "not built": r["unity_type"] = r["unity_name"] = r["unity_rect"] = ""; r["unity_nth"] = "0"
    for r in rows:                                   # the owner component: the smallest non-leaf kit element around the instance
        r["owner"] = r["kit_type"]
        if r["status"] == "not built" or not r["unity_type"]: continue
        lk = r["look"]; u = find(r["unity_page"], lk, r["unity_type"], r["unity_name"], r["unity_nth"])
        if not u: continue
        ur = [u["x"], u["y"], u["w"], u["h"]]; best = None
        if u["type"] not in LEAF: best = u
        else:
            for c in U(r["unity_page"], lk):
                if c["type"] in LEAF or "ts-app" in c["classes"]: continue
                cr = [c["x"], c["y"], c["w"], c["h"]]
                if inside(ur, cr, 2) and (best is None or cr[2] * cr[3] < best["w"] * best["h"]): best = c
        if best: r["owner"] = best["type"] if best["type"].startswith("Ts") or best["type"].endswith("View") else r["kit_type"]
    KEYKIT = {"hand": "TsRoughFrame", "cg": "TsGlint", "cstar": "TsComet", "comet.handC": "TsComet", "cometG": "TsComet"}
    for r in rows:                                   # Playful-only parts (hand line, glint, comet star): judged in their enclosing part's section
        if r["kit_type"] not in ("?", "UNMATCHED", "") and r["owner"] not in ("?", ""): continue
        mr = rect(r["mock_rect"]); par = None
        for q in rows:
            if q is r or q["phone"] != r["phone"] or q["kit_type"] in ("?", "UNMATCHED", "") or q["owner"] in ("?", ""): continue
            qr = rect(q["mock_rect"])
            if inside(mr, qr, 6) and qr[2] * qr[3] >= mr[2] * mr[3] and q["mock_key"].strip() not in KEYKIT and (par is None or qr[2] * qr[3] < rect(par["mock_rect"])[2] * rect(par["mock_rect"])[3]): par = q
        if r["mock_key"].strip() == "hand":          # a hand line outlines the part inside it: the biggest mapped part it holds
            held = [q for q in rows if q is not r and q["phone"] == r["phone"] and q["mock_key"].strip() not in KEYKIT and q["kit_type"] not in ("?", "UNMATCHED", "")
                    and not q["owner"].startswith("(") and inside(rect(q["mock_rect"]), mr, 8) and rect(q["mock_rect"])[2] * rect(q["mock_rect"])[3] >= 0.4 * mr[2] * mr[3]]
            if held: par = max(held, key=lambda q: rect(q["mock_rect"])[2] * rect(q["mock_rect"])[3])
        kit = KEYKIT.get(r["mock_key"].strip())
        if r["owner"] not in ("?", "") and r["kit_type"] in ("?", ""): r["kit_type"] = kit or r["owner"]
        elif par:
            r["owner"] = par["owner"]; r["kit_type"] = kit or par["kit_type"]
            if r["status"] != "matched": r["part"] = "(inside " + par["row"] + ")"; r["status"] = par["status"] if par["status"] == "not built" else "inside"
            for k in ("unity_type", "unity_name", "unity_nth", "unity_rect", "variant"):
                if r["status"] == "inside": r[k] = par[k]
        elif kit: r["kit_type"] = r["owner"] = kit
    for r in rows:                                   # the era keys' scroll is the sub-row's own
        if r["owner"] == "ScrollView": r["owner"] = "SubRowView"
    for r in rows:                                   # a hand owner wins (the section the part is judged in)
        h = hand.get(r["row"])
        if h and h.get("owner"): r["owner"] = h["owner"]
    cols = ["row", "phone", "look", "mock_key", "mock_text", "mock_rect", "owner", "kit_type", "part", "variant", "unity_page", "unity_type", "unity_name", "unity_nth", "unity_rect", "iou", "dy", "status", "note"]
    with open(os.path.join(OUT, "mock_map.tsv"), "w", encoding="utf-8") as f:
        f.write("\t".join(cols) + "\n")
        for r in rows: f.write("\t".join(str(r.get(c, "")).replace("\t", " ") for c in cols) + "\n")
    import collections
    print(len(rows), collections.Counter(r["status"] for r in rows)); print(collections.Counter(r["owner"] for r in rows).most_common())
if __name__ == "__main__": main()
