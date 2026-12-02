// test15g (Playwright + the installed Edge, about 3 min): node tests/test15g.js -> PASS/FAIL per check. Round The developer's notes
// (calls 225, 226; _4.11 §8): the small adds and the end's three, through the visitor's and the Editor's controls.
// [numbers]  2.3 › Numbers on the places On (a real click): each name on the wall starts with its number, the same as Today's city's
//            pins and list;
// [rank]     a search filter on: its places' markers one size up (1.3), the others one size down (0.8); 2.4 › Markers by the visit's
//            topic Off: no ranking;
// [state]    (decision pass, call 229 (1)) Today's city open: each pin carries the wall marker's
//            condition badge (Marker Config › 2.4 › Condition: the step's symbol, its colour role as the wall's canvas reads it), each
//            list row leads with it, the legend is drawn from the scale (its order, each step's word and count); 1.3.7 has no pins switch;
// [street]   Go see it gains See it in Street View; a real click opens Google's Street View at the place's spot today (recorded);
// [river]    the console's adds_river (Fun opens the water, Expert never); Reduce Motion: the water open, its picture still;
// [caption]  a real click on a caption's spot through the camera lights its place (focus) and draws the line; 3.1 › Caption anchors
//            lists the two stand-ins;
// [story]    the console's end_story; then by real clicks: the ship placed, a finger stroke, Done: the postcard carries them;
// [clip]     What next?'s keepsakes row offers A short clip; Record counts ten seconds, the preview with its frame, Share;
// [challenge] the console's end_challenge; the welcome's doors show the challenge with its progress; 6.2 › The month's challenge's
//            Today's code is the desk screen's.
// MUTATE=1 (or a list: numbers, rank, state, river, caption, story, challenge): no number; no ranking; pins without the badge; the water never
// opens; a caption never lights; a sticker never placed; a code that changes. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['numbers', 'rank', 'state', 'river', 'caption', 'story', 'challenge'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required', '--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = (aud) => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15g")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="' + (aud || 'expert') + '";P.profile.motion="phone";P.profile.text="m";emit("profileChanged","audience");if(G.scene)sceneEnd("aborted");camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);';
  if (MUT.includes('numbers')) await R('extPoint("world.labelName").length=0;""');
  if (MUT.includes('rank')) await R('extPoint("world.placeRank").length=0;""');
  if (MUT.includes('state')) await R('csBadge=function(){return""};""');
  if (MUT.includes('river')) await R('urBelow=function(){return false};""');
  if (MUT.includes('caption')) await R('caLight=function(){return false};""');
  if (MUT.includes('story')) await R('psAdd=function(){};""');
  if (MUT.includes('challenge')) await R('challengeCode=(function(f){var n=0;return function(c,d){return f(c,d+(n++))}})(challengeCode);""');
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 120000))]);
  const edRow = async (node, sel) => { await R('edGoNode("' + node + '");renderEditor();var f=ed.querySelector(\'' + sel + '\');if(f)f.scrollIntoView({block:"center"});""'); await W(600); return p.$(sel); };

  // ---------- [numbers] ----------
  await R(base() + '""'); await p.click('.utab[data-tab="global"]'); await W(500);
  const nb = await edRow('2.3', '[data-set="@D.wall.labelNumbers"][data-v="on"]'); if (nb) await nb.click(); await W(400);
  await R('mainLookAt(0.55,0.6);worldKick();""'); await W(2000);
  const nums = await J('(function(){var L0=(WORLD.placed||[]).filter(function(l){return!l.hidden}).map(function(l){return l.text});return{labels:L0,want:D.wall.pois.map(function(p){return fmtNum(placeNumber(p))+" · "+L(p.name)}),city:(function(){cityOpen();var c=[].map.call(ph.querySelectorAll("[data-cspin]"),function(x){return x.getAttribute("aria-label")}).filter(Boolean);cityBack();return c})()}})()');
  const okNum = nums.labels.length > 2 && nums.labels.every(t => /^\d+ · /.test(t)) && nums.labels.every(t => nums.want.some(w => t.indexOf(w) === 0)) && nums.city.every(a => nums.want.some(w => a.indexOf(w.split(' · ')[0] + '. ' + w.split(' · ')[1]) === 0));
  ok('[numbers] 2.3 › Numbers On (a real click): every name on the wall starts with its number, the same as Today\'s city\'s pins', !!nb && okNum, nums);
  await R('D.wall.labelNumbers="off";""');

  // ---------- [rank] ----------
  await R(base() + 'ui.findFilter={cats:["category_2"],ints:[],fates:[],today:[],eras:[],sec:""};worldKick();""'); await W(800);
  const rk = await J('D.wall.pois.map(function(p){return[findCatOk(p),firstAnswer("world.placeRank",p)||1]})');
  await R('D.wall.topicRank="off";""'); const rk0 = await J('D.wall.pois.map(function(p){return firstAnswer("world.placeRank",p)||1})'); await R('D.wall.topicRank="on";ui.findFilter={cats:[],ints:[],fates:[],today:[],eras:[],sec:""};worldKick();""');
  ok('[rank] a filter on: its places one size up (1.3), the rest one size down (0.8); Off: none', rk.some(x => x[0]) && rk.every(x => x[1] === (x[0] ? 1.3 : 0.8)) && rk0.every(v => v === 1), { rk, rk0 });

  // ---------- [state] ----------
  await R(base() + '""');
  const sw = await edRow('1.3.7', '[data-set="@D.app.main.minimap.pins"]');
  await R(base() + 'cityOpen();""'); await W(1200);
  const sa = await J('(function(){var pins=[].map.call(ph.querySelectorAll(".cs-pin[data-cspin]"),function(b){var g=b.querySelector(".cs-badge");return{id:b.dataset.cspin,cond:b.dataset.cond||"",badge:g?g.dataset.badge:"",bg:g?getComputedStyle(g).backgroundColor:""}}),rows={};[].forEach.call(ph.querySelectorAll(".cs-list .ts-row[data-cspin]"),function(r){var t=r.querySelector(".ts-row__tile");rows[r.dataset.cspin]=t?getComputedStyle(t).backgroundColor:""});var leg=[].map.call(ph.querySelectorAll(".cs-legend__i"),function(i){return[i.dataset.cond,i.textContent]});return{view:ui.view,pins:pins,rows:rows,leg:leg,want:pins.map(function(x){var cs=conditionStep(placeById(x.id).status);return cs?{cond:cs.row.key,badge:cs.row.badge,bg:themeVar(cs.colour),word:L(cs.row.name)}:null}),scale:D.wall.conditions.map(function(c){return c.key})}})()');
  const legOk = sa.leg.length > 1 && sa.leg.every((x, i) => i === 0 || sa.scale.indexOf(x[0]) > sa.scale.indexOf(sa.leg[i - 1][0])) && sa.leg.reduce((n, x) => n + (+(/ · (\d+)$/.exec(x[1]) || [0, 0])[1]), 0) === sa.want.filter(Boolean).length;
  ok('[state] Today\'s city: each pin and list row carries the wall marker\'s condition badge in its colour, the legend from the scale; no pins switch on 2.6', !sw && sa.view === 'city' && sa.pins.length > 2 && sa.want.some(Boolean) &&
    sa.pins.every((x, i) => !sa.want[i] ? !x.badge : x.cond === sa.want[i].cond && x.badge === sa.want[i].badge && x.bg === sa.want[i].bg && sa.rows[x.id] === sa.want[i].bg) && legOk, { sw: !!sw, sa });
  await R('cityBack();""');

  // ---------- [street] ----------
  await R(base() + 'ui.gw.dry=true;gwGoOpen("ribeira_palace","t15g");""'); await W(500);
  await p.click('[data-gwopen="streetview"]'); await W(300);
  const sv = await J('({url:ui.gw.url,at:placeTodaySpot(placeById("ribeira_palace"))})'); await R('gwGoClose();ui.gw.dry=false;""');
  ok('[street] Go see it › See it in Street View (a real click): Google\'s Street View at the place\'s spot today', /^https:\/\/www\.google\.com\/maps\/@\?api=1&map_action=pano&viewpoint=38\.\d+,-9\.\d+$/.test(sv.url) && sv.url.indexOf(String(Math.round(sv.at.lat * 1e5) / 1e5)) > 0, sv);

  // ---------- [river] ----------
  await R(base('fun') + '""');
  const rv = await scene('adds_river'); ok('[river] adds_river: Fun pointing down past the river line opens the water; Expert never', rv && rv.ok, rv);
  await R(base('fun') + 'P.profile.motion="reduced";emit("profileChanged","motion");urDemo();""'); await W(2500);
  const rm = await J('({k:ui.ur.k,loop:motionOf("ambient loop")})'); await R('P.profile.motion="phone";emit("profileChanged","motion");camTurn(0,0,0);""');
  ok('[river] Reduce Motion: the water open, its picture still (the ambient loop off)', rm.k >= 1 && rm.loop !== 'play', rm);

  // ---------- [caption] ----------
  // the phone in view first: an Editor row's scrollIntoView before may have left the page scrolled past it (the click is a page point)
  await R(base() + 'window.scrollTo(0,0);ph.scrollIntoView({block:"center"});var c=D.wall.captions[0];mainLookAt(c.at.x/D.wall.plane.w,c.at.y/D.wall.plane.h);worldKick();""'); await W(1500);
  const cs = await J('(function(){var c=D.wall.captions[0],s=worldToScreen(c.at.x,c.at.y),r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth;return{x:r.left+s.x*k,y:r.top+s.y*k}})()');
  await p.mouse.click(cs.x, cs.y); await W(500);
  const lit = await J('({lit:ui.ca.lit,focus:WORLD.focus,tap:!!(ui.tap&&ui.tap.id)})');
  await p.click('.utab[data-tab="places"]'); await W(400);
  await R('edGoNode("3.1");ui.op["wall:captions"]=true;renderEditor();""'); await W(500);
  const cl = await J('[].map.call(ed.querySelectorAll(\'[data-fo^="ca:"] > summary\'),function(s){return s.textContent})');
  ok('[caption] a real click on caption 1 lights the Ribeira Palace with its line; 3.1 lists the two stand-ins', lit.lit === 'cap_1' && lit.focus === 'ribeira_palace' && cl.length === 2 && cl.every(t => /a stand-in/.test(t)), { lit, cl });

  // ---------- [story] ----------
  await R(base() + '""');
  const so = await scene('end_story'); ok('[story] end_story: a sticker, a stroke, Undo, Done', so && so.ok, so);
  await R(base() + 'capOpen("postcard","t15g");""'); for (let i = 0; i < 30; i++) { if (await J('!!(ui.cap.pics.postcard&&!ui.cap.busy&&ph.querySelector(\'[data-ps="open"]\'))')) break; await W(600); }
  await p.click('[data-ps="open"]'); await W(500);
  let cv = await (await p.$('[data-pscv]')).boundingBox(); await p.mouse.click(cv.x + cv.width * 0.3, cv.y + cv.height * 0.3); await W(300);
  await p.click('[data-pstool="brush"]'); await W(300); cv = await (await p.$('[data-pscv]')).boundingBox();
  await p.mouse.move(cv.x + cv.width * 0.2, cv.y + cv.height * 0.6); await p.mouse.down(); for (let i = 1; i <= 8; i++) await p.mouse.move(cv.x + cv.width * (0.2 + i * 0.06), cv.y + cv.height * 0.6); await p.mouse.up(); await W(300);
  const items = await J('ui.ps?ui.ps.items.map(function(x){return x.kind+":"+(x.id||x.brush)+(x.pts?":"+x.pts.length:"")}):[]');
  await p.click('[data-ps="done"]'); await W(500);
  const st = await J('({story:ui.cap.pics.postcard&&ui.cap.pics.postcard.story,open:ui.cap.open,kept:!!ui.cap.kept.photo})'); await R('capClose();""');
  ok('[story] by real clicks: the ship placed, a finger stroke (pen), Done: the postcard carries both, kept', items.length === 2 && items[0] === 'sticker:ship' && /^stroke:pen:\d+/.test(items[1]) && +items[1].split(':')[2] > 5 && st.story === 2 && st.open === 'postcard' && st.kept, { items, st });

  // ---------- [clip] ----------
  await R(base() + '""');
  const chip = await J('capRowHtml().indexOf(\'data-clip="open"\')>=0');
  await R('window.__share=navigator.share;navigator.share=function(o){window.__handed=o;return Promise.resolve()};clipOpen();""'); await W(300);
  await p.click('[data-clip="rec"]'); await W(1500); const rec = await J('({step:ui.clip.step,left:ui.clip.left})');
  await W(10000); const pv = await J('({step:ui.clip.step,frame:ui.clip.frame.length,img:!!ph.querySelector(".clip-prev img")})');
  await p.click('[data-clip="share"]'); await W(400); const sh = await J('ui.clip&&ui.clip.shared'); await R('clipClose();navigator.share=window.__share;""');
  ok('[clip] the keepsakes row of What next? offers A short clip; Record counts down from 10 s, then the preview with its frame; Share', chip && rec.step === 'rec' && rec.left <= 9 && pv.step === 'preview' && pv.frame > 5000 && pv.img && !!sh, { chip, rec, pv, sh });

  // ---------- [challenge] ----------
  await R(base() + '""');
  const ch = await scene('end_challenge'); ok('[challenge] end_challenge: the album\'s line, five details, the desk with today\'s code', ch && ch.ok, ch);
  await R(base() + 'P.found=["zone:zf_cross"];D.app.welcome.on=true;wlBegin();""');
  let wl = null; for (let i = 0; i < 20; i++) { wl = await J('(ph.querySelector(".wl-doors [data-chline]")||{}).textContent||""'); if (wl) break; await W(600); }
  await R('if(typeof wlEnd==="function")wlEnd();D.app.welcome.on=false;P.found=[];""');
  const code = await J('[challengeCode(D.wall.challenge,chToday()),(function(){ui.tab="exp";edGoNode("6.2");ui.op["exp:challenge"]=true;renderEditor();var r=[].filter.call(ed.querySelectorAll(\'[data-fo="exp:challenge"] .row\'),function(x){return/Today.s code/.test(x.textContent)})[0];return r?r.textContent:""})()]');
  ok('[challenge] the welcome\'s doors show the challenge (1 of 5); 6.2\'s Today\'s code is the desk screen\'s', /1 of 5/.test(wl) && code[1].indexOf(code[0]) >= 0, { wl, code });
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.message || e).split('\n')[0]); }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
