"""U-WL-ART-1755 · one contact sheet per act, every take on the printed wall v2-A (drafts; the developer picks on them).
usage: python art_acts.py <dust_frames_dir> <out_dir TestEvidence/rounds/U-WL-ART-1755>
Writes act1_1700.jpg, act2_quake.jpg, act3_rebuild.jpg.
"""
import sys, os, glob, json
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont

DUST, OUT = sys.argv[1:3]
REPO = r"c:\Users\franc\Desktop\TileStories"
HERO = os.path.join(REPO, "proj_guides", "_4.2_TileStories_Lab", "hero")
T = os.path.join(HERO, "ACTS", "takes")
BF = os.path.join(REPO, "proj_guides", "domains", "wall-life", "study", "img", "bf")
WALL = os.path.join(HERO, "ACTS", "inputs", "face_v2a_169.jpg")              # 1600 x 900, face px x 660-5119
RIVER = os.path.join(HERO, "ACTS", "inputs", "river_v2a.jpg")
REFS = os.path.join(REPO, "proj_guides", "domains", "wall-life", "study", "swarm", "refs")
AMBER = np.array([255, 179, 71], np.float32)
PW, PH = 800, 450                                                            # one panel
FONT = ImageFont.truetype("arial.ttf", 22)


def rgb(path, size=(PW, PH)):
    im = Image.open(path).convert("RGB")
    k = min(size[0] / im.width, size[1] / im.height); im = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)   # fit whole
    p = Image.new("RGB", size, (14, 14, 18)); p.paste(im, ((size[0] - im.width) // 2, (size[1] - im.height) // 2)); return p


def label(p, text):
    d = ImageDraw.Draw(p); w = d.textlength(text, font=FONT)
    d.rectangle([0, 0, w + 16, 32], fill=(20, 20, 26)); d.text((8, 4), text, fill=(255, 235, 200), font=FONT); return p


def vid_frames(path, n=4):
    c = cv2.VideoCapture(path); fr = []
    while True:
        ok, f = c.read()
        if not ok: break
        fr.append(f)
    idx = np.linspace(0, len(fr) - 1, n).astype(int)
    seam = float(np.abs(fr[0].astype(np.float32) - fr[-1].astype(np.float32)).mean())
    return [Image.fromarray(cv2.cvtColor(fr[i], cv2.COLOR_BGR2RGB)) for i in idx], len(fr), seam


def strip(frames, text):
    p = Image.new("RGB", (PW, PH), (14, 14, 18)); w = PW // 2; h = PH // 2
    for k, f in enumerate(frames[:4]):
        p.paste(f.resize((w - 4, h - 4), Image.LANCZOS), ((k % 2) * w + 2, (k // 2) * h + 2))   # a gap: four frames, not one image
    return label(p, text)


def text_panel(lines, title):
    p = Image.new("RGB", (PW, PH), (24, 22, 26)); d = ImageDraw.Draw(p)
    for k, l in enumerate(lines): d.text((14, 44 + k * 28), l, fill=(235, 225, 205), font=FONT)
    return label(p, title)


def dusk_twin():
    """the code twin of act 1 at dusk (D2: the copy down to -45 %, blue shadows) + the light atlas's window cards on the houses"""
    w = np.array(Image.open(WALL).convert("RGB")).astype(np.float32)
    lum = w.mean(2, keepdims=True) / 255
    d = w * 0.55 * np.array([0.80, 0.88, 1.10]) * (0.75 + 0.25 * lum)
    at = cv2.cvtColor(cv2.imread(os.path.join(T, "light_atlas.png"), cv2.IMREAD_UNCHANGED), cv2.COLOR_BGRA2RGBA).astype(np.float32)
    win = at[0:256, 0:256]; halo = at[256:512, 256:512]
    spots = [(780, 440, win, 22), (835, 450, win, 18), (905, 445, win, 20), (960, 452, win, 18), (1040, 448, win, 20), (1110, 446, win, 22),
             (300, 360, win, 18), (345, 368, win, 16), (190, 575, win, 20), (540, 585, win, 16), (1385, 410, win, 18), (1440, 420, win, 16),
             (690, 600, halo, 40), (1000, 560, halo, 36), (230, 640, halo, 44)]
    for x, y, c, s in spots:                                                 # screen-add the card, amber-tinted (the token's job in the player)
        r = cv2.resize(c, (s * 2, s * 2)); a = r[..., 3:4] / 255
        y0, x0 = y - s, x - s
        d[y0:y0 + 2 * s, x0:x0 + 2 * s] += AMBER * a * 0.9
    return Image.fromarray(d.clip(0, 255).astype(np.uint8))


def cutouts(pattern, title):
    p = Image.new("RGB", (PW, PH), (60, 58, 64)); d = ImageDraw.Draw(p)
    for y in range(0, PH, 20):
        for x in range(0, PW, 20):
            if (x // 20 + y // 20) % 2: d.rectangle([x, y, x + 19, y + 19], fill=(76, 74, 80))
    files = sorted(glob.glob(os.path.join(T, "cut", pattern)), key=lambda f: int(''.join(c for c in os.path.basename(f) if c.isdigit()) or 0))
    x, y, rowh = 10, 40, 0
    for f in files:
        im = Image.open(f).convert("RGBA"); s = min(4.0, 130 / max(im.size)); im = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))))
        if x + im.width > PW - 10: x, y, rowh = 10, y + rowh + 10, 0
        p.paste(im, (x, y), im); x += im.width + 10; rowh = max(rowh, im.height)
    return label(p, title % len(files))


DUST_TONE = np.array([150, 128, 100], np.float32)                           # warm grey-brown: reads on the tin white (the sim's ochre did not)


def on_wall_dust():
    global BOX
    w = np.array(Image.open(WALL).convert("RGB")).astype(np.float32)
    fr = sorted(glob.glob(os.path.join(DUST, "f_*.png")))
    ys, xs = np.nonzero(np.max([np.array(Image.open(f))[..., 3] for f in fr], 0) > 6)
    BOX = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1))   # the burst's own box over all frames
    out = []
    for k in (6, 16, 28, 44):
        if k >= len(fr): break
        c = np.array(Image.open(fr[k]).convert("RGBA")).astype(np.float32)[BOX]
        c[..., :3] = DUST_TONE                                               # the dust's colour and alpha curve: the atlas carries the same
        c[..., 3] = (c[..., 3] / 255) ** 0.5 * 255
        b = w.copy()
        for x, y, h in ((440, 540, 330), (990, 520, 360)):
            r = cv2.resize(c, (int(c.shape[1] * h / c.shape[0]), h)); a = r[..., 3:4] / 255
            x0, y0 = x - r.shape[1] // 2, y - h
            b[y0:y0 + h, x0:x0 + r.shape[1]] = b[y0:y0 + h, x0:x0 + r.shape[1]] * (1 - a) + r[..., :3] * a
        out.append(Image.fromarray(b.clip(0, 255).astype(np.uint8)))
    return out


