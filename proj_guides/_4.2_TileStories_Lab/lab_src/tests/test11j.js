// test11j (Playwright + the installed Edge, Node and Python): node tests/test11j.js -> PASS/FAIL per check. Merge round P3.4b3: the Halo
// focus ring, the mascot's reactions in one home, the theme's ratchet at zero, publish.py running the build's checks.
// [halo] a real Tab onto a phone chip after a real click on App › 1.2 › Focus ring = Halo, in Premium and Playful, light and dark: the ring
//   is the full accent (2 px, the accent at alpha 1, --ts-tint-focus 100) and measures 3:1 or more on every ground the phone's controls sit
//   on (the theme's grounds) and as seen on the render (the ring's pixel against the gap's); the halo is one element laid on the ring's outer
//   edge (the chip's box grown by the outline's offset + width), its pixels outside the ring tinted and the gap's pixels untouched (the
//   render with and without the focus); Accent stays the default and draws no halo;
// [reactions] every rule that plays a reaction (a .r-* class) and every keyframe it names live in mascot/reactions.css's DATA region, once;
//   no other file has a reaction rule or keyframe; every reaction azReact and the game's catch use is there; the 3D Azu's live canvas and
//   the still a host shows where the 3D does not draw play the same name, length, curve and count for each, and those are the round's
//   start's (c6fadbc, git: azu2d.css and present.css's flinch and shake);
// [zero] tools/theme_ratchet.py: the four literal kinds are 0 in every file (exit 0) and the json holds only the regions; on a temp copy, a
//   literal added outside a region fails it, named;
// [publish] on a temp copy of the Lab: tools/publish.py --stage refuses (nothing staged, the failed check named) when the theme ratchet
//   fails, and stages when every check passes.
// MUTATE=1: the Halo option's ring back at the cue's tint, a copy of a reaction in walk.css (and the live canvas's giggle at another
// length), a literal added to the copy the zero count runs on (and the ratchet of the round's start, which honours a json's allowance), the theme
// ratchet taken out of the copy's build.py CHECKS: [halo], [reactions], [zero] and [publish] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path'), os = require('os'), { execFileSync, spawnSync } = require('child_process');
const url = labUrl('#probe'), LABD = path.join(__dirname, '..'), SRC = path.join(LABD, 'src'), M = !!process.env.MUTATE, PY = process.env.PYTHON || 'python';
const START = 'c6fadbc', REPO_LAB = 'proj_guides/_4.2_TileStories_Lab/lab_src/';
const git = f => execFileSync('git', ['show', START + ':' + REPO_LAB + f], { cwd: LABD, encoding: 'utf8', maxBuffer: 1 << 26 });
const REGIONS = /\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\//g, DATA = /\/\*\s*DATA \{([\s\S]*?)\}\s*DATA\s*\*\//g, COMMENT = /\/\*[\s\S]*?\*\//g;
const walk = (d, out = []) => { fs.readdirSync(d, { withFileTypes: true }).forEach(e => { const p = path.join(d, e.name); if (e.isDirectory()) walk(p, out); else if (/\.css$/.test(e.name)) out.push(p) }); return out };
const rel = p => path.relative(SRC, p).replace(/\\/g, '/');
const copyDir = (a, b) => fs.cpSync(a, b, { recursive: true, filter: s => !/node_modules|__pycache__/.test(s) });
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
const T0 = Date.now();
if (M) console.log('MUTATION: the Halo ring at the cue\'s tint, a reaction copied into walk.css (the live canvas\'s giggle at 1s), a literal in the zero count\'s copy (the ratchet of ' + START + '), the ratchet out of the copy\'s CHECKS');

