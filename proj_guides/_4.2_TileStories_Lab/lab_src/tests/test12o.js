// test12o (Node only, no browser): node tests/test12o.js -> PASS/FAIL per check. Round P9.0 (call 106): the world tour's pure rules,
// run as the page runs them (vm): src/world/balloon-leash.js (BalloonLeashRule), src/world/look-away.js (LookAwayRule) and
// src/world/tour-stage.js (TourStageResolver).
// [leash]   the leash from the standing spot's angle (2.6 m at 25 degrees -> 1.2 m, and back 25 degrees); the dead zone is the middle
//           share each way; in the dead zone the anchor rests at home; out of it, it goes toward the look but never past the leash
//           from home; the reach and past read the look's distance from the place.
// [spring]  critically damped: from rest it never passes its target and is within 2 % at its settle time (0.35 s), at 60 fps and at
//           one long frame alike; Fun's (zeta 0.7) passes once, softly (under 10 %), and settles; the string sags slack and runs straight
//           and thinner stretched, 8 points from the place to the balloon.
// [look]    the five states from their inputs: in view, edging, away past the leash, away after the grace off screen (not before),
//           lowered after 1.5 s tilted (not a glance), Rest at once, lost; the return only once the place is back in the dead zone;
//           a step waits only when away and its stage needs the wall.
// [stage]   a step's Where when its kind allows it, else its kind's default, else the balloon; a missing part one stage quieter (and
//           says so); Reduce Motion takes Out of the wall to On the wall; the size per stage (the wall acts Bead, tells Caption, asks
//           Panel) and one size up to the card.
// MUTATE=1 (or a list: leash, spring, look, stage): the leash clamp ignored; the spring underdamped for everyone; the grace ignored;
//   the fallback ignored.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['leash', 'spring', 'look', 'stage'] : process.env.MUTATE.split(',')) : [];
const cx = { Math, Infinity }; vm.createContext(cx);
['world/balloon-leash.js', 'world/look-away.js', 'world/tour-stage.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', f), 'utf8'), cx));
const run = s => vm.runInContext(s, cx);
if (MUT.includes('leash')) { run('leashTarget=function(home,place,look,leash,dead){return dead?{x:home.x,y:home.y}:{x:look.x,y:look.y,reach:1,past:false}}'); console.log('MUTATION: the leash clamp ignored'); }
if (MUT.includes('spring')) { run('var _sa=springAxis;springAxis=function(x,v,to,dt,s,z){return _sa(x,v,to,dt,s,0.4)}'); console.log('MUTATION: the spring underdamped for everyone'); }
if (MUT.includes('look')) { run('var _la=lookAwayStep;lookAwayStep=function(p,i,c){return _la(p,i,{grace:0,tilt:c.tilt})}'); console.log('MUTATION: the grace ignored'); }
if (MUT.includes('stage')) { run('tourStageResolve=function(w,d,h,r){return{stage:d?d.def:"balloon",from:"kind",fell:""}}'); console.log('MUTATION: the fallback ignored'); }

