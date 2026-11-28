"""H6 ready, run 2 (2026-11-28, after billing): adds the two repaints' takes, measures and picks to H6/READY.json (the sound part kept).
Usage: python -I h6_ready2.py <work_dir>
"""
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, ledger_load

WORK = sys.argv[1]
OUT = os.path.join(HERO, "H6")
try:
    R = json.load(open(os.path.join(OUT, "READY.json"), encoding="utf-8"))
except UnicodeDecodeError:          # run 1 wrote it in the system code page
    R = json.load(open(os.path.join(OUT, "READY.json"), encoding="cp1252"))
M = json.load(open(os.path.join(WORK, "h6_measures.json")))
L = ledger_load()
r2 = [r for r in L["rows"] if r.get("run") == "2" and r["hero"].startswith("H6")]
cost = lambda job: round(sum(r["cost_usd"] or 0 for r in r2 if r["hero"] == "H6 " + job), 4)

R["status"] = "drafts ready for the developer's pick: the sound beds (6 takes), the cover patch (4 takes), the colour back (6 takes); no final made"
R["rule"] = ("the developer, 2026-11-28: drafts first, the final quality only after the developer confirms the product. The cover patch's 4 takes "
             "and the colour back's 6 were made before that rule reached the agent (the earlier instruction): kept, and stopped there")
R["batch_api"] = ("not tried. The pricing page (2026-11-28) lists a Batch tier for Nano Banana 2.1 (50 %: $15 per 1M image tokens, about $0.0168 a 1K image) "
                  "but none for Nano Banana Pro (gemini-3-pro-image: Standard only). The takes were sync calls")
R["colour_back"] = {
    "status": "drafts: 6 takes; none is a registered recolour",
    "model": "gemini-3-pro-image (Nano Banana Pro), 2K (2752 x 1536), sync; input = study 6's palace crop from the mosaic (Lab x 560-1000, y 546.25-793.75, "
             "4 px per Lab px) + paco_hero (Dirk Stoop, c. 1662, PD)",
    "prompt": "Repaint only the palace as it may have looked in colour, using the reference painting for its colours; keep every line, window and tile joint "
              "of the tile painting exactly in place; painted, flat, no photorealism.",
    "takes": M["colour"],
    "cost_usd": cost("colour"),
    "finding": "takes 1-4 paste a new domed palace taken from the 1662 painting over the panel's own houses (not registered: its windows and lines are not "
               "the tiles'); take 5 repaints the whole crop as an oil painting (93 % changed); take 6 recolours the panel's own buildings in the band roughly "
               "in place (ochre walls, terracotta roofs; the joints and most lines kept). The edge recall stays 80-87 % in takes 1-4 only because the "
               "rest of the crop is untouched",
    "best": {"take": "H6/takes/colour_take6.jpg", "why": "the only take that recolours what the panel shows instead of pasting the 1662 palace over it: "
                                                         "lines kept 87 % (89 % in the palace band), 12 % repainted; still a draft: some houses are redrawn"},
    "label": "Reconstruction · AI",
    "measures_how": "scripts/h6_post.py: each take resized to the input; lines kept = the share of the input's ink edges (Canny) with a take edge within 3 px; "
                    "repainted = the share of pixels whose colour moved by dE76 > 20 (in the palace band Lab y 596-724 too); shift = phase correlation",
    "waiting": "the final waits for the developer's pick (and likely a different method: see the questions)",
    "suggested_record": {"id": "h6_palace_colour", "kind": "picture", "role": "repaint", "name": "The palace front in colour (a reconstruction, draft)",
                         "file": "hero/H6/takes/colour_take6.jpg", "home": "pois/ribeira_palace", "review": "draft", "tier": "full",
                         "fits": {"wall": "lisbon_1755", "box": [280, 273.125, 500, 396.875], "grout": True},
                         "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-3-pro-image", "version": "3",
                                  "inputs": ["media:wall_photo", "media:paco_hero"], "takes": 6, "picked": 6, "cost": {"usd": cost("colour")}, "when": "2026-11"},
                         "evidence": {"kind": "reconstruction", "sure": "low", "how": "drafted from the 1662 painting (Dirk Stoop) and the panel: the historian checks it"},
                         "inputRights": "prototype", "fallback": "look:the Repaint palette swap on the grid"}}
