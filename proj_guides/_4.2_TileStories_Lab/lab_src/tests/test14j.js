// test14j (Node, about 2 s): node tests/test14j.js -> PASS/FAIL per check. Round B3 (calls 178, 187; study _4.9 §5.1-5.4, §5.8): the beat,
// the pure rules of world/story-plan.js run as the page runs them (one context: core/state.js, core/effects.js, core/media.js,
// core/content.js, world/places.js, world/wall-moments.js, world/moment-plan.js, world/time-plan.js, world/geo-osm-lab.js, world/geo-plan.js,
// world/story-plan.js), on the Lab wall's real stories, cards, acts, show and places.
// [record]   one reader: S1 on 6.4 (History, 9 beats), the palace's card story (its page's rows but the headings, each by reference to its
//            row), S4 on the square's card (Curiosity, 5 beats), the quake's acts (4 beats, each its act) and the show (its 4 stills);
//            storyList has the 6.4 story and the two cards';
// [lengths]  Quick within Classic within Deep for S1, S4 and the palace's story; S1 Quick 1, 3, 5, 7; Classic adds 2, 6, 8; Deep adds 4
//            and How we know (Expert); each longer;
// [profiles] Fun's lines are Fun's (no How we know; the end its tell it back), Expert's Expert's (the question), PT in Portuguese;
//            Quick has no question; Calm: no auto-advance, zoom at most 1.5x, longer; Reduce Motion: cuts; text L: captions of at most
//            140 characters that say the whole line; Legend and Imagined open with their kind's line;
// [when]     a beat's When: S1's first beat the quake's stop and the zoom's 09:40; an act's beat its act's stop (1758, today);
// [where]    a part's box, a frame in cm (by the wall's pxcm), a place's marker, a place's spot today through geoToWall (inside the
//            plane), an act's region; the places derived from the beats;
// [problems] the shipped stories have none; a beat with a missing part points at nothing; two choices; a cameo with no label; no kind;
//            a When naming no stop;
// [ref]      an act and a card's row are read by reference: change the act's line or the row's words and the plan says the new words;
// [reach]    S1: the palace's card, 6.4, the quake's acts (3), the finale; S4: the square's card, 6.4 (Automatic), the show's square part
//            (its end offer), the suggestions and the guide's offer at its first place.
// MUTATE=1 (or a list: lengths, profiles, problems, ref, reach): every beat at every length; the audience ignored; a beat pointing at
//   nothing passes; the act's line copied empty; the cards left out of the reach. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['lengths', 'profiles', 'problems', 'ref', 'reach'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {}, ui: { m: { poi: 'painting' } },
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js', 'world/geo-osm-lab.js', 'world/geo-plan.js'].forEach(f => load(f));
load('world/story-plan.js', s => {
  s = mut('lengths', s, 'if(storyLenRank(ctx.len||"classic")<storyLenRank(t.len||"quick"))return false;', '', 'every beat at every length');
  s = mut('profiles', s, 'return!(t.aud&&t.aud.length&&t.aud.indexOf(ctx.aud||"expert")<0)', 'return true', 'the audience ignored');
  s = mut('problems', s, 'if(!storyBeatWhere(b,s))out.push(', 'if(false)out.push(', 'a beat pointing at nothing passes');
  s = mut('ref', s, 'return a&&a.line&&tx&&tx[a.line]?storyWord(tx[a.line],ctx):""', 'return ""', 'the act\'s line copied empty');
  s = mut('reach', s, 'if(pt&&POINTS[pt])out.push(', 'if(false)out.push(', 'the cards left out of the reach');
  return s });
const R = src => vm.runInContext(src, cx), J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));
const ids = p => p.beats.map(b => b.id);
const sub = (a, b) => a.every(x => b.includes(x));
const plan = (id, o) => J('storyPlan(storyOf("' + id + '"),' + JSON.stringify(o || {}) + ')');

// ---------- [record] ----------
const s1 = J('storyOf("s1_pombal")'), pal = J('storyOf("card:painting")'), sq = J('storyOf("card:square")'), acts = J('storyOf("acts:quake1755")'), show = J('storyOf("moment:alive")'), list = J('storyList().map(function(s){return s.id})');
const rows = J('D.poi.story.filter(function(r){return r.kind!=="heading"}).map(function(r){return r.id})');
ok('[record] one reader: S1 (History, 9 beats, on 6.4); the palace\'s card (its rows but headings, by reference); S4 on the square\'s card (Curiosity, 5); the acts (4, each its act); the show (4 stills); the list',
  s1 && s1.kind === 'history' && s1.beats.length === 9 && s1.home === 'list' && pal && pal.kind === 'history' && JSON.stringify(pal.beats.map(b => b.id)) === JSON.stringify(rows) && pal.beats.every(b => b.ref === 'r:' + b.id && !b.line) &&
  sq && sq.kind === 'curiosity' && sq.beats.length === 5 && sq.place === 'twin_tower_church' && acts && acts.beats.length === 4 && acts.beats.every(b => b.act && b.act.scene === 'quake1755' && !b.line) &&
  show && show.beats.length === 4 && list.includes('s1_pombal') && list.includes('card:painting') && list.includes('card:square'), { s1: s1 && s1.beats.length, pal: pal && pal.beats.map(b => b.id), rows, sq: sq && [sq.kind, sq.beats.length, sq.place], acts: acts && acts.beats.length, list });

