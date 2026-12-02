// test11w (Playwright + the installed Edge): node tests/test11w.js -> PASS/FAIL per check. Merge round P4.1: the frozen World Lab's world
// on the effects foundation (world/geometry.js, world/places.js, world/world.js, world/wall-life.js, world/on-tap.js, editor/world-rows.js),
// on the Lisbon 1755 wall (the authored wall's picture).
// [draw]    every shown place's point and every shape of a place that shows its regions is drawn from its look through the resolver
//           (effectResolve, called for each in one frame); the canvas has the wall ink on the Twin-tower church's outline and the Ribeira
//           Palace's point; a shape's own pick of the quiet look takes the ink off it (one value, its pick); the region ink is the same in
//           light and dark while a label's chip follows the theme; under Reduced every point and region look takes its quieter form.
// [life]    the wall's uses play (the birds, the guest, the tram run; the curtain loops; the night facade reveals once); App policy holds:
//           never more loops at once than D.app.effectPolicy.loops (sampled over 6 s, at 3 and at 1, then a use waits); the gate lowers
//           them: Reduced and Calm still every loop (no run, the guest and the repeating rows hidden), Reduced shows the night facade at once.
// [tap]     a real click on the Twin-tower church's point opens On tap in its look (Immersive card: the tag with the picture, Story, Tour,
//           Ask); a real click on Story opens the card at its opening stop on the card that exists; a drag of the wall opens nothing; a
//           click on the empty wall closes On tap; the Arched gate (its level's Minimal) shows a chip and a capsule; under Reduced a Floating
//           panels pick's pulse becomes its ring.
// [labels]  every row of the world's Editor parts (2.4, 2.2, 3.1, 3.3.3, 3.3.5, 1.3) and of Library 5.2's Wall Life looks shows a word
//           label, never a knob's code name; the declared forms read in words (Wipe (s) 0).
// [regress] the World Lab's regress checks for these parts, ported: the wall to the phone and back (within 0.5 px); corner smoothing
//           rounds an outline; the accent ink is the wall ink in light and dark; brackets and spotlight region looks exist; five point
//           looks, the default Glass chip; every level picks a point look; the badge marks differ per condition; a shape with no pick falls
//           back to the wall's default; the six Wall Life templates are on the wall; the shutters open on focus.
// MUTATE=1 (or a list: draw, life, tap, labels, regress): a place's look read straight (no resolver, no gate); the director ignores the
//   policy; Story closes On tap and opens nothing; a knob's label its code name; corner smoothing off and the inverse projection off by a
//   pixel. Each turns its section red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['draw', 'life', 'tap', 'labels', 'regress'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), T0 = Date.now();
  if (MUT.includes('draw')) { await R('placeLook=function(p,k,sh){var l=effectLooks().filter(function(x){return x.id===placeLookId(p,k,sh)})[0];return{id:l.id,o:l.o,fx:{form:"full",how:"play"}}};""'); console.log('MUTATION: a place\'s look read straight') }
  if (MUT.includes('life')) { await R('var _lsM=lifeStates;lifeStates=function(n){var q=D.app.effectPolicy,k=q.loops;q.loops=99;try{return _lsM(n)}finally{q.loops=k}};""'); console.log('MUTATION: the director ignores the policy') }
  if (MUT.includes('tap')) { await R('tapAct=function(){tapClose()};""'); console.log('MUTATION: Story opens nothing') }
  if (MUT.includes('labels')) { await R('effectLabel=function(p){return p};""'); console.log('MUTATION: a knob\'s label is its code name') }
  if (MUT.includes('regress')) { await R('wallRound=function(P){return P};var _wfM=worldFromScreen;worldFromScreen=function(x,y){var w=_wfM(x,y);return{x:w.x+1,y:w.y}};""'); console.log('MUTATION: no corner smoothing; the inverse projection off') }
  const prof = (style, mode, motion) => R(`P.profile.style="${style}";P.profile.mode="${mode}";P.profile.motion="${motion || 'phone'}";emit("profileChanged","test");""`);
  await R('P.gdVisitor&&(P.gdVisitor.prefs.tips="off");if(typeof gdStop==="function")gdStop("test");""');
  await prof('premium', 'light'); await R('setWall("lisbon");worldReveal();""'); await W(2500);
  // the page point of a wall point, and a pixel of the world canvas at a phone point
  const page = async (x, y) => J(`(function(){var s=worldToScreen(${x},${y}),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth;return{x:r.left+s.x*q,y:r.top+s.y*q,sx:s.x,sy:s.y}})()`);
  const PIX = '(function(x,y){var c=document.getElementById("world"),e=WORLD.env||worldEnv(),d=c.getContext("2d").getImageData(Math.round(x*e.dpr)-2,Math.round(y*e.dpr)-2,5,5).data,best=[0,0,0,0];for(var i=0;i<d.length;i+=4)if(d[i+3]>best[3])best=[d[i],d[i+1],d[i+2],d[i+3]];return best})';

  // ---------- [draw] ----------
  const drawn = await J(`(function(){var seen={},o=effectResolve;effectResolve=function(u,c){if(u&&u.look)seen[u.look]=(seen[u.look]||0)+1;return o(u,c)};try{worldDraw(performance.now()/1000)}finally{effectResolve=o}
    var want=[];D.wall.pois.forEach(function(p){var pres=placePresence(p),regs=p.world.shapes.some(function(sh){return!lookQuiet(placeLook(p,"region",sh).o)});
      if(pres!=="point")p.world.shapes.forEach(function(sh){want.push(placeLookId(p,"region",sh))});if(pres!=="region"||!regs)want.push(placeLookId(p,"point"))});
    return{want:want,missing:want.filter(function(id){return!seen[id]}),n:Object.keys(seen).length}})()`);
  ok('[draw] every shown place\'s point and region looks come through the resolver in one frame (' + drawn.want.length + ' picks)', drawn.want.length >= 10 && drawn.missing.length === 0, drawn.missing);
  const knot = await page(507, 330), pt = await page(536, 300), inky = c => c[3] > 150 && c[0] > 180 && c[2] < 170;
  await R('worldDraw(performance.now()/1000);""');
  const pk = await J(`[${PIX}(${knot.sx},${knot.sy}),${PIX}(${pt.sx},${pt.sy})]`);
  ok('[draw] the canvas has the wall ink on the Twin-tower church\'s outline, and its point drawn', inky(pk[0]) && pk[1][3] > 200, pk);
  const quiet = await J(`(function(){var sh=D.wall.pois[0].world.shapes[0],k=sh.look;sh.look="rg_quiet";worldDraw(performance.now()/1000);var a=${PIX}(${knot.sx},${knot.sy});sh.look=k;worldDraw(performance.now()/1000);return[a,${PIX}(${knot.sx},${knot.sy})]})()`);
  ok('[draw] the outline\'s own pick of the quiet look takes the ink off it (the night facade under it shows), its pick back puts it back', !inky(quiet[0]) && inky(quiet[1]), quiet);
  const labelAt = await J('(function(){var p=D.wall.pois[0],s=worldToScreen(p.pos.x,p.pos.y);return[s.x,s.y+33]})()');
  const ld = [];
  /* both modes drawn at the same frame time: the outline's look moves in time (its ink sampled 1.3 s apart differs by 19 levels in one mode) */
  const tDraw = await R('performance.now()/1000');
  for (const m of ['light', 'dark']) { await prof('premium', m); await W(300); ld.push(await J(`(function(){worldDraw(${tDraw});return[${PIX}(${knot.sx},${knot.sy}),${PIX}(${labelAt[0]},${labelAt[1]})]})()`)) }
  ok('[draw] the region ink is the same in light and dark (the wall does not change); the label chip follows the theme', [0, 1, 2].every(i => Math.abs(ld[0][0][i] - ld[1][0][i]) <= 3) && Math.abs(ld[0][1][0] - ld[1][1][0]) > 80, ld);
  await prof('premium', 'light', 'reduced'); await W(300);
  const red = await J('D.wall.pois.map(function(p){return[placeLook(p,"point").fx.form].concat(p.world.shapes.map(function(sh){return placeLook(p,"region",sh).fx.form}))})');
  ok('[draw] under Reduced every point and region look takes its quieter form (reduced or still), none full', red.every(a => a.every(f => f === 'reduced' || f === 'still')), red);
  await prof('premium', 'light');

  // ---------- [life] ----------
  await R('ui.camX=.92;ui.camZoom=1;camPaint();worldReveal();""');
  const seenRun = {}, maxAt = {};
  const sample = async (n, ms) => { let mx = 0; for (let i = 0; i < n; i++) { const s = await J('lifeNow()'); let on = 0; s.forEach(u => { if (u.loop && (u.run >= 0 || (u.trig === 'loop' && u.env > 0))) on++; if (u.run >= 0 || u.env > 0) seenRun[u.id] = 1 }); mx = Math.max(mx, on); await W(ms) } return mx };
  const mx3 = await sample(30, 200);
  ok('[life] the wall\'s uses play: the birds, the guest and the curtain, and the night facade revealed', ['ow1', 'ow2', 'tw1', 'tw2'].every(k => seenRun[k]), Object.keys(seenRun));
  ok('[life] never more loops at once than the policy\'s ' + await R('D.app.effectPolicy.loops') + ' (sampled 30 times over 6 s; at most ' + mx3 + ')', mx3 <= 3 && mx3 >= 2, mx3);
  await R('D.app.effectPolicy.loops=1;worldReveal();""'); const mx1 = await sample(20, 150); const waits = await J('lifeNow().filter(function(u){return u.waiting}).length');
  ok('[life] at a policy of 1 loop: never more than 1 at once, and a use waits for the slot', mx1 <= 1 && waits >= 1, [mx1, waits]);
  await R('D.app.effectPolicy.loops=3;""');
  await prof('premium', 'light', 'reduced'); await R('worldReveal();""'); await W(1500);
  const lr = await J('lifeNow()');
  ok('[life] Reduced: every loop is still (no run, the repeating rows and the guest hidden), the night facade shown at once', lr.filter(u => u.loop).every(u => u.form === 'still' && u.run < 0) && lr.filter(u => u.id === 'tw1')[0].env === 1, lr.map(u => [u.id, u.form, u.run, u.env]));
  await prof('premium', 'light'); await R('scopeSet("D.app.theme.motion","calm",{at:scopeBarAt(),fill:true});emit("profileChanged","test");worldReveal();""'); await W(1500);
  const lc = await J('[motionNow().calm,lifeNow()]');
  ok('[life] Calm: every loop still, the night facade (a transition) in its Calm form (as it is), playing', lc[0] === true && lc[1].filter(u => u.loop).every(u => u.form === 'still' && u.run < 0) && lc[1].filter(u => u.id === 'tw1')[0].form === 'calm' && lc[1].filter(u => u.id === 'tw1')[0].env > 0, lc[1].map(u => [u.id, u.form, u.env]));
  await R('scopeSet("D.app.theme.motion","follow",{at:scopeBarAt(),fill:true});emit("profileChanged","test");""');

  // ---------- [tap] ----------
  await R('ui.camX=.92;ui.camZoom=1.1;camPaint();if(ui.tap)tapClose();""'); await W(400);
  let tw = await page(536, 300);
  await p.mouse.click(tw.x, tw.y); await W(700);
  // the float where the wall has room, else the docked card at the foot (round M2): either way the composer's row
  const t1 = await J('[ui.tap&&ui.tap.id,(ph.querySelector(".tapc .tap-float")||ph.querySelector(".tapc .tap-docked")||{}).className,[].map.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){return b.dataset.tapact})]');
  ok('[tap] a real click on the Twin-tower church\'s point opens On tap: the composer\'s float (its recipe), Story, Guide and Save', t1[0] === 'twin_tower_church' && /\btcp\b|tap-docked/.test(t1[1] || '') && ['card', 'guide', 'save'].every(a => t1[2].includes(a)), t1);
  const sb = await p.locator('#ph .tapc .tap-row [data-tapact="card"]').first().boundingBox();
  if (sb) await p.mouse.click(sb.x + sb.width / 2, sb.y + sb.height / 2); await W(900);
  /* the card that opens is the place's own (round P10.0, call 118 d: each place a stand-in card, the Twin-tower church the square's) */
  const t2 = await J('[ui.view,ui.stop,D.card.cardCfg.openAt,ui.m&&ui.m.poi||"painting",!!ph.querySelector(".tapc"),D.wall.pois.filter(function(p){return p.id==="twin_tower_church"})[0].card]');
  ok('[tap] a real click on Story opens the card at its opening stop (' + t2[2] + '), the place\'s own card (' + t2[5] + ', P10.0 call 118 d), and On tap closes', t2[0] === 'main' && t2[1] === t2[2] && t2[1] !== 'closed' && !!t2[5] && t2[3] === t2[5] && !t2[4], t2);
  await R('setWall("lisbon");ui.camX=.92;ui.camZoom=1.1;camPaint();""'); await W(500); tw = await page(536, 300);
  await p.mouse.move(tw.x, tw.y); await p.mouse.down(); for (let i = 1; i <= 6; i++) await p.mouse.move(tw.x - i * 8, tw.y); await p.mouse.up(); await W(400);
  ok('[tap] a drag that starts on the place moves the wall and opens nothing', await R('!ui.tap'));
  tw = await page(536, 300); await p.mouse.click(tw.x, tw.y); await W(500); const e0 = await J('(function(){var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth;return{x:r.left+ph.offsetWidth*.5*q,y:r.top+ph.offsetHeight*.22*q}})()'); await p.mouse.click(e0.x, e0.y); await W(400);
  ok('[tap] a click on the empty wall closes On tap', await R('!ui.tap&&!ph.querySelector(".tapc")'));
  await R('ui.camX=.35;camPaint();""'); await W(300); const ag = await page(267, 356); await p.mouse.click(ag.x, ag.y); await W(600);
  // round L2c: W's looks are recipes of the composer: the level's Minimal a small card with chips, Floating panels Fan-out (its pulse)
  const t3 = await J('[ui.tap&&ui.tap.id,(ph.querySelector(".tapc .tap-float")||{}).className,ph.querySelectorAll(".tapc .tap-float .ts-chip").length]');
  ok('[tap] the Arched gate (its level\'s Minimal recipe) shows the composer\'s small card with its buttons as chips', t3[0] === 'arched_gate' && /tcp--b-card/.test(t3[1]) && /tcp--lk-chips/.test(t3[1]) && t3[2] > 0, t3);
  await R('D.wall.pois[2].world.tap="fan";tapPaint();""'); await W(200); const pulse = await R('!!ph.querySelector(".tapc .tap-ring--pulse")');
  await prof('premium', 'light', 'reduced'); await R('tapPaint();""'); await W(200); const rring = await J('[!!ph.querySelector(".tapc .tap-ring--pulse"),!!ph.querySelector(".tapc .tap-ring"),ph.querySelector(".tapc").className]');
  ok('[tap] a Fan-out (Floating panels) pick pulses; under Reduced its pulse becomes its ring (the gate\'s form, .fx-reduced)', pulse && !rring[0] && rring[1] && /fx-reduced/.test(rring[2]), [pulse, rring]);
  await R('D.wall.pois[2].world.tap="";tapClose();""'); await prof('premium', 'light');

  // ---------- [labels] ----------
  const PARTS = [['2.4|mk:looks', ['mk:looks', 'mk:pt', 'wl:l:pt_tiledisc', 'mk:rg', 'wl:l:rg_route', 'mk:fx', 'wl:l:mk_ripple']], ['2.2|lv:looks', ['lv:looks', 'lv:level_1']], ['3.1|wall:onwall', ['wall:onwall', 'ow:ow1']],
    ['3.3.3', ['poi:twin_tower_church', 'pl:look', 'n:3.3.5', 'pl:onwall', 'pw:tw1']], ['2.7|tap:looks', ['tap:looks', 'tapc:compose']], ['5.2|lk:looks', ['lk:looks', 'lk:k:wall-life', 'lk:l:wl_birds', 'lk:l:wl_night']]];
  const codes = await J('Object.keys(EFFECT_LABELS)');
  let bad = [], nrows = 0, forms = '';
  for (const [node, ops] of PARTS) {
    const labs = await J(`(function(){ui.m.place="twin_tower_church";ui.op={};${JSON.stringify(ops)}.forEach(function(k){ui.op[k]=true});edGoNode(${JSON.stringify(node)});${JSON.stringify(ops)}.forEach(function(k){ui.op[k]=true});renderEditor();
      var f=ed.querySelector('[data-fo="${ops[0]}"]');return f?[].map.call(f.querySelectorAll(".row > label"),function(l){return l.childNodes[0]?l.childNodes[0].textContent.trim():""}).concat([[].map.call(f.querySelectorAll(".row .ro"),function(r){return r.textContent}).join(" | ")]):null})()`);
    if (!labs) { bad.push(node + ': not drawn'); continue }
    forms += labs.pop(); nrows += labs.length;
    labs.forEach(l => { if (!l || codes.includes(l) || /^[a-z]+(_[a-z]+)+$/.test(l) || /^[a-z_]+\.[a-z_.]+$/.test(l)) bad.push(node + ': ' + l) });
  }
  ok('[labels] every row of the world\'s parts and of Library 5.2\'s Wall Life looks shows a word label (' + nrows + ' rows), never a knob\'s code name', nrows > 60 && bad.length === 0, bad.slice(0, 8));
  ok('[labels] the declared forms read in words (the night repaint\'s Reduced: "Wipe (s) 0")', /Wipe \(s\) 0/.test(forms) && !/wipe_s|dur_s|effect none/.test(forms), forms.slice(0, 300));
  await R('ui.m.place=null;""');

  // ---------- [regress] (the World Lab's tests/regress.py, ported) ----------
  const rg = await J(`(function(){var s=worldToScreen(300,200),w=worldFromScreen(s.x,s.y),sq=[[0,0],[10,0],[10,10],[0,10]],c=document.createElement("canvas");c.width=c.height=120;
    var marks=D.wall.conditions.map(function(s){return s.key}).map(function(st){var x=c.getContext("2d");x.clearRect(0,0,120,120);drawWallPoint(x,60,60,1,Object.assign({},D.wall.pois[0],{status:st}),effectResolve({look:"pt_tiledisc"}),{a:1});return c.toDataURL()});
    var p0=D.wall.pois[3],sh=p0.world.shapes[0],l=placeLevel(p0),keep=[sh.look,p0.world.region,l.region];sh.look="";p0.world.region="";l.region="";var fb=placeLookId(p0,"region",sh);sh.look=keep[0];p0.world.region=keep[1];l.region=keep[2];
    var parts=lifeUses().map(function(o){return effectResolve(o.u).o.part}).sort();
    return{inv:Math.hypot(w.x-300,w.y-200),round:wallRound(sq.map(function(q){return[q[0]*10,q[1]*10]}),true,0.5,3.8).length,
      ink:regionInk({color_mode:"accent"}).join()===WALL_ART.ink.join(),brackets:effectLooks("region").some(function(l){return l.o.line.pattern==="brackets"}),spot:effectLooks("region").some(function(l){return l.o.fill.mode==="spotlight"}),
      points:effectLooks("point").length,def:D.effects.picks.point,levels:D.wall.levels.every(function(l){return!!l.point}),marks:new Set(marks).size,fb:fb,pick:D.effects.picks.region,parts:parts}})()`);
  ok('[regress] the wall to the phone and back lands within 0.5 px (W: unproject inverts the projection)', rg.inv < 0.5, rg.inv);
  ok('[regress] corner smoothing rounds an outline (more than its 4 corners)', rg.round > 4, rg.round);
  ok('[regress] the accent ink is the wall ink, in light and dark', rg.ink);
  ok('[regress] the brackets and the spotlight region looks exist', rg.brackets && rg.spot);
  ok('[regress] five point looks, the default Glass chip; every level picks a point look', rg.points === 5 && rg.def === 'pt_glass' && rg.levels, [rg.points, rg.def, rg.levels]);
  ok('[regress] the badge marks differ per condition step, all five of the scale (call 72: a symbol each, never colour alone)', rg.marks === 5, rg.marks);
  ok('[regress] a shape with no pick, on a place and a level with none, falls back to the wall\'s default region look', rg.fb === rg.pick, [rg.fb, rg.pick]);
  /* W's six templates, each at least once (P9.1 added the palace Ships at the quay, a second agent, call 111), and P9.3's file hosts on
     the wall too (calls 114-115: the Living panel video, the sky's flow, the palace's depth layers; world/wall-hosts.js) */
  ok('[regress] the six Wall Life templates are on the wall, each at least once, and P9.3\'s hosts (video, flow, layers; calls 114-115)', JSON.stringify([...new Set(rg.parts)]) === JSON.stringify(['agent', 'flat', 'flow', 'glow', 'guest', 'hinged', 'layers', 'particles', 'repaint', 'sound', 'video']), rg.parts);
  await R('setWall("lisbon");ui.camX=.92;ui.camZoom=1;camPaint();tapOpen("domed_church");""'); await W(1600);
  const sh = await J('lifeNow().filter(function(u){return u.id==="dc1"})[0]');
  ok('[regress] the shutters open on focus (the Domed church tapped)', sh && sh.env > 0.5, sh);
  await R('tapClose();""');

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
