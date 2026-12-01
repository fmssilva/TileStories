// test10g (Node, no browser): node tests/test10g.js -> PASS/FAIL per check. Merge round P1b.1: the token table (core/theme.js's
// D.theme) against Unity's theme, read from the Unity project (Theme.default.uss and the asset's knobs: block).
// [unity] every token not flagged proposed equals the .uss, light and dark (the 163 of each mode rule), the four font tokens name
//   the asset's faces, the theme's own Default Mode is the asset's; [count] no Unity token missing, none extra without the flag;
// [accents] the four accent options equal the asset's knobs (x 255, rounded as ThemeUssGenerator does);
// [proposed] every proposed token is absent from the .uss and every proposed knob option from the asset, so this test says when
//   Unity adds one (the flag then comes off);
// [contrast] composed in linear light (ThemeContrastTests' LinearOver): Premium and Playful x light and dark x every accent option:
//   body text (ink, ink-2) 7:1 on every ground, other text 4.5:1, the accent's own words on it 4.5:1, the hero's words over its
//   scrim over pure white 7:1, the app glass's words over its glass over white and black 4.5:1;
// [resolve] each knob is the cell of the phone's style and mode, nothing over it (call 33 h): Premium's cells set to Garden and Sharp
//   show them; Playful's cells hold its own Cobalt, Round, Solid (its dark accent, radii, glass, face and text sizes); a Playful cell
//   written Garden shows Garden on Playful.
// [call10] the developer's approved deviations (merge plan §5 call 10: the dark mode is W's App dark): each keeps its Unity name, takes
//   W's value (Premium: the warm layered near-black; Playful: the azulejo navy) and is flagged with the call; every other token stays Unity's.
// [card] (merge P3.1, call 9) the card-level metrics the Lab reads (D.theme.card) equal Unity's CardTokens.uss: the pill and chip radii,
//   the icon line, the small icon button; --ts-touch-target (moved up into the theme, call 15 B1) equals CardTokens' 48.
// [call15] the theme gate's items (merge plan §5 calls 15 and 17): no --ts-space-7 / --ts-radius-pill (B1, B6); the icon line a length,
//   Playful 3px (B8); the tonal dark one step up (B16); the highlight dark at 10 % with the words read on it at 7:1 on the sheet, a card and
//   Playful's navy (B26); Aurora's lights at 20 % and 9 % with the second ink 7:1 where they peak (B27 / B28); Glass Solid sets the blur to 0
//   and no colour, so Playful's own glass shows under it (C10); --ts-picture-dim 0 / 8 % (F27); every flag string names call 10 or 15.
// MUTATE=1: heritage's dark accent back to the Lab's old blue, a Unity token flagged proposed, a token dropped, ink-2 light greyed:
//   [unity], [count], [accents], [proposed] and [contrast] turn red; Premium's dark sheet back to Unity's cool #0F1012: [call10] turns red;
//   Glass Solid's own tint back, the tonal dark back to #302D28, the chip radius 999px: [call15], [card] and [resolve] turn red; the switch 51 px
//   and the grabber back to Unity's 40: [D2-D9] and [card] (decision 1) turn red.
// [D2-D9] (merge P3.2) call 15 D2-D9 built: the component sizes, the Lab-only layer scale, the four sizes awaiting approval; [card] every
//   card-level metric the registry reads equals CardTokens.uss but the call-9 winners (E1-E6); [resolve] Playful's component picks.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..'), FW = path.join(LAB, '..', '..', '..', 'TileStories', 'Assets', 'Framework');
const USS = fs.readFileSync(path.join(FW, 'Services', 'Runtime', 'Ui', 'Theme', 'Generated', 'Theme.default.uss'), 'utf8');
const CARD_USS = fs.readFileSync(path.join(FW, 'Card', 'Runtime', 'Sheet', 'Screen', 'CardTokens.uss'), 'utf8');
const ASSET = fs.readFileSync(path.join(FW, 'Services', 'Runtime', 'Resources', 'TileStories', 'Themes', 'Theme.default.asset'), 'utf8');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const T0 = Date.now();

