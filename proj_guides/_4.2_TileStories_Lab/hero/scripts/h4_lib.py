"""Shared helpers for the paid heroes H4 and H6 (2026-11-28).

- keys are read in-process from .secrets/keys.env; never printed, written or put in a URL (sent as a header);
- the ledger hero/COSTS.json: one row per paid call, written BEFORE the call with the estimate, then filled in;
- the Commons warp: the CC BY-SA photo itself warped into the Lab photo's frame (no Lab-photo pixel is ever uploaded:
  the Lab photo is (c) DDF/IMC, input rights "unknown", study 4.5 rule 2).
"""
import json, os, time, datetime
import numpy as np, cv2

REPO = r"c:\Users\franc\Desktop\TileStories"
HERO = os.path.join(REPO, "proj_guides", "_4.2_TileStories_Lab", "hero")
SRC = os.path.join(HERO, "source")
LEDGER = os.path.join(HERO, "COSTS.json")
CAP_USD = 10.0                                   # a month per provider (pipelines.md §1)
ELEVEN_CREDIT_CAP = 5000
RUN = os.environ.get("HERO_RUN", "1")            # run 1: the first try (free tier); run 2: after billing (2026-11-28), $5 a run
RUN_CAP_USD = float(os.environ.get("HERO_RUN_CAP", "10"))


def key(name):
    """The key's value, read in-process (the environment wins when set). Never print it."""
    if os.environ.get(name):
        return os.environ[name]
    with open(os.path.join(REPO, ".secrets", "keys.env"), encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if line.startswith(name + "="):
                return line.split("=", 1)[1].strip().strip('"').strip("'")
    raise KeyError(name + " not found in keys.env")


def now():
    return datetime.datetime.now().isoformat(timespec="seconds")


def ledger_load():
    if os.path.exists(LEDGER):
        return json.load(open(LEDGER, encoding="utf-8"))
    return {"what": "The paid hero tests H4-H6 (calls 115 c, 170 d): one row per paid call, written before the call with the estimate, then the actual filled in.",
            "cap_usd": CAP_USD, "eleven_credit_cap": ELEVEN_CREDIT_CAP, "rows": [], "total_usd": 0.0, "total_eleven_credits": 0}


def ledger_save(L):
    L["total_usd"] = round(sum((r.get("cost_usd") if r.get("cost_usd") is not None else r.get("est_usd", 0)) for r in L["rows"]), 4)
    L["total_eleven_credits"] = int(sum((r.get("credits") if r.get("credits") is not None else r.get("est_credits", 0)) for r in L["rows"] if r["provider"] == "elevenlabs"))
    tmp = LEDGER + ".tmp"
    json.dump(L, open(tmp, "w", encoding="utf-8"), indent=1, ensure_ascii=False)
    os.replace(tmp, LEDGER)


def ledger_open(provider, model, hero, take, units, unit, unit_usd, est_usd=None, est_credits=None, note=""):
    """Write the row BEFORE the call. Refuses (raises) when the estimate would pass the cap."""
    L = ledger_load()
    est_usd = round(units * unit_usd, 4) if est_usd is None else est_usd
    month = now()[:7]
    committed = sum((r.get("cost_usd") if r.get("cost_usd") is not None else r.get("est_usd", 0)) for r in L["rows"]
                    if r["provider"] == provider and str(r.get("started", ""))[:7] == month)
    if committed + est_usd > CAP_USD + 1e-9:
        raise RuntimeError("cap: %s %s %.3f + %.3f would pass $%.2f a month" % (provider, month, committed, est_usd, CAP_USD))
    run_total = sum((r.get("cost_usd") if r.get("cost_usd") is not None else r.get("est_usd", 0)) for r in L["rows"] if r.get("run", "1") == RUN)
    if run_total + est_usd > RUN_CAP_USD + 1e-9:
        raise RuntimeError("run cap: %.3f + %.3f would pass $%.2f for run %s" % (run_total, est_usd, RUN_CAP_USD, RUN))
    if provider == "elevenlabs" and est_credits is not None and L["total_eleven_credits"] + est_credits > ELEVEN_CREDIT_CAP:
        raise RuntimeError("ElevenLabs credit cap")
    row = {"n": len(L["rows"]) + 1, "run": RUN, "hero": hero, "take": take, "provider": provider, "model": model, "units": units, "unit": unit,
           "unit_usd": unit_usd, "est_usd": est_usd, "cost_usd": None, "est_credits": est_credits, "credits": None,
           "started": now(), "ended": None, "status": "calling", "note": note}
    L["rows"].append(row)
    ledger_save(L)
    return row["n"]


def ledger_close(n, status, cost_usd=None, credits=None, note=None, **extra):
    L = ledger_load()
    r = L["rows"][n - 1]
    r["status"] = status
    r["ended"] = now()
    r["cost_usd"] = cost_usd
    if credits is not None:
        r["credits"] = credits
    if note:
        r["note"] = (r["note"] + "; " if r["note"] else "") + note
    r.update(extra)
    ledger_save(L)
    return L["total_usd"]


def commons_crop(x0, y0, x1, y1, scale, photo="commons_51193736496.jpg"):
    """The Commons photo itself warped into the Lab frame for Lab px box (x0,y0)-(x1,y1) at `scale` px per Lab px
    (homography from registration.json; Lanczos). Returns BGR uint8 and a validity mask (1 where the photo covers)."""
    reg = json.load(open(os.path.join(SRC, "registration.json")))
    H = np.array(reg["sources"][photo]["H_src_to_lab"], dtype=np.float64)
    M = np.array([[scale, 0, -x0 * scale], [0, scale, -y0 * scale], [0, 0, 1]], dtype=np.float64) @ H
    src = cv2.imread(os.path.join(SRC, photo), cv2.IMREAD_COLOR)
    w, h = int(round((x1 - x0) * scale)), int(round((y1 - y0) * scale))
    out = cv2.warpPerspective(src, M, (w, h), flags=cv2.INTER_LANCZOS4, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    ones = np.full(src.shape[:2], 255, np.uint8)
    valid = cv2.warpPerspective(ones, M, (w, h), flags=cv2.INTER_NEAREST, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    return out, valid


def mosaic_crop(x0, y0, x1, y1, scale):
    """The wall as the Lab shows it (the registered 2x mosaic, local only, never uploaded) resized to `scale` px per Lab px."""
    m = cv2.imread(os.path.join(SRC, "registered_2x.jpg"), cv2.IMREAD_COLOR)
    c = m[int(round(y0 * 2)):int(round(y1 * 2)), int(round(x0 * 2)):int(round(x1 * 2))]
    w, h = int(round((x1 - x0) * scale)), int(round((y1 - y0) * scale))
    return cv2.resize(c, (w, h), interpolation=cv2.INTER_LANCZOS4 if scale > 2 else cv2.INTER_AREA)
