// test14o (Playwright + the installed Edge, about 5 min): node tests/test14o.js -> PASS/FAIL per check. Round Time 80 % (calls 178, 184,
// 193; study _4.8 A2-A5, L1, W4, C1-C4, J3, J4, S1): the zoom into 1755, the day, the visitor's hour, time in the card and a tour step
// that moves time, in the page, through the developer's controls (the console's scenes, world/time-day-scenes.js), and call 193's step 0.
// [scene]  tm_zoom (the band's ⌕, 09:40: the breadcrumb, the clock, the city held still and the beds silent; 1755 back; Watch the morning
//          told hour by hour), tm_day (the dial: dawn's mist; night's floor, its painted part, the lanterns; under 3 light changes a
//          second; today the lanterns wait), tm_now (the Lab clock at dusk: the offer, Show me; 1 November's offer), tm_card (the chip, the
//          Timeline lit on 1758, the life line; the control back at 1758; See it moves the wall; × home), tm_step (the Torreão's step at
//          the 1580s, the next home, the tour stopped home) and rt_butterfly (call 193 b: the tour held by a card asks the Butterfly) pass;
// [pills]  call 193: with the wall tour playing, Explore shows no wall pointer pill over its list;
// [forms]  Fun: no Watch the morning and no clock, the dial's Fun words; Reduce Motion: the day is a cut; text L: the life line a list;
//          PT: the breadcrumb in Portuguese;
// [editor] 3.1 › Time › The day (Its look, Offer it at the real hour), Library › 5.2 › Looks by kind › Time of day looks, 3.3.8's Go to a time, Before
//          and After's Two stops, 4.3 › Quick Facts › Its life line, 3.2 › a section's sound When: each row with its ▸ demo and its ? help;
//          Its look set to As painted on Night draws no night.
// MUTATE=1 (or a list: zoom, day, now, card, step, butterfly, pills, forms, editor): no clock; Night without its floor; no offer; no chip;
//   no Go to a time; a held route never asks; the pointers drawn over Explore; Reduce Motion ignored by the day; no Its look row. Each
//   turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['zoom', 'day', 'now', 'card', 'step', 'butterfly', 'pills', 'forms', 'editor'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14o")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;clearInterval(ST.iv);setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");""';
  await R(base); await W(500);
  if (MUT.includes('zoom')) await R('tcClock=function(){return""};""');
  if (MUT.includes('day')) await R('D.effects.looks.filter(function(l){return l.id==="tod_night"})[0].o.floor=null;""'); // the look's one home since 80 → 100 % (q9): the library
  if (MUT.includes('now')) await R('realHourOffer=function(){return null};dateOfferOf=function(){return null};""');
  if (MUT.includes('card')) await R('tcdChipHtml=function(){return""};""');
  if (MUT.includes('step')) await R('stepTimeOf=function(){return""};""');
  if (MUT.includes('butterfly')) await R('rsPlaying=(function(f){return function(o){return ui.route||G.story&&G.story.route||o&&(o.why==="explore"||o.cont)?f(o):null}})(rsPlaying);""');
  if (MUT.includes('pills')) await R('mainPaint=(function(f){return function(){f();if(ui.view!=="main"&&LAB.wall==="lisbon"){var d=document.createElement("div");d.className="mainc mainc--ptr";d.innerHTML=pointersHtml();ph.appendChild(d)}}})(mainPaint);""');
  if (MUT.includes('forms')) await R('dayGlidePlan=(function(f){return function(a,b,o){return f(a,b,Object.assign({},o,{reduce:false}))}})(dayGlidePlan);""');
  if (MUT.includes('editor')) await R('tdStopRows=function(){return""};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 200000))]);

  // ---------- [scene] ----------
  for (const id of ['tm_zoom', 'tm_day', 'tm_now', 'tm_card', 'tm_step', 'rt_butterfly']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await R(base); await W(400) }

  // ---------- [pills] call 193: the wall tour playing, Explore over the wall shows no pointer pill ----------
  const pills = await J('(function(){rssSetup();rtStart("wall_tour",{why:"t14o"});return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},8000).then(function(){goScreen("explore",{stop:"closed"});renderPhone(false);return gsWait(700)}).then(function(){var n=[].filter.call(ph.querySelectorAll(".mn-ptr"),function(e){return e.getClientRects().length>0}).length,v=ui.view;rssEnd([true,""]);goScreen("main",{stop:"closed"});renderPhone(false);return{n:n,view:v}})})()');
  ok('[pills] call 193: with the wall tour playing, Explore shows no wall pointer pill over its list', pills && pills.view === 'explore' && pills.n === 0, pills);

  // ---------- [forms] Fun, Reduce Motion, text L, PT ----------
  await R(base);
  const fun = await J('(function(){tdsSetup();P.profile.audience="fun";emit("profileChanged","audience");tcShow({host:"menu"});tcHlOpen("hl_quake");return twUntil(function(){return!!timeState().zoom},5000).then(function(){var o={watch:!!ph.querySelector(\'[data-tc="zwatch"]\'),clock:!!ph.querySelector(".tc__zoom .tc__clock")};setZoom(null,0,"visitor");tdGlide(3,"visitor");return twUntil(function(){return!G.dayGlide},5000).then(function(){o.word=(ph.querySelector(".tc-day__word")||{}).textContent;P.profile.audience="expert";emit("profileChanged","audience");tdsEnd([true,""]);return o})})})()');
  const rm = await J('(function(){tdsSetup();twMotion("reduced");tcShow({host:"menu"});tdsDial(3);var o={glide:!!G.dayGlide,at:timeStop("day",timeState().day)};twMotion("");tdsEnd([true,""]);return o})()');
  const tl = await J('(function(){tdsSetup();P.profile.text="l";emit("profileChanged","text");tapOpen("twin_tower_church");return gsWait(300).then(function(){gsTap(\'.tapc [data-tapact="card"]\');return gsWait(900)}).then(function(){var e=ph.querySelector(".tm-life"),o={list:!!(e&&e.classList.contains("tm-life--list"))};P.profile.text="m";emit("profileChanged","text");goScreen("main",{stop:"closed"});renderPhone(false);tdsEnd([true,""]);return o})})()');
  const pt = await J('(function(){tdsSetup();setProfile("lang","pt");tcShow({host:"menu"});tcHlOpen("hl_quake");return twUntil(function(){return!!timeState().zoom},5000).then(function(){setZoom("hl_quake",1,"visitor");return gsWait(300)}).then(function(){var t=(ph.querySelector(".tc__crumb")||{}).textContent;setProfile("lang","en");tdsEnd([true,""]);return t})})()');
  ok('[forms] Fun: no Watch the morning and no clock, the dial\'s Fun words at night; Reduce Motion: the day is a cut; text L: the life line a list; PT: the breadcrumb in Portuguese',
    fun && !fun.watch && !fun.clock && /Put the city to bed/.test(fun.word || '') && rm && rm.glide === false && rm.at === 3 && tl && tl.list && /1755\s*›\s*1 de novembro/.test(pt || ''), { fun, rm, tl, pt });

  // ---------- [editor] the rows in place, each its ▸ demo and its ? help ----------
  await R(base);
  const ed = await J('(function(){var out={},look=function(sel,lab){var rs=[].filter.call(ed.querySelectorAll(sel+" .row"),function(r){var l=r.querySelector("label");return l&&l.textContent.indexOf(lab)===0});if(!rs.length)return null;var r=rs[0],k=rowKey(r);return{key:k,demo:!!(k&&rowDemoOf(k)),help:!!r.querySelector(".help")}};' +
    'ui.tab="places";ui.level=9;ui.op["wall:time"]=true;ui.op["tm:day"]=true;ui.op["tms:day:night"]=true;renderAll(false);out.look=look(\'[data-fo="tms:day:night"]\',"Its look");out.offer=look(\'[data-fo="tm:day"]\',"Offer it at the real hour");' +
    'var u0=undoCan().undo,s=ed.querySelector(\'[data-fo="tms:day:night"] [data-sel$=".look"]\');if(s){s.value="";s.dispatchEvent(new Event("change",{bubbles:true}))}out.none=stopOf("day","night").look;out.drawn=(function(){setTime("day",3,"editor");worldDraw(performance.now()/1000);var d=TD.drawn;setTime("day",1,"home");return d?(d.kb>0?d.b:"")+(d.ka>0?d.a:""):""})();stopOf("day","night").look="tod_night";renderAll(false);' +
    'ui.tab="library";ui.op["lk:looks"]=true;ui.op["lk:k:time-of-day"]=true;ui.op["lk:l:tod_night"]=true;renderAll(false);out.strength=look(\'[data-fo="lk:l:tod_night"]\',"Strength");out.glows=look(\'[data-fo="lk:l:tod_night"]\',"The windows");' +
    'ui.tab="places";ui.op={};ui.op["pl:media"]=true;ui.op["pl:cmp"]=true;renderAll(false);var bi=D.poi.card.findIndex(function(b){return b.kind==="before_after"}),src=D.poi.card[bi].c.source;D.poi.card[bi].c.source="stops";renderAll(false);out.stops=look(\'[data-fo="pl:cmp"]\',"Then stop");out.cmp=compareCfg(D.poi.card[bi].c,"painting");D.poi.card[bi].c.source=src;renderAll(false);' +
    'out.life=koptRows("quick_facts").indexOf("Its life line")>=0&&!!rowDemoOf("D.card.blockDefs.quick_facts.o.life");' +
    'out.step=!!rowDemoOf("D.tour.tours.painting.time.r:r4")&&(function(){try{return pipe("gstep.first","",{ref:"r:r4",act:"show",text:{en:""}},0).indexOf("Go to a time")>=0}catch(e){return false}})();' +
    'out.sound=!!rowDemoOf("D.wall.zones.0.sound.at");return out})()');
  ok('[editor] 3.1 › The day: Its look and Offer it at the real hour, each ▸ and ?; Its look set to As painted leaves the night as painted',
    ed && ed.look && ed.look.demo && ed.look.help && ed.offer && ed.offer.demo && ed.offer.help && ed.none === '' && !ed.drawn, ed);
  ok('[editor] 5.2 › Looks by kind › Time of day looks (Strength, the windows\' glows), Before and After\'s Two stops (Then stop; its labels from the stops), Quick Facts\' Its life line, 3.3.8\'s Go to a time, a section sound\'s When: each its ▸ demo and its ? help',
    ed && ed.strength && ed.strength.demo && ed.strength.help && ed.glows && ed.glows.demo && ed.stops && ed.stops.demo && ed.stops.help && ed.cmp && ed.cmp.source === 'tiles' && /As painted/.test(JSON.stringify(ed.cmp.blabel)) && /Today/.test(JSON.stringify(ed.cmp.alabel)) && ed.life && ed.step && ed.sound, ed);
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
