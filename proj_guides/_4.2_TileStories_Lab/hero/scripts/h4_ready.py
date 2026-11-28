"""H4 ready: H4 was stopped before any video (the Gemini key is on the free tier: Omni has no free tier, limit 0, HTTP 429,
not billed). This writes what is ready for the rerun: the uploaded frame 0, its window, the contact sheet (frame 0 against the
wall, the colour gap the palette lock must close, measured), and READY.json with status "stopped".
Usage: python -I h4_ready.py <work_dir>
"""
import sys, os, json, shutil
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, ledger_load, cv2, np

WORK = sys.argv[1]
OUT = os.path.join(HERO, "H4")
os.makedirs(OUT, exist_ok=True)
win = json.load(open(os.path.join(WORK, "h4_window.json")))
X0, Y0, X1, Y1 = win["window_lab_px"]
S = win["px_per_lab_px"]
f0 = cv2.imread(os.path.join(WORK, "h4_first_frame.jpg"))
wall = cv2.imread(os.path.join(WORK, "h4_wall_window.png"))
shutil.copy(os.path.join(WORK, "h4_first_frame.jpg"), os.path.join(OUT, "quay_first_frame.jpg"))


def lab(im):
    return cv2.cvtColor(im.astype(np.float32) / 255, cv2.COLOR_BGR2LAB)


def de76(a, b):
    return np.sqrt(((lab(a) - lab(b)) ** 2).sum(axis=2))


band = (int((760 - Y0) * S), 720)
d_raw = de76(f0, wall)
# the palette lock's first step as it will run on the takes: a per-channel colour map fitted from frame 0 to the wall
# (a 2nd-order polynomial in RGB, least squares), applied to frame 0 itself: what is left is the floor of the frame-0 difference
A = f0.reshape(-1, 3).astype(np.float64) / 255
B = wall.reshape(-1, 3).astype(np.float64) / 255
F = np.hstack([A, A ** 2, A[:, [0]] * A[:, [1]], A[:, [1]] * A[:, [2]], A[:, [0]] * A[:, [2]], np.ones((len(A), 1))])
coef, *_ = np.linalg.lstsq(F, B, rcond=None)
mapped = np.clip(F @ coef, 0, 1).reshape(f0.shape)
mapped = (mapped * 255).round().astype(np.uint8)
d_map = de76(mapped, wall)
g0 = cv2.GaussianBlur(cv2.cvtColor(f0, cv2.COLOR_BGR2GRAY), (0, 0), 3).astype(np.float32)
g1 = cv2.GaussianBlur(cv2.cvtColor(wall, cv2.COLOR_BGR2GRAY), (0, 0), 3).astype(np.float32)
shift, resp = cv2.phaseCorrelate(g1, g0)
meas = {"frame0_vs_wall_dE76_mean_raw": round(float(d_raw.mean()), 2),
        "frame0_vs_wall_dE76_mean_after_colour_map": round(float(d_map.mean()), 2),
        "frame0_vs_wall_dE76_p95_after_colour_map": round(float(np.percentile(d_map, 95)), 2),
        "frame0_vs_wall_dE76_mean_after_colour_map_quay_band": round(float(d_map[band[0]:].mean()), 2),
        "frame0_vs_wall_shift_px_at_720p": [round(shift[0], 2), round(shift[1], 2)],
        "note": "frame 0 here is the uploaded Commons frame, not a take: these are the floor the takes start from. The Lab host draws "
                "frame 0 from the wall itself (call 115, P9.3), so only the moving parts carry this gap"}

