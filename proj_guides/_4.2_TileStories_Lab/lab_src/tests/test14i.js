// test14i (Playwright + the installed Edge, about 3 min): node tests/test14i.js -> PASS/FAIL per check. Round B2 (calls 178, 184; study
// _4.10 M1-M3, §5): the time's sweep, rings and highlight, the wall in the world and today's city, in the page, through the developer's controls.
// [scene]   the console's tm_sweep (a tap on 1147, then today: the places go and come one by one in the order of time), tm_rings (the rings at
//           every date; the 3D palace and the region's pictures follow the time), tm_highlight (the earthquake's band opens its zoom ruler
//           under the years; its stops the scene's stills; Back to the years), geo_points (a control point dragged on the wall: the fit line
//           and the worst change, one Undo step), geo_streets (✦ › Today's city: today by the map, the streets revealed, the credit),
//           geo_shore (the shore alone, in the painted river), geo_spots (each place's spot with its distance), geo_time (the control's offer at
//           today, its chip, ⌂ fades it) pass;
// [forms]   Fun: "Where is it now?", the stamps and the walk; Calm: the painting at 85 %, no reveal sweep; text L: the streets in view in words;
// [editor]  Places › The wall › Tracking › Georeference (the fit line, 11 points); 3.1 › Time › Highlights (the earthquake); 3.3.1 › Where it
//           stands today: Same as painted (a real click) is one Undo step, its spot "painted", Undo back; 3.3.2 › Its painted spot (its drift);
//           Library › 5.2's Map layer looks (five: round 80 % · The map adds the city in 3D and the new grid).
// MUTATE=1 (or a list: sweep, rings, highlight, points, streets, shore, spots, time): the years jump; the rings only when struck; the
//   highlight opens nothing; no handles; no streets; no shore; no spots; the layers' When never fits. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['sweep', 'rings', 'highlight', 'points', 'streets', 'shore', 'spots', 'time'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14i")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('sweep')) await R('timeSweep=function(a,f,t){return{knots:[[0,t]],dur_s:0,events:[],steps:false}};""');
  if (MUT.includes('rings')) await R('var tw0=twlPlace;twlPlace=function(p,n){var r=tw0(p,n);if(r)r.ring=r.state==="struck"||r.state==="gone";return r};""');
  if (MUT.includes('highlight')) await R('tcHlOpen=function(){};""');
  if (MUT.includes('points')) await R('geoHandlesOn=function(){return false};""');
  if (MUT.includes('streets')) await R('mlStreets=function(){};""');
  if (MUT.includes('shore')) await R('mlShore=function(){};""');
  if (MUT.includes('spots')) await R('mlSpots=function(){};""');
  if (MUT.includes('time')) await R('mlTimeFits=function(){return false};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 170000))]);

  // ---------- [scene] ----------
  for (const id of ['tm_sweep', 'tm_rings', 'tm_highlight', 'geo_points', 'geo_streets', 'geo_shore', 'geo_spots', 'geo_time']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [forms] Fun, Calm, text L ----------
  const city = async pre => { await R('ctsSetup();' + (pre || '') + 'mlClose();timeHome("home");""'); await W(300); return J('gsgOpen().then(function(ok){return gsWait(400).then(function(){return{ok:ok,title:(ph.querySelector(".ml-bar__title")||{}).textContent,bar:(ph.querySelector(".ml-bar")||{}).textContent,spots:(ML.spots||[]).map(function(s){return s.words}),dim:ML.dim,names:ML.labels.slice()}})})') };
  const end = 'gsgEnd([true,""]);P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";emit("profileChanged","audience");""';
  const fun = await city('P.profile.audience="fun";emit("profileChanged","audience");'); await R(end); await W(400);
  await R('ctsSetup();P.profile.motion="reduced";emit("profileChanged","motion");""'); const rm0 = await J('(function(){var sw=[];var iv=setInterval(function(){if(ML.env)sw.push(ML.env.sweep)},50);return gsgOpen().then(function(ok){clearInterval(iv);return{ok:ok,partial:sw.filter(function(v){return v>0&&v<1}).length,dim:ML.dim}})})()'); await R(end); await W(400);
  const big = await city('P.profile.text="l";emit("profileChanged","text");'); await R(end); await W(400);
  ok('[forms] Fun: "Where is it now?", the stamps (Still here! · Gone, but…) and the walk in minutes, no honesty line; Reduce Motion: a fade, no sweep; text L: the streets in view in words',
    fun.ok && fun.title === 'Where is it now?' && fun.spots.some(w => /Still here!/.test(w[0])) && fun.spots.some(w => /^Gone, but/.test(w[0])) && fun.spots.every(w => /minute walk/.test(w[1]) || /^\d+\.\d km [a-z-]+$/.test(w[1])) /* call 220: a spot past the painting reads its distance from the edge */ && !/drawn to about/.test(fun.bar) && fun.names.length <= 3 &&
    rm0.ok && rm0.partial === 0 && big.ok && /Streets in view: /.test(big.bar) && big.names.length <= 3, { fun, rm0, big: { bar: big.bar, names: big.names } });

  // ---------- [editor] ----------
  await R('goScreen("main",{stop:"closed",reset:true});ui.tab="places";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["wall:geo"]=true;ui.op["geo:points"]=true;ui.op["wall:time"]=true;ui.op["tm:years"]=true;ui.op["tmh:years"]=true;renderAll(false);""'); await W(800);
  const g = await J('(function(){var f=ed.querySelector(\'[data-fo="wall:geo"]\'),h=ed.querySelector(\'[data-fo="tmh:years"]\');return{geo:!!f,fit:f?/Median \\d+ m · 90 % under \\d+ m · worst: /.test(f.textContent):false,pts:f?f.querySelectorAll(\'details[data-fo^="gp:"]\').length:0,immersal:f?/Immersal map/.test(f.textContent)&&/derived when the Immersal map is geo-aligned/.test(f.textContent):false,hl:h?/The earthquake/.test(h.textContent):false,tracking:/Tracking/.test(ed.textContent)}})()');
  ok('[editor] Places › The wall › Tracking › Georeference: the Immersal map\'s line, the fit line, 11 control points; 3.1 › Time › Highlights: the earthquake', g.geo && g.fit && g.pts === 11 && g.immersal && g.hl && g.tracking, g);
  await R('ui.tab="places";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["poi:ribeira_palace"]=true;ui.op["n:3.3.1"]=true;ui.op["pl:cats"]=true;ui.op["n:3.3.2"]=true;ui.op["pl:geo"]=true;renderAll(false);""'); await W(800);
  const t0 = await J('({from:placeById("ribeira_palace").today.from,u:undoCan().undo,painted:(ed.querySelector(\'[data-fo="pl:geo"]\')||{}).textContent||""})');
  const sap = p.locator('#ed [data-geotoday$="|painted"]').first(); let clicked = false; if (await sap.count()) { await sap.scrollIntoViewIfNeeded(); await sap.click(); await W(500); clicked = true }
  const t1 = await J('({from:placeById("ribeira_palace").today.from,u:undoCan().undo,at:placeById("ribeira_palace").today.at})');
  await p.locator('#undo').click(); await W(400); const t2 = await J('placeById("ribeira_palace").today.from');
  ok('[editor] 3.3.1 › Where it stands today: Same as painted (a real click) is one Undo step, its spot "painted", Undo puts the square back; 3.3.2 › its painted spot and drift',
    clicked && t0.from === 'wikidata:Q999002' && t1.from === 'painted' && t1.u === t0.u + 1 && !!t1.at && t2 === 'wikidata:Q999002' /* call 220: the palace's today from Wikidata */ && /painted \d+ m [a-z-]+ of where it stands today/.test(t0.painted), { t0, t1, t2, clicked });
  await R('ui.tab="library";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});renderAll(false);""'); await W(600);
  const lk = await J('(function(){var t=ed.textContent;return{kind:/Map layer looks/.test(t),looks:effectLooks("map layer").map(function(l){return l.name})}})()');
  ok('[editor] Library › 5.2: the Map layer looks (Today\'s streets, Today\'s shore, Where it stands today; round 80 % · The map: the city in 3D and the new grid; 80 → 100 % · The map, part 3: an old plan, draped)', lk.kind && lk.looks.join() === "Today's streets,Today's shore,Where it stands today,An old plan, draped (Drape),Today's city in 3D (Massing),The new grid (an act's part)", lk);
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
