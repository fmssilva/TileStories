"""H7 act 3 AI drafts: Nano Banana 2.1 at 1K, two takes, on the wall's palace crop (H6/inputs/h6_palace_mosaic.jpg:
Lab x 560-1000, y 546.25-793.75, 4 px per Lab px).

- take 1: the crop alone, the prompt describes the rebuilt Pombaline square;
- take 2: the crop + the library pick (H7/sources/a3_vista_terreiro.jpg, public domain) as the layout reference.

Each call's ledger row is written BEFORE the call (hero/COSTS.json, h4_lib); run "3" capped at $0.50 (HERO_RUN=3, HERO_RUN_CAP=0.5).
The key is read in-process (h4_lib.key) and sent only as a header; never printed or written.
Usage: python -I h7_ai.py <take> [<take> ...]   (outputs to hero/H7/takes/)
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close, HERO

OUT = os.path.join(HERO, "H7", "takes")
os.makedirs(OUT, exist_ok=True)
MODEL, PRICE, EST = "gemini-nano-banana-2.1", 0.0336, 0.04
IN_TOK, TH_TOK = 1.5e-6, 7.5e-6

PROMPT = ("Repaint this blue-and-white azulejo tile panel to show the same place rebuilt after the 1755 earthquake: the old palace "
          "and houses are replaced by the new Pombaline Praça do Comércio seen from the river, long uniform arcaded wings with rows "
          "of identical windows above round arches, a triumphal arch at the centre and the equestrian statue on the open square, "
          "the quay and the river in front. Keep the same framing and the tile grid's joints exactly in place; cobalt blue hand "
          "painted on tin-white glaze, 18th-century azulejo brushwork, flat, no other colours, no photorealism, no text.")


def part(path):
    return {"inline_data": {"mime_type": "image/jpeg", "data": base64.b64encode(open(path, "rb").read()).decode()}}


WALL = os.path.join(HERO, "H6", "inputs", "h6_palace_mosaic.jpg")
REF = os.path.join(HERO, "H7", "sources", "a3_vista_terreiro.jpg")
cfg = {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "16:9", "imageSize": "1K"}}
url = "https://generativelanguage.googleapis.com/v1beta/models/%s:generateContent" % MODEL

for t in [int(a) for a in sys.argv[1:]]:
    if t == 1:
        parts = [{"text": "The image is a tile painting (azulejo) of Lisbon before 1755."}, part(WALL), {"text": PROMPT}]
        note = "act 3, the palace crop alone"
    else:
        parts = [{"text": "Image 1 is the tile painting (azulejo) of Lisbon before 1755 to repaint. Image 2 is a painting of the "
                          "rebuilt square seen from the river: use it for the buildings' layout only, not its colours."},
                 part(WALL), part(REF), {"text": PROMPT}]
        note = "act 3, the palace crop + a3_vista_terreiro as the layout reference"
    n = ledger_open("gemini", MODEL, "H7 act3", t, 1, "image", PRICE, est_usd=EST, note=note)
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
    if img:
        cost = round(PRICE + u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4)
        ext = ".png" if "png" in (img[1] or "") else ".jpg"
        open(os.path.join(OUT, "act3_ai_take%d%s" % (t, ext)), "wb").write(img[0])
        total = ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(img[0]))
        print("take", t, "ok", len(img[0]), dt, "s cost", cost, "total", total)
    else:
        fr = [c.get("finishReason") for c in j.get("candidates", [])]
        cost = round(u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4)
        ledger_close(n, "200 but no image (%s)" % fr, cost_usd=cost, seconds_waited=dt, usage=u)
        print("take", t, "no image", fr)
