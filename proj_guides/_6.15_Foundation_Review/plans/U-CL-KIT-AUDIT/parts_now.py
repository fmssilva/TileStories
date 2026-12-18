"""parts_now/<part>.png: one base part per sheet. For each map row (the SAME instance on both sides, mock_map.tsv / crops/map):
a mockup crop row on top, the Unity crop row underneath, 4 looks (pl pd yl yd). ZOOM parts are scaled x4 (the hand line).
Usage: python parts_now.py [part ...]  (run crop_map.py first, on a fresh unity_after print)."""
import csv, os, sys, time
from PIL import Image, ImageDraw
OUT = os.path.dirname(os.path.abspath(__file__))
LOOKS = ("pl", "pd", "yl", "yd"); NAMES = ("Premium light", "Premium dark", "Playful light", "Playful dark")
PARTS = {
    "icon_disc": [("rest", "item0-011"), ("chosen", "item0-013"), ("CTA", "item0-024"), ("CTA + chosen", "cta0-011")],
    "buttons": [("text button (glass)", "alerts0-008"), ("main button", "controls0-032"), ("main button", "cards0-041")],
    "chip": [("rest", "card0-026"), ("chosen", "card0-024"), ("nested", "chat0-039")],
    "segmented": [("in the well", "controls0-008"), ("4 items", "cards0-024"), ("view", "media0-011")],
    "switch": [("on", "controls0-014"), ("off", "controls0-019")],
    "slider": [("track + fill", "controls0-024"), ("knob", "controls0-026")],
    "panel_face": [("item panel", "item0-009"), ("settings panel", "controls0-006"), ("media page", "media0-008")],
    "nested_plate": [("settings sub-plate", "controls0-021"), ("media filter plate", "media0-010"), ("choice option", "cards0-007")],
    "sunk_well": [("command row 1", "item0-010"), ("period track", "media0-035"), ("sub-row periods", "bars2-015")],
    "bar_capsule": [("top bar", "item0-000"), ("nav bar body", "media0-051"), ("home bar", "bars1-013"), ("card bar (CTA)", "cta0-003")],
    "period_key": [("era key", "media0-036"), ("era key", "media0-037"), ("era key", "media1-039")],
    "azu_avatar": [("item bar", "item0-035"), ("Guide me", "cards0-031"), ("CTA disc", "cta0-000"), ("guide panel", "card0-012")],
    "hand_line_zoom": [("disc x4", "item0-020"), ("bar x4", "controls0-008"), ("plate x4", "controls0-021")],
    "glints": [("disc", "item0-020"), ("sub-row", "bars2-000"), ("text button", "alerts0-008")],
    "cta_glow": [("CTA button", "cta0-002"), ("CTA disc", "cta0-004"), ("CTA disc (item)", "item0-024")],
}
ZOOM = {"hand_line_zoom": 4}
rows = {r["row"]: r for r in csv.DictReader(open(os.path.join(OUT, "mock_map.tsv"), encoding="utf-8"), delimiter="\t")}

def crop(rid, lk, sfx):
    p = os.path.join(OUT, "crops", "map", f"{rid}_{lk}_{sfx}.png")
    return Image.open(p).convert("RGB") if os.path.exists(p) else None

def sheet(part):
    z = ZOOM.get(part, 1)
    cells = []
    for label, rid in PARTS[part]:
        for sfx in ("m", "u"):
            ims = [crop(rid, lk, sfx) for lk in LOOKS]
            if z > 1:
                ims = [im.crop((0, 0, max(1, im.width // 2), im.height)) if im and part == "hand_line_zoom" and rid != "item0-020" else im for im in ims]
                ims = [im.resize((im.width * z // 2, im.height * z // 2), Image.LANCZOS) if im else None for im in ims]
            cells.append((f"{label} · {rid} · {'MOCKUP' if sfx == 'm' else 'UNITY (now)'}", ims))
    cw = max([im.width for _, ims in cells for im in ims if im] + [120]); cw = min(cw, 700)
    rh = [max([min(im.height, int(im.height * cw / im.width)) for im in ims if im] + [40]) for _, ims in cells]
    W = 4 * (cw + 10) + 10; H = 30 + sum(h + 26 for h in rh) + 20 * (len(cells) // 2)
    sh = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(sh)
    d.text((10, 8), f"{part} · mockup over Unity, same instance · " + " | ".join(NAMES) + " · " + time.strftime("%H:%M"), fill="black")
    y = 30
    for i, ((title, ims), h) in enumerate(zip(cells, rh)):
        if i and i % 2 == 0: y += 20
        d.text((10, y), title, fill="black" if "MOCKUP" in title else (0, 0, 160)); y += 16
        for j, im in enumerate(ims):
            x = 10 + j * (cw + 10)
            if im is None: d.rectangle((x, y, x + cw - 1, y + h - 1), outline="red"); d.text((x + 6, y + 6), "no crop", fill="red"); continue
            if im.width > cw: im = im.resize((cw, int(im.height * cw / im.width)))
            sh.paste(im, (x, y))
        y += h + 10
    os.makedirs(os.path.join(OUT, "parts_now"), exist_ok=True)
    p = os.path.join(OUT, "parts_now", part + ".png"); sh.save(p); return os.path.relpath(p, OUT)

for part in sys.argv[1:] or PARTS:
    print(sheet(part))
