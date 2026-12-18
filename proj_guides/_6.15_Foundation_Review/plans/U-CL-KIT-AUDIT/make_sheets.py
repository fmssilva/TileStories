"""crops/sheets/<safe-id>.png (+ _mock.png, _unity.png, the two rows alone): one image per element, "mock row x4 | unity row x4" (pl pd yl yd), missing crop = grey box
"no mockup" / "not in Unity".
  code element id  : mock row = crop of the first mock element whose maps_to is this id (or, if none, one of its sub-elements; the largest box first, then id order);
                     unity row = crops/unity/<safe-id>_<look>.png (page:<Name> ids use the whole capture unity/<Name>_<look>.png)
  mock element id  : mock row = its own crops; unity row = the crops of its maps_to id when it has one, else "not in Unity"
  type sub-elements (enum/const/variant/part) have no crops of their own: sheet_for() says to use the parent's sheet.
Usage: python make_sheets.py <id> [<id> ...] | --all"""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image, ImageDraw, ImageFont
from kitlib import *

CW, CH = 300, 230; LBL = 26; HEAD = 34; GAP = 8; LEFT = 64
def font(sz):
    for f in ("arial.ttf", "DejaVuSans.ttf", "segoeui.ttf"):
        try: return ImageFont.truetype(f, sz)
        except OSError: pass
    return ImageFont.load_default()
F, FS = font(15), font(12)

def index():
    d = load(); code = {e["id"]: e for e in d.get("code", {}).get("elements", [])}
    mock = {e["id"]: e for e in d.get("mock", {}).get("elements", [])}
    maps = {}
    for e in sorted(mock.values(), key=lambda e: (-e["bbox"][2] * e["bbox"][3], e["id"])):
        if e["maps_to"]: maps.setdefault(e["maps_to"], []).append(e["id"])
    return code, mock, maps

def sheet_for(eid, code):
    """the id whose sheet a section of eid should link"""
    e = code.get(eid)
    return e["parent"] if e and e["kind"] == "type-sub" else eid

def needs_sheet(eid, code, mock):
    return (eid in mock) or (eid in code and code[eid]["kind"] != "type-sub")

def crop_path(kind, eid, look):
    return os.path.join(OUT, "crops", kind, f"{safe_id(eid)}_{look}.png")

def cell(draw, im, path, x, y, empty):
    if path and os.path.exists(path):
        src = Image.open(path).convert("RGB"); s = min(CW / src.width, CH / src.height, 2.0)
        src = src.resize((max(1, int(src.width * s)), max(1, int(src.height * s))), Image.LANCZOS)
        im.paste(src, (x + (CW - src.width) // 2, y + (CH - src.height) // 2))
    else:
        draw.rectangle([x, y, x + CW - 1, y + CH - 1], fill=(205, 205, 205), outline=(160, 160, 160))
        w = draw.textlength(empty, font=F); draw.text((x + (CW - w) / 2, y + CH / 2 - 8), empty, fill=(90, 90, 90), font=F)

def row_image(kind, src):
    im = Image.new("RGB", (4 * CW + 5 * GAP, LBL + CH + GAP), (245, 243, 238)); d = ImageDraw.Draw(im)
    for i, lk in enumerate(LOOKS):
        x = GAP + i * (CW + GAP)
        d.text((x, 4), LOOK_NAMES[lk], fill=(70, 70, 70), font=FS)
        path = crop_path(kind, src, lk) if src else None
        if kind == "unity" and src and src.startswith("page:"):
            path = os.path.join(OUT, "unity", f"{src[5:]}_{lk}.png")
        cell(d, im, path, x, LBL, "no mockup" if kind == "mock" else "not in Unity")
    return im

def make(eid, code, mock, maps):
    """writes <safe>.png (both rows), <safe>_mock.png and <safe>_unity.png (one row each: the two links of a section)"""
    if eid in mock:
        m = mock[eid]; mock_ids = [eid]; ucode = m["maps_to"]
    else:
        mock_ids = list(maps.get(eid, []))
        if not mock_ids:                                  # fall back to the mocks mapped to a sub-element of this one
            for c in code.values():
                if c["parent"] == eid: mock_ids += maps.get(c["id"], [])
        if not mock_ids and eid.startswith("type:"):      # a type -> the BEM block its Block constant names
            b = code.get(eid + "/const:Block")
            if b: mock_ids = maps.get("uss:" + b.get("value", "").strip('"'), [])
        ucode = eid
    mock_id = mock_ids[0] if mock_ids else None
    rows = [row_image("mock", mock_id), row_image("unity", ucode)]
    out = os.path.join(OUT, "crops", "sheets"); os.makedirs(out, exist_ok=True)
    base = os.path.join(out, safe_id(eid))
    rows[0].save(base + "_mock.png"); rows[1].save(base + "_unity.png")
    W = LEFT + rows[0].width; H = HEAD + sum(r.height for r in rows)
    im = Image.new("RGB", (W, H), (245, 243, 238)); d = ImageDraw.Draw(im)
    d.text((GAP, 6), eid + (f"   [mock: {mock_id}" + (f" +{len(mock_ids) - 1}" if len(mock_ids) > 1 else "") + "]" if mock_id and eid not in mock else ""), fill=(20, 20, 20), font=F)
    for r, (name, row) in enumerate((("mock", rows[0]), ("unity", rows[1]))):
        y0 = HEAD + r * rows[0].height
        d.text((GAP, y0 + LBL + CH // 2 - 8), name, fill=(20, 20, 20), font=F); im.paste(row, (LEFT, y0))
    im.save(base + ".png"); return base + ".png"

def main():
    code, mock, maps = index(); a = sys.argv[1:]
    if not a: sys.exit(__doc__)
    ids = [i for i in list(code) + list(mock) if needs_sheet(i, code, mock)] if a == ["--all"] else a
    for i in ids:
        if i not in code and i not in mock: print("unknown id", i); continue
        make(i, code, mock, maps)
    print("sheets:", len(ids))
if __name__ == "__main__": main()
