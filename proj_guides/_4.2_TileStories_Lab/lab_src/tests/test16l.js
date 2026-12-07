// test16l (Node only, no browser, under a second): node tests/test16l.js -> PASS/FAIL per check. Round WC-L1 (plan
// proj_guides/domains/world-container/_world-container.md §9, WP-67): the world container's data layers, run as the page runs them (vm,
// the functions cut out of src/world/world.js as the Unity exporter cuts them; the DOM a stub of rectangles).
// [chain]  an empty field falls through client › wall › App tab › code (worldClassOf): size, turn cap (a cell, then the general rule),
//          hide; each level read alone (from "wall", "app", "code": the Editor's greyed values).
// [rules]  worldRule: the wall's over the App tab's over the code's (band margin, turn cap, hide, the guide's distances).
// [guide]  Guiding to the place: 2 m / 4 m by default; the App tab's and the wall's override; a burst not past the squeeze falls back
//          to the code's pair.
// [3d]     the 3D object class (WP-69, D2): turns up to the cap, the model's cm (empty), 20-60 % of the screen, hides, line 60 cm; every
//          layer holds its cell; it never moves on the ladder.
// [band]   WORLD_LOW_SHARE (WP-49, a named code rule): an open control reaching below 60 % of the screen bounds the band from below, one
//          ending above it does not; the margin read through the layers.
// [changed] a cell's set values by name (2.5's and 1.2.11's collapsed rows).
// MUTATE=1 (or a list: chain, guide, band): the wall's layer skipped by the resolver; the guide's check dropped; the low share at 0.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['chain', 'guide', 'band'] : process.env.MUTATE.split(',')) : [];
const world = fs.readFileSync(path.join(__dirname, '..', 'src', 'world', 'world.js'), 'utf8');
const pick = (re, what) => { const m = re.exec(world); if (!m) { console.log('FAIL not found in world.js: ' + what); process.exit(1) } return m[0] };
const code = [
  pick(/var WORLD_DEF=\{[\s\S]*?object3d:\{[^\n]*\}\};/, 'WORLD_DEF'), pick(/var WORLD_RULES_DEF=[^\n]*/, 'WORLD_RULES_DEF'),
  pick(/function worldCell\([^\n]*/, 'worldCell'), pick(/function worldLayer\([^\n]*/, 'worldLayer'), pick(/D\.app\.world=worldLayer\(\);[^\n]*/, 'the layers'),
  pick(/var WORLD_CLASSES=\[[\s\S]*?\}\];/, 'WORLD_CLASSES'), pick(/var WORLD_CLIENTS=\[[\s\S]*?\}\];/, 'WORLD_CLIENTS'), pick(/function worldClient\([^\n]*/, 'worldClient'),
  pick(/var WORLD_LEVELS=[^\n]*/, 'WORLD_LEVELS'), pick(/function worldRule\([\s\S]*?g\(WORLD_RULES_DEF\)\}/, 'worldRule'), pick(/function worldGuide\(\)\{[^\n]*/, 'worldGuide'),
  pick(/function worldClassOf\(key,from\)\{[\s\S]*?line_cm\}\}/, 'worldClassOf'), pick(/function worldCellChanged\([\s\S]*?return out\}/, 'worldCellChanged'),
  pick(/var WORLD_LADDER=[^\n]*/, 'WORLD_LADDER'), pick(/function worldGivesWayTo\(a\)\{[\s\S]*?\.join\(", "\)\}/, 'worldGivesWayTo'),
  pick(/var WORLD_CONTROLS=[^\n]*/, 'WORLD_CONTROLS'), pick(/var WC_CACHE=[^\n]*/, 'WC_CACHE'), pick(/function worldControls\(\)\{[^\n]*/, 'worldControls'),
  pick(/var WORLD_LOW_SHARE=[^\n]*/, 'WORLD_LOW_SHARE'), pick(/function worldBand\(o\)\{[\s\S]*?:r\}/, 'worldBand')].join('\n');
let clock = 0;
const D = { app: { onTap: {} }, wall: {}, card: { onWall: {} }, guide: { azu: {} } };
const cx = { Math, Object, Array, JSON, performance: { now: () => (clock += 100) }, D,
  ph: { offsetWidth: 390, offsetHeight: 844, ctrl: [], querySelector: () => null, querySelectorAll() { return this.ctrl.map(r => ({ r, getClientRects: () => [1] })) } },
  phRect: e => e.r, themeVar: n => ({ '--ts-space-2': '8', '--ts-space-4': '16' }[n] || ''),
  getPath: p => p.split('.').slice(1).reduce((o, k) => (o == null ? undefined : o[k]), D) };
vm.createContext(cx); vm.runInContext(code, cx);
const run = s => vm.runInContext(s, cx);
run('D.app.onTap.world=worldCell("panel");D.card.onWall.world=worldCell("panel");D.card.onWall.world.line=worldCell("line");D.guide.azu.world=worldCell("azu")');
if (MUT.includes('chain')) { run('var _w=worldClassOf;worldClassOf=function(k,f){var s=D.wall.world;D.wall.world={};try{return _w(k,f)}finally{D.wall.world=s}}'); console.log('MUTATION: the wall\'s layer skipped'); }
if (MUT.includes('guide')) { run('worldGuide=function(){return{squeeze_m:+worldRule("guide.squeeze_m"),burst_m:+worldRule("guide.burst_m")}}'); console.log('MUTATION: the guide\'s check dropped'); }
if (MUT.includes('band')) { run('WORLD_LOW_SHARE=0'); console.log('MUTATION: the low share at 0'); }
const reset = () => run('D.app.world=worldLayer();D.wall.world=worldLayer();D.app.onTap.world=worldCell("panel");WC_CACHE.t=-1');
const J = s => JSON.parse(run('JSON.stringify(' + s + ')'));

// ----- [chain] -----
reset();
ok('[chain] code: the On tap panel 60 cm, cap 30, hides, line 60', JSON.stringify(J('(function(c){return[c.size.cm,c.turn.cap,c.hide,c.line_cm]})(worldClassOf("ontap"))')) === '[60,30,"hide",60]');
run('D.app.world.classes.panel.size.cm=80;D.app.world.classes.panel.hide="fade"');
ok('[chain] the App tab\'s class cell over the code', JSON.stringify(J('(function(c){return[c.size.cm,c.hide]})(worldClassOf("ontap"))')) === '[80,"fade"]');
run('D.wall.world.classes.panel.size.cm=70');
ok('[chain] the wall\'s class cell over the App tab\'s', J('worldClassOf("ontap").size.cm') === 70 && J('worldClassOf("cardwall").size.cm') === 70);
run('D.app.onTap.world.size.cm=50');
ok('[chain] the client\'s own cell over the wall\'s (and only that client)', J('worldClassOf("ontap").size.cm') === 50 && J('worldClassOf("cardwall").size.cm') === 70);
ok('[chain] each level alone: from wall 70, from app 80, from code 60 (the Editor\'s greyed values)',
  JSON.stringify(J('["wall","app","code"].map(function(f){return worldClassOf("ontap",f).size.cm})')) === '[70,80,60]', J('["wall","app","code"].map(function(f){return worldClassOf("ontap",f).size.cm})'));
reset(); run('D.app.world.turn.cap=45');
ok('[chain] the turn cap: the App tab\'s general rule over the code', J('worldClassOf("ontap").turn.cap') === 45);
run('D.wall.world.turn.cap=20');
ok('[chain] the wall\'s general rule over the App tab\'s', J('worldClassOf("ontap").turn.cap') === 20);
run('D.app.world.classes.panel.turn.cap=60');
ok('[chain] a class cell (even the App tab\'s) over any general rule', J('worldClassOf("ontap").turn.cap') === 60 && J('worldClassOf("ontap","code").turn.cap') === 30);
run('D.app.onTap.world.turn.cap=10');
ok('[chain] the client\'s cap over all', J('worldClassOf("ontap").turn.cap') === 10);
reset(); run('D.app.world.hide="stay"');
ok('[chain] hide: the App tab\'s rule over a class\'s default; a cell over the rule', J('worldClassOf("markers").hide') === 'stay' && (run('D.wall.world.classes.marker.hide="fade"'), J('worldClassOf("markers").hide')) === 'fade');

// ----- [rules] -----
reset();
ok('[rules] the code\'s: margin null (the theme), cap 30, guide 2 / 4', JSON.stringify(J('[worldRule("band.margin"),worldRule("turn.cap"),worldRule("guide.squeeze_m"),worldRule("guide.burst_m")]')) === '[null,30,2,4]');
run('D.app.world.band.margin=24;D.wall.world.band.margin=12');
ok('[rules] the wall\'s over the App tab\'s; from "app" the App tab\'s', J('worldRule("band.margin")') === 12 && J('worldRule("band.margin","app")') === 24 && J('worldRule("band.margin","code")') === null);

// ----- [guide] -----
reset();
ok('[guide] 2 m / 4 m by default', JSON.stringify(J('worldGuide()')) === '{"squeeze_m":2,"burst_m":4}');
run('D.app.world.guide.squeeze_m=3;D.app.world.guide.burst_m=6');
ok('[guide] the App tab\'s 3 / 6', JSON.stringify(J('worldGuide()')) === '{"squeeze_m":3,"burst_m":6}');
run('D.wall.world.guide.burst_m=5');
ok('[guide] this wall\'s burst 5 over the App tab\'s 6', J('worldGuide().burst_m') === 5);
run('D.wall.world.guide.burst_m=2.5');
ok('[guide] a burst not past the squeeze (2.5 < 3): the code\'s pair', JSON.stringify(J('worldGuide()')) === '{"squeeze_m":2,"burst_m":4}', J('worldGuide()'));

// ----- [3d] -----
reset();
const o3 = J('worldClassOf("object3d")');
ok('[3d] the 3D object class: cap 30, the model\'s cm (empty), 20-60 %, hides, line 60', o3.turn.mode === 'cap' && o3.turn.cap === 30 && o3.size.cm == null && o3.size.min === 20 && o3.size.min_u === '%' && o3.size.max === 60 && o3.hide === 'hide' && o3.line_cm === 60, o3);
ok('[3d] every layer holds its cell (with its line); the table names it; it never moves on the ladder',
  J('!!(D.app.world.classes.object3d&&D.wall.world.classes.object3d&&"line_cm" in D.app.world.classes.object3d)') && J('WORLD_CLASSES.some(function(c){return c.key==="object3d"&&c.name==="3D object"})') && J('worldGivesWayTo("object3d")') === 'never moves');
run('D.app.world.classes.object3d.size.cm=120');
ok('[3d] the App tab sets its cm', J('worldClassOf("object3d").size.cm') === 120);

// ----- [band] -----
reset();
const band = ctl => { run('WC_CACHE.t=-1;ph.ctrl=' + JSON.stringify(ctl)); clock += 1000; return J('(function(b){return[b.y0,b.y1]})(worldBand())') };
ok('[band] no control: the margin all round (16, the theme)', JSON.stringify(band([])) === '[16,828]');
ok('[band] a Mini low on the screen (ends at 772 > 60 %): the band ends 8 px above it', band([{ l: 12, t: 640, w: 366, h: 132 }])[1] === 632);
ok('[band] a popover ending at 320 (< 60 % of 844): the band keeps its foot', band([{ l: 20, t: 120, w: 300, h: 200 }])[1] === 828, band([{ l: 20, t: 120, w: 300, h: 200 }]));
ok('[band] the share is the named rule (0.6), not a literal', J('WORLD_LOW_SHARE') === 0.6 && /H\*WORLD_LOW_SHARE/.test(world) && !/H\*0\.6\b/.test(world));
run('D.app.world.band.margin=24');
ok('[band] the margin read through the layers: the App tab\'s 24', band([])[0] === 24);

// ----- [changed] -----
reset();
ok('[changed] a cell\'s set values by name', JSON.stringify(J('worldCellChanged({turn:{mode:null,cap:20},size:{cm:80,min:null,max:50},hide:"fade",line_cm:90},"panel")')) === '["turn up to 20°","80 cm","at most 50 %","fade under controls","line 90 cm"]');
ok('[changed] an empty cell: nothing', J('worldCellChanged(worldCell("object3d"),"object3d").length') === 0);
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
