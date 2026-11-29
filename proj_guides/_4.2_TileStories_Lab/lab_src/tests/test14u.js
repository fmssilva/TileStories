// test14u (Playwright + the installed Edge, about 5 min): node tests/test14u.js -> PASS/FAIL per check. Round 80 % · Play and extras (calls
// 178, 202; study _4.8 W5, G2-G6, J1, J2, V2; _4.5 E8): the loupe, journeys, A day in 1700, Guess the year, Ask through time and several
// phones in the page, through the developer's and the visitor's controls (world/play-scenes.js).
// [scene]  the console's tm_loupe (the ✦ menu's Time loupe, Find what changed, the glass dragged onto the palace: today inside, the change
//          found), tm_journey (The city through time is the acts, second for second, in the scene's frame; The palace's three lives as a
//          film), tm_dayshow (dawn to night, Quick ends at dusk, Calm and Reduce Motion their stills), tm_guess (three guesses on the
//          track: right, close, right), tm_ask (Ask moves the wall to c. 1700, then 1600) and mp_two (the second phone follows the time
//          and a show, a find ticks once per phone, the late joiner) pass;
// [stamp]  the postcard is stamped with the wall's time (1758: "Lisbon · 1758").
// MUTATE=1 (or a list: loupe, journey, day, guess, ask, two, stamp): the glass finds nothing; the journey's plan not the acts'; the day
//   held at dawn; every guess far; Ask reads no time; nothing sent between the phones; no postmark. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['loupe', 'journey', 'day', 'guess', 'ask', 'two', 'stamp'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{visibility:hidden!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14u")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.text="m";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('loupe')) await R('loupeOver=function(){return null};""');
  if (MUT.includes('journey')) await R('var jp0=journeyPlan;journeyPlan=function(m,c,f){return jp0(m,c,null)};""');
  if (MUT.includes('day')) await R('dayShowV=function(){return 0};""');
  if (MUT.includes('guess')) await R('var ys0=yearScore;yearScore=function(g,a,u){var v=ys0(g,a,u);if(v)v.verdict="far";return v};""');
  if (MUT.includes('ask')) await R('parseAskTime=function(){return null};""');
  if (MUT.includes('two')) await R('spSend=function(){};""');
  if (MUT.includes('stamp')) await R('capPostmark=function(){};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 200000))]);

  // ---------- [scene] ----------
  for (const id of ['tm_loupe', 'tm_journey', 'tm_dayshow', 'tm_guess', 'tm_ask', 'mp_two']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [stamp] the postcard keeps its time ----------
  const st = await J('(function(){setTime("years",stopIndex("years","rebuild"),"visitor");ui.cap=ui.cap||{};ui.cap.stamp="";return capPostcard().then(function(){var w=capTimeStamp(),s=ui.cap.stamp;timeHome("home");return{w:w,s:s}})})()');
  ok('[stamp] the postcard taken at 1758 carries the postmark "Lisbon · 1758"', st.w === 'Lisbon · 1758' && st.s === st.w, st);
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
