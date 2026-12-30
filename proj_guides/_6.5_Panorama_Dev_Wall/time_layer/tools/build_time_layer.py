"""Build the time-layer draft: every wall POI + city POIs beyond the wall, with lifecycle events, states per year,
positions on the panel (wall, sky band, river band, edge pins), eras, events, people and styles.

Inputs : allpois/panorama_all_pois.json, time/wall_wd_match.json, time/wd_curated.json, time_curated.py, geo_to_wall.py
Outputs: time/out/time_layer.json, time_layer_places.csv, state_counts.csv
"""
import json, csv, re, sys, os
sys.path.insert(0, "/home/claude/scripts")
import numpy as np
import time_curated as C
from geo_to_wall import Fit, load_pairs, loo

OUT = "/home/claude/time/out"; os.makedirs(OUT, exist_ok=True)
ALL = json.load(open("/home/claude/allpois/panorama_all_pois.json"))["pois"]
MATCH = {o["site_id"]: o for o in json.load(open("/home/claude/time/wall_wd_match.json"))}
WDC = json.load(open("/home/claude/time/wd_curated.json"))
PANEL_YEAR = 1700

BEGIN = {"built_start"}
STANDING = {"built", "built_end", "opened", "founded", "rebuilt", "restored", "extended", "altered", "function_change", "listed", "renamed",
            "event", "taken", "survived", "refounded", "moved", "superseded", "always", "attested"}
DAMAGED = {"damaged"}
RUIN = {"ruin", "rediscovered"}
GONE = {"destroyed", "demolished", "gone", "closed", "replaced"}
ALL_TYPES = BEGIN | STANDING | DAMAGED | RUIN | GONE
DAMAGE_SHOWS_YEARS = 25    # ASSUNÇÃO: a damage badge stays this long when nothing later is known


def ev(year, typ, note, evidence, approx=False, source=None):
    assert typ in ALL_TYPES, typ
    e = dict(year=int(year), type=typ, note=note, evidence=evidence)
    if approx: e["approx"] = True
    if source: e["source"] = source
    return e


def state_at(life, year, kind):
    """Return (state, evidence). States: not_yet | unknown_before | under_construction | standing | damaged | ruin | gone | fate_unknown."""
    life = sorted(life, key=lambda e: (e["year"], 0 if e["type"] in BEGIN else 1))
    first = life[0]
    if year < first["year"]:
        # wall POIs whose first fact is the panel: we know they stood by c.1700, not since when
        return ("unknown_before", first["evidence"]) if first["type"] == "attested" else ("not_yet", first["evidence"])
    cur, evd, since = None, None, None
    for e in life:
        if e["year"] > year: break
        t = e["type"]
        if t in BEGIN: cur = "under_construction"
        elif t in GONE: cur = "gone"
        elif t in RUIN: cur = "ruin"
        elif t in DAMAGED: cur = "damaged"
        elif t in STANDING:
            if cur in ("gone",) and t in ("event", "listed", "renamed", "survived"): pass
            elif cur == "ruin" and t in ("function_change", "event", "listed"): pass   # a ruin turned museum stays a ruin
            else: cur = "standing"
        evd, since = e["evidence"], e["year"]
    if cur == "damaged" and year - since > DAMAGE_SHOWS_YEARS: cur = "standing"
    if kind == "wall" and cur in ("standing", "damaged") and life[-1]["year"] <= 1755 and year > 1755 + DAMAGE_SHOWS_YEARS:
        return "fate_unknown", "none"
    return cur, evd


