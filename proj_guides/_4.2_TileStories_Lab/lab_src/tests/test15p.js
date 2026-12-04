// test15p (about 1 min, Edge over the local server): node tests/test15p.js -> PASS/FAIL per check. Round L2d: the visitor's state as
// save slices (services/slices.js) and the one Forget.
// [slices]  the table: profile, prefs, consent, packs, card, guide, guidance, stories, geo, routes, find, album; packs kept, the rest cleared;
//           P.suggest session only.
// [forget]  the console's forget scene: every key of every slice filled, New visitor pressed and confirmed in Settings: only P.packs left,
//           a new anonymous id, consent unasked, both saved-place stores empty.
// [visitor] by real taps: Settings › Help and about › New visitor asks once (Start again · Cancel); Cancel keeps everything; Start again
//           clears My list and the album, keeps the downloads, then the app starts again as a first run (Settings closed, Start).
// [editor]  the Editor's Forget (Detail Card › Test) is the same New visitor: a new id, My list empty.
// [tips]    Show me tips and questions again: the guidance slice's named partial clear (the tips' memory empty, My list kept).
// MUTATE=1: Forget skips the routes slice (My list and the saved route stay): [forget], [visitor] and [editor] fail.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')) };
  const MUT = !!process.env.MUTATE;
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15p")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();ui.fbx.consent=false;fbConsentDraw();D.app.welcome.on=false;setWall("lisbon");if(ui.tap)tapClose();closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);';
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1],r[2]]})`);
  if (MUT) { await R('sliceOf("routes").reset=function(){};""'); console.log('MUTATION: Forget skips the routes slice') }
  await R(base + '""');

  // ---------- [slices] ----------
  const sl = await J('({ids:SAVE_SLICES.map(function(s){return s.id+":"+s.forget}),session:SESSION_STATE.map(function(x){return x.key})})');
  ok('[slices] the table: twelve slices in _6.0 §3\'s order, packs kept, the rest cleared; P.suggest session only',
    sl.ids.join() === 'profile:clear,prefs:clear,consent:clear,packs:keep,study:keep,card:clear,guide:clear,guidance:clear,stories:clear,geo:clear,routes:clear,find:clear,album:clear' && sl.session.join() === 'P.suggest', sl);
  tsec('slices');

  // ---------- [forget] ----------
  const fg = await scene('forget');
  ok('[forget] the forget scene: ' + fg[1], fg[0] === true && fg[2].left.join() === 'P.packs' && fg[2].consent == null && fg[2].stored.length === 0, fg);
  tsec('forget');

  // ---------- [visitor] ----------
  await R(base + 'P.favourites=["ribeira_palace"];P.found=["castle_hill"];P.packs={full:"showcase",offered:true};var s=svStore();if(s)s.setItem("tilestories.routePlace.wall_tour","{}");goScreen("you");openOverlay("settings");renderPhone(true);""'); await W(400);
  await p.locator('.vset [data-vnew="ask"]').scrollIntoViewIfNeeded(); await p.locator('.vset [data-vnew="ask"]').click(); await W(300);
  const ask = await J('({q:(ph.querySelector(".vset .vnv-ask")||{}).textContent||"",btns:[].map.call(ph.querySelectorAll(".vset .vnv-ask [data-vnew]"),function(b){return b.textContent.trim()})})');
  await p.locator('.vset [data-vnew="no"]').click(); await W(300);
  const kept = await J('({fav:P.favourites.length,row:!!ph.querySelector(\'.vset [data-vnew="ask"]\')})');
  await p.locator('.vset [data-vnew="ask"]').click(); await W(200); await p.locator('.vset [data-vnew="yes"]').click(); await W(400);
  const after = await J('({fav:P.favourites.length,found:P.found.length,packs:P.packs.full,launch:ui.view==="start"||!!G.gd.pages,open:ui.overlays.indexOf("settings")>=0,store:(svStore()||{getItem:function(){return null}}).getItem("tilestories.routePlace.wall_tour")})');
  ok('[visitor] Settings › Help and about › New visitor (real taps): one question with Start again · Cancel; Cancel keeps My list; Start again clears My list, the album and the saved route, keeps the downloads, then the app starts again (Start)',
    /Start again as a new visitor\?/.test(ask.q) && ask.btns.join() === 'Start again,Cancel' && kept.fav === 1 && kept.row && after.fav === 0 && after.found === 0 && after.packs === 'showcase' && after.launch && !after.open && after.store === null, { ask, kept, after });
  await R('clearTimeout(startTimer);ui.startNext=null;if(G.gd.pages)gdPagesEnd("test",false);closeOverlays();goScreen("main",{stop:"closed",reset:true});renderPhone(true);""'); tsec('visitor');

  // ---------- [editor] ----------
  await R(base + 'P.favourites=["ribeira_palace"];P.fb.id="v-before";ui.tab="card";ui.level=1;ui.op={s0:true,s0card:true};renderEditor();""'); await W(300);
  await p.locator('#ed [data-forget]').first().click(); await W(300);
  const ef = await J('({fav:P.favourites.length,id:P.fb.id})');
  ok('[editor] the Editor\'s Forget (Detail Card › Test, a real click) is the same New visitor: My list empty, a new anonymous id', ef.fav === 0 && /^v-/.test(ef.id) && ef.id !== 'v-before', ef);
  tsec('editor');

  // ---------- [tips] ----------
  await R(base + 'P.favourites=["ribeira_palace"];P.gdVisitor.used={tour:1};P.asksDone={a:true};""');
  const tp = await J('(function(){var r=forgetPart("guidance","tips");return{r:r,used:Object.keys(P.gdVisitor.used).length,asks:Object.keys(P.asksDone).length,fav:P.favourites.length,bad:forgetPart("guidance","nope")}})()');
  ok('[tips] Show me tips and questions again = the guidance slice\'s named partial clear: the tips\' memory and the answered asks empty, My list kept; an unknown part does nothing',
    tp.r === true && tp.used === 0 && tp.asks === 0 && tp.fav === 1 && tp.bad === false, tp);
  tsec('tips');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the test stopped: ' + (e && e.stack || e)); }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
