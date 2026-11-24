// v8z checks (Playwright + the installed Edge): node test8z.js -> PASS/FAIL per check
// The mascot's size, and a character per audience, pressed in the Editor.
const { chromium, labUrl } = require('./pw');
const { bar, barBack } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 90000 }); await p.waitForTimeout(500);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  // round 21 (21.10): an Editor row inside closed foldouts (the accordions of rounds 20 and 21) is reached as the developer does: each
  // closed foldout above it opened by a real click on its header, from the outside in, then the row's own control clicked (edClick)
  const openAbove = async sel => { for (let i = 0; i < 8; i++) { const m = await p.evaluate(s => LAB.run(`(function(){var b=document.querySelector(${JSON.stringify(s)});if(!b)return false;var ds=[];for(var d=b.closest("details");d;d=d.parentElement&&d.parentElement.closest("details"))ds.unshift(d);var c=ds.filter(function(d){return!d.open})[0];if(!c)return false;c.querySelector(":scope > summary").setAttribute("data-t21","1");return true})()`), sel); if (!m) return; await p.locator('summary[data-t21="1"]').first().click(); await p.evaluate(() => LAB.run('document.querySelectorAll("[data-t21]").forEach(function(x){x.removeAttribute("data-t21")});""')); await p.waitForTimeout(120); } };
  const edClick = async (sel, o) => { await openAbove(sel); await p.locator(sel).first().click(o); };
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  // round 7: a change to an Editor row shows its demo on the phone; this test changes rows mid-scene, so it keeps the phone as it set it
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;sampleFn=null;ui.view="main";ui.stop="half";renderAll(false);ui.tab="guide";renderEditor();ed.querySelector(\'[data-fo="s7mascot"]\').open=true;startTour();pauseTour()'); await W(800);
  // 1. Size: the row, Medium by default; each choice resizes the guide's Azu (its box and the 3D model's live canvas)
  await p.waitForFunction(() => LAB.run('Azu3D.state().ready&&!!ph.querySelector(".mascot .az3d")'), null, { timeout: 60000 }).catch(() => {});
  const opts = await R('Array.from(ed.querySelectorAll(\'[data-set="@D.guide.azuSize"]\')).map(function(b){return b.textContent+(b.getAttribute("aria-pressed")==="true"?"*":"")})');
  ok('Mascot: Size offers Small, Medium (chosen) and Large', opts.join('|') === 'Small|Medium*|Large', opts);
  const dims = {};
  for (const s of ['s', 'm', 'l']) { await edClick(`[data-set="@D.guide.azuSize"][data-v="${s}"]`); await W(400); dims[s] = await R('var m=ph.querySelector(".mascot"),c=m&&m.querySelector(".azgl");[m.offsetWidth,m.offsetHeight,c?c.offsetWidth:0]'); }
  ok('...Small 80 %, Medium 56 px wide, Large 135 % (the box and the live canvas alike)', dims.m[0] === 56 && Math.abs(dims.s[0] - 56 * .8) <= 1 && Math.abs(dims.l[0] - 56 * 1.35) <= 1 && Math.abs(dims.l[2] - 64 * 1.35) <= 1, dims);
  await edClick('[data-set="@D.guide.azuSize"][data-v="m"]'); await W(300);
  // 2. Character per audience: a row in App › Profiles › Audience; each audience's own cells (core/scope.js), at first the guide's own mascot (merge P6.3: one foldout per audience, aud:expert and aud:fun)
  await R('ui.tab="app";ui.op["ap:prof"]=true;ui.op.s8look=true;ui.op["aud:expert"]=true;ui.op["aud:fun"]=true;renderEditor()');
  const sels = await R('Array.from(ed.querySelectorAll(\'[data-sel^="azChar."]\')).map(function(s){return s.dataset.sel+"="+s.options[s.selectedIndex].text+"/"+s.options.length})');
  ok('App › Profiles › Audience: a Character for Expert and Fun, each the guide\'s own at first (its cells: the explorer), with the five models', sels.length === 2 && sels.every(s => /=The explorer\/5$/.test(s)), sels);
  // Fun = the mouse; previewing as Fun turns the guide's Azu into the mouse; Expert keeps the guide's own
  await openAbove('[data-sel="azChar.fun"]'); await p.locator('[data-sel="azChar.fun"]').selectOption('mouse'); await W(300);
  await bar(p, 'audience', 'fun'); await W(500);
  await p.waitForFunction(() => LAB.run('Azu3D.state().ready&&Azu3D.state().model==="mouse"'), null, { timeout: 60000 }).catch(() => {});
  const fam = await R('[pv("D.guide.azuModel"),Azu3D.state().model,!!ph.querySelector(".mascot .az3d")]');
  ok('Preview as Fun: the guide\'s Azu is the mouse', fam[0] === 'mouse' && fam[1] === 'mouse' && fam[2], fam);
  await barBack(p);  // the Editor edits on the visitor's defaults (P3.5b2a): back to them before the next pick
  await openAbove('[data-sel="azChar.expert"]'); await p.locator('[data-sel="azChar.expert"]').selectOption('poet'); await W(300);
  await bar(p, 'audience', 'expert'); await W(600);
  await p.waitForFunction(() => LAB.run('Azu3D.state().model==="poet"&&!Azu3D.state().swapping'), null, { timeout: 60000 }).catch(() => {});
  ok('Preview as Expert: the guide\'s Azu is the poet (Expert\'s own cell), and Fun keeps the mouse', await R('pv("D.guide.azuModel")==="poet"&&Azu3D.state().model==="poet"&&!!ph.querySelector(".mascot .az3d")&&azCharOf("fun")==="mouse"'));
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
