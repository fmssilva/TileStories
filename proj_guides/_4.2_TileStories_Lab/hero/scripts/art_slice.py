"""U-WL-ART-1755 · the slice's pieces for U-WL-SLICE-QUAKE into SourceMedia/Panorama/wall/quake/ (+ the CC0 fire source into
SourceMedia/AppData/fx/). Re-run after a pick: the picked take's atlas becomes fire_smoke_atlas.png.
usage: python art_slice.py <picked take a|b|c|d> <cc0 zip>"""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from art_ready import deliver, REPO

PICK, CC0ZIP = sys.argv[1], sys.argv[2]
HERO = os.path.join(REPO, "proj_guides", "_4.2_TileStories_Lab", "hero")
Q = os.path.join(REPO, "TileStories", "SourceMedia", "Panorama", "wall", "quake")
QUAKE = [{"from": "1755-11-01", "to": "1755-11-01"}]
FIRE = [{"from": "1755-11-01", "to": "1755-11-06"}]                  # the fires burnt for about six days
SCI = {"kind": "study", "sure": "mid", "how": "the cracks follow the tile joints (the twin's rule); where they run is invented"}
OWN = {"scope": "open"}
REG = "covers the whole face_print_v2_a (240 x 114 cm): mask px = face px x 0.6909 (3648 x 1732), 15.2 px per cm"
deliver(Q, os.path.join(HERO, "H2c", "v2a", "crack_mask_2x.png"), "crack_mask.png", act="quake", kind="picture", role="mask",
        when=QUAKE, licence="own", inputRights=OWN, evidence=SCI, fallback="R4",
        make={"route": 1, "tool": "hero/scripts/h2c_cracks.py + h2c_face.json (H2c method on face v2-A)", "takes": 1, "picked": 1},
        format={"alpha": "straight", "registration": REG}, timing={"in_s": 0, "peak_s": 1.2, "loop": False},
        note="the cracks' colour in RGB, coverage in A; draw over the wall; play by crack_reveal.png (H2c/READY.json how_to_play)")
deliver(Q, os.path.join(HERO, "H2c", "v2a", "crack_reveal_2x.png"), "crack_reveal.png", act="quake", kind="picture", role="mask",
        when=QUAKE, licence="own", inputRights=OWN, evidence=SCI,
        make={"route": 1, "tool": "hero/scripts/h2c_cracks.py + h2c_face.json", "takes": 1, "picked": 1},
        format={"linear": True, "registration": REG}, note="grey: each pixel the time its nearest crack appears (0 first, 255 last)")
notes = {"a": ("CC0 Jelinek Fire FX remapped by the amber LUT", "CC0", 0.0),
         "b": ("Blender 5.2 Mantaflow res 64, posterised", "own", 0.0),
         "c": ("Gemini Omni 1.2 Flash 360p, text only, on black, soft-keyed", "own", 0.0994),
         "d": ("a's CC0 flame in c's AI smoke", "CC0+own", 0.0)}
for t, (how, lic, usd) in notes.items():
    deliver(os.path.join(Q, "takes"), os.path.join(HERO, "F1", "takes", t, "atlas_%s.png" % t), "fire_smoke_%s.png" % t, act="quake",
            kind="flipbook", role="fire", when=FIRE, licence=lic, inputRights=OWN,
            evidence={"kind": "study", "sure": "low", "how": "the look of the fire, not a record of it"},
            make={"route": 2, "tool": how, "prompt_id": "hero/scripts/f1_ai.py" if t in "cd" else "", "takes": 4, "picked": None, "cost_usd": usd},
            format={"frames": 32, "fps": 12, "cols": 8, "rows": 4, "alpha": "straight"}, timing={"loop": True},
            note="draft take %s of the D10 sheet hero/F1/contact.png" % t)
deliver(Q, os.path.join(HERO, "F1", "takes", PICK, "atlas_%s.png" % PICK), "fire_smoke_atlas.png", act="quake", kind="flipbook",
        role="fire", when=FIRE, licence=notes[PICK][1], inputRights=OWN, fallback="R14",
        evidence={"kind": "study", "sure": "low", "how": "the look of the fire, not a record of it"},
        make={"route": 2, "tool": notes[PICK][0], "takes": 4, "picked": PICK, "picked_by": "default until the developer picks on F1/contact.png"},
        format={"frames": 32, "fps": 12, "cols": 8, "rows": 4, "alpha": "straight", "base": "the bottom row of a cell is the roof line"},
        timing={"loop": True}, note="draft size; the final follows the pick (pipelines.md 2.6)")
deliver(Q, os.path.join(HERO, "H2", "roofline_fall.glb"), "roofline_fall.glb", act="quake", kind="clip3d", role="collapse",
        when=QUAKE, licence="CC-BY-SA-2.0", inputRights={"scope": "academic", "clean": "a v2-A roof clip from the developer's own print (h2_blender.py on face_print_v2_a)"},
        evidence={"kind": "study", "sure": "low", "how": "a roofline falling; the painted face is the Lab's Sao Paulo section (Commons photo, CC BY-SA 2.0)"},
        make={"route": 2, "tool": "Blender 5.2 rigid body + Cell Fracture (hero/scripts/h2_blender.py)", "takes": 1, "picked": 1},
        format={"nodes": 40, "triangles": 994, "clips": ["fall"], "units": "cm"}, timing={"in_s": 0, "out_s": 3.27, "loop": False},
        note="checked: 40 nodes <= 100, 994 triangles, 277 KB <= 0.5 MB. Its face is NOT on the printed wall v2-A (see inputRights.clean)")
deliver(os.path.join(REPO, "TileStories", "SourceMedia", "AppData", "fx", "cc0_jelinek_fire_fx"), CC0ZIP, "FIRE.zip", act="any",
        kind="flipbook", role="fire", when=[], licence="CC0", inputRights=OWN,
        evidence={"kind": "study", "sure": "low", "how": "a generic fire"},
        make={"route": 2, "tool": "downloaded", "source": "https://opengameart.org/content/fire-fx-burning-fire-animation",
              "author": "Martin Jelinek (Mikodrak)", "fetched": "2026-12-30"},
        format={"frames": 40, "fps": 30, "px": [81, 123]}, note="the CC0 source of take a; app level (a generic flipbook)")
print("slice delivered, pick", PICK)
