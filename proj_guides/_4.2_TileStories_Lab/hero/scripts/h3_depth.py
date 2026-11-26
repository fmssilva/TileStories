"""H3 step 1: Depth Anything V2 Small (ONNX, CPU) on the palace column crop of the registered mosaic.
usage: python -I h3_depth.py <hero_dir> <model.onnx> <work_dir>
"""
import cv2, numpy as np, onnxruntime as ort, sys, os, json
HERO, MODEL, WORK = sys.argv[1:4]
os.makedirs(WORK, exist_ok=True)
S = 2
CROP = dict(x0=560, y0=200, x1=1000, y1=883)   # Lab px: sky, far city, palace, quay
m = cv2.imread(os.path.join(HERO, "source", "registered_2x.jpg"))
crop = m[CROP["y0"] * S:CROP["y1"] * S, CROP["x0"] * S:CROP["x1"] * S]
TAG = sys.argv[4] if len(sys.argv) > 4 else ""
if TAG == "flat":
    # second try: grout removed, the photo's light flattened, so only the painting is left to read
    c = cv2.imread(os.path.join(WORK, "crop_clean_2x.png")).astype(np.float32)
    lowf = cv2.GaussianBlur(c, (0, 0), 40)
    crop = np.clip(c / (lowf + 1) * lowf.mean(axis=(0, 1)), 0, 255).astype(np.uint8)
else:
    cv2.imwrite(os.path.join(WORK, "crop_2x.png"), crop)
so = ort.SessionOptions(); so.intra_op_num_threads = 4; so.inter_op_num_threads = 1
sess = ort.InferenceSession(MODEL, so, providers=["CPUExecutionProvider"])
inp = sess.get_inputs()[0].name
def run(img, size):
    h, w = img.shape[:2]
    sc = size / max(h, w)
    nh, nw = int(round(h * sc / 14)) * 14, int(round(w * sc / 14)) * 14
    x = cv2.resize(cv2.cvtColor(img, cv2.COLOR_BGR2RGB), (nw, nh), interpolation=cv2.INTER_CUBIC).astype(np.float32) / 255
    x = (x - [0.485, 0.456, 0.406]) / [0.229, 0.224, 0.225]
    x = x.transpose(2, 0, 1)[None].astype(np.float32)
    d = sess.run(None, {inp: x})[0][0]
    return cv2.resize(d, (w, h), interpolation=cv2.INTER_CUBIC)
d1 = run(crop, 518)
d2 = run(crop, 798)
d = 0.5 * (d1 - d1.min()) / (np.ptp(d1) + 1e-6) + 0.5 * (d2 - d2.min()) / (np.ptp(d2) + 1e-6)
np.save(os.path.join(WORK, "depth%s.npy" % TAG), d.astype(np.float32))
vis = cv2.applyColorMap((d * 255).astype(np.uint8), cv2.COLORMAP_INFERNO)
cv2.imwrite(os.path.join(WORK, "depth_vis%s.png" % TAG), np.hstack([cv2.resize(crop, None, fx=0.5, fy=0.5), cv2.resize(vis, None, fx=0.5, fy=0.5)]))
# the row profile (mean depth per row) helps place the bands
prof = d.mean(1)
json.dump(dict(crop=CROP, row_profile=[round(float(v), 3) for v in prof[::8]]), open(os.path.join(WORK, "depth_info.json"), "w"))
print("depth ok", d.shape)
