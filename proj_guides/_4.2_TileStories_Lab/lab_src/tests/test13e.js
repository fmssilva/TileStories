// test13e (about 1 s, Node only): node tests/test13e.js -> PASS/FAIL per check. Round P10.5 (calls 118 b and e; study _4.5 C5, G1, G7, Q6 a,
// Q11 a): the zones' pure rules in world/zone-plan.js, run as the page runs them (vm), on the Lab wall's real places (world/places.js) and
// finds (world/zones.js), read from their files.
// [cut]    C5's arithmetic: the real 22.5 m wall at 2.8 m a frame is 8 sections; the Lab wall cut into 4 equal bands (160 units each), each
//          named from its places with a card first (soon places only when it has none: the convent's band), its standing spot in its middle;
//          the wall's right end lies in the last band;
// [sets]   the album's sets are the sections: each its places and its finds in wall order (a find in the set of its first zone); a soon place
//          never blocks a set; a find stamped at its second zone counts (a find accepts any matching zone); a set is done when all count;
// [hunt]   the hunt from the finds: eight finds from ten zones, in their order; Quick plays the first 6, Classic all 8; the forms from the
//          game, else alternating from a crop; a repeated pattern zone is never a crop; Find it's hold: 1.2 s still in the ring; the ladder at
//          x2 its times (a rung that does not play is skipped);
// [stamp]  two kinds of stamp: a place when its card or stop is done (never a soon place); a detail only by looking (the hunt's hold or
//          tap: "zone:<id>"); a card naming a zone, or Azu showing it, gives none.
// MUTATE=1 (or a list: cut, sets, hunt, stamp): the names ignore the cards first; a soon place blocks its set; the pattern rule dropped; a
//   card gives a detail stamp. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['cut', 'sets', 'hunt', 'stamp'] : process.env.MUTATE.split(',')) : [];
const W = path.join(__dirname, '..', 'src', 'world');
let src = fs.readFileSync(path.join(W, 'zone-plan.js'), 'utf8');
const mut = (k, a, b, why) => { if (!MUT.includes(k)) return; if (src.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); src = src.split(a).join(b); console.log('MUTATION: ' + why) };
mut('cut', 'from=(card.length?card:inB)', 'from=(inB)', 'the names ignore the cards first');
mut('sets', 'if(set.soon.indexOf(id)>=0)return;all++', 'all++', 'a soon place blocks its set');
mut('hunt', 'if(f.home&&f.home.pattern)form="riddle";', '', 'the pattern rule dropped');
mut('stamp', 'if(ev.kind==="look"&&ev.zone)return"zone:"+ev.zone;', 'if(ev.zone)return"zone:"+ev.zone;', 'a card naming a zone gives a detail stamp');
const cx = {}; vm.createContext(cx); vm.runInContext(src, cx);
// the real fixtures: the Lab wall's places (id, x, a card, soon) and its find zones (id, tag, box), read from their files
const places = []; { const t = fs.readFileSync(path.join(W, 'places.js'), 'utf8'), re = /\{id:"([a-z_]+)",name:T\([^]*?pos:\{x:([\d.]+),y:[\d.]+\},card:"([^"]*)"/g; let m;
  while ((m = re.exec(t))) { const head = t.slice(m.index, m.index + m[0].length); places.push({ id: m[1], x: +m[2], card: !!m[3], soon: /soon:true/.test(head) }); } }
