// U-WC2-STUDY4 scenes: each fn runs in the Lab page (LAB.run) with W = window.WC2 (../wc2/inject.js + ../wc2b/inject2.js +
// ../wc2c/inject3.js + inject4.js). Premium light, phone portrait. The spot S = [70,170,250,166] with the camera at its start.
// Ids: m manipulation (move, size, turn, depth, ghost, close) · o options of m · p the visitor's figure · n the wall plan (minimap) ·
// q the lost wall's question and «wall found» · s several pieces + the free camera area · z the final integrated screens.
const S = [];
const sc = (id, fn, o) => S.push(Object.assign({ id, fn }, o || {}));
const body = s => new Function('W', s);
const DOCK = "W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 142 })); W.add(W.ibar(1, 0));";
const DOCKLOW = "W.add(W.dock(668, 'Photo · 1662', 'The royal procession', '', { h: 94 })); W.add(W.ibar(1, 0));";
const BASE = "W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W);";

// ---------- m · full manipulation of a piece (recommended set) ----------
sc('m1_select', body(`${BASE}
  W.add(W.pose([70, 170, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.xbtn([70, 170, 250, 166]));
  W.add(W.bar([70, 170, 250, 166], W.CMD4));
  ${DOCK}`));
sc('m2_move', body(`${BASE}
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.pose([120, 380, 200, 133], W.PIC.proc, { lift: true }));
  W.add(W.arrow3d([210, 372], [196, 300]));
  W.add(W.touch(230, 450));
  W.add(W.note(150, 525, '1 dedo: mover ao longo da parede'));
  ${DOCK}`));
sc('m3_pinch', body(`${BASE}
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.pose([70, 190, 250, 166], W.PIC.proc, { s: 1.32, lift: true }));
  W.add(W.xbtn(W.rs([70, 190, 250, 166], 1.32)));
  W.add(W.fit(W.rs([70, 190, 250, 166], 1.32)));
  W.add(W.touch(60, 180)); W.add(W.touch(330, 380));
  W.add(W.note(155, 410, 'pinça: 1,3× · limites 0,25×–4×'));
  ${DOCK}`));
sc('m4_tilt', body(`${BASE}
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.pose([70, 190, 250, 166], W.PIC.proc, { ry: 38, depth: 22, lift: true }));
  W.add(W.drag2([150, 420], [150, 480], [90, 0], [[195, 130], [195, 400]]));
  W.add(W.note(196, 140, 'eixo ⟂ ao arrasto, pelo centro'));
  W.add(W.note(150, 512, '2 dedos → ≈ 15° por cm, inércia'));
  ${DOCK}`));
sc('m5_twist', body(`${BASE}
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.pose([70, 190, 250, 166], W.PIC.proc, { rz: -18, lift: true }));
  W.add(W.twist([90, 430], [300, 210]));
  W.add(W.note(120, 470, 'rodar 2 dedos: no plano · íman a 0° e 90°'));
  ${DOCK}`));
sc('m6_adjust', body(`${BASE}
  W.add(W.pose([90, 200, 210, 140], W.PIC.proc, { lift: true }));
  W.add(W.gizmo([90, 200, 210, 140], { on: 'z' }));
  W.add(W.bar([90, 200, 210, 140], W.CMD4on));
  W.add(W.touch(60, 404));
  W.add(W.note(40, 440, '«Ajustar»: 1 polegar chega'));
  ${DOCK}`));
sc('m7_depth', body(`${BASE}
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.pose([80, 210, 210, 140], W.PIC.proc, { s: 1.22, depth: 60, lift: true }));
  W.add(W.gizmo(W.rs([80, 210, 210, 140], 1.22), { on: 'z' }));
  W.add(W.note(30, 468, '60 cm à frente da parede · sombra na parede'));
  ${DOCK}`));
sc('m8_ghost', body(`${BASE}
  W.add(W.pose([110, 230, 170, 113], W.PIC.proc, { ghost: true }));
  W.add(W.xbtn([110, 230, 170, 113]));
  W.add(W.note(96, 356, 'atrás da parede: fantasma (~45 %)'));
  ${DOCK}`));
sc('m9_side', body(`W.reset(); W.pan(0); camTurn(-32, 0, 0); W.worldOpacity('.8'); W.STD(W);
  W.add(W.pose([150, 190, 220, 146], W.PIC.proc, { ry: -40, depth: 34, lift: true }));
  W.add(W.note(120, 380, 'andou para o lado: a peça está 40 cm à frente'));
  ${DOCK}`));
