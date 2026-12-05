// test15j (Playwright + the installed Edge, about 3 min): node tests/test15j.js -> PASS/FAIL per check. The M2 review round (the developer's
// notes of 2026-12-01): app-state notices in their own look, 2 pointers, On tap's one row and On tap in the world. The console scenes
// (world/ontap-scenes.js: ot_row, ot_world, sys_notices, ptr_two) are pressed as the developer presses them; the rest by real clicks.
// [system]   sys_notices: offline, the mark, the mark with the flat wall (stacked), back online, the wall out of view, the pack offer: the
//            system form, solid (no see-through ground, no blur), its status edge, in the dock under the search, never on each other; the
//            notice's ground is --ts-system-bg in Premium and Playful x light and dark; App › 1.2 › Toast and banner › App-state notices
//            Icon tile (a real click) draws the tile, one Undo step.
// [pointers] ptr_two: at most 2 along the wall, the picked place first; the cap holds every edge pointer: one more (pointers.others)
//            leaves one, and the target stays.
// [row]      ot_row: Story · Guide · Save · Media in one line, Media's chooser, a medium from it, one medium's own button, Guide's tour;
//            1.3 › On tap › Buttons (the data, D.app.onTap.buttons) by real clicks: + Add a button, its Action Ask the guide (a real pick from
//            the one action registry), the new button on the phone plays it (Ask opens); a 6th button warns (the phone shows 5); Remove
//            takes it off; each one Undo step.
// [world]    ot_world: beside its place on the wall's plane, its line from the marker, clear of its place, markers, model, search and bar,
//            within Line at most; turned 30°; 20 cm: docked. By real clicks on 1.3: Placement Facing the phone (no plane, the float upright),
//            Line None (no line), each one Undo step; the Line's cell per style (Premium Straight, Playful Spring).
// [shape]    Premium the content motif (round L1b: the immersive card's arch clip, no tail); Playful a drawn bubble (RoughFrame, a seed).
// [enter]    the entrance: the tag grows from its marker (tsGrow), the buttons pop one after another (their delays grow), the line draws; Calm: the line
//            still; Reduce Motion: a fade (tapFade); a camera move later never plays it again.
// [reach]    measured, not judged: the share of the wall's places with a free spot (vs docked) on the short wall and on the 22.5 m wall
//            (Real length), at Line at most 60 cm, printed as REACH lines for the report.
// MUTATE=1 (or a list: system, pointers, row, world, enter): the network's notice back to the glass toast; the cap ignores the other edge
// pointers and the target; the media flattened into the row; the solver blind to obstacles; the entrance played on every paint.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['system', 'pointers', 'row', 'world', 'enter'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15j")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","audience");closeOverlays();tapClose();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);';
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1]]})`);
  const click = async sel => { const l = p.locator(sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(400); return true };
  const undoN = () => J('undoCan().undo');
  if (MUT.includes('system')) { await R('netPaint=function(){var s=ui.net.shown;sysNotice("net","top",s?compHtml("message",{form:"toast",icon:"cloud",text:TXT("state_offline_title")}):"","net-note net-note--"+s)};""'); console.log('MUTATION: the network\'s notice back to the glass toast') }
  if (MUT.includes('pointers')) { await R('pointersList=(function(f){return function(){var k=D.app.pointing.max;D.app.pointing.max=3;try{return f().filter(function(o){return!o.tg})}finally{D.app.pointing.max=k}}})(pointersList);emit0=function(){return 0};""'); console.log('MUTATION: the cap ignores the other edge pointers and the target') }
  if (MUT.includes('row')) { await R('tapButtons=function(p){return tapItems(D.app.onTap.buttons.filter(function(x){return x.action!==\"media\"}).concat(D.app.onTap.media),p)};""'); console.log('MUTATION: the media flattened into the row') }
  if (MUT.includes('world')) { await R('tapObstacles=function(){return[]};""'); console.log('MUTATION: the solver blind to obstacles') }
  if (MUT.includes('enter')) { await R('tapPaint=(function(f){return function(){if(ui.tap)ui.tap.enter=true;return f()}})(tapPaint);""'); console.log('MUTATION: the entrance played on every paint') }

  // ---------- [system] ----------
  await R(base + '""'); await W(400);
  const sy = await scene('sys_notices');
  ok('[system] sys_notices: ' + sy[1], sy[0] === true, sy);
  const grounds = await J('(function(){var out=[];[["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]].forEach(function(c){P.profile.theme=c[0];P.profile.mode=c[1];emit("profileChanged","theme");renderPhone(false);LAB.phone.net=null;netFollow();LAB.phone.net="offline";netFollow();' +
    'var m=ph.querySelector(".ts-sysdock .ts-message"),cs=m&&getComputedStyle(m),t=document.createElement("i");t.style.color="var(--ts-system-bg)";m.appendChild(t);var want=getComputedStyle(t).color;t.remove();out.push([c.join(" "),cs&&cs.backgroundColor,want])});LAB.phone.net=null;netFollow();P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","theme");renderPhone(false);return out})()');
  ok('[system] the notice\'s ground is --ts-system-bg in Premium and Playful x light and dark, opaque', grounds.length === 4 && grounds.every(g => g[1] === g[2] && /^rgb\(/.test(g[1])), grounds);
  await R(base + 'ui.tab="app";ui.level=9;ui.q="";ui.op={"n:1.2":true,"ap:comp":true,"ap:c:message":true};renderEditor();""'); await W(500);
  const u0 = await undoN(); const tileOk = await click('#ed [data-set="@D.app.components.message.notice"][data-v="tile"]');
  await R(base + 'LAB.phone.net=null;netFollow();LAB.phone.net="offline";netFollow();""'); await W(300);
  const tile = await J('[D.app.components.message.notice,!!ph.querySelector(".ts-sysdock .ts-message--notice-tile"),undoCan().undo]');
  await R('LAB.phone.net=null;netFollow();D.app.components.message.notice="edge";renderPhone(false);""');
  ok('[system] App › 1.2 › Toast and banner › App-state notices: Icon tile by a real click draws the tile on the phone, one Undo step', tileOk && tile[0] === 'tile' && tile[1] && tile[2] === u0 + 1, { tileOk, tile, u0 });
  tsec('system');

  // ---------- [pointers] ----------
  await R(base + '""'); await W(300);
  const pt = await scene('ptr_two');
  ok('[pointers] ptr_two: ' + pt[1], pt[0] === true, pt);
  const cap = await J('(function(){LAB._t15jOthers=0;if(!LAB._t15jOn){on("pointers.others",function(){return LAB._t15jOthers||0});LAB._t15jOn=true}var far=D.wall.pois.filter(function(q){var s=worldToScreen(q.pos.x,q.pos.y);return q.card&&(s.x<0||s.x>ph.offsetWidth)})[0];' +
    'tapOpen(far.id,{find:true});var a=pointersList().map(function(o){return o.p.id+(o.tg?"*":"")});LAB._t15jOthers=1;var b=pointersList().map(function(o){return o.p.id+(o.tg?"*":"")});LAB._t15jOthers=0;tapClose();return{def:D.app.pointing.max,a:a,b:b,far:far.id}})()');
  ok('[pointers] How many is 2 by default; with one other edge pointer on the screen (the tour\'s bead) the cap leaves 1, the picked place kept first', cap.def === 2 && cap.a.length === 2 && cap.a[0] === cap.far + '*' && cap.b.length === 1 && cap.b[0] === cap.far + '*', cap);
  tsec('pointers');

  // ---------- [row] ----------
  await R(base + '""'); await W(300);
  const rw = await scene('ot_row');
  ok('[row] ot_row: ' + rw[1], rw[0] === true, rw);
  await R(base + 'ui.tab="global";ui.level=9;ui.q="";ui.op={"n:2.7":true,"tap:looks":true,"tapl:buttons":true};renderEditor();tapOpen("ribeira_palace");""'); await W(900);
  const e0 = await J('{n:D.app.onTap.buttons.length,u:undoCan().undo,items:[].map.call(ed.querySelectorAll(\'[data-fo^="tapl:buttons:"] > summary\'),function(s){return s.textContent.trim().slice(0,40)})}');
  const addOk = await click('#ed [data-itemlist="D.app.onTap.buttons||add"]'); const k = e0.n;
  await p.locator(`#ed [data-sel="@D.app.onTap.buttons.${k}.action"]`).first().selectOption('ask'); await W(500);
  await R('tapClose();tapOpen("ribeira_palace");""'); await W(900);
  const e1 = await J('{n:D.app.onTap.buttons.length,act:(D.app.onTap.buttons[' + k + ']||{}).action,row:[].map.call(ph.querySelectorAll(".tapc .tap-row [data-tapact]"),function(b){return b.dataset.tapact}),u:undoCan().undo}');
  await click('.tapc .tap-row [data-tapact="ask"]'); const played = await J('(function(){var t0=Date.now();return new Promise(function(r){(function w(){if(overlayOn("ask"))return r(true);if(Date.now()-t0>4000)return r(false);setTimeout(w,100)})()})})()');
  await R('closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(300);
  const add2 = await click('#ed [data-itemlist="D.app.onTap.buttons||add"]');
  const e2 = await J('{n:D.app.onTap.buttons.length,warn:/the phone shows the first 5/.test((ed.querySelector(\'[data-fo="tapl:buttons"]\')||{}).textContent||""),u:undoCan().undo}');
  await click(`#ed [data-itemlist="D.app.onTap.buttons|${k + 1}|del"]`); const delOk = await click(`#ed [data-itemlist="D.app.onTap.buttons|${k}|del"]`);
  await R('tapClose();tapOpen("ribeira_palace");""'); await W(900);
  const e3 = await J('{n:D.app.onTap.buttons.length,row:[].map.call(ph.querySelectorAll(".tapc .tap-row [data-tapact]"),function(b){return b.dataset.tapact}),u:undoCan().undo}'); await R('tapClose();""');
  ok('[row] 1.3 › On tap › Buttons by real clicks: + Add a button, its Action Ask the guide (a real pick), the new button on the phone opens Ask; a 6th warns (the phone shows 5); Remove takes them off; one Undo step each',
    e0.items.length === 4 && addOk && e1.n === k + 1 && e1.act === 'ask' && e1.row.join() === 'card,guide,save,media,ask' && e1.u === e0.u + 2 && played && add2 && e2.n === k + 2 && e2.warn && delOk && e3.n === k && e3.row.join() === 'card,guide,save,media' && e3.u === e0.u + 5,
    { e0, addOk, e1, played, add2, e2, delOk, e3 });
  tsec('row');

  // ---------- [world] ----------
  await R(base + '""'); await W(300);
  const wo = await scene('ot_world');
  ok('[world] ot_world: ' + wo[1], wo[0] === true, wo);
  await R(base + 'ui.tab="global";ui.level=9;ui.q="";ui.op={"n:2.7":true,"tap:looks":true,"tapc:compose":true};renderEditor();appTapDemo(30);""'); await W(700);
  const w0 = await J('[!!ph.querySelector(".tapc .tap-plane"),undoCan().undo]');
  // round V7f2: Facing left the composer: the Wall panel class's Turn toward me (2.5 In the world) at 90 makes the float face the phone
  await R('edGoNode("2.5");""'); await W(800); await R('["g:world","gw:panel"].forEach(function(id){var f=ed.querySelector("[data-fo=\'"+id+"\']");if(f&&!f.open)f.querySelector("summary").click()});""'); await W(500);
  const capIn = p.locator('#ed input.u[data-num="@D.wall.world.panel.turn.cap"]').first();
  const fOk = await capIn.fill('90').then(() => capIn.press('Enter')).then(() => true, () => false); await W(400); await R('ui.tab="global";ui.op["n:2.7"]=true;ui.op["tap:looks"]=true;ui.op["tapc:compose"]=true;renderEditor();if(!ui.tap)appTapDemo(30);""'); await W(700);
  const w1 = await J('(function(){var f=ph.querySelector(".tapc .tap-float");return{pl:D.wall.world.panel.turn.cap,plane:!!ph.querySelector(".tapc .tap-plane"),tf:f?getComputedStyle(f).transform:"",line:!!ph.querySelector(".tapc > .tap-line"),u:undoCan().undo,facing:!!ed.querySelector("[data-sel=\'@D.app.onTap.compose.facing\']")}})()');
  const lOk = await p.locator('#ed [data-sel="@D.app.onTap.compose.line"]').first().selectOption('none').then(() => true, () => false); await W(400); await R('if(!ui.tap)appTapDemo(30);""'); await W(500);
  const w2 = await J('{line:pv("D.app.onTap.compose.line"),drawn:!!ph.querySelector(".tapc .tap-line"),u:undoCan().undo}');
  await p.keyboard.press('Control+z'); await W(300); await p.keyboard.press('Control+z'); await W(400);
  const w3 = await J('[D.wall.world.panel.turn.cap,pv("D.app.onTap.compose.line")]');
  ok('[world] 2.5 › In the world › Wall panel › Turn toward me 90 (typed, turned 30°; round V7f2: no Facing in the 2.7 Compose): no plane, the float upright, its line on the screen; Line None (a real click): no line; each one Undo step, Undo puts both back',
    w0[0] && fOk && w1.pl === 90 && !w1.facing && !w1.plane && /^(none|matrix\()/.test(w1.tf) && w1.line && w1.u === w0[1] + 1 && lOk && w2.line === 'none' && !w2.drawn && w2.u === w0[1] + 2 && w3[0] === 30 && w3[1] === 'recipe', { w0, fOk, w1, lOk, w2, w3 });
  // round L1c: the palace in the middle of the view (at the wall's default pan Playful's float, its 56 disc and 1.6 x title, docks at the foot)
  const cells = await J('(function(){var out={};["premium","playful"].forEach(function(st){P.profile.theme=st;emit("profileChanged","theme");tapClose();camTurn(0,0,0);appTapDemo(0);var l=ph.querySelector(".tapc .tap-line");out[st]=[ui.tap&&ui.tap.plan&&ui.tap.plan.line,l?l.getAttribute("class"):""]});P.profile.theme="premium";emit("profileChanged","theme");tapClose();return out})()');
  ok('[world] the Line is each Style\'s recipe\'s (round L3b): Premium\'s Fan-out Pencil, Playful\'s Balloon bunch String, drawn so', cells.premium[0] === 'pencil' && /tcp-line--pencil/.test(cells.premium[1]) && cells.playful[0] === 'string' && /tcp-line--string/.test(cells.playful[1]), cells);
  tsec('world');

  // ---------- [shape] ----------
  const shp = await J('(function(){var out={},px=function(n){return parseFloat(themeVar(n))};["premium","playful"].forEach(function(st){["light","dark"].forEach(function(md){P.profile.theme=st;P.profile.mode=md;emit("profileChanged","theme");otsCell("D.app.onTap.recipe",st==="premium"?"plaque":"bubble");tapClose();renderPhone(false);appTapDemo(0);' +
    'shapesFit(ph);var t=ph.querySelector(".tapc .tap-float .tap-tagp"),tl=ph.querySelector(".tapc .tap-tail");out[st+" "+md]={arch:!!ph.querySelector(".tapc .tcp-pic--arch"),drawn:t?t.classList.contains("ts-drawn--on"):false,seed:t?t.dataset.seedUsed:"",tail:tl?getComputedStyle(tl).display:"none"};otsCell("D.app.onTap.recipe",TAP_STYLE_RECIPE[st])})});' +
    'P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","theme");tapClose();renderPhone(false);return out})()');
  ok('[shape] Premium\'s Plaque: the motif as its arch window, no tail, no drawn frame; Playful\'s Bubble recipe a drawn bubble (RoughFrame, its seed), light and dark',
    ['light', 'dark'].every(md => { const a = shp['premium ' + md], c = shp['playful ' + md]; return a && c && a.arch && a.tail === 'none' && !a.drawn && c.drawn && c.seed !== undefined && c.seed !== '' }), shp);
  tsec('shape');

  // ---------- [enter] ----------
  const en = await J('(function(){var out={},grab=function(){var f=ph.querySelector(".tapc .tap-float .tcp-in"),bs=[].slice.call(ph.querySelectorAll(".tapc .tap-float .tap-b")),ink=ph.querySelector(".tapc .tap-line__ink");' +
    'return{enter:!!ph.querySelector(".tapc.tapc--enter"),fl:f?getComputedStyle(f).animationName:"",d:bs.map(function(b){return parseFloat(getComputedStyle(b).animationDelay)}),ink:ink?getComputedStyle(ink).animationName:""}};' +
    'otsCell("D.app.onTap.recipe","plaque");[["full",""],["calm","calm"],["reduced","reduced"]].forEach(function(m){twMotion(m[1]);tapClose();renderPhone(false);appTapDemo(0);out[m[0]]=grab()});twMotion("");tapClose();appTapDemo(0);ui.camX+=0.02;camPaint();out.moved=grab();tapClose();ui.camX=0.5;camPaint();otsReset();return out})()');
  const grows = a => a.length >= 3 && a.every((x, i) => i === 0 || x > a[i - 1]);
  ok('[enter] the tag grows from its marker (the Grow preset), its buttons pop one after another, the line draws; Calm: the line still; Reduce Motion: a fade; a camera move after never plays it again',
    en.full.enter && en.full.fl === 'tsGrow' && grows(en.full.d) && en.full.ink === 'tapDraw' && en.calm.fl === 'tsGrow' && en.calm.ink === 'none' && en.reduced.fl === 'tapFade' && en.moved.enter === false && en.moved.fl === 'none', en);
  tsec('enter');

  // ---------- [reach] measured for the report: free spots vs docked, the Lab's long wall and the 22.5 m wall ----------
  const reach = async (setup, label) => {
    const r = await J('(function(){' + setup + 'var out={spot:0,dock:0,none:0,cm:[]};D.wall.pois.forEach(function(q){if(!q.card||q.soon)return;tapClose();mainLookAt(q.pos.x/D.wall.plane.w,q.pos.y/D.wall.plane.h);camTurn(0,0,0);renderPhone(false);tapOpen(q.id);' +
      'if(!ui.tap)out.none++;else if(ui.tap.docked)out.dock++;else{out.spot++;out.cm.push(Math.round(ui.tap.spot.cm))}});tapClose();return out})()');
    console.log('REACH ' + label + ': ' + r.spot + ' free spots, ' + r.dock + ' docked (line ' + r.cm.join(',') + ' cm)'); return r };
  await R(base + 'D.wall.world.panel.line_cm=60;""');
  const rs = await reach('', 'the short wall, 60 cm');
  const rr = await reach('if(!LAB.realLength)rtRealLength(true);', 'the 22.5 m wall (Real length), 60 cm');
  await R('if(LAB.realLength)rtRealLength(false);""');
  ok('[reach] every place with a story opens On tap, on a free spot or docked (REACH lines above)', rs.none === 0 && rr.none === 0 && rs.spot + rs.dock > 0, { rs, rr });
  tsec('reach');

  ok('No page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the run threw: ' + e.message) }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
