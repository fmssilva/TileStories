// test13z (Node, about 1 s): node tests/test13z.js -> PASS/FAIL per check. Round P10.8 (calls 115, 170; study _4.5 E2, E4 b, E5, §5.1):
// the moments' pure rules (world/moment-plan.js), the show's pace (services/unprompted-plan.js offerPace "show", round L2e) and the sound walk's shares
// (world/zone-plan.js walkWeights), run as the page runs them, on the Lab wall's real moments and uses.
// [order]   a moment's parts play in time order, whatever order they are written in; the build check names parts out of order;
// [auto]    6.3's Automatic row: every use that points at the content, left to right, one every 6 s;
// [quick]   Quick's show is 45 s: every part starts sooner and inside it, each its own run (never sped up), nothing past the end;
// [forms]   Calm: four stills cross-faded over 1.5 s with their uses; Reduce Motion: the stills, cut or 0.2 s; Fun: a beat at each
//           part's start; Expert: no beats;
// [pace]    one show a visit, none within 10 minutes of another show or a scene, never two shows in a row; How often Off leaves the
//           finale alone;
// [budget]  the show counts alone: its parts' uses at once, within the wall's 25; the build check fails one over it;
// [dusk]    the windows one by one left to right under 3 light changes a second; Calm all at once; Reduce Motion a still;
// [walk]    the sound walk's shares: 1 in a section's middle, 0.5 / 0.5 at an edge, always summing to 1, equal-power gains.
// MUTATE=1 (or a list: order, auto, quick, pace, budget, walk): parts kept as written; Automatic in the list's order; Quick at the
//   authored seconds; the pace always lets a show speak; the cost counted as nothing; the shares a hard switch. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['order', 'auto', 'quick', 'pace', 'budget', 'walk'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } } };
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
// world/time-plan.js as the page loads it: effectAlone reads its whenFitsHome (a use out of its When, the night's lanterns, counts alone; Time 80 %)
['core/state.js', 'core/effects.js', 'world/places.js', 'world/time-plan.js'].forEach(f => load(f));
load('world/moment-plan.js', s => {
  s = mut('order', s, 'function momentParts(m,uses){return(m.auto==="points"?momentAuto(uses):(m.parts||[]).slice()).sort(function(a,b){return a.at_s-b.at_s})}', 'function momentParts(m,uses){return m.auto==="points"?momentAuto(uses):(m.parts||[]).slice()}', 'the parts kept as written');
  s = mut('auto', s, '.slice().sort(function(a,b){return a.x-b.x}).map(function(u,i){return{use:u.id,at_s:i*MOMENT_RULES.auto_gap_s}})', '.map(function(u,i){return{use:u.id,at_s:i*MOMENT_RULES.auto_gap_s}})', 'Automatic in the list\'s order');
  s = mut('quick', s, 'var t0=Math.round(p.at_s*k*10)/10;', 'var t0=p.at_s;', 'Quick at the authored seconds');
  s = mut('budget', s, 'return n+(+(costs||{})[by[p.use].cost]||0)},0)}', 'return n},0)}', 'the cost counted as nothing');
  return s });
