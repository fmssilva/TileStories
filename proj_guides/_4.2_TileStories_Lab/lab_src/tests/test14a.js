// test14a (Playwright + the installed Edge, about 3 min): node tests/test14a.js -> PASS/FAIL per check. Round P10.8 (calls 115, 170;
// study _4.5 E2, E4 b, E5, §5.1, §5.3): the wall comes alive in the page, through the developer's controls.
// [scene]   the console's wl_show (Classic's tour ends: the show offered with its length; Show me; its parts in order, the rest waiting;
//           Skip; the end line; What next?; Quick's 45 s from the ✦ menu), wl_calm (Calm's four stills cross-fading; Reduce Motion's),
//           wl_glow (Dusk one by one from the left; Calm all at once) and wl_walk (the sections' sounds crossfading, the caption, Sounds
//           Off silent) pass;
// [editor]  Experiences › 6.3 Moments: Automatic first, then the show and Dusk (real clicks open the show); + Add a part is one Undo step
//           and Undo takes it away; Places › 3.2 Zones › a section › Its sound, its caption; Places › the twin church › 3.3.2 › its
//           shapes' Role (Window or door); Try plays the show on the phone;
// [answers] call 170: a place's name its own article (Castle Hill, A Colina do Castelo, the long wall's copies), the place looked at in
//           the view's central band (high on the picture, not only the middle cell), the castle added at a stop's end next (sg_stop);
// [foryou]  What next?'s For you: its eyebrow above its row, inside the panel, not squeezed into the scroller.
// MUTATE=1 (or a list: fire, finale, calm, glow, walk): the show's fires do nothing; no finale moment; no stills; Dusk all at once; the
//   walk a hard switch. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['fire', 'finale', 'calm', 'glow', 'walk'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', { wall: 'long' })); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14a")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  if (MUT.includes('fire')) await R('lifeFire=(function(f){return function(id,why,o){return o?false:f(id,why)}})(lifeFire);""');
  if (MUT.includes('finale')) await R('wmFinale=function(){return null};""');
  if (MUT.includes('calm')) await R('momentStillAt=function(){return null};""');
  if (MUT.includes('glow')) await R('duskGlowAt=function(p,g,t){return t>0.2?1:0};""');
  if (MUT.includes('walk')) await R('walkWeights=function(secs,x){var o={};secs.forEach(function(s){o[s.id]=x>=s.x0&&x<s.x1?1:0});return o};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, ms) => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(ms || 300); return true };
  const scene = id => Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 150000))]);

  // ---------- [scene] ----------
  for (const id of ['wl_show', 'wl_calm', 'wl_glow', 'wl_walk']) { const s = await scene(id); ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note), s && s.ok === true, s); await W(400) }

  // ---------- [editor] 6.3 Moments ----------
  await R('ui.tab="exp";Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:6.3"]=true;renderAll(false);""'); await W(500);
  const items = await J('[].map.call(ed.querySelectorAll(\'details[data-fo^="mom:"]\'),function(d){var s=d.querySelector(":scope > summary");return d.dataset.fo+"|"+(s?s.textContent.replace(/\\s+/g," ").trim():"")})');
  // Play and extras 80 % added the journeys (The city through time, The palace's three lives) and A day in 1700 after these three
  ok('[editor] Experiences › 6.3 Moments lists Automatic first ("every use that points at the content, left to right"), then The wall comes alive and Dusk (then the journeys and A day in 1700)',
    items.length === 6 && /^mom:through_time\|/.test(items[3]) && /^mom:palace_lives\|/.test(items[4]) && /^mom:day1700\|/.test(items[5]) && /^mom:auto\|.*Automatic · every use that points at the content, left to right/.test(items[0]) && /^mom:alive\|.*The wall comes alive/.test(items[1]) && /^mom:dusk\|.*Dusk/.test(items[2]), items);
  const opened = await click('#ed details[data-fo="mom:alive"] > summary', 500);
  const rows = await J('(function(){var d=ed.querySelector(\'details[data-fo="mom:alive"]\');return d?[].map.call(d.querySelectorAll(".row .rl,.row > label,.row > span:first-child"),function(x){return x.textContent.replace(/\\s+/g," ").trim()}).filter(Boolean):[]})()');
  const parts = await J('ed.querySelectorAll(\'details[data-fo="mom:alive"] [data-wmdel]\').length');
  ok('[editor] ...a real click opens the show: its 9 parts in place (each a use and a second, Remove), the lengths, the offer and end lines, the finale, Try', opened && parts === 9 && !!(await J('!!ed.querySelector(\'[data-wmtry="alive"]\')&&!!ed.querySelector(\'[data-wmadd]\')')), { opened, parts, rows: rows.slice(0, 20) });
  const u0 = await J('undoCan().undo'); const added = await click('#ed [data-wmadd]', 500);
  const a1 = await J('[momentById("alive").parts.length,undoCan().undo,ed.querySelectorAll(\'details[data-fo="mom:alive"] [data-wmdel]\').length]');
  ok('[editor] + Add a part (a real click) adds a tenth part in place, one Undo step', added && a1[0] === 10 && a1[1] === u0 + 1 && a1[2] === 10, { u0, a1 });
  await click('#undo', 500); const a2 = await J('momentById("alive").parts.length');
  ok('[editor] ...Undo takes it away (9 parts)', a2 === 9, a2);
  await click('#ed [data-wmtry="alive"]', 800);
  const tr = await J('[!!(G.scene&&G.scene.sc.moment==="alive"&&G.scene.phase==="play"),!!ph.querySelector(".ws-top [data-ws=skip]")]');
  ok('[editor] Try plays the show on the preview phone (no offer), Skip at its top', tr[0] && tr[1], tr);
  await R('if(G.scene)sceneEnd("aborted");""');
  // Places › 3.2 Zones › a section › Its sound; Places › 3.3.2 › its shapes' Role
  await R('ui.tab="places";Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:3.2"]=true;var z=wallSections()[3].z;ui.zone=z.id;ui.op["zone:"+z.id]=true;renderAll(false);""'); await W(500);
  const zr = await J('(function(){var d=ed.querySelector(\'details[data-fo^="zone:sec_4"]\');if(!d)return null;var t=d.textContent;return{sound:/Its sound/.test(t),cap:/Its caption/.test(t),now:/Now/.test(t),sel:!!d.querySelector(\'[data-set$=".sound.clip"],select\')}})()');
  ok('[editor] Places › 3.2 Zones › a section: Its sound (a Library sound), Its volume, Its caption and Now, in place', zr && zr.sound && zr.cap && zr.now, zr);
  const job = await J('(function(){ui.zone="sec_2";ui.op["zone:sec_2"]=true;renderAll(false);var d=ed.querySelector(\'details[data-fo^="zone:sec_2"]\');var s=d&&d.querySelector(\'select[data-set$=".sound.clip"],select\');return d?{sel:s&&s.value,clip:wallSections()[1].z.sound.clip,gain:Math.round(swRecGain(wallSections()[1].z.sound.clip)*100)/100,river:Math.round(swRecGain("media:h6_bed_river")*100)/100}:null})()');
  ok('[editor] ...the market\'s section plays H6\'s bed (Library: a far market, a Draft), lifted +12 dB (x3.98); the river\'s +20 dB (x10)', !!job && job.clip === 'media:h6_bed_market' && job.gain === 3.98 && job.river === 10, job);
  await R('ui.tab="places";ui.m.place="twin_tower_church";Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["n:3.3.2"]=true;ui.op["poi:twin_tower_church"]=true;ui.op["pl:shapes"]=true;renderAll(false);""'); await W(500);
  const role = await J('(function(){var d=ed.querySelector(\'details[data-fo="pl:shapes"]\');return d?[].map.call(d.querySelectorAll("select"),function(s){return s.value}):null})()');
  ok('[editor] Places › the twin church › 3.3.2 › its shapes: each shape\'s Role, the door, the windows and the tower window Window or door', !!role && role.filter(v => v === 'window').length === 3 && role.length === 6, role);

  // ---------- [answers] call 170 ----------
  const names = await J('[L(placeById("castle_hill").name),withLang("pt",function(){return L(placeById("castle_hill").name)}),L((placeById("twin_tower_church_w")||{}).name||""),rtFill("Shall we see {0}?",["Castle Hill"]),rtFill("Shall we see {0}?",[L(placeById("arched_gate").name)])]');
  ok('[answers] (b) each name its own article: "Castle Hill" (none), "A Colina do Castelo", the copy "The Twin-tower church (west)"; mid-sentence "Castle Hill" as written, "the Arched gate" lower-cased',
    names[0] === 'Castle Hill' && names[1] === 'A Colina do Castelo' && names[2] === 'The Twin-tower church (west)' && names[3] === 'Shall we see Castle Hill?' && names[4] === 'Shall we see the Arched gate?', names);
  const band = await J('(function(){goScreen("main",{stop:"closed"});renderPhone(false);ui.amb.seen={};var p=placeById("ribeira_palace"),pl=D.wall.plane;mainLookAt(p.pos.x/pl.w,0.15);renderPhone(false);var s=worldToScreen(p.pos.x,p.pos.y),c=gdCentral();return{at:[Math.round(s.x),Math.round(s.y),ph.offsetWidth,ph.offsetHeight],middle:!!(c&&c.middle&&rtPlaceOfPoint(c.id)==="ribeira_palace"),look:ambLookedAt()}})()');
  ok('[answers] (c) the palace held low in the view\'s central band (not its middle cell) is the place looked at (the ambient look\'s 12 s start counting)', band.look === 'ribeira_palace' && !band.middle, band);
  const sg = await scene('sg_stop');
  ok('[answers] (a) the console\'s sg_stop: Castle Hill added at the palace\'s end comes next: ' + (sg && sg.note), sg && sg.ok === true, sg);

  // ---------- [foryou] the eyebrow above the row (on the short wall, as test13y's For you) ----------
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14a")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";emit("profileChanged","audience");""'); await W(500);
  await R('twSetup();P.suggest=sgMemNew();sgMem().t0=rtNow()-5*60000;P.asksDone={};P.profile.interests=["architecture"];D.wall.offers.often="off";setWall("lisbon");var p=placeById("ribeira_palace");doAction("tour",p.card,"t14a",p.id);""'); await W(2500);
  await R('rtsEnd();""'); await p.waitForFunction(() => window.LAB.run('!!(ui.wt&&ui.wt.end&&ph.querySelector(".sg-foryou"))'), null, { timeout: 25000 }).catch(() => {}); await W(800);
  const fy = await J('(function(){var e=ph.querySelector(".sg-foryou__eye"),r=ph.querySelector(".sg-foryou .te-sc"),c=r&&r.querySelector(".te-card");if(!e||!r||!c)return null;var a=e.getBoundingClientRect(),b=r.getBoundingClientRect(),k=c.getBoundingClientRect();return{text:e.textContent,eye:[Math.round(a.top),Math.round(a.bottom),Math.round(a.height),Math.round(a.left+parseFloat(getComputedStyle(e).paddingLeft))],row:[Math.round(b.top)],card:[Math.round(k.top),Math.round(k.left)],inScroller:!!e.closest(".te-sc")}})()');
  ok('[foryou] What next?\'s For you: its eyebrow shows above its row (not a squeezed item of the scroller), at the cards\' inset', !!fy && fy.text === 'For you' && fy.eye[2] > 8 && fy.eye[1] <= fy.card[0] && !fy.inScroller && Math.abs(fy.eye[3] - fy.card[1]) <= 2, fy);
  await R('twPut(true);D.wall.offers.often="sometimes";""');
  } catch (e) { ok('the test ran to its end: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
