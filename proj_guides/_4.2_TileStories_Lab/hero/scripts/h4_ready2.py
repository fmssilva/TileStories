"""H4 ready, run 2 (2026-11-28, after billing): READY.json and contact.png from the takes, the measures and the finish.
Usage: python -I h4_ready2.py <work_dir> <best_take_file> "<why>"
"""
import sys, os, json, shutil, subprocess
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, ledger_load, cv2, np

WORK, BEST, WHY = sys.argv[1], sys.argv[2], sys.argv[3]
FF = os.environ["HERO_FFMPEG"]
OUT = os.path.join(HERO, "H4")
TK = os.path.join(OUT, "takes")
os.makedirs(TK, exist_ok=True)
M = json.load(open(os.path.join(WORK, "h4_measures.json")))
fin = json.load(open(os.path.join(WORK, "h4_finish.json")))
win = json.load(open(os.path.join(WORK, "h4m_window.json")))
X0, Y0, X1, Y1 = win["window_lab_px"]
takes = sorted(k for k in M if k.startswith("h4_"))
for t in takes:
    shutil.copy(os.path.join(WORK, t), os.path.join(TK, t.replace("h4_", "quay_")))
# the old run-1 frame (the Commons window) is replaced by run 2's frame
if os.path.exists(os.path.join(OUT, "quay_first_frame.jpg")):
    os.remove(os.path.join(OUT, "quay_first_frame.jpg"))
shutil.copy(os.path.join(WORK, "h4m_first_frame.jpg"), os.path.join(OUT, "quay_first_frame.jpg"))


def frames(p, idx, w=420, h=236):
    out = []
    for i in idx:
        raw = subprocess.run([FF, "-v", "error", "-i", p, "-vf", "select=eq(n\\,%d),scale=%d:%d" % (i, w, h), "-frames:v", "1", "-f", "rawvideo",
                              "-pix_fmt", "bgr24", "-"], capture_output=True).stdout
        out.append(np.frombuffer(raw, np.uint8).reshape(h, w, 3) if len(raw) == w * h * 3 else np.zeros((h, w, 3), np.uint8))
    return out


def bar(t, w, col=(0, 0, 0)):
    b = np.full((26, w, 3), 255, np.uint8)
    cv2.putText(b, t, (6, 18), cv2.FONT_HERSHEY_SIMPLEX, 0.48, col, 1, cv2.LINE_AA)
    return b


