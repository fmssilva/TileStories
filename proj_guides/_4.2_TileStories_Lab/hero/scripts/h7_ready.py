"""H7 READY: the picks, the alternatives and a suggested core/media.js record for each (hero/H7/READY.json)."""
import os, sys, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from h4_lib import HERO, LEDGER

H7 = os.path.join(HERO, "H7")
post = json.load(open(os.path.join(H7, "h7_post.json")))
SRC = {os.path.basename(f["file"]): f for f in json.load(open(os.path.join(H7, "sources", "SOURCES.json"), encoding="utf-8"))["files"]}
L = json.load(open(LEDGER, encoding="utf-8"))
rows = [r for r in L["rows"] if r.get("hero") == "H7 act3"]
run_usd = round(sum(r["cost_usd"] for r in rows), 4)
BOX_WU = [280, 273.125, 500, 396.875]          # Lab x 560-1000, y 546.25-793.75 in the wall's units (Lab px / 2)
LIB_STEPS = ["crop: a hand-picked 16:9 box in the source (frontal, the square's buildings in the region's middle band)",
             "palette lock: edge-keeping smooth, CLAHE, tones 65 % by lightness rank + 35 % stretch, four soft steps, each the wall's own colour at that rank",
             "glaze: the wall's white level over ~1 tile, +-4 %",
             "grout: H4's joints + H3's traced grid, one RGBA overlay (H7/palace_grout_overlay.png) on top"]
AI_STEPS = ["Nano Banana 2.1 at 1K (1376 x 768) on the palace crop", "resized to 1760 x 990",
            "chroma lock: a and b pulled 70 % onto the wall's cobalt axis", "grout overlay on top (H7/palace_grout_overlay.png)"]


def lib_rec(name, label_name):
    f = SRC[os.path.basename(post["act3"][name]["from"])]
    return {"id": "h7_act3_" + name, "kind": "picture", "role": "repaint", "name": label_name,
            "file": "hero/" + post["act3"][name]["file"], "home": "pois/ribeira_palace", "review": "draft", "tier": "full",
            "fits": {"wall": "lisbon_1755", "box": BOX_WU, "grout": True},
            "make": {"how": "stock", "tool": "Wikimedia Commons + code (scripts/h7_post.py)", "takes": 1, "picked": 1, "cost": {"usd": 0},
                     "when": "2026-11", "steps": LIB_STEPS, "crop_src_px": post["act3"][name]["crop_src_px"]},
            "evidence": {"kind": "reconstruction", "sure": "low", "how": f["note"] + "; recoloured by code: the historian checks it"},
            "inputRights": "prototype", "fallback": "look:the Repaint palette swap on the grid",
            "source": {"by": f["author"], "from": "Wikimedia Commons", "url": f["url"]},
            "licence": f["licence"], "credit": f["credit"], "label": "Reconstruction"}


def ai_rec(name, take, label_name, inputs, prompt_note):
    r = [x for x in rows if x["take"] == take][0]
    return {"id": "h7_act3_" + name, "kind": "picture", "role": "repaint", "name": label_name,
            "file": "hero/" + post["act3"][name]["file"], "home": "pois/ribeira_palace", "review": "draft", "tier": "full",
            "fits": {"wall": "lisbon_1755", "box": BOX_WU, "grout": True},
            "make": {"how": "generate", "tool": "Gemini API", "model": "gemini-nano-banana-2.1", "version": "2.1", "inputs": inputs,
                     "takes": 2, "picked": take, "cost": {"usd": r["cost_usd"]}, "when": "2026-11", "steps": AI_STEPS,
                     "raw": "hero/H7/takes/act3_ai_take%d.jpg" % take, "prompt": prompt_note},
            "evidence": {"kind": "reconstruction", "sure": "low", "how": "an AI draft of the rebuilt Pombaline square on the panel: the historian checks it"},
            "inputRights": "prototype", "fallback": "look:the Repaint palette swap on the grid",
            "source": {"by": "Generated for TileStories", "from": "Gemini API (Nano Banana 2.1)", "url": ""},
            "licence": "Google Gemini API terms (to be checked for commercial use)", "credit": "Image: Google Gemini (AI), draft",
            "label": "Reconstruction · AI"}


