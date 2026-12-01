// test11q (Playwright + the installed Edge): node tests/test11q.js -> PASS/FAIL per check. Merge round P3.5b4 (calls 33, 35, 37 b): a word
// is one box in the scope bar's language (editor/kit.js's kWords), the other language under it (0 · Editor tools › "The other language
// under a word"), an empty word shows the visitor nothing (services/language.js's wordFor) with the row's ⚠ and the bar's count
// (editor/words-tab.js's wordsEmptyAll). Real clicks on the bar, real keys in the box, the phone read as drawn. The Story paragraph is the
// Ribeira Palace's row r2 (Places › Pages › Story), read on the default audience (Expert: its language · audience cells, merge P3.5b5).
// [box] on EN the Story paragraph is one box with the EN text, labelled "Text" (no "· EN"), the PT text under it read only; on PT the
//   reverse; typing on PT (real keys) changes only .pt and the phone on PT shows it at once; one Undo step puts it back;
// [pairs] across every tab (every foldout open, every part's words open, a written step, a term and the Header page selected), no row is
//   labelled "· EN" / "· PT" and no table has an EN or a PT column, but the Texts check (8.3: every language side by side, for translators);
// [other] the bar's "The other language under a word" (a real click) on Hidden removes the line under every box (Places and the Guide
//   tab), on Shown brings one back under each;
// [empty] the PT word emptied (Ctrl+A, Delete) shows nothing on the phone on PT, a ⚠ on its row ("Empty for PT"), +1 on the bar's
//   "⚠ n empty", whose list names it and opens its row; EN untouched (its box, no ⚠, the phone on EN shows it); no "missing" mark left;
//   (fix G, 2026-12-01) every row of the list names its place by names (Screens › On tap › …), never an owner's id (n:ontap, pl:links);
// [widget] every Editor input, text area and select bound to one language carries data-kw (only kWords writes it: a static scan of src/),
//   apart from the table that compares the languages on purpose (the Texts check's data-loc) and
//   one setting per language that is not a word (7.x Voice in this browser, LAB ONLY: a browser voice for the language now).
// MUTATE=1: a box that writes both languages, a "Name · PT" row drawn beside the boxes, the other-language line ignoring Hidden:
//   [box], [pairs] / [widget] and [other] turn red.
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
    await R('document.addEventListener("input",function(e){var t=e.target;if(t.dataset&&t.dataset.kw&&t.dataset.field){var q=t.dataset.field.split("|"),c=contentAt(q[0]),o=kWordsOther(q[2]);if(c&&c[q[1]]&&o)kWordSet(c[q[1]],o,t.value)}});' +
      'on("renderEditor.after",function(){var r=ed.querySelector(".row");if(r)r.insertAdjacentHTML("afterend",row("Name · PT",kFieldBare(\'data-path="D.card.sections.0.name.pt" value="Sobre"\'),""))});' +
      'var _kw=kWords;kWords=function(w,a,o){var k=ui.wordOther;ui.wordOther="shown";try{return _kw(w,a,o)}finally{ui.wordOther=k}};""');
    console.log('MUTATION: a box that writes both languages; a "Name · PT" row kept; the other-language line ignoring Hidden');
  }
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.phone.lang=null;P.guide.mute=true;P.introSeen=true;D.wall.langs.opensIn="phone";' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";ui.scopeHold=null;ui.scopeSettings="move";ui.scopeFill="everyone";ui.scopeEmptyOpen=false;ui.wordOther="shown";' +
    'LAB.ownAll=false;ui.level=1;ui.op={};emit("profileChanged","test");goLoc("story:r2");renderAll(true);show("story","r:r2");""';
  const BOX = l => '#ed [data-field="r2.c|text|' + l + '"]';
  const text = () => R('(function(){var w=byId(D.poi.story,"r2").c.text,o={};langCodes().forEach(function(l){o[l]=scopeWordCell(w,{lang:l,audience:"expert"})});return JSON.stringify(o)})()').then(JSON.parse);
  const boxInfo = () => R('(function(){var b=ed.querySelectorAll(\'[data-field^="r2.c|text|"]\'),x=b[0],k=x&&x.closest(".kwords"),o=k&&k.querySelector("[data-kwother]"),r=x&&x.closest(".row"),lb=r&&r.querySelector("label");' +
    'return JSON.stringify({n:b.length,f:x&&x.dataset.field,kw:x&&x.dataset.kw,v:x&&x.value,ol:o&&o.dataset.kwother,ot:o&&o.textContent,oin:o?o.querySelectorAll("input,textarea,select,[contenteditable]").length:-1,' +
    'label:lb&&lb.firstChild?lb.firstChild.textContent:"",warn:!!(lb&&lb.querySelector(".rwarn")),tip:lb&&lb.querySelector(".rwarn")?lb.querySelector(".rwarn").title:""})})()').then(JSON.parse);
  const phoneR2 = () => R('(function(){var e=ph.querySelector(\'[data-ref="r:r2"]\');return e?e.textContent.trim():"(no r2)"})()');
  const emptyN = () => R('(function(){var e=document.querySelector("#pbar .pempty");return e?+(/(\\d+) empty/.exec(e.textContent)||[0,0])[1]:0})()');
  await R(reset); await W(400);
  const st = await text();

  // ---------- [box] ----------
  await bar(p, 'lang', 'en'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  const e1 = await boxInfo();
  ok('[box] on EN the Story paragraph is one box (r2.c|text|en, data-kw en) with the EN text, labelled "Text" (no "· EN")', e1.n === 1 && e1.f === 'r2.c|text|en' && e1.kw === 'en' && e1.v === st.en && e1.label === 'Text', e1);
  ok('[box] on EN the PT text is under it, read only (a line, no control)', e1.ol === 'pt' && e1.ot.indexOf(st.pt.slice(0, 40)) >= 0 && e1.oin === 0, { ol: e1.ol, oin: e1.oin });
  await bar(p, 'lang', 'pt'); await W(200);
  const e2 = await boxInfo();
  ok('[box] on PT the reverse: the PT box (r2.c|text|pt) with the PT text, the EN text under it read only', e2.n === 1 && e2.f === 'r2.c|text|pt' && e2.kw === 'pt' && e2.v === st.pt && e2.label === 'Text' && e2.ol === 'en' && e2.ot.indexOf(st.en.slice(0, 40)) >= 0 && e2.oin === 0, e2);
  const u0 = await R('undoPast.length');
  await tap(BOX('pt')); await p.keyboard.press('Control+End'); await p.keyboard.type(' Zq');
  const t1 = await text(), ph1 = await phoneR2();
  ok('[box] typing on PT (real keys) changes only .pt', t1.pt === st.pt + ' Zq' && t1.en === st.en, { pt: t1.pt.slice(-12), enSame: t1.en === st.en });
  ok('[box] the phone on PT shows it at once (no wait: the input\'s own draw)', /Zq$/.test(ph1) && ph1.indexOf(st.en.slice(0, 30)) < 0, ph1.slice(-40));
  await p.keyboard.press('Tab'); await W(300);
  const u1 = await R('undoPast.length');
  await tap('#undo'); const t2 = await text();
  ok('[box] the typing is one Undo step; Undo puts the PT text back', u1 === u0 + 1 && t2.pt === st.pt && t2.en === st.en, { u0, u1 });

  // ---------- [other] ----------
  await R('goLoc("story:r2");""'); await W(200);
  const cnt = () => R('JSON.stringify({lines:ed.querySelectorAll(".kwords__other").length,boxes:ed.querySelectorAll(".kwords").length})').then(JSON.parse);
  const o1 = await cnt();
  await bar(p, 'other', 'hidden'); await W(200);
  const o2 = await cnt();
  await R('ui.tab="guide";ui.level=9;LAB.ownAll=true;ui.op={};renderEditor();""'); await W(300);
  const o3 = await cnt();
  await bar(p, 'other', 'shown'); await W(300);
  const o4 = await cnt();
  await R('LAB.ownAll=false;ui.level=1;ui.op={};goLoc("story:r2");""'); await W(200);
  ok('[other] Shown (the default): one line under every box (Places)', o1.boxes > 0 && o1.lines === o1.boxes, o1);
  ok('[other] Hidden (a real click on the bar): no line under any box, on Places and on the Guide tab', o2.boxes > 0 && o2.lines === 0 && o3.boxes > 100 && o3.lines === 0, { o2, o3 });
  ok('[other] Shown again: the line back under each box (the Guide tab)', o4.boxes > 100 && o4.lines === o4.boxes, o4);

  // ---------- [empty] ----------
  await R(reset); await W(300); await bar(p, 'lang', 'pt'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  const n0 = await emptyN();
  await tap(BOX('pt')); await p.keyboard.press('Control+A'); await p.keyboard.press('Delete'); await p.keyboard.press('Tab'); await W(500);
  const t3 = await text(), ph3 = await phoneR2(), e3 = await boxInfo(), n1 = await emptyN();
  ok('[empty] Ctrl+A, Delete in the PT box empties .pt only (EN untouched)', t3.pt === '' && t3.en === st.en, { pt: t3.pt, enSame: t3.en === st.en });
  ok('[empty] the phone on PT shows nothing there (no other language stands in)', ph3 === '', ph3.slice(0, 60));
  ok('[empty] its row carries the ⚠, its tooltip "Empty for PT: the visitor sees nothing here…"', e3.warn && /^Empty for PT: the visitor sees nothing here/.test(e3.tip), e3.tip);
  ok('[empty] the bar\'s "⚠ n empty" counts it: +1', n1 === n0 + 1, { n0, n1 });
  await tap('#pbar [data-pfempty]');
  const li = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar .pempties__row"),function(r){return r.textContent}))').then(JSON.parse);
  const at = li.findIndex(x => /Story page › row \d+ › .*Text/.test(x) && /PT · Expert$/.test(x));
  ok('[empty] the list names it (the Story page\'s row, its field, PT · Expert: a content word\'s cell)', at >= 0, li.slice(0, 4));
  const raw = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar .pempties__f"),function(r){return r.textContent}).filter(function(t){return/^[a-z0-9]+:[a-z0-9]/i.test(t)}))').then(JSON.parse);
  const tapName = await R('ownerName("tap:looks")+" | "+ownerName("pl:links")+" | "+ownerName("wall:spots")');
  ok('[empty] every row of the list names its place by names, never an owner\'s id (On tap\'s Take me there: Screens › On tap › …; fix G)', raw.length === 0 && /^Screens › On tap \| Places › /.test(tapName) && !/pl:links|wall:spots/.test(tapName), { raw: raw.slice(0, 4), tapName });
  if (at >= 0) { await R('ui.tab="app";renderEditor();""'); await tap('#pbar .pempties__row >> nth=' + at); }
  const back = await R('JSON.stringify({tab:ui.tab,box:!!ed.querySelector(\'[data-field="r2.c|text|pt"]\'),lang:scopeBarAt().lang})').then(JSON.parse);
  ok('[empty] its link opens the row: Places, the PT box, the bar on PT', back.tab === 'places' && back.box && back.lang === 'pt', back);
  await bar(p, 'lang', 'en'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  const e4 = await boxInfo(), ph4 = await phoneR2();
  ok('[empty] EN untouched: its box holds the EN text, no ⚠, and the phone on EN shows it', e4.f === 'r2.c|text|en' && e4.v === st.en && !e4.warn && ph4.indexOf(st.en.slice(0, 30)) >= 0, { v: (e4.v || '').slice(0, 30), warn: e4.warn });
  const miss = await R('(function(){LAB.ownAll=true;ui.level=9;ui.op={};var out=[];ED_TABS.forEach(function(t){ui.tab=t.id;renderEditor();[].forEach.call(ed.querySelectorAll(".ownb em"),function(e){if(/missing/i.test(e.textContent))out.push(t.id+": "+e.textContent)})});LAB.ownAll=false;ui.level=1;return JSON.stringify(out)})()').then(JSON.parse);
  ok('[empty] no "missing" mark on any part\'s words (the Aa buttons read the same empties: "⚠ n empty")', miss.length === 0, miss.slice(0, 3));
  await R('byId(D.poi.story,"r2").c.text["pt|expert"]=' + JSON.stringify(st.pt) + ';""');

  // ---------- [pairs] and [widget] ----------
  const scan = await R('(function(){var codes=langCodes(),re=new RegExp("(^|[|.])("+codes.join("|")+")([|.]|$)"),lab=new RegExp("· ("+codes.map(function(c){return c.toUpperCase()}).join("|")+")$"),out={pairs:[],cols:[],loose:[],kw:0,rows:0};' +
    'var states=[{page:"story",gstep:"g2"},{page:"header",gstep:"g1"}],term=D.wall.terms[0]&&D.wall.terms[0].id,blk=(D.poi.card.filter(function(x){return(D.card.blockDefs[x.kind]||{}).page})[0]||{}).id;' +
    'LAB.ownAll=true;ui.level=9;' +
    'states.forEach(function(s){ui.sel.page=s.page;ui.sel.gstep=s.gstep;ui.sel.term=term;ui.sel.cblock=blk;ED_TABS.forEach(function(t){ui.op={};ui.tab=t.id;renderEditor();' +
    '  [].forEach.call(ed.querySelectorAll(".row > label"),function(l){out.rows++;var x=l.firstChild?l.firstChild.textContent.trim():"";if(lab.test(x))out.pairs.push(t.id+": "+x)});' +
    '  [].forEach.call(ed.querySelectorAll("th"),function(h){var tb=h.closest("table");if(new RegExp("^("+codes.join("|")+")$","i").test(h.textContent.trim())&&!(tb&&tb.querySelector("#txrows")))out.cols.push(t.id+": "+h.textContent)});' +
    '  [].forEach.call(ed.querySelectorAll("input,textarea,select"),function(el){if(el.dataset.kw){out.kw++;return}if(el.dataset.loc||/^@D\\.guide\\.voice\\.device\\./.test(el.dataset.sel||""))return;' +
    '    var hit=[].filter.call(el.attributes,function(a){return/^data-/.test(a.name)&&re.test(a.value)})[0];if(hit)out.loose.push(t.id+": "+hit.name+"="+hit.value)})})});' +
    'LAB.ownAll=false;ui.level=1;ui.op={};ui.sel.page="story";renderEditor();return JSON.stringify(out)})()').then(JSON.parse);
  ok('[pairs] across every tab, no row labelled "· EN" / "· PT" (' + scan.rows + ' rows read)', scan.rows > 500 && scan.pairs.length === 0, scan.pairs.slice(0, 5));
  ok('[pairs] no EN or PT column but the Texts check\'s (8.3, every language side by side for translators)', scan.cols.length === 0, scan.cols.slice(0, 5));
  ok('[widget] every input, text area and select bound to one language is a word box (data-kw: ' + scan.kw + ' of them); none drawn by a module itself', scan.kw > 300 && scan.loose.length === 0, scan.loose.slice(0, 6));
  const srcDir = path.join(__dirname, '..', 'src'), writers = [];
  (function walk(d) { fs.readdirSync(d).forEach(f => { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) walk(q); else if (/\.js$/.test(f) && /data-kw="/.test(fs.readFileSync(q, 'utf8'))) writers.push(path.relative(srcDir, q).replace(/\\/g, '/')) }) })(srcDir);
  ok('[widget] data-kw is written only by editor/kit.js (kWords)', writers.length === 1 && writers[0] === 'editor/kit.js', writers);

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crashed: ' + e.message); process.exit(1) });
