# U-CL V12: the decided V12d mock's computed look per part (class, box, background, box-shadow, radius, border, colour, font) of every phone
# of a final sheet -> mock/styles_<sheet>.txt (what Unity builds from; the mock is never edited)
import os, sys
from playwright.sync_api import sync_playwright
S = os.path.dirname(os.path.abspath(__file__))
PAGE = os.path.normpath(os.path.join(S, "..", "..", "..", "_4.2_TileStories_Lab", "design_review", "at1", "v12", "v12_mock.html")).replace("\\", "/")
OUT = os.path.join(S, "mock")
JS = """(sid) => { const out = []; const phones = document.querySelectorAll('#' + sid + ' > .row .phone');
 phones.forEach((ph, i) => { const o = ph.getBoundingClientRect(); out.push('== phone ' + i + ' ' + ph.dataset.look + ' ' + ph.className);
  ph.querySelectorAll('*').forEach(e => { const c = getComputedStyle(e); const r = e.getBoundingClientRect();
   const bg = c.backgroundColor, sh = c.boxShadow, bi = c.backgroundImage;
   if ((bg === 'rgba(0, 0, 0, 0)' || bg === 'transparent') && sh === 'none' && bi === 'none' && !e.dataset.m && e.tagName !== 'svg') return;
   if (r.width < 1) return;
   let d = 0, p = e; while (p && p !== ph) { d++; p = p.parentElement; }
   out.push(' '.repeat(d) + (e.dataset.m ? '[' + e.dataset.m + '] ' : '') + e.tagName.toLowerCase() + '.' + (typeof e.className === 'string' ? e.className.trim().replace(/\\s+/g, '.') : '') +
     ' @' + (r.x - o.x).toFixed(1) + ',' + (r.y - o.y).toFixed(1) + ' ' + r.width.toFixed(1) + 'x' + r.height.toFixed(1) +
     ' bg=' + bg + (bi !== 'none' ? ' img=' + bi.slice(0, 160) : '') + (sh !== 'none' ? ' sh=' + sh : '') + ' r=' + c.borderRadius +
     (c.borderTopWidth !== '0px' ? ' bd=' + c.borderTopWidth + ' ' + c.borderTopColor : '') + ' op=' + c.opacity +
     ((e.childNodes.length && [...e.childNodes].some(n => n.nodeType === 3 && n.textContent.trim())) ? ' txt="' + e.textContent.trim().slice(0, 40) + '" ' + c.fontSize + ' ' + c.fontWeight + ' ' + c.fontFamily.split(',')[0] + ' col=' + c.color + ' ls=' + c.letterSpacing + ' lh=' + c.lineHeight : '')); }); });
 return out.join('\\n'); }"""
with sync_playwright() as p:
    b = p.chromium.launch()
    pg = b.new_page(viewport={"width": 1700, "height": 1200})
    for s in (sys.argv[1:] or ["item", "alerts", "controls", "cards", "bars", "ontap", "media", "parts"]):
        pg.goto("file:///" + PAGE + f"?final=1&s=v12_final_{s}")
        pg.wait_for_timeout(1200)
        open(os.path.join(OUT, f"styles_{s}.txt"), "w", encoding="utf-8").write(pg.evaluate(JS, f"v12_final_{s}"))
        print(s)
    b.close()
