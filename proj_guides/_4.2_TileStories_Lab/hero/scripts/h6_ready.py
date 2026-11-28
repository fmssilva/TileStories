"""H6 ready: the two sound beds made (3 takes each), the two repaints stopped (the Gemini key is on the free tier: Nano Banana Pro
and 2.1 have no free tier, limit 0, HTTP 429, not billed). Writes H6/contact.png (the repaints' prepared inputs on the wall's
crop + the sound contact), H6/inputs/ and H6/READY.json.
Usage: python -I h6_ready.py <work_dir>
"""
import sys, os, json, shutil
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, ledger_load, cv2, np

WORK = sys.argv[1]
OUT = os.path.join(HERO, "H6")
INP = os.path.join(OUT, "inputs")
os.makedirs(INP, exist_ok=True)
for f in ("h6_palace.jpg", "paco_hero.jpg", "h6_door.jpg", "h6_door_guide.jpg", "h6_door_mask.png", "h6_inputs.json"):
    shutil.copy(os.path.join(WORK, f), os.path.join(INP, f))
inp = json.load(open(os.path.join(WORK, "h6_inputs.json")))
snd = json.load(open(os.path.join(OUT, "sound_check.json")))


def fit(im, w):
    return cv2.resize(im, (w, int(round(im.shape[0] * w / im.shape[1]))), interpolation=cv2.INTER_AREA)


def title(im, t):
    bar = np.full((30, im.shape[1], 3), 255, np.uint8)
    cv2.putText(bar, t, (6, 21), cv2.FONT_HERSHEY_SIMPLEX, 0.52, (0, 0, 0), 1, cv2.LINE_AA)
    return np.vstack([bar, im])


W = 1270
pw = (W - 10) // 2
pal_wall = title(fit(cv2.imread(os.path.join(WORK, "h6_palace_wall.png")), pw), "The wall, palace front, Lab x 580-1000, y 556-792")
pal_up = title(fit(cv2.imread(os.path.join(WORK, "h6_palace.jpg")), pw), "Colour back input (the Commons photo only), 1680 x 944")
row1 = np.hstack([pal_wall, np.full((pal_wall.shape[0], 10, 3), 255, np.uint8), pal_up])
ref = title(fit(cv2.imread(os.path.join(WORK, "paco_hero.jpg")), 420), "Reference: paco_hero (Dirk Stoop, c. 1662, PD)")
dw = title(fit(cv2.imread(os.path.join(WORK, "h6_door_wall.png")), 410), "The wall round the Door shape, Lab x 988-1148")
dg = title(fit(cv2.imread(os.path.join(WORK, "h6_door_guide.jpg")), 410), "Cover patch input + its guide (Door outlined)")
hh = max(ref.shape[0], dw.shape[0], dg.shape[0])
pad = lambda im: np.vstack([im, np.full((hh - im.shape[0], im.shape[1], 3), 255, np.uint8)])
row2 = np.hstack([pad(ref), np.full((hh, 10, 3), 255, np.uint8), pad(dw), np.full((hh, 10, 3), 255, np.uint8), pad(dg)])
row2 = np.hstack([row2, np.full((hh, W - row2.shape[1], 3), 255, np.uint8)])
note = np.full((40, W, 3), 255, np.uint8)
cv2.putText(note, "REPAINTS STOPPED before any take: the Gemini key is on the free tier (Nano Banana Pro and 2.1: limit 0, HTTP 429, not billed).",
            (6, 26), cv2.FONT_HERSHEY_SIMPLEX, 0.52, (0, 0, 200), 1, cv2.LINE_AA)
sc = cv2.imread(os.path.join(OUT, "contact_sound.png"))
sc = np.hstack([sc, np.full((sc.shape[0], W - sc.shape[1], 3), 255, np.uint8)]) if sc.shape[1] < W else fit(sc, W)
gap = np.full((14, W, 3), 255, np.uint8)
cv2.imwrite(os.path.join(OUT, "contact.png"), np.vstack([note, row1, gap, row2, gap, sc]))

L = ledger_load()
best = {"river": "sound_river_3.mp3", "market": "sound_market_1.mp3"}
files = {}
for k, v in snd.items():
    files[k] = dict(v, path="H6/" + k, bytes=os.path.getsize(os.path.join(OUT, k)),
                    best=k in best.values())
