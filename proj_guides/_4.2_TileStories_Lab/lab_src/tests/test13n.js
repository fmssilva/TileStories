// test13n (about 1.5 min, Edge over the local server): node tests/test13n.js -> PASS/FAIL per check. Round P10.7c (call 143 k, call 145 B4,
// call 141 a, call 147 Q1; study _4.6.1 B5, §6.1, §9's P10.7c row; _4.6 S2-S4): the search map with its loupe, the filters and the
// summary card, by real typing, mouse drags and clicks on the Lab page.
// [scene]   the console's fs_loupe passes (type "pa", drag along the strip, release, drag inside, +, a place's card; a chip and a chapter);
// [strip]   typing, the strip sits at the panel's foot under the rows, its map 93 x 64 px with the match lit and a ♥ badge on a place in My
//           list; a click on it opens the loupe and picks nothing (no On tap);
// [loupe]   a real drag along the strip: the loupe (160 px) sits 28 px above the strip, its centre follows the finger and stays 16 px
//           inside the phone, its frame on the strip; on release it stays; a drag inside moves it finely; + and − step the zoom, ✕ closes
//           it, a new letter closes it; the field keeps the focus all along (the keyboard stays up);
// [profiles] text L: a 200 px loupe; Fun: a round glass, no − / +; Expert: the metre ticks; Reduce Motion: its fade;
// [card]    a click on a place in the loupe closes the search and opens its summary card docked at the foot (the place off the screen):
//           its picture, name, distance, summary, Story, ♥ (My list) and Take me there (on since P10.7d, call 141 a: it
//           leads there, test13t [take]); the pointer names the place first, lit,
//           with its distance; a click on the pointer turns to it and the card hands over to its anchored tag; ✕ closes;
// [filters] the chips under the field count the places (Religious 3, Military 1 by its Also); Religious keeps the churches in the rows,
//           the markers and the pointers; Military adds the castle; a chip with no place for the words greys out and does nothing; a
//           chapter of the map adds its section's chip; closed, the field shows the pill, whose ✕ clears the filter;
// [sr]      the strip is one adjustable slider (its value text names the section and its places); Right moves the loupe one section,
//           Enter opens it at the focused row's place;
// [editor]  2.6 › Search box › Filters Off: no chips, no filter button; Categories: no chapter buttons; The map Off: no strip; the passive
//           rows; 3.3.1 › Category › Also by a real click is one Undo step and joins the search's chips;
// [voice]   the filter's empty line shows (and is said once); the voice registry holds the 8 new lines.
// MUTATE=1 (or a list: follow, stay, gap, dock, target, filter, also, focus): the loupe does not follow; it closes on release; it sits on
//   the strip; the card is never docked (the centre kept on the phone is test13m's [centre]: the Lab's centred thumbnail never reaches it); the pointer has no target; the filter lets everything
//   through; Also is not read; the map's touch takes the field's focus. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['follow', 'stay', 'gap', 'dock', 'target', 'filter', 'also', 'focus'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(120); } return false; };
  const mutate = async () => {
    if (MUT.includes('follow')) await R('lpAt=function(e,map,G){return{x:G.wall.w/2,y:G.wall.h/2}};""');
    if (MUT.includes('stay')) await R('ph.addEventListener("pointerup",function(){if(ui.find.loupe)setTimeout(lpClose,0)},true);""');
    if (MUT.includes('gap')) await R('LOUPE_RULES.gap=0;""');
    if (MUT.includes('dock')) await R('tapDocked=function(){return false};""');
    if (MUT.includes('target')) await R('extPoint("pointers.target").length=0;""');
    if (MUT.includes('filter')) await R('facetFilter=function(){return true};""');
    if (MUT.includes('also')) await R('D.wall.pois.forEach(function(p){delete p.also});""');
    if (MUT.includes('focus')) await R('ph.addEventListener("pointerdown",function(e){if(e.target.closest&&e.target.closest(".fdm-map")){var f=ph.querySelector(".fd-q");if(f)f.blur()}},true);""'); };
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13n")}P.guide.mute=true;P.introSeen=true;D.wall.routeRules.ambient.on=false;setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const box = sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var r=e.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth,P=ph.getBoundingClientRect();return{x:r.left,y:r.top,w:r.width,h:r.height,cx:r.left+r.width/2,cy:r.top+r.height/2,q:q,px:(r.left-P.left)/q,py:(r.top-P.top)/q,pw:r.width/q,ph:r.height/q,W:ph.offsetWidth}})()`);
  const click = async sel => { const c = await box(sel); if (!c) return false; await p.mouse.click(c.cx, c.cy); return true };
  const fresh = (aud, text, motion) => R(`window.scrollTo(0,0);findReset();ui.findFilter={cats:[],sec:""};if(document.activeElement&&document.activeElement.blur)document.activeElement.blur();tapClose();closeOverlays();P.favourites=[];P.findRecent=[];ui.findSaid={};
    D.app.main.search.suggest=true;D.app.main.search.finds="sections";D.app.main.search.recent=true;D.app.main.search.map=true;D.app.main.search.filters="both";D.app.main.search.filter=true;D.wall.scaleOk=true;LAB.noCamera=false;
    P.profile.audience="${aud || 'expert'}";P.profile.motion="${motion || 'phone'}";emit("profileChanged","audience");setProfile("text","${text || 'm'}");goScreen("main",{stop:"closed",reset:true});camTurn(0,0,0);renderPhone(false);rfsStand("castle_hill");""`);
  const typeIn = async text => { await click('.mn-search .fd-q'); await p.keyboard.press('Control+A'); await p.keyboard.press('Backspace'); if (text) await p.keyboard.type(text, { delay: 30 }); await W(450); };
  const loupe = () => J('(function(){var l=ui.find.loupe,b=ph.querySelector(".fdl"),m=ph.querySelector(".fdm-map"),fr=ph.querySelector(".fdm-frame"),q=ph.getBoundingClientRect().width/ph.offsetWidth,P=ph.getBoundingClientRect();if(!b||!l)return{open:false,focus:document.activeElement===ph.querySelector(".fd-q")};var r=b.getBoundingClientRect(),mr=m.closest(".fdmap").getBoundingClientRect();return{open:true,x:l.c.x,ppm:l.ppm,w:r.width/q,cx:(r.left+r.width/2-P.left)/q,gap:(mr.top-r.bottom)/q,frame:!!fr,focus:document.activeElement===ph.querySelector(".fd-q"),W:ph.offsetWidth,cls:b.className,anim:getComputedStyle(b).animationName,ticks:b.querySelectorAll(".fdl-tick").length,zin:!!b.querySelector("[data-fdl=zin]"),zout:!!b.querySelector("[data-fdl=zout]"),round:getComputedStyle(b).borderTopLeftRadius}})()');
  const drag = async (sel, f0, f1, n, hold) => { const m = await box(sel); if (!m) return { x: 0, y: 0, w: 0, h: 0 }; const y = m.y + m.h * 0.6; await p.mouse.move(m.x + m.w * f0, y); await p.mouse.down(); for (let i = 1; i <= (n || 6); i++) { await p.mouse.move(m.x + m.w * (f0 + (f1 - f0) * i / (n || 6)), y); await W(40); } if (!hold) await p.mouse.up(); await W(150); return m };

  // ---------- [scene] ----------
  await fresh();
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="fs_loupe"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 60000))]);
  ok('[scene] the console\'s fs_loupe passes: ' + (scn && scn.note), scn && scn.ok === true, scn);

  // ---------- [strip] ----------
  await fresh(); await R('P.favourites=["twin_tower_church"];""'); await typeIn('pa');
  const st = await J('(function(){var g=ph.querySelector(".fd-glass").getBoundingClientRect(),m=ph.querySelector(".fdm-map"),r=m.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth;return{below:r.top>=g.bottom,w:Math.round(r.width/q),h:Math.round(r.height/q),hit:[].map.call(m.querySelectorAll(".fdm-pt.is-hit"),function(d){return d.dataset.fdmpt}),fav:!!m.querySelector(\'[data-fdmpt="twin_tower_church"] .fdm-fav\'),view:!!m.querySelector(".fdm-view")}})()');
  const tapM = await box('.fdm-map'); await p.mouse.click(tapM.cx, tapM.cy); await W(300); const st2 = await J('[!!ui.find.loupe,ui.tap,ui.find.open]');
  ok('[strip] typing "pa": the strip at the panel\'s foot, its map ' + st.w + ' x ' + st.h + ' px (93 x 64), the palace lit, the ♥ on the church in My list, the camera\'s window; a click on it opens the loupe and picks nothing',
    st.below && st.w === 93 && st.h === 64 && st.hit.join() === 'ribeira_palace' && st.fav && st.view && st2[0] === true && st2[1] === null && st2[2] === true, { st, st2 });

  // ---------- [loupe] ----------
  await fresh(); await typeIn('pa');
  const mapB = await drag('.fdm-map', 0.15, 0.35, 4, true); const l1 = await loupe();
  for (let i = 1; i <= 4; i++) { await p.mouse.move(mapB.x + mapB.w * (0.35 + 0.5 * i / 4), mapB.y + mapB.h * 0.6); await W(40); } const l2 = await loupe();
  await p.mouse.up(); await W(250); const l3 = await loupe();
  const pic = await box('.fdl-pic'); if (pic) { await p.mouse.move(pic.cx, pic.cy); await p.mouse.down(); await p.mouse.move(pic.cx + 20 * pic.q, pic.cy, { steps: 5 }); await p.mouse.up(); await W(200); } const l4 = await loupe();
  await click('.fdl [data-fdl="zin"]'); await W(200); const l5 = await loupe(); await click('.fdl [data-fdl="zout"]'); await W(200); await click('.fdl [data-fdl="zout"]'); await W(200); const l6 = await loupe();
  await click('.fdl [data-fdl="close"]'); await W(200); const l7 = await loupe();
  await drag('.fdm-map', 0.5, 0.6, 2); await p.keyboard.type('l', { delay: 30 }); await W(300); const l8 = await loupe();
  const fine = (l3.x || 0) - (l4.x || 0), G = await J('(function(){var G=lpGeom();return{steps:G.steps,ppm0:G.ppm0}})()');
  ok('[loupe] a real drag: the ' + Math.round(l1.w) + ' px loupe sits ' + Math.round(l1.gap) + ' px above the strip (28), follows the finger (' + (l1.x || 0).toFixed(2) + ' → ' + (l2.x || 0).toFixed(2) + ' m; centre ' + Math.round(l1.cx) + ' → ' + Math.round(l2.cx) + ', within 96-' + (l2.W - 96) + '), its frame on the strip; released it stays; a 20 px drag inside moves it ' + fine.toFixed(3) + ' m; + and − step ' + [l5.ppm || 0, l6.ppm || 0].map(Math.round).join(' / ') + '; ✕ and a new letter close it; the field kept the focus',
    l1.open && Math.round(l1.w) === 160 && Math.abs(l1.gap - 28) < 1.5 && l2.x > l1.x && l2.cx >= l1.cx && [l1, l2].every(l => l.cx >= 95.5 && l.cx <= l.W - 95.5) && l1.frame && l3.open && Math.abs(l3.x - l2.x) < 1e-9 &&
    Math.abs(fine - 20 / l3.ppm) < 0.004 && Math.abs(l5.ppm - G.steps[2]) < 0.5 && Math.abs(l6.ppm - G.steps[0]) < 0.5 && !l7.open && !l8.open && [l1, l2, l3, l4, l5, l6].every(l => l.focus) && l8.focus, { l1, l2, l3, l4, l5, l6, l7, l8, fine, G });

  // ---------- [profiles] ----------
  const prof = async (aud, text, motion) => { await fresh(aud, text, motion); await typeIn('pa'); await drag('.fdm-map', 0.5, 0.55, 2); return loupe() };
  const pL = await prof('expert', 'l'), pF = await prof('fun'), pE = await prof('expert'), pR = await prof('expert', 'm', 'reduced');
  ok('[profiles] text L: a ' + Math.round(pL.w) + ' px loupe (200); Fun: round (' + pF.round + '), no − / +; Expert: ' + pE.ticks + ' metre tick(s), − / +; Reduce Motion: ' + pR.anim + ' (' + pE.anim + ' otherwise)',
    Math.round(pL.w) === 200 && /fdl--fun/.test(pF.cls) && !pF.zin && !pF.zout && pF.round === '50%' && pE.ticks >= 1 && pE.zin && pE.zout && pR.anim === 'fdlFade' && pE.anim === 'fdlPop', { pL, pF, pE, pR });

  // ---------- [card] ----------
  await fresh(); await typeIn('pa'); await drag('.fdm-map', 0.8, 0.85, 2);
  const pickId = await J('(function(){var b=[].filter.call(ph.querySelectorAll(".fdl [data-fdlpick]"),function(x){var p=placeById(x.dataset.fdlpick),s=worldToScreen(p.pos.x,p.pos.y);return s.x<0||s.x>ph.offsetWidth})[0];return b?b.dataset.fdlpick:""})()');
  if (pickId) await click(`.fdl [data-fdlpick="${pickId}"]`); await W(700);
  const c1 = await J('(function(){var d=ph.querySelector(".tapc .tap-docked");return{id:ui.tap&&ui.tap.id,open:ui.find.open,focus:document.activeElement===ph.querySelector(".fd-q"),docked:!!d,pic:!!(d&&d.querySelector(".tap-pic")),name:d?(d.querySelector(".tap-name")||{}).textContent:"",sum:d?(d.querySelector(".tap-sum")||{}).textContent:"",btns:d?[].map.call(d.querySelectorAll("[data-tapact]"),function(b){return b.dataset.tapact+(b.disabled?":off":"")}):[],ptr:[].map.call(ph.querySelectorAll(".mn-ptr"),function(x){return x.dataset.mainptr+(x.classList.contains("is-tg")?"*":"")+"|"+((x.querySelector(".mn-far")||{}).textContent||"")})}})()');
  await click('.tap-docked [data-tapact="save"]'); await W(250); const c2 = await J('[P.favourites.slice(),!!ph.querySelector(".tap-docked [data-tapact=save][aria-pressed=true]")]');
  await click('.mn-ptr.is-tg'); await W(700); const c3 = await J('[!!ph.querySelector(".tapc .tap-docked"),!!ph.querySelector(".tapc .tap-tag"),ui.tap&&ui.tap.id]');
  await R('tapClose();tapOpen("' + (pickId || 'hilltop_convent') + '",{find:true});rfsStand("castle_hill");""'); await W(400); await click('.tap-docked [data-tapact="close"]'); await W(300); const c4 = await R('ui.tap');
  ok('[card] a click on ' + pickId + ' in the loupe closes the search and docks its card (' + c1.name + ' · ' + c1.sum + '; ' + c1.btns.join(', ') + '); the pointer ' + c1.ptr[0] + ' first; ♥ adds it; the pointer turns to it and the card hands over to its tag; ✕ closes',
    !!pickId && c1.id === pickId && !c1.open && !c1.focus && c1.docked && c1.pic && /[←→]/.test(c1.name) && c1.sum.length > 5 && c1.btns.join() === 'card,close,card,save,take' && /\*\|[←→]/.test(c1.ptr[0]) && c1.ptr[0].indexOf(pickId) === 0 &&
    c2[0].indexOf(pickId) >= 0 && c2[1] && !c3[0] && c3[1] && c3[2] === pickId && c4 === null, { pickId, c1, c2, c3, c4 });

  // ---------- [filters] ----------
  await fresh(); await typeIn('');
  const cnt = await J('(function(){var o={};[].forEach.call(ph.querySelectorAll(".fd-chips [data-fdcat]"),function(c){o[c.dataset.fdcat||"all"]=(c.querySelector(".ts-chip__value")||{}).textContent||""});return o})()');
  await click('.fd-chips [data-fdcat="category_2"]'); await W(300);
  const f1 = await J('[ui.find.open,ui.find.items.filter(function(i){return i.pick==="place"}).map(function(i){return i.id}),D.wall.pois.filter(function(p){return findCatOk(p)}).map(function(p){return p.id})]');
  await R('var c=ph.querySelector(\'.fd-chips [data-fdcat="category_3"]\');if(c)c.scrollIntoView({inline:"nearest",block:"nearest"});""'); await click('.fd-chips [data-fdcat="category_3"]'); await W(300);
  const f2 = await J('D.wall.pois.filter(function(p){return findCatOk(p)}).map(function(p){return p.id})');
  await p.keyboard.type('church', { delay: 25 }); await W(450);
  const f3 = await J('(function(){var c=ph.querySelector(\'.fd-chips [data-fdcat="category_6"]\');return[c.getAttribute("aria-disabled"),c.classList.contains("fd-chip--none")]})()');
  await R('var c=ph.querySelector(\'.fd-chips [data-fdcat="category_6"]\');if(c)c.scrollIntoView({inline:"nearest",block:"nearest"});""'); await click('.fd-chips [data-fdcat="category_6"]'); await W(200); const f4 = await J('[ui.findFilter.cats.slice(),ui.find.open]');
  await click('.fdm-chn'); await W(300); const f5 = await J('[ui.findFilter.sec,!!ph.querySelector(".fd-chips [data-fdsecx]")]');
  await R('var f=ph.querySelector(".fd-q");f.blur();""'); await W(400);
  const f6 = await J('[(ph.querySelector(".mn-search .fd-pill")||{}).textContent||"",pointersList().every(function(o){return findCatOk(o.p)}),ph.querySelector(\'[data-main="filter"]\').getAttribute("aria-pressed")]');
  await click('.mn-search .fd-pillx'); await W(300); const f7 = await J('[ui.findFilter.cats.length,ui.findFilter.sec,!!ph.querySelector(".mn-search .fd-pill")]');
  ok('[filters] counts ' + JSON.stringify(cnt) + '; Religious keeps ' + f1[1].join() + ' (markers ' + f1[2].join() + '); + Military ' + f2.join() + '; "church": Infrastructure greyed and inert; a chapter adds its section (' + f5[0] + '); the pill "' + f6[0] + '", the pointers filtered; its ✕ clears',
    cnt.category_2 === '3' && cnt.category_3 === '1' && cnt.category_1 === '2' && f1[0] && f1[1].length > 0 && f1[1].every(id => /church|convent/.test(id)) && f1[2].join() === 'twin_tower_church,domed_church,hilltop_convent' &&
    f2.indexOf('castle_hill') >= 0 && f2.length === 4 && f3[0] === 'true' && f3[1] && f4[0].join() === 'category_2,category_3' && f4[1] && !!f5[0] && f5[1] && /Religious/.test(f6[0]) && f6[1] && f6[2] === 'true' && f7[0] === 0 && f7[1] === '' && !f7[2], { cnt, f1, f2, f3, f4, f5, f6, f7 });

  // ---------- [sr] ----------
  await fresh(); await typeIn('pa'); await p.keyboard.press('ArrowDown'); await W(100);
  const s0 = await J('(function(){var m=ph.querySelector(".fdm-map");return[m.getAttribute("role"),m.getAttribute("aria-valuetext"),m.getAttribute("aria-label")]})()');
  await R('ph.querySelector(".fdm-map").focus();""'); await W(150); await p.keyboard.press('Enter'); await W(250); const s1 = await J('[ui.find.loupe&&ui.find.loupe.c.x,ui.find.open]');
  const s1w = await J('(function(){var p=placeById("ribeira_palace");return p.pos.x/D.wall.plane.w*lpGeom().wall.w})()');
  await p.keyboard.press('ArrowRight'); await W(250); const s2 = await J('[ui.find.loupe&&ui.find.loupe.c.x,ph.querySelector(".fdm-map").getAttribute("aria-valuetext")]');
  ok('[sr] the strip is a slider ("' + s0[2] + '": "' + s0[1] + '"); Enter opens the loupe at the focused row\'s place (' + (s1[0] || 0).toFixed(2) + ' m, the palace ' + s1w.toFixed(2) + '); Right moves it one section ("' + s2[1] + '")',
    s0[0] === 'slider' && /:/.test(s0[1]) && s1[1] && Math.abs(s1[0] - s1w) < 1e-6 && s2[0] > s1[0] && s2[1] !== s0[1], { s0, s1, s1w, s2 });

  // ---------- [editor] ----------
  await fresh(); await R('D.app.main.search.filters="off";renderPhone(false);""'); await typeIn(''); const e1 = await J('[!!ph.querySelector(".fd-chips"),!!ph.querySelector(\'[data-main="filter"]\'),!!ph.querySelector(".fdm-chn")]');
  await fresh(); await R('D.app.main.search.filters="cats";renderPhone(false);""'); await typeIn(''); const e2 = await J('[!!ph.querySelector(".fd-chips"),!!ph.querySelector(".fdm-chn")]');
  await fresh(); await R('D.app.main.search.map=false;renderPhone(false);""'); await typeIn('pa'); const e3 = await J('!!ph.querySelector(".fdmap")');
  await fresh(); await R('ui.tab="global";ui.level=1;ui.op={"n:2.6":true,"g:10":true,"g:10s":true};renderEditor();""'); await W(400);
  const e4 = await J('(document.querySelector(\'[data-fo="g:10s"]\')||{}).textContent||""');
  await R('ui.tab="places";ui.m=ui.m||{};ui.m.place="castle_hill";ui.op={"n:3.3":true,"poi:castle_hill":true,"n:3.3.1":true};renderEditor();""'); await W(500);
  const u0 = await R('undoCan().undo');
  const ac = await J('(function(){var b=document.querySelector(\'[data-placso="castle_hill|category_6"]\');if(!b)return null;b.scrollIntoView({block:"center"});var r=b.getBoundingClientRect();return[r.left+r.width/2,r.top+r.height/2]})()'); if (ac) await p.mouse.click(ac[0], ac[1]); await W(400);
  const e5 = await J('[(placeById("castle_hill").also||[]).slice(),undoCan().undo]'); const cntI = await J('findFacetCounts(findEntriesNow(),"",{},"cats").category_6');
  await R('undo();renderAll(true);""'); await W(300); const e6 = await J('(placeById("castle_hill").also||[]).slice()');
  ok('[editor] Filters Off: no chips, no filter button; Categories: no chapter buttons; The map Off: no strip; the Search box\'s rows; 3.3.1 › Also by a real click: ' + JSON.stringify(e5[0]) + ', one Undo step (' + u0 + ' → ' + e5[1] + '), undone ' + JSON.stringify(e6) + '; the Infrastructure chip counts it (' + cntI + ')',
    !e1[0] && !e1[1] && !e1[2] && e2[0] && !e2[1] && !e3 && /Filters/.test(e4) && /The map/.test(e4) && /The strip and the loupe/.test(e4) && /Every place can be tapped in the loupe/.test(e4) &&
    e5[0].join() === 'category_3,category_6' && e5[1] === u0 + 1 && e6.join() === 'category_3' && cntI === 2, { e1, e2, e3, e4: e4.slice(0, 120), e5, e6, cntI });

  // ---------- [voice] ----------
  await fresh(); await R('window.__said=[];on("say.before",function(t){window.__said.push(t)});""'); const quiet = await until('!G.on&&!G.utter&&!G.recAudio', 15000);
  /* the focus view's own line first (Recent's, Expert): Azu never speaks over himself, so the filter's line waits for him */
  await typeIn(''); await W(400); await until('!G.on&&!G.utter&&!G.recAudio', 15000); await click('.fd-chips [data-fdcat="category_2"]'); await W(200); await p.keyboard.type('arched', { delay: 30 }); await W(700);
  const v1 = await J('[!!ph.querySelector(".fd-pop [data-fdsay=find_none_filter]"),window.__said.filter(function(t){return t===TXT("find_none_filter")}).length,(ph.querySelector(".fd-live")||{}).textContent,ui.find.open,ui.find.q,ui.findFilter,(document.activeElement||{}).className]');
  const vl = await J('(function(){var L0=typeof vcLines==="function"?vcLines():typeof voiceLines==="function"?voiceLines():[];return L0.filter(function(x){return/^(Search map ·|Search filters ·)/.test(x.where)}).length})()').catch(() => -1);
  ok('[voice] "arched" under Religious: the filters leaving no place show Azu\'s line (said ' + v1[1] + ', live "' + v1[2] + '"); the voice registry holds the 8 new lines (' + vl + ')', quiet && v1[0] && v1[1] === 1 && v1[2] === await R('TXT("find_none_filter")') && vl === 8, { quiet, v1, vl });

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } finally { await b.close(); }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
