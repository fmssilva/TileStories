// test14b (Node, about 1 s): node tests/test14b.js -> PASS/FAIL per check. Round P10.9 (calls 118 Q8, 173, 174; study _4.5 E3, E2):
// E3's acts and the show's two ways, the pure rules run as the page runs them, on the Lab wall's real scene, moments and uses.
// [acts]    the earthquake scene's acts in order (c. 1700, the quake, the rebuilding, today) at Normal and Deep, each at its seconds, the
//           quake's parts and quiet shifted after act 1, the rebuilding's second;
// [quick]   Quick plays acts 1-3 in 40 s on the region (act 4 left out, and why);
// [stills]  Calm and Reduce Motion: one still an act (four; Quick three);
// [slider]  the time slider's four stops, continuous between them;
// [finale]  the show's finale at Quick, Classic and Deep: 45, 75 and 90 s, every part inside it;
// [notnow]  Not now never brings the offer back the same visit (the one pace); a new visit may offer it;
// [end]     the tour's end at the show's spot (call 177 c): the walk from the last stop to the spot counts, so the order ending by it is
//           taken (a far end too, when the walk back would cost more); a spot by the shortest order's end changes nothing; an author's
//           finale, a story's order and a jump are never changed;
// [shots]   the shots: parts grouped by time, aimed at the uses that point at the content; the film opens on the show's span (call 177 b), arrives before
//           each shot, ends on the palace; Calm glides slower, Reduce Motion cuts;
// [spot]    the good spot: step back while the view holds under 70 % of the span, then to the side towards its middle, then there; a long wall's target is
//           most of what the furthest spot can see.
// MUTATE=1 (or a list: acts, quick, stills, slider, notnow, end, shots, spot): the acts unshifted; Quick at Normal's acts; Calm's quake
//   stills; the slider snapping to stops; a show offered twice a visit; the soft rule gone; the shots ungrouped; the spot always there.
//   Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['acts', 'quick', 'stills', 'slider', 'notnow', 'end', 'shots', 'spot'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } } };
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'world/places.js', 'world/wall-moments.js'].forEach(f => load(f));
load('world/moment-plan.js', s => {
  s = mut('shots', s, 'if(cur&&!q.still&&q.t0-cur.t0<MOMENT_RULES.shot_gap_s)', 'if(false)', 'the shots ungrouped');
  s = mut('spot', s, 'say:wide<want?"back":side?"side":"ok"', 'say:"ok"', 'the spot always there');
  return s });
load('world/time-plan.js', s => {
  s = mut('acts', s, 'p.parts.forEach(function(x){x.t0+=off;x.t1+=off});p.quietAt+=off;', '', 'the quake\'s parts left unshifted');
  s = mut('quick', s, 'lk=ctx.len==="quick"||ctx.len==="deep"?ctx.len:"classic"', 'lk=ctx.len==="deep"?ctx.len:"classic"', 'Quick played as Normal');
  s = mut('stills', s, 'if(p.form!=="full"){var L=p.len_s;', 'if(false){var L=p.len_s;', 'Calm keeps the quake\'s own stills');
  s = mut('slider', s, 'k:Math.round((x-i)*1000)/1000}', 'k:Math.round(x-i)}', 'the slider snapping to its stops');
  return s });
load('services/unprompted-plan.js', s => mut('notnow', s, 'if((+st.shows||0)>=P.show_max)', 'if(false)', 'a show offered twice a visit'));
load('world/route-plan.js', s => mut('end', s, 'if(ctx.spot!=null&&!fin&&mid.length>1)', 'if(false)', 'the soft rule gone'));
const run = src => vm.runInContext(src, cx);

