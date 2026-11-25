// test12k (Playwright + the installed Edge): node tests/test12k.js -> PASS/FAIL per check. A livelier Azu's foundation (P8.0,
// _3.9_Azu_Alive_Study.md §4-§7): the gesture library and the director, the look-at and the lean on the 3D models, the live 3D Azu in the
// tips, Guide › 7.1 The mascot › Gestures; by real starts of the tour, real taps on the phone and real clicks on the Editor.
// [director] the director's rules (mascot/director.js), each read from its own decision ("gesture.decided", G.gs.log): one moving thing at
//            a time (the tour's point replaces its wave; a wave asked while the point plays is skipped); the reading lock (a muted tour:
//            the wave waits, the point still plays); the budget (the wave twice a place) and the cooldown (20 s); a real touch on the phone
//            cancels the gesture in play; Calm and Reduce Motion give the record's own form (the look's Calm clamp 20°, the still under
//            Reduce Motion); the liveliness' gain (Calm: the look × 0.6, the wave once a place, 40 s); one event per decision.
// [look]     the look-at and the lean on the explorer and on the soldier (its Mixamo bones read from its GLB): the head bone's turn,
//            measured on the bone against its clip pose, points at the target (its angle from the head's point, within 0.5°; clamped
//            at 30° / 25°), the body's lean likewise (half the turn, at most 12°); layered on the clip (the clip moves under a held
//            turn); eased under Follow, set at once under Reduce Motion and not following a target that moves; the liveliness' gain
//            applied once: with the mascot Calm the turn and the lean are 0.6 x Lively's for a near target and a far (clamped) one.
// [host]     the one live canvas: in the tip's figure while a tip shows on the wall (its still hidden, the figure looking at the tip's
//            target), the still on the hero's row, in the tour's figure during a tour (no ✦ Azu then); never two hosts at once.
// [editor]   Guide › 7.1 The mascot › Gestures by real clicks: its sixteen gestures (P8.1's three placement records, P8.2's celebrate, shrug and whisper, P8.3's remind, come closer, knock, weight shift and look around among them), each with its family and ▶; Look at's rows (the two Calms
//            named apart: "At the motion level Calm" in each gesture, "When the mascot is Calm (liveliness)" once above them); Wave's ▶
//            plays it through the director (its decision, demo, and the 3D model's wave clip); a passive signal matching the state
//            (Under Reduce Motion on, then gone). Each click waits for the Editor's draw to settle first, and each read for the
//            foldout's own toggle (recorded in ui.op) and its drawn body, never a fixed time.
// [wave]     (call 102 c) the tour's wave arrives with its words: muted, it is decided before the first step's words show and plays;
//            after it the reading rule holds (a gesture asked then waits).
// [size]     (call 102 b) an Expression gesture grows the figure to 1.25 about its feet, eased in and back after it (measured on the
//            figure as it shows, each frame); 1.1 at the motion level Calm and with the mascot Calm; none under Reduce Motion; the
//            tour's point never grows; the grown figure covers no word (else it was not grown, and says why).
// MUTATE=1 (or a list of the sections): each rule removed from the director, the wave not arriving with its words, the growth cut, the look's depth made huge and the gain applied twice, the
// tip's figure left out of the hosts, the ▶ and the signals cut off: each turns its section red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['director', 'look', 'host', 'editor', 'wave', 'size'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const until = async (cond, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await R(cond)) return true; await W(100) } return false };
  /* a rule of the director taken out of its source (the mutation): the line that names it removed */
  const cut = (fn, re) => R(`${fn}=eval("("+${fn}.toString().replace(${re},"")+")");""`);
  const base = (o) => `ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();gdStop("test");D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=${o && o.mute ? 'true' : 'false'};P.introSeen=true;P.profile.motion="${o && o.reduce ? 'reduced' : 'phone'}";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;D.app.theme.motion=scopeFull("D.app.theme.motion","${o && o.calm ? 'calm' : 'follow'}");P.profile.audience="${o && o.aud || 'fun'}";D.guide.life="${o && o.life || 'lively'}";D.guide.mascot=true;D.guide.gbtn="both";D.guide.panel="dock";emit("profileChanged","motion");gestureReset();`;
  const tour = 'goScreen("main");if(ui.stop==="closed")sheetTo("half");renderPhone(false);startTour();""';
  const log = () => J('G.gs.log.map(function(e){return e.id+":"+e.act+":"+e.why+(e.demo?":demo":"")})');
  await R('window.__ev=[];on("gesture.decided",function(e){window.__ev.push(e.id+":"+e.act)});""');
  /* the 3D model drawn (the explorer) before anything moves */
  await R(base() + 'D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");' + tour);
  const loaded = await until('Azu3D.state().ready&&Azu3D.state().model==="explorer"&&!!Azu3D.canvas()&&Azu3D.canvas().isConnected', 60000);
  ok('[setup] the explorer drawn live in the tour\'s figure', loaded, await J('{ready:Azu3D.state().ready,model:Azu3D.state().model,err:Azu3D.state().err}'));

  // ---------- [director] ----------
  const MD = MUT.includes('director');
  if (MD) await cut('gestureRule', '/if\\(g\\.family!=="placement"&&c&&c\\.id!==g\\.id&&c\\.rank>=g\\.rank\\)[^;]*;/');
  await R(base() + tour); await until('G.gs.log.some(function(e){return e.id==="point"&&e.act==="play"})', 15000);
  const one = await log(), oneAsk = await J('gesturePlay("wave")');
  ok('[director] one moving thing at a time: the tour\'s start waves, its point replaces the wave ("replaced by Point"), and a wave asked while the point plays is skipped ("one moving thing at a time: Point is playing")',
    one[0] === 'wave:play:' && one.indexOf('wave:cancel:replaced by Point') > 0 && one.indexOf('point:play:') > one.indexOf('wave:cancel:replaced by Point') && !oneAsk.ok && /^one moving thing at a time: Point is playing$/.test(oneAsk.why), { one, oneAsk: oneAsk.why });
  if (MD) await cut('gestureRule', '/if\\(!s\\.demo&&!b\\.reading&&s\\.reading\\.on\\)[^;]*;/');
  await R(base({ mute: true }) + tour); await until('G.gs.log.some(function(e){return e.id==="point"&&e.act==="play"})', 15000);
  /* (call 102 c: the tour's wave arrives with its words, so it plays muted too: [wave] below; a gesture asked while the muted words are
     read, think, waits) */
  const rdAsk = await J('gesturePlay("think")'), rd = await log();
  ok('[director] nothing moves while the visitor reads but pointing: in a muted tour a gesture that does not arrive with its words (think) is skipped ("the visitor reads (the tour\'s words, muted)"), its point plays',
    !rdAsk.ok && rdAsk.why === 'the visitor reads (the tour\'s words, muted)' && rd.indexOf('think:skip:the visitor reads (the tour\'s words, muted)') >= 0 && rd.indexOf('point:play:') >= 0 && rd.every(e => !/^think:play/.test(e)), { rdAsk: rdAsk.why, rd });
  if (MD) { await cut('gestureRule', '/if\\(!s\\.demo&&b\\.place&&s\\.count>=b\\.place\\)[^;]*;/'); await cut('gestureRule', '/if\\(!s\\.demo&&b\\.cooldown_s&&s\\.now-s\\.lastAt<b\\.cooldown_s\\*1000\\)[^;]*;/'); }
  /* the same place, four starts: the second within the cooldown, the third after it, the fourth over the budget */
  const restart = async (back) => { await R('stopTour();' + (back ? 'if(G.gs.last.wave!=null)G.gs.last.wave-=' + back + ';' : '') + tour); await W(250) };
  await R(base() + tour); await W(250); await restart(0); await restart(21000); await restart(21000);
  const bud = (await log()).filter(e => /^wave:(play|skip)/.test(e));
  ok('[director] the budget and the cooldown, at one place: wave plays, then waits its cooldown ("its cooldown: 20 s"), plays again after it, then waits its budget ("its budget: 2 at this place")',
    bud.join('|') === 'wave:play:|wave:skip:its cooldown: 20 s|wave:play:|wave:skip:its budget: 2 at this place', bud);
  if (MD) await R('gestureCancel=function(){};""');
  await R(base() + tour); await W(300); await R('pauseTour();gestureEnd("point","test");gesturePlay("wave",{demo:true});""');
  const box = await p.evaluate(() => { const r = document.getElementById('ph').getBoundingClientRect(); return { l: r.left, t: r.top, q: r.height / document.getElementById('ph').offsetHeight } });
  await p.mouse.move(box.l + 120 * box.q, box.t + 200 * box.q); await p.mouse.down(); await p.mouse.up(); await W(200);
  const tc = await log(), tcNow = await J('!!gestureNow()');
  ok('[director] a real touch on the phone cancels the gesture in play (the ▶\'s wave: "a touch on the phone"; nothing in play after it)', tc.indexOf('wave:cancel:a touch on the phone:demo') >= 0 && !tcNow, { tc: tc.slice(-4), tcNow });
  if (MD) await R('gestureMay=eval("("+gestureMay.toString().replace("effectResolve({look:id})","null")+")");""');
  await R(base({ calm: true })); const calm = await J('[gestureMay("look").form,gestureMay("look").o.yaw_deg,gestureMay("look").o.pitch_deg,gestureMay("wave").form]');
  await R(base({ reduce: true })); const red = await J('[gestureMay("look").form,gestureMay("wave").form,gestureMay("wave").why]');
  await R(base()); const fol = await J('[gestureMay("look").form,gestureMay("look").o.yaw_deg]');
  ok('[director] Calm and Reduce Motion give the record\'s own form (the effects library\'s gate): at Calm the look clamps at 20° / 15°, the wave as it is; under Reduce Motion both are their still ("Reduce Motion: the 3D model stands still: no wave"); at Follow the look is full at 30°',
    calm.join() === 'calm,20,15,calm' && red[0] === 'still' && red[1] === 'still' && /^Reduce Motion: the 3D model stands still: no wave$/.test(red[2]) && fol.join() === 'full,30', { calm, red, fol });
  if (MD) await R('gestureGainFor=function(){return{size:1,often:1}};""');
  await R(base({ aud: 'expert', life: 'calm' }) + tour); await W(400); await R('stopTour();G.gs.last.wave-=41000;' + tour); await W(300);
  const gain = await J('{life:guideLife(),look:gestureMay("look").o.yaw_deg,lean:gestureMay("lean").o.lean_deg,b:gestureBudgetFor(gestureOf("wave"),gestureGainFor(guideLife())),log:G.gs.log.filter(function(e){return e.id==="wave"&&e.act!=="cancel"}).map(function(e){return e.act+":"+e.why})}');
  const evs = await J('{ev:window.__ev.slice(-G.gs.log.length),log:G.gs.log.map(function(e){return e.id+":"+e.act})}');
  await R(base({ aud: 'fun' })); const lively = await J('{life:guideLife(),look:gestureMay("look").o.yaw_deg}');
  ok('[director] the liveliness\' gain: Expert with the mascot Calm turns at most 18° (30 × 0.6), leans 7.2°, waves once a place every 40 s (the second start: "its budget: 1 at this place"); Fun (Lively) 30°',
    gain.life === 'calm' && Math.abs(gain.look - 18) < 1e-9 && Math.abs(gain.lean - 7.2) < 1e-9 && gain.b.place === 1 && gain.b.cooldown_s === 40 && gain.log.join('|') === 'play:|skip:its budget: 1 at this place' && lively.life === 'lively' && lively.look === 30, { gain, lively });
  ok('[director] one "gesture.decided" event per decision: the events heard since the last reset are the log, in order', evs.log.length >= 3 && evs.ev.join() === evs.log.join(), { ev: evs.ev, log: evs.log });
  tsec('director');
  if (MD) { await p.reload(); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(800); await R('window.__ev=[];""') }

  // ---------- [look] ----------
  if (MUT.includes('look')) await R('AZ3D_LOOK_Z=1e6;""');
  const look = async (dx, dy, wait) => { await R(`(function(){var c=Azu3D.canvas(),r=gdPR(c);G.gs.tap=null;G.gs.demo={x:(r.l+r.r)/2+(${dx}),y:r.t+(r.b-r.t)*AZ3D_HEAD_Y+(${dy}),at:performance.now(),ms:1e9}})();""`); await W(wait == null ? 1000 : wait);
    return J('{aim:Azu3D.aim(),look:Azu3D.look()}') };
  const exp = (dx, dy) => { const d = 180 / Math.PI, yaw = Math.atan2(dx, 140) * d, pitch = Math.atan2(-dy, 140) * d, c = (v, m) => Math.max(-m, Math.min(m, v)); return { yaw: c(yaw, 30), pitch: c(pitch, 25), lean: c(yaw * 0.5, 12) } };
  const near = (a, e) => a && Math.abs(a.yaw - e.yaw) < 0.5 && Math.abs(a.pitch - e.pitch) < 0.5 && Math.abs(a.lean - e.lean) < 0.5;
  for (const model of ['explorer', 'soldier']) {
    await R(base() + `D.guide.azuModel=scopeFull("D.guide.azuModel","${model}");` + tour); await R('pauseTour();""');
    await until(`Azu3D.state().model==="${model}"&&!!Azu3D.canvas()&&Azu3D.canvas().isConnected&&!!Azu3D.state().bones`, 60000); await W(600);
    const bones = await J('Azu3D.state().bones'), cases = [[-150, 0], [150, 0], [0, -150], [-40, 0], [60, 90]], got = [];
    for (const [dx, dy] of cases) { const r = await look(dx, dy); got.push({ d: [dx, dy], aim: r.aim && { yaw: +r.aim.yaw.toFixed(2), pitch: +r.aim.pitch.toFixed(2), lean: +(r.aim.lean || 0).toFixed(2) }, exp: exp(dx, dy) }) }
    const wantBones = model === 'soldier' ? { head: 'mixamorigHead', body: 'mixamorigSpine' } : { head: 'head', body: 'body' };
    ok(`[look] ${model}: its head and body bones read from its GLB (${wantBones.head}, ${wantBones.body}); the head bone's turn, measured on the bone against its clip pose, points at each target (left, right, above, near, below right) within 0.5°, clamped at 30° and 25°; the body leans half the turn, at most 12°`,
      bones.head === wantBones.head && bones.body === wantBones.body && got.every(g => near(g.aim, g.exp)), { bones, got });
  }
  /* layered on the clip: a held turn while the clip moves the head under it */
  await look(-150, 0); const l1 = await J('Azu3D.aim()'); await W(450); const l2 = await J('Azu3D.aim()');
  ok('[look] layered on the clip: the clip still moves the head (its pose differs 450 ms apart) while the turn on it holds at its target (within 0.5°)',
    l1.clip.join() !== l2.clip.join() && Math.abs(l1.yaw + 30) < 0.5 && Math.abs(l2.yaw + 30) < 0.5, { c1: l1.clip.map(v => +v.toFixed(4)), c2: l2.clip.map(v => +v.toFixed(4)), y: [l1.yaw, l2.yaw] });
  const f0 = await look(150, 0, 60), f1 = await look(150, 0, 1000);
  await R('P.profile.motion="reduced";emit("profileChanged","motion");""'); await look(0, 0, 400);
  const r0 = await look(-150, 0, 60);
  await R('G.gs.demo.x+=120;""'); await W(500); const r1 = await J('Azu3D.look()');
  ok('[look] eased under Follow (60 ms after a new target the head is still on its way, 1 s after it is there); under Reduce Motion set at once (60 ms after: at its target) and kept while the target moves (no follow)',
    Math.abs(f0.look.yaw - f0.look.to.yaw) > 1 && Math.abs(f1.look.yaw - 30) < 0.5 && r0.look.to.form === 'still' && Math.abs(r0.look.yaw - r0.look.to.yaw) < 0.01 && Math.abs(r0.look.yaw + 30) < 0.5 && Math.abs(r1.yaw - r0.look.yaw) < 0.01 && Math.abs(r1.to.yaw - r0.look.yaw) > 1,
    { f0: [f0.look.yaw, f0.look.to.yaw], f1: f1.look.yaw, r0: [r0.look.yaw, r0.look.to.yaw, r0.look.to.form], r1: [r1.yaw, r1.to.yaw] });
  await R('G.gs.demo=null;P.profile.motion="phone";emit("profileChanged","motion");stopTour();""');
  /* the liveliness' gain, once: the target's angles (Azu3D.look().to, az3dAim's) for a near target and a far one, Lively then Calm */
  if (MUT.includes('look')) await R('az3dAim=eval("("+az3dAim.toString().replace("ry*gl.gain.size","ry*gl.gain.size*gl.gain.size")+")");""');
  const gainTo = async (o) => { await R(base(o) + 'D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");' + tour); await R('pauseTour();""');
    await until('Azu3D.state().model==="explorer"&&!!Azu3D.canvas()&&Azu3D.canvas().isConnected', 60000); const out = [];
    for (const dx of [-40, -150]) { const r = await look(dx, 0, 300); out.push({ yaw: +r.look.to.yaw.toFixed(3), lean: +r.look.to.lean.toFixed(3), life: await R('guideLife()') }) } return out };
  const lv = await gainTo({ aud: 'fun' }), cm = await gainTo({ aud: 'expert', life: 'calm' });
  ok('[look] the liveliness\' gain applied once: with the mascot Calm the head\'s turn and the body\'s lean are 0.6 x Lively\'s, for a near target (no clamp) and a far one (clamped: 18° = 0.6 x 30°)',
    lv.every(x => x.life === 'lively') && cm.every(x => x.life === 'calm') && Math.abs(lv[0].yaw) > 5 && Math.abs(lv[1].yaw + 30) < 0.01 &&
    lv.every((x, i) => Math.abs(cm[i].yaw - 0.6 * x.yaw) < 0.01 && Math.abs(cm[i].lean - 0.6 * x.lean) < 0.01), { lively: lv, calm: cm });
  await R('G.gs.demo=null;stopTour();""');
  tsec('look');

  // ---------- [host] ----------
  if (MUT.includes('host')) await R('az3dHost=function(){return ph.querySelector(".azwalker")||ph.querySelector(".azpeek-in")||ph.querySelector(".mascot")};""');
  await R(base() + 'D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");D.guidance.on=true;D.guidance.items.gbhint.on=false;gdGroupById("inview").on=false;D.guidance.pace=scopeFull("D.guidance.pace",5);G.gd.demo=false;gdChip(null);setOverlay("ask",false);setOverlay("menu",false);setWall("ribeira");ui.camX=0.5;ui.view="main";ui.stop="closed";renderPhone(false);G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.movedAt=null;G.gd.onWall=false;gdAdvance(250);var t0=gdNow();while(gdNow()-t0<40000){gdAdvance(250);if(G.gd.cur&&G.gd.cur.item.id==="tapmarker")break}""');
  await until('!!G.gd.cur&&!!G.gd.az&&!!Azu3D.canvas()&&!!Azu3D.canvas().closest(".azfab")', 8000); await W(1200);
  const tip = await J('(function(){var a=ph.querySelector(".azfab"),s=a&&a.querySelector(".azstill"),c=Azu3D.canvas();return{tip:G.gd.cur&&G.gd.cur.item.id,inFab:!!(c&&c.closest(".azfab")),still:s?getComputedStyle(s).display:"none",canvases:document.querySelectorAll("canvas.az3d").length,mascot:!!ph.querySelector(".mascot"),src:Azu3D.look().to&&Azu3D.look().to.src,fig:(function(){var F=gdFigure(a),r=gdPR(c);return[Math.round(F.t-r.t),Math.round(F.b-r.b)]})()}})()');
  ok('[host] a tip on the wall (Tap here.): the live canvas is the tip\'s figure (its still hidden, one canvas on the page, no tour figure), the head looking at the tip\'s target, and the tip\'s figure measured from the canvas\'s own pixels (inside its box)',
    tip.tip === 'tapmarker' && tip.inFab && tip.still === 'none' && tip.canvases === 1 && !tip.mascot && tip.src === 'tip' && tip.fig[0] > 0 && tip.fig[1] < 0, tip);
  await R('gdStop("test");D.guidance.on=false;setWall("ribeira");ui.view="main";ui.stop="half";goScreen("main",{stop:"half",reset:true});renderPhone(false);""'); await W(800);
  const hero = await J('(function(){var h=ph.querySelector(".hsazu");return{row:!!h,still:!!(h&&h.querySelector("img.azstill")),live:!!(h&&h.querySelector("canvas"))}})()');
  await R(tour); const seen = []; for (let i = 0; i < 20; i++) { seen.push(await J('[!!ph.querySelector(".mascot"),!!ph.querySelector(".azfab"),document.querySelectorAll("canvas.az3d").length,!!(Azu3D.canvas()&&Azu3D.canvas().closest(".mascot"))]')); await W(100) }
  ok('[host] the hero\'s row keeps the still (Azu does not act there); during the tour the canvas is the tour\'s figure, never with the ✦\'s Azu, one canvas (20 samples over 2 s)',
    hero.row && hero.still && !hero.live && seen.every(s => !(s[0] && s[1]) && s[2] === 1) && seen.slice(-5).every(s => s[3]), { hero, seen: seen.filter((s, i) => i % 4 === 0) });
  await R('stopTour();""');
  tsec('host');

  // ---------- [editor] ----------
  if (MUT.includes('editor')) await R('gsDemo=function(){};gestureSignals=function(){return[]};""');
  /* a click waits for the Editor's draw to settle (no draw asked, the last one over 200 ms ago: a toggle within 150 ms of a draw is the
     draw's own, editor/shell.js edQuiet); a read waits for the foldout's toggle recorded (ui.op) and its body drawn */
  const settled = () => until('!edLaterT&&performance.now()-lastRender>200', 10000);
  const openFo = async (id, drawn) => { await settled(); await p.click(`[data-fo="${id}"] > summary`); return until(`ui.op[${JSON.stringify(id)}]===true&&!!document.querySelector(${JSON.stringify(drawn)})`, 15000) };
  await R(base() + 'goScreen("main");renderPhone(false);ui.tab="guide";ui.op={};ui.op["7.1"]=true;renderEditor();""');
  const o1 = await openFo('gt:gestures', '[data-fo="gt:gestures"][open] [data-fo="gs:think"] > summary [data-gsplay]');
  const rows = await J('[].map.call(document.querySelectorAll("[data-fo=\\"gt:gestures\\"] [data-fo^=\\"gs:\\"] > summary"),function(s){return s.textContent.replace(/\\s+/g," ").trim()+"|"+!!s.querySelector("[data-gsplay]")})');
  const o2 = await openFo('gs:look', '[data-fo="gs:look"][open] > .inner > .row');
  const lrows = await J('[].map.call(document.querySelectorAll("[data-fo=\\"gs:look\\"] > .inner > .row > label"),function(l){return l.textContent.trim()})');
  const gainRow = await J('[].map.call(document.querySelectorAll("[data-fo=\\"gt:gestures\\"] > .inner > .row > label"),function(l){return l.textContent.trim()})');
  ok('[editor] Guide › 7.1 › Gestures opens on a real click: its sixteen gestures, each a line with its family and a ▶ (Look at, Lean, Lean on the edge, Sit on a block\'s edge, Hop over a block, Point, Wave, Think, Celebrate, Shrug, Whisper; then Remind, Come closer, Knock on the glass, Weight shift, Look around); Look at opened shows what it does, its clamps, its form at the motion level Calm and under Reduce Motion, its budget and its Unity key; the liveliness\' gain once above them, named apart from the motion level',
    o1 && o2 && rows.length === 16 && ['Remind · Attention', 'Come closer · Attention', 'Knock on the glass · Attention', 'Weight shift · Idle', 'Look around · Idle'].every((t, i) => rows[11 + i].indexOf(t) === 0 && /\|true$/.test(rows[11 + i])) && ['Look at · Placement', 'Lean · Placement', 'Lean on the edge · Placement', "Sit on a block's edge · Placement", 'Hop over a block · Placement', 'Point · Expression', 'Wave · Expression', 'Think · Expression', 'Celebrate · Expression', 'Shrug · Expression', 'Whisper · Expression'].every((t, i) => rows[i].indexOf(t) === 0 && /\|true$/.test(rows[i])) &&
    ['What it does', 'Turn left or right (°)', 'Turn up or down (°)', 'At the motion level Calm: turn (°)', 'Under Reduce Motion', 'Budget', 'Unity'].every(t => lrows.indexOf(t) >= 0) &&
    gainRow.indexOf('When the mascot is Calm (liveliness)') >= 0 && !lrows.concat(gainRow).some(t => /^Under Calm|Calm's gain/.test(t)), { o1, o2, rows, lrows, gainRow });
  await R(tour); await W(300); await R('pauseTour();gestureEnd("point","test");G.gs.log=[];""');
  await p.click('[data-gsplay="wave"]'); await W(700);
  const play = await J('{log:G.gs.log.map(function(e){return e.id+":"+e.act+(e.demo?":demo":"")}),clip:Azu3D.state().clip}');
  ok('[editor] Wave\'s ▶ (a real click) plays it through the director (its decision: played, demo) and the guide\'s 3D Azu plays its wave clip', play.log.indexOf('wave:play:demo') >= 0 && play.clip === 'wave', play);
  await R('P.profile.motion="reduced";emit("profileChanged","motion");renderEditor();""'); await W(300);
  const sOn = await J('[].map.call(document.querySelectorAll("[data-gssig=\\"wave\\"]"),function(e){return e.textContent+"|"+e.title})');
  await R('P.profile.motion="phone";emit("profileChanged","motion");renderEditor();""'); await W(300);
  const sOff = await J('[].map.call(document.querySelectorAll("[data-gssig=\\"wave\\"]"),function(e){return e.textContent+"|"+e.title})');
  ok('[editor] the passive signal matches the state, with no click: under Reduce Motion Wave\'s collapsed line carries "Reduce Motion: still" (its sentence: "Under Reduce Motion (the visitor): the 3D model stands still: no wave."); back on the phone\'s motion, no such mark',
    sOn.indexOf('Reduce Motion: still|Under Reduce Motion (the visitor): the 3D model stands still: no wave.') >= 0 && sOff.every(t => !/Reduce Motion/.test(t)), { sOn, sOff });
  await R('stopTour();""');
  tsec('editor');

  // ---------- [wave] (call 102 c) ----------
  if (MUT.includes('wave')) await R('var _gp=gesturePlay;gesturePlay=function(id,ctx){if(id==="wave"&&ctx&&ctx.arrive){setTimeout(function(){_gp("wave")},0);return{ok:false}}return _gp(id,ctx)};""');
  await R(base({ mute: true }) + 'window.__wv=[];on("runStep.before",function(){window.__wv.push("words:"+G.i)});on("gesture.decided",function(e){if(e.id==="wave")window.__wv.push("wave:"+e.act)});' + tour);
  await until('G.gs.log.some(function(e){return e.id==="point"&&e.act==="play"})||window.__wv.length>3', 15000);
  const wv = await J('window.__wv.slice(0,4)'), wvLog = await log(), wvAsk = await J('(function(){var d=gestureMay("think");return{ok:d.ok,why:d.why}})()');
  ok('[wave] the tour starts muted (the voice off): its wave is decided before its first words show and plays (it arrives with its words, as a tip\'s gesture does); after it the reading rule holds (think asked then: "the visitor reads (the tour\'s words, muted)")',
    wv[0] === 'wave:play' && wv[1] === 'words:0' && wvLog[0] === 'wave:play:' && !wvAsk.ok && wvAsk.why === 'the visitor reads (the tour\'s words, muted)', { wv, wvLog: wvLog.slice(0, 4), wvAsk });
  await R('stopTour();""');
  tsec('wave');

  // ---------- [size] (call 102 b) ----------
  if (MUT.includes('size')) await R('expGrowOf=function(){return{k:1,why:"cut"}};""');
  /* the shrug's ▶ on the paused tour's figure; the figure as it shows (its opaque pixels) each frame: the scale, its feet */
  const grow = async (o, id) => {
    await R(base(o) + tour); await W(400); await R('pauseTour();gestureEnd("point","test");""'); await W(500);
    const f0 = await J('(function(){var F=gdFigure(ph.querySelector(".mascot")),C=gdPR(Azu3D.canvas());return{x:(C.l+C.r)/2,b:F.b,h:F.b-F.t}})()');
    await R(`G.gs.grows=[];gsDemo("${id || 'shrug'}");""`);
    const fr = []; const t = Date.now(); while (Date.now() - t < 2600) { fr.push(await J('(function(){var c=Azu3D.canvas(),F=gdFigure(ph.querySelector(".mascot")),C=gdPR(c);return{s:parseFloat(getComputedStyle(c).scale)||1,g:Azu3D.stance().grow,x:(C.l+C.r)/2,b:F.b,h:F.b-F.t,t:Math.round(performance.now()),inPlay:!!gestureNow()}})()')); await W(60) }
    await W(1200); const end = await J('[parseFloat(getComputedStyle(Azu3D.canvas()).scale)||1,Azu3D.stance().grow,G.gs.grows.slice(-1)[0]||null]');
    return { f0, fr, end, top: Math.max(...fr.map(f => f.s)), mid: fr.filter(f => f.s > 1.02 && f.s < (o && o.calm ? 1.09 : 1.23)).length };
  };
  const gl = await grow();
  const atTop = gl.fr.filter(f => f.s > 1.24), feet = atTop.map(f => [Math.round(f.x - gl.f0.x), Math.round(f.b - gl.f0.b)]);
  ok('[size] an Expression gesture grows the figure (the shrug\'s ▶ on the tour\'s figure, Lively, Follow): to 1.25 (64 to 80 px), eased in (frames between 1 and 1.25), about its feet (the figure\'s bottom within 2 px of before, its canvas\' middle where it was: the pose may change the figure\'s width), back to 1 after it',
    gl.top >= 1.245 && gl.top <= 1.25 && gl.mid >= 1 && atTop.length > 0 && feet.every(d => Math.abs(d[0]) <= 2 && Math.abs(d[1]) <= 2) && atTop.every(f => Math.abs(f.h / gl.f0.h - 1.25) < 0.06) && gl.end[0] === 1 && gl.end[1] === 1 && gl.end[2] && gl.end[2].k === 1.25, { top: gl.top, mid: gl.mid, feet: feet.slice(0, 4), h: [gl.f0.h, atTop[0] && atTop[0].h], end: gl.end });
  const gc = await grow({ calm: true }), gx = await grow({ aud: 'expert', life: 'calm' }), gr = await grow({ reduce: true });
  ok('[size] at the motion level Calm it grows to 1.1; with the mascot Calm (Expert, liveliness) to 1.1; under Reduce Motion it does not grow (its still pose, the scale 1 on every frame)',
    Math.abs(gc.top - 1.1) < 0.005 && Math.abs(gx.top - 1.1) < 0.005 && gr.top === 1 && gr.end[2] && gr.end[2].why === 'Reduce Motion: no growth', { calm: gc.top, expert: gx.top, reduce: [gr.top, gr.end[2]] });
  /* the tour's point never grows (it lasts the whole step); the grown figure covers no word (measured as it shows) */
  await R(base() + tour); await until('gestureIn("point")', 15000); await W(900);
  const pt = await J('[gestureIn("point"),Azu3D.stance().grow,parseFloat(getComputedStyle(Azu3D.canvas()).scale)||1]');
  await R('pauseTour();gestureEnd("point","test");G.gs.grows=[];gsDemo("celebrate");""'); await until('Azu3D.stance().grow>1.24||(G.gs.grows[0]&&G.gs.grows[0].k===1)', 3000);
  const cw = await J('(function(){var m=ph.querySelector(".mascot"),F=gdFigure(m),st=D.tour.guideSteps[G.i],a=0;wordBoxes(stepEl(st)).forEach(function(w){a+=gdOver(F,w)});return{g:Azu3D.stance().grow,dec:G.gs.grows[0]||null,px:Math.round(a)}})()');
  ok('[size] the tour\'s point never grows (held the whole step); the grown figure (celebrate\'s ▶) covers no word as it shows, else it was not grown and its decision says why',
    pt[0] && pt[1] === 1 && pt[2] === 1 && cw.dec && (cw.dec.k === 1.25 ? cw.px === 0 : /would cover/.test(cw.dec.why)), { pt, cw });
  /* how often it does not grow on the Ribeira Palace's tour: a shrug (its ▶) at each step once it has landed, the decision read */
  await R(base() + tour); const nSteps = await R('D.tour.guideSteps.length'), per = [];
  for (let i = 0; i < nSteps; i++) {
    await R(`stopSpeech();G.paused=false;G.i=${i};runStep();""`); await until('G.on&&TS.landedAt>=(G.stepAt||0)&&!TS.tw&&performance.now()-TS.landedAt>900', 8000);
    await R('pauseTour();gestureEnd("point","test");gestureCancel("test");G.gs.grows=[];gsDemo("shrug");""'); await W(250);
    per.push(await J('(function(){var g=G.gs.grows[0];return g?D.tour.guideSteps[G.i].id+":"+g.k+(g.why?":"+g.why:""):D.tour.guideSteps[G.i].id+":none"})()')); await R('gestureCancel("test");""');
  }
  const notGrown = per.filter(x => /:1:/.test(x)).length;
  console.log('INFO the Ribeira Palace\'s tour: ' + notGrown + ' of ' + per.length + ' steps leave no room to grow: ' + JSON.stringify(per));
  ok('[size] on the Ribeira Palace\'s tour (a shrug at each step, landed): each decision grows to 1.25 or, where the grown figure would cover words, stays at 64 px and says so',
    per.length === nSteps && per.every(x => /:1\.25$/.test(x) || /:1:the grown figure would cover \d+ word box/.test(x)) && notGrown < per.length, { notGrown, per });
  await R('stopTour();""');
  tsec('size');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1) });
