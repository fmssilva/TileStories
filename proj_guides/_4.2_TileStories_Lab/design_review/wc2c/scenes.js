// U-WC2-STUDY3 scenes: each fn runs in the Lab page (LAB.run) with W = window.WC2 (../wc2/inject.js + ../wc2b/inject2.js + inject3.js).
// Premium light, phone portrait. The spot S = [70,170,250,166] with the camera at its start; W.pan(dx) turns the phone (the wall moves -dx).
// Ids: a start · b lay, snap, bar · c the snapped piece when the phone turns (permanent aids) · d direction at any angle · e drag out and
// snap again · f aiming away / arms down · g real loss, page on screen · h real loss, page on the wall · i Float crowding · j scale/rotate.
const S = [];
const sc = (id, fn, o) => S.push(Object.assign({ id, fn }, o || {}));
const SP = [70, 170, 250, 166];
const DOCK = "W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 142 })); W.add(W.ibar(1, 0));";
const body = s => new Function('W', s);

// ---------- a · start: localising on the home page (no page, nothing laid) ----------
sc('a2_words', function (W) { W.reset({ lab: true }); }, { pre: function () { WC2.pan(0); arSet('finding'); LAB.ar.t0 = performance.now() - 5000; renderAll(false); } });
sc('a3_found', function (W) { W.reset({ lab: true }); }, { pre: function () { WC2.pan(0); arSet('finding'); LAB.ar.t0 = performance.now() - 5000; arSet('tracking'); renderAll(false); }, preWait: 60, wait: 60 });
sc('a4_home', function (W) { W.reset({ lab: true }); }, { pre: function () { WC2.pan(0); renderAll(false); } });
// a page opened before the wall is found (from Explore, a link): on screen, the piece waits for the wall
sc('a5_early', body(`W.reset(); W.pan(0); W.worldOpacity('0');
  W.add(W.scan([40, 200, 310, 230], { shade: true, a: .8 }));
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 240, 250, 166], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.pill(96, 'Finding the wall… it goes there next', 'scan'));
  ${DOCK}`));

// ---------- b · lay, first snap, the bar for ~4 s, then the soft chevron ----------
sc('b1_out', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.ghosts([[150, 520, 120, 80, .25, -8], [140, 430, 150, 100, .45, -5]], W.PIC.proc));
  W.add(W.piece([118, 330, 190, 126], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  ${DOCK}`));
sc('b2_snap1', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.snap([70, 170, 250, 166], { flash: true }));
  W.add(W.sparks([[52, 150, 22], [318, 158, 18], [300, 318, 24], [60, 320, 16], [196, 140, 14]]));
  W.add(W.pill(350, 'In place', 'check'));
  ${DOCK}`));
sc('b3_bar', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.bar([70, 170, 250, 166], W.CMDS));
  ${DOCK}`));
sc('b4_fold', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc));
  W.add(W.fold(195, 336));
  ${DOCK}`));
sc('b5_tap', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc));
  W.add(W.bar([70, 170, 250, 166], W.CMDS));
  W.add(W.touch(195, 250));
  ${DOCK}`));

// ---------- c · the snapped piece when the phone turns (Follow = permanent aids, recommended) ----------
sc('c1_snapped', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc));
  W.add(W.fold(195, 336));
  ${DOCK}`));
sc('c2_held', body(`W.reset(); W.pan(150); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([-80, 170, 250, 166], W.PIC.proc));
  W.add(W.fold(45, 336));
  ${DOCK}`));
sc('c3_detach', body(`W.reset(); W.pan(300); W.worldOpacity('.8'); W.STD(W);
  W.add(W.glow3('l', 250));
  W.add(W.ghosts([[-150, 170, 250, 166, .18]], W.PIC.proc));
  W.add(W.piece([14, 200, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tag('l', [34, 256], 'phone'));
  ${DOCK}`));
sc('c4_back', body(`W.reset(); W.pan(40); W.worldOpacity('.8'); W.STD(W);
  W.add(W.ghosts([[14, 200, 170, 113, .22], [24, 190, 200, 133, .35]], W.PIC.proc));
  W.add(W.piece([30, 170, 250, 166], W.PIC.proc, { corners: true }));
  ${DOCK}`));
// options: Stay (a game / Compose: the piece stays on the wall and leaves the screen with it) · rest peeking 10 % off the edge
sc('c5_stay', body(`W.reset(); W.pan(300); W.worldOpacity('.8'); W.STD(W, { title: 'Put it in place', line: 'Game · 2 of 4 laid' });
  W.add(W.piece([-230, 170, 250, 166], W.PIC.proc));
  W.add(W.snap([150, 330, 160, 106]));
  W.add(W.piece([180, 470, 150, 100], W.PIC.sq, { st: 'transform:rotate(-3deg);box-shadow:var(--ts-elevation-3)' }));
  W.add(W.ibar(2, 1));`));
