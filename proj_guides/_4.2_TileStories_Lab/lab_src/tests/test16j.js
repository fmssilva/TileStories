// test16j (Playwright + the installed Edge, about 2 min): node tests/test16j.js -> PASS/FAIL per check. Round V7d3, the styles' cleanup:
// a domain never asks which style it is in (components, materials, role tokens decide), Aurora a Glass option, Balloon a material a
// component picks, one solver for Azu's balloon, the tablet's line.
// [nolocal]     the ratchet's counts: the .ts-style- selectors outside components/ (and the theme) and the style checks in domain scripts
//               (tools/theme_ratchet.py's rules) at or under tools/theme_ratchet.json, which holds what remains (10 and 4); the moved
//               domains hold none; on the phone the style still decides: the Start's hills seen only in Playful, the Screen | Wall
//               toggle's pick the read glass in Premium and the ink fill in Playful, the search kept straight, its line only in Playful.
// [aurora]      Aurora is Glass's option (Materials, D.app.materials.glass.aurora, On by default; the panel's own option gone): in dark mode
//               the guide's panels show it; a real click on Off gives the panel alone; light mode never.
// [balloonpick] Balloon is a material with its class (ts-mat-balloon): every component with a Material option offers it; picked by a
//               real change of 1.2.4's Icon button › Material, the top row's buttons wear the balloon (its face, its line); the index
//               holds the Balloon rows.
// [azusolve]    one solver: the tour balloon's rest point comes from wpSpotSolve with Azu's feet as a per-candidate obstacles callback (a
//               side the callback blocks is never chosen); on the wall the balloon never meets Azu's feet.
// [line]        the open tablet's line: a chip or a model's name it crosses gives way (hidden), one beside it stays.
// MUTATE=1 (or a list of the families): one break per family turns its check red. Redo by hand: Ask Azu's console, scene v1b_cardwall
// (the tablet), App › 1.2.10 Materials (Glass › Aurora), 1.2.4 Components › Icon button › Material.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const FAM = ['nolocal', 'aurora', 'balloonpick', 'azusolve', 'line'];
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? FAM : process.env.MUTATE.split(',')) : [];
const LAB = path.join(__dirname, '..'), SRC = path.join(LAB, 'src');
// the ratchet's rules (tools/theme_ratchet.py STYLE_SEL, STYLE_CHECK): comments stripped, components/, the theme, the Editor left out
const STYLE_SEL = /\.ts-style-[a-z]+/g, STYLE_CHECK = /classList\.contains\(\s*["']ts-style-|profileNow\(\)\.style\b|profileNow\(\)\.theme\s*[!=]==?|themeStyleOf\(/g;
function scan(extra) {
  const out = {}; const walk = d => fs.readdirSync(d, { withFileTypes: true }).forEach(e => { const f = path.join(d, e.name); if (e.isDirectory()) return walk(f);
    const rel = path.relative(SRC, f).replace(/\\/g, '/'); if (!/\.(js|css)$/.test(rel) || /^(components|editor)\//.test(rel) || rel === 'core/theme.js') return;
    const s = fs.readFileSync(f, 'utf8').replace(/\/\*[\s\S]*?\*\//g, ''); const y = (s.match(STYLE_SEL) || []).length, j = /\.js$/.test(rel) && rel !== 'core/scope.js' ? (s.match(STYLE_CHECK) || []).length : 0;
    if (y || j) out[rel] = { y, j } });
  walk(SRC); Object.assign(out, extra || {}); return out }
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const tsec = n => console.log('TIME ' + n + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  if (MUT.includes('nolocal')) await R('var st=document.createElement("style");st.textContent="#ph{--ts-hills:1!important}";document.head.appendChild(st);""');
  if (MUT.includes('aurora')) await R('panelLight=function(p){return p&&p.lit?"aurora":"none"};""');
  if (MUT.includes('balloonpick')) await R('MATERIALS.filter(function(m){return m.key==="balloon"})[0].cls="";""');
  if (MUT.includes('azusolve')) await R('window.__ws=wpSpotSolve;wpSpotSolve=function(p,w,h,o,m,pr,x){return __ws(p,w,h,o,m,pr,Array.isArray(x)?x:null)};""');
  if (MUT.includes('line')) await R('wpOpenLine=function(){return null};""');
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  await R('ui.device="phone_p";if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t16j")}if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.profile.text="m";P.profile.motion="reduced";P.profile.theme="premium";P.profile.mode="light";P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;G.gd.camPerm="allowed";emit("profileChanged","t16j");renderAll(false);""');
  const base = 'G.gd.camPerm="allowed";if(G.gd.pages)gdPagesEnd("t16j",false);LAB.wpDist=null;if(G.on)stopTour();hideStopUi();if(typeof cwOff==="function")cwOff();closeOverlays();if(ui.tap)tapClose(true);if(LAB.wall!=="lisbon")setWall("lisbon");LAB.ar.dev="tracking";camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);""';
  const look = (st, mode) => R(`P.profile.theme="${st}";P.profile.mode="${mode || 'light'}";emit("profileChanged","t16j");renderAll(false);""`);
  const tap = async sel => { const r = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var b=e.getBoundingClientRect(),x=b.left+b.width/2,y=b.top+b.height/2,h=document.elementFromPoint(x,y);return{x:x,y:y,own:!!h&&(e===h||e.contains(h))}})()`); if (!r) return false;
    if (r.own) await p.mouse.click(r.x, r.y); else await R(`ph.querySelector(${JSON.stringify(sel)}).click();""`); await W(250); return true };
  const toWall = async () => { await R(base); await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400); const t = await tap('.ts-topbar [data-cw="wall"]'); await W(600); return t };

  // ---------- [nolocal] ----------
  const json = JSON.parse(fs.readFileSync(path.join(LAB, 'tools', 'theme_ratchet.json'), 'utf8'));
  const allowed = { y: 0, j: 0 }; Object.values(json).forEach(v => { allowed.y += v.style_selectors || 0; allowed.j += v.style_checks || 0 });
  const now = scan(MUT.includes('nolocal') ? { 'mutant.css': { y: 1, j: 0 } } : null), tot = { y: 0, j: 0 }; Object.values(now).forEach(v => { tot.y += v.y; tot.j += v.j });
  const over = Object.keys(now).filter(f => now[f].y > ((json[f] || {}).style_selectors || 0) || now[f].j > ((json[f] || {}).style_checks || 0));
  const MOVED = ['screen/start.css', 'card/controls.css', 'card/mini-player.css', 'screen/main.css', 'guidance/present.css', 'media/compare.css', 'world/ar-states.css', 'world/card-wall.css', 'world/wall-strip.css', 'world/world-tour.css',
    'world/route-way.js', 'world/wall-welcome.js', 'world/world.js', 'world/on-tap.js', 'screen/capture.js', 'screen/album.js', 'screen/main.js'];
  const still = MOVED.filter(f => now[f]);
  const pg = {};
  for (const s of ['premium', 'playful']) {
    await look(s); await R(base + ';startShow(null,true);clearTimeout(startTimer);ui.startT=null;renderPhone(false);""'); await W(400);
    const st = await J('(function(){var h=ph.querySelector(".st-hill--back");return h?+getComputedStyle(h).opacity:null})()');
    await R(base); await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);""'); await W(400);
    const tg = await J('(function(){var b=ph.querySelector(".ts-topbar .cw-tog__b--on");return b?getComputedStyle(b).backgroundColor:null})()');
    await R(base); await W(300);
    const ar = await J('(function(){var e=ph.querySelector(".mn-search .ts-panel");return e?parseFloat(getComputedStyle(e).borderTopWidth):null})()');
    const tok = await J('{read:themeVar("--ts-glass-read"),ink:themeVar("--ts-glass-over-ink"),ow:parseFloat(themeVar("--ts-outline-width"))||0}');
    pg[s] = { st, tg, ar, tok };
  }
  await R(base);
  const same = await J(`(function(){var d=document.createElement("div");ph.appendChild(d);var f=function(c){d.style.backgroundColor="";d.style.backgroundColor=c;return getComputedStyle(d).backgroundColor};var r={pr:f(${JSON.stringify(pg.premium.tok.read)}),yi:f(${JSON.stringify(pg.playful.tok.ink)})};d.remove();return r})()`);
  ok('[nolocal] the ratchet: ' + tot.y + ' style selectors outside components/ (allowed ' + allowed.y + '), ' + tot.j + ' style checks in domain scripts (allowed ' + allowed.j + '), none over its file\'s count; the moved domains hold none; the style still decides on the phone: the hills only in Playful, the toggle\'s pick read glass (Premium) and ink (Playful), the search\'s straight line only in Playful',
    allowed.y === 10 && allowed.j === 4 && tot.y <= allowed.y && tot.j <= allowed.j && !over.length && !still.length && pg.premium.st === 0 && pg.playful.st === 1 &&
    pg.premium.tg === same.pr && pg.playful.tg === same.yi && pg.premium.ar === 0 && pg.playful.ar >= 2, { tot, allowed, over, still, pg, same });
  tsec('nolocal');

  // ---------- [aurora] ----------
  const au0 = await J('{opt:D.app.materials.glass.aurora,decl:!!MATERIALS[0].opts.filter(function(o){return o.key==="aurora"&&o.def==="on"}).length,panelOpt:!!(COMPONENTS.panel.options||[]).filter(function(o){return o.key==="light"}).length,key:D.app.components.panel.light===undefined}');
  await look('premium', 'dark'); await R(base); await W(300); const d1 = await J('pSkin()');
  await R('ui.tab="app";ui.level=1;ui.stylesPane="materials";ui.op={"ap:mat":true,"ap:mat:glass":true};renderEditor();""'); await W(500);
  const offBtn = await J('!!document.querySelector(\'#ed [data-set="@D.app.materials.glass.aurora"][data-v="off"]\')');
  if (offBtn) { await p.locator('#ed [data-set="@D.app.materials.glass.aurora"][data-v="off"]:visible').first().scrollIntoViewIfNeeded(); await p.locator('#ed [data-set="@D.app.materials.glass.aurora"][data-v="off"]:visible').first().click(); await W(400) }
  const d2 = await J('{skin:pSkin(),opt:D.app.materials.glass.aurora,tour:compHtml("panel",{kind:"solid"}).indexOf("ts-panel--light-none")>=0}');
  if (offBtn) { await p.locator('#ed [data-set="@D.app.materials.glass.aurora"][data-v="on"]:visible').first().click(); await W(400) }
  const d3 = await J('pSkin()'); await look('premium', 'light'); const l1 = await J('pSkin()');
  ok('[aurora] Glass\'s option (On by default; the panel\'s own option and D.app.components.panel.light gone); dark: the guide\'s panels Aurora; a real click on Off: the panel alone (another panel None); On back; light mode never',
    au0.opt === 'on' && au0.decl && !au0.panelOpt && au0.key && d1 === 'aurora' && offBtn && d2.skin === 'dark' && d2.opt === 'off' && d2.tour && d3 === 'aurora' && l1 === 'light', { au0, d1, offBtn, d2, d3, l1 });
  tsec('aurora');

  // ---------- [balloonpick] ----------
  await look('playful');
  const bp0 = await J('{cls:materialOf("balloon").cls,offers:COMP_ORDER.filter(function(id){return compOption(id,"material")}).map(function(id){var c=compOptChoices(id,compOption(id,"material")).filter(function(x){return x[0]==="balloon"})[0];return[id,!!c&&!c[2]]})}');
  await R('ui.tab="app";ui.level=1;ui.stylesPane="style";ui.op={"ap:comp":true,"ap:c:iconButton":true};renderEditor();""'); await W(500);
  const SEL = '[data-sel="@D.app.components.iconButton.material"]';
  const sel = await J('document.querySelector(' + JSON.stringify('#ed select' + SEL) + ')?' + JSON.stringify(SEL) + ':null');
  if (sel) { await p.locator('#ed select' + sel + ':visible').first().scrollIntoViewIfNeeded(); await p.locator('#ed select' + sel + ':visible').first().selectOption('balloon'); await W(500) }
  await R(base); await W(400);
  const bp1 = await J('(function(){var d=[].filter.call(ph.querySelectorAll(".mn-top .ts-ibtn--material-balloon .ts-ibtn__disc"),function(e){return e.getClientRects().length&&!e.closest(".fd-box")})[0];if(!d)return{worn:false,val:pv("D.app.components.iconButton.material")};var cs=getComputedStyle(d);var t=document.createElement("i");t.style.backgroundColor=themeVar("--ts-mat-balloon");ph.appendChild(t);var face=getComputedStyle(t).backgroundColor;t.remove();return{worn:true,val:pv("D.app.components.iconButton.material"),bw:parseFloat(cs.borderTopWidth),bg:cs.backgroundColor,face:face}})()');
  if (sel) { await R('ui.tab="app";ui.level=1;ui.stylesPane="style";ui.op={"ap:comp":true,"ap:c:iconButton":true};renderEditor();""'); await W(400); await p.locator('#ed select' + sel + ':visible').first().selectOption('solid'); await W(300) }
  const idx = fs.readFileSync(path.join(LAB, '..', '..', '..', 'TileStories', 'Assets', 'Framework', 'PoiEditor', 'EditorIndex.json'), 'utf8');
  const rows = ['D.app.materials.balloon.outline', 'D.app.materials.balloon.tape', 'D.app.materials.balloon.post', 'D.app.materials.glass.aurora'].filter(k => idx.indexOf('"' + k + '"') < 0);
  ok('[balloonpick] Balloon a material with its class; every component with a Material option offers it; a real pick of Icon button › Material = Balloon dresses the top row\'s buttons (the line, the balloon\'s face); the index holds the Balloon and Aurora rows',
    bp0.cls === 'ts-mat-balloon' && bp0.offers.length >= 5 && bp0.offers.every(o => o[1]) && !!sel && bp1.worn && bp1.val === 'balloon' && bp1.bw >= 2 && bp1.bg === bp1.face && !rows.length, { bp0, sel, bp1, rows });
  tsec('balloonpick');

  // ---------- [azusolve] ----------
  await look('premium'); await R(base);
  const pure = await J('(function(){var p=placeById("ribeira_palace"),s0=wpSpotSolve(p,120,60,{gap:28},1e4,""),k=s0&&s0.side,s1=wpSpotSolve(p,120,60,{gap:28},1e4,"",function(b,side){return side===k?[b]:[]});return{k:k,k1:s1&&s1.side,src:/wpSpotSolve/.test(String(wtHomeSolve))&&!/C\\.forEach/.test(String(wtHomeSolve))}})()');
  await R('pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);startTour();""'); await W(1500); await R('wtFromCard();""'); await W(2000);
  const wall = await J('(function(){if(!ui.wt||!ui.wt.on)return{on:false};var p=placeById(ui.wt.place),b=ui.wt.ballBox||(function(){var e=ph.querySelector(".wt-ball");return e?phRect(e):null})();if(!b)return{on:true,ball:false};var B={x:b.l!=null?b.l:b.x,y:b.t!=null?b.t:b.y,w:b.w,h:b.h},k=ui.wt.homeAt,xf=wtAzuObstacles(p,wtAzuSize(),16,ph.offsetWidth-16),ob=xf(B,k);return{on:true,ball:true,k:k,side:ui.wt.side,hit:ob.some(function(r){return r!==B&&lbHit(B,r,0)})}})()');
  await R('if(G.on)stopTour();""'); await R(base);
  ok('[azusolve] one solver: wtHomeSolve places through wpSpotSolve (its own candidates gone); a side the obstacles callback blocks is never chosen; on the wall the balloon\'s side is a solver side and never meets Azu\'s feet',
    pure.src && !!pure.k && !!pure.k1 && pure.k1 !== pure.k && wall.on && wall.ball && /^(r|l|t|b|tr|tl|br|bl)$/.test(wall.k) && !wall.hit, { pure, wall });
  tsec('azusolve');

  // ---------- [line] ----------
  await look('playful'); await toWall();
  const ln = await J('(function(){var L=wpOpenLine();if(!L)return{line:false};var mx=(L.A.x+L.E.x)/2,my=(L.A.y+L.E.y)/2,mk=function(x,y,id){var d=document.createElement("div");d.innerHTML=compHtml("recon",{id:"paco_hero",compact:true});var e=d.firstElementChild;e.setAttribute("data-t16j",id);e.style.position="absolute";e.style.right="auto";e.style.bottom="auto";e.style.width="max-content";e.style.height="auto";e.style.left=(x-20)+"px";e.style.top=(y-10)+"px";ph.appendChild(e);return e};' +
    'var on=mk(mx,my,"on"),pb=wpOpenBox(),off=mk(20,300,"off"),ow=off.offsetWidth||120,oh=off.offsetHeight||28,spot=null;for(var yy=0.2;yy<0.85&&!spot;yy+=0.04)for(var xx=0.02;xx<0.9&&!spot;xx+=0.06){var x=ph.offsetWidth*xx,y=ph.offsetHeight*yy,R={l:x,t:y,w:ow,h:oh};if(x+ow<ph.offsetWidth&&!worldBoxUnder(R)&&!wpSegHits(L,R,16)&&!(R.l<pb.l+pb.w+8&&R.l+R.w>pb.l-8&&R.t<pb.t+pb.h+8&&R.t+R.h>pb.t-8))spot={x:x,y:y}}if(spot){off.style.left=spot.x+"px";off.style.top=spot.y+"px"}worldHideUnder();var r={line:true,hit:wpSegHits(L,phRect(on),0),on:on.classList.contains("ws-under"),offHit:wpSegHits(L,phRect(off),0),off:off.classList.contains("ws-under"),spot:spot,offR:phRect(off),offUnder:worldBoxUnder(phRect(off)),pb:pb,cut:wpSegHits({A:{x:0,y:0},E:{x:100,y:100}},{l:40,t:40,w:10,h:10},0),miss:wpSegHits({A:{x:0,y:0},E:{x:100,y:100}},{l:80,t:0,w:10,h:10},0)};on.remove();off.remove();return r})()');
  const shown = await J('(function(){var L=wpOpenLine();return[].filter.call(ph.querySelectorAll(".mn-ptr,.ts-model-wall__label,.ts-recon"),function(e){return e.getClientRects().length&&!e.classList.contains("ws-under")&&getComputedStyle(e).visibility!=="hidden"&&L&&wpSegHits(L,phRect(e),0)}).length})()');
  ok('[line] the tablet\'s line: a chip on it gives way (hidden), one off it stays; no chip or model name shown on the line; the segment test cuts and misses',
    ln.line && ln.hit && ln.on && !ln.offHit && !ln.off && ln.cut && !ln.miss && shown === 0, { ln, shown });
  tsec('line');

  await R(base);
  ok('no page errors', !errs.length, errs.slice(0, 3));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
