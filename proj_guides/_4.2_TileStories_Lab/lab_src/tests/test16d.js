// test16d (Playwright + the installed Edge, about 1 min): node tests/test16d.js -> PASS/FAIL per check. Round V7d, the Balloons style on
// every piece (components/frames.js, components/*.css, components/surfaces.js's Balloon material, editor/app-tab.js).
// [nomix]   Playful light on specimens a, b and e (the kit's buttons and controls, its panels, the AR screen): every piece's ground is solid
//           (alpha 1, or none where its frame carries the fill), nothing blurs behind it, the framed pieces wear the generated frames.
// [touches] App › 1.2 Styles › Materials › Balloon by real clicks: Tape Off takes the tape off the card on the wall (its pin back), Sign
//           post Off, Outline Hand-drawn W (the frozen W 9-slice pieces in place of the generator, V7i), each one Undo step; Undo puts each back.
// [greyed]  1.2.1 Tokens › Style essentials: the Balloons tab shows the style's drawn values (its 2.8 px line); the Glass tab offers no
//           Balloon row (its essentials show its glass instead, V7d2); each Balloon option's row has its demo (the specimen that shows it).
// MUTATE=1: a piece see-through, the tape option ignored, the Balloon rows drawn on the Glass tab -> [nomix], [touches], [greyed] red.
const { chromium, labUrl } = require('./pw');
const { bar } = require('./bar');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(350) };
  if (process.env.MUTATE) {
    await R('var st=document.createElement("style");st.textContent=".ts-style-balloons .ts-panel--solid{background:rgba(255,248,236,.7)!important;border-image:none!important}";document.head.appendChild(st);' +
      'themeTouchClasses=function(){return" ts-touch-tape ts-touch-post"};var _ess=appEssentials;appEssentials=function(){return _ess()+rowRo("Drawn pieces","2.8px","")};""');
    console.log('MUTATION: a solid panel see-through; the touches always on; the Glass tab\'s Balloon rows not greyed');
  }
  await R('ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.guide.mute=true;P.introSeen=true;D.guidance.on=false;renderAll(false);""');
  await bar(p, 'theme', 'playful'); await bar(p, 'mode', 'light');

  // ---------- [nomix] ----------
  const PARTS = '.ts-btn,.ts-chip,.ts-ibtn__disc,.ts-panel,.ts-sheet,.ts-dialog,.ts-message,.ts-navbar,.ts-seg,.ts-list,.ts-tile,.ts-bubble,.ts-choice__opt,.ar-panel,.cmini';
  const scan = () => J(`(function(){var bad=[],gen=0,n=0;ph.querySelectorAll(${JSON.stringify(PARTS)}).forEach(function(e){if(!e.getClientRects().length)return;var cs=getComputedStyle(e),a=dsInkRgba(cs.backgroundColor)[3],bi=cs.borderImageSource||"";n++;
      if(/data:image\\/svg/.test(bi))gen++;if(a>0.02&&a<0.99&&!e.closest(".ts-panel--scrim,.ts-mat-scrim"))bad.push(e.className.split(" ")[0]+" bg "+cs.backgroundColor);var bf=cs.backdropFilter||"";if(/blur\\((?!0px)/.test(bf))bad.push(e.className.split(" ")[0]+" "+bf)});return{n:n,gen:gen,bad:bad.slice(0,6)}})()`);
  const out = {};
  for (const k of ['a', 'b', 'e']) { await R(`kitSpecOpen("${k}");""`); await W(1200); out[k] = await scan() }
  ok('[nomix] Playful light, specimens a, b and e: every piece solid (alpha 1, or its frame\'s fill), nothing blurred behind, the framed pieces on the generated frames',
    ['a', 'b', 'e'].every(k => out[k].n > 5 && !out[k].bad.length && out[k].gen > 2), out);

  // ---------- [touches] ----------
  const cls = () => R('ph.className');
  await R('ui.tab="app";ui.level=1;ui.stylesPane="materials";ui.op=Object.assign(ui.op||{},{"n:1.2":true,"ap:mat:balloon":true});renderAll(false);""'); await W(400);
  const u0 = await R('undoPast.length');
  await tap('#ed [data-fo="ap:mat:balloon"] [data-set="@D.app.materials.balloon.tape"][data-v="off"]'); await R('cwDemo();""'); await W(900);
  const t1 = await J('{cls:/ts-touch-tape/.test(ph.className),pin:(function(){var e=ph.querySelector(".cw-b--front");return e?getComputedStyle(e,"::before").borderTopLeftRadius:""})(),u:undoPast.length}');
  await tap('#ed [data-fo="ap:mat:balloon"] [data-set="@D.app.materials.balloon.post"][data-v="off"]'); const t2 = await J('{cls:/ts-touch-post/.test(ph.className),u:undoPast.length}');
  await tap('#ed [data-fo="ap:mat:balloon"] [data-set="@D.app.materials.balloon.outline"][data-v="w"]'); await R('kitSpecOpen("a");""'); await W(900);
  const t3 = await J('{w:(function(){var e=ph.querySelector(".ts-btn--lip-under");return!!e&&/^var\\(--kb-/.test(e.style.getPropertyValue("--hand-up").trim())})(),u:undoPast.length}');
  ok('[touches] Materials › Balloon by real clicks: Tape Off (the card on the wall\'s pin back), Sign post Off, Outline Hand-drawn W (the W pieces, not the generator), one Undo step each',
    !t1.cls && t1.pin !== '0px' && t1.u === u0 + 1 && !t2.cls && t2.u === u0 + 2 && t3.w && t3.u === u0 + 3, { t1, t2, t3, u0 });
  await R('undo();undo();undo();renderAll(false);""'); await W(400); const back = await cls() + ' outline-' + await R('D.app.materials.balloon.outline');
  ok('[touches] ...Undo three times: the tape, the sign post and the generator back (the defaults)', /ts-touch-tape/.test(back) && /ts-touch-post/.test(back) && /outline-hand/.test(back), back.split(' ').filter(c => /touch|outline/.test(c)));

  // ---------- [greyed] ----------
  await R('ui.tab="app";ui.level=1;ui.stylesPane="style";ui.stylesTab="";ui.op=Object.assign(ui.op||{},{"n:1.2":true,"n:1.2.1":true,"ap:look":true});renderAll(false);""'); await W(400);
  const own = await R('ed.querySelector(\'[data-fo="ap:look"]\').textContent');
  await bar(p, 'theme', 'premium'); await R('renderAll(false);""'); await W(400);
  const glass = await R('ed.querySelector(\'[data-fo="ap:look"]\').innerHTML');   // the reason is the row's help (its ? tooltip)
  const demos = await J('["outline","tape","post"].map(function(k){return!!rowDemoOf("D.app.materials.balloon."+k)})');
  const glassOk = /data-essentials="glass"/.test(glass) && !/Drawn pieces|Tape on the card|Sign post on a place|data-set="@D\.app\.materials\.balloon/.test(glass.split('data-essentials="glass"')[1] || 'Drawn pieces');
  ok('[greyed] 1.2.1 Tokens › Style essentials: the Balloons tab shows its drawn values (the 2.8 px line); the Glass tab offers no Balloon row (its glass instead); each Balloon option has its demo',
    /2\.8px/.test(own) && glassOk && demos.every(Boolean), { own: /2\.8px/.test(own), glass: glassOk, demos });

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
