// test11t (Playwright + the installed Edge): node tests/test11t.js -> PASS/FAIL per check. Merge round P3.5b7 (D3 A, call 33 f): the
// guidance's own per-profile columns become the framework's: a guidance item's words are content words (Language · Audience cells,
// the "Per audience" lines and their "+ Expert / + Fun" buttons gone), what plays for whom is the item's and the group's tags
// (core/scope.js scopeShown), At most a tour is a cell by Visit length; an App tip carries Show less; a card section's Shown is tags.
// Merge round P3.5b7c (call 45): how much Azu speaks is Overall › Talkativeness, two fields by Audience × Visit length: the pace (a
// tip at most every N s) and the ratio (each kind's weight at the start and at the end of the visit); the presets, the Talkativeness
// multiplier, each audience's Guidance level and each kind's cap and gap are gone.
// RECORD=1 writes tests/test11t_base.json from the shipped defaults (the developer approves the timelines; P3.5b7c's TIMELINES.md).
// [same]    for each of the 6 combinations (Expert / Fun x Quick / Classic / Deep) Simulate a visit gives every scripted visitor the
//           base's timeline, and a tour's plan is the same; every guidance word Expert and Fun hear, in EN and PT, is the same;
//           an older config (Per audience lines, an item's audience, a beat's audiences and tour length, the three caps) migrates on load;
//           an older config's guidance level, Talkativeness, breathing room, limits, kinds' caps and gaps, Mix and each audience's
//           Guidance level migrate into the pace's and the ratio's cells (each audience the set it had in force), the old keys gone;
// [pace]    the pace typed with the bar on Fun · Quick (real keys) changes only that cell; Fun · Quick's simulated visits keep their tips
//           at least that many seconds apart; its two neighbouring combinations' timelines (Fun · Classic, Expert · Quick) stay the
//           base's (call 85 d: re-simulated on 2 of the 5, the 6 timelines being [same]'s);
// [ratio]   Content's weight at the start raised with the bar on Expert · Classic (real keys) brings Content's first tip earlier there,
//           and only there (its two neighbours, Expert · Quick and Fun · Classic, re-simulated: call 85 d);
// [words]   a tip's Says typed on Fun · PT by real keys changes only its pt|fun cell; Expert keeps its words;
// [tags]    a tip tagged Expert only does not play on Fun (the scheduler and the simulator); a beat's and the group's tags gate the tour's
//           plan; a real click on the tags writes them; At most a tour edited on Quick changes only Quick's cell and Quick's plan;
// [less]    Show less on an App tip (a real tap) opens the panel with the three levels, the current one marked; a level picked there is
//           the value Settings › Tips shows and the scheduler reads; the link ends the words' row (merge P3.5b7b): Ask about the
//           view's bubble keeps its place, tail and height as without the link (one row, and two rows with room), wraps to a row of
//           its own at the words' left edge only when the last row is full; its tap area is the touch target (>= 44 x 44), hit at
//           its edges and by a real tap above the link;
// [section] a section tagged Deep only is left off the card on Quick and shown on Deep, with its chip and its dimmed row;
// [azu]     at Expert's r2 step, kept whole, the mascot covers 0 px of the words (light and dark);
// [none]    no auds, saysAud, tourLen, perQuick, perDeep or "+ Expert / + Fun" buttons left in src/ (the migration rule apart); no
//           preset, Talkativeness multiplier, audience's Guidance level, kind's cap or gap (GD_PRESETS, GD_TALK, gdPresetWrite,
//           guidancePreset) in src/ or in the page; App › 1.1 Profiles › Audience has no Guidance level row.
// MUTATE=1: a tip that ignores its tags, a pace number written to every visit length, Show less writing a value Settings does not
//   read, Show less on a row of its own, the pace read from Expert's cell for everyone, the ratio ignored: [tags], [less], [pace]
//   and [ratio] turn red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const BASE_FILE = path.join(__dirname, 'test11t_base.json');
const EDGE = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const AUDS = ['expert', 'fun'], LENS = ['quick', 'classic', 'deep'], LANGS = ['en', 'pt'];
// the guidance's fixed ground (as test9i's): no demo, the date fixed, the visitor reset, the phone on the card closed
const BASE = 'if(LAB.wall!=="ribeira")setWall("ribeira");LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.motion="phone";P.profile.mode="light";P.profile.lang="en";LAB.rowDemo=false;D.guide.gbtn="both";D.guide.mascot=true;D.guide.life="lively";D.poi.solemn=false;D.card.hints.on=true;' +
  'LAB.gdToday="2026-03-10";P.profile.audience="expert";P.profile.length="classic";D.app.onboarding.askAudience="card";P.profile.asked=true;G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.demo=false;gdChip(null);if(G.on)stopTour();closeOverlays();setWall("ribeira");pointOpen("painting");ui.view="main";ui.stop="closed";renderAll(false);""';
// Simulate a visit for one audience and visit length: every scripted visitor's dots (time, item, words, end, how) and skips; the
// tour's plan the scheduler gives now (its cap, budget and beats)
const SIM = (a, l) => `(function(){P.profile.audience="${a}";P.profile.length="${l}";emit("profileChanged","test");gdResetVisitor();var o={};
  GD_SIM_SCRIPTS.forEach(function(sc){var r=gdSimulate(sc.id);o[sc.id]={dots:r.dots.map(function(d){return[d.t,d.id,d.text,d.end,d.how]}),skips:r.skips.length}});
  var pl=gdPlanNow();o.plan={cap:pl.cap,budget:pl.budget,len:pl.len,aud:pl.aud,beats:pl.beats.map(function(b){return b.id+"@"+b.seam+(b.end!=null?"-"+b.end:"")})};
  return JSON.stringify(o)})()`;
