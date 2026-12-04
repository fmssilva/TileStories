// test15l (Playwright + the installed Edge, about 3 min): node tests/test15l.js -> PASS/FAIL per check. Round L1c, the developer's addendum:
// the wall may be outdoors, so the contrast is measured on what is drawn, never on tokens.
// [contrast] the first flow (components/ds-scenes.js DS_FLOW_STEPS + DS_MORE_STEPS: Start, Hello, Who's exploring, the consent, the labels
//            and pointers with the search and the bar, On tap, the card, the offline notice, the card at Full) x the four looks x three
//            camera walls (as photographed, a sunlit wall of white tiles: Camera light 1, a shaded wall: 0.1), each step settled (Reduce
//            Motion): every visible word and icon's ink against the real pixels behind its box (a capture with the words and icons hidden,
//            dsInkHide), the worst pixel (the lightest under dark ink, the darkest under light ink): words 4.5:1, large words (24 px, or
//            19 px bold) and icons 3:1. Each failure named (element, look, wall, step, ratio); the 5 worst printed as WORST lines.
// [measure]  (round L-dup) the measure on a drawn ground of black, grey and white thirds under dark ink (#333): the worst pixel is the black
//            one (1.66:1), never the white (12.6:1, the best case the measure used to take).
// [bright]   on the sunlit wall Bright light is on (Auto, past its threshold) in every look, off on the others.
// MUTATE=1: the glass and the plates transparent: [contrast] goes red. MUTATE=measure: the lightest pixel taken (the old best case):
//   [measure] goes red (the walk is skipped).
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 2400) : '')); };
  const MUT = !!process.env.MUTATE && process.env.MUTATE !== 'measure', MUTM = process.env.MUTATE === 'measure';
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now();
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15l")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;P.profile.motion="reduced";D.app.feedback.metrics=true;emit("profileChanged","t15l");try{storyList().forEach(function(x){stMemPut(storyOffered(stMem(),x.id,rtNow()))})}catch(e){};""');
    if (MUT) { await R('(function(){var st=document.createElement("style");st.textContent=".ts-app,.ts-app *{--ts-app-glass:rgba(0,0,0,0)!important;--ts-chrome-glass:rgba(0,0,0,0)!important;--ts-glass-ground:rgba(0,0,0,0)!important}";document.head.appendChild(st)})();""'); console.log('MUTATION: the glass transparent') }
    if (MUTM) { await R('dsInkKey=function(ink,c){return-themeLum(c)};""'); console.log('MUTATION: measure (the lightest pixel)'); }
    const ms = await J(`(function(){var pr=ph.getBoundingClientRect(),w=Math.round(pr.width),cv=document.createElement("canvas");cv.width=w;cv.height=20;var x=cv.getContext("2d");
      [["#000",0],["#808080",1],["#fff",2]].forEach(function(f){x.fillStyle=f[0];x.fillRect(Math.floor(w*f[1]/3),0,Math.ceil(w/3),20)});
      return dsInkMeasure(cv.toDataURL("image/png").split(",")[1],[{what:"t",kind:"text",ink:[51,51,51,1],box:{x:0,y:0,w:pr.width,h:10}}])})()`);
    const mr = ms.worst[0] || {};
    ok('[measure] dark ink (#333) over black, grey and white: the worst pixel is the black one (' + mr.ratio + ':1, ' + JSON.stringify(mr.worst) + ')', ms.parts === 1 && mr.ratio > 1.6 && mr.ratio < 1.75 && (mr.worst || []).join() === '0,0,0', ms);
    if (!MUTM) {
    const steps = await J('DS_FLOW_STEPS.concat(DS_MORE_STEPS).map(function(s){return s[0]})');
    const walls = [['photo', 'null'], ['sun', '1'], ['shade', '0.1']], looks = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
    const bad = [], worst = [], bright = []; let parts = 0;
    for (const [wl, cl] of walls) for (const [look, mode] of looks) {
      await R(`P.profile.style="${look}";P.profile.mode="${mode}";P.fb.consent=null;ui.fbx.consent=false;LAB.camLight=${cl};D.app.brightLight.mode="auto";emit("profileChanged","t15l");renderAll(false);camLightPaint();""`);
      for (const st of steps) {
        await R(`DS_FLOW_STEPS.concat(DS_MORE_STEPS).filter(function(s){return s[0]==="${st}"})[0][1]();camLightPaint();""`); await W(900);
        await R('window._parts=dsInkParts();dsInkHide(true);""'); await W(80);
        const png = await p.locator('#ph').screenshot();
        await R('dsInkHide(false);""');
        await p.evaluate(x => { window.__shot = x }, png.toString('base64'));
        const r = await J('dsInkMeasure(window.__shot,window._parts)');
        parts += r.parts;
        r.fails.forEach(f => bad.push([look + ' ' + mode, wl, st, f.what, f.kind, f.ratio, f.need]));
        r.worst.forEach(w => worst.push([w.ratio / w.need, look + ' ' + mode, wl, st, w.what, w.ratio]));
        if (st === 'labels') bright.push([wl, look + ' ' + mode, await J('ph.classList.contains("ts-sun-bright")')]);
      }
    }
    await R('LAB.camLight=null;camLightPaint();""');
    worst.sort((a, c) => a[0] - c[0]); worst.slice(0, 5).forEach(w => console.log('WORST ' + JSON.stringify(w.slice(1))));
    bad.forEach(f => console.log('CONTRAST FAIL ' + JSON.stringify(f)));
    ok('[contrast] every word (4.5:1) and icon and large word (3:1) on what is drawn, ' + steps.length + ' steps x 4 looks x 3 walls (' + parts + ' parts measured)', bad.length === 0 && parts > 600, bad.slice(0, 20));
    ok('[bright] Bright light on the sunlit wall in every look, off on the others', bright.every(x => x[2] === (x[0] === 'sun')), bright);
    }
  } catch (e) { fails++; console.log('FAIL exception ' + (e && e.stack || e)) }
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  process.exit(fails ? 1 : 0);
})();