load('services/unprompted-plan.js', s => mut('pace', s, 'function offerPace(st,now,kind){st=st||{};', 'function offerPace(st,now,kind){if(kind==="show")return{ok:true,why:""};st=st||{};', 'the pace always lets a show speak'));
load('world/zone-plan.js', s => mut('walk', s, 'var o=Math.max(0,Math.min(b,s.x1)-Math.max(a,s.x0))/f;', 'var o=x>=s.x0&&x<s.x1?1:0;', 'the shares a hard switch'));
MUT.forEach(m => console.log('MUTATION: ' + m));
const J = v => JSON.parse(JSON.stringify(v));
const run = src => J(vm.runInContext(src, cx));
// the Lab wall's uses as the page reads them (wall-show.js wmUses: the template, one run, the middle on the wall; here each run's seconds
// as the page measured them on the short wall: a figure's pass, a sound, the loops)
const U = run('effectWallUses().map(function(u){var l=effectLook(u.look);return{id:u.id,part:l.o.part,cost:l.cost,points:!!u.points}})');
const RUN = { rp2: 4.3, sq1: 13.9, ow4: 4, ow1: 6.1, ow2: 3.9, ag1: 4.4, tw2: 4, dc1: 3.8 };
const X = { ow1: 320, ow2: 320, ow3: 320, ow4: 33, tw1: 570, tw2: 518, tw3: 518, sq1: 569, dc1: 580, dc2: 580, ag1: 280, rp1: 395, rp2: 475, rp3: 395, rp4: 390, rp5: 390 };
U.forEach(u => { u.run_s = RUN[u.id] || 2; u.x = X[u.id] != null ? X[u.id] : 320 });
cx.__U = U;
const ctx = o => Object.assign({ len: 'classic', aud: 'expert', reduce: false, calm: false, fade_s: 0.2, uses: U }, o);
const plan = o => { cx.__C = ctx(o); return run('momentPlan(momentById("alive"),__C)') };

// ---------- [order] ----------
const full = plan({});
const t0s = full.parts.map(p => p.t0);
ok('[order] The wall comes alive at Normal: 75 s, its 9 parts in time order (the ships, the bells left to right, the square, the carriage, the birds, the palace in light last)',
  full.len_s === 75 && full.parts.length === 9 && t0s.every((t, i) => !i || t >= t0s[i - 1]) && full.parts[full.parts.length - 1].use === 'rp5' && full.parts.map(p => p.use).indexOf('tw3') < full.parts.map(p => p.use).indexOf('dc2'), full.parts.map(p => p.use + '@' + p.t0));
cx.__M = { id: 'x', kind: 'show', len: { quick: 45, classic: 60, deep: 90 }, base_s: 60, parts: [{ use: 'rp5', at_s: 40 }, { use: 'rp2', at_s: 2 }, { use: 'tw3', at_s: 20 }], stills: [], words: { offer: 'ws_show_offer' } };
const shuffled = run('momentPlan(__M,' + JSON.stringify(ctx({})) + ')');
ok('[order] parts written out of order still play in time order (rp2 at 2 s, tw3 at 20 s, rp5 at 40 s)', shuffled.parts.map(p => p.use).join() === 'rp2,tw3,rp5', shuffled.parts.map(p => p.use + '@' + p.t0));
const probOrder = run('momentProblems([__M],__U,25,EFFECT_COSTS)');
ok('[order] ...and the build check names them out of order (and Calm without its four stills)', probOrder.some(x => /not in time order/.test(x)) && probOrder.some(x => /needs 4 stills/.test(x)), probOrder);

// ---------- [auto] ----------
const auto = run('momentAuto(__U)');
ok('[auto] 6.3\'s Automatic row: every use that points at the content (the palace in light, the ships, the bells), left to right, one every 6 s',
  auto.map(a => a.use).join() === 'rp5,rp2,tw3,dc2' && auto.map(a => a.at_s).join() === '0,6,12,18', auto);

// ---------- [quick] ----------
const quick = plan({ len: 'quick' });
ok('[quick] Quick\'s show is 45 s: every part starts sooner and inside it (the palace in light at 34.8 s, not 58)', quick.len_s === 45 && quick.parts.length === 9 && quick.parts.every(p => p.t0 < 45 && p.t1 <= 45) && quick.parts.find(p => p.use === 'rp5').t0 === 34.8, quick.parts.map(p => p.use + '@' + p.t0));
ok('[quick] ...each part plays its own run, never sped up: the ships 4.3 s, the walkers 13.9 s, a bell 6 s', (() => { const g = id => quick.parts.find(p => p.use === id); return Math.abs(g('rp2').t1 - g('rp2').t0 - 4.3) < 0.05 && Math.abs(g('sq1').t1 - g('sq1').t0 - 13.9) < 0.05 && Math.abs(g('tw3').t1 - g('tw3').t0 - 6) < 0.05 })(), quick.parts);
cx.__M2 = { id: 'y', kind: 'show', len: { quick: 45, classic: 90, deep: 90 }, base_s: 80, parts: [{ use: 'rp2', at_s: 0 }, { use: 'rp5', at_s: 80 }], stills: [], words: { offer: 'o' } };
const deep = plan({ len: 'deep' }), late = run('momentPlan(__M2,' + JSON.stringify(ctx({ len: 'quick' })) + ')');
ok('[quick] Deep is 90 s (the parts spread out: the palace in light at 69.6 s); a part starting at the end is left out, never squeezed in', deep.len_s === 90 && deep.parts.find(p => p.use === 'rp5').t0 === 69.6 && late.parts.map(p => p.use).join() === 'rp2' && late.dropped.length === 1 && /starts after/.test(late.dropped[0].why), { deep: deep.parts.map(p => p.use + '@' + p.t0), late });

