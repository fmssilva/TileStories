// test15s (Playwright + the installed Edge): node test15s.js -> PASS/FAIL per check. Round V2 (the validation of On tap and Wall Life):
// the fixes the prints asked for.
// [tablet] a tablet's balloon grows with its words (core/theme.js D.theme.formats: --ts-ontap-balloon-w): the eyebrow stays one line;
// [band] a balloon's words end above TAP_DECL.balloon_band of its height (world/on-tap-compose.js tcpFit): a long PT name never puts the
//   lede on the narrowing foot; [const] Constellation's buttons plate carries no "Media" header over Story, Guide, Save, Media;
// [leave] while the float recedes the off-screen pointers wait (world/on-tap.js tapExit: the phone's tap-leaving), then come back;
// [media] Fan-out, Media open (round V2c): the App tab's Sub-row under the row, each kind tappable in front of the words' piece, Media with its short line.
// MUTATE=1: the tablet's balloon width removed, the band ignored, the header put back, the old exit, the Sub-row's kinds hidden: every check red.
const { chromium, labUrl } = require('./pw');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  if (process.env.MUTATE) {
    await R('var sb=document.createElement("style");sb.textContent=".ph{--ts-ontap-balloon-w:232px!important}";document.head.appendChild(sb);TAP_DECL.balloon_band=2;' +
      'var r0=tcpRow;tcpRow=function(p,plan,bs,x){return(plan.layers==="constellation"?\'<small class="tcp-list__hd">\'+esc(TXT("tap_media"))+"</small>":"")+r0(p,plan,bs,x)};' +
      'tapExit=function(l,now){var ms=now||motionNow().reduce?0:motionMs("exit");tapGone();if(!ms||!l.querySelector(".tap-float")){l.remove();return}l.classList.remove("tapc--enter");l.classList.add("tapc--gone");setTimeout(function(){l.remove()},ms+30)};' +
      'var st=document.createElement("style");st.textContent=".tapc .tcp-sub .ts-subrow__subs{visibility:hidden!important}";document.head.appendChild(st);""');
    console.log('MUTATION: no tablet balloon width, no band, the header back, the old exit, the Sub-row\'s kinds hidden');
  }
  const reset = (dev, look, mode) => `if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;LAB.noAR=false;LAB.wall="lisbon";D.guidance.on=false;D.card.hints.on=false;` +
    `P.guide.mute=true;P.introSeen=true;P.profile.asked=true;P.profile.lang="en";P.profile.motion="reduced";P.profile.theme="${look}";P.profile.mode="${mode}";P.profile.text="m";emit("profileChanged","test");` +
    `G.gd.camPerm="allowed";G.gd.camLater=false;if(ui.tap)tapClose(true);var pp=placeById("ribeira_palace");pp.soon=false;pp.name=T("The Ribeira Palace","O Paço da Ribeira");otsReset();` +
    `ui.device="${dev}";ui.camX=.82;ui.camY=.5;ui.camZoom=1.1;camTurn(0,0,0);arSet("tracking");LAB.ar.lockAt=-1e9;pointOpen("painting");goScreen("main",{stop:"closed",reset:true});renderAll(false);""`;
  const open = 'appTapDemo(0);if(ui.tap){ui.tap.enter=false;tapPaint()};""';

  // [tablet] Playful on a tablet, portrait and landscape: the balloon's eyebrow on one line
  const eye = {};
  for (const dev of ['tablet_p', 'tablet_l']) {
    await R(reset(dev, 'playful', 'light')); await W(500); await R(open); await W(700);
    eye[dev] = JSON.parse(await R('var e=ph.querySelector(".tcp--b-balloon .tcp-eye");JSON.stringify(e?{h:e.getBoundingClientRect().height/(ph.getBoundingClientRect().height/ph.offsetHeight),fs:parseFloat(getComputedStyle(e).fontSize)}:null)'));
  }
  ok('[tablet] a tablet\'s balloon: the eyebrow on one line (portrait and landscape)', ['tablet_p', 'tablet_l'].every(d => eye[d] && eye[d].h < eye[d].fs * 1.8), eye);

  // [band] Playful dark, PT, a long name: the words end above the balloon's band
  await R(reset('phone_p', 'playful', 'dark')); await W(400);
  await R('P.profile.lang="pt";emit("profileChanged","test");placeById("ribeira_palace").name=T("The Royal Ribeira Palace and its lost Opera House","O Paço Real da Ribeira e a sua Ópera perdida");""');
  await R(open); await W(700);
  const band = JSON.parse(await R('var b=ph.querySelector(".tcp--b-balloon .tcp-body"),w=b&&b.querySelector(".tcp-words"),tb=w?w.offsetHeight:0,e=w;while(e&&e!==b){tb+=e.offsetTop;e=e.offsetParent}' +
    'JSON.stringify(b&&w&&e===b?{tb:tb,h:b.offsetHeight,band:TAP_DECL.balloon_band}:null)'));
  ok('[band] a long PT name: the balloon\'s words end above its band (the outline narrows under it)', band && band.tb <= band.h * 0.79 + 1, band);

  // [const] Constellation on a landscape tablet: no header on the buttons plate
  await R(reset('tablet_l', 'premium', 'light')); await W(500);
  await R('otsCell("D.app.onTap.recipe","constellation");""'); await R(open); await W(700);
  const cst = JSON.parse(await R('var r=ph.querySelector(".tcp--ly-constellation .tcp-plate--btns");JSON.stringify({plate:!!r,hd:!!(r&&r.querySelector(".tcp-list__hd,small")),first:r?r.textContent.trim().slice(0,12):""})'));
  ok('[const] Constellation: the buttons plate has no "Media" header over its buttons', cst.plate && !cst.hd, cst);

  // [leave] the float recedes: the pointers wait, then come back
  await R(reset('phone_p', 'premium', 'light')); await W(400);
  await R('P.profile.motion="phone";emit("profileChanged","test");""'); await R(open); await W(900);
  const lv = JSON.parse(await R('tapClose();renderPhone(false);var q=[].filter.call(ph.querySelectorAll(".mn-ptr"),function(e){return!e.hidden});JSON.stringify({cls:ph.classList.contains("tap-leaving"),n:q.length,op:q.map(function(e){return getComputedStyle(e).opacity})})'));
  await W(700);
  const lv2 = JSON.parse(await R('JSON.stringify({cls:ph.classList.contains("tap-leaving"),gone:!!ph.querySelector(".tapc--gone")})'));
  ok('[leave] while the float recedes the off-screen pointers are hidden, then the phone lets them back', lv.cls && lv.n > 0 && lv.op.every(o => o === '0') && !lv2.cls && !lv2.gone, { lv, lv2 });

  // [media] Fan-out, Media open: the Sub-row's kinds in front of the words' piece
  await R(reset('phone_p', 'premium', 'light')); await W(400);
  await R(open); await W(400);
  const md = JSON.parse(await R('ui.tap.media=true;tapPaint();compFitAll();var o=ph.querySelector(".tcp-sub .ts-subrow__subs");if(!o)JSON.stringify(null);else{var B=o.getBoundingClientRect(),vis=[].filter.call(o.children,function(k){var r=k.getBoundingClientRect();return r.right<=B.right+1}),hit=vis.length>=2&&vis.every(function(k){var r=k.getBoundingClientRect(),e=document.elementFromPoint(r.left+r.width/2,r.top+r.height/2);return!!(e&&k.contains(e))})&&(vis.length===o.children.length||!!o.closest(".ts-subrow--over"));JSON.stringify({n:o.children.length,hit:hit,tab:!!ph.querySelector(".tapc .tcp-hit .ts-subrow__tab"),sub:ui.tap.plan.sub})}'));
  ok('[media] Fan-out, Media open: the Sub-row\'s kinds stand in front of the words\' piece (a tap at each lands on it), Media has its short line', md && md.n >= 2 && md.hit && md.tab && md.sub === 'subrow', md);

  console.log('page errors:', errs.slice(0, 5));
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(`DONE ${fails} failed, ${Math.round((Date.now() - T0) / 1000)} s`);
  await b.close(); process.exit(fails ? 1 : 0);
})();
