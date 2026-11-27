// test13g (about 1 s, Node only): node tests/test13g.js -> PASS/FAIL per check. Round P10.6 (calls 118 c, 137 a; study _4.5 G4, G8, G9,
// §5.5): the games' pure rules in world/game-plan.js and the section's name in world/zone-plan.js, run as the page runs them (vm), on the
// Lab wall's real fixtures (its places, its find zones, its sections' hand-written names and the quest's clues), read from their files.
// [snap]   put the tiles back: Fun 3 big pieces with a magnetic snap, Expert 5 smaller with a tighter one; the riverside section's pieces
//          are its finds first (wall order) then spread tiles, none overlapping, none past the wall; a drop snaps within the tolerance and
//          not beyond it (Fun's forgives what Expert's refuses); the magnet glows within twice the tolerance;
// [order]  the quest's clues in order: the Lab quest is five finds, one in each of three sections and two more, left to right; a find
//          counts only as the clue shown; the next clue is the first not done; "Lost things" drafts the same five from the hunt's finds;
// [roles]  the Reader's psst is the find's line for the grown-up, else the hint, and none without roles; Pass the phone! between finds,
//          never after the last; the team's stars one a find;
// [names]  call 137 a: the Lab wall's four sections take their hand-written names (EN and PT), a new cut names a section from its
//          places, a section with neither is "Section k".
// MUTATE=1 (or a list: snap, order, roles, names): the snap ignores the tolerance; a find counts out of order; the psst prefers the hint;
//   the own name is ignored. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['snap', 'order', 'roles', 'names'] : process.env.MUTATE.split(',')) : [];
const W = path.join(__dirname, '..', 'src', 'world');
let gp = fs.readFileSync(path.join(W, 'game-plan.js'), 'utf8'), zp = fs.readFileSync(path.join(W, 'zone-plan.js'), 'utf8');
const mut = (k, which, a, b, why) => { if (!MUT.includes(k)) return; const s = which === 'zp' ? zp : gp; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); if (which === 'zp') zp = s.split(a).join(b); else gp = s.split(a).join(b); console.log('MUTATION: ' + why) };
mut('snap', 'gp', 'return{snap:d<=tol,d:d}', 'return{snap:true,d:d}', 'the snap ignores the tolerance');
mut('order', 'gp', 'return i>=0&&!!clues[i]&&clues[i].find===findId', 'return clues.some(function(c){return c.find===findId})', 'a find counts out of order');
mut('roles', 'gp', 'return r?{kind:"reader",text:r}:h?{kind:"hint",text:h}:null', 'return h?{kind:"hint",text:h}:r?{kind:"reader",text:r}:null', 'the psst prefers the hint');
mut('names', 'zp', 'return own||fromName||fallback', 'return fromName||fallback', 'the own name is ignored');
const cx = {}; vm.createContext(cx); vm.runInContext(zp + '\n' + gp, cx);
const J = o => JSON.parse(JSON.stringify(o));
// the real fixtures: the places (id, x, card, soon), the find zones (id, tag, box), the sections' names, the quest's clues
const places = []; { const t = fs.readFileSync(path.join(W, 'places.js'), 'utf8'), re = /\{id:"([a-z_]+)",name:T\([^]*?pos:\{x:([\d.]+),y:[\d.]+\},card:"([^"]*)"/g; let m;
  while ((m = re.exec(t))) { const head = t.slice(m.index, m.index + m[0].length); places.push({ id: m[1], x: +m[2], card: !!m[3], soon: /soon:true/.test(head) }); } }
