// test13v (about 3 min): node tests/test13v.js -> PASS/FAIL per check. Round P10.7e (calls 141 a, 150, 159; study _4.6 S4, S8, S9, S11,
// §5.2; _4.6.1 §9; _4.7 §6.6, §9): search everywhere, on the long wall, by real clicks and keys where the visitor presses them.
// [scene]  the console's fs_game, fs_ask, fs_explore and fs_wake pass (the hunt's hint row and the detail's Show me; Ask's route chip,
//          Add to my list, Go in the planner's order, the time left's notch; Explore as home with its filter sheet and Go on the rest view;
//          a led place high on the long wall wakes in the view's central band);
// [hint]   the hunt on, "boat" typed by the keyboard: no boatman, the hint row; its click climbs one rung, nothing found;
// [detail] the hunt over, "boat" typed: the detail's row (a click) opens its card (no ♥, its Reader line), Show me (a click) glints it;
// [mic]    Main AR's microphone (a click) with no recogniser: the Lab's stand-in; "the palace" (a click) fills the field word by word and
//          the palace's row shows; 1.3.7 › Voice: Opens Ask puts back Ask's microphone, Off none;
// [ask]    Ask about the view's route chip (a click): Add N places to my list? (its 20 minutes filled with the nearest places' Normal times,
//          at most 5: round P10.7f) (a click) fills My list, Go (a click) starts Your route;
// [sheet]  no camera: Explore's Filters (a click), Lost (a click) counts and keeps the lost places, the wall's reader agrees (findCatOk);
// [pill]   Main AR's list pill: the heart in its disc, the count beside it;
// [editor] 6.1 › Your own route's Make it a route (a real click) adds a written route of My list in the planner's order; Undo takes it
//          back; 1.3.7 › Voice offers Fills the field / Opens Ask / Off;
// [lines]  the new lines registered in EN and PT, Fun and Expert: the hint row, Show me, Ask's places, added, the time left (live).
// MUTATE=1 (or a list: hint, show, mic, list, facet): the hint row climbs nothing; Show me does nothing; the stand-in's words never reach
// the field; Add to my list adds nothing; the filter lets every place through. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['hint', 'show', 'mic', 'list', 'facet'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', { wall: 'long' })); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13v")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("length","classic","settings");P.profile.audience="expert";emit("profileChanged","audience");D.wall.scaleOk=true;goScreen("main",{stop:"closed"});renderAll(true);""');
  if (MUT.includes('hint')) await R('huntHint=function(){};""');
  if (MUT.includes('show')) await R('tapDetailShow=function(){};""');
  if (MUT.includes('mic')) await R('findHeard=function(){};""');
  if (MUT.includes('list')) await R('askListAdd=function(){return false};""');
  if (MUT.includes('facet')) await R('facetFilter=function(){return true};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, ms) => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(ms || 300); return true };
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 150000))]);
  const fresh = () => R('rtEndRoute("t13v");if(G.on)stopTour();if(ui.hunt)huntEnd("t13v",true);tapDetailClose();labMicClose();findSheetClose();findFilterReset();vtSheetClose(true);mineSheetClose(true);rtLeadHide();tapClose();fsClear();G.cam={answer:"",busy:false,lit:[],hunt:null,offer:null};setOverlay("ask",false);if(LAB.noCamera)cameraSet(true);LAB.noMic=false;D.app.main.search.voice="field";P.routeTime={};P.myRoute={order:"plan",ids:[],roles:{}};P.favourites=[];ui.camZoom=1;if(P.profile.audience!=="expert"){P.profile.audience="expert";emit("profileChanged","audience")}goScreen("main",{stop:"closed"});renderAll(true);""');

  // ---------- [scene] ----------
  for (const id of ['fs_game', 'fs_ask', 'fs_explore', 'fs_wake']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await fresh(); await W(300) }

  // ---------- [hint] ----------
  await R('rfsStand("castle_hill");huntStart("t13v");""'); await W(500);
  await click('.mn-search .fd-q', 200); await p.keyboard.type('boat', { delay: 40 }); await W(500);
  const h0 = await J('[ui.find.items.map(function(i){return i.pick+":"+(i.id||"")}),ui.hunt.rung,!!ph.querySelector(".fd-pop [data-fdhint]")]');
  ok('[hint] the hunt on, "boat" typed: no boatman listed, the hint row in its place', h0[2] && !h0[0].some(x => /^detail:/.test(x)), h0);
  await click('.fd-pop [data-fdhint]', 600);
  const h1 = await J('[ui.hunt&&ui.hunt.rung,ui.hunt?Object.keys(ui.hunt.found).length:-1,ui.find.open]');
  ok('[hint] ...its click climbs the ladder one rung (' + h0[1] + ' → ' + h1[0] + '), nothing found, the search closed', h1[0] && h1[0] !== h0[1] && h1[1] === 0 && !h1[2], h1);
  await fresh();

  // ---------- [detail] ----------
  await click('.mn-search .fd-q', 200); await p.keyboard.type('boat', { delay: 40 }); await W(500);
  const dk = await J('ui.find.items.findIndex(function(i){return i.pick==="detail"})');
  if (dk >= 0) await click('.fd-pop .fd-row[data-fdk="' + dk + '"] .ts-row__text', 500);
  const d0 = await J('[ui.tapDet&&ui.tapDet.id,!!ph.querySelector(".tapdet [data-fav]"),(ph.querySelector(".tapdet")||{}).textContent||""]');
  ok('[detail] the hunt over, "boat": the detail\'s row (a click) opens its card, no ♥, its Reader line', d0[0] === 'zf_boatman' && !d0[1] && /far right/.test(d0[2]), d0);
  await click('.tapdet [data-tapdet="show"]', 900);
  const d1 = await J('[ui.tapDet&&ui.tapDet.shown,!!ph.querySelector(".gdfound")]');
  ok('[detail] ...Show me (a click) turns the wall to it and it glints', d1[0] === true && d1[1], d1);
  await fresh();

  // ---------- [mic] ----------
  await R('LAB.noMic=true;""'); await click('.mn-search [data-fdmic]', 500);
  const m0 = await J('[!!ph.querySelector(".lab-mic"),ph.querySelectorAll(".lab-mic [data-labsay]").length]');
  await click('.lab-mic [data-labsay="lab_mic_3"]', 900);
  const m1 = await J('[(ph.querySelector(".mn-search .fd-q")||{}).value,ui.find.items.filter(function(i){return i.pick==="place"}).map(function(i){return i.id}),!!ph.querySelector(".lab-mic")]');
  ok('[mic] the field\'s microphone (a click) with no recogniser opens the Lab\'s stand-in (3 phrases); "the palace" (a click) fills the field and the palace\'s row shows',
    m0[0] && m0[1] === 3 && m1[0] === 'the palace' && m1[1][0] === 'ribeira_palace' && !m1[2], { m0, m1 });
  await fresh();
  await R('D.app.main.search.voice="ask";renderAll(true);""'); await W(300); const va = await J('[!!ph.querySelector(\'.mn-search [data-main="voice"]\'),!!ph.querySelector(".mn-search [data-fdmic]")]');
  await R('D.app.main.search.voice="off";renderAll(true);""'); await W(300); const vo = await J('[!!ph.querySelector(\'.mn-search [data-main="voice"]\'),!!ph.querySelector(".mn-search [data-fdmic]")]');
  ok('[mic] 1.3.7 › Voice: Opens Ask shows Ask\'s microphone instead, Off shows none', va[0] && !va[1] && !vo[0] && !vo[1], { va, vo });
  await fresh();

  // ---------- [ask] ----------
  await R('rfsStand("castle_hill");setOverlay("ask",true);renderPhone(false);""'); await W(300);
  await click('.camask [data-cchip="route"]', 900);
  // round P10.7f (P10.7e's default, call 162): the chip's 20 minutes are filled with the nearest places' Normal times, at most 5
  const a0 = await J('[G.cam.offer?G.cam.offer.ids.slice():[],(ph.querySelector(\'.camask [data-camoffer="add"]\')||{}).textContent||"",askFill(camPlacesNear(),20,camPlaceSecs),G.cam.offer?G.cam.offer.ids.reduce(function(a,id){return a+camPlaceSecs(id)},0):0]');
  await click('.camask [data-camoffer="add"]', 600);
  const a1 = await J('[P.favourites.slice(),!!ph.querySelector(\'.camask [data-camoffer="go"]\')]');
  await click('.camask [data-camoffer="go"]', 900);
  const a2 = await J('[ui.route&&ui.route.id,ui.route?ui.route.state.order.slice():[]]');
  const nA = a0[0].length;
  ok('[ask] the route chip (a click): "' + a0[1].trim() + '" (its ' + nA + ' places fill the 20 minutes, or the 5 at most); Add (a click) fills My list; Go (a click) starts Your route over them',
    nA >= 1 && nA <= 5 && a0[0].join() === a0[2].join() && (nA === 5 || a0[3] >= 1200) && new RegExp(String(nA)).test(a0[1]) && a0[0].every(id => a1[0].includes(id)) && a1[1] && a2[0] === 'mine' && a2[1].length === nA, { a0, a1, a2 });
  await fresh();

  // ---------- [sheet] ----------
  await R('cameraSet(false);""'); await W(500);
  await click('.xp [data-fdsheet="open"]', 500);
  const s0 = await J('(ph.querySelector(\'.fd-sheet [data-fdfacet="fates|fate_lost"] .ts-chip__value\')||{}).textContent');
  await click('.fd-sheet [data-fdfacet="fates|fate_lost"]', 400); await click('.fd-sheet [data-fdsheet="show"]', 500);
  const s1 = await J('[[].map.call(ph.querySelectorAll(\'.xp [data-xpsec="place"] [data-xpplace]\'),function(e){return e.dataset.xpplace}),D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())&&placeFate(p)==="fate_lost"}).map(function(p){return p.id})]');
  await R('cameraSet(true);""'); await W(400);
  const s2 = await J('[findCatOk(placeById("ribeira_palace")),findCatOk(placeById("castle_hill")),findFilterNames()]');
  ok('[sheet] no camera: Filters (a click), Lost ' + s0 + ' (a click), Show: Explore keeps the lost places; back on the wall the markers\' reader agrees (the palace in, Castle hill out; the pill says "' + s2[2].join() + '")',
    s1[0].length && s1[0].length === s1[1].length && s1[0].every(id => s1[1].includes(id)) && +s0 === s1[1].length && s2[0] === true && s2[1] === false, { s0, s1, s2 });
  await fresh();

  // ---------- [pill] ----------
  await R('P.favourites=["domed_church","ribeira_palace","twin_tower_church"];emit("favourites.changed");renderAll(true);""'); await W(400);
  const pl = await J('(function(){var b=ph.querySelector(\'.mn-search [data-mine="open"]\'),dsc=b&&b.querySelector(".ts-ibtn__disc"),n=ph.querySelector(".mn-search .mine-pill__n");return[!!b,dsc?dsc.textContent.trim():"?",!!(dsc&&dsc.querySelector("svg,.ts-icon")),n?n.textContent:""]})()');
  ok('[pill] Main AR\'s list pill: the heart in its disc (no number there), the count 3 beside it', pl[0] && pl[1] === '' && pl[2] && pl[3] === '3', pl);

  // ---------- [editor] ----------
  await R('rfsStand("castle_hill");ui.tab="exp";ui.level=1;ui.op=Object.assign(ui.op||{},{"route:mine":true});renderAll(true);""'); await W(400);
  const e0 = await J('[D.wall.routes.length,minePlan().order.slice(),undoCan().undo]');
  await click('[data-fo="route:mine"] [data-minemake]', 600);
  const e1 = await J('(function(){var r=D.wall.routes[D.wall.routes.length-1];return[D.wall.routes.length,r.from,(r.stops||[]).map(function(s){return s.place}),undoCan().undo]})()');
  await R('undo();renderAll(true);""'); await W(300); const e2 = await J('D.wall.routes.length');
  ok('[editor] 6.1 › Your own route › Make it a route (a real click): a written route of My list in the planner\'s order (' + e0[1].join(', ') + '), one Undo step takes it back',
    e1[0] === e0[0] + 1 && e1[1] === 'stops' && e1[2].join() === e0[1].join() && e1[3] && e2 === e0[0], { e0, e1, e2 });
  await R('ui.tab="app";ui.level=1;ui.op=Object.assign(ui.op||{},{"n:1.3":true,"g:10":true,"g:10s":true});renderAll(true);""'); await W(400);
  const vr = await J('(function(){var r=[].filter.call(ed.querySelectorAll(".row"),function(x){return/^Voice/.test((x.querySelector("label")||{}).textContent||"")})[0];return r?r.textContent:""})()');
  ok('[editor] 1.3.7 › Search box › Voice offers Fills the field / Opens Ask / Off', /Fills the field/.test(vr) && /Opens Ask/.test(vr) && /Off/.test(vr), vr.slice(0, 200));
  await fresh();

  // ---------- [lines] ----------
  const ln = await J('(function(){var L=voiceLines(),k={};L.forEach(function(l){[["hint","Search · a game\'s hint row"],["show","Search · a detail\'s Show me"],["places","Ask · 3 places found"],["time","Ask · 3 places for 20 minutes"],["added","Ask · added to My list"],["left","Ask · the time left asked"]].forEach(function(x){if(l.where.indexOf(x[1])===0){var a=/\\((Fun|Expert)\\)/.exec(l.where);(k[x[0]]=k[x[0]]||[]).push(l.lang+"|"+(a?a[1]:"")+(l.how==="live"?"|live":""))}})});Object.keys(k).forEach(function(x){k[x]=k[x].sort().join()});return k})()');
  ok('[lines] the new lines registered, EN and PT, Fun and Expert: the hint row, Show me, Ask\'s places (and for 20 minutes), added, the time left (live)',
    ['hint', 'show', 'places', 'time', 'added'].every(k => ln[k] === 'en|Expert,en|Fun,pt|Expert,pt|Fun') && ln.left === 'en|Expert|live,en|Fun|live,pt|Expert|live,pt|Fun|live', ln);
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL (crash) ' + String(e.message).slice(0, 300)) } finally { await b.close() }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