sc('c6_peek', body(`W.reset(); W.pan(300); W.worldOpacity('.8'); W.STD(W);
  W.add(W.glow3('l', 250));
  W.add(W.piece([-17, 200, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tag('l', [34, 256], 'phone'));
  ${DOCK}`));

// ---------- d · direction at any angle (the spot up-right, down-left, behind) ----------
sc('d1_diag', body(`W.reset(); W.pan(330, -60); W.worldOpacity('.8'); W.STD(W);
  W.add(W.glow3('r', 150)); W.add(W.glow3('t', 300));
  W.add(W.piece([200, 84, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tagAt([350, 112], -45, 'phone'));
  ${DOCK}`));
sc('d2_down', body(`W.reset(); W.pan(-300, 60); W.worldOpacity('.8'); W.STD(W);
  W.add(W.glow3('l', 470)); W.add(W.glow3('b', 120));
  W.add(W.piece([14, 480, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tagAt([42, 560], 125, 'phone'));
  W.add(W.dock(640, 'Photo · 1662', 'The royal procession', '', { h: 122 })); W.add(W.ibar(1, 0));`));
sc('d3_behind', body(`W.reset(); W.pan(0); camTurn(80, 0, 0); W.worldOpacity('0'); W.STD(W);
  W.add(W.glow3('b', 195));
  W.add(W.piece([110, 470, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tagAt([195, 598], 90, 'phone'));
  W.add(W.mini(78, [128, 4, 26, 56], { words: 'Turn round' }));
  W.add(W.dock(660, 'Photo · 1662', 'The royal procession', '', { h: 102 })); W.add(W.ibar(1, 0));`));
// option: today (U-WC2-2): one of 4 sides, the chevron straight out of it
sc('d4_today', body(`W.reset(); W.pan(330, -60); W.worldOpacity('.8'); W.STD(W);
  W.add(W.glow3('r', 250));
  W.add(W.piece([200, 120, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tag('r', [356, 176], 'phone'));
  ${DOCK}`));

// ---------- e · drag a snapped piece out and snap it again (softer) ----------
sc('e1_grab', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc));
  W.add(W.touch(200, 260));
  ${DOCK}`));
sc('e2_carry', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([130, 400, 200, 133], W.PIC.proc, { st: 'transform:rotate(-3deg);box-shadow:var(--ts-elevation-3)' }));
  W.add(W.arrow3d([222, 392], [196, 300]));
  W.add(W.touch(236, 470));
  ${DOCK}`));
sc('e3_snap2', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc, { corners: true }));
  ${DOCK}`));

// ---------- f · aiming away (tracking good) vs arms down ----------
sc('f1_away', body(`W.reset(); W.pan(520); W.worldOpacity('.8'); W.STD(W);
  W.add(W.glow3('l', 250));
  W.add(W.piece([14, 200, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tag('l', [34, 256], 'phone'));
  ${DOCK}`));
sc('f2_mini', body(`W.reset(); W.pan(0); camTurn(70, 0, 0); W.worldOpacity('0'); W.STD(W);
  W.add(W.glow3('l', 250));
  W.add(W.piece([14, 200, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.tag('l', [34, 256], 'phone'));
  W.add(W.mini(78, [112, 6, 26, 52]));
  ${DOCK}`));
sc('f3_lowered', body(`W.reset(); W.pan(0); camTurn(70, 58, 0); W.worldOpacity('0'); W.STD(W);
  W.add(W.piece([14, 200, 170, 113], W.PIC.proc, { st: 'box-shadow:var(--ts-elevation-2)' }));
  ${DOCK}`));
sc('f4_home', function (W) { W.reset({ lab: true }); }, { pre: function () { WC2.pan(0); camTurn(60, 0, 0); renderAll(false); } });

// ---------- g · the wall really lost, the page on screen (the dock) and a laid piece ----------
sc('g1_reading', body(`W.reset(); W.pan(0); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc));
  W.add(W.fold(195, 336));
  W.add(W.piece([250, 420, 110, 74], W.PIC.sq, { st: 'opacity:.95' }));
  ${DOCK}`));
sc('g2_fade', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W);
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' }));
  W.add(W.piece([250, 420, 110, 74], W.PIC.sq, { cls: 'wc3-ghost' }));
  ${DOCK}`));