// ---------- [lengths] ----------
const L = (id, aud) => ['quick', 'classic', 'deep'].map(len => plan(id, { len, aud: aud || 'expert' }));
const nest = ['s1_pombal', 'card:square', 'card:painting'].map(id => { const [q, c, d] = L(id); return { id, q: ids(q), c: ids(c), d: ids(d), s: [q.len_s, c.len_s, d.len_s], ok: sub(ids(q), ids(c)) && sub(ids(c), ids(d)) && q.len_s < c.len_s && c.len_s < d.len_s } });
const [q1, c1, d1] = L('s1_pombal');
ok('[lengths] Quick within Classic within Deep, each longer (S1, S4, the palace); S1 Quick p1 p3 p5 p7, Classic + p2 p6 p8, Deep + p4 and How we know',
  nest.every(n => n.ok) && ids(q1).join() === 'p1,p3,p5,p7' && ids(c1).join() === 'p1,p2,p3,p5,p6,p7,p8' && ids(d1).join() === 'p1,p2,p3,p4,p5,p6,p7,p8,p_how' && q1.len_s >= 30 && q1.len_s <= 75, { nest, q: ids(q1), c: ids(c1), d: ids(d1), s: [q1.len_s, c1.len_s, d1.len_s] });

// ---------- [profiles] ----------
const fe = plan('s1_pombal', { len: 'deep', aud: 'fun' }), ex = plan('s1_pombal', { len: 'deep', aud: 'expert' }), pt = plan('s1_pombal', { len: 'classic', aud: 'expert', lang: 'pt' });
const calm = plan('s1_pombal', { len: 'classic', motion: { calm: true } }), rm = plan('s1_pombal', { len: 'classic', motion: { reduce: true } }), big = plan('s1_pombal', { len: 'deep', text: 'l' });
const leg = J('storyPlan(Object.assign({},storyOf("s1_pombal"),{kind:"legend"}),{len:"quick"})');
ok('[profiles] Fun: its lines, no How we know, tell it back; Expert: the question; PT; Quick no question; Calm no auto-advance, zoom <= 1.5, longer; Reduce Motion cuts; text L captions <= 140 saying the line; a legend opens with its kind line',
  fe.beats[0].line !== ex.beats[0].line && /tumbling/.test(fe.beats[0].line) && !ids(fe).includes('p_how') && ids(ex).includes('p_how') && fe.end.kind === 'tellback' && ex.end.kind === 'question' && /gaiola|cage/.test(ex.end.answer) &&
  /Primeiro de novembro/.test(pt.beats[0].line) && q1.end.kind === 'none' && calm.auto === false && calm.zoom_max <= 1.5 && calm.len_s > c1.len_s && rm.cut === true && rm.form === 'reduced' && c1.auto === true &&
  big.beats.every(b => b.captions.every(c => c.length <= 140) && b.captions.join(' ').replace(/\s+/g, ' ') === [b.line, b.after].filter(Boolean).join(' ').replace(/\s+/g, ' ')) && big.beats.some(b => b.captions.length > 1) &&
  leg.kind_line === 'st_kind_legend_line' && q1.kind_line === '', { fun: [fe.beats[0].line, fe.end.kind, ids(fe)], ex: [ex.end.kind, ex.end.answer], pt: pt.beats[0].line, q: q1.end, calm: [calm.auto, calm.zoom_max, calm.len_s, c1.len_s], rm: rm.cut, big: big.beats.map(b => b.captions.map(c => c.length)), leg: leg.kind_line });

// ---------- [when] ----------
const w = J('(function(){var s=storyOf("s1_pombal");return s.beats.map(function(b){return storyBeatWhen(b)})})()'), stopI = J('["quake","rebuild","today"].map(function(k){return stopIndex("years",k)})');
ok('[when] S1: the first beat at the quake\'s stop with the zoom\'s 09:40 (z_shock); the acts\' beats at their acts\' stops (1758, today)',
  w[0] && w[0].stop === 'quake' && w[0].v === stopI[0] && w[0].zoom && w[0].zoom.stop === 'z_shock' && w[0].zoom.v === 1 && w[4].stop === 'rebuild' && w[4].v === stopI[1] && w[7].stop === 'today' && w[7].v === stopI[2], { w, stopI });

