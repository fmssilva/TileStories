"""H2 finish: stacked-alpha MP4, the stills, the GLB merge, READY.json.
usage: python -I h2_finish.py <work_dir> <out_dir> <scripts_dir>
"""
import subprocess, sys, os, json, shutil, glob
import imageio_ffmpeg, cv2, numpy as np
WORK, OUT, SCR = sys.argv[1:4]
os.makedirs(OUT, exist_ok=True)
ff = imageio_ffmpeg.get_ffmpeg_exe()
info = json.load(open(os.path.join(WORK, "sim_info.json")))
fps = info["fps"]
seq = sorted(glob.glob(os.path.join(WORK, "seq", "f_*.png")))
n = len(seq)
mp4 = os.path.join(OUT, "roofline_fall_stacked.mp4")
# colour (straight, black where transparent) on top, alpha as grey below
flt = ("[0:v]format=rgba,split[a][b];"
       "[a]geq=r='r(X,Y)*alpha(X,Y)/255':g='g(X,Y)*alpha(X,Y)/255':b='b(X,Y)*alpha(X,Y)/255',format=rgb24[c];"
       "[b]alphaextract,format=gray,format=rgb24[m];"
       "[c][m]vstack,scale=out_color_matrix=bt709:out_range=tv,format=yuv420p[v]")
cmd = [ff, "-y", "-loglevel", "error", "-framerate", str(fps), "-start_number", "1", "-i", os.path.join(WORK, "seq", "f_%04d.png"),
       "-filter_complex", flt, "-map", "[v]", "-c:v", "libx264", "-preset", "slow", "-crf", "22", "-profile:v", "high",
       "-colorspace", "bt709", "-color_primaries", "bt709", "-color_trc", "bt709", "-color_range", "tv",
       "-movflags", "+faststart", "-an", mp4]
subprocess.run(cmd, check=True)
first = os.path.join(OUT, "roofline_fall_first.png")
last = os.path.join(OUT, "roofline_fall_end.png")
shutil.copy(seq[0], first)
shutil.copy(seq[-1], last)
# the GLB with one clip
glb = os.path.join(OUT, "roofline_fall.glb")
subprocess.run([sys.executable, "-I", os.path.join(SCR, "glb_merge_anims.py"), os.path.join(WORK, "roofline_fall.glb"), glb, "fall"], check=True)
patch = os.path.join(OUT, "roofline_cover_patch.png")
shutil.copy(os.path.join(WORK, "cover_patch_2x.png"), patch)
print("frames", n, "mp4 bytes", os.path.getsize(mp4), "glb bytes", os.path.getsize(glb))

# ---- the end-state preview over the wall, with the cover patch (for review)
# the wall as the Lab draws it: the Lab photo, upscaled to 2x (round P9.4: the cover patch is made on it)
lab = cv2.imread(os.path.join(OUT, "..", "..", "lab_src", "assets", "wall", "lisbon_1755.jpg"))
m = cv2.resize(lab, None, fx=2, fy=2, interpolation=cv2.INTER_CUBIC)
fw = info["frame_window_lab_px"]; bx = info["box_lab_px"]
bg = m[fw["y0"] * 2:fw["y1"] * 2, fw["x0"] * 2:fw["x1"] * 2].copy()
p = cv2.imread(patch, cv2.IMREAD_UNCHANGED).astype(np.float32); pa = p[..., 3:4] / 255 if p.shape[2] == 4 else 1.0
sub = bg[(bx["y0"] - fw["y0"]) * 2:(bx["y1"] - fw["y0"]) * 2, (bx["x0"] - fw["x0"]) * 2:(bx["x1"] - fw["x0"]) * 2]
sub[:] = (p[..., :3] * pa + sub * (1 - pa)).round().astype(np.uint8)
bg = cv2.resize(bg, (720, 720), interpolation=cv2.INTER_CUBIC).astype(np.float32)
e = cv2.imread(last, cv2.IMREAD_UNCHANGED).astype(np.float32)
a = e[..., 3:4] / 255
cv2.imwrite(os.path.join(OUT, "roofline_fall_end_on_wall.png"), (e[..., :3] * a + bg * (1 - a)).astype(np.uint8))

f0 = cv2.imread(seq[0], cv2.IMREAD_UNCHANGED).astype(np.int16)
first_motion = None
for i, fn in enumerate(seq[1:], start=2):
    d = np.abs(cv2.imread(fn, cv2.IMREAD_UNCHANGED).astype(np.int16) - f0).max(axis=2)
    if (d > 40).sum() > 30:
        first_motion = i; break