// ---------- [acts] ----------
const plan = (len, o) => run('(function(){var sc=D.wall.scenes[0],c=Object.assign({aud:"expert",len:"' + len + '",reduce:false,calm:false,tier:2,ageMin:12,haptics:false,fade_s:0.2,cross_s:1.5},' + JSON.stringify(o || {}) + ');return actsPlan(sc,scenePlan(sc,c),c)})()');
const q0 = run('scenePlan(D.wall.scenes[0],{aud:"expert",len:"classic",tier:2,ageMin:12})');
const pc = plan('classic'), pd = plan('deep');
const keys = p => p.acts.map(a => a.key).join();
ok('[acts] Normal: c. 1700, the quake, the rebuilding, today in order, 6 + 40 + 16 + 12 = 74 s', keys(pc) === 'c1700,quake,rebuild,today' && pc.len_s === 74 && pc.acts[1].t0 === 6 && pc.acts[1].t1 === 46 && pc.acts[2].t1 === 62, pc.acts);
ok('[acts] the quake\'s parts and its quiet line come after act 1 (each 6 s later), its sounds too', pc.parts.every((x, i) => x.t0 === q0.parts[i].t0 + 6) && pc.quietAt === q0.quietAt + 6 && pc.sounds.filter(x => x.t >= 0).every(x => x.t >= 6), { a: pc.parts.slice(0, 2), b: q0.parts.slice(0, 2) });
ok('[acts] the rebuilding\'s line at act 3\'s start (46 s); acts 3-4 on the region', pc.rebuild_s === 46 && pc.acts[2].region && pc.acts[3].region && !pc.acts[0].region, { rb: pc.rebuild_s });
ok('[acts] Deep: the same four acts, each at Deep\'s seconds (8, 60, 20, 16)', keys(pd) === 'c1700,quake,rebuild,today' && pd.len_s === 104 && pd.acts[2].t1 - pd.acts[2].t0 === 20, pd.acts);

// ---------- [quick] ----------
const pq = plan('quick');
ok('[quick] Quick: acts 1-3 in 40 s, today left out with why, on the region', keys(pq) === 'c1700,quake,rebuild' && pq.len_s === 40 && pq.scope === 'region' && pq.actsDropped.some(d => d.key === 'today' && /Quick/.test(d.why)), { acts: pq.acts, dropped: pq.actsDropped, scope: pq.scope });

// ---------- [stills] ----------
const pcalm = plan('classic', { calm: true }), prm = plan('classic', { reduce: true }), pqc = plan('quick', { calm: true });
ok('[stills] Calm: four stills, one an act (before, the cracks, the arcades, today), each its act\'s span', pcalm.stills.map(x => x.key).join() === 'before,cracks,arcades,today' && pcalm.stills.every((x, i) => x.t0 === pcalm.acts[i].t0), pcalm.stills);
ok('[stills] Reduce Motion: the same four stills; Quick at Calm: three', prm.stills.length === 4 && prm.form === 'reduced' && pqc.stills.length === 3, { rm: prm.stills, q: pqc.stills });

// ---------- [slider] ----------
// round B1: the acts' four stops are stops of the wall's Years axis (world/time-plan.js D.wall.time, actStops), at its indices 3 to 6
const ts = v => run('timeAt("years",' + v + ')'), i0 = run('stopIndex("years","c1700")');
ok('[slider] four stops in order: c. 1700, the quake, the rebuilding, today (stops of the Years axis, in its order)', run('actStops(D.wall.scenes[0])').join() === 'c1700,quake,rebuild,today' && run('timeStop("years",' + i0 + ')') === i0 && run('timeStop("years",' + (i0 + 3) + ')') === i0 + 3 && run('timeStop("years",' + (i0 + 1.6) + ')') === i0 + 2);
ok('[slider] continuous between the stops: c. 1700 alone; half the quake, half the rebuilding; a quarter of today', ts(i0).a === 'c1700' && ts(i0).k === 0 && ts(i0 + 1.5).a === 'quake' && ts(i0 + 1.5).b === 'rebuild' && ts(i0 + 1.5).k === 0.5 && ts(i0 + 2.25).b === 'today' && ts(i0 + 2.25).k === 0.25, [ts(i0), ts(i0 + 1.5), ts(i0 + 2.25)]);

// ---------- [finale] ----------
const mp = len => run('(function(){var m=momentById("alive"),u=momentParts(m,[]).map(function(p){return{id:p.use,part:"agent",run_s:4,x:0,points:true}});return momentPlan(m,{len:"' + len + '",aud:"expert",uses:u})})()');
const f = { quick: mp('quick'), classic: mp('classic'), deep: mp('deep') };
ok('[finale] the show at Quick 45 s, Classic 75 s, Deep 90 s, every part starting inside it; offered as the finale of every tour', f.quick.len_s === 45 && f.classic.len_s === 75 && f.deep.len_s === 90 && Object.values(f).every(p => p.parts.every(x => x.t0 < p.len_s)) && run('momentById("alive").finale') === true,
  { q: f.quick.len_s, c: f.classic.len_s, d: f.deep.len_s });

