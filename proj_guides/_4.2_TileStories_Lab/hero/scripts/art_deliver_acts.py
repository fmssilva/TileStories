"""U-WL-ART-1755 · the act drafts into the source root (DH-16: wall drafts in SourceMedia/Panorama/wall/<act>/takes/, generic ones in
SourceMedia/AppData/), each with its READY.json entry (art_ready.deliver). Re-runnable.
usage: python art_deliver_acts.py <dust_frames_dir>
"""
import os, sys, glob, json
import numpy as np
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from art_ready import deliver, REPO

DUST = sys.argv[1]
HERO = os.path.join(REPO, "proj_guides", "_4.2_TileStories_Lab", "hero")
T = os.path.join(HERO, "ACTS", "takes")
SM = os.path.join(REPO, "TileStories", "SourceMedia")
W = os.path.join(SM, "Panorama", "wall")
APP = os.path.join(SM, "AppData")
REFS = os.path.join(REPO, "proj_guides", "domains", "wall-life", "study", "swarm", "refs")
OPEN = {"scope": "open"}
A1 = [{"from": "1700", "to": "1755-10-31"}]
QUAKE = [{"from": "1755-11-01", "to": "1755-11-01"}]
REBUILD = [{"from": "1756", "to": "1775"}]
TODAY = [{"from": "2026", "to": ""}]
AI_PLATE = {"kind": "reconstruction", "sure": "low", "how": "AI repaint of the panel; not reviewed by a historian yet"}
LOOK = {"kind": "study", "sure": "low", "how": "the look of the motion, not a record"}


def make(tool, pid, take, usd):
    return {"route": 2, "tool": tool, "prompt_id": "hero/scripts/art_gen.py:" + pid if pid else "", "takes": 2, "picked": None, "take": take, "cost_usd": usd}


# act 1
d = os.path.join(W, "act1_1700", "takes")
for t in (1, 2):
    deliver(d, os.path.join(T, "a1_dusk_colour_%d.png" % t), "dusk_plate_%d.png" % t, act="1700", kind="picture", role="plate", when=A1,
            licence="own", inputRights=OPEN, evidence=AI_PLATE, make=make("Nano Banana 2.1 1K on face v2-A", "a1_dusk_colour", t, 0.04))
    deliver(d, os.path.join(T, "a1_river_loop_%d.mp4" % t), "river_loop_%d.mp4" % t, act="1700", kind="video", role="water", when=A1,
            licence="own", inputRights=OPEN, evidence=LOOK, fallback="R5", timing={"loop": True},
            make=make("Gemini Omni 1.2 Flash 360p, first = last frame", "a1_river_loop", t, 0.15),
            format={"px": [640, 360], "fps": 24, "s": 6, "region": "face px x 2640-5280, y 1023-2508"})
for f in sorted(glob.glob(os.path.join(T, "cut", "*_cut*.png"))):
    n = os.path.basename(f)
    deliver(os.path.join(W, "act1_1700", "cutouts"), f, n, act="1700", kind="picture", role="cutout", when=A1, licence="own", inputRights=OPEN,
            evidence={"kind": "study", "sure": "high", "how": "cut from the panel itself (c.1700)"},
            make={"route": 2, "tool": "SAM 3 on fal (hero/scripts/art_cut.py)", "takes": 1, "picked": 1, "cost_usd": 0.005},
            format={"alpha": "straight", "source": "ACTS/inputs/" + ("river_v2a.jpg" if n.startswith("boat") else "face_v2a_169.jpg")})
# act 2
d = os.path.join(W, "quake", "takes")
for t in (1, 2):
    deliver(d, os.path.join(T, "a2_wave_%d.mp4" % t), "wave_%d.mp4" % t, act="quake", kind="video", role="water",
            when=[{"from": "1755-11-01", "to": "1755-11-01"}], licence="own", inputRights=OPEN, fallback="R13",
            evidence={"kind": "study", "sure": "mid", "how": "the wave reached the river ~1 h after the shock (Santos et al. 2019); its shape is invented"},
            make=make("Gemini Omni 1.2 Flash 360p from the river frame", "a2_wave", t, 0.15), format={"px": [640, 360], "fps": 24, "s": 6})
