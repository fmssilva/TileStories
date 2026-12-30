"""U-WL-ART-1755 · sound drafts the Lab does not hold: ElevenLabs Sound Effects v3, 6 s (judge the timbre; the final is the picked
prompt at full length). The ledger row first (credits, no $); the actual = the account's count after minus before.
usage: python art_sound.py <out_dir> <prompt_id>...
"""
import sys, os, json, time, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close, ledger_load

OUT = sys.argv[1]; IDS = sys.argv[2:]
PROMPTS = {"fire_roar": "a large old building burning: deep roaring fire, crackling timber, beams cracking, no voices, no music",
           "wave_roar": "a huge sea wave rushing up a river onto the shore, a rising roar then crashing water and debris, no voices, no music",
           "rebuild": "an 18th-century building site: hand hammers on stone, a saw on wood, a cart's wooden wheels, distant workers' calls without words, no music"}
MODEL, SEC, EST = "eleven_text_to_sound_v3", 6, 70
H = {"xi-api-key": key("ELEVENLABS_API_KEY")}
os.makedirs(OUT, exist_ok=True)


def used():
    j = requests.get("https://api.elevenlabs.io/v1/user/subscription", headers=H, timeout=60).json()
    return j["character_count"]


for pid in IDS:
    if ledger_load()["total_eleven_credits"] + EST > 5000:
        print("stop: the credit cap"); break
    c0 = used()
    n = ledger_open("elevenlabs", MODEL, "ART-1755 sound " + pid, 1, SEC, "s", 0.0, est_usd=0.0, est_credits=EST,
                    note="U-WL-ART-1755 draft, %d s, mp3_44100_128; credits only" % SEC)
    t0 = time.time()
    r = requests.post("https://api.elevenlabs.io/v1/sound-generation", params={"output_format": "mp3_44100_128"},
                      headers={**H, "Content-Type": "application/json"},
                      data=json.dumps({"text": PROMPTS[pid], "model_id": MODEL, "duration_seconds": SEC}), timeout=600)
    dt = round(time.time() - t0, 1)
    c1 = used()
    if r.status_code != 200:
        ledger_close(n, "HTTP %d: %s" % (r.status_code, r.text[:200]), cost_usd=0.0, credits=c1 - c0, seconds_waited=dt); print(pid, r.status_code, r.text[:300]); break
    open(os.path.join(OUT, "sound_%s.mp3" % pid), "wb").write(r.content)
    ledger_close(n, "ok", cost_usd=0.0, credits=(c1 - c0) or None, seconds_waited=dt, bytes=len(r.content))   # 0 = the count lags: the estimate stands
    print(pid, "ok", len(r.content), "credits", c1 - c0)
