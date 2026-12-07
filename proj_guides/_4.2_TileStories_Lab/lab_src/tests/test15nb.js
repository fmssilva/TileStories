// test15nb (Playwright + the installed Edge, about 4 min): node tests/test15nb.js -> PASS/FAIL per check. Round L3b, the developer's
// review of On tap (2026-12-02; world/on-tap-compose.js, world/on-tap.js), through the console's scenes (world/ontap-scenes.js) and real
// clicks on Marker Config › 2.7 and the Preview strip.
// [body-stays] ontap_bodystays: on every body, every option of every other part that can be picked leaves the body as it is; a greyed
//              one forced into the data: the dependent yields, the body stays.
// [greyed]     2.7 › Compose by real picks: Buttons place Arc greys Marker's Hide with its reason ("the arc stands round the marker"), a
//              real pick of it does nothing; Body Balloon greys Picture's Arch, Round and Strip.
// [cascade]    a Picture override (Arch) on Plaque, then a real pick of Body Balloon: the overrides that no longer work go back (Picture
//              Picture piece, Sub-buttons Arc fan), the note names them, the body is the Balloon; one Undo step puts all back.
// [visible]    ontap_visible: on each body, each pickable option of each part it draws changes the phone.
// [turn]       ontap_turnsweep: every recipe through yaw -60..60 and pitch -40..40 in 5 deg steps: the same body (never docked), on the
//              screen, its centre moving less than 24 pt a step (a float far from the screen's middle is carried by the wall: then less
//              than 24 pt beyond the wall's own motion under it; no jump either way).
// [slide]      with motion on, a pose that pushes the panel out: it eases to its new spot over the slow duration (no frame moves it 24 pt
//              or more) and rests on it; the line is drawn to where the panel is seen at every frame.
// [string]     ontap_string: the bunch's one main string ends at the balloon's tie, every tie ends on it, no knot; seeded sizes, 44 pt.
// [picture]    ontap_picture: every picture covers at least 98 % of its frame, every recipe x 4 looks, every Picture option x body.
// [lines]      ontap_lines: every Line x body draws its own line or is greyed; the Route the same.
// [selected]   ontap_selected: the marker painted while its On tap is open (both styles); Media open in the 4 Button looks.
// [off-wall]   ontap_offwall: panned and turned past the picture's edge: the same body on the screen, the pointer names the palace; the
//              Preview strip's Aim off the wall by real clicks widens the pan with On tap closed, and back.
// [landscape]  round L3e: a phone held landscape (844 x 390), Premium light and Playful dark, from the front, turned -40 and 40, and Media open: the float
//              takes its landscape form (never docked at the foot), its seen box inside the screen's band; Fan-out lays its picture left
//              of its words; the far place's badge stands at the foot's corner, under the band.
// MUTATE=1 (or a list: bodystays, picture, land): the balloon body gets a need on Layers again (the body yields: [body-stays] red); the
//   pictures sized 56 px in their frame's corner again ([picture] red); no landscape form (the old band: [landscape] red).
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1600) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['bodystays', 'picture', 'land'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15nb")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();ui.fbx.consent=false;fbConsentDraw();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";twMotion("reduced");emit("profileChanged","audience");closeOverlays();tapClose();ui.camZoom=1;camTurn(0,0,0);';
  const look = (st, md) => `P.profile.theme="${st}";P.profile.mode="${md}";emit("profileChanged","theme");`;
  const reset = 'otsReset();';
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1],r[2]]})`);
  const undoN = () => J('undoCan().undo');
  if (MUT.includes('bodystays')) { await R('tapDef("body","balloon").needs=[{part:"layers",in:["single"],why:"mutation"}];""'); console.log('MUTATION: the balloon body needs Layers again') }
  if (MUT.includes('picture')) { await R('tcpPicturesFit=function(f){f.querySelectorAll(".tcp-pic__img,.tap-bleed__pic").forEach(function(el){el.style.width="56px";el.style.height="56px";el.style.backgroundSize="56px 56px";el.style.backgroundPosition="0px 0px"})};""'); console.log('MUTATION: the pictures 56 px in their frame\'s corner') }

  // ---------- [body-stays] ----------
  await R(base + look('premium', 'light') + reset + '""');
  const bs = await scene('ontap_bodystays');
  ok('[body-stays] ontap_bodystays: ' + bs[1], bs[0] === true, bs);
  tsec('body-stays');

  // ---------- [greyed] and [cascade] by real picks on 2.7 ----------
  const edOpen = 'ui.tab="global";ui.level=9;ui.q="";ui.op={"n:2.7":true,"tap:looks":true,"tapc:compose":true};renderEditor();appTapDemo(0);';
  await R(base + look('premium', 'light') + reset + 'otsCell("D.app.onTap.recipe","plaque");' + edOpen + '""'); await W(700);
  const g0 = await undoN();
  await p.locator('#ed [data-sel="@D.app.onTap.compose.place"]').first().selectOption('arc'); await W(500);
  const opt = sel => J(`(function(){var s=ed.querySelector('[data-sel="@D.app.onTap.compose.${sel}"]');return s?[].map.call(s.options,function(o){return[o.value,o.disabled,o.textContent]}):null})()`);
  const mk = await opt('marker');
  let forced = 'picked';
  try { await p.locator('#ed [data-sel="@D.app.onTap.compose.marker"]').first().selectOption('hide', { timeout: 1500 }) } catch (e) { forced = 'refused' }
  await W(300);
  const g1 = await J('{marker:pv("D.app.onTap.compose.marker"),plan:ui.tap&&ui.tap.plan&&ui.tap.plan.marker,u:undoCan().undo}');
  await p.keyboard.press('Control+z'); await W(300);
  await p.locator('#ed [data-sel="@D.app.onTap.compose.body"]').first().selectOption('balloon'); await W(500);
  const pic = await opt('picture');
  const hide = (mk || []).filter(o => o[0] === 'hide')[0] || [];
  const dis = k => ((pic || []).filter(o => o[0] === k)[0] || [])[1] === true;
  ok('[greyed] 2.7 › Compose: Buttons place Arc greys Marker\'s Hide with its reason, a real pick of it changes nothing; Body Balloon greys Arch, Round and Strip, Picture piece open',
    hide[1] === true && /the arc stands round the marker/.test(hide[2] || '') && g1.marker === 'recipe' && g1.plan === 'show' && g1.u === g0 + 1 && dis('arch') && dis('round') && dis('strip') && !dis('piece') && !dis('none'), { mk, forced, g1, g0, pic });
  await R(base + look('premium', 'light') + reset + 'otsCell("D.app.onTap.recipe","plaque");' + edOpen + '""'); await W(700);
  await p.locator('#ed [data-sel="@D.app.onTap.compose.picture"]').first().selectOption('arch'); await W(400);
  const c0 = await undoN();
  await p.locator('#ed [data-sel="@D.app.onTap.compose.body"]').first().selectOption('balloon'); await W(600);
  const c1 = await J('(function(){var f=ed.querySelector(\'[data-fo="tap:looks"]\');if(!ui.tap)appTapDemo(0);return{note:TAP_CASCADE_NOTE,shown:!!(f&&TAP_CASCADE_NOTE&&f.textContent.indexOf(TAP_CASCADE_NOTE)>=0),body:ui.tap.plan.body,picture:ui.tap.plan.picture,sub:ui.tap.plan.sub,warns:ui.tap.warns.length,u:undoCan().undo}})()');
  await p.keyboard.press('Control+z'); await W(400);
  const c2 = await J('{body:pv("D.app.onTap.compose.body"),picture:pv("D.app.onTap.compose.picture"),sub:pv("D.app.onTap.compose.sub")}');
  ok('[cascade] a real pick of Body Balloon over Picture Arch: Picture became Picture piece, named in the note, Sub-buttons kept (the Sub-row works on a balloon: round V2c), the phone a Balloon with no warning; one Undo step puts all back',
    c1.body === 'balloon' && c1.picture === 'piece' && c1.sub === 'subrow' && c1.shown && /Picture became Picture piece/.test(c1.note || '') && !/Sub-buttons open became/.test(c1.note || '') && c1.warns === 0 && c1.u === c0 + 1 &&
    c2.body === 'recipe' && c2.picture === 'arch' && c2.sub === 'recipe', { c0, c1, c2 });
  tsec('greyed');

  // ---------- [visible] ----------
  await R(base + look('playful', 'light') + reset + '""');
  const vs = await scene('ontap_visible');
  ok('[visible] ontap_visible: ' + vs[1], vs[0] === true, vs);
  tsec('visible');

  // ---------- [turn] ----------
  await R(base + look('premium', 'light') + reset + '""');
  const tw = await scene('ontap_turnsweep');
  ok('[turn] ontap_turnsweep: ' + tw[1], tw[0] === true, tw);
  console.log('TURN ' + (tw[2] && tw[2].rows ? tw[2].rows.join(' | ') : ''));
  tsec('turn');

  // ---------- [slide] the eased slide, the line every frame ----------
  // motion on, the wall's loops and showcases held (a headless page draws them in software: its frames would starve the test's clock)
  await R(base + look('playful', 'light') + reset + 'window._pol=JSON.stringify(D.app.effectPolicy);D.app.effectPolicy.loops=0;D.app.effectPolicy.showcase=0;twMotion("");appTapDemo(0);ui.tap.enter=false;tapPaint();otsSettle();""'); await W(300);
  // the slide read on the test's own clock: performance.now stepped 25 ms a paint, 32 paints (a headless page's frames and timers are
  // throttled; the ease reads only that clock), put back after
  const sl = await J('(function(){var real=performance.now,clk=real.call(performance),rows=[],q=ph.getBoundingClientRect().width/ph.offsetWidth,dur,tgt;performance.now=function(){return clk};' +
    'try{camTurn(50,0,0);dur=ui.tap.slide&&ui.tap.slide.dur;tgt=ui.tap.spot&&ui.tap.spot.target;for(var n=0;n<32;n++){clk+=25;tapPaint();var f=ph.querySelector(".tapc .tap-float"),j=ph.querySelector(".tapc .tcp-joint"),r=f.getBoundingClientRect();rows.push({x:r.left/q,y:r.top/q,j:!!j,sx:ui.tap.spot.x,sy:ui.tap.spot.y})}}' +
    'finally{performance.now=real}return{dur:dur,tgt:tgt,rows:rows,end:{x:ui.tap.spot.x,y:ui.tap.spot.y}}})()');
  let maxStep = 0; for (let i = 1; i < sl.rows.length; i++) maxStep = Math.max(maxStep, Math.hypot(sl.rows[i].x - sl.rows[i - 1].x, sl.rows[i].y - sl.rows[i - 1].y));
  // at rest once the ease is over (its last frames still), wherever the band and the hinge settle it
  const L3 = sl.rows.slice(-3), rest = L3.length === 3 && L3.every(r => Math.hypot(r.x - L3[0].x, r.y - L3[0].y) < 0.5);
  const moved = sl.rows.length > 2 && Math.hypot(sl.rows[sl.rows.length - 1].sx - sl.rows[0].sx, sl.rows[sl.rows.length - 1].sy - sl.rows[0].sy) > 0.5;
  ok('[slide] pushed by the pose, the panel eases to its spot over the slow duration (no frame moves it 24 pt), rests on it, its line at every frame',
    sl.dur > 0 && maxStep < 24 && moved && rest && sl.rows.every(r => r.j), { dur: sl.dur, maxStep, moved, rest, tgt: sl.tgt, end: sl.end, first: sl.rows.slice(0, 3), last: L3 });
  await R('twMotion("reduced");D.app.effectPolicy=JSON.parse(window._pol);camTurn(0,0,0);tapClose();""');
  tsec('slide');

  // ---------- [string] [picture] [lines] [selected] [off-wall] ----------
  await R(base + look('playful', 'light') + reset + '""');
  const st = await scene('ontap_string');
  ok('[string] ontap_string: ' + st[1], st[0] === true, st);
  const pc = await scene('ontap_picture');
  ok('[picture] ontap_picture: ' + pc[1], pc[0] === true, pc);
  tsec('string, picture');
  await R(base + look('premium', 'light') + reset + '""');
  const ln = await scene('ontap_lines');
  ok('[lines] ontap_lines: ' + ln[1], ln[0] === true, ln);
  const se = await scene('ontap_selected');
  ok('[selected] ontap_selected: ' + se[1], se[0] === true, se);
  await R(base + look('premium', 'light') + reset + '""');
  const ow = await scene('ontap_offwall');
  ok('[off-wall] ontap_offwall: ' + ow[1], ow[0] === true, ow);
  console.log('OFFWALL ' + (ow[2] && ow[2].rows ? ow[2].rows.join(' | ') : ''));
  await R(base + 'LAB.pvOpen=true;LAB.pvLabOpen=true;renderAll(false);pvPaint();""'); await W(400);
  // a real click at the button's place (the Preview strip redraws itself often, so the locator's own stability wait never ends)
  const clickPt = async () => { const bx = await J('(function(){var b=document.querySelector(\'[data-pt="offwall"]\');b.scrollIntoView({block:"center"});var r=b.getBoundingClientRect();return{x:r.left+r.width/2,y:r.top+r.height/2}})()'); await p.mouse.click(bx.x, bx.y); await W(300) };
  const o0 = await J('{on:!!LAB.offWall,pan:camPanClamp(-0.5)}');
  await clickPt(); const o1 = await J('{on:!!LAB.offWall,pan:camPanClamp(-0.5),btn:(document.querySelector(\'[data-pt="offwall"]\')||{}).getAttribute?document.querySelector(\'[data-pt="offwall"]\').getAttribute("aria-pressed"):null}');
  await clickPt(); const o2 = await J('{on:!!LAB.offWall,pan:camPanClamp(-0.5)}');
  ok('[off-wall] the Preview strip\'s Aim off the wall by real clicks: off by default (the pan kept at the edge), on lets it pass (-0.5), off again keeps it', !o0.on && o0.pan === 0 && o1.on && o1.pan === -0.5 && o1.btn === 'true' && !o2.on && o2.pan === 0, { o0, o1, o2 });
  tsec('lines, selected, off-wall');

  // ---------- [landscape] ----------
  if (MUT.includes('land')) { await R('TAP_DECL.land_pt=0;""'); console.log('MUTATION: no landscape form (the float keeps its portrait form)') }
  const land = [];
  // one look per body (Premium: Fan-out, Playful: the bunch): the 4-look sweep took 6.5 min for the same two forms
  for (const [st, md] of [['premium', 'light'], ['playful', 'dark']]) {
    await R(base + look(st, md) + reset + 'deviceTo("phone_l");""'); await W(200);
    for (const [yaw, media] of [[0, false], [-40, false], [40, false], [0, true]]) {
      await R('tapClose(true);appTapDemo(' + yaw + ');ui.tap.enter=false;' + (media ? 'ui.tap.media=true;' : '') + 'tapPaint();""'); await W(250);
      land.push(await J(`(function(){var f=ph.querySelector(".tapc .tap-float"),bd=worldBand(),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,r=f&&f.getBoundingClientRect(),b=r&&{l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q},
        bl=f&&f.querySelector(".tap-bleed__pic"),wd=f&&f.querySelector(".tcp-plate--words .tcp-words"),gw=ph.querySelector(".gw-dir"),gr=gw&&gw.getBoundingClientRect();
        return{at:"${st} ${md} ${yaw}${media ? ' media' : ''}",docked:!!(ui.tap&&ui.tap.docked),land:!!(f&&f.classList.contains("tcp--land")),inBand:!!b&&b.l>=bd.x0-2&&b.r<=bd.x1+2&&b.t>=bd.y0-2&&b.b<=bd.y1+2,
          picLeft:!wd||!bl||wd.getBoundingClientRect().left>bl.getBoundingClientRect().left+bl.getBoundingClientRect().width*0.4,foot:!gw||(gw.classList.contains("gw-dir--foot")&&(gr.top-pr.top)/q>=bd.y1)}})()`));
    }
  }
  await R('deviceTo("phone_p");tapClose(true);""');
  const landBad = land.filter(x => x.docked || !x.land || !x.inBand || !x.picLeft || !x.foot);
  ok('[landscape] a landscape phone, Premium and Playful x (front, turned -40 / 40, Media open): the landscape form, never docked, inside the band; Fan-out\'s picture left of its words; the far badge at the foot', land.length === 8 && landBad.length === 0, landBad.slice(0, 4));
  tsec('landscape');

  ok('No page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the run threw: ' + e.message) }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
