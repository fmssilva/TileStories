# shared by ontology_mock.py and crop_mock.py: load the two mockups from disk and list their named, painted parts per frame and look.
# The mocks render every look as its own .phone (data-look = pl|pd|yl|yd), so "switching look" = reading the phone of that look; the k-th
# phone of a look is the same screen in the other looks (same as v12_render.py / v11_render.py).
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitlib import *

V12 = "file:///" + os.path.join(MOCKS, "v12", "v12_mock.html").replace("\\", "/") + "?final=1"
V11 = "file:///" + os.path.join(MOCKS, "v11", "v11_mock.html").replace("\\", "/")
# (source, sheet element id, frame name, screens per phone index)
FRAMES = [("v12", "v12_final_item", "item", ["item", "item"]), ("v12", "v12_final_alerts", "alerts", ["home"]),
          ("v12", "v12_final_controls", "controls", ["settings"]), ("v12", "v12_final_cards", "cards", ["choose", "downloads"]),
          ("v12", "v12_final_bars", "bars", ["card-bar", "home-bar", "sub-row"]), ("v12", "v12_final_ontap", "ontap", ["world"]),
          ("v12", "v12_final_media", "media", ["filters-level1", "filters-level2"]), ("v12", "v12_final_parts", "parts", ["parts"]),
          ("v11", "v11_card", "card", ["card"]), ("v11", "v11_chat", "chat", ["chat"]), ("v11", "v11_cta", "cta", ["cta"])]
URL = {"v12": V12, "v11": V11}
FREEZE = "*,*::before,*::after{animation-play-state:paused!important;animation-delay:0s!important;transition:none!important}"

# the JS: every named + painted element of the phones of one look in one sheet, in document order.
# key = data-m value if present (explicit part name, kept even when unpainted), else the sorted class tokens minus layout/state utility
# tokens (abs flex col c3 tk play paper navy tall still l<look>), else "v" for a bare .v; elements with no key, no own paint (background,
# border, shadow, direct text, svg/img) or smaller than 4 css px visible are skipped.  rect = visible part (clipped by overflow ancestors).
JS = r"""
([sheet, look]) => {
  const DROP = new Set(['abs','flex','col','c3','tk','play','paper','navy','tall','still','phone','lpl','lpd','lyl','lyd']);
  const alpha = c => { const m = c.match(/rgba?\(([^)]*)\)/); if (!m) return c === 'transparent' ? 0 : 1; const p = m[1].split(/[ ,\/]+/).filter(Boolean); return p.length > 3 ? parseFloat(p[3]) : 1; };
  const sc = window.scrollX, sy = window.scrollY, out = [];
  const phones = [...document.querySelectorAll('#' + sheet + ' .phone')].filter(p => p.dataset.look === look);
  phones.forEach((ph, k) => {
    const cnt = {};
    for (const e of ph.querySelectorAll('*')) {
      if (e.ownerSVGElement) continue;
      const dm = e.getAttribute('data-m');
      const toks = [...e.classList].filter(c => !DROP.has(c) && c !== 'v');
      let key = null, kind = null;
      if (dm) { key = dm; kind = 'data-m'; }
      else if (toks.length) { key = toks.sort().join('.'); kind = 'class'; }
      else if (e.classList.contains('v')) { key = 'v'; kind = 'class'; }
      if (!key) continue;
      const cs = getComputedStyle(e);
      if (cs.display === 'none' || cs.visibility === 'hidden') continue;
      const own = [...e.childNodes].some(n => n.nodeType === 3 && n.textContent.trim());
      const bw = ['Top','Right','Bottom','Left'].some(s => parseFloat(cs['border' + s + 'Width']) > 0 && cs['border' + s + 'Style'] !== 'none' && alpha(cs['border' + s + 'Color']) > 0);
      const painted = alpha(cs.backgroundColor) > 0 || cs.backgroundImage !== 'none' || bw || cs.boxShadow !== 'none' || own || e.matches('svg,img,canvas');
      if (!painted && !dm) continue;
      let r = e.getBoundingClientRect(), L = r.left, T = r.top, R = r.right, B = r.bottom;
      let vl = -1e9, vt = -1e9, vr = 1e9, vb = 1e9;      // the view: intersection of the phone and every clipping ancestor
      for (let a = e.parentElement; a; a = a.parentElement) {
        const o = getComputedStyle(a);
        if (a === ph || o.overflow !== 'visible' || o.overflowX !== 'visible' || o.overflowY !== 'visible') {
          const q = a.getBoundingClientRect(); vl = Math.max(vl, q.left); vt = Math.max(vt, q.top); vr = Math.min(vr, q.right); vb = Math.min(vb, q.bottom);
        }
        if (a === ph) break;
      }
      L = Math.max(L, vl); T = Math.max(T, vt); R = Math.min(R, vr); B = Math.min(B, vb);
      if (R - L < 4 || B - T < 4) continue;
      const pr = ph.getBoundingClientRect();
      const n = cnt[key] = (cnt[key] === undefined ? 0 : cnt[key] + 1);
      let par = null;
      for (let a = e.parentElement; a && a !== ph; a = a.parentElement) {
        const d2 = a.getAttribute('data-m'), t2 = [...a.classList].filter(c => !DROP.has(c) && c !== 'v');
        if (d2) { par = d2; break; }
        if (t2.length) { par = t2.sort().join('.'); break; }
        if (a.classList.contains('v')) { par = 'v'; break; }
      }
      out.push({key, kind, sig: toks.join('.'), phone: k, n, parent: par, tag: e.tagName.toLowerCase(),
        text: (e.textContent || '').trim().replace(/\s+/g, ' ').slice(0, 40),
        x: L + sx(), y: T + sy, w: R - L, h: B - T, rx: L - pr.left, ry: T - pr.top,
        vx: Math.max(vl, pr.left) + sx(), vy: Math.max(vt, pr.top) + sy, vw: Math.min(vr, pr.right) - Math.max(vl, pr.left), vh: Math.min(vb, pr.bottom) - Math.max(vt, pr.top)});
    }
    function sx() { return sc; }
  });
  return out;
}
"""


def open_page(pw_browser, source):
    pg = pw_browser.new_page(viewport={"width": 2000, "height": 1100}, device_scale_factor=2)
    pg.goto(URL[source]); pg.wait_for_timeout(1800)
    pg.add_style_tag(content=FREEZE); pg.wait_for_timeout(300)
    return pg

def slug(key):
    import re
    return re.sub(r"[^A-Za-z0-9.+-]+", "_", key).strip("_")

def mock_id(source, frame, key):
    return f"mock:{source}/{frame}/{slug(key)}"
