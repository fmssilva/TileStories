// The matrix pass's runner (round P10.13; world/matrix-scenes.js): opens the Lab page over the local server, runs the console's mx_* scenes
// named, prints PASS / FAIL per scene and one "MATRIX <row> <cells json>" line each (the table of _4.11 §7 is made from them).
// MUTATE=1 (the mutation "shown"): every row's part reported outside the phone, so every cell breaks and each scene turns red.
// MUTATE=rows (80 → 100 %): the ✦ menu's rows may shrink again (item 207's break): the rows started from the ✦ menu break at Fun and text L.
const { chromium, labUrl } = require('./pw');
module.exports = async function mxRun(name, ids) {
  let fails = 0; const ok = (n, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + n + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1500) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['shown'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
    await p.addStyleTag({ content: '#ptool{visibility:hidden!important}' });
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("' + name + '")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""');
    await W(500);
    if (MUT.includes('shown')) await R('mxShown=function(){return "mutated: outside"};""');
    // the mutation "rows" (80 → 100 %): the ✦ menu's rows may shrink again (item 207's fix taken out); the matrix's row check catches it
    // where the menu is longest (Fun at text L), so the rows started from the ✦ menu turn red
    if (MUT.includes('rows')) await p.addStyleTag({ content: '.gbmenu .ts-row,.gbmenu>*{flex-shrink:1!important;min-height:0!important;overflow:hidden!important}' });
    MUT.forEach(m => console.log('MUTATION: ' + m));
    for (const id of ids) {
      const s = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="' + id + '"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 280000))]);
      const t = await J('MX.table["' + id + '"]||{}');
      console.log('MATRIX ' + id + ' ' + JSON.stringify(t));
      ok('[scene] the console\'s ' + id + ' passes: ' + (s && s.note ? s.note.slice(0, 300) : s), s && s.ok === true, s);
      await W(300);
    }
  } catch (e) { ok('the run finished: ' + e.message, false) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
};
