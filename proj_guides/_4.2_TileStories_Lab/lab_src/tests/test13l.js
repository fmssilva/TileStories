// test13l (about 1 min, Edge over the local server): node tests/test13l.js -> PASS/FAIL per check. Round P10.7b (call 141 a; study _4.6
// S1, S5, S10, §8's P10.7b row): one finder, suggestions as you type, one list, by real typing, keys and clicks on the Lab page.
// [scene]    the console's fs_suggest and fs_keys pass (type "chu": the rows with category, bold letters, distance and ♥, Ask last; ♥ one,
//            My list holds it; a row opens the place. "pal": Down, Right, Enter, Left, Down, Up, Escape, Enter; the live region; Recent);
// [keys]     real keys in the real field (Playwright's keyboard): Down names the first row (aria-activedescendant), Right its ♥, Enter adds
//            it to My list and the rows stay, Escape closes the rows and the focus stays in the field, a second Escape clears it; the
//            live region says the count once the typing pauses;
// [redraw]   (round L-dup) "pa" typed on Main AR, then the phone redrawn (renderPhone), an Editor change (configChanged) and a profile
//            change: the field keeps "pa", its rows and the focus; the same in Explore ("church"); another screen drawn over it closes it;
// [rows]     at most 5 rows (4 at text L) when more match, Ask last; a Coming soon place has its badge and no ♥; nothing found: Azu's line
//            and the Ask row; a typo: Did you mean with one row;
// [profiles] Fun: the focused empty field shows Near you, no Recent; Expert: Recent (its empty line, then the place picked), with its ✕;
//            Settings' Forget clears Recent and My list;
// [explore]  without the camera Explore's field suggests places only, its sections step aside while it types, no Ask row; a real click
//            on a row opens the card at Full; a ♥ on Explore's row adds the place without opening it;
// [list]     On tap's ♥ and every ♥ write the one list (in the order added; You › My list shows the planner's order since P10.7d,
//            call 141 a), and a ♥ in My list takes it out;
// [agent]    the agent's find runs the finder (a typo, accents);
// [editor]   1.3.7 › Search box: Suggestions Off leaves no rows; What it finds Everything finds the boatman (a detail), and a game's hidden id
//            leaves it out; Recent searches Off hides Recent; 3.3.1 › Keywords typed in place find the place; the passive lines;
// [voice]    Azu says the no-result line the first time it shows, never twice in a visit; the voice registry holds the 22 search lines
//            (P10.7b's 14, P10.7e's hint row and Show me).
// MUTATE=1 (or a list: keys, live, list, recent, hidden, say, keywords, redraw): the keys move no mark; a redraw closes the search; the live region stays silent; a ♥ writes
//   nothing; nothing is remembered; a game's hidden ids are ignored; Azu says nothing; a keyword typed is not kept. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['keys', 'live', 'list', 'recent', 'hidden', 'say', 'keywords', 'redraw'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(120); } return false; };
  const mutate = async () => {
    if (MUT.includes('keys')) await R('findMark=function(){};""');
    if (MUT.includes('live')) await R('findLiveText=function(){return""};""');
    if (MUT.includes('list')) await R('favToggle=function(){};""');
    if (MUT.includes('recent')) await R('findRemember=function(){};""');
    if (MUT.includes('hidden')) await R('findCtx=(function(f){return function(){var c=f();c.hidden=[];return c}})(findCtx);""');
    if (MUT.includes('say')) await R('findSayOnce=function(){};""');
    if (MUT.includes('keywords')) await R('kWordSet=function(){};""');
    if (MUT.includes('redraw')) await R('Object.defineProperty(ui.find,"hold",{get:function(){return 0},set:function(){}});""'); };
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13l")}P.guide.mute=true;P.introSeen=true;D.wall.routeRules.ambient.on=false;setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const click = async (sel, root) => { const c = await J(`(function(){var e=${root || 'ph'}.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const fresh = (aud, text) => R(`findReset();if(document.activeElement&&document.activeElement.blur)document.activeElement.blur();tapClose();closeOverlays();P.favourites=[];P.findRecent=[];ui.findSaid={};D.app.main.search.suggest=true;D.app.main.search.finds="sections";D.app.main.search.recent=true;LAB.noCamera=false;P.profile.audience="${aud || 'expert'}";emit("profileChanged","audience");setProfile("text","${text || 'm'}");goScreen("main",{stop:"closed",reset:true});renderPhone(false);rfsStand("castle_hill");""`);
  const items = () => J('ui.find.items.map(function(it){return it.pick==="ask"?"ask":it.pick+":"+(it.id||it.q)})');
  const aria = () => J('(function(){var f=ph.querySelector(".fd-q");return{ad:f&&f.getAttribute("aria-activedescendant"),exp:f&&f.getAttribute("aria-expanded"),focus:document.activeElement===f,live:(ph.querySelector(".fd-live")||{}).textContent,val:f&&f.value,open:!!ph.querySelector(".fd-pop:not([hidden])")}})()');
  const typeIn = async (sel, text) => { await click(sel); await p.keyboard.press('Control+A'); await p.keyboard.press('Backspace'); await p.keyboard.type(text, { delay: 30 }); await W(450); };

  // ---------- [scene] ----------
  await fresh();
  for (const id of ['fs_suggest', 'fs_keys']) {
    const scn = await Promise.race([J(`(function(){var i=AGSCENES.findIndex(function(s){return s.id==="${id}"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()`), new Promise(r => setTimeout(() => r('TIMEOUT'), 60000))]);
    ok('[scene] the console\'s ' + id + ' passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  }

  // ---------- [keys] ----------
  await fresh(); await typeIn('.mn-search .fd-q', 'pal'); const k0 = await aria(); const it0 = await items();
  await p.keyboard.press('ArrowDown'); const k1 = await aria(); await p.keyboard.press('ArrowRight'); const k2 = await aria();
  await p.keyboard.press('Enter'); await W(200); const k3 = await aria(); const f3 = await J('P.favourites');
  await p.keyboard.press('Escape'); await W(150); const k4 = await aria(); await p.keyboard.press('Escape'); await W(150); const k5 = await aria();
  ok('[keys] real keys: "pal" -> ' + it0.join(', ') + '; the live region "' + k0.live + '"; Down names the row, Right its ♥, Enter adds it (the rows stay), Escape closes with the focus kept, a second Escape clears',
    /^1 (place|lugar)\./.test(k0.live) && it0[0] === 'place:ribeira_palace' && k1.ad === 'fd-main-0-0' && k2.ad === 'fd-main-0-1' && f3.join() === 'ribeira_palace' && k3.open && k3.ad === 'fd-main-0-1' &&
    !k4.open && k4.exp === 'false' && k4.focus && k4.val === 'pal' && k5.val === '' && k5.focus, { it0, k0, k1, k2, k3, f3, k4, k5 });

  // ---------- [redraw] ----------
  const st = () => J('(function(){var f=ph.querySelector(".fd-q");return{open:ui.find.open,focus:document.activeElement===f,val:f&&f.value,rows:ph.querySelectorAll(".fd-pop:not([hidden]) .fd-row").length}})()');
  await fresh(); await typeIn('.mn-search .fd-q', 'pa'); const r0 = await st();
  await R('renderPhone(false);""'); await W(250); const r1 = await st();
  await R('emit("configChanged","t13l");""'); await W(250); const r2 = await st();
  await R('emit("profileChanged","t13l");""'); await W(250); const r3 = await st();
  await R('goScreen("explore");renderPhone(false);""'); await W(250); const r4 = await J('[ui.find.open,ph.classList.contains("ph--finding")]');
  await fresh(); await R('cameraSet(false);""'); await W(500); await typeIn('.xp .fd-q', 'church'); await R('renderPhone(false);""'); await W(250); const r5 = await st(); await R('cameraSet(true);""'); await W(300);
  const kept = r => r.open && r.focus && r.rows > 0;
  ok('[redraw] "pa" (' + r0.rows + ' rows) kept with its rows and the focus through renderPhone, configChanged and profileChanged; Explore\'s "church" through renderPhone; another screen closes it',
    kept(r0) && kept(r1) && kept(r2) && kept(r3) && [r1, r2, r3].every(r => r.val === 'pa') && r4[0] === false && r4[1] === false && kept(r5) && r5.val === 'church', { r0, r1, r2, r3, r4, r5 });

  // ---------- [rows] ----------
  await fresh(); await R('D.app.main.search.finds="all";""'); await typeIn('.mn-search .fd-q', 'r'); const rm = await J('[ui.find.res.all,ui.find.items.filter(function(i){return i.pick!=="ask"}).length,ui.find.items[ui.find.items.length-1].pick]');
  await fresh('expert', 'l'); await R('D.app.main.search.finds="all";""'); await typeIn('.mn-search .fd-q', 'r'); const rl = await J('[ui.find.res.all,ui.find.items.filter(function(i){return i.pick!=="ask"}).length]');
  await fresh(); await typeIn('.mn-search .fd-q', 'convent'); const soon = await J('(function(){var r=ph.querySelector(".fd-pop .fd-row");return[!!r.querySelector(".ts-badge"),!!r.querySelector("[data-fav]")]})()');
  await typeIn('.mn-search .fd-q', 'xyzzy'); const none = await J('[!!ph.querySelector(".fd-pop [data-fdsay=find_none]"),ui.find.items.map(function(i){return i.pick}).join()]');
  await typeIn('.mn-search .fd-q', 'chruch'); const typo = await J('[(ph.querySelector(".fd-pop .fd-eye")||{}).textContent||"",ui.find.items.map(function(i){return i.pick}).join(),!!ph.querySelector(".fd-pop [data-fdsay=find_none]")]');
  await R('setProfile("text","m");""');
  ok('[rows] "r" matches ' + rm[0] + ': 5 rows then Ask (text L: 4); the Coming soon convent has its badge and no ♥; "xyzzy": Azu\'s line and Ask; "chruch": Did you mean, one row, Ask',
    rm[0] > 5 && rm[1] === 5 && rm[2] === 'ask' && rl[0] > 4 && rl[1] === 4 && soon[0] && !soon[1] && none[0] && none[1] === 'ask' && /Did you mean|Querias|Queria/.test(typo[0]) && typo[1] === 'place,ask' && typo[2], { rm, rl, soon, none, typo });

  // ---------- [profiles] ----------
  await fresh('fun'); await click('.mn-search .fd-q'); await W(400); const fun = await J('[[].map.call(ph.querySelectorAll(".fd-pop .fd-eye"),function(e){return e.textContent}),!!ph.querySelector("[data-fdrm]"),!!ph.querySelector(".fd-pop [data-fdsay=find_recent_empty]")]');
  await fresh('expert'); await click('.mn-search .fd-q'); await W(400); const ex0 = await J('[[].map.call(ph.querySelectorAll(".fd-pop .fd-eye"),function(e){return e.textContent}),!!ph.querySelector(".fd-pop [data-fdsay=find_recent_empty]")]');
  await p.keyboard.type('domed'); await W(400); await p.keyboard.press('Enter'); await until('ui.tap&&ui.tap.id==="domed_church"', 3000); await R('tapClose();renderPhone(false);""'); await W(200);
  await click('.mn-search .fd-q'); await W(400); const ex1 = await J('[ui.find.items.map(function(i){return(i.rm!=null?"recent:":"")+(i.id||i.q)}),!!ph.querySelector("[data-fdrm]")]');
  await click('.fd-pop [data-fdrm="0"]'); await W(300); const ex2 = await J('[P.findRecent.length,!!ph.querySelector(".fd-pop [data-fdsay=find_recent_empty]")]');
  // Forget (the Editor's visitor reset, phone/settings.js; test11y presses it the same way)
  await R('P.findRecent=[{q:"x"}];P.favourites=["castle_hill"];findReset();if(!ed.querySelector("[data-forget]")){var b=document.createElement("button");b.setAttribute("data-forget","1");ed.appendChild(b)}ed.querySelector("[data-forget]").click();""'); await W(400); const fg = await J('[P.findRecent.length,P.favourites.length]');
  // Forget reset the guide's own state too: muted again, nothing of the guide's started
  await R('P.guide.mute=true;P.introSeen=true;if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13l")}renderAll(true);""'); await W(300);
  ok('[profiles] Fun: Near you, no Recent; Expert: Recent\'s empty line, then the place picked with its ✕ (which removes it); Forget clears Recent and My list',
    // round P10.7g (_4.7 W5): once the visit has signals, For you (Fun: Just for you) comes first; the groups checked here are the others
    fun[0].filter(e => !/for you/i.test(e)).length === 1 && !/Recent/.test(fun[0].join()) && !fun[1] && !fun[2] && /Recent/.test(ex0[0].join()) === false && ex0[1] && ex1[0][0] === 'recent:domed_church' && ex1[1] && ex2[0] === 0 && ex2[1] && fg[0] === 0 && fg[1] === 0, { fun, ex0, ex1, ex2, fg });

  // ---------- [explore] ----------
  await fresh(); await R('cameraSet(false);""'); await W(500); await typeIn('.xp .fd-q', 'church');
  const xq = await J('[ui.find.items.map(function(i){return i.pick}).join(),ph.querySelector(".xp").classList.contains("xp--finding"),getComputedStyle(ph.querySelector(".xp-list")).display]');
  await click('.xp .fd-pop .fd-row[data-fdk="0"] .ts-row__text'); await W(800); const xo = await J('[ui.view,ui.stop]'); await R('sheetTo("closed");findReset();goScreen("explore");renderPhone(false);""'); await W(400);
  await click('.xp [data-xpplace="castle_hill"] [data-fav]'); await W(300); const xh = await J('[P.favourites,ui.view,ui.stop]');
  await R('cameraSet(true);""'); await W(300);
  ok('[explore] no camera: places only, the sections step aside while typing, no Ask row; a row opens the card at Full; a ♥ on Explore\'s row adds the place without opening it',
    xq[0] === 'place,place' && xq[1] && xq[2] === 'none' && xo[1] === 'full' && xh[0].join() === 'castle_hill' && xh[1] === 'explore', { xq, xo, xh });

  // ---------- [list] ----------
  await fresh(); await R('tapOpen("domed_church");""'); await W(500); await click('.tapc [data-tapact="save"]'); await W(300); await R('tapClose();renderPhone(false);""'); await W(300);
  await typeIn('.mn-search .fd-q', 'arched'); await click('.fd-pop .fd-row[data-fdk="0"] [data-fav]'); await W(300); await p.keyboard.press('Escape');
  await R('findReset();goScreen("you");renderPhone(false);""'); await W(400);
  const l1 = await J('[P.favourites,[].map.call(ph.querySelectorAll(\'[data-yousec="saved"] [data-youplace]\'),function(x){return x.dataset.youplace}),(ph.querySelector(\'[data-yousec="saved"] .you-sec > b, [data-yousec="saved"] > b\')||{}).textContent||"",minePlan().order]');
  await click('[data-yousec="saved"] [data-youplace="domed_church"] [data-fav]'); await W(300); const l2 = await J('[P.favourites,ui.view]');
  // round P10.7d (call 141 a): My list shows the planner's order from where the visitor stands (it was the order added), Go beside it
  ok('[list] On tap\'s ♥ and a suggestion\'s ♥ write the one list (in the order added); You › My list shows them in the planner\'s order (P10.7d); a ♥ there takes one out',
    l1[0].join() === 'domed_church,arched_gate' && l1[1].length === 2 && l1[1].join() === l1[3].join() && /My list|A minha lista/.test(l1[2]) && l2[0].join() === 'arched_gate' && l2[1] === 'you', { l1, l2 });

  // ---------- [agent] ----------
  const ag = await J('(function(){var ts=agTools("card",{calls:[],chips:[],links:[]}),f=ts.filter(function(t){return t.name==="find"})[0];return Promise.all([agRunTool(ts,"find",{query:"palce"}),agRunTool(ts,"find",{query:"PALÁCE"})])})()');
  ok('[agent] the agent\'s find runs the finder: "palce" (a typo) and "PALÁCE" (accents, case) find targets', /target_id/.test(ag[0]) && /target_id/.test(ag[1]), ag.map(x => String(x).slice(0, 200)));

  // ---------- [editor] ----------
  await fresh(); await R('ui.tab="app";ui.level=1;ui.op={"n:1.3":true,"g:10":true,"g:10s":true};renderEditor();""'); await W(400);
  const e26 = await J('(document.querySelector(\'[data-fo="g:10s"]\')||{}).textContent||""');
  await R('D.app.main.search.suggest=false;renderPhone(false);""'); await typeIn('.mn-search .fd-q', 'church'); const eOff = await J('ph.querySelectorAll(".fd-pop .fd-row").length'); await p.keyboard.press('Escape');
  await R('D.app.main.search.suggest=true;D.app.main.search.finds="all";findReset();renderPhone(false);""'); await typeIn('.mn-search .fd-q', 'boatman'); const eAll = await items();
  await R('window.__hide=["boatman"];on("find.hidden",function(){return window.__hide||undefined});""'); await typeIn('.mn-search .fd-q', 'boatma'); const eHid = await items(); await R('window.__hide=null;""');
  await R('D.app.main.search.recent=false;findReset();renderPhone(false);""'); await click('.mn-search .fd-q'); await W(400); const eRec = await J('!!ph.querySelector(".fd-pop [data-fdsay=find_recent_empty]")||!!ph.querySelector("[data-fdrm]")'); await p.keyboard.press('Escape');
  await R('D.app.main.search.recent=true;ui.tab="places";ui.m=ui.m||{};ui.m.poi="painting";ui.op={"n:3.3":true,"n:3.3.1":true};renderEditor();""'); await W(500);
  const kw0 = await J('(document.querySelector("[data-fdkw]")||{}).value');
  await click('[data-fdkw]', 'document'); await p.keyboard.press('End'); await p.keyboard.type(', fountain', { delay: 20 }); await W(400); await R('findReset();goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(200);
  await typeIn('.mn-search .fd-q', 'fount'); const kw1 = await items(); await p.keyboard.press('Escape');
  ok('[editor] 1.3.7 › Search box: its rows and passive lines; Suggestions Off: no rows; Everything: the boatman (a detail); a game hiding "boatman": none; Recent Off: no Recent; 3.3.1 › Keywords typed in place: "fount" finds the palace',
    /Suggestions/.test(e26) && /What it finds/.test(e26) && /Recent searches/.test(e26) && /The rows/.test(e26) && /Every place can be found/.test(e26) && eOff === 0 && eAll[0] === 'detail:zf_boatman' && eHid.indexOf('detail:zf_boatman') < 0 && !eRec &&
    /king, royal/.test(kw0) && kw1[0] === 'place:ribeira_palace', { e26: e26.slice(0, 200), eOff, eAll, eHid, eRec, kw0, kw1 });

  // ---------- [voice] ----------
  await fresh(); await R('window.__said=[];on("say.before",function(t){window.__said.push(t)});window.__calls=[];var f0=findSayOnce;findSayOnce=function(k){window.__calls.push([k,!!ui.findSaid[k],G.on,!!G.utter,!!G.recAudio]);return f0(k)};""'); const quiet = await until('!G.on&&!G.utter&&!G.recAudio', 15000);
  await typeIn('.mn-search .fd-q', 'xyzzy'); await W(300); await typeIn('.mn-search .fd-q', 'qqqqq'); await W(300); const said = await J('window.__said.filter(function(t){return t===TXT("find_none")}).length');
  const vl = await J('(function(){var L0=typeof vcLines==="function"?vcLines():typeof voiceLines==="function"?voiceLines():[];return L0.filter(function(x){return/^(Search ·|My list ·)/.test(x.where)}).length})()').catch(() => -1);
  // round P10.7e: + the game's hint row and a detail's Show me (EN and PT, Fun and Expert: 8 more)
  ok('[voice] Azu says the no-result line once in a visit (' + said + '); the voice registry holds the 22 search lines (' + vl + ')', quiet && said === 1 && vl === 22, { quiet, said, vl, calls: await J('window.__calls'), all: await J('window.__said') });

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } finally { await b.close(); }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
