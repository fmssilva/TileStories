// test13p (about 60 s): node tests/test13p.js -> PASS/FAIL per check. Round P10.7t (calls 143, 145, 147; study _4.6.1 V2-V4, V9, §6.2, §6.9;
// _4.7 §6.6): the visit's time in the Lab, by real clicks where the developer clicks.
// [scene]    the console's vt_rank passes (a step's dropdown in two clicks, a level's Priority, Quick at the start and the card's More);
// [dropdown] Places › the POI › Card: a block's chip on its collapsed row (a real click) opens the table of 1-10 in Quick, Normal and Deep
//            (the heart on 1) without opening the row; a digit on the keyboard picks (7: Deep); Escape closes; a pick is one Undo step;
//            Never (a real click) leaves the block out of every visit, its chip "Never";
// [times]    the place's passive times (its Guide script head: shortest · Quick · Normal · Deep, its level, its interests) move when a
//            step's importance changes (g8 from 5 to 2: Quick grows); 6.1's row says the route's three real times and its notches;
// [priority] Marker Config › 2.2: each level's Priority row and its passive Used for line; the POI's header chip "1 · Hub";
// [depth]    the Depth's places: with no level prepared beyond (App › 1.1's Prepared beyond · levels at 0, a real drag), Quick leaves the
//            Details off the wall and out of the search; back at +1 they return;
// [card]     the palace's card at Quick holds its Quick blocks and More about this place (5); a real tap opens them in place; Normal
//            shows every block of 1-6 with no More;
// [words]    the start's Depth: each level's real minutes (the wall tour's, 5 / 6 / 8), "Normal" for Classic everywhere a visitor reads
//            it (EN and PT), the scope bar's dimension "Depth", Azu's three lines registered for the voice (Fun and Expert, EN and PT).
// MUTATE=1 (or a list: open, times, prepared, more, normal): the chip opens nothing; the passive times never move; the prepared level
// ignored (every place shown); More never opens; Normal back to Classic. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['open', 'times', 'prepared', 'more', 'normal'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13p")}P.guide.mute=true;P.introSeen=true;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("length","classic","settings");goScreen("main",{stop:"closed"});renderAll(true);""');
  if (MUT.includes('open')) await R('kImp=(function(f){return function(it,ref,o){var k=ui.impOpen;ui.impOpen=null;var h=f(it,ref,o);ui.impOpen=k;return h}})(kImp);""');
  if (MUT.includes('times')) await R('vtPlaceHead=(function(f){var h0=null;return function(){if(h0==null)h0=f();return h0}})(vtPlaceHead);""');
  if (MUT.includes('prepared')) await R('depthPlaceOk=function(){return true};""');
  if (MUT.includes('more')) await R('cardItemShown=function(it,ctx){return scopeShown(it,ctx)};""');
  if (MUT.includes('normal')) await R('D.words.tx.length_classic={en:"Classic",pt:"Clássica"};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const box = sel => J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"center"});var r=e.getBoundingClientRect();return{cx:r.left+r.width/2,cy:r.top+r.height/2}})()`);
  const click = async sel => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(250); return true };
  const steps = () => R('undoPast.length');

  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="vt_rank"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 60000))]);
  ok('[scene] the console\'s vt_rank passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  await R('if(G.gd&&G.gd.pages)gdPagesEnd("t13p");P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();setProfile("length","classic","settings");pointOpen("painting");ui.tab="places";ui.level=1;ui.op=Object.assign(ui.op||{},{m3:true,m0:true,mcard:true,"poi:painting":true,"cb:b_gal":false,"gs:g8":false});ui.impOpen=null;renderAll(true);""'); await W(400);

  // ---------- [dropdown] ----------
  const u0 = await steps(), clicked = await click('[data-impopen="b:b_gal|imp"]');
  const t1 = await J('(function(){var t=ed.querySelector(\'[data-kimp="b:b_gal|imp"] .kimp__tbl\'),fo=ed.querySelector(\'[data-fo="cb:b_gal"]\');return t?{cells:t.querySelectorAll(".kimp__c").length,groups:[].map.call(t.querySelectorAll(".kimp__gn"),function(e){return e.textContent}).join(),heart:!!t.querySelector(\'[data-tag="b:b_gal|imp|1"] .kimp__heart\'),open:!!(fo&&fo.open)}:null})()');
  ok('[dropdown] a real click on a block\'s chip (the gallery, on its collapsed row) opens the table of 1-10 in Quick, Normal and Deep, the heart on 1, the row staying closed',
    clicked && t1 && t1.cells === 10 && t1.groups === 'Quick,Normal,Deep' && t1.heart && !t1.open, t1);
  await p.keyboard.press('7'); await W(300);
  const t2 = await J('[(tagItem("b:b_gal").tags||{}).imp,!!ed.querySelector(".kimp__tbl"),(ed.querySelector(\'[data-impopen="b:b_gal|imp"]\')||{}).textContent]'), u1 = await steps();
  ok('[dropdown] the digit 7 picks 7 (the chip "7 · Deep"), the table closes, one Undo step', t2[0] === 7 && !t2[1] && /^7 · Deep/.test(t2[2]) && u1 === u0 + 1, [t2, u0, u1]);
  await click('[data-impopen="b:b_gal|imp"]'); await p.keyboard.press('Escape'); await W(250);
  const esc = await J('[!!ed.querySelector(".kimp__tbl"),(tagItem("b:b_gal").tags||{}).imp]');
  await click('[data-impopen="b:b_gal|imp"]'); await click('.kimp__never');
  const nv = await J('[(tagItem("b:b_gal").tags||{}).len,(ed.querySelector(\'[data-impopen="b:b_gal|imp"]\')||{}).textContent,scopeShown(tagItem("b:b_gal"),{length:"deep",audience:"expert"})]');
  ok('[dropdown] Escape closes the table and keeps 7; Never (a real click) leaves the gallery out of every visit, its chip "Never"', !esc[0] && esc[1] === 7 && nv[0] === 'none' && nv[1] === 'Never' && nv[2] === false, [esc, nv]);
  await R('var it=tagItem("b:b_gal");delete it.tags.len;it.tags.imp=4;renderAll(true);""');

  // ---------- [times] ----------
  const h0 = await R('(ed.querySelector(".vt-head")||{}).textContent||""');
  await click('[data-impopen="g:g8|imp"]'); await click('[data-tag="g:g8|imp|2"]');
  const h1 = await R('(ed.querySelector(".vt-head")||{}).textContent||""'), q = s => (s.match(/Quick (\d+ min(?: \d+)?|\d+ s)/) || [])[1];
  ok('[times] the place\'s passive times: shortest · Quick · Normal · Deep, its level "1 · Hub", its interests; g8 from 5 to 2 (two real clicks) and Quick grows',
    /This place tells: shortest 12 s · Quick 1 min 44 · Normal 2 min 27 · Deep 3 min/.test(h0) && /1 · Hub/.test(h0) && /Interests: /.test(h0) && q(h1) && q(h1) !== q(h0), [h0, h1]);
  await R('byId(D.tour.guideSteps,"g8").tags.imp=5;ui.tab="exp";ui.op=Object.assign(ui.op||{},{"route:wall_tour":true});renderAll(true);""'); await W(300);
  // the Deep end read from the plan itself (a re-render of the voice sets moves it by a tenth: the study's fixed numbers are test13o's)
  const dp = await R('(rtPlan(D.wall.routes[0],{level:"classic"}).levels.deep/60).toFixed(1)');
  const r61 = await R('[].map.call(ed.querySelectorAll(\'[data-fo="route:wall_tour"] .row\'),function(r){return r.textContent}).filter(function(t){return/^Plays at|^The notches|^Checks/.test(t)}).join(" || ")');
  ok('[times] 6.1: the route\'s three real times (Quick about 5 min · Normal 6 · Deep 8), its notches (31 steps from 2.0 min to the plan Deep, Quick at 10, Normal at 20, Deep at 30) and its checks',
    /Quick about 5 min · Normal 6 · Deep 8/.test(r61) && /31 steps, 2\.0 to \d\.\d min · Quick at 10, Normal at 20, Deep at 30/.test(r61) && r61.indexOf(' to ' + dp + ' min') > 0 && /^.*Checks/.test(r61), r61);

  // ---------- [priority] ----------
  await R('ui.tab="global";ui.op=Object.assign(ui.op||{},{"lv:looks":true,"lv:level_2":true});renderAll(true);""'); await W(300);
  const pr = await R('(function(){var f=ed.querySelector(\'[data-fo="lv:level_2"]\');return f?[].map.call(f.querySelectorAll(".row"),function(r){return r.textContent}).filter(function(t){return/^Priority|^Used for/.test(t)}).join(" || "):""})()');
  await R('ui.tab="places";renderAll(true);""'); const chip = await R('[].map.call(ed.querySelectorAll(".tagchip"),function(e){return e.textContent}).join(",")');
  ok('[priority] Marker Config › 2.2 Landmark: its Priority row and "Used for: … the telling\'s order when time is short …"; the POIs\' header chips "1 · Hub"', /^Priority/.test(pr) && /Used for.*the telling's order when time is short/.test(pr) && /1 · Hub/.test(chip), [pr, chip.slice(0, 200)]);

  // ---------- [depth] ----------
  await R('setProfile("length","quick","settings");ui.tab="app";ui.op=Object.assign(ui.op||{},{"ap:time":true});renderAll(true);""'); await W(300);
  const on0 = await J('mainPlaces().map(function(x){return x.id})'), found0 = await J('findEntriesNow().map(function(e){return e.id})');
  const sl = await R('!!ed.querySelector(\'input[type="range"][data-num="@D.app.depth.extraLevels"]\')');
  if (sl) await R('var el=ed.querySelector(\'input[type="range"][data-num="@D.app.depth.extraLevels"]\');el.value="0";el.dispatchEvent(new Event("input",{bubbles:true}));el.dispatchEvent(new Event("change",{bubbles:true}));""'); await W(300);
  const on1 = await J('[D.app.depth.extraLevels,mainPlaces().map(function(x){return x.id}),findEntriesNow().filter(function(e){return e.kind==="place"}).map(function(e){return e.id})]');
  await R('D.app.depth.extraLevels=1;renderAll(true);""'); const on2 = await J('mainPlaces().map(function(x){return x.id})');
  ok('[depth] Quick with no level prepared beyond (1.1\'s slider at 0): the Details (the gate, the convent, the arcaded house) leave the wall and the search; at +1 they return',
    !!sl && on1[0] === 0 && on0.indexOf('arched_gate') >= 0 && on1[1].indexOf('arched_gate') < 0 && on1[2].indexOf('arched_gate') < 0 && on1[1].indexOf('ribeira_palace') >= 0 && on2.indexOf('arched_gate') >= 0, [on0, on1, on2]);

  // ---------- [card] ----------
  const shown = () => J('[].filter.call(scr.querySelectorAll(\'[data-ref^="b:"]\'),function(e){return!e.classList.contains("tagout")}).map(function(e){return e.dataset.ref.slice(2)})');
  await R('ui.cardMore={};pointOpen("painting");goScreen("main",{stop:"full"});renderAll(true);""'); await W(400);
  const cq = await shown(), mq = await R('(ph.querySelector("[data-cardmore]")||{}).textContent||""');
  const tapped = await click('[data-cardmore]'); const cm = await shown();
  await R('ui.cardMore={};setProfile("length","classic","settings");renderAll(true);""'); await W(300); const cn = await shown(), mn = await R('!!ph.querySelector("[data-cardmore]")');
  ok('[card] the palace\'s card at Quick holds its Quick blocks (no gallery, no story) and "More about this place (5)"; a real tap opens the five in place; Normal shows them with no More',
    cq.indexOf('b_gal') < 0 && cq.indexOf('b_fun') >= 0 && /More about this place \(5\)/.test(mq) && tapped && cm.length === cq.length + 5 && cm.indexOf('b_gal') >= 0 && !mn && cn.length === cm.length, [cq, mq, cm, cn, mn]);

  // ---------- [words] ----------
  const w = await J('[vtLevelMins(),scopeOptName("length","classic"),wordIn(D.words.tx.length_classic,"en"),wordIn(D.words.tx.length_classic,"pt"),SCOPE_TAB_NAME.length,LENGTH_NAMES.classic,voiceLines().filter(function(l){return/^Choose · the Depth · /.test(l.where||l.name||"")}).length]');
  ok('[words] the levels\' real minutes 5 / 6 / 8; "Normal" for Classic (EN and PT, the scope bar\'s option and the Editor\'s name); the dimension "Depth"; Azu\'s 3 Depth lines x Fun and Expert x EN and PT registered',
    w[0].quick === 5 && w[0].classic === 6 && w[0].deep === 8 && w[1] === 'Normal' && w[2] === 'Normal' && w[3] === 'Normal' && w[4] === 'Depth' && w[5] === 'Normal' && w[6] === 12, w);
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL (crash) ' + String(e.message).slice(0,300)) } finally { await b.close() }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
