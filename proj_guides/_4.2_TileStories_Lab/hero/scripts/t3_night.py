"""T3 night drafts (round 80 % Time, call 178: up to 2 draft takes, about $0.27 in all): Night's painted part, the palace at night in the
painted tile style, Nano Banana 2.1 at 1K on the wall's palace crop (H6/inputs/h6_palace_mosaic.jpg, the crop H7 used: Lab x 560-1000,
y 546.25-793.75, 4 px per Lab px; read only).

- take 1: the palace at night, cobalt on tin white, the windows and the ships' lanterns warm;
- take 2: the same, a crescent moon over the river and fewer lit windows (a quieter night).

Each call's ledger row is written BEFORE the call (hero/COSTS.json, h4_lib); run "t3" capped at $0.27 (HERO_RUN=t3, HERO_RUN_CAP=0.27).
The key is read in-process (h4_lib.key) and sent only as a header; never printed or written.
Usage: python -I t3_night.py <out_dir> <take> [<take> ...]   (the takes go to out_dir, outside hero/)
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
os.environ.setdefault("HERO_RUN", "t3")
os.environ.setdefault("HERO_RUN_CAP", "0.27")
# h4_lib imports numpy and cv2 for its Commons warp, which this script never calls: a Python without them gets empty stand-ins
import types
for _m in ("numpy", "cv2"):
    try:
        __import__(_m)
    except ImportError:
        sys.modules[_m] = types.ModuleType(_m)
from h4_lib import key, ledger_open, ledger_close, HERO

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
MODEL, PRICE, EST = "gemini-nano-banana-2.1", 0.0336, 0.045
IN_TOK, TH_TOK = 1.5e-6, 7.5e-6

BASE = ("Repaint this blue-and-white azulejo tile panel of Lisbon's royal palace by the river as the same scene at night, about 1700: "
        "keep every building, window, ship and the tile grid's joints exactly in place and the same framing; the night is painted in "
        "the tile's own deep cobalt washes over the tin-white glaze, the sky a darker cobalt with a few small stars; candlelight in some "
        "palace windows and lanterns on the ships drawn as small warm amber touches, the only colour besides the blues; 18th-century "
        "azulejo brushwork, flat, painted, no photorealism, no text.")
VARIANT = {1: "", 2: " Add a thin crescent moon low over the river and its faint cobalt reflection; light fewer windows, a quiet late night."}


def part(path):
    return {"inline_data": {"mime_type": "image/jpeg", "data": base64.b64encode(open(path, "rb").read()).decode()}}


WALL = os.path.join(HERO, "H6", "inputs", "h6_palace_mosaic.jpg")
cfg = {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "16:9", "imageSize": "1K"}}
url = "https://generativelanguage.googleapis.com/v1beta/models/%s:generateContent" % MODEL

for t in [int(a) for a in sys.argv[2:]]:
    if t not in VARIANT:
        print("take", t, "unknown")
        continue
    parts = [{"text": "The image is a tile painting (azulejo) of Lisbon's riverfront around 1700, in daylight."}, part(WALL), {"text": BASE + VARIANT[t]}]
    n = ledger_open("gemini", MODEL, "T3 night", t, 1, "image", PRICE, est_usd=EST, note="the palace at night, take %d (the H7 palace crop)" % t)
    body = {"contents": [{"role": "user", "parts": parts}], "generationConfig": cfg}
    t0 = time.time()
    try:
        r = requests.post(url, headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"},
                          data=json.dumps(body), timeout=300)
    except Exception as e:
        ledger_close(n, "client error (%s): billing unknown" % type(e).__name__, cost_usd=EST, note="counted at the estimate")
        print("take", t, "client error", type(e).__name__)
        break
    dt = round(time.time() - t0, 1)
    if r.status_code != 200:
        ledger_close(n, "HTTP %d, no image (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt)
        print("take", t, "HTTP", r.status_code, r.text[:400])
        break
    j = r.json()
    img = None
    for c in j.get("candidates", []):
        for p in (c.get("content") or {}).get("parts", []):
            d = p.get("inlineData") or p.get("inline_data")
            if d and d.get("data"):
                img = (base64.b64decode(d["data"]), d.get("mimeType") or d.get("mime_type"))
    u = j.get("usageMetadata", {})
    cost = round(PRICE + u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4)
    if img:
        ext = ".png" if "png" in (img[1] or "") else ".jpg"
        open(os.path.join(OUT, "t3_night_take%d%s" % (t, ext)), "wb").write(img[0])
        total = ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(img[0]))
        print("take", t, "ok", len(img[0]), dt, "s cost", cost, "total", total)
    else:
        fr = [c.get("finishReason") for c in j.get("candidates", [])]
        ledger_close(n, "200 but no image (%s)" % fr, cost_usd=round(u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4), seconds_waited=dt, usage=u)
        print("take", t, "no image", fr)