def wall_places():
    out = []
    for p in ALL:
        sid = p["site_id"]; m = MATCH.get(sid, {}).get("match"); rule = MATCH.get(sid, {}).get("match_rule", "none")
        life = [ev(PANEL_YEAR, "attested", "Representado no Grande Panorama (c. 1700)", "panel", approx=True)]
        b = p.get("badge_1755")
        if b == "destroyed": life.append(ev(1755, "destroyed", "Terramoto de 1755", "kit"))
        elif b == "partial_damage": life.append(ev(1755, "damaged", "Terramoto de 1755", "kit"))
        wd_qid = None
        if m and "successor" not in rule:
            wd_qid = m["qid"]
            if m.get("inception") and int(m["inception"][:4]) < PANEL_YEAR and sid not in C.WALL_LIFE:
                life.append(ev(int(m["inception"][:4]), "built", "Inception (Wikidata)", "wd", source=wd_qid))
            if m.get("ended") and sid not in C.WALL_LIFE:
                life.append(ev(int(m["ended"][:4]), "gone", "End (Wikidata)", "wd", source=wd_qid))
        if wd_qid and not (m.get("ended")) and b != "destroyed" and sid not in C.WALL_LIFE:
            life.append(ev(2026, "attested", f"Existe hoje: registo Wikidata sem data de fim{' (património: ' + m['heritage'] + ')' if m.get('heritage') else ''}", "wd", source=wd_qid))
        for y, t, n, e, a in C.WALL_LIFE.get(sid, []):
            if t in ("destroyed", "damaged") and y == 1755: life = [x for x in life if not (x["year"] == 1755 and x["type"] in ("destroyed", "damaged"))]
            life.append(ev(y, t, n, e, a, source=wd_qid if e == "wd" else None))
        life.sort(key=lambda e: e["year"])
        # the panel attests the place stood c.1700: an earlier "built" makes the attested line redundant as a start
        out.append(dict(id=p["id"], kind="wall", site_id=sid, name=p["name_pt"], category=p["category"], level=p["level"],
                        position=dict(band="wall", x_cm=p["panel_cm"]["cx"], y_cm=p["panel_cm"]["cy"], how="panel (site polygon)"),
                        wikidata=wd_qid, wikidata_match=rule if wd_qid else None,
                        successor_wikidata=(m["qid"] if m and "successor" in rule else None),
                        lifecycle=life, curated=sid in C.WALL_LIFE))
    return out


def city_places(fit):
    out = []
    for pid, name, cat, kind, style, life, coord, wd_label in C.CITY:
        wd = WDC.get(wd_label) if wd_label else None
        if wd: lat, lon, src, qid = wd["lat"], wd["lon"], "wikidata", wd["item"].split("/")[-1]
        elif coord: (lat, lon), src, qid = coord, "ASSUNÇÃO (approx. ~100 m)", None
        else: raise SystemExit(f"no position for {pid}")
        pos = fit.project(lon, lat)
        if pos["band"] == "edge_east": pos["x"] = 2393.4
        L = [ev(y, t, n, e, a, source=qid if e == "wd" else None) for y, t, n, e, a in life]
        out.append(dict(id="city_" + pid, kind="city", name=name, category=cat, place_kind=kind, style=style,
                        position=dict(band=pos["band"], x_cm=round(pos["x"], 1), y_cm=round(pos["y"], 1), km_beyond=pos.get("km_beyond"),
                                      along_river_m=round(pos["s"]), inland_m=round(pos["d"]), how="geo->panel fit (see study §4)"),
                        geo=dict(lat=round(lat, 5), lon=round(lon, 5), source=src), wikidata=qid, lifecycle=sorted(L, key=lambda e: e["year"]),
                        level=1 if kind in ("bridge", "district", "landscape") else 2))
    return out


