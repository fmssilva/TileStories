"""The falsifiable look checks of the Wall life kit (U-LIFE-KIT-1, plan section 4) on a strip printed by WallLifeKitDemo.Strip / All.

Usage: python tools/life_frames.py <folder> <use id> [--loop] [--band] [--reduced]
       python tools/life_frames.py --all <strips> <strips_reduced>   (every use of the round, checks.txt beside the strips)
       python tools/life_frames.py --sheet <strips> <v4 folder> <out.jpg>   (v4 print | Unity peak, the 5 frames under it)
       python tools/life_frames.py --options <options folder> <out.jpg>   (a row per group: the default, then each option, cropped to the target;
       a group shot at several times shows each option as a small strip)
Reads <id>_0.png .. <id>_N.png and <id>_mask.png/.json (red = the target's region, blue = the band under a lifted piece).
Checks: (1) the joints' luminance against the tile faces beside them changes <= 15 % frame 0 -> peak (n/a: --opens, the quake
opens the joints; --lifts, a lifted piece carries its own); (2) luminance std in the region at peak >= 0.08 and >= 60 % of frame 0;
(3) --loop: <id>_seam0/1 (one period apart) mean abs difference <= 2 %; (4) --band: the band under the piece >= 8 % darker than frame 0;
(5) --reduced: stills only, the frames cut (> 0.5 %) at most once to the still (R9: twice, its 3 stills); (6) joint geometry: each joint found on frame 0 stays where it was and as straight at the peak
(its darkest pixel per slice moves <= 1.5 px on average, its spread grows <= 1 px). Prints one line per check and exits 1 when one fails.
"""
import glob
import json
import os
import re
import sys

import numpy as np
from PIL import Image


def luma(path):
    a = np.asarray(Image.open(path).convert("RGB"), dtype=np.float64) / 255.0
    return a[..., 0] * 0.2126 + a[..., 1] * 0.7152 + a[..., 2] * 0.0722, a


def joints(l0, region, pitch):
    """The grout lines: the grid of the wall's tile pitch whose phase is darkest on frame 0, 3 px wide."""
    h, w = l0.shape
    mask = np.zeros_like(region)
    for axis in (0, 1):
        n = w if axis == 0 else h
        profile = np.array([l0[:, i][region[:, i]].mean() if axis == 0 and region[:, i].any()
                            else l0[i, :][region[i, :]].mean() if axis == 1 and region[i, :].any() else np.nan for i in range(n)])
        p = int(round(pitch))
        if p < 6:
            continue
        best, phase = None, 0
        for ph in range(p):
            v = np.nanmean(profile[ph::p])
            if best is None or v < best:
                best, phase = v, ph
        for c in range(phase, n, p):
            lo, hi = max(0, c - 1), min(n, c + 2)
            if axis == 0:
                mask[:, lo:hi] = True
            else:
                mask[lo:hi, :] = True
    return mask & region


