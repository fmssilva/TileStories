// test11n (Playwright + the installed Edge): node tests/test11n.js -> PASS/FAIL per check. Merge round P3.5b2b (calls 33, 35, 36): the
// Editor edits on any option (editor/shell.js's write point, editor/card-tab.js's writes at the scope bar's options), the dimensions
// independent (core/profile.js), Undo naming the options (core/undo.js, editor/shell.js's edUndoLabel), "Filling an empty field"
// (editor/kit.js's bar, core/scope.js's scopeSet) and the ⚠ on empty cells (editor/kit.js's rowWarn and the bar's list, editor/plan.js's
// edFindRow). Real clicks on the bar and the Editor, real keys, real taps on the phone.
// [edit] on Playful · Dark (the bar, real clicks) App › 1.2 › Shadows › Strong lands in that cell only (the other three keep Standard),
//   the phone shows it at once (ts-shadows-strong), one Undo step;
// [undo] the Undo button reads "Undo: Shadows → Strong (Playful · Dark)"; a click on it puts the cell back (the phone Standard), and Redo
//   names the same step; an undeclared change (1.1 › Visit length) reads "Undo" alone;
// [fill] For everyone (the default) fills the empty cells only, never a cell that has a value; Only this option (a real click on the bar)
//   writes the bar's cell alone; a clear (Delete on the control) empties its own cell and is never copied;
// [warn] an emptied cell (Card › Top band on Premium · Explorer) shows the ⚠ on its row, its tooltip naming the options, and the bar's
//   "⚠ 1 empty"; the list names it ("Card layout and top band › Top band", "Premium · Explorer") and its link opens the row with the bar
//   on those options; the phone shows no top band there; filling the cell takes the ⚠ and the count away; the Guide tab's draw with the
//   ⚠ check is within 10 % of the draw without it;
// [indep] a new visitor (and Family, a real tap in Settings) opens on the visitor's defaults: Premium · Classic; Expert is not locked to
//   Deep (Quick by a real click); changing the audience changes neither the style nor the visit length; Settings' Style is Premium ·
//   Playful (no Auto); Mode's visitor default is Phone; 1.1's audience table has no Style nor Visit length rows;
// [names] no lengthLocked, length_locked, style_auto, Style "auto", length follow pick or view-only line left in src/; no audience holds
//   a style or a visit length.
// MUTATE=1: the fill overwrites cells that have a value, an audience (Family) still sets the style, the Undo label leaves the options out:
//   [fill], [indep] and [undo] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barPressed } = require('./bar');
const fs = require('fs'), path = require('path');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(300) };
  const del = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.focus(); await p.keyboard.press('Delete'); await W(300) };
  if (process.env.MUTATE) {
    await R('var _ss=scopeSet;scopeSet=function(pa,v,o){_ss(pa,v,o);if(scopeDims(pa)&&!scopeEmpty(v)&&!(o&&o.fill===false)&&ui.scopeFill!=="one")scopeCells(pa).forEach(function(c){getPath(pa)[c.key]=v})};' +
      'var _po=profileOptions;profileOptions=function(a,b,c,d){var r=_po(a,b,c,d);if(r.audience==="family")r.style="playful";return r};' +
      'var _ul=edUndoLabel;edUndoLabel=function(w,t){return _ul(w,t).replace(/ \\([^)]*\\)$/,"")};""');
    console.log('MUTATION: the fill overwrites cells that have a value; Family sets the style; the Undo label without the options');
  }
  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;LAB.phone.lang=null;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;' +
    'D.wall.theme={};D.wall.langs.opensIn="phone";D.app.defaultAudience="explorer";D.app.defaultLength="classic";' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";ui.scopeHold=null;ui.scopeSettings="move";ui.scopeFill="everyone";ui.scopeEmptyOpen=false;' +
    'pointOpen("painting");goScreen("card",{stop:"half",reset:true});ui.level=1;emit("profileChanged","test");""';
  const open = async (tab, path) => { await R('ui.tab="' + tab + '";ui.op={};(edFindRow("' + path + '")||{fos:[]}).fos.forEach(function(id){ui.op[id]=true});renderAll(true);""'); await W(300) };
  const cls = () => R('[].slice.call(ph.classList).filter(function(c){return/^ts-/.test(c)}).join(" ")');
  const cells = pth => R('JSON.stringify(getPath("' + pth + '"))').then(JSON.parse);
  const undoText = () => R('document.getElementById("undo").textContent');
  await R(reset); await W(400);

  // ---------- [edit] ----------
  const SH = 'D.app.theme.shadows', SHB = '#ed [data-set="@' + SH + '"]';
  await open('app', SH); await bar(p, 'style', 'playful'); await bar(p, 'mode', 'dark');
  const u0 = await R('undoPast.length');
  await tap(SHB + '[data-v="strong"]'); await W(200);
  const c1 = await cells(SH), u1 = await R('undoPast.length');
  ok('[edit] on Playful · Dark (the bar), Shadows › Strong (a real click) lands in that cell only; the other three keep Standard', c1['style:playful|mode:dark'] === 'strong' &&
    ['style:premium|mode:light', 'style:premium|mode:dark', 'style:playful|mode:light'].every(k => c1[k] === 'standard'), c1);
  ok('[edit] the phone shows it at once (ts-shadows-strong, ts-style-playful, ts-mode-dark), one Undo step', /ts-shadows-strong/.test(await cls()) && /ts-style-playful/.test(await cls()) && /ts-mode-dark/.test(await cls()) && u1 === u0 + 1, { u0, u1 });
  ok('[edit] the row shows the cell of the bar\'s options (Strong pressed)', await R('!!ed.querySelector(\'' + SHB.replace('#ed ', '') + '[data-v="strong"][aria-pressed="true"]\')'));

  // ---------- [undo] ----------
  const ut = await undoText(), utitle = await R('document.getElementById("undo").title');
  ok('[undo] the Undo button names the field, the value and the options: "Undo: Shadows → Strong (Playful · Dark)"', ut === '\u21B6 Undo: Shadows \u2192 Strong (Playful \u00B7 Dark)' && /Undo: Shadows → Strong \(Playful · Dark\)/.test(utitle), { ut, utitle });
  await tap('#undo');
  const c2 = await cells(SH);
  ok('[undo] a click on Undo puts the cell back (Standard) and the phone with it', c2['style:playful|mode:dark'] === 'standard' && /ts-shadows-standard/.test(await cls()), c2);
  const rt = await R('document.getElementById("redo").textContent');
  ok('[undo] Redo names the same step', rt === '\u21B7 Redo: Shadows \u2192 Strong (Playful \u00B7 Dark)', rt);
  await R('ui.tab="app";ui.op={"n:1.1":true,"ap:prof":true,"ap:defaults":true};renderEditor();""'); await W(300);
  await tap('#ed [data-set="@D.app.defaultLength"][data-v="deep"]');
  const ut2 = await undoText();
  ok('[undo] an undeclared change (1.1 › Visit length) reads "Undo" alone, as before', ut2 === '\u21B6 Undo', ut2);
  await tap('#undo');

  // ---------- [fill] ----------
  const TB = 'D.card.cardCfg.topBand', TBB = '#ed [data-set="@' + TB + '"]';
  await R(reset); await W(300); await open('card', TB);
  await del(TBB + '[aria-pressed="true"]');
  const f0 = await cells(TB);
  const others = o => Object.keys(o).filter(k => k !== 'style:premium|audience:explorer');
  ok('[fill] a clear (Delete on Top band, Premium · Explorer) empties its own cell only: the five others keep Fade (never copied)', f0['style:premium|audience:explorer'] === '' && others(f0).every(k => f0[k] === 'fade'), f0);
  await bar(p, 'style', 'playful'); await bar(p, 'audience', 'expert'); await open('card', TB);
  await tap(TBB + '[data-v="glass"]');
  const f1 = await cells(TB);
  ok('[fill] For everyone (the default): Glass on Playful · Expert also fills the empty cell (Premium · Explorer), never a cell that has a value',
    f1['style:playful|audience:expert'] === 'glass' && f1['style:premium|audience:explorer'] === 'glass' && Object.keys(f1).filter(k => f1[k] === 'fade').length === 4, f1);
  await tap('#ed [data-set="@' + TB + '"][data-v="fade"]');   // Playful · Expert back on Fade (a value: nothing empty to fill)
  await bar(p, 'style', 'premium'); await bar(p, 'audience', 'explorer'); await open('card', TB);
  await del(TBB + '[aria-pressed="true"]');
  await tap('#pbar [data-pffill="one"]');
  await bar(p, 'style', 'playful'); await bar(p, 'audience', 'family'); await open('card', TB);
  await tap(TBB + '[data-v="glass"]');
  const f2 = await cells(TB);
  ok('[fill] Only this option (a real click on the bar): Glass on Playful · Family writes that cell alone; Premium · Explorer stays empty',
    f2['style:playful|audience:family'] === 'glass' && f2['style:premium|audience:explorer'] === '' && (await R('ui.scopeFill')) === 'one', f2);
  await tap('#pbar [data-pffill="everyone"]');
  const fillRow = await R('var g=document.querySelector("#pbar [data-pgrp=fill]");JSON.stringify([g&&g.querySelector(".pl").textContent,[].map.call(g?g.querySelectorAll("button"):[],function(x){return x.textContent+(x.getAttribute("aria-pressed")==="true"?"*":"")})])');
  ok('[fill] the row "Filling an empty field": For everyone (the default, pressed again) / Only this option', fillRow === JSON.stringify(['Filling an empty field', ['For everyone*', 'Only this option']]), fillRow);

  // ---------- [warn] ----------
  await bar(p, 'style', 'premium'); await bar(p, 'audience', 'explorer'); await open('card', TB);
  const wr = await R('var c=ed.querySelector(\'[data-set="@' + TB + '"]\'),r=c&&c.closest(".row"),w=r&&r.querySelector(".rwarn");JSON.stringify([!!w,w?w.title:"",w?w.tagName:"",!!(w&&w.closest("button"))])');
  const [hasW, wTip, wTag, wBtn] = JSON.parse(wr);
  ok('[warn] the emptied cell (Premium · Explorer) shows the ⚠ on its row, passive (no button), its tooltip naming the options', hasW && /Premium · Explorer/.test(wTip) && wTag === 'SPAN' && !wBtn, wTip);
  ok('[warn] no row of a filled cell shows a ⚠ (only Top band\'s row here)', (await R('ed.querySelectorAll(".rwarn").length')) === 1);
  const pressed = await R('ed.querySelectorAll(\'[data-set="@' + TB + '"][aria-pressed="true"]\').length');
  ok('[warn] the empty cell\'s row has nothing pressed', pressed === 0, pressed);
  // the card at Full, scrolled past the hero: the top bar shows the band of the cell (Fade), or nothing when the cell is empty
  const bandNow = async () => { await R('closeOverlays();goScreen("card",{stop:"full",reset:true});renderPhone(false);""'); await W(300); await R('scr.scrollTop=900;scr.dispatchEvent(new Event("scroll"));""'); await W(300);
    return R('[].filter.call(ph.querySelectorAll(".ts-topbar"),function(t){return getComputedStyle(t).visibility!=="hidden"}).map(function(t){return t.className}).join(" ")') };
  const band = await bandNow(), bandBg = await R('var t=ph.querySelector(".ts-topbar--compact");t?getComputedStyle(t).backgroundImage:"?"');
  ok('[warn] the phone shows nothing there: the top bar past the hero has no band of the cell (no band-fade, no band-glass)', /ts-topbar--compact/.test(band) && !/band-(fade|glass)/.test(band), band);
  const cnt = await R('var e=document.querySelector("#pbar [data-pfempty]");e?e.textContent:""');
  ok('[warn] the bar counts it: "⚠ 1 empty"', cnt === '\u26A0 1 empty', cnt);
  await bar(p, 'style', 'playful'); await bar(p, 'audience', 'family'); await R('ui.tab="app";ui.op={};renderAll(true);""'); await W(200);
  await tap('#pbar [data-pfempty]');
  const list = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar .pempties__row"),function(r){return[r.querySelector(".pempties__f").textContent,r.querySelector(".pempties__o").textContent]}))');
  ok('[warn] the list names the cell by its field and options: "Card layout and top band › Top band", "Premium · Explorer"', list === JSON.stringify([['Card layout and top band \u203A Top band', 'Premium \u00B7 Explorer']]), list);
  await tap('#pbar [data-pfgo="0"]'); await W(300);
  const went = await R('var c=ed.querySelector(\'[data-set="@' + TB + '"]\'),r=c&&c.closest(".row");JSON.stringify([ui.tab,!!r,!!(r&&r.classList.contains("row--found")),r?Math.round(r.getBoundingClientRect().top):-1,innerHeight])');
  const [wTab, wRow, wFound, wTop, wH] = JSON.parse(went), pr = await barPressed(p);
  ok('[warn] its link opens the row (the Detail Card tab, the row marked and in view) with the bar on Premium · Explorer', wTab === 'card' && wRow && wFound && wTop >= 0 && wTop < wH && pr.indexOf('style|premium') >= 0 && pr.indexOf('audience|explorer') >= 0, { went, pr });
  await tap(TBB + '[data-v="fade"]');
  const noWarn = (await R('ed.querySelectorAll(".rwarn").length')) === 0 && (await R('!document.querySelector("#pbar [data-pfempty]")')), band2 = await bandNow(),
    bandBg2 = await R('var t=ph.querySelector(".ts-topbar--compact");t?getComputedStyle(t).backgroundImage:"?"'), layers = s => (s.match(/gradient/g) || []).length;
  ok('[warn] filling it (Fade, a real click) takes the ⚠ and the count away, and the phone\'s band is back (its fade painted over the bar)', noWarn && /band-fade/.test(band2) && layers(bandBg2) > layers(bandBg), { band2, layers: [layers(bandBg), layers(bandBg2)] });
  // the draw's budget: the Guide tab with the ⚠ check against the same draw without it (median of 7, after a warm-up)
  const tm = JSON.parse(await R('ui.tab="guide";ui.level=9;ui.op={};var med=function(){var a=[];for(var i=0;i<8;i++){var t=performance.now();edDraw("guide");a.push(performance.now()-t)}a.shift();a.sort(function(x,y){return x-y});return a[3]};' +
    'var withW=med(),keep=rowWarn;rowWarn=function(){return""};var without=med();rowWarn=keep;var withW2=med();ui.level=1;renderEditor();JSON.stringify([Math.min(withW,withW2),without])'));
  ok('[warn] the Guide tab\'s draw with the ⚠ check stays within 10 % of the draw without it', tm[0] <= tm[1] * 1.10, { withWarn: Math.round(tm[0]), without: Math.round(tm[1]), ratio: +(tm[0] / tm[1]).toFixed(3) });

  // ---------- [indep] ----------
  await R(reset); await W(300);
  const d0 = await R('JSON.stringify([profileDefaults().style,profileDefaults().mode,profileDefaults().length,D.app.theme.mode])');
  ok('[indep] a new visitor opens on the visitor\'s defaults: Premium, Mode Phone (call 36 a), Classic', d0 === JSON.stringify(['premium', 'phone', 'classic', 'follow']), d0);
  await R('var c=[].filter.call(ph.querySelectorAll("[data-act=cardsettings]"),function(i){return i.getClientRects().length&&getComputedStyle(i.closest(".ts-topbar")).visibility!=="hidden"})[0];c&&c.setAttribute("data-t11n","set");""');
  await tap('#ph [data-t11n="set"]'); await tap('#ph .vset [data-prof="audience|family"]');
  const fam = await R('JSON.stringify(profileDims(P.profile))');
  ok('[indep] Settings › Family (a real tap): Family opens Premium · Classic, the phone Premium', JSON.parse(fam).audience === 'family' && JSON.parse(fam).style === 'premium' && JSON.parse(fam).length === 'classic' && /ts-style-premium/.test(await cls()), fam);
  const sty = await R('JSON.stringify([].map.call(ph.querySelectorAll(".vset [data-prof^=\\"style|\\"]"),function(e){return e.dataset.prof.split("|")[1]+":"+e.textContent.trim()}))');
  ok('[indep] Settings\' Style is Premium · Playful, no Auto', sty === JSON.stringify(['premium:Premium', 'playful:Playful']), sty);
  await R('closeOverlays();renderPhone(true);""');
  await bar(p, 'audience', 'expert');
  const lgOff = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar [data-pgrp=length] button"),function(b){return b.disabled}))');
  await bar(p, 'length', 'quick');
  ok('[indep] Expert is not locked to Deep: Visit length › Quick (a real click) holds, none disabled, no lock tag', (await R('lengthNow()')) === 'quick' && lgOff === '[false,false,false]' && !(await R('!!document.querySelector("#pbar .plock")')), lgOff);
  await bar(p, 'style', 'playful'); await bar(p, 'audience', 'family');
  const after = JSON.parse(await R('JSON.stringify(profileDims(P.profile))'));
  await bar(p, 'audience', 'explorer');
  const after2 = JSON.parse(await R('JSON.stringify(profileDims(P.profile))'));
  ok('[indep] changing the audience changes neither the style nor the visit length (Playful · Quick through Expert, Family, Explorer)', after.style === 'playful' && after.length === 'quick' && after2.style === 'playful' && after2.length === 'quick', { after, after2 });
  await bar(p, 'style', 'premium'); await bar(p, 'audience', 'family');
  const fam2 = JSON.parse(await R('JSON.stringify(profileDims(P.profile))'));
  ok('[indep] Family on Premium stays Premium (the audience never picks a style)', fam2.style === 'premium' && /ts-style-premium/.test(await cls()), fam2);
  ok('[indep] no "· Family\'s" follow tag on the bar', !(await R('/Family\'s/.test(document.getElementById("pbar").textContent)')));
  await R('ui.tab="app";ui.op={"n:1.1":true,"ap:prof":true,"s8look":true};renderEditor();""'); await W(300);
  const audRows = await R('JSON.stringify([].map.call(ed.querySelectorAll(\'[data-fo="s8look"] .tbl tbody tr td:first-child\'),function(t){return t.textContent}))');
  ok('[indep] 1.1\'s audience table has no Style ("The theme it opens in") nor Visit length row', audRows.indexOf('Age band') >= 0 && !/theme it opens|visit length/i.test(audRows), audRows);

  // ---------- [names] ----------
  const SRC = path.join(__dirname, '..', 'src'), files = []; (function walk(d) { fs.readdirSync(d).forEach(f => { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) walk(q); else if (/\.(js|css)$/.test(f)) files.push(q) }) })(SRC);
  const pats = [/lengthLocked/, /length_locked/, /style_auto/, /style:"auto"/, /\.style!=="auto"/, /P\.profile\.length=""/, /View only/, /data-viewonly/, /edViewOnly/, /ed--viewonly/, /ED_VIEW_FREE/, /data-pfback/, /profileOffDefaults/, /profileToDefaults/, /barOff\(/], hits = [];
  files.forEach(f => { const s = fs.readFileSync(f, 'utf8'); pats.forEach(r => { if (r.test(s)) hits.push(path.relative(SRC, f) + ' ' + r) }) });
  ok('[names] no lengthLocked, length_locked, style_auto, Style "auto", length follow pick or view-only line left in src/', hits.length === 0, hits);
  const aud = await R('JSON.stringify(Object.keys(D.app.audiences).filter(function(a){var A=D.app.audiences[a];return"style"in A||"length"in A}))');
  ok('[names] no audience holds a style or a visit length', aud === '[]', aud);

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
