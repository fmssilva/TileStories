// test13i (about 1 s, Node only): node tests/test13i.js -> PASS/FAIL per check. Round P10.7 (call 140; study _4.5 G5, G6, G7, D19; _4.5.1
// §6's P10.7 row): the quiz rally's, the timeline sort's and the badges' pure rules in world/game-plan.js, run as the page runs them (vm), on
// the Lab wall's real fixtures (its places, the wall's question bank, the cards' Timeline events, the badges), read from their files.
// [pick]    the rally's questions per visit length (Quick 3, Classic 5, Deep 8), each audience its own (Fun's river, Expert's square), at a
//           stop only the questions about its place (its place the right answer first), a place left out leaves out every question naming
//           it, a question asked is not asked again;
// [near]    an answer on the wall: on the right place right, on another choice wrong, just off the right place a near miss (it counts),
//           far off nothing; the ring's middle within its radius; Fun's wrong first try is Try again, its second the answer; Expert's
//           first is the answer;
// [sort]    a date's era ("c. 1500" spans 1475-1525, "1580s" 1580-1589); one era's cards are right in either order; a try's marks; 3 tries
//           then the answer; the Lab wall's deck: Fun 4 with pictures, Expert 6 with 1755 and the Pombaline years; the cards given at the
//           stops stay in the deck; the strip's first order is never sorted;
// [badges]  the work plan's badges: Explorer only once a route is completed, Religious Lisbon by a religious place, Survivor of 1755 by
//           a lost one, Connoisseur at five places, none from nothing.
// MUTATE=1 (or a list: pick, near, sort, badges): the count is ignored; a near miss counts as nothing; "c. 1500" is one year; Explorer
//   holds from the start. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 700) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['pick', 'near', 'sort', 'badges'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src'), W = path.join(SRC, 'world');
let gp = fs.readFileSync(path.join(W, 'game-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (gp.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); gp = gp.split(a).join(b); console.log('MUTATION: ' + why) };
mut('pick', 'return qs.slice(0,o.n==null?qs.length:Math.max(0,o.n))', 'return qs.slice(0,qs.length)', 'the count is ignored');
mut('near', 'return nb?{how:"near",id:nb.id}:{how:"none",id:null}', 'return{how:"none",id:null}', 'a near miss counts as nothing');
mut('sort', 'return{lo:y-SORT_RULES.approx,hi:y+SORT_RULES.approx,y:y,approx:true}', 'return{lo:y,hi:y,y:y,approx:true}', 'an uncertain date is a single year (no era)');
mut('badges', 'if(r.type==="first_route_completed")return routes.length>=1;', 'if(r.type==="first_route_completed")return true;', 'Explorer holds from the start');
const cx = {}; vm.createContext(cx); vm.runInContext(gp, cx);
const J = o => JSON.parse(JSON.stringify(o));
// ----- the real fixtures -----
const pt = fs.readFileSync(path.join(W, 'places.js'), 'utf8'), places = []; { const re = /\{id:"([a-z_]+)",name:T\([^]*?category:"([a-z_0-9]+)",level:"[a-z_0-9]+",status:"([a-z]*)",(soon:true,)?pos:\{x:([\d.]+),y:([\d.]+)\},card:"([^"]*)"/g; let m;
  while ((m = re.exec(pt))) places.push({ id: m[1], category: m[2], status: m[3], soon: !!m[4], x: +m[5], y: +m[6], card: m[7] }); }
const place = id => places.filter(p => p.id === id)[0];
const qt = fs.readFileSync(path.join(W, 'wall-questions.js'), 'utf8'), bank = []; { const re = /\{id:"(q_[a-z]+)",shown:"([a-z]+)",ok:\[([^\]]*)\],choices:\[([^\]]*)\]/g; let m;
  const list = s => s.split(',').map(x => x.trim().replace(/"/g, '')).filter(Boolean); while ((m = re.exec(qt))) bank.push({ id: m[1], shown: m[2], ok: list(m[3]), choices: list(m[4]) }); }
// the cards' Timeline events (core/content.js POINTS: river, torreao, square), each its place by the place's card
const ct = fs.readFileSync(path.join(SRC, 'core', 'content.js'), 'utf8'), events = {}; { const re = /pointBlock\("[a-z]_time","timeline",\{events:\[([^]*?)\]\}\)/g, ev = /\["([^"]+)",T\("([^"]*)","[^"]*"\),"([^"]*)"\]/g; let m;
  const cards = []; { const r2 = /\n (river|torreao|square):\{label:/g; let q; while ((q = r2.exec(ct))) cards.push({ card: q[1], at: q.index }); }
  while ((m = re.exec(ct))) { const card = cards.filter(c => c.at < m.index).pop().card, p = places.filter(x => x.card === card)[0]; let e; const out = []; while ((e = ev.exec(m[1]))) out.push({ id: p.id + '|' + out.length, date: e[1], text: e[2], pic: e[3] }); events[p.id] = out; } }
const at = fs.readFileSync(path.join(SRC, 'screen', 'album.js'), 'utf8'), badges = []; { const re = /\{id:"([a-z]+)",name:T\("([^"]*)"[^]*?rule:(\{[^}]*\})\}/g; let m;
  while ((m = re.exec(at))) badges.push({ id: m[1], name: m[2], rule: (0, eval)('(' + m[3] + ')') }); }
ok('[setup] the real fixtures: 7 places, the bank\'s 10 questions, 3 cards with a Timeline (the river, the Torreão, the square), 5 badges', places.length === 7 && bank.length === 10 && Object.keys(events).length === 3 && badges.length === 5,
  { p: places.length, q: bank.length, ev: Object.keys(events), b: badges.map(b => b.id) });
const R = J(cx.RALLY_RULES), card = places.filter(p => !p.soon).map(p => p.id);

// ---------- [pick] ----------
const pick = o => J(cx.rallyPick(bank, Object.assign({ places: card }, o)));
const nf = ['quick', 'classic', 'deep'].map(l => pick({ aud: 'fun', n: R.n[l] }).length), nx = ['quick', 'classic', 'deep'].map(l => pick({ aud: 'expert', n: R.n[l] }).length);
ok('[pick] Quick asks 3, Classic 5, Deep 8 (Fun and Expert alike)', nf.join() === '3,5,8' && nx.join() === '3,5,8', { nf, nx });
const fa = pick({ aud: 'fun' }), xa = pick({ aud: 'expert' });
ok('[pick] each audience its own questions: Fun\'s river (a section as the answer), Expert\'s square; 9 each', fa.indexOf('q_river') >= 0 && fa.indexOf('q_square') < 0 && xa.indexOf('q_square') >= 0 && xa.indexOf('q_river') < 0 && fa.length === 9 && xa.length === 9, { fa, xa });
const atP = pick({ aud: 'expert', at: 'ribeira_palace' });
ok('[pick] at the palace\'s stop: only its questions, the ones it answers first (the king, the Torreão, the square), then the ones it is a choice in', atP.slice(0, 3).join() === 'q_king,q_torreao,q_square' && atP.every(id => { const q = bank.filter(x => x.id === id)[0]; return q.ok.concat(q.choices).indexOf('ribeira_palace') >= 0 }), atP);
const noDome = pick({ aud: 'fun', places: card.filter(id => id !== 'domed_church') }), used = pick({ aud: 'fun', used: ['q_survived', 'q_king'], n: 3 });
ok('[pick] the domed church left out: no question naming it; asked ones are not asked again', noDome.every(id => { const q = bank.filter(x => x.id === id)[0]; return q.ok.concat(q.choices).indexOf('domed_church') < 0 }) && noDome.indexOf('q_dome') < 0 && noDome.indexOf('q_survived') >= 0 && used.join() === 'q_goods,q_hill,q_dome', { noDome, used });

// ---------- [near] ----------
const box = id => { const p = place(id), w = R.box[0] / 2, h = R.box[1] / 2; return { x0: p.x - w, x1: p.x + w, y0: p.y - h, y1: p.y + h } };
const q1 = bank[0], cands = q1.choices.map(id => ({ id, box: box(id) })), j = (pt, o) => J(cx.rallyJudge(pt, cands, q1.ok, Object.assign({ pad: R.tap_pad, near: R.near }, o || {})));
const g = place('arched_gate'), tw = place('twin_tower_church'), b0 = box('arched_gate');
const onR = j({ x: g.x, y: g.y }), onW = j({ x: tw.x, y: tw.y }), nearT = j({ x: g.x, y: b0.y0 - 15 }), far = j({ x: g.x, y: b0.y0 - 60 }), ring = j({ x: g.x + 30, y: g.y }, { pad: 0, r: 35 });
ok('[near] survived 1755? on the arched gate right; on the twin-tower church wrong; 15 units off the gate a near miss; 60 off nothing; the ring\'s middle within its radius right',
  onR.how === 'right' && onW.how === 'wrong' && onW.id === 'twin_tower_church' && nearT.how === 'near' && nearT.id === 'arched_gate' && far.how === 'none' && ring.how === 'right', { onR, onW, nearT, far, ring });
const F = J(cx.rallyFormOf('fun')), X = J(cx.rallyFormOf('expert'));
ok('[near] what follows: a near miss is right; Fun\'s wrong first try is Try again, its second the answer; Expert\'s first wrong is the answer; nothing there waits',
  cx.rallyStep('near', 1, F) === 'right' && cx.rallyStep('wrong', 1, F) === 'again' && cx.rallyStep('wrong', 2, F) === 'answer' && cx.rallyStep('wrong', 1, X) === 'answer' && cx.rallyStep('none', 0, F) === 'wait' && F.reward === 'stars' && X.reward === 'score');

// ---------- [sort] ----------
const e = d => J(cx.sortEra(d)), c = (id, d) => ({ id, era: e(d) });
ok('[sort] a date\'s era: "c. 1500" spans 1475-1525, "1580s" 1580-1589, "1755" itself; no year, none', e('c. 1500').lo === 1475 && e('c. 1500').hi === 1525 && e('1580s').lo === 1580 && e('1580s').hi === 1589 && e('1755').lo === 1755 && e('1755').hi === 1755 && cx.sortEra('soon') === null);
const tie1 = J(cx.sortJudge([c('a', 'c. 1500'), c('b', '1510'), c('d', '1755')])), tie2 = J(cx.sortJudge([c('b', '1510'), c('a', 'c. 1500'), c('d', '1755')])), bad = J(cx.sortJudge([c('a', 'c. 1500'), c('d', '1755'), c('t', '1580s')]));
ok('[sort] one era\'s cards in either order: "c. 1500" and 1510 both ways right; 1755 before the 1580s: those two marked, c. 1500 in place', tie1.ok && tie2.ok && !bad.ok && bad.right.join() === 'true,false,false', { tie1, tie2, bad });
ok('[sort] 3 tries, then the answer', cx.sortNext(false, 1) === 'again' && cx.sortNext(false, 2) === 'again' && cx.sortNext(false, 3) === 'answer' && cx.sortNext(true, 1) === 'right');
const order = places.filter(p => events[p.id]).sort((a, b) => a.x - b.x).map(p => events[p.id]), SF = J(cx.SORT_RULES);
const fun = J(cx.sortDeck(order, { n: SF.fun.n, pics: SF.fun.pics })), exp = J(cx.sortDeck(order, { n: SF.expert.n, must: SF.expert.must }));
ok('[sort] the Lab wall\'s decks: Fun 4 cards, each with its picture, no two of one era; Expert 6, with 1755 and a Pombaline year (1756-1777)', fun.length === 4 && fun.every(x => x.pic) && fun.every((x, i) => fun.every((y, k) => i === k || !cx.sortSameEra(x.era, y.era))) &&
  exp.length === 6 && exp.some(x => x.era.lo === 1755) && exp.some(x => x.era.lo >= 1756 && x.era.hi <= 1777), { fun: fun.map(x => x.date), exp: exp.map(x => x.date) });
// the route's stops in its order: the gate, the palace (no Timeline), the twin-tower church, the domed church: each gives its card
const route = ['arched_gate', 'ribeira_palace', 'twin_tower_church', 'domed_church'].map(id => events[id] || []), rd = J(cx.sortDeck(route, { n: SF.expert.n, must: SF.expert.must }));
const given = route.map((evs, k) => J(cx.sortDeck(route.slice(0, k + 1), { n: 99 })).filter(x => x.stop === k)[0]).filter(Boolean).map(x => x.id);
ok('[sort] the cards given at the stops (the gate c. 1500, the church 1755, the dome 1580s) stay in the route\'s deck', given.length === 3 && given.every(id => rd.some(x => x.id === id)), { given, rd: rd.map(x => x.id) });
const sh = J(cx.sortShuffle(exp));
ok('[sort] the strip\'s first order is never sorted', !cx.sortJudge(sh).ok && sh.length === exp.length, sh.map(x => x.date));

// ---------- [badges] ----------
const seen = ids => ids.map(id => ({ id, category: place(id).category, status: place(id).status })), earn = (ids, routes) => J(cx.badgesEarned(badges, { seen: seen(ids), routes: routes || [] })).sort().join();
ok('[badges] the work plan\'s names: Explorer, Religious Lisbon, Royal Power, Survivor of 1755, Connoisseur', badges.map(b => b.name).join() === 'Explorer,Religious Lisbon,Royal Power,Survivor of 1755,Connoisseur', badges.map(b => b.name));
ok('[badges] nothing seen, none; Explorer only once a route is completed', earn([]) === '' && earn([], ['route:wall_tour']) === 'explorer' && earn(['arched_gate']).indexOf('explorer') < 0, [earn([]), earn([], ['route:wall_tour'])]);
ok('[badges] Religious Lisbon by the domed church, Royal Power and Survivor of 1755 by the palace (royal, lost), Connoisseur at five places', earn(['domed_church']) === 'religious' && earn(['ribeira_palace']) === 'royal,survivor' &&
  earn(['domed_church', 'ribeira_palace', 'arched_gate', 'castle_hill', 'twin_tower_church']) === 'connoisseur,religious,royal,survivor' && earn(['domed_church', 'ribeira_palace', 'arched_gate', 'castle_hill']).indexOf('connoisseur') < 0,
  [earn(['domed_church']), earn(['ribeira_palace'])]);

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
