// test11f (Playwright + the installed Edge): node tests/test11f.js -> PASS/FAIL per check. Merge round P3.4a2: the guide's parts on the
// registry (call 7), Ask about the view's suggestion chips, the open dock's eyebrow at Text XL, the section icons on uiIcon(), and the
// reach test's guide half (COMPONENT_MAP.md §4). Real input: the scope bar (look, mode, text), the Editor's component rows (App › 1.2),
// the ✦ and its menu, a tap on a suggestion chip.
// [guide-parts] each part of WHAT 2 is a registry part (its root and its controls carry the component's class: the dock's controls, chips
//   and Mini progress; the beat card and its answers; the Stop toast, its question and the tips toast; the tour end's panel, questions,
//   actions and chevron; the game row; the ✦ menu; Ask about the view), and one option of its component, set by a real click on its
//   Editor row, changes it on the phone (the icon button's Shape, the bubble's Signed, the message's Place, the panel's Dark panels' light,
//   the button's Shape, the list's Dividers, the chip row's Edge fade);
// [reach-guide] each of those parts, in Premium and Playful x light and dark (the scope bar), reads its token: a value equals the
//   token resolved for that profile; and §4's guide rows name every part checked here;
// [cchips] Ask about the view's suggestions are chips: a 44 px hit area or more (probed), the suggestion chip's ground and words, and a
//   real tap on one asks;
// [dock-xl] at Text XL, the open dock in its four Looks: the eyebrow's words ("Azu · Stop 3 of 10", as drawn) overlap no control and
//   are not cut (whole: no ellipsis, nothing past its box);
// [sicon] card/sections.js holds no glyph set of its own (no SICON, no inline <svg>/<path>), every section icon on the card is a
//   uiIcon() icon (ts-icon) drawn from UI_ICONS, and the Editor's icon picker offers SECTION_ICONS.
// [cchips] (the finish) ...the chips side by side, their words whole; [ask-words] the Ask button's words whole (a full-width Button wraps
//   them); [beat-card] the beat card keeps a floating card's padding, gap and overlay elevation (on the space and shadow tokens).
// MUTATE=1 (the finish adds): Ask's chips shrinking under their words, Ask's button on one line and cut, the beat card on the Bubble's
//   thread spacing and flat: [cchips], [ask-words] and [beat-card] turn red.
// MUTATE=1: the ✦ menu drawn with its old markup, the chip class stripped from Ask's suggestions, the eyebrow put back on one line under
//   Aa, a glyph set put back in sections.js: [guide-parts], [cchips], [dock-xl] and [sicon] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe'), SRC = path.join(__dirname, '..', 'src'), M = !!process.env.MUTATE;
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), T0 = Date.now(), J = s => R(s).then(JSON.parse);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(250) };
  const reset = 'if(G.on)stopTour();if(typeof hideStopUi==="function")hideStopUi();gdBeatClose();closeOverlays();ph.querySelectorAll(".gdtoast,.tepanel,.tepill").forEach(function(x){x.remove()});G.te.open=false;' +
    'LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.asked=true;P.profile.lang="en";P.profile.motion="phone";' +
    'D.guide.voice.set="device";D.guide.panel="dock";D.guide.mascot=true;D.guide.chips=true;D.guide.pSpeed=true;D.guide.pWords="prompter";D.guide.captions=true;D.wall.camCfg.chips=true;' +
    'pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"full",reset:true});renderAll(false);""';
  // a style or a mode to edit in: the Editor edits only on the visitor's defaults (P3.5b2a: off them it is view only), so the pick is
  // made the default first (App › 1.1 › The visitor's defaults), then the scope bar's real click; text and motion are the bar's alone
  const pf = async (k, v) => { if (k === 'style') k = 'theme';   /* round L-DC4: V7a renamed the bar's Style dimension Theme (P.profile.theme, D.app.theme.theme) */
    if (k === 'theme' || k === 'mode') await R(`D.app.theme.${k}="${v}";P.profile=profileDefaults();P.profile.asked=true;P.profile.lang="en";emit("profileChanged","test");renderAll(true);""`); await bar(p, k, v) };
  await R(reset); await pf('style', 'premium'); await pf('mode', 'light'); await pf('text', 'm');
  if (M) {
    await R('gbMenuHtml=function(){return\'<div class="gbmenu" role="menu">\'+gbItems().map(function(k){return\'<button type="button" role="menuitem" data-gbgo="\'+k+\'">\'+uiIcon(GBICO[k])+\'<span>\'+TXH("gb_"+k)+\'</span></button>\'}).join("")+\'</div>\'};' +
      'var __o=camLayer;camLayer=function(){__o();ph.querySelectorAll("[data-cchip]").forEach(function(c){c.className=""})};' +
      'var __s=document.createElement("style");__s.textContent="#ph .gd-head .gd-eye{white-space:nowrap!important;flex:0 0 0!important;overflow:visible!important}#ph .ca-chips [data-cchip]{flex:0 0 48px!important;width:48px!important;min-width:0!important;white-space:nowrap!important;overflow:hidden!important}#ph .ca-chips [data-cchip] span{display:block;overflow:hidden}#ph .ca-pill{white-space:nowrap!important;height:var(--ts-button-height-l)!important}#ph .ca-pill span{overflow:hidden;text-overflow:ellipsis}#ph .gdbeat.ts-bubble{padding:12px 16px!important;gap:4px!important;box-shadow:none!important}";document.head.appendChild(__s);""');
    console.log('MUTATION: the ✦ menu on its old markup; the chip class stripped from Ask\'s suggestions; Ask\'s chips shrinking under their words; Ask\'s button on one line, cut; the beat card on the Bubble\'s thread spacing, flat; the eyebrow on one line under Aa; a glyph set in sections.js (read as source)');
  }
  // the scenes: each part opened by the app's own functions (the ✦ menu by real taps)
  const SC = {
    // round L-DC4: the dock's own parts are read over the wall (the card closed); with the card open it is the card's strip (WP-123, test17a)
    dockOpen: l => `D.guide.look="${l}";startTour({id:"g2"});ui.stop="closed";renderPhone(false);ui.dockH="peek";renderGuide();stopSpeech();""`,
    dockMini: l => `D.guide.look="${l}";startTour({id:"g2"});ui.stop="closed";renderPhone(false);ui.dockH="mini";renderGuide();stopSpeech();""`,
    beat: `D.guide.look="ink";startTour({id:"g3"});ui.dockH="mini";renderGuide();stopSpeech();gdBeatDraw({label:"Q",said:"Before we go on, a quick question!"});gdBeatBody('<div class="bt-chips">'+gdBeatChip("goon","Go on","pri",8)+gdBeatChip("qfirst","A question first","",0)+'</div>',"");""`,
    stop: 'D.guide.look="ink";startTour({id:"g3"});ui.dockH="mini";renderGuide();stopSpeech();stopTour();stopUi("stop");""',
    ask: 'D.guide.look="ink";startTour({id:"g3"});ui.dockH="mini";renderGuide();stopSpeech();stopUi("ask");""',
    tips: 'gdToast("Tips are off",true,"Turn them on in Settings");""',
    end: 'stopTour();G.te.poi=svPoi();G.te.open="open";teDraw();""',
    game: 'D.guide.look="ink";startTour({id:"g3"});ui.dockH="peek";renderGuide();stopSpeech();""',
    view: 'setWall("ribeira");ui.camZoom=1;ui.view="main";ui.stop="closed";renderAll(false);gbGo("view");""'
  };
  const show = async k => { await R(reset); await R(typeof SC[k] === 'function' ? SC[k]('ink') : SC[k]); await W(700);
    if (k === 'game') { await R('G.ga.choice=true;var d=ph.querySelector(".gdock .gd-ctl");d.insertAdjacentHTML("beforebegin",gaRowHtml());G.ga.choice=false;""'); }
  };
  const menu = async () => { await R(reset); await R('scr.scrollTop=900;scr.dispatchEvent(new Event("scroll"));""'); await W(500); await tap('#ph .gbtn'); await W(300); };
  const has = sels => J(`JSON.stringify(${JSON.stringify(sels)}.filter(function(s){return!ph.querySelector(s)}))`);

  // ---------- [guide-parts]: the parts are the components ----------
  const PARTS = [
    ['dock (Open)', () => show('dock'), ['.gdock .gd-play.ts-ibtn.ts-ibtn--main', '.gdock .gd-pn.ts-ibtn.ts-ibtn--plain', '.gdock .gd-skip.ts-ibtn', '.gdock .gd-stopb.ts-ibtn', '.gdock .gd-aa.ts-ibtn', '.gdock .gd-all.ts-ibtn', '.gdock .gd-small.ts-ibtn', '.gdock .gd-speed.ts-chip', '.gdock .gd-chips.ts-chiprow [data-chip].ts-chip--suggestion', '.gdock .gd-send.ts-ibtn--main']],
    ['dock (Mini)', async () => { await R(reset); await R(SC.dockMini('paper')); await W(500) }, ['.gdock .gd-mprog.ts-progress', '.gdock .gd-mpp.ts-ibtn--main', '.gdock .gd-openb.ts-ibtn', '.gdock .gd-hide.ts-ibtn']],
    ['beat card', () => show('beat'), ['.gdbeat.ts-bubble', '.gdbeat .bt-eye.ts-bubble__sign', '.gdbeat .bt-chip.ts-btn.ts-btn--main[data-gdbt="goon"]', '.gdbeat .bt-chip.ts-btn.ts-btn--tonal']],
    ['Stop toast', () => show('stop'), ['.gtoast.ts-message.ts-message--toast', '.gtoast .gtcont.ts-btn--main[data-gstop="resume"]', '.gtoast .gtagain.ts-btn[data-gstop="again"]']],
    ['Stop question', () => show('ask'), ['.gstopask.ts-message', '.gstopask .ts-btn--main[data-gstop="yes"]', '.gstopask .ts-btn--tonal[data-gstop="no"]']],
    ['tips toast', () => show('tips'), ['.gdtoast.ts-message', '.gdtoast .ts-btn[data-gdundo]']],
    ['tour end', () => show('end'), ['.tepanel.ts-panel.ts-panel--solid', '.tepanel .te-q.ts-chip--suggestion', '.tepanel .te-acts .ts-btn[data-te="again"]', '.tepanel .te-chev.ts-ibtn']],
    ['game row', () => show('game'), ['.gdock .ga-row .ga-btn.ts-btn.ts-btn--main[data-ga="try"]', '.gdock .ga-row .ga-btn.ts-btn.ts-btn--tonal[data-ga="tell"]']],
    ['✦ menu', menu, ['.gbmenu.ts-list[role="menu"]', '.gbmenu .ts-row.ts-row--button[role="menuitem"][data-gbgo]', '.gbmenu .ts-row .ts-row__tile .ts-icon']],
    ['Ask about the view', () => show('view'), ['.camask.ts-panel.ts-panel--glass', '.camask .ca-chips.ts-chiprow [data-cchip].ts-chip', '.camask .ca-pill.ts-btn.ts-btn--main', '.camask .ca-x.ts-ibtn']]
  ];
  const partMiss = [];
  for (const [name, open, sels] of PARTS) { if (name.indexOf('dock (Open)') === 0) { await R(reset); await R(SC.dockOpen('ink')); await W(600) } else await open(); const m = await has(sels); if (m.length) partMiss.push(name + ': ' + m.join(' ')) }
  ok(`[guide-parts] each part of WHAT 2 is a registry part: its root and its controls carry the component's class (${PARTS.length} parts, ${PARTS.reduce((s, x) => s + x[2].length, 0)} selectors)`, partMiss.length === 0, partMiss);

  // one option of each part's component, by a real click on its Editor row, changes it on the phone
  /* round L-DC5: an id "materials.<key>" is a material's option (1.2.10 Materials: the dark panels' light is Glass's Aurora row, V7d3, ST-30), else a component's (1.2) */
  const opt = async (id, key, v) => { const mat = id.indexOf('materials.') === 0, own = mat ? id : 'components.' + id;
    await R(`ui.tab="app";ui.level=1;ui.stylesPane="${mat ? 'materials' : 'style'}";ui.stylesTab="";ui.op=${mat ? `{"n:1.2":true,"ap:mat":true,"ap:mat:${id.slice(10)}":true}` : `{"ap:comp":true,"ap:c:${id}":true}`};renderEditor();""`); await W(250); await tap(`#ed [data-set="@D.app.${own}.${key}"][data-v="${v}"]`); };
  const OPTS = [
    ['dock: the icon button\'s Shape', 'iconButton', 'shape', 'circle', 'rounded', async () => { await R(reset); await R(SC.dockOpen('ink')); await W(500) }, 'var e=ph.querySelector(".gdock .gd-play .ts-ibtn__disc");e?getComputedStyle(e).borderTopLeftRadius:"missing"'],
    ['beat card: the bubble\'s Signed', 'bubble', 'signed', 'on', 'off', () => show('beat'), 'ph.querySelector(".gdbeat .ts-bubble__sign")?"signed":"unsigned"'],
    ['Stop toast: the message\'s Place', 'message', 'place', 'bottom', 'top', () => show('stop'), 'var t=ph.querySelector(".gtoast");t?(t.getBoundingClientRect().top-ph.getBoundingClientRect().top<ph.getBoundingClientRect().height/2?"top":"bottom"):"missing"'],
    ['the guide\'s panel: Materials › Glass › Aurora (dark mode; V7d3, call 28 G36: the guide\'s panels take it, the tour end stays None)', 'materials.glass', 'aurora', 'on', 'off', async () => { await R('D.app.theme.mode="dark";P.profile.mode="dark";emit("profileChanged","mode");""'); await show('dockOpen') }, 'var e=ph.querySelector(".gdock");e?(e.className.match(/sk-\\w+/)||["none"])[0]:"missing"'],
    ['game row: the button\'s Shape', 'button', 'shape', 'pill', 'rounded', () => show('game'), 'var e=ph.querySelector(".ga-row .ga-btn");e?getComputedStyle(e).borderTopLeftRadius:"missing"'],
    ['✦ menu: the list\'s Dividers', 'list', 'dividers', 'inset', 'none', menu, 'var e=ph.querySelectorAll(".gbmenu .ts-row")[1],m=e&&e.querySelector(".ts-row__main");m?getComputedStyle(m).borderTopWidth:"missing"'],
    ['Ask about the view: the chip row\'s Edge fade', 'chipRow', 'edge', 'fade', 'none', () => show('view'), 'var e=ph.querySelector(".ca-chips");e?getComputedStyle(e,"::after").content:"none"']
  ];
  const optBad = [], optSeen = {};
  for (const [name, id, key, d0, d1, open, read] of OPTS) {
    await opt(id, key, d1); await open(); const a = await R(read);
    await opt(id, key, d0); await open(); const z = await R(read);
    // dark is made the visitor's default for this option (the Editor edits only on the defaults, P3.5b2a), then put back
    if (name.indexOf('dark') >= 0) await R('D.app.theme.mode="light";P.profile.mode="phone";emit("profileChanged","mode");""');
    optSeen[name] = [a, z]; if (a === z || a === 'missing' || z === 'missing') optBad.push(name + ': ' + a + ' / ' + z);
  }
  ok('[guide-parts] ...one option of each part\'s component, set by a real click on its Editor row (App › 1.2), changes it on the phone (and its default puts it back)', optBad.length === 0, { optBad, optSeen });

  // ---------- [reach-guide]: each part reads its tokens in the four looks ----------
  /* round L-DC5: in Playful a main disc is hand-drawn (V7i: the face is --hand-face, the disc's own background stays clear), so its accent is read in Premium only, as the other main buttons below ({ playful: null }) */
  const RG = [
    ['Dock Open / Full: header pills, controls, Play, seek, chips, ask field, send, chat messages', 'dock', [['.gdock .gd-play .ts-ibtn__disc', 'background-color', '--ts-accent', { playful: null }], ['.gdock .gd-play .ts-ibtn__disc', 'width', '--ts-icon-button-l'], ['.gdock .gd-chips .ts-chip', 'font-size', '--ts-size-chip'], ['.gdock .gd-pn .ts-ibtn__disc', 'width', '--ts-icon-button-m']]],
    ['Dock Mini (each panel style; Ink: fixed dark)', 'mini', [['.gdock .gd-mprog .ts-progress__fill', 'background-color', '--ts-accent'], ['.gdock .gd-mpp .ts-ibtn__disc', 'background-color', '--ts-accent', { playful: null }]]],
    ['Beat card (chips, choices, slider, verdict, score), its strip', 'beat', [['.gdbeat .bt-chip.ts-btn--main', 'background-color', '--ts-accent', { playful: null }], ['.gdbeat .ts-bubble__sign', 'font-size', '--ts-size-eyebrow'], ['.gdbeat .bt-chip.ts-btn--main', 'height', '--ts-touch-target']]],
    ['Stop banner and question, tips toast', 'stop', [['.gtoast .ts-message__text', 'font-size', '--ts-size-chip', { playful: null }], ['.gtoast .gtcont', 'background-color', '--ts-accent', { playful: null }], ['.gtoast .gtcont', 'height', '--ts-button-height-s']]],
    ['Tour end: panel, pill, invitation, star, tick, questions, nearby tiles, actions', 'end', [['.tepanel', 'background-color', '--ts-panel', { playful: null }], ['.tepanel .te-q', 'font-size', '--ts-size-chip'], ['.tepanel .te-q', 'height', '--ts-chip-height']]],
    ['Tell me more, Game paused, back to the tour', 'game', [['.ga-row .ga-btn.ts-btn--main', 'background-color', '--ts-accent', { playful: null }], ['.ga-row .ga-btn', 'height', '--ts-button-height-s']]],
    ['✦ menu (panel, rows)', 'menu', [['.gbmenu .ts-row__text b', 'font-size', '--ts-size-body'], ['.gbmenu .ts-row', 'min-height', '--ts-row-height'], ['.gbmenu .ts-row__tile', 'background-color', '--ts-surface-2']]],
    ['Ask about the view (panel, chips, pins, mic)', 'view', [['.camask .ca-chips .ts-chip', 'color', '--ts-accent-text'], ['.camask .ca-chips .ts-chip', 'font-size', '--ts-size-chip'], ['.camask .ca-pill', 'background-color', '--ts-accent', { playful: null }]]]
  ];
  const rgBad = []; let rgN = 0;
  for (const [look, mode] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await R(reset); await pf('style', look); await pf('mode', mode);
    for (const [row, sc, cs] of RG) {
      if (sc === 'menu') await menu(); else if (sc === 'mini') { await R(reset); await R(SC.dockMini('paper')); await W(500) } else if (sc === 'dock') { await R(reset); await R(SC.dockOpen('ink')); await W(500) } else await show(sc);
      const got = await J(`(function(){var res=function(prop,t){var e=document.createElement("div");e.style.setProperty(prop,"var("+t+")");ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(prop);e.remove();return v};
        return JSON.stringify(${JSON.stringify(cs)}.map(function(c){var e=ph.querySelector(c[0]);return[c[0],c[1],e?getComputedStyle(e).getPropertyValue(c[1]):"(missing)",res(c[1],c[2])]}))})()`);
      got.forEach(([sel, prop, v, t], k) => { const alt = cs[k][3]; if (look === 'playful' && alt && alt.playful === null) return; rgN++; if (v !== t) rgBad.push(`${look} ${mode} | ${sel} ${prop} ${v} (want ${t})`) });
    }
  }
  await R(reset); await pf('style', 'premium'); await pf('mode', 'light');
  ok(`[reach-guide] every guide part of WHAT 2 (${RG.length} rows of §4), ${rgN} values in Premium and Playful x light and dark (the scope bar): each equals its token as resolved for that profile`, rgBad.length === 0 && rgN > 60, rgBad.slice(0, 8));
  const cm = fs.readFileSync(path.join(__dirname, '..', 'COMPONENT_MAP.md'), 'utf8'), t4 = cm.slice(cm.indexOf('## 4 · The reach test'), cm.indexOf('## 5 ·'));
  const g4 = t4.slice(t4.indexOf('| **The guide**')), rows4 = (g4.match(/^\| [^*|][^|]*\|/gm) || []).map(r => r.slice(2, -1).trim()), miss4 = RG.map(r => r[0]).filter(r => rows4.indexOf(r) < 0);
  ok('[reach-guide] ...§4\'s guide rows name every part read here', miss4.length === 0, miss4);

  // ---------- [cchips]: Ask about the view's suggestions are chips ----------
  await show('view');
  const cc = await J(`(function(){var res=function(prop,t){var e=document.createElement("div");e.style.setProperty(prop,"var("+t+")");ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(prop);e.remove();return v},out=[];
    ph.querySelectorAll("[data-cchip]").forEach(function(c){var row=c.closest(".ts-chiprow__in");row.scrollLeft=Math.max(0,c.offsetLeft-row.offsetLeft-8);var r=c.getBoundingClientRect(),q=ph.getBoundingClientRect().height/ph.offsetHeight,cx=r.left+r.width/2,cy=r.top+r.height/2,cs=getComputedStyle(c),
      hit=[[cx,cy-21.5*q],[cx,cy+21.5*q],[cx-21.5*q,cy],[cx+21.5*q,cy]].map(function(p){var h=document.elementFromPoint(p[0],p[1]);return!!h&&(h===c||c.contains(h))});
      var vis=r.right<=ph.querySelector(".ca-chips").getBoundingClientRect().right+0.5;out.push({k:c.dataset.cchip,chip:c.classList.contains("ts-chip--suggestion"),hit:vis?hit.every(Boolean):null,hits:hit.map(Number).join(""),bg:cs.backgroundColor,ink:cs.color})});
    return JSON.stringify({chips:out,bg:res("background-color","--ts-surface"),ink:res("color","--ts-accent-text")})})()`);
  const ccBad = cc.chips.filter(c => !c.chip || c.hit === false || c.bg !== cc.bg || c.ink !== cc.ink);
  ok(`[cchips] Ask about the view's ${cc.chips.length} suggestions are suggestion chips: a 44 px hit area or more (probed 21.5 px each side), the chip's ground and words`, cc.chips.length === 5 && ccBad.length === 0 && cc.chips.filter(c => c.hit).length >= 4, { ccBad, chips: cc.chips.map(c => c.k + ':' + c.hit + ':' + c.hits), bg: cc.bg, ink: cc.ink });
  /* merge P3.4a2 (the finish): the chips side by side with their words whole (the 48 pt minimum width once let them shrink under their
     words and overlap), and the Ask button's words whole (a full-width Button wraps them; it once cut "Ask about the Ribeira P…") */
  const cw = await J(`(function(){var row=ph.querySelector(".ca-chips .ts-chiprow__in");row.scrollLeft=0;var cs=[].slice.call(row.querySelectorAll("[data-cchip]")),bad=[];
    cs.forEach(function(c,i){var s=c.querySelector("span")||c;if(s.scrollWidth>s.clientWidth+1)bad.push(c.dataset.cchip+" cut "+s.scrollWidth+">"+s.clientWidth);if(i&&c.getBoundingClientRect().left<cs[i-1].getBoundingClientRect().right-.5)bad.push(c.dataset.cchip+" over "+cs[i-1].dataset.cchip)});
    var a=ph.querySelector(".camask .ca-pill"),sp=a&&a.querySelector("span"),ar=a&&a.getBoundingClientRect(),rg=document.createRange();if(sp)rg.selectNodeContents(sp);var tr=sp?rg.getBoundingClientRect():null;
    return JSON.stringify({bad:bad,ask:sp?{text:sp.textContent,cut:sp.scrollWidth>sp.clientWidth+1,inside:tr.left>=ar.left-.5&&tr.right<=ar.right+.5&&tr.top>=ar.top-.5&&tr.bottom<=ar.bottom+.5,h:Math.round(ar.height)}:null})})()`);
  ok('[cchips] ...each suggestion chip shows its words whole, side by side in its scrolling row (none shrunk under its words, none over another)', cw.bad.length === 0, cw.bad);
  ok('[ask-words] Ask about the view\'s Ask button (a main Button, full width) shows its words whole: wrapped inside the button, never cut', !!cw.ask && !cw.ask.cut && cw.ask.inside && /Ribeira Palace$/.test(cw.ask.text), cw.ask);
  await R('ph.querySelector(".ca-chips .ts-chiprow__in").scrollLeft=0;""'); await W(200);
  const before = await R('G.cam.answer+"|"+G.cam.busy');
  const bx = await p.locator('#ph [data-cchip="what"]').boundingBox(); await p.mouse.click(bx.x + bx.width / 2, bx.y + bx.height / 2); await W(900);
  const after = await R('G.cam.answer+"|"+G.cam.busy+"|"+(ph.querySelector(".ca-ans")||{}).textContent');
  ok('[cchips] ...a real tap on "What am I looking at?" asks (the answer area starts answering)', after !== before + '|' && after.split('|').slice(0, 2).join('|') !== before, { before, after: after.slice(0, 120) });

  // ---------- [beat-card]: the beat card floats over the page as a card (merge P3.4a2, the finish) ----------
  /* on the Bubble it lost its floating card's room and depth (the Bubble's thread padding 12 / 16, a 4 px gap, a hairline): it stood 28 px
     shorter with a line of the page cut at its top. Its padding, gap and shadow are the space-4, the space-3 and the overlay elevation,
     each read as resolved for the profile, in Ink (Paper keeps its lit edge) */
  await show('beat');
  const bc = await J(`(function(){var res=function(prop,t){var e=document.createElement("div");e.style.setProperty(prop,"var("+t+")");ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(prop);e.remove();return v};
    var c=ph.querySelector(".gdbeat.ts-bubble");if(!c)return"null";var cs=getComputedStyle(c);
    return JSON.stringify({pad:[cs.paddingTop,cs.paddingLeft],gap:cs.rowGap,shadow:cs.boxShadow,want:{pad:res("padding-top","--ts-space-4"),gap:res("row-gap","--ts-space-3"),shadow:res("box-shadow","--ts-shadow-overlay")},h:Math.round(c.getBoundingClientRect().height)})})()`);
  ok('[beat-card] the beat card (the Bubble, over the page) keeps a floating card\'s room and depth: padding space-4, its parts a space-3 apart, the overlay elevation', !!bc && bc.pad[0] === bc.want.pad && bc.pad[1] === bc.want.pad && bc.gap === bc.want.gap && bc.shadow === bc.want.shadow && bc.shadow !== 'none', bc);

  // ---------- [dock-xl]: the eyebrow at Text XL ----------
  await R(reset); await pf('text', 'xl');
  const xlBad = [], xlSeen = {};
  for (const look of ['ink', 'paper', 'player', 'prompter']) {
    await R(reset); await R(SC.dockOpen(look)); await W(600);
    const e = await J(`(function(){var y=ph.querySelector(".gdock .gd-eye")||ph.querySelector(".gdock .gd-who");if(!y)return JSON.stringify({none:1});var cs=getComputedStyle(y),over=[],rg=document.createRange();rg.selectNodeContents(y);var rs=[].slice.call(rg.getClientRects()).filter(function(q){return q.width>1}),
      r={left:Math.min.apply(null,rs.map(function(q){return q.left})),right:Math.max.apply(null,rs.map(function(q){return q.right})),top:Math.min.apply(null,rs.map(function(q){return q.top})),bottom:Math.max.apply(null,rs.map(function(q){return q.bottom})),height:0};r.height=r.bottom-r.top;
      ph.querySelectorAll(".gdock button,.gdock [role=slider]").forEach(function(c){var q=c.getBoundingClientRect();if(!q.width)return;var w=Math.min(r.right,q.right)-Math.max(r.left,q.left),h=Math.min(r.bottom,q.bottom)-Math.max(r.top,q.top);if(w>1&&h>1)over.push((c.className.baseVal!=null?"":String(c.className).split(" ").filter(function(x){return/^gd-/.test(x)}).join("."))+" "+Math.round(w)+"x"+Math.round(h))});
      var cut=y.scrollWidth>y.clientWidth+1||cs.textOverflow==="ellipsis"&&cs.whiteSpace==="nowrap";return JSON.stringify({text:y.textContent.trim(),over:over,cut:cut,lines:Math.round(r.height/parseFloat(cs.lineHeight||r.height))})})()`);
    xlSeen[look] = e; if (e.none || e.over.length || e.cut) xlBad.push(look + ' ' + JSON.stringify(e));
  }
  await R(reset); await pf('text', 'm');
  ok('[dock-xl] at Text XL the open dock\'s eyebrow, in its four Looks, overlaps no control and is not cut (its words whole)', xlBad.length === 0, { xlBad, xlSeen });

  // ---------- [sicon]: the section icons on uiIcon() ----------
  let secSrc = fs.readFileSync(path.join(SRC, 'card', 'sections.js'), 'utf8'); if (M) secSrc += '\nvar SICON={info:\'<circle cx="12" cy="12" r="9"/>\'};';
  const own = /\bSICON\b|<svg|<path|<circle/.test(secSrc);
  await R(reset);
  const si = await J(`(function(){var it=[].slice.call(ph.querySelectorAll("#navbar .ts-navbar__icon svg, .ts-navbar__icon svg"));var keys=D.card.sections.map(function(s){return s.icon});
    var bad=it.filter(function(s){return!s.classList.contains("ts-icon")}).length,known=keys.filter(function(k){return SECTION_ICONS.indexOf(k)>=0&&!!UI_ICONS[k]}).length;
    var drawn=D.card.sections.filter(function(s){return s.shown!==false}).map(function(s){return sicon(s.icon,18)===uiIcon(s.icon,null,18)});
    return JSON.stringify({n:it.length,bad:bad,keys:keys.length,known:known,same:drawn.every(Boolean),set:SECTION_ICONS.length,inUi:SECTION_ICONS.filter(function(k){return!UI_ICONS[k]})})})()`);
  await R('ui.tab="card";ui.op={};renderEditor();""');
  const picker = await R('var s=D.card.sections[0];ui.sel=ui.sel||{};JSON.stringify(SECTION_ICONS.length)');
  ok('[sicon] card/sections.js holds no glyph set (no SICON, no inline svg / path / circle); every section icon on the card is a uiIcon() icon from UI_ICONS (the nav bar\'s, and sicon() is uiIcon())', !own && si.n >= 4 && si.bad === 0 && si.known === si.keys && si.same && si.inUi.length === 0 && si.set >= 31 && String(si.set) === picker, { own, si, picker });   // round L-DC5: the set grew to 32 icons; the picker offers the whole set, whatever its size

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
