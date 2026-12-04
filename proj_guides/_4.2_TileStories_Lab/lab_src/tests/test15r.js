// test15r (Playwright + the installed Edge): node test15r.js -> PASS/FAIL per check. Round V1 (the validation of the wall in the four formats
// and the AR states): the fixes the prints asked for.
// [hero] the card's Stories here list sits under the hero (card/sections.js cardAfterHero), never before it: on the phone at Half the
//   place's title shows; [near] the search's "Near ..." line only once the wall is found (screen/main.js mainSearchPh): Finding and Finding it
//   again show the plain words; [offer] a landscape phone: the guide's offer sits low, beside the rail's ✦, never lifted over the notices
//   under the search (guide/controls.js placeStopUi); [peek] a landscape phone's card set to open at Peek opens the side sheet (screen/router.js
//   stopFor); [clip] the search's words end in an ellipsis, never cut (world/find.css).
// MUTATE=1: the old splice (the list before the hero), the "Near ..." line while finding, the offer lifted to mid-screen, Peek kept in a landscape, the words clipped:
//   every check turns red.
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
    await R('cardAfterHero=function(h,c){return c+h};mainSearchPh=function(np){return np?nameIn(TXT("main_near"),"{0}",np.name):TXT("main_search_ph")};' +
      'stopFor=function(s){return s};placeStopUi=function(d){d.style.bottom=Math.round(ph.offsetHeight/2)+"px"};var st=document.createElement("style");st.textContent=".fd-q{text-overflow:clip!important}";document.head.appendChild(st);""');
    console.log('MUTATION: the list before the hero, Near while finding, the offer lifted, Peek kept, the words clipped');
  }
  const reset = dev => `if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;LAB.noAR=false;LAB.wall="lisbon";D.guidance.on=false;D.card.hints.on=false;` +
    `P.guide.mute=true;P.introSeen=true;P.profile.asked=true;P.profile.lang="en";P.profile.motion="reduced";G.gd.camPerm="allowed";G.gd.camLater=false;if(ui.tap)tapClose(true);tdOfferHide();` +
    `ui.device="${dev}";ui.camX=.82;ui.camY=.5;ui.camZoom=1.1;camTurn(0,0,0);arSet("tracking");LAB.ar.lockAt=-1e9;pointOpen("painting");goScreen("main",{stop:"closed",reset:true});renderAll(false);""`;
  const box = 'function bx(e){var q=ph.getBoundingClientRect(),k=q.height/ph.offsetHeight,r=e.getBoundingClientRect();return{l:(r.left-q.left)/k,t:(r.top-q.top)/k,r:(r.right-q.left)/k,b:(r.bottom-q.top)/k}}';

  // [hero] the phone at Half: the list after the hero, the title in view
  await R(reset('phone_p')); await W(400);
  await R('goScreen("main",{stop:"half"});renderPhone(false);""'); await W(700);
  const hero = JSON.parse(await R(box + ';var h=scr.querySelector(".hero"),s=scr.querySelector(".st-shelf"),t=h&&h.querySelector("h2");JSON.stringify({shelf:!!s,inside:!!(s&&h&&h.contains(s)),order:!!(s&&h&&(h.compareDocumentPosition(s)&4)),titleTop:t?Math.round(bx(t).t):-1,H:ph.offsetHeight})'));
  ok('[hero] the Stories here list after the hero, not inside it; at Half the place\'s title on the screen', hero.shelf && !hero.inside && hero.order && hero.titleTop > 0 && hero.titleTop < hero.H - 40, hero);

  // [near] a landscape phone (the camera on a place: "Near ..."), then Finding and Finding it again: the plain words
  await R(reset('phone_l')); await W(400);
  const ph1 = st => R(`arSet("${st}");LAB.ar.t0=performance.now()-20000;renderPhone(false);var q=ph.querySelector(".mn-search .fd-q");q?q.placeholder:""`);
  const plain = await R('TXT("main_search_ph")'), near = {};
  for (const st of ['tracking', 'finding', 'reloc']) { near[st] = await ph1(st); await W(150); }
  ok('[near] "Near ..." with the wall found; the plain words while Finding the wall and Finding it again', near.tracking !== plain && /\S/.test(near.tracking) && near.finding === plain && near.reloc === plain, { near, plain });

  // [offer] a landscape phone, a notice under the search (round V1d: the offline mark; the flat wall's hint is the AR button's panel since V1b,
  // no longer in the dock): the guide's offer sits low, clear of the notices
  await R(reset('phone_l') .replace('LAB.noAR=false', 'LAB.noAR=true') + ';LAB.phone.net="offline";netFollow();renderPhone(false);""'); await W(500);
  await R('tdOfferShow({kind:"hour",stop:"night",line:"tm_offer_night"});""'); await W(600);
  const off = JSON.parse(await R(box + ';var o=ph.querySelector(".td-offer,.rt-offer"),k=[].map.call(ph.querySelectorAll(".ts-sysdock--top > *"),bx).filter(function(r){return r.b-r.t>4});JSON.stringify({o:o?bx(o):null,dock:k,H:ph.offsetHeight})'));
  const hit = off.o ? off.dock.filter(r => r.l < off.o.r && r.r > off.o.l && r.t < off.o.b && r.b > off.o.t).length : -1;
  ok('[offer] the offer at the foot of a landscape phone (its bottom within 40 px of the screen\'s), over no notice under the search', !!off.o && off.dock.length > 0 && hit === 0 && off.o.b > off.H - 40, { off, hit });
  await R('tdOfferHide();LAB.phone.net=null;netFollow();renderPhone(false);""');

  // [peek] a landscape phone, the card set to open at Peek: it opens as the side sheet (Half), never a blank head over the wall
  await R(reset('phone_l')); await W(400);
  const pk = JSON.parse(await R('var k=D.card.cardCfg.openAt;D.card.cardCfg.openAt="peek";doAction("card","painting","marker");renderPhone(false);var h=ph.querySelector(".ts-sheet__head--peek"),o={stop:ui.stop,head:!!h&&getComputedStyle(h).display!=="none"&&h.getBoundingClientRect().height>4};D.card.cardCfg.openAt=k;goScreen("main",{stop:"closed"});renderPhone(false);JSON.stringify(o)'));
  ok('[peek] a landscape phone: Opens at Peek opens the side sheet (Half), no Peek head over the wall', pk.stop === 'half' && !pk.head, pk);

  // [clip] the search's words end in an ellipsis
  const clip = await R('var q=ph.querySelector(".mn-search .fd-q");q?getComputedStyle(q).textOverflow:""');
  ok('[clip] the search\'s words end in an ellipsis, never cut', clip === 'ellipsis', clip);

  console.log('page errors:', errs.slice(0, 5));
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(`DONE ${fails} failed, ${Math.round((Date.now() - T0) / 1000)} s`);
  await b.close(); process.exit(fails ? 1 : 0);
})();
