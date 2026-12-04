// test11o (Playwright + the installed Edge): node tests/test11o.js -> PASS/FAIL per check. Merge round P3.5b3a (calls 33 h and 37): design
// varies only by Style and Mode (core/scope.js's kinds and SCOPE_FIELDS, core/profile.js's profileResolve, core/theme.js's style options'
// own values, components/registry.js), an empty design cell shows the style's own value (core/scope.js's pv and scopeOwn, editor/kit.js's
// ⚠ tooltip). Real clicks on the scope bar and the Editor, a real key for the clear.
// [playful] with the bar on Playful · Light (real clicks), App › 1.2's Accent Garden, Roundness Sharp and Glass Blurred camera (real
//   clicks) each show on the phone at once (its class and its token), in that cell alone; no style pick wins over a cell;
// [design] the audience (Expert and Fun by real clicks on the bar) changes no class of the phone, no token and no ornament (the
//   eyebrow's sticker, the drop cap, the dividers), in Premium and Playful, Light and Dark; 1.1's audience table has no Roundness,
//   Density nor Ornaments row;
// [migrate] every field that moved from Style · Audience to Style · Mode (the card's named looks) holds one cell per style and mode, each
//   the default audience's value (its shipped value: Tiles, None, Fade...); a table still keyed by the three old audiences (an older
//   config) is re-keyed on load, each new cell taking Explorer's value of its style (core/scope.js's SCOPE_RENAMED: Explorer's is Expert's);
// [empty] a cleared design cell (Delete on Accent, Playful · Dark) shows the Playful style's own Cobalt on the phone (its class and its
//   token), its row ⚠ says "Empty for Playful · Dark: uses the Playful style's value.", nothing pressed; an empty component option shows
//   the style's own value too; an empty word (a field of the kind words) is "" and its ⚠ says the visitor sees nothing;
// [names] no audience roundness, density or ornaments, no style option's picks, no reader of a style's pick over a cell, no aud- or
//   data-orn class left in src/; the moved fields declare Style · Mode.
// MUTATE=1: a style's own option wins over the cell (the old precedence), an audience still sets a design value (Expert's Sharp), an
//   empty design cell shows nothing: [playful], [design] and [empty] turn red.
const { chromium, labUrl } = require('./pw');
const { bar } = require('./bar');
const fs = require('fs'), path = require('path');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(300) };
  const del = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.focus(); await p.keyboard.press('Delete'); await W(300) };
  if (process.env.MUTATE) {
    await R('var _pr=profileResolve;profileResolve=function(a,b,c,d){var r=_pr(a,b,c,d);SCOPE_KNOB_SLOTS.forEach(function(k){var o=themeStyleOwn(r.style,k);if(o)r.picks[k]=o});if(r.audience==="expert")r.picks.roundness="sharp";return r};' +
      'pv=function(path,ctx){if(!scopeDims(path))return getPath(path);return scopeCell(path,ctx)};""');
    console.log('MUTATION: a style\'s own option over the cell; Expert sets Sharp; an empty design cell shows nothing');
  }
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.noCamera=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;' +
    'D.wall.theme={};P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";ui.scopeHold=null;ui.scopeSettings="move";ui.scopeFill="everyone";ui.scopeEmptyOpen=false;' +
    'pointOpen("painting");goScreen("main",{stop:"half",reset:true});ui.level=1;emit("profileChanged","test");""';
  const open = async (tab, pth) => { await R('ui.tab="' + tab + '";ui.op={};(edFindRow("' + pth + '")||{fos:[]}).fos.forEach(function(id){ui.op[id]=true});renderAll(true);""'); await W(300) };
  const tok = names => R('JSON.stringify(' + JSON.stringify(names) + '.map(function(n){return getComputedStyle(ph).getPropertyValue(n).trim()}))').then(JSON.parse);
  const cls = () => R('ph.className');
  const cells = pth => R('JSON.stringify(getPath("' + pth + '"))').then(JSON.parse);
  // a colour token as the browser gives it back (rgb(r, g, b)) equals this hex
  const isHex = (v, hex) => { const n = parseInt(hex.slice(1), 16); return v.replace(/\s/g, '').toLowerCase() === 'rgb(' + [n >> 16 & 255, n >> 8 & 255, n & 255].join(',') + ')' || v.toLowerCase() === hex.toLowerCase() };
  await R(reset); await W(400);

  // ---------- [playful] ----------
  await bar(p, 'theme', 'playful'); await bar(p, 'mode', 'light'); await open('app', 'D.app.theme.accent');
  const c0 = await cls();
  await tap('#ed [data-set="@D.app.theme.accent"][data-v="garden"]');
  const acc = [await cls(), (await tok(['--ts-accent']))[0], await cells('D.app.theme.accent')];
  ok('[playful] Accent › Garden on Playful · Light (real clicks): the phone at once (ts-accent-garden, --ts-accent #174F33), in that cell alone (the other Playful cell keeps Cobalt)',
    /ts-style-balloons/.test(c0) && /ts-accent-cobalt/.test(c0) && /ts-accent-garden/.test(acc[0]) && isHex(acc[1], '#174F33') && acc[2]['theme:playful|mode:light'] === 'garden' && acc[2]['theme:playful|mode:dark'] === 'cobalt' && acc[2]['theme:premium|mode:light'] === 'heritage', acc);
  await open('app', 'D.app.theme.roundness');
  await tap('#ed [data-set="@D.app.theme.roundness"][data-v="sharp"]');
  const rnd = [await cls(), (await tok(['--ts-radius-m']))[0]];
  ok('[playful] Roundness › Sharp on Playful: the phone at once (ts-roundness-sharp, --ts-radius-m 8px), no Round over it', /ts-roundness-sharp/.test(rnd[0]) && !/ts-roundness-round/.test(rnd[0]) && rnd[1] === '8px', rnd);
  await open('app', 'D.app.theme.glass');
  await tap('#ed [data-set="@D.app.theme.glass"][data-v="blur"]');
  const gl = [await cls(), (await tok(['--ts-app-glass-blur']))[0]];
  ok('[playful] Glass › Blurred camera on Playful: the phone at once (ts-glass-blur, the camera blurred again: --ts-app-glass-blur not 0), no Solid over it', /ts-glass-blur/.test(gl[0]) && !/ts-glass-solid/.test(gl[0]) && gl[1] !== '' && gl[1] !== '0' && gl[1] !== '0px', gl);
  const res = await R('JSON.stringify([profileNow().picks.accent,profileNow().picks.roundness,profileNow().picks.glass])');
  ok('[playful] no style pick wins over a cell: the resolved knobs are the cells (Garden, Sharp, Blur)', res === JSON.stringify(['garden', 'sharp', 'blur']), res);
  await R('undo();undo();undo();""'); await W(300);

  // ---------- [design] ----------
  await R(reset); await W(300);
  const TOK = ['--ts-accent', '--ts-radius-m', '--ts-radius-l', '--ts-space-3', '--ts-card-gutter', '--ts-app-glass-blur', '--ts-size-body', '--ts-sheet-open', '--ts-ink'];
  const look = async () => R('(function(){var e=scr.querySelector(".ts-opener__eyebrow"),d=scr.querySelector(".dropcap"),s=scr.querySelector(".secdiv");return JSON.stringify([ph.className,' +
    JSON.stringify(TOK) + '.map(function(n){return getComputedStyle(ph).getPropertyValue(n).trim()}),e?getComputedStyle(e,"::before").content:"-",d?getComputedStyle(d,"::first-letter").cssFloat:"-",s?getComputedStyle(s).display:"-",ph.dataset.orn||""])})()');
  const diff = [];
  for (const st of ['premium', 'playful']) for (const md of ['light', 'dark']) {
    await bar(p, 'theme', st); await bar(p, 'mode', md);
    await R('goScreen("main",{stop:"full",reset:true});renderPhone(false);""'); await W(250);
    const seen = {};
    for (const a of ['expert', 'fun']) { await bar(p, 'audience', a); seen[a] = await look() }
    if (seen.fun !== seen.expert) diff.push({ st, md, expert: seen.expert, fun: seen.fun });
  }
  ok('[design] the audience changes no class, token or ornament on the phone (Expert, Fun by real clicks), in Premium and Playful, Light and Dark', diff.length === 0, diff.slice(0, 1));
  // merge P6.3 (call 75 d, edit in place): 1.1's Audience is one foldout per audience (aud:expert, aud:fun), its rows inside
  await R('ui.tab="app";ui.op={"n:1.1":true,"ap:prof":true,"s8look":true,"aud:expert":true,"aud:fun":true};renderEditor();""'); await W(300);
  const audRows = await R('JSON.stringify([].map.call(ed.querySelectorAll(\'[data-fo="s8look"] [data-fo^="aud:"] .row > label\'),function(l){return l.childNodes[0].textContent}))');
  ok('[design] 1.1\'s audience table: no Roundness, Density nor Ornaments row (Age band, The mascot: content only)', audRows.indexOf('Age band') >= 0 && audRows.indexOf('The mascot') >= 0 && !/Roundness|Density|Ornaments/.test(audRows), audRows);

  // ---------- [migrate] ----------
  await R(reset); await W(300);
  const MOVED = ['D.card.secCfg.start', 'D.card.secCfg.divSec', 'D.card.secCfg.divider', 'D.card.secCfg.motion', 'D.card.cardCfg.topBand'];
  const mig = JSON.parse(await R('JSON.stringify(' + JSON.stringify(MOVED) + '.concat(D.card.sections.map(function(s,i){return"D.card.sections."+i+".start"})).map(function(p){var t=getPath(p);' +
    'return[p,(scopeDims(p)||[]).join(),Object.keys(t).sort().join(),Object.keys(t).every(function(k){return t[k]===SCOPE_SHIPPED[p]}),SCOPE_SHIPPED[p]]}))'));
  const keys4 = 'theme:playful|mode:dark,theme:playful|mode:light,theme:premium|mode:dark,theme:premium|mode:light';
  ok('[migrate] every moved field (the card\'s named looks, every section\'s start) declares Style · Mode and holds its four cells, each the default audience\'s (shipped) value', mig.length > 5 && mig.every(m => m[1] === 'style,mode' && m[2] === keys4 && m[3]), mig.filter(m => !(m[1] === 'style,mode' && m[2] === keys4 && m[3])).concat(mig.length ? [] : ['none']));
  const named = Object.fromEntries(mig.map(m => [m[0], m[4]]));
  ok('[migrate] ...the default audience\'s values as the phone showed them: the start Tiles, the divider None, the top band Fade', named['D.card.secCfg.start'] === 'tiles' && named['D.card.secCfg.divider'] === 'none' && named['D.card.cardCfg.topBand'] === 'fade', named);
  const old = await R('var keep=JSON.stringify(D.card.cardCfg.topBand);D.card.cardCfg.topBand={"theme:premium|audience:family":"glass","theme:premium|audience:explorer":"fade","theme:premium|audience:expert":"none","theme:playful|audience:family":"none","theme:playful|audience:explorer":"glass","theme:playful|audience:expert":"fade"};' +
    'scopeExpandAll();var r=JSON.stringify(D.card.cardCfg.topBand);D.card.cardCfg.topBand=JSON.parse(keep);r');
  ok('[migrate] a table still keyed by audience (an older config) is re-keyed on load: each Style · Mode cell takes Explorer\'s value of its style (Premium Fade, Playful Glass)',
    old === JSON.stringify({ 'theme:premium|mode:light': 'fade', 'theme:premium|mode:dark': 'fade', 'theme:playful|mode:light': 'glass', 'theme:playful|mode:dark': 'glass' }), old);

  // ---------- [empty] ----------
  await R(reset); await W(300);
  await bar(p, 'theme', 'playful'); await bar(p, 'mode', 'dark'); await open('app', 'D.app.theme.accent');
  await del('#ed [data-set="@D.app.theme.accent"][aria-pressed="true"]');
  const em = JSON.parse(await R('var c=ed.querySelector(\'[data-set="@D.app.theme.accent"]\'),r=c&&c.closest(".row"),w=r&&r.querySelector(".rwarn");' +
    'JSON.stringify([getPath("D.app.theme.accent")["theme:playful|mode:dark"],ph.className.match(/ts-accent-\\w+/)[0],getComputedStyle(ph).getPropertyValue("--ts-accent").trim(),w?w.title:"",ed.querySelectorAll(\'[data-set="@D.app.theme.accent"][aria-pressed="true"]\').length])'));
  ok('[empty] a cleared design cell (Delete on Accent, Playful · Dark) shows the Playful style\'s own Cobalt on the phone (ts-accent-cobalt, --ts-accent #FFC83D)', em[0] === '' && em[1] === 'ts-accent-cobalt' && isHex(em[2], '#FFC83D'), em);
  ok('[empty] ...its row\'s ⚠ says "Empty for Playful · Dark: uses the Playful style\'s value.", nothing pressed', em[3] === 'Empty for Playful \u00B7 Dark: uses the Playful style\'s value.' && em[4] === 0, em.slice(3));
  await R('undo();""'); await W(200);
  const comp = await R('var pa="D.app.components.chip.selected",t=getPath(pa),k=scopeKey(pa,{style:"playful",mode:"dark"}),keep=t[k];t[k]="";var v=[pv(pa,{style:"playful",mode:"dark"}),scopeOwn(pa,{style:"playful",mode:"dark"}),pv(pa,{style:"premium",mode:"dark"})];t[k]=keep;JSON.stringify(v)');
  ok('[empty] an empty component option shows the style\'s own value (the chip\'s Selected on Playful: its Playful default)', JSON.parse(comp)[0] !== '' && JSON.parse(comp)[0] === JSON.parse(comp)[1], comp);
  const wd = await R('scopeDeclare("D.t11o.word","words");D.t11o={word:{}};var c={lang:"en",audience:"fun"};JSON.stringify([pv("D.t11o.word",c),scopeIsDesign("D.t11o.word"),scopeEmptyTip("D.t11o.word",c)])');
  ok('[empty] an empty word (a field of the kind words) is "" (nothing shows) and its ⚠ says the visitor sees nothing', JSON.parse(wd)[0] === '' && JSON.parse(wd)[1] === false && /the visitor sees nothing here/.test(JSON.parse(wd)[2]), wd);
  await R('SCOPE_FIELDS.pop();SCOPE_DIMS_OF={};SCOPE_FIELD_OF={};delete D.t11o;""');

  // ---------- [names] ----------
  const SRC = path.join(__dirname, '..', 'src'), files = []; (function walk(d) { fs.readdirSync(d).forEach(f => { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) walk(q); else if (/\.(js|css)$/.test(f)) files.push(q) }) })(SRC);
  // core/effects.js's one picks:{ is D.effects.picks, the wall's default look per effect kind (merge P4.0, Unity's EffectDefaults), not a
  // style option's picks; the style options are checked in the page below (no "picks" in themeOptions("style"))
  const pats = [/ornaments/, /data-orn/, /dataset\.orn/, /audiences\.\w+\.(roundness|density)\b/, /\b(look|o|lp|env\.looks\[[^\]]+\])\.picks\b/, /\bpicks:\{/, /lp\[k\]/, /\bA\[k\]\|\|W\[k\]/, /"aud-"\+/],
    hits = [];
  files.forEach(f => { const s = fs.readFileSync(f, 'utf8'); pats.forEach(r => { if (r.test(s) && !(r.source === '\\bpicks:\\{' && path.relative(SRC, f) === path.join('core', 'effects.js') && (s.match(/\bpicks:\{/g) || []).length === 1 && /picks:\{"point":/.test(s))) hits.push(path.relative(SRC, f) + ' ' + r) }) });
  ok('[names] no audience roundness, density or ornaments, no style option\'s picks or reader of one over a cell, no aud- class left in src/', hits.length === 0, hits);
  const live = await R('JSON.stringify([Object.keys(D.app.audiences).filter(function(a){var A=D.app.audiences[a];return"roundness"in A||"density"in A||"ornaments"in A}),themeOptions("style").filter(function(o){return"picks"in o}).map(function(o){return o.option}),' +
    'SCOPE_FIELDS.filter(function(f){var d=scopeDims(f[0].replace(/\\*/,"0"))||[];return d.indexOf("audience")>=0&&(d.indexOf("style")>=0||d.indexOf("mode")>=0)}).map(function(f){return f[0]})])');
  ok('[names] in the page: no audience holds a design value, no style option holds picks, no field varies by the audience with the style or the mode', live === '[[],[],[]]', live);

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
