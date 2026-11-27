// test11r (Playwright + the installed Edge): node tests/test11r.js -> PASS/FAIL per check. Merge round P3.5b5 (calls 33-35, 37 b, 41):
// the content's words vary by Language and Audience. Each content word is a cell table keyed by its options alone ("en|fun"), declared
// by kind in core/scope.js (words: Language · Audience; ui, the app's own words: Language only, its {en, pt} its two cells), read through
// one cell (pv, scopeWordCell, wordFor) and edited by the word box at the scope bar's options (editor/kit.js kWords, kWordSet); D.words.ov
// and 3.3.9's grid are gone; the bar's "⚠ n empty", the Texts check (8.3) and the row ⚠ read one list of every word (editor/words-tab.js
// locRefs, wordsEmptyAll). The Story paragraph is the Ribeira Palace's row r2 (Places › Pages › Story).
// [cells] every declared content word is a four-cell table (en|expert, en|fun, pt|expert, pt|fun), each cell read through pv and the same
//   as the phone's reader (wordFor) for its options; the interface words have two cells (en, pt); each family's kind is declared once;
// [edit] the bar on Fun · PT by real clicks, real keys in the Story paragraph's box change only pt|fun; the phone on Fun · PT shows it at
//   once; Expert · PT keeps its text (the bar on Expert by a real click: the box and the phone show Expert's); one Undo step puts it back;
// [fill] "Filling an empty field" For everyone: a new text typed on Fun · PT goes into Expert · PT's cell only while it is empty (never into
//   another language, never over a cell that has words); Only this option: it stays in its own cell; a clear is never copied;
// [same] every content word the base pins (the story and the guide's steps, and the guidance lines) on Expert and on Fun, in EN and PT,
//   equals tests/test11p_base.json (Fun's raw text exactly; Expert's as read, its r4 with the glossary's mark);
// [draft] the AI draft's mark on a cell shows on its box ("AI draft · to review", its flags) on that cell's options only, and Still right
//   (a real click) clears it, the words kept;
// [list] one word of each newly listed family emptied for Fun · EN (the hero title, an interest's name (round P10.7t, call 145 g: the
//        topics are the wall's interests, Terms › 8.2), Tell me more, After the gesture, a
//   suggested question, the quiz's question, the guess's question, the find's name): the bar's count rises by exactly as many and its list
//   names each; the Texts check (8.3, Empty) lists each, its Fun row's EN box marked; each row's box carries its ⚠ on Fun · EN; the phone
//   on Fun · EN shows no hero title, and on Expert · EN still shows it;
// [none] in src/: no D.words.ov, setOv, ovMap, ovState, hashOf, OV_BASE; no reader that iterates a word's keys (wordFor, wordIn, termUses,
//   txInputs); no "|| x.en" fallback; 3.3.9 gone from the Editor's tree (Places: 3.3.8 then 3.3.10) and the index.
// MUTATE=1, 2 or 3 (one mutation a run): 1 an edit that writes both audiences ([edit], [fill] red); 2 Fun falling back to Expert's cell
//   ([list] red); 3 the topic names left out of the bar's count ([list] red).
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
  const M = process.env.MUTATE;
  if (M === '1') { await R('kWordSet=function(w,l,v){PROFILE_AUDIENCES.forEach(function(a){scopeWordSet(w,{lang:l,audience:a},v,false)})};""'); console.log('MUTATION 1: an edit that writes both audiences') }
  if (M === '2') { await R('var _wc=scopeWordCell;scopeWordCell=function(w,c){var v=_wc(w,c);return(v==null||v==="")&&c.audience!=="expert"?_wc(w,{lang:c.lang,audience:"expert"}):v};""'); console.log('MUTATION 2: Fun falling back to Expert\'s cell') }
  if (M === '3') { await R('var _lr=locRefs;locRefs=function(){return _lr().filter(function(r){return!/^lens:/.test(r.ref)})};""'); console.log('MUTATION 3: the topic names left out of the bar\'s count') }
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.phone.lang=null;P.guide.mute=true;P.introSeen=true;D.wall.langs.opensIn="phone";' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";ui.scopeHold=null;ui.scopeSettings="move";ui.scopeFill="everyone";ui.scopeEmptyOpen=false;ui.wordOther="shown";' +
    'LAB.ownAll=false;ui.level=1;ui.op={};emit("profileChanged","test");goLoc("story:r2");renderAll(true);show("story","r:r2");""';
  const BOX = l => '#ed [data-field="r2.c|text|' + l + '"]';
  const cells = () => R('JSON.stringify(byId(D.poi.story,"r2").c.text)').then(JSON.parse);
  const phoneR2 = () => R('(function(){var e=ph.querySelector(\'[data-ref="r:r2"]\');return e?e.textContent.trim():"(no r2)"})()');
  const boxV = l => R('(function(){var x=ed.querySelector(\'[data-field="r2.c|text|' + l + '"]\');return x?x.value:"(no box)"})()');
  const emptyN = () => R('(function(){var e=document.querySelector("#pbar .pempty");return e?+(/(\\d+) empty/.exec(e.textContent)||[0,0])[1]:0})()');
  await R(reset); await W(400);

  // ---------- [cells] ----------
  const c = await R(`(function(){var out={paths:0,four:0,bad:[],pv:0,pvBad:[],fam:{},ui:0,uiBad:[]},ls=langCodes(),as=PROFILE_AUDIENCES;
    SCOPE_FIELDS.forEach(function(f){if(f[1]!=="words")return;scopeExpandPaths(f[0]).forEach(function(p){var w=getPath(p);if(!w||typeof w!=="object"||Array.isArray(w))return;
      out.paths++;out.fam[f[0]]=(out.fam[f[0]]||0)+1;var cs=scopeCells(p),keys=cs.map(function(x){return x.key}).join(",");
      if(cs.length===4&&keys==="en|expert,en|fun,pt|expert,pt|fun"&&cs.every(function(x){return x.value!==undefined}))out.four++;else out.bad.push(p+" "+keys);
      cs.forEach(function(x){var v=pv(p,x.ctx),r=wordFor(w,x.ctx.lang,"",x.ctx.audience),norm=function(y){return Array.isArray(y)?y.join("|"):String(y==null?"":y).trim()};
        if(norm(v)===norm(r))out.pv++;else out.pvBad.push(p+" "+x.key)})})});
    Object.keys(D.words.tx).forEach(function(k){var p="D.words.tx."+k;if(scopeField(p)[1]!=="ui")return;var cs=scopeCells(p);if(cs.length===2&&cs.map(function(x){return x.key}).join()==="en,pt")out.ui++;else out.uiBad.push(k)});
    out.kinds=SCOPE_FIELDS.filter(function(f){return SCOPE_WORD_KINDS[f[1]]===true}).map(function(f){return f[0]+"="+f[1]});out.declTwice=out.kinds.filter(function(x,i,a){return a.indexOf(x)!==i});
    out.intro=scopeField("D.words.tx.guide_intro")[1];out.title=scopeField("D.words.tx.aud_title")[1];return JSON.stringify(out)})()`).then(JSON.parse);
  ok('[cells] every declared content word is a four-cell table en|expert, en|fun, pt|expert, pt|fun (' + c.four + ' of ' + c.paths + ' words)', c.paths > 60 && c.four === c.paths, c.bad.slice(0, 4));
  ok('[cells] each cell read through pv is the phone\'s reader\'s (wordFor) for its options (' + c.pv + ' cells)', c.pv === c.paths * 4 && c.pvBad.length === 0, c.pvBad.slice(0, 4));
  ok('[cells] the families declared once each, by kind: the story, the steps, the quiz, the terms, the topics, the hero, the mascot\'s introduction are words', c.declTwice.length === 0 && c.intro === 'words' && ['D.poi.story.*.c.text', 'D.tour.guideSteps.*.text', 'D.tour.tourQ.*.q', 'D.wall.terms.*.def', 'D.wall.terms.*.name', 'D.poi.hero.title', 'D.card.sections.*.name'].every(k => c.kinds.indexOf(k + '=words') >= 0), Object.keys(c.fam).length);
  ok('[cells] the interface words (the word table, kind ui) have two cells, en and pt (' + c.ui + ' words)', c.title === 'ui' && c.ui > 300 && c.uiBad.length === 0, c.uiBad.slice(0, 4));

  // ---------- [edit] ----------
  const st = await cells();
  await bar(p, 'audience', 'fun'); await bar(p, 'lang', 'pt'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  const v0 = await boxV('pt');
  ok('[edit] on Fun · PT (real clicks on the bar) the Story paragraph\'s box holds Fun\'s PT words', v0 === st['pt|fun'] && st['pt|fun'] !== st['pt|expert'], v0.slice(0, 40));
  const u0 = await R('undoPast.length');
  await tap(BOX('pt')); await p.keyboard.press('Control+End'); await p.keyboard.type(' Zq');
  const c1 = await cells(), ph1 = await phoneR2();
  ok('[edit] real keys on Fun · PT change only pt|fun', c1['pt|fun'] === st['pt|fun'] + ' Zq' && c1['pt|expert'] === st['pt|expert'] && c1['en|fun'] === st['en|fun'] && c1['en|expert'] === st['en|expert'], { fun: c1['pt|fun'].slice(-10), exp: c1['pt|expert'].slice(-10) });
  ok('[edit] the phone on Fun · PT shows it at once', /Zq$/.test(ph1) && ph1.indexOf(st['pt|fun'].slice(0, 30)) >= 0, ph1.slice(-40));
  await p.keyboard.press('Tab'); await W(300);
  await bar(p, 'audience', 'expert'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  const v1 = await boxV('pt'), ph2 = await phoneR2();
  ok('[edit] Expert · PT keeps its text: its box and the phone on Expert · PT show Expert\'s words, no Zq', v1 === st['pt|expert'] && ph2.indexOf(st['pt|expert'].slice(0, 30)) >= 0 && !/Zq/.test(ph2), ph2.slice(0, 40));
  const u1 = await R('undoPast.length');
  await tap('#undo'); const c2 = await cells();
  ok('[edit] the typing is one Undo step; Undo puts Fun\'s PT words back', u1 === u0 + 1 && c2['pt|fun'] === st['pt|fun'], { u0, u1 });

  // ---------- [fill] ----------
  await R(reset); await W(300); await bar(p, 'lang', 'pt'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  await tap(BOX('pt')); await p.keyboard.press('Control+A'); await p.keyboard.press('Delete'); await p.keyboard.press('Tab'); await W(500);
  const f1 = await cells();
  ok('[fill] a clear on Expert · PT empties its cell only (never copied: Fun · PT keeps its words)', f1['pt|expert'] === '' && f1['pt|fun'] === st['pt|fun'], { exp: f1['pt|expert'], fun: f1['pt|fun'].slice(0, 20) });
  await bar(p, 'audience', 'fun'); await R('goLoc("story:r2");show("story","r:r2");""'); await W(300);
  await tap(BOX('pt')); await p.keyboard.press('Control+A'); await p.keyboard.type('Texto novo'); await p.keyboard.press('Tab'); await W(500);
  const f2 = await cells();
  ok('[fill] For everyone: the new text typed on Fun · PT also fills Expert · PT\'s empty cell, and no other language', f2['pt|fun'] === 'Texto novo' && f2['pt|expert'] === 'Texto novo' && f2['en|fun'] === st['en|fun'] && f2['en|expert'] === st['en|expert'], { exp: f2['pt|expert'], en: f2['en|expert'].slice(0, 15) });
  await tap(BOX('pt')); await p.keyboard.press('Control+A'); await p.keyboard.type('Outro texto'); await p.keyboard.press('Tab'); await W(500);
  const f3 = await cells();
  ok('[fill] a cell that has words is never touched: a second text on Fun · PT leaves Expert · PT as it was', f3['pt|fun'] === 'Outro texto' && f3['pt|expert'] === 'Texto novo', { fun: f3['pt|fun'], exp: f3['pt|expert'] });
  await R('byId(D.poi.story,"r2").c.text["pt|expert"]="";renderEditor();""'); await bar(p, 'fill', 'one');
  await R('goLoc("story:r2");""'); await W(200);
  await tap(BOX('pt')); await p.keyboard.press('Control+A'); await p.keyboard.type('Só este'); await p.keyboard.press('Tab'); await W(500);
  const f4 = await cells();
  ok('[fill] Only this option (a real click on the bar): the text stays in Fun · PT\'s cell, Expert · PT stays empty', f4['pt|fun'] === 'Só este' && f4['pt|expert'] === '', { fun: f4['pt|fun'], exp: f4['pt|expert'] });
  await bar(p, 'fill', 'everyone');
  await R('Object.assign(byId(D.poi.story,"r2").c.text,' + JSON.stringify(st) + ');""');

  // ---------- [same] ----------
  const BASE = JSON.parse(fs.readFileSync(path.join(__dirname, 'test11p_base.json'), 'utf8'));
  const dump = JSON.parse(await R(`(function(){var keep=JSON.stringify(P.profile),r={};
    PROFILE_AUDIENCES.forEach(function(a){r[a]={};["en","pt"].forEach(function(l){P.profile.audience=a;P.profile.lang=l;var o={};
      D.poi.story.forEach(function(x){if(x.c&&x.c.text&&typeof x.c.text==="object")o["r:"+x.id]=L(x.c.text)});
      D.tour.guideSteps.forEach(function(st){if(st.text)o["g:"+st.id]=L(st.text)});
      Object.keys(D.guidance.items).forEach(function(id){var it=D.guidance.items[id];if(!it||!it.says)return;try{var k=gdLineKey(it,false,{aud:a,today:"06-15",n:0});o["gd:"+id]=k?TXT(k):""}catch(e){o["gd:"+id]="(error)"}});
      r[a][l]=o})});P.profile=JSON.parse(keep);return JSON.stringify(r)})()`));
  const read = s => String(s).replace(/\[\[([^\[\]]+?)\]\]/g, '$1');
  for (const a of ['expert', 'fun']) for (const l of ['en', 'pt']) {
    const want = BASE[a][l], got = (dump[a] || {})[l] || {}, keys = Object.keys(want);
    const bad = keys.filter(k => (a === 'fun' ? got[k] : read(got[k])) !== (a === 'fun' ? want[k] : read(want[k])));
    ok('[same] ' + (a === 'fun' ? 'Fun' : 'Expert') + ' · ' + l.toUpperCase() + ' reads exactly what it read at HEAD (' + keys.length + ' words' + (a === 'fun' ? ', the raw text' : ', as read') + ')', keys.length >= 40 && bad.length === 0, bad.slice(0, 4).map(k => [k, String(got[k]).slice(0, 60), String(want[k]).slice(0, 60)]));
  }

  // ---------- [draft] ----------
  await R(reset); await W(300);
  await R('byId(D.poi.story,"r2").c.text.ai={"en|fun":{flags:["Belém"]}};""');
  await bar(p, 'audience', 'fun'); await R('goLoc("story:r2");""'); await W(300);
  const d1 = await R('(function(){var k=ed.querySelector(\'[data-field="r2.c|text|en"]\'),m=k&&k.closest(".kwords").querySelector("[data-kwdraft]");return JSON.stringify({m:!!m,t:m?m.textContent:""})})()').then(JSON.parse);
  await bar(p, 'audience', 'expert'); await R('goLoc("story:r2");""'); await W(300);
  const d2 = await R('!!ed.querySelector(\'[data-field="r2.c|text|en"]\').closest(".kwords").querySelector("[data-kwdraft]")');
  ok('[draft] the AI draft\'s mark shows on the box of its cell (Fun · EN: "AI draft · to review", its flag), not on Expert · EN', d1.m && /AI draft · to review/.test(d1.t) && /Belém/.test(d1.t) && !d2, d1.t);
  await bar(p, 'audience', 'fun'); await R('goLoc("story:r2");""'); await W(300);
  await tap('#ed [data-kwok]'); await W(300);
  const d3 = await R('JSON.stringify({ai:byId(D.poi.story,"r2").c.text.ai||null,v:byId(D.poi.story,"r2").c.text["en|fun"],m:!!ed.querySelector("[data-kwdraft]")})').then(JSON.parse);
  ok('[draft] Still right (a real click) clears the mark; the words stay', !d3.ai && !d3.m && d3.v === st['en|fun'], d3);

  // ---------- [list] ----------
  await R(reset); await W(300);
  const n0 = await emptyN();
  const fam = await R(`(function(){var a="fun",l="en",set=function(w,v){w[l+"|"+a]=v};
    set(D.poi.hero.title,"");set(wallInterests()[0].name,"");var g7=byId(D.tour.guideSteps,"g7"),g6=byId(D.tour.guideSteps,"g6");set(g7.more,"");set(g6.after,"");
    set(D.tour.guideAsks[0],"");set(D.tour.tourQ.g4.q,"");set(D.tour.tourGuess.g4.q,"");set(D.tour.tourFind.thing,"");renderAll(true);
    return JSON.stringify({more:scopeWordCell(g7.more,{lang:"pt",audience:a}),after:scopeWordCell(g6.after,{lang:"pt",audience:a})})})()`).then(JSON.parse);
  const REFS = ['hero:title', 'lens:0', 'gmore:g7', 'gafter:g6', 'gask:0', 'quiz:g4:q', 'guess:g4', 'find:thing'];
  const n1 = await emptyN();
  if (await p.locator('#pbar [data-pfempty]').count()) await tap('#pbar [data-pfempty]');
  const li = await R('JSON.stringify([].map.call(document.querySelectorAll("#pbar .pempties__row"),function(r){return r.textContent}))').then(JSON.parse);
  const named = ['Header › Title', "Terms › Interests › Interest name", 'Tell me more', 'After the gesture', 'Suggested question 1', 'the quiz › Question', 'Guess the year · question', 'Find it on the wall'].filter(n => !li.some(x => x.indexOf(n) >= 0 && /EN · Fun$/.test(x)));
  ok('[list] eight words emptied for Fun · EN, one from each newly listed family: the bar\'s "⚠ n empty" rises by exactly 8', fam.more && fam.after && n1 === n0 + 8, { n0, n1 });
  ok('[list] the bar\'s list names each (its place, its field, "EN · Fun")', named.length === 0, named);
  await R('ui.tab="words";ui.op={w3:true,w1:false,w2:false};ui.txf="all";ui.txq="";renderEditor();""'); if (await p.locator('#pbar .pempties').count()) await tap('#pbar [data-pfempty]'); await R('window.scrollTo(0,0);""'); await tap('#ed [data-txf="missing"]');
  const tx = await R('JSON.stringify(' + JSON.stringify(REFS) + '.map(function(r){var x=ed.querySelector(\'#txrows [data-loc="\'+r+\'|en|fun"]\');return r+":"+(x?(x.classList.contains("miss")?"miss":"filled"):"none")}))').then(JSON.parse);
  ok('[list] the Texts check (8.3, Empty) lists each, its Fun row\'s EN box marked', tx.every(x => /:miss$/.test(x)), tx.filter(x => !/:miss$/.test(x)));
  await bar(p, 'audience', 'fun');
  const warn = await R(`(function(){var out={},pick=function(k,sel){var x=ed.querySelector(sel),kw=x&&x.closest(".kwords"),r=x&&(x.closest(".row")||x.closest("tr")),w=r&&r.querySelector(".rwarn");out[k]=x?(kw&&kw.hasAttribute("data-kwempty")&&!!w?"warn":"no warn"):"no box"};
    LAB.ownAll=true;ui.level=9;ui.op={};ui.tab="places";ui.sel.page="header";ui.sel.gstep="g7";renderEditor();pick("hero:title",'[data-path="D.poi.hero.title.en"]');pick("gmore:g7",'[data-gmore="g7|en"]');pick("gask:0",'[data-gask="0|en"]');

    ui.sel.gstep="g6";renderEditor();pick("gafter:g6",'[data-gafter="g6|en"]');
    ui.sel.gstep="g4";renderEditor();pick("quiz:g4:q",'[data-path="D.tour.tourQ.g4.q.en"]');pick("guess:g4",'[data-path="D.tour.tourGuess.g4.q.en"]');
    ui.tab="words";renderEditor();pick("lens:0",'[data-lensn="'+D.wall.terms.indexOf(wallInterests()[0])+'|en"]');ui.tab="guide";renderEditor();pick("find:thing",'[data-path="D.tour.tourFind.thing.en"]');LAB.ownAll=false;ui.level=1;ui.op={};ui.sel.page="story";renderEditor();return JSON.stringify(out)})()`).then(JSON.parse);
  ok('[list] each row\'s box carries its ⚠ with the bar on Fun · EN (the same list, the same rule)', REFS.every(r => warn[r] === 'warn'), warn);
  await R('goScreen("main",{stop:"half"});renderPhone(false);""'); await W(300);
  const heroFun = await R('(function(){var h=ph.querySelector(".hero h2");return h?h.textContent.trim():"(no title)"})()');
  await bar(p, 'audience', 'expert'); await R('goScreen("main",{stop:"half"});renderPhone(false);""'); await W(300);
  const heroExp = await R('(function(){var h=ph.querySelector(".hero h2");return h?h.textContent.trim():"(no title)"})()');
  ok('[list] the phone on Fun · EN shows no hero title (an empty word shows nothing), on Expert · EN still the Ribeira Palace', heroFun === '' && /Ribeira/.test(heroExp), { heroFun, heroExp });

  // ---------- [none] ----------
  const srcDir = path.join(__dirname, '..', 'src'), hits = [];
  (function walk(d) { fs.readdirSync(d).forEach(f => { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) return walk(q); if (!/\.js$/.test(f)) return; const s = fs.readFileSync(q, 'utf8'), rel = path.relative(srcDir, q).replace(/\\/g, '/');
    [/D\.words\.ov\b/, /\bsetOv\(/, /\bovMap\(/, /\bovState\(/, /\bhashOf\(/, /\bOV_BASE\b/, /\|\|\s*[\w.\]\[]+\.en\b/].forEach(re => { if (re.test(s)) hits.push(rel + ' ' + re) }) }) })(srcDir);
  ok('[none] no D.words.ov, setOv, ovMap, ovState, hashOf or OV_BASE left in src/, and no "|| x.en" fallback', hits.length === 0, hits.slice(0, 6));
  const fnOf = (file, name) => { const s = fs.readFileSync(path.join(srcDir, file), 'utf8'), i = s.indexOf('function ' + name + '('); return i < 0 ? '' : s.slice(i, s.indexOf('\n', i)) };
  const readers = [['services/language.js', 'wordFor'], ['card/blocks.js', 'wordIn'], ['card/terms.js', 'termUses'], ['editor/texts.js', 'txInputs'], ['core/scope.js', 'scopeWordCell']].map(([f, n]) => [n, fnOf(f, n)]);
  const iter = readers.filter(([n, s]) => !s || /for\s*\(\s*var\s+\w+\s+in\b|Object\.keys\(\s*(o|w|v|x)\s*\)/.test(s)).map(x => x[0]);
  ok('[none] no reader iterates a word\'s keys (wordFor, wordIn, termUses, txInputs, scopeWordCell read the cell of their options)', iter.length === 0, iter);
  const tree = await R('JSON.stringify(ED_NODES.filter(function(n){return/^3\\.3\\.(8|9|10)$/.test(n.id)}).map(function(n){return n.id}))').then(JSON.parse);
  const idx = fs.readFileSync(path.join(__dirname, '..', 'EDITOR_INDEX.md'), 'utf8');
  ok('[none] 3.3.9 is gone from the Editor\'s tree (Places: 3.3.8 then 3.3.10) and from the index\'s tree', tree.join() === '3.3.8,3.3.10' && !/^\| 3\.3\.9 /m.test(idx), tree);

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crashed: ' + e.message); process.exit(1) });
