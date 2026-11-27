// test8q (Playwright + the installed Edge, WebGL by SwiftShader): node tests/test8q.js -> PASS/FAIL per check. The peek and the walk to the
// wall (mascot/peek.js, mascot/walk.js) with the 3D model, and the model's still where the 3D does not draw.
// [peek]     Azu rises in a box whose bottom is the told block's top edge (it clips), the 3D model's live canvas inside it, then sinks back.
// [walk]     the walk: the live canvas in the walker, its walk clip while it travels; it arrives on the point (within 2 px), smaller; in Ask
//            about the view an answer that lights a point sends Azu there; closing the panel sends it home; Reduce Motion: a cut.
// [fallback] with the models blocked (as the self-test, file:// or a failed WebGL) the peek and the walker show the model's still, no
//            other drawing.
// [editor]   7.1 › The mascot's moments: Walks to the wall and the three Try; "Walk to the Torreão" by a real click walks to it from the
//            Lab's opening wall.
// MUTATE=1: the walker and the peek left out of the live canvas's hosts (mascot/azu3d.js az3dHost): [peek] and [walk] turn red.
// MUTATE=touch: the sit rule's touch tolerance (mascot/placement.js AZ_SIT_TOUCH, P10.5) set to 0: the guide block's edge has no free point
//   (the arm's bottom and its gap lie 0.2 px into its first line), so [peek] turns red.
const { chromium, labUrl } = require('./pw');
const MT = process.env.MUTATE === 'touch', M = !!process.env.MUTATE && !MT;
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const errs = [];
  const open = async (block) => {
    const p = await b.newPage({ viewport: { width: 1400, height: 900 } }); p.on('pageerror', e => errs.push(e.message));
    if (block) await p.route('**/assets/mascot/*.glb.js', r => r.abort());
    await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(500);
    return p;
  };
  const p = await open(false);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms);
  const until = async (cond, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await R(cond)) return true; await W(100) } return false };
  if (M) await R('az3dHost=function(){return ph.querySelector(".mascot")||(gbAzu()?ph.querySelector(".azfab"):null)};""');
  if (MT) await R('AZ_SIT_TOUCH=0;""');
  await R('setWall("ribeira");D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="en";P.guide.mute=true;P.introSeen=true;sampleFn=null;D.guidance.on=false;ui.view="main";ui.stop="full";renderAll(false);startTour();""');
  ok('[setup] the 3D model drawn live in the tour\'s figure', await until('Azu3D.state().ready&&!!Azu3D.canvas()&&!!Azu3D.canvas().closest(".mascot")', 60000), await R('JSON.stringify([Azu3D.state().ready,Azu3D.state().err])'));
  // ---------- [peek] ----------
  /* the peek rises from a free point of the block's visible top edge (calls 95 d and 96 b, mascot/peek.js): Quick facts under the guide
     block has none (its edge has words: no peek, said so); the guide block (the card's first) has one, where it rises from the block's visible
     surface (mascot/placement.js's azSurface, below the element's own top) */
  const PEEK = 'scr.querySelector(\'[data-ref="b:b_guide"]\')';
  /* P10.5 triage: since P9.0 (call 106 a) the tour plays on the wall with the card sheet away (its top at 854, closed), so after the stop
     the sheet travels back to Full and the card's blocks play their entrance (card/motion.js, .mv.pre -> .in); read mid-way, the edge is off
     the card, or a line of words still sliding into place lies under the front arm (no free point at any height). Read at rest */
  const REST = '(function(){return Math.abs(gdPR(scr).t-stopTop(ui.stop))<1&&!scr.getAnimations({subtree:true}).some(function(a){var t=a.effect&&a.effect.target;return a.playState==="running"&&a instanceof CSSTransition&&!!t&&(t===scr||!!(t.closest&&t.closest(".mv")))})})()';
  await R('stopTour();ui.view="main";ui.stop="full";renderPhone(false);""'); const rest1 = await until(REST, 8000);
  await R('var f=scr.querySelector(\'[data-ref="b:b_facts"]\');scr.scrollTop+=f.getBoundingClientRect().top-scr.getBoundingClientRect().top-200;azPeek(f);""'); await W(300);
  const pf = await R('JSON.stringify([!!ph.querySelector(".azpeek"),G.azSitWhy])').then(JSON.parse);
  ok('[peek] Quick facts under the guide block: no free point on its top edge, so no peek, and it says why (call 95 d)', !pf[0] && pf[1] === "this block's edge has words", pf);
  /* the block scrolled to the first height where its edge has a free point (the app's own rule, azSitOn), then the peek */
  const FREE = 'var el=' + PEEK + ',o=[120,160,200,240,280,320].filter(function(d){scr.scrollTop+=el.getBoundingClientRect().top-scr.getBoundingClientRect().top-d;return!!azSitOn(el)})[0]||200;scr.scrollTop+=el.getBoundingClientRect().top-scr.getBoundingClientRect().top-o;JSON.stringify({o:o,sp:azPeek(el),why:G.azSitWhy})';
  // P10.5 triage: the peek's start said in the check's info (the height scrolled to, the spot, the reason), so a red says where it failed
  const rest2 = await until(REST, 8000); const free = await R(FREE); await W(900);
  const pk = await R('JSON.stringify((function(){var x=ph.querySelector(".azpeek"),e=' + PEEK + ';if(!x)return null;var s=x.querySelector(".azstill");return[Math.round(gdPR(x).b-azSurface(e).t),x.classList.contains("up"),getComputedStyle(x).overflow,!!x.querySelector("canvas.az3d"),s?getComputedStyle(s).display:"none"]})())').then(JSON.parse);
  ok('[peek] Azu rises in a box whose bottom is the block\'s top edge (it clips), the 3D model\'s live canvas inside it (its still hidden)', pk && Math.abs(pk[0]) <= 2 && pk[1] && pk[2] === 'hidden' && pk[3] && pk[4] === 'none', { pk, free, rest: [rest1, rest2], now: await R('JSON.stringify([!!G.azSit,G.on,ui.view,ui.stop])') });
  await W(3600);
  ok('[peek] ...and sinks back after a moment', await R('!ph.querySelector(".azpeek")'));
  // ---------- [walk] ----------
  await R('ui.stop="closed";ui.camX=.4;renderPhone(false);setOverlay("ask",true);camLayer();azWalk("torreao");""'); await W(500);
  const mid = await J();
  async function J() { return R('JSON.stringify([G.azWalk,!!ph.querySelector(".azwalker canvas.az3d"),Azu3D.state().clip])').then(JSON.parse) }
  await W(1600);
  const end = await R('JSON.stringify((function(){var w=ph.querySelector(".azwalker"),m=w.style.transform.match(/translate\\(([-\\d.]+)px, ?([-\\d.]+)px\\) scale\\(([\\d.]+)\\)/),t=poiScreen(D.wall.wallPois.filter(function(p){return p.id==="torreao"})[0]);return[+m[1]+32-t.x,+m[2]+70-t.y,+m[3],w.classList.contains("arrived"),G.azWalk,!!w.querySelector("canvas.az3d")]})())').then(JSON.parse);
  ok('[walk] while it travels: the 3D model\'s live canvas in the walker, playing its walk clip', mid[0] === true && mid[1] && mid[2] === 'walk', mid);
  ok('[walk] ...it arrives on the point (within 2 px), smaller, still the live canvas', Math.abs(end[0]) < 2 && Math.abs(end[1]) < 2 && end[2] < 0.7 && end[3] && end[4] === false && end[5], end);
  await R('ph.querySelector(".azwalker")&&ph.querySelector(".azwalker").remove();camAsk("","oldest");""'); await W(2600);
  const lit = await R('JSON.stringify([G.cam.lit[0],ph.querySelector(".azwalker")&&ph.querySelector(".azwalker").dataset.at,D.guide.azuWalk])').then(JSON.parse);
  ok('[walk] Ask about the view (Walks to the wall On): Azu walks to the point the answer lights', lit[0] && lit[0] === lit[1], lit);
  await R('setOverlay("ask",false);camLayer();""');
  ok('[walk] closing the panel sends Azu home (the walker goes)', await R('!ph.querySelector(".azwalker")'));
  await R('D.guide.azuWalk=false;setOverlay("ask",true);camLayer();camAsk("","oldest");""'); await W(2600);
  ok('[walk] Walks to the wall Off: the answer lights its point, no walk', await R('G.cam.lit.length>0&&!ph.querySelector(".azwalker")'));
  await R('D.guide.azuWalk=true;setOverlay("ask",false);camLayer();P.profile.motion="reduced";ui.stop="closed";renderPhone(false);setOverlay("ask",true);camLayer();azWalk("painting");""'); await W(150);
  const rm = await R('var w=ph.querySelector(".azwalker");JSON.stringify([w?w.className:null,G.azWalk])').then(JSON.parse);
  ok('[walk] Reduce Motion: the walk is a cut (it is already there)', rm[0] && rm[0].indexOf('arrived') >= 0 && rm[1] === false, rm);
  await R('P.profile.motion="phone";setOverlay("ask",false);camLayer();""');
  // ---------- [editor] ----------
  await R('setWall("lisbon");ui.tab="guide";ui.op={};ui.op["7.1"]=true;ui.op["gt:moments"]=true;renderEditor();""'); await W(400);
  const edr = await R('JSON.stringify((function(){var f=ed.querySelector(\'[data-fo="gt:moments"]\');return f?[/Walks to the wall/.test(f.textContent),f.querySelectorAll("[data-azqtry]").length,!/Mascot source|Tile of light|2\\.5D/.test(ed.textContent)]:null})())').then(JSON.parse);
  ok('[editor] 7.1 › The mascot\'s moments: Walks to the wall and the three Try (peek, walk, think); no Editor text offers another mascot source', edr && edr[0] && edr[1] === 3 && edr[2], edr);
  await p.click('#ed [data-azqtry="walk"]'); await W(2400);
  const tw = await R('JSON.stringify([LAB.wall,(ph.querySelector(".azwalker")||{className:""}).className])').then(JSON.parse);
  ok('[editor] Try › Walk to the Torreão (a real click, from the Lab\'s opening wall): the Ribeira wall, Azu walks there and arrives', tw[0] === 'ribeira' && /arrived/.test(tw[1]), tw);
  await p.close();
  // ---------- [fallback] ----------
  const q = await open(true);
  const Q = src => q.evaluate(s => LAB.run(s), src);
  await Q('setWall("ribeira");D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;D.guidance.on=false;ui.view="main";ui.stop="full";renderAll(false);""'); await q.waitForTimeout(1500);
  await Q(FREE); await q.waitForTimeout(900);
  const host = sel => Q(`JSON.stringify((function(){var h=ph.querySelector(${JSON.stringify(sel)});if(!h)return null;var s=h.querySelector("img.azstill");return[!!s&&getComputedStyle(s).display!=="none"&&s.getBoundingClientRect().width>0,h.querySelectorAll("svg,canvas").length]})())`).then(JSON.parse);
  const fp = await host('.azpeek-in');
  await q.waitForTimeout(3600); await Q('ui.stop="closed";ui.camX=.4;renderPhone(false);setOverlay("ask",true);camLayer();azWalk("torreao");""'); await q.waitForTimeout(500);
  const fw = await host('.azwalker'), ff = await Q('JSON.stringify([Azu3D.state().failed,!!Azu3D.canvas()])').then(JSON.parse);
  ok('[fallback] the models blocked (the 3D fails): the peek and the walker show the model\'s still, and no other drawing', ff[0] && !ff[1] && fp && fp[0] && fp[1] === 0 && fw && fw[0] && fw[1] === 0, { fp, fw, ff });
  await q.close();
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  if (M) console.log('MUTATION: the walker and the peek left out of the live canvas\'s hosts');
  if (MT) console.log('MUTATION: the sit rule\'s touch tolerance set to 0');
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1) });