def cobalt(path):
    g = np.array(Image.open(path).convert("L")).astype(np.float32) / 255
    tin, cob = np.array([245, 240, 228], np.float32), np.array([28, 58, 140], np.float32)
    k = np.clip((1 - g) * 1.15, 0, 1)[..., None]
    return Image.fromarray((tin * (1 - k) + cob * k).astype(np.uint8))


def sheet(panels, cols, title, path):
    rows = (len(panels) + cols - 1) // cols
    S = Image.new("RGB", (cols * PW + (cols - 1) * 12, 60 + rows * (PH + 12)), (8, 8, 10))
    ImageDraw.Draw(S).text((14, 14), title, fill=(255, 235, 200), font=ImageFont.truetype("arial.ttf", 30))
    for k, p in enumerate(panels): S.paste(p, ((k % cols) * (PW + 12), 60 + (k // cols) * (PH + 12)))
    S.save(path, quality=88); print(path, S.size)


os.makedirs(OUT, exist_ok=True)
# ---- act 1 · c.1700, dusk
p = [label(rgb(os.path.join(BF, "bf1_%s.jpg" % t)), "BF-1 %s (the target; his pick pending)" % t) for t in "ab"]
p.append(label(dusk_twin().resize((PW, PH), Image.LANCZOS), "twin: the copy at dusk (D2) + atlas cards at rough spots (the kit owns the window map) · $0"))
p += [label(rgb(os.path.join(T, "a1_dusk_colour_%d.png" % t)), "dusk plate take %d · Nano Banana 2.1 1K · $0.04" % t) for t in (1, 2)]
for t in (1, 2):
    fr, n, seam = vid_frames(os.path.join(T, "a1_river_loop_%d.mp4" % t))
    p.append(strip(fr, "river loop take %d · Omni 360p first=last · %d fr · seam %.1f/255 · $0.15" % (t, n, seam)))
p.append(cutouts("boat_cut*.png", "boats cut by SAM 3 (%d) · camera-ready layers · $0.005"))
p.append(cutouts("person_cut*.png", "people cut by SAM 3 (%d) · crowd sources · $0.005"))
lt = Image.open(os.path.join(T, "light_atlas.png")).convert("RGBA"); lp = Image.new("RGB", (PW, PH), (20, 24, 40)); lt = lt.resize((PH - 40, PH - 40)); lp.paste(lt, (10, 36), lt)
p.append(label(lp, "light atlas 1024: windows · halos · shafts · embers · $0"))
p.append(text_panel(["Lab, reused ($0):", "  H6 sound_river_1-3 · sound_market_1-3 (beds, 20 s)", "  sfx/time dawn_chorus_ocean · hand_bell · christmas_bells",
                     "  sfx/quake bell_distant (the morning bells, 9h30)", "New: none needed for act 1", "",
                     "when: c.1700 -> 1755-10-31 (the panel's own time)"], "sounds"))
sheet(p, 2, "Act 1 · Lisbon c.1700, dusk · drafts on the printed wall v2-A (U-WL-ART-1755)", os.path.join(OUT, "act1_1700.jpg"))

# ---- act 2 · 1 Nov 1755
F1 = os.path.join(HERO, "F1", "contact.png")
p = [label(rgb(os.path.join(BF, "bf2_c.jpg")), "BF-2 c (default target)"), label(rgb(os.path.join(BF, "bf3_a.jpg")), "BF-3 a (the wave target; pick pending)")]
p.append(label(rgb(os.path.join(HERO, "H2c", "v2a", "preview_seed_100.jpg")), "cracks on v2-A (H2c method): before | after, 100 % · $0"))
p.append(label(Image.open(F1).convert("RGB").crop((0, 1414, 805, 1840)).resize((PW, PH)), "fire c (slice default) on v2-A · F1/contact.png · $0.10"))
for t in (1, 2):
    fr, n, seam = vid_frames(os.path.join(T, "a2_wave_%d.mp4" % t))
    p.append(strip(fr, "wave take %d · Omni 360p from the river · %d fr · $0.15" % (t, n)))
dw = on_wall_dust()
p.append(strip(dw, "dust burst · Mantaflow res 48 · frames 6, 16, 28, 44 · $0"))
p.append(label(rgb(os.path.join(HERO, "H2", "roofline_fall_end_on_wall.png")), "roof clip H2: 40 nodes, 994 tris, 277 KB · painted from the Sao Paulo section"))
eng = ["q01_engraving_ships_fire_wave.jpg", "q02_lisbone_abysmee.jpg", "q03_lisbone_cendre.jpg", "q04_vorstellung_erdbeben.jpg",
       "q09_lebas_ruinas_se.jpg", "q11_lebas_opera_tejo.jpg"]
ep = Image.new("RGB", (PW, PH), (24, 22, 26))
for k, e in enumerate(eng):
    im = cobalt(os.path.join(REFS, e)); im.thumbnail((256, 196)); ep.paste(im, (6 + (k % 3) * 264, 40 + (k // 3) * 204))
p.append(label(ep, "6 PD engravings, cobalt preview (the converter's LUT will do it) · 1755-1757"))
p.append(text_panel(["The science beside them (sure: high):", "  Santos et al. 2019, J. Mar. Sci. Eng.: the wave in the Baixa",
                     "    ~60 min after the shock; streets flooded up to ~200 m in", "  Baptista et al. 2011, NHESS 11: 3319: inundation model",
                     "Engravings: sure low (drawn far away, from reports)", "Sounds: Lab sfx/quake (rumble, tiles, dust, bells) $0",
                     "  + new drafts fire_roar, wave_roar (6 s, ElevenLabs)", "when: 1755-11-01 9h40 (shock) -> 11h (wave) -> fires 6 days"], "evidence + sounds"))
sheet(p, 2, "Act 2 · 1 November 1755: the shock, the wave, the fire · drafts on the printed wall v2-A (U-WL-ART-1755)", os.path.join(OUT, "act2_quake.jpg"))

# ---- act 3 · rebuild -> today
p = [label(rgb(os.path.join(BF, "bf5_%s.jpg" % t)), "BF-5 %s (the target; pick pending)" % t) for t in "ab"]
p += [label(rgb(os.path.join(T, "a3_rebuild_%d.png" % t)), "rebuild plate take %d (1756-1775) · NB 2.1 1K · $0.04" % t) for t in (1, 2)]
p += [label(rgb(os.path.join(T, "a3_today_%d.png" % t)), "today plate take %d (bridge 1966, ferries) · NB 2.1 1K · $0.04" % t) for t in (1, 2)]
p.append(label(rgb(os.path.join(HERO, "H7", "act3_plan_1756.jpg")), "H7 source: the 1756 plan (PD) · evidence for the rebuild"))
p.append(text_panel(["Models (P2): waiting for his free Meshy models,", "  T/A pose (statue's horse, cart, hull); then fal",
                     "Sounds: Lab sfx/quake rebuild_chord $0", "  + new draft rebuild (hammers, saw, cart) 6 s",
                     "Belem (v2-A) was little rebuilt: the plates show", "  scaffolds on the damaged; the Baixa is off this print",
                     "when: 1756-1775 (rebuild) · 2026 (today)"], "models + sounds + note"))
sheet(p, 2, "Act 3 · the rebuild (1756-1775) -> today · drafts on the printed wall v2-A (U-WL-ART-1755)", os.path.join(OUT, "act3_rebuild.jpg"))
