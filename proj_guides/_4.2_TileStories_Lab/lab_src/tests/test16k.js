// test16k (Playwright + the installed Edge, about 1 min): node tests/test16k.js -> PASS/FAIL per check. Round V7i, Playful hand-drawn everywhere (components/frames.js handShape / handFit).
// [hand] Playful light and dark, specimens a, b, c and the AR screen: every App tab part of the list wears the generator (a data: SVG border-image, no CSS box-shadow outline, no visible CSS border); discs are circles.
// [dark] Playful dark (V7k): the outer line on each opaque face is 3:1 or more against the background (cream on every face); a light face's (3:1 or more
//        lighter than the background) lip is a deeper tone of that face, never the navy shadow.
// [states] pressed swaps to the lip-less image; focus and open draw a hand ring; a selected plain disc fills with the ink; an in-field tool pressed draws its ring.
// [mark] the Type role's mark reaches its class and the Highlight brush paints it (a brush spec, a data: SVG).
// [nav]  V7m: the one navBar opens neutral (no item chosen on the main bar or the card's), its lit button (ts-hi) is not a chosen one, a tap chooses.
// MUTATE=1 (or a list: hand, dark, states, mark, nav): one break per family turns its check red.
const { chromium, labUrl } = require('./pw');
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['hand', 'dark', 'states', 'mark', 'nav'] : process.env.MUTATE.split(',')) : [];
const MUST = ['.ts-btn:not(.ts-btn--text):not(.ts-btn--soft)', '.ts-ibtn:not(.ts-ibtn--plain):not(.ts-ibtn--in-field) .ts-ibtn__disc', '.ts-chip', '.ts-seg:not(.ts-seg--list)', '.ts-switch', '.ts-slider__thumb', '.ts-field',
  '.ts-list', '.ts-tile', '.ts-panel--solid:not(.ts-panel--nested)', '.ts-panel--glass', '.ts-dialog', '.ts-message:not(.ts-message--system)', '.ts-bubble--solid', '.ts-choice__opt', '.ts-navbar',
  '.ts-pointer:not(.ts-pointer--look-dot):not(.ts-pointer--look-arrow)', '.ts-subrow__tab', '.ts-subrow__rule', '.ts-mat-balloon'];
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 90000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 60000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const css = t => R('var st=document.createElement("style");st.textContent=' + JSON.stringify(t) + ';document.head.appendChild(st);""');
  if (MUT.includes('hand')) await css('.ts-style-balloons .ts-chip.ts-chip{--hand:none!important;border-image:none!important;box-shadow:0 0 0 2px var(--ts-outline)!important}');
  if (MUT.includes('dark')) await R('handInk=function(s){var b=s.ink,r=handRatio(s.ink,s.face);(s.inkAlt||[]).forEach(function(c){var q=handRatio(c,s.face);if(r<3&&q>r){b=c;r=q}});return b};handLip=function(s){return s.lipCol};HAND_CACHE={};""');
  if (MUT.includes('states')) await css('.ts-style-balloons .ts-btn.ts-btn--pressed{border-image:var(--hand-up)!important}');
  if (MUT.includes('mark')) await R('var _th=COMPONENTS.type.html;COMPONENTS.type.html=function(p){return _th(Object.assign({},p,{mark:false}))};""');
  if (MUT.includes('nav')) await R('mainChosenKey=function(){return mainBarKeys()[0]};""');
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  await R('ui.device="phone_p";if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t16k")}if(G.on)stopTour();closeOverlays();LAB.previewBar=false;P.profile.lang="en";P.profile.text="m";P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;G.gd.camPerm="allowed";renderAll(false);""');
  const look = async (theme, mode) => { await R(`P.profile.theme="${theme}";P.profile.mode="${mode}";emit("profileChanged","t16k");renderPhone(false);""`); await W(500); };
  const open = async k => { await R(k === 'ar' ? 'closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);""' : `kitSpecOpen("${k}");""`); await W(900); };
  const probe = () => J(`(function(){var out=[];${JSON.stringify(MUST)}.forEach(function(sel){ph.querySelectorAll(sel).forEach(function(e){if(!e.getClientRects().length||e.offsetWidth<6||getComputedStyle(e).visibility==="hidden"||e.closest(".ts-navbar__item[data-navsec=menu]"))return;var cs=getComputedStyle(e);
      var bw=parseFloat(cs.borderTopWidth)||0,bc=themeRgbaCss(cs.borderTopColor)[3];out.push({sel:sel,k:String(e.className).split(" ").slice(0,2).join(" "),svg:/data:image\\/svg/.test(cs.borderImageSource||""),
      sh:cs.boxShadow,border:bw>0&&bc>0.05&&cs.borderTopStyle!=="none"&&!/data:/.test(cs.borderImageSource),shape:cs.getPropertyValue("--hand").trim()})})});return out})()`);
  const hand = {};
  for (const m of ['light', 'dark']) {
    await look('playful', m); const rows = [];
    for (const k of ['a', 'b', 'c', 'ar']) { await open(k); (await probe()).forEach(r => rows.push(Object.assign({ at: k }, r))); }
    const bad = rows.filter(r => !r.svg || (r.sh && r.sh !== 'none') || r.border), discs = rows.filter(r => /ibtn__disc/.test(r.sel));
    hand[m] = { n: rows.length, sels: new Set(rows.map(r => r.sel)).size, bad: bad.slice(0, 8), discs: discs.length, notCircle: discs.filter(r => r.shape !== 'circle').length };
  }
  ok('[hand] Playful light and dark: every listed part on specimens a, b, c and the AR screen wears the generator (no CSS outline); discs are circles',
    ['light', 'dark'].every(m => hand[m].n >= 120 && hand[m].sels >= 16 && !hand[m].bad.length && hand[m].discs >= 10 && !hand[m].notCircle), hand);

  await look('playful', 'dark'); const dk = [];
  for (const k of ['a', 'b', 'ar']) {
    await open(k);
    (await J(`(function(){var out=[];ph.querySelectorAll(HAND_PARTS).forEach(function(e){if(!e.getClientRects().length||getComputedStyle(e).visibility==="hidden")return;var s=handSpec(e,getComputedStyle(e));if(!s||!s.face||handCol(s.face)[3]<0.9||s.shape==="brush")return;
      var g=handShape(s),fl=handCol(s.face),gl=handCol(s.ground),light=themeLum(fl)>themeLum(gl)&&handRatio(s.face,s.ground)>=3,lc=handCol(handLip(s)),fc=handCol(s.face);out.push({k:String(e.className).split(" ")[0],r:+handRatio(g.ink,s.ground).toFixed(2),light:light,
        deep:!light||!s.lip||(handLip(s)!==s.lipCol&&themeLum(lc)<themeLum(fc)*0.5)})});return out})()`)).forEach(x => dk.push(x));
  }
  const low = dk.filter(x => x.r < 3), flat = dk.filter(x => !x.deep), lights = dk.filter(x => x.light).length;
  ok('[dark] Playful dark: the outer line is 3:1 or more against the background on every opaque face (' + dk.length + ' faces, ' + lights + ' light); a light face\'s lip is a deeper tone of it', dk.length >= 60 && lights >= 5 && !low.length && !flat.length, { low: low.slice(0, 8), flat: flat.slice(0, 8), min: Math.min.apply(null, dk.map(x => x.r)) });

  await look('playful', 'light'); await open('a');
  const st = await J(`(function(){var q=function(s){return ph.querySelector(s)},v=function(e,n){return e?getComputedStyle(e).getPropertyValue(n).trim():""};
    var pr=q(".ts-btn.ts-btn--pressed"),fo=q(".ts-btn.ts-btn--focus"),op=q(".ts-btn.ts-btn--open"),sel=q(".ts-ibtn--selected:not(.ts-ibtn--main):not(.ts-ibtn--positive):not(.ts-ibtn--warning):not(.ts-ibtn--destructive) .ts-ibtn__disc");
    var pcs=pr&&getComputedStyle(pr);return{pressed:!!pr&&pcs.borderImageSource===v(pr,"--hand-down").replace(/ 0 fill.*/,"")&&v(pr,"--hand-down")!==v(pr,"--hand-up"),
      focusRing:!!fo&&!!handSpec(fo,getComputedStyle(fo)).ring,openRing:!!op&&!!handSpec(op,getComputedStyle(op)).ring,
      selFace:!!sel&&getComputedStyle(sel).getPropertyValue("--hand-face").trim()===getComputedStyle(sel).getPropertyValue("--ts-ink").trim()}})()`);
  await R('var f=document.createElement("div");f.innerHTML=compHtml("iconButton",{icon:"mic",aria:"Mic",context:"field",state:"pressed"});f.id="t16kf";ph.querySelector(".ts-app,#ph>*").appendChild(f);""'); await W(300);
  st.inField = await J('(function(){var d=document.querySelector("#t16kf .ts-ibtn__disc");if(!d)return"none";var cs=getComputedStyle(d);return cs.getPropertyValue("--hand").trim()+"|"+/data:image/.test(cs.borderImageSource)})()');
  await R('var x=document.getElementById("t16kf");if(x)x.remove();""');
  ok('[states] pressed = the lip-less image; focus and open = a hand ring; a selected plain disc = the ink face; an in-field tool pressed = its hand ring', st.pressed && st.focusRing && st.openRing && st.selFace && st.inField === 'circle|true', st);

  await open('c');
  const mk = await J(`(function(){var h=compHtml("type",{role:"eyebrow",text:"x",mark:true}),e=ph.querySelector(".ts-type--mark");if(!e)return{cls:/ts-type--mark/.test(h)};var cs=getComputedStyle(e);
    return{cls:/ts-type--mark/.test(h),shape:cs.getPropertyValue("--hand").trim(),svg:/data:image\\/svg/.test(cs.borderImageSource),face:cs.getPropertyValue("--hand-face").trim()===cs.getPropertyValue("--ts-role-guide").trim()}})()`);
  ok('[mark] mark reaches ts-type--mark and the Highlight brush paints it in the Guide colour', mk.cls && mk.shape === 'brush' && mk.svg && mk.face, mk);

  await R('ui.barChosen="";ui.navChosen="";closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(600);
  const nv = await J('(function(){var on=[].map.call(ph.querySelectorAll(".mn-bar .ts-navbar__item--on"),function(e){return e.dataset.navsec}),hi=[].map.call(ph.querySelectorAll(".mn-bar .ts-navbar__item--hi"),function(e){return e.dataset.navsec});return{on:on,hi:hi,fab:!!ph.querySelector(".gbtn.ts-hi")}})()');
  await R('ui.barChosen="you";renderPhone(false);""'); await W(400);
  const nv2 = await J('[].map.call(ph.querySelectorAll(".mn-bar .ts-navbar__item--on"),function(e){return e.dataset.navsec})');
  await R('ui.navChosen="";pointOpen("painting");goScreen("main",{stop:"full"});renderPhone(false);""'); await W(600);
  const nv3 = await J('[].map.call(ph.querySelectorAll("#navbar .ts-navbar__item--on"),function(e){return e.dataset.navsec})');
  ok('[nav] neutral on open: no item chosen on the main bar or the card bar; the lit button is not a chosen one; a tap chooses', nv.on.length === 0 && nv.hi.join() === 'menu' && nv.fab && nv2.join() === 'you' && nv3.length === 0, { nv, nv2, nv3 });
  ok('[errors] no page error', !errs.length, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})();
