// U-WC2-STUDY scenes: each fn runs in the Lab page (LAB.run) with W = window.WC2 (inject.js) and k = the look key.
// Ids: s1 states of the place · s2 arrival with the aids · p3 the world page per kind · s4 visitor position · s5 wall lost ·
// s6 Full background · s7 printer · s8 inert wall · s9 Playful ring. Editor prints: editor.js.
const S = [];
const sc = (id, fn, o) => S.push(Object.assign({ id, fn }, o || {}));
const L4 = ['pl', 'pd', 'yl', 'yd'];

// the world page's common parts (photo), used by several scenes: fn text is inlined, so each scene draws its own
// ---------- 3 · the world page, the same for every kind; only the verb changes ----------
sc('p3_photo', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([70, 150, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.cmds([95, 316, 200, 56], [{ icon: 'eye' }, '|', 'sparkles', { icon: 'toWall', kind: 'cta' }, 'expand']));
  W.add(W.dock(470, 'Photo · 1662', 'The royal procession crosses the square', '<p>The painter stood where the square opens today: the procession crosses it on its way to the chapel.</p>'));
  W.add(W.ibar(1, 0));
}, { looks: L4 });
sc('p3_video', function (W) {
  W.reset({ markers: false });
  W.add(W.head('From the square to the castle', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([40, 140, 310, 176], W.PIC.sq, { corners: true, html: '<div style="position:absolute;left:0;right:0;bottom:0">' + W.C('progress', { form: 'bar', v: .38 }) + '</div>' }));
  W.add(W.cmds([45, 316, 300, 56], ['back10', { icon: 'pause' }, 'fwd10', 'lines', '|', 'sparkles', { icon: 'toWall', kind: 'cta' }, 'expand']));
  W.add(W.dock(470, 'Video · 0:55', 'From the square to the castle', '<p>The camera follows the old road from the palace square up to the castle.</p>'));
  W.add(W.ibar(2, 1));
});
sc('p3_3d', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The palace in 3D', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.ring([130, 282, 130, 40]));
  W.add(W.piece([105, 100, 180, 200], W.PIC.arch, { st: 'background-size:contain;background-repeat:no-repeat;box-shadow:none;border-radius:0' }));
  W.add(W.cmds([85, 336, 220, 56], ['turn', 'play', '|', 'sparkles', { icon: 'toWall', kind: 'cta' }, 'expand']));
  W.add(W.dock(470, '3D model · c. 1700', 'The Ribeira Palace', '<p>Turn it with one finger; pinch to see it closer. It floats over its ring, near its place.</p>'));
  W.add(W.ibar(3, 2));
});
sc('p3_360', function (W) {
  W.reset({ markers: false });
  W.add(W.head('Inside the chapel', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([75, 130, 240, 190], W.PIC.pano, { corners: true, st: 'border-radius:120px 120px var(--ts-radius-s) var(--ts-radius-s);background-size:260%;background-position:40% 50%' }));
  W.add(W.cmds([95, 320, 200, 56], ['compass', '|', 'sparkles', { icon: 'toWall', kind: 'cta' }, 'ar']));
  W.add(W.dock(470, '360° · today', 'Inside the chapel', '<p>A window into the room: turn the phone to look around. Step in to stand in the middle.</p>'));
  W.add(W.ibar(4, 3));
});
sc('p3_thennow', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The square, then and now', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([45, 150, 300, 168], W.PIC.hero, { corners: true, html: '<div data-nolabel="1" style="position:absolute;left:0;top:0;bottom:0;width:52%;background:url(' + W.PIC.proc + ') left center/300px 168px;border-radius:var(--ts-radius-s) 0 0 var(--ts-radius-s)"></div><div style="position:absolute;left:52%;top:0;bottom:0;width:3px;margin-left:-1.5px;background:var(--ts-on-scrim);box-shadow:0 0 0 1px var(--ts-ink-3)"></div><div style="position:absolute;left:52%;top:50%;margin:-20px 0 0 -20px">' + W.ib('compare', { size: 's' }) + '</div>' }));
  W.add(W.cmds([95, 318, 200, 56], ['compare', '|', 'sparkles', { icon: 'toWall', kind: 'cta' }, 'expand']));
  W.add(W.dock(470, 'Then and now · 1662 · 2026', 'The square, then and now', '<p>Drag the line: the palace stood where the arcades are today.</p>'));
  W.add(W.ibar(5, 0));
});
sc('p3_anim', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The square comes alive', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([0, 110, 390, 300], W.PIC.rebuild, { st: 'border-radius:0;opacity:.88;-webkit-mask-image:radial-gradient(closest-side,#000 70%,transparent);mask-image:radial-gradient(closest-side,#000 70%,transparent);box-shadow:none' }));
  W.add(W.cmds([95, 380, 200, 56], ['pause', 'again', '|', { icon: 'toWall', kind: 'cta' }, 'expand']));
  W.add(W.dock(470, 'Animation · 1758', 'Rebuilding after the earthquake', '<p>Over the tiles: the new square rises where the old one fell.</p>'));
  W.add(W.ibar(6, 1));
});
// option B: the commands inside the dock (not a tab under the piece)
sc('p3_optB', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([70, 150, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.dock(470, 'Photo · 1662', 'The royal procession crosses the square', '<div style="display:flex;gap:8px;margin:2px 0 10px">' + ['eye', 'sparkles'].map(i => W.ib(i, { size: 's' })).join('') + W.ib('toWall', { size: 's', kind: 'cta' }) + W.ib('expand', { size: 's' }) + '</div><p>The painter stood where the square opens today.</p>'));
  W.add(W.ibar(1, 0));
});

