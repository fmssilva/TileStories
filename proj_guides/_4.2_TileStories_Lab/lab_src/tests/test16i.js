// test16i (Playwright + the installed Edge, about 2 min): node tests/test16i.js -> PASS/FAIL per check. Round V7f2, the AR screen part 2: the
// world's classes and the wall panel (world/world.js WORLD_DEF, D.wall.world, worldClassOf, worldBand, worldSizeFrac, worldTurn, WORLD_LADDER; world/wall-panel.js;
// world/card-wall.js the tablet; card/mini-player.js Back to its place; world/on-tap.js as the panel's content).
// [band]    one band: the old bands are gone; the Mini and the guide's panel bound it; with the guide's panel open no name placed meets it
//           and every marker under it hides.
// [solver]  one solver: On tap's float and the tablet both place through wpSpotSolve (the old solvers gone).
// [size]    the V9 table: 0.8 m 60 %, 1 m 48 %, 1.5 m 32 %, 2.4 m and 3 m 20 %; the tablet at 2 m drawn at 24 % (the console's scene).
// [turn]    cap 30: yaw 0/20/30/45/-60 -> 0/20/30/30/-30; the tablet and On tap at 45 deg turn 30 (seen at 15).
// [ladder]  open panel › Azu › markers › labels; a marker under the tablet hides (its own anchor never), no name meets the tablet.
// [tablet]  the card's Wall toggle by a real click: the card itself inside the frame, no header, no buttons, the hero to the edge, the
//           Mini on the wall; with the guide on a step that reads its block, the sentence lit.
// [moved]   a real drag moves the tablet: Back to its place in the Mini; its tap puts it back and the button goes; a double tap does too.
// Round V7h0 (the App tab confirmation's breaks):
// [ontap]   Premium: On tap's float is the open panel too: no name placed meets its glass.
// [redraw]  the guide's panel open, the pointers drawn again (an AR state's redraw): every pointer meeting the panel stays hidden.
// [azu]     Azu at his home: the whole figure on the screen; the tablet with its place off the screen keeps a touch target of its line
//           in view, and Azu never stands on it.
// Round V9L2 (each client in its own domain):
// [clients] by real typing in the Editor: Azu's own size (7.1 › In the world) makes him bigger on the wall and no other client moves;
//           the wall's default cap (2.5 › General rules) reaches On tap and the tablet while their cells are empty; On tap's own cap
//           wins over it for On tap only; Own · Reset (a real click) empties Azu's size again: it inherits 15 cm; each one Undo step.
// MUTATE=1 (or a list of the families): one break per family turns its check red. Redo by hand: Ask Azu's console, scenes v1b_cardwall,
// v7f2_dist1-3, ontap_turn.
const { chromium, labUrl } = require('./pw');
const FAM = ['band', 'solver', 'size', 'turn', 'ladder', 'tablet', 'moved', 'ontap', 'redraw', 'azu', 'clients'];
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? FAM : process.env.MUTATE.split(',')) : [];
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const tsec = n => console.log('TIME ' + n + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  if (MUT.includes('band')) await R('WORLD_CONTROLS=".cmini";""');
  if (MUT.includes('solver')) await R('wpPlace=function(st,w,h){var A=worldToScreen(0,0);return{b:{x:20,y:200,w:w,h:h},A:A,E:A,side:null,turn:0,seen:0}};""');
  if (MUT.includes('size')) await R('WORLD_DEF.panel.size.min=0;""');
  if (MUT.includes('turn')) await R('WORLD_DEF.panel.turn.mode="face";""');
  if (MUT.includes('clients')) await R('var _wco=worldClassOf;worldClassOf=function(k){return _wco(k,true)};""');
  if (MUT.includes('ladder')) await R('WORLD_LADDER=["marker","label","panel","azu"];""');
  if (MUT.includes('tablet')) await R('var st=document.createElement("style");st.textContent=".cw-card .ts-topbar{display:flex!important}";document.head.appendChild(st);""');
  if (MUT.includes('moved')) await R('wpMoved=function(){return false};""');
  if (MUT.includes('ontap')) await R('wpOpenBox=function(){var el=ph.querySelector(".cwall .wpanel:not(.wp--under)");return el&&el.getClientRects().length?phRect(el):null};""');
  if (MUT.includes('redraw')) await R('var _pf=pointersFit;pointersFit=function(r){var h=worldHideUnder;worldHideUnder=function(){};try{_pf(r)}finally{worldHideUnder=h}};""');
  if (MUT.includes('azu')) await R('var _hb=azHomeBox;azHomeBox=function(h,w,hh){var r=_hb(h,w,hh);r.x-=20;return r};""');
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  await R('ui.device="phone_p";if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t16i")}if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";P.profile.theme="premium";P.guide.mute=true;P.guide.captions=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;G.gd.camPerm="allowed";P.prefs.azuTip=true;on("unprompted.busy",function(){return"t16i"});emit("profileChanged","t16i");renderAll(false);""');
  const base = 'LAB.wpDist=null;if(G.on)stopTour();hideStopUi();if(typeof cwOff==="function")cwOff();closeOverlays();if(ui.tap)tapClose(true);if(LAB.wall!=="lisbon")setWall("lisbon");LAB.ar.dev="tracking";camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);""';
  const tap = async sel => { const r = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var b=e.getBoundingClientRect(),x=b.left+b.width/2,y=b.top+b.height/2,h=document.elementFromPoint(x,y);return{x:x,y:y,own:!!h&&(e===h||e.contains(h))}})()`); if (!r) return false;
    if (r.own) await p.mouse.click(r.x, r.y); else await R(`ph.querySelector(${JSON.stringify(sel)}).click();""`); await W(250); return true };
  const toWall = async () => { await R(base); await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400); const t = await tap('.ts-topbar [data-cw="wall"]'); await W(500); return t };
  const scene = async id => { await R(`window.__sc=null;var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();Promise.resolve(s.act()).then(function(r){if(s.end)s.end();window.__sc=r});""`);
    for (let i = 0; i < 80; i++) { const r = await J('window.__sc'); if (r) return r; await W(100) } return [false, 'no answer'] };

  // ---------- [band] ----------
  await R(base); await W(300); await tap('.gbtn-wrap.onwall .gbtn'); await W(700); await R('worldKick();""'); await W(500);
  const bd = await J('(function(){var g=ph.querySelector(".gbmenu.gb-sheet"),c=g?phRect(g):null,B=worldBand(),lab=(WORLD.placed||[]).filter(function(q){return!q.hidden&&c&&q.x<c.l+c.w&&q.x+q.w>c.l&&q.y<c.t+c.h&&q.y+q.h>c.t}).map(function(q){return q.id}),under=D.wall.pois.filter(function(q){var P=worldToScreen(q.pos.x,q.pos.y);return c&&P.x>c.l&&P.x<c.l+c.w&&P.y>c.t&&P.y<c.t+c.h}),hid=under.filter(function(q){return firstAnswer("world.placeMarker",q)==="hide"}).length;return{panel:c,y1:B.y1,names:lab,under:under.length,hid:hid,gone:[typeof wallLabelBand,typeof wallUnderSheet,typeof tapBand,typeof wtTopBand,typeof wtFootBand]}})()');
  ok('[band] one band (wallLabelBand, wallUnderSheet, tapBand, wtTopBand, wtFootBand gone); the guide panel bounds it; no name placed meets the panel; every marker under it hides',
    bd.panel && bd.gone.every(x => x === 'undefined') && bd.y1 <= bd.panel.t && bd.names.length === 0 && bd.under > 0 && bd.hid === bd.under, bd);
  tsec('band');

  // ---------- [solver] ----------
  await R(base); await R('window.__n=0;window.__s=wpSpotSolve;wpSpotSolve=function(){__n++;return __s.apply(null,arguments)};""');
  await R('tapOpen("ribeira_palace");""'); await W(700); const n1 = await J('[__n,!!(ui.tap&&ui.tap.spot&&ui.tap.spot.side)]');
  await R('__n=0;""'); await toWall(); const n2 = await J('[__n,!!ph.querySelector(".cwall .wpanel"),typeof tapSpotSolve,typeof wtHomeSolve]');
  await R('wpSpotSolve=__s;""');
  ok('[solver] one solver: On tap\'s float and the tablet both place through wpSpotSolve (tapSpotSolve gone)', n1[0] > 0 && n1[1] && n2[0] > 0 && n2[1] && n2[2] === 'undefined', { n1, n2 });
  tsec('solver');

  // ---------- [size] ----------
  const sz = await J('[0.8,1,1.5,2.4,3].map(function(d){return Math.round(worldSizePx("panel",d,390)/390*100)})');
  const s2 = await scene('v7f2_dist2');
  ok('[size] V9\'s table: 0.8 m 60 %, 1 m 48 %, 1.5 m 32 %, 2.4 m and 3 m 20 %; the tablet at 2 m drawn at 24 % of the width', JSON.stringify(sz) === '[60,48,32,20,20]' && s2[0] === true, { sz, s2 });
  tsec('size');

  // ---------- [turn] ----------
  const tn = await J('[0,20,30,45,-60].map(function(y){return worldTurn(y,"panel")})');
  await toWall(); await R('camTurn(45,0,0);""'); await W(400); const tt = await J('{turn:ui.cw.at.turn,seen:ui.cw.at.seen,tf:ph.querySelector(".cwall .wpanel").style.transform}');
  await R(base + ';camTurn(45,0,0);tapOpen("ribeira_palace");""'); await W(700); const to = await J('ui.tap&&ui.tap.spot&&{wall:ui.tap.spot.wall,hinge:ui.tap.spot.hinge,seen:ui.tap.spot.seen}'); await R('camTurn(0,0,0);""');
  ok('[turn] cap 30: yaw 0/20/30/45/-60 turn 0/20/30/30/-30; at 45 deg the tablet and On tap turn 30 toward the phone, seen at 15',
    JSON.stringify(tn) === '[0,20,30,30,-30]' && tt.turn === 30 && Math.abs(tt.seen - 15) < 0.01 && /rotateY/.test(tt.tf) && to && to.wall && Math.abs(to.hinge - 30) < 0.5 && Math.abs(to.seen - 15) < 0.5, { tn, tt, to });
  tsec('turn');

  // ---------- [ladder] ----------
  await toWall(); await W(300);
  // the tablet moved over another place's marker (the visitor's own drag), then the frame placed again
  const ld = await J('(function(){var a=ui.cw.place,t=phRect(ph.querySelector(".cwall .wpanel")),q=D.wall.pois.filter(function(x){if(x.id===a)return false;var P=worldToScreen(x.pos.x,x.pos.y);return P.x>20&&P.x<370&&P.y>130&&P.y<700})[0];if(!q)return null;var P=worldToScreen(q.pos.x,q.pos.y);ui.cw.dx+=P.x-(t.l+t.w/2);ui.cw.dy+=P.y-(t.t+t.h/2);cwPlace(ph.querySelector(".cwall"));worldKick();return q.id})()');
  await W(600);
  const lg = await J(`(function(){var c=phRect(ph.querySelector(".cwall .wpanel")),q=placeById(${JSON.stringify(ld)}),an=placeById(ui.cw.place),names=(WORLD.placed||[]).filter(function(L){return!L.hidden&&L.x<c.l+c.w&&L.x+L.w>c.l&&L.y<c.t+c.h&&L.y+L.h>c.t}).map(function(L){return L.id});
    return{order:[worldGivesWay("label","marker"),worldGivesWay("marker","azu"),worldGivesWay("azu","panel"),worldGivesWay("panel","label"),worldGivesWay("line","panel")],under:q&&firstAnswer("world.placeMarker",q),anchor:an&&firstAnswer("world.placeMarker",an),names:names,hidden:ph.querySelector(".cwall .wpanel").classList.contains("wp--under")}})()`);
  ok('[ladder] open panel › Azu › markers › labels (lines never move); a marker under the tablet hides, its anchor never; no name meets the tablet',
    !!ld && JSON.stringify(lg.order) === '[true,true,true,false,false]' && lg.under === 'hide' && lg.anchor !== 'hide' && lg.names.length === 0 && !lg.hidden, { ld, lg });
  tsec('ladder');

  // ---------- [tablet] ----------
  const tw = await toWall();
  const tb = await J('(function(){var t=ph.querySelector(".cwall .wpanel"),cl=t&&t.querySelector(".cw-clip"),h=t&&t.querySelector(".cw-card .hero"),vis=function(s){return t?[].filter.call(t.querySelectorAll(s),function(x){return x.getClientRects().length&&getComputedStyle(x).display!=="none"}).length:-1};if(!t)return null;var a=phRect(cl),c=phRect(h);return{btns:vis("button,.ts-ibtn"),head:vis(".ts-topbar"),nav:vis(".ts-navbar"),edge:[Math.abs(a.l-c.l),Math.abs(a.l+a.w-c.l-c.w),Math.abs(a.t-c.t)],mini:!!ph.querySelector(".cmini.cmini--wall"),stop:ui.stop,scale:ui.cw.z}})()');
  await R('var m=null;[].forEach.call(ph.querySelectorAll(".ts-topbar [data-act=cardmin]"),function(b){if(b.getClientRects().length)m=m||b});""');
  await R(base); await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);startTour();""'); await W(1200);
  await tap('.scr .ts-topbar [data-cw="wall"]'); await W(600);   // round L-DC3: the card header's Wall (the Mini has X, name, up)
  await R('var j=D.tour.guideSteps.findIndex(function(st){return!st.text&&/^r:/.test(st.ref)});stopSpeech();G.i=j;runStep();""'); await W(1500);
  const gl = await J('{on:!!ui.cw,tour:G.on,told:ui.cw&&ui.cw.told,lit:ui.cw&&ui.cw.lit,mark:!!ph.querySelector(".cwall mark.cw-lit"),cap:!!ph.querySelector(".cmini .cmini__cap")}'); await R('if(G.on)stopTour();""');
  ok('[tablet] the card\'s Wall toggle (a real click): the card itself in the frame (no header, no nav bar, no buttons), the hero to the frame\'s edge, the Mini on the wall; with the guide on a step reading its block, the tablet lit there and the caption in the Mini',
    tw && tb && tb.btns === 0 && tb.head === 0 && tb.nav === 0 && tb.edge.every(x => x < 1.5) && tb.mini && tb.stop === 'closed' && gl.on && gl.tour && /^r:/.test(gl.told) && gl.lit.length > 20 && gl.mark && gl.cap, { tb, gl });
  tsec('tablet');

  // ---------- [moved] ----------
  await toWall(); const c0 = await J('(function(){var t=ph.querySelector(".cwall .wpanel"),b=t.getBoundingClientRect();for(var i=1;i<10;i++)for(var j=1;j<10;j++){var x=b.left+b.width*i/10,y=b.top+b.height*j/10,h=document.elementFromPoint(x,y);if(h&&t.contains(h))return{x:x,y:y}}return{x:b.left+b.width/2,y:b.top+b.height/2,none:true}})()');
  await p.mouse.move(c0.x, c0.y); await p.mouse.down(); await p.mouse.move(c0.x + 20, c0.y - 30, { steps: 5 }); await p.mouse.move(c0.x + 40, c0.y - 80, { steps: 6 }); await p.mouse.up(); await W(300);
  const m1 = await J('{moved:wpMoved(ui.cw),dy:ui.cw.dy,home:!!ph.querySelector(\'.cmini [data-cmini="home"]\')}');   // WP-107: the Mini has no Back to its place
  await R('wpHome(ui.cw);""'); await W(300); const m2 = await J('{moved:wpMoved(ui.cw),home:!!ph.querySelector(\'.cmini [data-cmini="home"]\')}');
  await p.mouse.move(c0.x, c0.y); await p.mouse.down(); await p.mouse.move(c0.x - 40, c0.y - 60, { steps: 6 }); await p.mouse.up(); await W(200);
  const c1 = await J('(function(){var t=ph.querySelector(".cwall .wpanel"),b=t.getBoundingClientRect();for(var i=1;i<10;i++)for(var j=1;j<10;j++){var x=b.left+b.width*i/10,y=b.top+b.height*j/10,h=document.elementFromPoint(x,y);if(h&&t.contains(h))return{x:x,y:y}}return{x:b.left+b.width/2,y:b.top+b.height/2,none:true}})()');
  await p.mouse.click(c1.x, c1.y); await W(80); await p.mouse.click(c1.x, c1.y); await W(300); const m3 = await J('{moved:wpMoved(ui.cw),home:!!ph.querySelector(\'.cmini [data-cmini="home"]\')}');
  ok('[moved] a real drag moves the tablet and the Mini shows no Back to its place (WP-107); putting it back clears the move; a real double tap does too',
    m1.moved && m1.dy < -40 && !m1.home && !m2.moved && !m2.home && !m3.moved && !m3.home, { m1, m2, m3 });
  tsec('moved');

  await R(base);
  // ---------- V7h0: [ontap] [redraw] [azu] (the conf_ab print's state: the Lisbon wall, the painting's card, the screen reset) ----------
  const V7 = 'if(G.on)stopTour();cwOff();if(ui.tap)tapClose(true);closeOverlays();setOverlay("menu",false);setWall("lisbon");P.profile.theme="premium";P.profile.mode="light";P.prefs.azuHome=null;emit("profileChanged","t16i");LAB.wpDist=0;camTurn(0,0,0);ui.camX=.82;ui.camY=.5;ui.camZoom=1.1;pointOpen("painting");LAB.ar.dev="tracking";goScreen("main",{stop:"closed",reset:true});renderPhone(false);';
  await R(V7 + '""'); await W(800);
  const pre = await J('(WORLD.placed||[]).filter(function(L){return!L.hidden&&L.x>-50&&L.x<400}).map(function(L){return{t:L.text,l:L.x,r:L.x+L.w,y:L.y,b:L.y+L.h}})');
  await R('var q=D.wall.pois.filter(function(x){return x.card==="painting"&&!x.soon})[0];tapOpen(q.id);""'); await W(1300);
  const ot = await J('(function(){var f=ph.querySelector(".tapc:not(.tapc--gone) .tap-float");if(!f)return null;var b=phRect(f);return{float:[b.l,b.t,b.w,b.h].map(Math.round),names:(WORLD.placed||[]).filter(function(L){return!L.hidden&&L.x<b.l+b.w&&L.x+L.w>b.l&&L.y<b.t+b.h&&L.y+L.h>b.t}).map(function(L){return L.text}),chrome:pipe("world.labelChrome",[],{g:{ox:0,oy:0},sc:1}).filter(function(c){return c.id==="panel"}).map(function(c){return[c.box.x,c.box.y,c.box.w,c.box.h].map(Math.round)})}})()');
  const met = ot ? pre.filter(n => n.l < ot.float[0] + ot.float[2] && n.r > ot.float[0] && n.y < ot.float[1] + ot.float[3] && n.b > ot.float[1]).map(n => n.t) : [], hard = ot && ot.chrome.length === 1 && Math.abs(ot.chrome[0][0] - (ot.float[0] - 6)) <= 1 && Math.abs(ot.chrome[0][2] - (ot.float[2] + 12)) <= 1;
  ok('[ontap] Premium: On tap\'s float is the open panel too: no name placed meets its glass (the float, 6 px round it, is a hard box for the names: they move or hide), no name meets it', !!ot && hard && ot.names.length === 0, { ot, met });
  await R(V7 + '""'); await W(300); await p.click('#ph [data-gbtn]'); await W(900);
  await R('mainPaint();""'); await W(150);
  const rd = await J('(function(){var m=ph.querySelector(".gbmenu");if(!m)return null;var b=phRect(m),meet=[].filter.call(ph.querySelectorAll(".mn-ptr"),function(e){var r=phRect(e);return r.w&&r.l<b.l+b.w&&r.l+r.w>b.l&&r.t<b.t+b.h&&r.t+r.h>b.t});return{meet:meet.length,shown:meet.filter(function(e){return getComputedStyle(e).visibility!=="hidden"}).length}})()');
  await R('setOverlay("menu",false);fabLayer();""');
  ok('[redraw] the guide\'s panel open, the pointers drawn again (mainPaint, as an AR state\'s timer does): every pointer meeting the panel stays hidden', !!rd && rd.meet > 0 && rd.shown === 0, rd);
  await R(V7 + '""'); await W(600);
  const az1 = await J('(function(){var a=ph.querySelector(".azfab");if(!a)return null;var b=phRect(a);return{l:Math.round(b.l),r:Math.round(b.l+b.w),W:ph.offsetWidth}})()');
  await R('cwDemo();ui.camX=.98;ui.camZoom=1.6;renderPhone(false);""'); await W(1300);
  const az2 = await J('(function(){var a=ph.querySelector(".azfab"),ln=wpOpenLine(),r=ui.cw&&ui.cw.at;if(!a||!ln||!r)return null;var b=phRect(a);return{offscreen:r.A.x<0,stub:Math.round(r.E.x),onLine:wpSegHits(ln,b,2),az:[b.l,b.t,b.w,b.h].map(Math.round)}})()');
  await R('cwOff();renderPhone(false);""');
  ok('[azu] Azu at his home: the whole figure on the screen; the tablet with its place off the screen keeps a touch target of its line in view (44 px) and Azu never stands on it', !!az1 && az1.l >= 0 && az1.r <= az1.W && !!az2 && az2.offscreen && az2.stub >= 44 && !az2.onLine, { az1, az2 });
  // ---------- [clients] (round V9L2) ----------
  await R(base + ';D.guide.azu.world=worldCell("azu");D.app.onTap.world=worldCell("panel");D.wall.world.turn.cap=null;""'); await W(300);
  const typeIn = async (spec, path, v) => { await R(`edGoNode(${JSON.stringify(spec)});""`); await W(700);
    const inp = p.locator(`#ed input.u[data-num="@${path}"]`).first(); const okk = await inp.fill(String(v)).then(() => inp.press('Enter')).then(() => true, () => false); await W(400); return okk };
  const kc0 = await J('{azu:Math.round(wtAzuSize()),cm:worldClassOf("azu").size.cm,others:JSON.stringify(["ontap","cardwall","markers","labels","patches","cardline"].map(function(k){return worldClassOf(k)})),u:undoCan().undo}');
  const kt1 = await typeIn('7.1|wc:azu', 'D.guide.azu.world.size.cm', 30) && await typeIn('7.1|wc:azu', 'D.guide.azu.world.size.max', 140);
  const kc1 = await J('{azu:Math.round(wtAzuSize()),cm:worldClassOf("azu").size.cm,own:D.guide.azu.world.size.cm,others:JSON.stringify(["ontap","cardwall","markers","labels","patches","cardline"].map(function(k){return worldClassOf(k)})),u:undoCan().undo,mark:!!ed.querySelector(\'[data-fo="wc:azu"] [data-set="wc.reset"][data-v="D.guide.azu.world.size.cm"]\'),grey:!!ed.querySelector(\'[data-fo="wc:azu"] .row.inh [data-num="@D.guide.azu.world.size.min"]\')}');
  const kt2 = await typeIn('2.5|g:world', 'D.wall.world.turn.cap', 45);
  const kc2 = await J('[worldClassOf("ontap").turn.cap,worldClassOf("cardwall").turn.cap,worldTurn(60,"ontap")]');
  const kt3 = await typeIn('2.7|wc:ontap', 'D.app.onTap.world.turn.cap', 20);
  const kc3 = await J('[worldClassOf("ontap").turn.cap,worldClassOf("cardwall").turn.cap,worldTurn(60,"ontap"),worldTurn(60,"cardwall")]');
  await R('edGoNode("7.1|wc:azu");""'); await W(700); const ku4 = await J('undoCan().undo');
  const ked0 = await J('(function(){var e=ed.querySelector(\'[data-fo="wc:azu"] [data-set="wc.reset"][data-v="D.guide.azu.world.size.cm"]\');return!!e})()');
  if (ked0) { const b = await J('(function(){var e=ed.querySelector(\'[data-fo="wc:azu"] [data-set="wc.reset"][data-v="D.guide.azu.world.size.cm"]\'),r=e.getBoundingClientRect();return{x:r.left+r.width/2,y:r.top+r.height/2}})()'); await p.mouse.click(b.x, b.y); await W(500) }
  const kc4 = await J('{own:D.guide.azu.world.size.cm,cm:worldClassOf("azu").size.cm,u:undoCan().undo}');
  await R('D.guide.azu.world=worldCell("azu");D.app.onTap.world=worldCell("panel");D.wall.world.turn.cap=null;""');
  ok('[clients] Azu\'s own size typed in 7.1 (30 cm, at most 140 px): bigger on the wall, no other client changes, Own · Reset on it and the empty at-least greyed; the wall\'s cap 45 (2.5) reaches On tap and the tablet; On tap\'s own 20 wins for On tap only; Own · Reset (a real click) empties Azu\'s size (15 cm again); one Undo step each',
    kt1 && kt2 && kt3 && kc0.cm === 15 && kc1.cm === 30 && kc1.own === 30 && kc1.azu > kc0.azu && kc1.others === kc0.others && kc1.mark && kc1.grey && kc1.u === kc0.u + 2 &&
    JSON.stringify(kc2) === '[45,45,45]' && JSON.stringify(kc3) === '[20,45,20,45]' && kc4.own === null && kc4.cm === 15 && kc4.u === ku4 + 1, { kc0: { azu: kc0.azu, cm: kc0.cm, u: kc0.u }, kc1: { azu: kc1.azu, cm: kc1.cm, own: kc1.own, same: kc1.others === kc0.others, mark: kc1.mark, grey: kc1.grey, u: kc1.u }, kc2, kc3, ku4, kc4, ked0 });
  tsec('clients');
  ok('no page errors', !errs.length, errs.slice(0, 3));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