def geometry(l0, lp, region, pitch):
    """Joint geometry: per joint line of frame 0's grid, the darkest pixel within +-3 px in each 12 px slice, frame 0 vs peak."""
    h, w = l0.shape
    p = int(round(pitch))
    if p < 6:
        return None
    shifts, spread0, spreadp = [], [], []
    for axis in (0, 1):
        a0, ap, reg = (l0, lp, region) if axis == 0 else (l0.T, lp.T, region.T)
        hh, ww = a0.shape
        prof = np.array([a0[:, i][reg[:, i]].mean() if reg[:, i].sum() > 20 else np.nan for i in range(ww)])
        if np.all(np.isnan(prof)):
            continue
        best, phase = None, 0
        for ph in range(p):
            v = np.nanmean(prof[ph::p])
            if not np.isnan(v) and (best is None or v < best):
                best, phase = v, ph
        for c in range(phase, ww, p):
            if c - 3 < 0 or c + 4 > ww:
                continue
            pos0, posp = [], []
            for y0 in range(0, hh - 12, 12):
                if not reg[y0:y0 + 12, c].all():
                    continue
                s0 = a0[y0:y0 + 12, c - 3:c + 4].mean(0)
                sp = ap[y0:y0 + 12, c - 3:c + 4].mean(0)
                pos0.append(int(np.argmin(s0)))
                posp.append(int(np.argmin(sp)))
            if len(pos0) >= 3:
                shifts.append(np.abs(np.array(posp) - np.array(pos0)).mean())
                spread0.append(np.std(pos0))
                spreadp.append(np.std(posp))
    if not shifts:
        return None
    return float(np.mean(shifts)), float(np.mean(spread0)), float(np.mean(spreadp)), len(shifts)


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    flags = {a for a in sys.argv[1:] if a.startswith("--")}
    folder, uid = args[0], args[1]
    frames = sorted([f for f in glob.glob(os.path.join(folder, uid + "_*.png")) if re.search(r"_\d+\.png$", f)], key=lambda p: int(re.findall(r"_(\d+)\.png$", p)[0]))
    mask = np.asarray(Image.open(os.path.join(folder, uid + "_mask.png")).convert("RGB"))
    meta = json.load(open(os.path.join(folder, uid + "_mask.json")))
    region, band = mask[:, :, 0] > 127, mask[:, :, 2] > 127
    ls = [luma(f) for f in frames]
    l = [x[0] for x in ls]
    rgb = [x[1] for x in ls]
    ok = True

    def say(name, good, text):
        nonlocal ok
        ok &= good
        print("%-4s %s %s: %s" % ("ok" if good else "FAIL", uid, name, text))

    if not region.any():
        print("FAIL %s: empty region mask" % uid)
        sys.exit(1)
    change = [np.abs(rgb[k] - rgb[0])[region].mean() for k in range(len(rgb))]
    peak = int(np.argmax(change))
    if "--reduced" in flags:
        # Reduced = stills only: the picture cuts to its still once (a quake: its 3 stills, twice) and never moves between cuts
        steps = [np.abs(rgb[k] - rgb[k - 1]).mean() for k in range(1, len(rgb))]
        cuts, allowed = sum(d > 0.005 for d in steps), 2 if uid.startswith("kit_r9") else 1
        say("(5) reduced", cuts <= allowed, "%d cuts between the %d frames (<= %d: %s), steps %s %%" % (
            cuts, len(rgb), allowed, "the quake's 3 stills" if allowed == 2 else "one cut to the still", ", ".join("%.2f" % (d * 100) for d in steps)))
    else:
        pitch = meta["tile_cm"] / meta["cm_per_px"] if meta.get("tile_cm") and meta.get("cm_per_px") else 0
        j = joints(l[0], region, pitch) if pitch else None
        if "--opens" in flags:
            print("n/a  %s (1) grout, (6) joint geometry: the quake opens the joints by design (cracks run along them, D2 / e9_sismo)" % uid)
        elif "--lifts" in flags:
            print("n/a  %s (1) grout, (6) joint geometry: the piece lifts off with its own joints and its shadow falls on the wall's (check 4 holds the band)" % uid)
        elif j is not None and j.sum() > 50:
            # grout keeps its contrast to the tile faces beside it (a whole-region dusk may darken both alike)
            faces = region & ~j & ~np.roll(j, 3, 0) & ~np.roll(j, -3, 0) & ~np.roll(j, 3, 1) & ~np.roll(j, -3, 1)
            c0, cp = l[0][j].mean() / max(l[0][faces].mean(), 1e-6), l[peak][j].mean() / max(l[peak][faces].mean(), 1e-6)
            rel = abs(cp - c0) / max(c0, 1e-6)
            say("(1) grout", rel <= 0.15, "joint/face luminance %.3f -> %.3f (%.1f %%, <= 15 %%), pitch %.1f px" % (c0, cp, rel * 100, pitch))
        else:
            print("n/a  %s (1) grout: no tile grid in this target (item or photo)" % uid)
        g = geometry(l[0], l[peak], region, pitch) if pitch and not flags & {"--opens", "--lifts"} else None
        if g is not None:
            shift, s0g, spg = g[0], g[1], g[2]
            say("(6) joint geometry", shift <= 1.5 and spg <= s0g + 1.0,
                "%d joints: darkest pixel moves %.2f px (<= 1.5), spread %.2f -> %.2f px (<= +1)" % (g[3], shift, s0g, spg))
        s0, sp = l[0][region].std(), l[peak][region].std()
        say("(2) no flat tint", sp >= 0.08 and sp >= 0.6 * s0, "std %.3f at peak (frame %d), frame 0 %.3f (>= 0.08 and >= 60 %%)" % (sp, peak, s0))
        if "--loop" in flags:
            s0, s1 = (os.path.join(folder, uid + "_seam%d.png" % k) for k in (0, 1))
            a, b = (luma(s0)[1], luma(s1)[1]) if os.path.exists(s0) and os.path.exists(s1) else (rgb[0], rgb[-1])
            seam = np.abs(b - a).mean()
            say("(3) loop seam", seam <= 0.02, "one period apart %.2f %% (<= 2 %%)" % (seam * 100))
        if "--band" in flags:
            if band.any():
                b0, bp = l[0][band].mean(), min(l[k][band].mean() for k in range(len(l)))
                say("(4) shadow band", bp <= 0.92 * b0, "band luminance %.3f -> %.3f (%.1f %% darker, >= 8 %%)" % (b0, bp, (1 - bp / b0) * 100))
            else:
                say("(4) shadow band", False, "no band in the mask")
    sys.exit(0 if ok else 1)


