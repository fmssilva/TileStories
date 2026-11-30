// v8p checks (Playwright + the installed Edge): node test8p.js -> PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 90000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(500);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  await R('D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="en";P.guide.mute=true;sampleFn=null;D.wall.camCfg.fab=false;D.wall.camCfg.names="middle";ui.view="main";ui.stop="closed";ui.camX=.4;renderAll(false)');
  // 1. the way in names the point nearest the middle (round 7: the guide's button replaces the pill; its menu item names the point)
  await p.locator('#ph .gbtn').click(); await p.waitForTimeout(200);
  const pill = await R('var b=ph.querySelector("[data-gbgo=view]");[!!b,b&&b.textContent,camView().central&&camView().central.name]');
  // round 17: the name mid-sentence by nameIn (round 15b's rule): "Ask about the Ribeira Palace"
  ok('On the wall: the guide button\'s Ask about … names the point nearest the middle (its article lower case mid-sentence)', pill[0] && pill[1] === 'Ask about ' + String(pill[2]).replace(/^(The|An?)(?=\s)/, a => a.toLowerCase()), pill);
  await p.locator('#ph [data-gbgo="view"]').click(); await p.waitForTimeout(200);
  const open = await R('[ph.classList.contains("camopen"),ph.querySelectorAll(".cpin").length,!!ph.querySelector(".cpin.central b"),getComputedStyle(ph.querySelector(".cpin.central b")).opacity,ph.querySelectorAll("[data-cchip]").length]');
  ok('A tap opens the panel: the points in view as pins, the middle one ringed with its name, five suggestions', open[0] && open[1] >= 2 && open[2] && open[3] === '1' && open[4] === 5, open);
  // 2. what the model is given: the points in view and where each sits (no photo)
  const ctx = await R('camContext()');
  ok('The context: each point in view with its place on the screen, and the middle one', ctx.in_view.length >= 2 && ctx.in_view.every(x => /^(top|middle|bottom)( (left|centre|right))?$/.test(x.place)) && ctx.middle === ctx.in_view[0].id, ctx);
  // 3. the suggestions, answered from the view (no model here)
  await p.locator('#ph [data-cchip="what"]').click(); await p.waitForTimeout(600);
  const w = await R('[ph.querySelector(".ca-ans").textContent,ph.querySelectorAll(".cpin.lit").length,ph.querySelectorAll(".cpin").length]');
  ok('What am I looking at?: the middle point, then each other with its place; all lit', w[0].indexOf('In the middle: ') === 0 && w[1] === w[2], w);
  // round P10.7e (study _4.6 S9; this check updated in 80 → 100 % · The map, part 3): "Make me a route" fills My list, never a route of
  // its own: on the authored wall (Lisbon's) the places in view are lit and offered with one chip; this panel's own wall has no places
  await R('setWall("lisbon");ui.view="main";ui.stop="closed";renderAll(false);mainLookAt(0.5,0.6);setOverlay("ask",true);camLayer()'); await p.waitForTimeout(500);
  await p.locator('#ph [data-cchip="route"]').click(); await p.waitForTimeout(600);
  const rt = await R('[ph.querySelector(".ca-ans").textContent,G.cam.lit.length,(ph.querySelector("[data-camoffer=add]")||{}).textContent||"",G.cam.offer?G.cam.offer.ids.length:0]');
  ok('A route (P10.7e): the places in view lit and offered for My list with one chip ("Add N places to your list?"), never numbered pins', rt[3] >= 1 && rt[1] >= 1 && /your list/i.test(rt[2]) && !/1\. /.test(rt[0]), rt);
  await R('G.cam.offer=null;G.cam.lit=[];setWall("ribeira");ui.view="main";ui.stop="closed";ui.camX=.4;renderAll(false);setOverlay("ask",true);camLayer()'); await p.waitForTimeout(500);
  await p.locator('#ph [data-cchip="oldest"]').click(); await p.waitForTimeout(600);
  ok('The oldest here: a point with its year, lit, the rest dimmed', await R('/from about \\d{4}/.test(ph.querySelector(".ca-ans").textContent)&&ph.querySelectorAll(".cpin.lit").length===1&&ph.querySelectorAll(".cpin.dim").length>=1'));
  await p.locator('#ph [data-cchip="kids"]').click(); await p.waitForTimeout(600);
  const hunt = await R('G.cam.hunt');
  const other = await R(`[].filter.call(ph.querySelectorAll(".cpin"),function(x){return x.dataset.cpin!=="${hunt}"})[0].dataset.cpin`);
  await p.locator(`#ph [data-cpin="${other}"]`).click({ force: true }); await p.waitForTimeout(200);
  ok('Treasure hunt: a wrong point says look again', await R('ph.querySelector(".ca-ans").textContent') === await R('TXT("cam_not_it")'));
  await p.locator(`#ph [data-cpin="${hunt}"]`).click({ force: true }); await p.waitForTimeout(300);
  ok('...the right one: found, and it lights', await R(`ph.querySelector(".ca-ans").textContent===TXT("cam_found")&&ph.querySelector('[data-cpin="${hunt}"]').classList.contains("lit")`));
  // 4. moving the phone (a drag on the wall) changes what is in view and the middle point
  const before = await R('camView().central.id');
  const box = await p.locator('#ph').boundingBox(); await p.mouse.move(box.x + 40, box.y + 260); await p.mouse.down(); await p.mouse.move(box.x + 330, box.y + 260, { steps: 8 }); await p.mouse.up(); await p.waitForTimeout(200);
  const after = await R('[ui.camX,camView().central&&camView().central.id,ph.querySelector(".ca-pill").textContent]');
  ok('A drag on the wall (moving the phone): the view and the middle point change, and the pill follows', after[0] < 0.5 && after[1] !== before && after[2].indexOf(after[1] ? (await R(`nameMid(L(D.wall.wallPois.filter(function(p){return p.id==="${after[1]}"})[0].name))`)) : '') > 0, [before, after]);
  // 5. with the model: its tools light the points and offer places for My list (a stand-in model; P10.7e: list_add, on the authored
  // wall, Lisbon's; this check updated in 80 → 100 % · The map, part 3)
  await R('setWall("lisbon");ui.view="main";ui.stop="closed";renderAll(false);mainLookAt(0.5,0.6);setOverlay("ask",true);camLayer()'); await p.waitForTimeout(500);
  await R('window.SAMPLE=[];sampleFn=function(prompt,opts){SAMPLE.push(prompt);var t=opts.tools,v=camContext().in_view.map(function(p){return p.id});t[0].execute({ids:v.slice(0,1)});t[1].execute({ids:v.slice(0,2)});return Promise.resolve({text:"Here you go."})}');
  await p.locator('#ph #caq').fill('Where should I start?'); await p.locator('#ph .ca-form button').click(); await p.waitForTimeout(500);
  const ai = await R('[ph.querySelector(".ca-ans").textContent,G.cam.lit.length,G.cam.offer?G.cam.offer.ids.length:0,/VIEW: \\{"in_view"/.test(SAMPLE[0])&&!/base64|image/.test(SAMPLE[0]),!!ph.querySelector("[data-camoffer=add]")]');
  ok('With the model: it gets the view as text (no photo), lights points and offers places for My list with its tools (the offer\'s chip)', ai[0] === 'Here you go.' && ai[1] >= 1 && ai[2] >= 1 && ai[3] && ai[4], ai);
  await R('sampleFn=null;G.cam.offer=null;G.cam.lit=[];setWall("ribeira");ui.view="main";ui.stop="closed";ui.camX=.4;renderAll(false);setOverlay("ask",true);camLayer()'); await p.waitForTimeout(500);
  // 6. close; a point with a card opens it
  await p.locator('#ph [data-camclose]').click(); await p.waitForTimeout(200);
  ok('Close: the panel and the pins go, the wall\'s markers are back', await R('!ph.classList.contains("camopen")&&!ph.querySelector(".camask.open")'));
  await R('ui.camX=.4;renderAll(false);setOverlay("ask",true);camLayer()'); await p.locator('#ph [data-cpin="painting"]').click({ force: true }); await p.waitForTimeout(400);
  ok('A tap on a point with a card opens its card', await R('ui.stop') === 'half');
  // 7. the words' contrast (the panel, the pins' names)
  await R('ui.stop="closed";renderAll(false);setOverlay("ask",true);camSay("Test.")');
  const c = await R('var px=function(c){var m=c.match(/[\\d.]+/g).map(Number);return[m[0],m[1],m[2]]},lum=function(a){return a.map(function(v){v/=255;return v<=.03928?v/12.92:Math.pow((v+.055)/1.055,2.4)}).reduce(function(s,v,i){return s+v*[.2126,.7152,.0722][i]},0)},cr=function(f,b){var x=lum(px(f)),y=lum(px(b));return Math.round((Math.max(x,y)+.05)/(Math.min(x,y)+.05)*100)/100};[cr(getComputedStyle(ph.querySelector(".ca-ans")).color,getComputedStyle(ph.querySelector(".camask")).backgroundColor),cr("rgb(255,255,255)","rgb(16,18,22)")]');
  ok('The panel\'s words and the pins\' names at 4.5:1 or more', c.every(v => v >= 4.5), c);
  // 8. the Editor
  ok('Editor: Ask about the view in What the visitor sees, after Answers from (round 14), its rows, the wall\'s points and its words', await R('ui.tab="guide";renderEditor();var f=ed.querySelector(\'[data-fo="s7cam"]\');!!f&&f.parentElement.closest("[data-fo]").dataset.fo==="s7ask"&&f.previousElementSibling===rowEl(ed,"s7ask","Answers from")&&/Suggestions/.test(f.textContent)&&f.querySelectorAll("tbody tr").length===D.wall.wallPois.length&&(TXO.s7cam||[]).length===33'));
  // (80 → 100 % · The map, part 3) 33 words: the panel's 25 and, since P10.7e, My list's offer's 8 (ask_list_*, ask_time_left)
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