# the contact sheet: the wall | frame 0 as uploaded | frame 0 after the colour map, each with the quay band and study 6's crop marked
def mark(im, title):
    im = im.copy()
    yb = int((760 - Y0) * S)
    cv2.rectangle(im, (0, yb), (1279, 719), (0, 160, 255), 3)
    # study 6's quay crop x 380-800: only its right part (580-800) lies in this window
    cv2.rectangle(im, (0, yb), (int((800 - X0) * S), 719), (0, 0, 220), 2)
    cv2.rectangle(im, (0, 0), (1279, 36), (255, 255, 255), -1)
    cv2.putText(im, title, (10, 26), cv2.FONT_HERSHEY_SIMPLEX, 0.75, (0, 0, 0), 2, cv2.LINE_AA)
    return im


panels = [mark(wall, "The wall (the Lab photo + Commons detail), Lab x 580-1000, y 646.75-883"),
          mark(f0, "Frame 0 = last frame as uploaded (the Commons photo only): dE76 %.1f" % meas["frame0_vs_wall_dE76_mean_raw"]),
          mark(mapped, "Frame 0 after the palette lock's colour map: dE76 %.1f (quay band %.1f)" % (
              meas["frame0_vs_wall_dE76_mean_after_colour_map"], meas["frame0_vs_wall_dE76_mean_after_colour_map_quay_band"]))]
sheet = np.vstack([np.vstack([p, np.full((10, 1280, 3), 255, np.uint8)]) for p in panels])
foot = np.full((70, 1280, 3), 255, np.uint8)
cv2.putText(foot, "STOPPED before any take: the Gemini key is on the free tier (Omni 1.2 Flash: limit 0, HTTP 429, not billed).",
            (10, 25), cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 0, 200), 1, cv2.LINE_AA)
cv2.putText(foot, "Orange: the quay band (living region). Red: the part of study 6's quay crop (x 380-800) in this window.",
            (10, 55), cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 0, 0), 1, cv2.LINE_AA)
cv2.imwrite(os.path.join(OUT, "contact.png"), np.vstack([sheet, foot]))