# The round's uses and their flags (loops: a seam pair; R6/R7: the band under the lifted piece)
USES = {
    "kit_r1_zone": "", "kit_r1_place": "", "kit_r2_vivid": "", "kit_r2_photo": "", "kit_r2_art": "", "kit_r2_item": "",
    "kit_r3": "--loop", "kit_r4": "--loop", "kit_r5": "--loop", "kit_r6_place": "--loop --band --lifts", "kit_r6_item": "--loop --band",
    "kit_r7": "--band", "kit_r9_zone": "--opens", "kit_r9_wall": "--opens", "kit_r10": "", "kit_day": "", "kit_r11": "",
}
REDUCED = ["kit_r1_zone", "kit_r3", "kit_r9_zone", "kit_r6_place", "kit_r4", "kit_r11"]
V4 = {
    "kit_r1": "e1_cor_premium.jpg", "kit_r2_vivid": "e2_vivid_premium.jpg", "kit_r2_photo": "e2_photo_premium.jpg", "kit_r2_art": "e2_art_premium.jpg",
    "kit_r2_item": "e2_vivid_premium.jpg", "kit_r3": "e3_vento_premium.jpg", "kit_r4": "e4_luzes_premium.jpg", "kit_r5": "e5_rio_premium.jpg",
    "kit_r6": "e6_destaque_premium.jpg", "kit_r7": "e7_sai_premium.jpg", "kit_r9": "e9_sismo_premium.jpg", "kit_r10": "th_entardecer.jpg",
    "kit_day": "d2_regra_premium.jpg", "kit_r11": "cmp_celebrar_premium.jpg",
}


def run_all(strips, reduced):
    import subprocess
    lines, bad = [], 0
    for uid, flags in list(USES.items()) + [(u, "--reduced") for u in REDUCED]:
        folder = reduced if flags == "--reduced" else strips
        r = subprocess.run([sys.executable, __file__, folder, uid] + flags.split(), capture_output=True, text=True)
        lines.append(r.stdout.rstrip())
        bad += r.returncode != 0
    text = "\n".join(x for x in lines if x)
    open(os.path.join(strips, "..", "checks.txt"), "w", encoding="utf-8").write(text + "\n")
    print(text)
    print("checks: %d uses failed" % bad)
    sys.exit(1 if bad else 0)


