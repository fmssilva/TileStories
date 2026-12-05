// test15n (Playwright + the installed Edge, about 4 min): node tests/test15n.js -> PASS/FAIL per check. On tap's composer (round L2b,
// world/on-tap-compose.js; R3 On tap): the parts, the recipes, what yields, the idle and the hinge, through the console's scenes
// (world/ontap-scenes.js: ontap_recipes, ontap_matrix, ontap_turn) and real clicks on Marker Config › 2.7. Round L3b's review (the body
// never changes, greyed options, the turn, the bunch, the pictures, the lines, the selected states, off the wall): tests/test15nb.
// [compose]  every Body x Buttons place x Line x Sub-buttons x Layers (9 x 4 x 7 x 4 x 3) in Premium and in Playful, the ones that can
//            be picked (a greyed option counted apart) drawn on the Ribeira Palace closed and with Media's kinds open: no exception, the
//            float (and its arc) inside the screen band, every button at least 44 pt, no two words' boxes overlapping (more than 1 px2),
//            every word 4.5:1 on its own ground; COMPOSE lines report the counts and the warnings hit.
// [looks]    ontap_recipes: the 9 recipes in the 4 looks, the same measures; ontap_matrix: every part's options one at a time, each applied
//            or named in a warning.
// [yield]    data from outside a pick yields in the dependent part, named (Line None forced under the strings, a place's Hide with the
//            arc, Constellation on a phone; none on a tablet); the body never; by real clicks on 2.7's Compose: an override shows its dot
//            and Back to the recipe clears it, one Undo step each.
// [recipes]  each recipe resolves to its own parts on a tablet (round trip); the Recipe row by one real pick (Signpost) sets every part.
// [idle]     the Balloon bunch's bob: a tap at each button's rest centre hits that button at 8 phases (the browser's own hit test), every
//            point moves at most 4 pt; a real press holds it (paused) and 1 s after; Calm halves it, Reduce Motion stills it; it takes one of
//            the loops in view.
// [turn]     ontap_turn, and at 45 deg the plaque hinges 15 deg on its near edge: seen at 30, as wide on the screen as at 30.
// [guard]    the frame guard's rule (2 s over 33 ms: one step; 10 s under: back), its order (Wall Life, the markers, the idle) and the idle
//            taking its Calm form under 3 steps.
// MUTATE=1 drops a needs check (Line None's "the buttons on strings tie onto the line"): [yield] turns red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1600) : '')); };
  const MUT = process.env.MUTATE ? ['needs'] : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15n")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();ui.fbx.consent=false;fbConsentDraw();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";twMotion("");emit("profileChanged","audience");closeOverlays();tapClose();ui.camZoom=1;camTurn(0,0,0);';
  const look = (st, md) => `P.profile.theme="${st}";P.profile.mode="${md}";emit("profileChanged","theme");`;
  const reset = 'otsCell("D.app.onTap.recipe",TAP_STYLE_RECIPE[P.profile.theme]);TAP_PART_ORDER.forEach(function(k){otsCell("D.app.onTap.compose."+k,"recipe")});';
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1],r[2]]})`);
  const click = async sel => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(350); return true };
  const undoN = () => J('undoCan().undo');
  if (MUT.includes('needs')) { await R('TAP_PARTS.line.opts.filter(function(o){return o.key==="none"})[0].needs=[];""'); console.log('MUTATION: Line None loses its needs check (the buttons on strings tie onto the line)') }

  // ---------- [compose] every combination, both Styles ----------
  // round L2c: the merged recipes and the first run's default per Style, read on a fresh page before any reset (a hub place's tap)
  const fresh = await J('(function(){var out={};["premium","playful"].forEach(function(st){P.profile.theme=st;emit("profileChanged","theme");setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);appTapDemo(0);out[st]={recipe:tapRecipeOf(D.wall.pois.filter(function(x){return x.id===ui.tap.id})[0]),body:ui.tap.plan.body};tapClose()});P.profile.theme="premium";emit("profileChanged","theme");return{fresh:out,keys:TAP_RECIPES.map(function(r){return r.key})}})()');
  ok('[recipes] a fresh first run: Premium opens Fan-out (round L3b), Playful the Balloon bunch; the recipes include W\'s merged Minimal, Sheet with tiles, Card only (12)',
    fresh.fresh.premium.recipe === 'fan' && fresh.fresh.premium.body === 'card' && fresh.fresh.playful.recipe === 'balloon' && fresh.fresh.playful.body === 'balloon' && fresh.keys.length === 12 && ['minimal', 'sheet', 'cardonly'].every(k => fresh.keys.includes(k)) && !fresh.keys.includes('radial'), fresh);
  // Card only opens the card (no float to measure): the sweep takes every other body
  const P_ = await J('({body:TAP_PARTS.body.opts.map(function(o){return o.key}).filter(function(k){return k!=="cardonly"}),place:TAP_PARTS.place.opts.map(function(o){return o.key}),line:TAP_PARTS.line.opts.map(function(o){return o.key}),sub:TAP_PARTS.sub.opts.map(function(o){return o.key}),layers:TAP_PARTS.layers.opts.map(function(o){return o.key})})');
  for (const st of ['premium', 'playful']) {
    await R(base + look(st, 'light') + reset + 'appTapDemo(0);""'); await W(400);
    const tot = { n: 0, greyed: 0, bad: [], docked: 0, opened: 0, warns: {} };
    for (const body of P_.body) for (const layers of P_.layers) {
      const list = []; for (const place of P_.place) for (const line of P_.line) for (const sub of P_.sub) list.push({ body, place, line, sub, layers });
      const r = await J(`otsComposeSweep(${JSON.stringify(list)})`);
      tot.n += r.n; tot.greyed += r.greyed; tot.docked += r.docked; tot.opened += r.opened; tot.bad.push(...r.bad); Object.keys(r.warns).forEach(k => tot.warns[k] = (tot.warns[k] || 0) + r.warns[k]);
    }
    console.log('COMPOSE ' + st + ': ' + tot.n + ' combinations (' + tot.greyed + ' with a greyed option), ' + tot.docked + ' paints docked, ' + tot.opened + ' with Media\'s kinds open; warnings hit: ' + Object.keys(tot.warns).map(k => tot.warns[k] + ' x ' + k).join(' | '));
    ok(`[compose] ${st}: every Body x Buttons place x Line x Sub-buttons x Layers that can be picked (${tot.n}, ${tot.greyed} greyed) closed and open: no exception, inside the band, buttons >= 44 pt, no words on words, 4.5:1`, tot.n + tot.greyed === 9 * 4 * 7 * 4 * 3 && tot.n > 400 && tot.bad.length === 0, tot.bad.slice(0, 12));
    tsec('compose ' + st);
  }
  await R(base + look('premium', 'light') + reset + '""');

  // ---------- [looks] the recipes in the 4 looks; every option one at a time ----------
  const rcs = await scene('ontap_recipes');
  ok('[looks] ontap_recipes: ' + rcs[1], rcs[0] === true, rcs);
  console.log('RECIPES ' + (rcs[2] && rcs[2].rows ? rcs[2].rows.join(' | ') : ''));
  await R(base + look('premium', 'light') + reset + '""');
  const mx = await scene('ontap_matrix');
  ok('[looks] ontap_matrix (Premium): ' + mx[1], mx[0] === true, mx);
  await R(base + look('playful', 'light') + reset + '""');
  const mx2 = await scene('ontap_matrix');
  ok('[looks] ontap_matrix (Playful): ' + mx2[1], mx2[0] === true, mx2);
  tsec('looks');

  // ---------- [yield] outside data yields in the dependent part, named; an override's dot and Back to the recipe by real clicks ----------
  await R(base + look('premium', 'light') + reset + '""');
  const fb = await J('(function(){var t=function(r,o,w){var x=tapComposeResolve(r,o,{width:w||390});return{w:x.warns.map(function(y){return y.text}),body:x.plan.body}};return{strings:t("balloon",{line:"none"}),hide:t("plaque",{place:"arc",marker:"hide"}),cons:t("constellation",{}),tablet:t("constellation",{},820)}})()');
  ok('[yield] named, the dependent yields, never the body: "None (the buttons on strings tie onto the line): using String", "Hide (the arc stands round the marker): using Show", Constellation on a phone "...: using Single" (none on a tablet)',
    fb.strings.w.includes('None (the buttons on strings tie onto the line): using String') && fb.strings.body === 'balloon' && fb.hide.w.includes('Hide (the arc stands round the marker): using Show') && fb.hide.body === 'plaque' &&
    fb.cons.w.includes('Constellation (needs a tablet or a turned phone, 600 pt wide): using Single') && fb.cons.body === 'card' && fb.tablet.w.length === 0, fb);
  await R(base + look('premium', 'light') + reset + 'ui.tab="global";ui.level=9;ui.q="";ui.op={"n:2.7":true,"tap:looks":true,"tapc:compose":true};renderEditor();appTapDemo(0);""'); await W(700);
  const u0 = await undoN();
  await p.locator('#ed [data-sel="@D.app.onTap.compose.place"]').first().selectOption('arc'); await W(500);
  const ed1 = await J('(function(){var dots=[].map.call(ed.querySelectorAll(\'[data-fo="tapc:compose"] .row\'),function(r){return r.querySelector(".tcpdot")?r.querySelector("label").textContent.trim():null}).filter(Boolean);if(!ui.tap)appTapDemo(0);' +
    'return{plan:ui.tap&&ui.tap.plan&&ui.tap.plan.place,dots:dots,u:undoCan().undo,arc:ph.querySelectorAll(".tapc .tcp-arcb").length}})()');
  const backOk = await click('#ed [data-set="@D.app.onTap.compose.place"][data-v="recipe"]');
  const ed2 = await J('{place:pv("D.app.onTap.compose.place"),u:undoCan().undo}');
  await p.keyboard.press('Control+z'); await W(300);
  const ed3 = await J('pv("D.app.onTap.compose.place")');
  ok('[yield] 2.7 › Compose by real picks: Buttons place Arc: the phone draws the arc, a dot on its row; Back to the recipe clears it; one Undo step each',
    ed1.plan === 'arc' && ed1.arc >= 3 && ed1.dots.length === 1 && ed1.u === u0 + 1 && backOk && ed2.place === 'recipe' && ed2.u === u0 + 2 && ed3 === 'arc', { u0, ed1, backOk, ed2, ed3 });
  tsec('yield');

  // ---------- [recipes] round trip; one real pick ----------
  await R(base + look('premium', 'light') + reset + '""');
  const rt = await J('TAP_RECIPES.map(function(r){var x=tapComposeResolve(r.key,{},{width:820});return[r.key,TAP_PART_ORDER.every(function(k){return x.plan[k]===r.parts[k]})&&!x.warns.length]})');
  ok('[recipes] each of the 12 recipes resolves to its own parts on a tablet, no warning', rt.length === 12 && rt.every(r => r[1]), rt);
  await R(base + look('premium', 'light') + reset + 'ui.tab="global";ui.level=9;ui.q="";ui.op={"n:2.7":true,"tap:looks":true};renderEditor();appTapDemo(0);""'); await W(600);
  const v0 = await undoN();
  await p.locator('#ed [data-sel="@D.app.onTap.recipe"]').first().selectOption('signpost'); await W(500);
  const pk = await J('(function(){if(!ui.tap)appTapDemo(0);var r=tapRecipe("signpost");return{rc:pv("D.app.onTap.recipe"),same:TAP_PART_ORDER.every(function(k){return ui.tap.plan[k]===r.parts[k]}),body:!!ph.querySelector(".tapc .tcp--b-signpost"),post:!!ph.querySelector(".tapc .tcp-line--post"),u:undoCan().undo}})()');
  ok('[recipes] the Recipe row by one real pick (Signpost): every part the recipe\'s on the phone (the plank, its post), one Undo step', pk.rc === 'signpost' && pk.same && pk.body && pk.post && pk.u === v0 + 1, { v0, pk });
  tsec('recipes');

  // ---------- [idle] the bob: rest centres hit at every phase, at most 4 pt, held while pressed, Calm half, Reduced still, one loop ----------
  await R(base + look('playful', 'light') + reset + 'appTapDemo(0);ui.tap.enter=false;tapPaint();""'); await W(500);
  const id1 = await J('(function(){var el=ph.querySelector(".tapc .tcp-idle"),a=el&&el.getAnimations()[0];if(!a)return{none:true,idle:ui.tap.idle};a.pause();a.currentTime=0;var r0=el.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth,' +
    'rest=[].map.call(ph.querySelectorAll(".tapc .tcp-hit [data-tapact]"),function(b){var r=b.getBoundingClientRect();return{a:b.dataset.tapact,x:r.left+r.width/2,y:r.top+r.height/2}}),dur=a.effect.getComputedTiming().duration,miss=[],move=0;' +
    'for(var k=0;k<8;k++){a.currentTime=dur*2*k/8;var r=el.getBoundingClientRect();move=Math.max(move,Math.abs(r.left-r0.left)/q,Math.abs(r.top-r0.top)/q);rest.forEach(function(c){var e=document.elementFromPoint(c.x,c.y),h=e&&e.closest("[data-tapact]");if(!h||h.dataset.tapact!==c.a)miss.push(k+":"+c.a+"->"+(h?h.dataset.tapact:"none"))})}' +
    'a.play();return{n:rest.length,miss:miss,move:move,amp:el.style.getPropertyValue("--tcp-amp"),form:ui.tap.idle&&ui.tap.idle.form,slot:pipe("effects.loopsTaken",0)}})()');
  ok('[idle] Balloon bunch (Bob): a tap at each button\'s rest centre hits it at 8 phases, every point moves at most 4 pt, it takes one loop of the 3 in view', id1.n >= 4 && id1.miss.length === 0 && id1.move <= 4.05 && id1.move > 1 && id1.amp === '4.00px' && id1.form === 'full' && id1.slot === 1, id1);
  // a fresh float (the sweep above drove its animation from script, which the CSS play state no longer governs)
  await R('ui.tap.enter=false;tapPaint();""'); await W(300);
  const sv = await J('(function(){var b=ph.querySelector(\'.tapc [data-tapact="save"]\'),r=b.getBoundingClientRect();return{x:r.left+r.width/2,y:r.top+r.height/2,on:favOn("ribeira_palace")}})()');
  await p.mouse.move(sv.x, sv.y); await p.mouse.down(); await W(150);
  const h1 = await J('(function(){var el=ph.querySelector(".tapc .tcp-idle"),a=el&&el.getAnimations()[0];return{held:!!ph.querySelector(".tapc .tcp--held"),ps:a?a.playState:""}})()');
  await p.mouse.up(); await W(400);
  const h2 = await J('(function(){var el=ph.querySelector(".tapc .tcp-idle"),a=el&&el.getAnimations()[0];return{held:!!ph.querySelector(".tapc .tcp--held"),ps:a?a.playState:"",on:favOn("ribeira_palace")}})()');
  await W(1000);
  const h3 = await J('(function(){var el=ph.querySelector(".tapc .tcp-idle"),a=el&&el.getAnimations()[0];return{held:!!ph.querySelector(".tapc .tcp--held"),ps:a?a.playState:""}})()');
  if (h2.on !== sv.on) await R('favToggle("ribeira_palace");""');
  ok('[idle] a real press on Save: paused while the finger is down and 0.4 s after, moving again after 1 s; the tap saved the place', h1.held && h1.ps === 'paused' && h2.held && h2.on !== sv.on && !h3.held && h3.ps === 'running', { h1, h2, h3, sv });
  await R('twMotion("calm");tapPaint();""'); await W(300);
  const cm = await J('(function(){var el=ph.querySelector(".tapc .tcp-idle");return{amp:el&&el.style.getPropertyValue("--tcp-amp"),form:ui.tap.idle&&ui.tap.idle.form}})()');
  await R('twMotion("reduced");tapPaint();""'); await W(300);
  const rd = await J('(function(){var el=ph.querySelector(".tapc .tcp-idle");return{anims:el?el.getAnimations().filter(function(a){return a.animationName==="tcpBob"}).length:-1,form:ui.tap.idle&&ui.tap.idle.form,slot:pipe("effects.loopsTaken",0)}})()');
  await R('twMotion("");tapClose();""');
  const sl = await J('pipe("effects.loopsTaken",0)');
  ok('[idle] Calm halves it (2 pt), Reduce Motion stills it (no loop, no slot); closed, no slot', cm.amp === '2.00px' && cm.form === 'calm' && rd.anims === 0 && rd.form === 'still' && rd.slot === 0 && sl === 0, { cm, rd, sl });
  tsec('idle');

  // ---------- [turn] the hinge ----------
  await R(base + look('premium', 'light') + reset + 'otsCell("D.app.onTap.recipe","plaque");""');
  const tn = await scene('ontap_turn');
  ok('[turn] ontap_turn: ' + tn[1], tn[0] === true, tn);
  await R(base + look('premium', 'light') + reset + 'otsCell("D.app.onTap.recipe","plaque");""');
  const hw = await J('(function(){var w=function(y){camTurn(y,0,0);tapClose();appTapDemo(y);ui.tap.enter=false;tapPaint();var f=ph.querySelector(".tapc .tap-float");return{w:f?f.getBoundingClientRect().width:0,s:ui.tap.spot&&{wall:ui.tap.spot.wall,hinge:ui.tap.spot.hinge,seen:ui.tap.spot.seen}}};var k=D.wall.world.panel.turn.cap;D.wall.world.panel.turn.cap=30;var c=w(45);D.wall.world.panel.turn.cap=0;var n=w(45);D.wall.world.panel.turn.cap=k;camTurn(0,0,0);tapClose();return{c:c,n:n}})()');
  ok('[turn] at 45 deg the plaque on the wall turns 30 deg toward the phone (the Wall panel class cap, round V7f2): seen at 15, wider on the screen than the same panel left flat on the wall (cap 0)',
    hw.c.s && hw.c.s.wall && Math.abs(hw.c.s.hinge - 30) < 0.5 && Math.abs(hw.c.s.seen - 15) < 0.5 && hw.n.s && hw.n.s.hinge === 0 && hw.c.w > hw.n.w * 1.03, hw);
  tsec('turn');

  // ---------- [guard] the frame guard ----------
  const gd = await J('(function(){var c={budget_ms:33,over_s:2,back_s:10},s={steps:0,over:0,under:0},log=[],t;for(t=0;t<41;t++)s=frameGuardStep(s,50,0.05,c);log.push(s.steps);for(t=0;t<198;t++)s=frameGuardStep(s,16,0.05,c);log.push(s.steps);for(t=0;t<4;t++)s=frameGuardStep(s,16,0.05,c);log.push(s.steps);' +
    'return{log:log,forms:[1,2,3,4,6].map(function(n){return EFFECT_GUARD_ORDER.map(function(k){return effectGuardForm(k,n)})}),def:D.app.effectPolicy.guard}})()');
  await R(base + look('playful', 'light') + reset + 'appTapDemo(0);EFFECT_GUARD.steps=3;ui.tap.enter=false;tapPaint();""'); await W(300);
  const gi = await J('(function(){var r={form:ui.tap.idle&&ui.tap.idle.form,amp:(ph.querySelector(".tapc .tcp-idle")||{style:{getPropertyValue:function(){return""}}}).style.getPropertyValue("--tcp-amp")};EFFECT_GUARD.steps=0;tapClose();return r})()');
  ok('[guard] 2 s over 33 ms: one step, 10 s under: all back; lowest first (Wall Life, the markers, the idle), Calm then still; 3 steps: the open panel\'s idle in its Calm form',
    JSON.stringify(gd.log) === '[1,1,0]' && JSON.stringify(gd.forms) === JSON.stringify([['calm', null, null], ['calm', 'calm', null], ['calm', 'calm', 'calm'], ['still', 'calm', 'calm'], ['still', 'still', 'still']]) && gd.def.budget_ms === 33 && gi.form === 'calm' && gi.amp === '2.00px', { gd, gi });
  tsec('guard');

  ok('No page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the run threw: ' + e.message) }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
