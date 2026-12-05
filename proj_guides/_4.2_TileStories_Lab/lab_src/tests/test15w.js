// test15w (Playwright + the installed Edge, about 1 min): node tests/test15w.js -> PASS/FAIL per check. Round V4 (the validation of the
// Unity blocks M3i and M3j: the markers on the real wall, the wall's keep-out): the wall's names on the long wall, swept along it.
// [land]     a phone held sideways (its action bar a rail at the right): the names show (before V4 every one hid: the rail's top read
//            as the foot of the band) and none reaches under the rail;
// [keepout]  a phone held up, the wall swept at two zooms: no shown name lies under an edge pointer (a pointer is a keep-out box: the
//            name moves beside it);
// [offedge]  the same sweep: no name is drawn past the screen's edge (a place just off the screen shows no name peeking in);
// [timeland] a phone held sideways, the time control opened from the ✦: it stands on the screen, left of the rail (before V4 it sat
//            above the screen, unseen, and hid every name), the names over it still show and no pointer shows through it.
// MUTATE=1 (or a list: land, keepout, offedge, timeland): the band ends at the rail's top again; the pointers are no keep-out; an
// off-screen place's name is drawn; the control is placed above the rail's top again (the pointer check: run without the fix in pointing.js). Each turns its check red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['land', 'keepout', 'offedge', 'timeland'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
    await p.goto(labUrl('#probe', { wall: 'long' })); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    // the wall as the visitor finds it: no tour, no guide, no offer; the camera frontal; the device and the look set as Settings sets them
    const base = dev => 'if(G.on)stopTour();gdStop("t15w");closeOverlays();D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.noCamera=false;LAB.wall="lisbon";' +
      'P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";P.profile.lang="en";var __m=sgMem();__m.offered=Object.assign(__m.offered||{},{"tod:hour":true,"tod:date":true});' +
      'ui.device="' + dev + '";P.profile.theme="premium";P.profile.mode="light";P.profile.text="m";emit("profileChanged","t15w");goScreen("main",{stop:"closed",reset:true});renderPhone(false);""';
    // the camera centred on a wall point (plane units) at a zoom, frontal
    const at = (x, z) => 'var pl=D.wall.plane;ui.camZoom=' + z + ';ui.camYaw=ui.camPitch=ui.camRoll=0;var g=camGeom(),sx=g.W-g.dw,sy=g.H-g.dh;ui.camX=sx?Math.max(0,Math.min(1,(g.W/2-' + x + '/pl.w*g.dw)/sx)):.5;ui.camY=.5;camPaint();renderPhone(false);worldKick();""';
    if (MUT.includes('land')) await R('var __wb=worldBand;worldBand=function(o){var r=__wb(o),e=o&&o.units,br=ph.querySelector(".mainc .mn-bar");if(e&&br)r.y1=Math.min(r.y1,(br.offsetTop-6-e.g.oy)/e.sc);return r};""');
    if (MUT.includes('keepout')) await R('extPoint("world.labelChrome").length=0;""');
    if (MUT.includes('timeland')) await R('var __td=tcDraw;tcDraw=function(){var r=__td.apply(null,arguments),el=ph.querySelector(".tc--menu");if(el){el.style.bottom=(ph.offsetHeight+8)+"px";el.style.right=""}return r};""');
    if (MUT.includes('offedge')) await R('var __lp=labelsPlace;labelsPlace=function(){var r=__lp.apply(null,arguments);r.forEach(function(x){if(x&&x.off)x.hidden=false});return r};""');
    // the names as placed this frame (phone px), the pointers placed, the rail's left edge
    const SNAP = '(function(){var L=(WORLD.placed||[]).filter(function(q){return!q.hidden}).map(function(q){return{id:q.id,x:q.x,y:q.y,w:q.w,h:q.h}}),' +
      'P=[].filter.call(ph.querySelectorAll(".mn-ptr.placed"),function(e){return!e.hidden}).map(function(e){return{x:parseFloat(e.style.left),y:parseFloat(e.style.top),w:e.offsetWidth,h:e.offsetHeight}}),' +
      'br=ph.querySelector(".mainc .mn-bar");return{W:ph.offsetWidth,H:ph.offsetHeight,L:L,P:P,rail:br&&br.offsetHeight>br.offsetWidth?br.offsetLeft:null}})()';
    const xs = []; for (let x = 150; x <= 3750; x += 150) xs.push(x);
    const sweep = async (dev, zooms) => { const out = []; await R(base(dev)); await W(800);
      for (const z of zooms) for (const x of xs) { await R(at(x, z)); await W(260); await R('worldKick();""'); await W(120); out.push(Object.assign({ x, z }, await J(SNAP))); } return out; };
    const hit = (a, c) => a.x < c.x + c.w && c.x < a.x + a.w && a.y < c.y + c.h && c.y < a.y + a.h;
    // [land]
    const land = await sweep('phone_l', [1, 1.6]);
    const shown = land.reduce((n, s) => n + s.L.filter(q => q.x + q.w > 0 && q.x < s.W).length, 0), under = [];
    land.forEach(s => { if (s.rail != null) s.L.forEach(q => { if (q.x + q.w > s.rail + 1 && q.x < s.W) under.push(s.x + ':' + q.id) }) });
    ok('[land] a phone held sideways: the wall\'s names show along the wall (' + shown + ' over ' + land.length + ' views)', shown >= 10, { shown });
    ok('[land] none of them reaches under the action bar\'s rail', !under.length && land.some(s => s.rail != null), { under, rail: land[0].rail });
    // [keepout] and [offedge]
    const up = await sweep('phone_p', [1.2, 2.2]), cov = [], cut = [];
    up.forEach(s => s.L.forEach(q => { if (q.x + q.w <= 0 || q.x >= s.W) return; s.P.forEach(c => { if (hit(q, c)) cov.push(s.x + '@' + s.z + ':' + q.id) });
      if (q.x < -0.5 || q.x + q.w > s.W + 0.5) cut.push(s.x + '@' + s.z + ':' + q.id + ' ' + Math.round(q.x) + '+' + Math.round(q.w)) }));
    const ptrs = up.reduce((n, s) => n + s.P.length, 0);
    ok('[keepout] no shown name lies under an edge pointer (' + ptrs + ' pointers over ' + up.length + ' views)', ptrs > 0 && !cov.length, { cov: cov.slice(0, 12) });
    ok('[offedge] no name is drawn past the screen\'s edge', !cut.length, { cut: cut.slice(0, 12) });
    // [timeland]
    await R(base('phone_l')); await W(800); await R(at(1050, 1.3)); await W(300);
    await R('tcShow({host:"menu"});setTime("years",0,"editor");renderPhone(false);worldKick();""'); await W(900);
    const tl = await J('(function(){var t=ph.querySelector(".tc--menu"),br=ph.querySelector(".mainc .mn-bar");if(!t)return null;var pr=ph.getBoundingClientRect(),r=t.getBoundingClientRect(),k=pr.width/ph.offsetWidth;' +
      'return{t:(r.top-pr.top)/k,b:(r.bottom-pr.top)/k,r:(r.right-pr.left)/k,rail:br.offsetLeft,H:ph.offsetHeight,names:(WORLD.placed||[]).filter(function(q){return!q.hidden}).length,' +
      'under:[].filter.call(ph.querySelectorAll(".mn-ptr.placed"),function(e){if(e.hidden)return false;var b=e.getBoundingClientRect();return b.bottom>r.top+1&&b.top<r.bottom&&b.right>r.left&&b.left<r.right}).length}})()');
    ok('[timeland] the time control opened on a phone held sideways stands on the screen, left of the rail', !!tl && tl.t >= 0 && tl.b <= tl.H && tl.r <= tl.rail, tl);
    ok('[timeland] the names over the control still show', !!tl && tl.names > 0, tl);
    ok('[timeland] no edge pointer sits under the open control (they stop above it, as the names do)', !!tl && tl.under === 0, tl);
    await R('tcHide();""');
    ok('no page errors', !errs.length, errs.slice(0, 3));
  } catch (e) { fails++; console.log('FAIL the test threw: ' + e.message); }
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
