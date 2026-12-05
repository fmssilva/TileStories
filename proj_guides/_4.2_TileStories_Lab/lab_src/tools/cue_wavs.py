"""The UI cues' draft sounds, rendered to short WAVs (round L1c; App 1.2.5 Cues): python tools/cue_wavs.py
Synthesised here (no paid call, no outside file): each under 300 ms but the reward's chime, mono 22.05 kHz 16-bit, quiet by default.
Written to ../sfx/ui/<id>.wav, the files phone/feedback.js plays (Unity: ui_<id>.ogg look assets, AudioSource.PlayOneShot)."""
import math, os, random, struct, wave

RATE = 22050
OUT = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), 'sfx', 'ui')


def env(t, a, d):
    """A plucked envelope: attack a s, then an exponential decay over d s."""
    return min(1.0, t / a) * math.exp(-max(0.0, t - a) / d) if a > 0 else math.exp(-t / d)


def tone(dur, parts, noise=0.0, seed=1):
    """parts: (start s, freq Hz, gain, decay s, wave); a noise share under it (paper, air)."""
    rnd = random.Random(seed)
    n = int(dur * RATE)
    out = []
    for i in range(n):
        t = i / RATE
        v = 0.0
        for (t0, f, g, d, w) in parts:
            if t < t0:
                continue
            u = t - t0
            ph = 2 * math.pi * f * u
            s = math.sin(ph) if w == 'sine' else (2 / math.pi) * math.asin(math.sin(ph))
            v += g * env(u, 0.004, d) * s
        if noise:
            v += noise * env(t, 0.01, dur / 3) * (rnd.random() * 2 - 1)
        out.append(v)
    peak = max(1e-6, max(abs(x) for x in out))
    fade = int(0.01 * RATE)
    return [x / peak * 0.5 * (min(1.0, (n - i) / fade)) for i, x in enumerate(out)]


CUES = {
    'tick': lambda: tone(0.06, [(0, 2400, 1, 0.012, 'tri')]),
    'open': lambda: tone(0.24, [(0, 520, 0.6, 0.08, 'sine'), (0.03, 780, 0.5, 0.09, 'sine')], noise=0.35, seed=3),
    'found': lambda: tone(0.28, [(0, 880, 0.8, 0.09, 'sine'), (0.09, 1320, 0.9, 0.12, 'sine')]),
    'reward': lambda: tone(0.7, [(0, 1047, 0.7, 0.18, 'sine'), (0.08, 1319, 0.7, 0.2, 'sine'), (0.16, 1568, 0.8, 0.3, 'sine')]),
    'hmm': lambda: tone(0.26, [(0, 330, 0.8, 0.12, 'sine'), (0.1, 262, 0.7, 0.12, 'sine')]),
    'page': lambda: tone(0.18, [(0, 1800, 0.12, 0.03, 'sine')], noise=0.9, seed=7),
    # V7e, Balloons' drafts: Pop (a round bubble pop: a quick falling blip) and Boop (a soft low two-note bump)
    'pop': lambda: tone(0.09, [(0, 900, 0.8, 0.02, 'sine'), (0.008, 600, 0.6, 0.025, 'sine')], noise=0.15, seed=11),
    'boop': lambda: tone(0.22, [(0, 392, 0.7, 0.06, 'sine'), (0.07, 523, 0.6, 0.08, 'sine')]),
}


def write(name, samples):
    os.makedirs(OUT, exist_ok=True)
    p = os.path.join(OUT, name + '.wav')
    with wave.open(p, 'wb') as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes(b''.join(struct.pack('<h', int(max(-1, min(1, x)) * 32767)) for x in samples))
    return p, os.path.getsize(p)


if __name__ == '__main__':
    for k, f in CUES.items():
        print('%s %s bytes' % write(k, f()))
