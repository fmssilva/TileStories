"""S11 the stories' media pilot (round 80 % Stories, call 178: the five-story pilot, under $0.63 in all; _4.9 §5.7): the tile comic's
panels (F5), Nano Banana 2.1 at 1K, square, in the painted tile style (cobalt on tin white, flat, no photorealism), the wall's palace crop
given as the style reference (H6/inputs/h6_palace_mosaic.jpg, read only). Only the stories the painting cannot show get one:

- s2_1, s2_2: S2 "Two ravens and a ship": the saint's ship on the river, a raven at each end (the coat of arms' scene, told as a picture);
- s3_1, s3_2: S3 "Seven months of opera": the opera house by the river as it might have looked in 1755 (Imagined: it is not in the tiles).

At most 2 takes a panel. Each call's ledger row is written BEFORE the call (hero/COSTS.json, h4_lib); run "s11" capped at $0.63
(HERO_RUN=s11, HERO_RUN_CAP=0.63). The key is read in-process (h4_lib.key) and sent only as a header; never printed or written.
Usage: python -I s11_media.py <out_dir> <take> [<take> ...]   (the takes go to out_dir, outside hero/)
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
os.environ.setdefault("HERO_RUN", "s11")
os.environ.setdefault("HERO_RUN_CAP", "0.63")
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

STYLE = ("Paint one square comic panel as a Portuguese azulejo tile panel in exactly the style of the reference tiles: cobalt-blue "
         "brushwork on a tin-white glaze, a visible grid of square tiles with thin grout joints, a simple blue border frame round the panel; "
         "18th-century azulejo painting, flat, hand-painted, washes of one blue only, no photorealism, no shading gradients, no text, no "
         "letters, no signature. ")
SCENE = {
    "s2_1": "The scene: a small medieval wooden ship with one square sail on a calm river, two black ravens flying beside it, one above "
            "the bow and one above the stern, gentle painted waves, a far hilly shore. A legend told simply, like a tile picture in a church.",
    "s2_2": "The scene: a medieval ship seen from the side on the river Tagus, its sail full, carrying a small wooden chest, one raven "
            "perched on the prow and one on the stern, a few gulls far off, Lisbon's hills low on the horizon.",
    "s3_1": "The scene: the façade of a grand baroque opera house beside a river, about 1755, tall arched windows, columns and a pediment, "
            "a few people in 18th-century coats and gowns arriving by the door, a carriage, the river at the left. Imagined, elegant.",
    "s3_2": "The scene: a grand baroque opera house by the river at evening, about 1755, its arched windows lit as small pale shapes, "
            "people in 18th-century dress at its doors, a boat on the river in front. Imagined, festive and calm.",
}
STORY = {"s2": "S2 ravens panel", "s3": "S3 opera panel"}


def part(path):
    return {"inline_data": {"mime_type": "image/jpeg", "data": base64.b64encode(open(path, "rb").read()).decode()}}


WALL = os.path.join(HERO, "H6", "inputs", "h6_palace_mosaic.jpg")
cfg = {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "1:1", "imageSize": "1K"}}
url = "https://generativelanguage.googleapis.com/v1beta/models/%s:generateContent" % MODEL

for t in sys.argv[2:]:
    if t not in SCENE:
        print("take", t, "unknown")
        continue
    parts = [{"text": "The reference image is a blue-and-white azulejo tile painting of Lisbon around 1700: use it for the style only."},
             part(WALL), {"text": STYLE + SCENE[t]}]
    n = ledger_open("gemini", MODEL, STORY[t[:2]], int(t[-1]), 1, "image", PRICE, est_usd=EST, note="the tile comic's panel, take %s" % t)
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
        open(os.path.join(OUT, "s11_%s%s" % (t, ext)), "wb").write(img[0])
        total = ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(img[0]))
        print("take", t, "ok", len(img[0]), dt, "s cost", cost, "total", total)
    else:
        fr = [c.get("finishReason") for c in j.get("candidates", [])]
        ledger_close(n, "200 but no image (%s)" % fr, cost_usd=round(u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4), seconds_waited=dt, usage=u)
        print("take", t, "no image", fr)
