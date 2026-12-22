// U-WC2-STUDY2 scenes: each fn runs in the Lab page (LAB.run) with W = window.WC2 (../wc2/inject.js + inject2.js) and k = the look.
// Ids: b1 spot off screen (phone tag) · b2 visitor position (person tag) · b3 the arrow · b4 the world command bar · b5 the question.
const S = [];
const sc = (id, fn, o) => S.push(Object.assign({ id, fn }, o || {}));
const L4 = ['pl', 'pd', 'yl', 'yd'];

// ---------- 1 · the spot off screen: the piece at the nearest side + phone tag on its edge + glow + slow pulse ----------
sc('b1_one', function (W, k) {
  W.reset(); W.worldOpacity('.8'); W.accent(k);
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.glow('r', 383));
  W.add(W.piece([196, 330, 160, 106], W.PIC.proc, { st: 'transform:rotate(-2deg)' }));
  W.add(W.tag('r', [356, 383], 'phone'));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
}, { looks: L4 });
sc('b1_two', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The square in 1662', 'Two photos on the wall'));
  W.add(W.glow('r', 280)); W.add(W.glow('l', 496));
  W.add(W.piece([196, 228, 160, 104], W.PIC.proc, { st: 'transform:rotate(-2deg)' }));
  W.add(W.tag('r', [356, 280], 'phone'));
  W.add(W.piece([34, 450, 140, 92], W.PIC.sq, { st: 'transform:rotate(2deg)' }));
  W.add(W.tag('l', [34, 496], 'phone'));
  W.add(W.dock(620, 'Gallery · 2 of 6', 'The square in 1662', '', { h: 142 }));
  W.add(W.ibar(2, 1));
});
const pulse = (id, a, s) => sc(id, new Function('W', `
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.glow('r', 383, {a:${a}}));
  W.add(W.piece([196, 330, 160, 106], W.PIC.proc, { st: 'transform:rotate(-2deg)' }));
  W.add(W.tag('r', [356, 383], 'phone', {a:${a}, s:${s}}));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));`));
pulse('b1_p1', .45, 1); pulse('b1_p2', 1, 1.12); pulse('b1_p3', .45, 1);
// option B: today's chevron (EdgeIndicatorView, no icon) at the screen's edge
sc('b1_optB', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([60, 300, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.edge('r', 370, 353, 'squeeze'));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
});
// option C: two pieces, the tags on the screen's edge (not on their piece)
sc('b1_optC', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The square in 1662', 'Two photos on the wall'));
  W.add(W.glow('r', 420)); W.add(W.glow('l', 420));
  W.add(W.piece([150, 228, 160, 104], W.PIC.proc, { st: 'transform:rotate(-2deg)' }));
  W.add(W.piece([80, 450, 140, 92], W.PIC.sq, { st: 'transform:rotate(2deg)' }));
  W.add(W.tag('r', [356, 420], 'phone')); W.add(W.tag('l', [34, 420], 'phone'));
  W.add(W.dock(620, 'Gallery · 2 of 6', 'The square in 1662', '', { h: 142 }));
  W.add(W.ibar(2, 1));
});

// ---------- 2 · visitor position: the same tag with a person («walk here») ----------
sc('b2_back', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([-60, 110, 510, 340], W.PIC.proc, { corners: true }));
  W.add(W.tag('b', [195, 560], 'user'));
  W.add(W.lbl(222, 560, 'Step back', null));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
});
sc('b2_closer', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([150, 250, 90, 60], W.PIC.proc, { corners: true }));
  W.add(W.tag('t', [195, 120], 'user'));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
});
sc('b2_left', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.glow('l', 300));
  W.add(W.piece([-120, 200, 300, 200], W.PIC.proc, { corners: true }));
  W.add(W.tag('l', [34, 300], 'user'));
  W.add(W.lbl(62, 300, 'A step to the left', null));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
});
// both together: the spot is off screen to the right AND the visitor should walk right; the two tags on the same side, apart
sc('b2_both', function (W, k) {
  W.reset(); W.worldOpacity('.8'); W.accent(k);
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.glow('r', 400));
  W.add(W.piece([196, 330, 160, 106], W.PIC.proc, { st: 'transform:rotate(-2deg)' }));
  W.add(W.tag('r', [356, 383], 'phone'));
  W.add(W.tag('r', [356, 476], 'user'));
  W.add(W.lbl(320, 476, 'Walk this way', null, true));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
}, { looks: L4 });
// the first time: Azu explains the person tag (a tour step)
sc('b2_tour', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([-120, 200, 300, 200], W.PIC.proc, { corners: true }));
  W.add(W.tag('l', [34, 300], 'user'));
  W.add('<div class="wc2-abs" style="left:70px;right:14px;top:420px">' + W.C('bubble', { text: 'When you see this little walker, take a step that way: the picture will fit.', surface: 'glass', tail: 'down' }) + '</div>');
  W.add(W.ibar(1, 0));
});