// ---------- 1 · states of the place (a strip of 6) ----------
sc('s1a_rest', function (W) { W.reset({ lab: true }); W.cap('1 · Repouso'); });
sc('s1b_ontap', function (W) { W.reset({ lab: true }); appTapDemo(0); W.cap('2 · On tap'); }, { wait: 1600 });
sc('s1c_inside', function (W) {
  W.reset(); W.worldOpacity('.35');
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([70, 150, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.cmds([95, 316, 200, 56], [{ icon: 'eye' }, '|', 'sparkles', { icon: 'toWall', kind: 'cta' }, 'expand']));
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>Other places step back (faded); this one is chosen.</p>', { h: 202 }));
  W.add(W.ibar(1, 0)); W.cap('3 · Dentro (página no mundo)');
});
sc('s1d_placing', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([150, 470, 150, 100], W.PIC.proc, { st: 'transform:rotate(-4deg)' }));
  W.add(W.arrow([225, 470], [195, 345]));
  W.add(W.notap(20, 410, 'markers: no tap'));
  W.add(W.ibar(1, 0)); W.cap('4 · A pousar (marcadores inertes)');
});
sc('s1e_anim', function (W) {
  W.reset({ markers: false });
  W.add(W.piece([0, 90, 390, 520], W.PIC.rebuild, { st: 'border-radius:0;opacity:.92;-webkit-mask-image:radial-gradient(closest-side,#000 75%,transparent);mask-image:radial-gradient(closest-side,#000 75%,transparent);box-shadow:none' }));
  W.add(W.head('The square comes alive', 'Animation · 1758'));
  W.add(W.ibar(6, 1)); W.cap('5 · Parede a animar (marcadores escondidos)');
});
sc('s1f_lost', function (W) {
  W.reset(); W.worldOpacity('.15');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 150, 250, 166], W.PIC.proc, { st: 'opacity:.25' }));
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>The dock stays; the pieces on the wall fade (300 ms) and stay anchored.</p>', { h: 202 }));
  W.add(W.ibar(1, 0)); W.cap('6 · Fora ≥ 1 s (esvai, a doca fica)');
});

// ---------- 2 · arrival with the aids ----------
sc('s2a_fly', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.ghosts([[160, 560, 120, 80, .3, -8], [140, 470, 150, 100, .55, -5]], W.PIC.proc));
  W.add(W.piece([115, 360, 180, 120], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0)); W.cap('a · voa da doca (400 ms, rasto)');
});
sc('s2b_target', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([150, 440, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.arrow([228, 440], [195, 345]));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
}, { looks: L4 });
sc('s2c_edge', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([60, 300, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.edge('r', 370, 300, 'edge'));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0)); W.cap('c · sítio fora do ecrã: guia de borda');
});
sc('s2d_magnet', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([82, 186, 244, 162], W.PIC.proc, { st: 'transform:rotate(-2deg)' }));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0)); W.cap('d · a < 5 cm e < 5°: o íman puxa');
});
sc('s2e_snapped', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 170, 250, 166], W.PIC.proc, { corners: true }));
  W.add(W.snap([70, 170, 250, 166], { flash: true }));
  W.add(W.pill(350, 'In place', 'check'));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0)); W.cap('e · encaixado: clarão + cantos + toque leve');
});
sc('s2f_game', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('Put it in place', 'Game · hard: outline and arrow off'));
  W.add(W.piece([150, 440, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.ibar(1, 0)); W.cap('f · jogo difícil: só a peça (o íman fica)');
});
sc('s2_optB', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166], { accent: true }));
  W.add(W.piece([150, 440, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.arrow([228, 440], [195, 345], { accent: true }));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
});
sc('s2_optC', function (W) {
  W.reset(); W.worldOpacity('.8');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.snap([70, 170, 250, 166]));
  W.add(W.piece([150, 440, 160, 106], W.PIC.proc, { st: 'transform:rotate(-3deg)' }));
  W.add(W.dock(620, 'Photo · 1662', 'The royal procession', '', { h: 142 }));
  W.add(W.ibar(1, 0));
});

