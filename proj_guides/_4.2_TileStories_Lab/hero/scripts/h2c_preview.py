"""H2c previews: the mask over the Lab photo at 100 %, a phone view (390 x 844 at the Lab's zoom round the palace), the reveal
at four moments, and the joints found (review). usage: python -I h2c_preview.py <lab_photo> <out_dir> <work_dir> [phone_zoom]"""
import cv2, numpy as np, sys, os, pickle
LAB, OUT, WORK = sys.argv[1:4]
Z = float(sys.argv[4]) if len(sys.argv) > 4 else 3.2
img = cv2.imread(LAB); H, W = img.shape[:2]
m = cv2.imread(os.path.join(OUT, "crack_mask_2x.png"), cv2.IMREAD_UNCHANGED).astype(np.float32) / 255
rv = cv2.imread(os.path.join(OUT, "crack_reveal_2x.png"), 0).astype(np.float32) / 255
def comp(base, mk, k=1.0, rvm=None, soft=0.015):
    a = mk[..., 3]
    if rvm is not None: a = a * np.clip((k - rvm) / soft + 1, 0, 1)
    return (base * (1 - a[..., None]) + mk[..., :3] * a[..., None]).clip(0, 255)
big = cv2.resize(img, (W * 2, H * 2), interpolation=cv2.INTER_CUBIC).astype(np.float32)
full2 = comp(big, m * [255, 255, 255, 1])
# 100 %: the 2x composite downsampled to the Lab photo's size
cv2.imwrite(os.path.join(OUT, "preview_wall_100.png"), cv2.resize(full2, (W, H), interpolation=cv2.INTER_AREA).astype(np.uint8))
# phone: 390 x 844 CSS px at Z CSS px per Lab px, centred on the palace's roofline foot
def phone(cx, cy, comp_img, base_img):
    w, h = 390 / Z, 844 / Z; x0 = int(np.clip(cx - w / 2, 0, W - w)); y0 = int(np.clip(cy - h * 0.55, 0, H - h))
    crop = comp_img[int(y0 * 2):int((y0 + h) * 2), int(x0 * 2):int((x0 + w) * 2)]
    crop0 = base_img[int(y0 * 2):int((y0 + h) * 2), int(x0 * 2):int((x0 + w) * 2)]
    return cv2.resize(crop0, (390, 844), interpolation=cv2.INTER_CUBIC), cv2.resize(crop, (390, 844), interpolation=cv2.INTER_CUBIC)
before, after = phone(772, 636, full2, big)
gap = np.full((844, 12, 3), 255, np.float32)
# whole wall fitted to the phone's width
wf = cv2.resize(full2, (390, int(390 * H / W)), interpolation=cv2.INTER_AREA).clip(0, 255).astype(np.uint8)
wfp = np.full((844, 390, 3), 30, np.float32); wfp[300:300 + wf.shape[0]] = wf
cv2.imwrite(os.path.join(OUT, "preview_phone.png"), np.hstack([before, gap, after, gap, wfp]).astype(np.uint8))
# the reveal: its timing over the whole wall (each crack's time in colour, thickened for review: blue first, red last) and the real look
# at four moments in the phone view
a1 = cv2.dilate(m[..., 3], np.ones((5, 5), np.uint8))
tc = cv2.applyColorMap((rv * 255).astype(np.uint8), cv2.COLORMAP_TURBO).astype(np.float32)
tim = big * 0.35 * (1 - a1[..., None]) + tc * a1[..., None]
tim = cv2.resize(tim, (W, H), interpolation=cv2.INTER_AREA).clip(0, 255).astype(np.uint8)
cv2.putText(tim, "review: each crack's time, blue = first, red = last (thickened)", (16, 40), cv2.FONT_HERSHEY_SIMPLEX, 0.8, (255, 255, 255), 2, cv2.LINE_AA)
cv2.imwrite(os.path.join(OUT, "preview_reveal_timing.png"), tim)
row = []
for k in (0.04, 0.1, 0.25, 1.0):
    c = comp(big, m * [255, 255, 255, 1], k, rv)
    s = phone(772, 636, c, big)[1].clip(0, 255).astype(np.uint8)
    cv2.putText(s, "k = %.2f" % k, (12, 30), cv2.FONT_HERSHEY_SIMPLEX, 0.8, (255, 255, 255), 2, cv2.LINE_AA)
    row.append(s); row.append(np.full((844, 8, 3), 255, np.uint8))
cv2.imwrite(os.path.join(OUT, "preview_reveal_phone.png"), np.hstack(row[:-1]))
# review only: the joints found, the cracked ones in red
if os.path.exists(os.path.join(WORK, "edges.pkl")):
    E = pickle.load(open(os.path.join(WORK, "edges.pkl"), "rb")); d = img.copy()
    for pl in E["all"]: cv2.polylines(d, [np.round(pl * 4).astype(np.int32)], False, (0, 220, 0), 1, cv2.LINE_AA, shift=2)
    for pl in E["used"]: cv2.polylines(d, [np.round(pl * 4).astype(np.int32)], False, (0, 0, 255), 2, cv2.LINE_AA, shift=2)
    cv2.circle(d, (772, 636), 6, (0, 255, 255), 2)
    cv2.imwrite(os.path.join(WORK, "joints_review.png"), d)
# review: a 1:1 crop of the 2x mask over the wall near the palace
cv2.imwrite(os.path.join(WORK, "zoom_2x.png"), full2[1100:1500, 1300:1900].astype(np.uint8))
print("ok")