// [leash]
{
  const L = run('leashFromAngle(2.6,25)'), A = run('leashAngle(2.6,1.2)');
  const inD = run('[inDeadZone(195,422,390,844,0.6),inDeadZone(70,422,390,844,0.6),inDeadZone(195,150,390,844,0.6),inDeadZone(79,170,390,844,0.6)]');
  const home = { x: 100, y: 100 }, place = { x: 90, y: 110 };
  const rest = run(`leashTarget(${JSON.stringify(home)},${JSON.stringify(place)},{x:160,y:100},40,true)`);
  const near = run(`leashTarget(${JSON.stringify(home)},${JSON.stringify(place)},{x:120,y:100},40,false)`);
  const far = run(`leashTarget(${JSON.stringify(home)},${JSON.stringify(place)},{x:300,y:100},40,false)`);
  const dFar = Math.hypot(far.x - home.x, far.y - home.y);
  ok('[leash] 25 degrees from 2.6 m is 1.2 m, and 1.2 m is 25 degrees back; the dead zone is the middle 60 % each way (its edges 78 / 312 px across, 169 / 675 px down a 390 x 844 phone)',
    L === 1.2 && A === 25 && inD.join() === 'true,false,false,true', { L, A, inD });
  ok('[leash] in the dead zone the anchor rests at home; out of it, it goes to the look while within the leash, and stops at the leash (40) from home on the line to a farther look; reach and past read the look from the place',
    rest.x === 100 && rest.y === 100 && Math.abs(near.x - 120) < 1e-9 && Math.abs(dFar - 40) < 1e-9 && far.y === 100 && far.past === true && near.past === false && Math.abs(near.reach - Math.hypot(30, 10) / 40) < 1e-9,
    { rest, near, far: [far.x, far.y, far.past], dFar });
}
// [spring]
{
  const sim = (zeta, dt, T) => run(`(function(){var s={x:0,y:0,vx:0,vy:0},mx=0,mn=1e9,cross=0,last=0,t=0,at=null;while(t<${T}-1e-9){s=springStep(s,{x:100,y:0},${dt},0.35,${zeta});t+=${dt};if(s.x>mx)mx=s.x;if(s.x>100.5&&last===0)last=1;if(last===1&&s.x<100){last=2;cross++}if(last===2&&s.x<mn)mn=s.x;if(at===null&&t>=0.35-1e-9)at=s.x}return{max:mx,min:mn,end:s.x,cross:cross,at:at}})()`);
  const c60 = sim(1, 1 / 60, 1.2), c1 = run('springStep({x:0,y:0,vx:0,vy:0},{x:100,y:0},0.35,0.35,1).x'), fun = sim(0.7, 1 / 60, 2);
  ok('[spring] critically damped (zeta 1): from rest it never passes its target (max ' + c60.max.toFixed(3) + '), it is within 2 % at its settle time 0.35 s (at ' + (c60.at || 0).toFixed(2) + '), and one long frame of 0.35 s lands at the same place (the closed form)',
    c60.max <= 100 + 1e-9 && c60.at >= 98 && Math.abs(c1 - c60.at) < 0.05, { c60, c1 });
  ok('[spring] Fun (zeta 0.7): one soft overshoot (over 0.5 %, under 10 %), and once back no second swing past 0.5 % under its target, then it settles (within 0.5 % at 2 s)',
    fun.max > 100.5 && fun.max < 110 && fun.cross === 1 && fun.min > 99.5 && Math.abs(fun.end - 100) < 0.5, fun);
  const slack = run('stringShape({x:0,y:0},{x:100,y:0},0,2)'), taut = run('stringShape({x:0,y:0},{x:100,y:0},1,2)');
  ok('[spring] the string: 8 points from the place to the balloon; slack it sags (its middle lower), stretched it runs straight and thins to 0.9 of its 2 px',
    slack.pts.length === 8 && slack.pts[0].x === 0 && slack.pts[7].x === 100 && slack.pts[3].y > 15 && taut.pts.every(p => Math.abs(p.y) < 1e-9) && Math.abs(taut.width - 0.9) < 1e-9 && slack.width === 2,
    { sagMid: slack.pts[3].y, taut: taut.width });
}
// [look]
{
  const cfg = '{grace:1,tilt:45}', base = 'dt:0.1,dead:true,leash:true,onScreen:true,tracking:true,tilt:0,rest:false';
  const st = (prev, inp) => run(`lookAwayStep(${prev},{${base},${inp}},${cfg})`);
  const inView = st('null', ''), edging = st('null', 'dead:false'), past = st('null', 'dead:false,leash:false');
  const off09 = st('{state:"edging",off:0.8,low:0}', 'dead:false,onScreen:false'), off10 = st('{state:"edging",off:0.9,low:0}', 'dead:false,onScreen:false');
  const glance = st('{state:"in_view",off:0,low:1.3}', 'tilt:60'), lowered = st('{state:"in_view",off:0,low:1.4}', 'tilt:60'), rest = st('null', 'rest:true'), lost = st('null', 'tracking:false');
  const back1 = st('{state:"away",off:0,low:0}', 'dead:false'), back2 = st('{state:"away",off:0,low:0}', '');
  ok('[look] in view, edging out of the dead zone, away past the leash; off the screen away only at the grace (0.9 s edging, 1.0 s away); lowered after 1.5 s tilted (1.4 s is a glance), Rest at once; lost without tracking',
    inView.state === 'in_view' && edging.state === 'edging' && past.state === 'away' && off09.state === 'edging' && off10.state === 'away' && glance.state === 'in_view' && lowered.state === 'lowered' && rest.state === 'lowered' && lost.state === 'lost',
    [inView, edging, past, off09, off10, glance, lowered, rest, lost].map(x => x.state));
  const waits = run('[lookAwayWaits("away","wall"),lookAwayWaits("away","balloon"),lookAwayWaits("edging","wall"),lookAwayWaits("lost","out"),stageNeedsWall("full")]');
  ok('[look] the return only once the place is back in the dead zone (within the leash but outside it stays away); a step waits only when away or lost and its stage needs the wall (On the wall yes, the balloon no)',
    back1.state === 'away' && back2.state === 'in_view' && waits.join() === 'true,false,false,true,false', { back1: back1.state, back2: back2.state, waits });
}
// [stage]
{
  const decl = '{def:"wall",allow:["balloon"]}', has = 'function(s){return s!=="wall"}';
  const r = run(`[tourStageResolve("balloon",${decl},null,false),tourStageResolve("",${decl},null,false),tourStageResolve("out",${decl},null,false),tourStageResolve("",null,null,false),tourStageResolve("",${decl},${has},false),tourStageResolve("",{def:"out",allow:["full"]},null,true)]`);
  ok('[stage] the step\'s Where when its kind allows it (balloon, from the step), else its kind\'s default (On the wall, an Out of the wall it does not allow ignored), else the balloon; a missing part one stage quieter, saying from where; Reduce Motion takes Out of the wall to On the wall',
    r[0].stage === 'balloon' && r[0].from === 'step' && r[1].stage === 'wall' && r[1].from === 'kind' && r[2].stage === 'wall' && r[3].stage === 'balloon' && r[3].from === 'default' && r[4].stage === 'balloon' && r[4].fell === 'wall' && r[5].stage === 'wall',
    r.map(x => x.stage + '/' + x.from + (x.fell ? '/fell:' + x.fell : '')));
  const sz = run('var T={wall:"bead",tell:"caption",ask:"panel"};[balloonSizeFor("wall",false,T),balloonSizeFor("out",false,T),balloonSizeFor("balloon",false,T),balloonSizeFor("balloon",true,T),balloonSizeFor("wall",true,T),balloonSizeUp("bead"),balloonSizeUp("caption"),balloonSizeUp("panel"),stageQuieter("card")]');
  ok('[stage] the size per stage: the wall acts Bead (On the wall, Out of the wall), the guide tells Caption, the step asks Panel (asked on the wall, a Bead: the stage of the wall wins); a tap one size up, past Panel the card; nothing is quieter than the card',
    sz.join() === 'bead,bead,caption,panel,bead,caption,panel,card,card', sz);
}
console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
process.exit(fails ? 1 : 0);
