"""H4 generate: Gemini Omni 1.2 Flash, first = last frame = the quay window, 720p, 6 s, one take per call.
Each call's ledger row is written BEFORE the call (hero/COSTS.json); the cap refuses a call that would pass $10.
Usage: python -I h4_generate.py <work_dir> <360p|720p> <a|b> <take> [<take> ...]
  run 2: the frame is h4m_first_frame.jpg (study 6's quay crop from the mosaic); a = study 6's prompt word for word,
  b = the same plus one sentence that holds everything but the quay still
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close

WORK, RES, VAR = sys.argv[1], sys.argv[2], sys.argv[3]
TAKES = [int(t) for t in sys.argv[4:]]
MODEL = "gemini-omni-1.2-flash"
PROMPT = ("A blue-and-white 18th-century Portuguese azulejo tile painting comes gently alive. Locked-off camera, no zoom, no pan. "
          "The small boats rock slowly on the river, two painted figures walk a few steps along the quay, the water ripples. "
          "Keep the hand-painted cobalt-on-white brush style, flat, no photorealism, no 3D, no new objects, no text. "
          "Every colour stays cobalt blue on tin white.")
if VAR in ("b", "c"):
    PROMPT += (" Only the boats, the water and the small figures on the quay move; the buildings, the tile joints and every line "
               "elsewhere stay perfectly still. The last frame is identical to the first.")
if VAR == "c":   # after the 360p drafts: both added figures and boats that are not painted on the wall (draft a even swapped the
    #              palisade for sailboats); b held more, so the finals are b plus one sentence against the drafts' common failure
    PROMPT += " Do not add, remove or replace anything: only what is already painted moves, and only a little."
SEC = 6
USD_VIDEO_TOK = 12.0 / 1e6
USD_TEXT_OUT_TOK = 9.0 / 1e6
USD_IN_TOK = 1.5 / 1e6
TOK_PER_S = {"360p": 1931, "720p": 5792}[RES]
EST = round(SEC * TOK_PER_S * USD_VIDEO_TOK + 3000 * USD_TEXT_OUT_TOK + 4000 * USD_IN_TOK, 4)   # ~ $0.451

frame = base64.b64encode(open(os.path.join(WORK, "h4m_first_frame.jpg"), "rb").read()).decode()
body = {"model": MODEL,
        "input": [{"type": "image", "data": frame, "mime_type": "image/jpeg"},
                  {"type": "image", "data": frame, "mime_type": "image/jpeg"},
                  {"type": "text", "text": PROMPT}],
        "response_format": {"type": "video", "resolution": RES, "duration": "%ds" % SEC, "aspect_ratio": "16:9"},
        "background": False, "store": False}


def strip(o):
    if isinstance(o, dict):
        return {k: ("<%d base64 chars>" % len(v) if k == "data" and isinstance(v, str) else strip(v)) for k, v in o.items()}
    if isinstance(o, list):
        return [strip(v) for v in o]
    return o


for t in TAKES:
    n = ledger_open("gemini", MODEL, "H4 %s %s" % (RES, VAR), t, SEC, "s", round(TOK_PER_S * USD_VIDEO_TOK, 4), est_usd=EST,
                    note="first=last frame (study 6's quay crop, mosaic), %s, 16:9, %d s, prompt %s" % (RES, SEC, VAR))
    t0 = time.time()
    try:
        r = requests.post("https://generativelanguage.googleapis.com/v1beta/interactions",
                          headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"},
                          data=json.dumps(body), timeout=1200)
    except Exception as e:
        ledger_close(n, "client error (%s): billing unknown, check the console" % type(e).__name__, cost_usd=EST, note="counted at the estimate")
        print("take", t, "client error", type(e).__name__)
        break
    dt = round(time.time() - t0, 1)
    if r.status_code != 200:
        txt = r.text[:1500]
        open(os.path.join(WORK, "h4_%s%s_take%d_error.txt" % (RES, VAR, t)), "w", encoding="utf-8").write("HTTP %d\n%s" % (r.status_code, txt))
        ledger_close(n, "HTTP %d, no video (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt)
        print("take", t, "HTTP", r.status_code, txt[:600])
        break
    j = r.json()
    json.dump(strip(j), open(os.path.join(WORK, "h4_%s%s_take%d_response.json" % (RES, VAR, t)), "w"), indent=1)
    vid = None
    for st in j.get("steps", []):
        if st.get("type") == "model_output":
            for c in st.get("content", []):
                if c.get("type") == "video" and c.get("data"):
                    vid = base64.b64decode(c["data"])
    u = j.get("usage") or j.get("usage_metadata") or {}
    # the actual from the usage when it is reported, else the estimate
    out_tok = u.get("total_output_tokens"); th_tok = u.get("total_thought_tokens") or 0; in_tok = u.get("total_input_tokens") or 0
    if out_tok is not None:
        cost = round(out_tok * USD_VIDEO_TOK + th_tok * USD_TEXT_OUT_TOK + in_tok * USD_IN_TOK, 4)
        how = "from the usage (output tokens at the video rate, thought at the text rate)"
    else:
        cost, how = EST, "usage not reported: counted at the estimate"
    if vid:
        p = os.path.join(WORK, "h4_%s%s_take%d.mp4" % (RES, VAR, t))
        open(p, "wb").write(vid)
        total = ledger_close(n, "ok", cost_usd=cost, note=how, seconds_waited=dt, usage=u, bytes=len(vid))
        print("take", t, "ok", len(vid), "bytes", dt, "s", "cost", cost, "total", total, "usage", u)
    else:
        total = ledger_close(n, "200 but no video (status %s)" % j.get("status"), cost_usd=cost, note=how, seconds_waited=dt, usage=u)
        print("take", t, "no video", j.get("status"), u)
        break
