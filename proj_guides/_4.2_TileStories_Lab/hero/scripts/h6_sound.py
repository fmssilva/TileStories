"""H6 sound beds: ElevenLabs Sound Effects v3, loop on, 20 s, 3 takes of each of study 6's two prompts.
Each call's ledger row is written BEFORE the call (est 800 credits); the actual credits are the account's count read after minus before.
Usage: python -I h6_sound.py <out_dir> river|market <take> [<take> ...]
"""
import sys, os, json, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close, ledger_load

OUT, WHICH = sys.argv[1], sys.argv[2]
TAKES = [int(t) for t in sys.argv[3:]]
PROMPTS = {"river": "gentle river water lapping at a stone quay, distant gulls, no voices, no music",
           "market": "a quiet 18th-century market murmur, far away, no clear words"}
MODEL, SEC, EST = "eleven_text_to_sound_v3", 20, 800
H = {"xi-api-key": key("ELEVENLABS_API_KEY")}


def used():
    r = requests.get("https://api.elevenlabs.io/v1/user/subscription", headers=H, timeout=60)
    r.raise_for_status()
    j = r.json()
    return j["character_count"], j["character_limit"]


for t in TAKES:
    c0, lim = used()
    if lim - c0 < 5000:
        print("stop: under 5,000 credits remain"); break
    if ledger_load()["total_eleven_credits"] + EST > 5000:
        print("stop: the H6 credit cap"); break
    n = ledger_open("elevenlabs", MODEL, "H6 sound " + WHICH, t, SEC, "s", 0.0, est_usd=0.0, est_credits=EST,
                    note="loop on, %d s, mp3_44100_128; the plan's credits (Creator), no $" % SEC)
    t0 = time.time()
    r = requests.post("https://api.elevenlabs.io/v1/sound-generation", params={"output_format": "mp3_44100_128"},
                      headers=dict(H, **{"Content-Type": "application/json"}),
                      data=json.dumps({"text": PROMPTS[WHICH], "model_id": MODEL, "duration_seconds": SEC, "loop": True}), timeout=600)
    dt = round(time.time() - t0, 1)
    if r.status_code != 200:
        c1, _ = used()
        ledger_close(n, "HTTP %d: %s" % (r.status_code, r.text[:300]), cost_usd=0.0, credits=c1 - c0, seconds_waited=dt)
        print("take", t, "HTTP", r.status_code, r.text[:400]); break
    p = os.path.join(OUT, "sound_%s_%d.mp3" % (WHICH, t))
    open(p, "wb").write(r.content)
    time.sleep(2)
    c1, _ = used()
    hdr = {k: v for k, v in r.headers.items() if any(s in k.lower() for s in ("cost", "character", "credit", "request-id"))}
    cr = hdr.get("character-cost") or hdr.get("x-character-count")
    cr = int(float(cr)) if cr else (c1 - c0 if c1 > c0 else None)
    ledger_close(n, "ok", cost_usd=0.0, credits=cr if cr is not None else EST, seconds_waited=dt, bytes=len(r.content),
                 account_before=c0, account_after=c1, headers=hdr,
                 note=None if cr is not None else "the account's count had not moved yet: counted at the estimate")
    print("take", t, "ok", len(r.content), "bytes", dt, "s, credits", cr, hdr)
