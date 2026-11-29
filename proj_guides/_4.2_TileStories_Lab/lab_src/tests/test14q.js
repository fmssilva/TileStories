// test14q (Playwright + the installed Edge, about 5 min): node tests/test14q.js -> PASS/FAIL per check. Round 80 % Stories (calls 178, 196;
// study _4.9 P4, P6, P7, P8, F5, F8, F10): stories everywhere and the story formats, in the page, through the developer's controls.
// [scene]   the console's st_shelf (Explore › Stories by section, n of m heard; a row tells S3; Heard ✓ on the shelf and the card's Stories),
//           st_weave (A tour of the wall at Classic: the hook, S3 teased on the link and paid off at the palace, Pombal's cameo once with
//           the wig, the end's payoff and callback), st_offer (the palace held 12 s offers S1; Not now; the gate held 12 s: no offer; 4 min
//           later S2), st_myth (S2's myth or fact: Myth right and its find, Fact not quite; S3 next told, not asked), st_comic (S2's panel
//           unfolding on the wall beside its place, labelled the app's drawing; the sound beat: the wall dimmed, the cue, the sounds named;
//           the film's panel; Reduce Motion at once) and st_card (the visit card's Your stories; Off) pass;
// [forms]   PT: the shelf's words and S2's hook in Portuguese; Fun: S2's verdict with stars; text L: the shelf in one column, the panel
//           whole on the screen.
// MUTATE=1 (or a list: shelf, weave, offer, myth, comic, card): the shelf drawn empty; the thread off; no story offered; no verdict;
//   no beat media; no stories on the card. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['shelf', 'weave', 'offer', 'myth', 'comic', 'card'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14q")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('shelf')) await R('stShelfHtml=function(){return""};""');
  if (MUT.includes('weave')) await R('swvOn=function(){return false};""');
  if (MUT.includes('offer')) await R('storyOfferDue=function(){return{id:null,why:"mutated"}};""');
  if (MUT.includes('myth')) await R('stMyth=function(){};""');
  if (MUT.includes('comic')) await R('stMedia=function(){};""');
  if (MUT.includes('card')) await R('stVisitStories=function(){return[]};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 200000))]);

  // ---------- [scene] ----------
  for (const id of ['st_shelf', 'st_weave', 'st_offer', 'st_myth', 'st_comic', 'st_card']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400); await R(base); await W(300) }

  // ---------- [forms] PT, Fun, text L ----------
  const pt = await J('(function(){stsSetup("painting");setProfile("lang","pt");goScreen("explore",{stop:"closed"});renderPhone(false);var e=ph.querySelector(".xp-st");var h=storyPlan(storyOf("s2_ravens"),stCtx()).hook;return{sec:e?e.textContent.slice(0,80):"",hook:h}})()');
  await R(base); await W(300);
  const fun = await J('(function(){stsSetup("painting");goScreen("main",{stop:"closed"});P.profile.audience="fun";emit("profileChanged","audience");renderPhone(false);storyPlay("s2_ravens",{way:"wall"});return sssWalk("end").then(function(){return twUntil(function(){return G.story&&G.story.myth},20000)}).then(function(){gsTap(\'.st-cap [data-st="myth"][data-pick="myth"]\');return gsWait(400)}).then(function(){var c=ph.querySelector(".st-cap");var r={stars:!!ph.querySelector(".st-cap .st-stars"),cap:c?c.textContent.slice(0,140):""};storyEnd("t");return r})})()');
  await R(base); await W(300);
  const big = await J('(function(){stsSetup("painting");P.profile.text="l";emit("profileChanged","text");goScreen("main",{stop:"closed"});renderPhone(false);storyPlay("s2_ravens",{way:"wall"});return twUntil(function(){var s=G.story,st=s&&s.steps[s.step]||{};if(s&&st.k!=="beat")sssNext(s);return st.k==="beat"},10000).then(function(){return gsWait(1800)}).then(function(){var e=ph.querySelector(".st-panel"),q=ph.getBoundingClientRect(),r=e&&e.getBoundingClientRect(),c=ph.querySelector(".st-cap"),cr=c&&c.getBoundingClientRect();var o={panel:r?[Math.round(r.left-q.left),Math.round(r.top-q.top),Math.round(r.right-q.left),Math.round(r.bottom-q.top)]:null,W:ph.offsetWidth,cap:cr?Math.round(cr.top-q.top):null};storyEnd("t");return o})})()');
  await R(base); await W(300);
  ok('[forms] PT: the shelf\'s words (Histórias, ouvidas) and S2\'s hook in Portuguese; Fun: the right verdict with its stars; text L: the panel whole on the screen and above the caption',
    /Histórias/.test(pt.sec) && /ouvidas/.test(pt.sec) && /bandeira|brasão/.test(pt.hook) && fun.stars && /got it/.test(fun.cap) &&
    !!big.panel && big.panel[0] >= 0 && big.panel[2] <= big.W && big.panel[1] >= 0 && big.cap != null && big.panel[3] <= big.cap + 2, { pt, fun, big });
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
