// test15m (Playwright + the installed Edge, about 2 min): node tests/test15m.js -> PASS/FAIL per check. Round L2: the L1c hand-off and the
// developer's addendum (the page fits the screen, the Preview at the Editor's top), by real clicks where the developer clicks.
// [offer]   the guide's offer waits while On tap's panel is open (the palace held in view, Look for 6 s): none while it is open, one after
//           it closes; an offer showing when On tap opens goes;
// [words]   the offer's line is at most 14 words for every place with a card, EN and PT, Fun and Expert;
// [nav]     the Navigation bar is one component of the Navigation family with its two users' settings as reference rows (App › 1.2.4);
//           the kit page draws the Navigation family (the bar, the Pointer) and the Card (tag, summary, tile);
// [pointer] the main screen's pointers are the kit's Pointer (ts-pointer) with the host's hooks; the picked place's is the target;
// [card]    the Tile is the Card's tile layout; the Card's tag and summary stand on Panel;
// [preview] the Preview sits in the Editor panel above the tabs: Also in Unity (Start, Follow my edits, Device, Language, Reduce Motion,
//           Network, the hour, No AR, Camera, Wall; each tooltip names Unity's equivalent) and Lab only (Scene, the poses, Sound, ?, ↻);
//           no dashed red; a real click on its head folds it;
// [fit]     at 1366x768 and 1920x1080 the page never scrolls (its scrollHeight equals its clientHeight); no info blocks under the panels;
//           Run the self-test is on App › 1.2.6 Lab tools (a real click opens it there);
// [picker]  the toolbar's wall picker (Editor tools › 0.1) opens another wall by a real pick, and names the open one.
// MUTATE=1: the offer ignores On tap, the pointers drawn without the kit, a block hung under the page: [offer], [pointer], [fit] go red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1600) : '')); };
  const MUT = !!process.env.MUTATE;
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1366, height: 768 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now();
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
    const until = async (src, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await J(src)) return true; await W(250) } return false };
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15m")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;P.profile.motion="reduced";emit("profileChanged","t15m");try{storyList().forEach(function(x){stMemPut(storyOffered(stMem(),x.id,rtNow()))})}catch(e){};""');
    if (MUT) {
      await R('ambFree=(function(f){return function(){var t=ui.tap;ui.tap=null;var r=f();ui.tap=t;return r}})(ambFree);COMPONENTS.pointer.html=function(q){return\'<button type="button" class="mn-ptr \'+(q.hook||"")+\'"\'+(q.attrs||"")+\'>\'+esc(q.name)+\'</button>\'};document.body.insertAdjacentHTML("beforeend",\'<div style="height:300px"></div>\');""');
      console.log('MUTATION: the offer ignores On tap, pointers off the kit, a block under the page');
    }
    // ---------- [fit] ----------
    const fit = [];
    for (const [w, h] of [[1366, 768], [1920, 1080]]) {
      await p.setViewportSize({ width: w, height: h }); await W(600); await R('renderPhone(false);""'); await W(300);
      fit.push(await J('({w:innerWidth,sh:Math.max(document.documentElement.scrollHeight,document.body.scrollHeight),ch:innerHeight,notes:!!document.querySelector(".notes"),oldBtn:!!document.getElementById("runtest")})'));
    }
    await R('ui.tab="app";ui.level=1;ui.op={"n:1.2":true,"n:1.2.6":true};renderEditor();""'); await W(300);
    await p.evaluate(() => { const s = document.querySelector('[data-fo="ap:free"] > summary'); if (s) s.scrollIntoView({ block: 'center' }) });
    const rtShown = () => J('(function(){var b=document.querySelector("#ed [data-runtest]");return!!b&&!!b.getClientRects().length})()');
    const fs0 = p.locator('[data-fo="ap:free"] > summary').first(); if (await fs0.count() && !(await rtShown())) await fs0.click({ timeout: 5000 }); await W(400);
    const rt = await J('(function(){var b=document.querySelector(\'[data-fo="ap:free"] [data-runtest]\');return b?{shown:!!b.getClientRects().length,text:b.textContent}:null})()');
    ok('[fit] at 1366x768 and 1920x1080 the page never scrolls outside its panels (its content no taller than the window), no info blocks under them; Run the self-test on 1.2.6 Lab tools (a real click opens it)',
      fit.every(f => f.sh <= f.ch && !f.notes && !f.oldBtn) && rt && rt.shown && /self-test/.test(rt.text), { fit, rt });
    // ---------- [preview] ----------
    const pv = await J('(function(){var pv=document.getElementById("labpv"),tb=document.querySelector(".ed .utabs"),g=[].slice.call(document.querySelectorAll("#ptool .pv-group"));var keys=function(el){return[].map.call(el.children,function(c){return pvKey(c)}).filter(Boolean)};' +
      'return{inEd:!!pv.closest(".ed"),above:pv.getBoundingClientRect().bottom<=tb.getBoundingClientRect().top+1,open:pv.classList.contains("open"),unity:keys(g[0]),lab:keys(g[1]),titled:[].every.call(g[0].children,function(c){return!pvKey(c)||/Unity: /.test(c.title)}),dashed:getComputedStyle(document.getElementById("ptool")).borderStyle}})()');
    const needU = ['gdlaunch', 'focusOn', 'devbtns', 'phoneLang', 'phoneReduce', 'phoneNet', 'hour', 'noar', 'camera', 'wall'], needL = ['scene', 'side', 'lower', 'soundoff', 'moves', 'ereplay'];
    const head = p.locator('#labpvhead'); await head.click(); await W(300); const folded = await J('!document.getElementById("labpv").classList.contains("open")&&getComputedStyle(document.getElementById("ptool")).display==="none"'); await head.click(); await W(300);
    ok('[preview] the Preview in the Editor panel above the tabs: Also in Unity (' + needU.join(', ') + ', each tooltip naming Unity) and Lab only (' + needL.join(', ') + '); no dashed red; a real click on its head folds it',
      pv.inEd && pv.above && needU.every(k => pv.unity.indexOf(k) >= 0) && needL.every(k => pv.lab.indexOf(k) >= 0) && pv.titled && pv.dashed !== 'dashed' && folded, { pv, folded });
    // ---------- [picker] ----------
    await p.selectOption('#edwall', 'belem'); await W(800); const pk1 = await J('[LAB.wall,document.getElementById("edwall").value]');
    await p.selectOption('#edwall', 'lisbon'); await W(800); const pk2 = await J('[LAB.wall,document.getElementById("edwall").value,[].map.call(document.querySelectorAll("#edwall option"),function(o){return o.value})]');
    ok('[picker] the toolbar\'s wall picker opens another wall by a real pick and names the open one', pk1[0] === 'belem' && pk1[1] === 'belem' && pk2[0] === 'lisbon' && pk2[1] === 'lisbon' && pk2[2].length >= 3, { pk1, pk2 });
    // ---------- [offer] ----------
    await R('if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});D.wall.routeRules.ambient.on=true;D.wall.routeRules.ambient.s=6;P.suggest=sgMemNew();ui.amb.seen={};ui.amb.w=null;ambHide();rfsStand("ribeira_palace");tapOpen("ribeira_palace");""');
    const during = await until('!!ph.querySelector(".rt-amb")', 8500); const tapStill = await J('!!ui.tap');
    await R('tapClose();""'); const after = await until('!!ph.querySelector(".rt-amb")', 9000);
    await R('ambHide();ui.amb.seen={};ui.amb.w=null;P.suggest=sgMemNew();ambOffer("ribeira_palace");""'); const shown = await J('!!ph.querySelector(".rt-amb")');
    await R('tapOpen("ribeira_palace");""'); await W(300); const hid = await J('!ph.querySelector(".rt-amb")'); await R('tapClose();ambHide();D.wall.routeRules.ambient.on=false;""');
    ok('[offer] the guide\'s offer waits while On tap is open (the palace held 8.5 s: none), comes after it closes, and an offer showing goes when On tap opens', !during && tapStill && after && shown && hid, { during, tapStill, after, shown, hid });
    // ---------- [words] ----------
    const words = await J('(function(){var out=[],keep=[P.profile.lang,P.profile.audience];["en","pt"].forEach(function(l){["fun","expert"].forEach(function(a){P.profile.lang=l;P.profile.audience=a;emit("profileChanged","t15m");' +
      'D.wall.pois.filter(function(q){return q.card&&!q.soon}).forEach(function(q){var t=rtFill(TXT("rt_ambient"),[rtName(q.id)]);out.push([l,a,q.id,t.split(/\\s+/).length,t])})})});P.profile.lang=keep[0];P.profile.audience=keep[1];emit("profileChanged","t15m");return out})()');
    const longest = words.slice().sort((x, y) => y[3] - x[3])[0];
    ok('[words] the offer\'s line is at most 14 words for every place with a card, EN and PT, Fun and Expert (' + words.length + ' lines; the longest ' + longest[3] + ': "' + longest[4] + '")', words.length >= 20 && words.every(w => w[3] <= 14), words.filter(w => w[3] > 14));
    // ---------- [pointer] ----------
    await R('goScreen("main",{stop:"closed"});ui.camX=0.3;camTurn(0,0,0);renderPhone(false);""'); await W(500);
    const far = await J('(function(){var f=D.wall.pois.filter(function(q){var s=worldToScreen(q.pos.x,q.pos.y);return q.card&&(s.x<0||s.x>ph.offsetWidth)})[0];return f&&f.id})()');
    const ptr0 = await J('[].map.call(ph.querySelectorAll(".mn-ptr"),function(e){return{kit:e.classList.contains("ts-pointer"),look:e.classList.contains("ts-pointer--look-"+D.app.pointing.look),id:e.dataset.mainptr,name:!!e.querySelector(".ts-pointer__name")}})');
    await R(`tapOpen(${JSON.stringify(far)},{find:true});renderPhone(false);""`); await W(400);
    const ptr1 = await J('[].map.call(ph.querySelectorAll(".mn-ptr"),function(e){return{id:e.dataset.mainptr,tg:e.classList.contains("ts-pointer--target")&&e.classList.contains("is-tg")}})'); await R('tapClose();""');
    ok('[pointer] the main screen\'s pointers are the kit\'s Pointer with the host\'s hooks; the place picked in the search is the target (' + ptr0.length + ' pointers)', ptr0.length >= 1 && ptr0.every(x => x.kit && x.look && x.name) && ptr1.length >= 1 && ptr1[0].id === far && ptr1[0].tg, { ptr0, ptr1, far });
    // ---------- [nav] and [card]: the component registry and the kit page ----------
    const kit = await J('(function(){var un=viewAs("kit"),h=kitScreen();un();var d=document.createElement("div");d.innerHTML=h;var fam=[].map.call(d.querySelectorAll(".ts-kit__fam"),function(x){return x.textContent});' +
      'var sec=function(id){return d.querySelector(\'.ts-kit__comp[data-comp="\'+id+\'"]\')};var rows=appCompRows("navBar",{});' +
      'return{family:COMPONENTS.navBar.family,pfam:COMPONENTS.pointer.family,fam:fam,navInNav:!!sec("navBar")&&!!sec("pointer"),refs:(rows.match(/The card&#39;s bar of sections|The card\'s bar of sections/g)||[]).length+(rows.match(/The action bar/g)||[]).length,' +
      'tile:!!(sec("tile")&&sec("tile").querySelector(".ts-tile.ts-card--layout-tile")),tag:!!(sec("card")&&sec("card").querySelector(".ts-panel.ts-card--layout-tag .ts-card__title")),sum:!!(sec("card")&&sec("card").querySelector(".ts-panel.ts-card--layout-summary .ts-card__head .ts-card__thumb"))}})()');
    ok('[nav] the Navigation bar is one component of the Navigation family (with the Pointer), its two users\' settings as reference rows on 1.2.4; the kit page draws the family', kit.family === 'nav' && kit.pfam === 'nav' && kit.fam.indexOf('Navigation') >= 0 && kit.navInNav && kit.refs >= 2, kit);
    ok('[card] the Tile is the Card\'s tile layout; the Card\'s tag and summary stand on Panel', kit.tile && kit.tag && kit.sum, kit);
  } catch (e) { fails++; console.log('FAIL exception ' + (e && e.stack || e)) }
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  process.exit(fails ? 1 : 0);
})();
