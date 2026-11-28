"""List the Gemini API's models (free call) and print the video and image ones. Usage: python -I h4_models.py <out.json>"""
import sys, os, json, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key

out = []
tok = None
while True:
    params = {"pageSize": 1000}
    if tok:
        params["pageToken"] = tok
    r = requests.get("https://generativelanguage.googleapis.com/v1beta/models", params=params,
                     headers={"x-goog-api-key": key("GEMINI_API_KEY")}, timeout=60)
    print("HTTP", r.status_code)
    if r.status_code != 200:
        print(r.text[:800])
        break
    j = r.json()
    out += j.get("models", [])
    tok = j.get("nextPageToken")
    if not tok:
        break
json.dump(out, open(sys.argv[1], "w"), indent=1)
for m in out:
    n = m["name"]
    meth = ",".join(m.get("supportedGenerationMethods", []))
    if any(s in n.lower() for s in ("veo", "omni", "video", "image", "banana", "imagen")) or "predictLongRunning" in meth:
        print(n, "|", m.get("displayName"), "|", meth, "|", m.get("version"))
print(len(out), "models")
