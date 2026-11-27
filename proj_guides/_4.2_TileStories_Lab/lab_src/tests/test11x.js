// test11x (Playwright + the installed Edge): node tests/test11x.js -> PASS/FAIL per check. Merge round P4.2: the panorama is the wall the
// Lab opens on, Main AR's chrome (screen/main.js, world/pointing.js), the camera (world/camera.js), B's markers on the point looks
// (world/markers.js), Explore and the non-AR path (screen/explore.js), Coming soon as a card state (card/states.js).
// [open]    the Lab opens on the Lisbon 1755 panorama, the router's screen "main"; the Ribeira Palace stands on it as the point with the
//           card; a real click on its point opens On tap, a real click on Story opens B's card at Half; the Wall switch goes panorama ›
//           Ribeira painting › Belém › panorama (B's pictures are Lab walls).
// [chrome]  Main AR's parts are there (search, action bar with the ✦ in its middle slot, pointers) in Premium and Playful, light and
//           dark, and each does what it says by real clicks: the search finds a place (its On tap opens) and hands a question to Ask
//           about the view; the filter shows the category chips and a chip dims the others (the pointers follow); Explore and Settings in
//           the bar; the zoom buttons zoom; turned away, the hint and the mini-map show and a tap on the map turns back; a pointer turns
//           the camera to its place.
// [camera]  a side view moves the picture's points (the projection turns), a lifted On-tap part (Floating panels) moves apart from its
//           place while a flat one does not, the needle joins them; a real click from the side hits its place.
// [markers] B's two markers on the Ribeira painting are drawn by the point looks through the resolver (a canvas each, its look the
//           place's), a level's pick changes the drawing; Locate's found ring still plays (and blinks under Reduced).
// [explore] without the camera Explore is home: Places, Tours and Games (P10.5: the hunt), no Moments, no Ask row; a real click on a Places row opens
//           the card at Full; a Tours row plays the guide's tour on the rest view of the wall's photo (call 106 a); closing the card, or
//           the tour stopped, goes back to Explore.
// [soon]    a place not ready shows its Coming soon badge on tap; a real click opens its card in the Coming soon state (badge, name,
//           what is coming); Back to the wall closes it.
// [regress] the World Lab's checks for the screens and the camera, ported: unproject inverts the projection from the side; from the
//           side the needle stands on its marker; off screen a pointer, pointing off shows none and all shows every off-screen place; a
//           bar of one button does not show; the hint only while the wall is out of view.
// MUTATE=1 (or a list: open, chrome, camera, markers, explore, soon, regress): Story opens at Peek; the bar has no buttons; the camera
//   ignores its pose; a marker's look read straight; the camera is always on; Coming soon opens nothing; the inverse projection off by 2 px.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['open', 'chrome', 'camera', 'markers', 'explore', 'soon', 'regress'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), T0 = Date.now();
  const boot = await J('[LAB.wall,ui.view,ui.stop]');
  if (MUT.includes('open')) { await R('ACTION.card.run=function(id){if(id&&!pointOpen(id))return false;goScreen("main",{stop:"peek"});renderPhone(false);return true};""'); console.log('MUTATION: Story opens at Peek') }
  if (MUT.includes('chrome')) { await R('mainBarItems=function(){return[]};""'); console.log('MUTATION: the bar has no buttons') }
  if (MUT.includes('camera')) { await R('camMatrix=function(){return new DOMMatrix()};""'); console.log('MUTATION: the camera ignores its pose') }
  if (MUT.includes('markers')) { await R('markerLook=function(m){var l=effectLook("pt_glass");return{id:"pt_glass",o:l.o,fx:{form:"full"}}};""'); console.log('MUTATION: a marker\'s look read straight') }
  if (MUT.includes('explore')) { await R('cameraOn=function(){return true};""'); console.log('MUTATION: the camera is always on') }
  if (MUT.includes('soon')) { await R('soonOpen=function(){};""'); console.log('MUTATION: Coming soon opens nothing') }
  if (MUT.includes('regress')) { await R('var _cuM=camUnproject;camUnproject=function(x,y){var f=_cuM(x,y);return{x:f.x+2,y:f.y}};""'); console.log('MUTATION: the inverse projection off by 2 px') }
  await R('P.gdVisitor&&(P.gdVisitor.prefs.tips="off");if(typeof gdStop==="function")gdStop("test");""');
  const prof = (style, mode, motion) => R(`P.profile.style="${style}";P.profile.mode="${mode}";P.profile.motion="${motion || 'phone'}";emit("profileChanged","test");renderPhone(false);""`);
  // the page point of a phone point, of a wall point (lifted z px), of an element's centre
  const pg = (sx, sy) => J(`(function(){var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth;return{x:r.left+${sx}*q,y:r.top+${sy}*q}})()`);
  const wallPg = async (id) => { const s = await J(`(function(){var p=D.wall.pois.filter(function(x){return x.id==="${id}"})[0],s=worldToScreen(p.pos.x,p.pos.y);return[s.x,s.y]})()`); return pg(s[0], s[1]) };
  const click = async sel => { const lc = p.locator('#ph ' + sel).first(); if (!(await lc.count())) return false; await lc.scrollIntoViewIfNeeded({ timeout: 3000 }).catch(() => {}); const bx = await lc.boundingBox({ timeout: 3000 }).catch(() => null); if (!bx) return false; await p.mouse.click(bx.x + bx.width / 2, bx.y + bx.height / 2); return true };
  const home = () => R('if(ui.tap)tapClose();stateHide();closeOverlays();findReset();ui.findFilter={cats:[],sec:""};camTurn(0,0,0);setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [open] ----------
  ok('[open] the Lab opens on the Lisbon 1755 panorama, on the router\'s screen "main" (no screen "card")', boot[0] === 'lisbon' && boot[1] === 'main' && boot[2] === 'closed' && await R('!SCREEN.card&&!!SCREEN.main'), boot);
  const rp = await J('[D.wall.pois.filter(function(p){return p.point==="painting"})[0].id,worldPoints().filter(function(p){return p.card}).map(function(p){return p.id})]');
  ok('[open] the Ribeira Palace stands on the panorama as the point with B\'s card ("painting"), the guide\'s wall games aim at it', rp[0] === 'ribeira_palace' && rp[1].join() === 'painting', rp);
  await home(); await W(600);
  let at = await wallPg('ribeira_palace'); await p.mouse.click(at.x, at.y); await W(700);
  const o1 = await J('[ui.tap&&ui.tap.id,[].map.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){return b.dataset.tapact})]');
  ok('[open] a real click on the Ribeira Palace\'s point opens its On tap, with Story', o1[0] === 'ribeira_palace' && o1[1].includes('card'), o1);
  await click('.tapc .tap-row [data-tapact="card"]'); await W(900);
  const o2 = await J('[ui.view,ui.stop,ui.m&&ui.m.poi||"painting",!!ph.querySelector(".tapc"),!!scr.querySelector(".hero")]');
  ok('[open] a real click on Story opens B\'s card (the Ribeira Palace) at Half', o2[0] === 'main' && o2[1] === 'half' && o2[2] === 'painting' && !o2[3] && o2[4], o2);
  await home(); const walls = [];
  for (let i = 0; i < 3; i++) { await p.locator('#ptool [data-pt="wall"]').first().click(); await W(400); walls.push(await R('LAB.wall')) }
  ok('[open] the Wall switch goes from the panorama to B\'s two pictures, Lab walls, and back', walls.join() === 'ribeira,belem,lisbon', walls);

  // ---------- [chrome] ----------
  // the Lab's preview bar floats over the phone's top (where the search is): out of the way for the real clicks below
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const looks = [];
  for (const [st, md] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await prof(st, md); await home(); await W(500);
    looks.push(await J(`(function(){var bar=ph.querySelector(".mn-bar .ts-navbar"),g=ph.querySelector(".gbtn-wrap .gbtn"),slot=ph.querySelector('.mn-bar [data-navsec="azu"]');if(!bar||!g||!slot)return["${st} ${md}",false];var a=g.getBoundingClientRect(),s=slot.getBoundingClientRect();
      return["${st} ${md}",!!ph.querySelector(".mn-search .fd-q"),[].map.call(ph.querySelectorAll(".mn-bar [data-navsec]"),function(x){return x.dataset.navsec}).join(),Math.abs((a.left+a.right)/2-(s.left+s.right)/2)<3,ph.querySelectorAll(".mn-ptr").length]})()`));
  }
  ok('[chrome] Main AR\'s parts in Premium and Playful, light and dark: the search, the bar (Explore, the guide, You) with the ✦ in its middle slot, the pointers', looks.every(l => l[1] === true && l[2] === 'explore,azu,you' && l[3] === true && l[4] >= 1), looks);
  await prof('premium', 'light'); await home(); await W(400);
  // round P10.7b: the field is search's own (world/find.js): its rows are the finder's, each row's action in ui.find.items
  await click('.mn-search .fd-q'); await p.keyboard.type('twin'); await W(400);
  const rows = await J('ui.find.items.map(function(it){return it.pick==="ask"?"ask":it.id})');
  await click('.mn-search .fd-pop .fd-row[data-fdk="0"] .ts-row__text'); await W(600);
  const s1 = await J('(function(){var p=D.wall.pois[0],s=worldToScreen(p.pos.x,p.pos.y);return[ui.tap&&ui.tap.id,Math.round(s.x-ph.offsetWidth/2)]})()');
  ok('[chrome] the search finds a place first (then Ask), a real click turns the camera to it and opens its On tap', rows[0] === 'twin_tower_church' && rows[rows.length - 1] === 'ask' && s1[0] === 'twin_tower_church' && Math.abs(s1[1]) < 40, [rows, s1]);
  await home(); await W(300); await click('.mn-search .fd-q'); await p.keyboard.type('what is this'); await W(400); await click('.mn-search .fd-pop .fd-row:last-child .ts-row__text'); await W(500);
  ok('[chrome] a question no place answers goes to Ask about the view', await R('overlayOn("ask")'));
  await home(); await W(300); const nPtr = await R('ph.querySelectorAll(".mn-ptr").length');
  // round P10.7c: the filter button opens the search on its chips (world/find.js); the filter lasts once the search closes
  await click('[data-main="filter"]'); await W(300); const chips = await R('ph.querySelectorAll(".fd-chips [data-fdcat]").length');
  await click('.fd-chips [data-fdcat="category_2"]'); await W(400); await R('var f=ph.querySelector(".fd-q");if(f)f.blur();""'); await W(400);
  const fl = await J('[ui.findFilter.cats.join(),pointersList().every(function(o){return o.p.category==="category_2"}),ph.querySelectorAll(".mn-ptr").length]');
  ok('[chrome] the filter button opens the search on the category chips; a chip dims the others and the pointers keep only its places', chips === 7 && fl[0] === 'category_2' && fl[1] && fl[2] < nPtr, [chips, fl, nPtr]);
  await home(); await W(300); await click('.mn-bar [data-navsec="explore"]'); await W(400); const ex = await R('ui.view');
  await home(); await W(300); await click('.mn-bar [data-navsec="you"]'); await W(400); const se = await R('ui.view');
  ok('[chrome] the bar\'s Explore opens Explore and its You opens You (call 55 a: Explore · ✦ · You)', ex === 'explore' && se === 'you', [ex, se]);
  await home(); await R('D.app.main.zoom.buttons=true;renderPhone(false);""'); await W(300); const z0 = await R('ui.camZoom'); await click('[data-main="zin"]'); await W(200); const z1 = await R('ui.camZoom');
  ok('[chrome] the zoom buttons (On) zoom in', z1 > z0 * 1.2, [z0, z1]); await R('D.app.main.zoom.buttons=false;""');
  await home(); await R('camTurn(70,0,0);""'); await W(400); const aw = await J('[camAway(),!!ph.querySelector(".mn-hint"),!!ph.querySelector(".mn-map")]');
  await click('.mn-map'); await W(400); const back = await J('[ui.camYaw,camAway(),!!ph.querySelector(".mn-hint")]');
  ok('[chrome] turned away from the wall: the hint and the mini-map show; a tap on the map turns back to the wall', aw.every(Boolean) && back[0] === 0 && !back[1] && !back[2], [aw, back]);
  await home(); await W(300); const pid = await R('ph.querySelector(".mn-ptr").dataset.mainptr'); await click('.mn-ptr'); await W(400);
  const pc = await J(`(function(){var p=D.wall.pois.filter(function(x){return x.id==="${pid}"})[0],s=worldToScreen(p.pos.x,p.pos.y);return[s.x,s.y,ph.offsetWidth,ph.offsetHeight]})()`);
  ok('[chrome] a pointer turns the camera to its place (now on the screen, near its middle)', pc[0] > 0 && pc[0] < pc[2] && pc[1] > 0 && pc[1] < pc[3] && Math.abs(pc[0] - pc[2] / 2) < pc[2] * 0.3, [pid, pc]);

  // ---------- [camera] ----------
  await home(); await W(300);
  const pose = async () => J('(function(){var p=D.wall.pois[0],s=worldToScreen(p.pos.x,p.pos.y);return[s.x,s.y]})()');
  const f0 = await pose(); await R('camTurn(35,0,0);""'); await W(300); const f1 = await pose();
  const camT = await R('document.getElementById("camera").style.transform');
  ok('[camera] a side view turns the picture (its transform) and moves the places\' points on the screen', /rotateY\(35/.test(camT) && Math.hypot(f1[0] - f0[0], f1[1] - f0[1]) > 10, [f0, f1, camT]);
  // P10.5 triage: each read waits for the tag's rise (tapRise, its --ts-space-3 lift) to end: the camera's move redraws the tag and plays its
  // rise again, and under the P10 wall the turned view's frames took about 220 ms, so the read 300 ms after the turn caught the tag still
  // 12 px down (a flat tag read 12 px "apart"); its place on the wall is read at rest (the clock made deterministic, never loosened)
  const risen = async () => { for (let i = 0; i < 30; i++) { if (await R('![].some.call(ph.querySelectorAll(".tapc .tap-tag"),function(e){return e.getAnimations().some(function(a){return a.animationName==="tapRise"&&a.playState!=="finished"})})')) return; await W(100) } };
  const sep = async (look) => { await R(`camTurn(0,0,0);mainGoPlace("twin_tower_church");tapClose();ui.camY=.62;camPaint();D.wall.pois[0].world.tap="${look}";tapOpen("twin_tower_church");""`); await W(300); await risen();
    const a = await J('(function(){var t=ph.querySelector(".tapc .tap-tag").getBoundingClientRect(),s=worldToScreen(D.wall.pois[0].pos.x,D.wall.pois[0].pos.y),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth;return[(t.left+t.right)/2/q-r.left/q-s.x,t.top/q-r.top/q-s.y]})()');
    await R('camTurn(20,0,0);""'); await W(300); await risen();
    const c = await J('(function(){var t=ph.querySelector(".tapc .tap-tag").getBoundingClientRect(),s=worldToScreen(D.wall.pois[0].pos.x,D.wall.pois[0].pos.y),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,n=ph.querySelector(".tap-needle");return[(t.left+t.right)/2/q-r.left/q-s.x,t.top/q-r.top/q-s.y,n?parseFloat(n.style.height):0]})()');
    return Math.hypot(c[0] - a[0], c[1] - a[1]) + '|' + c[2] };
  const lifted = (await sep('tap_floating')).split('|').map(Number), flatT = (await sep('tap_immersive')).split('|').map(Number);
  ok('[camera] from the side (20°) a lifted On-tap part (Floating panels, 10 cm) moves apart from its place and the needle joins them; a flat one stays with its place', lifted[0] > 6 && lifted[1] > 6 && flatT[0] < 2 && flatT[1] === 0, { lifted, flatT });
  await R('tapClose();D.wall.pois[0].world.tap="";camTurn(35,-10,6);""'); await W(400);
  at = await wallPg('domed_church'); const vis = await J('(function(){var p=D.wall.pois[1],s=worldToScreen(p.pos.x,p.pos.y);return s.x>0&&s.x<ph.offsetWidth&&s.y>0&&s.y<ph.offsetHeight})()');
  if (!vis) { await R('ui.camX=.95;camPaint();""'); await W(300); at = await wallPg('domed_church') }
  await p.mouse.click(at.x, at.y); await W(500);
  ok('[camera] a real click from the side (35°, 10° from above, tilted 6°) hits its place, the Domed church', await R('ui.tap&&ui.tap.id') === 'domed_church', await R('ui.tap&&ui.tap.id'));

  // ---------- [markers] ----------
  await home(); await R('setWall("ribeira");""'); await W(500);
  const mk = await J(`(function(){var seen={},o=effectResolve;effectResolve=function(u,c){if(u&&u.look)seen[u.look]=(seen[u.look]||0)+1;return o(u,c)};try{wallLayer()}finally{effectResolve=o}
    return{seen:seen,marks:[].map.call(ph.querySelectorAll("#wall [data-mk]"),function(b){var c=b.querySelector("canvas"),d=c.getContext("2d").getImageData(0,0,c.width,c.height).data,n=0;for(var i=3;i<d.length;i+=4)if(d[i]>40)n++;return[b.dataset.mk,b.dataset.look,n]})}})()`);
  ok('[markers] B\'s two markers are drawn by the point looks through the resolver (the palace its place\'s Medallion, the cathedral the wall\'s default Glass chip)', mk.marks.length === 2 && mk.marks.every(m => m[2] > 200) && mk.marks[0][1] === 'pt_medallion' && mk.marks[1][1] === 'pt_glass' && mk.seen.pt_medallion >= 1 && mk.seen.pt_glass >= 1, mk);
  const lv = await J('(function(){var l=D.wall.levels[0],k=l.point;l.point="pt_tiledisc";wallLayer();var b=ph.querySelector(\'#wall [data-mk="painting"]\'),r=[b.dataset.look,b.querySelector("canvas").width];l.point=k;wallLayer();return r})()');
  ok('[markers] the palace\'s level picking another point look (Tile disc) changes its marker\'s drawing', lv[0] === 'pt_tiledisc', lv);
  const fr = await J('(function(){var b=ph.querySelector(\'#wall [data-mk="painting"]\');markerFound(b);var a=b.className;P.profile.motion="reduced";emit("profileChanged","t");markerFound(b);var c=b.className;P.profile.motion="phone";emit("profileChanged","t");return[a,c]})()');
  ok('[markers] Locate\'s found ring still plays on the marker (and blinks once under Reduced)', /\bfound\b/.test(fr[0]) && /found--blink/.test(fr[1]), fr);

  // ---------- [explore] ----------
  await home(); await R('cameraSet(false);""'); await W(500);
  const xp = await J('[ui.view,[].map.call(ph.querySelectorAll(".xp [data-xpsec]"),function(s){return s.dataset.xpsec}),!!document.getElementById("world")&&getComputedStyle(document.getElementById("world")).display!=="none"]');
  await click('.xp .fd-q'); await p.keyboard.type('Ribe'); await W(400); const xq = await J('[ui.find.items.filter(function(it){return it.pick==="place"}).map(function(it){return it.id}),ui.find.items.some(function(it){return it.pick==="ask"}),ph.querySelector(".xp").classList.contains("xp--finding")]');
  // P10.5 (G1): Explore's Games holds the hunt (its still form plays without the camera); Moments are still to come
  ok('[explore] without the camera Explore is home: Places, Tours and Games (the hunt), no Moments; its search suggests the place (the sections step aside), no Ask row (it needs the camera); no wall drawn', xp[0] === 'explore' && xp[1].join() === 'place,tour,games' && !xp[2] && xq[0].join() === 'ribeira_palace' && !xq[1] && xq[2], [xp, xq]);
  await R('findReset();renderPhone(false);""'); await W(300);
  await click('.xp [data-xpplace="ribeira_palace"]'); await W(800); const xc = await J('[ui.view,ui.stop]');
  await click('.scr .ts-topbar [data-act="close"], .scr .ts-topbar [aria-label="Close"]').catch(() => false); await W(400);
  if (await R('ui.view') !== 'explore') { await R('sheetTo("closed");""'); await W(300) }
  const xb = await J('[ui.view,ui.history.length]');
  // call 106 a (G3): without the camera a Tours row plays the tour on the rest view of the wall's photo (the card one tap away)
  await click('.xp [data-xptour="painting"]'); await W(1500); const xt = await J('[ui.view,ui.stop,!!G.on,!!ui.wt&&ui.wt.where,ph.classList.contains("wt-resting"),!!ph.querySelector(".wt-ball")]');
  ok('[explore] Explore: a real click on a place opens its card at Full; a Tours row plays the tour on the rest view of the wall photo (call 106 a); closing goes back to Explore', xc[0] === 'main' && xc[1] === 'full' && xb[0] === 'explore' && xt[0] === 'main' && xt[1] === 'closed' && xt[2] && xt[3] === 'wall' && xt[4] && xt[5], [xc, xb, xt]);
  await R('if(G.on)stopTour();""'); await W(400); const xs = await J('[ui.view]');
  ok('[explore] ...the tour stopped, Explore again', xs[0] === 'explore', xs);
  await R('if(G.on)stopTour();cameraSet(true);""'); await W(400);

  // ---------- [soon] ----------
  await home(); await R('ui.camX=.05;camPaint();tapOpen("hilltop_convent");""'); await W(500);
  const sn = await J('[!!ph.querySelector(".tapc .tap-soon"),(ph.querySelector(".tapc .tap-tag")||{dataset:{}}).dataset.tapact]');
  await click('.tapc .tap-tag'); await W(700);
  const sc = await J('[!!ph.querySelector(".stv.st-soon"),(ph.querySelector(".stv.st-soon b.ts-type--title, .stv.st-soon .st-soon-card b")||{}).textContent,ui.stop,ph.querySelectorAll(".stv.st-soon .ts-row").length,!!ph.querySelector(".stv.st-soon .ts-badge")]');
  await click('.stv.st-soon [data-stclose]'); await W(500); const sx = await J('[!!ph.querySelector(".stv"),ui.stop]');
  ok('[soon] a place not ready shows its Coming soon badge on tap, and its card opens in the Coming soon state (badge, name, what is coming)', sn[0] && sn[1] === 'soon' && sc[0] && /Hilltop convent/.test(sc[1] || '') && sc[2] === 'half' && sc[3] === 3 && sc[4], [sn, sc]);
  ok('[soon] Back to the wall closes it', !sx[0] && sx[1] === 'closed', sx);

  // ---------- [regress] (the World Lab's tests/regress.py, ported) ----------
  await home(); await R('camTurn(30,-12,8);""'); await W(300);
  const inv = await J('(function(){var m=0;[[60,120],[200,400],[330,700]].forEach(function(q){var s=camProject(q[0],q[1],0),f=camUnproject(s.x,s.y);m=Math.max(m,Math.hypot(f.x-q[0],f.y-q[1]))});return m})()');
  ok('[regress] unproject inverts the projection from the side (W :126), within 0.5 px', inv < 0.5, inv);
  await R('camTurn(0,0,0);D.wall.pois[0].world.tap="tap_floating";tapOpen("twin_tower_church");camTurn(35,0,0);""'); await W(300);
  const nd = await J('(function(){var n=ph.querySelector(".tap-needle"),s=worldToScreen(D.wall.pois[0].pos.x,D.wall.pois[0].pos.y);return n?[parseFloat(n.style.left)-s.x,parseFloat(n.style.top)-s.y,parseFloat(n.style.height)]:null})()');
  ok('[regress] from the side the needle stands on its marker (W :209)', nd && Math.abs(nd[0]) < 1 && Math.abs(nd[1]) < 1 && nd[2] > 5, nd);
  await R('tapClose();D.wall.pois[0].world.tap="";""'); await home(); await W(300);
  const pn = await J('(function(){var k=D.app.pointing.others,r={};["off","top","all"].forEach(function(v){D.app.pointing.others=v;r[v]=pointersList().length});D.app.pointing.others=k;var W=ph.offsetWidth,H=ph.offsetHeight;r.off_screen=D.wall.pois.filter(function(p){var s=worldToScreen(p.pos.x,p.pos.y);return s.x<0||s.x>W||s.y<0||s.y>H}).length;return r})()');
  ok('[regress] off screen a pointer (W :83, :143): pointing off shows none, the best few at most How many, all every off-screen place', pn.off === 0 && pn.top >= 1 && pn.top <= 3 && pn.all === pn.off_screen && pn.all > pn.top, pn);
  const one = await J('(function(){var k=D.app.main.buttons.items.slice();D.app.main.buttons.items=["explore","","","",""];renderPhone(false);var a=!!ph.querySelector(".mn-bar");D.app.main.buttons.items=k;renderPhone(false);return[a,!!ph.querySelector(".mn-bar")]})()');
  ok('[regress] a bar of one button does not show; 2-5 do (W :331)', one[0] === false && one[1] === true, one);
  ok('[regress] the hint shows only while the wall is out of view (W :221)', await R('!ph.querySelector(".mn-hint")') && aw[1], aw);
  await home();

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
