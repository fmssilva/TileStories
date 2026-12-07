// wcl2_prints (Playwright + the installed Edge, about 2 min): node tests/wcl2_prints.js -> the round WC-L2 prints in design_review/wcl2/
// and a PASS/FAIL line per print's measured claim. Guiding to the place (world/edge-guide.js, the Edge indicator components/nav.js), phone
// portrait, Premium / Playful x light / dark, On tap (tap_) and the tablet (cw_), the Ribeira Palace turned off the screen to the left
// through Ask Azu's scenes' own camera turn (edgeTurnFor: the pan, the Lab's turn):
//   <client>_2m_<look>.png     2 m: Edge -> Squeeze begins (the panel at the edge, the chevron soft);
//   <client>_3m_<look>.png     3 m: Squeeze, the panel squeezed across the edge, the chevron and the glow lit where the line leaves;
//   <client>_4m_<look>.png     3.9 m: the full squeeze (0.7 and a little);
//   <client>_small_<look>.png  4.5 m: Burst, the small panel (photo round, the name whole, a gold ring), the chevron blinking.
// Claims: the stage and the left edge; the chevron at the line's exit, inside the screen; its gold 3:1 or more on its plate; the squeeze
// as the rule's; at the burst the panel and its line gone, the small panel inside the screen, its name not clipped, its photo round.
// Then: a real tap on the small panel opens the card at Half (WP-71); D8 one panel per place (the tablet, then On tap on the same place).
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const OUT = path.join(__dirname, '..', '..', 'design_review', 'wcl2'); fs.mkdirSync(OUT, { recursive: true });
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s), J = s => R('JSON.stringify(' + s + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms);
  let fails = 0; const ok = (n, c, i) => { if (!c) fails++; console.log((c ? 'PASS ' : 'FAIL ') + n + (i !== undefined ? '  ' + JSON.stringify(i).slice(0, 500) : '')); };
  const shot = async (name) => { await p.locator('.ph').first().screenshot({ path: path.join(OUT, name) }); };
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;""');
  const look = (st, md) => `P.profile.theme="${st}";P.profile.mode="${md}";emit("profileChanged","theme");`;
  // the measures of one frame: the guide's reading, the chevron, its contrast on its plate, the panel's squeeze, the small panel
  const MEASURE = key => `(function(){var g=ui.edge&&ui.edge["${key}"],P0=ph.getBoundingClientRect(),q=P0.width/ph.offsetWidth,lay=ph.querySelector('.eg-layer[data-eg="${key}"]'),
    ch=lay&&lay.querySelector(".ts-edge__chev"),sm=lay&&lay.querySelector(".ts-edge__small"),el=${key === 'cw' ? 'ph.querySelector(".cwall .wpanel")' : 'ph.querySelector(".tapc .tap-float")'},
    ln=ph.querySelector('.wp-lines[data-wl="${key}"]'),r=function(e){var b=e.getBoundingClientRect();return{l:(b.left-P0.left)/q,t:(b.top-P0.top)/q,r:(b.right-P0.left)/q,b:(b.bottom-P0.top)/q}},
    lum=function(c){var m=themeRgbaCss(c);var f=function(v){v/=255;return v<=0.04045?v/12.92:Math.pow((v+0.055)/1.055,2.4)};return{L:0.2126*f(m[0])+0.7152*f(m[1])+0.0722*f(m[2]),a:m[3]}},
    out={stage:g&&g.stage,side:g&&g.side,off:g&&+g.off_m.toFixed(2),t:g&&+g.t.toFixed(2)};
    if(ch){var cb=r(ch),gold=lum(getComputedStyle(ch.querySelector(".ts-edge__in path")).stroke),Lp=[].reduce.call(ch.querySelectorAll(".ts-edge__plate"),function(L,e){var c=lum(getComputedStyle(e).fill);return c.L*c.a+L*(1-c.a)},1);out.chev={x:Math.round((cb.l+cb.r)/2),y:Math.round((cb.t+cb.b)/2),inside:cb.l>=-1&&cb.r<=ph.offsetWidth+1&&cb.t>=-1&&cb.b<=ph.offsetHeight+1,
      contrast:+((Math.max(gold.L,Lp)+0.05)/(Math.min(gold.L,Lp)+0.05)).toFixed(2),glow:!!lay.querySelector(".ts-edge__glow")}}
    if(el){out.scale=el.style.scale||"";out.gone=el.classList.contains("eg-gone");var eb=r(el);out.panel={l:Math.round(eb.l),r:Math.round(eb.r)}}
    out.lineGone=!!(ln&&ln.classList.contains("eg-gone"));
    if(sm){var sb=r(sm),nm=sm.querySelector(".ts-edge__name"),ph2=sm.querySelector(".ts-edge__photo");out.small={inside:sb.l>=0&&sb.r<=ph.offsetWidth&&sb.t>=0&&sb.b<=ph.offsetHeight,
      whole:nm.scrollWidth<=nm.clientWidth+1&&nm.scrollHeight<=nm.clientHeight+1,round:getComputedStyle(ph2).borderRadius,ring:parseFloat(getComputedStyle(sm,"::after").borderTopWidth)>0&&getComputedStyle(sm,"::after").borderTopColor!=="rgba(0, 0, 0, 0)",name:nm.textContent}}
    return out})()`;
  const DIST = [[1.9, '2m', 'edge'], [3, '3m', 'squeeze'], [3.9, '4m', 'squeeze'], [4.5, 'small', 'burst']];
  for (const [cl, key, open] of [['tap', 'tap', 'cwOff();appTapDemo(0);ui.tap.enter=false;tapPaint();'], ['cw', 'cw', 'if(ui.tap)tapClose(true);cwDemo();cwShow();']]) {
    for (const st of ['premium', 'playful']) for (const md of ['light', 'dark']) {
      const lk = st + '_' + md;
      for (const [m, nm, want] of DIST) {
        await R(look(st, md) + 'if(G.on)stopTour();if(ui.tap)tapClose(true);cwOff();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);' + open + '""'); await W(700);
        await R(`edgeTurnFor(${key === 'cw' ? 'ui.cw.place' : 'ui.tap.id'},${m});""`); await W(700);
        const g = await J(MEASURE(key));
        const sq = want === 'squeeze' ? 1 - 0.3 * g.t : 1, scl = g.scale ? +g.scale.split(' ')[0] : 1;
        const good = g.stage === want && g.side === 'l' && g.chev && g.chev.inside && g.chev.contrast >= 3 &&
          (want === 'burst' ? g.gone && g.lineGone && g.small && g.small.inside && g.small.whole && g.small.round === '50%' && g.small.ring : !g.gone && Math.abs(scl - sq) < 0.01 && g.panel.l >= g.chev.x + 13 - 1 && g.panel.l <= 40 && (want === 'edge' ? !g.chev.glow : g.chev.glow));
        ok(`${cl} ${nm} ${lk}: ${want} by the left edge, the chevron inside the screen at 3:1+ on its plate` + (want === 'burst' ? ', the panel and its line gone, the small panel whole and inside, its photo round, its gold ring' : '; the panel slid to the edge (its near side 38 px in, clear of the chevron)' + (want === 'squeeze' ? ', squeezed as the rule (1 - 0.3 t), the glow lit' : ', the chevron soft, no glow yet')), good, g);
        await shot(`${cl}_${nm}_${lk}.png`);
      }
    }
  }
  // WP-71: a real tap on the small panel opens the place's card at Half
  for (const [cl, key, open] of [['tap', 'tap', 'cwOff();appTapDemo(0);ui.tap.enter=false;tapPaint();'], ['cw', 'cw', 'if(ui.tap)tapClose(true);cwDemo();cwShow();']]) {
    await R(look('premium', 'light') + 'if(ui.tap)tapClose(true);cwOff();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);' + open + '""'); await W(700);
    await R(`edgeTurnFor(${key === 'cw' ? 'ui.cw.place' : 'ui.tap.id'},4.5);""`); await W(700);
    await p.locator(`.eg-layer[data-eg="${key}"] .ts-edge__small`).first().click(); await W(900);
    const c = await J('{stop:ui.stop,view:ui.view,tap:!!ui.tap,cw:!!ui.cw,layer:!!ph.querySelector(".eg-layer .ts-edge__small")}');
    ok(`${cl}: a tap on the small panel opens the card at Half, the panel closed, the small panel gone (WP-71)`, c.stop === 'half' && !c.tap && !c.cw && !c.layer, c);
    if (cl === 'tap') await shot('tap_small_tapped_premium_light.png');
  }
  // D8: the tablet open, then On tap on the same place: one container, its side kept; On tap on another place closes the tablet
  await R('if(ui.tap)tapClose(true);cwOff();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);renderAll(false);cwDemo();cwShow();""'); await W(700);
  const d8 = await J('(function(){var id=ui.cw.place,sd=ui.cw.side;tapOpen(id);var a={cw:!!ui.cw,tap:!!ui.tap,side:ui.tap&&ui.tap.side,was:sd};tapClose(true);cwShow();var other=D.wall.pois.filter(function(x){return x.id!==id&&x.card})[0];tapOpen(other.id);a.other={cw:!!ui.cw,tap:!!ui.tap};tapClose(true);return a})()');
  ok('D8: On tap on the tablet\'s place takes its container (the tablet goes, the side kept); On tap on another place closes the tablet', !d8.cw && d8.tap && d8.side === d8.was && !d8.other.cw && d8.other.tap, d8);
  ok('no page error', !errs.length, errs.slice(0, 3));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
