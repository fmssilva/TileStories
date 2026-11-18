// Builds p32_approvals.html (merge P3.2's approval page) from the Lab's own table: core/theme.js run as the page runs it, each value
// resolved per profile (Premium / Playful x light / dark) and drawn there; contrast composed in linear light (core/theme.js's helpers,
// as Unity's ThemeContrastTests). usage: node make_p32_page.js ../p32_approvals.html
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..', '..', 'lab_src'), OUT = process.argv[2] || path.join(__dirname, '..', 'p32_approvals.html');
const cx = { LAB: {}, D: { wall: {}, app: {} }, P: {}, on() {}, emit() {}, window: {}, console };
vm.createContext(cx); ['core/theme.js', 'core/profile.js', 'services/motion.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
const D = cx.D, E = s => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
const PROF = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
const V = PROF.map(([look, mode]) => ({ look, mode, v: cx.themeResolve(mode, { look }) }));
const col = (v, n) => cx.themeCss(v[n], 'colours');
const ratio = (fg, bg, base) => cx.themeContrast(cx.themeRgba(fg), cx.themeRgba(bg), base);
const over = (top, under) => '#' + cx.themeOver(cx.themeRgba(top), cx.themeRgba(under)).slice(0, 3).map(n => ('0' + n.toString(16)).slice(-2)).join('').toUpperCase();
const fmt = r => r.toFixed(1) + ':1';
const pf = (r, bar) => '<span class="pf ' + (r >= bar ? 'pf-ok' : 'pf-bad') + '">' + (r >= bar ? 'passes' : 'below') + ' ' + bar + ':1</span>';
const items = [];
// one item: id, name, token(s), state ('approved' built / 'awaiting'), a drawing per profile (fn(v) -> html), value text, checks fn(v) -> [label, r, bar], why, rec
const item = o => items.push(o);
const cell = (P, inner) => '<figure class="pc"><figcaption>' + E(P.look === 'premium' ? 'Premium' : 'Playful') + ' · ' + P.mode + '</figcaption><div class="pg" style="background:' + col(P.v, '--ts-sheet-open') + ';color:' + col(P.v, '--ts-ink') + '">' + inner + '</div></figure>';
const disc = (v, s, acc) => '<span style="display:inline-grid;place-items:center;width:' + s + 'px;height:' + s + 'px;border-radius:50%;background:' + (acc ? col(v, '--ts-accent') : col(v, '--ts-action-button')) + ';color:' + (acc ? col(v, '--ts-on-accent') : col(v, '--ts-ink')) + ';box-shadow:inset 0 0 0 1px ' + col(v, '--ts-app-glass-edge') + ';font:700 16px/1 sans-serif">' + (acc ? '&#9654;' : '&#8249;') + '</span>';
const words = (v, t) => '<small style="display:block;margin-top:6px;font-size:13px;color:' + col(v, '--ts-ink-2') + '">' + E(t) + '</small>';

// ---------- D2-D9 (approved at the theme gate, call 15; built here) ----------
item({ id: 'D2', name: 'Medium round icon button', tok: '--ts-icon-button-m', val: '44px', state: 'approved', draw: v => disc(v, 44) + words(v, '44 in a 48 target'),
  why: 'W\'s default icon button: the dock\'s controls, the camera\'s buttons. Built on the registry\'s icon button (size M); the 48 pt target stays around it.', rec: 'Approve as built.' });
item({ id: 'D3', name: 'Large round icon button', tok: '--ts-icon-button-l', val: '52px', state: 'approved', draw: v => disc(v, 52, true) + words(v, 'the one Play in view'),
  why: 'W\'s large disc: the one Play in view (with the main kind, F4) and the talk button; the progress ring is drawn at this size too.', rec: 'Approve as built.' });
item({ id: 'D4-D6', name: 'Switch: 52 x 32, knob 24', tok: '--ts-switch-width / -height / -thumb', val: '52 / 32 / 24px', state: 'approved',
  draw: v => ['on', 'off'].map(s => '<span style="display:inline-block;position:relative;width:52px;height:32px;border-radius:16px;margin-right:10px;background:' + col(v, s === 'on' ? '--ts-accent' : '--ts-line') + '"><i style="position:absolute;top:4px;left:' + (s === 'on' ? 24 : 4) + 'px;width:24px;height:24px;border-radius:50%;background:' + col(v, '--ts-surface') + '"></i></span>').join('') + words(v, 'On, Off'),
  checks: v => [['the On track against the sheet (non-text)', ratio(v['--ts-accent'], v['--ts-sheet-open']), 3], ['the Off track against the sheet (non-text)', ratio(v['--ts-line'], v['--ts-sheet-open']), 3]],
  why: 'W\'s switch for the visitor\'s Settings: an On / Off is one control, not two pills. The knob travels the track less itself and its two 4 pt insets (Unity: the Toggle\'s view computes it).', rec: 'Approve as built.' });
item({ id: 'D7', name: 'Slider knob', tok: '--ts-slider-thumb', val: '28px', state: 'approved',
  draw: v => '<span style="display:block;position:relative;height:28px"><i style="position:absolute;left:0;right:0;top:11px;height:6px;border-radius:6px;background:' + col(v, '--ts-surface-2') + ';box-shadow:inset 0 0 0 1px ' + col(v, '--ts-line') + '"></i><i style="position:absolute;left:0;width:55%;top:11px;height:6px;border-radius:6px;background:' + col(v, '--ts-accent') + '"></i><i style="position:absolute;left:calc(55% - 14px);top:0;width:28px;height:28px;border-radius:50%;background:' + col(v, '--ts-surface') + ';box-shadow:0 0 0 1px ' + col(v, '--ts-line') + '"></i></span>' + words(v, 'the generic slider; the audio block keeps its 16'),
  why: 'The generic slider (Guess the year, the dock\'s seek, Then and now). The audio block keeps Unity\'s --ts-audio-knob 16.', rec: 'Approve as built.' });
item({ id: 'D8', name: 'Speech bubble tail', tok: '--ts-bubble-tail', val: '12px', state: 'approved',
  draw: v => '<span style="display:inline-block;position:relative;padding:10px 14px;border-radius:20px;background:' + col(v, '--ts-surface') + ';box-shadow:0 0 0 1px ' + col(v, '--ts-hair') + ';font-size:15px">Look up: the tower was there.<i style="position:absolute;top:100%;left:32px;border:12px solid transparent;border-bottom:0;border-top-color:' + col(v, '--ts-surface') + '"></i></span><div style="height:14px"></div>',
  why: 'One tail for every bubble (B\'s five tail geometries go): up, down, left, right or none, a declared property of the bubble.', rec: 'Approve as built.' });
item({ id: 'D9', name: 'Draw order of the layers (Lab only)', tok: '--ts-layer-sheet / -guide / -cue / -toast / -dialog', val: '10 / 14 / 16 / 18 / 20', state: 'approved', lab: true,
  draw: v => '<span style="display:block;font-size:13px;line-height:1.6;color:' + col(v, '--ts-ink-2') + '">sheet 10 &lt; guide 14 &lt; cues 16 &lt; toasts 18 &lt; dialogs 20</span>',
  why: 'UI Toolkit has no z-index: Unity draws by child order. The Lab needs one scale for the same order (COMPONENT_MAP §3.2); the registry\'s sheet, toast and dialog use it. It never goes to the ThemeAsset.', rec: 'Approve as built (Lab only).' });

// ---------- the three colour roles P3.1 added, awaiting ----------
const photo = '#7D7464';   // a mid-grey stone wall, as a camera pixel under the mark
item({ id: 'R1', name: 'The guide\'s marks on the wall', tok: '--ts-wall-mark', val: '#F2B544, both modes', state: 'awaiting',
  draw: v => '<span style="display:inline-grid;place-items:center;width:64px;height:64px;border-radius:12px;background:' + photo + '"><i style="width:40px;height:40px;border-radius:50%;box-shadow:0 0 0 3px ' + col(v, '--ts-wall-mark') + ',0 0 0 6px ' + col(v, '--ts-chrome-glass-hero') + '"></i></span>' + words(v, 'the found and near rings, the glint'),
  checks: v => [['the mark on its dark halo (non-text)', ratio(v['--ts-wall-mark'], v['--ts-chrome-glass-hero'], [255, 255, 255, 1]), 3]],
  why: 'P3.1 found the guide\'s rings, glint and pointer painting a literal gold on the camera. The camera is their ground, so one gold in both modes, with the hero\'s dark glass as a halo so it reads on a white wall too.', rec: 'Approve.' });
const wash = (v, f, ring, t) => '<span style="display:block;padding:10px 12px;border-radius:12px;background:' + over(v[f], v['--ts-surface']) + ';box-shadow:inset 0 0 0 2px ' + col(v, ring) + ';font:600 15px/1.3 sans-serif;color:' + col(v, '--ts-ink') + '">' + t + '</span>';
item({ id: 'R2', name: 'A right answer\'s wash', tok: '--ts-correct-fill', val: 'light #17541B at 10 %, dark #8FD19E at 10 %', state: 'awaiting',
  draw: v => wash(v, '--ts-correct-fill', '--ts-correct', '&#10003; King Manuel I'),
  checks: v => [['the ink on the wash over a card (body text)', ratio(v['--ts-ink'], over(v['--ts-correct-fill'], v['--ts-surface'])), 7], ['the ring against the card (non-text)', ratio(v['--ts-correct'], v['--ts-surface']), 3]],
  why: 'The quiz\'s, the beats\' and the choice\'s right answer (F25a): a wash of --ts-correct with its ring and a ✓; the words keep the ink, so they keep 7:1. P3.1 drew the dark wash at 14 %: over a card the ink fell to 6.6:1 (Premium) and 6.3:1 (Playful), so this round lowered it to 10 % (7.9:1 and 7.2:1).', rec: 'Approve at 10 % in dark.' });
item({ id: 'R3', name: 'A wrong answer\'s wash', tok: '--ts-wrong-fill', val: 'light #8E1B12 at 8 %, dark #F2A38F at 12 %', state: 'awaiting',
  draw: v => wash(v, '--ts-wrong-fill', '--ts-wrong', '&#10005; King João V'),
  checks: v => [['the ink on the wash over a card (body text)', ratio(v['--ts-ink'], over(v['--ts-wrong-fill'], v['--ts-surface'])), 7], ['the ring against the card (non-text)', ratio(v['--ts-wrong'], v['--ts-surface']), 3]],
  why: 'The same for a wrong pick, with a ✗: never colour alone (round 23\'s H4).', rec: 'Approve.' });

// ---------- sizes the registry found missing, awaiting ----------
const btn = (v, h, t, fs) => '<span style="display:inline-flex;align-items:center;height:' + h + 'px;padding:0 ' + (h / 2) + 'px;margin:0 8px 6px 0;border-radius:24px;background:' + col(v, '--ts-accent') + ';color:' + col(v, '--ts-on-accent') + ';font:700 ' + fs + 'px/1 sans-serif">' + t + '</span>';
item({ id: 'N1', name: 'Small and large buttons', tok: '--ts-button-height-s / -l', val: '40 / 56px', state: 'awaiting', draw: v => btn(v, 40, 'Small', 14) + btn(v, 56, 'Large', 17) + words(v, 'M stays the 48 pt target'),
  checks: v => [['the on-accent words on the accent', ratio(v['--ts-on-accent'], v['--ts-accent']), 4.5]],
  why: 'W\'s button sizes S 40 and L 56 have no Unity token (M is --ts-touch-target 48). The segmented control is 40 high too.', rec: 'Approve.' });
const rowS = (v, h, t, s) => '<span style="display:flex;align-items:center;gap:12px;min-height:' + h + 'px;padding:0 12px;border-radius:12px;margin-bottom:6px;background:' + col(v, '--ts-surface') + ';box-shadow:inset 0 0 0 1px ' + col(v, '--ts-hair') + '"><i style="width:36px;height:36px;border-radius:12px;background:' + col(v, '--ts-surface-2') + '"></i><span style="font:600 15px/1.25 sans-serif">' + t + (s ? '<br><small style="font-weight:400;font-size:13px;color:' + col(v, '--ts-ink-2') + '">' + s + '</small>' : '') + '</span></span>';
item({ id: 'N2', name: 'List rows: one line, two lines', tok: '--ts-row-height / -2', val: '56 / 72px', state: 'awaiting', draw: v => rowS(v, 56, 'Stories') + rowS(v, 72, 'Tours', '3 walks · 20–40 min'),
  why: 'W\'s rows (Explore, Settings, Contents): 56 for one line, 72 for two lines or a picture. Unity\'s result-row is 56; it has no token.', rec: 'Approve.' });

// ---------- page ----------
const REC = { approved: ['Approved (call 15): confirm as built', 'r-ref'], awaiting: ['Awaiting your approval', 'r-warn'] };
const art = it => {
  const checks = it.checks ? '<ul class="checks">' + V.map(P => it.checks(P.v).map(([l, r, bar]) => '<li><span class="cl">' + E((P.look === 'premium' ? 'Premium' : 'Playful') + ' ' + P.mode + ': ' + l) + '</span> <span class="num cr">' + fmt(r) + '</span> ' + pf(r, bar) + '</li>').join('')).join('') + '</ul>' : '';
  return '<article class="item" id="' + it.id + '"><header class="ih"><span class="iid num">' + it.id + '</span><div class="it"><h3>' + E(it.name) + '</h3><code class="tok">' + E(it.tok) + '</code> <span class="dim">' + E(it.val) + '</span></div>' +
    '<span class="rec ' + REC[it.state][1] + '">' + REC[it.state][0] + '</span></header><div class="pm">' + V.map(P => cell(P, it.draw(P.v))).join('') + '</div>' + checks + '<p class="why">' + E(it.why) + '</p><p class="recnote"><strong>Recommendation:</strong> ' + E(it.rec) + '</p></article>' };
const nA = items.filter(i => i.state === 'awaiting').length;
const bad = []; items.forEach(it => it.checks && V.forEach(P => it.checks(P.v).forEach(([l, r, bar]) => { if (r < bar) bad.push(it.id + ' ' + P.look + '/' + P.mode + ' ' + l) })));
const css = fs.readFileSync(path.join(__dirname, 'page.css'), 'utf8') + '\n.pm{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px;margin:10px 0}.pc{margin:0}.pc figcaption{font-size:12px;color:var(--muted);margin-bottom:4px}.pg{min-height:92px;padding:14px;border-radius:12px;border:1px solid var(--line)}@media (max-width:760px){.pm{grid-template-columns:repeat(2,minmax(0,1fr))}}\n';
const out = '<title>P3.2 Approvals</title>\n<style>\n' + css + '</style>\n<div class="wrap"><header class="top"><p class="kicker">Merge P3.2 &middot; the component registry</p><h1>Sizes and roles to approve</h1>' +
  '<p class="lede">The component sizes the theme gate approved (call 15 D2-D9), now built on the registry, each drawn in the four profiles; the three colour roles P3.1 found missing; and the four sizes the registry found missing. Answer in chat by id, for example <q>approve all</q> or <q>approve all but N2</q>. Read from the Lab\'s table (core/theme.js) and drawn with its resolved values.</p></header>' +
  '<section class="summary"><div class="stats"><div class="stat"><div class="sv num">' + items.length + '</div><div class="sl">items</div></div><div class="stat"><div class="sv num">' + nA + '</div><div class="sl">need your answer</div></div><div class="stat"><div class="sv num">' + (items.length - nA) + '</div><div class="sl">approved, built</div></div><div class="stat"><div class="sv num">' + bad.length + '</div><div class="sl">contrast checks below their bar</div></div></div>' +
  '<p class="note">Decision 1 is settled (call 9, approved at the theme gate as E1-E6): the nav bar 64, its raised disc 48, its labels 13, the grabber 36 x 5 and the two eyebrows 13 take W\'s value over CardTokens.uss, as proposed CardTokens changes; every other card-level size the registry reads is Unity\'s own, pinned to CardTokens.uss by the token test. Contrast is the WCAG ratio composed in linear light, as the phone renders: 7:1 for body text, 4.5:1 for other text, 3:1 for a control\'s edge.</p></section>' +
  '<section class="grp"><h2><span class="gid">D</span> The component sizes (call 15, built)</h2><div class="items">' + items.filter(i => /^D/.test(i.id)).map(art).join('') + '</div></section>' +
  '<section class="grp"><h2><span class="gid">R</span> The three colour roles from P3.1</h2><div class="items">' + items.filter(i => /^R/.test(i.id)).map(art).join('') + '</div></section>' +
  '<section class="grp"><h2><span class="gid">N</span> Sizes the registry found missing</h2><div class="items">' + items.filter(i => /^N/.test(i.id)).map(art).join('') + '</div></section>' +
  '<footer class="foot"><p>Not on this page: the component options (F1-F30), approved at the component gate (call 17) and built as approved or as changed; see the kit page (App › Design system › Components, ▸).</p></footer></div>';
fs.writeFileSync(OUT, out, 'utf8');
console.log('items', items.length, 'awaiting', nA, 'below bar', bad);