ready = {
    "asset": "H6 · two repaints (Nano Banana Pro colour back, Nano Banana 2.1 cover patch) and two sound beds (ElevenLabs SFX v3)",
    "status": "partial: the sound beds ready (Drafts); both repaints stopped, no take",
    "made": "2026-11-28",
    "sound": {
        "made": "ElevenLabs Sound Effects v3 (eleven_text_to_sound_v3), loop on, 20 s, mp3_44100_128, 3 takes of each prompt",
        "prompts": {"river": "gentle river water lapping at a stone quay, distant gulls, no voices, no music",
                    "market": "a quiet 18th-century market murmur, far away, no clear words"},
        "credits": "220 a take (the response's character-cost header; the account 2,551 -> 3,871 of 131,000), 1,320 in all, not the study's 800 a take",
        "files": files,
        "best": {"river": {"take": "H6/sound_river_3.mp3", "why": "a steady water bed the whole 20 s (the others are near-silence with gull calls: "
                                                                  "take 1 at -49.6 dBFS, take 2 fades at the seam by 4.9 dB); seam: no jump (0.9x), level -0.8 dB, "
                                                                  "spectral change at the seam at the 88th percentile of its own"},
                 "market": {"take": "H6/sound_market_1.mp3", "why": "the cleanest seam of the three (level -0.1 dB, spectral change p85); take 2 also loops "
                                                                    "(p89), take 3 does not (a jump 10x and a change at p99)"}},
        "loop_seam_check": "scripts/h6_sound_check.py: the jump at the wrap, the level end vs start, the spectral change across the seam as a percentile "
                           "of the take's own (clean: jump < 20x, |level| < 3 dB, percentile < 97). Measured, not listened to: the developer listens.",
        "loudness": "quiet: RMS -41 to -50 dBFS, peaks -18 to -28 dBFS: the host should raise them (about +20 dB for the river, +12 dB for the market) "
                    "or the files be normalised once picked",
        "gapless": "an MP3 has encoder padding: loop it through Web Audio (decodeAudioData + AudioBufferSourceNode.loop), never <audio loop>; Unity: "
                   "import as Decompress On Load, loop on (the decoder trims the LAME padding)",
        "label": "none on the wall (an ambient sound, credited in the credits page: Sound effects: ElevenLabs)",
        "suggested_records": [
            {"id": "h6_bed_river", "kind": "sound", "role": "bed", "name": "Sound · the river at the quay (20 s loop)", "file": "hero/H6/sound_river_3.mp3",
             "home": "pois/ribeira_palace", "review": "draft", "moves": False, "files": {"lab": "hero/H6/sound_river_3.mp3", "unity": "hero/H6/sound_river_3.mp3"},
             "format": {"s": 20, "loop": True, "gain_db": 20}, "fits": {"wall": "lisbon_1755", "part": "river", "box": [150, 382, 640, 441.5], "pan": "hrtf"},
             "make": {"how": "generate", "tool": "ElevenLabs Sound Effects", "model": "eleven_text_to_sound_v3", "version": "3",
                      "prompt": "gentle river water lapping at a stone quay, distant gulls, no voices, no music", "takes": 3, "picked": 3,
                      "cost": {"usd": 0, "credits": 660}, "when": "2026-11", "steps": ["loop on", "seam check"]},
             "inputRights": "own", "fallback": "", "source": {"by": "Generated for TileStories", "from": "ElevenLabs Sound Effects", "url": ""},
             "licence": "ElevenLabs terms (to be checked for commercial use)", "credit": "Sound effects: ElevenLabs"},
            {"id": "h6_bed_market", "kind": "sound", "role": "bed", "name": "Sound · a far market (20 s loop)", "file": "hero/H6/sound_market_1.mp3",
             "home": "pois/ribeira_palace", "review": "draft", "moves": False, "files": {"lab": "hero/H6/sound_market_1.mp3", "unity": "hero/H6/sound_market_1.mp3"},
             "format": {"s": 20, "loop": True, "gain_db": 12}, "fits": {"wall": "lisbon_1755", "part": "palace_front", "box": [280, 280, 500, 390], "pan": "hrtf"},
             "make": {"how": "generate", "tool": "ElevenLabs Sound Effects", "model": "eleven_text_to_sound_v3", "version": "3",
                      "prompt": "a quiet 18th-century market murmur, far away, no clear words", "takes": 3, "picked": 1,
                      "cost": {"usd": 0, "credits": 660}, "when": "2026-11", "steps": ["loop on", "seam check"]},
             "inputRights": "own", "fallback": "", "source": {"by": "Generated for TileStories", "from": "ElevenLabs Sound Effects", "url": ""},
             "licence": "ElevenLabs terms (to be checked for commercial use)", "credit": "Sound effects: ElevenLabs"}]},
    "colour_back": {
        "status": "stopped: no take",
        "why": "gemini-3-pro-image (Nano Banana Pro) has no free tier; the key is on the free tier: HTTP 429 'limit: 0', not billed",
        "price_checked": "$0.134 per 1K/2K image, $0.24 per 4K; input $0.0011 an image (2026-11-28, as the study): 6 takes about $0.84",
        "crop_lab_px": {"x0": 580, "y0": 556, "x1": 1000, "y1": 792, "study": [560, 560, 1000, 780],
                        "why_moved": "x 560-575 has no open-licence source (the Lab photo, never uploaded); made 16:9 for the model's aspect"},
        "inputs": ["H6/inputs/h6_palace.jpg (the Commons photo only, 4 px per Lab px)", "H6/inputs/paco_hero.jpg (lab_src/assets/paco_hero.jpg, PD)"],
        "prompt": "Repaint only the palace as it may have looked in colour, using the reference painting for its colours; keep every line, window and tile joint "
                  "of the tile painting exactly in place; painted, flat, no photorealism.",
        "label": "Reconstruction · AI",
        "quote_line": "6 takes · about $0.84 · Gemini this month $0.00 of $10",
        "post_planned": ["register the take to the input (ECC homography on the edges)", "edge overlap (Canny IoU) as the registration measure",
                         "an RGBA picture over the palace box at 2x Lab px", "How we know drafted from the 1662 painting and the panel; the historian checks it"],
        "suggested_record": {"id": "h6_palace_colour", "kind": "picture", "role": "repaint", "name": "The palace front in colour (a reconstruction)",
                             "file": "hero/H6/palace_colour.png", "home": "pois/ribeira_palace", "review": "draft",
                             "fits": {"wall": "lisbon_1755", "box": [290, 278, 500, 396], "grout": True},
                             "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-3-pro-image", "version": "3",
                                      "inputs": ["media:wall_source_commons", "media:paco_hero"], "takes": 6, "when": "2026-11"},
                             "evidence": {"kind": "reconstruction", "sure": "low", "how": "drafted from the 1662 painting (Dirk Stoop) and the panel: the historian checks it"},
                             "inputRights": "prototype", "fallback": "look:the Repaint palette swap on the grid"}},
    "cover_patch": {
        "status": "stopped: no take",
        "why": "gemini-nano-banana-2.1 has no free tier; the key is on the free tier: HTTP 429 'limit: 0', not billed",
        "price_checked": "$0.0336 per 1K image (2K $0.0504): 4 takes about $0.13",
        "door": "the wall's only Door shape is the Twin-tower church's (D.wall.pois twin_tower_church shape_2, wall units x 525-543, y 334-362 = Lab px "
                "x 1050-1086, y 668-724); the Ribeira Palace has no Door shape",
        "crop_lab_px": inp["door_crop_lab_px"],
        "inputs": ["H6/inputs/h6_door.jpg", "H6/inputs/h6_door_guide.jpg (the Door shape outlined in red)", "H6/inputs/h6_door_mask.png"],
        "prompt": "(study 6 gives no exact words) Remove the arched door outlined in red in image 2 from the tile painting in image 1 and paint plain wall and tiles "
                  "in its place, continuing the wall's own brushwork and the tile joints around it; change nothing else; cobalt blue on tin white, painted, flat, "
                  "no photorealism, no red line.",
        "suggested_record": {"id": "h6_door_cover", "kind": "picture", "role": "cover", "name": "The church door's cover patch (plain wall)",
                             "file": "hero/H6/door_cover.png", "home": "_wall", "review": "draft",
                             "fits": {"wall": "lisbon_1755", "box": [525, 334, 543, 362]},
                             "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-nano-banana-2.1", "version": "2.1", "inputs": ["media:wall_source_commons"], "takes": 4},
                             "evidence": {"kind": "reconstruction", "sure": "medium", "how": "restored infill: plain wall where the door is, labelled as restored"},
                             "inputRights": "prototype", "fallback": "look:the Hinged panel's code face"}},
    "source": {"photo": "Wikimedia Commons, File:Museu do Azulejo - Lisboa - Portugal (51193736496).jpg", "author": "Vitor Oliveira (Flickr: Portuguese_eyes)",
               "licence": "CC BY-SA 2.0", "input_rights": "prototype"},
    "contact": "H6/contact.png (the repaints' inputs on the wall's crop; the six sound takes' seams); H6/contact_sound.png (the sound part alone)",
    "ledger": [r for r in L["rows"] if r["hero"].startswith("H6")],
    "rerun": "after billing is enabled on the Gemini key's project: python h6_prep.py <work>; python h6_images.py <work> colour 1 2 3 4 5 6; "
             "python h6_images.py <work> cover 1 2 3 4",
}
json.dump(ready, open(os.path.join(OUT, "READY.json"), "w"), indent=1, ensure_ascii=False)
print("ok")
