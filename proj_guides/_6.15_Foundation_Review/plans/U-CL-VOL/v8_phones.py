import sys, json
from playwright.sync_api import sync_playwright
page_path, outdir = sys.argv[1], sys.argv[2]
names = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
with sync_playwright() as p:
    b = p.chromium.launch()
    pg = b.new_page(viewport={"width": 1700, "height": 760}, device_scale_factor=2)
    pg.goto("file:///" + page_path + "?r=3")
    pg.wait_for_selector("body[data-ready='1']", timeout=20000)
    pg.wait_for_timeout(500)
    phones = pg.locator("#v8_final .phone")
    boxes = {}
    for i in range(phones.count()):
        phones.nth(i).screenshot(path=outdir + "/mock_" + names[i] + ".png")
        boxes[names[i]] = pg.evaluate("""(i) => { const ph = document.querySelectorAll('#v8_final .phone')[i]; const o = ph.getBoundingClientRect();
          return [...ph.querySelectorAll('.v')].map(v => { const r = v.getBoundingClientRect(); return [v.className, r.x - o.x, r.y - o.y, r.width, r.height]; }); }""", i)
    json.dump(boxes, open(outdir + "/mock_boxes.json", "w"), indent=0)
    b.close()
