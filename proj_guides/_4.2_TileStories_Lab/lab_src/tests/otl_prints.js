// otl_prints (Playwright + the installed Edge, about 1 min): node tests/otl_prints.js -> the round OT-L prints in design_review/otl/ and a
// PASS/FAIL line per print's measured claim. On tap inside the world container at the OT5 look (world/on-tap-compose.js), phone portrait,
// Premium / Playful x light / dark, the Ribeira Palace in front: open_<look>.png (just opened, its line drawn) and med_<look>.png (Media
// open by a real click on its button: Premium's Sub-row; Playful's Sub-row under the bunch).
// Claims: Premium: the Guide compact like the others (OT-69, no wide pill on a phone) and lit as the CTA (AT-25); Playful: every button
// balloon at its slot right of the main balloon (OT-79: its centre right of the main's), each with its ribbon (OT-62) and its line from one
// knot under the main balloon (OT-74), the picture balloon left of it; every button inside the screen; no page error.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const OUT = path.join(__dirname, '..', '..', 'design_review', 'otl'); fs.mkdirSync(OUT, { recursive: true });
(async () => {
  const T0 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.waitForTimeout(800);
  const R = s => p.evaluate(x => LAB.run(x), s), J = s => R('JSON.stringify(' + s + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms);
  let fails = 0; const ok = (n, c, i) => { if (!c) fails++; console.log((c ? 'PASS ' : 'FAIL ') + n + (i !== undefined && !c ? '  ' + JSON.stringify(i).slice(0, 700) : '')); };
  const shot = async (name) => { await p.locator('.ph').first().screenshot({ path: path.join(OUT, name) }); };
  await R('LAB.rowDemo=false;D.card.hints.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;""');
  const look = (st, md) => `P.profile.theme="${st}";P.profile.mode="${md}";emit("profileChanged","theme");`;
  const MEASURE = `(function(){var P0=ph.getBoundingClientRect(),q=P0.width/ph.offsetWidth,f=ph.querySelector(".tapc .tap-float"),r=function(e){var b=e.getBoundingClientRect();return{l:(b.left-P0.left)/q,t:(b.top-P0.top)/q,r:(b.right-P0.left)/q,b:(b.bottom-P0.top)/q}};
    if(!f)return{none:1};var g=f.querySelector('[data-tapact="guide"]'),mb=f.querySelector(".tcp-balloon"),its=[].slice.call(f.querySelectorAll(".tcp-bunch > .tcp-bunch__item:not(.tcp-bunch__item--pic)")),pic=f.querySelector(".tcp-bunch__item--pic"),
      btns=[].slice.call(f.querySelectorAll("[data-tapact]:not(.ts-subrow__subs *),.ts-subrow__subs")).map(function(e){var x=r(e);return x.l>=-1&&x.r<=ph.offsetWidth+1&&x.t>=-1&&x.b<=ph.offsetHeight+1});
    var o={pill:!!f.querySelector(".tap-b--pill"),cta:!!(g&&g.classList.contains("ts-ibtn--cta")),inside:btns.every(Boolean),n:btns.length,sub:!!f.querySelector(".ts-subrow__subs")};
    if(mb){var m=r(mb),cx=(m.l+m.r)/2;o.right=its.every(function(e){var x=r(e.querySelector(".ts-ibtn__disc")||e);return(x.l+x.r)/2>cx});o.items=its.length;
      o.ribs=f.querySelectorAll(".tcp-ribs .tcp-rib").length;o.ties=f.querySelectorAll(".tcp-ties:not(.tcp-ribs) .tcp-ties__core").length;o.knot=!!f.querySelector(".tcp-ties__knot");
      if(pic){var pr=r(pic);o.picLeft=(pr.l+pr.r)/2<cx}}
    return o})()`;
  for (const st of ['premium', 'playful']) for (const md of ['light', 'dark']) {
    const lk = st + '_' + md;
    await R(look(st, md) + 'if(G.on)stopTour();if(ui.tap)tapClose(true);cwOff();ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);appTapDemo(0);""'); await W(1600);
    const g = await J(MEASURE);
    if (st === 'premium') ok(`open ${lk}: the Guide compact (no wide pill on a phone) and lit as the CTA; every button inside the screen`, !g.pill && g.cta && g.inside, g);
    else ok(`open ${lk}: every button balloon right of the main balloon, a ribbon and a line each from one knot, the picture balloon left; inside the screen`, g.right && g.items >= 4 && g.ribs === g.items && g.ties >= g.items && g.knot && g.picLeft && g.inside, g);
    await shot(`open_${lk}.png`);
    await p.locator('.tapc [data-tapact="media"]').first().click({ force: true }); await W(900);
    const m = await J(MEASURE);
    ok(`med ${lk}: Media's Sub-row open by a real click, every button inside the screen`, m.sub && m.inside, m);
    await shot(`med_${lk}.png`);
  }
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  await b.close(); console.log(fails ? 'FAIL ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1); });
