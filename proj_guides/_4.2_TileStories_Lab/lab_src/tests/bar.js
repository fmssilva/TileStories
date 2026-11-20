// tests/bar.js: the one helper every test uses to drive the Editor's scope bar (#pbar, editor/kit.js's scopeBar) by real clicks, so a
// change of the bar changes this file only. The bar's tabs are the five dimensions (style, mode, lang, audience, length: core/scope.js's
// order, P.profile's fields), each listing only its options (no "All"; a follow pick such as Phone or Auto is not on the bar: it is the
// phone's Settings' own), then the preview-only text and motion, and the row "A pick in the phone's Settings" (settings|move, preview).
//   const { bar, barSel, barGroup, barPressed, barDefaults, barLine, barBack } = require('./bar');
//   await bar(p, 'style', 'playful')      a real click on that option (scrolled into view first), then a short wait for the redraw
//   barSel('mode', 'dark')                the option's selector, for a test that clicks it inside the page (a timed repaint)
//   await barGroup(p, 'length')           the group's options as the bar shows them: [{v, on, off, def}], its lock and follow tags
//   await barDefaults(p)                  the options marked as the visitor's default, as "k|v"
//   await barLine(p)                      the view-only line's words ('' when the Editor edits), barBack(p) clicks Back to the defaults
const sel = (k, v) => k === 'settings' ? `#pbar [data-pfset="${v}"]` : `#pbar [data-pf="${k}|${v}"]`;
// Click one option of the bar, as a person does
async function bar(p, k, v, wait) {
  const l = p.locator(sel(k, v)).first();
  await l.scrollIntoViewIfNeeded();
  await l.click();
  await p.waitForTimeout(wait == null ? 300 : wait);
}
// One group's options as drawn: each one's value, pressed (on), disabled (off), the default's mark (def); the lock's and follow's words
async function barGroup(p, k) {
  return p.evaluate(k => {
    const g = document.querySelector('#pbar [data-pgrp="' + k + '"]'), lock = g && g.querySelector('.plock'), fol = g && g.querySelector('[data-follow]');
    return { opts: g ? [].map.call(g.querySelectorAll('button'), b => ({ v: (b.dataset.pf || b.dataset.pfset).split('|').pop(), on: b.getAttribute('aria-pressed') === 'true', off: b.disabled, def: b.hasAttribute('data-def') })) : [],
      lock: lock ? lock.textContent : '', follow: fol ? fol.textContent : '' };
  }, k);
}
// The options pressed now, as "k|v"
async function barPressed(p) { return p.evaluate(() => [].map.call(document.querySelectorAll('#pbar [data-pf][aria-pressed="true"]'), b => b.dataset.pf)) }
// The options marked as the visitor's default, as "k|v"
async function barDefaults(p) { return p.evaluate(() => [].map.call(document.querySelectorAll('#pbar [data-pf][data-def]'), b => b.dataset.pf)) }
// The view-only line's words ('' when the Editor edits)
async function barLine(p) { return p.evaluate(() => { const l = document.querySelector('#pbar [data-viewonly]'); return l ? l.textContent.replace(/\s+/g, ' ').trim() : '' }) }
// Back to the defaults, by a real click
async function barBack(p) { await p.locator('#pbar [data-pfback]').first().click(); await p.waitForTimeout(300) }
module.exports = { bar, barSel: sel, barGroup, barPressed, barDefaults, barLine, barBack };
