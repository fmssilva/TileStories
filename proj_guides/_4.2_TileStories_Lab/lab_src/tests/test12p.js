// test12p (Playwright + the installed Edge): node tests/test12p.js -> PASS/FAIL per check. Round P9.0 (call 106): the tour on the wall
// (world/world-tour.js, world/world-stage.js, world/tour-scenes.js; the rules' own Node test is test12o), by real mouse clicks and drags on
// the Lab's phone (the drag of the wall is the Lab's stand-in for moving the phone, world/wall.js; [away]'s long drags are dispatched as the
// console's scenes dispatch them, twDrag, so the palace surely leaves the screen).
// [start]  a click on the Ribeira Palace, then On tap's Tour: the card stays closed, the tour plays; the balloon beside the palace (never
//          over its marker), its string, Azu on a ledge by it (at least 64 pt, outside its box), the Mini with Rest; In the card (Guide ›
//          7.2 › In the world) opens the card as before.
// [sizes]  the hero step in the Caption (two lines at most, the words said lit; the teleprompter hidden while the balloon has them; at
//          text L the teleprompter and the step's title instead); Quick facts pinned: a Bead, each fact's chip with its leader line to its
//          part; the flip card's step out of the wall (its tile, round P9.1), with no Tile marked in the Panel (at most 60 % of the
//          screen's height, the step's element there); a click on the Bead
//          goes up one size.
// [spring] a small drag keeps the place in the dead zone: the balloon moves with the wall; a longer one: the balloon slides after the
//          phone, its string thinner; Reduce Motion: no glide (it is at its target at once).
// [away]   the palace off the screen: away only after the grace, the Bead docked at the screen's edge with its arrow, Azu at that edge; a
//          step that needs the wall (Quick facts) holds at its line's end and says where to look; back in the dead zone it ties again and
//          goes on.
// [rest]   the preview bar's Lower the phone: the rest view (the palace at its pose, the balloon still there, the tour on); Lowering the
//          phone: Pause the tour pauses it instead; the Mini's Rest and Live.
// [card]   the balloon's ⤢: the card at Half at the same step; the card's Back to the wall: the balloon again at that step.
// [kinds]  the three kinds declare their stage (Quick facts On the wall, Before / After On the wall, 3D Out of the wall); the step on the
//          Before / After plays its wipe on the wall (the step's element, its Request done there); without the palace's parts Quick facts
//          falls to the balloon and its Where line says so; the end: What next? in the balloon.
// [editor] the rows at their nodes: 7.2 In the world, 2.3 Playing, 1.5 Comfort, 3.1 The leash ("m ≈ °"), each kind's In the world and
//          each step's Where; each row with an Editor path declares its demo; the five scenes pass from Ask Azu's console.
// MUTATE=1 (or a list: start, away, card, kinds): the tour never asks for the wall; Away never comes; ⤢ does nothing; no kind declares a stage.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['start', 'away', 'card', 'kinds'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(1200);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  // the comfort clock's longest phone-up (45 s) would rest the long run below on its own: its own check sets it short, at the end of [rest]
  await R('D.app.comfort.phoneUp=900;""');
  if (MUT.includes('start')) { await R('wtCan=function(){return false};""'); console.log('MUTATION: the tour never asks for the wall'); }
  if (MUT.includes('away')) { await R('var _law=lookAwayStep;lookAwayStep=function(p,i,c){var r=_law(p,i,c);if(r.state==="away")r.state="edging";return r};""'); console.log('MUTATION: Away never comes'); }
  if (MUT.includes('card')) { await R('wtToCard=function(){};""'); console.log('MUTATION: the balloon\'s open button does nothing'); }
  if (MUT.includes('kinds')) { await R('wtKindDecl=function(){return null};""'); console.log('MUTATION: no kind declares a stage'); }
  // the phone's page point of a phone point
  const at = async (x, y) => { const r = await J('(function(){var q=ph.getBoundingClientRect();return[q.left,q.top,q.width/ph.offsetWidth]})()'); return [r[0] + x * r[2], r[1] + y * r[2]]; };
  const clickSel = async sel => { const c = await J(`(function(){var e=ph.querySelector('${sel}')||document.querySelector('${sel}');if(!e)return null;var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true; };
  // a drag of the wall by dx phone px (the page's mouse; the pan follows the moves between the press and the release)
  // a drag of the wall starts on the bare wall, under the search and over the balloon (round P9.1: the balloon above the palace
  // reaches up to the phone's upper third)
  const drag = async (dx, steps) => { const [x, y] = await at(195, 160), q = (await at(1, 0))[0] - (await at(0, 0))[0], n = steps || 8; await p.mouse.move(x, y); await p.mouse.down(); for (let i = 1; i <= n; i++) await p.mouse.move(x + dx * q * i / n, y); await p.mouse.move(x + dx * q, y); await p.mouse.up(); };
  // the preview bar's Lower the phone, clicked (the bar may sit outside this window's view)
  const lower = () => R('document.querySelector(\'[data-pt="lower"]\').click();""');
  const start = async () => {
    await R('twSetup();""'); await W(1000);
    const P = await J('(function(){var q=twPlace(),P=worldToScreen(q.pos.x,q.pos.y);return[P.x,P.y]})()'); const [x, y] = await at(P[0], P[1]); await p.mouse.click(x, y); await W(700);
    const t = await clickSel('.tapc [data-tapact="guide"]'); await W(2600); return t;
  };
  const step = async id => { await R(`(function(){var j=D.tour.guideSteps.findIndex(function(s){return s.id==="${id}"});stopSpeech();G.i=j;runStep()})();""`); await W(1800); };
  const box = sel => J(`(function(){var e=ph.querySelector('${sel}');if(!e||!e.getClientRects().length)return null;var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}})()`);
  const hit = (a, c) => !!a && !!c && a.l < c.r && c.l < a.r && a.t < c.b && c.t < a.b;

  // [start]
  const t1 = await start();
  const s1 = await J('(function(){var P=worldToScreen(395,357),r=24,az=ui.wt&&ui.wt.azu,pb=ui.wt?wtPlaceBox(twPlace()):null,a=pb?worldToScreen(pb.x0,pb.y0):null,z=pb?worldToScreen(pb.x1,pb.y1):null;return{stop:ui.stop,on:G.on,wt:!!ui.wt,mark:{l:P.x-r,t:P.y-r,r:P.x+r,b:P.y+r},azu:az,pbox:a?{l:a.x,t:a.y,r:z.x,b:z.y}:null,string:!!ph.querySelector(".wt-string path")&&ph.querySelector(".wt-string path").getAttribute("d"),rest:!!ph.querySelector(\'.gdock.h-mini [data-wt="rest"]\')}})()');
  const ball1 = await box('.wt-ball');
  const azb = s1.azu ? { l: s1.azu.x - s1.azu.size * 0.3, t: s1.azu.y - s1.azu.size * 0.8, r: s1.azu.x + s1.azu.size * 0.3, b: s1.azu.y - 4 } : null;
  ok('[start] a click on the palace, then On tap\'s Tour: the card stays closed and the tour plays on the wall; the balloon beside the palace (not over its marker), its string, Azu on a ledge (at least 64 pt, his figure outside the palace\'s box), the Mini with Rest',
    t1 && s1.stop === 'closed' && s1.on && s1.wt && !!ball1 && !hit(ball1, s1.mark) && !!s1.string && !!s1.azu && s1.azu.size >= 64 && !hit(azb, s1.pbox) && s1.rest, { s1, ball1 });
  // the rest runs on a tour on the wall: under a mutation that stops it, a section that cannot run counts red and the file still ends
  try {
  await R('twPut(0);D.guide.tourWhere="card";""'); await W(300);
  await R('twSetup();D.guide.tourWhere="card";""'); await W(1000);
  { const P = await J('(function(){var q=twPlace(),P=worldToScreen(q.pos.x,q.pos.y);return[P.x,P.y]})()'); const [x, y] = await at(P[0], P[1]); await p.mouse.click(x, y); await W(700); await clickSel('.tapc [data-tapact="guide"]'); await W(1500); }
  const inCard = await J('[ui.stop,G.on,!!ui.wt]');
  ok('[start] Where the tour plays: In the card: On tap\'s Tour opens the card and plays the tour there, as before', inCard[0] !== 'closed' && inCard[1] && !inCard[2], inCard);
  await R('twPut(0);D.guide.tourWhere="wall";""'); await W(300);

  // [sizes]
  await start(); await W(1500);
  const cap = await J('(function(){var b=ph.querySelector(".wt-ball--caption"),l=b&&b.querySelector(".wt-l"),lh=l?parseFloat(getComputedStyle(l).lineHeight):0;return{size:ui.wt.size,lines:l?Math.round(l.getBoundingClientRect().height/(ph.getBoundingClientRect().height/ph.offsetHeight)/lh):0,lit:!!(b&&b.querySelector(".tw.on")),words:wtWordsInBalloon(),tele:!!ph.querySelector(".gtele:not(.tl-out)")}})()');
  ok('[sizes] the hero step plays in the Caption: two lines at most, the word said lit, the teleprompter hidden while the balloon carries the words', cap.size === 'caption' && cap.lines >= 1 && cap.lines <= 2 && cap.lit && cap.words && !cap.tele, cap);
  await R('setProfile("text","l");""'); await W(1500);
  const capL = await J('[wtWordsInBalloon(),!!ph.querySelector(".gtele:not(.tl-out)"),!!ph.querySelector(".wt-ball .wt-title")]');
  ok('[sizes] at text L the words move to the teleprompter and the Caption shows the step\'s title (only one of the two at a time)', !capL[0] && capL[1] && capL[2], capL);
  await R('setProfile("text","m");""');
  await step('g1');
  const facts = await J('(function(){var q=twPlace(),out=[];[].forEach.call(ph.querySelectorAll(".wt-fact"),function(el){var pt=q.world.parts.filter(function(x){return x.key===el.dataset.part})[0],A=worldToScreen(pt.at.x,pt.at.y);out.push({k:el.dataset.part,at:[Math.round(A.x),Math.round(A.y)]})});var d=[].map.call(ph.querySelectorAll(".wt-leads path"),function(x){return x.getAttribute("d").split(" ").slice(0,2).map(function(v){return Math.round(parseFloat(v.replace("M","")))})});return{size:ui.wt.size,stage:ui.wt.stage.stage,facts:out,leads:d,txt:[].map.call(ph.querySelectorAll(".wt-fact .wt-fv"),function(x){return x.textContent})}})()');
  ok('[sizes] Quick facts pinned on the wall: the balloon a Bead, each fact a chip by its part, its leader line from the part\'s point (±1 px)',
    facts.size === 'bead' && facts.stage === 'wall' && facts.facts.length === 2 && facts.leads.length === 2 && facts.facts.every((f, i) => Math.abs(f.at[0] - facts.leads[i][0]) <= 1 && Math.abs(f.at[1] - facts.leads[i][1]) <= 1), facts);
  await clickSel('.wt-ball .wt-bead'); await W(400);
  const up = await J('ui.wt.size');
  ok('[sizes] a click on the Bead goes up one size (the Caption)', up === 'caption', up);
  await step('g2');
  // call 111 (round P9.1): the flip card's step plays out of the wall, its tile the step's element, the balloon a Bead; a step that asks
  // in the balloon (the quiz) takes the Panel
  const tile = await J('(function(){var st=D.tour.guideSteps[G.i],el=stepEl(st);return{size:ui.wt.size,stage:ui.wt.stage&&ui.wt.stage.stage,el:!!el&&el.matches(".wt-flip[data-flip]")}})()');
  ok('[sizes] the flip card\'s step (a Request): out of the wall, its tile the step\'s element, the balloon a Bead', tile.size === 'bead' && tile.stage === 'out' && tile.el, tile);
  // the same step where the place has no Tile marked: it asks in the balloon, the Panel
  await R('G.t12pTile=twPlace().world.parts.filter(function(q){return q.role==="tile"})[0];G.t12pTile.role="";""'); await step('g2');
  const pan = await J('(function(){var b=ph.querySelector(".wt-ball--panel"),st=D.tour.guideSteps[G.i],el=stepEl(st);return{size:ui.wt.size,h:b?b.offsetHeight:0,H:ph.offsetHeight,flip:!!(b&&b.querySelector("[data-flip]")),el:!!el&&!!b&&b.contains(el)}})()');
  await R('G.t12pTile.role="tile";""');
  ok('[sizes] with no Tile marked, the flip card\'s step (a Request) in the Panel: the block\'s compact form, at most 60 % of the screen\'s height, the step\'s element there', pan.size === 'panel' && pan.h > 0 && pan.h <= pan.H * 0.6 + 1 && pan.flip && pan.el, pan);

  // [spring]
  await step('g3');
  const b0 = await box('.wt-ball'); await drag(-40, 6); await W(500); const b1 = await box('.wt-ball'); const st1 = await J('ui.wt.look.state');
  const w0 = await J('parseFloat(ph.querySelector(".wt-string path").style.strokeWidth)');
  await drag(-130, 6); await W(1200); const st2 = await J('[ui.wt.look.state,parseFloat(ph.querySelector(".wt-string path").style.strokeWidth),+ph.querySelector(".wtour").dataset.stretch]'); const b2 = await box('.wt-ball');
  ok('[spring] a small move keeps the palace in the dead zone: the balloon moves with the wall (40 px, ±2); a longer one: the balloon slides after the phone (less than the wall\'s 130 px), its string thinner',
    st1 === 'in_view' && Math.abs((b1.l - b0.l) + 40) <= 2 && st2[0] === 'edging' && (b2.l - b1.l) > -125 && st2[1] < w0 && st2[2] > 0.05, { b0: b0.l, b1: b1.l, b2: b2.l, st1, st2, w0 });
  await drag(170, 6); await W(1000);
  await R('LAB.phone.reduce="reduce";setProfile("motion","reduced");""'); await W(400);
  await drag(-150, 4); await W(120);
  const rm = await J('(function(){var w=ui.wt;return[w.look.state,Math.round(Math.hypot(w.s.x-w.to.x,w.s.y-w.to.y)*100)/100,motionOf("travel")]})()');
  ok('[spring] Reduce Motion: no glide, the balloon at its new place at once (it fades in)', rm[0] === 'edging' && rm[1] < 0.01 && rm[2] !== 'play', rm);
  await R('LAB.phone.reduce=null;setProfile("motion","phone");""'); await drag(150, 4); await W(800);

  // [away]
  await R('twDrag(330,0,8);""'); await W(500); const early = await J('ui.wt.look.state'); await W(1100);
  const aw = await J('(function(){var d=ph.querySelector(".wt-dock"),W=ph.offsetWidth,r=d?phRect(d):null;return{state:ui.wt.look.state,dock:r?[Math.round(r.l),Math.round(r.l+r.w)]:null,arrow:!!(d&&d.querySelector(".wt-arrow")),side:wtDockSide(),azu:ui.wt.azu&&Math.round(ui.wt.azu.x),W:W}})()');
  ok('[away] the palace off the screen: not away before the grace (0.5 s), away after it: the Bead docked at the edge on the palace\'s side with its arrow, Azu at that edge',
    early !== 'away' && aw.state === 'away' && !!aw.dock && aw.arrow && (aw.side === 'right' ? aw.dock[1] > aw.W * 0.75 && aw.azu > aw.W * 0.7 : aw.dock[0] < aw.W * 0.25 && aw.azu < aw.W * 0.3), { early, aw });
  // a step that needs the wall holds at its line's end while away: back in view, Quick facts starts, then the phone moves away mid-line
  await R('twDrag(-330,0,8);""'); await W(1200);
  await R('(function(){var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g1"});stopSpeech();G.i=j;runStep()})();""'); await W(300);
  await R('twDrag(330,0,8);""');
  await p.waitForFunction(() => LAB.run('!!(ui.wt&&ui.wt.held)'), null, { timeout: 20000 }).catch(() => {});
  const held = await J('[ui.wt.held,G.waiting,G.i,(ph.querySelector(".wt-dockln")||{}).textContent||""]'); await W(1500); const held2 = await J('[G.i,ui.wt.held]');
  await R('twDrag(-330,0,8);""'); await W(1200);
  const back = await J('[ui.wt.look.state,ui.wt.held,!!ph.querySelector(".wt-ball")]');
  await p.waitForFunction(i => LAB.run('G.i') > i, held[2], { timeout: 6000 }).catch(() => {}); const went = await J('G.i');
  ok('[away] Quick facts (a step that needs the wall) holds at its line\'s end while away and says where to look ("… is just to your …"); back in the dead zone the string ties again and the tour goes on',
    held[0] === true && held[1] === true && /just to your (left|right)/.test(held[3]) && held2[0] === held[2] && back[0] === 'in_view' && back[1] === false && back[2] && went > held[2], { held, held2, back, went });

  // [rest]
  await step('g3');
  await lower(); await W(2000);
  const rs = await J('(function(){var q=twPlace(),P=worldToScreen(q.pos.x,q.pos.y);return{state:ui.wt.look.state,rest:ph.classList.contains("wt-resting"),chip:getComputedStyle(ph.querySelector(".wt-restchip")).display,x:Math.round(P.x),W:ph.offsetWidth,ball:!!ph.querySelector(".wt-ball"),on:G.on,paused:G.paused}})()');
  await lower(); await W(800); const rs2 = await J('[ui.wt.look.state,ph.classList.contains("wt-resting")]');
  ok('[rest] Lower the phone (the preview bar): the rest view, the palace at its pose in the middle, its line shown, the balloon still there, the tour going on; raised: live again',
    rs.state === 'lowered' && rs.rest && rs.chip !== 'none' && Math.abs(rs.x - rs.W / 2) < rs.W * 0.1 && rs.ball && rs.on && !rs.paused && rs2[0] !== 'lowered' && !rs2[1], { rs, rs2 });
  await R('D.app.comfort.lower="pause";""'); await lower(); await W(2000);
  const ps = await J('[ui.wt.look.state,G.paused,ph.classList.contains("wt-resting")]'); await lower(); await W(800); const ps2 = await J('[G.paused]');
  ok('[rest] Lowering the phone: Pause the tour: lowered pauses the tour (no rest view), raised resumes it', ps[0] === 'lowered' && ps[1] === true && !ps[2] && ps2[0] === false, { ps, ps2 });
  await R('D.app.comfort.lower="rest";""');
  await clickSel('.gdock [data-wt="rest"]'); await W(500); const mr = await J('[ph.classList.contains("wt-resting"),!!ph.querySelector(\'.gdock [data-wt="live"]\')]');
  await clickSel('.gdock [data-wt="live"]'); await W(500); const ml = await J('[ph.classList.contains("wt-resting")]');
  ok('[rest] the Mini\'s Rest shows the rest view at once (its button now Live); Live goes back', mr[0] && mr[1] && !ml[0], { mr, ml });
  await R('D.app.comfort.phoneUp=1;""'); await W(1300); await step('g3'); await W(300); const pu = await J('[ph.classList.contains("wt-resting"),ui.wt.rest,!!ph.querySelector(".wtour .wt-tip")]');
  await clickSel('.gdock [data-wt="live"]'); await W(400); await R('D.app.comfort.phoneUp=900;""');
  ok('[rest] the longest phone-up (here 1 s): a tip that the phone may come down, the tour staying live (call 110 d: the rest view only by lowering or Rest)', pu[0] === false && !pu[1] && pu[2] === true, pu);

  // [card]
  await step('g3'); const i0 = await J('G.i');
  await clickSel('.wt-ball [data-wt="card"]'); await W(1000);
  // round V1d: g3 opens the story page: its head carries the way back too (the card header's toggle since V1b; any page of the card)
  const c1 = await J('[ui.stop,G.on,G.i,!!ph.querySelector(\'.scr .ts-topbar [data-cw="wall"]\')]');
  await clickSel('.scr .ts-topbar [data-cw="wall"]'); await W(1000);
  const c2 = await J('[ui.stop,G.on,G.i,!!ph.querySelector(".wt-ball")]');
  ok('[card] ⤢ on the balloon: the card at Half, the tour going on there at the same step, Back to the wall over it; Back to the wall: the card closed, the balloon again at that step',
    c1[0] === 'half' && c1[1] && c1[2] === i0 && c1[3] && c2[0] === 'closed' && c2[1] && c2[2] === i0 && c2[3], { i0, c1, c2 });

  // [kinds]
  const decl = await J('["quick_facts","before_after","model_3d","story"].map(function(k){var d=wtKindDecl(k);return d?d.def:null})');
  ok('[kinds] each kind declares its stage once (src/blocks/registry.js): Quick facts On the wall, Before / After On the wall, 3D Out of the wall; any other kind none (the balloon)', JSON.stringify(decl) === JSON.stringify(['wall', 'wall', 'out', null]), decl);
  await start(); await step('g6');
  const ba = await J('(function(){var st=D.tour.guideSteps[G.i],el=stepEl(st),c=ph.querySelector(".wt-cmp");return{stage:ui.wt.stage.stage,kind:ui.wt.stage.kind,wipe:!!c&&!!c.querySelector("[data-compare]"),el:!!el&&!!c&&c.contains(el),size:ui.wt.size,req:!!G.req&&G.req.st===st}})()');
  const cmpB = await box('.wt-cmp [data-compare]');
  if (cmpB) { const [x0, y0] = await at(cmpB.l + cmpB.r * 0 + (cmpB.r - cmpB.l) * 0.5, (cmpB.t + cmpB.b) / 2); await p.mouse.move(x0, y0); await p.mouse.down(); for (let i = 1; i <= 8; i++) await p.mouse.move(x0 - (cmpB.r - cmpB.l) * 0.4 * i / 8, y0); await p.mouse.up(); await W(600); }
  const baDone = await J('!!G.req&&G.req.done==="visitor"');
  ok('[kinds] the Before / After step plays its wipe on the wall (Compare\'s tiles on the wall; the balloon a Bead); a real drag on the wall\'s wipe does the step\'s Request', ba.stage === 'wall' && ba.kind === 'before_after' && ba.wipe && ba.el && ba.size === 'bead' && ba.req && baDone, { ba, baDone });
  await R('window.__parts=twPlace().world.parts;twPlace().world.parts=[];""');
  const fell = await J('(function(){var st=D.tour.guideSteps.filter(function(s){return s.id==="g1"})[0],s=wtStageOf(st,twPlace());return[s.stage,s.fell]})()');
  await R('ui.tab="places";ui.level=9;ui.op={};renderEditor();""'); await W(300);
  const whereLine = await J('[].map.call(ed.querySelectorAll(".wt-where"),function(x){return x.textContent})');
  await R('twPlace().world.parts=window.__parts;""');
  ok('[kinds] without the palace\'s parts Quick facts falls one stage quieter, to the balloon, and its Where line says so', fell[0] === 'balloon' && fell[1] === 'wall' && whereLine.some(t => /In the balloon .*no parts marked/.test(t)), { fell, whereLine: whereLine.slice(0, 4) });
  await step('g10'); await p.waitForFunction(() => LAB.run('!!(ui.wt&&ui.wt.end)'), null, { timeout: 15000 }).catch(() => {}); await W(500);
  const end = await J('[!!ui.wt&&ui.wt.end,!!ph.querySelector(".wt-ball .wt-end"),G.on]');
  ok('[kinds] the end: the balloon becomes What next? (the tour\'s end sections)', end[0] && end[1] && !end[2], end);
  await R('twPut(0);""');

  // [editor]
  const ed1 = await J('(function(){var out={};[["guide","gt:world"],["global","tag:playing"],["app","pol:comfort"],["places","wall:leash"]].forEach(function(t){ui.tab=t[0];ui.level=9;ui.op={};ui.op[t[1]]=true;renderEditor();var f=ed.querySelector(\'[data-fo="\'+t[1]+\'"]\');out[t[1]]=f?[].map.call(f.querySelectorAll(".row"),function(r){return r.querySelector("label")?r.querySelector("label").textContent:""}):null});return out})()');
  const keys = ['D.guide.tourWhere', 'D.guide.wtSize.wall', 'D.guide.wtSize.tell', 'D.guide.wtSize.ask', 'D.app.tagPlaying.tag_comp_4.pic', 'D.app.comfort.dead', 'D.app.comfort.grace', 'D.app.comfort.tilt', 'D.app.comfort.phoneUp', 'D.app.comfort.lower', 'D.wall.standM', 'D.wall.leashM', 'D.card.blockDefs.quick_facts.stage', 'D.card.blockDefs.before_after.stage', 'D.card.blockDefs.model_3d.stage', 'D.tour.guideSteps.1.where'];
  const noDemo = await J(JSON.stringify(keys) + '.filter(function(k){return!rowDemoOf(k)})');
  ok('[editor] the rows at their nodes: Guide › 7.2 In the world (4), Marker Config › 2.3 Playing (one per tag look), App › 1.5 Comfort (5), Places › 3.1 The leash ("m ≈ °"); every row with an Editor path declares its demo',
    ed1['gt:world'] && ed1['gt:world'].length === 6 && ed1['tag:playing'] && ed1['tag:playing'].length === 5 && ed1['pol:comfort'] && ed1['pol:comfort'].length === 5 && ed1['wall:leash'] && ed1['wall:leash'].some(t => /m ≈ \d+°/.test(t)) && noDemo.length === 0, { ed1, noDemo });
  const kindRows = await J('(function(){ui.tab="card";ui.level=9;ui.op={};renderEditor();return["quick_facts","before_after","model_3d","gallery"].map(function(k){var f=ed.querySelector(\'[data-fo="bd:\'+k+\'"]\');if(!f)return null;var r=[].filter.call(f.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&/In the world/.test(l.textContent)})[0];return r?r.textContent.slice(0,40):""})})()');
  ok('[editor] Detail Card › 4.3: each kind\'s In the world row (a pick for the three kinds that declare a stage, In the balloon for the rest)', kindRows.every(x => x !== null && x !== '') && /In the balloon/.test(kindRows[3]), kindRows);
  // the five scenes from Ask Azu's console
  const sc = [];
  for (const id of ['tw_start', 'tw_leash', 'tw_away', 'tw_lower', 'tw_card']) sc.push([id].concat(await J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1]]})`)));
  ok('[editor] the five hand-test scenes pass from Ask Azu\'s console (tw_start, tw_leash, tw_away, tw_lower, tw_card)', sc.every(x => x[1] === true), sc);
  } catch (e) { ok('the run reached its end (a section stopped: ' + String(e.message).slice(0, 120) + ')', false); }
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