(async () => {
  // ---------- [reactions], the static half ----------
  const css = {}; walk(SRC).forEach(p => { css[rel(p)] = fs.readFileSync(p, 'utf8') });
  if (M) css['mascot/walk.css'] += '\n.mascot.live.r-giggle .azgl{animation:azgig .8s ease-in-out}\n@keyframes azgig{50%{transform:rotate(9deg)}}   /* tween: a copy */\n';
  const HOME = 'mascot/reactions.css', homeData = [...css[HOME].matchAll(DATA)].map(m => m[1]).join('\n');
  const rulesOf = s => [...s.replace(COMMENT, '').matchAll(/([^{}@]+)\{([^{}]*)\}/g)].map(m => ({ sel: m[1].trim(), body: m[2] }));
  const reactionRules = s => rulesOf(s).filter(r => /\.r-[a-z]+/.test(r.sel));
  const kfNames = s => [...s.matchAll(/@keyframes\s+([\w-]+)/g)].map(m => m[1]);
  const homeRules = reactionRules(homeData), homeKf = kfNames(homeData);
  const named = new Set(homeRules.flatMap(r => [...r.body.matchAll(/animation:\s*([\w-]+)/g)].map(m => m[1])));
  const outside = [];
  Object.entries(css).forEach(([f, s]) => { const t = (f === HOME ? s.replace(DATA, '') : s).replace(REGIONS, '');
    reactionRules(t).forEach(r => outside.push(f + ': ' + r.sel.slice(-60)));
    kfNames(t).filter(k => named.has(k)).forEach(k => outside.push(f + ': @keyframes ' + k)) });
  const dupKf = homeKf.filter((k, i) => homeKf.indexOf(k) !== i), missingKf = [...named].filter(k => homeKf.indexOf(k) < 0);
  ok('[reactions] one home: every reaction rule (.r-*) and every keyframe it names sit in mascot/reactions.css\'s DATA region, each keyframe once, and no other file has one',
    homeRules.length >= 9 && outside.length === 0 && dupKf.length === 0 && missingKf.length === 0, { rules: homeRules.length, keyframes: homeKf, outside, dupKf, missingKf });

  // ---------- [zero] ----------
  const run = (dir, ...a) => { const r = spawnSync(PY, [path.join(dir, 'tools', 'theme_ratchet.py'), ...a], { encoding: 'utf8' }); return { code: r.status, out: (r.stdout || '') + (r.stderr || '') } };
  const tmpZ = fs.mkdtempSync(path.join(os.tmpdir(), 'p34b3-zero-'));
  fs.mkdirSync(path.join(tmpZ, 'tools')); copyDir(SRC, path.join(tmpZ, 'src'));
  ['theme_ratchet.py', 'theme_ratchet.json'].forEach(f => fs.copyFileSync(path.join(LABD, 'tools', f), path.join(tmpZ, 'tools', f)));
  if (M) fs.appendFileSync(path.join(tmpZ, 'src', 'phone', 'sheet.css'), '\n.mutant{transition:opacity .3s}\n');
  const z0 = run(tmpZ), totals = /(\d+) colour literals, (\d+) phone sizes under 13 px, (\d+) duration literals, (\d+) easing curves/.exec(z0.out);
  const rj = JSON.parse(fs.readFileSync(path.join(LABD, 'tools', 'theme_ratchet.json'), 'utf8'));
  const onlyRegions = Object.values(rj).every(c => Object.keys(c).join() === 'regions' && c.regions > 0);
  ok('[zero] the theme ratchet: 0 colour literals, 0 phone sizes under 13 px, 0 durations, 0 curves in every file (it passes), and its json holds only the regions',
    z0.code === 0 && totals && totals.slice(1).every(n => n === '0') && onlyRegions, { code: z0.code, out: z0.out.split('\n')[0].slice(0, 300), onlyRegions });
  // a literal added outside a region, in a temp copy: the ratchet (the build's check) fails and names it
  const tmpL = fs.mkdtempSync(path.join(os.tmpdir(), 'p34b3-lit-'));
  fs.mkdirSync(path.join(tmpL, 'tools')); copyDir(SRC, path.join(tmpL, 'src'));
  fs.writeFileSync(path.join(tmpL, 'tools', 'theme_ratchet.py'), M ? git('tools/theme_ratchet.py') : fs.readFileSync(path.join(LABD, 'tools', 'theme_ratchet.py'), 'utf8'));
  // its json even names an allowance for it (the old shape): the json never re-allows a literal
  fs.writeFileSync(path.join(tmpL, 'tools', 'theme_ratchet.json'), JSON.stringify(Object.assign({}, rj, { 'mascot/play.css': { regions: 1, colours: 1 } })));
  fs.appendFileSync(path.join(tmpL, 'src', 'mascot', 'play.css'), '\n.az-new{color:#123456}\n');
  const z1 = run(tmpL);
  ok('[zero] a literal added outside a region (a colour in mascot/play.css, a temp copy) fails the ratchet, named, even with a json that names an allowance for it', z1.code === 1 && /literal: mascot\/play\.css colours 1/.test(z1.out), { code: z1.code, out: z1.out.slice(0, 400) });

  // ---------- [publish] a temp copy of the Lab ----------
  const pub = (mutate, literal) => {
    const root = fs.mkdtempSync(path.join(os.tmpdir(), 'p34b3-pub-')), lab = path.join(root, 'lab_src');
    try { // the temp copy is removed whatever happens (round L-dup: none left in %TEMP%)
    // the Lab's layout: voicebench/ with pack.py (publish.py packs the voice sets with it, merge P3.5b5) and an empty out/, music/
    fs.mkdirSync(path.join(root, 'voicebench', 'out'), { recursive: true }); fs.mkdirSync(path.join(root, 'music'));
    fs.copyFileSync(path.join(LABD, '..', 'voicebench', 'pack.py'), path.join(root, 'voicebench', 'pack.py'));
    fs.mkdirSync(path.join(lab, 'assets'), { recursive: true }); copyDir(SRC, path.join(lab, 'src')); copyDir(path.join(LABD, 'tools'), path.join(lab, 'tools'));
    ['build.py', 'check_structure.js', 'structure_baseline.json', 'tilestories-lab.html'].forEach(f => fs.copyFileSync(path.join(LABD, f), path.join(lab, f)));
    fs.copyFileSync(path.join(LABD, 'assets', fs.readdirSync(path.join(LABD, 'assets')).filter(f => /\.(jpg|png)$/.test(f))[0]), path.join(lab, 'assets', 'one.jpg'));
    // P9.4 (c077f5f, call 117): publish.py stages each hero/ file a media record names (tools/media_check.js --files) from the Lab's
    // ../hero (git tracked, the asset maker's): the copy holds those files, as a clean checkout does
    JSON.parse(spawnSync('node', [path.join(LABD, 'tools', 'media_check.js'), '--files'], { cwd: LABD, encoding: 'utf8' }).stdout).forEach(pub => {
      const rel = pub.split('/').slice(1), to = path.join(root, 'hero', ...rel); fs.mkdirSync(path.dirname(to), { recursive: true });
      fs.copyFileSync(path.join(LABD, '..', 'hero', ...rel), to) });
    if (mutate) { const b = path.join(lab, 'build.py'); fs.writeFileSync(b, fs.readFileSync(b, 'utf8').replace(/,\n\s*\('the theme ratchet', \[[^\]]*\]\)/, '')) }
    if (literal) fs.appendFileSync(path.join(lab, 'src', 'phone', 'sheet.css'), '\n.mutant{color:#123456}\n');
    const stage = path.join(root, 'stage');
    const r = spawnSync(PY, [path.join(lab, 'tools', 'publish.py'), '--stage', stage], { encoding: 'utf8', env: Object.assign({}, process.env, { ACORN: path.join(LABD, 'node_modules', 'acorn') }) });
    return { code: r.status, out: ((r.stdout || '') + (r.stderr || '')).slice(-500), staged: fs.existsSync(path.join(stage, 'tilestories-lab.html')) }
    } finally { fs.rmSync(root, { recursive: true, force: true }) } };
  const pClean = pub(false, false), pBad = pub(M, true);
  ok('[publish] publish.py --stage on a clean copy runs the three checks and stages the page', pClean.code === 0 && pClean.staged, pClean);
  ok('[publish] with a literal outside a region (the theme ratchet failing) it refuses: exit 1, nothing staged, the failed check named', pBad.code === 1 && !pBad.staged && /refused.*the theme ratchet/.test(pBad.out), pBad);

  // ---------- the phone (the browser) ----------
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 }, deviceScaleFactor: 3 });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), J = s => R(s).then(JSON.parse);
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(250) };
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.asked=true;P.profile.lang="en";' +
    'pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"full",reset:true});renderAll(false);""';
  // a style or a mode to edit in: the Editor edits only on the visitor's defaults (P3.5b2a: off them it is view only), so the pick is
  // made the default first (App › 1.1 › The visitor's defaults), then the scope bar's real click; text and motion are the bar's alone
  const pf = async (k, v) => { if (k === 'style' || k === 'mode') await R(`D.app.theme.${k}="${v}";P.profile=profileDefaults();P.profile.asked=true;P.profile.lang="en";emit("profileChanged","test");renderAll(true);""`); await bar(p, k, v) };

  // [halo]
  const def = await J('JSON.stringify({focus:pv("D.app.theme.focus")})');
  // a real Tab from above the See it as chips onto the first one; the chip's box, the outline, the halo element
  const focusChip = async () => {
    await R('ui.stop="full";renderAll(true);var c=scr.querySelector(".ts-chip");if(c)c.scrollIntoView({block:"center"});""'); await W(300);
    const box = await p.evaluate(() => { const r = ph.getBoundingClientRect(); const e = [...scr.querySelectorAll('button.ts-chip')].filter(x => { const q = x.getBoundingClientRect(); return q.width && q.top > r.top + 60 && q.bottom < r.bottom - 120 })[0];
      if (!e) return null; const q = e.getBoundingClientRect(); return { x: q.left + q.width / 2, y: q.top - 14 } });
    if (!box) return null;
    await p.mouse.click(box.x, box.y); await W(150);
    for (let i = 0; i < 6; i++) { await p.keyboard.press('Tab'); await W(120); if (await p.evaluate(() => { const a = document.activeElement; return !!(a && ph.contains(a) && a.tagName === 'BUTTON' && a.matches(':focus-visible')) })) break }
    await W(250);
    return J('var a=document.activeElement,s=getComputedStyle(a),q=a.getBoundingClientRect(),h=ph.querySelector(".ts-focushalo"),hr=h&&h.getBoundingClientRect(),k=ph.getBoundingClientRect().width/ph.offsetWidth;' +
      'JSON.stringify({tag:a.tagName,fv:a.matches(":focus-visible"),col:s.outlineColor,w:s.outlineWidth,off:s.outlineOffset,accent:themeVar("--ts-accent"),tint:themeVar("--ts-tint-focus"),haloTint:themeVar("--ts-tint-focus-halo"),k:k,' +
      'q:{l:q.left,t:q.top,r:q.right,b:q.bottom},h:hr?{l:hr.left,t:hr.top,r:hr.right,b:hr.bottom}:null,hs:h?getComputedStyle(h).boxShadow:""})') };
  // the render's pixels at points (client px) round the chip: [r,g,b] each
  const pixels = async pts => { const buf = await p.screenshot({ type: 'png' }); const dpr = 3;
    return p.evaluate(async ([b64, pts, dpr]) => { const im = new Image(); im.src = 'data:image/png;base64,' + b64; await im.decode(); const c = document.createElement('canvas'); c.width = im.width; c.height = im.height; const x = c.getContext('2d'); x.drawImage(im, 0, 0);
      return pts.map(pt => [...x.getImageData(Math.round(pt.x * dpr), Math.round(pt.y * dpr), 1, 1).data].slice(0, 3)) }, [buf.toString('base64'), pts, dpr]) };
  const lum = c => { const f = v => { v /= 255; return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4) }; return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2]) };
  const contrast = (a, c) => { const x = lum(a), y = lum(c); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05) };
  const rgb = v => { const m = /color\(srgb ([\d.e-]+) ([\d.e-]+) ([\d.e-]+)(?: \/ ([\d.]+))?\)/.exec(v); if (m) return [m[1] * 255, m[2] * 255, m[3] * 255, m[4] === undefined ? 1 : +m[4]];
    const n = /rgba?\(([\d.]+),\s*([\d.]+),\s*([\d.]+)(?:,\s*([\d.]+))?\)/.exec(v); if (n) return [+n[1], +n[2], +n[3], n[4] === undefined ? 1 : +n[4]];
    const h = /^#([0-9a-f]{6})$/i.exec((v || '').trim()); if (h) { const k = parseInt(h[1], 16); return [k >> 16 & 255, k >> 8 & 255, k & 255, 1] } return null };
  const near = (a, c, alpha) => a && c && [0, 1, 2].every(i => Math.abs(a[i] - c[i]) <= 1.01) && Math.abs(a[3] - alpha) < 0.02;
  const dist = (a, c) => Math.max(...[0, 1, 2].map(i => Math.abs(a[i] - c[i])));
  await R(reset);
  await R('ui.tab="app";ui.level=1;ui.op={"ap:depth":true};renderEditor();""'); await W(250);
  await tap('#ed [data-set="@D.app.theme.focus"][data-v="halo"]');
  if (M) await R('D.theme.knobs.filter(function(o){return o.knob==="focus"&&o.option==="halo"})[0].shared.tints.push({name:"--ts-tint-focus",value:"--ts-tint-cue"});applyTokens();themeSwap();""');
  const haloBad = [], seen = {};
  for (const [look, mode] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await R(reset); await pf('style', look); await pf('mode', mode);
    /* each style and mode is its own cell (call 33): Halo is picked with the bar on each of the four, by a real click */
    await R('ui.tab="app";ui.level=1;ui.op={"ap:depth":true};renderEditor();""'); await W(250); await tap('#ed [data-set="@D.app.theme.focus"][data-v="halo"]');
    const f = await focusChip(); const key = look + ' ' + mode;
    if (!f || !f.fv) { haloBad.push(key + ': no focus-visible chip'); continue }
    const g = (parseFloat(f.off) + parseFloat(f.w)) * f.k, o = parseFloat(f.off) * f.k, w = parseFloat(f.w) * f.k, cx = (f.q.l + f.q.r) / 2;
    // above the chip's straight top edge, at its middle (Playful's frame draws its hard shadow under the chip): the gap (o/2 out), the
    // ring (o + w/2 out), the halo (g + 2 out)
    const pts = [{ x: cx, y: f.q.t - o / 2 }, { x: cx, y: f.q.t - o - w / 2 }, { x: cx, y: f.q.t - g - 2 * f.k }];
    const on = await pixels(pts);
    await R('document.activeElement.blur();""'); await W(200);
    const off = await pixels(pts);
    const ringSeen = contrast(on[1], on[0]);
    seen[key] = { ring: on[1], gap: on[0], ringVsGap: +ringSeen.toFixed(2), gapMoved: dist(on[0], off[0]), haloMoved: dist(on[2], off[2]) };
    if (!(f.w === '2px' && near(rgb(f.col), rgb(f.accent), 1) && +f.tint === 100)) haloBad.push(key + ': the ring is not the full accent ' + JSON.stringify([f.col, f.accent, f.tint, f.w]));
    if (!(ringSeen >= 3)) haloBad.push(key + ': the ring as seen ' + ringSeen.toFixed(2) + ':1');
    if (!f.h || [f.h.l - (f.q.l - g), f.h.t - (f.q.t - g), f.h.r - (f.q.r + g), f.h.b - (f.q.b + g)].some(d => Math.abs(d) > 1)) haloBad.push(key + ': the halo element is not on the ring\'s outer edge ' + JSON.stringify({ q: f.q, h: f.h, g }));
    if (!(seen[key].gapMoved <= 6)) haloBad.push(key + ': the gap inside the ring changed with the focus (the halo inside the ring) ' + seen[key].gapMoved);
    if (!(seen[key].haloMoved >= 12)) haloBad.push(key + ': no halo outside the ring ' + seen[key].haloMoved);
  }
  // the ring's colour against every ground the phone's controls sit on (the theme's grounds), the four looks
  const ct = await J('var G4=[["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]],GR=["--ts-bg","--ts-surface","--ts-surface-2","--ts-sheet-open","--ts-panel","--ts-tonal","--ts-bar"],out={};' +
    'G4.forEach(function(lm){var look=themeOption("style",lm[0]),pk=Object.assign({style:lm[0],focus:"halo"},look.picks||{}),t=themeResolve(lm[1],pk),a=themeRgba(t["--ts-accent"]),tf=+t["--ts-tint-focus"]||(t["--ts-tint-focus"]==="--ts-tint-cue"?+t["--ts-tint-cue"]:100),r={};' +
    'GR.forEach(function(g){var c=themeRgba(t[g]);if(!c)return;var base=c[3]<1?themeOver(c,themeRgba(t["--ts-bg"])):c;r[g]=+themeContrast([a[0],a[1],a[2],tf/100],base).toFixed(2)});out[lm.join(" ")]=r});JSON.stringify(out)');
  const under = []; Object.entries(ct).forEach(([k, r]) => Object.entries(r).forEach(([g, v]) => { if (v < 3) under.push(k + ' ' + g + ' ' + v) }));
  ok('[halo] Focus ring = Halo (real click), a real Tab onto a phone chip, the four looks: the ring is the full accent (2 px, alpha 1, --ts-tint-focus 100) and holds 3:1 as seen (the ring\'s pixel against the gap\'s)', haloBad.filter(x => /ring/.test(x) && !/halo element/.test(x)).length === 0, { bad: haloBad, seen });
  ok('[halo] ...and 3:1 or more on every ground the phone\'s controls sit on (the theme\'s grounds, the Halo option resolved)', under.length === 0, { under, ratios: ct });
  ok('[halo] the halo is outside the ring: one element on the ring\'s outer edge, the render outside the ring tinted and the gap inside it untouched', haloBad.filter(x => /halo|gap/.test(x)).length === 0, { bad: haloBad, seen });
  await R(reset); await pf('style', 'premium'); await pf('mode', 'light');
  await R('ui.tab="app";ui.level=1;ui.op={"ap:depth":true};renderEditor();""'); await W(250);
  await tap('#ed [data-set="@D.app.theme.focus"][data-v="accent"]');
  const fa = await focusChip();
  ok('[halo] Accent stays the default and as it was: the ring the full accent, no halo element, the halo\'s tint 0', def.focus === 'accent' && fa && fa.fv && near(rgb(fa.col), rgb(fa.accent), 1) && !fa.h && +fa.haloTint === 0, { def, fa });

  // [reactions] the still and the 3D Azu's live canvas: the same name, length, curve and count, the round's start's
  const old = git('src/mascot/azu2d.css') + git('src/guidance/present.css');
  const was = {}; for (const m of old.matchAll(/\.r-([a-z]+)(?:>\*| svg)\{animation:([\w-]+) ([\d.]+m?s) (cubic-bezier\([^)]*\)|[\w-]+)(?: (\d+))?/g)) was['r-' + m[1]] = { name: m[2], dur: m[3], curve: m[4], count: m[5] || '1' };
  const used = await J('JSON.stringify(azReact.toString().match(/r-[a-z]+/g)||[])');
  if (M) await R('var __s=document.createElement("style");__s.textContent=".mascot.live.r-giggle .azgl{animation-duration:1s!important}";document.head.appendChild(__s);""');
  const now = await J('var st=document.createElement("div");st.className="__t";ph.appendChild(st);st.innerHTML=\'<div class="mascot">\'+mascotStill()+\'</div><div class="mascot live"><canvas class="azgl az3d"></canvas></div>\';' +
    'var ms=st.querySelectorAll(".mascot"),out={},probe=document.createElement("i");st.appendChild(probe);' +
    JSON.stringify(Object.keys(was)) + '.forEach(function(c){out[c]=[].map.call(ms,function(m,i){m.classList.add(c);var d=m.querySelector(i?".azgl":".azstill"),s=getComputedStyle(d),r=[s.animationName,s.animationDuration,s.animationTimingFunction,s.animationIterationCount].join(" | ");m.classList.remove(c);return r})});' +
    'out.__curve={};' + JSON.stringify(Object.values(was).map(w => w.curve)) + '.forEach(function(c){probe.style.animationTimingFunction=c;out.__curve[c]=getComputedStyle(probe).animationTimingFunction});st.remove();JSON.stringify(out)');
  const rxBad = [];
  Object.entries(was).forEach(([c, w]) => { const want = [w.name, (parseFloat(w.dur) * (/ms$/.test(w.dur) ? .001 : 1)) + 's', now.__curve[w.curve], w.count].join(' | ');
    (now[c] || []).forEach((v, i) => { if (v !== want) rxBad.push(c + ' ' + ['the still', '3D'][i] + ': ' + v + ' (was ' + want + ')') }) });
  /* the wink and the blush are the face's, not a move: on the 3D model the mouth's smile answers them (mascot/play.js azReact's mood), no rule */
  const usedMissing = [...new Set([...used, 'r-flinch', 'r-shake'])].filter(c => !/^r-(wink|blush)$/.test(c) && !homeRules.some(r => r.sel.indexOf('.' + c) >= 0));
  ok('[reactions] the 3D Azu\'s live canvas and the still play the same name, length, curve and count for each reaction, the round\'s start\'s (git ' + START + ')', Object.keys(was).length >= 9 && rxBad.length === 0, { bad: rxBad, reactions: Object.keys(was) });
  ok('[reactions] every reaction azReact plays that moves Azu (and the game\'s flinch and shake) has its rule in the home; the wink and the blush, the face\'s, have none', used.length >= 9 && usedMissing.length === 0, { used, usedMissing });

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log('time ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? fails + ' FAILED' : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
