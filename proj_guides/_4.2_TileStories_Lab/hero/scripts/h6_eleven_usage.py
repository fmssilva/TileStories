"""H6 sound: read the ElevenLabs account's usage this cycle (free call). Prints counts only, never the key.
Usage: python -I h6_eleven_usage.py <out.json>
"""
import sys, os, json, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, now

h = {"xi-api-key": key("ELEVENLABS_API_KEY")}
r = requests.get("https://api.elevenlabs.io/v1/user/subscription", headers=h, timeout=60)
print("HTTP", r.status_code)
if r.status_code != 200:
    print(r.text[:500])
    sys.exit(1)
j = r.json()
keep = {k: j.get(k) for k in ("tier", "character_count", "character_limit", "next_character_count_reset_unix", "status",
                              "billing_period", "character_refresh_period", "can_extend_character_limit", "allowed_to_extend_character_limit")}
keep["remaining"] = (j.get("character_limit") or 0) - (j.get("character_count") or 0)
keep["read"] = now()
json.dump(keep, open(sys.argv[1], "w"), indent=1)
print(json.dumps(keep, indent=1))