print("first motion frame", first_motion)
def sz(f): return os.path.getsize(f)
ready = {
  "asset": "H2 · the roofline falls",
  "status": "ready",
  "made": "2026-11-26",
  "files": {
    "video_stacked_alpha": {"path": "H2/roofline_fall_stacked.mp4", "bytes": sz(mp4), "codec": "H.264 High, yuv420p, BT.709 limited range, faststart, no audio",
                             "size_px": [720, 1440], "layout": "colour on top (720x720, straight colour, black where transparent), alpha mask below (720x720, grey = alpha)"},
    "glb": {"path": "H2/roofline_fall.glb", "bytes": sz(glb), "clip": "fall", "nodes": info["shards"],
            "units": "cm on the wall", "axes": "glTF Y-up: +x right, +y up, +z toward the viewer; the wall plane is z = 0",
            "origin": "the Roofline box centre (Lab px 772, 612); at frame 0 the shards' front faces sit at z = +0.65 cm (just proud of the wall)",
            "materials": "KHR_materials_unlit: the painted face (JPEG texture, the registered crop) and the clay body (flat colour), so frame 0 matches the wall under any light",
            "scale_to_lab_px": "1 cm = 7.6 Lab px (1280 px over 168.4 cm)"},
    "first_frame": {"path": "H2/roofline_fall_first.png", "bytes": sz(first), "note": "RGBA, identical to the wall at frame 0"},
    "end_state": {"path": "H2/roofline_fall_end.png", "bytes": sz(last), "note": "RGBA, the shards at rest on the street: the last one is still from frame 92 (3.03 s), so frames 92-98 do not move; hold the last frame as long as the scene needs"},
    "end_state_on_wall": {"path": "H2/roofline_fall_end_on_wall.png", "bytes": sz(os.path.join(OUT, "roofline_fall_end_on_wall.png")), "note": "review only: the end state over the wall with the cover patch"},
    "cover_patch": {"path": "H2/roofline_cover_patch.png", "bytes": sz(patch), "size_px": [240, 96], "box_lab_px": bx,
                    "format": "RGBA PNG at 2x Lab px, opaque inside, its outer 4 px feathered",
                    "note": "what shows in the box once the shards have gone (draw it from first_motion_frame on): the panel's own houses from the same place one tile row up (so the joints line up; right of the joint at x 791 from the tile above and one to the left), Poisson-blended (seamlessClone) into the Lab photo round the box, so no rectangle shows. Made on the Lab photo (scripts/h2_cover.py)"}
  },
  "duration_s": round(n / fps, 3), "fps": fps, "frames": n, "still_from_frame": 92,
  "roofline_box_lab_px": bx,
  "video_window_lab_px": fw, "video_px_per_lab_px": info["px_per_lab_px"],
  "placement": "draw the video's 720x720 colour over the Lab photo's window x 682-862, y 575-755 (180x180 Lab px; the Roofline box sits inside it at x 30-150, y 13-61 of the window); the box starts the fall exactly where the wall's roofline is, so draw the cover patch over the box from the first frame the shards move (first_motion_frame, 1-based)",
  "first_motion_frame": first_motion, "first_motion_s": round((first_motion - 1) / fps, 3),
  "clip_name": "fall",
  "source": {"photo": "Wikimedia Commons, File:Museu do Azulejo - Lisboa - Portugal (51193736496).jpg", "author": "Vitor Oliveira (Flickr: Portuguese_eyes)",
             "licence": "CC BY-SA 2.0", "attribution": "Photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons (Grande Panorama de Lisboa, Museu Nacional do Azulejo)",
             "registered_to": "lab_src/assets/wall/lisbon_1755.jpg", "see": "source/SOURCE.json"},
  "how_made": [
    "the Roofline crop of the registered 2x mosaic (the Commons photo's line work on the Lab photo's tones), upscaled to 4x Lab px (Lanczos + light unsharp)",
    "Blender 5.2.3 headless: a 15.8 x 6.3 x 0.6 cm slab, front-projected UVs; Cell Fracture 0.2.1 (the official extension, loaded from its package in the script) into 40 cells from a jittered 8x5 seed grid",
    "Bullet rigid bodies (convex hulls), gravity 10.3 cm/s^2 per cm (the painted city's scale: 1 cm ~ 0.95 m), shards held until a crack runs out from the middle, the top row stiff (breakable fixed constraints), five hidden kinematic pushers give a short spinning shove out of the wall once the shards they reach are free, then slide back in; hidden colliders: the wall, a glass 6 cm in front (no shard leaves the wall by more), the street at Lab y 695 that catches them",
    "Bake to Keyframes by hand (the operator needs a UI context in background mode): every frame's simulated world matrix as location + quaternion keys, the spin in the wall's plane kept whole and the tilt out of it eased to 35 % (swing-twist about Y), so the painted faces stay toward the viewer (Generic tilt constraints made Bullet unstable)",
    "Cycles CPU, 24 samples, emission shading: the painted face shows the texture exactly at frame 0 and darkens as a shard turns from the viewer; clay body on the cut faces; motion blur 0.5; orthographic camera on the wall plane; film transparent",
    "the settle (round P9.4): simulated to 4 s; once a shard is on the street and barely moving its last creep or rock eases out over a few frames and it holds still; the clip ends 12 frames after the last shard is still (settle_frames in the work's sim_info), so nothing moves on the last frames; frames before each shard's settle are the simulation's own",
    "the cover patch (round P9.4): scripts/h2_cover.py, the panel's own painting one tile row up, matched by tile and Poisson-blended (no visible rectangle)",
    "ffmpeg (imageio-ffmpeg) stacked alpha; glTF exporter (unlit materials, JPEG texture), its 40 per-node clips merged into one clip 'fall'"
  ],
  "ai_used": False,
  "label": "Reconstruction",
  "label_note": "a simulation, no AI: the visitor's label is 'Reconstruction' (never 'Reconstruction · AI')",
  "unity_path": "VideoPlayer -> RenderTexture -> stacked-alpha Shader Graph on the Roofline quad; or glTFast + the 'fall' Animation clip + an occluder / cover patch"
}
json.dump(ready, open(os.path.join(OUT, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("READY.json written")
