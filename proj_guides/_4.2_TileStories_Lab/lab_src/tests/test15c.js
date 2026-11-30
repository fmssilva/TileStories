// test15c (Playwright + the installed Edge, about 2 min): node tests/test15c.js -> PASS/FAIL per check. Round 80 → 100 % · The map and the
// card's today (calls 178, 216, 217; _4.11 §8.3, §8.4; study _4.10 M9-M11, §5.4): the card's today and the way from the wall to the city,
// through the visitor's controls.
// [today]  one source for a place's today: the card's Today Map page and Today's city's list name the palace's spot alike (its today name),
//          and an edit of that one name (3.3.1 › Today › Its name today) reaches both;
// [gallery] Library › 5.2 › Carousel › Order By date: the palace's Gallery in the order of what each picture depicts, the year band under
//          it (1662 · 1687 · 1755 · 1757); a real click on a picture opens the viewer on that same picture;
// [story]  one storyPic: the square's Story block shows its own picture (the square), the palace's its own (the palace front);
// [here]   You are here on the card's Wall Locator (the museum past the wall's right end; Expert's line names the Madre de Deus convent,
//          1509; Fun none) and as the wall wakes in the welcome;
// [held]   with Today's city on, a place held in view (the camera at rest on it, no tap) gets the badge after hold_s, not before;
// [ring]   "all of Lisbon around you": with a Verified facing, the wall's main places at the screen's edge, inside the phone, never two on
//          one spot; none at text L, with the facing not verified or with 3.1's ring Off (Calm: none, gwRingOn's rule);
// [swing]  the badge's arrow swings to its angle; Reduce Motion: no swing (no transition);
// [go]     Go see it: Expert reads the times (on foot, by tram or bus) and the place's opening line; Ask offers Google, Apple and the
//          phone's own map app, whose real click hands over a geo: URL with only the destination; Fun one "Let's go!" for the grown-up;
// [step]   a tour step's today form (3.3.8 › a step › On the wall: Today): the step shows the place's spot today (the places' layer, the
//          place in focus); it goes with the tour;
// [ask]    Ask's show_today: the live agent's manifest has it (the places with a spot today its enum); offline, "where is the Ribeira Palace
//          today?" shows its spot on the wall and names it;
// [end]    a route walked to its end offers today's city (a real click opens it) once a visit.
// MUTATE=1 (or a list: today, order, storypic, here, held, ring, opening, step, ask, end): the block's own name; As listed; one picture for
// every story; no museum on the Locator; no hold; no ring; no opening line; no today form; no show_today; no route's end offer.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['today', 'order', 'storypic', 'here', 'held', 'ring', 'opening', 'step', 'ask', 'end'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const click = async sel => { const e = await p.$('#ph ' + sel); if (!e) return false; await e.scrollIntoViewIfNeeded(); await e.click(); return true };
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15c")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;emit("profileChanged","audience");if(G.story)storyEnd("t15c");if(G.scene)sceneEnd("aborted");if(G.on)stopTour();if(ui.tc)tcHide();if(ui.tl)tlClose();if(ui.city&&ui.city.on)mlClose();timeGlideStop();timeHome("home");tapClose();gwGoClose();ui.gw.dry=true;ui.gw.held=null;D.wall.geo.site.verified=true;D.wall.geo.ring="on";pointOpen("painting");goScreen("main",{stop:"closed"});renderPhone(false);""';
  await R(base); await W(500);
  if (MUT.includes('today')) await R('tmapTodayName=function(){return"Praça do Comércio"};""');
  if (MUT.includes('order')) await R('galleryOrder=function(ci){return ci};""');
  if (MUT.includes('storypic')) await R('storyPic=function(){return compHtml("media",{cls:"story-pic",pic:\'<img alt="" src="\'+mediaSrc("media:paco_gallery_3")+\'">\',wide:true})};""');
  if (MUT.includes('here')) await R('gwHereLine=function(){return""};wlocMuseumOff=true;var st=document.createElement("style");st.textContent=".wloc__museum{display:none!important}";document.head.appendChild(st);""');
  if (MUT.includes('held')) await R('gwHeldNow=function(){return null};""');
  if (MUT.includes('ring')) await R('geoRing=function(){return[]};""');
  if (MUT.includes('opening')) await R('gwOpenLine=function(){return""};""');
  if (MUT.includes('step')) await R('gwStepToday=function(){return false};""');
  if (MUT.includes('ask')) await R('askTodayOffline=function(){return undefined};askTodayTool=function(){};""');
  if (MUT.includes('end')) await R('gwEndPaint=function(){};""');

  // ---------- [today] ----------
  await R(base + ';pageOpen("today_map");renderPhone(false);""'); await W(700);
  const t1 = await J('(function(){var e=ph.querySelector(".tmap__place");return e&&e.textContent})()');
  await R(base + ';cityOpen();""'); await W(700);
  const c1 = await J('[].map.call(ph.querySelectorAll(".cs-list [data-cspin]"),function(e){return e.textContent}).filter(function(t){return/Ribeira Palace/.test(t)})[0]||""');
  await R(base + ';placeById("ribeira_palace").today.name.en="the Largo do Corpo Santo";pageOpen("today_map");renderPhone(false);""'); await W(500);
  const t2 = await J('(function(){var e=ph.querySelector(".tmap__place");return e&&e.textContent})()');
  await R(base + ';cityOpen();""'); await W(500);
  const c2 = await J('[].map.call(ph.querySelectorAll(".cs-list [data-cspin]"),function(e){return e.textContent}).filter(function(t){return/Ribeira Palace/.test(t)})[0]||""');
  await R('placeById("ribeira_palace").today.name.en="the Praça do Comércio";cityBack();""');
  ok('[today] one source: the card\'s Today Map reads "' + t1 + '", Today\'s city\'s list "' + c1.slice(0, 60) + '"; one edit of its name today reaches both ("' + t2 + '")',
    // call 220: the palace's today is the fact, the Praça do Comércio (was the Lab's demo spot, the Praça Dom Luís I)
    t1 === 'The Praça do Comércio' && c1.indexOf(t1) >= 0 && t2 === 'The Largo do Corpo Santo' && c2.indexOf(t2) >= 0, { t1, c1, t2, c2 });

  // ---------- [gallery] ----------
  await R(base + ';kstyle("gallery","carousel").o.gorder="date";goScreen("main",{stop:"full"});renderPhone(false);""'); await W(700);
  const g1 = await J('(function(){var g=ph.querySelector("[data-gallery]");return g&&{order:[].map.call(g.querySelectorAll("[data-mref]"),function(e){return e.dataset.mref.replace("media:","")}),years:(g.querySelector(".ts-gallery__years")||{}).textContent||""}})()');
  const clicked = await click('[data-gallery] [data-mref="media:paco_gallery_3"]'); await W(600);
  const g2 = await J('{view:ui.view,pic:(function(){var i=ph.querySelector(".viewer .vpic img");return i&&i.getAttribute("src")})()}');
  await R('kstyle("gallery","carousel").o.gorder="author";""');
  ok('[gallery] By date: the pictures in the order they depict (' + (g1 && g1.order.join(', ')) + '), the year band "' + (g1 && g1.years) + '"; a real click on the palace front opens the viewer on it (' + g2.pic + ')',
    g1 && g1.order.join() === 'paco_gallery_1,paco_gallery_3,paco_before_1755,paco_gallery_2' && g1.years === '1662 · 1687 · 1755 · 1757' && clicked && g2.view === 'viewer' && /paco_gallery_3/.test(g2.pic || ''), { g1, g2, clicked });

  // ---------- [story] ----------
  await R(base + ';goScreen("main",{stop:"full"});renderPhone(false);""'); await W(500);
  const s1 = await J('[].map.call(ph.querySelectorAll(".story-pic img"),function(e){return e.getAttribute("src")})');
  await R(base + ';pointOpen("square");goScreen("main",{stop:"full"});renderPhone(false);""'); await W(500);
  const s2 = await J('[].map.call(ph.querySelectorAll(".story-pic img"),function(e){return e.getAttribute("src")})');
  await R('pointOpen("painting");""');
  ok('[story] one storyPic: the square\'s Story block shows the square (' + s2[0] + '), the palace\'s the palace front (' + s1[0] + ')', /paco_before_1755/.test(s2[0] || '') && /paco_gallery_3/.test(s1[0] || ''), { s1, s2 });

  // ---------- [here] ----------
  const wl = async aud => { await R(base + ';P.profile.audience="' + aud + '";emit("profileChanged","audience");D.poi.card.push({id:"b_wl_t15c",kind:"wall_locator",grp:"visit",enter:"family"});goScreen("main",{stop:"full"});renderPhone(false);""'); await W(500);
    const r = await J('(function(){var m=ph.querySelector(".wloc__museum"),w=ph.querySelector(".wloc");if(!m||!w)return null;var a=m.getBoundingClientRect(),c=w.getBoundingClientRect(),cs=getComputedStyle(m);return{t:m.textContent,end:m.className,vis:cs.display!=="none",inside:a.right<=c.right+1&&a.left>=c.left-1}})()');
    await R('D.poi.card=D.poi.card.filter(function(b){return b.id!=="b_wl_t15c"});""'); return r };
  const he = await wl('expert'), hf = await wl('fun');
  await R(base + ';D.app.welcome.on=true;ui.wl.phase=null;wlBegin();""'); await W(900);
  const hw = await J('(function(){var h=ph.querySelector(".gw-here");return{phase:ui.wl.phase,here:h&&h.textContent}})()');
  await R('wlClose("t15c");D.app.welcome.on=false;""');
  ok('[here] You are here on the Wall Locator (the museum past the right end, inside the block; Expert "' + (he && he.t) + '", Fun "' + (hf && hf.t) + '") and as the wall wakes in the welcome (' + hw.phase + ')',
    he && he.vis && he.inside && /--right/.test(he.end) && /Madre de Deus convent, 1509/.test(he.t) && hf && hf.vis && !/Madre de Deus/.test(hf.t) && /3 km past this end/.test(hf.t) && hw.phase === 'wake' && /You are here/.test(hw.here || ''), { he, hf, hw });

  // ---------- [held] ----------
  await R(base + ';ui.city.layers={streets:true,shore:true,spots:true};mlOpen("menu");""'); await W(2400);
  await R('var p=placeById("twin_tower_church");mainLookAt(p.pos.x/D.wall.plane.w,p.pos.y/D.wall.plane.h);""'); await W(500);
  const hd0 = await J('{badge:!!ph.querySelector(".gw-dir"),held:ui.gw.held}');
  await W(1500);
  const hd1 = await J('{badge:(ph.querySelector(".gw-dir")||{}).textContent||"",focus:gwFocusId(),tap:!!ui.tap}');
  ok('[held] with Today\'s city on, a place held in view gets its badge after 1.5 s (not at 0.5 s), no tap ("' + hd1.badge.slice(0, 40) + '")',
    !hd0.badge && /Igreja de São Paulo/.test(hd1.badge) && hd1.focus === 'twin_tower_church' && !hd1.tap, { hd0, hd1 });

  // ---------- [ring] and [swing] ----------
  const ring = () => J('(function(){var P=ph.getBoundingClientRect(),c=[].map.call(ph.querySelectorAll(".gw-ring__p"),function(e){var r=e.getBoundingClientRect();return{t:e.textContent,l:r.left-P.left,r:r.right-P.left,t0:r.top-P.top,b:r.bottom-P.top}}),ov=0;c.forEach(function(a,i){c.forEach(function(q,j){if(j>i&&a.l<q.r&&a.r>q.l&&a.t0<q.b&&a.b>q.t0)ov++})});return{n:c.length,ov:ov,inside:c.every(function(a){return a.l>=0&&a.r<=P.width&&a.t0>=0&&a.b<=P.height})}})()');
  const r0 = await ring();
  await R('D.wall.geo.site.verified=false;gwRingPaint();""'); const rv = await ring();
  await R('D.wall.geo.site.verified=true;D.wall.geo.ring="off";gwRingPaint();""'); const ro = await ring();
  await R('D.wall.geo.ring="on";P.profile.text="l";emit("profileChanged","text");gwRingPaint();""'); await W(200); const rl = await ring();
  await R('P.profile.text="m";emit("profileChanged","text");gwRingPaint();""'); await W(200);
  ok('[ring] all of Lisbon around you: ' + r0.n + ' places at the edge, inside the phone, ' + r0.ov + ' overlapping; none unverified (' + rv.n + '), with the ring Off (' + ro.n + '), at text L (' + rl.n + ')',
    r0.n === 4 && r0.ov === 0 && r0.inside && rv.n === 0 && ro.n === 0 && rl.n === 0, { r0, rv, ro, rl });
  const sw = await J('(function(){var a=ph.querySelector(".gw-dir .gw-arrow");return a?getComputedStyle(a).transitionDuration:""})()');
  await R('LAB.phone.reduce=true;emit("profileChanged","motion");""'); await W(300);
  const swr = await J('(function(){var a=ph.querySelector(".gw-dir .gw-arrow");return a?getComputedStyle(a).transitionDuration:""})()');
  await R('LAB.phone.reduce=false;emit("profileChanged","motion");mlClose();""');
  ok('[swing] the arrow swings to its angle (' + sw + '); Reduce Motion: no swing (' + swr + ')', !!sw && parseFloat(sw) > 0 && parseFloat(swr) === 0, { sw, swr });

  // ---------- [go] ----------
  await R(base + ';P.prefs.maps="ask";gwGoOpen("ribeira_palace","card");""'); await W(500);
  const ge = await J('{t:(ph.querySelector(".gw-go")||{}).textContent||"",n:ph.querySelectorAll(".gw-go [data-gwopen]").length}');
  const gc = await click('.gw-go [data-gwopen="geo"]'); await W(200); const gu = await J('ui.gw.url');
  await R(base + ';P.profile.audience="fun";emit("profileChanged","audience");P.prefs.maps="ask";gwGoOpen("ribeira_palace","card");""'); await W(500);
  const gf = await J('{t:(ph.querySelector(".gw-go")||{}).textContent||"",b:[].map.call(ph.querySelectorAll(".gw-go [data-gwopen]"),function(e){return e.textContent+"|"+e.dataset.gwopen})}');
  await R('gwGoClose();""');
  ok('[go] Expert: the times and the opening line ("' + ge.t.slice(ge.t.indexOf('2.8'), ge.t.indexOf('always') + 6) + '"); Ask: ' + ge.n + ' apps, the phone\'s own a geo: URL with only the destination (' + gu + '); Fun: ' + gf.b.join(', '),
    /about 45 min on foot, 20 by tram or bus/.test(ge.t) /* call 220: the palace's true today, nearer */ && /Today: An open square, always/.test(ge.t) && ge.n === 3 && gc && gu === 'geo:38.7075,-9.13639?q=38.7075,-9.13639' && gf.b.length === 1 && /^Let's go!\|geo$/.test(gf.b[0]) && /For the grown-up/.test(gf.t), { ge, gu, gf });

  // ---------- [step] ----------
  const sp = await J('(function(){var st=D.tour.guideSteps.filter(function(s){return s.ref==="b:b_info"||s.ref==="hero"})[0]||D.tour.guideSteps[0];st.onWall="today";return st.id})()');
  await R(base + ';wtDemoTour("' + sp + '");""');
  let s0 = null; for (let k = 0; k < 30; k++) { await W(300); s0 = await J('{on:!!G.on,city:ui.city.on,by:ui.city.by,layers:ui.city.layers,focus:WORLD.focus,step:ui.gw.stepToday,log:G.sow&&G.sow.log}'); if (s0.city) break; }
  await R('if(G.on)stopTour();""'); await W(400); const s3 = await J('{city:ui.city.on,step:ui.gw.stepToday}');
  await R('D.tour.guideSteps.forEach(function(s){if(s.onWall==="today")delete s.onWall});""');
  ok('[step] a tour step\'s today form: the step shows the palace\'s spot today (Today\'s city by ' + s0.by + ', the places\' layer alone, ' + s0.focus + ' in focus); it goes with the tour (' + s3.city + ')',
    s0.city && s0.by === 'step' && s0.layers && s0.layers.spots && !s0.layers.streets && s0.focus === 'ribeira_palace' && !s3.city && !s3.step, { s0, s3 });

  // ---------- [ask] ----------
  await R(base + ';D.agent.actions=true;""');
  const am = await J('(function(){var t=agTools("wall",{calls:[]}).filter(function(x){return x.name==="show_today"})[0];return t?t.inputSchema.properties.place.enum:null})()');
  await R(base); const aw = await J('askTodayOffline("Where is the Ribeira Palace today?")||""'); await W(600);
  const as = await J('{city:ui.city.on,layers:ui.city.layers,tap:ui.tap&&ui.tap.id}');
  ok('[ask] show_today: the live manifest\'s places (' + (am || []).join(', ') + '); offline "where is the Ribeira Palace today?" shows its spot and says "' + aw + '"',
    am && am.indexOf('ribeira_palace') >= 0 && /Praça do Comércio, 2\.8 km from here/.test(aw) /* call 220: the palace's true today */ && as.city && as.layers.spots && !as.layers.streets && as.tap === 'ribeira_palace', { am, aw, as });

  // ---------- [end] ----------
  await R(base + ';ui.gw.routeEnd=false;var r=D.wall.routes[0];emit("route.ended","end",{id:r.id,stops:[{place:"twin_tower_church"},{place:"ribeira_palace"}],state:{done:["twin_tower_church","ribeira_palace"]},abandon:false});""'); await W(400);
  const e0 = await J('{panel:!!ph.querySelector(".gw-end"),go:(ph.querySelector(".gw-end [data-gwend=go]")||{}).textContent||""}');
  const ec = await click('.gw-end [data-gwend="city"]'); await W(500);
  const e1 = await J('{panel:!!ph.querySelector(".gw-end"),city:ui.city.on,by:ui.city.by}');
  await R('mlClose();var r=D.wall.routes[0];emit("route.ended","end",{id:r.id,stops:[{place:"twin_tower_church"},{place:"ribeira_palace"}],state:{done:["twin_tower_church","ribeira_palace"]},abandon:false});""'); await W(300);
  const e2 = await J('!!ph.querySelector(".gw-end")');
  ok('[end] a route walked to its end offers today\'s city ("' + e0.go + '" beside it); a real click opens it (by ' + e1.by + '); once a visit (' + !e2 + ')',
    e0.panel && ec && !e1.panel && e1.city && e1.by === 'route' && !e2, { e0, e1, e2 });
  await R(base);
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.message || e)) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