// ---------- [forms] ----------
const calm = plan({ calm: true });
ok('[forms] Calm: the four stills (the river, the bells, the square, the palace in light), each a quarter, cross-faded over 1.5 s, each with its uses',
  calm.form === 'calm' && calm.stills.map(s => s.key).join() === 'river,bells,square,light' && calm.fade_s === 1.5 && calm.stills[1].t0 === 18.8 && calm.stills[1].uses.join() === 'tw3,dc2', calm.stills);
cx.__P = calm;
const mid = run('momentStillAt(__P,18.8-0.75)');
ok('[forms] ...half way through the cross-fade into the bells the river still shows with the bells half over it', mid.key === 'river' && Math.abs(mid.next - 0.5) < 0.01, mid);
const rm = plan({ reduce: true }), rmCut = plan({ reduce: true, fade_s: 0 });
ok('[forms] Reduce Motion: the same stills, a 0.2 s fade (or a cut when the app cuts)', rm.form === 'reduced' && rm.stills.length === 4 && rm.fade_s === 0.2 && rmCut.fade_s === 0, [rm.fade_s, rmCut.fade_s]);
const fun = plan({ aud: 'fun' });
ok('[forms] Fun: Azu conducts, a beat at each part\'s start; Expert none; both say the end line', fun.version === 'fun' && fun.beats.join() === t0s.filter((t, i, a) => a.indexOf(t) === i).join() && full.beats.length === 0 && fun.endLine && full.endLine, { fun: fun.beats, ex: full.beats });

// ---------- [pace] ----------
const pace = (st, now) => { cx.__S = st; return run('offerPace(__S,' + now + ',"show")') };
const M10 = 60000;
const p0 = pace({ often: 'sometimes', t0: 0 }, 30 * M10), p1 = pace({ often: 'sometimes', t0: 0, shows: 1 }, 30 * M10);
ok('[pace] a show may be offered once a visit (a second: "one show a visit")', p0.ok && !p1.ok && p1.why === 'one show a visit', [p0, p1]);
const p2 = pace({ often: 'sometimes', t0: 0, lastBig: 20 * M10, lastBigKind: 'scene' }, 28 * M10), p3 = pace({ often: 'sometimes', t0: 0, lastBig: 20 * M10, lastBigKind: 'scene' }, 30 * M10);
ok('[pace] none within 10 minutes of a scene (8 min after the earthquake: no; 10 min: yes)', !p2.ok && p2.at === 30 * M10 && p3.ok, [p2, p3]);
const p4 = pace({ often: 'sometimes', t0: 0, lastBig: 5 * M10, lastBigKind: 'show' }, 40 * M10);
ok('[pace] never two shows in a row (a show the visitor played from Watch the wall, 35 min ago)', !p4.ok && p4.why === 'never two shows in a row', p4);
const p5 = pace({ often: 'off', t0: 0 }, 30 * M10), p6 = pace({ often: 'sometimes', t0: 0, solemn: true }, 30 * M10);
ok('[pace] How often Off leaves the finale alone (it is the route\'s, not an unprompted offer); a Solemn moment holds it', p5.ok && !p6.ok, [p5, p6]);
cx.__S = {}; const after = run('(function(){var s=paceAfter({},"show","shown",1);s=paceAfter(s,"show","played",2);var t=paceAfter({},"scene","played",3);return[s,t]})()');
ok('[pace] the pace\'s record: a show offered counts once a visit, a show or a scene played starts the 10 minutes', after[0].shows === 1 && after[0].lastBig === 2 && after[0].lastBigKind === 'show' && after[1].lastBigKind === 'scene' && !after[1].shows, after);

