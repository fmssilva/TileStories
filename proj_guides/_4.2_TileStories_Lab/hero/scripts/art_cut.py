"""U-WL-ART-1755 · cut-outs from the panel by SAM 3 on fal ($0.005 a call; the ledger row first, h4_lib caps).
usage: python art_cut.py <in.jpg> <prompt> <out_dir>
Writes <out_dir>/<prompt>_mask<i>.png (one per object), <prompt>_all.png and <prompt>_cut<i>.png (RGBA, trimmed to its box).
"""
import sys, os, json, time, base64, requests
import numpy as np, cv2
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close

SRC, PROMPT, OUT = sys.argv[1:4]
os.makedirs(OUT, exist_ok=True)
H = {"Authorization": "Key " + key("FAL_KEY"), "Content-Type": "application/json"}
img = cv2.imread(SRC); h, w = img.shape[:2]
payload = {"image_url": "data:image/jpeg;base64," + base64.b64encode(open(SRC, "rb").read()).decode(), "prompt": PROMPT,
           "apply_mask": False, "return_multiple_masks": True, "max_masks": 16, "sync_mode": True, "output_format": "png"}
n = ledger_open("fal", "fal-ai/sam-3/image", "ART-1755 cut " + PROMPT, 1, 1, "request", 0.005, est_usd=0.005,
                note="U-WL-ART-1755 SAM 3 '%s' on %s" % (PROMPT, os.path.basename(SRC)))
t0 = time.time()
r = requests.post("https://queue.fal.run/fal-ai/sam-3/image", headers=H, data=json.dumps(payload), timeout=300)
if r.status_code not in (200, 201, 202):
    ledger_close(n, "HTTP %d at submit (not billed)" % r.status_code, cost_usd=0.0); print("submit", r.status_code, r.text[:300]); sys.exit(1)
j = r.json()
while time.time() - t0 < 900:
    time.sleep(3)
    try:
        if requests.get(j["status_url"], headers=H, timeout=60).json().get("status") == "COMPLETED": break
    except Exception:
        pass
res = requests.get(j["response_url"], headers=H, timeout=120)
if res.status_code != 200:
    ledger_close(n, "HTTP %d at result" % res.status_code, cost_usd=0.0 if res.status_code in (400, 422) else 0.005); print(res.text[:300]); sys.exit(1)
out = res.json()
ledger_close(n, "ok", cost_usd=0.005, seconds_waited=round(time.time() - t0, 1), request_id=j.get("request_id"))
acc = np.zeros((h, w), np.uint8); k = 0
for f in out.get("masks") or []:
    u = f["url"]
    b = base64.b64decode(u.split(",", 1)[1]) if u.startswith("data:") else requests.get(u, timeout=120).content
    m = cv2.imdecode(np.frombuffer(b, np.uint8), cv2.IMREAD_UNCHANGED)
    if m.ndim == 3: m = m[..., 3] if m.shape[2] == 4 else cv2.cvtColor(m, cv2.COLOR_BGR2GRAY)
    m = cv2.resize(m, (w, h), interpolation=cv2.INTER_NEAREST)
    ys, xs = np.nonzero(m > 127)
    if len(ys) < 50: continue
    cv2.imwrite(os.path.join(OUT, "%s_mask%d.png" % (PROMPT, k)), m)
    y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
    cut = np.dstack([img[y0:y1, x0:x1], cv2.GaussianBlur(m[y0:y1, x0:x1], (0, 0), 0.7)])
    cv2.imwrite(os.path.join(OUT, "%s_cut%d.png" % (PROMPT, k)), cut)
    acc = np.maximum(acc, m); k += 1
cv2.imwrite(os.path.join(OUT, "%s_all.png" % PROMPT), acc)
print(PROMPT, "objects", k, "scores", out.get("scores"))
