"""Register the Commons photos to the Lab wall photo (1280x883) and build a 2x mosaic in Lab coordinates.
usage: python -I register.py <lab.jpg> <hero_dir> <scratch_dir>
"""
import cv2, json, sys, numpy as np, os

LAB, HERO, SCR = sys.argv[1:4]
S = 2  # output scale over the Lab photo
SRCS = ["commons_51193736496.jpg", "commons_50043934777.jpg"]

lab = cv2.imread(LAB)
LH, LW = lab.shape[:2]
labg = cv2.cvtColor(lab, cv2.COLOR_BGR2GRAY)
sift = cv2.SIFT_create(20000)
kl, dl = sift.detectAndCompute(labg, None)
fl = cv2.FlannBasedMatcher(dict(algorithm=1, trees=5), dict(checks=80))

def match(srcg, scale):
    small = cv2.resize(srcg, None, fx=scale, fy=scale, interpolation=cv2.INTER_AREA)
    k, d = sift.detectAndCompute(small, None)
    m = fl.knnMatch(d, dl, k=2)
    good = [a for a, b in m if a.distance < 0.72 * b.distance]
    src = np.float32([k[g.queryIdx].pt for g in good]) / scale
    dst = np.float32([kl[g.trainIdx].pt for g in good])
    return src, dst

big = (LH * S, LW * S)
acc = np.zeros(big + (3,), np.float32)
wacc = np.zeros(big, np.float32)
lab_up = cv2.resize(lab, (LW * S, LH * S), interpolation=cv2.INTER_LANCZOS4).astype(np.float32)
transforms = {}
for name in SRCS:
    src = cv2.imread(os.path.join(HERO, "source", name))
    g = cv2.cvtColor(src, cv2.COLOR_BGR2GRAY)
    # the source is about 2x the Lab scale: match at 0.5
    p_src, p_dst = match(g, 0.5)
    H, mask = cv2.findHomography(p_src, p_dst, cv2.RANSAC, 3.0, maxIters=10000, confidence=0.999)
    inl = mask.ravel().astype(bool)
    # refine on inliers with least squares
    H, _ = cv2.findHomography(p_src[inl], p_dst[inl], 0)
    proj = cv2.perspectiveTransform(p_src[inl].reshape(-1, 1, 2), H).reshape(-1, 2)
    err = np.linalg.norm(proj - p_dst[inl], axis=1)
    print(name, "matches", len(p_src), "inliers", int(inl.sum()), "rms px %.2f  p90 %.2f" % (np.sqrt((err ** 2).mean()), np.percentile(err, 90)))
    # warp into the 2x Lab frame
    Sm = np.diag([S, S, 1.0])
    H2 = Sm @ H
    w = cv2.warpPerspective(src, H2, (LW * S, LH * S), flags=cv2.INTER_LANCZOS4, borderMode=cv2.BORDER_CONSTANT).astype(np.float32)
    cov = cv2.warpPerspective(np.ones(g.shape, np.uint8) * 255, H2, (LW * S, LH * S), flags=cv2.INTER_NEAREST)
    # shrink the coverage (the photo's edges show the frame, the room and labels) and feather it
    cov = cv2.erode(cov, np.ones((25, 25), np.uint8))
    # keep only the panel: drop the source's labels below the panel and red frame above (outside Lab frame anyway)
    wgt = cv2.GaussianBlur((cov > 0).astype(np.float32), (0, 0), 12)
    wgt = np.clip((wgt - 0.5) * 2, 0, 1)
    # local refinement: dense optical flow (DIS) from the Lab photo to the warped source, heavily smoothed
    m = (cov > 0).astype(np.float32)
    gl = cv2.cvtColor(lab_up.astype(np.uint8), cv2.COLOR_BGR2GRAY)
    gw = cv2.cvtColor(np.clip(w, 0, 255).astype(np.uint8), cv2.COLOR_BGR2GRAY)
    gw = cv2.GaussianBlur(gw, (0, 0), 1.5)
    # equalise the two before the flow
    cl = cv2.createCLAHE(2.0, (16, 16))
    a1 = cl.apply(gl); a2 = cl.apply(gw)
    dis = cv2.DISOpticalFlow_create(cv2.DISOPTICAL_FLOW_PRESET_MEDIUM)
    flow = dis.calc(a1, a2, None)
    flow[m == 0] = 0
    fm = cv2.GaussianBlur(m, (0, 0), 10) + 1e-4
    flow = np.dstack([cv2.GaussianBlur(flow[..., i] * m, (0, 0), 10) / fm for i in range(2)])
    flow = np.clip(flow, -8, 8)
    print("  flow refine: median |f| %.2f px (2x), p95 %.2f" % (np.median(np.linalg.norm(flow[m > 0], axis=1)), np.percentile(np.linalg.norm(flow[m > 0], axis=1), 95)))
    gy, gx = np.mgrid[0:LH * S, 0:LW * S].astype(np.float32)
    w = cv2.remap(w, gx + flow[..., 0], gy + flow[..., 1], cv2.INTER_CUBIC)
    # luminance detail transfer: the Lab photo's colours and tones, the source's fine line work
    Yw = cv2.cvtColor(np.clip(w, 0, 255).astype(np.uint8), cv2.COLOR_BGR2GRAY).astype(np.float32)
    det = Yw - cv2.GaussianBlur(Yw, (0, 0), 2.0)
    # match the detail's strength to the Lab photo's own fine contrast, then keep mostly the dark ink (glare is bright)
    Yl = gl.astype(np.float32)
    dl_ = Yl - cv2.GaussianBlur(Yl, (0, 0), 2.0)
    k = np.std(dl_[m > 0]) / (np.std(det[m > 0]) + 1e-4)
    det = np.clip(det * max(k, 0.6) * 1.15, -45, 8)
    acc += det[..., None] * wgt[..., None] * np.ones(3, np.float32)
    wacc += wgt
    # per-point residual map for the record
    src_pts = cv2.perspectiveTransform(np.float32([[0, 0], [LW, 0], [LW, LH], [0, LH]]).reshape(-1, 1, 2), np.linalg.inv(H)).reshape(-1, 2)
    transforms[name] = dict(H_src_to_lab=H.tolist(), inliers=int(inl.sum()), rms_px=float(np.sqrt((err ** 2).mean())),
                            p90_px=float(np.percentile(err, 90)), lab_corners_in_src=src_pts.round(1).tolist(),
                            src_px_per_lab_px=float(np.sqrt(abs(np.linalg.det(np.linalg.inv(H)[:2, :2])))))

