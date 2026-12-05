// test10y (Playwright + the installed Edge): node test10y.js -> PASS/FAIL per check. Merge P3.5a2, the Editor as an outline (EDITOR_INDEX
// v2.3 §0.1, §0.2, §4.3; editor/tree.js, editor/plan.js, editor/accordion.js, editor/marker-tab.js, core/content.js's poiList, screen/explore.js).
// [outline] each tab by a real click on its button (fresh: level 1, nothing opened): its first line is EditorIndex.json's (tabs[].line), word for word; every
//   level-1 node open when it holds a level-2 part or is a list, else one collapsed line; every level-2 part one collapsed line; nothing
//   deeper open; each level-1 line that holds something has its count.
// [todo] every node draws exactly its TODO lines (ED_NODES' todo: its index node's later rows, EditorIndex.json), each with the milestone
//   that builds it (M1-M15, M2.0); a node the Lab draws no part of is one dimmed line, PLANNED · its milestone (and the console scene
//   ed_planned shows it).
// [places] Places by real clicks: the three headings (The wall, Zones, POIs) open, their items collapsed, Zones with its TODO lines; the
//   POIs in the wall's order (core/content.js's poiList), numbered; the picker gone; opening a POI (a real click on its line) makes it the
//   phone's current point (its card on the phone) and shows its sections 3.3.1-3.3.7 (the index's numbers), collapsed; Move later (a real click) moves it in the
//   list and in the phone's Explore numbering, one Undo step, and Undo (a real click) puts it back.
// [name] no Editor label of the eight tabs says "Global Scene" (Marker Config, call 23).
// MUTATE=1: a level-2 part opens by default (Detail Card › 4.1 › Sheet), the engine drops each node's last TODO line, Move earlier / later
// writes nothing, and the tab is called Global Scene again: [outline], [todo], [places] and [name] turn red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
// the index's source, EditorIndex.json: each tab's first line (tabs[].line; EDITOR_INDEX.md's §0.2 is rendered from it)
const INDEX = JSON.parse(fs.readFileSync(path.join(__dirname, '..', '..', '..', '..', 'TileStories', 'Assets', 'Framework', 'PoiEditor', 'EditorIndex.json'), 'utf8'));
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  if (process.env.MUTATE) {
    await R('var __io=isOpen;isOpen=function(id,d){return id==="s1a"?true:__io(id,d)};var __td=edTodo;edTodo=function(n){return __td(Object.assign({},n,{todo:(n.todo||[]).slice(0,-1)}))};' +
      'poiMove=function(){return true};ED_TABS[1].label="Global Scene";document.querySelector(\'.utab[data-tab="global"]\').textContent="Global Scene";""');
    console.log('MUTATION: Sheet opens by default, each node\'s last TODO line dropped, Move earlier / later writes nothing, the tab called Global Scene');
  }
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;ui.view="main";ui.stop="closed";ui.level=1;ui.op={};renderPhone(false);""');

  // ---------- [outline] each tab at first open, by a real click on its button ----------
  const FIRST = {}; INDEX.tabs.filter(t => t.labTab).forEach(t => { FIRST[t.number] = [t.name, t.line] });
  const tabs = await R('ED_TABS.map(function(t){return[t.id,t.label]})');
  for (const [i, [t, label]] of tabs.entries()) {
    await p.click(`.utabs [data-tab="${t}"]`); await W(250);
    const r = await R(`var lv1=[].map.call(ed.querySelectorAll(":scope > details[data-node]"),function(d){var nd=edNode(d.dataset.node),parts=!!d.querySelector(":scope > .inner > details[data-fo]"),body=parts||!!d.querySelector(":scope > .inner > .row, :scope > .inner > .todo, :scope > .inner > table, :scope > .inner > div"),n=d.querySelector(":scope > summary > .accn");
        return{id:nd.id,open:d.open,want:parts||!!nd.list,body:!!d.querySelector(":scope > .inner > .row, :scope > .inner > .todo")||parts,count:n?n.textContent:""}});
      var lv2=[].filter.call(ed.querySelectorAll(":scope > details[data-node] > .inner > details[data-fo]"),function(d){return d.open}).map(function(d){return d.dataset.fo});
      var deep=[].filter.call(ed.querySelectorAll(":scope > details[data-node] > .inner > details[data-fo] details[open]"),function(){return true}).map(function(d){return d.dataset.fo||d.className});
      var f=ed.querySelector(":scope > .edfirst .edfirst__t");[lv1,lv2,deep,f?f.textContent:null,ui.tab]`);
    const bad1 = r[0].filter(n => n.open !== n.want).map(n => n.id + (n.open ? ' open' : ' shut'));
    const want = FIRST[i + 1] || [];
    ok(`[outline] ${label} (a real click on its tab): its first line is EditorIndex.json's (${want[0]}), word for word`, r[4] === t && r[3] === want[1], [r[3], want[1]]);
    ok(`[outline] ${label}: ${r[0].length} level-1 nodes, open when they hold a level-2 part or a list (${r[0].filter(n => n.open).length} open), the rest one collapsed line; every level-2 part collapsed; nothing deeper open`,
      r[0].length > 0 && bad1.length === 0 && r[1].length === 0 && r[2].length === 0, { bad1, lv2: r[1], deep: r[2] });
    ok(`[outline] ${label}: every level-1 line that holds something says its count`, r[0].every(n => !n.body || /^\d+ /.test(n.count)), r[0].map(n => n.id + ':' + n.count));
  }
  tsec('outline');

  // ---------- [todo] every node draws its TODO lines (its index node's later rows), each with its milestone; a planned node dimmed ----------
  // a milestone: M1-M15, M2.0 and M2's rounds M2a-M2c (round L2d); a node over several lists them ("M2 · M14")
  const ROUND = /^M(1[0-5]|[1-9]|2\.[0-9]|2[abc])( · M(1[0-5]|[1-9]|2\.[0-9]|2[abc]))*$/;   // M2.1: 1.2.8 Page templates, planned (V7e)
  const data = await R('ED_NODES.filter(function(n){return n.planned||(n.todo&&n.todo.length)}).map(function(n){return{id:n.id,tab:n.tab,planned:n.planned||null,todo:(n.todo||[]).map(function(t){return t[0]+"|"+t[1]})}})');
  ok(`[todo] ${data.filter(d => d.planned).length} planned nodes (no part drawn here), each with its milestone; ${data.length} nodes with TODO lines from the index, each with a milestone`,
    data.filter(d => d.planned).length > 0 && data.filter(d => d.planned).every(d => ROUND.test(d.planned)) && data.every(d => d.todo.every(x => ROUND.test(x.split('|')[1]) && x.split('|')[0].length > 2)), data.filter(d => d.planned && !ROUND.test(d.planned) || d.todo.some(x => !ROUND.test(x.split('|')[1]))).map(d => d.id));
  const drawn = {};
  for (const t of [...new Set(data.map(d => d.tab))]) {
    await p.click(`.utabs [data-tab="${t}"]`); await W(200);
    const got = await R(`ui.level=9;ui.op={};renderEditor();var o={};ed.querySelectorAll(".todo").forEach(function(x){var n=x.closest("[data-node]").dataset.node;(o[n]=o[n]||[]).push(x.querySelector(".todo__t").textContent+"|"+x.querySelector(".todo__r").textContent)});o`);
    Object.assign(drawn, got);
  }
  await R('ui.level=1;ui.op={};renderEditor();""');
  const miss = data.filter(d => JSON.stringify(drawn[d.id] || []) !== JSON.stringify(d.todo)).map(d => d.id + ': ' + (drawn[d.id] || []).length + ' of ' + d.todo.length);
  ok(`[todo] each of those ${data.length} nodes draws exactly its TODO lines, in order, each line its row and its milestone (${Object.values(drawn).reduce((a, x) => a + x.length, 0)} lines)`, miss.length === 0, miss);
  // a planned node by a real click on its tab: one dimmed line (locked), its badge PLANNED · its milestone (Library's 5.4 Wall Kits, M14)
  await p.click('.utabs [data-tab="library"]'); await W(200);
  const pn = await R(`ui.level=1;ui.op={};renderEditor();var d=ed.querySelector('[data-node="5.4"]');[!!d&&d.classList.contains("locked"),d?d.querySelector(":scope > summary").textContent:"",d?parseFloat(getComputedStyle(d.querySelector(":scope > summary")).opacity):1]`);
  ok('[todo] 5.4 Wall Kits (planned: no part drawn in the Lab) is one dimmed line, PLANNED · M14, its TODO lines inside', pn[0] && /PLANNED · M14/.test(pn[1]), pn);
  // the console scene ed_planned (editor/tree-scenes.js), pressed as the developer presses it
  const sc = await R('Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="ed_planned"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1]]})');
  ok('[todo] the console scene ed_planned: 5.4 dimmed, PLANNED · M14, its TODO lines each with M14', sc[0] === true, sc);
  const quiet = await R(`ui.tab="library";renderEditor();var d=ed.querySelector('[data-node="5.1"]');d.open=true;var t=d.querySelector(".todo"),r=ed.querySelector('[data-node="5.2"] details[data-fo] > summary'),ct=getComputedStyle(t),cr=getComputedStyle(r);
    [parseFloat(ct.fontSize),parseFloat(cr.fontSize),ct.color,cr.color,t.getBoundingClientRect().height]`);
  ok('[todo] a TODO line is quiet: smaller than a part\'s line and dimmer, one line', quiet[0] < quiet[1] && quiet[2] !== quiet[3] && quiet[4] < 24, quiet);
  tsec('todo');

  // ---------- [places] the three lists, a POI opened, Move later, Undo ----------
  await R('ui.op={};ui.level=1;pointOpen("painting");""');
  await p.click('.utabs [data-tab="places"]'); await W(300);
  const pl = await R(`var h=[].map.call(ed.querySelectorAll(":scope > details[data-node]"),function(d){return[d.querySelector(":scope > summary .acct").textContent,d.open]}),
      items=[].map.call(ed.querySelectorAll('[data-node="3.3"] > .inner > details[data-fo^="poi:"]'),function(d){return[d.dataset.fo.slice(4),d.querySelector(":scope > summary").firstChild.textContent.trim(),d.open]}),
      zt=ed.querySelectorAll('[data-node="3.2"] .todo').length,wall=ed.querySelector('[data-fo="wall:lisbon"]');
    [h,items,poiList().map(function(p){return p.id}).concat(D.wall.pois.filter(function(p){return!p.point}).map(function(p){return p.id})),zt,!!wall&&!wall.open,!!ed.querySelector('[data-set="m.poi"],.ktree,[data-sel="m.poi"]')]`);
  ok('[places] Places (a real click): three headings, 3.1 The wall, 3.2 Zones, 3.3 POIs, each open', JSON.stringify(pl[0]) === JSON.stringify([['3.1 · The wall', true], ['3.2 · Zones', true], ['3.3 · POIs', true]]), pl[0]);
  ok('[places] ...the wall one collapsed line; Zones its TODO lines (no zone data yet); the POIs in the wall\'s order (the points with a card, then the places on the wall, merge P4.1), numbered, each collapsed; the picker gone',
    pl[4] && pl[3] > 0 && JSON.stringify(pl[1].map(x => x[0])) === JSON.stringify(pl[2]) && pl[1].every((x, i) => x[1].indexOf((i + 1) + '. ') === 0 && !x[2]) && !pl[5], pl);
  await p.click('[data-fo="poi:torreao"] > summary'); await W(700);
  const op = await R(`var it=ed.querySelector('[data-fo="poi:torreao"]'),secs=[].map.call(it.querySelectorAll(":scope > .inner > details[data-node]"),function(d){return[d.dataset.node,d.open]}),
      others=[].filter.call(ed.querySelectorAll('details[data-fo^="poi:"]'),function(d){return d!==it&&(d.open||d.querySelector("[data-node]"))}).length,hero=ph.querySelector(".hero");
    [ui.m.poi,it.open,secs,others,!!hero&&/Torre/.test(hero.textContent),ui.stop]`);
  ok('[places] Opening the Torreão (a real click on its line) makes it the phone\'s current point, its card on the phone (at Half)', op[0] === 'torreao' && op[4] && op[5] === 'half', op);
  ok('[places] ...its line open on its sections 3.3.1-3.3.7 (the Lab\'s 3.3.7 and 3.3.8 numbered 3.3.6 and 3.3.7, as the index), each collapsed; no other POI open or holding sections', op[1] && JSON.stringify(op[2].map(x => x[0])) === JSON.stringify(['3.3.1', '3.3.2', '3.3.3', '3.3.4', '3.3.5', '3.3.7', '3.3.8']) && op[2].every(x => !x[1]) && op[3] === 0, op);
  const u0 = await R('undoCan().undo'), ord0 = await R('poiList().map(function(p){return p.id})');
  await p.click('[data-poimove="torreao|1"]'); await W(500);
  const ord1 = await R('poiList().map(function(p){return p.id})'), u1 = await R('undoCan().undo');
  const lines1 = await R('[].map.call(ed.querySelectorAll(\'[data-node="3.3"] > .inner > details[data-fo^="poi:"] > summary\'),function(s){return s.firstChild.textContent.trim()})');
  await R('goScreen("explore");renderPhone(false);""'); await W(400);
  const ex1 = await R('[].map.call(scr.querySelectorAll("[data-xpopen]"),function(r){return r.dataset.xpopen+"|"+r.querySelector(".ts-row__text b").textContent})');
  const want1 = ord0.slice(); want1.splice(ord0.indexOf('torreao'), 1); want1.splice(ord0.indexOf('torreao') + 1, 0, 'torreao');
  ok(`[places] Move later on the Torreão (a real click): it moves one place later in the wall's order (${ord1.join(', ')}), one Undo step`, JSON.stringify(ord1) === JSON.stringify(want1) && u1 === u0 + 1, { ord0, ord1, u0, u1 });
  ok('[places] ...the list says it (3. The Torreão) and the phone\'s Explore numbers its rows in the new order', lines1[ord1.indexOf('torreao')] === (ord1.indexOf('torreao') + 1) + '. The Torreão' &&
    ex1.length === ord1.length && ex1.every((x, i) => x.split('|')[0] === ord1[i] && x.split('|')[1].indexOf((i + 1) + '. ') === 0), { lines1, ex1 });
  if (await R('!document.getElementById("undo").disabled')) await p.click('#undo'); await W(500);
  await R('goScreen("explore");renderPhone(false);""'); await W(300);
  const ord2 = await R('poiList().map(function(p){return p.id})'), ex2 = await R('[].map.call(scr.querySelectorAll("[data-xpopen]"),function(r){return r.dataset.xpopen})');
  ok('[places] ...Undo (a real click) puts the order back, in the list and on the phone', JSON.stringify(ord2) === JSON.stringify(ord0) && JSON.stringify(ex2) === JSON.stringify(ord0), { ord2, ex2 });
  const firstOff = await R('var b=ed.querySelectorAll(\'[data-poimove$="|-1"]\'),c=ed.querySelectorAll(\'[data-poimove$="|1"]\');[b[0].disabled,c[c.length-1].disabled,b[0].getAttribute("aria-label"),c[0].getAttribute("aria-label")]');
  ok('[places] ...the first POI cannot move earlier nor the last later; the buttons say Move earlier / Move later', firstOff[0] && firstOff[1] && firstOff[2] === 'Move earlier' && firstOff[3] === 'Move later', firstOff);
  await R('goScreen("main",{stop:"closed"});pointOpen("painting");ui.op={};renderAll(false);""');
  tsec('places');

  // ---------- [name] no Editor label says "Global Scene" ----------
  const said = [];
  for (const [t] of tabs) {
    await p.click(`.utabs [data-tab="${t}"]`); await W(200);
    const s = await R('ui.level=9;ui.op={};renderEditor();var o=[];if(/Global Scene/.test(document.querySelector(".utabs").textContent))o.push("the tab buttons");ed.querySelectorAll("summary, label, .note, .sub2, .uses, button, .edfirst, td, th").forEach(function(x){if(/Global Scene/.test(x.textContent))o.push(x.textContent.slice(0,60))});ed.querySelectorAll("[data-help]").forEach(function(x){if(/Global Scene/.test(x.dataset.help))o.push("help: "+x.dataset.help.slice(0,60))});o');
    s.forEach(x => said.push(t + ': ' + x));
  }
  await R('ui.level=1;ui.op={};ui.tab="card";renderEditor();""');
  ok('[name] no tab button, title, label, note, cell, button or help of the eight tabs says "Global Scene" (the tab is Marker Config)', said.length === 0 && (await R('edTab("global").label')) === 'Marker Config', said.slice(0, 5));
  tsec('name');

  ok('No page error', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
