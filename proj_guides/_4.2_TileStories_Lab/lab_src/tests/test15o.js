// test15o (about 3 min, Edge over the local server): node tests/test15o.js -> PASS/FAIL per check. Round L2c (L2's hand-off, M2 ready):
// the app shell's lists on one registry, the Mini player, the offline forms, the cues' record, the traits, and the Plano tab.
// [plano]   the Plano tab (LAB ONLY) lists every block of _6.0 §4.2 (by its id), each with its status chip from the Status column.
// [bar]     shell_bar: the action bar from the one action registry; 1.3.4's item list by a real pick (the second button becomes Settings):
//           the phone's bar follows, one Undo step; a 6th on: the Editor's warning.
// [lists]   shell_lists: Choose's questions, Settings' areas, Explore's order per audience (one pattern, three hosts); 1.3.6's Sections
//           show the scope bar's audience.
// [guide]   a tip's Button picks from the registry (scope guide): Show me and Start the hunt are actions; GD_BUTTONS gone.
// [mini]    shell_mini: the Mini player in the guide's Mini slot in the 4 Looks, Under the search, Stop; a real close of a card whose audio
//           plays brings it; 1.3.4's row.
// [offline] net_forms; 1.5's Without a network: one row per registered form.
// [cues]    the cues' record D.app.cues (Unity's UiCueSettings shape); D.card.fb gone; round L2d: 1.4 holds the channels and every cue (13),
//           each Try (a real click) plays its cue; 1.2.5 Motion holds no cue row, one reference to 1.4.
// [traits]  1.1's traits rows; Distances Steps for Expert turns the far line into steps (a trait, never the audience's name).
// MUTATE=1 (or a list: bar, mini, plano): the bar ignores the registry's order; the Mini player never shows; the Plano tab drops a block.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['bar', 'mini', 'plano'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15o")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();ui.fbx.consent=false;fbConsentDraw();D.app.welcome.on=false;setWall("lisbon");if(ui.tap)tapClose();closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);';
  const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return[r[0],r[1],r[2]]})`);
  const edOpen = async (tab, op) => { await R(`ui.tab=${JSON.stringify(tab)};ui.level=1;ui.op=Object.assign({},ui.op,${JSON.stringify(op)});renderEditor();""`); await W(300) };
  const undoN = () => J('undoCan().undo');
  if (MUT.includes('bar')) { await R('mainBarItems=function(){return[{action:"you"},{action:"explore"}]};""'); console.log('MUTATION: the bar ignores the list') }
  if (MUT.includes('mini')) { await R('miniOn=function(){return false};""'); console.log('MUTATION: the Mini player never shows') }
  if (MUT.includes('plano')) { await R('UNITY_PLAN.blocks.pop();""'); console.log('MUTATION: the Plano tab drops a block') }

  // ---------- [plano] ----------
  await R(base + '""');
  await p.locator('.utabs .ptab').click(); await W(400);
  const pl = await J('({ids:[].map.call(ed.querySelectorAll("details[data-fo^=\\"pl:\\"]"),function(d){return d.dataset.fo.slice(3)}),states:[].map.call(ed.querySelectorAll("[data-plstate]"),function(e){return e.dataset.plstate}),chips:[].map.call(ed.querySelectorAll("[data-plstate]"),function(e){return e.textContent}),sel:document.querySelector(".ptab").getAttribute("aria-selected"),writes:ed.querySelectorAll("[data-set],[data-sel],[data-num],input,select").length})');
  const md = require('fs').readFileSync(require('path').join(__dirname, '..', '..', '..', '_6.0_Unity_Implementation_Plan.md'), 'utf8');
  const sec = md.slice(md.indexOf('### 4.2 Milestones'), md.indexOf('### 4.3'));
  const want = [...sec.matchAll(/^\| \*\*([^*]+)\*\*.*\| ([^|]*) \|\s*$/gm)].map(m => [m[1].trim(), m[2].trim()]);
  const stateOf = s => /^(✓\s*)?done|^✓/i.test(s) ? 'done' : /^running/i.test(s) ? 'running' : /^(ready|next)/i.test(s) ? 'ready' : 'planned';
  ok(`[plano] the Plano tab (a real click) lists every block of _6.0 §4.2 (${want.length}) in order, each with its status chip from the Status column; nothing in it writes`,
    want.length > 15 && JSON.stringify(pl.ids) === JSON.stringify(want.map(w => w[0])) && JSON.stringify(pl.states) === JSON.stringify(want.map(w => stateOf(w[1]))) && pl.sel === 'true' && pl.writes === 0, { pl, want: want.map(w => w[0] + ':' + stateOf(w[1])) });
  await R('ui.tab="app";renderEditor();""'); tsec('plano');

  // ---------- [bar] ----------
  const sb = await scene('shell_bar');
  ok('[bar] shell_bar: ' + sb[1], sb[0] === true, sb);
  await R(base + '""'); await edOpen('app', { 'n:1.3': true, 'ap:main': true, 'ap:bar': true, 'il:bar': true, 'il:bar:1': true }); const u0 = await undoN();
  await p.locator('#ed [data-sel="@D.app.main.buttons.items.1.action"]').first().selectOption('settings'); await W(400);
  const b1 = await J('({keys:shBarKeys(),u:undoCan().undo})');
  await R('D.app.main.buttons.items.push({action:"album"},{action:"map"},{action:"tours"});renderAll(true);""'); await W(300);
  const warn = await J('(ed.querySelector("[data-fo=\\"il:bar\\"] .note.warn")||{}).textContent||""');
  ok('[bar] 1.3.4 › Buttons by a real pick: the second button becomes Settings on the phone (Explore · Settings · You), one Undo step; six on: the Editor warns, the phone shows 5',
    b1.keys.join() === 'explore,settings,you' && b1.u === u0 + 1 && /6 buttons on: the phone shows the first 5/.test(warn), { b1, u0, warn });
  await R('D.app.main.buttons.items.splice(3,3);undo();renderAll(true);""'); tsec('bar');

  // ---------- [lists] ----------
  const sl = await scene('shell_lists');
  ok('[lists] shell_lists: ' + sl[1], sl[0] === true, sl);
  await R(base + 'P.profile.audience="fun";emit("profileChanged","audience");""'); await edOpen('app', { 'n:1.3': true, 'ap:explore': true, 'il:xp': true });
  const xl = await J('({note:(ed.querySelector("[data-fo=\\"il:xp\\"] .note")||{}).textContent||"",items:[].map.call(ed.querySelectorAll("[data-fo^=\\"il:xp:\\"] > summary"),function(s){return s.textContent.split(" · ")[0]})})');
  ok('[lists] 1.3.6 › Sections shows the scope bar\'s audience\'s order (Fun: the games before the tours)', /Fun's/.test(xl.note) && xl.items.findIndex(t => /Games/.test(t)) < xl.items.findIndex(t => /Tours/.test(t)), xl);
  await R('P.profile.audience="expert";emit("profileChanged","audience");""'); tsec('lists');

  // ---------- [guide] ----------
  const gd = await J('({opts:gdButtonOpts().map(function(o){return o[0]}),gone:typeof GD_BUTTONS==="undefined"&&typeof GD_BTN_WORD==="undefined",show:ACTION.show&&ACTION.show.scopes.join(),hunt:ACTION.hunt&&ACTION.hunt.scopes.join(),btn:gdBtnOf({button:"hunt"})})');
  ok('[guide] a tip\'s Button picks from the registry (scope guide): None, Show me, the card, the tour, Ask, the hunt; GD_BUTTONS gone; the hunt\'s chip its action\'s words',
    ['none', 'show', 'card', 'tour', 'ask', 'hunt'].every(k => gd.opts.includes(k)) && !gd.opts.includes('save') && gd.gone && gd.show === 'guide' && gd.btn && gd.btn.word === 'gd_btn_hunt' && gd.btn.act === 'hunt', gd);
  tsec('guide');

  // ---------- [mini] ----------
  const sm = await scene('shell_mini');
  ok('[mini] shell_mini: ' + sm[1], sm[0] === true, sm);
  await R(base + 'appTapDemo(0);""'); await W(300);
  const real = await J('(function(){tapClose();doAction("card","painting","t15o");renderPhone(false);var a=ph.querySelector("[data-audio]");if(!a){var c=ph.querySelector("[data-audio]");return{noAudio:true}}a.classList.add("playing");sheetTo("closed");renderPhone(false);var m=ph.querySelector(".cmini");return{mini:!!m,look:m&&m.dataset.look,title:ui.mini&&ui.mini.title}})()');
  await edOpen('app', { 'n:1.3': true, 'ap:main': true });
  const mrow = await J('!!ed.querySelector("[data-set=\\"@D.app.main.miniPlayer\\"]")');
  ok('[mini] a card closed while its audio plays: the Mini player in the guide\'s Mini slot, in the guide panel\'s Look; 1.3.4 › The Mini player\'s place is a row', (real.noAudio || real.mini && real.look === (await J('dkLook()'))) && mrow, { real, mrow });
  await R('ui.mini=null;renderPhone(false);""'); tsec('mini');

  // ---------- [offline] ----------
  const nf = await scene('net_forms');
  ok('[offline] net_forms: ' + nf[1], nf[0] === true, nf);
  await R(base + '""'); await edOpen('app', { 'pol:net': true });
  const of = await J('({n:OFFLINE_FORMS.length,rows:[].filter.call(ed.querySelectorAll("[data-fo=\\"pol:net\\"] .row"),function(r){return/shows on/.test(r.textContent)}).length,gone:typeof NET_FEATURES==="undefined"})');
  ok('[offline] 1.5 › Without a network: one row per registered form (' + of.n + '), NET_FEATURES gone', of.n >= 8 && of.rows === of.n && of.gone, of);
  tsec('offline');

  // ---------- [cues] ----------
  const cu = await J('({keys:Object.keys(D.app.cues).sort().join(),six:UI_CUES.every(function(k){return!!cueOf(k)}),fb:D.card.fb===undefined})');
  const allCues = await J('D.app.cues.cues.map(function(c){return c.id})'), opn = { 'n:1.4': true, 'ap:uicues': true, 's4h': true, 'n:1.2': true, 'n:1.2.5': true, 'ap:motion': true };
  allCues.forEach(id => { opn['cue:' + id] = true });
  await edOpen('app', opn);
  const cr = await J('(function(){var n14=ed.querySelector(\'[data-node="1.4"]\'),n125=ed.querySelector(\'[data-node="1.2.5"]\');return{ch:!!(n14&&n14.querySelector("[data-fo=\\"ap:uicues\\"] [data-set=\\"@D.app.cues.haptics\\"]")),cues:n14?n14.querySelectorAll(\'details[data-fo^="cue:"]\').length:0,'+
    'motionCue:n125?n125.querySelectorAll(\'details[data-fo^="cue:"],[data-fo="ap:uicues"],[data-set^="@D.app.cues"]\').length:-1,ref:!!(n125&&/every one, its sound/.test(n125.textContent)),title:n125?n125.querySelector(":scope > summary").textContent:""}})()');
  await R('D.app.cues.haptics=true;D.app.cues.sound=true;P.vis.sounds=true;P.vis.vibration=true;""');
  const played = [];
  for (const id of allCues) {
    await R('ui.fbLast=null;ui.fbLastAt=0;""');
    const b = p.locator('#ed [data-fo="cue:' + id + '"] [data-try="' + id + '"]').first();
    if (await b.count()) { await b.scrollIntoViewIfNeeded(); await b.click(); await W(120) }
    const f = await J('ui.fbLast&&ui.fbLast.id');
    if (f === id) played.push(id);
  }
  await R('D.app.cues.sound=false;""');
  ok('[cues] the cues\' record D.app.cues (haptics, hapticsStrength, sound, volume, cues), the six UI cues in it, D.card.fb gone; 1.4 holds the channels and all ' + allCues.length + ' cues, each Try (a real click) plays its cue; 1.2.5 "Motion" holds no cue row, one reference to 1.4',
    cu.keys === 'cues,haptics,hapticsStrength,sound,volume' && cu.six && cu.fb && cr.ch && allCues.length === 13 && cr.cues === 13 && played.length === 13 && cr.motionCue === 0 && cr.ref && /^1\.2\.5 · Motion/.test(cr.title), { cu, cr, played });
  tsec('cues');

  // ---------- [traits] ----------
  const tr = await J('(function(){var a=D.app.audiences,k=a.expert.traits.distance;var r={rows:Object.keys(a.fun.traits).length,depth:Object.keys(D.app.times.quick.traits).length};var p=D.wall.pois[3];P.profile.audience="expert";r.m=wallFar(p.id);a.expert.traits.distance="steps";r.s=wallFar(p.id);r.t=audTrait("distance");a.expert.traits.distance=k;return r})()');
  ok('[traits] 1.1: four audience traits, two Depth traits; Expert with Distances Steps reads the far line in steps (a trait, never the audience\'s name)', tr.rows === 4 && tr.depth === 2 && tr.t === 'steps' && (tr.m === '' || tr.m !== tr.s), tr);
  tsec('traits');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the test stopped: ' + (e && e.stack || e)); }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
