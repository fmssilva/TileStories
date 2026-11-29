// test14s (Playwright + the installed Edge, about 6 min): node tests/test14s.js -> PASS/FAIL per check. Round 80 % · The map (calls 178,
// 199; study _4.10 M5-M7, M9-M11, M13, M14, M16): from the wall to the city and today's city from the painter's eye, in the page, through
// the developer's and the visitor's controls (world/geo-way-scenes.js).
// [scene]  the console's st_more (the card's 3 stories, then More stories › to Explore's shelf), geo_here (You are here at the wall's end,
//          the strip's museum mark, the badge's arrow only once Facing verified is pressed On), geo_go (Directions → Go see it; the
//          destination-only URL; Save it for later on My list and the visit card; none in a tour step), geo_city (the search map's
//          Today's city: the map, the band, the pins, You; a pin's summary shared with the strip; Show me on the wall), geo_rise (City in
//          3D rises cell by cell with its credit; Reduce Motion's cross-fade), geo_wipe (act 3's grid, act 4's wipe to today's city),
//          geo_quiz (Where is this today? held in the ring: right) pass;
// [forms]  Fun: Today's city is the treasure map; text L: its list comes before the map.
// MUTATE=1 (or a list: more, here, arrow, go, save, city, rise, wipe, quiz): every story on the card; no You are here; the arrow whatever
//   the facing; the origin in the URL; Save does nothing; no band; the city never rises; no wipe; no Where today spots. Each turns its
//   checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['more', 'here', 'arrow', 'go', 'save', 'city', 'rise', 'wipe', 'quiz'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14s")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.text="m";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('more')) await R('storyCardPick=function(L0){return{ids:L0.map(function(x){return x.id}),more:0}};""');
  if (MUT.includes('here')) await R('gwHerePaint=function(){};""');
  if (MUT.includes('arrow')) await R('var gw0=geoWay;geoWay=function(s,a,o){var w=gw0(s,a,o);if(w)w.show=true;return w};""');
  if (MUT.includes('go')) await R('var gu0=geoMapsUrl;geoMapsUrl=function(a,t){return gu0(a,t).replace("?api=1&","?api=1&origin=My+Location&")};""');
  if (MUT.includes('save')) await R('gwSave=function(){};""');
  if (MUT.includes('city')) await R('csBand=function(){return null};""');
  if (MUT.includes('rise')) await R('mlCity3d=function(){};""');
  if (MUT.includes('wipe')) await R('riseWipe=function(){return 0};""');
  if (MUT.includes('quiz')) await R('wqTodaySpot=function(){return null};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 170000))]);

  // ---------- [scene] ----------
  for (const id of ['st_more', 'geo_here', 'geo_go', 'geo_city', 'geo_rise', 'geo_wipe', 'geo_quiz']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [forms] Fun's treasure map; text L's list first ----------
  const form = async pre => { await R(pre + 'cityOpen();""'); await W(700); const r = await J('(function(){var c=ph.querySelector(".cs"),m=ph.querySelector(".cs-map"),l=ph.querySelector(".cs-list");return{cls:c?c.className:"",img:(ph.querySelector(".cs-map img")||{}).src||"",title:(ph.querySelector(".cs-h b")||{}).textContent||"",listFirst:!!(m&&l&&(l.compareDocumentPosition(m)&Node.DOCUMENT_POSITION_FOLLOWING))}})()'); await R('cityBack();P.profile.audience="expert";P.profile.text="m";emit("profileChanged","audience");emit("profileChanged","text");""'); await W(300); return r };
  const fun = await form('P.profile.audience="fun";emit("profileChanged","audience");'), big = await form('P.profile.text="l";emit("profileChanged","text");');
  ok('[forms] Fun: Today\'s city is the treasure map (its picture and title); text L: the list of the places comes before the map',
    /cs--treasure/.test(fun.cls) && /map_city_lab_treasure\.png/.test(fun.img) && fun.title === 'The treasure map' && /cs--big/.test(big.cls) && big.listFirst, { fun, big });
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
