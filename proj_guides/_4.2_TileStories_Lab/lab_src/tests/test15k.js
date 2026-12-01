// test15k (Playwright + the installed Edge, about 2 min): node tests/test15k.js -> PASS/FAIL per check. Round L1b, the design direction
// on the first flow. The console scenes (components/ds-scenes.js: ds_components, ds_flow) are pressed as the developer presses them.
// [families] ds_components: in Premium / Playful x light / dark, app chrome (the search), content on the wall (On tap's tag, a place's
//            name) and system notices (offline) each read from what the phone draws (ground, face, shape); every two families differ in
//            at least 2 of the 3; no notice is glass, serif or drawn; no chrome takes the motif; the content is serif (Premium) or drawn
//            (Playful). Scores printed as FAMILIES lines for the report.
// [presets]  services/motion.js MOTION_PRESETS: each preset's class plays its own keyframe on its duration and easing tokens (no literal);
//            under Reduce Motion every preset is the 0.2 s fade; Still (fx-still) none.
// [roles]    On tap in Playful (Button colours Soft by role): its row's discs take at least 3 role colours, exactly one saturated fill (the
//            main, Story); in Premium (Accent) every disc keeps the action ground and the first action is the white pill on the picture.
// [flow]     ds_flow in Premium light: Start, Hello, Who's exploring, the consent, the labels, On tap, the card, never two filled buttons.
// MUTATE=1 (or a list: families, presets, roles): the notice's plate back to glass; Pop's keyframe literal; the role classes dropped.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['families', 'presets', 'roles'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15k")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;P.profile.motion="reduced";emit("profileChanged","t15k");try{storyList().forEach(function(x){stMemPut(storyOffered(stMem(),x.id,rtNow()))})}catch(e){};""');
    const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return r})`);
    if (MUT.includes('families')) await R('(function(){var st=document.createElement("style");st.textContent=".ts-app .ts-message--system{background:var(--ts-app-glass)!important;backdrop-filter:blur(8px)!important}";document.head.appendChild(st)})();""');
    if (MUT.includes('presets')) await R('(function(){var st=document.createElement("style");st.textContent=".ts-enter--pop{animation-duration:280ms!important}";document.head.appendChild(st)})();""');
    if (MUT.includes('roles')) await R('actionRole=function(){return""};""');

    // ---------- [families] ----------
    const fam = await scene('ds_components');
    Object.keys(fam[2]).forEach(k => console.log('FAMILIES ' + k + ' ' + JSON.stringify(fam[2][k].scores) + ' chrome ' + JSON.stringify(fam[2][k].chrome) + ' content ' + JSON.stringify(fam[2][k].content) + ' system ' + JSON.stringify(fam[2][k].system)));
    ok('[families] every two families differ in at least 2 of ground, face and shape, in the four looks', fam[0], fam[1]);
    const looks = Object.values(fam[2]);
    ok('[families] no system notice is glass, serif or drawn; no chrome takes the motif', looks.every(o => o.system && o.system.ground !== 'glass' && o.system.face !== 'serif' && o.system.shape !== 'drawn' && o.chrome && ['arch', 'scallop', 'cartouche', 'drawn'].indexOf(o.chrome.shape) < 0), looks.map(o => [o.chrome, o.system]));
    ok('[families] content is serif with the motif (Premium) or drawn (Playful); a place\'s name on the wall is the content plate', fam[2]['premium light'].content.face === 'serif' && fam[2]['premium light'].content.shape === 'arch' && fam[2]['playful light'].content.shape === 'drawn' && looks.every(o => o.label && o.label.family === 'content' && o.label.face === 'display'), [fam[2]['premium light'].content, fam[2]['playful light'].content, looks.map(o => o.label)]);
    tsec('families');

    // ---------- [presets] ----------
    const pre = await J(`(function(){P.profile.motion="phone";emit("profileChanged","t15k");renderAll(false);var host=document.createElement("div");ph.appendChild(host);var out={};
      MOTION_PRESETS.forEach(function(x){var e=document.createElement("div");host.appendChild(e);if(x.key==="exit")e.className="ts-exit--fade";else uiEnter(e,x.key,2);var c=getComputedStyle(e);out[x.key]={name:c.animationName,dur:c.animationDuration,ease:c.animationTimingFunction,
        want:themeVar(x.dur),delay:c.animationDelay}});
      P.profile.motion="reduced";emit("profileChanged","t15k");var red={};[].forEach.call(host.children,function(e,i){var c=getComputedStyle(e);red[MOTION_PRESETS[i].key]=c.animationName+" "+c.animationDuration});
      host.classList.add("fx-still");var still=[].map.call(host.children,function(e){return getComputedStyle(e).animationName});host.remove();return{full:out,red:red,still:still}})()`);
    const keyOf = { rise: 'tsRise', pop: 'tsPop', fade: 'tsFade', grow: 'tsGrow', reveal: 'tsReveal', drop: 'tsDrop', slide: 'tsSlide', side: 'tsSide', exit: 'tsOut' };
    const badFull = Object.keys(pre.full).filter(k => pre.full[k].name !== keyOf[k] || parseFloat(pre.full[k].dur) !== parseFloat(pre.full[k].want));
    ok('[presets] each preset plays its own keyframe on its duration token (' + Object.keys(pre.full).length + ')', badFull.length === 0 && Object.keys(pre.full).length === 9, badFull.map(k => [k, pre.full[k]]));
    ok('[presets] a staggered item waits its place x --ts-stagger (item 2: 0.08 s)', Math.abs(parseFloat(pre.full.rise.delay) - 0.08) < 0.005, pre.full.rise);
    const badRed = Object.keys(pre.red).filter(k => k !== 'exit' && !/^tsFade 0\.2s$/.test(pre.red[k]));
    ok('[presets] under Reduce Motion every entrance preset is the 0.2 s fade', badRed.length === 0, pre.red);
    ok('[presets] Still: no preset plays', pre.still.every(n => n === 'none'), pre.still);
    tsec('presets');

    // ---------- [roles] ----------
    const roles = await J(`(function(){var o={};[["playful","light"],["premium","light"]].forEach(function(l){P.profile.style=l[0];P.profile.mode=l[1];emit("profileChanged","t15k");renderAll(false);appTapDemo(0)});return 1})()`);
    const rd = async look => { await R(`P.profile.style="${look}";P.profile.mode="light";emit("profileChanged","t15k");renderAll(false);appTapDemo(0);""`); await W(900);
      return J(`(function(){var bs=[].slice.call(ph.querySelectorAll(".tapc .tap-row .tap-b"));return bs.map(function(b){var d=b.querySelector(".ts-ibtn__disc")||b,c=getComputedStyle(d),v=themeRgbaCss(c.backgroundColor);
        var mx=Math.max(v[0],v[1],v[2]),mn=Math.min(v[0],v[1],v[2]);return{a:b.dataset.tapact,bg:c.backgroundColor,sat:mx?(mx-mn)/mx:0,light:themeLum(v),pill:b.classList.contains("ts-btn")}})})()`) };
    const pl = await rd('playful'), pm = await rd('premium');
    const plBg = new Set(pl.map(x => x.bg)), saturated = pl.filter(x => x.sat > 0.55 && x.light < 0.2);
    ok('[roles] Playful: On tap\'s discs take at least 3 role colours, exactly one saturated fill (Story)', pl.length >= 4 && plBg.size >= 4 && saturated.length === 1 && saturated[0].a === 'card', pl);
    ok('[roles] Premium: the first action is the white pill on the picture, the others keep one ground', pm.length >= 4 && pm[0].pill && pm[0].light > 0.9 && new Set(pm.slice(1).map(x => x.bg)).size === 1, pm);
    tsec('roles');

    // ---------- [flow] ----------
    await R('P.profile.style="premium";P.profile.mode="light";P.profile.motion="reduced";emit("profileChanged","t15k");LAB.dsHold=700;D.app.feedback.metrics=true;P.fb.consent=null;renderAll(false);""');
    const fl = await scene('ds_flow');
    ok('[flow] ds_flow steps Start, Hello, Who\'s exploring, consent, labels, On tap and the card, never two filled buttons', fl[0] && fl[2].length === 7, fl);
    tsec('flow');
  } catch (e) { fails++; console.log('FAIL exception ' + (e && e.stack || e)) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  process.exit(fails ? 1 : 0);
})();