fr = sorted(glob.glob(os.path.join(DUST, "f_*.png")))[::2][:24]                  # 24 fps -> 12 fps on twos
at = np.zeros((3 * 256, 8 * 256, 4), np.uint8)
for k, f in enumerate(fr):
    c = np.array(Image.open(f).convert("RGBA").resize((170, 256))); x = (k % 8) * 256 + 43; y = (k // 8) * 256
    c[..., :3] = (150, 128, 100)                                                 # warm grey-brown (the sim's ochre vanished on the tin white)
    c[..., 3] = ((c[..., 3] / 255.0) ** 0.5 * 255).astype(np.uint8)              # thin dust made to read (the same curve as the sheet)
    at[y:y + 256, x:x + 170] = c
tmp = os.path.join(T, "dust_atlas.png"); Image.fromarray(at, "RGBA").save(tmp, optimize=True)
deliver(os.path.join(APP, "fx", "takes"), tmp, "dust_burst_atlas.png", act="any", kind="flipbook", role="dust", when=[], licence="own",
        inputRights=OPEN, evidence=LOOK, fallback="R9", make={"route": 2, "tool": "Blender 5.2 Mantaflow res 48 (hero/scripts/f1_mantaflow.py dust)", "takes": 1, "picked": None},
        format={"frames": len(fr), "fps": 12, "cols": 8, "rows": 3, "alpha": "straight"}, timing={"loop": False})
deliver(os.path.join(APP, "fx"), os.path.join(T, "light_atlas.png"), "light_atlas.png", act="any", kind="picture", role="light", when=[],
        licence="own", inputRights=OPEN, evidence=LOOK, make={"route": 1, "tool": "numpy cards (hero/scripts/art_light.py)", "takes": 1, "picked": 1},
        format={"cols": 4, "rows": 4, "cell": 256, "alpha": "straight", "rows_are": "windows, halos, shafts, embers"})
for pid in ("fire_roar", "wave_roar", "rebuild"):
    deliver(os.path.join(APP, "sound", "takes"), os.path.join(T, "sound", "sound_%s.mp3" % pid), "%s_draft.mp3" % pid, act="any", kind="sound",
            role="bed" if pid != "wave_roar" else "oneshot", when=[], licence="own", inputRights=OPEN, evidence=LOOK,
            make={"route": 2, "tool": "ElevenLabs SFX v3, 6 s (hero/scripts/art_sound.py:%s)" % pid, "takes": 1, "picked": None})
# engravings (PD, 1755-1757) and the science beside them
cred = {c["file"]: c for c in json.load(open(os.path.join(REFS, "credits.json"), encoding="utf-8"))}
ENG = {"q01_engraving_ships_fire_wave.jpg": [{"from": "1755-11-01", "to": "1755-11-01"}], "q02_lisbone_abysmee.jpg": [{"from": "1755-11-01", "to": "1755-11-01"}],
       "q03_lisbone_cendre.jpg": [{"from": "1755-11-01", "to": "1755-11-06"}], "q04_vorstellung_erdbeben.jpg": [{"from": "1755-11-01", "to": "1755-11-01"}],
       "q09_lebas_ruinas_se.jpg": [{"from": "1757", "to": "1757"}], "q11_lebas_opera_tejo.jpg": [{"from": "1757", "to": "1757"}]}
for f, when in ENG.items():
    c = cred[f]
    deliver(os.path.join(W, "engravings"), os.path.join(REFS, f), f, act="quake", kind="picture", role="engraving", when=when, licence="PD",
            inputRights=OPEN, evidence={"kind": "engraving", "sure": "low", "how": "made 1755-1757 from reports, often far from Lisbon: the period's view, not the place"},
            make={"route": 2, "tool": "Wikimedia Commons", "source": c.get("page"), "title": c.get("title"), "artist": c.get("artist", "")},
            note="goes cobalt only by the converter's LUT (U-TL-CONVERT), never by style transfer")
sci = os.path.join(T, "science_1755.json")
json.dump({"what": "the science beside the engravings (sure: high)", "items": [
    {"ref": "Santos, A. et al. 2019. The historical reconstruction of the 1755 earthquake and tsunami in downtown Lisbon, Portugal. Journal of Marine Science and Engineering 7(7).",
     "says": "the tsunami reached downtown about 60 min after the earthquake and flooded the seafront streets and squares up to about 200 m inland"},
    {"ref": "Baptista, M.A. et al. 2011. Potential inundation of Lisbon downtown by a 1755-like tsunami. Natural Hazards and Earth System Sciences 11: 3319-3326.",
     "says": "a 1755-like event floods a wide area of the Tagus estuary and the Baixa with flow depths over 1 m (10 m model)"}],
    "note": "the plan named 'Baptista et al. 2019/2022'; those did not resolve on a search: these two are the checked papers"}, open(sci, "w", encoding="utf-8"), indent=1)
deliver(os.path.join(W, "engravings"), sci, "science_1755.json", act="quake", kind="document", role="evidence", when=QUAKE, licence="own",
        inputRights=OPEN, evidence={"kind": "study", "sure": "high", "how": "peer-reviewed tsunami modelling"}, make={"route": 0, "tool": "written by hand", "takes": 1, "picked": 1})
# act 3
d = os.path.join(W, "act3_rebuild", "takes")
for t in (1, 2):
    deliver(d, os.path.join(T, "a3_rebuild_%d.png" % t), "rebuild_plate_%d.png" % t, act="rebuild", kind="picture", role="plate", when=REBUILD,
            licence="own", inputRights=OPEN, evidence=AI_PLATE, make=make("Nano Banana 2.1 1K on face v2-A", "a3_rebuild", t, 0.04))
    deliver(d, os.path.join(T, "a3_today_%d.png" % t), "today_plate_%d.png" % t, act="today", kind="picture", role="plate", when=TODAY,
            licence="own", inputRights=OPEN, evidence={"kind": "reconstruction", "sure": "mid", "how": "today's riverside painted as tiles; the bridge (1966) and the ferries are real, their drawing is AI"},
            make=make("Nano Banana 2.1 1K on face v2-A", "a3_today", t, 0.04))
print("acts delivered")
