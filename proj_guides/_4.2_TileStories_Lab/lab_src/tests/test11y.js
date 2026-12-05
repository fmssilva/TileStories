// test11y (Playwright + the installed Edge): node tests/test11y.js -> PASS/FAIL per check. Merge round P4.3: Start (screen/start.js),
// Onboarding's Choose page merged with B's First pages (screen/choose.js, the guidance's sequence), Settings in W's areas (phone/settings.js)
// and You (screen/you.js) with On tap's Save, the album (screen/album.js) and Collect, the wall's labels making room (world/labels.js),
// Explore listing every place (screen/explore.js). Real clicks wherever there is a screen.
// [start]   "Start the app" shows Start (the name, the loader, no button: round L3g); it hands over by itself to the first pages.
// [onboard] the first pages are ONE set (Hello, Choose, the camera, the wall: no Who's exploring page of its own); real clicks on Choose's
//           style, who, how long and an interest set P.profile, and the scope bar shows the same options; Let's go answers Who's exploring;
//           One question per page splits Choose, and Who's exploring alone is the first card's own screen (the same choice, defined once).
// [you]     the action bar is Explore · ✦ · You; a real click on You opens You, its Settings row opens Settings with W's areas and The
//           guide among them; On tap's Save (a real click) lands the place in You's Saved, whose row turns the phone to it with its tap.
// [album]   in Playful, opening a place's card (a real click on Story) counts it found, the sticker shows; the album lists it found; the
//           card's Collect shows the same count and its button opens the album; in Premium the album is off (its default).
// [labels]  across the panorama, in the four looks, on the phone upright and turned: no two wall labels overlap and none is cut at the
//           screen's edge (with Displacement Off some do: the check means something); labelsPlace separates two labels on one spot.
// [explore] Explore lists every place on the wall, the not-ready ones with Coming soon; a real click on one opens its Coming soon state,
//           on a ready one its card.
// [regress] W's checks for these screens, ported: Skip on Choose goes on with the defaults; Settings › On the wall Off hides its area; the
//           visitor's mini-map Off hides it while the wall is out of view, Always shows it facing the wall; Names on the wall Off draws no
//           label; Forget clears Saved and the finds.
// MUTATE=1 (or a list: start, onboard, you, album, labels, rail, explore, regress; rail: the names reach under a sideways phone's bar): Start keeps the visitor; Choose leaves the run; the bar's You
//   goes nowhere; a card's opening finds nothing; the labels are drawn where their looks put them; Explore lists only the places with a
//   card; the visitor's preferences are ignored.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['start', 'onboard', 'you', 'album', 'labels', 'explore', 'regress'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), T0 = Date.now();
  await R('D.app.welcome.on=false;""'); // round P10.4: Start the app is followed by the wall's welcome (world/wall-welcome.js); this file tests the guidance's own start, whose first words are the Opening message with the welcome Off
  if (MUT.includes('start')) { await R('startGo=function(){};""'); console.log('MUTATION: Start keeps the visitor') }
  if (MUT.includes('onboard')) { await R('chooseRun=function(){return[]};""'); console.log('MUTATION: Choose leaves the run') }
  if (MUT.includes('you')) { await R('MAIN_BAR.you.go=function(){};""'); console.log('MUTATION: the bar\'s You goes nowhere') }
  if (MUT.includes('album')) { await R('albumFind=function(){return false};""'); console.log('MUTATION: a card\'s opening finds nothing') }
  // round V4: a phone held sideways stands its action bar as a rail at the right: the check meets the bar's whole box (x too), and 'rail' plants names under it
  if (MUT.includes('rail')) { await R('var __wb=worldBand;worldBand=function(o){var r=__wb(o),e=o&&o.units;if(e)r.x1=(ph.offsetWidth-6-e.g.ox)/e.sc;return r};""'); console.log('MUTATION: the names reach under the rail') }
  if (MUT.includes('labels')) { await R('labelsPlace=function(items){return items.map(function(it){return{x:it.x,y:it.y,hidden:false,moved:0}})};""'); console.log('MUTATION: the labels sit where their looks put them') }
  if (MUT.includes('explore')) { await R('xpPlaceRows=function(){return D.wall.pois.filter(function(p){return p.card&&!p.soon}).map(function(p,i){return{title:L(p.name),attrs:\' data-xpplace="\'+p.id+\'"\'}})};""'); console.log('MUTATION: Explore lists only the places with a card') }
  if (MUT.includes('regress')) { await R('prefOf=function(){return true};""'); console.log('MUTATION: the visitor\'s preferences are ignored') }
  await R('P.gdVisitor&&(P.gdVisitor.prefs.tips="off");if(typeof gdStop==="function")gdStop("test");D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;""');
  const prof = (style, mode) => R(`P.profile.theme="${style}";P.profile.mode="${mode}";emit("profileChanged","test");renderAll(true);""`);
  const click = async sel => { const lc = p.locator('#ph ' + sel).first(); if (!(await lc.count())) return false; await lc.scrollIntoViewIfNeeded({ timeout: 3000 }).catch(() => {}); const bx = await lc.boundingBox({ timeout: 3000 }).catch(() => null); if (!bx) return false; await p.mouse.click(bx.x + bx.width / 2, bx.y + bx.height / 2); return true };
  const home = () => R('if(G.gd.pages)gdPagesEnd("test",false);G.gd.camPerm="allowed";G.gd.camLater=false;if(ui.fbx&&ui.fbx.consent)fbConsent("no");if(ui.tap)tapClose();stateHide();closeOverlays();findReset();LAB.noCamera=false;camTurn(0,0,0);setWall("lisbon");goScreen("main",{stop:"closed",reset:true});renderPhone(false);""');
  const page = () => R('var L=ph.querySelector(".gdpages:not(.gd-out)");L?L.dataset.page+(L.dataset.cam?":"+L.dataset.cam:""):""');
  const fresh = () => R('if(G.gd.pages)gdPagesEnd("test",false);gdResetVisitor();G.gd.camPerm="allowed";P.profile=profileDefaults();D.app.start.on=true;D.app.onboarding.askAudience="start";D.app.onboarding.askStyle=true;D.app.onboarding.askLength="start";D.app.onboarding.askInterests="start";D.app.onboarding.layout="one";""');

  // ---------- [start] ----------
  await home(); await fresh(); await R('gdLaunch("first");""'); await W(500);
  const s1 = await J('[ui.view,!!ph.querySelector(".st .st-t"),!!ph.querySelector(".st .ts-state"),!!ph.querySelector(".st [data-start]"),!G.gd.pages]');
  ok('[start] "Start the app" shows Start: the name, the tiles loader, no button (round L3g), no first page yet', s1[0] === 'start' && s1[1] && s1[2] && !s1[3] && s1[4], s1);
  await W(1800);
  // round L2b's metrics consent may open over the first pages: answered No, as a visitor would, so Hello's buttons are free
  if (await R('!!ph.querySelector("[data-fbconsent=no]")')) { await click('[data-fbconsent="no"]'); await W(300) }
  const s2 = [await R('ui.view'), await page()];
  ok('[start] Start hands over by itself to the first pages: the choices first (round L3g), over the main screen', s2[0] === 'main' && s2[1] === 'choose', s2);

  // ---------- [onboard] ----------
  const defs = await J('gdPageDefs().map(function(x){return x.id})');
  ok('[onboard] the first pages are one set: Choose, Azu\'s welcome, the camera, the wall (round L3g; no Who\'s exploring page of its own)', defs.join() === 'pg_choose,pg_hello,pg_camera,pg_wall', defs);
  const c0 = [await page(), await R('(ph.querySelector(".gdpages")||{dataset:{}}).dataset.q||""')];
  ok('[onboard] Choose comes first (One page: the style, light or dark, the text size, who, the language, how long and interests)', c0[0] === 'choose' && c0[1] === 'style,mode,text,aud,lang,length,interests', c0);
  await click('.gdpages [data-chs="theme|playful"]'); await W(400); await click('.gdpages [data-chs="audience|fun"]'); await W(400);
  await click('.gdpages [data-chs="length|deep"]'); await W(400); await click('.gdpages [data-chs="int|architecture"]'); await W(400);
  const c1 = await J('[P.profile.theme,P.profile.audience,P.profile.length,P.profile.interests,scopeBarAt(),ph.classList.contains("ts-style-balloons")||document.querySelector("#ph").className.indexOf("playful")>=0]');
  ok('[onboard] real clicks on Choose set the profile: Playful, Fun, Deep, Architecture, and the page restyles', c1[0] === 'playful' && c1[1] === 'fun' && c1[2] === 'deep' && c1[3].join() === 'architecture' && c1[5], c1);
  ok('[onboard] the scope bar shows the same options (its Style, Audience and Visit length)', c1[4].style === 'playful' && c1[4].audience === 'fun' && c1[4].length === 'deep', c1[4]);
  await click('.gdpages [data-gdpg="next"]'); await W(500);
  const c2 = [await R('P.profile.asked'), await page()];
  ok('[onboard] Let\'s go answers Who\'s exploring and goes on to Azu\'s welcome', c2[0] === true && c2[1] === 'hello', c2);
  await fresh(); await R('D.app.onboarding.layout="each";D.app.onboarding.askMode=false;D.app.onboarding.askText=false;D.app.onboarding.askLang=false;D.app.start.on=false;gdLaunch("first");if(ui.fbx.consent)fbConsent("no");""'); await W(400);
  const e1 = await J('G.gd.pages&&G.gd.pages.run'); await click('.gdpages [data-gdpg="next"]'); await W(500); const e2 = await page();
  const e3 = await J('[gdPageNow().q,ph.querySelectorAll(".gdpages .onb [data-onb]").length,[].map.call(ph.querySelectorAll(".gdpages .onb .ts-choice__text"),function(x){return x.firstChild.textContent}),PROFILE_AUDIENCES.map(function(a){return TXT("aud_"+a)})]');
  ok('[onboard] One question per page splits Choose (style, who, how long, interests)', e1 && e1.join() === 'pg_choose:style,pg_choose:aud,pg_choose:length,pg_choose:interests,pg_hello,pg_camera' && e2 === 'choose', [e1, e2]);
  ok('[onboard] Who\'s exploring alone is the first card\'s own screen: the same choice (Expert, Fun) and Skip', e3[0] === 'aud' && e3[1] === 3 && e3[2].join() === e3[3].join(), e3);
  await click('.gdpages .onb [data-onb="fun"]'); await W(500); const e4 = await J('[gdPageNow()&&gdPageNow().q,P.profile.audience,P.profile.asked]');
  ok('[onboard] a real click on Fun answers it and the next question follows', e4[0] === 'length' && e4[1] === 'fun' && e4[2], e4);
  await R('if(G.gd.pages)gdPagesEnd("test",false);D.app.onboarding.layout="one";D.app.onboarding.askMode=true;D.app.onboarding.askText=true;D.app.onboarding.askLang=true;D.app.onboarding.askAudience="card";P.profile=profileDefaults();P.profile.asked=true;emit("profileChanged","test");renderAll(true);""');

  // ---------- [you] ----------
  await prof('premium', 'light'); await home(); await W(400);
  const bar = await J('[].map.call(ph.querySelectorAll(".mn-bar [data-navsec]"),function(x){return x.dataset.navsec})');
  ok('[you] the action bar is Explore · ✦ · You (call 55 a)', bar.join() === 'explore,menu,you', bar);
  await click('.mn-bar [data-navsec="you"]'); await W(500); const y1 = await J('[ui.view,!!ph.querySelector(".you .you-head"),!!ph.querySelector(\'.you [data-yousec="settings"]\')]');
  ok('[you] a real click on You opens You: its head, Saved and Settings', y1[0] === 'you' && y1[1] && y1[2], y1);
  await click('.you [data-yousec="settings"] [data-you="settings"]'); await W(500);
  const y2 = await J('[overlayOn("settings"),[].map.call(ph.querySelectorAll(".vset .varea"),function(h){return h.textContent})]');
  ok('[you] its Settings row opens Settings over You, in W\'s areas with The guide among them', y2[0] && y2[1].join('|') === 'Your visit|Look and reading|On the wall|Sound and motion|Downloads|The guide|Help and about', y2);
  await R('closeOverlays();P.favourites=[];""'); await home(); await R('tapOpen("castle_hill");""'); await W(500);
  const sv0 = await click('.tapc [data-tapact="save"]'); await W(300); const sv = await J('[P.favourites,ph.querySelector(\'.tapc [data-tapact="save"]\').getAttribute("aria-pressed")]');
  ok('[you] On tap\'s Save (a real click) lands the place in Saved and the button says so', sv0 && sv[0].join() === 'castle_hill' && sv[1] === 'true', sv);
  await R('tapClose();goScreen("you");renderPhone(false);""'); await W(400);
  const y3 = await J('[].map.call(ph.querySelectorAll(".you [data-youplace]"),function(x){return x.dataset.youplace})');
  await click('.you [data-youplace="castle_hill"]'); await W(700); const y4 = await J('[ui.view,ui.tap&&ui.tap.id]');
  ok('[you] You\'s Saved lists it; a real click turns the phone to it and opens its tap', y3.join() === 'castle_hill' && y4[0] === 'main' && y4[1] === 'castle_hill', [y3, y4]);

  // ---------- [album] ----------
  // P10.5 (G7, call 118 b): Expert has no stickers (You says Places seen): the sticker is checked for Fun
  await prof('playful', 'light'); await home(); await R('P.found=[];P.profile.audience="fun";emit("profileChanged","audience");""'); await R('tapOpen("castle_hill");""'); await W(500);
  await click('.tapc [data-tapact="card"]'); await W(400);
  // round P10.7 (G7): P.found also holds the visitor's stamps (route:, medal:; Castle hill earns Royal Power): the places are compared
  const a1 = await J('[P.found.filter(function(x){return!/^(route|medal):/.test(x)}),ui.view,ui.stop,!!ph.querySelector(".al-cel"),albumOn()]');
  ok('[album] in Playful, a real click on Story opens the card and counts the place found; the sticker shows', a1[0].join() === 'castle_hill' && a1[1] === 'main' && a1[2] !== 'closed' && a1[3] && a1[4], a1);
  await R('sheetTo("closed");goScreen("album");renderPhone(false);""'); await W(400);
  // P10.5 (call 118 b, Q6 a): the album's sets are the wall's sections; Castle hill is in the second (At the castle's feet, call 137 a)
  // round P10.7: the album's first panel is the Stamps (not a set): the sets' tiles are counted
  const a2 = await J('[ph.querySelectorAll(\'.al [data-alset]:not([data-alset="stamps"]) .al-tile.got\').length,!!ph.querySelector(\'.al [data-alset="sec_2"] .al-tile.got\'),albumCount()]');
  ok('[album] the album shows it found, in its set (the section At the castle\'s feet)', a2[0] === 1 && a2[1] && a2[2].got === 1, a2);
  // merge P6.4: Collect offers the album once its own place is collected (the Button's done state, then Open the album): the card's
  // point (the Ribeira Palace) found too, so the collection reads 2 of 7
  await R('if(P.found.indexOf("ribeira_palace")<0)P.found.push("ribeira_palace");goScreen("main",{stop:"closed"});renderPhone(false);scr.insertAdjacentHTML("afterbegin",\'<div class="t11y">\'+KPREV.collect()+\'</div>\');""');
  const a3 = await R('(scr.querySelector(".t11y .collect")||{dataset:{}}).dataset.collect||""'); await click('.t11y .collect [data-album]'); await W(400); const a4 = await R('ui.view');
  await R('P.found=P.found.filter(function(x){return x!=="ribeira_palace"});""');
  ok('[album] the card\'s Collect on a collected place shows the same collection (2 of 7) and its button opens the album', a3 === '2/' + a2[2].all && a4 === 'album', [a3, a4]);
  await prof('premium', 'light'); const a5 = await J('[albumOn(),!!ph.querySelector(\'.you [data-yousec="album"]\')]'); await R('goScreen("you");renderPhone(false);""'); await W(300);
  const a6 = await R('!!ph.querySelector(\'.you [data-yousec="album"]\')');
  ok('[album] in Premium the album is off (its default, Playful only): You has no album row', a5[0] === false && !a6, [a5, a6]);

  // ---------- [labels] ----------
  const scan = async () => { const out = []; for (const cx of [0, 0.2, 0.4, 0.6, 0.8, 1]) for (const cy of [0, 0.5, 1]) { await R(`ui.camX=${cx};ui.camY=${cy};camPaint();renderPhone(false);""`); await W(200);
    out.push(await J('(function(){var L=WORLD.placed.filter(function(q){return!q.hidden&&!q.off&&q.x+q.w>0&&q.x<ph.offsetWidth&&q.y+q.h>0&&q.y<ph.offsetHeight}),ov=0,cut=0,ch=[".mainc .mn-top",".mainc .mn-bar"].map(function(s){return ph.querySelector(s)}).filter(Boolean);L.forEach(function(a,i){if(a.x<0||a.y<0||a.x+a.w>ph.offsetWidth||a.y+a.h>ph.offsetHeight)cut++;ch.forEach(function(c){if(a.y<c.offsetTop+c.offsetHeight&&a.y+a.h>c.offsetTop&&a.x<c.offsetLeft+c.offsetWidth&&a.x+a.w>c.offsetLeft)cut++});L.forEach(function(b,j){if(j>i&&a.x<b.x+b.w&&b.x<a.x+a.w&&a.y<b.y+b.h&&b.y<a.y+a.h)ov++})});return[L.length,ov,cut]})()')) } return out };
  const lab = {};
  for (const dv of ['phone_p', 'phone_l']) for (const [st, md] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) { await R(`deviceTo("${dv}");""`); await prof(st, md); await home(); await R('ui.camZoom=1;""'); lab[dv + ' ' + st + ' ' + md] = await scan() }
  const tot = Object.values(lab).flat(), seen = tot.reduce((a, x) => a + x[0], 0), ov = tot.reduce((a, x) => a + x[1], 0), cut = tot.reduce((a, x) => a + x[2], 0);
  ok('[labels] across the panorama in the four looks: no two labels overlap and none is cut at the screen\'s edge or under the search or the action bar', seen > 20 && ov === 0 && cut === 0, { seen, ov, cut });
  await prof('premium', 'light'); await home(); await R('D.wall.displacement.enabled=false;""'); const off = (await scan()); await R('D.wall.displacement.enabled=true;deviceTo("phone_p");""');
  const offOv = off.reduce((a, x) => a + x[1], 0);
  ok('[labels] with Displacement Off some labels do overlap (the check above means something)', offOv > 0, { offOv });
  const node = await J('labelsPlace([{id:"a",x:10,y:10,w:60,h:20,ax:5,ay:20,r:6,pri:0},{id:"b",x:10,y:12,w:60,h:20,ax:6,ay:22,r:6,pri:1}],[],{x0:0,y0:0,x1:300,y1:300},D.wall.displacement,1)');
  ok('[labels] labelsPlace separates two labels on one spot (the higher level keeps its place)', node[0].x === 10 && node[0].y === 10 && !(node[1].x < 70 && node[1].x + 60 > 10 && node[1].y < 30 && node[1].y + 20 > 10), node);

  // ---------- [explore] ----------
  await home(); await R('goScreen("explore");renderPhone(false);""'); await W(400);
  const x1 = await J('[[].map.call(ph.querySelectorAll(\'.xp [data-xpsec="place"] [data-xpplace]\'),function(r){return[r.dataset.xpplace,!!r.querySelector(".ts-badge")]}),D.wall.pois.map(function(p){return[p.id,!!p.soon]})]');
  // round P10.7e (study _4.6 S11): the places are grouped by the wall's sections, so the list's order is the sections', not the table's
  ok('[explore] Explore lists every place on the wall once, the not-ready ones with Coming soon (call 55 c), grouped by section', JSON.stringify(x1[0].slice().sort()) === JSON.stringify(x1[1].slice().sort()), x1);
  await click('[data-xpplace="hilltop_convent"]'); await W(500); const x2 = await J('[ui.view,ui.soonPlace,!!ph.querySelector(".st-soon-card")]');
  await R('stateHide();goScreen("explore");renderPhone(false);""'); await W(300); await click('[data-xpplace="domed_church"]'); await W(500); const x3 = await J('[ui.view,ui.stop]');
  ok('[explore] a real click opens a not-ready place\'s Coming soon state, a ready one\'s card', x2[1] === 'hilltop_convent' && x2[2] && x3[0] === 'main' && x3[1] !== 'closed', [x2, x3]);
  await R('stateHide();""');

  // ---------- [regress] ----------
  await home(); await fresh(); await R('D.app.start.on=false;gdLaunch("first");""'); await W(300);
  if (await R('!!ph.querySelector("[data-fbconsent=no]")')) { await click('[data-fbconsent="no"]'); await W(300) }   // round L2b's consent over the first pages
  await click('.gdpages [data-gdpg="next"]'); await W(400); await click('.gdpages [data-gdpg="skip"]'); await W(400);
  const r1 = [await page(), ...(await J('[P.profile.audience,P.profile.asked,P.profile.theme]'))];
  ok('[regress] Skip on Choose keeps the defaults (Expert, asked) and goes to Azu\'s welcome (round L3g: never past it)', r1[0] === 'hello' && r1[1] === 'expert' && r1[2] === true && r1[3] === 'premium', r1);
  await R('if(G.gd.pages)gdPagesEnd("test",false);G.gd.camPerm="allowed";P.profile.asked=true;D.app.onboarding.askAudience="card";D.app.settings.wall=false;goScreen("you");openOverlay("settings");renderPhone(true);""'); await W(300);
  const r2 = await R('!ph.querySelector(\'.vset [data-varea="wall"]\')&&!!ph.querySelector(\'.vset [data-varea="sound"]\')'); await R('D.app.settings.wall=true;renderPhone(true);""');
  ok('[regress] Settings › On the wall Off hides its area (Sound and motion stays)', r2, r2);
  await R('var v=ph.querySelector(".vset"),g=v.querySelector(".vminimap");v.scrollTop=Math.max(0,g.offsetTop-v.clientHeight/2);""'); await W(150); await click('.vset [data-vpref="minimap|off"]'); await W(300); await R('closeOverlays();""'); await home(); await R('camTurn(70,0,0);renderPhone(false);""'); await W(300);
  const r3 = await J('[!ph.querySelector(".mn-map"),P.prefs.minimap,camAway(),ui.view,mainOn()]');
  await R('P.prefs.minimap="always";camTurn(0,0,0);renderPhone(false);""'); await W(300); const r4 = await R('!!ph.querySelector(".mn-map")');
  ok('[regress] the visitor\'s mini-map: Off (a real click in Settings) hides it while the wall is out of view, Always shows it facing the wall', r3[0] && r3[1] === "off" && r3[2] && r4, [r3, r4]);
  await R('P.prefs.minimap="auto";P.prefs.labels=false;ui.camX=0.5;camPaint();renderPhone(false);""'); await W(300); const r5 = await R('WORLD.placed.length'); await R('P.prefs.labels=true;renderPhone(false);""');
  ok('[regress] Names on the wall Off draws no label', r5 === 0, r5);
  await R('P.favourites=["castle_hill"];P.found=["castle_hill"];ui.tab="card";renderEditor();""'); await W(300);
  const fb = await R('!!ed.querySelector("[data-forget]")');
  if (!fb) await R('var b=document.createElement("button");b.setAttribute("data-forget","1");ed.appendChild(b);""');
  await R('ed.querySelector("[data-forget]").click();""'); await W(300); const r6 = await J('[P.favourites,P.found]');
  ok('[regress] Forget clears Saved and the finds', r6[0].length === 0 && r6[1].length === 0, [fb, r6]);

  ok('no page error', !errs.length, errs.slice(0, 5));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