sc('m10_between', body(`W.reset(); W.pan(0); W.worldOpacity('.55'); W.STD(W);
  W.add(W.pose([20, 130, 350, 233], W.PIC.proc, { back: true, flip: true, ry: 8 }));
  W.add(W.note(70, 380, 'entre a peça e a parede: vê-se o verso'));
  ${DOCK}`));
sc('m11_close', body(`${BASE}
  W.add(W.ghosts([[110, 470, 120, 80, .2, -6], [100, 330, 170, 113, .4, -3]], W.PIC.proc));
  W.add(W.touch(78, 178));
  W.add(W.note(96, 170, '✕: sai do mundo, a doca fica'));
  ${DOCK}`));
sc('m12_reopen', body(`${BASE}
  W.add(W.pose([70, 170, 250, 166], W.PIC.proc));
  W.add(W.touch(105, 803));
  W.add(W.note(120, 590, 'tocar na peça da doca: volta ao mundo'));
  ${DOCK}`));

// ---------- o · options of the manipulation ----------
sc('o1_rings', body(`${BASE}
  W.add(W.pose([90, 200, 210, 140], W.PIC.proc, { lift: true }));
  W.add(W.rings([90, 200, 210, 140]));
  ${DOCK}`));
sc('o2_twistonly', body(`${BASE}
  W.add(W.pose([70, 190, 250, 166], W.PIC.proc, { rz: -14, lift: true }));
  W.add(W.twist([90, 430], [300, 210]));
  ${DOCK}`));
sc('o3_walk', body(`${BASE}
  W.add(W.pose([80, 210, 210, 140], W.PIC.proc, { s: 1.15, depth: 40, lift: true }));
  W.add(W.touch(195, 290));
  W.add(W.pill(84, 'Hold it and walk', 'phone'));
  ${DOCK}`));
sc('o4_slider', body(`${BASE}
  W.add(W.pose([80, 210, 210, 140], W.PIC.proc, { s: 1.15, depth: 40, lift: true }));
  W.add('<div class="wc2-abs" style="left:96px;top:420px;width:200px">' + W.C('slider', { value: .6, label: 'Depth' }) + '</div>');
  ${DOCK}`));
sc('o5_bar8', body(`${BASE}
  W.add(W.pose([70, 170, 250, 166], W.PIC.proc));
  W.add(W.bar([70, 170, 250, 166], W.CMD8));
  ${DOCK}`));
sc('o6_x_always', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.add(W.head('The Ribeira Palace', 'About'));
  [[20, 120, 150, 100], [210, 140, 150, 100], [110, 280, 170, 113]].forEach(function (r, i) { W.add(W.pose(r, [W.PIC.proc, W.PIC.sq, W.PIC.tw][i])); W.add(W.xbtn(r)); });
  W.add(W.dock(470, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 292 })); W.add(W.ibar(3, 2));`));

// ---------- p · the visitor's position: a 3D figure on a floor arrow, bottom centre of the camera area ----------
const PILL = "W.add(W.pill(84, 'Move this way', 'user'));";
sc('p1_back', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.walker(195, 568, 90)); ${DOCK}`));
sc('p2_closer', body(`${BASE} W.add(W.pose([110, 200, 170, 113], W.PIC.proc)); W.add(W.fold(195, 313)); ${PILL}
  W.add(W.walker(195, 568, -90)); ${DOCK}`));
sc('p3_left', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.walker(195, 568, 180)); ${DOCK}`));
sc('p4_diag', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.walker(195, 568, 45)); ${DOCK}`));
sc('p5_ok', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336));
  W.add(W.walker(195, 568, null, { ok: true, pa: .7 })); ${DOCK}`));
sc('p6_pulse', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.walker(195, 568, 90, { a: .55, pa: .1 })); ${DOCK}`));
sc('p7_home', function (W) { W.reset({ lab: true }); W.add(W.walker(195, 700, 90)); W.add(W.pill(108, 'Move this way', 'user')); }, { pre: function () { WC2.pan(0); renderAll(false); } });
// options: footsteps only · a ring on the real floor ahead · today's 2D person chevron
sc('p8_steps', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.walker(195, 586, 90, { steps: true, noFig: true })); ${DOCK}`));
sc('p9_floor', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.floorSpot(250, 470, .9)); W.add(W.note(205, 500, 'stand here')); ${DOCK}`));
sc('p10_today', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${PILL}
  W.add(W.tag('b', [195, 356], 'user')); ${DOCK}`));

// ---------- n · the wall plan (minimap): only when the wall is known and the visitor points away ----------
const AWAY = "W.reset(); W.pan(0); camTurn(70, 0, 0); W.worldOpacity('0'); W.STD(W); W.add(W.glow3('l', 250)); W.add(W.pose([14, 200, 170, 113], W.PIC.proc, { lift: true })); W.add(W.tag('l', [34, 256], 'phone'));";
sc('n1_away', body(`${AWAY} W.add(W.plan(84, [56, 70], 75)); ${DOCK}`));
sc('n2_back', body(`W.reset(); W.pan(260); W.worldOpacity('.8'); W.STD(W); W.add(W.pose([14, 200, 170, 113], W.PIC.proc, { lift: true })); W.add(W.tag('l', [34, 256], 'phone'));
  W.add('<div style="opacity:.45">' + W.plan(84, [56, 70], 30) + '</div>'); ${DOCK}`));
sc('n3_lost', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W); W.add(W.pose([70, 290, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' })); W.add(W.ask(84)); ${DOCK}`));
sc('n4_radar', body(`${AWAY} W.add(W.plan(84, [50, 62], 0, { rot: -75, ringed: true })); ${DOCK}`));
sc('n5_arc', body(`${AWAY} W.add(W.arc(195, 568, 200)); W.add(W.walker(195, 568, null, { pa: 0 })); ${DOCK}`));

