// test15d (Playwright + the installed Edge, about 3 min): node tests/test15d.js -> PASS/FAIL per check. Round 80 → 100 % · The map,
// part 2 (calls 178, 219, 220; _4.11 §8.3, §8.2's S1; study _4.10 M1, M6, M13, M16), through the visitor's controls.
// [name]   the palace's today has one true name everywhere (call 220): the card's Visit, its Today Map, Today's city's list, Go see it and
//          Ask's show_today all say the Praça do Comércio, none the Lab's old demo spot;
// [edge]   its spot lies past the painting's east end: the wall never draws it at a false spot; it holds it at the edge it lies past, an
//          arrow with "0.7 km east" (the distance from that edge's own spot in today's city);
// [offer]  no ambient offer over an answer: with Ask's answer open (show_today, offline) Lit like now's offer, due, waits; once the
//          answer is closed and the wall is free again, it comes;
// [beds]   S1's beds: at night the night watchman (the crickets' bed, its caption, the steps then the hand bell now and then), at dawn
//          the dawn birds; quieter at Calm; each record CC0 from Freesound with its author and url;
// [names]  Today's city: Expert reads street names (none under a pin or another name) and a scale bar; Fun at most three (no scale),
//          big, on the treasure map's dark form at night;
// [filter] the search's filters keep their places' pins and rows only, with a line saying how many; cleared, every one;
// [fly]    Show me on the wall flies the wall to the place (the eye passes between), Calm cuts;
// [route]  a route's line on the map over its casing, Fun's treasure trail to an X;
// [chalk]  Fun's chalk lines on the wall (the look's knob Chalk lines For Fun); Expert's glow; the knob Off: no chalk for Fun;
// [rise]   the city in 3D: Fun's cells pop and tick softly as they rise; Expert's real tap names a building's height, the sources line;
// [where]  M16: three Where today questions; Expert's miss far off is Cold with its metres off, a nearer one Warmer with fewer metres;
//          Expert's pin dragged onto today's spot answers it right; Fun has no pin to drag.
// MUTATE=1 (or a list: name, edge, offer, beds, names, filter, fly, chalk, rise, where): the old demo name; the spot at its false place; no
// answer gate; no day beds; no street names; no filter; always a cut; no chalk; no pop, tick or height; no warmer ladder.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['name', 'edge', 'offer', 'beds', 'names', 'filter', 'fly', 'chalk', 'rise', 'where'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required', '--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  const click = async sel => { const e = await p.$('#ph ' + sel); if (!e) return false; await e.scrollIntoViewIfNeeded(); await e.click(); return true };
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = (aud, mode) => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15d")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="' + (aud || 'classic') + '";P.profile.motion="phone";P.profile.text="m";P.profile.mode="' + (mode || 'light') + '";P.profile.length="classic";if(typeof window.T15D_MN==="function"){motionNow=window.T15D_MN;window.T15D_MN=null}ui.cityPick=null;emit("profileChanged","audience");if(G.story)storyEnd("t");if(G.scene)sceneEnd("aborted");if(ui.rally)rallyEnd("t");if(ui.tc)tcHide();if(ui.city&&ui.city.on)mlClose();if(typeof gaCloseAsk==="function"&&G.askOpen)gaCloseAsk();G.askOpen=false;tapClose();timeGlideStop();timeHome("home");goScreen("main",{stop:"closed"});renderPhone(false);""';
  await R('window.T15D_MN=null;window.T15D_CH=null;window.T15D_RT=false;""'); await R(base()); await W(500);
  if (MUT.includes('name')) await R('placeById("ribeira_palace").today.name.en="the Praça Dom Luís I";""');
  if (MUT.includes('edge')) await R('geoBakeEdge=function(){return null};GEO_BAKE.sig="";""');
  if (MUT.includes('offer')) await R('answerOpen=function(){return false};""');
  if (MUT.includes('beds')) await R('D.wall.daySounds=[];""');
  if (MUT.includes('names')) await R('csStreets=function(){return[]};""');
  if (MUT.includes('filter')) await R('csKept=function(){return null};""');
  if (MUT.includes('fly')) await R('motionMs=function(){return 0};""');
  if (MUT.includes('chalk')) await R('mlChalkOn=function(){return false};""');
  if (MUT.includes('rise')) await R('risePop=function(t){return t};riseTick=function(){};riseHeightAt=function(){return{none:true}};""');
  if (MUT.includes('where')) await R('wqTodayOffM=function(){return null};""');

  // ---------- [rise] ----------
  await R(base('fun') + ';ui.city.layers={streets:false,shore:false,spots:false,city3d:true};mlOpen("menu");""'); await W(5600);
  const rf2 = await J('({pop:RISE.pop,ticks:RISE.ticks,k:RISE.k})');
  await R(base('expert')); await W(1500); await R('window.T15D_ML=[];if(!window.T15D_MLO){window.T15D_MLO=mlClose;mlClose=function(){window.T15D_ML.push(ui.view+"/"+ui.stop+"/"+ui.overlays.join());window.T15D_ML.push((new Error()).stack.split(String.fromCharCode(10)).slice(2,5).join(" | "));return window.T15D_MLO.apply(this,arguments)}}ui.city.layers={streets:false,shore:false,spots:false,city3d:true};mlOpen("menu");""'); await W(7000);
  await R('mainLookAt(0.6,0.5);worldKick();""'); await W(800);
  const pt = await J('(function(){var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,best=null,bar=ph.querySelector(".ml-bar"),bb=bar?bar.offsetTop+bar.offsetHeight+24:240;for(var y=150;y<=400;y+=10)for(var x=60;x<=600;x+=10){var t=worldToScreen(x,y);if(t.x<30||t.x>ph.offsetWidth-30||t.y<bb||t.y>ph.offsetHeight-200)continue;var hit=document.elementFromPoint(r.left+t.x*q,r.top+t.y*q);if(hit&&hit.closest&&hit.closest("button,.mn-ptr,.gw-dir,.gw-here,.ml-bar"))continue;var d=Math.min.apply(null,D.wall.pois.map(function(p){var u=worldToScreen(p.pos.x,p.pos.y);return Math.hypot(u.x-t.x,u.y-t.y)}));if(d<30||riseHeightAt({x:x,y:y}).none)continue;if(!best||d>best.d)best={d:d,x:t.x,y:t.y}}return best?{x:r.left+best.x*q,y:r.top+best.y*q}:null})()');
  if (pt) await p.mouse.click(pt.x, pt.y); await W(500);
  const re = await J('({closes:window.T15D_ML,on:ui.city.on,shown:ui.city.shown,l:ui.city.layers,hon:riseHOn(),h:RISE.h&&RISE.h.words,chip:(ph.querySelector(".rise-h")||{}).textContent||"",src:(ph.querySelector(".ml-bar__sources")||{}).textContent||""})');
  ok('[rise] Fun\'s cells pop (' + rf2.pop + ') with ' + rf2.ticks + ' soft ticks; Expert\'s tap: "' + re.chip + '"; the sources line "' + re.src.slice(0, 60) + '…"',
    rf2.pop === true && rf2.ticks >= 2 && /· \d+ m$|about \d+ m/.test(re.chip) && re.chip === re.h && /OpenStreetMap/.test(re.src), { rf2, re });
  await R(base());

  // ---------- [name] ----------
  await R(base() + ';pointOpen("painting");goScreen("main",{stop:"full"});renderPhone(false);""'); await W(900);
  const nVisit = await J('(function(){var t=ph.innerText||"";var m=/Where\\s*\\n?\\s*([^\\n]+)/.exec(t);return m?m[1]:""})()');
  await R('pageOpen("today_map");renderPhone(false);""'); await W(700);
  const nMap = await J('(function(){var e=ph.querySelector(".tmap__place");return e?e.textContent:""})()');
  await R(base() + ';cityOpen();""'); await W(700);
  const nCity = await J('[].map.call(ph.querySelectorAll(".cs-list [data-cspin]"),function(e){return e.textContent}).filter(function(t){return/Ribeira Palace/.test(t)})[0]||""');
  await R(base('expert') + ';gwGoOpen("ribeira_palace","card");""'); await W(500);
  const nGo = await J('(function(){var e=ph.querySelector(".gw-go");return e?e.innerText:""})()'); await R('gwGoClose();""');
  await R(base()); const nAsk = await J('askTodayOffline("Where is the Ribeira Palace today?")||""'); await R(base());
  const all = [nVisit, nMap, nCity, nGo, nAsk];
  ok('[name] one true name: Visit "' + nVisit + '", Today Map "' + nMap + '", list "' + nCity.slice(0, 50) + '", Go see it, show_today "' + nAsk.slice(0, 70) + '"',
    all.every(t => /Praça do Comércio/.test(t)) && !all.some(t => /Dom Luís/.test(t)), all);

  // ---------- [edge] ----------
  await R(base() + ';ui.city.layers={streets:false,shore:false,spots:true,city3d:false};mlOpen("menu");""'); await W(4500);
  await R('mainLookAt(0.9,0.85);WORLD.focus="ribeira_palace";worldKick();""'); await W(1500);
  const ed = await J('(function(){var B=geoRebake(),s=B.spots.filter(function(x){return x.id==="ribeira_palace"})[0],d=(ML.spots||[]).filter(function(x){return x.id==="ribeira_palace"})[0];return{bake:s&&{x:s.x,inside:s.inside,edge:s.edge},drawn:d||null,w:D.wall.plane.w}})()');
  ok('[edge] the palace\'s spot lies past the east end (x ' + (ed.bake && ed.bake.x) + ' of ' + ed.w + '): drawn at the edge ' + JSON.stringify(ed.drawn && ed.drawn.words) + ', never at a false spot',
    ed.bake && !ed.bake.inside && ed.bake.x > ed.w && ed.bake.edge && ed.bake.edge.side === 'right' && ed.drawn && ed.drawn.x === ed.w && ed.drawn.edge === 'right' && /^0\.\d km east$/.test(ed.drawn.words[1]) && ed.drawn.words[0] === 'The Praça do Comércio', ed);
  await R(base());

  // ---------- [offer] ----------
  await R(base('expert') + ';P.guide.mute=false;LAB.clockPick="21:30";var A=axisOf("day");if(A)A.realHour="offer";sgMem().offered={};sgMem().pace={};tdOfferHide();ask("where is the Ribeira Palace today?");""'); await W(600);
  const o0 = await J('({open:answerOpen(),free:askFree(),due:!!tdOfferDue()})'); await W(10000);
  const o1 = await J('({open:answerOpen(),offer:!!ph.querySelector(".td-offer")})');
  await R('gaCloseAsk();tapClose();stopSpeech();G.utter=null;renderGuide();""'); let o2 = false;
  for (let i = 0; i < 24 && !o2; i++) { await W(500); o2 = await J('!!ph.querySelector(".td-offer")'); }
  ok('[offer] with show_today\'s answer open the due offer waits (' + JSON.stringify(o0) + ', 10 s later ' + JSON.stringify(o1) + '); the answer closed, it comes (' + o2 + ')',
    o0.open && !o0.free && o0.due && o1.open && !o1.offer && o2, { o0, o1, o2 });
  await R('tdOfferHide();LAB.clockPick=null;P.guide.mute=true;""');

  // ---------- [beds] ----------
  await R(base() + ';P.guide.mute=false;P.vis.sounds=true;P.guide.captions=true;if(!ui.tc)tcShow({host:"menu"});tdGlide(stopIndex("day","night"),"editor");SW.nowAt={};""'); await W(9500);
  const bn = await J('({g:SW.now.g,cap:SW.now.cap,why:SW.now.why,last:SW.lastNow})');
  await R('window.T15D_MN=motionNow;motionNow=function(){return Object.assign({},window.T15D_MN(),{calm:true})};""'); await W(800);
  const bc = await J('SW.now.g.day1'); await R('motionNow=window.T15D_MN;window.T15D_MN=null;tdGlide(stopIndex("day","dawn"),"editor");""'); await W(3500);
  const bd = await J('({g:SW.now.g,cap:SW.now.cap})');
  const rec = await J('["sfx_dawn_chorus_ocean","sfx_dawn_chorus","sfx_night_crickets","sfx_watch_steps","sfx_hand_bell"].map(function(id){var r=mediaRec("media:"+id);return r?[r.licence,r.source.by,/^https:\\/\\/freesound\\.org\\/people\\//.test(r.source.url)]:null})');
  ok('[beds] night: the watchman\'s bed ' + bn.g.day1 + ' ("' + bn.cap + '"), the now and then ' + JSON.stringify(bn.last && bn.last.clips) + '; Calm ' + bc + '; dawn: the birds ' + bd.g.day0 + ' ("' + bd.cap + '"); the records CC0 with their Freesound author',
    bn.g.day1 > 0 && !bn.g.day0 && /watchman/.test(bn.cap) && bn.last && bn.last.clips.join() === 'media:sfx_watch_steps,media:sfx_hand_bell' && bc > 0 && bc < bn.g.day1 && bd.g.day0 > 0 && !bd.g.day1 && /dawn birds/.test(bd.cap) &&
    rec.every(r => r && r[0] === 'CC0' && r[1] && r[2]), { bn, bc, bd, rec });
  await R('if(ui.tc)tcHide();timeHome("home");P.guide.mute=true;""');

  // ---------- [names] ----------
  const names = async (aud, mode) => { await R(base(aud, mode) + ';cityOpen();""'); await W(900); return J('(function(){var m=ph.querySelector(".cs-map").getBoundingClientRect(),N=[].map.call(ph.querySelectorAll(".cs-street"),function(e){var r=e.getBoundingClientRect();return{t:e.textContent,r:[r.left,r.top,r.right,r.bottom],fs:parseFloat(getComputedStyle(e).fontSize)}}),P=[].map.call(ph.querySelectorAll(".cs-pin"),function(e){var r=e.getBoundingClientRect(),c=[(r.left+r.right)/2,(r.top+r.bottom)/2];return[c[0]-10,c[1]-10,c[0]+10,c[1]+10]}),hit=function(a,b){return a[0]<b[2]&&a[2]>b[0]&&a[1]<b[3]&&a[3]>b[1]},bad=[];N.forEach(function(n,i){N.slice(i+1).forEach(function(o){if(hit(n.r,o.r))bad.push(n.t+" x "+o.t)});P.forEach(function(q){if(hit(n.r,q))bad.push(n.t+" x a pin")});if(n.r[0]<m.left-1||n.r[2]>m.right+1)bad.push(n.t+" out")});return{n:N.map(function(x){return x.t}),fs:N.map(function(x){return x.fs}),bad:bad,scale:(ph.querySelector(".cs-scale")||{}).textContent||"",img:ph.querySelector(".cs-map img").getAttribute("src")}})()') };
  const ne = await names('expert'), nf = await names('fun', 'dark');
  ok('[names] Expert ' + ne.n.length + ' names (' + ne.n.slice(0, 3).join(', ') + '…), none over a pin or another (' + ne.bad.length + '), the scale "' + ne.scale + '"; Fun ' + nf.n.length + ' big on ' + nf.img.split('/').pop(),
    ne.n.length >= 3 && !ne.bad.length && /^\d+ m$|km$/.test(ne.scale) && nf.n.length >= 1 && !nf.scale && nf.n.length <= 3 && !nf.bad.length && Math.min.apply(null, nf.fs) > Math.max.apply(null, ne.fs) && /map_city_lab_treasure_dark\.png$/.test(nf.img), { ne, nf });

  // ---------- [filter] ----------
  await R(base() + ';ui.findFilter.today=["today_standing"];cityOpen();""'); await W(700);
  const f1 = await J('({pins:[].map.call(ph.querySelectorAll(".cs-pin"),function(e){return e.dataset.cspin}),rows:ph.querySelectorAll(".cs-list [data-cspin]").length,line:(ph.querySelector(".cs-filtered")||{}).textContent||""})');
  await R('findFilterReset();renderPhone(false);""'); await W(500);
  const f2 = await J('({pins:ph.querySelectorAll(".cs-pin").length,line:!!ph.querySelector(".cs-filtered")})');
  ok('[filter] Still standing keeps ' + f1.pins.join(', ') + ' ("' + f1.line + '"); cleared, ' + f2.pins + ' pins',
    f1.pins.length === 2 && f1.pins.every(id => ['domed_church', 'castle_hill'].indexOf(id) >= 0) && f1.rows === 2 && /^2 of 5 places/.test(f1.line) && f2.pins === 5 && !f2.line, { f1, f2 });

  // ---------- [fly] ----------
  await R(base() + ';cityOpen();""'); await W(500); await click('[data-cspin="twin_tower_church"]'); await W(300);
  const x0 = await J('ui.camX'); await click('[data-csshow="twin_tower_church"]'); await W(120);
  const xm = await J('({x:ui.camX,fly:ui.cityFly,tap:ui.tap&&ui.tap.id})'); await W(1600); const x1 = await J('({x:ui.camX,tap:ui.tap&&ui.tap.id})');
  await R(base() + ';window.T15D_MN=motionNow;motionNow=function(){return Object.assign({},window.T15D_MN(),{calm:true})};cityOpen();""'); await W(500); await click('[data-cspin="twin_tower_church"]'); await W(300); await click('[data-csshow="twin_tower_church"]'); await W(120);
  const xc = await J('({fly:ui.cityFly,tap:ui.tap&&ui.tap.id})'); await R('motionNow=window.T15D_MN;window.T15D_MN=null;""');
  ok('[fly] Show me on the wall flies (' + xm.fly + ': the eye at ' + (xm.x || 0).toFixed(3) + ' between ' + (x0 || 0).toFixed(3) + ' and ' + (x1.x || 0).toFixed(3) + ', the place open after); Calm cuts (' + xc.fly + ', open at once)',
    xm.fly === 'fly' && !xm.tap && Math.abs(xm.x - x0) > 0.001 && Math.abs(xm.x - x1.x) > 0.001 && x1.tap === 'twin_tower_church' && xc.fly === 'cut' && xc.tap === 'twin_tower_church', { x0, xm, x1, xc });

  // ---------- [route] ----------
  const route = async aud => { await R(base(aud) + ';window.T15D_RT=true;cityOpen();""'); await W(600); return J('({cas:!!ph.querySelector(".cs-route-cas"),line:!!ph.querySelector(".cs-route"),trail:!!ph.querySelector(".cs-route--trail"),x:!!ph.querySelector(".cs-route-x"),n:((ph.querySelector(".cs-route")||{getAttribute:function(){return""}}).getAttribute("points")||"").split(" ").length})') };
  // the route's stops in order (csStops reads the route playing or held; here three of the wall's places, the drawing is what is checked)
  await R('window.T15D_CS=csStops;csStops=function(){return window.T15D_RT?["twin_tower_church","arched_gate","castle_hill"].map(placeById):window.T15D_CS()};""');
  const rc = await route('classic'), rf = await route('fun'); await R('window.T15D_RT=false;csStops=window.T15D_CS;""');
  ok('[route] the route\'s line over its casing (' + rc.n + ' stops); Fun\'s treasure trail to an X', rc.cas && rc.line && !rc.trail && !rc.x && rc.n === 3 && rf.trail && rf.x, { rc, rf });

  // ---------- [chalk] ----------
  const chalk = async aud => { await R(base(aud) + ';ui.city.layers={streets:true,shore:true,spots:false,city3d:false};mlOpen("menu");""'); await W(4200); return J('ML.chalk') };
  const cf = await chalk('fun'), ce = await chalk('expert');
  await R('var l=D.effects.looks.filter(function(x){return x.id==="ml_streets"})[0];window.T15D_CH=l.o.chalk;l.o.chalk="off";""'); const co = await chalk('fun'); await R('D.effects.looks.filter(function(x){return x.id==="ml_streets"})[0].o.chalk=window.T15D_CH;""');
  ok('[chalk] Fun\'s streets in chalk (' + cf + '), Expert\'s glow (' + !ce + '); the knob Off: no chalk for Fun (' + !co + ')', cf === true && ce === false && co === false, { cf, ce, co });
  await R(base());

  // ---------- [where] ----------
  const nq = await J('D.wall.questions.filter(function(q){return q.kind==="where_today"}).map(function(q){return q.id})');
  // the camera set first: the rally's ring answers by a hold only once the phone has moved since the question
  const ans0 = await J('(function(){var b=wqAnsBox("today:catarina_view");return{x:(b.x0+b.x1)/2,y:(b.y0+b.y1)/2}})()');
  await R(base('expert')); await W(800); await R('mainLookAt((' + ans0.x + ')/D.wall.plane.w,(' + ans0.y + ')/D.wall.plane.h);""'); await W(600);
  await R('rallyStart("t15d",{n:1,at:"today:catarina_view"});rallyAsk(0);rallyPaint();""'); await W(600);
  const tapAt = async (wx, wy) => { const q = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,s=worldToScreen(' + wx + ',' + wy + ');return{x:r.left+s.x*k,y:r.top+s.y*k}})()'); await p.mouse.click(q.x, q.y); await W(400); return J('({hint:ui.rally&&ui.rally.hint,warm:ui.rally&&ui.rally.warm})') };
  const ans = await J('(function(){var b=wqAnsBox("today:catarina_view");return{x:(b.x0+b.x1)/2,y:(b.y0+b.y1)/2}})()');
  const far = await J('(function(){var it=ui.rally.it,bx=it.cands.map(function(c){return c.box}),a=' + JSON.stringify(ans) + ',card=ph.querySelector(".rl-card"),top=card?card.offsetTop-20:ph.offsetHeight-300,free=function(w){return bx.every(function(b){return w.x<b.x0-6||w.x>b.x1+6||w.y<b.y0-6||w.y>b.y1+6})},out=[];for(var dy=-40;dy<=40;dy+=4)for(var dx=-40;dx<=70;dx+=5){var w={x:a.x+dx,y:a.y+dy},s=worldToScreen(w.x,w.y);if(s.x<20||s.x>ph.offsetWidth-20||s.y<110||s.y>top||!free(w))continue;out.push([w.x,w.y,Math.hypot(dx,dy)])}return out.sort(function(p,q){return q[2]-p[2]})})()');
  const fa = far[0], ne2 = fa ? far.filter(f => f[2] <= fa[2] * 0.7 && Math.hypot(f[0] - fa[0], f[1] - fa[1]) > 10)[0] : null, pair = fa && ne2 ? [fa, ne2] : null;
  // a real tap off every answer: Warm or Cold with the metres off; then two misses through the rally's answer (a spot set as a tap
  // sets it): farther than the first (Colder), then nearer than that (Warmer), each with fewer or more metres
  const t1 = pair ? await tapAt(pair[0][0], pair[0][1]) : {};
  const miss = async (dx, dy) => J('(function(){var X=ui.rally;X.lastW={x:' + ans.x + '+(' + dx + '),y:' + ans.y + '+(' + dy + ')};rallyAnswer({how:"none"},"tap");return{hint:X.hint,warm:X.warm}})()');
  const t2 = await miss(-200, -120), t3 = await miss(-90, -50);
  const hasPin = await J('!!ph.querySelector("[data-rldrag]")');
  const pin = await p.$('#ph [data-rldrag]'), pb = pin ? await pin.boundingBox() : null, dst = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,s=worldToScreen(' + ans.x + ',' + ans.y + ');return{x:r.left+s.x*k,y:r.top+s.y*k}})()');
  if (pb) { await p.mouse.move(pb.x + pb.width / 2, pb.y + pb.height / 2); await p.mouse.down(); await p.mouse.move(dst.x, dst.y + 10, { steps: 6 }); await p.mouse.move(dst.x, dst.y, { steps: 2 }); await p.mouse.up(); await W(500) }
  const dr = await J('({phase:ui.rally&&ui.rally.phase,ok:ui.rally&&ui.rally.verdict&&ui.rally.verdict.ok,by:ui.rally&&ui.rally.log.slice(-1)[0]&&ui.rally.log.slice(-1)[0].by})');
  await R(base('fun') + ';rallyStart("t15d",{n:1,at:"today:catarina_view"});rallyAsk(0);rallyPaint();""'); await W(400); const funPin = await J('!!ph.querySelector("[data-rldrag]")'); await R(base());
  ok('[where] ' + nq.length + ' Where today questions; Expert: "' + (t1.hint || '') + '", then "' + (t2.hint || '') + '", then "' + (t3.hint || '') + '"; the pin dragged onto today\'s spot: ' + JSON.stringify(dr) + '; Fun no pin (' + !funPin + ')',
    nq.length >= 3 && t1.warm && t2.warm && t3.warm && /^(Cold|Warm)/.test(t1.hint) && /About \d+ m off/.test(t1.hint) && t2.warm.key === 'wq_colder' && t2.warm.m > t1.warm.m && t3.warm.key === 'wq_warmer' && t3.warm.m < t2.warm.m && hasPin && dr.ok === true && dr.by === 'drag' && !funPin, { nq, t1, t2, t3, dr, funPin, far: far.slice(0, 2), ans });
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.message || e)) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
