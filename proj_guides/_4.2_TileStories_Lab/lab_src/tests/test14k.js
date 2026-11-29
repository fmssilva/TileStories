// test14k (Playwright + the installed Edge, about 4 min): node tests/test14k.js -> PASS/FAIL per check. Round B3 (calls 178, 187; study
// _4.9 §5.2-5.6): the beat's two hosts and its two stories, in the page, through the developer's controls.
// [scene]   the console's st_wall (the card's Tell it on the wall: each beat lights its target in order, the aim on it; Look up's two
//           chips; Back ends it, the wall home), st_film (the card's ▶ Watch: the reel's segments, a tap forward, the frame moving, Look
//           up with the aim), st_pombal (6.4's Try: S1's acts by reference set the wall's time, People say once, the cameo's label),
//           st_square (S4: the find's hint, aim and hold, the end offer's Added by the app, Look up) and st_editor (6.4 Stories: a beat's
//           Length changes Plays in as one Undo step; the card's Story block rows) pass;
// [forms]   Fun: S1's Fun lines (its first beat) and the end its tell it back; Reduce Motion: the reel cuts (no glide between two beats);
//           Calm: the reel waits for a tap (no moving on by itself); text L: the caption pages hold at most 140 characters; PT: the
//           caption in Portuguese;
// [ways]    the ✦ menu's A story here plays the story of the place in view; the finale's Tell me the story (Expert) shows after the
//           quake's acts in the time control and plays S1; the kind label's tap opens How we know (its sources).
// MUTATE=1 (or a list: wall, film, pombal, square, editor, forms, ways): the beats light nothing; the reel never frames; the When never
//   set; the find never held; the passive line fixed; the reel's cut ignored; the menu's row gone. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['wall', 'film', 'pombal', 'square', 'editor', 'forms', 'ways'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14k")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;clearInterval(ST.iv);setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('wall')) await R('stLight=function(s){s.lit=null};""');
  if (MUT.includes('film')) await R('stFrame=function(){};""');
  if (MUT.includes('pombal')) await R('stWhen=function(){};""');
  if (MUT.includes('square')) await R('stFindTick=function(){};""');
  if (MUT.includes('editor')) await R('steLens=function(){return"fixed"};""');
  if (MUT.includes('forms')) await R('storyPlan=(function(f){return function(a,c){var P=f(a,c);P.cut=false;P.auto=true;return P}})(storyPlan);""');
  if (MUT.includes('ways')) await R('storyHere=function(){return null};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 170000))]);

  // ---------- [scene] ----------
  for (const id of ['st_wall', 'st_film', 'st_pombal', 'st_square', 'st_editor']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [forms] Fun, Reduce Motion, Calm, text L, PT (S1 like a film, from 6.4's story) ----------
  const reel = async (pre, n) => { await R('stsSetup("painting");goScreen("main",{stop:"closed"});' + pre + 'storyPlay("s1_pombal",{way:"film"});""'); await W(400);
    return J('(function(){var out=[],k=0;return new Promise(function(res){(function go(){var s=G.story;if(!s||k++>' + (n || 4) + '){res(out);return}var st=s.steps[s.step]||{},c=ph.querySelector(".st-reel__cap");out.push({k:st.k,i:st.i,cap:c?c.textContent:"",glide:s.glide?s.glide.d:-1,auto:s.plan.auto,cut:s.plan.cut,pages:(s.capPages||[]).map(function(x){return x.length})});var f=ph.querySelector(".st-reel__frame");if(f)gsTouch(f);setTimeout(go,500)})()})})()') };
  const put = 'if(G.story)storyEnd("t");twMotion("");P.profile.audience="expert";P.profile.length="classic";P.profile.text="m";setProfile("lang","en");emit("profileChanged","audience");""';
  const fun = await reel('P.profile.audience="fun";emit("profileChanged","audience");', 3); const funEnd = await J('storyPlan(storyOf("s1_pombal"),stCtx()).end.kind'); await R(put); await W(300);
  const rm = await reel('twMotion("reduced");', 3); await R(put); await W(300);
  const calm = await J('(function(){twMotion("calm");storyPlay("s1_pombal",{way:"film"});var s=G.story;return{auto:s.plan.auto,zoom:s.plan.zoom_max,form:s.plan.form}})()'); await R(put); await W(300);
  const big = await reel('P.profile.text="l";P.profile.length="deep";emit("profileChanged","text");', 6); await R(put); await W(300);
  const pt = await reel('setProfile("lang","pt");', 2); await R(put); await W(300);
  const b1 = fun.filter(x => x.k === 'beat')[0] || {}, rb = rm.filter(x => x.k === 'beat');
  ok('[forms] Fun: its first beat in Fun\'s words and the end its tell it back; Reduce Motion: the reel cuts (no glide); Calm: no moving on by itself, zoom <= 1.5x; text L: caption pages <= 140 characters; PT: the caption in Portuguese',
    /tumbling down/.test(b1.cap) && funEnd === 'tellback' && rb.length > 0 && rb.every(x => x.cut === true && x.glide <= 0) && calm.auto === false && calm.zoom <= 1.5 && calm.form === 'calm' &&
    big.every(x => x.pages.every(n => n <= 140)) && big.some(x => x.pages.length > 1) && pt.some(x => /novembro|Primeiro/.test(x.cap)), { b1, funEnd, rm: rb, calm, big: big.map(x => x.pages), pt: pt.map(x => x.cap.slice(0, 60)) });

  // ---------- [ways] the ✦ menu, the finale, How we know ----------
  await R('stsSetup("painting");goScreen("main",{stop:"closed"});renderPhone(false);wchFilmPut({cx:390,cy:330,span:300});camPaint();camLayer();""'); await W(500);
  const menu = await J('(function(){gbMenu(true);return gsWait(400).then(function(){var r=ph.querySelector(\'[data-gbgo="story"]\');if(!r)return{row:false};var t=r.textContent;gsTouch(r);return twUntil(function(){return!!G.story},3000).then(function(){var s=G.story;return{row:true,text:t,id:s&&s.id,by:s&&s.by}})})})()');
  await R(put); await W(300);
  const how = await J('(function(){storyPlay("s1_pombal",{way:"wall"});return gsWait(500).then(function(){var k=ph.querySelector(".st-cap [data-storyhow]");if(!k)return{label:false};var w=k.textContent;gsTouch(k);return gsWait(400).then(function(){var h=ph.querySelector(".st-how");return{label:w,how:h?h.textContent:""}})})})()');
  await R(put); await W(300);
  const fin = await J('(function(){ctsSetup();var sc=D.wall.scenes[0];var s={sc:sc,log:[],phase:"slider",plan:{acts:[],len_s:0},said:{}};G.scene=s;tcShow({host:"journey",scene:s,stops:actStops(sc)});return gsWait(500).then(function(){var c=ph.querySelector("[data-stfinale]");if(!c)return{chip:false};var t=c.textContent;gsTouch(c);return twUntil(function(){return G.story&&G.story.id==="s1_pombal"},3000).then(function(){return{chip:true,text:t,id:G.story&&G.story.id,by:G.story&&G.story.by,scene:!!G.scene}})})})()');
  await R(put + ';G.scene=null;if(ui.tc)tcHide();""'); await W(300);
  ok('[ways] the ✦ menu\'s A story here plays the story of the place in view; the finale\'s Tell me the story (Expert, after the acts) plays S1; the kind label\'s tap opens How we know with its sources',
    menu.row && /A story here/.test(menu.text) && !!menu.id && menu.by === 'the ✦ menu' && fin.chip && /Tell me the story/.test(fin.text) && fin.id === 's1_pombal' && fin.by === 'the finale' && !fin.scene &&
    /History/.test(how.label) && /How we know/.test(how.how) && /Kendrick/.test(how.how) && /as he might have said/.test(how.how), { menu, fin, how });
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