def main():
    pairs = load_pairs(); fit = Fit(pairs); rx, ry = loo(pairs)
    W, CI = wall_places(), city_places(Fit(pairs))
    places = W + CI
    ids = {p["id"] for p in places}
    assert len(ids) == len(places), "duplicate ids"
    # referential checks
    bad = [(pp[0], r) for pp in C.PEOPLE for r in pp[6] if r not in ids] + [(e[2], e[5]) for e in C.EVENTS if e[5] and e[5] not in ids]
    assert not bad, bad
    # years grid and counts
    years = sorted(set(list(range(1100, 2030, 10)) + [-100, 100, 500, 800, 1147, 1373, 1500, 1640, 1700, 1754, 1755, 1756, 1834, 1910, 1974, 1998, 2026]))
    states = ["not_yet", "unknown_before", "under_construction", "standing", "damaged", "ruin", "gone", "fate_unknown"]
    counts = []
    for y in years:
        c = {s: 0 for s in states}
        for p in places:
            s, _ = state_at(p["lifecycle"], y, p["kind"]); c[s] += 1
        counts.append(dict(year=y, **c))
    for p in places:
        p["state_at"] = {str(y): state_at(p["lifecycle"], y, p["kind"])[0] for y in (1300, 1500, 1700, 1750, 1756, 1800, 1900, 2026)}
    ev_count = {}
    for p in places:
        for e in p["lifecycle"]: ev_count[e["evidence"]] = ev_count.get(e["evidence"], 0) + 1
    doc = dict(
        meta=dict(what="TileStories time layer: every wall POI and city POIs beyond the wall, with lifecycle events and positions. DRAFT 2026-12-14, not content.",
                  panel_year=PANEL_YEAR, panel_source="Grande Panorama de Lisboa, c. 1700, attrib. Gabriel del Barco, MNAz (Google Arts & Culture)",
                  evidence_levels={"wd": "Wikidata year (qid in source); check against a primary source", "curated": "general knowledge, TO VERIFY",
                                   "panel": "seen on the panel c. 1700", "kit": "project kit / printed-wall drafts (1755 badges)"},
                  evidence_counts=ev_count,
                  states={"not_yet": "not built yet: hidden", "unknown_before": "stood by 1700, start unknown: ghost", "under_construction": "scaffold marker",
                          "standing": "normal", "damaged": "damage badge", "ruin": "ruin outline", "gone": "lost: outline + 'perdido em'",
                          "fate_unknown": "after 1780 with no known fate: ghost + TO RESEARCH"},
                  projection=dict(method="x = monotone PCHIP of distance along today's riverfront; y = a*ln(inland m)+b; bands: sky (>1.5 km inland, y<0), river/south bank (y>114), edge pins beyond the ends",
                                  pairs=len(pairs), loo_x_cm_median=round(float(np.median(abs(rx))), 1), loo_x_cm_p90=round(float(np.percentile(abs(rx), 90)), 1),
                                  loo_y_cm_median=round(float(np.median(abs(ry))), 1), y_fit=[round(float(v), 3) for v in fit.cy]),
                  counts=dict(places=len(places), wall=len(W), city=len(CI), wall_curated=sum(p["curated"] for p in W),
                              wall_with_wikidata=sum(1 for p in W if p["wikidata"]))),
        eras=[{("from" if k == "from_" else k): v for k, v in e.items()} for e in C.ERAS],
        events=[dict(year=y, domain=d, title=t, evidence=e, approx=a, place=pl) for y, d, t, e, a, pl in C.EVENTS],
        people=[dict(id=i, name=n, born=b, died=d, role=r, moment=m, places=pl, approx=a, evidence="curated") for i, n, b, d, r, m, pl, a in C.PEOPLE],
        styles=[dict(id=i, name=n, from_year=f, to_year=t, evidence="curated") for i, n, f, t in C.STYLES],
        state_counts=counts, places=places)
    json.dump(doc, open(f"{OUT}/time_layer.json", "w"), ensure_ascii=False, indent=1)
    with open(f"{OUT}/time_layer_places.csv", "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f); w.writerow(["id", "kind", "name", "category", "band", "x_cm", "y_cm", "wikidata", "first_year", "lifecycle", "state_1300", "state_1750", "state_1756", "state_1900", "state_2026"])
        for p in places:
            w.writerow([p["id"], p["kind"], p["name"], p["category"], p["position"]["band"], p["position"]["x_cm"], p["position"]["y_cm"], p["wikidata"] or "",
                        p["lifecycle"][0]["year"], " | ".join(f'{e["year"]}{"~" if e.get("approx") else ""} {e["type"]} [{e["evidence"]}]' for e in p["lifecycle"]),
                        p["state_at"]["1300"], p["state_at"]["1750"], p["state_at"]["1756"], p["state_at"]["1900"], p["state_at"]["2026"]])
    with open(f"{OUT}/state_counts.csv", "w", newline="") as f:
        w = csv.DictWriter(f, fieldnames=["year"] + states); w.writeheader(); w.writerows(counts)
    print(json.dumps(doc["meta"]["counts"]), json.dumps(doc["meta"]["projection"]), ev_count)
    from collections import Counter
    print("bands", Counter(p["position"]["band"] for p in CI))
    for y in (1147, 1300, 1500, 1700, 1750, 1756, 1800, 1900, 1974, 2026):
        c = next(c for c in counts if c["year"] == y); print(y, {k: v for k, v in c.items() if k != "year" and v})


if __name__ == "__main__":
    main()
