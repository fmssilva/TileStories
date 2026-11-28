"""H6 sound beds: the loop-seam check and a contact sheet (waveform + spectrogram, the seam marked) for the six takes.

The seam measures (each take played end -> start, as a loop plays it):
- jump: |last sample - first sample| over the median step between neighbouring samples (a click shows as >> 1);
- level: the RMS of the last 0.5 s against the first 0.5 s, in dB (a loop that fades shows a big gap);
- flux: the spectral change across the seam (2048-sample frames, hop 512) as a percentile of the take's own frame-to-frame
  changes (<= ~90: the seam is no more of a change than the sound's own; 99+: a seam you hear).
Usage: python -I h6_sound_check.py <h6_dir> <ffmpeg_exe>
"""
import sys, os, json, subprocess
import numpy as np, cv2

D, FF = sys.argv[1], sys.argv[2]
SR = 44100


def decode(p):
    raw = subprocess.run([FF, "-v", "error", "-i", p, "-f", "f32le", "-ac", "1", "-ar", str(SR), "-"], capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.float32).copy()


def spec(x, n=2048, hop=512):
    w = np.hanning(n).astype(np.float32)
    fr = np.lib.stride_tricks.sliding_window_view(x, n)[::hop] * w
    return np.log1p(np.abs(np.fft.rfft(fr, axis=1)))


res = {}
rows = []
for which in ("river", "market"):
    for t in (1, 2, 3):
        name = "sound_%s_%d.mp3" % (which, t)
        x = decode(os.path.join(D, name))
        dur = len(x) / SR
        steps = np.abs(np.diff(x))
        jump = float(abs(x[-1] - x[0]) / (np.median(steps) + 1e-9))
        h = int(0.5 * SR)
        lv = float(20 * np.log10((np.sqrt(np.mean(x[-h:] ** 2)) + 1e-9) / (np.sqrt(np.mean(x[:h] ** 2)) + 1e-9)))
        S = spec(x)
        flux = np.sqrt(np.mean(np.diff(S, axis=0) ** 2, axis=1))
        wrap = np.concatenate([x[-SR:], x[:SR]])           # 1 s each side of the seam
        Sw = spec(wrap)
        fw = np.sqrt(np.mean(np.diff(Sw, axis=0) ** 2, axis=1))
        mid = len(fw) // 2
        seam_flux = float(fw[max(0, mid - 4):mid + 4].max())
        pct = float((flux < seam_flux).mean() * 100)
        rms = float(20 * np.log10(np.sqrt(np.mean(x ** 2)) + 1e-9))
        peak = float(20 * np.log10(np.abs(x).max() + 1e-9))
        ok = jump < 20 and abs(lv) < 3 and pct < 97
        res[name] = {"seconds": round(dur, 3), "rms_dbfs": round(rms, 1), "peak_dbfs": round(peak, 1), "seam_jump_x_median_step": round(jump, 2),
                     "seam_level_db": round(lv, 2), "seam_flux_percentile": round(pct, 1), "loops_clean": bool(ok)}
        # the contact row: 2 s around the seam (end | start) on the left, the whole take on the right, both as a spectrogram + waveform
        def panel(sig, w, hgt=120):
            Sg = spec(sig, 1024, 256)[:, :256].T[::-1]
            Sg = (255 * (Sg - Sg.min()) / (Sg.max() - Sg.min() + 1e-9)).astype(np.uint8)
            Sg = cv2.applyColorMap(cv2.resize(Sg, (w, hgt)), cv2.COLORMAP_BONE)
            wf = np.full((60, w, 3), 245, np.uint8)
            idx = np.linspace(0, len(sig) - 1, w).astype(int)
            env = np.maximum.reduceat(np.abs(sig), idx)[:w] if len(sig) > w else np.abs(sig[idx])
            for i, e in enumerate(env):
                hh = int(min(1, e * 2) * 29)
                cv2.line(wf, (i, 30 - hh), (i, 30 + hh), (150, 80, 30), 1)
            return np.vstack([Sg, wf])
        left = panel(wrap, 360)
        cv2.line(left, (180, 0), (180, left.shape[0]), (0, 0, 230), 1)
        right = panel(x, 900)
        row = np.hstack([left, np.full((left.shape[0], 10, 3), 255, np.uint8), right])
        lab = np.full((26, row.shape[1], 3), 255, np.uint8)
        txt = "%s   seam: jump %.1fx  level %+.1f dB  flux p%.0f  -> %s   (rms %.1f dBFS)" % (name, jump, lv, pct, "clean" if ok else "check", rms)
        cv2.putText(lab, txt, (6, 18), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (30, 30, 30), 1, cv2.LINE_AA)
        rows += [lab, row, np.full((8, row.shape[1], 3), 255, np.uint8)]
head = np.full((30, rows[1].shape[1], 3), 255, np.uint8)
cv2.putText(head, "H6 sound beds: left, 1 s before and after the loop seam (red); right, the whole 20 s. Spectrogram 0-11 kHz, waveform below.",
            (6, 20), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (0, 0, 0), 1, cv2.LINE_AA)
cv2.imwrite(os.path.join(D, "contact_sound.png"), np.vstack([head] + rows))
json.dump(res, open(os.path.join(D, "sound_check.json"), "w"), indent=1)
print(json.dumps(res, indent=1))