wall = cv2.resize(cv2.imread(os.path.join(WORK, "h4m_first_frame.jpg")), (420, 236), interpolation=cv2.INTER_AREA)
rows = []
for t in takes:
    m = M[t]
    p = os.path.join(WORK, t)
    n = m["frames"]
    fr = frames(p, [0, n // 3, 2 * n // 3, n - 1])
    d0 = cv2.absdiff(fr[0], wall)
    d0 = cv2.applyColorMap(cv2.convertScaleAbs(cv2.cvtColor(d0, cv2.COLOR_BGR2GRAY), alpha=4), cv2.COLORMAP_INFERNO)
    cells = [wall, d0] + fr
    names = ["the wall (= frame sent)", "|frame 0 - wall| x4", "frame 0", "1/3", "2/3", "last"]
    r = np.hstack(sum([[np.vstack([bar(nm, 420), c]), np.full((262, 6, 3), 255, np.uint8)] for nm, c in zip(names, cells)], [])[:-1])
    star = " BEST" if t == os.path.basename(BEST) else ""
    t1 = "%s%s: frame0 dE %.1f, last dE %.1f, drift %.1f px, grid dL %.1f (worst %.1f), motion quay/above %.2f/%.2f (x%.1f), palette dE %.1f, seam x%.1f" % (
        t, star, m["frame0_dE"], m["last_dE"], m["drift_px_720p"], m["grid_dL_mean"], m["grid_dL_worst"], m["motion_band"], m["motion_above"],
        m["motion_ratio"], m["palette_dE_moving"], m["seam_ratio"])
    rows += [bar(t1, r.shape[1], (0, 0, 180) if star else (0, 0, 0)), r, np.full((8, r.shape[1], 3), 255, np.uint8)]
W = rows[1].shape[1]
# the finished band on the wall: 4 frames of the ping-pong, composited over the wall's band
fp = os.path.join(OUT, "quay_living_draft_stacked.mp4")
hh = fin["size_px"][1] // 2
nf = fin["frames"]
comp_cells = []
mosaic = cv2.imread(os.path.join(WORK, "h4m_first_frame.jpg"))
for i in [0, nf // 4, nf // 2, 3 * nf // 4]:
    raw = subprocess.run([FF, "-v", "error", "-i", fp, "-vf", "select=eq(n\\,%d)" % i, "-frames:v", "1", "-f", "rawvideo", "-pix_fmt", "bgr24", "-"],
                         capture_output=True).stdout
    f = np.frombuffer(raw, np.uint8).reshape(2 * hh, 1280, 3)
    c, a = f[:hh].astype(np.float32), f[hh:, :, :1].astype(np.float32) / 255
    w = mosaic[-hh:].astype(np.float32) if hh <= 720 else mosaic.astype(np.float32)
    comp = (w * (1 - a) + c).clip(0, 255).astype(np.uint8)       # straight colour premultiplied by the encoder step: c = colour * a
    comp_cells.append(np.vstack([bar("finished, frame %d of %d (ping-pong) on the wall's band" % (i, nf), 1280 // 2), cv2.resize(comp, (640, hh // 2))]))
fin_row = np.vstack([np.hstack([comp_cells[0], np.full((comp_cells[0].shape[0], 6, 3), 255, np.uint8), comp_cells[1]]),
                     np.hstack([comp_cells[2], np.full((comp_cells[2].shape[0], 6, 3), 255, np.uint8), comp_cells[3]])])
mask = cv2.cvtColor(cv2.resize(cv2.imread(os.path.join(OUT, "quay_mask.png"), cv2.IMREAD_GRAYSCALE), (640, hh // 2)), cv2.COLOR_GRAY2BGR)
fin_row = np.hstack([fin_row, np.full((fin_row.shape[0], 6, 3), 255, np.uint8),
                     np.vstack([bar("the mask (alpha) of what moves", 640), mask, np.full((fin_row.shape[0] - mask.shape[0] - 26, 640, 3), 255, np.uint8)])])
fin_row = np.hstack([fin_row, np.full((fin_row.shape[0], max(0, W - fin_row.shape[1]), 3), 255, np.uint8)])[:, :max(W, fin_row.shape[1])]
if fin_row.shape[1] != W:
    rows = [np.hstack([r, np.full((r.shape[0], fin_row.shape[1] - r.shape[1], 3), 255, np.uint8)]) if r.shape[1] < fin_row.shape[1] else r for r in rows]
    W = fin_row.shape[1]
t2 = "Finished (%s): frame 0 on the wall dE %.3f, palette dE after the lock %.1f, ping-pong seam x%.2f, grid dL on the wall's joints %.2f, moving %.0f %% of the band" % (
    fin["from"], fin["frame0_on_wall_dE"], fin["palette_dE_moving_after_lock"], fin["seam_ratio_pingpong"], fin["grid_dL_on_wall_joints"], 100 * fin["moving_share_of_band"])
sheet = np.vstack([bar("H4 · the living quay: Gemini Omni 1.2 Flash, first = last frame = the wall (Lab x 380-800, y 646.75-883); quay band y 760-883", W)] + rows +
                  [bar(t2, W, (0, 0, 180)), fin_row])
cv2.imwrite(os.path.join(OUT, "contact.png"), sheet)

L = ledger_load()
rows_h4 = [r for r in L["rows"] if r["hero"].startswith("H4")]
run2 = round(sum(r["cost_usd"] or 0 for r in rows_h4 if r.get("run") == "2"), 4)
best_name = os.path.basename(BEST).replace("h4_", "quay_")
ready = {
    "asset": "H4 · the living quay (Gemini Omni 1.2 Flash)",
    "status": "drafts ready for the developer's pick; the 720p final is waiting for the developer's pick",
    "rule": "the developer, 2026-11-28: drafts first; the final quality only after the developer confirms the product",
    "final_720p": {"status": "waiting for the developer's pick", "quote": "2 takes x 6 s x $0.0695 + thinking = about $0.90",
                   "early_sample": "one 720p take (quay_720pc_take3.mp4, prompt c) was made before the rule reached the agent; a second (take 4) "
                                   "was stopped mid-call: no video, billing unknown, counted at its $0.45 estimate in the ledger"},
    "made": "2026-11-28",
    "method": "_4.4.1 4.1: 2 drafts at 360p (prompt a = study 6 word for word; b = a + one sentence holding all but the quay still). Both drafts "
              "added figures and boats that are not painted on the wall (a swapped the palisade for sailboats); b held more. The final's proposed prompt c "
              "= b + 'Do not add, remove or replace anything: only what is already painted moves, and only a little.' The preview below is post-processed "
              "from the best draft (360p upscaled to the 720p frame), enough to judge it on the wall",
    "files": {"video_stacked_alpha": {"path": "H4/quay_living_draft_stacked.mp4", "bytes": fin["bytes"], "size_px": fin["size_px"], "fps": fin["fps"],
                                      "frames": fin["frames"], "seconds": fin["seconds"], "loop": "pingpong",
                                      "codec": "H.264 High, yuv420p, BT.709 limited, faststart, no audio",
                                      "layout": "colour on top (1280 x %d, colour x alpha: black where transparent), alpha below (grey = alpha)" % (fin["size_px"][1] // 2)},
              "first": {"path": "H4/quay_living_draft_first.png", "note": "RGBA: the wall's band with the alpha: frame 0 = the wall"},
              "mask": {"path": "H4/quay_mask.png"}, "grout_overlay": {"path": "H4/quay_grout_overlay.png", "note": "the wall's own joints in the band, RGBA, drawn unshifted on top"},
              "frame_sent": {"path": "H4/quay_first_frame.jpg", "note": "the first and the last frame sent (the registered mosaic)"},
              "takes": {t.replace("h4_", "quay_"): "H4/takes/" + t.replace("h4_", "quay_") for t in takes},
              "contact": {"path": "H4/contact.png"}},
    "crop_lab_px": {"window": {"x0": X0, "y0": Y0, "x1": X1, "y1": Y1}, "living_band": {"x0": X0, "y0": 760, "x1": X1, "y1": 883},
                    "video_px_per_lab_px": win["px_per_lab_px"],
                    "placement": "draw the colour (1280 x %d) over Lab x %g-%g, y 760-883 (scale %.4f px per Lab px; the band's last row repeated once for an even height)" % (
                        fin["size_px"][1] // 2, X0, X1, win["px_per_lab_px"])},
    "label": "Animated with AI",
    "source": {"photo": "the registered mosaic (source/registered_2x.jpg): the Lab photo ((c) DDF/IMC) with the Commons detail (Vitor Oliveira, CC BY-SA 2.0)",
               "input_rights": "prototype", "note": "the developer, 2026-11-28: any photo may be used in the prototype; nothing in the Lab ships, Unity redoes everything"},
    "quote_line": "2 drafts at 360p · about $0.30 · Gemini this month $%.2f of $10 (all heroes, run 2)" % sum(r["cost_usd"] or 0 for r in L["rows"] if r.get("run") == "2"),
    "prompt_a": "A blue-and-white 18th-century Portuguese azulejo tile painting comes gently alive. Locked-off camera, no zoom, no pan. The small boats rock "
                "slowly on the river, two painted figures walk a few steps along the quay, the water ripples. Keep the hand-painted cobalt-on-white brush "
                "style, flat, no photorealism, no 3D, no new objects, no text. Every colour stays cobalt blue on tin white.",
    "prompt_c_adds": "Only the boats, the water and the small figures on the quay move; the buildings, the tile joints and every line elsewhere stay perfectly "
                     "still. The last frame is identical to the first. Do not add, remove or replace anything: only what is already painted moves, and only a little.",
    "best": {"take": best_name, "why": WHY},
    "judge_measures": {"takes": M, "finished": fin,
                       "how": "scripts/h4_post.py: frame0/last dE76 vs the wall; drift = the largest whole-frame shift (phase correlation); grid dL = |dL| on the "
                              "wall's joints vs frame 0; motion = std of L over time in the quay band and above it; palette dE = moving pixels to the nearest "
                              "of the wall's 10 k-means colours; seam = last-vs-first dE over the mean frame step"},
    "post": ["audio dropped", "palette lock: a 2nd-order RGB map fitted frame 0 -> the wall on every frame, then a and b held to the wall's cobalt-white axis "
             "(the residual halved, clipped to 2 sd)", "frame 0 = the wall: the take's frame-0 difference faded out over the first 0.5 s",
             "the mask: the std of L over time, thresholded, opened, closed, dilated, feathered ~2 Lab px; the band's top 12 px fade in",
             "the grout: the wall's joints (black-hat, long thin lines) cut out of the alpha (the wall's joints show through) and given as an RGBA overlay",
             "ping-pong (0..N-1, N-2..1)", "stacked-alpha MP4 (imageio-ffmpeg's libx264)"],
    "ledger": rows_h4, "cost_run2_usd": run2,
    "suggested_record": {"id": "h4_quay_living", "kind": "video", "role": "living", "name": "The quay, living (Gemini Omni, 6 s, ping-pong)",
                         "file": "hero/H4/quay_living_draft_stacked.mp4", "size": fin["bytes"], "home": "pois/ribeira_palace", "tier": "full", "review": "draft", "moves": True, "note_draft": "a 360p draft preview: the record's file becomes the 720p final once picked",
                         "still": "media:h4_quay_still (the wall: H4/quay_living_draft_first.png)",
                         "files": {"lab": "hero/H4/quay_living_draft_stacked.mp4", "unity": "hero/H4/quay_living_draft_stacked.mp4"},
                         "format": {"codec": "h264-stacked-alpha", "w": 1280, "h": fin["size_px"][1] // 2, "fps": fin["fps"], "s": round(fin["seconds"], 2), "loop": "pingpong"},
                         "fits": {"wall": "lisbon_1755", "box": [X0 / 2, 380, X1 / 2, 441.5], "frame0": True, "feather_cm": 2, "grout": True, "palette": "panel",
                                  "grout_file": "hero/H4/quay_grout_overlay.png"},
                         "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-omni-1.2-flash", "version": "001", "inputs": ["media:wall_photo"],
                                  "prompt": "study 6's prompt + the two holding sentences (READY.json prompt_c_adds)", "takes": len(takes),
                                  "picked": best_name, "cost": {"usd": run2}, "when": "2026-11",
                                  "steps": ["360p drafts", "720p finals", "palette lock", "frame 0 = the wall", "motion mask", "grout", "pingpong", "stacked alpha"]},
                         "inputRights": "prototype", "fallback": "look:wl_flow_river", "evidence": {"kind": "record"},
                         "note": "fits.box in wall units (Lab px / 2); the label is computed: Animated with AI (frame 0 is the wall)"},
}
json.dump(ready, open(os.path.join(OUT, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("ok", W, sheet.shape)
