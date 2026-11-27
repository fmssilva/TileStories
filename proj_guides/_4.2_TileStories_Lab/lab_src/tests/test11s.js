// test11s (Playwright + the installed Edge): node tests/test11s.js -> PASS/FAIL per check. Merge round P3.5b6 (call 34): what shows is a
// set of tags on the content: each block, story row, guide step and place carries {len, aud} (core/scope.js: scopeShown, the one reader;
// scopeTagSet, the one write; scopeTagsMigrate, the stores they replaced), edited with one widget (editor/kit.js kTags). Real clicks on
// the Editor, the bar (tests/bar.js) and the Undo button. RECORD=1 writes tests/test11s_base.json (taken at the round's HEAD, 0f0c112).
// [same]  for each of the 6 combinations (Expert / Fun x Quick / Classic / Deep) the phone shows what it showed at HEAD
//   (tests/test11s_base.json): the card's blocks and the story's rows, the guide's steps in order, Tell me more's deep pace for a tour
//   lover, the places (the wall's pins, the tour's end's Near); and an older config (a block and a row hidden for Fun, a skipped step)
//   migrates on load and shows the same;
// [tags]  every block, story row, step and place carries one tag shape (none, or {len, aud} with known values); a new block (a real
//   click on + Add block) is for everyone; the one reader answers alike for every kind and the phone follows it for each (the card's
//   block, the story's row, the tour's step, the place's pin and Near);
// [edit]  by real clicks: Fun let go on the quiz block hides it on the Fun phone at once and keeps it on Expert; Deep only on a step
//   removes it from Classic's tour; one Undo puts each back;
// [signals] the chip shows on a restricted item only; with the bar on Fun · Quick the left-out items are dimmed with their reason;
// [long]  A first sentence over the limit (Guide › the made tour): Kept whole says Expert's r2 in full, with its ⚠ "runs long"; Cut
//   with "…" (a real click) cuts it;
// [none]  no hidden[, step len, shortTour, deepDive or Keep / Skip store left in src/ (the migration rule apart).
// MUTATE=1: a reader that ignores the audiences tag, Deep-only items shown on Classic, Kept whole that still cuts: [same], [tags],
//   [edit] and [long] turn red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const BASE_FILE = path.join(__dirname, 'test11s_base.json');
const EDGE = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const AUDS = ['expert', 'fun'], LENS = ['quick', 'classic', 'deep'];
// what the phone shows for one audience and visit length (the same calls at HEAD and after: the phone's DOM and the tour as it starts)
const SNAP = (a, l) => `(function(){if(G.on)stopTour();closeOverlays();P.profile.audience="${a}";P.profile.length="${l}";P.lens="";emit("profileChanged","test");
  var vis=function(sel){return[].filter.call(scr.querySelectorAll(sel),function(e){return e.getClientRects().length>0&&getComputedStyle(e).display!=="none"}).map(function(e){return e.dataset.ref})};
  goScreen("main",{stop:"full"});renderAll(false);var blocks=vis('[data-ref^="b:"]');
  goScreen("story",{stop:"full"});renderAll(false);var rows=vis('[data-ref^="r:"]');
  goScreen("main",{stop:"half"});renderAll(false);var tm=D.guide.tmStart;D.guide.tmStart="lover";startTour();var steps=D.tour.guideSteps.map(function(s){return s.id}),pace=G.tm.pace;stopTour();D.guide.tmStart=tm;
  if(LAB.wall!=="ribeira")setWall("ribeira");goScreen("main",{stop:"closed"});renderAll(false);var pins=camView().pois.map(function(p){return p.id}),near=teNear("painting","en").map(function(x){return x.id});
  goScreen("main",{stop:"half"});renderAll(false);
  return JSON.stringify({blocks:blocks,rows:rows,steps:steps,pace:pace,pins:pins,near:near})})()`;
const RESET = 'if(G.on)stopTour();closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";pointOpen("painting");goScreen("main",{stop:"half",reset:true});renderAll(false);""';
// the older config, as a saved config held it before P3.5b6 (the stores the tags replace)
const OLDCFG = 'D.app.audiences.fun.hidden={"b:b_quiz":1,"r:r3":1};byId(ui.fullSteps||D.tour.guideSteps,"g3").skip=true;""';