wa = np.maximum(wacc, 1e-3)
detail = acc[..., 0] / wa * np.clip(wacc, 0, 1)
ycc = cv2.cvtColor(lab_up.astype(np.uint8), cv2.COLOR_BGR2YCrCb).astype(np.float32)
ycc[..., 0] = np.clip(ycc[..., 0] + detail, 0, 255)
hi = cv2.cvtColor(ycc.astype(np.uint8), cv2.COLOR_YCrCb2BGR)
wa = wacc
os.makedirs(os.path.join(HERO, "source"), exist_ok=True)
cv2.imwrite(os.path.join(HERO, "source", "registered_2x.jpg"), hi, [cv2.IMWRITE_JPEG_QUALITY, 94])
cv2.imwrite(os.path.join(SCR, "coverage_2x.png"), (np.clip(wa, 0, 1) * 255).astype(np.uint8))

# overlay check: Lab edges in red over the mosaic (downscaled to the Lab size), plus a checkerboard blend
hd = cv2.resize(hi, (LW, LH), interpolation=cv2.INTER_AREA)
ed = cv2.Canny(labg, 80, 160)
ov = hd.copy()
ov[ed > 0] = (0, 0, 255)
cb = np.indices((LH, LW)).sum(0)
chk = np.where(((np.indices((LH, LW))[0] // 64 + np.indices((LH, LW))[1] // 64) % 2 == 0)[..., None], hd, lab)
cov_s = cv2.resize(np.clip(wa, 0, 1), (LW, LH))
cnt, _ = cv2.findContours((cov_s > 0.5).astype(np.uint8), cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
cv2.drawContours(ov, cnt, -1, (0, 200, 0), 2)
cv2.imwrite(os.path.join(HERO, "source", "registration_overlay.jpg"), np.vstack([ov, chk]), [cv2.IMWRITE_JPEG_QUALITY, 88])
# a detail check at full res around the roofline and the palace
cv2.imwrite(os.path.join(SCR, "check_palace_2x.png"), np.hstack([hi[560 * S:780 * S, 560 * S:1000 * S], lab_up.astype(np.uint8)[560 * S:780 * S, 560 * S:1000 * S]]))
json.dump(dict(lab_photo="lab_src/assets/wall/lisbon_1755.jpg", lab_size=[LW, LH], mosaic="registered_2x.jpg", mosaic_scale=S,
               mosaic_note="mosaic px = Lab px * 2; inside each source's coverage the pixels are the source's (tone-matched to the Lab photo at a 24 px blur), elsewhere the Lab photo upscaled (Lanczos)",
               sources=transforms), open(os.path.join(HERO, "source", "registration.json"), "w"), indent=1)
print("done")
