// test16e (Playwright + the installed Edge): node test16e.js -> PASS/FAIL per check. Round E1, the Editor's top area and its outline
// (page/page.html, editor/kit.js's Edit as, editor/prefs.js, phone/preview-bar.js, editor/plan.js's inline parts, core/state.js's level):
// [top] the fresh top area by real clicks: Edit as open (its head folds it to one line that names the options and the empty count,
//   remembered), the Editor preferences folded; the toolbar holds Undo, Redo, Wall, + New wall, Save and nothing of Unity's rig.
// [prefs] 0.9 Editor preferences by real clicks: its six rows in order, each press writes its own state (and only it), back again.
// [preview] the Phone preview's groups: The phone, Time, Dev panel, then Lab only; no wall button, no replay, no Start the app, no Follow
//   my edits on it; its words English with the visitor on PT; Time › Today is (moved from Guide › 7.6) sets the phone's date.
// [launch] Start the app's one home, App › 1.3.2, by real clicks (a later launch, then a first run); Guide › 7.6 keeps only a link to it.
// [gone] Collapse all, 4.8's Follow my edits and Show each row's demo rows: gone from the tabs.
// [fresh] every tab by a real click on its button, fresh (a reload): Open to level Closed, every node one closed line.
// [nodup] 1.3.3 and 1.3.4 opened by real clicks: their options at once, no foldout repeating the node's title.
// MUTATE=1: the default opens level 1, 1.3.4 wraps its part again, Follow my edits back on the Preview, the preferences write nothing:
//   [fresh], [nodup], [preview] and [prefs] turn red.
const { chromium, labUrl } = require('./pw');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1280, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  const MUT = 'if(!window.__e1m){window.__e1m=1;ui.level=1;ED_PLAN["1.3.4"]=[{part:"ap:main"}];edNode("1.3.4").fo=undefined;ED_PLACED=null;ED_PATHS=null;ED_NODE_FO=null;' +
    'on("ptool.html",function(h){return h+\'<button type="button" data-pt="focusOn">Follow my edits</button>\'});ED_PREFS.forEach(function(x){x.set=function(){}})}""';
  const load = async () => {
    await p.goto('about:blank'); await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 }); await W(800);
    if (process.env.MUTATE) await R(MUT);
    await R('LAB.rowDemo=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;ui.view="main";ui.stop="closed";renderAll(false);""');
  };
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 });
  await p.evaluate(() => { try { ['tilestories.lab.editas', 'tilestories.lab.edprefs'].forEach(k => localStorage.removeItem(k)) } catch (e) {} });
  await load();
  if (process.env.MUTATE) console.log('MUTATION: level 1 by default, 1.3.4 wraps ap:main again, Follow my edits on the Preview, the preferences write nothing');

  // ---------- [top] ----------
  const t1 = await R('[!!document.querySelector("#pbar.open #pbar .ptabs, #pbar.open .ptabs"),!document.querySelector("#edprefs.open"),[].map.call(document.querySelectorAll(".edtool button, .edtool select"),function(x){return x.id||x.textContent.trim()}).join(" | ")]');
  ok('[top] fresh: Edit as open (its five groups), Editor preferences folded', t1[0] && t1[1], t1.slice(0, 2));
  ok('[top] the toolbar: Undo, Redo, Wall, + New wall, Save; no Load & Populate Rig, Clear Rig or Copy to StreamingAssets', /undo/.test(t1[2]) && /redo/.test(t1[2]) && /edwall/.test(t1[2]) && /newwall/.test(t1[2]) && /Save/.test(t1[2]) && !/Rig|StreamingAssets/.test(t1[2]), t1[2]);
  await p.click('#pbar [data-editas]'); await W(250);
  const t2 = await R('var h=document.querySelector("#pbar [data-editas]");[!document.querySelector("#pbar .ptabs"),h?h.textContent:"",scopeOptName("theme",profileDims(P.profile).theme)]');
  ok('[top] a real click on Edit as folds it to one line that names the options (the theme, …) and the empty count', t2[0] && t2[1].indexOf(t2[2]) >= 0 && /empty/.test(t2[1]), t2);
  await load();
  const t3 = await R('!document.querySelector("#pbar .ptabs")');
  ok('[top] Edit as folded is remembered on this computer (a reload)', t3);
  await p.click('#pbar [data-editas]'); await W(250);
  ok('[top] a second click opens it again', await R('!!document.querySelector("#pbar .ptabs")'));
  tsec('top');

  // ---------- [prefs] ----------
  await p.click('#edprefs [data-edprefs]'); await W(250);
  const ids = await R('[].map.call(document.querySelectorAll("#edprefs [data-pref]"),function(x){return x.dataset.pref})');
  ok('[prefs] a real click opens Editor preferences: its six rows in order', ids.join(',') === 'fill,settings,other,focus,rowdemo,accone', ids);
  const ST = 'JSON.stringify([ui.scopeFill,ui.scopeSettings,ui.wordOther||"shown",String(!!LAB.focusOn),String(LAB.rowDemo!==false),String(!!ui.accOne)])';
  const PICK = [['fill', 'one', 0], ['settings', 'preview', 1], ['other', 'hidden', 2], ['focus', 'false', 3], ['rowdemo', 'true', 4], ['accone', 'true', 5]];
  const bad = [], before = JSON.parse(await R(ST));
  for (const [k, v, i] of PICK) {
    const was = JSON.parse(await R(ST));
    await p.click(`#edprefs [data-prefv="${k}|${v}"]`); await W(200);
    const now = JSON.parse(await R(ST));
    if (now[i] !== v || now.some((x, j) => j !== i && x !== was[j])) bad.push(k + ': ' + JSON.stringify(now));
  }
  ok('[prefs] each press writes its own state and only it (Filling, the Settings pick, the other language, Follow my edits, the row demo, one section open)', bad.length === 0, bad);
  for (const [k, , i] of PICK) await p.click(`#edprefs [data-prefv="${k}|${before[i]}"]`);
  ok('[prefs] each back on its default by a real click', (await R(ST)) === JSON.stringify(before), await R(ST));
  await p.click('#edprefs [data-edprefs]'); await W(150);
  tsec('prefs');

  // ---------- [preview] ----------
  if (!(await R('LAB.pvOpen'))) await p.click('#labpvhead');
  await R('P.profile.lang="pt";emit("profileChanged","bar");renderAll(true);""'); await W(300);
  const pv = await R(`var g={};document.querySelectorAll("#ptool [data-pvg]").forEach(function(x){g[x.dataset.pvg]=[].map.call(x.querySelectorAll("[data-pt], .devbtns"),function(y){return y.dataset.pt||"devbtns"})});
    [Object.keys(g),g,!!document.querySelector("#ptool .pv-lab [data-pt=scene]"),!!document.querySelector('#ptool [data-pt="wall"], #ptool [data-ereplay], #ptool [data-gdlaunch], #ptool [data-pt="focusOn"]'),document.getElementById("ptool").textContent,document.getElementById("pbar").textContent]`);
  ok('[preview] its groups in order: The phone, Time, Dev panel (then Lab only, with Phone / Scene)', pv[0].join(',') === 'phone,time,dev' && pv[2], pv[0]);
  ok('[preview] The phone: the device, the camera, AR, the phone\'s language and Reduce Motion; Time: Today is, the hour; Dev panel: the network, battery saver, a call, the researcher',
    ['devbtns', 'camera', 'noar', 'phoneLang', 'phoneReduce'].every(k => (pv[1].phone || []).includes(k)) && ['today', 'hour'].every(k => (pv[1].time || []).includes(k)) &&
    ['phoneNet', 'phoneSaver', 'phoneCall', 'researcher'].every(k => (pv[1].dev || []).includes(k)), pv[1]);
  ok('[preview] no wall button (0.1\'s picker), no replay (the Game view\'s), no Start the app (1.3.2), no Follow my edits (0.9)', !pv[3]);
  ok('[preview] with the visitor on PT the Editor\'s words stay English (the Preview and Edit as)', /Language:/.test(pv[4]) && !/Telefone|deste computador/.test(pv[4]) && /Theme|THEME/i.test(pv[5]), pv[4].slice(0, 120));
  await R('P.profile.lang="en";emit("profileChanged","bar");renderAll(true);""'); await W(200);
  await p.fill('#ptool [data-pttoday]', '2026-12-25'); await p.dispatchEvent('#ptool [data-pttoday]', 'change'); await W(300);
  ok('[preview] Time › Today is: a picked date is the phone\'s today (LAB.gdToday)', (await R('LAB.gdToday')) === '2026-12-25', await R('LAB.gdToday'));
  await R('LAB.gdToday=gdTodayISO();renderAll(true);""');
  tsec('preview');

  // ---------- [launch] ----------
  await p.click('.utabs [data-tab="app"]'); await W(300);
  for (const id of ['1.3', '1.3.2']) if (!(await R(`!!ed.querySelector('details[data-node="${id}"][open]')`))) { await p.click(`#ed details[data-node="${id}"] > summary`); await W(500) }
  const l1 = await R('var n=ed.querySelector(\'[data-node="1.3.2"]\'),r=n&&n.querySelector(\':scope > .inner > .row [data-set="@LAB.gdLaunch"]\');[!!r,!!n&&n.open]');
  ok('[launch] App › 1.3.2 opened by real clicks: Start the app is its first row', l1[0] && l1[1], l1);
  await R('window.__launch=[];if(!window.__launchOn){window.__launchOn=1;on("visit.launch",function(k){window.__launch.push(k)})}""');
  await p.click('#ed [data-node="1.3.2"] [data-set="@LAB.gdLaunch"][data-v="later"]'); await W(600);
  const l2 = await R('LAB.gdLaunch');
  await p.click('#ed [data-node="1.3.2"] [data-set="@LAB.gdLaunch"][data-v="first"]'); await W(900);
  const l3 = await R('[LAB.gdLaunch,window.__launch.join(",")]');
  ok('[launch] a real click plays a later launch, then a first run (the app\'s launch, visit.launch)', l2 === 'later' && l3[0] === 'first' && l3[1] === 'later,first', [l2, l3]);
  await R('if(typeof gdPagesClose==="function")gdPagesClose();ui.view="main";renderAll(false);""');
  await p.click('.utabs [data-tab="guide"]'); await W(300); await R('ui.level=9;ui.op={};renderEditor();""');
  const l4 = await R('var n=ed.querySelector(\'[data-node="7.6"]\');[!!n&&!!n.querySelector(\'[data-gonode="1.3.2"]\'),!!n&&!!n.querySelector(\'[data-set="@LAB.gdLaunch"], [data-sel="@LAB.gdToday"]\')]');
  ok('[launch] Guide › 7.6 holds only a link to App › 1.3.2 (no Start the app control, no Today is)', l4[0] && !l4[1], l4);
  await p.click('#ed [data-node="7.6"] [data-gonode="1.3.2"]'); await W(400);
  ok('[launch] the link opens App › 1.3.2', await R('ui.tab==="app"&&!!ed.querySelector(\'[data-node="1.3.2"][open]\')'));
  tsec('launch');

  // ---------- [gone] ----------
  const gone = [];
  for (const t of ['app', 'card', 'guide']) {
    await p.click(`.utabs [data-tab="${t}"]`); await W(200); await R('ui.level=9;ui.op={};renderEditor();""');
    const g = await R('[!!ed.querySelector("[data-acc]"),[].filter.call(ed.querySelectorAll(".row > label"),function(l){return/^(Follow my edits|Show each row\'s demo|One section open at a time)$/.test(l.firstChild?l.firstChild.textContent.trim():"")}).length]');
    if (g[0] || g[1]) gone.push(t + ':' + JSON.stringify(g));
  }
  ok('[gone] no Collapse all, and no Follow my edits / Show each row\'s demo / One section open at a time row in the tabs (their home: 0.9)', gone.length === 0, gone);
  tsec('gone');

  // ---------- [fresh] ----------
  await load();
  const fresh = [];
  for (const t of await R('ED_TABS.map(function(t){return t.id})')) {
    await p.click(`.utabs [data-tab="${t}"]`); await W(250);
    const r = await R('[ui.level,[].filter.call(ed.querySelectorAll(":scope > details[data-node]"),function(d){return d.open}).map(function(d){return d.dataset.node}),ed.querySelectorAll(":scope > details[data-node]").length]');
    if (r[0] !== 0 || r[1].length || !r[2]) fresh.push(t + ':' + JSON.stringify(r));
  }
  ok('[fresh] every tab by a real click on its button: Open to level Closed, every node one closed line', fresh.length === 0, fresh);
  tsec('fresh');

  // ---------- [nodup] ----------
  const nd = [];
  await p.click('.utabs [data-tab="app"]'); await W(250); await R('ui.op={};renderEditor();""');
  if (!(await R('!!ed.querySelector(\'details[data-node="1.3"][open]\')'))) { await p.click('#ed details[data-node="1.3"] > summary'); await W(300) }
  for (const id of ['1.3.3', '1.3.4']) {
    await p.click(`#ed details[data-node="${id}"] > summary`); await W(600);
    const r = await R(`var n=ed.querySelector('[data-node="${id}"]'),t=function(s){var c=s.cloneNode(true);c.querySelectorAll(".sub,.badge,.accn,.edscope,.foact").forEach(function(x){x.remove()});return c.textContent.replace(/^[\\d.]+ · /,"").trim().toLowerCase()},
      me=t(n.querySelector(":scope > summary")),inner=[].map.call(n.querySelectorAll(":scope > .inner details[data-fo] > summary"),t);[me,inner,n.querySelectorAll(":scope > .inner > .row").length,n.open]`);
    if (!r[3] || r[1].indexOf(r[0]) >= 0) nd.push(id + ':' + JSON.stringify(r.slice(0, 2)));
    if (id === '1.3.4' && r[2] < 3) nd.push('1.3.4 rows at once: ' + r[2]);
    await p.click(`#ed details[data-node="${id}"] > summary`); await W(200);
  }
  ok('[nodup] 1.3.3 Settings and You and 1.3.4 Main AR screen opened by real clicks: their options at once, no foldout repeating the node\'s title', nd.length === 0, nd);
  // a node whose own body (an inline part) sits beside other parts: its opening still draws that body (5.5 Packs: the packs, then Offered)
  await p.click('.utabs [data-tab="library"]'); await W(250); await R('ui.op={};renderEditor();""'); await W(400);
  await p.click('#ed details[data-node="5.5"] > summary'); await W(700);
  const pk = await R('var n=ed.querySelector(\'[data-node="5.5"]\');[n.open,n.querySelectorAll(":scope > .inner > .row, :scope > .inner > .note, :scope > .inner > table, :scope > .inner > details[data-fo]").length,!!n.querySelector(":scope > .inner > .edlazy")]');
  ok('[nodup] 5.5 Packs opened by a real click: its own body (the packs) drawn beside Offered before the visit', pk[0] && pk[1] >= 2 && !pk[2], pk);
  tsec('nodup');

  ok('No page error', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
