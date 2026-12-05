// test15v (about 1 min, Edge over the local server): node tests/test15v.js -> PASS/FAIL per check. Round V3: Settings, Explore and
// You as validated for M2b5 and M2b6 (the console's shell_settings scene and real taps).
// [scene]  the console's shell_settings: Settings over a dimmed screen, a tap on the dim closes it; Adaptive Off holds the visit's
//          choices with one line why; Look and reading missing from the list still shows (F12).
// [dim]    by real taps on a tablet held sideways: the card's gear opens Settings, a tap beside the sheet (on the dim) closes it.
// [help]   How to use the card is one more Help and about row (a chevron row), never an outlined button.
// [areas]  App › 1.3.3 › Settings shows › Areas: the item list, its fixed areas (Look and reading, Sound and motion) always on.
// [you]    You's four numbers (the Expert's three and the album's: Album On = All; since V7d3 the album is content, never the style's) two by two on a phone held up, one row on a tablet held sideways; no number
//          broken over two lines.
// MUTATE=1: Settings without its dim and You's four numbers in one row: [scene], [dim] and [you] fail.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')) };
  const MUT = !!process.env.MUTATE;
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = dev => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15v")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();ui.fbx.consent=false;fbConsentDraw();setWall("lisbon");LAB.noCamera=false;closeOverlays();ui.device="' + dev + '";P.profile.theme="premium";P.profile.mode="light";P.profile.text="m";P.profile.lang="en";P.profile.audience="expert";emit("profileChanged","t15v");goScreen("main",{stop:"closed",reset:true});renderPhone(false);';
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1],r[2]]})`);
  if (MUT) {
    await R('var __sp=settingsPanel;settingsPanel=function(){return __sp().replace(/<span class="ts-sheet__dim vset-dim"[^>]*><\\/span>/,"")};var st=document.createElement("style");st.textContent=".you-stats--4{grid-template-columns:repeat(4,minmax(0,1fr))!important}";document.head.appendChild(st);""');
    console.log('MUTATION: Settings without its dim; You\'s four numbers in one row');
  }
  await R(base('phone_p') + '""'); await W(400);

  // ---------- [scene] ----------
  const sc = await scene('shell_settings');
  ok('[scene] the console\'s shell_settings: ' + sc[1], sc[0] === true, sc);
  tsec('scene');

  // ---------- [dim] ----------
  await R(base('tablet_l') + 'goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(800);
  await p.locator('#ph .mn-tbtns [data-maintop="settings"]').first().click(); await W(500);
  const open = await J('(function(){var v=ph.querySelector(".vset"),q=ph.getBoundingClientRect(),r=v?v.getBoundingClientRect():null;return{open:overlayOn("settings"),dim:!!ph.querySelector(".vset-dim"),x:q.left+12,y:q.top+q.height/2,inside:r?r.left>q.left+12:false}})()');
  if (open.dim) { await p.mouse.click(open.x, open.y); await W(400) }
  const shut = await J('({open:overlayOn("settings"),left:!!ph.querySelector(".vset,.vset-dim")})');
  ok('[dim] real taps, tablet held sideways: the gear opens Settings over the dim; a tap beside the sheet closes it', open.open && open.dim && open.inside && !shut.open && !shut.left, { open, shut });
  tsec('dim');

  // ---------- [help] ----------
  await R(base('phone_p') + 'openOverlay("settings");renderPhone(true);""'); await W(300);
  const how = await J('(function(){var h=ph.querySelector(".vset .vhow");return h?{row:h.classList.contains("vlink"),chev:!!h.querySelector(".ts-icon"),words:h.textContent.trim(),how:h.dataset.howto}:null})()');
  ok('[help] How to use the card is one more Help and about row with its chevron', how && how.row && how.chev && how.words === 'How to use the card' && how.how === '1', how);
  tsec('help');

  // ---------- [areas] ----------
  await R(base('phone_p') + 'ui.level=1;edGoNode("1.3.3|ap:set");ui.op["il:setareas"]=true;D.app.settings.areas.forEach(function(x,i){ui.op["il:setareas:"+i]=true});renderEditor();""'); await W(800);
  const ar = await J('(function(){var f=ed.querySelector(\'[data-fo="il:setareas"]\');if(!f)return null;var t=f.textContent;return{items:D.app.settings.areas.map(function(x){return x.section}),always:(t.match(/Always/g)||[]).length,look:/Look and reading/.test(t),sound:/Sound and motion/.test(t)}})()');
  ok('[areas] App › 1.3.3 › Settings shows › Areas: the item list of Settings\' areas; Look and reading and Sound and motion always on', ar && ar.items.length >= 6 && ar.always >= 2 && ar.look && ar.sound, ar);
  tsec('areas');

  // ---------- [you] ----------
  const rows = dev => R(base(dev) + 'P.profile.theme="playful";D.app.album.on="all";emit("profileChanged","t15v");P.favourites=[D.wall.pois[1].id];goScreen("you");renderPhone(false);""').then(() => W(500)).then(() =>
    J('(function(){var t=[].map.call(ph.querySelectorAll(".you-stat"),function(e){return Math.round(e.getBoundingClientRect().top)}),n=[].map.call(ph.querySelectorAll(".you-stat > b"),function(e){var r=e.getBoundingClientRect(),lh=parseFloat(getComputedStyle(e).lineHeight)||parseFloat(getComputedStyle(e).fontSize);return r.height/lh});return{n:t.length,rows:t.filter(function(v,i){return t.indexOf(v)===i}).length,lines:Math.max.apply(null,n)}})()'));
  const yp = await rows('phone_p'), yt = await rows('tablet_l');
  ok('[you] four numbers: two by two on a phone held up, one row on a tablet held sideways, each number on one line', yp.n === 4 && yp.rows === 2 && yt.rows === 1 && yp.lines < 1.6, { yp, yt });
  tsec('you');

  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) } finally { await b.close() }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