// ---------- [where] ----------
const wh = J('(function(){var s=storyOf("s1_pombal"),q=storyOf("card:square");return{part:storyBeatWhere(s.beats[0],s),cm:storyBeatWhere(s.beats[3],s),pxcm:D.wall.plane.pxcm,house:storyBeatWhere(q.beats[3],q),spot:storyBeatWhere({id:"x",frame:{spot:"twin_tower_church"}},q),act:storyBeatWhere({id:"y",act:{scene:"quake1755",key:"rebuild"}},s),places:storyPlaces(q),front:placeById("ribeira_palace").world.parts.filter(function(p){return p.key==="palace_front"})[0].box}})()');
ok('[where] a part\'s box; a frame in cm by the wall\'s pxcm; a place\'s marker; a spot today through geoToWall, inside; an act\'s region; S4\'s places derived from its beats',
  wh.part.by === 'part' && wh.part.box.x0 === wh.front.x0 && wh.cm.by === 'box' && Math.abs(wh.cm.box.x0 - 72 * wh.pxcm) < 0.01 && wh.house.by === 'place' && wh.house.place === 'arcaded_house' &&
  wh.spot && wh.spot.by === 'spot' && wh.act && wh.act.by === 'act' && wh.act.place === 'ribeira_palace' && wh.places.includes('twin_tower_church') && wh.places.includes('ribeira_palace') && wh.places.includes('arcaded_house'), wh);

// ---------- [problems] ----------
const pr0 = J('storyProblems()');
const prBad = J('(function(){var s=JSON.parse(JSON.stringify(storyOf("s1_pombal")));s.id="t";s.beats[0].frame={place:"ribeira_palace",part:"nope"};s.beats[1].choice={ask:"a"};s.beats[2].choice={ask:"b"};s.beats[3].teller={who:"X"};s.beats[4].when={stop:"y9999"};var k=JSON.parse(JSON.stringify(s));k.id="k";k.kind="";return{bad:storyProblems([s]),kind:storyProblems([k])}})()');
ok('[problems] the shipped stories: none; a missing part points at nothing; two choices; two cameos, one unlabelled; a When naming no stop; no kind',
  pr0.length === 0 && prBad.bad.some(p => /p1 points at nothing/.test(p)) && prBad.bad.some(p => /2 choices/.test(p)) && prBad.bad.some(p => /p4's cameo is not labelled/.test(p)) && prBad.bad.some(p => /2 cameos/.test(p)) &&
  prBad.bad.some(p => /p5's When names no stop/.test(p)) && prBad.kind.some(p => /no kind/.test(p)), { pr0, prBad });

// ---------- [ref] ----------
R('D.words={tx:{ws_act_1700:T("The wall as it is.","A parede como é."),ws_quake_rebuild:T("Built again.","Construída de novo."),ws_act_today:T("Today.","Hoje.")}};""');
const a0 = plan('acts:quake1755', { len: 'deep' }).beats[0].line;
R('D.words.tx.ws_act_1700=T("The city before the shake.","A cidade antes do abalo.");""');
const a1 = plan('acts:quake1755', { len: 'deep' }).beats[0].line, sb = J('storyOf("acts:quake1755").beats[0]');
const r0 = plan('card:painting', { len: 'deep' }).beats.filter(b => b.id === 'r9')[0].line;
R('D.poi.story.filter(function(r){return r.id==="r9"})[0].c.text=T("A changed line.","Uma frase mudada.");""');
const r1 = plan('card:painting', { len: 'deep' }).beats.filter(b => b.id === 'r9')[0].line;
ok('[ref] an act and a card\'s row read by reference: the plan says the act\'s new line and the row\'s new words; the beat holds no copy',
  a0 === 'The wall as it is.' && a1 === 'The city before the shake.' && !('line' in sb) && sb.act.key === 'c1700' && /1 November 1755/.test(r0) && r1 === 'A changed line.', { a0, a1, sb, r0, r1 });

// ---------- [reach] ----------
const re1 = J('storyReach(storyOf("s1_pombal"))'), re4 = J('storyReach(storyOf("card:square"))');
ok('[reach] S1: the palace\'s card, 6.4, the quake\'s acts (quake, rebuild, today), the finale, the suggestions, the offer; S4: the square\'s card, 6.4 Automatic, the show\'s square part (its end offer)',
  re1.some(r => r.kind === 'card' && r.point === 'painting') && re1.some(r => r.kind === 'list' && r.node === '6.4' && !r.auto) && re1.some(r => r.kind === 'scene' && r.acts.join() === 'quake,rebuild,today') && re1.some(r => r.kind === 'finale') &&
  re1.some(r => r.kind === 'suggest') && re1.some(r => r.kind === 'offer') && re4.some(r => r.kind === 'card' && r.point === 'square') && re4.some(r => r.kind === 'list' && r.auto) && re4.some(r => r.kind === 'moment' && r.moment === 'alive' && r.offer), { re1, re4 });

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