// Every guidance word one audience hears in one language: each item's lines as it says them (each variant in turn, a returning visit's,
// a point with a card's) and each other word it owns (its chips, its titles: a line it says is heard in its lines); the guidance's
// shared words (Overall's, the groups')
const WORDS = (a, l) => `(function(){P.profile.audience="${a}";emit("profileChanged","test");return withLang("${l}",function(){var o={},sl={point:"The Torreão",min:3,thing:"the tower",year:1580};
  Object.keys(D.guidance.items).forEach(function(id){var it=D.guidance.items[id];if(!it||it.deleted)return;var n=[].concat(it.says||[]).length||1,x={lines:[]},var_=it["says"+"Aud"]?Object.keys(it["says"+"Aud"]).map(function(k){return it["says"+"Aud"][k]}):[];
    for(var i=0;i<n;i++)x.lines.push(gdLine(it,false,Object.assign({n:i},sl)));x.back=gdLine(it,true,sl);if(it.saysCard)x.card=gdLine(it,false,Object.assign({card:true},sl));
    var said=[].concat(it.says||[],it.saysBack||[],it.saysCard||[]).concat(var_);x.own={};(TXO["gd:i:"+id]||[]).forEach(function(k){if(said.indexOf(k)<0)x.own[k]=TXT(k)});o[id]=x});
  o["(shared)"]={};Object.keys(TXOWN).forEach(function(k){if(/^gd:(overall|g:)/.test(TXOWN[k]))o["(shared)"][k]=TXT(k)});return JSON.stringify(o)})})()`;