// ---------- 3 · the arrow, only when the visitor carries the piece ----------
const carry = (id, draw) => sc(id, new Function('W', `
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([150, 470, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg);box-shadow:var(--ts-elevation-3)' }));
  W.add(${draw});
  W.add(W.touch(236, 540));
  W.add(W.dock(640, 'Photo · 1662', 'The royal procession', '', { h: 122 }));
  W.add(W.ibar(1, 0));`));
carry('b3_soft', "W.arrow3d([222, 462], [196, 330])");
carry('b3_solid', "W.arrow3d([222, 462], [196, 330], {solid:true})");
carry('b3_beads', "W.beads([222, 462], [196, 300])");
carry('b3_today', "W.arrow([228, 462], [196, 345])");

// ---------- 4 · the command bar in the world: width = the piece's, clamped [min for the buttons, 90 % of the screen] ----------
const bar = (id, r, o, dock) => sc(id, new Function('W', `
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece(${JSON.stringify(r)}, W.PIC.proc, { corners: true }));
  W.add(W.bar(${JSON.stringify(r)}, W.CMDS, ${JSON.stringify(o)}));
  W.add(W.dock(${dock}, 'Photo · 1662', 'The royal procession', '<p>The painter stood where the square opens today.</p>', { h: ${844 - 82 - dock} }));
  W.add(W.ibar(1, 0));`));
bar('b4_tiny', [165, 260, 60, 40], { dim: 'min · the buttons fit' }, 560);
bar('b4_normal', [70, 150, 250, 166], { dim: '= the piece' }, 560);
bar('b4_huge', [-40, 70, 470, 620], { vb: 640, dim: '90 % · up inside the piece' }, 640);
bar('b4_edge', [248, 220, 130, 86], { dim: 'min, kept on screen' }, 560);

// ---------- 5 · the question, only when the wall is really lost (nothing fades before it) ----------
sc('b5_question', function (W, k) {
  W.reset(); W.worldOpacity('0'); W.accent(k);
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 290, 250, 166], W.PIC.proc));
  W.add('<div class="wc2-abs" style="left:12px;right:12px;top:84px">' + W.C('message', { form: 'banner', icon: 'scan', stack: true, text: 'We lost the wall.', sub: 'Point at the wall to find it again, or see it all on screen.', actions: [{ label: 'See it on screen', kind: 'tonal', icon: 'onScreen' }, { label: 'Continue on the wall', kind: 'main', icon: 'onWall' }] }) + '</div>');
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 202 }));
  W.add(W.ibar(1, 0));
}, { looks: L4 });
sc('b5_optB', function (W) {
  W.reset(); W.worldOpacity('0');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 330, 250, 166], W.PIC.proc));
  W.add('<div class="wc2-abs wc2b-tiles" style="left:12px;right:12px;top:84px">' + W.C('message', { form: 'banner', icon: 'scan', stack: true, text: 'We lost the wall.', sub: 'Point at the wall to find it again, or see it all on screen.', actions: [{ label: 'See it on screen', kind: 'tonal', icon: 'onScreen' }, { label: 'Continue on the wall', kind: 'main', icon: 'onWall' }] }) + '</div>');
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 202 }));
  W.add(W.ibar(1, 0));
});

module.exports = S;