// ---------- the Lab's table: core/theme.js run as the page runs it (its D, P and on stand in) ----------
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, ui: {}, FIELDS: {}, on() {}, emit() {}, pipe(n, v) { return v }, window: {}, console };   /* FIELDS: core/catalogues.js's element kinds (scope.js declares their words; none here) */
vm.createContext(cx); ['core/util.js', 'core/scope.js', 'core/theme.js', 'core/profile.js', 'services/language.js', 'services/motion.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
cx.scopeExpandAll();   /* as core/boot.js does: the declared fields in their cells */
const D = cx.D;
if (process.env.MUTATE) {
  const set = (list, name, f) => { const t = list.find(x => x.name === name); f(t, list) };
  set(D.theme.knobs.find(o => o.knob === 'accent' && o.option === 'heritage').modes[1].tokens.colours, '--ts-accent', t => t.value = '#8FB0EC');
  set(D.theme.modes[0].tokens.colours, '--ts-ink-2', t => t.value = '#999999');
  set(D.theme.modes[0].tokens.colours, '--ts-line', t => t.proposed = true);
  set(D.theme.modes[1].tokens.colours, '--ts-metal-hi', (t, l) => l.splice(l.indexOf(t), 1));
  set(D.theme.modes[1].tokens.colours, '--ts-sheet-open', t => t.value = '#0F1012');
  set(D.theme.modes[1].tokens.colours, '--ts-tonal', t => t.value = '#302D28');
  set(D.theme.card.lengths, '--ts-chip-radius', t => t.value = '999px');
  set(D.theme.shared.lengths, '--ts-switch-width', t => t.value = '51px'); set(D.theme.card.lengths, '--ts-grabber-width', t => t.value = '40px');
  const solid = D.theme.knobs.find(o => o.knob === 'glass' && o.option === 'solid');
  solid.modes[0].tokens.colours = [{ name: '--ts-app-glass', value: '#FBFAF7@0.84' }]; solid.modes[1].tokens.colours = [{ name: '--ts-app-glass', value: '#1A1B1E@0.98' }];
  console.log('MUTATION: heritage dark = the old blue, ink-2 light grey, --ts-line flagged proposed, --ts-metal-hi dropped from dark');
}

// ---------- Unity's side ----------
// the .uss: one rule per mode, the mode-free font rule
const rule = sel => { const m = USS.match(new RegExp(sel.replace(/\./g, '\\.') + '\\s*\\{([\\s\\S]*?)\\n\\}')); const o = {};
  m[1].replace(/\/\*[\s\S]*?\*\//g, '').replace(/(--ts-[a-z0-9-]+):\s*([^;]+);/g, (_, n, v) => { o[n] = v.trim() }); return o };
const UNITY = { light: rule('.ts-app.ts-theme-default.ts-mode-light'), dark: rule('.ts-app.ts-theme-default.ts-mode-dark') };
const FONTS = rule('.ts-app.ts-theme-default');
// the asset's knobs (YAML floats x 255, rounded) and its defaultMode / type keys
const knobsTxt = ASSET.slice(ASSET.indexOf('  knobs:'), ASSET.indexOf('  type:'));
const UKNOBS = knobsTxt.split(/\n  - knob: /).slice(1).map(b => {
  const o = { knob: b.split('\n')[0].trim(), option: (b.match(/option: (\w+)/) || [])[1], modes: {} };
  ['light', 'dark'].forEach(mk => { const part = b.slice(b.indexOf('- key: ' + mk)); const end = part.indexOf('lengths:'); o.modes[mk] = {};
    part.slice(0, end).replace(/name: (--ts-[a-z-]+)\s+value: \{r: ([0-9.]+), g: ([0-9.]+), b: ([0-9.]+), a: ([0-9.]+)\}/g, (_, n, r, g, bb, a) => {
      o.modes[mk][n] = 'rgb' + (+a < 1 ? 'a' : '') + '(' + [r, g, bb].map(x => Math.round(+x * 255)).join(', ') + (+a < 1 ? ', ' + a : '') + ')' }) });
  return o });
const yaml = k => (ASSET.match(new RegExp('^\\s+' + k + ': (\\S+)', 'm')) || [])[1];

// ---------- the Lab's values as Unity writes them ----------
const css = (v, kind) => kind === 'colours' ? cx.themeCss(v, kind) : kind === 'numbers' ? String(v) : String(v);
const labMode = mk => { const o = {}, lay = (set, flag) => cx.THEME_KINDS.forEach(k => (set && set[k] || []).forEach(t => { o[t.name] = { v: css(t.value, k), proposed: t.proposed === true || (o[t.name] && o[t.name].proposed) || false, dev: typeof t.proposed === 'string' } }));
  lay(D.theme.shared); lay(D.theme.modes.find(m => m.key === mk).tokens); return o };
const LABT = { light: labMode('light'), dark: labMode('dark') };
const norm = v => String(v).replace(/\s+/g, '').replace(/^rgba\((\d+),(\d+),(\d+),1\)$/, 'rgb($1,$2,$3)');

// ---------- [unity] [count] ----------
['light', 'dark'].forEach(mk => {
  const u = UNITY[mk], l = LABT[mk], uk = Object.keys(u);
  const off = uk.filter(n => l[n] && !l[n].proposed && !l[n].dev && norm(l[n].v) !== norm(u[n])).map(n => n + ' lab ' + l[n].v + ' unity ' + u[n]);
  ok(`[unity] ${mk}: every token equals Theme.default.uss (${uk.length} in its rule)`, uk.length === 163 && off.length === 0, off.slice(0, 6));
  const missing = uk.filter(n => !l[n]), flaggedUnity = uk.filter(n => l[n] && l[n].proposed), extra = Object.keys(l).filter(n => !u[n] && !l[n].proposed && !(LABT.light[n] && LABT.light[n].proposed));
  ok(`[count] ${mk}: no Unity token missing from the table`, missing.length === 0, missing);
  ok(`[count] ${mk}: no Unity token flagged proposed, no Lab token unflagged that Unity lacks`, flaggedUnity.length === 0 && extra.length === 0, { flaggedUnity, extra });
});
const fontFile = n => (FONTS[n] || '').replace(/.*\/([^/]+?)( UITK)?( Halo)?\.asset.*/, '$1');
const ty = D.theme.type;
ok('[unity] the four font tokens: body and display name the asset\'s faces (and its type keys)',
  fontFile('--ts-font-body') === cx.THEME_FONTS[ty.bodyFont].file && fontFile('--ts-font-display') === cx.THEME_FONTS[ty.displayFont].file &&
  fontFile('--ts-font-body-halo') === cx.THEME_FONTS[ty.bodyFont].file && fontFile('--ts-font-display-halo') === cx.THEME_FONTS[ty.displayFont].file &&
  ['displayFont', 'bodyFont', 'bodyMediumFont', 'bodyBoldFont'].every(k => yaml(k) === ty[k]) && +yaml('displayWeight') === ty.displayWeight,
  [fontFile('--ts-font-body'), fontFile('--ts-font-display'), ty]);
ok('[unity] the theme\'s own Default Mode is the asset\'s', yaml('defaultMode') === D.theme.defaultMode, [yaml('defaultMode'), D.theme.defaultMode]);

// ---------- [accents] ----------
const uAcc = UKNOBS.filter(o => o.knob === 'accent'), lAcc = D.theme.knobs.filter(o => o.knob === 'accent' && !o.proposed);
ok('[accents] the asset holds four accent options and the Lab the same four, unflagged, in its order', uAcc.length === 4 && JSON.stringify(uAcc.map(o => o.option)) === JSON.stringify(lAcc.map(o => o.option)), [uAcc.map(o => o.option), lAcc.map(o => o.option)]);
uAcc.forEach(u => {
  const l = lAcc.find(o => o.option === u.option), off = [];
  ['light', 'dark'].forEach(mk => Object.keys(u.modes[mk]).forEach(n => { const t = l && l.modes.find(m => m.key === mk).tokens.colours.find(x => x.name === n);
    if (!t || norm(cx.themeCss(t.value, 'colours')) !== norm(u.modes[mk][n])) off.push(mk + ' ' + n + ' lab ' + (t && t.value) + ' unity ' + u.modes[mk][n]) }));
  ok(`[accents] ${u.option}: accent, accent-text and on-accent equal the asset's, light and dark`, !!l && off.length === 0, off);
});
ok('[accents] the theme\'s own accent is heritage\'s (the modes and the list cannot drift)', ['light', 'dark'].every((mk, i) =>
  D.theme.modes[i].tokens.colours.find(t => t.name === '--ts-accent').value === D.theme.knobs.find(o => o.knob === 'accent' && o.option === 'heritage').modes[i].tokens.colours.find(t => t.name === '--ts-accent').value));

// ---------- [proposed] ----------
const proposedTokens = new Set();
const walk = set => cx.THEME_KINDS.forEach(k => (set && set[k] || []).forEach(t => { if (t.proposed === true) proposedTokens.add(t.name) }));
walk(D.theme.shared); D.theme.modes.forEach(m => walk(m.tokens)); D.theme.knobs.forEach(o => { walk(o.shared); o.modes.forEach(m => walk(m.tokens)) });
const inUss = [...proposedTokens].filter(n => USS.indexOf(n + ':') >= 0);
ok(`[proposed] every proposed token (${proposedTokens.size}) is absent from Theme.default.uss`, proposedTokens.size >= 29 && inUss.length === 0, inUss);
const pOpts = D.theme.knobs.filter(o => o.proposed), inAsset = pOpts.filter(o => UKNOBS.some(u => u.knob === o.knob && u.option === o.option));
ok(`[proposed] every proposed knob option (${pOpts.length}: ${[...new Set(pOpts.map(o => o.knob))].join(', ')}) is absent from the asset's knobs`, pOpts.length >= 11 && inAsset.length === 0, inAsset.map(o => o.knob + ':' + o.option));
ok('[proposed] every unflagged knob option is in the asset (no Lab-only option without the flag)', D.theme.knobs.filter(o => !o.proposed).every(o => UKNOBS.some(u => u.knob === o.knob && u.option === o.option)));
ok('[proposed] Playful\'s rounded face is a proposed font key, not in the asset', cx.THEME_FONTS.fredoka_semibold.proposed && ASSET.indexOf('fredoka') < 0);

// ---------- [call10] the developer's approved deviations: W's App dark ----------
const CALL10 = 'developer 2026-11-17, call 10';
const W_DARK = { premium: { '--ts-sheet-open': '#1C1A17', '--ts-surface': '#26231F', '--ts-surface-2': '#302D28', '--ts-hair': '#3C3A37' },
  playful: { '--ts-surface': '#263070', '--ts-surface-2': '#263070', '--ts-bar': '#263070', '--ts-sheet-open': '#182050', '--ts-panel': '#182050',
    '--ts-app-glass': '#182050@0.97', '--ts-app-glass-edge': '#060A22', '--ts-outline': '#060A22', '--ts-action-button': '#263070', '--ts-tag': '#263070', '--ts-wall-label': '#10173A@0.94' } };
const devSets = { premium: D.theme.modes.find(m => m.key === 'dark').tokens.colours, playful: cx.themeOption('style', 'playful').modes.find(m => m.key === 'dark').tokens.colours };
['premium', 'playful'].forEach(look => {
  const list = devSets[look], flagged = list.filter(t => t.proposed === 'developer 2026-11-17, call 10'), want = W_DARK[look];
  const off = Object.keys(want).filter(n => { const t = list.find(x => x.name === n); return !t || t.value !== want[n] || t.proposed !== CALL10 }).map(n => n + ' ' + JSON.stringify(list.find(x => x.name === n)));
  ok(`[call10] ${look} dark: W's values (${Object.keys(want).length}), each flagged with the call`, off.length === 0 && flagged.length === Object.keys(want).length, off);
});
const CALL15 = 'developer 2026-11-17, call 15';
const strayDev = []; const walkDev = (set, where) => cx.THEME_KINDS.forEach(k => (set && set[k] || []).forEach(t => { if (typeof t.proposed === 'string' && t.proposed !== CALL15 && !(where && W_DARK[where] && W_DARK[where][t.name])) strayDev.push(t.name) }));
walkDev(D.theme.shared); D.theme.modes.forEach(m => walkDev(m.tokens, m.key === 'dark' ? 'premium' : null)); D.theme.knobs.forEach(o => { walkDev(o.shared); o.modes.forEach(m => walkDev(m.tokens, o.option === 'playful' && m.key === 'dark' ? 'playful' : null)) });
ok('[call10] no other token carries a deviation (every other one is Unity\'s, proposed, or a call 15 value)', strayDev.length === 0, strayDev);

// ---------- [card] CardTokens.uss's card-level metrics ----------
const cardRule = (() => { const m = CARD_USS.match(/\.ts-card\.ts-theme-default\s*\{([\s\S]*?)\n\}/); const o = {}; m[1].replace(/\/\*[\s\S]*?\*\//g, '').replace(/(--ts-[a-z0-9-]+):\s*([^;]+);/g, (_, n, v) => { o[n] = v.trim() }); return o })();
// every card-level metric unflagged equals CardTokens.uss; the ones a call changed (decision 1: call 15 E1-E6) carry the call and W's value
const cardAll = cx.THEME_KINDS.reduce((a, k) => a.concat((D.theme.card[k] || []).map(t => Object.assign({ kind: k }, t))), []);
const cardOff = cardAll.filter(t => !t.proposed && cardRule[t.name] !== t.value).map(t => t.name + ' lab ' + t.value + ' unity ' + cardRule[t.name]);
ok(`[card] the card-level metrics (${cardAll.length}) not flagged equal CardTokens.uss (the parts read Unity's own: P3.2's registry)`,
  cardAll.length >= 29 && cardOff.length === 0 && cardAll.every(t => t.proposed === true || cardRule[t.name] !== undefined), cardOff);
// call 24 G4: the card gutter is a new CardTokens metric (20, Compact 16), proposed, not in CardTokens.uss yet
const gut = cardAll.find(t => t.name === '--ts-card-gutter');
ok('[card] call 24 G4: --ts-card-gutter is a proposed CardTokens metric, 20 px (16 px in Compact), not in CardTokens.uss yet', !!gut && gut.value === '20px' && gut.proposed === true && cardRule['--ts-card-gutter'] === undefined &&
  cx.themeResolve('light', { density: 'compact' })['--ts-card-gutter'] === '16px' && cx.themeResolve('light', { density: 'compact' })['--ts-space-2'] === '4px', gut);
// decision 1 (call 9, approved as call 15 E1-E6): W's size wins where a fixed rule asks for it; Unity's stays elsewhere
const E = { '--ts-navbar-height': [64, '62'], '--ts-navbar-disc-raised': [48, '40'], '--ts-navbar-label': ['13px', '11px'], '--ts-grabber-width': ['36px', '40px'], '--ts-grabber-height': ['5px', '4px'],
  '--ts-hero-eyebrow-size': ['13px', '12px'], '--ts-open-eyebrow': ['13px', '12px'] };
const eOff = Object.keys(E).filter(n => { const t = cardAll.find(x => x.name === n); return !t || t.value !== E[n][0] || cardRule[n] !== E[n][1] || t.proposed !== CALL15 });
ok("[card] decision 1: the call-9 winners (E1-E6: nav bar 64, disc 48, labels 13, grabber 36 x 5, the two eyebrows 13) carry W's value and the call, over CardTokens.uss's",
  eOff.length === 0 && cardAll.filter(t => t.proposed === CALL15).length === Object.keys(E).length, eOff);
const tt = D.theme.shared.lengths.find(t => t.name === '--ts-touch-target');
ok('[card] --ts-touch-target moves up into the theme with CardTokens\' value (call 15 B1), flagged proposed; it is not in Theme.default.uss yet', !!tt && tt.value === cardRule['--ts-touch-target'] && tt.proposed === true && USS.indexOf('--ts-touch-target') < 0, [tt, cardRule['--ts-touch-target']]);

// ---------- [call15] the theme gate ----------
const all = []; const walkAll = set => cx.THEME_KINDS.forEach(k => (set && set[k] || []).forEach(t => all.push(t.name)));
walkAll(D.theme.shared); walkAll(D.theme.card); D.theme.modes.forEach(m => walkAll(m.tokens)); D.theme.knobs.forEach(o => { walkAll(o.shared); o.modes.forEach(m => walkAll(m.tokens)) });
ok('[call15] B1 / B6: no --ts-space-7 and no --ts-radius-pill anywhere in the table', !all.includes('--ts-space-7') && !all.includes('--ts-radius-pill'));
const playful = cx.themeOption('style', 'playful'), pIcon = playful.shared.lengths.find(t => t.name === '--ts-icon-stroke');
ok('[call15] B8: the icon line is a length, 2px (Unity\'s), Playful lays 3px over it; no number token of that name', cx.themeResolve('light', { style: 'premium' })['--ts-icon-stroke'] === '2px' &&
  cx.themeResolve('dark', { style: 'playful' })['--ts-icon-stroke'] === '3px' && !!pIcon && pIcon.proposed === CALL15 && !(D.theme.shared.numbers || []).some(t => t.name === '--ts-icon-stroke'));
const darkPrem = cx.themeResolve('dark', { style: 'premium' }), darkPlay = cx.themeResolve('dark', { style: 'playful' });
ok('[call15] B16: the tonal button in dark is one step over the grouped box (#3A3631 on #302D28), flagged with the call', darkPrem['--ts-tonal'] === '#3A3631' && darkPrem['--ts-surface-2'] === '#302D28' &&
  D.theme.modes[1].tokens.colours.find(t => t.name === '--ts-tonal').proposed === CALL15, [darkPrem['--ts-tonal'], darkPrem['--ts-surface-2']]);
const on = (fg, wash, ground) => cx.themeContrast(cx.themeRgba(fg), cx.themeOver(cx.themeRgba(wash), cx.themeRgba(ground)));
const hlr = [['premium sheet', darkPrem, '--ts-sheet-open'], ['premium card', darkPrem, '--ts-surface'], ['premium panel', darkPrem, '--ts-panel'], ['playful sheet', darkPlay, '--ts-sheet-open'], ['playful card', darkPlay, '--ts-surface']].map(([n, v, g]) => [n, +on(v['--ts-ink'], v['--ts-highlight'], v[g]).toFixed(2)]);
ok('[call15] B26: the highlight in dark is 10 % (14 % or less), and the words read on it keep 7:1 on the sheet, a card and Playful\'s navy (linear light)', darkPrem['--ts-highlight'] === '#F2B544@0.1' && hlr.every(x => x[1] >= 7), hlr);
const aur = [['violet', '--ts-aurora-light'], ['sky', '--ts-aurora-light-2']].map(([n, k]) => [n, darkPrem[k], +on(darkPrem['--ts-ink-2'], darkPrem[k], darkPrem['--ts-panel']).toFixed(2), +on(darkPlay['--ts-ink-2'], darkPlay[k], darkPlay['--ts-panel']).toFixed(2)]);
const lightAur = cx.themeResolve('light', { style: 'premium' });
ok('[call15] B27 / B28: Aurora\'s lights at 20 % and 9 %, the second ink 7:1 where each peaks on the dark panel (Premium and Playful); none in light',
  darkPrem['--ts-aurora-light'] === '#8B5CF6@0.2' && darkPrem['--ts-aurora-light-2'] === '#38BDF8@0.09' && aur.every(x => x[2] >= 7 && x[3] >= 7) &&
  cx.themeRgba(lightAur['--ts-aurora-light'])[3] === 0 && cx.themeRgba(lightAur['--ts-aurora-light-2'])[3] === 0, aur);
const solidOpt = cx.themeOption('glass', 'solid'), solidColours = solidOpt.modes.reduce((a, m) => a.concat(m.tokens.colours || []), []).concat(solidOpt.shared.colours || []);
const solidPrem = cx.themeResolve('light', { style: 'premium', glass: 'solid' }), blurPrem = cx.themeResolve('light', { style: 'premium', glass: 'blur' });
ok('[call15] C10: Glass Solid sets the blur to 0 and lays no colour: the glass is the look\'s (Premium\'s under Solid equals under Blur; Playful\'s own navy and cream show)',
  solidColours.length === 0 && solidPrem['--ts-app-glass-blur'] === 0 && blurPrem['--ts-app-glass-blur'] === 28 && solidPrem['--ts-app-glass'] === blurPrem['--ts-app-glass'] &&
  cx.themeResolve('dark', { style: 'playful', glass: 'solid' })['--ts-app-glass'] === '#182050@0.97' && cx.themeResolve('light', { style: 'playful', glass: 'solid' })['--ts-app-glass'] === '#FFF8EC@0.96',
  { solidColours, solid: solidPrem['--ts-app-glass'], blur: blurPrem['--ts-app-glass'] });
ok('[call15] F27 (call 17): --ts-picture-dim is none in light and black at 8 % in dark', lightAur['--ts-picture-dim'] === '#000000@0' && darkPrem['--ts-picture-dim'] === '#000000@0.08');
const adds = cx.themeAdditions(), awaiting = adds.filter(x => x.state === 'awaiting').map(x => x.name);
ok('[call15] the additions list (App › Design system) names every proposed token, option and font once; the roles P3.2 found missing approved by the developer (merge plan call 22); each one awaiting approval says why (its note)',
  adds.length >= 45 && new Set(adds.map(x => x.name)).size === adds.length && ['--ts-touch-target', '--ts-picture-dim', '--ts-highlight', 'glass: solid', 'fredoka_semibold'].every(n => adds.some(x => x.name === n)) &&
  adds.filter(x => x.state === 'awaiting').every(x => x.note) && ['--ts-button-height-s', '--ts-button-height-l', '--ts-row-height', '--ts-row-height-2', '--ts-wall-mark', '--ts-correct-fill', '--ts-wrong-fill'].every(n => adds.some(x => x.name === n && x.state === 'approved')) &&
  /* nine CardTokens changes: call 91 a's --ts-navbar-gap (approved in call 93 a) joined the eight */
  adds.filter(x => / \(CardTokens\)$/.test(x.name)).length === 9 && adds.some(x => x.name === '--ts-navbar-gap (CardTokens)' && x.state === 'approved') && !adds.some(x => /--ts-layer-/.test(x.name)), { n: adds.length, awaiting, card: adds.filter(x => / \(CardTokens\)$/.test(x.name)).map(x => x.name + ':' + x.state) });
// P3.2: call 15 D2-D9 built as approved (D1 is the card's --ts-chrome-disc, D10 dropped); the sizes the registry found missing await approval
const sh = n => (D.theme.shared.lengths || []).concat(D.theme.shared.numbers || []).find(t => t.name === n);
const DD = { '--ts-icon-button-m': '44px', '--ts-icon-button-l': '52px', '--ts-switch-width': '52px', '--ts-switch-height': '32px', '--ts-switch-thumb': '24px', '--ts-slider-thumb': '28px', '--ts-bubble-tail': '12px' };
const dOff = Object.keys(DD).filter(n => { const t = sh(n); return !t || t.value !== DD[n] || t.proposed !== true || t.awaiting || USS.indexOf(n + ':') >= 0 });
ok('[D2-D9] the component sizes (call 15 D2-D8) are theme tokens with the approved values, flagged proposed (not in Theme.default.uss yet); D1 is --ts-chrome-disc 36',
  dOff.length === 0 && cx.themeResolve('light', { style: 'premium' })['--ts-chrome-disc'] === '36px' && !sh('--ts-icon-button-s'), dOff);
const layers = (D.theme.shared.numbers || []).filter(t => /^--ts-layer-/.test(t.name));
ok('[D2-D9] D9: the layers’ draw order is one Lab-only scale (sheet < guide < cue < toast < dialog), never in the .uss nor the additions',
  layers.length === 5 && layers.every(t => t.lab === true && USS.indexOf(t.name) < 0) && layers.map(t => t.value).join() === [10, 14, 16, 18, 20].join(), layers.map(t => t.name + ' ' + t.value));
const NEWS = { '--ts-button-height-s': '40px', '--ts-button-height-l': '56px', '--ts-row-height': '56px', '--ts-row-height-2': '72px' };
ok('[D2-D9] the four sizes the registry found missing (W’s button S / L, the row’s one and two lines) are proposed and approved (call 22)', Object.keys(NEWS).every(n => sh(n) && sh(n).value === NEWS[n] && sh(n).proposed === true && !sh(n).awaiting));
ok('[D2-D9] D10 stays dropped (no --ts-sheet-dim); one scrim at 0.7', !all.includes('--ts-sheet-dim') && cx.themeResolve('light', {})['--ts-scrim'] === '#000000@0.7');
// the component options' Playful values (P3.2; call 33 h, P3.5b1): each option that varies is a declared field, its def one value per
// style (components/*.js), so Playful's own values are its Playful cells; the theme's look options keep none
const defOf = (f, key) => { const m = new RegExp('key:"' + key + '"[^}]*?def:\\{premium:"(\\w+)",playful:"(\\w+)"\\},varies:"design"').exec(fs.readFileSync(path.join(LAB, 'src', 'components', f), 'utf8')); return m ? m[1] + '/' + m[2] : null };
const pc = { chip: defOf('chips.js', 'selected'), segmented: defOf('controls.js', 'selected'), choice: defOf('talk.js', 'selected'), iconButton: defOf('buttons.js', 'surface'), type: defOf('type.js', 'eyebrow') };
ok('[resolve] Playful\'s own component options are its cells (Premium / Playful: the chip\'s and the segmented\'s Fill, the choice\'s Fill, Solid icon buttons, sentence-case eyebrows); no look option keeps a copy',
  pc.chip === 'tint/fill' && pc.segmented === 'thumb/fill' && pc.choice === 'ring/fill' && pc.iconButton === 'glass/solid' && pc.type === 'caps/sentence' && !cx.themeOption('style', 'playful').components && !cx.themeOption('style', 'premium').components, pc);

// ---------- [contrast] in linear light ----------
const BODY = ['--ts-ink', '--ts-ink-2'], OTHER = ['--ts-ink-3', '--ts-accent', '--ts-accent-text', '--ts-correct', '--ts-wrong'];
const GROUNDS = ['--ts-surface', '--ts-surface-2', '--ts-bg', '--ts-bar', '--ts-sheet-open', '--ts-panel', '--ts-tonal'];
const accents = D.theme.knobs.filter(o => o.knob === 'accent').map(o => o.option);
const bad = [], WHITE = [255, 255, 255, 1], BLACK = [0, 0, 0, 1];
let pairs = 0;
const need = (tag, fg, bg, bar, base) => { pairs++; const r = cx.themeContrast(cx.themeRgba(fg), cx.themeRgba(bg), base); if (!(r >= bar)) bad.push(tag + ' ' + r.toFixed(2) + ' (needs ' + bar + ')') };
['premium', 'playful'].forEach(look => ['light', 'dark'].forEach(mk => accents.forEach(acc => {
  const v = cx.themeResolve(mk, { look, accent: acc }), tag = look + '/' + mk + '/' + acc + ': ';
  GROUNDS.forEach(g => { BODY.forEach(f => need(tag + f + ' on ' + g, v[f], v[g], 7)); OTHER.forEach(f => need(tag + f + ' on ' + g, v[f], v[g], 4.5)) });
  need(tag + '--ts-on-accent on --ts-accent', v['--ts-on-accent'], v['--ts-accent'], 4.5);
  ['--ts-on-scrim', '--ts-on-scrim-2'].forEach(f => need(tag + f + ' on --ts-scrim-hero over white', v[f], v['--ts-scrim-hero'], 7, WHITE));
  need(tag + '--ts-wall-label-ink on --ts-wall-label over white', v['--ts-wall-label-ink'], v['--ts-wall-label'], 4.5, WHITE);
  need(tag + '--ts-wall-label-ink on --ts-wall-label over black', v['--ts-wall-label-ink'], v['--ts-wall-label'], 4.5, BLACK);
  ['--ts-ink', '--ts-ink-2'].forEach(f => { need(tag + f + ' on --ts-app-glass over white', v[f], v['--ts-app-glass'], 4.5, WHITE); need(tag + f + ' on --ts-app-glass over black', v[f], v['--ts-app-glass'], 4.5, BLACK) });
})));
ok(`[contrast] linear light: Premium and Playful x light and dark x ${accents.length} accents, ${pairs} pairs: body 7:1, other text 4.5:1`, bad.length === 0 && pairs > 700, [...new Set(bad.map(b => b.replace(/\/(heritage|azulejo|terracotta|garden|cobalt):/, '/*:').replace(/ [0-9.]+ \(needs.*/, '')))]);
// the arithmetic itself (the linear blend, the ratio): black on white is 21:1; 50 % black over white in linear light is not sRGB's grey
const mid = cx.themeOver([0, 0, 0, 0.5], WHITE);
ok('[contrast] the helpers: black on white 21:1, a colour on itself 1:1, 50 % black over white blends in linear light (188, not sRGB\'s 128)',
  Math.abs(cx.themeContrast(BLACK, WHITE) - 21) < 0.01 && Math.abs(cx.themeContrast(WHITE, WHITE) - 1) < 1e-9 && mid[0] === 188, mid);

// ---------- [resolve] ----------
const own = k => cx.scopeFull('D.app.theme.' + k, c => cx.themeStyleOwn(c.style, k));
const P = cx.P;
D.app.theme.accent = cx.scopeFull('D.app.theme.accent', c => c.style === 'premium' ? 'garden' : cx.themeStyleOwn(c.style, 'accent'));
D.app.theme.roundness = cx.scopeFull('D.app.theme.roundness', c => c.style === 'premium' ? 'sharp' : cx.themeStyleOwn(c.style, 'roundness'));
P.profile.style = 'premium'; P.profile.mode = 'light';
let p = cx.themePicks();
ok('[resolve] Premium: its cells show (Garden, Sharp)', p.style === 'premium' && p.accent === 'garden' && p.roundness === 'sharp' && cx.themeResolve('light', p)['--ts-accent'] === '#174F33' && cx.themeResolve('light', p)['--ts-radius-m'] === '8px', p);
P.profile.style = 'playful'; P.profile.mode = 'dark'; p = cx.themePicks();
const pv = cx.themeResolve('dark', p);
ok('[resolve] Playful: its cells hold its own Cobalt, Round, Solid; its dark accent, radii, glass, face and text sizes', p.accent === 'cobalt' && p.roundness === 'round' && p.glass === 'solid' &&
  pv['--ts-accent'] === '#FFC83D' && pv['--ts-radius-m'] === '16px' && pv['--ts-app-glass'] === '#182050@0.97' && pv['--ts-size-body'] === '17px' && pv['--ts-ink'] === '#FFF8EC' &&
  cx.themeOption('style', 'playful').type.displayFont === 'fredoka_semibold', [p, pv['--ts-accent'], pv['--ts-radius-m'], pv['--ts-app-glass'], pv['--ts-size-body']]);
D.app.theme.accent['style:playful|mode:dark'] = 'garden'; p = cx.themePicks();
ok('[resolve] ...a Playful cell written Garden shows Garden on Playful (no style pick over a cell)', p.accent === 'garden' && cx.themeResolve('dark', p)['--ts-accent'] === '#8FD19E', [p.accent, cx.themeResolve('dark', p)['--ts-accent']]);
D.app.theme.accent = own('accent'); D.app.theme.roundness = own('roundness'); P.profile.style = 'premium'; P.profile.mode = 'phone';
console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