L = ledger_load()
rows = [r for r in L["rows"] if r["hero"] == "H4"]
ready = {
    "asset": "H4 · the living quay (Gemini Omni 1.2 Flash)",
    "status": "stopped: no take made",
    "made": "2026-11-28",
    "why": "The Gemini API key is on the free tier. gemini-omni-1.2-flash has no free tier (pricing page, checked 2026-11-28): the first take "
           "returned HTTP 429 'limit: 0 requests per day on Free Tier', not billed. Per the brief, H4 stopped; no other paid model was tried.",
    "checked": {"model_listed": "models/gemini-omni-1.2-flash (Gemini Omni 1.2 Flash, version 001, generateContent; video through POST v1beta/interactions)",
                "price": "$12.00 per 1M video output tokens, 5,792 tokens per s at 720p = about $0.0695 per s (study: $0.07); thinking $9.00 per 1M; "
                         "input $1.50 per 1M; free tier: not available (aistudio.google.com/docs/pricing, 2026-11-28)",
                "quote": "4 takes x 6 s x $0.0695 = $1.67 (+ about $0.03 thinking and inputs)",
                "api": "interactions: input [frame 0 image, the same image as the last frame, the prompt], response_format {type video, resolution 720p, "
                       "duration 6s, aspect_ratio 16:9}; first+last frame allows 3-10 s; audio is always generated (dropped in post)"},
    "files": {"frame0": {"path": "H4/quay_first_frame.jpg", "bytes": os.path.getsize(os.path.join(OUT, "quay_first_frame.jpg")),
                         "size_px": [1280, 720], "note": "the first and the last frame to upload: the Commons photo only, warped into the Lab frame"},
              "contact": {"path": "H4/contact.png", "note": "the wall | frame 0 as uploaded | frame 0 after the colour map"}},
    "crop_lab_px": {"window": {"x0": X0, "y0": Y0, "x1": X1, "y1": Y1}, "living_band": {"x0": X0, "y0": 760, "x1": X1, "y1": 883},
                    "study_crop": {"x0": 380, "y0": 760, "x1": 800, "y1": 883},
                    "why_moved": "Lab x < 575.5 has no open-licence source: only the Lab photo ((c) DDF/IMC, input rights unknown), which is never "
                                 "uploaded (study 4.5 rule 2). The window keeps the crop's 420 Lab px width and the quay band, moved 200 px right "
                                 "onto the Commons photo (boats and the three walking figures at Lab x 820-870 are inside it), and is 16:9 for 720p."},
    "label": "Animated with AI",
    "source": {"photo": "Wikimedia Commons, File:Museu do Azulejo - Lisboa - Portugal (51193736496).jpg", "author": "Vitor Oliveira (Flickr: Portuguese_eyes)",
               "licence": "CC BY-SA 2.0", "input_rights": "prototype", "attribution": "Photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons"},
    "quote_line": "4 takes · about $1.70 · Gemini this month $0.00 of $10",
    "prompt": "A blue-and-white 18th-century Portuguese azulejo tile painting comes gently alive. Locked-off camera, no zoom, no pan. The small boats rock "
              "slowly on the river, two painted figures walk a few steps along the quay, the water ripples. Keep the hand-painted cobalt-on-white brush "
              "style, flat, no photorealism, no 3D, no new objects, no text. Every colour stays cobalt blue on tin white.",
    "judge_measures": meas,
    "post_planned": ["drop the audio", "ping-pong (frames 0..N-1, N-2..1: a 12 s loop)", "the mask of what moves: the per-pixel temporal deviation of the take "
                     "(after the colour map), thresholded, closed, kept inside the quay band, feathered 2 cm", "palette lock: the frame-0 colour map "
                     "(2nd-order RGB polynomial fitted frame 0 -> wall) on every frame, then chroma clamped to the wall's cobalt-white axis",
                     "the grout overlay: H3/grout_overlay.png covers this window (Lab x 560-1000, y 200-883), drawn unshifted on top",
                     "stacked-alpha MP4 (colour over alpha, H.264 High, BT.709, faststart) of the band's mask box",
                     "measures: frame-0 dE vs the wall, grid steadiness (the grout lines' phase-correlation drift per frame), palette dE95, loop seam "
                     "(frame N-1 vs 0 against the mean frame step)"],
    "ledger": rows,
    "suggested_record": {"id": "h4_quay_living", "kind": "video", "role": "living", "name": "The quay, living (Gemini Omni, 6 s, ping-pong)",
                         "home": "pois/ribeira_palace", "review": "draft", "moves": True,
                         "files": {"lab": "hero/H4/quay_living_stacked.mp4", "unity": "hero/H4/quay_living_stacked.mp4"},
                         "format": {"codec": "h264-stacked-alpha", "w": 1280, "h": "the band's mask box", "fps": 24, "s": 6, "loop": "pingpong"},
                         "fits": {"wall": "lisbon_1755", "box": [290, 380, 500, 441.5], "frame0": True, "feather_cm": 2, "grout": True, "palette": "panel"},
                         "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-omni-1.2-flash", "version": "001", "inputs": ["media:wall_source_commons"],
                                  "takes": 4, "picked": None, "cost": {"usd": None}, "when": "2026-11",
                                  "steps": ["commons warp to the Lab frame", "first=last frame", "pingpong", "motion mask", "palette", "grout", "stacked alpha"]},
                         "inputRights": "prototype", "fallback": "look:wl_flow_river", "still": "the wall (frame 0)",
                         "note": "fits.box in wall units (Lab px / 2): Lab x 580-1000, y 760-883"},
    "rerun": "enable billing on the Gemini key's Google Cloud project (AI Studio > Get API key > the project > Set up billing; a $10 budget alert), then: "
             "python h4_prep.py <work>; python h4_generate.py <work> 1 2 3 4",
}
json.dump(ready, open(os.path.join(OUT, "READY.json"), "w"), indent=1, ensure_ascii=False)
print(json.dumps(meas, indent=1))