// ---------- 4 · visitor position (one pill under the top line) ----------
const pos = (id, text, icon, big, cap) => sc(id, new Function('W', `
  W.reset({markers:false});
  W.add(W.head('The royal procession','',{crumb:'Home › Ribeira Palace › Media'}));
  W.add(W.piece(${JSON.stringify(big)}, W.PIC.proc, {corners:true}));
  W.add(W.pill(84, ${JSON.stringify(text)}, ${JSON.stringify(icon)}));
  W.add(W.dock(560,'Photo · 1662','The royal procession','<p>Best seen from about 5.8 m.</p>',{h:202}));
  W.add(W.ibar(1,0)); W.cap(${JSON.stringify(cap)});`));
pos('s4a_back', 'Step back', 'down', [-60, 120, 510, 340], 'a · perto demais: a peça não cabe');
pos('s4b_closer', 'Come closer', 'up', [150, 230, 90, 60], 'b · longe demais: a peça é pequena');
pos('s4c_right', 'A step to the right', 'next', [150, 170, 250, 166], 'c · de lado: a peça corta à direita');
pos('s4d_good', 'Good spot', 'check', [70, 160, 250, 166], 'd · bom sítio (some em 1,5 s)');
sc('s4_optB', function (W) {
  W.reset({ markers: false });
  W.add(W.head('The royal procession', '', { crumb: 'Home › Ribeira Palace › Media' }));
  W.add(W.piece([-60, 120, 510, 340], W.PIC.proc, { corners: true }));
  W.add('<div class="wc2-abs" style="left:14px;right:60px;top:480px">' + W.C('bubble', { text: 'Take a step back: the whole picture will fit.', surface: 'glass', tail: 'down' }) + '</div>');
  W.add(W.ibar(1, 0));
});

// ---------- 5 · wall lost ----------
sc('s5a_fade', function (W) {
  W.reset(); W.worldOpacity('.15');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 150, 250, 166], W.PIC.proc, { st: 'opacity:.2' }));
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 202 }));
  W.add(W.ibar(1, 0)); W.cap('a · fora ≥ 1 s: esvai em 300 ms');
});
sc('s5b_question', function (W) {
  W.reset(); W.worldOpacity('.15');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([70, 150, 250, 166], W.PIC.proc, { st: 'opacity:.2' }));
  W.add('<div class="wc2-abs" style="left:12px;right:12px;top:84px">' + W.C('message', { form: 'banner', icon: 'phone', stack: true, text: "You're not pointing at the wall.", sub: "Turn back to the wall and don't miss a thing. Or do you want to see it all on screen?", actions: [{ label: 'See it on screen', kind: 'tonal' }, { label: 'Continue on the wall', kind: 'main' }] }) + '</div>');
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 202 }));
  W.add(W.ibar(1, 0));
}, { looks: L4 });
sc('s5c_lost', function (W) {
  W.reset(); W.worldOpacity('0');
  W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.pill(84, 'Point at the wall to find it again', 'scan'));
  W.add(W.dock(560, 'Photo · 1662', 'The royal procession', '<p>The procession crosses the square on its way to the chapel.</p>', { h: 202 }));
  W.add(W.ibar(1, 0)); W.cap('c · rastreio perdido');
});

