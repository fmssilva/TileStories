import json, os, sys
H = sys.argv[1]; D = os.path.join(H, "H3")
L = json.load(open(os.path.join(D, "layers.json"))); SP = json.load(open(os.path.join(D, "sprite.json")))
def f(n): return {"path": "H3/" + n, "bytes": os.path.getsize(os.path.join(D, n))}
ready = {
 "asset": "H3 · the palace in depth layers + a walking carriage",
 "status": "ready", "made": "2026-11-26",
 "depth_layers": {
   "spec": "H3/layers.json",
   "crop_lab_px": L["crop_lab_px"], "px_per_lab_px": L["px_per_lab_px"],
   "layers": [dict(order=l["order"], name=l["name"], depth_cm=l["depth_cm"], box_lab_px=l["box_lab_px"], **f(l["file"])) for l in L["layers"]],
   "grout_overlay": dict(box_lab_px=L["grout_overlay"]["box_lab_px"], draw=L["grout_overlay"]["draw"], **f("grout_overlay.png")),
   "preview": dict(note="left: the cut lines (red skyline, green far city | palace, blue palace | quay); middle and right: the layers offset by half their depth in cm each way (about a 27 degree view), grout on top", **f("layers_preview.png")),
   "how_to_draw": "back to front by order, each layer offset by the camera at its depth_cm (the sky layer is the wall, 0 cm, opaque), then the grout overlay unshifted on top; feather or mask the crop's left and right edges, where a shifted layer ends",
   "how_made": [
     "the crop Lab x 560-1000, y 200-883 of the registered 2x mosaic (source/registered_2x.jpg)",
     "the tile grid found (morphological black-hat + projection peaks, each grout line traced) and taken out of the painting by OpenCV inpainting (Telea); the grid comes back as one overlay that never moves",
     "Depth Anything V2 Small (ONNX, CPU, Apache-2.0). On the raw crop it reads the real tile surface (the photo's tilt and each tile's bulge), not the painted scene; on the grout-free, light-flattened crop it gives a far-to-near gradient, whose mean per band set the depths 0 / 1.2 / 2.6 / 4.0 cm",
     "the cuts: hand polylines along the roofs (the skyline snapped to the ink per column), since the depth map has no object edges; SAM was not installed (a hand cut along the roofs is cleaner on a painted townscape than a depth threshold)",
     "the holes behind each layer: its own painting mirrored 40 Lab px under its lower edge (softened as it goes), OpenCV inpainting (Telea) where a thin layer runs out of its own pixels"
   ]
 },
 "carriage": {
   "spec": "H3/sprite.json",
   "sheet": f("carriage_sheet.png"), "cutout": f("carriage_cutout.png"), "cover": f("carriage_cover.png"), "preview": f("carriage_preview.png"),
   "frames": SP["frames"], "fps": SP["fps"], "frame_size_px": SP["frame_size_px"], "px_per_lab_px": SP["px_per_lab_px"],
   "box_lab_px": SP["box_lab_px"], "facing": SP["facing"], "cover_note": SP["cover_note"],
   "how_made": "cut from the registered 2x mosaic (the left Commons photo, ~1.7x over the Lab photo) with a hand polygon trimmed to the ink; four hand warps of the cut-out (the coach rocks on its springs, the horse's legs swing in opposite phases, the head nods, the wheels turn 12 degrees a frame); the cover is OpenCV inpainting (Telea) of its place"
 },
 "source": {"photos": ["Wikimedia Commons, File:Museu do Azulejo - Lisboa - Portugal (51193736496).jpg (the layers)", "File:Museu do Azulejo - Lisboa - Portugal (50043934777).jpg (the carriage)"],
            "author": "Vitor Oliveira (Flickr: Portuguese_eyes)", "licence": "CC BY-SA 2.0",
            "attribution": "Photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons (Grande Panorama de Lisboa, Museu Nacional do Azulejo)",
            "registered_to": "lab_src/assets/wall/lisbon_1755.jpg", "see": "source/SOURCE.json"},
 "ai_used": True,
 "ai_what": "Depth Anything V2 Small set the layers' depths (an analysis model; it generated no pixels). Every pixel is the painting's own, cut, mirrored or inpainted by OpenCV.",
 "label_rule": "brings what is there to life, so per call 115 e the label is 'Animated with AI' if the developer counts a depth-estimation model as AI use; with hand-set depths (the same values) it is plain motion with no label. The carriage is hand-warped: no AI, no label (it is the painting's own figure moving). Never 'Reconstruction' (nothing lost is shown).",
 "unity_path": "layers: quads at z offsets under the wall root (true parallax), the grout as a top quad at z 0; carriage: SpriteRenderer flipbook (or 2D Animation) on a Spline Animate path, the cover as a patch quad"
}
json.dump(ready, open(os.path.join(D, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("H3 READY written")
