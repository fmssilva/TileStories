"""phones/mock_<frame>_<k>_<look>.png (2x) + .json: every final mock phone in 4 looks, with every painted element's rect in the
phone's own css px (rx, ry, w, h) and its key / text. The input for mock_map.tsv (hand-written) and crop_map.py."""
import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from playwright.sync_api import sync_playwright
from kitlib import *
from mocklib import *

ALLJS = JS.replace("if (!painted && !dm) continue;", "if (!painted && !dm && !toks.length) continue;")
PHONE = r"""([sheet, look]) => [...document.querySelectorAll('#' + sheet + ' .phone')].filter(p => p.dataset.look === look)
  .map(p => { const r = p.getBoundingClientRect(); return {x: r.left + window.scrollX, y: r.top + window.scrollY, w: r.width, h: r.height}; })"""
def main():
    dest = os.path.join(OUT, "phones")
    with sync_playwright() as p:
        b = p.chromium.launch(); pages = {}
        for source, sheet, frame, screens in FRAMES:
            pg = pages.get(source) or open_page(b, source); pages[source] = pg
            for lk in LOOKS:
                phones = pg.evaluate(PHONE, [sheet, lk]); els = pg.evaluate(ALLJS, [sheet, lk])
                for k, ph in enumerate(phones):
                    pg.evaluate("y => window.scrollTo(0, y)", max(0, ph["y"] - 20))
                    sx, sy = pg.evaluate("[window.scrollX, window.scrollY]")
                    pg.set_viewport_size({"width": 2000, "height": int(ph["h"] + 60)})
                    pg.evaluate("y => window.scrollTo(0, y)", max(0, ph["y"] - 20))
                    sx, sy = pg.evaluate("[window.scrollX, window.scrollY]")
                    fn = f"mock_{frame}_{k}_{lk}"
                    pg.screenshot(path=os.path.join(dest, fn + ".png"), clip={"x": ph["x"] - sx, "y": ph["y"] - sy, "width": ph["w"], "height": ph["h"]})
                    mine = [{kk: e[kk] for kk in ("key", "kind", "parent", "tag", "text", "rx", "ry", "w", "h", "n")} for e in els if e["phone"] == k]
                    json.dump({"phone": ph, "screen": screens[k] if k < len(screens) else "", "elements": mine}, open(os.path.join(dest, fn + ".json"), "w"), indent=0)
                    print(fn, len(mine), int(ph["w"]), int(ph["h"]))
        b.close()
if __name__ == "__main__": main()