// ---------- 6 · Full background when the picture shrinks ----------
const full = (id, bg, looks) => sc(id, new Function('W', `
  W.reset(${bg === 'b' ? '' : '{noWall:true}'});
  ${bg === 'b' ? "W.worldOpacity('.9');" : "W.add('<div class=\"wc2-abs wc2-blur\" data-nolabel=\"1\" style=\"background-image:url('+W.PIC.proc+')\"></div>');"}
  W.add(W.piece([0, 250, 390, 260], W.PIC.proc, {st:'border-radius:0;box-shadow:none'}));
  W.add('<div class="wc2-abs" style="right:10px;top:12px">'+W.ib('back',{size:'m'})+'</div>');
  W.add(W.cmds([20, 676, 350, 60], [{icon:'eye'},'|','sparkles',{icon:'toWall',kind:'cta'},{icon:'expand',state:'pressed'}], {capsule:true}));
  ${bg === 'b' ? "W.add(W.notap(14, 580, 'markers: no tap'));" : ''}
  W.add(W.ibar(1,0));`), { looks });
full('s6a_blur', 'a', ['pl', 'pd']);
full('s6b_live', 'b', L4);

// ---------- 7 · printer ----------
const about = (top, mark) => `W.add(W.dock(${top},'About','The Ribeira Palace','<p>The palace stood <mark>right here</mark>, at the river\\'s edge.</p><p>In 1662 the royal procession crossed the square '+W.C('chip',{label:'${mark}',icon:'toWall'})+' on its way to the chapel.</p><p>On 1 November 1755 the earthquake and the fire took it.</p>',{h:${844 - top - 82}}));`;
sc('s7a_out', new Function('W', `W.reset();W.worldOpacity('.8');W.add(W.head('The Ribeira Palace','About'));${about(330, 'on the wall')}W.add(W.piece([200,292,110,72],W.PIC.proc,{st:'transform:rotate(-12deg)'}));W.add(W.ibar(1,0));W.cap('a · rola: sai inclinada do bordo da doca');`));
sc('s7b_fly', new Function('W', `W.reset();W.worldOpacity('.8');W.add(W.head('The Ribeira Palace','About'));${about(330, 'on the wall')}W.add(W.ghosts([[205,280,110,72,.3,-10],[180,226,130,86,.55,-6]],W.PIC.proc));W.add(W.piece([130,150,170,112],W.PIC.proc,{st:'transform:rotate(-3deg)'}));W.add(W.ibar(1,0));W.cap('b · voa com rasto (450 ms)');`));
sc('s7c_landed', new Function('W', `W.reset();W.worldOpacity('.8');W.add(W.head('The Ribeira Palace','About'));${about(330, '↑ on the wall')}W.add(W.piece([110,120,190,126],W.PIC.proc,{corners:true}));W.add(W.ibar(1,0));W.cap('c · pousa no sítio; o texto marca ↑ (≤ 3 de cada vez)');`));

// ---------- 8 · inert wall while a piece is handled ----------
sc('s8a_same', function (W) {
  W.reset(); W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([90, 400, 200, 132], W.PIC.proc, { st: 'transform:rotate(-2deg);box-shadow:var(--ts-elevation-3)' }));
  W.add(W.touch(190, 466) + W.touch(240, 500));
  W.add(W.notap(196, 300, 'a tap here does nothing'));
  W.add(W.ibar(1, 0));
});
sc('s8b_dim', function (W) {
  W.reset(); W.worldOpacity('.35'); W.add(W.head('The royal procession', 'Photo · 1662'));
  W.add(W.piece([90, 400, 200, 132], W.PIC.proc, { st: 'transform:rotate(-2deg);box-shadow:var(--ts-elevation-3)' }));
  W.add(W.touch(190, 466) + W.touch(240, 500));
  W.add(W.ibar(1, 0));
});

// ---------- 9 · Playful «on the wall» ring: accent (rec.) vs gold ----------
const ring = (id, gold) => sc(id, new Function('W', 'k', `
  W.reset({markers:false});W.accent(k);
  W.add(W.head('The royal procession','',{crumb:'Home › Ribeira Palace › Media'}));
  W.add(W.piece([70,150,250,166],W.PIC.proc,{corners:true}));
  W.add(W.cmds([95,316,200,56],[{icon:'eye'},'|','sparkles',{icon:'toWall',kind:${gold ? "'cta'" : "'glass'"},hook:${gold ? "'wc2-chosen wc2-chosen--gold'" : "'wc2-chosen'"}},'expand']));
  W.add(W.dock(470,'Photo · 1662','The royal procession crosses the square','<p>The painter stood where the square opens today.</p>'));
  W.add(W.ibar(1,0));`), { looks: ['yl', 'yd'] });
ring('s9a_accent', false);
ring('s9b_gold', true);

module.exports = S;