cf = M["cover_file"]
R["cover_patch"] = {
    "status": "drafts: 4 takes; the picked one cut into a patch file",
    "model": "gemini-nano-banana-2.1, 1K (1200 x 896), sync; input = the Commons crop round the Twin-tower church's Door shape (Lab x 988-1148, y 636-756, "
             "4 px per Lab px) + the same with the Door outlined in red",
    "door": "the Twin-tower church's Door shape (D.wall.pois twin_tower_church shape_2: Lab px x 1050-1086, y 668-724), as the developer confirmed",
    "takes": M["cover"],
    "score": M["cover_score"],
    "best_by_score": M.get("cover_best_by_score"),
    "best": {"take": "H6/takes/cover_%s.jpg" % cf["from"].replace("take", "take"), "why": (
        "by eye over the score: take 3 removes the door cleanly, keeps the pilasters and adds nothing (take 4 scores best only because a faint blue "
        "ghost of the door stays, which matches the wall's mottle; take 2 invents a tile joint across the patch; take 1 leaves the frame's outline)")},
    "file": cf,
    "on_wall": "the patch reads as plain wall; it is smoother and a little lighter than the wall's mottled glaze, so the arch's outline still shows faintly "
               "(on_wall_patch_vs_ring_dE76 9-14). A grain pass (the wall's own high-pass) in post or the host would hide it",
    "cost_usd": cost("cover"),
    "measures_how": "scripts/h6_post.py: each take aligned to the input by ECC (affine) outside the door; kept = dE76 outside the door (12 px clear); door gone = "
                    "|L inside the door - L of the ring round it| (16.2 before); patch vs ring dE76 and the edge gradient ratio after the colour map onto the wall",
    "label": "Reconstruction (restored infill: plain wall, labelled as restored)",
    "suggested_record": {"id": "h6_door_cover", "kind": "picture", "role": "cover", "name": "The church door's cover patch (plain wall, draft)",
                         "file": "hero/H6/door_cover.png", "home": "_wall", "review": "draft", "tier": "full",
                         "fits": {"wall": "lisbon_1755", "box": [523, 332, 545, 364]},
                         "format": {"w": cf["size_px"][0], "h": cf["size_px"][1], "px_per_lab_px": 2, "alpha": "feathered ~2 Lab px"},
                         "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-nano-banana-2.1", "version": "2.1", "inputs": ["media:wall_source_commons"],
                                  "takes": 4, "picked": int(cf["from"][4:]), "cost": {"usd": cost("cover")}, "when": "2026-11",
                                  "steps": ["ECC align", "colour map onto the wall", "cut to the door + 3 Lab px, feathered"]},
                         "evidence": {"kind": "reconstruction", "sure": "medium", "how": "restored infill: plain wall where the door is, labelled as restored"},
                         "inputRights": "prototype", "fallback": "look:the Hinged panel's code face"}}
R["files_run2"] = {"takes": "H6/takes/ (colour_take1-6.jpg, cover_take1-4.jpg)", "cover_patch": "H6/door_cover.png",
                   "contact": "H6/contact.png (colour back takes, the cover takes on the wall, the sound seams)", "inputs": "H6/inputs/ (+ h6_palace_mosaic.jpg)"}
R["ledger_run2"] = r2
R["cost_run2_usd"] = round(sum(r["cost_usd"] or 0 for r in r2), 4)
json.dump(R, open(os.path.join(OUT, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("ok", R["cost_run2_usd"])
