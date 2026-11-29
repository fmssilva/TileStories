// test14p (Node, about 2 s): node tests/test14p.js -> PASS/FAIL per check. Round 80 % Stories (calls 178, 196; study _4.9 P4, P6, P7, F10,
// §5.8): the pure rules of world/story-shelf-plan.js, world/story-plan.js's new stories and ends, and world/time-plan.js's cyclic day, run
// as the page runs them (one context: core/state.js, core/effects.js, core/media.js, core/content.js, world/places.js, world/wall-moments.js,
// world/moment-plan.js, world/time-plan.js, world/geo-osm-lab.js, world/geo-plan.js, world/story-plan.js, world/story-shelf-plan.js) on the
// Lab wall's real stories and places.
// [stories] S2 (Legend, its kind's line, its panel and the arms, the sound beat, myth or fact with its find) and S3 (Curiosity, its panel
//           and Le Bas's ruins, myth or fact) in Quick within Classic within Deep, EN and PT, Fun and Expert; no problems;
// [shelf]   every story once, grouped by section in the wall's order, n of m heard;
// [heard]   heard once; kept across visits only for a returning visitor with Remember across visits On and Suggestions From this visit;
// [weave]   the wall tour's spine: the hook S1 (the finale's), S3 teased on the link into the palace and paid off there (its next stop),
//           S3's callback, Pombal's cameo at the palace; Fun one teaser, Quick none (no callback, no cameo); a story heard is never teased;
// [ends]    never two asks in a row (the second told, with its answer); Quick asks nothing (Fun tells it back); a myth with no verdict is a
//           problem;
// [offer]   a story's first place offers it (never a heard one, never twice); a second story offer waits 4 minutes;
// [day]     the cyclic day: past night the blend goes on to dawn; a tap's target goes forward round the clock; positions wrap.
// MUTATE=1 (or a list: shelf, heard, weave, ends, offer, day): a story listed twice; the kept memory ignored; the teasers unbounded; two
//   asks allowed in a row; no gap between story offers; the day's tap straight back. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['shelf', 'heard', 'weave', 'ends', 'offer', 'day'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {}, ui: { m: { poi: 'painting' } },
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js'].forEach(f => load(f));
load('world/time-plan.js', s => mut('day', s, 'return Math.round((t<f-0.0005?t+m:t)*1000)/1000}', 'return t}', 'the day\'s tap straight back'));
['world/geo-osm-lab.js', 'world/geo-plan.js'].forEach(f => load(f));
load('world/story-plan.js', s => mut('ends', s, 'var held=R.asks.indexOf(ek)>=0&&!!ctx.lastAsk;', 'var held=false;', 'two asks allowed in a row'));
load('world/story-shelf-plan.js', s => {
  s = mut('shelf', s, 'if(!st||seen[st.id])return;seen[st.id]=1;', 'if(!st)return;', 'a story listed twice');
  s = mut('heard', s, 'return(m.heard||[]).indexOf(id)>=0||(m.kept||[]).indexOf(id)>=0}', 'return(m.heard||[]).indexOf(id)>=0}', 'the kept memory ignored');
  s = mut('weave', s, 'if(!i||out.teasers.length>=max)return;', 'if(!i)return;', 'the teasers unbounded');
  s = mut('offer', s, 'if(m.offerAt!=null&&now-m.offerAt<gap)', 'if(false)', 'no gap between story offers');
  return s });
const J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));
const ids = p => p.beats.map(b => b.id);
const plan = (id, c) => J('storyPlan(storyOf("' + id + '"),' + JSON.stringify(c) + ')');

// ---------- [stories] ----------
const L2 = ['quick', 'classic', 'deep'].map(len => plan('s2_ravens', { len })), L3 = ['quick', 'classic', 'deep'].map(len => plan('s3_opera', { len }));
const sub = (a, b) => a.every(x => b.includes(x));
const s2f = plan('s2_ravens', { len: 'classic', aud: 'fun' }), s2pt = plan('s2_ravens', { len: 'classic', lang: 'pt' }), pr = J('storyProblems()');
const r1 = L2[1].beats.find(b => b.id === 'r1'), r2 = L2[1].beats.find(b => b.id === 'r2');
ok('[stories] S2 Legend (its line first), Quick r1 r3 r4 within Classic (+ the sound beat r2) within Deep (+ How we know); S3 Curiosity, Quick o1 o2 o4, Classic + o3 o5 (its panel), Deep + o6 (the ruins); both end on myth or fact; Fun and PT words; no problems',
  L2[0].kind === 'legend' && !!L2[0].kind_text && ids(L2[0]).join() === 'r1,r3,r4' && ids(L2[1]).join() === 'r1,r2,r3,r4' && ids(L2[2]).join() === 'r1,r2,r3,r4,r_how' && sub(ids(L2[0]), ids(L2[1])) &&
  r1.media === 'media:s11_s2_panel' && r2.media === 'media:h6_bed_river' && r2.look === 'none' && /river/.test(r2.sounds) && L2[1].end.kind === 'myth' && L2[1].end.verdict === 'myth' && !!L2[1].end.find &&
  L3[0].kind === 'curiosity' && ids(L3[0]).join() === 'o1,o2,o4' && ids(L3[1]).join() === 'o1,o2,o3,o4,o5' && ids(L3[2]).join() === 'o1,o2,o3,o4,o5,o6' && L3[1].beats.find(b => b.id === 'o5').media === 'media:s11_s3_panel' && L3[1].end.kind === 'myth' &&
  L2[0].len_s < L2[1].len_s && L2[1].len_s < L2[2].len_s && /flag/.test(s2f.hook) && !!s2f.end.tell && /corvos|aves/.test(s2pt.hook) && pr.length === 0,
  { q: ids(L2[0]), c: ids(L2[1]), d: ids(L2[2]), q3: ids(L3[0]), c3: ids(L3[1]), end: L2[1].end, pr });

