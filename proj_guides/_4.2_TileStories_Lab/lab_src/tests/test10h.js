// test10h (Playwright + the installed Edge): node test10h.js -> PASS/FAIL per check. Merge round P1b.1: the one dark mode and the
// theme's picks, by real clicks (core/theme.js, editor/app-tab.js, phone/redraw.js, phone/settings.js).
// [mode] the visitor's Settings › Dark (real taps on the card's chrome, then Dark): the phone's mode class swaps and nothing else of its
//   theme classes; its ground (W's App dark, call 10) and ink; Light again; the scope bar's Mode does the same (Dark, then Light);
//   a visitor choice takes no Undo step; App › 1.1 › The visitor's defaults › Mode = Dark (a real click) starts the phone dark (the
//   preview moves onto the new default), one Undo step, and Undo puts it back on Light;
// [one] one switch: no element carries the old "dark" class, no stylesheet rule keys on .dark / .cv.dark / #ph.dark, P has no dark,
//   the card has no mode, accent or roundness of its own, no style but the theme's sets a --ts-* token, every Editor preview (.cv)
//   is a marked root in the phone's mode;
// [look] App › 1.1 › The visitor's defaults › Theme a visitor starts on = Playful (a real click): the phone's style class (Balloons), its rounded titles (Fredoka), its picks (marigold, round) reach
//   the phone; Undo (the top bar's button) returns Premium, Fraunces and heritage; Redo Playful again;
// [accent] App › Accent = Garden (a swatch, a real click): the Story block's Open Row in Unity's garden; Undo returns heritage;
// [knobs] App › Roundness = Sharp, Density = Compact (real clicks): the card's pictures' corners and Explore's gaps change as the table says.
// [tabs] (V7a) 1.2 Styles: the Balloons tab moves the scope bar to Playful (the phone in Balloons), Light ‖ Dark is the bar's Mode, an
//   edit lands in that Theme and mode's cell alone; Materials shows its pane; a style no Theme uses opens read only and moves nothing;
//   1.1 › Themes › Premium = Balloons (a real pick) draws Premium in Balloons, one Undo step.
// [index] (V7a) the App tab's 1.2 nodes in the index's order and names: Tokens, Elements, Components, Panels, Effect defaults, Page templates,
//   Materials, Effects, Lab tools; no Glass or Block cards row anywhere in the Editor.
// MUTATE=1: the mode never leaves light, the wall's picks are ignored, one module keeps a dark rule of its own and a style's tab finds no
//   Theme: [mode], [one], [look], [accent], [knobs] and [tabs] turn red.
const { chromium, labUrl } = require('./pw');
const { bar } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(350) };
  if (process.env.MUTATE) {
    await R('themeMode=function(){return"light"};themePicks=function(){return{style:"premium",accent:"heritage",roundness:"soft",density:"comfortable",glass:"blur",motion:"follow"}};var st=document.createElement("style");st.textContent=".dark .sec{color:#F00}";document.head.appendChild(st);""');
    console.log('MUTATION: the mode never leaves light, the wall\'s picks ignored, a module\'s own .dark rule, a style\'s tab finds no Theme, 1.2 named Design system');
  }
  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";P.profile.mode="phone";P.profile.motion="phone";' +
    'D.wall.theme={};Object.assign(D.app.theme,{mode:"light",theme:"premium"});SCOPE_KNOB_SLOTS.forEach(function(k){D.app.theme[k]=scopeFull("D.app.theme."+k,function(c){return themeOwn(c.theme,k)})});scopeExpandAll();applyTokens();pointOpen("painting");goScreen("main",{stop:"half",reset:true});ui.tab="app";ui.level=9;ui.op={};renderAll(false);undoPast.length=0;undoFuture.length=0;emit("undo.changed");""';
  await R(reset); await W(500);
  const cls = el => R(`[].slice.call((${el}).classList).filter(function(c){return/^ts-/.test(c)}).join(" ")`);
  const look = () => R('var c=getComputedStyle(ph),s=getComputedStyle(scr);JSON.stringify({bg:s.backgroundColor==="rgba(0, 0, 0, 0)"?c.backgroundColor:s.backgroundColor,ink:c.color})').then(JSON.parse);

  // ---------- [mode] the visitor's Settings, by real taps ----------
  const c0 = await cls('ph'), l0 = await look();
  await R('if(ui.view==="main"&&ui.stop!=="closed"&&ui.stop!=="peek"){sheetTo("peek");renderPhone(false)}var c=ph.querySelector(".mn-tbtns [data-maintop=settings]");c&&c.setAttribute("data-t10h","set");""');
  await tap('#ph [data-t10h="set"]'); await tap('#ph [data-prof="mode|dark"]');
  const c1 = await cls('ph'), l1 = await look(), steps1 = await R('undoPast.length');
  const diff = (a, b) => { const A = a.split(' '), B = b.split(' '); return { gone: A.filter(x => !B.includes(x)), came: B.filter(x => !A.includes(x)) } };
  const d1 = diff(c0, c1);
  ok('[mode] Settings › Dark (real taps): one class swapped on the phone (ts-mode-light -> ts-mode-dark), the other theme classes kept', JSON.stringify(d1) === '{"gone":["ts-mode-light"],"came":["ts-mode-dark"]}', { c0, c1 });
  ok('[mode] ...the phone on the dark tokens: the ground sheet-open #1C1A17 (W\'s App dark, call 10), the ink #F6F1E8 (it was #F8F6F2 / #14110D)', l1.ink === 'rgb(246, 241, 232)' && l0.ink === 'rgb(20, 17, 13)' && /rgb\(28, 26, 23\)/.test(l1.bg) && /rgb\(248, 246, 242\)/.test(l0.bg), { l0, l1 });
  ok('[mode] ...a visitor\'s choice: P.profile.mode, no Undo step', (await R('P.profile.mode')) === 'dark' && steps1 === 0, steps1);
  await tap('#ph [data-prof="mode|light"]');
  ok('[mode] Settings › Light: light again (the same classes as before)', (await cls('ph')) === c0, await cls('ph'));
  await R('closeOverlays();P.profile.mode="phone";emit("profileChanged","mode");renderPhone(true);""'); await W(300);
  await bar(p, 'mode', 'dark'); const c2 = await cls('ph'); await bar(p, 'mode', 'light'); const c3 = await cls('ph');
  ok('[mode] the scope bar\'s Mode (the one profile, above the Editor): Dark, then Light, the same one class', JSON.stringify(diff(c0, c2)) === JSON.stringify(d1) && c3 === c0, { c2, c3 });
  await R('P.profile.mode="phone";renderAll(true);""'); await W(300);
  await tap('#ed [data-set="@D.app.theme.mode"][data-v="dark"]');
  ok('[mode] App › 1.1 › The visitor\'s defaults › Mode = Dark (a real click): the phone starts dark; one Undo step', (await cls('ph')).indexOf('ts-mode-dark') >= 0 && (await R('undoPast.length')) === 1, await cls('ph'));
  await tap('#undo'); ok('[mode] ...Undo: light again', (await cls('ph')).indexOf('ts-mode-light') >= 0, await cls('ph'));

  // ---------- [one] one switch ----------
  const one = JSON.parse(await R(`(function(){var rules=[];[].forEach.call(document.styleSheets,function(s){var rs;try{rs=s.cssRules}catch(e){return}
    (function walk(list){[].forEach.call(list,function(r){if(r.cssRules&&!r.selectorText)walk(r.cssRules);if(r.selectorText&&/(^|[\\s,>+~])\\.dark\\b|\\.cv\\.dark|#ph\\.dark/.test(r.selectorText))rules.push(r.selectorText.slice(0,80))})})(rs)});
    var tokenSetters=0;[].forEach.call(document.styleSheets,function(s){if(s.ownerNode&&s.ownerNode.id==="ts-theme")return;var rs;try{rs=s.cssRules}catch(e){return}
      (function walk(list){[].forEach.call(list,function(r){if(r.cssRules&&!r.selectorText)walk(r.cssRules);if(r.style)for(var i=0;i<r.style.length;i++)if(/^--ts-/.test(r.style[i])&&!/^--ts-safe-/.test(r.style[i])&&!/^\\s*var\\(--ts-/.test(r.style.getPropertyValue(r.style[i])))tokenSetters++})})(rs)});
    [].forEach.call(document.querySelectorAll("[style]"),function(e){for(var i=0;i<e.style.length;i++)if(/^--ts-/.test(e.style[i])&&!/^--ts-safe-/.test(e.style[i])&&!/^\\s*var\\(--ts-/.test(e.style.getPropertyValue(e.style[i])))tokenSetters++});
    var cvs=[].slice.call(ed.querySelectorAll(".cv")),mode="ts-mode-"+themeMode();
    return JSON.stringify({darkEls:document.querySelectorAll(".dark").length,rules:rules,pDark:"dark" in P,card:["mode","accent","round"].filter(function(k){return k in D.card.cardCfg}),motionLevel:"motionLevel" in D.card,tokenSetters:tokenSetters,
      cvs:cvs.length,cvsMarked:cvs.filter(function(c){return c.classList.contains("ts-app")&&c.classList.contains(mode)}).length})})()`));
  ok('[one] no element with the old "dark" class, no rule keyed on .dark / .cv.dark / #ph.dark', one.darkEls === 0 && one.rules.length === 0, one.rules.slice(0, 5));
  ok('[one] no P.dark; the card has no mode, accent or roundness of its own, no motion level; no rule but the theme\'s gives a --ts-* token a value (a material re-pointing its ink, V7a, and the device\'s insets apart)', !one.pDark && one.card.length === 0 && !one.motionLevel && one.tokenSetters === 0, one);
  await R('ui.tab="card";renderEditor();P.profile.mode="dark";emit("profileChanged","mode");modeInPlace();""'); await W(300);
  const pv = JSON.parse(await R('var cvs=[].slice.call(ed.querySelectorAll(".cv"));JSON.stringify({n:cvs.length,dark:cvs.filter(function(c){return c.classList.contains("ts-app")&&c.classList.contains("ts-mode-dark")}).length})'));
  ok('[one] every Editor preview (.cv) is a marked root and swaps to dark with the phone', pv.n > 20 && pv.dark === pv.n, pv);
  await R('P.profile.mode="phone";emit("profileChanged","mode");ui.tab="app";renderAll(false);""'); await W(300);

  // ---------- [look] App › Look = Playful, Undo, Redo ----------
  const titleFont = () => R('var t=scr.querySelector(".hero h2, .hero .w h2, .el-title, h2");t?getComputedStyle(t).fontFamily:""');
  const accentNow = () => R('getComputedStyle(ph).getPropertyValue("--ts-accent").trim()');
  const f0 = await titleFont();
  await R('ui.tab="app";ui.op=Object.assign(ui.op||{},{"ap:prof":true,"ap:defaults":true});renderEditor();""'); await W(300);
  await tap('#ed [data-set="@D.app.theme.theme"][data-v="playful"]');
  const pl = { cls: await cls('ph'), font: await titleFont(), acc: await accentNow() };
  ok('[look] App › 1.1 › Theme a visitor starts on = Playful (a real click): the phone\'s style class (Balloons) and its picks (marigold, round); no Glass knob class', /ts-style-balloons/.test(pl.cls) && /ts-accent-marigold/.test(pl.cls) && /ts-roundness-round/.test(pl.cls) && !/ts-glass-|ts-cards-/.test(pl.cls), pl.cls);
  ok('[look] ...its rounded titles (Fredoka) and the marigold accent (#FFB14A, V7d) on the phone', /Fredoka/.test(pl.font) && /Fraunces/.test(f0) && pl.acc === 'rgb(255, 177, 74)', [f0, pl.font, pl.acc]);
  await tap('#undo');
  const un = { cls: await cls('ph'), font: await titleFont(), acc: await accentNow() };
  ok('[look] ...Undo (the top bar): Premium, Fraunces and heritage (#1E3A8A) again', /ts-style-glass/.test(un.cls) && /ts-accent-heritage/.test(un.cls) && /Fraunces/.test(un.font) && un.acc === 'rgb(30, 58, 138)', un);
  await tap('#redo'); ok('[look] ...Redo: Playful again', /ts-style-balloons/.test(await cls('ph')), await cls('ph'));
  await tap('#undo');

  // ---------- [accent] App › Accent = Garden ----------
  await R('sheetTo("full");renderPhone(false);""'); await W(300);
  const openRow = () => R('var s=blockAt("story"),e=s&&scr.querySelector(s.sel.split("|")[0]+" .ts-openrow");e?getComputedStyle(e).color:"none"');
  const a0 = await openRow();
  await tap('#ed [data-set="@D.app.theme.accent"][data-v="garden"]');
  const a1 = await openRow();
  ok('[accent] App › Accent = Garden (a swatch, a real click): the Story block\'s Open Row in Unity\'s garden (#174F33), heritage before', a0 === 'rgb(30, 58, 138)' && a1 === 'rgb(23, 79, 51)', [a0, a1]);
  await tap('#undo'); ok('[accent] ...Undo: heritage again', (await openRow()) === 'rgb(30, 58, 138)', await openRow());

  // ---------- [knobs] roundness, density, glass ----------
  const rad = () => R('var e=scr.querySelector(".fr");e?getComputedStyle(e).borderTopLeftRadius:"none"');
  const r0 = await rad(); await tap('#ed [data-set="@D.app.theme.roundness"][data-v="sharp"]'); const r1 = await rad();
  ok('[knobs] Roundness = Sharp: the card\'s pictures\' corners change', r0 !== r1 && r1 !== 'none' && /ts-roundness-sharp/.test(await cls('ph')), [r0, r1]);
  await R('goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300);
  const gap = () => R('var e=scr.querySelector(".xp .ts-list");e?getComputedStyle(e).paddingLeft:"none"');
  const g0 = await gap(); await tap('#ed [data-set="@D.app.theme.density"][data-v="compact"]'); await R('goScreen("explore",{stop:"closed"});renderPhone(false);""'); await W(300); const g1 = await gap();
  ok('[knobs] Density = Compact: Explore\'s list one step tighter (its side padding --ts-space-4: 16 px -> 12 px)', g0 === '16px' && g1 === '12px', [g0, g1]);
  await tap('#undo'); await tap('#undo'); await R('goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(300);
  const glass = () => R('var e=ph.querySelector(".mn-searchp");e?getComputedStyle(e).backgroundColor+" | "+getComputedStyle(e).backdropFilter:"none"');
  void glass;

  // ---------- [tabs] 1.2 Styles (V7a) ----------
  if (process.env.MUTATE) await R('appThemeUsing=function(){return""};edNode("1.2").title="Design system";""');
  await R('P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","test");ui.tab="app";ui.level=1;ui.stylesPane="style";ui.stylesTab="";ui.op=Object.assign(ui.op||{},{"n:1.2":true,"n:1.2.1":true,"ap:look":true});renderAll(false);""'); await W(400);
  const st0 = await R('P.profile.theme+"|"+P.profile.mode'); await tap('#ed [data-edtab="style:balloons"]');
  const tb = { prof: await R('P.profile.theme'), cls: await cls('ph'), on: await R('var b=ed.querySelector(\'[data-edtab="style:balloons"]\');b?b.getAttribute("aria-pressed"):"none"') };
  ok('[tabs] 1.2 Styles › Balloons (a real click): the scope bar moves to Playful, the phone draws Balloons, its tab pressed', st0 === 'premium|light' && tb.prof === 'playful' && /ts-style-balloons/.test(tb.cls) && tb.on === 'true', [st0, tb]);
  await tap('#ed [data-edmode="dark"]'); await W(300);
  ok('[tabs] ...Light ‖ Dark = Dark: the scope bar\'s Mode, the phone dark', (await R('P.profile.mode')) === 'dark' && /ts-mode-dark/.test(await cls('ph')), await R('P.profile.mode'));
  const n0 = await R('undoPast.length'); await R('ui.op=Object.assign(ui.op,{"n:1.2.1":true,"ap:look":true});renderEditor();""'); await W(300);
  await tap('#ed [data-set="@D.app.theme.roundness"][data-v="sharp"]');
  const cells = JSON.parse(await R('JSON.stringify(D.app.theme.roundness)'));
  ok('[tabs] ...Tokens › Roundness = Sharp lands in Playful · Dark alone (Premium light keeps Soft, Playful light Round), one Undo step', cells['theme:playful|mode:dark'] === 'sharp' && cells['theme:premium|mode:light'] === 'soft' && cells['theme:playful|mode:light'] === 'round' && (await R('undoPast.length')) === n0 + 1, cells);
  await tap('#undo'); await tap('#ed [data-edtab="pane:materials"]');
  const pane = await R('var m=ed.querySelector(\'[data-pane="materials"]\'),s=ed.querySelector(\'[data-pane="style"]\');JSON.stringify({m:m?!m.hidden:null,s:s?!s.hidden:null,mat:!!ed.querySelector(\'[data-fo="ap:mat"]\')})').then(JSON.parse);
  ok('[tabs] ...Materials (a real click): its pane shows (the materials registry), the style\'s pane hidden', pane.m === true && pane.s === false && pane.mat, pane);
  await R('D.app.themes.playful="glass";emit("configChanged");ui.stylesPane="style";renderAll(false);""'); await W(300);
  const before = await R('P.profile.theme'); await tap('#ed [data-edtab="style:balloons"]');
  const ro = await R('var s=ed.querySelector(\'[data-pane="style"]\');JSON.stringify({ro:!!s&&s.classList.contains("edpane--ro"),own:!!(s&&s.querySelector("[data-style-own]")),ctl:s?s.querySelectorAll("[data-style-own] input,[data-style-own] select,[data-style-own] [data-set],[data-style-own] [data-sel]").length:-1,theme:P.profile.theme})').then(JSON.parse);
  ok('[tabs] ...a style no Theme uses (both Themes on Glass): its tab opens read only (its own values, no control: V7b) and moves nothing', ro.ro && ro.own && ro.ctl === 0 && ro.theme === before, ro);
  await R('D.app.themes.playful="balloons";emit("configChanged");ui.stylesTab="";P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","test");ui.op=Object.assign(ui.op,{"ap:prof":true,"ap:themes":true});renderAll(false);""'); await W(300);
  const u0 = await R('undoPast.length'); await p.selectOption('#ed select[data-sel="@D.app.themes.premium"]', 'balloons'); await W(400);
  const th = { cls: await cls('ph'), v: await R('D.app.themes.premium'), u: await R('undoPast.length') };
  ok('[tabs] 1.1 › Themes › Premium = Balloons (a real pick): Premium draws in Balloons, one Undo step', th.v === 'balloons' && /ts-style-balloons/.test(th.cls) && th.u === u0 + 1, th);
  await tap('#undo'); ok('[tabs] ...Undo: Premium in Glass again', (await R('D.app.themes.premium')) === 'glass' && /ts-style-glass/.test(await cls('ph')), await cls('ph'));

  // ---------- [index] the App tab's 1.2 (V7a) ----------
  const ix = await R('JSON.stringify({kids:ED_NODES.filter(function(n){return n.parent==="1.2"}).map(function(n){return n.title}),gone:ed.textContent.indexOf("Block cards")<0&&!ed.querySelector(\'[data-set="@D.app.theme.glass"],[data-set="@D.app.theme.cards"]\'),name:edNode("1.2").title})').then(JSON.parse);
  ok('[index] App › 1.2 Styles: Tokens, Elements, Components, Panels, Effect defaults, Page templates, Materials, Effects, Lab tools (the index\'s names); no Glass or Block cards row', ix.name === 'Styles' && ix.kids.join('|') === 'Tokens|Elements|Components|Panels|Effect defaults|Page templates|Materials|Effects|Lab tools' && ix.gone, ix);

  ok('No page errors', errs.length === 0, errs.slice(0, 5));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
