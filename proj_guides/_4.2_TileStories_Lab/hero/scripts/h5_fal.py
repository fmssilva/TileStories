"""H5 drafts on fal (2026-11-28, the developer: drafts only, the developer picks first):
  sam    -> SAM 3 ("boat") on the quay frame: the boats' mask (one $0.005 call)
  vace N -> Wan 2.2 VACE 14B inpainting, 480p, 81 frames at 16 fps (5.06 s), the still quay frame as the source clip, the boats' mask
  kling N-> Kling 3.0 Standard image-to-video, start = end = the quay frame, 5 s, audio off
Every call: the ledger row first (hero/COSTS.json; the $10 cap overall, HERO_RUN_CAP for the run); FAL_KEY read in-process, sent only as
a header; inputs sent as data URIs; the queue API (queue.fal.run) polled until done.
Usage: python -I h5_fal.py <work_dir (the h4 work dir)> sam | vace <take>... | kling <take>...
"""
import sys, os, json, time, base64, subprocess, requests
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import key, ledger_open, ledger_close, cv2, np

WORK, JOB = sys.argv[1], sys.argv[2]
TAKES = [int(t) for t in sys.argv[3:]]
FF = os.environ.get("HERO_FFMPEG")
PROMPT = ("A blue-and-white 18th-century Portuguese azulejo tile painting comes gently alive. Locked-off camera, no zoom, no pan. "
          "The small boats rock slowly on the river, two painted figures walk a few steps along the quay, the water ripples. "
          "Keep the hand-painted cobalt-on-white brush style, flat, no photorealism, no 3D, no new objects, no text. "
          "Every colour stays cobalt blue on tin white.")
H = {"Authorization": "Key " + key("FAL_KEY"), "Content-Type": "application/json"}


def data_uri(path, mime):
    return "data:%s;base64,%s" % (mime, base64.b64encode(open(path, "rb").read()).decode())


def call(model, payload, hero, take, units, unit, unit_usd, est, note):
    n = ledger_open("fal", model, hero, take, units, unit, unit_usd, est_usd=est, note=note)
    t0 = time.time()
    r = requests.post("https://queue.fal.run/" + model, headers=H, data=json.dumps(payload), timeout=300)
    if r.status_code not in (200, 201, 202):
        ledger_close(n, "HTTP %d at submit, not run (not billed): %s" % (r.status_code, r.text[:300]), cost_usd=0.0)
        print(hero, take, "submit HTTP", r.status_code, r.text[:500]); return None
    j = r.json()
    status_url, resp_url = j["status_url"], j["response_url"]
    st = {}
    while time.time() - t0 < 1800:
        time.sleep(5)
        try:
            st = requests.get(status_url, headers=H, timeout=60).json()
        except Exception:
            continue
        if st.get("status") == "COMPLETED":
            break
    res = requests.get(resp_url, headers=H, timeout=120)
    dt = round(time.time() - t0, 1)
    if res.status_code != 200:
        ledger_close(n, "HTTP %d at result: %s" % (res.status_code, res.text[:300]), cost_usd=0.0 if res.status_code in (400, 422) else est,
                     seconds_waited=dt, note="a failed run is not billed on fal; counted 0 for a 4xx, else the estimate")
        print(hero, take, "result HTTP", res.status_code, res.text[:500]); return None
    out = res.json()
    ledger_close(n, "ok", cost_usd=est, seconds_waited=dt, note="fal bills by its listed price (no usage in the response): the estimate is the cost",
                 request_id=j.get("request_id"))
    return out