// ---------- [shelf] ----------
const facts = J('storyList().map(function(x){var p=placeById(storyPlaces(x)[0]);return{id:x.id,name:x.id,kind:x.kind,x:p?p.pos.x:null,len_s:1}})');
const secs = [{ id: 'a', name: 'West', x0: 0, x1: 300 }, { id: 'b', name: 'Middle', x0: 300, x1: 500 }, { id: 'c', name: 'East', x0: 500, x1: 641 }];
const sh0 = J('storyShelf(' + JSON.stringify(facts.concat([facts[0]])) + ',' + JSON.stringify(secs) + ',{heard:["s3_opera"]})');
const inG = (sh, id) => sh.groups.filter(g => g.rows.some(r => r.id === id)).map(g => g.id);
ok('[shelf] every story once (a repeat dropped), grouped by its first place\'s section in the wall\'s order, n of m heard (S3 heard: 1)',
  sh0.n === facts.length && sh0.heard === 1 && sh0.groups.map(g => g.id).join() === 'a,b,c'.split(',').filter(k => sh0.groups.some(g => g.id === k)).join() && inG(sh0, 's2_ravens').join() === 'a' && inG(sh0, 's3_opera').join() === 'b' &&
  sh0.groups.every(g => g.rows.every((r, i) => !i || facts.find(f => f.id === r.id).x >= facts.find(f => f.id === g.rows[i - 1].id).x)) && sh0.groups.some(g => g.rows.some(r => r.id === 's3_opera' && r.heard)), sh0);

// ---------- [heard] ----------
const hm = J('(function(){var m=storyHeardAdd(storyHeardAdd(storyMemNew(),"s2_ravens","myth"),"s2_ravens","myth");return{n:m.heard.length,ends:m.ends.length,last:storyLastAsk(m),next:storyMemNext(m,{returning:true,remember:true,pref:"visit"}),off:storyMemNext(m,{returning:true,remember:false}),look:storyMemNext(m,{returning:true,pref:"look"}),fresh:storyMemNext(m,{returning:false})}})()');
const kept = J('storyIsHeard(' + JSON.stringify(hm.next) + ',"s2_ravens")');
ok('[heard] heard once (two ends recorded), the last an ask; a returning visitor keeps it (Remember On, From this visit): Heard ✓ in the next visit; Remember Off, What I look at, or a new visitor: nothing kept',
  hm.n === 1 && hm.ends === 2 && hm.last === true && kept === true && hm.next.heard.length === 0 && hm.off.kept.length === 0 && hm.look.kept.length === 0 && hm.fresh.kept.length === 0, { hm, kept });

