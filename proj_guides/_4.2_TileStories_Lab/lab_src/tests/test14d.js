// test14d (Node, about 1 s): node tests/test14d.js -> PASS/FAIL per check. Round P10.10 (calls 118 Q9, 177; study _4.5 E6, E7): the end's
// keepsakes' pure rules (screen/capture-plan.js) run as the page runs them, with the route state's walked log (world/route-plan.js
// routeReduce) on the Lab wall's real places.
// [path]    the path as walked: the reducer logs each stop arrived at and a detour's place; a skipped stop (Later or Seen it) is never in it;
//           a detour is drawn and flagged; a stop walked to again is a revisit; the same place twice in a row is one visit; never the plan;
// [card]    the visit card's rows: Fun's stamps, never a score; Expert's score (only when a quiz was played), never stamps; the time, the
//           strip, the places seen (n of m, fewer names at text L), the photo only when one was taken; the author's Off leaves a row out;
// [offer]   the photo's offer at the route's end, once a visit, only when a stop was walked; Only in What next? and Off never offer it;
//           What next?'s row is always there while Capture and share is on;
// [frame]   the credit line on every frame, Premium's clean tile frame above all; Fun's stickers and find count on any frame (Off: none);
//           Playful's sticker frame has stickers for Expert too, but no find count;
// [keep]    nothing kept but the visitor's own photo: any other key is refused and never stored.
// MUTATE=1 (or a list: path, card, offer, frame, keep): the plan drawn instead of the walk; the score for Fun; an offer every time; the
//   credit line off the clean frame; a face kept. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['path', 'card', 'offer', 'frame', 'keep'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } } };
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'world/places.js'].forEach(f => load(f));
load('world/route-plan.js', s => mut('path', s, 'case"skip":if(ev.how==="seen")', 'case"skip":s.walked.push({id:ev.id,how:"stop"});if(ev.how==="seen")', 'a skipped stop logged as walked (the plan drawn)'));
load('screen/capture-plan.js', s => {
  s = mut('card', s, 'stamps=fun?(c.stamps||[])', 'stamps=true?(c.stamps||[])', 'stamps for every audience');
  s = mut('card', s, 'quiz=!fun&&c.quiz', 'quiz=c.quiz', 'the score for Fun too');
  s = mut('offer', s, 'if(m.capOffered)return{ok:false,why:"once a visit"};', '', 'an offer every time');
  s = mut('offer', s, 'if(c.offer!=="end")return{ok:false,why:"only in What next?"};', '', 'an offer from Only in What next?');
  s = mut('frame', s, 'credit:true', 'credit:kind!=="tiles"', 'the credit line off the clean frame');
  s = mut('keep', s, 'if(CAPTURE_KEEPS.indexOf(key)<0)return false;', '', 'anything kept');
  return s;
});
const run = src => vm.runInContext('JSON.parse(JSON.stringify(' + src + '))', cx);
const known = run('(function(){var o={};D.wall.pois.forEach(function(p){if(p.pos)o[p.id]={x:p.pos.x}});return o})()');
const ids = Object.keys(known);

// ---------- [path] ----------
// a route as the runner reduces it: start, A arrived, a detour to the Arcaded house, A again (back from the detour), B skipped (Seen it),
// C skipped (Later), D arrived, A arrived once more (a jump back), D twice in a row
const A = 'ribeira_palace', B = 'twin_tower_church', C = 'domed_church', Dd = 'arched_gate', H = 'arcaded_house';
const walk = run(`(function(){var c={stops:[],now:1},s=routeReduce({},{type:"start"},c);
  [{type:"arrived",id:"${A}"},{type:"detour",kind:"another place",id:"${H}"},{type:"arrived",id:"${A}"},{type:"skip",id:"${B}",how:"seen"},{type:"skip",id:"${C}",how:"later"},
   {type:"arrived",id:"${Dd}"},{type:"arrived",id:"${A}"},{type:"arrived",id:"${Dd}"},{type:"arrived",id:"${Dd}"},{type:"detour",kind:"stopped"}].forEach(function(ev){s=routeReduce(s,ev,c)});
  return{walked:s.walked,done:s.done,skipped:s.skipped,copy:routeCopy(s).walked}})()`);
const vp = run('visitPath(' + JSON.stringify(walk.walked) + ',' + JSON.stringify(known) + ')');
ok('[path] the reducer logs each stop arrived at and a detour\'s place, never a skipped stop (Seen it marks it done, Later keeps it for later)',
  walk.walked.map(w => w.id + ':' + w.how).join() === [A + ':stop', H + ':detour', A + ':stop', Dd + ':stop', A + ':stop', Dd + ':stop', Dd + ':stop'].join() && walk.done.includes(B) && walk.skipped.includes(C) && walk.copy.length === walk.walked.length, walk);
ok('[path] the path as walked: in order, the detour flagged, a stop walked to again a revisit, the same place twice in a row one visit; the skipped stops left out',
  vp.map(p => p.n + ':' + p.id + ':' + p.how).join() === ['1:' + A + ':stop', '2:' + H + ':detour', '3:' + A + ':revisit', '4:' + Dd + ':stop', '5:' + A + ':revisit', '6:' + Dd + ':revisit'].join() &&
  !vp.some(p => p.id === B || p.id === C) && vp.every(p => p.x === known[p.id].x), vp);
const seen = run('visitPlacesSeen(' + JSON.stringify(vp) + ')');
ok('[path] the places seen: each once, in the order first walked (the detour\'s place among them)', seen.join() === [A, H, Dd].join(), seen);
ok('[path] a place the wall does not know (no position) is left out', run('visitPath([{id:"nowhere",how:"stop"},{id:"' + A + '",how:"stop"}],' + JSON.stringify(known) + ')').map(p => p.id).join() === A);