if JOB == "sam":
    img = os.path.join(WORK, "h4m_first_frame.jpg")
    out = call("fal-ai/sam-3/image", {"image_url": data_uri(img, "image/jpeg"), "prompt": "boat", "apply_mask": False, "return_multiple_masks": True,
                                      "max_masks": 8, "sync_mode": True, "output_format": "png"},
               "H5 sam3 boats", 1, 1, "request", 0.005, 0.005, "SAM 3, prompt 'boat', on the quay frame (1280 x 720)")
    if out:
        json.dump({k: (v if k not in ("image", "masks") else "<files>") for k, v in out.items()}, open(os.path.join(WORK, "h5_sam3.json"), "w"), indent=1)
        files = out.get("masks") or ([out["image"]] if out.get("image") else [])
        acc = np.zeros((720, 1280), np.uint8)
        for i, f in enumerate(files):
            u = f["url"]
            b = base64.b64decode(u.split(",", 1)[1]) if u.startswith("data:") else requests.get(u, timeout=120).content
            m = cv2.imdecode(np.frombuffer(b, np.uint8), cv2.IMREAD_UNCHANGED)
            if m.ndim == 3:
                m = m[..., 3] if m.shape[2] == 4 else cv2.cvtColor(m, cv2.COLOR_BGR2GRAY)
            m = cv2.resize(m, (1280, 720), interpolation=cv2.INTER_NEAREST)
            cv2.imwrite(os.path.join(WORK, "h5_sam3_mask%d.png" % i), m)
            acc = np.maximum(acc, (m > 127).astype(np.uint8) * 255)
        cv2.imwrite(os.path.join(WORK, "h5_sam3_all.png"), acc)
        print("sam masks", len(files), "px", int((acc > 0).sum()), "scores", out.get("scores") or out.get("metadata"))
    sys.exit(0)

if JOB == "vace":
    # the source: the still quay frame as a 81-frame clip at 16 fps, 832 x 464 (16:9, multiples of 16); the mask: the boats (h5_boat_mask.png)
    src = os.path.join(WORK, "h5_still_832.mp4")
    if not os.path.exists(src):
        subprocess.run([FF, "-y", "-v", "error", "-loop", "1", "-i", os.path.join(WORK, "h4m_first_frame.jpg"), "-vf", "scale=832:464,format=yuv420p",
                        "-r", "16", "-frames:v", "81", "-c:v", "libx264", "-crf", "16", src], check=True)
    mask = cv2.resize(cv2.imread(os.path.join(WORK, "h5_boat_mask.png"), cv2.IMREAD_GRAYSCALE), (832, 464), interpolation=cv2.INTER_NEAREST)
    mp = os.path.join(WORK, "h5_boat_mask_832.png")
    cv2.imwrite(mp, mask)
    neg = ("photorealism, 3D render, new objects, text, camera motion, zoom, pan, letterboxing, borders, black bars, bright colors, overexposed, "
           "blurred details, subtitles, worst quality, low quality, JPEG compression residue")
    for t in TAKES:
        out = call("fal-ai/wan-vace-14b/inpainting", {"prompt": PROMPT, "negative_prompt": neg, "video_url": data_uri(src, "video/mp4"),
                                                     "mask_image_url": data_uri(mp, "image/png"), "first_frame_url": data_uri(os.path.join(WORK, "h4m_first_frame.jpg"), "image/jpeg"),
                                                     "resolution": "480p", "aspect_ratio": "16:9", "num_frames": 81, "frames_per_second": 16,
                                                     "enable_prompt_expansion": False, "enable_safety_checker": False},
                   "H5 vace 480p", t, round(81 / 16, 3), "s", 0.04, round(81 / 16 * 0.04, 4), "480p, 81 frames at 16 fps, the boats' mask, the still clip as source")
        if out:
            v = requests.get(out["video"]["url"], timeout=300).content
            open(os.path.join(WORK, "h5_vace480_take%d.mp4" % t), "wb").write(v)
            json.dump({"seed": out.get("seed"), "prompt": out.get("prompt")}, open(os.path.join(WORK, "h5_vace480_take%d.json" % t), "w"))
            print("vace", t, "ok", len(v))
    sys.exit(0)

if JOB == "kling":
    img = data_uri(os.path.join(WORK, "h4m_first_frame.jpg"), "image/jpeg")
    for t in TAKES:
        out = call("fal-ai/kling-video/v3/standard/image-to-video", {"prompt": PROMPT, "start_image_url": img, "end_image_url": img, "duration": "5",
                                                                   "generate_audio": False,
                                                                   "negative_prompt": "photorealism, 3D, new objects, text, camera motion, zoom, pan, blur, distort, low quality"},
                   "H5 kling std", t, 5, "s", 0.084, 0.42, "start = end = the quay frame, 5 s, audio off")
        if out:
            v = requests.get(out["video"]["url"], timeout=300).content
            open(os.path.join(WORK, "h5_kling_take%d.mp4" % t), "wb").write(v)
            print("kling", t, "ok", len(v))
