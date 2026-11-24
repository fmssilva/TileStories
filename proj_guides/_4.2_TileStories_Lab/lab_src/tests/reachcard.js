// The reach test's card half (COMPONENT_MAP.md §4), shared by its two files: tests/test11c.js (the looks: Premium and Playful x light
// and dark, the fixed values, the static scan, §4's table: in the core set) and tests/test11d.js (Text S and L, Fun, Expert, Reduced,
// the loops under Reduced, each value following its token). require('./reachcard')('looks' | 'more').
// What it reads (merge round P3.3b2): every card part of §4's table (P3.3a's chrome, P3.3b1's blocks, the Media frame, the viewer and the player, this
// round's states, cues and panels) is shown and read, with every profile option switched by the scope bar with real clicks (look,
// mode, text size, audience, motion).
// [reach-card] for each part, in each profile: each read value equals its token resolved for that profile (Playful's frames named where
//   they replace a ground or a corner); a fixed value is the same in light and dark; under Reduced the part's loops stop;
//   ...each value changes when its token changes (the token set on the phone to a probe value, the part follows);
//   ...a static scan: no rule of a listed part holds a literal colour, px size, duration or curve (the Lab's LAB ONLY and DATA regions
//   left out; a part's documented exceptions named here);
//   ...§4's table: every card row has its entry here, so a new part must join the test.
// [reach-blocks] (merge P6.0) every block kind's values (each kind's parts in the block registry, src/blocks/registry.js) read on the demo card in
//   each profile, each equal to its token resolved for that profile; the build (tools/block_check.js) fails a kind missing from the table.
// MUTATE=1: the Settings sheet's ground written as a literal and the quiz's question at a literal size (a part's and a block's link to its
//   token broken): [reach-card] and [reach-blocks] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path');
const SRC = path.join(__dirname, '..', 'src'), M = !!process.env.MUTATE;
// the blocks' part (merge P6.0): every block kind's values, one entry per kind of the block library (the build fails a kind missing here)
const BLOCKS = require('../tools/block_registry');
// a scene: what the phone shows for a part (run in the page)
const SC = {
  half: 'goScreen("main",{stop:"half"});renderAll(false);scr.scrollTop=0',
  peek: 'goScreen("main",{stop:"peek"});renderAll(false)',
  full: 'goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=900',
  sticky: 'D.card.ctl.sticky="shown";goScreen("main",{stop:"half"});renderAll(false)',
  pageEnd: 'goScreen("story",{stop:"full"});renderAll(false);scr.scrollTop=scr.scrollHeight',
  contents: 'goScreen("main",{stop:"full"});setOverlay("contents",true);renderPhone(false)',
  settings: 'goScreen("main",{stop:"full"});setOverlay("settings",true);renderPhone(false)',
  term: 'goScreen("story",{stop:"full"});renderAll(false);var g=scr.querySelector(".gterm");if(g)g.scrollIntoView({block:"center"})', termPage: 'ui.termOpen="t1";goScreen("term",{stop:"full"});renderAll(false)',
  viewer: 'ui.viewerAt=1;goScreen("viewer",{stop:"full"});renderAll(false)', demo: 'goScreen("democard",{stop:"full"});renderAll(false)',
  video: 'ui.pageKind="video";goScreen("kpage",{stop:"full"});renderAll(false)', explore: 'goScreen("explore");renderAll(false)', who: 'onbShow()',
  banner: 'D.card.states.offline="banner";goScreen("main",{stop:"half"});renderAll(false);stateShow("offline",60000)',
  skeleton: 'D.card.states.loading="skeleton";goScreen("main",{stop:"half"});renderAll(false);stateShow("loading",60000)',
  cue: 'cuePlace("navbar")'
};
// the parts: §4's row (its name, word for word), its scene, its checks [selector, property, token or expression, {playful: a frame's value}],
// its fixed values [selector, property] (the same in light and dark), its loops under Reduced, its rules [file, selector pattern] and the
// documented exceptions of its static scan
const CLEAR = 'rgba(0, 0, 0, 0)';
const PARTS = [
  { row: 'Sheet (surface, radius, shadow), grabber', sc: 'half', c: [['#scr', 'background-color', '--ts-sheet-open'], ['#scr', 'border-top-left-radius', '--ts-radius-xl']], fixed: [['#grab i', 'background-color']],
    css: [['components/surfaces.css', /\.ts-sheet\b/], ['phone/grabber.css', /#grab/]] },
  { row: 'Peek row', sc: 'peek', c: [['.ts-sheet__head--peek b', 'font-size', '--ts-size-heading'], ['.ts-sheet__head--peek small', 'color', '--ts-ink-2'], ['.ts-sheet__head--peek small', 'font-size', '--ts-size-eyebrow']],
    css: [['components/surfaces.css', /\.ts-sheet__head/]] },
  { row: 'Top band, page top bar (back, crumb, title)', sc: 'pageEnd', c: [['.ts-topbar', 'color', '--ts-ink'], ['.ts-topbar', 'padding-left', '--ts-space-2']], css: [['components/surfaces.css', /\.ts-topbar/]] },
  { row: 'Hero words, eyebrow, line', sc: 'half', c: [['.hero .w', 'color', '--ts-on-scrim']], fixed: [['.hero .w', 'color']], css: [['card/hero.css', /\.hero\b/]] },
  { row: 'Hero shade', sc: 'half', c: [['.hero', 'background-color', '--ts-video-letterbox']], fixed: [['.hero', 'background-color']], css: [['card/hero.css', /\.hero\b/]] },
  { row: 'Nav bar (surface, items, icons, disc, labels, pill, underline)', sc: 'full', c: [['.ts-navbar__label', 'font-size', '--ts-size-eyebrow'], ['#navbar', 'border-top-left-radius', '--ts-radius-l', { playful: '0px' }]],
    css: [['components/card.css', /\.ts-navbar/]] },
  { row: 'Close and settings discs (over the hero, after it)', sc: 'half', c: [['.ts-ibtn__disc', 'background-color', '--ts-chrome-glass-hero'], ['.ts-ibtn__disc', 'color', '--ts-on-scrim']], fixed: [['.ts-ibtn__disc', 'background-color']],
    css: [['components/buttons.css', /\.ts-ibtn/]] },
  { row: 'Sticky action', sc: 'sticky', c: [['.card-sticky .ts-btn', 'font-size', '--ts-size-body-open']], css: [['components/buttons.css', /\.ts-btn\b/]] },
  { row: 'Locate pin and label', sc: 'half', c: [['.ts-locate__label', 'background-color', '--ts-locate-chip'], ['.ts-locate__label', 'color', '--ts-locate-chip-ink'], ['.ts-locate__label', 'font-size', '--ts-size-eyebrow']],
    css: [['components/card.css', /\.ts-locate/]] },
  { row: 'Open Row', sc: 'full', c: [['.ts-openrow', 'color', '--ts-accent-text'], ['.ts-openrow', 'font-size', '--ts-size-caption']], red: [['.ts-openrow__mark', 'animation-name', 'none']], css: [['components/card.css', /\.ts-openrow/]] },
  { row: 'Section opener (eyebrow, edge, tiles, tint, divider)', sc: 'full', c: [['.ts-opener__eyebrow', 'font-size', '--ts-size-eyebrow', { playful: '--ts-size-chip' }], ['.ts-opener__eyebrow', 'padding-left', '--ts-space-4']], css: [['components/card.css', /\.ts-opener/]] },
  { row: 'Block frame, glass section, rim', sc: 'full', c: [['.bprev h3', 'font-size', '--ts-size-heading'], ['.bprev p', 'color', '--ts-ink-2']], css: [['components/card.css', /\.ts-frame/]] },
  { row: 'Page foot, next up, page chips, chapter chips, layout tabs and pager', sc: 'pageEnd', c: [['.ts-pagefoot__link', 'background-color', '--ts-surface-2', { playful: CLEAR }], ['.ts-pagefoot__link small', 'font-size', '--ts-size-eyebrow']],
    css: [['components/card.css', /\.ts-pagefoot|\.ts-nextup/]] },
  { row: 'Contents sheet (rows, ticks, minutes, filter chips)', sc: 'contents', c: [['.card-contents', 'background-color', '--ts-sheet-open', { playful: null }], ['.card-contents .ts-row b', 'font-size', '--ts-size-body'], ['.card-contents .ts-row__tick', 'background-color', '--ts-accent']],
    css: [['components/lists.css', /\.ts-row|\.ts-list/], ['phone/sheet.css', /\.card-contents/]] },
  { row: 'Settings sheet (segmented, switches, rows)', sc: 'settings', c: [['.vset', 'background-color', '--ts-sheet-open', { playful: null }], ['.vset .vsec > small.ts-type--labelCaps', 'font-size', '--ts-size-eyebrow'], ['.vset .ts-sheet__head b', 'font-size', '--ts-size-heading'], ['.vset .ts-seg__item', 'font-size', '--ts-size-chip']],
    css: [['card/controls.css', /\.vset/], ['components/controls.css', /\.ts-seg|\.ts-switch/]] },
  { row: 'Term underline, popup, term page', sc: 'term', click: '#ph .gterm', only: 'look', c: [['.gterm', 'text-decoration-thickness', '--ts-chosen-border'], ['.gpop .ts-panel__title', 'font-size', '--ts-size-heading'], ['.gpop', 'background-color', '--ts-panel', { playful: CLEAR }]],
    css: [['card/terms.css', /./]] },
  { row: 'Picture viewer chrome', sc: 'viewer', c: [['.vcount', 'color', '--ts-on-scrim-3'], ['.viewer', 'background-color', '--ts-video-letterbox']], fixed: [['.vcount', 'color'], ['.viewer', 'background-color']], css: [['card/blocks.css', /\.viewer|\.vtop|\.vcount/]] },
  { row: 'See it as row and badge', sc: 'half', c: [['.lensbar .lbl', 'font-size', '--ts-size-eyebrow'], ['.lensbar .ts-chip', 'font-size', '--ts-size-chip'], ['.lensbar .ts-chip', 'border-top-left-radius', '--ts-chip-radius', { playful: '0px' }]],
    css: [['audiences/lenses.css', /\.lens/], ['components/chips.css', /\.ts-chip/]] },
  { row: "Who's exploring (choices, skip)", sc: 'who', c: [['.onb', 'background-color', '--ts-sheet-open'], ['.onb-t', 'font-size', '--ts-size-title'], ['.onb .ts-choice__sub', 'font-size', '--ts-size-caption']], red: [['.onb', 'animation-name', 'none']],
    css: [['audiences/audiences.css', /\.onb/], ['components/talk.css', /\.ts-choice/]] },
  { row: 'Explore (header, rows, the Explore pill)', sc: 'explore', c: [['.xp', 'background-color', '--ts-bg'], ['.xp-h b', 'font-size', '--ts-size-display'], ['.xp', 'padding-left', '--ts-space-4']], css: [['screen/screen.css', /\.xp/]] },
  { row: 'States: skeleton, tiles, mascot, spinner, empty, lost, offline banner, done toast and button', sc: 'banner', c: [['.stv .ts-message--banner', 'background-color', '--ts-panel', { playful: CLEAR }], ['.stv .ts-message__text', 'font-size', '--ts-size-chip']],
    css: [['card/states.css', /./], ['components/messages.css', /\.ts-message/], ['components/type.css', /\.ts-state/]] },
  { row: 'States (the loaders)', extra: true, as: 'States: skeleton, tiles, mascot, spinner, empty, lost, offline banner, done toast and button', sc: 'skeleton', c: [['.stv .ts-state--card i', 'background-color', '--ts-hair']], red: [['.stv .ts-state--card i', 'animation-name', 'none']] },
  { row: 'Cues: grabber nudge, bar ring and tip, term glow, strip slide', sc: 'cue', after: 'hintNavbar(document.getElementById("navbar"))', c: [['.hinttip', 'animation-duration', '--ts-duration-slow'], ['#navbar', 'animation-duration', '--ts-duration-pulse', { reduced: null }], ['.hinttip .ts-message__text', 'font-size', '--ts-size-chip']],
    red: [['#navbar', 'animation-name', 'none'], ['.hinttip', 'animation-name', 'hintfade']], css: [['card/hints.css', /./]] },
  { row: 'Elements: title, eyebrow, heading, lede, paragraph, drop cap, callout, quote, list, caption', sc: 'termPage', c: [['.el-title', 'font-size', '--ts-size-display'], ['.el-lede', 'font-size', '--ts-size-lede'], ['.el-eyebrow', 'font-size', '--ts-size-eyebrow']],
    css: [['card/elements.css', /\.el-/]] },
  { row: 'Media frame, carousel marks, over-media tags', sc: 'demo', c: [['.ts-media', 'border-top-left-radius', '--ts-radius-m'], ['.ts-media', 'background-color', '--ts-video-letterbox'], ['.ts-badge--tag', 'background-color', '--ts-tag']],
    css: [['components/media.css', /./]] },
  { row: 'Buttons, chips, choices, badges, progress and sliders inside blocks', sc: 'demo', c: [['.dlg .ts-chip', 'border-top-color', '--ts-outline', { playful: CLEAR }], ['.kq .ts-choice__opt', 'font-size', '--ts-size-body'], ['.kq .ts-choice__opt', 'border-top-left-radius', '--ts-radius-m', { playful: '0px' }]],
    css: [['components/buttons.css', /\.ts-btn/], ['components/chips.css', /./], ['components/talk.css', /\.ts-choice/], ['components/controls.css', /./]] },
  { row: 'Video player', sc: 'video', c: [['.vplayer .ts-media__ctl .ts-ibtn__disc', 'background-color', '--ts-on-scrim'], ['.vbar', 'color', '--ts-on-scrim']], css: [['card/blocks.css', /\.vplayer|\.vbar/]] }
];
module.exports = function (half) {
const LOOKS = half === 'looks';
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), T0 = Date.now(), J = s => R(s).then(JSON.parse);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(250) };
  await R('if(G.on)stopTour();closeOverlays();stateHide();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;P.profile.lang="en";' +
    'P.profile.motion="phone";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;P.profile.text="m";P.profile.style="auto";P.profile.mode="phone";P.profile.audience="expert";D.wall.theme={};' +
    'Object.assign(D.app.theme,{mode:"light",style:"premium"});SCOPE_KNOB_SLOTS.forEach(function(k){D.app.theme[k]=scopeFull("D.app.theme."+k,function(c){return themeStyleOwn(c.style,k)})});scopeExpandAll();' +
    'applyTokens();pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"half",reset:true});ui.tab="card";ui.level=0;renderAll(false);""');
  await W(400);
  if (M) { await R('var st=document.createElement("style");st.textContent=".vset{background:#F8F6F2!important}#ph .kq__q{font-size:15px!important}";document.head.appendChild(st);""'); console.log('MUTATION: the Settings sheet\'s ground written #F8F6F2') }
  // show one part's scene
  const show = async pt => {
    await R('if(G.on)stopTour();closeOverlays();stateHide();ph.querySelectorAll(".onb,.gpop,.hinttip").forEach(function(x){x.remove()});D.card.ctl.sticky="auto";' + SC[pt.sc] + ';""'); await W(pt.sc === 'term' || pt.sc === 'cue' ? 800 : 250);
    if (pt.click && await p.$(pt.click)) { await p.locator(pt.click).first().click(); await W(250) }
    if (pt.after) { await R(pt.after + ';""'); await W(150) }
  };
  // read every check of one part in the shown scene: [selector, property, its value, the token resolved the same way]
  const read = pt => J(`(function(){var res=function(prop,t){var e=document.createElement("div");e.style.setProperty(prop,t.indexOf("--")===0?"var("+t+")":t);ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(prop);e.remove();return v};
    return JSON.stringify(${JSON.stringify(pt.c)}.map(function(c){var e=ph.querySelector(c[0]);var a=c[3]&&typeof c[3].playful==="string"&&c[3].playful.indexOf("--")===0?res(c[1],c[3].playful):null;return[c[0],c[1],e?getComputedStyle(e).getPropertyValue(c[1]):"(missing)",res(c[1],c[2]),a]}))})()`);
  const readSel = list => J(`JSON.stringify(${JSON.stringify(list)}.map(function(c){var e=ph.querySelector(c[0]);return e?getComputedStyle(e).getPropertyValue(c[1]):"(missing)"}))`);
  // the profiles, each set by the scope bar's real clicks
  const PROF = LOOKS ? [['style', 'premium', 'mode', 'light'], ['style', 'premium', 'mode', 'dark'], ['style', 'playful', 'mode', 'light'], ['style', 'playful', 'mode', 'dark']] :
    [['style', 'premium', 'mode', 'light', 'text', 's'], ['text', 'l'], ['text', 'm', 'audience', 'fun'], ['audience', 'expert'], ['audience', 'expert', 'motion', 'reduced']];
  const bad = [], fixedSeen = {}, redBad = [], blockBad = [];
  let look = 'premium', mode = 'light';
  // §4's cells: a part whose cell for an option is "--" has nothing that option changes, so that profile skips it
  const CM4 = fs.readFileSync(path.join(__dirname, '..', 'COMPONENT_MAP.md'), 'utf8'), CELLS = {};
  (CM4.slice(CM4.indexOf('## 4 · The reach test'), CM4.indexOf('## 5 ·')).match(/^\| [^*|].*$/gm) || []).forEach(r => { const c = r.split('|').slice(1, -1).map(x => x.trim()); CELLS[c[0]] = c });
  const COL = { text: 3, audience: 4, motion: 5 };
  for (const pr of PROF) {
    for (let i = 0; i < pr.length; i += 2) { await bar(p, pr[i], pr[i + 1]); if (pr[i] === 'style') look = pr[i + 1]; if (pr[i] === 'mode') mode = pr[i + 1] }
    const tag = pr.join(' ');
    for (const pt of PARTS) {
      if (pt.only === 'look' && pr[0] !== 'look') continue;
      const opt = pr.length === 2 ? pr[0] : pr[pr.length - 2], cell = (CELLS[pt.as || pt.row] || [])[COL[opt]];
      if (cell === '--') continue;  // a part the content shows only in the visit's default (the underlined word: the audiences' own texts may not have it)
      await show(pt);
      (await read(pt)).forEach(([sel, prop, v, t, at], k) => {
        const alt = pt.c[k][3]; let want = t;
        if (tag.indexOf('reduced') >= 0 && alt && alt.reduced === null) return;
        if (look === 'playful' && alt && 'playful' in alt) { if (alt.playful === null) return; want = at !== null ? at : alt.playful }
        if (v !== want) bad.push(`${tag} | ${pt.row.slice(0, 28)} | ${sel} ${prop} ${v} (want ${want})`);
      });
      if (pt.fixed && pr[0] === 'look') { const f = await readSel(pt.fixed); const k = pt.row + '|' + look; fixedSeen[k] = fixedSeen[k] || []; fixedSeen[k].push(f.join(' / ')) }
      if (pt.red && tag.indexOf('reduced') >= 0) { const r = await readSel(pt.red); r.forEach((v, k) => { if (v !== pt.red[k][2]) redBad.push(`${pt.row.slice(0, 28)} ${pt.red[k][0]} ${pt.red[k][1]} ${v} (want ${pt.red[k][2]})`) }) }
    }
    // the blocks: the demo card (every kind once), each entry's values read in this profile, each its token resolved here (a Playful
    // value its alternative, as for the parts above)
    await R('if(G.on)stopTour();closeOverlays();stateHide();' + SC.demo + ';""'); await W(300);
    (await J(`(function(){var res=function(prop,t){var e=document.createElement("div");e.style.setProperty(prop,t.indexOf("--")===0?"var("+t+")":t);ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(prop);e.remove();return v},out=[];
      ${JSON.stringify(BLOCKS.map(e => ({ kind: e.kind, at: e.at || '', c: e.c })))}.forEach(function(e){var b=LAB.demoCard.filter(function(x){return x.kind===e.kind})[0],root=e.at?scr.querySelector(e.at):b&&scr.querySelector('[data-ref="b:'+b.id+'"]');
        e.c.forEach(function(c){var el=root&&root.querySelector(c[0]),alt=c[3]&&typeof c[3].playful==="string"&&c[3].playful.indexOf("--")===0?res(c[1],c[3].playful):c[3]&&c[3].playful;out.push([e.kind,c[0],c[1],el?getComputedStyle(el).getPropertyValue(c[1]):"(missing)",res(c[1],c[2]),alt==null?null:alt])})});
      return JSON.stringify(out)})()`)).forEach(([kind, sel, prop, v, t, alt]) => { const want = look === 'playful' && alt !== null ? alt : t; if (v !== want) blockBad.push(`${tag} | ${kind} | ${sel} ${prop} ${v} (want ${want})`) });
  }
  const fixedBad = Object.keys(fixedSeen).filter(k => new Set(fixedSeen[k]).size !== 1).map(k => k + ' ' + JSON.stringify(fixedSeen[k]));
  await bar(p, 'motion', 'phone'); await bar(p, 'style', 'premium'); await bar(p, 'mode', 'light');
  ok(`[reach-card] every card part (${PARTS.length}), its ${PARTS.reduce((s, x) => s + x.c.length, 0)} values, in ${PROF.length} profiles set by the scope bar (${LOOKS ? 'Premium and Playful x light and dark' : 'Text S and L, Fun, Expert, Reduced'}): each equals its token as resolved for that profile`, bad.length === 0, bad.slice(0, 8));
  ok(`[reach-blocks] every block kind (${BLOCKS.length}, src/blocks/registry.js), its ${BLOCKS.reduce((n, e) => n + e.c.length, 0)} values on the demo card, in the same ${PROF.length} profiles: each equals its token as resolved for that profile`, blockBad.length === 0, blockBad.slice(0, 8));
  if (LOOKS) ok('[reach-card] ...the fixed values (the grabber over the hero, the hero\'s words and shade, the discs over the hero, the viewer) are the same in light and dark', fixedBad.length === 0, { fixedBad: fixedBad.slice(0, 4) });
  else ok('[reach-card] ...under Reduced the parts\' loops stop (the Open Row\'s nudge, Who\'s exploring\'s entrance, the skeleton, the ring; the tip only fades)', redBad.length === 0, { redBad: redBad.slice(0, 4) });

  // each value follows its token: the token set on the phone to a probe value, the part reads it
  if (!LOOKS) {
  const PROBE = p => /color/.test(p) ? 'rgb(1, 2, 3)' : /duration/.test(p) ? '0.77s' : '7px';
  const follow = [];
  for (const pt of PARTS) {
    const cs = pt.c.filter(c => c[2].indexOf('--') === 0 && !(pt.fixed || []).some(f => f[0] === c[0] && f[1] === c[1]));
    if (!cs.length) continue;
    await show(pt);
    for (const c of cs) {
      // the part's own transition held while it is read (merge P6.5: the video's Play is the Icon button, whose disc eases its background
      // in --ts-duration): the value it settles on, not a frame of the ease
      const v = await R(`(function(){var e=ph.querySelector(${JSON.stringify(c[0])}),t0=e?e.style.transition:"";if(e)e.style.transition="none";ph.style.setProperty(${JSON.stringify(c[2])},${JSON.stringify(PROBE(c[1]))});var v=e?getComputedStyle(e).getPropertyValue(${JSON.stringify(c[1])}):"(missing)";ph.style.removeProperty(${JSON.stringify(c[2])});if(e)e.style.transition=t0;return v})()`);
      if (v !== PROBE(c[1])) follow.push(`${pt.row.slice(0, 28)} | ${c[0]} ${c[1]} ${v} after ${c[2]} = ${PROBE(c[1])}`);
    }
  }
  ok('[reach-card] ...each value changes when its token changes (the token set on the phone to a probe value: the part follows)', follow.length === 0, follow.slice(0, 6));
  }
  if (LOOKS) {

  // the static scan: the listed parts' rules hold no literal
  const LIT = /#[0-9a-fA-F]{3,8}\b|\brgba?\(|(?<![\w.#-])\d*\.?\d+px\b|(?<![\w.#$-])\d*\.?\d+m?s\b(?![-\w])|cubic-bezier/g;
  const lits = [];
  PARTS.forEach(pt => (pt.css || []).forEach(([f, re]) => {
    const s = fs.readFileSync(path.join(SRC, f), 'utf8').replace(/\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\//g, '').replace(/\/\*\s*DATA \{[\s\S]*?\}\s*DATA\s*\*\//g, '').replace(/\/\*[\s\S]*?\*\//g, '');
    (s.match(/[^{}]+\{[^{}]*\}/g) || []).forEach(rule => { const sel = rule.slice(0, rule.indexOf('{')).trim(); if (!re.test(sel) || /^@/.test(sel)) return;
      const body = rule.slice(rule.indexOf('{') + 1).replace(/var\(--[\w-]+\)/g, '').replace(/\*\s*1px/g, ''), m = body.match(LIT); if (m) lits.push(`${f} ${sel.slice(0, 40)}: ${m.join(' ')}`) });
  }));
  ok('[reach-card] ...a static scan: no rule of a listed part holds a literal colour, px size, duration or curve', lits.length === 0, lits.slice(0, 8));

  // §4's table: every card row has its entry
  const cm = fs.readFileSync(path.join(__dirname, '..', 'COMPONENT_MAP.md'), 'utf8'), t4 = cm.slice(cm.indexOf('## 4 · The reach test'), cm.indexOf('## 5 ·'));
  const card = t4.slice(t4.indexOf('| **Card chrome**'), t4.indexOf('| **The guide**'));
  const rows = (card.match(/^\| [^*|][^|]*\|/gm) || []).map(r => r.slice(2, -1).trim()), names = PARTS.map(x => x.row);
  const missing = rows.filter(r => names.indexOf(r) < 0), stale = PARTS.filter(x => !x.extra && rows.indexOf(x.row) < 0).map(x => x.row);
  ok(`[reach-card] ...§4's table: each of its ${rows.length} card rows is a part here, and each part a row there (a new part must join the test)`, rows.length >= 25 && missing.length === 0 && stale.length === 0, { missing, stale });
  }

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
};
