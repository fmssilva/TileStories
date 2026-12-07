// test16m (Node only, no browser, under a second): node tests/test16m.js -> PASS/FAIL per check. Round WC-L2 (plan
// proj_guides/domains/world-container/_world-container.md §3 «Guiar na borda», D3): the edge guide's pure rule as the page runs it (vm,
// src/world/edge-guide.js; Unity's twin EdgeGuideRule + its EditMode tests).
// [stage]  the stages by the distance off the screen with 1.2.11's 2 m / 4 m: on the screen In view; 1.9 m Edge; 2 m and 3 m Squeeze
//          (t 0 and 0.5); 3.9 m Squeeze; 4 m and past Burst; behind the phone Burst; another pair (1.5 / 3) moves the steps.
// [edges]  the edge is the first crossing of the line from the screen's middle with its rectangle, the four edges (phone down: the top),
//          a corner place by the nearer crossing, the point on the edge.
// [look]   the look-away states: Away and Lost burst at once (even 1 m off), Lowered rests (nothing guides), none reads the distance;
//          the look-away rule's own states feed it (lookAwayStep: past the grace Away).
// [lights] the squeeze 1 -> 0.7 (0.85 halfway); the blink 1 at 0 and 0.25 at half its 1.2 s; the chevron half light at the Edge; the
//          glow fixed on glass (Premium) and blinking without (Playful) while squeezed, fixed in both at the burst; the chevron's turn.
// MUTATE=1 (or a list: stage, exit, look, squash): the burst read as a squeeze; the exit by the far crossing; the look ignored; the
//   squeeze to 0.5.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['stage', 'exit', 'look', 'squash'] : process.env.MUTATE.split(',')) : [];
const cx = { Math, Infinity }; vm.createContext(cx);
vm.runInContext(fs.readFileSync(path.join(LAB, 'src', 'world', 'edge-guide.js'), 'utf8'), cx);
const run = s => vm.runInContext(s, cx);
if (MUT.includes('stage')) { run('var _es=edgeStage;edgeStage=function(o,s,b,l){var r=_es(o,s,b,l);return r.stage==="burst"&&!l?{stage:"squeeze",t:1}:r}'); console.log('MUTATION: the burst read as a squeeze'); }
if (MUT.includes('exit')) { run('var _ex=edgeExit;edgeExit=function(f,t,W,H){var r=_ex(f,t,W,H);if(!r.side)return r;var dx=t.x-f.x,dy=t.y-f.y;return Math.abs(dx)*H>Math.abs(dy)*W?{side:dy<0?"t":"b",x:r.x,y:r.y}:{side:dx<0?"l":"r",x:r.x,y:r.y}}'); console.log('MUTATION: the exit by the far crossing'); }
if (MUT.includes('look')) { run('var _es2=edgeStage;edgeStage=function(o,s,b,l){return _es2(o,s,b,null)}'); console.log('MUTATION: the look ignored'); }
if (MUT.includes('squash')) { run('EDGE_RULE.squeeze_min=0.5'); console.log('MUTATION: the squeeze to 0.5'); }
const W = 390, H = 844, G = '{squeeze_m:2,burst_m:4}', PX = 2;   // 2 px per cm: 1 m off the screen = 200 px past its edge
const at = (x, y, look, g) => run(`edgeGuideOf({x:${x},y:${y}},${W},${H},${PX},${g || G},${look ? JSON.stringify(look) : 'null'})`);
const left = m => at(-m * 100 * PX, H / 2);