def sheet(strips, v4, out):
    rows = []
    for uid in USES:
        frames = [os.path.join(strips, "%s_%d.png" % (uid, k)) for k in range(5)]
        if not all(os.path.exists(f) for f in frames):
            continue
        ims = [Image.open(f).convert("RGB") for f in frames]
        diff = [np.abs(np.asarray(i, dtype=np.float32) - np.asarray(ims[0], dtype=np.float32)).mean() for i in ims]
        peak = ims[int(np.argmax(diff))]
        key = next((k for k in sorted(V4, key=len, reverse=True) if uid.startswith(k)), None)
        ref = Image.open(os.path.join(v4, V4[key])).convert("RGB") if key else Image.new("RGB", (10, 10))
        W = 1600
        big = peak.resize((W * 6 // 10, int(peak.height * (W * 6 // 10) / peak.width)))
        refr = ref.resize((int(ref.width * big.height / ref.height), big.height))
        if refr.width > W - big.width - 30:
            refr = ref.resize((W - big.width - 30, int(ref.height * (W - big.width - 30) / ref.width)))
        smallw = (W - 40) // 5
        small = [i.resize((smallw, int(i.height * smallw / i.width))) for i in ims]
        h = 30 + max(big.height, refr.height) + 10 + small[0].height + 20
        row = Image.new("RGB", (W, h), (28, 28, 30))
        from PIL import ImageDraw
        d = ImageDraw.Draw(row)
        d.text((10, 8), "%s   v4 print (design language) | Unity peak   then the 5 frames" % uid, fill=(235, 235, 235))
        row.paste(refr, (10, 30))
        row.paste(big, (W - big.width - 10, 30))
        y = 30 + max(big.height, refr.height) + 10
        for k, sm in enumerate(small):
            row.paste(sm, (10 + k * (smallw + 5), y))
        rows.append(row)
    total = Image.new("RGB", (1600, sum(r.height for r in rows)), (28, 28, 30))
    y = 0
    for r in rows:
        total.paste(r, (0, y))
        y += r.height
    total.save(out, quality=86)
    print("sheet: %s (%d uses)" % (out, len(rows)))


def options(folder, out):
    """<group>_<k>_<value>[_t<i>].png from WallLifeKitDemo.Options: k 0 = the default. The centre half of each print (the demo frames the target there)."""
    from PIL import ImageDraw
    shots = {}
    for f in sorted(glob.glob(os.path.join(folder, "*.png"))):
        m = re.match(r"([a-z]+)_(\d+)_(.+?)(?:_t(\d+))?\.png$", os.path.basename(f))
        if m:
            shots.setdefault(m.group(1), {}).setdefault((int(m.group(2)), m.group(3)), []).append((int(m.group(4) or 0), f))
    W, rows = 1600, []
    for group, opts in shots.items():
        cols = sorted(opts)
        cw = (W - 20 - 10 * (len(cols) - 1)) // len(cols)
        cells = []
        for (k, value), files in [(c, sorted(opts[c])) for c in cols]:
            ims = []
            for _, f in files:
                im = Image.open(f).convert("RGB")
                cx, cy, hw, hh = im.width // 2, im.height // 2, im.width // 4, im.height // 4
                ims.append(im.crop((cx - hw, cy - hh, cx + hw, cy + hh)))
            sw = (cw - 4 * (len(ims) - 1)) // len(ims)
            ims = [i.resize((sw, int(i.height * sw / i.width))) for i in ims]
            cell = Image.new("RGB", (cw, 24 + ims[0].height), (28, 28, 30))
            d = ImageDraw.Draw(cell)
            d.text((4, 6), ("default " if k == 0 else "option ") + value + ("   (frames at " + ", ".join("t%d" % t for t, _ in files) + ")" if len(files) > 1 else ""), fill=(235, 235, 235) if k == 0 else (190, 190, 200))
            for i, im in enumerate(ims):
                cell.paste(im, (i * (sw + 4), 24))
            cells.append(cell)
        h = 30 + max(c.height for c in cells) + 12
        row = Image.new("RGB", (W, h), (28, 28, 30))
        ImageDraw.Draw(row).text((10, 8), group, fill=(255, 210, 120))
        for i, c in enumerate(cells):
            row.paste(c, (10 + i * (cw + 10), 30))
        rows.append(row)
    total = Image.new("RGB", (W, sum(r.height for r in rows) or 10), (28, 28, 30))
    y = 0
    for r in rows:
        total.paste(r, (0, y))
        y += r.height
    total.save(out, quality=86)
    print("options sheet: %s (%d groups)" % (out, len(rows)))


if __name__ == "__main__":
    if sys.argv[1:2] == ["--all"]:
        run_all(sys.argv[2], sys.argv[3])
    elif sys.argv[1:2] == ["--sheet"]:
        sheet(sys.argv[2], sys.argv[3], sys.argv[4])
    elif sys.argv[1:2] == ["--options"]:
        options(sys.argv[2], sys.argv[3])
    else:
        main()