const zt = fs.readFileSync(path.join(W, 'zones.js'), 'utf8');
const zones = []; { const re = /\{id:"(zf_[a-z_0-9]+)",find:"([a-z]+)",[^]*?box:\{x0:([\d.]+),y0:([\d.]+),x1:([\d.]+),y1:([\d.]+)\}/g; let m;
  while ((m = re.exec(zt))) zones.push({ id: m[1], kind: 'find', find: m[2], box: { x0: +m[3], y0: +m[4], x1: +m[5], y1: +m[6] } }); }
const names = {}; { const m = /var ZONE_NAMES_LAB=\{([^]*?)\};/.exec(zt), re = /(sec_\d):T\("([^"]*)","([^"]*)"\)/g; let q; while (m && (q = re.exec(m[1]))) names[q[1]] = { en: q[2], pt: q[3] }; }
const qt = fs.readFileSync(path.join(W, 'wall-quest.js'), 'utf8'), clues = []; { const re = /\{find:"([a-z]+)",clue:T\(/g; let m; while ((m = re.exec(qt))) clues.push({ find: m[1] }); }
ok('[setup] the real fixtures: 7 places, 10 find zones, 4 hand-written section names, the quest\'s 5 clues', places.length === 7 && zones.length === 10 && Object.keys(names).length === 4 && clues.length === 5, { p: places.length, z: zones.length, names, clues });
const PW = 640, PH = 441.5, cut = J(cx.zonesCut(4, PW, places)), secs = cx.zoneSections(cut), finds = cx.zoneFinds(zones), mid = z => cx.zoneMid(z);

// ---------- [snap] ----------
const F = J(cx.PUZZLE_FORMS);
ok('[snap] Fun: 3 big pieces, magnetic; Expert: 5 smaller, a tighter snap', F.fun.n === 3 && F.expert.n === 5 && F.fun.size > F.expert.size && F.fun.tol > F.expert.tol && F.fun.magnet && !F.expert.magnet && cx.puzzleFormOf('nobody').n === 3, F);
const s3 = secs[2], fz = zones.map(z => ({ id: z.id, x: mid(z).x, y: mid(z).y })).filter(f => f.x >= s3.x0 && f.x <= s3.x1);
const pf = J(cx.puzzlePieces(s3, fz, F.fun.n, F.fun.size, PW, PH)), pe = J(cx.puzzlePieces(s3, fz, F.expert.n, F.expert.size, PW, PH));
const apart = ps => ps.every((a, i) => ps.every((b, j) => i === j || Math.abs(a.x - b.x) >= a.s || Math.abs(a.y - b.y) >= a.s)), inside = ps => ps.every(q => q.x - q.s / 2 >= s3.x0 && q.x + q.s / 2 <= s3.x1 && q.y - q.s / 2 >= 0 && q.y + q.s / 2 <= PH);
ok('[snap] the riverside section (By the river): Fun\'s 3 pieces are its finds in wall order, apart, inside the section', pf.map(q => q.id).join() === 'zf_fence,zf_procession,zf_walkers' && apart(pf) && inside(pf), pf);
ok('[snap] Expert\'s 5: the section\'s 4 finds, then a tile spread over it; none overlapping, none past its edges', pe.length === 5 && pe.slice(0, 4).map(q => q.id).join() === 'zf_fence,zf_procession,zf_walkers,zf_cross' && /^t\d/.test(pe[4].id) && apart(pe) && inside(pe), pe);
const home = { x: 367, y: 342 }, at = d => ({ x: home.x + d, y: home.y });
ok('[snap] a drop snaps within the tolerance, not beyond: Fun takes 20 units off, Expert refuses it and takes 7', cx.snapRule(at(20), home, F.fun.tol).snap && !cx.snapRule(at(25), home, F.fun.tol).snap && !cx.snapRule(at(20), home, F.expert.tol).snap && cx.snapRule(at(7), home, F.expert.tol).snap && Math.round(cx.snapRule(at(20), home, 8).d) === 20,
  [cx.snapRule(at(20), home, F.fun.tol), cx.snapRule(at(25), home, F.fun.tol), cx.snapRule(at(20), home, F.expert.tol), cx.snapRule(at(7), home, F.expert.tol)].map(J));
ok('[snap] the magnet glows within twice the tolerance', cx.snapNear(at(40), home, 24) && !cx.snapNear(at(50), home, 24));

// ---------- [order] ----------
const fx = finds.map(f => ({ id: f.id, x: mid(f.home).x })), draft = J(cx.questDraft(fx, secs, 5));
ok('[order] "Lost things" drafts five clues from the hunt\'s finds: one a section first (the castle\'s has none), then the hunt\'s order, left to right', draft.join() === 'carriage,fence,cross,dome,boatman', draft);
ok('[order] the Lab quest is that draft, in order: the carriage, the posts, the cross, the dome, the boatman', clues.map(c => c.find).join() === draft.join(), clues);
ok('[order] a find counts only as the clue shown: the cross is not clue 1; the carriage is', !cx.questAccepts(clues, 0, 'cross') && cx.questAccepts(clues, 0, 'carriage') && cx.questAccepts(clues, 2, 'cross') && !cx.questAccepts(clues, 5, 'cross') && !cx.questAccepts(clues, -1, 'carriage'));
ok('[order] the next clue is the first not done; -1 once all are back', cx.questNext(clues, {}) === 0 && cx.questNext(clues, { carriage: true }) === 1 && cx.questNext(clues, { carriage: true, cross: true }) === 1 && cx.questNext(clues, { carriage: 1, fence: 1, cross: 1, dome: 1, boatman: 1 }) === -1);

// ---------- [roles] ----------
const ps1 = J(cx.familyPsst(true, 'At the far left, on the road.', 'Try a little to the left.')), ps2 = J(cx.familyPsst(true, '  ', 'Try a little to the left.'));
ok('[roles] the Reader\'s psst: the find\'s line for the grown-up, else the hint; none without roles', ps1.kind === 'reader' && /far left/.test(ps1.text) && ps2.kind === 'hint' && cx.familyPsst(false, 'x', 'y') === null && cx.familyPsst(true, '', '') === null, [ps1, ps2]);
ok('[roles] Pass the phone! after each find but the last, only with roles', cx.familyPass(true, 0, 5) && cx.familyPass(true, 3, 5) && !cx.familyPass(true, 4, 5) && !cx.familyPass(false, 0, 5) && !cx.familyPass(true, -1, 5));
ok('[roles] the team\'s stars: one a find found together', cx.familyStars(['carriage', 'fence', 'cross']) === 3 && cx.familyStars([]) === 0 && cx.familyStars(null) === 0);

// ---------- [names] ----------
const T = (en, pt) => ({ en, pt }), from = T('Castle hill · Arched gate', 'Colina do castelo · Porta em arco'), fb = T('Section 2', 'Secção 2');
ok('[names] the Lab wall\'s sections are named by hand, EN and PT: Up on the hill, At the castle\'s feet, By the river, Towers and domes', ['sec_1', 'sec_2', 'sec_3', 'sec_4'].map(k => names[k] && names[k].en).join('|') === "Up on the hill|At the castle's feet|By the river|Towers and domes" && Object.values(names).every(n => n.pt && n.pt !== n.en), names);
ok('[names] the own name wins over the places\' name', J(cx.zoneSectionName(names.sec_2, from, fb)).en === "At the castle's feet");
ok('[names] a new cut (no own name) names a section from its places, else "Section k"', J(cx.zoneSectionName(null, from, fb)).en === 'Castle hill · Arched gate' && J(cx.zoneSectionName(null, null, fb)).en === 'Section 2');

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
