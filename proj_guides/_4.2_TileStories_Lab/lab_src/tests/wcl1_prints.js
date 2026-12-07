// wcl1_prints (Playwright + the installed Edge, about 1 min): node tests/wcl1_prints.js -> the round WC-L1 prints in design_review/wcl1/
// and a PASS/FAIL line per print's measured claim. Phone portrait, Premium / Playful x light / dark:
//   cw_<look>.png    the card on the wall (the tablet) at the default camera: placed by the fit ladder (tier all / hard / shrink), never
//                    the blind fallback (tier none), clear of its own marker;
//   line_<look>.png  On tap open on the Ribeira Palace (its model standing): the line just over the wall's canvas, its marker cut out;
//   draw_<style>.png On tap entering, mid draw (OT-39: the line draws from its marker; the layer carries wp-lines--enter);
//   band60_premium_light.png  the scene wcl_band60 (F6): the Mini bounds the band, the tablet above it;
//   ed_1_2_11.png, ed_1_2_11_panel.png, ed_2_5.png  App › 1.2.11 In the world (its rules, a class open) and Marker Config › 2.5.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const OUT = path.join(__dirname, '..', '..', 'design_review', 'wcl1'); fs.mkdirSync(OUT, { recursive: true });
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s), J = s => R('JSON.stringify(' + s + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms);
  let fails = 0; const ok = (n, c, i) => { if (!c) fails++; console.log((c ? 'PASS ' : 'FAIL ') + n + (i !== undefined ? '  ' + JSON.stringify(i).slice(0, 600) : '')); };
  const shot = async (sel, name) => { const el = p.locator(sel).first(); await el.screenshot({ path: path.join(OUT, name) }); };
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;""');
  const look = (st, md) => `P.profile.theme="${st}";P.profile.mode="${md}";emit("profileChanged","theme");`;
  for (const st of ['premium', 'playful']) for (const md of ['light', 'dark']) {
    const lk = st + '_' + md;
    await R(look(st, md) + 'if(ui.tap)tapClose(true);cwOff();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);cwDemo();""'); await W(900);
    const cw = await J('(function(){var t=ph.querySelector(".cwall .wpanel"),a=ui.cw&&ui.cw.at,P0=ph.getBoundingClientRect(),r=t&&t.getBoundingClientRect(),A=a&&a.A;' +
      'var over=!!(r&&A&&A.x>r.left-P0.left&&A.x<r.right-P0.left&&A.y>r.top-P0.top&&A.y<r.bottom-P0.top);var o=cwOutset(t),B=worldBand(),tt=t?phRect(t).t:0;return{tier:a&&a.tier,k:a&&+a.k.toFixed(2),w:r&&Math.round(r.width),skin:Math.round(tt-o-B.y0),over:over,line:!!ph.querySelector(\'.wp-lines[data-wl="cw"] svg.tcp-line\')}})()');
    ok('cw ' + lk + ': placed by the fit ladder, never the blind fallback, clear of its marker, its line drawn, its skin (the Playful tape) inside the band', cw.tier && cw.tier !== 'none' && !cw.over && cw.line && cw.skin >= -1, cw);
    await shot('.ph', 'cw_' + lk + '.png');
    await R('cwOff();appTapDemo(0);ui.tap.enter=false;tapPaint();""'); await W(700);
    const ln = await J('(function(){var l=ph.querySelector(\'.wp-lines[data-wl="tap"]\'),w=document.getElementById("world"),kids=[].slice.call(ph.children);return{layer:!!l,svg:!!(l&&l.querySelector("svg.tcp-line")),over:!!(l&&w&&kids.indexOf(l)===kids.indexOf(w)+1),holes:l?l.querySelectorAll("clipPath path").length:0,model:modelWallBoxes().length,share:(function(f){return f?Math.round(f.getBoundingClientRect().width/ph.getBoundingClientRect().width*100):0})(ph.querySelector(".tap-float"))}})()');
    ok('line ' + lk + ': On tap\'s line in its layer under the wall\'s canvas (behind the marker, the model and the float)', ln.layer && ln.svg && ln.over && ln.holes===1 && ln.share<=61, ln);
    await shot('.ph', 'line_' + lk + '.png');
  }
  for (const st of ['premium', 'playful']) {
    await R(look(st, 'light') + 'tapClose(true);appTapDemo(0);""'); await W(140);
    const dr = await J('(function(){var l=ph.querySelector(\'.wp-lines[data-wl="tap"]\'),c=l&&l.querySelector(".tcp-line__core");return{enter:!!(l&&l.classList.contains("wp-lines--enter")),anim:c?getComputedStyle(c).animationName:""}})()');
    await shot('.ph', 'draw_' + st + '.png');
    ok('draw ' + st + ': the line draws from its marker as On tap enters (OT-39)', dr.enter && dr.anim === 'tapDraw', dr);
    await R('tapClose();""'); await W(60);
    const gone = await J('!!ph.querySelector(".wp-lines--gone")');
    ok('exit ' + st + ': the line fades out with the float', gone, gone);
    await W(600);
  }
  await R(look('premium', 'light') + 'tapClose(true);cwOff();ui.tab="app";edGoNode("1.2.11|ap:world");""'); await W(1200);
  await shot('#ed', 'ed_1_2_11.png');
  await R('ui.op=ui.op||{};ui.op["apw:panel"]=true;renderEditor();edGoNode("1.2.11|apw:panel");""'); await W(900);
  await shot('#ed', 'ed_1_2_11_panel.png');
  await R('ui.tab="global";edGoNode("2.5|g:world");""'); await W(1200);
  await shot('#ed', 'ed_2_5.png');
  await R('ui.tab="app";renderEditor();window.__sc=null;var s=AGSCENES.filter(function(x){return x.id==="wcl_band60"})[0];s.setup();Promise.resolve(s.act()).then(function(r){window.__sc=r});""'); await W(1500);
  const sc = await J('window.__sc'); ok('scene wcl_band60 (F6): ' + (sc && sc[1]), sc && sc[0], sc && sc[2]); await shot('.ph', 'band60_premium_light.png');
  ok('no page error', !errs.length, errs.slice(0, 3));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
