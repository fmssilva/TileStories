// test11u (Playwright + the installed Edge): node tests/test11u.js -> PASS/FAIL per check. Merge round P3.5b8 (call 46 c): "varies", the
// passive mark after a declared row's label when its field holds different values across the options it varies by (editor/kit.js:
// row()'s rowVaries from the control's path, kVariesCells, kVaries; a word's box: kWordVariesCells, by Audience only). Real clicks on
// the scope bar and the Editor, real keys.
// [varies] a design option (App › 1.2 › Chip › Selected) with every cell the same (Tint) has no mark; Fill clicked with the bar on
//   Playful brings "varies" back on Premium too, passive (a span, no button), its tooltip naming the options and both values (Tint,
//   Fill); its own look (.rvaries), never the scope slot's .sct;
// [varies] a word (7.4 › The quiz promise's Says, a table cell): the same words for Expert and Fun, differing only between EN and PT:
//   no mark on EN nor on PT; its Fun line typed differently (real keys, the bar on Fun) marks it on Expert too, the tooltip naming
//   both audiences' words, Expert's cell untouched;
// [varies] 7.3 › At most a tour with every visit length 3: no mark; → on its slider with the bar on Quick (a real key) writes Quick's
//   cell (4) and marks the row, on Classic too, its tooltip "Quick: 4"; ← back to 3 clears the mark;
// [varies] one mark a row: Talkativeness' The pace marks itself from its path (its hand-passed mark gone), The ratio passes its 6
//   paths (one mark, its tooltip naming "App, At the start");
// [cost] on each tab (level 9, every foldout open) the mark's own time inside the draw is at most 10 % of it (or 2 ms).
// MUTATE=1: the mark ignores the cells (always shown) and a word counts its languages: [varies] turns red.
const { chromium, labUrl } = require('./pw');
const { bar } = require('./bar');
const fs = require('fs'), path = require('path');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(300) };
  if (process.env.MUTATE) {
    await R('kVariesCells=function(pa){return scopeDims(pa)&&scopeTable(pa)!==undefined?scopeCells(pa):null};' +
      'kWordVariesCells=function(w,l){if(!w||typeof w!=="object")return null;var out=[],seen={};Object.keys(w).forEach(function(k){if(k.indexOf("|")<0)return;var t=String(w[k]==null?"":w[k]).trim();out.push({audience:k.split("|")[1],text:t});seen[t]=1});return out.length>1&&Object.keys(seen).length>1?out:null};""');
    console.log('MUTATION: the mark ignores the cells (always shown); a word counts its languages');
  }
  const reset = 'if(G.on)stopTour();gdStop("test");closeOverlays();LAB.previewBar=false;LAB.phone.lang=null;D.guidance.on=false;P.guide.mute=true;P.introSeen=true;LAB.rowDemo=false;' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";P.profile.lang="en";ui.scopeHold=null;ui.scopeSettings="move";ui.scopeFill="everyone";' +
    'pointOpen("painting");goScreen("card",{stop:"half",reset:true});ui.level=1;emit("profileChanged","test");""';
  const open = async pth => { await R('ui.level=1;ui.op={};var r=edFindRow("' + pth + '");ui.tab=r.tab;r.fos.forEach(function(id){ui.op[id]=true});renderAll(true);""'); await W(300) };
  // the mark on the row of a control (sel): [text, title, tag, inside a button, its classes]; null when the row has none
  const markOf = sel => R(`(function(){var c=ed.querySelector('${sel}'),r=c&&c.closest(".row,td"),m=r&&r.querySelector("[data-varies]");return JSON.stringify(m?[m.textContent,m.title,m.tagName,!!m.closest("button")||m.hasAttribute("role"),m.className]:null)})()`).then(JSON.parse);
  await R(reset); await W(400);

  // ---------- [varies] a design option ----------
  const CS = 'D.app.components.chip.selected', CSB = '#ed [data-set="@' + CS + '"]';
  await R(CS.replace(/^/, '') + '=scopeFull("' + CS + '","tint");""');
  await bar(p, 'style', 'premium'); await bar(p, 'mode', 'light'); await open(CS);
  const m0 = await markOf(CSB);
  ok('[varies] App › 1.2 › Chip › Selected with every cell Tint: no mark', m0 === null, m0);
  await bar(p, 'style', 'playful'); await tap(CSB + '[data-v="fill"]');
  const c1 = await R('JSON.stringify(getPath("' + CS + '"))').then(JSON.parse), mP = await markOf(CSB);
  await bar(p, 'style', 'premium');
  const m1 = await markOf(CSB);
  ok('[varies] Fill clicked on Playful · Light (the bar) writes that cell only, and the row is marked "varies" there and back on Premium', c1['style:playful|mode:light'] === 'fill' && c1['style:premium|mode:light'] === 'tint' &&
    !!mP && !!m1 && m1[0] === 'varies', { c1, mP, m1 });
  ok('[varies] passive (a span, no button), its own look (.rvaries, not the scope slot\'s .sct); the tooltip names the options and both values in the row\'s words',
    !!m1 && m1[2] === 'SPAN' && !m1[3] && /\brvaries\b/.test(m1[4]) && !/\bsct\b/.test(m1[4]) && /^Varies by Style · Mode:/.test(m1[1]) && /Premium · Light: Tint/.test(m1[1]) && /Playful · Light: Fill/.test(m1[1]) && /Playful · Dark: Tint/.test(m1[1]), m1);
  await R('D.app.components.chip.selected=scopeFull("' + CS + '",function(c){return c.style==="playful"?"fill":"tint"});""');

  // ---------- [varies] a word, by Audience only ----------
  const WK = 'tour_promise', WSEL = '#ed [data-tx="' + WK + '|en"]';
  await R(reset); await W(300);
  await R('var w=D.words.tx.' + WK + ';w["en|fun"]=w["en|expert"];w["pt|fun"]=w["pt|expert"];ui.tab="guide";ui.level=9;ui.op={};renderAll(true);""'); await W(500);
  const w0 = await R('JSON.stringify(D.words.tx.' + WK + ')').then(JSON.parse);
  const e0 = await markOf(WSEL);
  await bar(p, 'lang', 'pt');
  const e0pt = await markOf('#ed [data-tx="' + WK + '|pt"]');
  ok('[varies] 7.4 › The quiz promise\'s Says: the same words for Expert and Fun, differing only between EN and PT: no mark on EN nor on PT',
    w0['en|expert'] !== w0['pt|expert'] && e0 === null && e0pt === null && (await R('!!ed.querySelector(\'[data-tx="' + WK + '|pt"]\')')), { e0, e0pt });
  await bar(p, 'lang', 'en'); await bar(p, 'audience', 'fun');
  const box = p.locator(WSEL).first(); await box.scrollIntoViewIfNeeded(); await box.click(); await p.keyboard.press('Control+A');
  await p.keyboard.type('Fancy three quick questions at the very end?'); await p.keyboard.press('Tab'); await W(500);
  const w1 = await R('JSON.stringify(D.words.tx.' + WK + ')').then(JSON.parse);
  await bar(p, 'audience', 'expert');
  const e1 = await markOf(WSEL);
  ok('[varies] its Fun line typed differently (real keys, the bar on Fun) marks it on Expert too; Expert\'s words untouched',
    w1['en|fun'] === 'Fancy three quick questions at the very end?' && w1['en|expert'] === w0['en|expert'] && !!e1 && e1[0] === 'varies' && e1[2] === 'SPAN', { e1, fun: w1['en|fun'] });
  ok('[varies] its tooltip names both audiences\' words (EN)', !!e1 && /^Varies by Audience \(EN\):/.test(e1[1]) && e1[1].indexOf('Expert: “' + w0['en|expert'].slice(0, 30)) >= 0 && e1[1].indexOf('Fun: “Fancy three quick questions') >= 0, e1 && e1[1]);
  await bar(p, 'lang', 'pt');
  const e1pt = await markOf('#ed [data-tx="' + WK + '|pt"]');
  ok('[varies] on PT, where Expert and Fun still read the same words, the word is not marked (Language never counts)', e1pt === null, e1pt);
  await R('var w=D.words.tx.' + WK + ';w["en|fun"]=' + JSON.stringify(w0['en|fun']) + ';ui.level=1;""'); await bar(p, 'lang', 'en');

  // ---------- [varies] 7.3 At most a tour ----------
  await R(reset); await W(300);
  const GP = await R('gdGroupPath("ontour")'), PT = GP + 'perTour', PSEL = '#ed input[type="range"][data-num="@' + PT + '"]';
  const pt0 = await R('JSON.stringify(getPath("' + PT + '"))').then(JSON.parse);
  await R('setPath("' + PT + '",scopeFull("' + PT + '",3));""');
  await bar(p, 'length', 'classic'); await open(PT);
  const a0 = await markOf(PSEL);
  ok('[varies] 7.3 › At most a tour with every visit length 3: no mark', a0 === null, a0);
  await bar(p, 'length', 'quick');
  const sl = p.locator(PSEL).first(); await sl.scrollIntoViewIfNeeded(); await sl.focus(); await p.keyboard.press('ArrowRight'); await W(400);
  const pt1 = await R('JSON.stringify(getPath("' + PT + '"))').then(JSON.parse), aQ = await markOf(PSEL);
  await bar(p, 'length', 'classic');
  const aC = await markOf(PSEL);
  ok('[varies] → on its slider with the bar on Quick (a real key) writes Quick\'s cell (4) only and marks the row, on Classic too; its tooltip "Quick: 4"',
    pt1['length:quick'] === 4 && pt1['length:classic'] === 3 && pt1['length:deep'] === 3 && !!aQ && !!aC && /Varies by Visit length:/.test(aC[1]) && /Quick: 4/.test(aC[1]) && /Classic: 3/.test(aC[1]), { pt1, aC });
  await bar(p, 'length', 'quick');
  const sl2 = p.locator(PSEL).first(); await sl2.scrollIntoViewIfNeeded(); await sl2.focus(); await p.keyboard.press('ArrowLeft'); await W(400);
  const pt2 = await R('JSON.stringify(getPath("' + PT + '"))').then(JSON.parse), a2 = await markOf(PSEL);
  ok('[varies] ← back to 3 on Quick clears the mark', pt2['length:quick'] === 3 && a2 === null, { pt2, a2 });
  await R('setPath("' + PT + '",' + JSON.stringify(pt0) + ');""');

  // ---------- [varies] one mark a row: Talkativeness ----------
  await R(reset); await R('ui.tab="guide";ui.level=1;ui.op={gt4:true,"gd:overall":true};renderAll(true);""'); await W(400);
  const tk = await R('JSON.stringify([].map.call(ed.querySelectorAll(\'[data-fo="gd:overall"] .row\'),function(r){var l=r.querySelector("label");return[l.firstChild.textContent,r.querySelectorAll("[data-varies]").length,(r.querySelector("[data-varies]")||{}).title||""]}).filter(function(x){return/^The (pace|ratio)/.test(x[0])}))').then(JSON.parse);
  const src = fs.readFileSync(path.join(__dirname, '..', 'src', 'guidance', 'editor.js'), 'utf8');
  ok('[varies] The pace marks itself from its path (no hand-passed kVaries left); The ratio passes its 6 paths: one mark each, the ratio\'s tooltip naming "App, At the start"',
    tk.length === 2 && tk[0][1] === 1 && tk[1][1] === 1 && /Expert · Classic: 50/.test(tk[0][2]) && /App, At the start: Expert · Quick 60/.test(tk[1][2]) && !/kVaries\("D\.guidance\.pace"\)/.test(src), tk.map(x => [x[0], x[1]]));

  // ---------- [cost] each tab's draw, and the time "varies" takes inside it ----------
  // the mark's own time, measured inside the draw (rowVaries and kWordVariesCells timed where they run: a with / without pair of whole
  // draws differs by more than the mark costs from one moment to the next), against the tab's draw at level 9 (every foldout open)
  await R(reset);
  const cost = JSON.parse(await R(`(function(){var out={},k1=rowVaries,k2=kWordVariesCells;ED_TABS.forEach(function(T){var t=T.id,own=0;ui.tab=t;ui.level=9;ui.op={};
      rowVaries=function(c,m){var t0=performance.now(),r=k1(c,m);own+=performance.now()-t0;return r};kWordVariesCells=function(w,l){var t0=performance.now(),r=k2(w,l);own+=performance.now()-t0;return r};
      edDraw(t);own=0;var t0=performance.now();for(var i=0;i<5;i++)edDraw(t);var all=(performance.now()-t0)/5;rowVaries=k1;kWordVariesCells=k2;
      out[t]=[+all.toFixed(1),+(own/5).toFixed(2)]});ui.level=1;ui.tab="app";renderAll(true);return JSON.stringify(out)})()`));
  console.log('DRAW (ms, level 9: the draw, "varies" inside it) ' + JSON.stringify(cost));
  const over = Object.keys(cost).filter(t => !(cost[t][1] <= cost[t][0] * 0.10 || cost[t][1] <= 2));
  ok('[cost] on every tab "varies" takes at most 10 % of the draw (or 2 ms)', over.length === 0, over.map(t => t + ' ' + cost[t].join(' / ')));

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