sc('g3_ask', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W);
  W.add(W.piece([70, 290, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' }));
  W.add(W.question(84));
  ${DOCK}`));
sc('g4_continue', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W);
  W.add(W.scan([40, 140, 310, 300], { a: .9 }));
  W.add(W.piece([70, 290, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' }));
  W.add(W.pill(84, 'Point at the wall to find it again', 'scan'));
  ${DOCK}`));
sc('g5_found', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.ghosts([[70, 290, 250, 166, .2], [70, 230, 250, 166, .35]], W.PIC.proc));
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc));
  W.add(W.piece([250, 420, 110, 74], W.PIC.sq, { st: 'opacity:.6' }));
  ${DOCK}`));
sc('g6_screen', body(`W.reset(); W.pan(0); W.worldOpacity('0');
  W.add('<div class="wc2-abs wc2-blur" style="background-image:url(' + W.PIC.proc + ')"></div>');
  W.add(W.head('The royal procession', 'Photo · 1662', { noWall: false }));
  W.add(W.piece([10, 150, 370, 246], W.PIC.proc));
  ${DOCK}`));

// ---------- h · the wall really lost, the page ON the wall (the card on the wall / On tap panel) ----------
const CARD = (x, y, o) => `W.add('<div class="wc2-abs" style="left:${x}px;top:${y}px;width:230px;height:250px;${o || ''}">' + W.C('panel', { kind: 'glass', bare: true, html: '<div style="height:120px;background:url(' + W.PIC.hero + ') center/cover;border-radius:var(--ts-radius-l) var(--ts-radius-l) 0 0"></div><div style="padding:10px 14px"><small style="font:600 11px/1.2 var(--ts-font-body);letter-spacing:.08em;color:var(--ts-ink-2)">LISBON · 1500 TO 1755</small><b style="display:block;font:700 19px/1.2 var(--ts-font-display);margin:4px 0">Ribeira Palace</b><p style="margin:0;font-size:13px;line-height:1.35">The royal library was one of the great collections of Europe.</p></div>' }) + '</div>');`;
sc('h1_card', body(`W.reset(); W.pan(0); W.worldOpacity('1');
  ${CARD(140, 150)}
  W.add('<svg class="wc2-svg" viewBox="0 0 390 844"><path class="ink ink--solid" d="M88,520 C100,470 130,430 150,400" style="stroke:var(--ts-ink-2);stroke-width:2"/></svg>');`));
sc('h2_frozen', body(`W.reset(); W.pan(0); W.worldOpacity('0');
  ${CARD(140, 150, 'box-shadow:var(--ts-elevation-3)')}`));
sc('h3_ask', body(`W.reset(); W.pan(0); W.worldOpacity('0');
  ${CARD(80, 330, 'box-shadow:var(--ts-elevation-3)')}
  W.add(W.question(70));`));

// ---------- i · Float crowding: pieces with no spot, little room (phone portrait, dock high) ----------
const FL = "W.add(W.head('The Ribeira Palace', 'About'));";
const ABOUT = "W.add(W.dock(470, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 292 })); W.add(W.ibar(3, 2));";
sc('i1_one', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); ${FL}
  W.add(W.piece([110, 150, 170, 113], W.PIC.proc));
  W.add(W.fold(195, 263));
  ${ABOUT}`));
sc('i2_shrink', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); ${FL}
  W.add(W.piece([16, 110, 120, 80], W.PIC.proc)); W.add(W.fold(76, 190));
  W.add(W.piece([254, 110, 120, 80], W.PIC.sq)); W.add(W.fold(314, 190));
  W.add(W.piece([135, 250, 120, 80], W.PIC.tw)); W.add(W.fold(195, 330));
  ${ABOUT}`));
sc('i3_overlap', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); ${FL}
  W.add(W.piece([16, 120, 150, 100], W.PIC.proc));
  W.add(W.piece([80, 170, 150, 100], W.PIC.sq, { st: 'box-shadow:var(--ts-elevation-3)' }));
  W.add(W.piece([150, 230, 170, 113], W.PIC.tw, { st: 'box-shadow:var(--ts-elevation-3)' })); W.add(W.fold(235, 343));
  W.add(W.dock(400, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 362 })); W.add(W.ibar(3, 2));`));
sc('i4_return', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); ${FL}
  W.add(W.ghosts([[60, 300, 90, 60, .25, -6], [40, 230, 120, 80, .45, -3]], W.PIC.proc));
  W.add(W.piece([120, 130, 150, 100], W.PIC.sq));
  W.add(W.piece([200, 240, 170, 113], W.PIC.tw)); W.add(W.fold(285, 353));
  W.add(W.dock(400, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 362 })); W.add(W.ibar(3, 2));`));
sc('i5_tiny', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); ${FL}
  W.add(W.piece([30, 300, 64, 42], W.PIC.proc)); W.add(W.piece([160, 300, 64, 42], W.PIC.sq)); W.add(W.piece([290, 300, 64, 42], W.PIC.tw));
  W.add(W.dock(400, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 362 })); W.add(W.ibar(3, 2));`));

// ---------- j · scale and rotate: the visit fits by itself; a game may ask the visitor ----------
sc('j1_visit', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([100, 330, 190, 126], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  ${DOCK}`));
sc('j2_game', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W, { title: 'Put it in place', line: 'Game · hard: size and turn are yours' });
  W.add(W.piece([150, 400, 130, 86], W.PIC.proc, { st: 'transform:rotate(-14deg);box-shadow:var(--ts-elevation-3)' }));
  W.add(W.twist([150, 470], [290, 410]));
  W.add(W.ibar(1, 0));`));

module.exports = S;
