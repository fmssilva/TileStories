"""crops/unity/<safe-id>_<look>.png from Unity page captures.
Input  OUT/unity/<page>_<look>.png  (look = pl|pd|yl|yd)  +  OUT/unity/<page>_<look>.json = [{"type","classes","name","x","y","w","h"}] in image px.
An entry matches every ontology code element whose id is type:<type> or uss:<one of the classes>; the first instance per page is cropped
(pad 8 px, clamped to the image).  The file name has no page, so when several pages show the same element the first page (sorted by
name) wins; index.json lists every page that shows it.  Output: crops/unity/<safe-id>_<look>.png + crops/unity/index.json
  {"<id>": {"<look>": {"page", "box":[x,y,w,h], "file", "pages":[...]}}}
Usage: python crop_unity.py [--in DIR] [--out DIR]   (defaults: OUT/unity, OUT/crops/unity)"""
import glob, json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image
from kitlib import *

PAD = 8
def main():
    a = sys.argv[1:]
    src = a[a.index("--in") + 1] if "--in" in a else os.path.join(OUT, "unity")
    dst = a[a.index("--out") + 1] if "--out" in a else os.path.join(OUT, "crops", "unity")
    code = load().get("code")
    if not code: sys.exit("run ontology_code.py first")
    ids = {e["id"] for e in code["elements"]}
    os.makedirs(dst, exist_ok=True)
    index = {}; skipped = []
    for js in sorted(glob.glob(os.path.join(src, "*.json"))):
        base = os.path.basename(js)[:-5]; page, _, look = base.rpartition("_")
        png = os.path.join(src, base + ".png")
        if look not in LOOKS or not os.path.exists(png): skipped.append(base); continue
        img = Image.open(png).convert("RGB"); seen = set()
        for en in json.load(open(js, encoding="utf-8")):
            cand = ([f"type:{en['type']}"] if en.get("type") else []) + [f"uss:{c}" for c in (en.get("classes") or "").split()]
            x0 = max(0, int(en["x"]) - PAD); y0 = max(0, int(en["y"]) - PAD)
            x1 = min(img.width, int(en["x"] + en["w"]) + PAD); y1 = min(img.height, int(en["y"] + en["h"]) + PAD)
            if x1 - x0 < 2 or y1 - y0 < 2: continue
            for cid in cand:
                if cid not in ids or cid in seen: continue
                seen.add(cid)
                slot = index.setdefault(cid, {}).setdefault(look, {"pages": []})
                slot["pages"].append(page)
                if "file" in slot: continue
                fn = f"{safe_id(cid)}_{look}.png"
                img.crop((x0, y0, x1, y1)).save(os.path.join(dst, fn))
                slot.update({"page": page, "box": [x0, y0, x1 - x0, y1 - y0], "file": fn})
    json.dump(index, open(os.path.join(dst, "index.json"), "w", encoding="utf-8"), indent=1, sort_keys=True)
    ncrops = sum(1 for v in index.values() for s in v.values() if "file" in s)
    print(f"unity crops: {ncrops} for {len(index)} ontology ids; skipped inputs: {skipped}")
if __name__ == "__main__": main()