// ---------- [notnow] ----------
const pace = run('(function(){var t0=0,now=20*60000,st={t0:t0,often:"sometimes"},a=offerPace(st,now,"show"),s1=paceAfter(st,"show","shown",now),b=offerPace(s1,now+60000,"show"),c=offerPace(s1,now+90*60000,"show"),d=offerPace({t0:0,often:"sometimes"},now,"show");return{a:a,b:b,c:c,d:d}})()');
ok('[notnow] offered once (Not now closes it): never again the same visit, even 90 min later; a new visit may offer it', pace.a.ok && !pace.b.ok && !pace.c.ok && /one show a visit/.test(pace.b.why) && pace.d.ok, pace);

// ---------- [end] ----------
const order = (stops, ctx) => run('routeOrder(' + JSON.stringify(stops) + ',' + JSON.stringify(ctx) + ')');
// a hub route (it opens at e): the least walk ends on c, mid-wall, by the author's order; a spot by a (9 m) ends the tour there for the same walk
const HUB = [{ id: 'a', idx: 3, m: 9, role: '' }, { id: 'b', idx: 0, m: 11, role: '' }, { id: 'c', idx: 4, m: 11, role: '' }, { id: 'd', idx: 1, m: 14, role: '' }, { id: 'e', idx: 2, m: 17, role: 'both' }];
const C0 = { kind: 'flexible', here: 16, pace: 0.5, hubM: 17 }, base = order(HUB, C0), spA = order(HUB, Object.assign({ spot: 9 }, C0)), spC = order(HUB, Object.assign({ spot: 11 }, C0));
ok('[end] while the finale is a show, the tour ends by the spot to watch it from (a spot by a: it ends at a, for the same walk); a spot by the shortest order\'s end changes nothing',
  base.order[4] === 'c' && spA.order[4] === 'a' && spA.order[0] === 'e' && spA.cost === base.cost && /show's spot/.test(spA.why) && spA.spotWalkS === 0 && spC.order.join() === base.order.join() && spC.spotWalkS === 0, { base, spA, spC });
const far = [{ id: 'a', idx: 0, m: 0, role: '' }, { id: 'b', idx: 1, m: 20, role: '' }, { id: 'c', idx: 2, m: 22, role: '' }, { id: 'd', idx: 3, m: 40, role: '' }];
const far1 = order(far, { kind: 'flexible', here: 21, pace: 0.5 }), far2 = order(far, { kind: 'flexible', here: 21, pace: 0.5, spot: 40 });
ok('[end] the walk to the spot counts: a spot at the far end (40 m) takes the order ending there, though its stops walk 2 s more (the walk back would be 80 s)',
  far1.order[3] === 'a' && far2.order[3] === 'd' && far2.cost <= far1.cost + 2 && far2.spotWalkS === 0, { far1, far2 });
const S4 = [{ id: 'a', idx: 0, m: 0, role: '' }, { id: 'b', idx: 1, m: 4, role: '' }, { id: 'c', idx: 2, m: 9, role: '' }, { id: 'd', idx: 3, m: 11, role: '' }];
const finS = S4.map(s => Object.assign({}, s, { role: s.id === 'b' ? 'finale' : '' }));
const fin1 = order(finS, { kind: 'flexible', here: 5, pace: 0.5 }), fin2 = order(finS, { kind: 'flexible', here: 5, pace: 0.5, spot: 0 });
const kept1 = order(S4, { kind: 'kept', here: 5, pace: 0.5 }), kept2 = order(S4, { kind: 'kept', here: 5, pace: 0.5, spot: 0 });
const fo1 = order(S4, { kind: 'flexible', here: 5, pace: 0.5, force: 'c', spot: 0 });
ok('[end] a soft rule: an author\'s finale, a story\'s order and a jump stay as they were with a spot marked',
  fin1.order.join() === fin2.order.join() && fin2.order[3] === 'b' && kept1.order.join() === kept2.order.join() && fo1.order[0] === 'c', { fin1, fin2, kept2, fo1 });

// ---------- [shots] ----------
const boxes = { ow3: { x0: 0, y0: 0, x1: 640, y1: 115 }, rp3: { x0: 150, y0: 382, x1: 640, y1: 441 }, rp2: { x0: 468, y0: 390, x1: 482, y1: 400, points: true }, tw3: { x0: 511, y0: 300, x1: 524, y1: 318, points: true },
  dc2: { x0: 525, y0: 334, x1: 543, y1: 362, points: true }, sq1: { x0: 506, y0: 360, x1: 632, y1: 372 }, ow4: { x0: 2, y0: 332, x1: 64, y1: 352 }, rp5: { x0: 280, y0: 280, x1: 500, y1: 390, points: true } };
const sh = run('showShots(' + JSON.stringify(f.classic) + ',' + JSON.stringify(boxes) + ')');
ok('[shots] the parts grouped by time (the river\'s three in one shot), each shot aimed at its uses that point at the content (the ships, not the sky)',
  sh[0].uses.join() === 'ow3,rp3,rp2' && sh[0].box.x0 === 468 && sh[0].box.x1 === 482 && sh.some(s => s.uses.join() === 'sq1') && sh[sh.length - 1].uses.join() === 'rp5', sh.map(s => s.uses.join('+') + '@' + s.t0));
const fp = o => run('filmPath(' + JSON.stringify(sh) + ',{w:640,h:441.5},' + JSON.stringify(o) + ')');
const film = fp({}), calm = fp({ calm: true }), rm = fp({ reduce: true });
const spn = run('showSpan(' + JSON.stringify(sh) + ')'), longF = run('filmPath(' + JSON.stringify(sh) + ',{w:3840,h:441.5},{})');
ok('[shots] the film opens on the show\'s span (its first part to the palace, a tenth of room round it, never wider than the wall), arrives before each shot\'s first part (never sooner than 2 s after the last), and ends on the palace',
  film[0].shot === -1 && Math.abs(film[0].cx - (spn.x0 + spn.x1) / 2) < 0.01 && film[0].span === Math.round(Math.min(640, (spn.x1 - spn.x0) * 1.1) * 10) / 10 && film[1].t1 === 4 && film.slice(2).every((k, i) => k.t1 <= sh[i + 1].t0 && k.t1 - film[i + 1].t1 >= 2 - 1e-9) && film[film.length - 1].shot === sh.length - 1 && Math.abs(film[film.length - 1].cx - 390) < 1, film);
ok('[shots] Calm glides over 2.4 s, Reduce Motion cuts (no glide)', calm.slice(1).every(k => Math.abs(k.t1 - k.t0 - 2.4) < 0.01 || k.t0 === 0) && rm.slice(1).every(k => k.t1 === k.t0), { calm: calm.slice(1, 3), rm: rm.slice(1, 3) });
const fa = run('[filmAt(' + JSON.stringify(film) + ',0),filmAt(' + JSON.stringify(film) + ',' + film[2].t1 + ')]');
ok('[shots] on a long wall (3840) the opening frames the show\'s span, not the whole wall', longF[0].span <= (spn.x1 - spn.x0) * 1.1 + 0.1 && longF[0].span < 3840 / 4, { span: spn, open: longF[0] });
ok('[shots] the frame at the start is the opening\'s, at an arrival the shot\'s', fa[0].span === film[0].span && fa[1].shot === film[2].shot && Math.abs(fa[1].cx - film[2].cx) < 0.01, fa);

// ---------- [spot] ----------
const sp = (v, best) => run('spotGuide(' + JSON.stringify(v) + ',{x0:0,x1:600}' + (best != null ? ',' + best : '') + ')');
const s1 = sp({ x0: 250, x1: 450 }), s2 = sp({ x0: 150, x1: 650 }), s3 = sp({ x0: -60, x1: 440 }), s4 = sp({ x0: 60, x1: 560 }), s5 = sp({ x0: 250, x1: 450 }, 0.4), s6 = sp({ x0: 200, x1: 420 }, 0.36);
ok('[spot] under 70 % of the span in view: step back; then to the side towards its middle (left or right); then there', s1.say === 'back' && s2.say === 'side' && s2.side === 'left' && s3.say === 'side' && s3.side === 'right' && s4.say === 'ok', { s1, s2, s3, s4 });
ok('[spot] a long wall: the target is 95 % of what the furthest spot sees (step back under it, there over it)', s5.want === 0.38 && s5.say === 'back' && s6.want === 0.34 && s6.say === 'ok', { s5, s6 });

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