(async () => {
  const b = await chromium.launch({ executablePath: EDGE });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(2500);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const snapAll = async () => { const o = {}; for (const a of AUDS) for (const l of LENS) o[a + '|' + l] = JSON.parse(await R(SNAP(a, l))); return o };

  if (process.env.RECORD) {
    await R(RESET); const now = await snapAll();
    await R(OLDCFG); const old = await snapAll();
    fs.writeFileSync(BASE_FILE, JSON.stringify({ now, old }, null, 1));
    console.log('RECORDED ' + BASE_FILE); console.log(JSON.stringify(now['fun|quick'])); console.log(JSON.stringify(now['expert|deep'])); console.log(JSON.stringify(old['fun|classic']));
    ok('no page errors', errs.length === 0, errs.slice(0, 3));
    await b.close(); return;
  }
  const W = ms => p.waitForTimeout(ms);
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(350) };
  const { bar } = require('./bar');
  const MUT = process.env.MUTATE ? 'var _to=scopeTagsOff;scopeTagsOff=function(i,c){c=c||scopeNow();var o=_to(i,c).filter(function(d){return d!=="audience"});return i&&i.tags&&i.tags.len==="deep"&&c.length==="classic"?o.filter(function(d){return d!=="length"}):o};var _ct=atCapText;atCapText=function(t,cap,w){return _ct(t,cap,false)};""' : '';
  if (MUT) { await R(MUT); console.log('MUTATION: the reader ignores the audiences tag; Deep-only items shown on Classic; Kept whole still cuts') }
  const BASE = JSON.parse(fs.readFileSync(BASE_FILE, 'utf8'));
  const diff = (a, b) => Object.keys(b).filter(k => JSON.stringify(a[k]) !== JSON.stringify(b[k])).map(k => [k, Object.keys(b[k]).filter(f => JSON.stringify(a[k] && a[k][f]) !== JSON.stringify(b[k][f])).map(f => [f, a[k] && a[k][f], b[k][f]])]);

  // ---------- [same] ----------
  await R(RESET);
  const now = await snapAll(), dn = diff(now, BASE.now);
  ok('[same] each of the 6 combinations (Expert / Fun x Quick / Classic / Deep) shows the base: the card\'s blocks and story rows, the tour\'s steps in order, Tell me more\'s pace for a tour lover, the places', dn.length === 0, dn);
  ok('[same] ...and the base is not one list for all: Quick leaves out g5 and g8, Deep adds g7x and starts a tour lover deep', !/g5|g8|g7x/.test(now['fun|quick'].steps.join()) && /g7x/.test(now['expert|deep'].steps.join()) && now['expert|deep'].pace === 'deep' && now['expert|classic'].pace === 'short', [now['fun|quick'].steps.join(), now['expert|deep'].steps.join()]);
  await R(OLDCFG + ';scopeExpandAll();""');
  const mig = await R('JSON.stringify([D.app.audiences.fun.hidden,byId(D.poi.card,"b_quiz").tags,byId(D.poi.story,"r3").tags,byId(ui.fullSteps||D.tour.guideSteps,"g3").tags,byId(D.tour.guideSteps,"g3").skip,byId(D.tour.guideSteps,"g5").tags,byId(D.tour.guideSteps,"g5").len])').then(JSON.parse);
  ok('[same] an older config migrates on load: Fun\'s hidden quiz and row become their tags (Expert only), a skipped step Never, hidden and skip gone', mig[0] == null && JSON.stringify(mig[1]) === '{"aud":["expert"]}' && JSON.stringify(mig[2]) === '{"aud":["expert"]}' && JSON.stringify(mig[3]) === '{"len":"none"}' && mig[4] == null && JSON.stringify(mig[5]) === '{"len":"classic"}' && mig[6] == null, mig);
  const old = await snapAll(), dold = diff(old, BASE.old);
  ok('[same] ...and the phone shows what HEAD showed with that config, for each of the 6 combinations', dold.length === 0, dold);

  // ---------- [tags] ----------
  await p.reload(); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await W(2500);
  if (MUT) await R(MUT);
  await R(RESET);
  const shapes = await R('var ls=scopeOptions("length").concat(["none"]),as=scopeOptions("audience"),bad=[],kinds={block:D.poi.card,row:D.poi.story,step:D.tour.guideSteps,place:D.wall.wallPois};' +
    'Object.keys(kinds).forEach(function(k){kinds[k].forEach(function(it){var t=it.tags;if(it.hidden!==undefined||it.len!==undefined||it.skip!==undefined)bad.push(k+" "+it.id+": an old store");if(!t)return;' +
    'Object.keys(t).forEach(function(x){if(x!=="len"&&x!=="aud")bad.push(k+" "+it.id+": "+x)});if(t.len&&ls.indexOf(t.len)<0)bad.push(k+" "+it.id+": len "+t.len);' +
    'if(t.aud&&(!t.aud.length||t.aud.length===as.length||t.aud.some(function(a){return as.indexOf(a)<0})))bad.push(k+" "+it.id+": aud "+t.aud)})});' +
    'JSON.stringify([bad,D.tour.guideSteps.filter(function(s){return s.tags}).map(function(s){return s.id+":"+JSON.stringify(s.tags)}),D.app.audiences.expert.hidden===undefined&&D.app.audiences.fun.hidden===undefined,["quick","classic","deep"].every(function(k){return Object.keys(D.app.times[k]).join()==="minutes,stops,stopS"&&Object.keys(D.app.times[k]).every(function(x){return typeof D.app.times[k][x]==="number"})})])').then(JSON.parse);
  ok('[tags] blocks, story rows, steps and places carry one tag shape ({len, aud}, known values, no old store); the shipped steps as tags (g5, g8 From Classic; g7x Deep only); no audience holds hidden, no visit length a flag (a length\'s definition: its minutes and, since P10.2 (call 121 c), its route budget, stops and a stop\'s telling, numbers only)', shapes[0].length === 0 && JSON.stringify(shapes[1]) === JSON.stringify(['g5:{"len":"classic"}', 'g7x:{"len":"deep"}', 'g8:{"len":"classic"}']) && shapes[2] === true && shapes[3] === true, shapes);
  await R('ui.tab="places";ui.level=1;ui.op={"poi:painting":true,"n:3.3.7":true,"mcard":true};ui.sel.cblock=null;renderAll(false);""'); await W(400);
  const n0 = await R('D.poi.card.length'); await tap('#ed [data-cadd="timeline"]');
  const nb = await R('var b=D.poi.card[D.poi.card.length-1];JSON.stringify([D.poi.card.length,b.kind,b.tags||null,scopeCombos(["audience","length"]).every(function(c){return scopeShown(b,c)})])').then(JSON.parse);
  ok('[tags] a new block (a real click on + Add block › Timeline) has no tags and is shown for every audience and visit length', nb[0] === n0 + 1 && nb[1] === 'timeline' && nb[2] === null && nb[3] === true, nb);
  await tap('#undo'); ok('[tags] ...one Undo takes it away', await R('D.poi.card.length') === n0);
  /* one tag set on one item of each kind: the reader answers alike, and the phone follows it for each */
  const T = '{len:"deep",aud:["fun"]}';
  await R('byId(D.poi.card,"b_audio").tags=' + T + ';byId(D.poi.story,"r6").tags=' + T + ';byId(D.tour.guideSteps,"g2").tags=' + T + ';byId(WALLS.ribeira.pois,"square").tags=' + T + ';renderAll(false);""');
  const one = await R('var its=[byId(D.poi.card,"b_audio"),byId(D.poi.story,"r6"),byId(D.tour.guideSteps,"g2"),byId(WALLS.ribeira.pois,"square")];JSON.stringify(its.map(function(it){return scopeCombos(["audience","length"]).filter(function(c){return scopeShown(it,c)}).map(function(c){return c.audience+"|"+c.length}).join()}))').then(JSON.parse);
  ok('[tags] one reader for every kind: a block, a story row, a step and a place tagged Deep only · Fun are shown for fun|deep alone', one.every(x => x === 'fun|deep'), one);
  const fol = {};
  for (const k of ['fun|deep', 'expert|deep', 'fun|classic']) { const [a, l] = k.split('|'); const s = JSON.parse(await R(SNAP(a, l))); fol[k] = [s.blocks.indexOf('b:b_audio') >= 0, s.rows.indexOf('r:r6') >= 0, s.steps.indexOf('g2') >= 0, s.pins.indexOf('square') >= 0, s.near.indexOf('square') >= 0] }
  ok('[tags] ...and the phone follows it for each kind (the block on the card, the row in the story, the step in the tour, the place\'s pin and Near): all on Fun · Deep, none on Expert · Deep or Fun · Classic', fol['fun|deep'].every(Boolean) && !fol['expert|deep'].some(Boolean) && !fol['fun|classic'].some(Boolean), fol);
  await R('delete byId(D.poi.card,"b_audio").tags;delete byId(D.poi.story,"r6").tags;delete byId(D.tour.guideSteps,"g2").tags;delete byId(WALLS.ribeira.pois,"square").tags;""');

  // ---------- [edit] ----------
  await R(RESET); await R('ui.tab="places";ui.level=1;ui.op={"poi:painting":true,"n:3.3.7":true,"mcard":true};ui.sel.cblock=null;goScreen("main",{stop:"full"});renderAll(false);""'); await W(400);
  // merge P6.3 / P6.4 (call 75 d, edit in place): 3.3.7's blocks and 3.3.8's steps are accordions, each row its own foldout (cb:<id>,
  // gs:<id>): its chip and its reason in the foldout's line, a left-out one's foldout dimmed
  await tap('#ed [data-fo="cb:b_quiz"] > summary');
  const w0 = await R('JSON.stringify([!!ed.querySelector(\'.ktags[data-tags="b:b_quiz"]\'),[].map.call(ed.querySelectorAll(\'.ktags[data-tags="b:b_quiz"] button\'),function(b){return b.textContent+(b.getAttribute("aria-pressed")==="true"?"*":"")})])').then(JSON.parse);
  ok('[edit] the block\'s own foldout holds the tags: Visit length From Quick* · From Classic · Deep only · Never, Audiences Expert* · Fun*', w0[0] && JSON.stringify(w0[1]) === '["From Quick*","From Classic","Deep only","Never","Expert*","Fun*"]', w0);
  await bar(p, 'audience', 'fun');
  const quizOn = () => R('var e=scr.querySelector(\'[data-ref="b:b_quiz"]\');!!e&&getComputedStyle(e).display!=="none"');
  ok('[edit] ...on Fun the quiz is on the phone before', await quizOn());
  await tap('#ed [data-tag="b:b_quiz|aud|fun"]');
  const e1 = await R('JSON.stringify(byId(D.poi.card,"b_quiz").tags||null)');
  ok('[edit] a real click on Fun lets it go: the block is tagged Expert only, and the Fun phone hides it at once', e1 === '{"aud":["expert"]}' && !(await quizOn()), e1);
  await bar(p, 'audience', 'expert');
  ok('[edit] ...the Expert phone keeps it', await quizOn());
  ok('[edit] ...Expert, its only audience now, cannot be let go (Never is how an item leaves every visit)', await R('ed.querySelector(\'[data-tag="b:b_quiz|aud|expert"]\').disabled'));
  await tap('#undo'); const u1 = await R('!byId(D.poi.card,"b_quiz").tags'); await bar(p, 'audience', 'fun');
  ok('[edit] one Undo puts it back: no tags, the Fun phone shows the quiz', u1 && await quizOn());
  await bar(p, 'audience', 'expert'); await bar(p, 'length', 'classic');
  await R('ui.op={"poi:painting":true,"n:3.3.8":true,"m3":true};ui.sel.gstep=null;renderEditor();""'); await W(300);
  await tap('#ed [data-fo="gs:g6"] > summary'); await tap('#ed [data-tag="g:g6|len|deep"]');
  const tourIds = () => R('startTour();var x=D.tour.guideSteps.map(function(s){return s.id}).join();stopTour();x');
  const t1 = await tourIds();
  ok('[edit] a real click on Deep only on a step (g6) removes it from Classic\'s tour', await R('JSON.stringify(byId(D.tour.guideSteps,"g6").tags)') === '{"len":"deep"}' && !/\bg6\b/.test(t1), t1);
  await bar(p, 'length', 'deep'); const t2 = await tourIds();
  ok('[edit] ...and Deep\'s tour keeps it', /\bg6\b/.test(t2), t2);
  await tap('#undo'); await bar(p, 'length', 'classic'); const t3 = await tourIds();
  ok('[edit] one Undo puts it back in Classic\'s tour', !(await R('!!byId(D.tour.guideSteps,"g6").tags')) && /\bg6\b/.test(t3), t3);

  // ---------- [signals] ----------
  await R('byId(D.poi.card,"b_quiz").tags={aud:["expert"]};""'); await bar(p, 'length', 'classic'); await bar(p, 'audience', 'expert');
  await R('ui.op={"poi:painting":true,"n:3.3.7":true,"mcard":true,"n:3.3.8":true,"m3":true};ui.sel.cblock=null;ui.sel.gstep=null;renderEditor();""'); await W(300);
  const chips = await R('var ids=function(d){return d.dataset.fo.slice(3)},items=[].filter.call(ed.querySelectorAll(\'details[data-fo^="cb:"],details[data-fo^="gs:"]\'),function(d){return /^(cb|gs):[a-z0-9_]+$/.test(d.dataset.fo)});JSON.stringify(items.map(function(d){var c=[].filter.call(d.querySelectorAll(":scope > summary .tagchip"),function(x){return x.textContent!=="Tell me more"})[0];return ids(d)+":"+(c?c.textContent:"")}).filter(function(x){return!/:$/.test(x)}))').then(JSON.parse);
  ok('[signals] the chip shows on the restricted items only: the quiz "Expert only", g5 and g8 "Classic+", g7x "Deep only"', JSON.stringify(chips.sort()) === JSON.stringify(['b_quiz:Expert only', 'g5:Classic+', 'g7x:Deep only', 'g8:Classic+']), chips);
  await bar(p, 'audience', 'fun'); await bar(p, 'length', 'quick');
  const dims = await R('var ids=function(d){return d.dataset.fo.slice(3)},items=[].filter.call(ed.querySelectorAll(\'details[data-fo^="cb:"],details[data-fo^="gs:"]\'),function(d){return /^(cb|gs):[a-z0-9_]+$/.test(d.dataset.fo)});JSON.stringify(items.filter(function(d){return d.classList.contains("tagdim")}).map(function(d){var w=d.querySelector(":scope > summary .tagwhy");return ids(d)+":"+(w?w.textContent:"")}))').then(JSON.parse);
  ok('[signals] with the bar on Fun · Quick the left-out rows are dimmed with their reason (the quiz "Not on Fun", g5, g8, g7x "Not on Quick", the quiz\'s step "Its block: Not on Fun"), no other row', JSON.stringify(dims.sort()) === JSON.stringify(['b_quiz:Not on Fun', 'g5:Not on Quick', 'g7x:Not on Quick', 'g8:Not on Quick', 'g9:Its block: Not on Fun']), dims);
  await R('delete byId(D.poi.card,"b_quiz").tags;""'); await bar(p, 'audience', 'expert'); await bar(p, 'length', 'classic');

  // ---------- [long] ----------
  await R(RESET); await R('D.tour.tours.painting.src="card";ui.tab="guide";ui.level=9;ui.op={};renderAll(false);""'); await W(500);
  const r2 = () => R('var s=atSteps().filter(function(x){return x.ref==="r:r2"})[0];JSON.stringify([L(s.text),s.at.over||0,(function(){var r=[].filter.call(ed.querySelectorAll(".attbl tr[data-atstep]"),function(t){return t.dataset.atstep===s.id})[0],w=r&&r.querySelector(".atlong");return w?w.textContent:""})()])').then(JSON.parse);
  const k1 = await r2();
  ok('[long] Kept whole (the default): Expert\'s r2, one sentence of 42 words over the 40-word limit, is said in full, its step marked "runs long: 2 words over the limit"', await R('D.guide.atLong') === 'whole' && /where its trade arrived\.$/.test(k1[0]) && k1[1] === 2 && /runs long: 2 words over the limit/.test(k1[2]), k1);
  await tap('#ed [data-set="@D.guide.atLong"][data-v="cut"]');
  const k2 = await r2();
  ok('[long] Cut with "…" (a real click): it is cut at the limit and ends with …, no mark', await R('D.guide.atLong') === 'cut' && /…$/.test(k2[0]) && k2[1] === 0 && k2[2] === '', k2);
  await tap('#undo'); ok('[long] ...one Undo: Kept whole again', await R('D.guide.atLong') === 'whole');

  // ---------- [none] ----------
  const SRC = path.join(__dirname, '..', 'src'), hits = [];
  const OLD = [/hidden\s*\[/, /\b(st|step)\.len\b|\bs\.len\s*===?\s*"/, /shortTour|deepDive/, /data-gkeep|gskipped/, /\b(st|s)\.skip\b/, /len:"notquick"/];
  (function walk(d) { for (const f of fs.readdirSync(d)) { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) { walk(q); continue } if (!/\.(js|css)$/.test(f)) continue;
    let t = fs.readFileSync(q, 'utf8'); if (/core[\\/]scope\.js$/.test(q)) t = t.replace(/\/\* the migration \(the one rule[\s\S]*?\n(?=\/\/ Every combination)/, '');
    t.split('\n').forEach((l, i) => { if (OLD.some(re => re.test(l))) hits.push(path.relative(SRC, q) + ':' + (i + 1)) }) } })(SRC);
  ok('[none] no hidden[, step len, shortTour, deepDive or Keep / Skip store left in src/ (the migration rule in core/scope.js apart)', hits.length === 0, hits);

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
