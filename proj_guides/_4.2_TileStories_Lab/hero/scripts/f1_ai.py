"""F1 take c · AI-painted fire and smoke on pure black (D10): Gemini Omni 1.2 Flash, text only, 360p, 4 s, one take a call.
The ledger row is written BEFORE each call (hero/COSTS.json, h4_lib: $10 a month per provider, HERO_RUN_CAP for the round).
Usage: HERO_RUN=art1755 HERO_RUN_CAP=6 python f1_ai.py <out_dir> <take> [<take> ...]
The frames are keyed to alpha by f1_sheet.py (luma key: black = transparent).
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close

OUT = sys.argv[1]
TAKES = sys.argv[2:]
MODEL = "gemini-omni-1.2-flash"
PROMPT = ("Hand-painted 2D animation of one burning roof: tall licking flames and a thick column of smoke rising and billowing "
          "upward, on a pure black background. Locked-off camera, no zoom, no pan, the fire centred in the lower third, the smoke "
          "column rising to the top of the frame. Painterly flat shapes with visible brush strokes, like a hand-drawn animated film: "
          "warm amber and orange flames, dark grey-brown smoke lit warm from below. Pure black everywhere else: no ground, no building, "
          "no sky, no stars, no text.")
SEC = 4
USD_VIDEO_TOK = 12.0 / 1e6
USD_TEXT_OUT_TOK = 9.0 / 1e6
USD_IN_TOK = 1.5 / 1e6
TOK_PER_S = 1931                     # 360p (measured, H4 rows 20-21)
EST = round(SEC * TOK_PER_S * USD_VIDEO_TOK + 3000 * USD_TEXT_OUT_TOK + 500 * USD_IN_TOK, 4)
os.makedirs(OUT, exist_ok=True)
body = {"model": MODEL, "input": [{"type": "text", "text": PROMPT}],
        "response_format": {"type": "video", "resolution": "360p", "duration": "%ds" % SEC, "aspect_ratio": "16:9"},
        "background": False, "store": False}

for t in TAKES:
    n = ledger_open("gemini", MODEL, "F1 fire c", t, SEC, "s", round(TOK_PER_S * USD_VIDEO_TOK, 4), est_usd=EST,
                    note="U-WL-ART-1755 D10 take c: AI-painted fire on black, text only, 360p, 16:9, %d s" % SEC)
    t0 = time.time()
    try:
        r = requests.post("https://generativelanguage.googleapis.com/v1beta/interactions",
                          headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"},
                          data=json.dumps(body), timeout=1200)
    except Exception as e:
        ledger_close(n, "client error (%s): billing unknown" % type(e).__name__, cost_usd=EST, note="counted at the estimate")
        print("take", t, "client error", type(e).__name__); break
    dt = round(time.time() - t0, 1)
    if r.status_code != 200:
        ledger_close(n, "HTTP %d, no video (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt)
        print("take", t, "HTTP", r.status_code, r.text[:600]); break
    j = r.json()
    vid = None
    for st in j.get("steps", []):
        if st.get("type") == "model_output":
            for c in st.get("content", []):
                if c.get("type") == "video" and c.get("data"):
                    vid = base64.b64decode(c["data"])
    u = j.get("usage") or j.get("usage_metadata") or {}
    out_tok = u.get("total_output_tokens"); th_tok = u.get("total_thought_tokens") or 0; in_tok = u.get("total_input_tokens") or 0
    cost = round(out_tok * USD_VIDEO_TOK + th_tok * USD_TEXT_OUT_TOK + in_tok * USD_IN_TOK, 4) if out_tok is not None else EST
    if vid:
        p = os.path.join(OUT, "fire_c_take%s.mp4" % t)
        open(p, "wb").write(vid)
        total = ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(vid))
        print("take", t, "ok", len(vid), "bytes", dt, "s cost", cost)
    else:
        ledger_close(n, "200 but no video (status %s)" % j.get("status"), cost_usd=cost, seconds_waited=dt, usage=u)
        print("take", t, "no video", j.get("status")); break
