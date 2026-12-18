"""ontology.json part "mock": the named, painted parts of the two decided mockups (V12 final sheets, V11 card/chat/cta), per frame.
Reads the mocks from disk with playwright (no network).  Run ontology_code.py first (maps_to needs the code ids).
Element = one key per frame (data-m part name, else the sorted class tokens; see mocklib.JS); level 2 = nested inside another named part
of the same frame (parent).  maps_to = the closest code element by name (MAP table below, first rule whose regex hits the key and
whose candidate id exists wins), else null.  Subdomain = that of maps_to, else by the same keyword rules as the code side."""
import collections, json, os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from playwright.sync_api import sync_playwright
from kitlib import *
from mocklib import *

# (key regex on the lower-cased key, frame regex or None, candidate code ids tried in order; the first that exists wins).  Only obvious
# name/role matches; everything else stays null for the reviewers.
MAP = [
    (r"^bar (label|guide)$", None, ["uss:ts-navbar__label", "type:TsNavBar"]),
    (r"^nb$", None, ["uss:ts-navbar", "type:TsNavBar"]),
    (r"^nbblur$", None, ["uss:ts-navbar__disc-blur", "type:TsNavBar"]),
    (r"^through time$", None, ["uss:ts-navbar", "type:TsNavBar"]),
    (r"^sub key$", None, ["uss:ts-period__key", "type:TsTimeline"]),
    (r"^(period|era)$", None, ["uss:ts-period", "type:TsTimeline"]),
    (r"^chev", None, ["uss:ts-chevron", "type:TsChevron"]),
    (r"^seg chosen$", None, ["uss:ts-seg__item--on", "type:TsSegmented"]),
    (r"^seg$", None, ["uss:ts-seg__item", "type:TsSegmented"]),
    (r"(^|\.)sg\.", None, ["uss:ts-seg__track-volume", "type:TsSegmented"]),
    (r"^sw\.trk", None, ["uss:ts-switch__track-volume", "type:TsSwitch"]),
    (r"^deep\.sl\.trk", None, ["uss:ts-slider__track-volume", "type:TsSlider"]),
    (r"^trk\.well$", "cards", ["uss:ts-progress__track", "type:TsProgress"]),
    (r"^fill$", "cards", ["uss:ts-progress__fill", "type:TsProgress"]),
    (r"^fill$", None, ["uss:ts-switch", "type:TsSwitch"]),
    (r"^disc\.knob", None, ["uss:ts-switch__knob", "type:TsSwitch"]),
    (r"^value$", None, ["uss:ts-slider__value", "type:TsSlider"]),
    (r"^dots$", None, ["type:TsDots", "uss:ts-dots"]),
    (r"^alert (title|line)$", None, ["uss:ts-message__text", "type:TsNotice"]),
    (r"^alert (action|button)$", None, ["uss:ts-message__act", "type:TsNotice"]),
    (r"^sdisc$", None, ["uss:ts-message__status", "type:TsNotice"]),
    (r"^(sglow|slight)$", None, ["uss:ts-message__light", "type:TsNotice"]),
    (r"plate\.s-", None, ["uss:ts-message", "type:TsNotice"]),
    (r"^ctaa\.disc", None, ["uss:ts-ibtn--cta", "type:TsIconButton"]),
    (r"^cta button$", None, ["uss:ts-btn--cta", "type:TsButton"]),
    (r"^disc\.sel$", None, ["uss:ts-ibtn--selected", "type:TsIconButton"]),
    (r"^disc$", None, ["uss:ts-ibtn__disc", "type:TsIconButton"]),
    (r"^ico$", None, ["type:TsIcon", "uss:ts-icon"]),
    (r"^(eyebrow|title|page title|item title|item sub|desc eyebrow|desc title|desc body|card title|card line|row line|lbl|t-title|plate eyebrow|plate title|plate line|panel line|head line|looking eyebrow|looking line)$", None, ["type:TsText"]),
    (r"^glass\.live$", None, ["uss:ts-live", "type:TsLiveGround"]),
    (r"^glass$", None, ["uss:ts-panel", "type:TsPanel"]),
    (r"^nested$", None, ["uss:ts-surface", "type:TsSurface"]),
    (r"well$", None, ["uss:ts-volume", "type:TsVolume"]),
    (r"^row$", None, ["uss:ts-row", "type:TsListRow"]),
    (r"^hand$", None, ["type:TsRoughFrame", "uss:ts-frame"]),
    (r"^cg$", None, ["type:TsGlint", "uss:ts-glint"]),
    (r"^ribbon$", None, ["uss:ts-mat-tape"]),
    (r"^balloon eyebrow$", None, ["uss:ts-full-balloon"]),
    (r"^frost$", None, ["uss:ts-live-ground__frost", "type:TsLiveGround"]),
    (r"^comet", None, ["type:TsLight", "uss:ts-live"]),
    (r"^(azu\.bub|ans\.azu\.bub|visitor bubble|azu answer)$", None, ["uss:ts-bubble", "type:TsBubble"]),
    (r"^azu label$", None, ["uss:ts-bubble__who"]),
    (r"^read-along$", None, ["uss:ts-read-along", "type:TsReadAlong"]),
    (r"^chip\.sel$", None, ["uss:ts-chip--on", "type:TsChip"]),
    (r"^chip", None, ["uss:ts-chip", "type:TsChip"]),
    (r"^suggestion$", None, ["uss:ts-chip--suggestion", "type:TsChip"]),
    (r"^pill$", None, ["uss:ts-pill"]),
    (r"^(ask bar|field)$", None, ["uss:ts-field", "type:TsField"]),
    (r"^ardot$", None, ["uss:ts-status-dot", "type:TsStatusDot"]),
    (r"^card (title|line)$", None, ["uss:ts-choice__text", "type:TsChoice"]),
    (r"^mini eyebrow$", None, ["type:TsMini"]),
    (r"^guide label$", None, ["uss:ts-navbar__label", "type:TsNavBar"]),
]

