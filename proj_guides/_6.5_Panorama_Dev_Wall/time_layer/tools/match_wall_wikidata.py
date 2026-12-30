"""Match the wall's 150 site monuments to Wikidata items on the riverfront (names + a monotone along-river check)."""
import json, re, unicodedata, math, difflib
import numpy as np

ALL = json.load(open("/home/claude/allpois/panorama_all_pois.json"))["pois"]
BOX = json.load(open("/home/claude/time/wd_box.json"))
# ASSUNÇÃO: today's riverfront as a polyline, Algés -> Xabregas (lon, lat), rounded public coordinates; only used to order places along the river
SHORE = [(-9.2330, 38.6975), (-9.2160, 38.6913), (-9.2030, 38.6935), (-9.1900, 38.6970), (-9.1780, 38.7020), (-9.1650, 38.7050),
         (-9.1540, 38.7065), (-9.1440, 38.7060), (-9.1365, 38.7068), (-9.1270, 38.7100), (-9.1210, 38.7140), (-9.1120, 38.7215), (-9.1030, 38.7310)]
STOP = set("de da do das dos e a o ou em na no nossa senhora sao santa santo s sra n igreja convento mosteiro palacio paco ermida capela casa casas quinta "
           "forte baluarte ponte chafariz cruz torre colegio hospital hospicio terreiro arco largo condes conde duques duque marqueses marques viscondes "
           "visconde baroes senhor da the of church convent palace monastery chapel".split())
TYPEW = ["igreja", "convento", "mosteiro", "palacio", "paco", "ermida", "capela", "casa", "quinta", "forte", "baluarte", "ponte", "chafariz", "cruz",
         "torre", "colegio", "hospital", "terreiro", "arco", "castelo", "muralha", "alfandega", "mercado", "moinho", "tercenas", "armazens", "noviciado", "se"]


def norm(s):
    s = unicodedata.normalize("NFKD", s).encode("ascii", "ignore").decode().lower()
    s = s.replace("n. sra.", "nossa senhora ").replace("sra.", "senhora ").replace("sta.", "santa ").replace("qta.", "quinta ").replace("s. ", "sao ")
    s = re.sub(r"[^a-z0-9 ]+", " ", s)
    return s.split()


def ll(b):
    lon, lat = map(float, b["coord"].replace("Point(", "").replace(")", "").split())
    return lon, lat


def to_xy(lon, lat):   # local metres
    return (lon + 9.15) * 111320 * math.cos(math.radians(38.71)), (lat - 38.71) * 110540


SH = np.array([to_xy(*p) for p in SHORE]); SEG = np.diff(SH, axis=0); CUM = np.concatenate([[0], np.cumsum(np.hypot(*SEG.T))])


def along(lon, lat):
    p = np.array(to_xy(lon, lat)); best = None
    for i in range(len(SEG)):
        a, d = SH[i], SEG[i]; t = max(0, min(1, (p - a) @ d / (d @ d))); q = a + t * d; dist = np.hypot(*(p - q))
        side = np.sign(d[0] * (p - a)[1] - d[1] * (p - a)[0])   # + = left of the downstream->upstream direction = inland (north)
        if best is None or dist < abs(best[1]): best = (CUM[i] + t * np.hypot(*d), dist * side)
    return best   # (s metres along the shore from Algés, signed distance inland)


def score(a, b):
    ta, tb = norm(a), norm(b)
    ty_a = next((w for w in ta if w in TYPEW), None); ty_b = next((w for w in tb if w in TYPEW), None)
    ka, kb = [w for w in ta if w not in STOP and len(w) > 2], [w for w in tb if w not in STOP and len(w) > 2]
    if not ka or not kb: return 0.0
    inter = len(set(ka) & set(kb)); jac = inter / len(set(ka) | set(kb))
    seq = difflib.SequenceMatcher(None, " ".join(ka), " ".join(kb)).ratio()
    s = 0.55 * jac + 0.45 * seq
    if ty_a and ty_b: s += 0.15 if ty_a == ty_b else -0.1
    return s


