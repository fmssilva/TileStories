"""H2c READY.json. usage: python -I h2c_ready.py <hero_dir> <h2c_info.json>"""
import json, os, sys
HERO, INFO = sys.argv[1:3]
info = json.load(open(INFO))
D = os.path.join(HERO, "H2c")
def f(name, **kw):
    p = os.path.join(D, name); d = {"path": "H2c/" + name, "bytes": os.path.getsize(p)}; d.update(kw); return d
P = info["params"]
ready = {
 "asset": "H2c · the quake's cracks",
 "status": "ready",
 "made": "2026-11-26",
 "files": {
  "crack_mask": f("crack_mask_2x.png", size_px=[2560, 1766], format="RGBA PNG, 8 bit, straight (not premultiplied) alpha",
                  content="the cracks' colour in RGB and their coverage in A: a dark core (sRGB 34, 30, 33; alpha up to 0.93 across the glaze, 0.84 along a joint), a light chipped-glaze edge on the side facing the upper left (236, 230, 214, broken along its length), a faint shadow on the other side, and the chips: flakes of glaze gone at the joints (the biscuit 222, 204, 182, a dark rim 70, 58, 52 on their broken edge). Draw it 'over' the wall"),
  "reveal_map": f("crack_reveal_2x.png", size_px=[2560, 1766], format="8-bit grey PNG (read it as linear data, not as a colour)",
                  content="each pixel the time its nearest crack (or chip) appears: value / 255, 0 = first (the palace), 1 = last. Every pixel holds a value (its nearest crack's), so texture filtering never mixes in an unrelated one; the mask's alpha says where the cracks are"),
  "preview_wall_100": f("preview_wall_100.jpg", note="review: every crack over the Lab photo at 100 % (1280 x 883)"),
  "preview_phone": f("preview_phone.jpg", note="review: the phone view (390 x 844 CSS px at the Lab's zoom of the scene, ~3.2 CSS px per Lab px, centred on the palace): before | with the cracks | the whole wall fitted to the phone's width (there the cracks are below a pixel: they are made to read at the scene's zoom)"),
  "preview_reveal_phone": f("preview_reveal_phone.jpg", note="review: the reveal in the phone view at k = 0.04, 0.10, 0.25, 1"),
  "preview_reveal_timing": f("preview_reveal_timing.jpg", note="review: each crack's time over the whole wall (blue first, red last), thickened")
 },
 "registration": {
  "to": "lab_src/assets/wall/lisbon_1755.jpg (1280 x 883)",
  "mask_px_per_lab_px": 2, "mask_px_per_plane_unit": 4,
  "placement": "both PNGs cover the whole Lab photo: draw them over the wall's rect (0, 0)-(1280, 883) Lab px = (0, 0)-(640, 441.5) in D.wall.plane units",
  "panel_border": "no cracks on the photo's dark border above and below the panel"
 },
 "how_to_play": {
  "rule": "alpha = mask.a * clamp((k - r) / soft + 1, 0, 1), r = the reveal map's value / 255, k the cracks' progress 0..1, soft about 0.015 (a soft front, 4 px at 2x)",
  "k": "the reveal map is the distance along the cracks from the seed (normalised by the longest, %.0f Lab px), so k moving linearly runs the cracks out at a constant speed; ease it for a fast break: k = 1 - (1 - u)^2, u = the part's time 0..1. At k = 0.1 the palace's tiles and their joints have cracked, at 0.25 a third of the network, at 0.5 two thirds" % info["tmax_lab_px"],
  "after": "k = 1 holds: the cracks stay (the Lab's later parts fade or tint them as they do today)",
  "web": "WebGL: one fragment shader over the wall (the two PNGs as textures; the reveal one with premultiplyAlpha off, colour-space none). Canvas 2D without WebGL: threshold the reveal map on the CPU into a few cached steps (e.g. 12) once, then cross-fade them",
  "fun_vs_expert": "one asset for both: Fun can stop at k = 0.35 (the palace's part of the wall), Expert runs to 1"
 },
 "seed_lab_px": [772, 636],
 "seed_note": "the Ribeira Palace's roofline foot (places.js: the roofline part's box x 356-416, y1 318, x 2): four cracks run out across its tile to the joints first, then the network follows the joints. Inside the roofline box the cracks are drawn too (its first crack runs up through it): draw the cracks layer over the cover patch and under the falling shards",
 "tile_grid_lab_px": {"vertical_joints_x": info["vx"], "horizontal_joints_y": info["hy"],
                      "note": "measured on the Lab photo near D.wall.tiles (14.1 cm, first corner 21.5, 10 plane units): each tile edge fitted as a straight line on a thin-dark-line response (joints wander a few px from tile to tile)"},
 "widths": "core width %.2f-%.2f Lab px along the joints (wider on the main branches, thinner far from the palace, x 0.62 at the far side), %.2f across the glaze, tapering at the ends: at the scene's phone zoom (~3.2 CSS px per Lab px) about 1.5-4 CSS px; at 100 %% under 1 px to 1.3 px (subtle, like a real panel's cracks)" % (P["w_joint"], P["w_main"], P["w_tile"]),
 "counts": {"cracked_joint_segments": info["cracked_joints"], "cracked_joint_length_lab_px": round(info["cracked_joint_length_lab_px"]), "cracks_across_tiles": info["tile_cracks"], "chips": info["chips"]},
 "how_made": [
  "Python (numpy, OpenCV), no AI, no paid service: scripts/h2c_cracks.py (seeded: the same cracks every run) and scripts/h2c_preview.py",
  "the joints: a thin-dark-line response of the Lab photo (the joint's shadow between two lighter tile edges), each tile edge fitted as the straight line with the strongest response within 9 px of D.wall.tiles' grid; the crossings where the fitted lines meet",
  "the network: a graph of the joint segments; a randomly weighted shortest-path tree from the seed's four first cracks; target crossings drawn with a probability falling with the distance from the palace (0.92 e^(-r/330 px) + 0.10) plus a few on the wall's far sides, their paths to the seed cracked, a few loops near the palace; a crack along a joint hugs one tile's edge then the other (a 0.55 px low-frequency offset)",
  "across the glaze: tiles beside a cracked joint break (more near the palace) with fractal cracks (midpoint displacement, roughness 0.08-0.16) from a cracked joint to another side of the tile, some dying out, some forking, and short spurs from cracked crossings",
  "chips: faceted flakes of glaze on one side of a cracked joint, at crossings and along the joints, appearing a moment after the crack reaches them",
  "rendered at 4 px per Lab px: a distance field round the centrelines (each centreline pixel carrying its width and time), the dark core, the light edge on the lit side and the shadow on the other, the chips shaded by their rim; area-downsampled to 2x (premultiplied), the reveal map the nearest crack's time (the minimum over each 2 x 2)"
 ],
 "ai_used": False,
 "inputs": "our own procedural drawing; only the joint positions are measured on the Lab photo (no pixels of the Commons photos)",
 "label": "Reconstruction",
 "label_note": "drawn by code, no AI: 'Reconstruction' (the quake's damage as it may have looked), never 'Reconstruction · AI'",
 "unity_path": "a transparent unlit Shader Graph on a quad over the wall: sample crack_mask_2x (sRGB) and crack_reveal_2x (linear, no sRGB), alpha = mask.a * saturate((_Progress - reveal) / _Soft + 1); _Progress from the WallScene Timeline's crack mask progress track"
}
json.dump(ready, open(os.path.join(D, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("H2c READY.json written")
