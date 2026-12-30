"""S-WL-CINEMA · draft frames of the mosaic <-> cinema spectrum, one paid call a take, the ledger row first (hero/COSTS.json via h4_lib).
Always edits from the ORIGINAL wall crop (never chains edits: drift and grid artifacts compound).
  HERO_RUN=cin HERO_RUN_CAP=2 python cinema_gen.py <in.jpg> <out_prefix> <prompt_id> <take>...
Nano Banana 2.1 1K, 16:9. The prompts live here by id.
"""
import sys, os, json, base64, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close

KEEP = ("Keep the exact composition: every hill, building, the tower, the monastery, the quay, the bridge, every ship and boat stay in exactly "
        "the same place and size, the horizon at the same height; the square tile grid stays as fine faint joint lines over the whole panel. "
        "The dark band above the panel stays dark. No text, no frame, no border.")
PROMPTS = {
    "s2_painted_1700": "Repaint this blue-and-white azulejo tile panel as a full-colour 18th-century oil painting of the same Lisbon riverside "
                       "(Belem) in 1700 on a warm late afternoon: ochre and white houses, terracotta roofs, green and olive hills, a blue-green "
                       "river, a warm sky with soft clouds, small figures on the quay; painterly brushwork, still a painting, not a photograph. " + KEEP,
    "s3_cinema_1700": "Turn this azulejo tile panel into a cinematic, richly detailed matte painting of the same view: the Lisbon riverside at "
                      "Belem in 1700 at golden hour, like high-end film concept art. Warm low sun from the left, volumetric light and haze over "
                      "the hills, chimney smoke, many period figures, carts and horses on the quay, ships with full sails, the river glittering "
                      "with reflections, deep atmospheric perspective, emotion and life. " + KEEP,
    "s3_cinema_1756": "Turn this azulejo tile panel into a cinematic, richly detailed matte painting of the same view in 1756, one year after the "
                      "great earthquake: the same buildings now half ruined, wooden scaffolds and timber cranes on them, new stone walls rising, "
                      "stone blocks on the quay, workers, carts and oxen, dust glowing in warm low golden light, ships on the river, like "
                      "high-end film concept art. " + KEEP,
}
MODEL, PRICE, EST, IN_TOK, TH_TOK = "gemini-nano-banana-2.1", 0.0336, 0.045, 1.5e-6, 7.5e-6


def main(src, out, pid, takes):
    body = {"contents": [{"role": "user", "parts": [{"inline_data": {"mime_type": "image/jpeg", "data": base64.b64encode(open(src, "rb").read()).decode()}},
                                                     {"text": PROMPTS[pid]}]}],
            "generationConfig": {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "16:9", "imageSize": "1K"}}}
    url = "https://generativelanguage.googleapis.com/v1beta/models/%s:generateContent" % MODEL
    for t in takes:
        n = ledger_open("gemini", MODEL, "WL-CINEMA " + pid, t, 1, "image", PRICE, est_usd=EST, note="S-WL-CINEMA draft %s over face_print_v2_a" % pid)
        t0 = time.time()
        r = requests.post(url, headers={"x-goog-api-key": key("GEMINI_API_KEY"), "Content-Type": "application/json"}, data=json.dumps(body), timeout=600)
        dt = round(time.time() - t0, 1)
        if r.status_code != 200:
            ledger_close(n, "HTTP %d, no image (not billed)" % r.status_code, cost_usd=0.0, seconds_waited=dt); print(pid, t, "HTTP", r.status_code, r.text[:300]); break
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


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2], sys.argv[3], sys.argv[4:])
