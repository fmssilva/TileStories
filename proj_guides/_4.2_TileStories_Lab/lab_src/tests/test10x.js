// test10x (Playwright + the installed Edge): node test10x.js -> PASS/FAIL per check. Merge P3.5a, the Editor's tree (EDITOR_MIGRATION_MAP §4.1,
// editor/tree.js + editor/plan.js): the eight tab buttons in the index's order, from the one registry; on each tab, opened by a real click
// on its button at the self-test's depth (level 9), every row and every editable table cell sits on a node of that tab, no part is left
// in "Not placed yet" and no "Editor tree:" warning is said, the nodes are drawn in ED_NODES' order and each node's placed parts in
// ED_PLAN's order; the registry equals EDITOR_INDEX.md §4 (ids, names and order: the index parity); no label, title, note, heading or
// help text of the eight tabs keeps a retired word (§1.9, with its allow list); a reference row is a link, never a control (Expand Row's
// Open one at a time opens Card at its foldout by a real click); and D23 by real clicks: the app's default (App › 1.2) reaches the
// phone, a wall's override (Places › 3.1 › Theme) wins one slot at a time, its Reset falls back to the app's value, one Undo step each;
// [once] every part ED_PLAN places is drawn exactly once on its node (no silent drop); Find redraws once the typing pauses.
// MUTATE=1 node test10x.js drops a part from ED_PLAN (Components, from 1.2 Design system) and renames a node (4.6 Card Controls): the checks named
// [plan] and [parity] turn red. MUTATE2=1 gives a reference row's target the key fo (the clash that once dropped First pages): [once] turns red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
const INDEX = fs.readFileSync(path.join(__dirname, '..', 'EDITOR_INDEX.md'), 'utf8');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = [], warns = []; p.on('pageerror', e => errs.push(e.message)); p.on('console', m => { if (m.type() === 'warning' && /^Editor tree/.test(m.text())) warns.push(m.text()) });
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  if (process.env.MUTATE) {
    await R('ED_PLAN["1.2"]=ED_PLAN["1.2"].filter(function(x){return x.fo!=="ap:comp"});ED_PLACED=null;ED_PATHS=null;edNode("4.6").title="Navigation"');
    console.log('MUTATION: Components left out of 1.2 Design system; 4.6 renamed Navigation');
  }
  if (process.env.MUTATE2) {
    await R('ED_PLAN["1.3"][0].parts[1].fo="gd:g:pages";ED_PLACED=null;ED_PATHS=null');
    console.log('MUTATION 2: the First pages reference row names its target as fo (the key clash): the Guide drops First pages');
  }
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;ui.view="main";ui.stop="closed";renderPhone(false)');

  // ---------- 1. the tab buttons: the registry's, in the index's order ----------
  const tabs = await R('[[].map.call(document.querySelectorAll(".utabs .utab"),function(b){return b.dataset.tab+"|"+b.textContent}),ED_TABS.map(function(t){return t.id+"|"+t.label})]');
  ok('The eight tab buttons, from ED_TABS, in the index\'s order: App · Marker Config · Places · Detail Card · Library · Experiences · Guide · Languages & Terms',
    JSON.stringify(tabs[0]) === JSON.stringify(tabs[1]) && tabs[0].map(x => x.split('|')[1]).join(' · ') === 'App · Marker Config · Places · Detail Card · Library · Experiences · Guide · Languages & Terms', tabs[0]);

  // ---------- 2. each tab by a real click: every row on a node of the tab, nothing left over, the plan's order ----------
  const RETIRED = [
    ['Specific Marker', /\bSpecific Marker\b/], ['Preview & Test', /\bPreview (&|&amp;) Test\b/], ['Pattern(s)', /\b[Pp]atterns?\b/], ['Preset', /\bPresets?\b/],
    ['Look and mode', /\bLook and mode\b/], ['Motion & Effects', /\bMotion (&|&amp;) Effects\b/], ['Effects (alone)', /(^|[^\w ]|(?<!\b(Marker|Card|card|marker|and card)) )Effects\b/],
    ['Focus on what I edit', /\bFocus on what I edit\b/], ['^ Up / v Down', /^(\^ ?(Up|Earlier)|v ?(Down|Later))$/], ['Blocks & Components', /\bBlocks (&|&amp;) Components\b/],
    ['Time (the option)', /^Time( ·|$)/], ['Moments (the mascot\'s)', /^Moments( ·|$)/],
    ['Global Scene (the tab, call 23)', /\bGlobal Scene\b/]];
  const RETIRED_IN = { guide: [['Library (Ask\'s)', /^Library$/]], app: [['Look (the theme)', /^Look( ·|$)/]] };
  // the allow list (§4.1): the mascot tile's own pattern (a glaze motif, 7.1); "Block Library" (4.3's list); the Library tab's own name
  const ALLOW = [/Glaze, Pattern|^Pattern$|the tile's pattern|azulejo pattern/i];
  const all = {}, retired = [];
  for (const t of tabs[1].map(x => x.split('|')[0])) {
    await p.click(`.utabs [data-tab="${t}"]`); await W(150);
    await R('ui.level=9;ui.op={};renderEditor()');
    const r = await R(`var tab=${JSON.stringify(t)},bad=[],cells=0,rows=0;
      ed.querySelectorAll(".row, table.tbl td input, table.tbl td select, table.tbl td textarea, table.tbl td button[data-set]").forEach(function(x){if(x.classList.contains("row"))rows++;else cells++;
        var n=x.closest("[data-node]"),id=n&&n.dataset.node,nd=id&&edNode(id);if(!nd||nd.tab!==tab)bad.push(((x.querySelector&&x.querySelector("label"))||x).textContent.slice(0,40)+" @ "+(id||"none"))});
      var drawn=[].map.call(ed.querySelectorAll("[data-node]"),function(x){return x.dataset.node}).filter(function(v,i,a){return a.indexOf(v)===i&&v!=="?"}),
        want=ED_NODES.filter(function(n){return n.tab===tab}).map(function(n){return n.id});
      var order=[];want.forEach(function(id){var host=ed.querySelector('[data-node="'+id+'"]');if(!host)return;
        var parts=(ED_PLAN[id]||[]).map(function(q){return q.fo||q.part||null}).filter(function(f){return f&&host.querySelector('details[data-fo="'+cssq(f)+'"]')});
        var got=[].map.call(host.querySelectorAll("details[data-fo]"),function(x){return x.dataset.fo}).filter(function(f){return parts.indexOf(f)>=0});
        if(JSON.stringify(got)!==JSON.stringify(parts))order.push(id+": "+got.join(",")+" vs "+parts.join(","))});
      [rows,cells,bad.slice(0,8),!!ed.querySelector(".edleft"),drawn,want,order]`);
    all[t] = r;
    ok(`[plan] ${t}: every row (${r[0]}) and editable table cell (${r[1]}) sits on a node of this tab; nothing in "Not placed yet"`, r[2].length === 0 && !r[3], r[2]);
    ok(`[plan] ${t}: the nodes drawn in ED_NODES' order (${r[5].join(' ')}), each node's placed parts in ED_PLAN's order`, JSON.stringify(r[4]) === JSON.stringify(r[5]) && r[6].length === 0, { drawn: r[4], order: r[6] });
    // every part ED_PLAN places on this tab is drawn exactly once, on its node (no silent drop, no copy); a part drawn only on a
    // condition (a row by a key pattern, a foldout made here from rows, a tail) is not counted. A part is found by its foldout
    // (data-fo = its id) or, when it draws a row and no foldout (merge P3.5b6: 3.3.1's tags:place, the place's Shown), by the first
    // data-* mark of its own drawing (the row's kTags widget, data-tags="p:<place>"); the marks inside one row count once (a Yes / No pair shares its data-set: the set:* switches, P6.4)
    const once = await R(`var tab=${JSON.stringify(t)},bad=[];ED_NODES.filter(function(n){return n.tab===tab&&!n.planned}).forEach(function(n){
        (function walk(ps){(ps||[]).forEach(function(q){if(!q||typeof q!=="object")return;var id=q.all||(q.fo&&!q.parts?q.fo:null)||q.part||null;
          var sel=id?'[data-fo="'+cssq(id)+'"]':"";if(id&&q.part&&!q.all&&ED_PARTS[q.part]){var h=ED_PARTS[q.part](),tmp=document.createElement("div");tmp.innerHTML=h;
            if(!tmp.querySelector(sel)){var mk=[].filter.call(tmp.querySelectorAll("*"),function(e){return[].some.call(e.attributes,function(a){return/^data-/.test(a.name)})})[0],a=mk&&[].filter.call(mk.attributes,function(a){return/^data-/.test(a.name)})[0];sel=a?"["+a.name+'="'+cssq(a.value)+'"]':sel}}
          if(id){var els=[].reduce.call(ed.querySelectorAll(sel),function(a,e){var r=e.closest(".row")||e;if(a.indexOf(r)<0)a.push(r);return a},[]),at=els[0]&&els[0].closest("[data-node]");if(els.length!==1||!at||at.dataset.node!==n.id)bad.push(n.id+" "+id+" x"+els.length+(at?" on "+at.dataset.node:""))}
          walk(q.parts);walk(q.add)})})(ED_PLAN[n.id])});bad`);
    // a row by its key: a path of D (a key relative to the item picked, motion.* or o.*, is each item's own); no exception (DC37: 7.5's
    // Ask about the view shows What's in view's switch as a reference row)
    const twice = await R('var seen={},d=[];ed.querySelectorAll(".row").forEach(function(r){var k=rowKey(r);if(!k||k.indexOf("D.")!==0)return;if(seen[k])d.push(k);seen[k]=1});d');
    ok(`[once] ${t}: every part ED_PLAN places here is drawn exactly once, on its own node, and no row (by its key) twice`, once.length === 0 && twice.length === 0, { once, twice });
    const words = await R(`var out=[];var push=function(s,where){s=String(s||"").replace(/\\s+/g," ").trim();if(s)out.push([s,where])};
      ed.querySelectorAll("details[data-fo] > summary").forEach(function(s){push(s.textContent,"title "+s.parentElement.dataset.fo)});
      ed.querySelectorAll(".row > label").forEach(function(l){push(l.textContent,"label")});
      ed.querySelectorAll(".note, .tip, .sub2, th").forEach(function(n){push(n.textContent,"note")});
      ed.querySelectorAll("[data-help]").forEach(function(h){push(h.dataset.help,"help")});
      ed.querySelectorAll("button").forEach(function(h){push(h.textContent,"button")});out`);
    words.forEach(([s, where]) => RETIRED.concat(RETIRED_IN[t] || []).forEach(([name, re]) => { if (re.test(s) && !ALLOW.some(a => a.test(s))) retired.push(t + ' · ' + name + ' · ' + where + ': ' + s.slice(0, 90)) }));
  }
  ok('No label, title, note, heading, button or help text of the eight tabs keeps a retired word (EDITOR_MIGRATION_MAP §1.9; the allow list: the mascot tile\'s own pattern)', retired.length === 0, retired.length);
  if (retired.length) console.log('RETIRED\n' + retired.join('\n'));
  ok('[plan] No "Editor tree:" warning while the eight tabs were drawn', warns.length === 0, warns.slice(0, 5));
  tsec('tabs');

  // ---------- 3. the index parity: ED_NODES and ED_TABS equal EDITOR_INDEX.md §4 ----------
  const idx = []; let tabNames = [];
  const SEC4 = INDEX.slice(INDEX.indexOf('\n## 4 ·'), INDEX.indexOf('\n## 5 ·'));
  SEC4.split(/\r?\n/).forEach(l => { const h = /^### 4\.[1-8] · (.+?)(?: \[[A-Z]\])?$/.exec(l); if (h) tabNames.push(h[1]); const m = /^\| (\d+(?:\.\d+)+) ([^|]+?) \|/.exec(l); if (m && /^### 4|^\| (\d)/.test(l)) idx.push([m[1], m[2].replace(/\s*\(.*$/, '').trim()]) });
  const idx4 = idx.filter(x => /^[1-8]\./.test(x[0]));
  const reg = await R('[ED_NODES.filter(function(n){return n.id!=="3.3"}).map(function(n){return[n.id,n.title]}),ED_TABS.map(function(t){return t.label})]');
  const idsI = idx4.map(x => x[0]).join(' '), idsR = reg[0].map(x => x[0]).join(' ');
  const names = reg[0].filter((x, i) => !idx4[i] || idx4[i][1].toLowerCase().indexOf(x[1].toLowerCase()) < 0).map(x => x.join(' '));
  ok(`[parity] ED_NODES' ids and order equal EDITOR_INDEX.md §4's node rows (${idx4.length}), and each name is the index's`, idsI === idsR && names.length === 0, { index: idsI === idsR ? 'same ids' : idsI, names });
  ok('[parity] ED_TABS\' names equal §4\'s tab headings, in order', JSON.stringify(tabNames) === JSON.stringify(reg[1]), tabNames);
  tsec('parity');

  // ---------- 4. a reference row is a link: Expand Row's Open one at a time, by a real click ----------
  await p.click('.utabs [data-tab="card"]'); await W(150); await R('ui.level=1;ui.op={s5:true,s5expand:true};renderEditor()');
  const ref = await R('var r=ed.querySelector(\'[data-fo="s5expand"] .row.ref\');[!!r,r?!!r.querySelector("[data-set],[data-sel],input,select"):null,r?r.textContent:""]');
  ok('Card Controls › Expand Row: Open one at a time is a reference row (its value read only, "Edit in Detail Card › Card"), never a second control', ref[0] && ref[1] === false && /Edit in Detail Card › Card/.test(ref[2]), ref);
  await p.click('[data-fo="s5expand"] .row.ref [data-gonode]'); await W(200);
  const went = await R('var f=ed.querySelector(\'[data-fo="s1b"]\');[ui.tab,!!f&&f.open,!!f&&!!f.querySelector(\'[data-set="@D.card.cardCfg.openOne"]\')]');
  ok('...its Edit in › opens 4.1 Card at Card layout and top band, where its one control is', went[0] === 'card' && went[1] && went[2], went);

  // ---------- 5. D23 by real clicks: the app's default, the wall's override slot by slot, Reset ----------
  const ph = () => R('var r=document.getElementById("ph");[/ts-accent-(\\w+)/.exec(r.className)&&/ts-accent-(\\w+)/.exec(r.className)[1],/ts-mode-(\\w+)/.exec(r.className)&&/ts-mode-(\\w+)/.exec(r.className)[1],JSON.stringify({accent:pv("D.app.theme.accent"),mode:D.app.theme.mode}),JSON.stringify(Object.keys(D.wall.theme).reduce(function(o,k){o[k]=pv("D.wall.theme."+k);return o},{})),pv("D.app.theme.accent",{style:"premium",mode:"light"})]');
  await p.click('.utabs [data-tab="app"]'); await W(150); await R('ui.level=1;ui.op={"n:1.2":true,"ap:look":true};renderEditor()');
  const u0 = await R('undoCan().undo');
  await p.click('[data-set="@D.app.theme.accent"][data-v="garden"]'); await W(250);
  const a1 = await ph();
  ok('App › 1.2 › Theme and mode › Accent Garden (a real click): the app\'s default changes, the wall declares nothing, the phone shows Garden, one Undo step', a1[0] === 'garden' && JSON.parse(a1[2]).accent === 'garden' && a1[3] === '{}' && (await R('undoCan().undo')) === u0 + 1, a1);
  await p.click('.utabs [data-tab="places"]'); await W(200); await R('ui.level=1;ui.op={"n:3.1":true,"wall:theme":true};renderEditor()');
  const opts = await R('[].map.call(ed.querySelectorAll(\'[data-set="wallTheme.accent"]\'),function(b){return b.dataset.v+"|"+b.textContent})');
  ok('Places › 3.1 The wall › Theme: Accent offers "As the app (Garden)" and the app\'s other values only (an override equal to the default declares nothing)', opts[0] === '|As the app (Garden)' && !opts.some(o => /^garden\|/.test(o)), opts);
  await p.click('[data-set="wallTheme.accent"][data-v="azulejo"]'); await W(250);
  const a2 = await ph(), mark = await R('var r=ed.querySelector(\'[data-set="wallTheme.accent"]\').closest(".row");!!r.querySelector(".sct.own")');
  ok('...Accent Azulejo there (a real click): the wall\'s own value wins on the phone, the app\'s default is unchanged, the row says Overridden · Reset', a2[0] === 'azulejo' && JSON.parse(a2[2]).accent === 'garden' && JSON.parse(a2[3]).accent === 'azulejo' && mark, a2);
  await p.click('.utabs [data-tab="app"]'); await W(150); await R('ui.level=1;ui.op={"n:1.2":true,"ap:look":true};renderEditor()');   // the mode a visitor starts on: 1.2 Theme and mode (call 75 d)
  await p.click('[data-set="@D.app.theme.mode"][data-v="dark"]'); await W(250);
  const a3 = await ph();
  ok('...slot by slot: App\'s Default mode Dark (a real click) reaches the phone (the wall set no mode), while the wall\'s accent still wins', a3[1] === 'dark' && a3[0] === 'azulejo', a3);
  await p.click('.utabs [data-tab="places"]'); await W(200); await R('ui.level=1;ui.op={"n:3.1":true,"wall:theme":true};renderEditor()');
  await p.click('[data-set="wallTheme.accent"].sct.own'); await W(250);
  const a4 = await ph();
  ok('...its Overridden · Reset (a real click) clears the wall\'s accent: the phone falls back to the app\'s own value for the options it shows, and the wall declares nothing (the app\'s Garden was written in Light\'s cell: Dark keeps Heritage, call 33)', a4[0] === JSON.parse(a4[2]).accent && a4[0] === 'heritage' && a4[4] === 'garden' && a4[3] === '{}', a4);
  await R('undo()'); await W(250);
  const a5 = await ph();
  ok('...Undo puts the wall\'s own Azulejo back (one step)', a5[0] === 'azulejo' && JSON.parse(a5[3]).accent === 'azulejo', a5);
  await R('undo();undo();undo()'); await W(250);
  const a6 = await ph();
  ok('...three more Undo steps: the wall declares nothing and the app is back at Heritage and Phone (the Default mode follows the phone, call 36 a)', a6[3] === '{}' && JSON.parse(a6[2]).accent === 'heritage' && JSON.parse(a6[2]).mode === 'follow', a6);
  tsec('d23');

  // ---------- 6. Find (0 · Editor tools): typed in one go, one redraw once the typing pauses; the match opened ----------
  await p.click('.utabs [data-tab="app"]'); await W(150); await R('ui.level=1;ui.op={};ui.q="";renderEditor();window.__fr=0;if(!window.__frOn){window.__frOn=1;on("renderEditor.after",function(){window.__fr++})}');
  await p.click('#ed [data-q]'); await p.keyboard.type('Button', { delay: 40 }); const during = await R('window.__fr'); await W(500);
  const fd = await R('var b=ed.querySelector(\'[data-fo="ap:c:button"]\');[window.__fr,!!b&&b.open&&!b.classList.contains("edhide"),!!ed.querySelector(\'[data-fo="ap:prof"].edhide\'),document.activeElement&&document.activeElement.dataset.q==="1",ui.q]');
  ok('Find: "Button" typed in one go redraws the tab once, after the pause (250 ms), not on each key; Components › Button open, Profiles stepped aside, the field keeps the focus', during === 0 && fd[0] === 1 && fd[1] && fd[2] && fd[3] && fd[4] === 'Button', [during, fd]);
  await R('ui.q="";renderEditor()');

  ok('No page error', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
