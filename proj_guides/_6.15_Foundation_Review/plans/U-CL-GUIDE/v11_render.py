# U-CL GUIDE: renders the decided V11 mock (design_review/at1/v11/v11_mock.html) at 2x, one phone per frame x look, + the boxes of its parts
import json, os, sys
from playwright.sync_api import sync_playwright
S = os.path.dirname(os.path.abspath(__file__))
PAGE = os.path.normpath(os.path.join(S, "..", "..", "..", "_4.2_TileStories_Lab", "design_review", "at1", "v11", "v11_mock.html")).replace("\\", "/")
OUT = os.path.join(S, "mock")
LOOKS = {"pl": "premium_light", "pd": "premium_dark", "yl": "playful_light", "yd": "playful_dark"}
FRAMES = [("card", 3), ("chat", 3), ("cta", 3)] + [("card", t) for t in (0, 6, 12, 18)]
boxes = {}
with sync_playwright() as p:
    b = p.chromium.launch()
    pg = b.new_page(viewport={"width": 420, "height": 900}, device_scale_factor=2)
    for kind, t in FRAMES:
        for k, look in LOOKS.items():
            pg.goto("file:///" + PAGE + f"?one={kind}:{k}:{t}")
            pg.wait_for_selector("body[data-ready='1']", timeout=20000)
            pg.wait_for_timeout(400)
            ph = pg.locator("#one .phone")
            name = f"{kind}_{look}" + ("" if (kind, t) in (("card", 3), ("chat", 3), ("cta", 3)) else f"_t{t}")
            ph.screenshot(path=os.path.join(OUT, name + ".png"))
            boxes[name] = pg.evaluate("""() => { const ph = document.querySelector('#one .phone'); const o = ph.getBoundingClientRect();
              return [...ph.querySelectorAll('.v,[data-m]')].map(v => { const r = v.getBoundingClientRect();
                return [v.getAttribute('data-m') || v.className, +(r.x - o.x).toFixed(1), +(r.y - o.y).toFixed(1), +r.width.toFixed(1), +r.height.toFixed(1)]; }); }""")
    b.close()
json.dump(boxes, open(os.path.join(OUT, "mock_boxes.json"), "w"), indent=0)
print("ok", len(boxes))