// ---------- q · the lost wall's question and «wall found» ----------
sc('q1_ask', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W); W.add(W.pose([70, 330, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' })); W.add(W.ask(84)); ${DOCK}`));
sc('q2_cont', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W); W.add(W.scan([40, 140, 310, 300], { a: .9 })); W.add(W.pose([70, 300, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' }));
  W.add(W.pill(84, 'Point at the wall to see everything again', 'scan')); ${DOCK}`));
sc('q3_found', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.STD(W); W.add(W.scan([28, 140, 334, 250], { a: .55 }));
  W.add(W.pose([70, 170, 250, 166], W.PIC.proc, { corners: true })); W.add(W.found(84)); ${DOCK}`));
sc('q4_after', body(`${BASE} W.add(W.pose([70, 170, 250, 166], W.PIC.proc)); W.add(W.fold(195, 336)); ${DOCK}`));
sc('q5_home', function (W) { W.reset({ lab: true }); W.add(W.found(108)); W.add(W.scan([10, 120, 370, 560], { a: .45 })); }, { pre: function () { WC2.pan(0); renderAll(false); } });
// options: answers stacked (today, U-WC2-3) · the old words (the question as the message)
sc('q6_tiles', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W); W.add(W.pose([70, 330, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' })); W.add(W.ask(84, { tiles: true })); ${DOCK}`));
sc('q7_old', body(`W.reset(); W.pan(0); W.worldOpacity('0'); W.STD(W); W.add(W.pose([70, 300, 250, 166], W.PIC.proc, { cls: 'wc3-frozen' })); W.add(W.question(84)); ${DOCK}`));

// ---------- s · several pieces: overlap by default, a grid that adapts; the free camera area ----------
const AB = "W.reset(); W.pan(0); W.worldOpacity('.8'); W.add(W.head('The Ribeira Palace', 'About'));";
const ABDOCK = "W.add(W.dock(470, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 292 })); W.add(W.ibar(3, 2));";
sc('s1_two', body(`${AB}
  W.add(W.pose([24, 170, 186, 124], W.PIC.proc));
  W.add(W.pose([190, 196, 186, 124], W.PIC.sq, { depth: 10, lift: true })); W.add(W.fold(283, 320));
  W.add(W.note(150, 340, 'a mais nova 10 cm à frente, tapa ~10 %'));
  ${ABDOCK}`));
sc('s2_three', body(`${AB}
  W.add(W.pose([24, 96, 180, 120], W.PIC.proc));
  W.add(W.pose([186, 112, 180, 120], W.PIC.sq, { depth: 8 }));
  W.add(W.pose([104, 220, 186, 124], W.PIC.tw, { depth: 16, lift: true })); W.add(W.fold(197, 344));
  ${ABDOCK}`));
sc('s3_tight', body(`W.reset(); W.pan(0); W.worldOpacity('.8'); W.add(W.head('The Ribeira Palace', 'About'));
  W.add(W.pose([16, 96, 170, 113], W.PIC.proc)); W.add(W.pose([118, 96, 170, 113], W.PIC.sq, { depth: 6 })); W.add(W.pose([204, 112, 170, 113], W.PIC.tw, { depth: 12 }));
  W.add(W.pose([110, 170, 170, 113], W.PIC.g1, { depth: 18, lift: true }));
  W.add(W.note(110, 292, 'pouco espaço: até 50 % tapado'));
  W.add(W.dock(330, 'About', 'The Ribeira Palace', '<p>In 1662 the royal procession crossed the square on its way to the chapel.</p>', { h: 432 })); W.add(W.ibar(4, 2));`));
sc('s4_snapped', body(`${BASE}
  W.add(W.pose([70, 170, 250, 166], W.PIC.proc));
  W.add(W.pose([8, 352, 140, 93], W.PIC.sq, { depth: 10, lift: true }));
  W.add(W.pose([242, 352, 140, 93], W.PIC.tw, { depth: 10, lift: true }));
  W.add(W.note(96, 460, 'encaixada fica; as outras à volta, à frente'));
  ${DOCK}`));
sc('s5_cascade', body(`${AB}
  W.add(W.pose([16, 120, 150, 100], W.PIC.proc)); W.add(W.pose([80, 170, 150, 100], W.PIC.sq, { lift: true })); W.add(W.pose([150, 230, 170, 113], W.PIC.tw, { lift: true }));
  ${ABDOCK}`));
sc('s6_fan', body(`${AB}
  W.add(W.pose([10, 200, 140, 93], W.PIC.proc, { rz: -8 })); W.add(W.pose([125, 188, 140, 93], W.PIC.sq, { lift: true })); W.add(W.pose([240, 200, 140, 93], W.PIC.tw, { rz: 8, lift: true }));
  ${ABDOCK}`));
// the free camera area: chevrons at its edge, not at the screen's (the search bar, the open dock, the nav bar are outside it)
sc('s7_area', function (W) { W.reset({ lab: true });
  W.add(W.area([8, 132, 374, 594], 'área livre da câmara'));
  W.add('<div style="position:absolute;left:0;right:0;top:132px;height:300px">' + W.glow3('t', 195) + '</div>');
  W.add(W.pose([110, 158, 170, 113], W.PIC.proc, { lift: true }));
  W.add(W.tagAt([195, 172], -90, 'phone'));
  W.add(W.pose([230, 600, 140, 93], W.PIC.sq, { lift: true }));
}, { pre: function () { WC2.pan(0); renderAll(false); } });
sc('s8_today', function (W) { W.reset({ lab: true });
  W.add(W.tag('t', [300, 34], 'phone')); W.add(W.tag('t', [345, 34], 'user'));
  W.add(W.pose([230, 740, 140, 93], W.PIC.sq, { lift: true }));
  W.add(W.red([280, 14, 106, 44])); W.add(W.red([226, 736, 148, 100]));
}, { pre: function () { WC2.pan(0); renderAll(false); } });
// any device: the same rule in the free area's points (schematic: phone portrait, phone landscape, tablet)
sc('s9_formats', body(`W.reset(); W.pan(0); W.worldOpacity('.35');
  var box = function (x, y, w, h, t, rects) { var s = '<div class="wc2-abs" style="left:' + x + 'px;top:' + y + 'px;width:' + w + 'px;height:' + h + 'px">' + W.C('panel', { kind: 'glass', bare: true, html: '' }) + '</div>';
    s += W.area([x + 6, y + 18, w - 12, h - 24], t); rects.forEach(function (r, i) { s += W.pose([x + r[0], y + r[1], r[2], r[3]], [W.PIC.proc, W.PIC.sq, W.PIC.tw, W.PIC.g1][i], { lift: i === rects.length - 1 }); }); return s; };
  W.add(box(14, 30, 170, 330, 'telemóvel ao alto', [[14, 60, 100, 66], [62, 78, 100, 66], [30, 160, 110, 73]]));
  W.add(box(200, 30, 176, 100, 'telemóvel deitado', [[12, 34, 58, 39], [62, 42, 58, 39], [112, 34, 58, 39]]));
  W.add(box(200, 150, 176, 210, 'tablet ao alto', [[14, 40, 78, 52], [84, 40, 78, 52], [14, 106, 78, 52], [84, 112, 78, 52]]));
  W.add(box(14, 380, 362, 230, 'tablet deitado', [[24, 50, 100, 66], [124, 50, 100, 66], [224, 50, 100, 66], [124, 130, 100, 66]]));
  W.add(W.note(30, 630, 'uma regra pela área livre (pontos), nunca por aparelho'));`));

// ---------- z · the final integrated screens ----------
sc('z1_final', body(`${BASE}
  W.add(W.pose([70, 170, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.xbtn([70, 170, 250, 166]));
  W.add(W.bar([70, 170, 250, 166], W.CMD4));
  W.add(W.pose([250, 420, 120, 80], W.PIC.sq, { depth: 10, lift: true }));
  ${PILL} W.add(W.walker(195, 568, 90));
  ${DOCK}`));
sc('z2_final_away', body(`${AWAY} W.add(W.plan(84, [56, 70], 75)); W.add(W.walker(195, 568, 90)); ${DOCK}`));

module.exports = S;
