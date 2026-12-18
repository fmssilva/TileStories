# U-CL V12: renders the decided V12d mock (design_review/at1/v12/v12_mock.html?final=1, tokens v12_tokens.js) at 2x, every phone of
# every final sheet (by its look), + the boxes of its parts (.v and [data-m]) -> mock/<sheet>_<i>_<look>.png + mock/mock_boxes.json
import json, os, sys
from playwright.sync_api import sync_playwright
S = os.path.dirname(os.path.abspath(__file__))
PAGE = os.path.normpath(os.path.join(S, "..", "..", "..", "_4.2_TileStories_Lab", "design_review", "at1", "v12", "v12_mock.html")).replace("\\", "/")
OUT = os.path.join(S, "mock")
SHEETS = ["item", "alerts", "controls", "cards", "bars", "ontap", "media", "parts"]
only = sys.argv[1:] or SHEETS
boxes = {}
os.makedirs(OUT, exist_ok=True)
with sync_playwright() as p:
    b = p.chromium.launch()
    pg = b.new_page(viewport={"width": 1700, "height": 4000}, device_scale_factor=2)
    for s in only:
        pg.goto("file:///" + PAGE + f"?final=1&s=v12_final_{s}")
        pg.wait_for_timeout(1500)
        n = pg.evaluate(f"() => document.querySelectorAll('#v12_final_{s} > .row .phone').length")
        seen = {}
        for i in range(n):
            look = pg.evaluate(f"i => document.querySelectorAll('#v12_final_{s} > .row .phone')[i].dataset.look", i)
            k = seen.get(look, 0); seen[look] = k + 1
            name = f"{s}_{k}_{look}"
            ph = pg.locator(f"#v12_final_{s} > .row .phone").nth(i)
            ph.screenshot(path=os.path.join(OUT, name + ".png"))
            boxes[name] = pg.evaluate("""i => { const ph = document.querySelectorAll('#v12_final_""" + s + """ > .row .phone')[i]; const o = ph.getBoundingClientRect();
              return {w: o.width, h: o.height, parts: [...ph.querySelectorAll('.v,[data-m]')].map(v => { const r = v.getBoundingClientRect();
                return [v.getAttribute('data-m') || v.className, +(r.x - o.x).toFixed(1), +(r.y - o.y).toFixed(1), +r.width.toFixed(1), +r.height.toFixed(1)]; })}; }""", i)
        print(s, n)
    b.close()
old = json.load(open(os.path.join(OUT, "mock_boxes.json"))) if os.path.exists(os.path.join(OUT, "mock_boxes.json")) else {}
old.update(boxes)
json.dump(old, open(os.path.join(OUT, "mock_boxes.json"), "w"), indent=0)
print("ok", len(boxes))
