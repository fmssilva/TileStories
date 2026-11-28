// test13x (Playwright + the installed Edge, about 90 s): node tests/test13x.js -> PASS/FAIL per check. Round P10.7f (call 145 b, e, g;
// study _4.7 v1 §4.3, §6.4, §6.6, §6.8, §9): the facets, the graph and the medals in the page, by real clicks.
// [scene]   the console's sg_graph (the palace's Linked places: the twin church "Same architect · Filippo Terzi", to glance at; Confirm; the
//           castle's domed church hidden, struck through, its links changed; two Undos) and md_lost (the palace and the twin church stamp
//           Lost in 1755, the album's tile; the gate Survivor of 1755) pass;
// [facts]   Places › the castle › Identity: Its facts' People chip Filippo Terzi (a real click) proposes a new linked place, the twin
//           church, with its reason and Azu's line, one Undo step; Today and Built in What it is; the graph in the page is the study's
//           (the five edges with a card at 0.98, 0.97, 0.94, 0.72, 0.55: the gate's Economic Also, call 166 b);
// [why]     the palace's twin church: Edit the why (a real click) makes it your own link, the why typed (real keys) is Azu's line, one
//           Undo step each;
// [today]   Explore's filter sheet: Still standing (a real tap) keeps the castle and the domed church;
// [terms]   Languages & Terms › 8.2: the five facet kinds, each term's use (Filippo Terzi: 2 places), an era's span; + Add a style (a real
//           click) adds one, one Undo step;
// [medals]  Experiences › 6.2 › Medals: eleven in place, Lost in 1755 "earnable: 2 of 2"; How many 3 (a real pick) shows its check
//           ("more than its places"), Undo;
// [block]   a palace block whose words name Manuel I proposes him in its Facts row (a draft), a real click accepts it, one Undo step;
// [related] the Related block's places are the card's place's Linked places (the old hand-picked list migrated).
// MUTATE=1 (or a list: confirm, hide, facts, today, medal): Confirm does nothing; Hide does nothing; a fact chip is not kept; Still
//   standing reads no place; no medal is ever earned. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['confirm', 'hide', 'facts', 'today', 'medal'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13x")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  if (MUT.includes('confirm')) await R('sgAct=(function(f){return function(k,a,b2,c){if(k!=="confirm")return f(k,a,b2,c)}})(sgAct);""');
  if (MUT.includes('hide')) await R('sgAct=(function(f){return function(k,a,b2,c){if(k!=="hide")return f(k,a,b2,c)}})(sgAct);""');
  if (MUT.includes('facts')) await R('document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-plfact]");if(t)e.stopPropagation()},true);""');
  if (MUT.includes('today')) await R('facetValues=(function(f){return function(e,k){return k==="today"?[]:f(e,k)}})(facetValues);""');
  if (MUT.includes('medal')) await R('medalsEarned=function(){return[]};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, ms) => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(ms || 300); return true };
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 150000))]);
  const undo = async () => { if (await J('undoCan().undo')) await click('#undo', 400) };

  // ---------- [scene] ----------
  for (const id of ['sg_graph', 'md_lost']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(300) }

  // ---------- [facts] ----------
  const g = await J('sgGraph("expert").filter(function(e){return e.s>=0.4&&!e.soon}).map(function(e){return[e.a,e.b,Math.round(e.s*100)/100,e.why]})');
  const five = { 'arched_gate|ribeira_palace': 0.98, 'castle_hill|ribeira_palace': 0.97, 'ribeira_palace|twin_tower_church': 0.94, 'domed_church|twin_tower_church': 0.72, 'castle_hill|domed_church': 0.55 };
  const key = e => [e[0], e[1]].sort().join('|');
  ok('[facts] the page\'s graph between places with a card: the study\'s five edges and strengths (the gate keeps no Economic Also: 0.97)', g.length === 5 && g.every(e => five[key(e)] === e[2]), g);
  await R('ui.tab="places";ui.m.place="castle_hill";Object.keys(ui.op).forEach(function(k){if(/^(poi:|sg:)/.test(k))ui.op[k]=false});ui.op["poi:castle_hill"]=true;ui.op["n:3.3.1"]=true;ui.op["pl:links"]=true;renderAll(false);""'); await W(500);
  const f0 = await J('[!!ed.querySelector(\'[data-plbuilt="castle_hill"]\'),!!ed.querySelector(\'[data-set="@D.wall.pois.3.today.state"]\'),[].map.call(ed.querySelectorAll(\'[data-plfact^="castle_hill|people|"]\'),function(b){return b.dataset.plfact.split("|")[2]}),placeLinks(placeById("castle_hill"),"expert").top.map(function(e){return linkOther(e,"castle_hill")}),undoCan().undo]');
  await click('#ed [data-plfact="castle_hill|people|pe_terzi"]', 500);
  const f1 = await J('(function(){var L0=placeLinks(placeById("castle_hill"),"expert"),all=L0.top.concat(L0.more),e=all.filter(function(x){return linkOther(x,"castle_hill")==="twin_tower_church"})[0];return[all.map(function(x){return linkOther(x,"castle_hill")}),e?sgReason(e,"castle_hill"):"",e?suggestLine(e,"castle_hill","expert","en"):"",undoCan().undo,!!ed.querySelector(\'[data-fo="sg:castle_hill:twin_tower_church"]\')]})()');
  ok('[facts] the castle\'s Identity: What it is holds Today and Built; Its facts\' People chips (' + f0[2].length + ')', f0[0] && f0[1] && f0[2].indexOf('pe_terzi') >= 0, f0);
  ok('[facts] Filippo Terzi pressed on the castle (a real click): a new linked place, the twin church, "' + f1[1] + '", its line "' + f1[2] + '"; its row drawn; one Undo step',
    f0[3].indexOf('twin_tower_church') < 0 && f1[0].indexOf('twin_tower_church') >= 0 && /Filippo Terzi/.test(f1[1]) && /Twin-tower church/.test(f1[2]) && f1[4] && f1[3] === f0[4] + 1, { f0, f1 });
  await undo(); const f2 = await J('placeLinks(placeById("castle_hill"),"expert").top.concat(placeLinks(placeById("castle_hill"),"expert").more).map(function(e){return linkOther(e,"castle_hill")})');
  ok('[facts] ...Undo: the castle\'s links as before', f2.indexOf('twin_tower_church') < 0, f2);

  // ---------- [why] ----------
  // the palace's twin church row: Edit the why (a real click) makes it the author's own link; the why typed (real keys) is Azu's line
  await R('pointOpen("painting");ui.tab="places";ui.m.place=null;ui.op={"poi:painting":true,"n:3.3":true,"n:3.3.1":true,"pl:links":true,"sg:ribeira_palace:twin_tower_church":true};renderEditor();""'); await W(500);
  const y0 = await J('undoCan().undo');
  await click('#ed [data-sgdo="why|ribeira_palace|twin_tower_church"]', 500);
  const y1 = await J('[linkState(placeLinks(placeById("ribeira_palace"),"expert").top.filter(function(e){return linkOther(e,"ribeira_palace")==="twin_tower_church"})[0]||{}),!!ed.querySelector(\'[data-sgwhy^="ribeira_palace|"]\'),undoCan().undo]');
  const wf = p.locator('#ed [data-sgwhy^="ribeira_palace|"]').first(); if (await wf.count()) { await wf.click(); await p.keyboard.type('Filippo Terzi built them both.', { delay: 15 }); await p.keyboard.press('Tab'); await W(400) }
  const y2 = await J('(function(){var e=placeLinks(placeById("ribeira_palace"),"expert").top.filter(function(x){return linkOther(x,"ribeira_palace")==="twin_tower_church"})[0];return[e?suggestLine(e,"ribeira_palace","expert","en"):"",undoCan().undo]})()');
  await undo(); await undo(); const y3 = await J('linkState(placeLinks(placeById("ribeira_palace"),"expert").top[2])');
  ok('[why] Edit the why on the twin church (a real click): your own link (one Undo step), its why typed (real keys, one step) is Azu\'s line "' + y2[0] + '"; two Undos: to glance at again',
    y1[0] === 'own' && y1[1] && y1[2] === y0 + 1 && /Filippo Terzi built them both\./.test(y2[0]) && y2[1] === y0 + 2 && y3 === 'glance', { y0, y1, y2, y3 });

  // ---------- [today] ----------
  await R('cameraSet(false);findFilterReset();goScreen("explore");renderPhone(false);""'); await W(500);
  await click('#ph .xp [data-fdsheet="open"]', 500);
  const t0 = await J('(ph.querySelector(\'.fd-sheet [data-fdgroup="today"]\')||{}).textContent||""');
  await click('#ph .fd-sheet [data-fdfacet="today|today_standing"]', 300); await click('#ph .fd-sheet [data-fdsheet="show"]', 500);
  const t1 = await J('[].map.call(ph.querySelectorAll(\'.xp [data-xpsec="place"] [data-xpplace]\'),function(e){return e.dataset.xpplace}).sort()');
  ok('[today] Explore\'s filter sheet: Today · Still standing (a real tap) keeps the castle and the domed church (' + t0.replace(/\s+/g, ' ').trim() + ')', /Still standing/.test(t0) && t1.join() === 'castle_hill,domed_church', { t0, t1 });
  await R('findFilterReset();findSheetClose();cameraSet(true);goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(300);

  // ---------- [terms] ----------
  await R('ui.tab="words";ui.op={w2:true};renderEditor();""'); await W(400);
  const w0 = await J('[[].map.call(ed.querySelectorAll(\'[data-fo="w2"] .gth\'),function(h){return h.textContent.split(" ·")[0].trim()}),(ed.querySelector(\'[data-fo="fterm:pe_terzi"] > summary\')||{}).textContent||"",(ed.querySelector(\'[data-fo="fterm:er_philippine"] > summary\')||{}).textContent||"",termsOf("style").length,undoCan().undo]');
  await click('#ed [data-ftadd="style"]', 400);
  const w1 = await J('[termsOf("style").length,undoCan().undo]'); await undo(); const w2 = await J('termsOf("style").length');
  ok('[terms] 8.2: People, Styles, Eras, Functions, Motifs; Filippo Terzi used by 2 places; the Philippine era 1580–1640; + Add a style (a real click) adds one, one Undo step, Undo removes it',
    ['People', 'Styles', 'Eras', 'Functions', 'Motifs'].every(k => w0[0].indexOf(k) >= 0) && /used by 2 places/.test(w0[1]) && /1580–1640/.test(w0[2]) && w1[0] === w0[3] + 1 && w1[1] === w0[4] + 1 && w2 === w0[3], { w0, w1, w2 });

  // ---------- [medals] ----------
  await R('ui.tab="exp";ui.game="medals";ui.op={"n:6.2":true,"game:medals":true};renderEditor();""'); await W(400);
  const m0 = await J('[ed.querySelectorAll(\'details[data-fo^="md:"]\').length,(ed.querySelector(\'[data-fo="md:lost1755"] > summary\')||{}).textContent||""]');
  await R('ui.op["md:lost1755"]=true;renderEditor();""'); await W(300);
  await p.locator('#ed [data-sel="@D.wall.medals.4.count"]').first().selectOption('3'); await W(400);
  const m1 = await J('[(ed.querySelector(\'[data-fo="md:lost1755"]\')||{}).textContent||"",D.wall.medals[4].count]'); await undo(); const m2 = await J('String(D.wall.medals[4].count)');
  ok('[medals] 6.2 › Medals: eleven in place; Lost in 1755 "earnable: 2 of 2"; How many 3 (a real pick): its check names the count over its places; Undo: 2',
    m0[0] === 11 && /earnable: 2 of 2/.test(m0[1]) && /more than its places/.test(m1[0]) && String(m1[1]) === '3' && m2 === '2', { m0, m1: [m1[0].slice(0, 300), m1[1]], m2 });

  // ---------- [block] ----------
  await R('pointOpen("painting");""'); const ref = await J('(function(){var r=(D.poi.story||[]).filter(function(x){return sgFactDrafts("r:"+x.id).indexOf("pe_manuel")>=0})[0]||null,b2=(D.poi.card||[]).filter(function(x){return sgFactDrafts("b:"+x.id).indexOf("pe_manuel")>=0})[0]||null;return b2?"b:"+b2.id:r?"r:"+r.id:""})()');
  let k0 = [], k1 = [], k2 = [];
  if (ref) {
    // the block's foldout opened (a story row's: inside the Story block's), as the developer opens it
    await R('pointOpen("painting");ui.tab="places";ui.m.place=null;var o={"poi:painting":true,"n:3.3.7":true,mcard:true,m0:true,"pg:story":true};(D.poi.card||[]).forEach(function(x){if(x.kind==="story")o["cb:"+x.id]=true});o["' + (ref[0] === 'b' ? 'cb:' : 'sr:') + ref.slice(2) + '"]=true;ui.op=o;renderEditor();""'); await W(500);
    k0 = await J('[!!ed.querySelector(\'[data-sgfact="' + ref + '|pe_manuel"]\'),(ed.querySelector(\'[data-sgfact="' + ref + '|pe_manuel"]\')||{className:""}).className,undoCan().undo]');
    await click('#ed [data-sgfact="' + ref + '|pe_manuel"]', 400);
    k1 = await J('[(D.wall.facts["' + ref + '"]||[]).slice(),(ed.querySelector(\'[data-sgfact="' + ref + '|pe_manuel"]\')||{}).getAttribute?ed.querySelector(\'[data-sgfact="' + ref + '|pe_manuel"]\').getAttribute("aria-pressed"):"",undoCan().undo]');
    await undo(); k2 = await J('(D.wall.facts["' + ref + '"]||[]).slice()');
  }
  ok('[block] ' + (ref || 'no block') + ' names Manuel I: its Facts row proposes him (a draft), a real click accepts it (pressed, kept), one Undo step; Undo takes it back',
    !!ref && k0[0] && /draft/.test(k0[1]) && k1[0].indexOf('pe_manuel') >= 0 && k1[1] === 'true' && k1[2] === k0[2] + 1 && k2.indexOf('pe_manuel') < 0, { ref, k0, k1, k2 });

  // ---------- [related] ----------
  const rl = await J('[relatedPlaces("linked").map(function(p){return p.id}),placeLinkedIds(pointPlace()),kopt("related","from"),typeof KWORDS.related]');
  ok('[related] the Related block reads Linked places by default (' + rl[0].join(', ') + '): the card\'s place\'s links, the old hand-picked list gone', rl[2] === 'linked' && rl[0].join() === rl[1].slice(0, 6).join() && rl[0].length >= 2 && rl[3] === 'undefined', rl);

  ok('[errors] no page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the test stopped: ' + e.message) }
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