def act4_rec(name, label_name):
    f = SRC[os.path.basename(post["act4"][name]["from"])]
    return {"id": "h7_act4_" + name, "kind": "picture", "role": "keyframe", "name": label_name,
            "file": "hero/" + post["act4"][name]["file"], "home": "pois/ribeira_palace", "review": "draft", "tier": "full",
            "fits": {"wall": "lisbon_1755", "box": BOX_WU, "grout": False, "blend": "crossfade"},
            "make": {"how": "stock", "tool": "Wikimedia Commons + code (scripts/h7_post.py)", "takes": 1, "picked": 1, "cost": {"usd": 0},
                     "when": "2026-11", "steps": ["crop: 16:9, the arch and the arcades in the box",
                                                  "a gentle grade: saturation 0.88, a soft S-curve, the white point 25 % toward the wall's glaze"],
                     "crop_src_px": post["act4"][name]["crop_src_px"]},
            "evidence": {"kind": "photo", "sure": "high", "how": f["note"]},
            "inputRights": "prototype", "fallback": "",
            "source": {"by": f["author"], "from": "Wikimedia Commons", "url": f["url"]},
            "licence": f["licence"], "credit": f["credit"], "label": "Today · photo"}


PROMPT1 = ("the palace crop alone; the rebuilt Pombaline square from the river (arcaded wings, the arch, the statue, the quay), "
           "the tile grid kept, cobalt on tin-white (full text in scripts/h7_ai.py)")