// ---------- [weave] ----------
const stops = ['arched_gate', 'ribeira_palace', 'twin_tower_church', 'domed_church'];
const sts = J('D.wall.stories.map(function(x){var s=storyOf(x.id),c=(x.beats||[]).filter(function(b){return b.teller&&b.teller.who})[0],w=c?storyBeatWhere(c,s):null;return{id:x.id,first:storyPlaces(s)[0]||"",tease:!!x.tease,gist:!!x.gist,callback:!!x.callback,finale:storyReach(s).some(function(r){return r.kind==="finale"}),cameo:w?w.place:"",route:x.id==="s5_ship"}})');
const sp = (mem, c) => J('routeSpine(' + JSON.stringify(stops) + ',' + JSON.stringify(sts) + ',' + JSON.stringify(mem || {}) + ',' + JSON.stringify(c) + ')');
const ex = sp({}, { aud: 'expert', len: 'classic' }), fn = sp({}, { aud: 'fun', len: 'classic' }), qk = sp({}, { aud: 'expert', len: 'quick' }), hd = sp({ heard: ['s3_opera'] }, { aud: 'expert', len: 'classic' });
const stops6 = stops.concat(['castle_hill', 'arched_gate', 'ribeira_palace']), many = J('routeSpine(' + JSON.stringify(stops6) + ',' + JSON.stringify(sts.concat([{ id: 'x1', first: 'castle_hill', tease: true, gist: true }, { id: 'x2', first: 'domed_church', tease: true, gist: true }])) + ',{},{aud:"expert",len:"classic"})');
ok('[weave] the hook S1 (the finale\'s), S3 teased into the palace and paid off at that very stop, its callback, Pombal\'s cameo at the palace; at most two teasers (Fun one, Quick none, no callback or cameo); a heard story never teased',
  ex.hook === 's1_pombal' && ex.teasers.length === 1 && ex.teasers[0].story === 's3_opera' && ex.teasers[0].place === 'ribeira_palace' && ex.teasers.every(t => t.to === t.from + 1 && stops[t.to] === t.place) &&
  ex.callback === 's3_opera' && ex.cameo && ex.cameo.place === 'ribeira_palace' && ex.cameo.story === 's1_pombal' && many.teasers.length === 2 && fn.teasers.length <= 1 && qk.teasers.length === 0 && qk.callback === null && qk.cameo === null &&
  hd.teasers.length === 0, { ex, fn, qk, hd, many });

// ---------- [ends] ----------
const told = plan('s3_opera', { len: 'classic', lastAsk: true }), asked = plan('s3_opera', { len: 'classic' }), qf = plan('s2_ravens', { len: 'quick', aud: 'fun' }), qe = plan('s2_ravens', { len: 'quick' });
const s1told = plan('s1_pombal', { len: 'classic', lastAsk: true }), noV = J('(function(){var s=JSON.parse(JSON.stringify(storyOf("s2_ravens")));s.id="t";delete s.end.verdict;return storyProblems([s])})()');
ok('[ends] after an ask the next story\'s ask is told (S3: its verdict said; S1: its answer); asked otherwise; Quick asks nothing (Fun: tell it back); a myth with no verdict is a problem',
  told.end.kind === 'told' && told.end.held === true && /Myth!/.test(told.end.line) && asked.end.kind === 'myth' && s1told.end.kind === 'told' && /cage/.test(s1told.end.line) &&
  qf.end.kind === 'tellback' && /grown-up/.test(qf.end.line) && qe.end.kind === 'none' && noV.some(p => /no verdict/.test(p)), { told: told.end, s1told: s1told.end, qf: qf.end, qe: qe.end, noV });

// ---------- [offer] ----------
const os = J('D.wall.stories.filter(function(x){return x.id!=="s5_ship"}).map(function(x){return{id:x.id,first:storyPlaces(storyOf(x.id))[0]}})');
const of = J('(function(){var S0=' + JSON.stringify(os) + ',a=storyOfferDue(S0,"ribeira_palace",storyMemNew(),0),m=storyOffered(storyMemNew(),a.id,0),b=storyOfferDue(S0,"ribeira_palace",m,1000),c=storyOfferDue(S0,"arched_gate",m,60000),d=storyOfferDue(S0,"arched_gate",m,4.1*60000),h=storyOfferDue(S0,"arched_gate",{heard:["s2_ravens"]},0);return{a:a,b:b,c:c,d:d,h:h}})()');
ok('[offer] the palace offers S1 (its first place); then S3 waits the 4 minutes; the gate 1 min later: none; 4.1 min later: S2; a heard story is never offered',
  of.a.id === 's1_pombal' && of.b.id === null && of.c.id === null && /4 min/.test(of.c.why) && of.d.id === 's2_ravens' && of.h.id === null, of);

// ---------- [day] ----------
const dy = J('(function(){var A=axisOf("day");return{cyc:!!A.cyclic,a:timeAt(A,3.5),fwd:dayForward(3,0,A),fwd2:dayForward(2,1,A),same:dayForward(1,1,A),w:[timeWrap(A,-0.5),timeWrap(A,4),timeWrap(A,4.25)],stop:timeStop(A,3.8),years:timeWrap(axisOf("years"),99)===axisOf("years").stops.length-1}})()');
ok('[day] the Day axis is cyclic: at 3.5 night blends half into dawn; a tap from night to dawn goes forward (4, not back), from dusk to morning round the clock (5); positions wrap (−0.5 → 3.5, 4 → 0); 3.8 is dawn; the years are held',
  dy.cyc && dy.a.a === 'night' && dy.a.b === 'dawn' && dy.a.k === 0.5 && dy.fwd === 4 && dy.fwd2 === 5 && dy.same === 1 && dy.w.join() === '3.5,0,0.25' && dy.stop === 0 && dy.years === true, dy);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
