"""H6 images: Nano Banana Pro (colour back, with paco_hero as a reference) and Nano Banana 2.1 (the cover patch), one take per call.
Each call's ledger row is written BEFORE the call (hero/COSTS.json); the cap refuses a call that would pass $10.
Usage: python -I h6_images.py <work_dir> colour|cover <take> [<take> ...]
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close

WORK, JOB = sys.argv[1], sys.argv[2]
TAKES = [int(t) for t in sys.argv[3:]]


def part(path, mime="image/jpeg"):
    return {"inline_data": {"mime_type": mime, "data": base64.b64encode(open(os.path.join(WORK, path), "rb").read()).decode()}}


if JOB == "colour":
    MODEL, PRICE, EST = "gemini-3-pro-image", 0.134, 0.15   # 1K/2K image $0.134 + two input images ~$0.002 + thinking
    IN_TOK, TH_TOK = 2.0e-6, 12.0e-6                         # input $2.00, text and thinking $12.00 per 1M (no Batch tier listed)
    PROMPT = ("Repaint only the palace as it may have looked in colour, using the reference painting for its colours; keep every line, "
              "window and tile joint of the tile painting exactly in place; painted, flat, no photorealism.")
    parts = [{"text": "Image 1 is the tile painting to repaint. Image 2 is the reference painting (1662)."},
             part("h6_palace_mosaic.jpg"), part("paco_hero.jpg"), {"text": PROMPT}]   # run 2: study 6's crop from the mosaic
    cfg = {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "16:9", "imageSize": "2K"}}
else:
    MODEL, PRICE, EST = "gemini-nano-banana-2.1", 0.0336, 0.04   # 1K image
    IN_TOK, TH_TOK = 1.5e-6, 7.5e-6
    PROMPT = ("Remove the arched door outlined in red in image 2 from the tile painting in image 1 and paint plain wall and tiles in "
              "its place, continuing the wall's own brushwork and the tile joints around it; change nothing else; cobalt blue on "
              "tin white, painted, flat, no photorealism, no red line.")
    parts = [{"text": "Image 1 is the tile painting. Image 2 is the same painting with the door to remove outlined in red."},
             part("h6_door.jpg"), part("h6_door_guide.jpg"), {"text": PROMPT}]
    cfg = {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "4:3", "imageSize": "1K"}}

body = {"contents": [{"role": "user", "parts": parts}], "generationConfig": cfg}
url = "https://generativelanguage.googleapis.com/v1beta/models/%s:generateContent" % MODEL

for t in TAKES:
    n = ledger_open("gemini", MODEL, "H6 " + JOB, t, 1, "image", PRICE, est_usd=EST, note=JOB)
    t0 = time.time()
    try:
        r = requests.post(url, headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"},
                          data=json.dumps(body), timeout=600)
    except Exception as e:
        ledger_close(n, "client error (%s): billing unknown" % type(e).__name__, cost_usd=EST, note="counted at the estimate")
        print("take", t, "client error", type(e).__name__)
        break
    dt = round(time.time() - t0, 1)
    if r.status_code != 200:
        txt = r.text[:1500]
        open(os.path.join(WORK, "h6_%s_take%d_error.txt" % (JOB, t)), "w", encoding="utf-8").write("HTTP %d\n%s" % (r.status_code, txt))
        ledger_close(n, "HTTP %d, no image (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt)
        print("take", t, "HTTP", r.status_code, txt[:600])
        break
    j = r.json()
    img = None
    for c in j.get("candidates", []):
        for p in (c.get("content") or {}).get("parts", []):
            d = p.get("inlineData") or p.get("inline_data")
            if d and d.get("data"):
                img = (base64.b64decode(d["data"]), d.get("mimeType") or d.get("mime_type"))
    u = j.get("usageMetadata", {})
    cost = round(PRICE + (u.get("promptTokenCount", 0)) * IN_TOK + (u.get("thoughtsTokenCount", 0)) * TH_TOK, 4)
    if img:
        ext = ".png" if "png" in (img[1] or "") else ".jpg"
        open(os.path.join(WORK, "h6_%s_take%d%s" % (JOB, t, ext)), "wb").write(img[0])
        total = ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(img[0]))
        print("take", t, "ok", len(img[0]), dt, "s cost", cost, "total", total)
    else:
        fr = [c.get("finishReason") for c in j.get("candidates", [])]
        total = ledger_close(n, "200 but no image (%s)" % fr, cost_usd=round(u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4), seconds_waited=dt, usage=u)
        print("take", t, "no image", fr, j.get("promptFeedback"))