// ---------- [budget] ----------
const costs = run('D.wall.moments.map(function(m){return momentCost(m,__U,EFFECT_COSTS)})');
const probs = run('momentProblems(D.wall.moments,__U,D.wall.budget,EFFECT_COSTS)');
ok('[budget] the show counts alone: its 9 uses at once cost 20 of the wall\'s 25 (Automatic 8, Dusk 2); the shipped moments pass the build check', costs.join() === '8,20,2' && probs.length === 0, { costs, probs });
const over = run('momentProblems(D.wall.moments,__U,15,EFFECT_COSTS)');
ok('[budget] ...with a budget of 15 the build check fails the show ("costs 20 alone")', over.some(x => /The wall comes alive.*costs 20 alone/.test(x)), over);
const amb = run('[effectCost(effectWallUses()),effectProblems(effectLooks(),effectWallUses(),D.wall.budget).length]');
ok('[budget] the uses cued In a moment stay out of the ambient budget (still 25 of 25, no problem)', amb[0] === 25 && amb[1] === 0, amb);

// ---------- [dusk] ----------
cx.__W = [{ id: 'b', x: 530 }, { id: 'a', x: 512 }, { id: 'c', x: 580 }];
const dusk = run('duskPlan(momentById("dusk"),__W,{len:"classic"})'), dCalm = run('duskPlan(momentById("dusk"),__W,{len:"classic",calm:true})'), dRm = run('duskPlan(momentById("dusk"),__W,{len:"classic",reduce:true})');
ok('[dusk] the windows glow one by one left to right, one every 0.6 s: 1.67 light changes a second (under 3)', dusk.glows.map(g => g.id + '@' + g.t0).join() === 'a@0,b@0.6,c@1.2' && dusk.hz < 3 && dusk.len_s === 30, dusk);
ok('[dusk] Calm: all at once over a slow 1.5 s fade, no flicker; Reduce Motion: a still (all on, no ramp)', dCalm.glows.every(g => g.t0 === 0 && g.ramp_s === 1.5) && dCalm.hz === 0 && dRm.glows.every(g => g.t0 === 0 && g.ramp_s === 0), [dCalm.glows, dRm.glows]);
cx.__M3 = Object.assign({}, run('momentById("dusk")'), { step_s: 0.3 });
ok('[dusk] ...the build check fails a glow every 0.3 s (3 or more light changes a second)', run('momentProblems([__M3],__U,25,EFFECT_COSTS)').some(x => /light changes a second/.test(x)));

// ---------- [walk] ----------
const secs = [{ id: 's1', x0: 0, x1: 160 }, { id: 's2', x0: 160, x1: 320 }, { id: 's3', x0: 320, x1: 480 }];
cx.__X = secs;
const w = x => run('walkWeights(__X,' + x + ',60)');
const a = w(80), e = w(160), q = w(175), g = run('walkGain(0.5)');
ok('[walk] in a section\'s middle its sound alone (1); at the edge two sections 0.5 / 0.5; a quarter into the fade 0.25 / 0.75', a.s1 === 1 && a.s2 === 0 && e.s1 === 0.5 && e.s2 === 0.5 && q.s1 === 0.25 && q.s2 === 0.75, { a, e, q });
ok('[walk] ...the shares always sum to 1, the wall\'s ends included; the gains equal-power (0.5 -> 0.707)', [0, 40, 155, 200, 330, 479, 480].every(x => { const r = w(x); return Math.abs(Object.values(r).reduce((s, v) => s + v, 0) - 1) < 0.002 }) && Math.abs(g - 0.7071) < 0.001, [0, 480].map(w));

console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