# Manual review (this session): site_id -> QID. "succ" = a later building on the same site, used for position only.
OVERRIDE = {62: "Q272781", 102: "Q432290", 80: "Q1776168", 94: "Q25421369", 66: "Q1464499", 48: "Q74473831", 111: "Q25430529",
            151: "Q54086647", 89: "Q100874082", 51: "Q1305102", 88: "Q5116936"}
SUCCESSOR = {18: "Q999002", 127: "Q53878729", 183: "Q11336481"}
REJECT = {132, 221, 57, 99, 98}   # reviewed: the name match is a different place (fountain, church, fort, parish)


def main():
    cands = []
    for b in BOX:
        lab = b.get("ptLabel") or b.get("enLabel")
        if not lab: continue
        if b.get("ended", "").startswith("2013-01-01") or b.get("inception", "").startswith("2013-01-01"): continue   # civil parishes
        lon, lat = ll(b); s, d = along(lon, lat)
        cands.append(dict(qid=b["item"].split("/")[-1], label=lab, en=b.get("enLabel", ""), lon=lon, lat=lat, s=s, d=d, sl=int(b["sl"]),
                          inception=b.get("inception", "")[:10], ended=b.get("ended", "")[:10], heritage=b.get("heritage", "")))
    out = []
    for p in ALL:
        sc = sorted(((score(p["name_pt"], c["label"]), c) for c in cands), key=lambda t: -t[0])[:3]
        out.append(dict(id=p["id"], site_id=p["site_id"], name=p["name_pt"], panel_x=p["panel_cm"]["cx"], panel_y=p["panel_cm"]["cy"],
                        top=[dict(score=round(s, 3), **{k: c[k] for k in ("qid", "label", "lon", "lat", "s", "d", "sl", "inception", "ended", "heritage")}) for s, c in sc]))
    # monotone check: confident matches must keep the wall's west->east order along the river
    conf = [o for o in out if o["top"] and o["top"][0]["score"] >= 0.80]
    xs = np.array([o["panel_x"] for o in conf]); ss = np.array([o["top"][0]["s"] for o in conf])
    fit = np.polyfit(xs, ss, 3); pred = np.polyval(fit, xs); res = ss - pred; mad = np.median(np.abs(res))
    for o in out:
        o["s_pred"] = float(np.polyval(fit, o["panel_x"]))
        for t in o["top"]: t["s_off_m"] = round(abs(t["s"] - o["s_pred"]))
        best = o["top"][0] if o["top"] else None
        ok = best and best["score"] >= 0.80 and best["s_off_m"] <= max(900, 6 * mad)
        alt = next((t for t in o["top"] if t["score"] >= 0.62 and t["s_off_m"] <= 700), None)
        o["match"] = best if ok else alt
        o["match_rule"] = "name>=0.80 and on the river order" if ok else ("name>=0.62 and within 700 m of the wall's position" if alt else "none")
        sid = o["site_id"]; byq = {c["qid"]: c for c in cands}
        if sid in REJECT: o["match"], o["match_rule"] = None, "rejected on review"
        for tab, rule in ((OVERRIDE, "manual review"), (SUCCESSOR, "manual review: successor on the same site (position only)")):
            if sid in tab and tab[sid] in byq:
                c = byq[tab[sid]]; o["match"] = dict(score=None, s_off_m=round(abs(c["s"] - o["s_pred"])), **{k: c[k] for k in ("qid", "label", "lon", "lat", "s", "d", "sl", "inception", "ended", "heritage")}); o["match_rule"] = rule
    json.dump(out, open("/home/claude/time/wall_wd_match.json", "w"), ensure_ascii=False, indent=1)
    n = sum(1 for o in out if o["match"]); print("matched", n, "/", len(out), "| confident set", len(conf), "| along-river residual MAD", round(mad), "m")
    for o in out:
        m = o["match"]
        print(f"{o['site_id']:4d} {o['name'][:44]:44s} -> " + (f"{m['qid']:10s} {m['label'][:40]:40s} sc {m["score"] if m["score"] is None else round(m["score"],2)} off {m['s_off_m']}m inc {m['inception'][:4]} end {m['ended'][:4]}" if m else "--"))


if __name__ == "__main__":
    main()
