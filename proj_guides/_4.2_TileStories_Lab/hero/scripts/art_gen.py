"""U-WL-ART-1755 · draft takes for the acts, one paid call a take, the ledger row first (hero/COSTS.json via h4_lib: $10 a month per
provider; HERO_RUN_CAP for the round). Keys read in-process, sent only as a header.
  python art_gen.py img <in.jpg> <out_prefix> <aspect 16:9|4:3|...> <prompt_id> <take>...   Nano Banana 2.1 1K, the image + the prompt
  python art_gen.py vid <in.jpg> <out_prefix> <prompt_id> <loop|open> <take>...              Omni 1.2 Flash 360p 6 s; loop = first = last frame
The prompts live here by id (the record's make.prompt_id).
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close

STYLE = ("Keep the hand-painted 18th-century Portuguese azulejo style: cobalt blue on tin white, flat brushwork, the tile joints and "
         "every painted line in place; no photorealism, no 3D, no text.")
PROMPTS = {
    "a1_river_loop": "A blue-and-white azulejo tile painting comes gently alive. Locked-off camera, no zoom, no pan. The painted ships and "
                     "the small boats rock slowly on the river, their sails and flags stir in the wind, the water ripples. Only what is "
                     "already painted moves, and only a little; do not add, remove or replace anything. The last frame is identical to "
                     "the first. " + STYLE,
    "a2_wave": "The same azulejo tile painting, locked-off camera, no zoom, no pan. The river draws back, then a huge wave rises from the "
               "right and rolls across the painted water, tossing the painted ships and boats and breaking in white foam against the "
               "shore; spray flies up. Painted like the tiles: cobalt blue brushwork on tin white, flat, no photorealism, no 3D, no text.",
    "a1_dusk_colour": "Repaint this azulejo tile painting as the same scene at dusk in 1700: keep every line, building, ship and tile joint "
                      "exactly in place; warm candle light in the small windows of the palace and the houses, a few lanterns on the quay, "
                      "a deep blue evening sky, the cobalt drawing still visible, painted and flat, no photorealism, no text.",
    "a3_rebuild": "Repaint this azulejo tile painting as the same place a few years after the 1755 earthquake: wooden scaffolding and "
                  "cranes on the damaged buildings, new stone walls rising, workers and carts; keep every other line, the river and the "
                  "tile joints exactly in place. " + STYLE,
    "a3_today": "Repaint this azulejo tile painting as the same riverside view today, still painted as cobalt-blue azulejo tiles: the "
                "25 de Abril suspension bridge spanning the river in the background, modern boats and a ferry on the river, the riverside "
                "road; keep the monastery, the tower, the hills and every tile joint exactly in place. " + STYLE,
}


def b64(path):
    return base64.b64encode(open(path, "rb").read()).decode()


def img(src, out, aspect, pid, takes):
    MODEL, PRICE, EST, IN_TOK, TH_TOK = "gemini-nano-banana-2.1", 0.0336, 0.045, 1.5e-6, 7.5e-6
    body = {"contents": [{"role": "user", "parts": [{"inline_data": {"mime_type": "image/jpeg", "data": b64(src)}}, {"text": PROMPTS[pid]}]}],
            "generationConfig": {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": aspect, "imageSize": "1K"}}}
    url = "https://generativelanguage.googleapis.com/v1beta/models/%s:generateContent" % MODEL
    for t in takes:
        n = ledger_open("gemini", MODEL, "ART-1755 " + pid, t, 1, "image", PRICE, est_usd=EST, note="U-WL-ART-1755 draft %s" % pid)
        t0 = time.time()
        r = requests.post(url, headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"}, data=json.dumps(body), timeout=600)
        dt = round(time.time() - t0, 1)
        if r.status_code != 200:
            ledger_close(n, "HTTP %d, no image (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt); print(pid, t, "HTTP", r.status_code, r.text[:400]); break
        j = r.json(); u = j.get("usageMetadata", {}); data = None
        for c in j.get("candidates", []):
            for p in (c.get("content") or {}).get("parts", []):
                d = p.get("inlineData") or p.get("inline_data")
                if d and d.get("data"): data = base64.b64decode(d["data"])
        cost = round(PRICE + u.get("promptTokenCount", 0) * IN_TOK + u.get("thoughtsTokenCount", 0) * TH_TOK, 4)
        if data:
            open("%s_%s.png" % (out, t), "wb").write(data)
            ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(data)); print(pid, t, "ok", cost)
        else:
            ledger_close(n, "200 but no image", cost_usd=round(cost - PRICE, 4), seconds_waited=dt, usage=u); print(pid, t, "no image"); break


def vid(src, out, pid, mode, takes):
    MODEL, SEC, TOK = "gemini-omni-1.2-flash", 6, 1931
    VT, TT, IT = 12.0e-6, 9.0e-6, 1.5e-6
    EST = round(SEC * TOK * VT + 3000 * TT + 4000 * IT, 4)
    frame = {"type": "image", "data": b64(src), "mime_type": "image/jpeg"}
    inp = [frame, frame] if mode == "loop" else [frame]
    body = {"model": MODEL, "input": inp + [{"type": "text", "text": PROMPTS[pid]}],
            "response_format": {"type": "video", "resolution": "360p", "duration": "%ds" % SEC, "aspect_ratio": "16:9"}, "background": False, "store": False}
    for t in takes:
        n = ledger_open("gemini", MODEL, "ART-1755 " + pid, t, SEC, "s", round(TOK * VT, 4), est_usd=EST, note="U-WL-ART-1755 draft %s, %s, 360p" % (pid, mode))
        t0 = time.time()
        r = requests.post("https://generativelanguage.googleapis.com/v1beta/interactions",
                          headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"}, data=json.dumps(body), timeout=1200)
        dt = round(time.time() - t0, 1)
        if r.status_code != 200:
            ledger_close(n, "HTTP %d, no video (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt); print(pid, t, "HTTP", r.status_code, r.text[:400]); break
        j = r.json(); u = j.get("usage") or {}; data = None
        for st in j.get("steps", []):
            if st.get("type") == "model_output":
                for c in st.get("content", []):
                    if c.get("type") == "video" and c.get("data"): data = base64.b64decode(c["data"])
        ot = u.get("total_output_tokens")
        cost = round(ot * VT + (u.get("total_thought_tokens") or 0) * TT + (u.get("total_input_tokens") or 0) * IT, 4) if ot is not None else EST
        if data:
            open("%s_%s.mp4" % (out, t), "wb").write(data)
            ledger_close(n, "ok", cost_usd=cost, seconds_waited=dt, usage=u, bytes=len(data)); print(pid, t, "ok", cost)
        else:
            ledger_close(n, "200 but no video", cost_usd=cost, seconds_waited=dt, usage=u); print(pid, t, "no video", j.get("status")); break


if __name__ == "__main__":
    a = sys.argv
    if a[1] == "img":
        img(a[2], a[3], a[4], a[5], a[6:])
    elif a[1] == "vid":
        vid(a[2], a[3], a[4], a[5], a[6:])
    else:
        print(__doc__)