def main():
    code = load().get("code")
    if not code: sys.exit("run ontology_code.py first")
    code_ids = {e["id"] for e in code["elements"]}; code_sd = {e["id"]: e["subdomain"] for e in code["elements"]}
    def maps(key, frame):
        k = key.lower()
        for rx, fr, cands in MAP:
            if re.search(rx, k) and (fr is None or fr == frame):
                for c in cands:
                    if c in code_ids: return c
        return None
    def sd_of(key, m):
        if m: return code_sd[m]
        return subdomain(re.sub(r"[ _.]", "", key))
    elements = []; fails = []
    with sync_playwright() as p:
        b = p.chromium.launch(); pages = {}
        for source, sheet, frame, screens in FRAMES:
            try:
                pg = pages.get(source) or open_page(b, source); pages[source] = pg
                per = {lk: pg.evaluate(JS, [sheet, lk]) for lk in LOOKS}
            except Exception as ex:
                fails.append((source, frame, repr(ex)[:120])); continue
            keys = collections.OrderedDict()
            for lk in LOOKS:
                for r in per[lk]:
                    d = keys.setdefault(r["key"], {"first": r, "looks": set(), "kind": r["kind"], "sig": r["sig"], "n": collections.Counter()})
                    d["looks"].add(lk); d["n"][lk] += 1
            for key, d in keys.items():
                f = d["first"]; mid = mock_id(source, frame, key)
                m = maps(key, frame)
                elements.append({"id": mid, "kind": "mock", "source": source, "frame": frame, "screen": screens[min(f["phone"], len(screens) - 1)], "key": key,
                                 "key_kind": d["kind"], "classes": d["sig"], "selector": (f'[data-m="{key}"]' if d["kind"] == "data-m" else "." + d["sig"].replace(".", ".") if d["sig"] else ".v"),
                                 "tag": f["tag"], "text": f["text"], "phone": f["phone"], "bbox": [round(f["rx"], 1), round(f["ry"], 1), round(f["w"], 1), round(f["h"], 1)],
                                 "instances": max(d["n"].values()), "looks": sorted(d["looks"], key=LOOKS.index), "parent": f["parent"],
                                 "level": 2 if f["parent"] else 1, "maps_to": m, "subdomain": sd_of(key, m)})
        b.close()
    # parent key -> parent id
    byk = {(e["source"], e["frame"], e["key"]): e["id"] for e in elements}
    for e in elements:
        e["parent"] = byk.get((e["source"], e["frame"], e["parent"])) if e["parent"] else None
        if e["parent"] is None: e["level"] = 1
    ids = [e["id"] for e in elements]; dup = [i for i, c in collections.Counter(ids).items() if c > 1]
    for i in dup:                                   # two keys that slug to the same id: suffix, deterministic
        n = 0
        for e in elements:
            if e["id"] == i: e["id"] = i if n == 0 else f"{i}~{n}"; n += 1
    save_part("mock", {"pages": {"v12": V12, "v11": V11}, "failed": fails, "elements": elements})
    cnt = collections.Counter((e["subdomain"]) for e in elements)
    print("mock elements:", len(elements), "| with maps_to:", sum(1 for e in elements if e["maps_to"]), "| failed frames:", fails)
    for sd in SUBDOMAINS: print(f"  {sd:36s} {cnt[sd]:4d}")
    print("  per frame:", dict(collections.Counter(f"{e['source']}/{e['frame']}" for e in elements)))

if __name__ == "__main__": main()
