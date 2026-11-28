"""H4 prep: the first (= last) frame for Gemini Omni, 1280 x 720 (16:9, 720p).

The quay crop of study 6 is Lab x 380-800, y 760-883, but Lab x < 575 has no open-licence source (only the Lab photo, (c) DDF/IMC,
input rights "unknown": never uploaded, study 4.5 rule 2). So the window is the same 420 Lab px wide, moved right onto the
Commons photo (CC BY-SA 2.0, "prototype"): Lab x 580-1000 and 16:9 tall, y 646.75-883 (the quay band y 760-883 is its lower half).
The uploaded pixels are the Commons photo itself warped by the registration homography; nothing of the Lab photo.
Usage: python -I h4_prep.py <out_dir>
"""
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import commons_crop, mosaic_crop, cv2, np

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
X0, X1 = 580.0, 1000.0
Y1 = 883.0
Y0 = Y1 - (X1 - X0) * 9 / 16          # 646.75
S = 1280 / (X1 - X0)                   # 3.0476 video px per Lab px
img, valid = commons_crop(X0, Y0, X1, Y1, S)
assert img.shape[:2] == (720, 1280), img.shape
print("valid share", float((valid > 0).mean()))
cv2.imwrite(os.path.join(OUT, "h4_first_frame.jpg"), img, [cv2.IMWRITE_JPEG_QUALITY, 95])
wall = mosaic_crop(X0, Y0, X1, Y1, S)   # local only: the wall as the Lab shows it, for the judge and the palette lock
cv2.imwrite(os.path.join(OUT, "h4_wall_window.png"), wall)
# run 2 (2026-11-28, the developer: any photo in the prototype, inputRights "prototype"): study 6's own quay crop, Lab x 380-800,
# y 760-883, in a 16:9 frame (y 646.75-883), cut from the registered mosaic (the wall as the Lab shows it)
M0, M1 = 380.0, 800.0
mwall = mosaic_crop(M0, Y0, M1, Y1, S)
assert mwall.shape[:2] == (720, 1280), mwall.shape
cv2.imwrite(os.path.join(OUT, "h4m_first_frame.jpg"), mwall, [cv2.IMWRITE_JPEG_QUALITY, 95])
cv2.imwrite(os.path.join(OUT, "h4m_wall_window.png"), mwall)
json.dump({"window_lab_px": [M0, Y0, M1, Y1], "px_per_lab_px": S, "size": [1280, 720], "quay_band_lab_px": [M0, 760.0, M1, 883.0],
           "source": "registered_2x.jpg (the Lab photo + Commons detail), Lanczos"}, open(os.path.join(OUT, "h4m_window.json"), "w"), indent=1)
json.dump({"window_lab_px": [X0, Y0, X1, Y1], "px_per_lab_px": S, "size": [1280, 720],
           "quay_band_lab_px": [X0, 760.0, X1, 883.0], "source": "commons_51193736496.jpg warped (registration.json H_src_to_lab, Lanczos)"},
          open(os.path.join(OUT, "h4_window.json"), "w"), indent=1)