// [stage]
{
  const st = [at(195, 400), left(1.9), left(2), left(3), left(3.9), left(4), left(7)].map(g => g.stage + (g.stage === 'squeeze' ? ':' + g.t.toFixed(2) : ''));
  const behind = run(`edgeGuideOf({x:-1e4,y:-1e4,behind:true},${W},${H},${PX},${G},null)`).stage;
  ok('[stage] on the screen In view; 1.9 m Edge; 2 m Squeeze at its start, 3 m halfway, 3.9 m nearly full; 4 m and 7 m Burst; behind the phone Burst',
    st.join() === 'in_view,edge,squeeze:0.00,squeeze:0.50,squeeze:0.95,burst,burst' && behind === 'burst', { st, behind });
  const other = [1.4, 1.5, 2.9, 3].map(m => run(`edgeGuideOf({x:${-m * 100 * PX},y:${H / 2}},${W},${H},${PX},{squeeze_m:1.5,burst_m:3},null)`).stage);
  ok('[stage] the levels\' pair moves the steps (1.5 m / 3 m: 1.4 Edge, 1.5 Squeeze, 2.9 Squeeze, 3 Burst)', other.join() === 'edge,squeeze,squeeze,burst', other);
  const offs = [run(`edgeOffM({x:-400,y:300},${W},${H},2)`), run(`edgeOffM({x:${W + 300},y:${H + 400}},${W},${H},2)`), run(`edgeOffM({x:100,y:100},${W},${H},2)`)];
  ok('[stage] the distance off the screen on the wall: 400 px past the left edge at 2 px/cm = 2 m; a corner place by its straight distance (500 px = 2.5 m); on the screen 0',
    offs.join() === '2,2.5,0', offs);
}
// [edges]
{
  const e = [left(3), at(W + 600, H / 2), at(W / 2, -600), at(W / 2, H + 600)].map(g => g.side + '@' + Math.round(g.side === 'l' || g.side === 'r' ? g.y : g.x));
  ok('[edges] the four edges, the point where the line from the middle leaves (left, right, top: the phone down, bottom), on the place\'s line', e.join() === 'l@422,r@422,t@195,b@195', e);
  const c = at(-50, -2000), c2 = at(-2000, -50);
  ok('[edges] a corner place by the first crossing: far up and a little left leaves by the top; far left and a little up by the left',
    c.side === 't' && c2.side === 'l' && c.y === 0 && c2.x === 0, [c.side, c.x.toFixed(0), c.y.toFixed(0), c2.side, c2.x.toFixed(0), c2.y.toFixed(0)]);
}
// [look]
{
  const s = ['away', 'lost', 'lowered', 'in_view', 'edging'].map(l => left(1).stage + '/' + run(`edgeStage(1,2,4,${JSON.stringify(l)})`).stage);
  const lw7 = run('edgeStage(7,2,4,"lowered")').stage, onscr = run('edgeStage(0,2,4,"away")').stage;
  ok('[look] Away and Lost burst at once (1 m off), Lowered rests, In view and Edging read the distance; Lowered rests even 7 m off; a place on the screen is In view whatever the look',
    s.join() === 'edge/burst,edge/burst,edge/rest,edge/edge,edge/edge' && lw7 === 'rest' && onscr === 'in_view', { s, lw7, onscr });
  const la = run('(function(){var c={grace:1,tilt:45},s=null;for(var i=0;i<6;i++)s=lookAwayStep(s,{dt:0.25,dead:false,leash:true,onScreen:false,tracking:true,tilt:0},c);return s.state})()');
  ok('[look] the look-away rule feeds it: 1.5 s off the screen past the 1 s grace is Away, and Away bursts', la === 'away' && run(`edgeStage(1,2,4,"${la}")`).stage === 'burst', la);
}
// [lights]
{
  const q = [left(1.9), left(2), left(3), left(3.999), left(5)].map(g => +run(`edgeSquash(${JSON.stringify(g)})`).toFixed(3));
  ok('[lights] the squeeze across the edge: 1 at the Edge, 1 at 2 m, 0.85 at 3 m, 0.7 at 4 m, 1 at the burst (the panel gone)', q.join() === '1,1,0.85,0.7,1', q);
  const bl = [run('edgeBlink(0)'), run('edgeBlink(0.6)'), run('edgeBlink(1.2)')].map(v => +v.toFixed(3));
  const ch = [run('edgeChevronAlpha("edge",0)'), run('edgeChevronAlpha("squeeze",0)'), run('edgeChevronAlpha("burst",0.6)'), run('edgeChevronAlpha("in_view",0)'), run('edgeChevronAlpha("rest",0)')].map(v => +v.toFixed(3));
  const gl = [run('edgeGlowAlpha("squeeze",true,0.6)'), run('edgeGlowAlpha("squeeze",false,0.6)'), run('edgeGlowAlpha("burst",false,0.6)'), run('edgeGlowAlpha("edge",true,0)')].map(v => +v.toFixed(3));
  const dg = ['l', 'r', 't', 'b'].map(s => run(`edgeChevronDeg("${s}")`));
  ok('[lights] the blink 1 -> 0.25 -> 1 over 1.2 s; the chevron half light at the Edge, full squeezed, blinking at the burst, none in view or at rest; the glow fixed on glass, blinking without, fixed at the burst, none at the Edge; the chevron points out (180, 0, 270, 90)',
    bl.join() === '1,0.25,1' && ch.join() === '0.5,1,0.25,0,0' && gl.join() === '1,0.25,1,0' && dg.join() === '180,0,270,90', { bl, ch, gl, dg });
}
console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