// ---------- [card] ----------
const base = { walked: walk.walked, known, of: 9, minutes: 27.6, photo: true, stamps: [{ entry: 'route:wall_tour', glyph: 'flag' }, { entry: A, glyph: 'pin' }], quiz: { right: 2, n: 3 }, rows: {} };
const card = o => run('visitCardModel(' + JSON.stringify(Object.assign({}, base, o)) + ')');
const fun = card({ aud: 'fun' }), ex = card({ aud: 'expert' }), exNo = card({ aud: 'expert', quiz: null }), exZero = card({ aud: 'expert', quiz: { right: 0, n: 0 } });
ok('[card] Fun: the time, the strip, the places, the stamps and the photo; never a score', fun.rows.join() === 'time,strip,places,stamps,photo' && fun.stamps.length === 2 && fun.quiz === null, fun);
ok('[card] Expert: the score (2 / 3) instead of the stamps; with no quiz played, no score row (and never a 0 / 0)',
  ex.rows.join() === 'time,strip,places,score,photo' && ex.quiz.right === 2 && ex.quiz.n === 3 && ex.stamps.length === 0 && exNo.rows.indexOf('score') < 0 && exZero.rows.indexOf('score') < 0, { ex, exNo: exNo.rows, exZero: exZero.rows });
ok('[card] the places seen: 3 of the wall\'s 9; the minutes rounded (28); the path is the walk\'s (6 dots)', fun.seen.length === 3 && fun.of === 9 && fun.minutes === 28 && fun.path.length === 6, fun);
const many = card({ aud: 'expert', walked: ids.slice(0, 9).map(id => ({ id, how: 'stop' })) }), manyL = card({ aud: 'expert', walked: ids.slice(0, 9).map(id => ({ id, how: 'stop' })), textL: true });
const nAll = Math.min(9, ids.length);
ok('[card] the names: the first 6 and "and ' + (nAll - 6) + ' more" (' + nAll + ' places walked); text L the first 3 and "and ' + (nAll - 3) + ' more"', nAll >= 7 && many.names.length === 6 && many.more === nAll - 6 && manyL.names.length === 3 && manyL.more === nAll - 3, { nAll, many: [many.names.length, many.more], manyL: [manyL.names.length, manyL.more] });
const off = card({ aud: 'fun', rows: { strip: false, stamps: false } }), noPhoto = card({ aud: 'fun', photo: false }), empty = card({ aud: 'fun', walked: [], stamps: [] });
ok('[card] the author\'s Off leaves a row out; no photo taken, no photo row; nothing walked: no strip and no places', off.rows.join() === 'time,places,photo' && noPhoto.rows.indexOf('photo') < 0 && empty.rows.join() === 'time,photo', { off: off.rows, noPhoto: noPhoto.rows, empty: empty.rows });

// ---------- [offer] ----------
const due = (mem, o) => run('captureOfferDue(' + JSON.stringify(mem) + ',' + JSON.stringify(Object.assign({ at: 'end', on: true, offer: 'end', walked: 2 }, o)) + ')');
const o1 = due({}, {}), memAfter = run('captureOffered({})'), o2 = due(memAfter, {}), oNext = due({}, { offer: 'next' }), oOff = due({}, { on: false }), oNone = due({}, { walked: 0 }), oRow = due(memAfter, { at: 'next' }), oRowOff = due({}, { at: 'next', on: false });
ok('[offer] at the route\'s end: offered once a visit (the second end: not again)', o1.ok && o1.why === 'the route\'s end' && memAfter.capOffered === true && !o2.ok && o2.why === 'once a visit', { o1, o2 });
ok('[offer] Only in What next? and Off never offer it; a route with no stop walked is not offered', !oNext.ok && !oOff.ok && !oNone.ok, { oNext, oOff, oNone });
ok('[offer] What next?\'s row is always there while Capture and share is on (after the offer too); Off: none', oRow.ok && !oRowOff.ok, { oRow, oRowOff });

// ---------- [frame] ----------
const fr = (frame, aud, fs2) => run('captureFrameOf(' + JSON.stringify({ frame, funStickers: fs2 }) + ',' + JSON.stringify({ aud }) + ')');
const pe = fr('tiles', 'expert', true), pf = fr('tiles', 'fun', true), pfOff = fr('tiles', 'fun', false), ye = fr('stickers', 'expert', true), yf = fr('stickers', 'fun', true);
ok('[frame] the credit line always on, Premium\'s clean tile frame above all (every frame, every audience, Fun\'s stickers Off too)', [pe, pf, pfOff, ye, yf].every(f => f.credit === true && f.name === true) && pe.kind === 'tiles' && !pe.stickers, { pe, pf, ye });
ok('[frame] Fun: stickers and the find count on the clean frame; Off: none; Playful\'s sticker frame: stickers for Expert too, no find count', pf.stickers && pf.count && !pfOff.stickers && ye.kind === 'stickers' && ye.stickers && !ye.count && yf.count, { pf, pfOff, ye, yf });

// ---------- [keep] ----------
const kp = run('(function(){var st={},a=captureKeep(st,"photo",{kind:"postcard",url:"data:"}),b=captureKeep(st,"face",{box:[1,2,3,4]}),c=captureKeep(st,"upload","https://x"),d=captureKeep(st,"location",{lat:38.7});return{a:a,b:b,c:c,d:d,keys:Object.keys(st),keeps:CAPTURE_KEEPS}})()');
ok('[keep] nothing kept but the visitor\'s own photo: a face, an upload and a place are refused and never stored', kp.a === true && kp.b === false && kp.c === false && kp.d === false && kp.keys.join() === 'photo' && kp.keeps.join() === 'photo', kp);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