(async () => {
  const b = await chromium.launch({ executablePath: EDGE });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const load = async () => { await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(2500) };
  await p.goto(labUrl('#probe')); await load();
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1500) : '')); };
  const simAll = async () => { const o = {}; for (const a of AUDS) for (const l of LENS) o[a + '|' + l] = JSON.parse(await R(SIM(a, l))); return o };
  const wordsAll = async () => { const o = {}; for (const l of LANGS) for (const a of AUDS) o[l + '|' + a] = JSON.parse(await R(WORDS(a, l))); return o };

  if (process.env.RECORD) {
    await R(BASE); const sim = await simAll(); await R(BASE); const words = await wordsAll();
    fs.writeFileSync(BASE_FILE, JSON.stringify({ sim, words }, null, 1));
    console.log('RECORDED ' + BASE_FILE);
    for (const k of Object.keys(sim)) console.log(k, JSON.stringify(sim[k].plan), Object.keys(sim[k]).filter(x => x !== 'plan').map(x => x + ':' + sim[k][x].dots.length).join(' '));
    console.log('quizpromise', JSON.stringify(words['en|expert'].quizpromise.lines), JSON.stringify(words['en|fun'].quizpromise.lines));
    ok('no page errors', errs.length === 0, errs.slice(0, 3));
    await b.close(); return;
  }
  const W = ms => p.waitForTimeout(ms);
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(350) };
  const { bar } = require('./bar');
  const MUT = process.env.MUTATE ? 'var _so=scopeTagsOff;scopeTagsOff=function(i,c){return i&&i.groupName!==undefined?[]:_so(i,c)};var _ss=scopeSet;scopeSet=function(pa,v,o){if(/perTour$/.test(pa)){var t=getPath(pa)||{};Object.keys(t).forEach(function(k){t[k]=v});return}return _ss(pa,v,o)};gdLessPick=function(v){P.gdVisitor.prefs.tipsLess=v;if(G.gd.cur&&G.gd.cur.ask)gdKeep();renderPhone(true)};var _gp=gdPace;gdPace=function(c){return _gp(Object.assign({},c||scopeNow(),{audience:"expert"}))};gdRatioAt=function(){return 100};var st=document.createElement("style");st.textContent=".gdbub .gdlessgap{display:block}";document.head.appendChild(st);""' : '';
  const mut = async () => { if (MUT) await R(MUT) };
  if (MUT) { await mut(); console.log('MUTATION: a guidance item that ignores its tags; a pace number written to every visit length; Show less writing a value Settings does not read; Show less on a row of its own; the pace read from Expert\'s cell for everyone; the ratio ignored') }
  const BASEF = JSON.parse(fs.readFileSync(BASE_FILE, 'utf8'));
  // the words: each base key compared (a word added since, Show less's, is not in the base)
  // B's Who's exploring page (pg_aud, no words of its own) became Choose's in merge P4.3: the base's item has no successor to compare
  const diffW = (a, b) => Object.keys(b).map(k => [k, Object.keys(b[k]).filter(id => id !== 'pg_aud').filter(id => { const x = a[k] && a[k][id], y = b[k][id]; if (!x) return true; if (id === '(shared)') return Object.keys(y).some(w => x[w] !== y[w]);
    return JSON.stringify([x.lines, x.back, x.card]) !== JSON.stringify([y.lines, y.back, y.card]) || Object.keys(y.own).some(w => x.own[w] !== y.own[w]) }).map(id => [id, String(JSON.stringify(a[k] && a[k][id])).slice(0, 300), String(JSON.stringify(b[k][id])).slice(0, 300)])]).filter(x => x[1].length);
  const diff = (a, b) => Object.keys(b).filter(k => JSON.stringify(a[k]) !== JSON.stringify(b[k])).map(k => [k, Object.keys(b[k]).filter(f => JSON.stringify(a[k] && a[k][f]) !== JSON.stringify(b[k][f])).map(f => [f, String(JSON.stringify(a[k] && a[k][f])).slice(0, 300), String(JSON.stringify(b[k][f])).slice(0, 300)])]);

  // ---------- [same] ----------
  await R(BASE); const sim = await simAll(); const ds = diff(sim, BASEF.sim);
  ok('[same] Simulate a visit: each of the 6 combinations (Expert / Fun x Quick / Classic / Deep) gives every scripted visitor its HEAD timeline, and the tour\'s plan is the same', ds.length === 0, ds);
  ok('[same] ...and the base is not one timeline for all: Fun gets the treasure hunt and Expert not; Quick\'s plan caps at 2, Deep\'s at 5', JSON.stringify(sim['fun|classic'].first.dots).indexOf('"hunt"') >= 0 && JSON.stringify(sim['expert|classic'].first.dots).indexOf('"hunt"') < 0 && sim['expert|quick'].plan.cap === 2 && sim['expert|deep'].plan.cap === 5, [sim['expert|quick'].plan, sim['expert|deep'].plan]);
  await R(BASE); const words = await wordsAll(); const dw = diffW(words, BASEF.words);
  ok('[same] every guidance word Expert and Fun hear, in EN and PT, is the HEAD word (each item\'s lines in turn, a returning visit\'s, a point with a card\'s, its other words; the shared words)', dw.length === 0, dw);
  ok('[same] ...Expert\'s quiz promise is its own words, Fun\'s the plain promise', words['en|expert'].quizpromise.lines[0] === 'Want three tough questions at the end?' && /^Just so you know/.test(words['en|fun'].quizpromise.lines[0]) && words['pt|expert'].quizpromise.lines[0] === 'Quer três perguntas difíceis no fim?', [words['en|expert'].quizpromise.lines, words['en|fun'].quizpromise.lines]);
  // an older config: the stores b7 replaces, as a saved config held them
  const OLD = 'var I=D.guidance.items,g=gdGroupById("ontour"),tp=D.words.tx.tour_promise;delete I.hunt.tags;I.hunt.aud="fun";I.tapmarker.aud="";I.dontsay.auds={expert:true,fun:true};I.dontsay.tourLen="every";I.water.auds={expert:true,fun:true};I.water.tourLen="every";' +
    'g.perTour=3;g.perQuick=2;g.perDeep=5;g.auds={expert:true,fun:true};I.quizpromise.saysAud={expert:"tour_promise_expert"};D.words.tx.tour_promise={en:tp["en|fun"],pt:tp["pt|fun"]};D.words.tx.tour_promise_expert={en:tp["en|expert"],pt:tp["pt|expert"]};' +
    'D.card.sections.forEach(function(s){delete s.onBar});D.card.sections[1].shown="card";D.card.sections[2].shown=false;D.card.sections[0].shown=true;scopeExpandAll();""';
  await R(BASE); await R(OLD);
  const mig = await R('var I=D.guidance.items,g=gdGroupById("ontour"),S=D.card.sections;JSON.stringify([I.hunt.tags,"aud" in I.hunt,"aud" in I.tapmarker,I.tapmarker.tags||null,I.dontsay.tags||null,"auds" in I.dontsay,"tourLen" in I.water,g.perTour,"perQuick" in g,"perDeep" in g,"auds" in g,g.tags||null,"saysAud" in I.quizpromise,!!D.words.tx.tour_promise_expert,D.words.tx.tour_promise["en|expert"],D.words.tx.tour_promise["en|fun"],S[0].tags||null,S[1].onBar,S[2].tags,S.some(function(s){return"shown" in s}),S[0].onBar])').then(JSON.parse);
  ok('[same] an older config migrates on load: the hunt\'s audience its tags (Fun only), an empty one nothing, a beat\'s and the group\'s audiences and tour length nothing (everyone), the three caps one cell per visit length, Expert\'s line its cells (the variant\'s word gone), a section\'s Shown its tags and onBar', JSON.stringify(mig.slice(0, 13)) === JSON.stringify([{ aud: ['fun'] }, false, false, null, null, false, false, { 'length:quick': 2, 'length:classic': 3, 'length:deep': 5 }, false, false, false, null, false]) && mig[13] === false && mig[14] === 'Want three tough questions at the end?' && /^Just so you know/.test(mig[15]) && mig[16] === null && mig[17] === false && mig[20] === true && JSON.stringify(mig[18]) === '{"len":"none"}' && mig[19] === false, mig);
  await R('D.card.sections[1].onBar=true;delete D.card.sections[2].tags;""');
  const simO = await simAll(), wO = await wordsAll(), dso = diff(simO, BASEF.sim), dwo = diffW(wO, BASEF.words);
  ok('[same] ...and with it the 6 timelines and every word are the base\'s', dso.length === 0 && dwo.length === 0, [dso, dwo]);
  // an older config's guidance level, Talkativeness, room, limits, kinds' caps and gaps, Mix and audiences' levels (merge P3.5b7c)
  const OLD7C = 'var g=D.guidance,A=D.app.audiences;delete g.pace;delete g.ratio;g.preset="first";g.talk="quiet";g.breathing=15;g.perMinute=2;g.perVisit=30;g.mix={app:[70,40,15],content:[25,50,60],fun:[5,10,25]};' +
    'g.kinds[0].cap=20;g.kinds[0].gap=0;g.kinds[1].cap=12;g.kinds[1].gap=60;g.kinds[2].cap=4;g.kinds[2].gap=300;A.expert.guidancePreset="first";A.fun.guidancePreset="family";scopeExpandAll();""';
  await R(BASE); await R(OLD7C);
  const m7 = await R('var g=D.guidance,A=D.app.audiences,o={};["expert","fun"].forEach(function(a){["quick","classic","deep"].forEach(function(l){var c={audience:a,length:l};o[a+"|"+l]=[gdPace(c),gdRatio("app",c),gdRatio("content",c),gdRatio("fun",c)]})});' +
    'JSON.stringify({cells:o,old:["preset","talk","breathing","perMinute","perVisit","mix"].filter(function(k){return k in g}),kinds:g.kinds.filter(function(k){return"cap" in k||"gap" in k}).length,aud:Object.keys(A).filter(function(a){return"guidancePreset" in A[a]}),' +
    'phone:(P.profile.audience="fun",P.profile.length="quick",gdCtxBase().pace)})').then(JSON.parse);
  const m7ok = ['quick', 'classic', 'deep'].every(l => JSON.stringify(m7.cells['expert|' + l]) === '[60,[70,15],[25,60],[5,25]]' && JSON.stringify(m7.cells['fun|' + l]) === '[30,[60,15],[25,45],[15,40]]');
  ok('[same] an older config\'s levels migrate into the cells: Expert (its level the same as Overall\'s, First visit, with Talkativeness Quiet) a tip at most every 60 s, the Mix on arrival and at the end; Fun (Family) 30 s and Family\'s Mix; every visit length the same; the old keys, the kinds\' caps and gaps and the audiences\' levels gone; the phone reads Fun\'s cell', m7ok && m7.old.length === 0 && m7.kinds === 0 && m7.aud.length === 0 && m7.phone === 30, m7);

  // ---------- [pace] ----------
  await p.reload(); await load(); await mut(); await R(BASE);
  const simOne = (a, l) => R(SIM(a, l)).then(JSON.parse);
  await bar(p, 'audience', 'fun'); await bar(p, 'length', 'quick');
  await R('ui.tab="guide";ui.op["gt4"]=true;ui.op["gd:overall"]=true;renderEditor();""'); await W(500);
  const pc0 = await R('JSON.stringify(D.guidance.pace)').then(JSON.parse);
  const pin = p.locator('#ed input.u[type="number"][data-num="@D.guidance.pace"]').first(); await pin.scrollIntoViewIfNeeded(); await pin.click(); await p.keyboard.press('Control+A'); await p.keyboard.type('60'); await p.keyboard.press('Tab'); await W(500);
  const pc1 = await R('JSON.stringify(D.guidance.pace)').then(JSON.parse);
  const others = Object.keys(pc0).filter(k => k !== 'audience:fun|length:quick');
  ok('[pace] the pace typed with the bar on Fun · Quick (real keys: 60) writes its cell only: Fun · Quick ' + pc0['audience:fun|length:quick'] + ' → 60, the other 5 cells kept', pc1['audience:fun|length:quick'] === 60 && pc0['audience:fun|length:quick'] !== 60 && others.every(k => pc1[k] === pc0[k]), [pc0, pc1]);
  const gaps = await R('P.profile.audience="fun";P.profile.length="quick";var tour={};gdItems().forEach(function(x){if(x.onTour)tour[x.id]=1});var o={};GD_SIM_SCRIPTS.forEach(function(sc){gdResetVisitor();var t=gdSimulate(sc.id).dots.filter(function(d){return!d.cue&&!tour[d.base||d.id]}).map(function(d){return d.t});o[sc.id]=t.slice(1).map(function(x,i){return x-t[i]})});JSON.stringify(o)').then(JSON.parse);
  const minGap = Math.min(...Object.values(gaps).flat());
  const base30 = Object.values(BASEF.sim['fun|quick']).filter(x => x.dots).map(x => x.dots.filter(d => !/^(nudge|label|navbar|ba|strip|term)$/.test(d[1])).map(d => d[0])).map(t => t.slice(1).map((x, i) => x - t[i])).flat();
  ok('[pace] ...Fun · Quick\'s simulated visits (the 6 scripted visitors) keep every two tips at least 60 s apart (the closest ' + minGap / 1000 + ' s; at its shipped pace the base has tips ' + Math.min(...base30) / 1000 + ' s apart)', minGap >= 60000 && Math.min(...base30) < 60000, gaps);
  /* re-simulated on 2 of the other 5 combinations, the cell's two neighbours (call 85 d, a safe cut): Fun · Classic (the same audience)
     and Expert · Quick (the same visit length); the write itself is read in all 6 cells above, and the 6 timelines are [same]'s */
  const pOther = {}; for (const k of ['fun|classic', 'expert|quick']) pOther[k] = await simOne(...k.split('|'));
  const dp = diff(pOther, Object.fromEntries(Object.keys(pOther).map(k => [k, BASEF.sim[k]])));
  ok('[pace] ...the two neighbouring combinations\' timelines are the base\'s (Fun · Classic, Expert · Quick; the 6 are [same]\'s)', dp.length === 0, dp);
  await tap('#undo'); ok('[pace] ...one Undo puts Fun · Quick\'s cell back', await R('D.guidance.pace["audience:fun|length:quick"]') === pc0['audience:fun|length:quick']);

  // ---------- [ratio] ----------
  await R(BASE); await bar(p, 'audience', 'expert'); await bar(p, 'length', 'classic');
  await R('ui.tab="guide";ui.op["gt4"]=true;ui.op["gd:overall"]=true;renderEditor();""'); await W(500);
  const firstC = (a, l) => R(`P.profile.audience="${a}";P.profile.length="${l}";gdResetVisitor();var d=gdSimulate("first").dots.filter(function(x){return!x.cue&&x.kind==="content"})[0];d?d.t:null`);
  const fc0 = await firstC('expert', 'classic'), rc0 = await R('JSON.stringify(D.guidance.ratio.content.start)').then(JSON.parse);
  await R('P.profile.audience="expert";P.profile.length="classic";""');
  const rin = p.locator('#ed input[data-num="@D.guidance.ratio.content.start"]').first(); await rin.scrollIntoViewIfNeeded(); await rin.click(); await p.keyboard.press('Control+A'); await p.keyboard.type('90'); await p.keyboard.press('Tab'); await W(500);
  const rc1 = await R('JSON.stringify(D.guidance.ratio.content.start)').then(JSON.parse), fc1 = await firstC('expert', 'classic');
  ok('[ratio] Content\'s weight at the start typed with the bar on Expert · Classic (real keys: ' + rc0['audience:expert|length:classic'] + ' → 90) writes that cell only and brings Content\'s first tip earlier in a first visit: ' + (fc0 / 1000) + ' s → ' + (fc1 / 1000) + ' s', rc1['audience:expert|length:classic'] === 90 && Object.keys(rc0).filter(k => k !== 'audience:expert|length:classic').every(k => rc1[k] === rc0[k]) && fc1 != null && fc0 != null && fc1 < fc0, [rc0, rc1, fc0, fc1]);
  /* re-simulated on 2 of the other 5 combinations, the cell's two neighbours (call 85 d, a safe cut): Expert · Quick (the same audience)
     and Fun · Classic (the same visit length); the write itself is read in all 6 cells above, and the 6 timelines are [same]'s */
  const rOther = {}; for (const k of ['expert|quick', 'fun|classic']) rOther[k] = await simOne(...k.split('|'));
  const dr = diff(rOther, Object.fromEntries(Object.keys(rOther).map(k => [k, BASEF.sim[k]])));
  ok('[ratio] ...the two neighbouring combinations\' timelines are the base\'s (Expert · Quick, Fun · Classic; the 6 are [same]\'s)', dr.length === 0, dr);
  await tap('#undo'); ok('[ratio] ...one Undo puts the cell back', await R('D.guidance.ratio.content.start["audience:expert|length:classic"]') === rc0['audience:expert|length:classic']);
  await bar(p, 'audience', 'expert'); await bar(p, 'length', 'classic');

  // ---------- [words] ----------
  await p.reload(); await load(); await mut(); await R(BASE);
  await bar(p, 'lang', 'pt'); await bar(p, 'audience', 'fun');
  await R('gdOpenItem("tapmarker","says");""'); await W(400);
  const w0 = await R('JSON.stringify(D.words.tx.wall_tip)').then(JSON.parse);
  const boxSel = '#ed [data-fo="gd:i:tapmarker"] [data-tx="wall_tip|pt"]';
  const box1 = p.locator(boxSel).first(); await box1.scrollIntoViewIfNeeded(); await box1.click(); await p.keyboard.press('Control+A'); await p.keyboard.type('Toca aqui, amigo!'); await p.keyboard.press('Tab'); await W(500);
  const w1 = await R('JSON.stringify(D.words.tx.wall_tip)').then(JSON.parse);
  ok('[words] a tip\'s Says typed on Fun · PT by real keys (the Tap a marker tip\'s box) writes its pt|fun cell only: pt|expert and the EN cells keep their words', w1['pt|fun'] === 'Toca aqui, amigo!' && w1['pt|expert'] === w0['pt|expert'] && w1['en|fun'] === w0['en|fun'] && w1['en|expert'] === w0['en|expert'] && w0['pt|expert'] !== 'Toca aqui, amigo!', [w0, w1]);
  const heard = await R('var it=gdItemNow("tapmarker"),o={};["expert","fun"].forEach(function(a){P.profile.audience=a;o[a]=withLang("pt",function(){return gdLine(it,false,{})})});P.profile.audience="fun";JSON.stringify(o)').then(JSON.parse);
  ok('[words] ...the tip says Fun\'s words to Fun and Expert\'s to Expert (PT)', heard.fun === 'Toca aqui, amigo!' && heard.expert === w0['pt|expert'], heard);
  ok('[words] the Says group has no "Per audience" lines and no "+ Expert / + Fun" buttons; A returning visit stays a variant on the tip', await R('var f=ed.querySelector(\'[data-fo="gd:i:tapmarker"]\');!f.querySelector("[data-gdaudadd],[data-gdauddel]")&&!/Per audience/.test(f.textContent)&&/A returning visit/.test(f.textContent)'));
  await tap('#undo'); ok('[words] ...one Undo puts the cell back', await R('D.words.tx.wall_tip["pt|fun"]') === w0['pt|fun']);
  await bar(p, 'lang', 'en'); await bar(p, 'audience', 'expert');

  // ---------- [tags] ----------
  await R(BASE); await R('gdOpenItem("tapmarker","only");""'); await W(400);
  const t0 = await R('JSON.stringify([].map.call(ed.querySelectorAll(\'.ktags[data-tags="gi:tapmarker"] button\'),function(b){return b.textContent+(b.getAttribute("aria-pressed")==="true"?"*":"")}))').then(JSON.parse);
  ok('[tags] a tip\'s Only if holds its Shown: Visit length From Quick* · From Classic · Deep only · Never, Audiences Expert* · Fun*', JSON.stringify(t0) === '["From Quick*","From Classic","Deep only","Never","Expert*","Fun*"]', t0);
  await tap('#ed [data-tag="gi:tapmarker|aud|fun"]');
  const tg = await R('JSON.stringify(D.guidance.items.tapmarker.tags||null)');
  const plays = async a => R(`P.profile.audience="${a}";gdResetVisitor();var r=gdSimulate("first");JSON.stringify([r.dots.some(function(d){return d.id==="tapmarker"}),gdCheck(gdItemNow("tapmarker"),gdItems(),gdNewMemory(0),Object.assign(gdContext(),{aud:"${a}"}),0).no||""])`).then(JSON.parse);
  const pf = await plays('fun'), pe = await plays('expert');
  ok('[tags] a real click lets Fun go: Tap a marker is tagged Expert only; on Fun it never plays (the simulator, and the scheduler says why), on Expert it does', tg === '{"aud":["expert"]}' && !pf[0] && /only for Expert \(the audience is Fun\)/.test(pf[1]) && pe[0], [tg, pf, pe]);
  await R('P.profile.audience="expert";""'); await bar(p, 'audience', 'fun'); await R('gdOpenItem("tapmarker","only");""'); await W(400);
  const dim = await R('var f=ed.querySelector(\'[data-fo="gd:i:tapmarker"]\'),s=f.querySelector(":scope > summary");JSON.stringify([f.classList.contains("tagdim"),(s.querySelector(".tagchip")||{}).textContent||"",(s.querySelector(".tagwhy")||{}).textContent||""])').then(JSON.parse);
  ok('[tags] ...its row shows the chip "Expert only", and with the bar on Fun it is dimmed with its reason "Not on Fun"', dim[0] && dim[1] === 'Expert only' && dim[2] === 'Not on Fun', dim);
  await tap('#undo'); ok('[tags] ...one Undo: no tags, for everyone', await R('!D.guidance.items.tapmarker.tags'));
  const huntT = await R('JSON.stringify([D.guidance.items.hunt.tags,"aud" in D.guidance.items.hunt])');
  ok('[tags] the treasure hunt (Fun only before) is a tag set: Fun only, no Only if audience left', huntT === '[{"aud":["fun"]},false]', huntT);
  // the group: its Shown, and At most a tour by Visit length
  await bar(p, 'audience', 'expert'); await bar(p, 'length', 'quick');
  await R('ui.tab="guide";ui.op["gt4"]=true;ui.op["gd:fun"]=true;ui.op["gd:g:ontour"]=true;renderEditor();""'); await W(500);
  const gp = await R('gdGroupPath("ontour")'), cell0 = await R(`JSON.stringify(getPath("${gp}perTour"))`).then(JSON.parse);
  const sl = p.locator(`#ed input[type="range"][data-num="@${gp}perTour"]`).first(); await sl.scrollIntoViewIfNeeded(); await sl.focus(); await p.keyboard.press('ArrowLeft'); await W(500);
  const cell1 = await R(`JSON.stringify(getPath("${gp}perTour"))`).then(JSON.parse);
  const caps = await R('var o={};["quick","classic","deep"].forEach(function(l){P.profile.length=l;o[l]=gdPlanNow().cap});P.profile.length="quick";JSON.stringify(o)').then(JSON.parse);
  ok('[tags] At most a tour edited on Quick (a real key on its slider) changes only Quick\'s cell: Quick 2 → 1, Classic 3 and Deep 5 kept; each visit length\'s plan reads its own', cell0['length:quick'] === 2 && cell1['length:quick'] === 1 && cell1['length:classic'] === 3 && cell1['length:deep'] === 5 && caps.quick === 1 && caps.classic === 3 && caps.deep === 5, [cell0, cell1, caps]);
  await tap('#undo');
  await tap('#ed [data-tag="gg:ontour|aud|fun"]');
  const gplan = await R('var o={};["expert","fun"].forEach(function(a){P.profile.audience=a;var pl=gdPlanNow();o[a]=[pl.beats.length,pl.why.quizpromise||""]});P.profile.audience="expert";JSON.stringify([gdGroupById("ontour").tags,o])').then(JSON.parse);
  ok('[tags] the group\'s Shown (a real click: Expert only) gates the tour\'s plan: Expert keeps its beats, Fun gets none, "On the tour: only for Expert"', JSON.stringify(gplan[0]) === '{"aud":["expert"]}' && gplan[1].expert[0] > 0 && gplan[1].fun[0] === 0 && /On the tour: only for Expert/.test(gplan[1].fun[1]), gplan);
  await tap('#undo'); ok('[tags] ...one Undo: the group is for everyone again', await R('!gdGroupById("ontour").tags'));
  await bar(p, 'length', 'classic');

  // ---------- [less] ----------
  await R(BASE); await R('P.gdVisitor.prefs.tips="all";var my=gdDemoBegin();gdDemoShow(gdItemNow("askview"),30000);""'); await W(700);
  ok('[less] an App tip (Ask about the view) carries Show less', await R('!!ph.querySelector(".gdbub:not(.gd-out) [data-gdless]")'));
  const pb = await p.locator('#ph .gdbub:not(.gd-out) [data-gdless]').first().boundingBox(); await p.mouse.click(pb.x + pb.width / 2, pb.y + pb.height / 2); await W(500);
  const panel = await R('JSON.stringify([].map.call(ph.querySelectorAll(".gdbub:not(.gd-out) .gdlessp button"),function(b){return b.textContent+(b.getAttribute("aria-pressed")==="true"?"*":"")}))').then(JSON.parse);
  ok('[less] a real tap opens the panel: the Tips levels All* · Essentials only · Off, the current one marked', JSON.stringify(panel) === '["All*","Essentials only","Off"]', panel);
  const eb = await p.locator('#ph .gdlessp [data-gdlesspick="essentials"]').first().boundingBox(); await p.mouse.click(eb.x + eb.width / 2, eb.y + eb.height / 2); await W(500);
  const lv = await R('setOverlay("settings",true);renderPhone(false);var s=ph.querySelector(".vtips [aria-pressed=\\"true\\"],.vtips .on,.vtips [aria-checked=\\"true\\"]");var o=JSON.stringify([gdPrefs().tips,s?s.textContent.trim():"",gdContext().tips]);setOverlay("settings",false);renderPhone(false);o').then(JSON.parse);
  ok('[less] Essentials only picked there is the value Settings › Tips shows and the scheduler reads', lv[0] === 'essentials' && /Essentials only/.test(lv[1]) && lv[2] === 'essentials', lv);
  const notOn = await R('P.gdVisitor.prefs.tips="all";gdDemoBegin();gdDemoShow(gdItemNow("inview"),8000);var a=!!ph.querySelector(".gdbub:not(.gd-out) [data-gdless]");gdDemoBegin();gdDemoShow(gdItemNow("joke"),8000);var b=!!ph.querySelector(".gdbub:not(.gd-out) [data-gdless]");gdStop("test");JSON.stringify([a,b])').then(JSON.parse);
  ok('[less] ...never on a Content or a Fun tip', !notOn[0] && !notOn[1], notOn);
  // on the words' row (merge P3.5b7b, call 44 a): Ask about the view's bubble with the link against the same bubble without it
  // (Show less Off: the bubble as it was before b7, adbf8ad), for its own line, a two-row line whose last row has room, and a line whose
  // last row is full. Measures in the phone's own pixels (offsets in the bubble); the words' last row is the last client rect of its words
  const W0 = await R('D.words.tx.gd_askview["en|expert"]');
  const BUB = (text, less) => R(`D.words.tx.gd_askview["en|expert"]=${JSON.stringify(text)};D.guidance.showLess=${less};P.gdVisitor.prefs.tips="all";gdDemoBegin();gdDemoShow(gdItemNow("askview"),30000);""`)
    .then(() => W(700)).then(() => R('var b=ph.querySelector(".gdbub:not(.gd-out)"),w=b.querySelector("[data-gdbub]"),l=b.querySelector(".gdless"),q=ph.getBoundingClientRect().width/ph.offsetWidth,rg=document.createRange(),sp=w.querySelector(".gdlessgap");rg.setStart(w,0);if(sp)rg.setEndBefore(sp);else rg.setEnd(w,w.childNodes.length);' +
      'var rs=rg.getClientRects(),last=rs[rs.length-1],B=b.getBoundingClientRect(),ws=getComputedStyle(w);JSON.stringify({bub:[b.offsetLeft,b.offsetTop,b.offsetWidth,b.offsetHeight],tail:b.dataset.tail,rows:Math.round((w.offsetHeight-parseFloat(ws.paddingTop)-parseFloat(ws.paddingBottom))/parseFloat(ws.lineHeight)),' +
      'lastTop:Math.round((last.top-B.top)/q),lastRight:Math.round((last.right-B.left)/q),x0:w.offsetLeft+parseFloat(ws.paddingLeft),lh:parseFloat(ws.lineHeight),less:l?[l.offsetLeft,l.offsetTop,l.offsetWidth,l.offsetHeight]:null,text:w.textContent})')).then(JSON.parse);
  const TWO = 'Ask me about anything you see on the wall: a tower, a ship or a window.', LONG = 'Ask me about anything you see on the wall: a tower, a ship, a window or a person in the square below.';
  await R(BASE); const fit = {};
  for (const [k, t] of [['own', W0], ['two', TWO], ['long', LONG]]) { fit[k] = await BUB(t, true); fit[k + '_off'] = await BUB(t, false) }
  await R(`D.words.tx.gd_askview["en|expert"]=${JSON.stringify(W0)};D.guidance.showLess=true;gdStop("test");""`);
  const sameRow = f => f.less && Math.abs(f.less[1] - f.lastTop) <= 1 && f.less[0] > f.lastRight;
  ok('[less] on the words\' row: Ask about the view\'s bubble keeps its place beside the mascot (the same left, top, height and tail as without the link, as before b7) and the link ends its one row after the last word', fit.own.bub[0] === fit.own_off.bub[0] && fit.own.bub[1] === fit.own_off.bub[1] && fit.own.bub[3] === fit.own_off.bub[3] && fit.own.tail === fit.own_off.tail && fit.own.rows === 1 && sameRow(fit.own) && fit.own.text === fit.own_off.text, [fit.own, fit.own_off]);
  ok('[less] ...a two-row line whose last row has room: the same height and place as without the link, the link on the second row after its last word', fit.two.rows === 2 && fit.two.bub[1] === fit.two_off.bub[1] && fit.two.bub[3] === fit.two_off.bub[3] && sameRow(fit.two), [fit.two, fit.two_off]);
  ok('[less] ...a line whose last row is full: the link wraps to a row of its own, at the words\' left edge, one row taller by the control\'s own line (and only then)', fit.long.rows === fit.long_off.rows + 1 && Math.abs(fit.long.bub[3] - fit.long_off.bub[3] - fit.long.less[3]) <= 1 && fit.long.less && Math.abs(fit.long.less[0] - fit.long.x0) <= 1 && fit.long.less[1] > fit.long.lastTop, [fit.long, fit.long_off]);
  // the tap area (merge P4.0, call 49 b; judged by its own extents, call 51 b): the control's box grown right, up and down by --less-r, -u,
  // -d (never left over the words), at least the touch target each way, hit-tested inside its four edges; a real tap near its top edge
  await R(BASE); await R('P.gdVisitor.prefs.tips="all";gdDemoBegin();gdDemoShow(gdItemNow("askview"),30000);""'); await W(700);
  const hit = await R('var l=ph.querySelector(".gdbub:not(.gd-out) .gdless"),cs=getComputedStyle(l),q=ph.getBoundingClientRect().width/ph.offsetWidth,r=l.getBoundingClientRect(),cx=(r.left+r.right)/2,cy=(r.top+r.bottom)/2,lr=parseFloat(cs.getPropertyValue("--less-r"))*q,lu=parseFloat(cs.getPropertyValue("--less-u"))*q,ld=parseFloat(cs.getPropertyValue("--less-d"))*q,' +
    'at=function(x,y){var e=document.elementFromPoint(x,y);return!!e&&e.closest("[data-gdless]")===l};JSON.stringify({w:(r.width+lr)/q,h:(r.height+lu+ld)/q,tt:themeVar("--ts-touch-target"),box:[Math.round(r.width/q),Math.round(r.height/q)],edges:[at(cx,r.top-lu+2),at(cx,r.bottom+ld-2),at(r.left+2,cy),at(r.right+lr-2,cy)],dy:r.height/2+lu-2})').then(JSON.parse);
  ok('[less] the link\'s tap area is its own (grown right, up and down, never left over the words): at least the touch target (' + hit.tt + ') each way, larger than the link, and inside its four edges a tap hits the link', hit.w >= parseFloat(hit.tt) - 0.5 && hit.h >= parseFloat(hit.tt) - 0.5 && hit.box[1] < 44 && hit.edges.every(Boolean), hit);
  const lb = await p.locator('#ph .gdbub:not(.gd-out) [data-gdless]').first().boundingBox(); await p.mouse.click(lb.x + lb.width / 2, lb.y + lb.height / 2 - hit.dy + 2); await W(500);
  ok('[less] ...a real tap ' + Math.round(hit.dy - 2) + ' px above the link\'s middle (outside its words, inside its tap area) opens the panel', await R('!!ph.querySelector(".gdbub:not(.gd-out) .gdlessp")'));
  await R('gdStop("test");""');

  // ---------- [section] ----------
  await R(BASE); await bar(p, 'length', 'quick');
  await R('ui.tab="card";ui.op["s2"]=true;ui.op["sec:stories"]=true;goScreen("main",{stop:"full"});renderAll(false);""'); await W(500);
  await tap('#ed [data-tag="s:stories|len|deep"]');
  const secOn = () => R('var s=byId(D.card.sections,"stories");JSON.stringify([shownOnCard(s),shownOnBar(s),!!scr.querySelector(\'[data-ref="b:b_story"]\'),!!ph.querySelector(\'#navbar [data-navsec="stories"]\')])').then(JSON.parse);
  const sq = await secOn();
  const sdim = await R('var f=ed.querySelector(\'[data-fo="sec:stories"]\'),s=f.querySelector(":scope > summary");JSON.stringify([byId(D.card.sections,"stories").tags,f.classList.contains("tagdim"),(s.querySelector(".tagchip")||{}).textContent||"",(s.querySelector(".tagwhy")||{}).textContent||""])').then(JSON.parse);
  ok('[section] a real click tags Stories Deep only: on Quick it leaves the card and the bar (its Story block gone), its chip "Deep only", its row dimmed "Not on Quick"', JSON.stringify(sdim[0]) === '{"len":"deep"}' && sq[0] === false && sq[1] === false && sq[2] === false && sq[3] === false && sdim[1] && sdim[2] === 'Deep only' && sdim[3] === 'Not on Quick', [sq, sdim]);
  await bar(p, 'length', 'deep'); await R('goScreen("main",{stop:"full"});renderPhone(false);""'); const sd = await secOn();
  ok('[section] ...on Deep it is on the card and the bar', sd[0] && sd[1] && sd[2] && sd[3], sd);
  await tap('#undo'); ok('[section] ...one Undo: for everyone again', await R('!byId(D.card.sections,"stories").tags'));
  await bar(p, 'length', 'classic');

  // ---------- [azu] ----------
  const inkOver = 'var m=ph.querySelector(".mascot").getBoundingClientRect(),a=0,w=document.createTreeWalker(scr,NodeFilter.SHOW_TEXT),n,rg=document.createRange();while((n=w.nextNode())){if(!/\\S/.test(n.nodeValue))continue;var cs=getComputedStyle(n.parentElement);if(cs.visibility==="hidden"||cs.display==="none"||cs.opacity==="0")continue;rg.selectNodeContents(n);[].forEach.call(rg.getClientRects(),function(r){var x=Math.min(r.right,m.right)-Math.max(r.left,m.left),y=Math.min(r.bottom,m.bottom)-Math.max(r.top,m.top);if(x>1&&y>1)a+=x*y})}Math.round(a)';
  for (const dark of [false, true]) {
    await R(BASE + ';D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;D.guide.voice.set="device";D.guide.panel="dock";D.guide.dockStart="mini";D.tour.tours.painting.src="card";P.profile.mode="' + (dark ? 'dark' : 'light') + '";ui.view="main";ui.stop="full";renderAll(false);startTour();var j=D.tour.guideSteps.findIndex(function(s){return s.ref==="r:r2"});if(j>0){stopSpeech();G.i=j;runStep()}ui.dockH="mini";renderGuide();""');
    let last = null, same = 0; const s0 = Date.now(); while (Date.now() - s0 < 10000 && same < 3) { const y = await R('JSON.stringify([Math.round(ph.querySelector(".mascot").getBoundingClientRect().top),Math.round(scr.scrollTop)])'); same = y === last ? same + 1 : 0; last = y; await W(150); }
    let mx = 0, n = 0; const s1 = Date.now(); while (Date.now() - s1 < 8000) { mx = Math.max(mx, await R(inkOver)); n++; if (await R('!G.on||D.tour.guideSteps[G.i].ref!=="r:r2"')) break; await W(250) }
    const whole = await R('var s=D.tour.guideSteps[G.i];!!s&&s.ref==="r:r2"&&/where its trade arrived\\.$/.test(L(s.text))||D.guide.atLong==="whole"');
    ok(`[azu] ${dark ? 'dark' : 'light'}: at Expert's r2 step, kept whole, the mascot covers 0 px of the words (${n} samples through the step)`, mx === 0 && n > 3 && whole, [mx, n]);
  }
  await R('if(G.on)stopTour();""');

  // ---------- [none] ----------
  const SRC = path.join(__dirname, '..', 'src'), hits = [];
  const OLDRE = [/\.auds\b(?!\()|\bauds\s*:\s*\{|\.auds\.|\["auds"\]/, /saysAud/, /\btourLen\b/, /perQuick|perDeep/, /data-gdaudadd|data-gdauddel/, /introRev|introOk/, /sections\.\*?\.?shown|\bs\.shown\b|sec\.shown/];
  (function walk(d) { for (const f of fs.readdirSync(d)) { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) { walk(q); continue } if (!/\.(js|css)$/.test(f)) continue;
    let t = fs.readFileSync(q, 'utf8'); if (/core[\\/]scope\.js$/.test(q)) t = t.replace(/\/\* the migration \(the one rule[\s\S]*?\n(?=\/\/ Every combination)/, '');
    t.split('\n').forEach((l, i) => { if (OLDRE.some(re => re.test(l))) hits.push(path.relative(SRC, q) + ':' + (i + 1)) }) } })(SRC);
  ok('[none] no auds, saysAud, tourLen, perQuick, perDeep, "+ Expert / + Fun" buttons, the introduction\'s review flag or a section\'s shown left in src/ (the migration rule in core/scope.js apart)', hits.length === 0, hits);
  // merge P3.5b7c: the presets, the multiplier, the audience's level and the kinds' caps and gaps
  const LVL = [/GD_PRESETS|GD_PRESET_IDS|GD_PRESET_WHY|gdPresetWrite|gdPresetOf|gdPresetNow|gdInForce/, /GD_TALK|gdTalk\b|gdRoomNow|gdLimitNow/, /guidancePreset/, /D\.guidance\.(preset|talk|breathing|perMinute|perVisit|mix)\b|kinds\.\d+\.(cap|gap)\b|\bkindCap\b|\bkindGap\b|\bkindMix\b/], hits2 = [];
  (function walk(d) { for (const f of fs.readdirSync(d)) { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) { walk(q); continue } if (!/\.(js|css)$/.test(f)) continue;
    let t = fs.readFileSync(q, 'utf8'); if (/core[\\/]scope\.js$/.test(q)) t = t.replace(/\/\* the migration \(the one rule[\s\S]*?\n(?=\/\/ Every combination)/, '');
    t.split('\n').forEach((l, i) => { if (LVL.some(re => re.test(l))) hits2.push(path.relative(SRC, q) + ':' + (i + 1)) }) } })(SRC);
  ok('[none] no presets, Talkativeness multiplier, audience\'s Guidance level or kind\'s cap and gap left in src/ (GD_PRESETS, GD_TALK, gdPresetWrite, guidancePreset, D.guidance.breathing / perMinute / perVisit / mix, kindCap; the migration rule apart)', hits2.length === 0, hits2);
  await R(BASE);
  const live = await R('var g=D.guidance;JSON.stringify([["preset","talk","breathing","perMinute","perVisit","mix"].filter(function(k){return k in g}),g.kinds.filter(function(k){return"cap" in k||"gap" in k}).map(function(k){return k.id}),Object.keys(D.app.audiences).filter(function(a){return"guidancePreset" in D.app.audiences[a]}),typeof GD_PRESETS,typeof GD_TALK])').then(JSON.parse);
  // merge P6.3 (call 75 d, edit in place): 1.1's Audience is one foldout per audience (aud:expert, aud:fun), its rows inside
  await R('ui.tab="app";ui.op["ap:prof"]=true;ui.op["s8look"]=true;ui.op["aud:expert"]=true;ui.op["aud:fun"]=true;renderEditor();""'); await W(400);
  const audRows = await R('var f=ed.querySelector(\'[data-fo="s8look"]\');JSON.stringify(f?[].map.call(f.querySelectorAll(\'[data-fo^="aud:"] .row > label\'),function(l){return l.childNodes[0].textContent}):null)').then(JSON.parse);
  ok('[none] ...nor in the page (D.guidance, its kinds, the audiences); App › 1.1 Profiles › Audience\'s rows: ' + JSON.stringify(audRows) + ', no Guidance level', JSON.stringify(live) === '[[],[],[],"undefined","undefined"]' && audRows && audRows.indexOf('Guidance level') < 0 && audRows.indexOf('The mascot') >= 0, [live, audRows]);

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
