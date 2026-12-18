"""crops/mock/<safe-id>_<look>.png (+ _i2, _i3 for the 2nd and 3rd instance of the same part in the frame): every mock element of
ontology.json part "mock", in each of the 4 looks, padded 8 css px (clamped to the phone / clipping ancestor), 2x.
Usage: python crop_mock.py [frame ...]   (default: all frames; frames are v12/item ... v11/cta)"""
import collections, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from playwright.sync_api import sync_playwright
from kitlib import *
from mocklib import *

PAD = 8; CAP = 3
def main():
    mock = load().get("mock")
    if not mock: sys.exit("run ontology_mock.py first")
    only = set(sys.argv[1:])
    dest = os.path.join(OUT, "crops", "mock"); os.makedirs(dest, exist_ok=True)
    byframe = collections.defaultdict(list)
    for e in mock["elements"]: byframe[(e["source"], e["frame"])].append(e)
    made = 0; missing = collections.Counter(); fails = []
    with sync_playwright() as p:
        b = p.chromium.launch(); pages = {}
        for source, sheet, frame, _ in FRAMES:
            name = f"{source}/{frame}"
            if only and name not in only: continue
            try:
                pg = pages.get(source) or open_page(b, source); pages[source] = pg
                per = {lk: pg.evaluate(JS, [sheet, lk]) for lk in LOOKS}
            except Exception as ex:
                fails.append((name, repr(ex)[:120])); continue
            work = []
            for e in byframe[(source, frame)]:
                for lk in LOOKS:
                    inst = [r for r in per[lk] if r["key"] == e["key"]][:CAP]
                    if not inst: missing[lk] += 1
                    for i, r in enumerate(inst): work.append((r["y"], e["id"], lk, i, r))
            work.sort(key=lambda w: (w[0], w[1], w[2], w[3]))
            for _, eid, lk, i, r in work:
                x0 = max(r["x"] - PAD, r["vx"]); y0 = max(r["y"] - PAD, r["vy"])
                x1 = min(r["x"] + r["w"] + PAD, r["vx"] + r["vw"]); y1 = min(r["y"] + r["h"] + PAD, r["vy"] + r["vh"])
                if x1 - x0 < 4 or y1 - y0 < 4: continue
                top = max(0, y0 - 40); pg.evaluate("y => window.scrollTo(0, y)", top)
                sx, sy = pg.evaluate("[window.scrollX, window.scrollY]")
                fn = f"{safe_id(eid)}_{lk}" + ("" if i == 0 else f"_i{i + 1}") + ".png"
                try:
                    pg.screenshot(path=os.path.join(dest, fn), clip={"x": x0 - sx, "y": y0 - sy, "width": x1 - x0, "height": y1 - y0})
                    made += 1
                except Exception as ex:
                    fails.append((fn, repr(ex)[:100]))
            print(name, "done", len(work), "crops")
        b.close()
    print("crops written:", made, "| element x look with no instance:", dict(missing), "| failed:", fails)
if __name__ == "__main__": main()
