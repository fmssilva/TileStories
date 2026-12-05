// tests/bar.js: the one helper every test uses to drive the Editor's scope bar (#pbar, editor/kit.js's scopeBar) by real clicks, so a
// change of the bar changes this file only. The bar's tabs are the five dimensions (theme, mode, lang, audience, length: core/scope.js's
// order, P.profile's fields), each listing only its options (no "All"; a follow pick such as Phone is not on the bar: it is the phone's
// Settings' own), then the preview-only text and motion; the Editor's preferences (0.9, #edprefs, round E1) "A pick in the phone's Settings"
// (settings|move, preview), "Filling an empty field" (fill|everyone, one) and "The other language under a word" (other|shown, hidden).
// A click opens the fold it needs first (Edit as, the Editor preferences) when it is folded, as a person does.
//   const { bar, barSel, barGroup, barPressed, barDefaults, barLine, barBack } = require('./bar');
//   await bar(p, 'theme', 'playful')      a real click on that option (scrolled into view first), then a short wait for the redraw
//   barSel('mode', 'dark')                the option's selector, for a test that clicks it inside the page (a timed repaint)
//   await barGroup(p, 'length')           the group's options as the bar shows them: [{v, on, off, def}], its follow tag
//   await barDefaults(p)                  the options marked as the visitor's default, as "k|v"
//   await barLine(p)                      the hold's line ("The phone previews a pick in its Settings…"; '' when there is none)
//   await barBack(p)                      every dimension back on its visitor's default, by real clicks on the marked options
const PREFS = ['settings', 'fill', 'other'];
const sel = (k, v) => PREFS.includes(k) ? `#edprefs [data-prefv="${k}|${v}"]` : `#pbar [data-pf="${k}|${v}"]`;
// the fold an option sits in, opened by a real click on its head when folded
async function barOpen(p, k) {
  const pref = PREFS.includes(k), open = await p.evaluate(pref => pref ? !!document.querySelector('#edprefs.open') : !!document.querySelector('#pbar .ptabs'), pref);
  if (!open) { await p.locator(pref ? '#edprefs [data-edprefs]' : '#pbar [data-editas]').first().click(); await p.waitForTimeout(150) }
}
// Click one option of the bar, as a person does
async function bar(p, k, v, wait) {
  await barOpen(p, k);
  const l = p.locator(sel(k, v)).first();
  await l.scrollIntoViewIfNeeded();
  await l.click();
  await p.waitForTimeout(wait == null ? 300 : wait);
}
// One group's options as drawn: each one's value, pressed (on), disabled (off), the default's mark (def); the follow tag's words
async function barGroup(p, k) {
  return p.evaluate(k => {
    const g = document.querySelector('#pbar [data-pgrp="' + k + '"]') || document.querySelector('#edprefs [data-pref="' + k + '"]'), fol = g && g.querySelector('[data-follow]');
    return { opts: g ? [].map.call(g.querySelectorAll('button'), b => ({ v: (b.dataset.pf || b.dataset.prefv).split('|').pop(), on: b.getAttribute('aria-pressed') === 'true', off: b.disabled, def: b.hasAttribute('data-def') })) : [],
      follow: fol ? fol.textContent : '' };
  }, k);
}
// The options pressed now, as "k|v"
async function barPressed(p) { return p.evaluate(() => [].map.call(document.querySelectorAll('#pbar [data-pf][aria-pressed="true"]'), b => b.dataset.pf)) }
// The options marked as the visitor's default, as "k|v"
async function barDefaults(p) { return p.evaluate(() => [].map.call(document.querySelectorAll('#pbar [data-pf][data-def]'), b => b.dataset.pf)) }
// The hold's line ('' when the bar holds nothing)
async function barLine(p) { return p.evaluate(() => { const l = document.querySelector('#pbar [data-hold]'); return l ? l.textContent.replace(/\s+/g, ' ').trim() : '' }) }
// Every dimension on its visitor's default: a real click on each marked option not pressed
async function barBack(p) {
  for (const pf of await barDefaults(p)) {
    const on = await p.evaluate(pf => { const b = document.querySelector('#pbar [data-pf="' + pf + '"]'); return !!b && b.getAttribute('aria-pressed') === 'true' }, pf);
    if (!on) await bar(p, pf.split('|')[0], pf.split('|')[1]);
  }
}
module.exports = { bar, barSel: sel, barGroup, barPressed, barDefaults, barLine, barBack };