const zones = []; { const t = fs.readFileSync(path.join(W, 'zones.js'), 'utf8'), re = /\{id:"(zf_[a-z_0-9]+)",find:"([a-z]+)",[^]*?box:\{x0:([\d.]+),y0:([\d.]+),x1:([\d.]+),y1:([\d.]+)\}/g; let m;
  while ((m = re.exec(t))) zones.push({ id: m[1], kind: 'find', find: m[2], box: { x0: +m[3], y0: +m[4], x1: +m[5], y1: +m[6] } }); }
ok('[setup] the real fixtures: 7 places (2 soon), 10 find zones', places.length === 7 && places.filter(p => p.soon).length === 2 && zones.length === 10, { places, n: zones.length });
const J = o => JSON.parse(JSON.stringify(o));

// ---------- [cut] ----------
ok('[cut] C5: the real 22.5 m wall, a phone frame 2.8 m: 8 sections', cx.sectionsForLength(22.5, 2.8) === 8 && cx.sectionsForLength(5, 2.8) === 2, cx.sectionsForLength(22.5, 2.8));
const cut = J(cx.zonesCut(4, 640, places));
ok('[cut] the Lab wall in 4: equal bands to 160, 320, 480, 640, each standing spot in its middle', cut.map(s => s.x1).join() === '160,320,480,640' && cut.map(s => s.spot.x).join() === '80,240,400,560' && cut.every(s => s.kind === 'section'), cut);
ok('[cut] each named from its places, the ones with a card first: Castle hill · Arched gate (not the soon arcaded house), the palace, the two churches; the convent\'s band has no card, so its soon place names it',
  cut.map(s => s.from.join('+')).join(' | ') === 'hilltop_convent | castle_hill+arched_gate | ribeira_palace | twin_tower_church+domed_church', cut.map(s => s.from));
const secs = J(cx.zoneSections(cut));
ok('[cut] the sections in order with their left edges; the wall\'s right end (640) lies in the last band, 160 in the second', secs.map(s => s.x0).join() === '0,160,320,480' && cx.zoneSectionOf(640, cx.zoneSections(cut)).id === 'sec_4' && cx.zoneSectionOf(160, cx.zoneSections(cut)).id === 'sec_2');
ok('[cut] 8 bands for an 8 cut, never fewer than 1', cx.zonesCut(8, 640, places).length === 8 && cx.zonesCut(0, 640, places).length === 1);

// ---------- [sets] ----------
const finds = cx.zoneFinds(zones), S4 = cx.zoneSections(cut), sets = J(cx.zoneSetsOf(S4, places, finds));
ok('[sets] eight finds from ten zones: the cross and the walkers each found at two', finds.length === 8 && finds.filter(f => f.zones.length === 2).map(f => f.id).join() === 'cross,walkers', J(finds).map(f => f.id + ':' + f.zones.length));
ok('[sets] one set a section, its places and finds in wall order: the convent\'s band holds the carriage and the bell tower, the palace\'s the posts, the procession, the walkers and the cross (their first zones)',
  sets.map(s => s.id).join() === 'sec_1,sec_2,sec_3,sec_4' && sets[0].finds.join() === 'carriage,belltower' && sets[2].places.join() === 'ribeira_palace' && sets[2].finds.join() === 'fence,procession,walkers,cross' && sets[3].finds.join() === 'dome,boatman', sets);
const st1 = J(cx.zoneSetState(sets[0], ['zone:zf_carriage', 'zone:zf_belltower'], finds));
ok('[sets] a soon place never blocks its set: the convent\'s set is done with its two finds', st1.done && st1.all === 2 && st1.got === 2, st1);
const st2 = J(cx.zoneSetState(sets[1], ['castle_hill'], finds)), st2b = J(cx.zoneSetState(sets[1], ['castle_hill', 'arched_gate'], finds));
ok('[sets] the castle\'s set: 1 of 2, then done (the soon arcaded house left out)', st2.got === 1 && st2.all === 2 && !st2.done && st2b.done, [st2, st2b]);
const st3 = J(cx.zoneSetState(sets[2], ['ribeira_palace', 'zone:zf_fence', 'zone:zf_procession', 'zone:zf_walkers_2', 'zone:zf_cross_2'], finds));
ok('[sets] a find stamped at its second zone counts (the walkers and the cross painted twice): the palace\'s set done', st3.done && st3.all === 5, st3);

// ---------- [hunt] ----------
const game = { quick: 6, forms: { cross: 'crop', boatman: 'riddle' } };
const hq = J(cx.huntFinds(game, finds, 'quick')), hc = J(cx.huntFinds(game, finds, 'classic'));
ok('[hunt] Quick plays the first 6 finds, Classic all 8, in the zones\' order', hq.length === 6 && hc.length === 8 && hc.map(h => h.id).join() === 'cross,boatman,procession,dome,fence,walkers,carriage,belltower', hc.map(h => h.id));
ok('[hunt] the game\'s forms, else alternating from a crop (the third a crop, the fourth a riddle)', hc.slice(0, 4).map(h => h.form).join() === 'crop,riddle,crop,riddle', hc.map(h => h.form));
const pz = J(zones); pz[0].pattern = true; const hp = J(cx.huntFinds(game, cx.zoneFinds(pz), 'classic'));
ok('[hunt] a find on a repeated pattern tile is never a crop, whatever the game picks', hp[0].id === 'cross' && hp[0].form === 'riddle', hp[0]);
ok('[hunt] a find accepts any matching zone: the second cross is the cross', cx.zoneFindOf(finds, 'zf_cross_2').id === 'cross' && cx.zoneFindOf(finds, 'zf_nothing') === null);
ok('[hunt] Find it\'s hold: found after 1.2 s still in the ring, not at 1.19 s, never out of it', cx.huntSettled(true, 1200, 1.2) && !cx.huntSettled(true, 1190, 1.2) && !cx.huntSettled(false, 5000, 1.2));
const plan = [{ id: 'ask', at: 0, plays: true }, { id: 'remind', at: 8, plays: true }, { id: 'closer', at: 15, plays: true }, { id: 'knock', at: 25, plays: false }, { id: 'show', at: 35, plays: true }];
ok('[hunt] the ladder at x2: Remind at 16 s, Come closer at 30 s, the Knock that does not play skipped, I\'ll show you at 70 s',
  cx.huntRung(plan, 2, 15.9) === 'ask' && cx.huntRung(plan, 2, 16) === 'remind' && cx.huntRung(plan, 2, 30) === 'closer' && cx.huntRung(plan, 2, 55) === 'closer' && cx.huntRung(plan, 2, 70) === 'show',
  [15.9, 16, 30, 55, 70].map(t => cx.huntRung(plan, 2, t)));

// ---------- [stamp] ----------
ok('[stamp] a place\'s stamp when its card or stop is done; never a soon place', cx.stampOf({ kind: 'card', place: 'castle_hill' }) === 'castle_hill' && cx.stampOf({ kind: 'stop', place: 'arched_gate' }) === 'arched_gate' && cx.stampOf({ kind: 'card', place: 'hilltop_convent', soon: true }) === null);
ok('[stamp] a detail\'s stamp only by looking: the hunt\'s hold or tap names its zone', cx.stampOf({ kind: 'look', zone: 'zf_cross_2' }) === 'zone:zf_cross_2');
ok('[stamp] a card that names a zone, or Azu showing it, gives no detail stamp', cx.stampOf({ kind: 'card', zone: 'zf_cross' }) === null && cx.stampOf({ kind: 'show', zone: 'zf_cross' }) === null && cx.stampOf(null) === null);

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
