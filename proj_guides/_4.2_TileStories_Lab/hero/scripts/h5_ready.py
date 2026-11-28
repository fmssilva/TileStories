"""H5 ready (drafts only, 2026-11-28): the bake-off's takes beside H4's drafts on the same chips, plus "only the boats move".
Usage: python -I h5_ready.py <h4_work_dir> <best_h5_take> "<why>"
"""
import sys, os, json, shutil, subprocess
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, ledger_load, cv2, np

WORK, BEST, WHY = sys.argv[1], sys.argv[2], sys.argv[3]
FF = os.environ["HERO_FFMPEG"]
OUT = os.path.join(HERO, "H5")
TK = os.path.join(OUT, "takes")
os.makedirs(TK, exist_ok=True)
M = json.load(open(os.path.join(WORK, "h4_measures.json")))
h5 = sorted(k for k in M if k.startswith("h5_"))
h4d = sorted(k for k in M if k.startswith("h4_360p"))
for t in h5:
    shutil.copy(os.path.join(WORK, t), os.path.join(TK, t.replace("h5_", "quay_")))
for f in ("h5_boat_mask.png", "h5_sam3_all.png"):
    shutil.copy(os.path.join(WORK, f), os.path.join(OUT, f.replace("h5_", "")))


def frames(p, n, w=420, h=236):
    out = []
    for i in [0, n // 3, 2 * n // 3, n - 1]:
        raw = subprocess.run([FF, "-v", "error", "-i", p, "-vf", "select=eq(n\\,%d),scale=%d:%d" % (i, w, h), "-frames:v", "1", "-f", "rawvideo",
                              "-pix_fmt", "bgr24", "-"], capture_output=True).stdout
        out.append(np.frombuffer(raw, np.uint8).reshape(h, w, 3) if len(raw) == w * h * 3 else np.zeros((h, w, 3), np.uint8))
    return out


def bar(t, w, col=(0, 0, 0)):
    b = np.full((26, w, 3), 255, np.uint8)
    cv2.putText(b, t, (6, 18), cv2.FONT_HERSHEY_SIMPLEX, 0.46, col, 1, cv2.LINE_AA)
    return b


wall = cv2.resize(cv2.imread(os.path.join(WORK, "h4m_first_frame.jpg")), (420, 236), interpolation=cv2.INTER_AREA)
bm = cv2.resize(cv2.imread(os.path.join(WORK, "h5_boat_mask.png"), cv2.IMREAD_GRAYSCALE), (420, 236), interpolation=cv2.INTER_NEAREST)
wm = wall.copy()
cnt, _ = cv2.findContours((bm > 127).astype(np.uint8), cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
cv2.drawContours(wm, cnt, -1, (0, 140, 255), 2)
rows = []
for t in h4d + h5:
    m = M[t]
    fr = frames(os.path.join(WORK, t), m["frames"])
    cells = [wm] + fr
    names = ["the wall + the boats' mask (SAM 3)", "frame 0", "1/3", "2/3", "last"]
    r = np.hstack(sum([[np.vstack([bar(nm, 420), c]), np.full((262, 6, 3), 255, np.uint8)] for nm, c in zip(names, cells)], [])[:-1])
    star = " BEST H5" if t == BEST else (" (H4 draft)" if t.startswith("h4_") else "")
    txt = "%s%s: frame0 dE %.1f, last %.1f, drift %.1f px, grid dL %.1f, quay/above x%.1f, palette dE %.1f, seam x%.1f, boats/rest-of-band x%.2f, moving outside boats %.0f %%" % (
        t, star, m["frame0_dE"], m["last_dE"], m["drift_px_720p"], m["grid_dL_mean"], m["motion_ratio"], m["palette_dE_moving"], m["seam_ratio"],
        m.get("boats_only_ratio", float("nan")), 100 * m.get("moving_outside_boats_share", float("nan")))
    rows += [bar(txt, r.shape[1], (0, 0, 180) if "BEST" in star else (0, 0, 0)), r, np.full((8, r.shape[1], 3), 255, np.uint8)]
W = rows[1].shape[1]
sheet = np.vstack([bar("H5 drafts (Wan 2.2 VACE 480p with the boats' mask; Kling 3.0 Std 5 s, start = end) beside H4's 360p drafts, the same chips", W)] + rows)
cv2.imwrite(os.path.join(OUT, "contact.png"), sheet)

L = ledger_load()
r5 = [r for r in L["rows"] if r["hero"].startswith("H5")]
ready = {
    "asset": "H5 · the bake-off: Wan 2.2 VACE (masked) vs Kling 3.0 Std, drafts only",
    "status": "drafts ready for the developer's pick; no final (the developer picks first)",
    "made": "2026-11-28",
    "input": "the same frame as H4: study 6's quay crop from the registered mosaic (Lab x 380-800, y 646.75-883, 16:9); inputRights prototype",
    "prompt": "H4's prompt a (study 6, word for word)",
    "jobs": {
        "sam3": "fal-ai/sam-3/image, prompt 'boat': 4 masks (three beached hulls at Lab x 380-430, one at x 580-625); their union dilated 20 px = the boats' mask",
        "vace": "fal-ai/wan-vace-14b/inpainting, 480p, 16:9, 81 frames at 16 fps (5.06 s, $0.04/s = $0.20 a take); source = the still quay frame as an 81-frame "
                "clip, mask_image_url = the boats' mask, first_frame_url = the frame; negative prompt replaced (fal's default asks against 'painting, artwork, style')",
        "kling": "fal-ai/kling-video/v3/standard/image-to-video, start = end = the frame, 5 s, audio off ($0.084/s = $0.42; no resolution option)"},
    "takes": {t: M[t] for t in h5},
    "h4_drafts_beside": {t: M[t] for t in h4d},
    "chips_how": "scripts/h4_post.py measure (as H4), plus boats_only_ratio = the motion inside the boats' mask over the motion in the rest of the quay band, "
                 "moving_outside_boats_share = the share of the frame moving (std of L > 3) outside the boats",
    "best": {"take": BEST.replace("h5_", "quay_"), "why": WHY},
    "files": {"takes": {t.replace("h5_", "quay_"): "H5/takes/" + t.replace("h5_", "quay_") for t in h5}, "boat_mask": "H5/boat_mask.png",
              "sam3_masks": "H5/sam3_all.png", "contact": "H5/contact.png"},
    "label": "Animated with AI",
    "ledger": r5,
    "cost_usd": round(sum(r["cost_usd"] or 0 for r in r5), 4),
    "waiting": "the final (VACE at 720p, $0.08/s, or Kling) waits for the developer's pick",
}
json.dump(ready, open(os.path.join(OUT, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("ok", ready["cost_usd"])