PROMPT2 = "the palace crop + H7/sources/a3_vista_terreiro.jpg as the layout reference; the same prompt"
ready = {
    "asset": "H7 · the city through time at the palace's region (E3 acts 3 and 4): library sources fitted by code + 2 AI drafts of act 3",
    "status": "drafts for the developer's pick; no final made (the drafts-only rule, call 174 d)",
    "made": "2026-11-28",
    "region": {"box_lab_px": post["box_lab_px"], "box_wall_units": BOX_WU, "size_px": post["size_px"], "px_per_lab_px": 4,
               "from": "H6's palace crop (H6/inputs/h6_palace_mosaic.jpg; H3's palace layer band, Lab y 596-724, lies inside it)"},
    "act3": {
        "pick": {"file": "H7/act3_ai_take1.jpg",
                 "why": ("the most striking on the wall: the panel itself seems rebuilt. It keeps the region's tile grid, the crack and the "
                         "panel's brush, and paints the Pombaline square in their place (arcaded wings, the arch, the statue, the quay steps). "
                         "The joints line up by eye (the joint detector finds 13 % of the traced grid within 6 px, against 32 % on the wall "
                         "itself); palette dE 5.58 to the wall's palette (the wall's own 6.54)"),
                 "record": ai_rec("ai_take1", 1, "The rebuilt Pombaline square (an AI draft)", ["media:wall_photo"], PROMPT1)},
        "library_pick": {"file": "H7/act3_vista_terreiro.jpg",
                         "why": ("the best library view, and free: frontal from the river like the panel, the whole arcaded square, the arch "
                                 "and the domed towers of the first plan. Recoloured by code it reads as cobalt on white under the wall's "
                                 "grout, but flatter and greyer than the AI draft (its sky and water become mid-tones), and not the panel's brush"),
                         "record": lib_rec("vista_terreiro", "The rebuilt square, after an old painting (a reconstruction, draft)")},
        "alternatives": [
            {"file": "H7/act3_ai_take2.jpg",
             "why_not": "striking (the Vista's layout drawn as azulejo: domes, ships) but it draws its own finer tile grid, so the wall's grout doubles it (grid kept 3 %)",
             "record": ai_rec("ai_take2", 2, "The rebuilt square, after the Vista (an AI draft)", ["media:wall_photo", "media:h7_act3_vista_terreiro"], PROMPT2)},
            {"file": "H7/act3_illustration_1862.jpg",
             "why_not": "a rich engraving (the statue, the arcades, the river) but oblique and crowded with the 1862 ceremony",
             "record": lib_rec("illustration_1862", "The square in 1862, from L'Illustration (a reconstruction, draft)")},
            {"file": "H7/act3_festejos_1858.jpg",
             "why_not": "the east wing and the statue, but a small scan (635 px) and half sky",
             "record": lib_rec("festejos_1858", "The square in 1858 (a reconstruction, draft)")},
            {"file": "H7/act3_plan_1756.jpg",
             "why_not": "the Eugénio dos Santos and Carlos Mardel plan: the true 'the grid rises' story, but a map from above, not a view; better for How we know or an overlay than for the repaint",
             "record": lib_rec("plan_1756", "The 1756 rebuilding plan (Eugénio dos Santos, Carlos Mardel)")},
            {"file": "H7/act3_arrival_statue_1775.jpg",
             "why_not": "an eyewitness drawing of the new arcades in 1775, but a close view of one front with the statue's red cart, not the river front",
             "record": lib_rec("arrival_statue_1775", "The statue arrives, 1775 (a reconstruction, draft)")}]},
    "act4": {
        "pick": {"file": "H7/act4_today_halun_9656.jpg",
                 "why": ("the sharpest frontal view from the river (a 3840 px source): the arch, the statue and the arcaded wings fill the box "
                         "at about act 3's framing, so the crossfade reads as the same place 250 years on"),
                 "record": act4_rec("today_halun_9656", "Today's river front (a photo)")},
        "alternatives": [
            {"file": "H7/act4_today_halun_9660.jpg", "why_not": "the same view, with more water and a duller light",
             "record": act4_rec("today_halun_9660", "Today's river front (a photo, wider)")},
            {"file": "H7/act4_today_simoes_2010.jpg", "why_not": "warm evening light, but the square sits low, the arch is hidden and the hill's houses dominate",
             "record": act4_rec("today_simoes_2010", "Today's river front, evening (a photo)")}]},
    "grout_overlay": {"file": "H7/palace_grout_overlay.png", "box_lab_px": post["box_lab_px"],
                      "draw": "on top of the act-3 picture, never moved (already baked into the act3_*.jpg files; the overlay is for a host that draws a repaint raw)"},
    "sources": "H7/sources/SOURCES.json (8 files: 5 for act 3, 3 for act 4; URL, title, author, date, licence, credit)",
    "contact": "H7/contact.png (the wall with the box outlined; each act-3 candidate on the wall; each act-4 candidate on the wall; the picks marked, with why)",
    "measures": "H7/h7_post.json (the crops, the palette dE to the wall's 10-colour palette, the AI takes' grid kept)",
    "scripts": ["scripts/h7_ai.py (the 2 paid takes, a ledger row before each call)", "scripts/h7_post.py (fit, grout, grade, contact)", "scripts/h7_ready.py"],
    "ledger": {"rows": [r["n"] for r in rows], "run": "3", "run_usd": run_usd, "run_cap_usd": 0.5, "all_usd": L["total_usd"], "cap_usd": L["cap_usd"]},
    "notes": ["Commons served thumbnails only (1920 px; 3840 px for the 2025 photos); full-size originals answered HTTP 429 to the script. Enough for drafts at 1760 x 990.",
              "The Vista is dated '18th century' on Commons, but it shows a steamship: likely mid-19th century. It shows the first plan's domed corner towers, which were not built so.",
              "Searched on Wikimedia Commons only (its Rijksmuseum Lisbon prints are pre-1755); the Biblioteca Nacional Digital, the British Library and the Met were not searched, since Commons covered both acts."],
}
json.dump(ready, open(os.path.join(H7, "READY.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
print("ok", run_usd, L["total_usd"])
