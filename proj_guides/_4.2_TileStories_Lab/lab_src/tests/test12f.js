// test12f (Playwright + the installed Edge): node tests/test12f.js -> PASS/FAIL per check. Merge round P6.2v (call 72): the wall's
// vocabularies, one definition each (Marker Config › 2.1 Categories, 2.4 › Condition), by real input on the Editor's own controls.
// [one]    an edit on 2.1 (a category's symbol by its select, its words typed in its box) reaches every user: the marker drawn on the wall,
//          On tap, Explore, the filter chips and Quick Facts draw the new symbol and say the new words; an edit on 2.4 (Lost's outline and
//          badge by their selects, its words typed) reaches the marker's ring and badge, Status and Compare and the guide's words.
//          "Used by" links to the users and each user links back (real clicks on Go to … and on Its steps).
// [badge]  the marker's badge counts the scale's steps: each step its own symbol (the row's), on a disc in its own colour (the row's colour
//          role, call 75 a: five steps, five discs; WALL_ART keeps no condition colour); + Add a step (its button) gives a sixth step the badge, the Scale and the Ring read; one Undo takes it away.
// [card]   Status and Compare speak the markers' language by default (As on the markers): the step's badge (its symbol), a sample of its
//          line at the marker's dash (full for Intact, Faint and broken for Lost), its word and the year; Compare one such row per place; the badge
//          4.5:1 or more on its disc, nothing clipped at PT text L in the four looks; Scale and Ring (their controls) read the same table.
// [copy]   the lists' check (tools/vocab_check.js): the tree passes; a copy of src/ where a screen keeps the steps' words, a world module a
//          category's colour, or a block maps a step by its key fails, naming the file; a place's pick (category: "category_2") passes.
// [facts]  Quick Facts reads the real lists: Category and level (its control) says the place's category from 2.1 with its symbol and its
//          level's name from 2.2, in EN and PT (never "Level 1"); Related (its control's three sources) lists the wall's places by name
//          in the visitor's language: Same category, Nearest, Linked places (P10.7f: Picked by hand became the place's Linked places).
// MUTATE=1 (or a list: one, badge, card, copy, facts): the users read a copy of the categories taken at load; the badge back to three
// groups; Status and Compare default to the Scale; the check passes every copy; Quick Facts says demo words. Each turns its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const ALL = ['one', 'badge', 'card', 'copy', 'facts'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [copy] the lists' check, in Node, on the tree and on copies of src/ ----------
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p62v-'));
  let tool = fs.readFileSync(path.join(LAB, 'tools', 'vocab_check.js'), 'utf8');
  if (MUT.includes('copy')) { tool = tool.replace('process.exit(copies.length ? 1 : 0);', 'process.exit(0);'); console.log('MUTATION: the check passes every copy') }
  fs.writeFileSync(path.join(tmp, 'vocab_check.js'), tool);
  const check = src => spawnSync('node', [path.join(tmp, 'vocab_check.js')], { env: Object.assign({}, process.env, { ACORN: path.join(LAB, 'node_modules', 'acorn'), VOCAB_SRC: src || path.join(LAB, 'src') }), encoding: 'utf8' });
  const srcCopy = (name, file, add) => { const d = path.join(tmp, name); fs.cpSync(path.join(LAB, 'src'), d, { recursive: true }); fs.appendFileSync(path.join(d, file), '\n' + add + '\n'); return d };
  const k0 = check(), kw = check(srcCopy('words', 'screen/explore.js', 'var XP_STEPS={intact:"Intact",lost:"Lost"};')),
    kc = check(srcCopy('colour', 'world/on-tap.js', 'var TAP_RELIGIOUS=[203,128,255];')), kk = check(srcCopy('key', 'card/blocks.js', 'function stepRank(s){return s==="ruin"?4:0}')),
    kp = check(srcCopy('pick', 'screen/you.js', 'var YOU_PICK={category:"category_2",status:"lost"};'));
  ok('[copy] the lists\' check passes the tree (0 copies) and a module that only picks a row by its key (category: "category_2", status: "lost")', k0.status === 0 && /0 copies/.test(k0.stdout) && kp.status === 0, { k0: k0.stdout.trim().slice(-200), kp: kp.stdout.trim().slice(-200) });
  ok('[copy] a screen with the steps\' own words, a world module with a category\'s colour, a block mapping a step by its key: each fails the build, its file named',
    kw.status === 1 && /src\/screen\/explore\.js:\d+ keeps its own copy: .*"intact"/.test(kw.stdout) && /src\/screen\/explore\.js:\d+ .*words "Intact"/.test(kw.stdout) &&
    kc.status === 1 && /src\/world\/on-tap\.js:\d+ keeps its own copy: the category colour \[203, 128, 255\]/.test(kc.stdout) && kk.status === 1 && /src\/card\/blocks\.js:\d+ keeps its own copy: the condition step key "ruin"/.test(kk.stdout),
    { kw: kw.stdout.trim().slice(0, 400), kc: kc.stdout.trim().slice(0, 300), kk: kk.stdout.trim().slice(0, 300) });
  tsec('copy');

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const defaults = await J('[D.card.blockDefs.status.o.look,D.card.blockDefs.compare_points.o.look]');
  if (MUT.includes('one')) { await R('var _cats=JSON.parse(JSON.stringify(D.wall.cats));wallCat=function(p){return _cats.filter(function(c){return c.key===(p&&p.category)})[0]||CAT_NONE};""'); console.log('MUTATION: the users read a copy of the categories taken at load') }
  if (MUT.includes('badge')) { await R('var _cs=conditionStep;conditionStep=function(k){var s=_cs(k);if(!s)return s;return Object.assign({},s,{row:Object.assign({},s.row,{badge:s.i===0?"check":s.i<3?"tilde":"gone"})})};""'); console.log('MUTATION: the badge back to three groups') }
  if (MUT.includes('card')) { await R('D.card.blockDefs.status.o.look="scale";D.card.blockDefs.compare_points.o.look="scale";""'); defaults[0] = defaults[1] = 'scale'; console.log('MUTATION: Status and Compare default to the Scale') }
  if (MUT.includes('facts')) { await R('factsCategory=function(){return{name:"Royal palace",level:"Level 1",symbol:"crown"}};""'); console.log('MUTATION: Quick Facts says demo words') }
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};ui.chosen={};D.wall.theme={};';
  const prof = (style, mode, lang, text) => R(base + `P.profile.style="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text || 'm'}";P.profile.motion="reduced";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async kind => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(250); return `[data-ref="b:${id}"]` };
  const openEd = async (tab, folds) => { await R(`ui.tab="${tab}";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});renderEditor();""`); await W(400) };
  const pick = async (sel, v) => { const l = p.locator(`#ed select[data-sel="@${sel}"]`).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.selectOption(v); await W(400); return true };
  const type = async (pth, v) => { const l = p.locator(`#ed [data-path="${pth}"]`).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.fill(v); await l.press('Tab'); await W(400); return true };
  const blockOpt = async (kind, key, v) => { await openEd('card', ['n:4.3', 's3', 's3b', 'bd:' + kind]); const l = p.locator(`#ed [data-set="@D.card.blockDefs.${kind}.o.${key}"][data-v="${v}"]`).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(400); return true };
  // what the wall's marker of a place draws: the glyphs (uiIconPath's keys) and the ring's dash, through a look (its own or one named)
  const drawn = (id, look, status) => J(`(function(){var c=document.createElement("canvas");c.width=c.height=160;var x=c.getContext("2d"),keys=[],dash=[],fills=[],o=uiIconPath,sd=x.setLineDash,fl=x.fill;
    uiIconPath=function(k){keys.push(k);return o(k)};x.setLineDash=function(d){if(d&&d.length)dash.push(d.join(","));return sd.call(this,d)};x.fill=function(){fills.push(String(this.fillStyle));return fl.apply(this,arguments)};
    try{var pl=Object.assign({},placeById(${JSON.stringify(id)}),${status ? '{status:' + JSON.stringify(status) + '}' : '{}'});drawWallPoint(x,80,80,1.5,pl,${look ? 'effectResolve({look:' + JSON.stringify(look) + '})' : 'placeLook(pl,"point")'},{a:1})}finally{uiIconPath=o}return{keys:keys,dash:dash,fills:fills,url:c.toDataURL()}})()`);
  // a glyph's markup as the DOM serializes it (an element closed by its end tag), so the card's and uiIcon's compare
  const svgOf = k => J(`uiIcon(${JSON.stringify(k)})`).then(h => h.replace(/<(path|circle|rect)([^>]*?)\/>/g, '<$1$2></$1>'));
  await prof('premium', 'light', 'en');

  // ---------- [card] the markers' language by default ----------
  ok('[card] Status and Compare default to As on the markers (call 72 R2)', defaults[0] === 'marker' && defaults[1] === 'marker', defaults);
  await demo(); let ss = await at('status');
  const cardCond = sel => J(`[].map.call(scr.querySelectorAll('${sel} .cond'),function(e){var l=e.querySelector(".cond__lsample line"),bd=e.querySelector(".cond__badge");return{look:(e.className.match(/cond--(\\w+)/)||[])[1],key:e.dataset.cond,badge:bd&&bd.dataset.badge,svg:bd&&bd.innerHTML,dash:l?l.getAttribute("stroke-dasharray"):null,word:(e.querySelector(".cond__word")||{}).textContent,name:(e.querySelector(".cond__name")||{}).textContent||"",line:(e.querySelector(".cond__line")||{}).textContent||""}})`);
  const st1 = await cardCond(ss), lostSvg = (await svgOf('gone')).replace(/^<svg[^>]*>|<\/svg>$/g, '');
  const sc = await at('compare_points'), cp1 = await cardCond(sc);
  ok('[card] Status As on the markers: Lost\'s badge (its symbol, the same glyph as the marker\'s), a broken sample of its line (Lost\'s own, call 75 b) at the marker\'s rhythm, its word and the year',
    st1.length === 1 && st1[0].look === 'marker' && st1[0].badge === 'gone' && st1[0].svg.indexOf(lostSvg.slice(0, 30)) >= 0 && st1[0].dash === '5 5 1.5 8' && st1[0].word === 'Lost' && st1[0].line === '1755', st1);
  // merge P6.6 (call 81 a): Compare Points compares with its Compares row's place, the Domed church by default (Damaged); the names are
  // places.js's own ("The Ribeira Palace")
  ok('[card] Compare: one such row per place: its name, its step\'s badge and line (The Ribeira Palace Lost broken, The Domed church (its article, call 166 a) Damaged, its crack and dashed 2.5 3.5) and the step\'s word',
    cp1.length === 2 && cp1.every(c => c.look === 'marker') && cp1[0].name === 'The Ribeira Palace' && cp1[0].badge === 'gone' && cp1[0].dash === '5 5 1.5 8' && cp1[1].name === 'The Domed church' && cp1[1].badge === 'crack' && cp1[1].dash === '2.5 3.5' && cp1[1].word === 'Damaged', cp1);
  await R(`placeById("ribeira_palace").status="intact";renderAll(false);""`); await W(300); ss = await at('status');
  const st2 = await cardCond(ss); await R(`placeById("ribeira_palace").status="lost";renderAll(false);""`);
  ok('[card] Intact (the place\'s own condition, call 75 b): the check badge and a full line (no dash)', st2[0] && st2[0].badge === 'check' && !st2[0].dash && st2[0].word === 'Intact', st2);
  // the four looks, PT at text L: the badge's glyph on its disc 4.5:1, nothing clipped, the row inside the block
  const looks = [];
  for (const [s, m] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await prof(s, m, 'pt', 'l'); await demo();
    for (const kind of ['status', 'compare_points']) { const sel = await at(kind);
      looks.push(Object.assign({ s, m, kind }, await J(`(function(){var blk=scr.querySelector('${sel}'),br=blk.getBoundingClientRect(),out=[];blk.querySelectorAll(".cond--marker").forEach(function(e){var bd=e.querySelector(".cond__badge"),cs=getComputedStyle(bd),r=e.getBoundingClientRect(),w=e.querySelector(".cond__word");
        out.push({bg:cs.backgroundColor,fg:cs.color,inside:r.left>=br.left-1&&r.right<=br.right+1,clip:[].some.call(e.querySelectorAll("b,small"),function(t){return t.scrollWidth>t.clientWidth+1}),word:w&&w.textContent})});return out})()`))) }
  }
  const lum = c => { const v = String(c).match(/[\d.]+/g).map(Number); return v.slice(0, 3).map(x => { x /= 255; return x <= 0.03928 ? x / 12.92 : Math.pow((x + 0.055) / 1.055, 2.4) }).reduce((a, x, i) => a + x * [0.2126, 0.7152, 0.0722][i], 0) };
  const cr = (a, b2) => { const x = lum(a), y = lum(b2); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05) };
  const lk = looks.map(l => Object.keys(l).filter(k => /^\d+$/.test(k)).map(k => l[k])).flat();
  ok('[card] PT at text L in the four looks: every marker row inside its block, no word clipped, the badge\'s glyph 4.5:1 or more on its disc, PT words (Perdido, Danificado)',
    lk.length === 12 && lk.every(r => r.inside && !r.clip && cr(r.fg, r.bg) >= 4.5) && lk.some(r => r.word === 'Perdido') && lk.some(r => r.word === 'Danificado'), looks.map(l => [l.s, l.m, l.kind, (l[0] || {}).word, l[0] && cr(l[0].fg, l[0].bg).toFixed(1), (l[0] || {}).inside, (l[0] || {}).clip]));
  await prof('premium', 'light', 'en');
  // Scale and Ring stay as options, reading the same table
  await blockOpt('status', 'look', 'scale'); await demo(); ss = await at('status');
  const sl = await J(`[scr.querySelectorAll('${ss} .cond__seg').length,scr.querySelectorAll('${ss} .cond__seg--on').length]`);
  await blockOpt('status', 'look', 'ring'); await demo(); ss = await at('status');
  const rg = await J(`[scr.querySelectorAll('${ss} .cond__arc').length,scr.querySelectorAll('${ss} .cond__arc--on').length]`);
  ok('[card] Scale and Ring (their controls) read the same scale: 5 segments all filled for Lost; 4 arcs, none lit', sl[0] === 5 && sl[1] === 5 && rg[0] === 4 && rg[1] === 0, { sl, rg });
  await blockOpt('status', 'look', 'marker');
  tsec('card');

  // ---------- [badge] the scale's steps, each its own symbol on its own colour ----------
  const steps = await J('D.wall.conditions.map(function(c){return[c.key,c.badge]})'), bs = [];
  for (const [k] of steps) bs.push(await drawn('ribeira_palace', 'pt_tiledisc', k));
  const fills = new Set(bs.map(x => x.fills.join('|'))), wa = await J('Object.keys(WALL_ART)');
  ok('[badge] the badge counts the scale\'s 5 steps: each draws its row\'s symbol (check, tilde, crack, ruins, gone), 5 different marks',
    steps.length === 5 && bs.every((x, i) => x.keys.indexOf(steps[i][1]) >= 0) && new Set(steps.map(s => s[1])).size === 5 && new Set(bs.map(x => x.url)).size === 5, { steps, keys: bs.map(x => x.keys) });
  ok('[badge] each step its own disc colour, its row\'s colour role (call 75 a: five steps, five fills; WALL_ART keeps no condition colour)', fills.size === 5 && !wa.some(k => /intact|partial|destroyed|lost|unknown/.test(k)), { fills: [...fills].map(f => f.slice(0, 120)), wa });
  // + Add a step (its button): a sixth step the badge, the Scale and the Ring read
  await openEd('global', ['n:2.4', 'cond:table']);
  const add = p.locator('#ed [data-vocab="add|conditions"]').first(); await add.scrollIntoViewIfNeeded(); await add.click(); await W(500);
  const six = await J('D.wall.conditions.length'), sixth = await J('D.wall.conditions[5]&&[D.wall.conditions[5].key,D.wall.conditions[5].badge]');
  await p.keyboard.press('Control+z'); await W(300); const back = await J('D.wall.conditions.length'); await p.keyboard.press('Control+y'); await W(300);
  const b6 = sixth ? await drawn('ribeira_palace', 'pt_tiledisc', sixth[0]) : { keys: [] };
  await blockOpt('status', 'look', 'scale'); await demo(); ss = await at('status'); const sl6 = await J(`scr.querySelectorAll('${ss} .cond__seg').length`);
  await blockOpt('status', 'look', 'ring'); await demo(); ss = await at('status'); const rg6 = await J(`scr.querySelectorAll('${ss} .cond__arc').length`);
  await blockOpt('status', 'look', 'marker');
  ok('[badge] + Add a step (its button): a sixth step, its badge drawn (minus), the Scale 6 segments, the Ring 5 arcs; one Undo takes it away',
    six === 6 && sixth && back === 5 && b6.keys.indexOf(sixth[1]) >= 0 && sl6 === 6 && rg6 === 5, { six, sixth, b6: b6.keys, sl6, rg6, back });
  await R('D.wall.conditions.length=5;renderAll(false);""');
  tsec('badge');

  // ---------- [one] an edit on 2.1 or 2.4 reaches every user ----------
  await openEd('global', ['n:2.1', 'cat:table', 'cat:category_1']);
  const pk1 = await pick('D.wall.cats.0.symbol', 'tower'), ty1 = await type('D.wall.cats.0.name.en', 'Royal Court');
  const tower = (await svgOf('tower')).replace(/^<svg[^>]*>|<\/svg>$/g, '').slice(0, 40);
  const mk = await drawn('ribeira_palace');
  await R('closeOverlays();setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);tapOpen("ribeira_palace");""'); await W(900);
  const tapH = await J('(ph.querySelector(".tapc .tap-cat")||{}).innerHTML||""');
  // round P10.7c: the filter chips are the search's (world/find.js), drawn with its popup open
  await R('closeOverlays();ui.tap=null;tapPaint();renderPhone(false);""'); await W(500);
  const chipH = await J(`(function(){var d=document.createElement("div");d.innerHTML=findChipsHtml();return(d.querySelector('[data-fdcat="category_1"]')||{}).innerHTML||""})()`);
  await R('goScreen("explore");renderPhone(false);""'); await W(500);
  const xpH = await J(`(ph.querySelector('[data-xpplace="ribeira_palace"]')||{}).innerHTML||""`);
  await blockOpt('quick_facts', 'cat', 'cat'); await demo(); const qs = await at('quick_facts');
  const qfH = await J(`(scr.querySelector('${qs} .qf__row b')||{}).innerHTML||""`);
  ok('[one] 2.1: the symbol picked by its select and the words typed reach every user: the wall\'s marker draws the tower, On tap, the filter chip, Explore and Quick Facts draw it and say "Royal Court"',
    pk1 && ty1 && mk.keys.indexOf('tower') >= 0 && mk.keys.indexOf('crown') < 0 && [tapH, chipH, xpH, qfH].every(h => h.indexOf(tower) >= 0 && /Royal Court/.test(h)),
    { pk1, ty1, mk: mk.keys, tap: tapH.slice(-60), chip: chipH.slice(-60), xp: xpH.length, qf: qfH.slice(-60) });
  // 2.4: Lost's outline and badge by their selects, its PT words typed
  await openEd('global', ['n:2.4', 'cond:table', 'cond:lost']);
  const pk2 = await pick('D.wall.conditions.4.line', 'dashed'), pk3 = await pick('D.wall.conditions.4.badge', 'minus'), ty2 = await type('D.wall.conditions.4.name.en', 'Vanished');
  const ring = await drawn('ribeira_palace', 'pt_medallion'), bdg = await drawn('ribeira_palace', 'pt_tiledisc');
  await demo(); ss = await at('status'); const st3 = await cardCond(ss); const cp3 = await cardCond(await at('compare_points'));
  const says = await J(`blockSays(LAB.demoCard.filter(function(x){return x.kind==="status"})[0],"en").text`);
  ok('[one] 2.4: Lost\'s outline (Dashed) and badge (minus) by their selects and its words typed reach the marker\'s ring and badge, Status, Compare and the guide\'s words',
    pk2 && pk3 && ty2 && ring.dash.indexOf('10.5,6') >= 0 && bdg.keys.indexOf('minus') >= 0 && st3[0] && st3[0].dash === '7 4' && st3[0].badge === 'minus' && st3[0].word === 'Vanished' &&
    cp3[0] && cp3[0].badge === 'minus' && cp3[0].word === 'Vanished' && /^Vanished, 1755/.test(says), { pk2, pk3, ty2, ring: ring.dash, bdg: bdg.keys, st3, cp3: cp3[0], says });
  await prof('premium', 'light', 'en');
  // Used by: a link to each user, and each user's link back (real clicks)
  await openEd('global', ['n:2.4', 'cond:table']);
  const users = await J(`[].map.call(ed.querySelectorAll('[data-fo="cond:table"] [data-gonode]'),function(b){return b.dataset.gonode})`);
  const go = p.locator('#ed [data-fo="cond:table"] [data-gonode="4.3|bd:status"]').first(); await go.scrollIntoViewIfNeeded(); await go.click(); await W(500);
  const atStatus = await J(`[ui.tab,!!ed.querySelector('[data-fo="bd:status"][open]')]`);
  const backL = p.locator('#ed [data-fo="bd:status"] [data-gonode="2.4|cond:table"]').first(); const hasBack = await backL.count(); if (hasBack) { await backL.scrollIntoViewIfNeeded(); await backL.click(); await W(500) }
  const atTable = await J(`[ui.tab,!!ed.querySelector('[data-fo="cond:table"][open]')]`);
  await openEd('global', ['n:2.1', 'cat:table']); const catUsers = await J(`[].map.call(ed.querySelectorAll('[data-fo="cat:table"] [data-gonode]'),function(b){return b.dataset.gonode})`);
  const backs = await J(`(function(){var out={};[["card",["n:4.3","s3","s3b","bd:quick_facts","bd:related","bd:compare_points"]],["app",["n:1.3","ap:explore","ap:main"]],["global",["n:2.4","mk:looks","n:2.7","tap:looks"]]].forEach(function(t){ui.tab=t[0];ui.level=1;ui.op={};t[1].forEach(function(k){ui.op[k]=true});renderEditor();
    t[1].forEach(function(k){var f=ed.querySelector('[data-fo="'+k+'"]');if(f&&k.indexOf(":")>0)out[k]=[].map.call(f.querySelectorAll(':scope > .body [data-gonode], [data-gonode]'),function(b){return b.dataset.gonode}).filter(function(g){return/^2\\.(1|2|4)\\|/.test(g)})})});return out})()`);
  ok('[one] Used by: 2.4 › Condition links to the marker looks, Status, Compare, the guide and the places; a real click on Go to Status opens it, and its "Its steps" link brings the table back',
    ['2.4|mk:looks', '4.3|bd:status', '4.3|bd:compare_points', '7.2', '3.3'].every(u => users.indexOf(u) >= 0) && atStatus[0] === 'card' && atStatus[1] && hasBack && atTable[0] === 'global' && atTable[1], { users, atStatus, hasBack, atTable });
  ok('[one] 2.1\'s Used by links to the markers, On tap, Explore, the filters, Quick Facts and Related; each of them (and Compare, the marker looks) links back to its list',
    ['2.4|mk:looks', '2.7|tap:looks', '1.3|ap:explore', '1.3|ap:main', '4.3|bd:quick_facts', '4.3|bd:related'].every(u => catUsers.indexOf(u) >= 0) &&
    (backs['bd:quick_facts'] || []).indexOf('2.1|cat:table') >= 0 && (backs['bd:quick_facts'] || []).indexOf('2.2|lv:looks') >= 0 && (backs['bd:related'] || []).indexOf('2.1|cat:table') >= 0 && (backs['bd:compare_points'] || []).indexOf('2.4|cond:table') >= 0 &&
    ['tap:looks', 'ap:explore', 'ap:main'].every(k => (backs[k] || []).indexOf('2.1|cat:table') >= 0) && (backs['mk:looks'] || []).indexOf('2.1|cat:table') >= 0 && (backs['mk:looks'] || []).indexOf('2.4|cond:table') >= 0, { catUsers, backs });
  tsec('one');
  // back to the shipped lists for [facts]
  await R('D.wall.cats[0].symbol="crown";D.wall.cats[0].name.en="Royal Government";D.wall.conditions[4].line="broken";D.wall.conditions[4].badge="gone";D.wall.conditions[4].name.en="Lost";renderAll(false);""');

  // ---------- [facts] Quick Facts and Related read the real lists ----------
  await blockOpt('quick_facts', 'cat', 'catlevel');
  const facts = async () => { await demo(); const s = await at('quick_facts'); return J(`(function(){var r=scr.querySelector('${s} .qf__row');return r?{label:r.querySelector("small").textContent,value:r.querySelector("b").textContent,svg:(r.querySelector("b svg")||{}).innerHTML||"",all:scr.querySelector('${s}').textContent}:null})()`) };
  const crown = (await svgOf('crown')).replace(/^<svg[^>]*>|<\/svg>$/g, '').slice(0, 30);
  const fEN = await facts(); await prof('premium', 'light', 'pt'); const fPT = await facts();
  const qSays = await J(`blockSays(LAB.demoCard.filter(function(x){return x.kind==="quick_facts"})[0],"pt").cat`);
  ok('[facts] Category and level (its control): the place\'s category from 2.1 with its symbol and its level\'s name from 2.2: "Royal Government · Hub", PT "Governo real · Centro"; never "Level 1" nor demo words; the guide says it too',
    fEN && fEN.label === 'Category' && fEN.value === 'Royal Government · Hub' && fEN.svg.indexOf(crown) >= 0 && fPT && fPT.value === 'Governo real · Centro' && !/Level 1|Nível 1|Royal palace|Palácio real/.test(fEN.all + fPT.all) && qSays && qSays[1] === 'Governo real', { fEN, fPT, qSays });
  const rel = async from => { await blockOpt('related', 'from', from); await demo(); const s = await at('related'); return J(`[].map.call(scr.querySelectorAll('${s} .rel__name'),function(b){return b.textContent})`) };
  const rCat = await rel('category'), rNear = await rel('nearest'), rHand = await rel('linked');
  await prof('premium', 'light', 'en'); const rCatEN = await rel('category');
  const wantNear = await J(`(function(){var me=placeById("ribeira_palace");return D.wall.pois.filter(function(p){return p!==me}).sort(function(a,b){return Math.hypot(a.pos.x-me.pos.x,a.pos.y-me.pos.y)-Math.hypot(b.pos.x-me.pos.x,b.pos.y-me.pos.y)}).slice(0,3).map(function(p){return p.name.pt})})()`);
  const wantLinked = await J(`placeLinkedIds(placeById("ribeira_palace"),"expert").map(function(id){return placeById(id).name.pt}).slice(0,6)`);
  ok('[facts] Related reads the wall\'s places by name (with their articles, call 166 a) in the visitor\'s language: Same category (A Colina do Castelo / Castle Hill, call 170 b), Nearest (the three closest), Linked places (the palace\'s: its two own links first, then the twin church)',
    JSON.stringify(rCat) === '["A Colina do Castelo"]' && JSON.stringify(rCatEN) === '["Castle Hill"]' && JSON.stringify(rNear) === JSON.stringify(wantNear) && JSON.stringify(rHand) === JSON.stringify(wantLinked) && wantLinked.slice(0, 3).join() === 'A Porta em arco,A Colina do Castelo,A Igreja das duas torres', { rCat, rCatEN, rNear, wantNear, rHand, wantLinked });
  await blockOpt('related', 'from', 'linked'); await blockOpt('quick_facts', 'cat', 'no');
  tsec('facts');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close(); fs.rmSync(tmp, { recursive: true, force: true });
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
