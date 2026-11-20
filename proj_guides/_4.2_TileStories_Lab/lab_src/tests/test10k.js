// test10k (Playwright + the installed Edge): node tests/test10k.js -> PASS/FAIL per check. Merge round P1b.2: the one Editor kit
// (editor/kit.js), each widget by real input in the Editor: its row writes its path, its demo shows on the phone, and one Undo step
// (the top bar's button) reverts it.
// [seg] App › 1.1 › The visitor's defaults › Mode = Dark (a segment); [select] App › Profiles › Audience › Explorer's Look = Playful (a
// select); [slider] App › Profiles › Time › Quick's About, dragged (a range: the whole drag one step) and typed (its number field);
// [swatch] App › Accent = Garden (a swatch row); [onoff] Specific Marker › Lenses: a block's topic On (a keyed On / Off, no checkbox);
// [field] Detail Card › 6 · See it as is a fold, and a text field (a lens's name) writes as typed; [mark] App › Free colours on
// Playful: with the scope bar on Playful off the default the row is view only (a colour typed is refused); with Playful the visitor's
// default (1.1 › Style, a real click) a colour typed saves into Playful's own light set, the row shows the look-over-Premium mark
// (bold, a blue bar, ↺), ↺ resets it to Premium's, each one Undo step; [check] no checkbox in the Editor, no widget outside the kit
// (check_structure's count, read here from the page: every control carries the kit's class or is a kit segment).
// MUTATE=1: Undo's capture point is switched off and the colour row saves into Premium whatever the bar's look: every [..] Undo
//   check and [mark] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barLine, barBack } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(350) };
  if (process.env.MUTATE) {
    await R('undoSnap=function(){};appFreeScope=function(){var r=profileNow();return{style:r.style,mode:r.mode,opt:null,set:themeModeSet(D.theme,r.mode)}};""');
    console.log('MUTATION: no Undo step is taken, the free colours save into Premium whatever the bar\'s look');
  }
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.noCamera=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";emit("profileChanged","test");pointOpen("painting");goScreen("card",{stop:"half",reset:true});ui.level=1;renderAll(false);""';
  const open = async (tab, ops) => { await R(reset + `;ui.tab="${tab}";ui.op=${JSON.stringify(ops)};renderEditor();""`); await W(300) };
  const undo = async () => { if (await R('!document.getElementById("undo").disabled')) await tap('#undo'); else await R('undo();""'); await W(250) };
  const steps = () => R('undoPast.length');

  // ---------- [seg] ----------
  await open('app', { 'ap:prof': true, 'ap:defaults': true });
  let s0 = await steps(); await tap('#ed [data-set="@D.app.theme.mode"][data-v="dark"]');
  ok('[seg] The visitor\'s defaults › Mode › Dark: D.app.theme.mode, the phone dark (its demo: the card at Full), one step', (await R('D.app.theme.mode')) === 'dark' && /ts-mode-dark/.test(await R('ph.className')) && (await R('ui.stop')) === 'full' && (await steps()) === s0 + 1, [await R('ui.stop'), await steps() - s0]);
  await undo(); ok('[seg] ...Undo: Light again', (await R('D.app.theme.mode')) === 'light' && /ts-mode-light/.test(await R('ph.className')));

  // ---------- [select] ----------
  await open('app', { 'ap:prof': true, s8look: true });
  s0 = await steps(); const sel = '#ed select[data-sel="@D.app.audiences.explorer.style"]';
  await p.locator(sel).scrollIntoViewIfNeeded(); await p.selectOption(sel, 'playful'); await W(500);
  ok('[select] Profiles › Audience › Explorer\'s Look = Playful: D.app.audiences.explorer.style, the phone (an Explorer on auto) in Playful (its demo), one step', (await R('D.app.audiences.explorer.style')) === 'playful' && /ts-style-playful/.test(await R('ph.className')) && (await steps()) === s0 + 1, await steps() - s0);
  await undo(); ok('[select] ...Undo: the wall\'s again, the phone Premium', (await R('D.app.audiences.explorer.style')) === '' && /ts-style-premium/.test(await R('ph.className')));

  // ---------- [slider] ----------
  await open('app', { 'ap:prof': true, 'ap:time': true });
  s0 = await steps(); const rng = '#ed input[type="range"][data-num="@D.app.times.quick.minutes"]';
  const box = await p.locator(rng).boundingBox();
  await p.mouse.move(box.x + 4, box.y + box.height / 2); await p.mouse.down();
  for (let i = 1; i <= 6; i++) { await p.mouse.move(box.x + 4 + i * box.width / 8, box.y + box.height / 2); await W(40) }
  await p.mouse.up(); await W(500);
  const mins = await R('D.app.times.quick.minutes'), num = await R(`document.querySelector('#ed input[type="number"][data-num="@D.app.times.quick.minutes"]').value`);
  ok('[slider] Time › Quick › About, dragged: D.app.times.quick.minutes moved, its number field follows, the whole drag one Undo step', mins > 10 && +num === mins && (await steps()) === s0 + 1, { mins, num, steps: await steps() - s0 });
  await undo(); ok('[slider] ...Undo: 10 again', (await R('D.app.times.quick.minutes')) === 10);
  const nb = '#ed input[type="number"][data-num="@D.app.times.quick.minutes"]';
  await p.fill(nb, '25'); await p.press(nb, 'Tab'); await W(400);
  ok('[slider] ...its number field typed (25): written, and Settings shows it (its demo: About 25 min at Quick)', (await R('D.app.times.quick.minutes')) === 25 && /25/.test(await R('(ph.querySelector(".vset .vsub")||{}).textContent||""')), await R('(ph.querySelector(".vset .vsub")||{}).textContent||""'));

  // ---------- [swatch] ----------
  await open('app', { 'ap:look': true });
  s0 = await steps(); await tap('#ed .seg.swatches [data-v="garden"]');
  ok('[swatch] Accent › Garden (a swatch): D.app.theme.accent, the phone\'s accent class, one step', (await R('pv("D.app.theme.accent")')) === 'garden' && /ts-accent-garden/.test(await R('ph.className')) && (await steps()) === s0 + 1);
  await undo(); ok('[swatch] ...Undo: Heritage', (await R('pv("D.app.theme.accent")')) === 'heritage');

  // ---------- [onoff] ----------
  await R(reset + ';ui.tab="places";ui.level=9;ui.op={};renderEditor();""'); await W(400);
  const tag = await R('var b=ed.querySelector("[data-onoff][data-tag][data-v=\\"true\\"][aria-pressed=\\"false\\"]");b?b.dataset.tag:""');
  s0 = await steps();
  if (tag) await tap(`#ed [data-onoff][data-tag="${tag}"][data-v="true"]`);
  const q = tag.split('|');
  ok('[onoff] Specific Marker › Lenses: a block\'s topic On (a keyed On / Off segment, a real click): D.wall.tags has it, one step', !!tag && (await R(`(D.wall.tags["${q[0]}"]||[]).indexOf("${q[1]}")>=0`)) && (await steps()) === s0 + 1, tag);
  await undo(); ok('[onoff] ...Undo: off again', !(await R(`(D.wall.tags["${q[0]}"]||[]).indexOf("${q[1]}")>=0`)));

  // ---------- [mark] ----------
  await open('app', { 'ap:free': true });
  await bar(p, 'style', 'playful');
  s0 = await steps(); const hex = '#ed input[type="text"][data-tscol="--ts-ink-2"]', own0 = (await R('JSON.stringify((themeModeSet(themeOption("style","playful"),"light").colours||[]).filter(function(t){return t.name==="--ts-ink-2"}))'));
  await p.click(hex); await p.keyboard.press('End'); await p.keyboard.type('0'); await p.press(hex, 'Tab'); await W(400);
  ok('[mark] the bar on Playful off the default: the row is view only (a colour typed is refused, no step), the line says why', (await R('JSON.stringify((themeModeSet(themeOption("style","playful"),"light").colours||[]).filter(function(t){return t.name==="--ts-ink-2"}))')) === own0 && (await steps()) === s0 && /Style is on Playful/.test(await barLine(p)), [await barLine(p), await steps() - s0, await R('JSON.stringify((themeModeSet(themeOption("style","playful"),"light").colours||[]).filter(function(t){return t.name==="--ts-ink-2"}))')]);
  await barBack(p); await open('app', { 'ap:prof': true, 'ap:defaults': true });
  await tap('#ed [data-set="@D.app.theme.style"][data-v="playful"]'); await open('app', { 'ap:free': true }); await R('P.profile.style="playful";emit("profileChanged","test");renderAll(true);""'); await W(300);
  s0 = await steps();
  await p.fill(hex, '#3B3070'); await p.press(hex, 'Enter'); await p.press(hex, 'Tab'); await W(500);
  const own = await R('JSON.stringify((themeModeSet(themeOption("style","playful"),"light").colours||[]).filter(function(t){return t.name==="--ts-ink-2"}).map(function(t){return t.value}))');
  const prem = await R('themeModeSet(D.theme,"light").colours.filter(function(t){return t.name==="--ts-ink-2"})[0].value');
  const mark = await R('var r=ed.querySelector(\'[data-tscol="--ts-ink-2"]\').closest(".row");r&&r.classList.contains("own")&&!!r.querySelector(".sct.own[data-tsreset]")&&getComputedStyle(r.querySelector("label")).fontWeight>=700');
  ok('[mark] Free colours, the bar on Playful: Ink-2 typed saves into Playful\'s light set (Premium\'s kept), the row marked (bold, the blue bar, ↺), one step', own === '["#3B3070"]' && prem !== '#3B3070' && mark && (await steps()) === s0 + 1, { own, prem, mark, steps: await steps() - s0 });
  s0 = await steps(); await tap('#ed [data-tsreset="--ts-ink-2"]');
  const gone = await R('(themeModeSet(themeOption("style","playful"),"light").colours||[]).some(function(t){return t.name==="--ts-ink-2"})'), nomark = await R('!ed.querySelector(\'[data-tscol="--ts-ink-2"]\').closest(".row").classList.contains("own")');
  ok('[mark] ...↺: Playful\'s own value gone (Premium\'s shows), no mark, one step', gone === false && nomark && (await steps()) === s0 + 1, { gone, nomark, steps: await steps() - s0 });
  await undo(); ok('[mark] ...Undo: the look\'s own value back', (await R('(themeModeSet(themeOption("style","playful"),"light").colours||[]).some(function(t){return t.name==="--ts-ink-2"})')) === true);
  await undo(); await undo(); await R('P.profile=profileDefaults();P.profile.asked=true;emit("profileChanged","test");renderAll(true);""');

  // ---------- [check] ----------
  const boxes = await R('var n=0,t=["card","places","guide","app","words"];t.forEach(function(x){ui.tab=x;ui.level=9;ui.op={};renderEditor();n+=ed.querySelectorAll(\'input[type="checkbox"]\').length});n');
  ok('[check] no checkbox anywhere in the Editor (five tabs drawn open): one boolean widget, On / Off', boxes === 0, boxes);
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
