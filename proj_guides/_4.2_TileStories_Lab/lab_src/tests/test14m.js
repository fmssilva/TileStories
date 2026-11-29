// test14m (Playwright + the installed Edge, about 5 min): node tests/test14m.js -> PASS/FAIL per check. Round P10.11 (study _4.9 §5.9 S5,
// F6, F9; _4.5 T3, T4, T7; _4.5.1 §4.1, §4.3; call 190 a): more routes, in the page, through the developer's controls (the console's scenes,
// world/story-route-scenes.js).
// [scene] rt_story (Explore › Tours › A ship comes in: four stops at Classic, each link walks the guide along the ledge to its stop, lit;
//         the captain's hat on the guide's head, off at the link), rt_choice (the market's and the cargo's beats each play at once, then
//         rejoin), rt_theme (the welcome's topic route first for an architecture lover, at most 3, started with its warm intro),
//         rt_butterfly (the Butterfly, Switch, the stack, Explore's two Continue rows, Continue at the cut stop), rt_prop (Pombal's wig on
//         the guide's head, on the wall and in the reel, off after) and rt_editor (6.1's Its story; 6.4's Link changes Its stops, Undo;
//         the Choice row; 7.1's Props) pass;
// [forms] Reduce Motion: the story route's guide appears at the next stop (no walk), the prop has no flourish; PT: the Butterfly in
//         Portuguese; no camera: the story route plays like a film.
// MUTATE=1 (or a list: story, choice, theme, butterfly, prop, editor, forms): the guide never stands on the wall; a pick never plays; the
//   welcome offers no route; the Butterfly never shows; the prop never worn; the stops line fixed; Reduce Motion ignored. Each turns its
//   checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['story', 'choice', 'theme', 'butterfly', 'prop', 'editor', 'forms'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14m")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;clearInterval(ST.iv);setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('story')) await R('stGuideTick=function(s){s.walker=false};""');
  if (MUT.includes('choice')) await R('stPick=function(){};""');
  if (MUT.includes('theme')) await R('rthWelcome=function(){return[]};""');
  if (MUT.includes('butterfly')) await R('rsAsk=function(){};""');
  if (MUT.includes('prop')) await R('azPropWear=function(){return false};""');
  if (MUT.includes('editor')) await R('srStopsLine=function(){return"fixed"};""');
  if (MUT.includes('forms')) await R('motionOf=(function(f){return function(k){return k==="travel"?"play":f(k)}})(motionOf);propStill=function(){return false};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 200000))]);

  // ---------- [scene] ----------
  for (const id of ['rt_story', 'rt_choice', 'rt_theme', 'rt_butterfly', 'rt_prop', 'rt_editor']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [forms] Reduce Motion, PT, no camera ----------
  const rm = await J('(function(){rssSetup();twMotion("reduced");rtStart("ship_route",{why:"t14m"});return rssWalk("look",function(st,s){var x=rssBeat(st,s);if(x&&x.id==="l1"){var w=ph.querySelector(".azwalker.az-wall");s._w=w?{walking:!!w._walking,at:w._at&&Math.round(w._at.x)}:null}if(x&&x.id==="t2")s._still=G.azProp?G.azProp.still:null}).then(function(){var s=G.story;var o={w:s&&s._w,still:s&&s._still};twMotion("");rssEnd([true,"",o]);return o})})()');
  const ptb = await J('(function(){rssSetup();setProfile("lang","pt");rtStart("wall_tour",{why:"t14m"});return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},8000).then(function(){rtStart("ship_route",{why:"t14m"});return gsWait(400)}).then(function(){var t=(ph.querySelector(".rs-ask")||{}).textContent||"";setProfile("lang","en");rssEnd([true,""]);return t})})()');
  const film = await J('(function(){rssSetup();LAB.noCamera=true;rtStart("ship_route",{why:"t14m"});return gsWait(600).then(function(){var s=G.story,o={way:s&&s.way,reel:!!ph.querySelector(".st-reel"),route:s&&s.route};LAB.noCamera=false;rssEnd([true,""]);goScreen("main",{stop:"closed"});return o})})()');
  ok('[forms] Reduce Motion: the guide appears at the link\'s stop (never walking) and the prop has no flourish; PT: the Butterfly in Portuguese; no camera: the story route plays like a film',
    rm && rm.w && rm.w.walking === false && rm.still === true && /Mudar para «Chega um navio»/.test(ptb) && film.way === 'film' && film.reel && film.route === 'ship_route', { rm, ptb, film });
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
