// tests/bar.js: the one helper every test uses to drive the Editor's profile bar (#pbar, editor/kit.js's profileBar) by real clicks, so a
// change of the bar (P3.5b2a's scope bar) changes this file only. The bar's groups are the visitor's options: style, mode, audience,
// length, text, motion, lang (core/profile.js's P.profile fields; the labels a person reads stay the bar's).
//   const { bar, barSel, barGroup } = require('./bar');
//   await bar(p, 'style', 'playful')      a real click on that option (scrolled into view first), then a short wait for the redraw
//   barSel('mode', 'dark')                the option's selector, for a test that clicks it inside the page (a timed repaint)
//   await barGroup(p, 'length')           the group's options as the bar shows them: [{v, on, off}] and its lock line
const sel = (k, v) => `#pbar [data-pf="${k}|${v}"]`;
// Click one option of the bar, as a person does
async function bar(p, k, v, wait) {
  const l = p.locator(sel(k, v)).first();
  await l.scrollIntoViewIfNeeded();
  await l.click();
  await p.waitForTimeout(wait == null ? 300 : wait);
}
// One group's options as drawn: each one's value, pressed (on) and disabled (off); the lock's words when the group is locked
async function barGroup(p, k) {
  return p.evaluate(k => {
    const g = document.querySelector('#pbar [data-pgrp="' + k + '"]'), lock = g && g.querySelector('.plock');
    return { opts: g ? [].map.call(g.querySelectorAll('button'), b => ({ v: b.dataset.pf.split('|')[1], on: b.getAttribute('aria-pressed') === 'true', off: b.disabled })) : [], lock: lock ? lock.textContent : '' };
  }, k);
}
// The options pressed now, as "k|v"
async function barPressed(p) { return p.evaluate(() => [].map.call(document.querySelectorAll('#pbar [aria-pressed="true"]'), b => b.dataset.pf)) }
// The bar's motion line (the level the phone shows beside the visitor's pick)
async function barNote(p, k) { return p.evaluate(k => { const e = document.querySelector('#pbar [data-pgrp="' + k + '"] .pauto'); return e ? e.textContent : '' }, k) }
module.exports = { bar, barSel: sel, barGroup, barPressed, barNote };
