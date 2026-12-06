// test11i (Playwright + the installed Edge, and Node): node tests/test11i.js -> PASS/FAIL per check. Merge round P3.4b2: the phone's
// literals onto the tokens, the long duration, the focus ring, G31 (the bubble's Floating form) and G36 (one dark panels' light).
// [long] --ts-duration-long is 1.1 s (0.2 s under Reduced, 0 with Cuts), and the glint (its sweep, its halo a fifth longer), the mascot's
//   walk (its floor, Find it's walk) and the demo finger (a swipe the token, a tap a quarter longer, a drag half again) read it;
// [motion] the round's files hold no duration or curve literal (the ratchet's own patterns, its regions and comments left out), the
//   ratchet's counts are lower than the round's start (24 / 10 / 71 / 37), and the changed values on the phone equal their tokens (the
//   tip, the rings, the seek ring, the found ring, the beat card, the pip, Azu on the beat, the demo swipe; the page's opening and closing
//   by a real tap on the Story and its Back);
// [focus] a real Tab onto a phone button: its ring is the accent; after a real click on App › 1.2's Focus ring = Halo it stays the full
//   accent and the halo's tint is the cue's (call 29; tests/test11j measures the ring and the halo as seen); the accent holds 3:1 on every
//   ground in Premium and Playful, light and dark;
// [floating] the beat card is the Bubble with its Floating form (padding space-4, gap space-3, the overlay shadow, the ✦ eyebrow), no guide
//   rule sets its padding, gap or shadow, and 1.2's Form row moves the other bubbles but never the beat card (the use's pick);
// [darkpanels] D.guide.darkPanels is gone; in dark mode the guide's panel and teleprompter show Aurora and the tour end's panel None; a real
//   click on 1.2's Dark panels' light = None changes the guide's panels only; 7.2 shows the reference to 1.2 and its button goes there;
// [shadows] present.css's depth shadows are on --ts-shadow-* and each such rule is tagged unity: sprite, every @keyframes has its own tween:
//   tag, and in dark mode the strip's word card has no shadow (the elevation colours are clear);
// [clicks] the clicks from a fresh tab to the two new or changed rows (Focus ring; Aurora (1.2 › Materials › Glass)), and to 7.2's reference.
// MUTATE=1: a duration literal put back (in a copy of present.css's text and on the phone), the long token at 1.3 s with the glint's 1100
// put back, #6FA8FF put back on the phone's ring, the guide's padding rule put back on the beat card, the guide's dark-panels row put back,
// a tween: tag taken out: [long], [motion], [focus], [floating], [darkpanels] and [shadows] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe'), LABD = path.join(__dirname, '..'), SRC = path.join(LABD, 'src'), M = !!process.env.MUTATE;
// the ratchet's patterns (tools/theme_ratchet.py: REGIONS, COMMENT, DURATION, CURVE, COLOUR, SIZE), as it reads a file
const REGIONS = /\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\/|\/\*\s*DATA \{[\s\S]*?\}\s*DATA\s*\*\//g, COMMENT = /\/\*[\s\S]*?\*\//g;
const DURATION = /(?<![\w.#$-])(?<!\bg:)(?!\d{3}0s\b)(?!0*\.?0+m?s\b)(?:\d+\.?\d*|\.\d+)m?s\b(?![-\d.])|\bduration\s*:\s*(?!0*\.?0+(?![\d.]))\d/g;
const CURVE = /cubic-bezier\(|\beasing\s*:\s*["'](?!cubic-bezier)/g;
const COLOUR = /(?<![&\w#])#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})(?![\w#-])|\b(?:rgba?|hsla?)\(/g;
const SIZE = /font-size:\s*(?:calc\()?([0-9.]+)px|font:[^;{}"'<>]*?\b([0-9.]+)px/g;
const FILES = ['guidance/present.css', 'guidance/present.js', 'guidance/editor.js', 'card/page-open.js', 'card/effects.js', 'core/assets.js', 'core/base.css', 'guide/dock.css', 'components/talk.css', 'components/surfaces.js', 'guide/panel-look.js'];
function literals(text) {
  const s = text.replace(REGIONS, '').replace(COMMENT, ''), n = re => (s.match(re) || []).length;
  let small = 0; for (const m of s.matchAll(SIZE)) if (parseFloat(m[1] || m[2]) < 13) small++;
  return { durations: n(DURATION), curves: n(CURVE), colours: n(COLOUR), small };
}
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const T0 = Date.now();
  // ----- the static half (Node) -----
  const text = {}; FILES.forEach(f => { text[f] = fs.readFileSync(path.join(SRC, f), 'utf8') });
  if (M) text['guidance/present.css'] = text['guidance/present.css'].replace('.gdbub.gd-in{animation:gdin var(--ts-duration) var(--ts-ease)}', '.gdbub.gd-in{animation:gdin .22s var(--ts-ease)}');
  const left = {}; FILES.forEach(f => { const c = literals(text[f]); if (c.durations || c.curves || c.colours || c.small) left[f] = c });
  ok('[motion] the round\'s files hold no duration, curve, colour or small-size literal (the ratchet\'s patterns, its regions and comments left out)', Object.keys(left).length === 0, left);
  const rj = JSON.parse(fs.readFileSync(path.join(LABD, 'tools', 'theme_ratchet.json'), 'utf8')), tot = { colours: 0, small_type: 0, durations: 0, curves: 0 };
  Object.values(rj).forEach(c => Object.keys(tot).forEach(k => tot[k] += c[k] || 0));
  ok('[motion] the ratchet\'s counts are lower than the round\'s start (24 / 10 / 71 / 37), and none of the round\'s files is left in it for a kind it ported',
    tot.colours < 24 && tot.small_type < 10 && tot.durations < 71 && tot.curves < 37 && !['guidance/present.css', 'guidance/present.js', 'guidance/editor.js', 'card/page-open.js'].some(f => rj[f] && (rj[f].durations || rj[f].curves)) &&
    !['card/effects.js', 'core/assets.js'].some(f => rj[f] && (rj[f].colours || rj[f].small_type)), tot);
  // [shadows], the static part: present.css outside its LAB ONLY regions
  let pc = text['guidance/present.css'].replace(/\/\*\s*LAB ONLY \{[\s\S]*?\}\s*LAB ONLY\s*\*\//g, '');
  if (M) pc = pc.replace('/* tween: MotionService, the seek ring\'s rotate 0 -> 360 (linear, a loop) */', '');
  const rules = [...pc.matchAll(/([^{}]+)\{([^{}]*)\}/g)].map(m => ({ sel: m[1].replace(COMMENT, '').trim(), body: m[2] }));
  const shBad = [], depth = [];
  rules.forEach(r => { const sh = /box-shadow\s*:\s*([^;}]*)/.exec(r.body); if (!sh) return;
    const tagged = /unity: sprite/.test(r.body), onTok = /var\(--ts-shadow-(floating|raised|overlay)\)/.test(sh[1]);
    const blur = sh[1].split(/,(?![^(]*\))/).some(part => { const l = part.match(/-?[\d.]+px|\b0\b/g) || []; return !/inset/.test(part) && !/none/.test(part) && l.length >= 3 && l[2] !== '0' && l[2] !== '0px' });
    if (onTok) depth.push(r.sel.slice(-40));
    if ((onTok || blur) && !tagged) shBad.push(r.sel.slice(-50) + ': untagged');
    if (blur && !/wall-mark/.test(sh[1])) shBad.push(r.sel.slice(-50) + ': a blur off the tokens (only the gold glows keep a recipe)') });
  const kf = [...pc.matchAll(/@keyframes\s+([\w-]+)\{(?:[^{}]*\{[^{}]*\})*[^{}]*\}([^\n]*)/g)].map(m => [m[1], /\/\*\s*tween:/.test(m[2])]);
  const kfBad = kf.filter(k => !k[1]).map(k => k[0]);
  ok('[shadows] present.css\'s depth shadows are on --ts-shadow-* and each rule that draws one is tagged unity: sprite (the two gold glows keep their recipe, tagged)', shBad.length === 0 && depth.length >= 9, { bad: shBad, onTokens: depth.length });
  // 12: the flinch and the shake left for the reactions' home (mascot/reactions.css, P3.4b3; tests/test11j)
  ok('[shadows] every @keyframes of present.css has its own tween: tag on its line', kf.length >= 12 && kfBad.length === 0, { keyframes: kf.length, untagged: kfBad });
  const dpLeft = fs.readdirSync(SRC, { recursive: true }).filter(f => /\.(js|css)$/.test(f)).filter(f => /darkPanels|DARK_PANELS|dkp-/.test(fs.readFileSync(path.join(SRC, f), 'utf8')));
  ok('[darkpanels] no module names D.guide.darkPanels, its list or its class any more', dpLeft.length === 0, dpLeft);

  // ----- the phone (the browser) -----
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), J = s => R(s).then(JSON.parse);
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(250) };
  const reset = 'if(G.on)stopTour();if(typeof hideStopUi==="function")hideStopUi();gdBeatClose();closeOverlays();ph.querySelectorAll(".gdtoast,.tepanel,.tepill,.gdglint,.gdfinger,.gdripple,.gdfound,.gdseek,.__t").forEach(function(x){x.remove()});G.te.open=false;' +
    'LAB.previewBar=false;LAB.rowDemo=false;LAB.phone.reduce=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:true};P.introSeen=true;P.profile.asked=true;P.profile.lang="en";P.profile.motion="phone";' +
    'D.app.motion.reduced="fade";D.guide.voice.set="device";D.guide.panel="dock";D.guide.mascot=true;D.guide.look="ink";D.guide.tourWords="prompter";' +
    'pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"full",reset:true});emit("profileChanged","motion");renderAll(false);""';
  const pf = async (k, v) => { await bar(p, k, v) };
  await R(reset); await pf('theme', 'premium'); await pf('mode', 'light'); await pf('text', 'm');
  if (M) {
    await R('var __m=document.createElement("style");__m.id="__mut";__m.textContent="#ph .gdbub.gd-in{animation-duration:.25s!important}:where(.ts-app) button:focus-visible{outline-color:#6FA8FF!important}#ph .gdbeat.ts-bubble{padding:18px 18px 16px;gap:12px}";document.head.appendChild(__m);' +
      'D.theme.shared.durations.filter(function(t){return t.name==="--ts-duration-long"})[0].value="1.3s";applyTokens();' +
      'gdGlint=eval("("+gdGlint.toString().replace(\'duration:motionMs("long")\',"duration:1100")+")");' +
      'D.guide.darkPanels="dark";on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;addRows(d,"s7cap",row("The panels in dark mode",pseg("D.guide.darkPanels",["aurora","dark"],["Aurora","Ink glass"]),""));return d.innerHTML});""');
    console.log('MUTATION: .22s put back (present.css text) and .25s on the tip; --ts-duration-long at 1.3 s, the glint\'s 1100 put back; #6FA8FF on the phone\'s ring; the guide\'s padding rule on the beat card; the guide\'s dark-panels row; the seek ring\'s tween: tag taken out');
  }

  // [long]
  const lg = await J('var o={tok:themeVar("--ts-duration-long"),ms:motionMs("long"),table:(D.theme.shared.durations.filter(function(t){return t.name==="--ts-duration-long"})[0]||{}).value};' +
    'setProfile("motion","reduced");o.reduced=motionMs("long");D.app.motion.reduced="cut";applyTokens();o.cut=motionMs("long");D.app.motion.reduced="fade";applyTokens();setProfile("motion","phone");' +
    'var L=motionMs("long");o.L=L;gdGlint({},{x:120,y:300},true);var g=ph.querySelector(".gdglint"),i=g&&g.querySelector("i");o.sweep=i&&i.getAnimations()[0]?i.getAnimations()[0].effect.getTiming().duration:-1;o.halo=g&&g.getAnimations()[0]?g.getAnimations()[0].effect.getTiming().duration:-1;' +
    'o.walkFloor=gdWalkMs(0,0,10,0);var m=document.createElement("div");m.className="mascot gd-findto __t";ph.appendChild(m);o.findWalk=getComputedStyle(m).transitionDuration;' +
    'var fd=document.createElement("div");fd.className="gdfound __t";ph.appendChild(fd);o.found=getComputedStyle(fd).animationDuration;' +
    'var el=scr.querySelector(".hero")||scr.firstElementChild,f1=gdFinger({about:"x"},null,el,"swipe");o.swipe=f1?f1.getAnimations()[0].effect.getTiming().duration:-1;var f2=gdFinger({about:"x"},null,el,"drag");o.drag=f2?f2.getAnimations()[0].effect.getTiming().duration:-1;' +
    'var f3=gdFinger({about:"x"},{x:200,y:400,box:{l:180,t:380,r:220,b:420}},null,"tap");o.tap=f3?f3.getAnimations()[0].effect.getTiming().duration:-1;var rp=ph.querySelector(".gdripple");o.ripple=rp&&rp.getAnimations()[0]?[rp.getAnimations()[0].effect.getTiming().duration,rp.getAnimations()[0].effect.getTiming().delay-f3.getAnimations()[0].effect.getTiming().delay]:null;gdFingerStop();' +
    'JSON.stringify(o)');
  ok('[long] --ts-duration-long is 1.1 s in the table and on the phone (1100 ms), 0.2 s under Reduced, 0 with Cuts', lg.table === '1.1s' && lg.tok === '1.1s' && lg.ms === 1100 && lg.reduced === 200 && lg.cut === 0, lg);
  ok('[long] the glint reads it (its sweep the token, its halo a fifth longer)', lg.sweep === lg.L && lg.halo === Math.round(lg.L * 1.2) && lg.L === 1100, { sweep: lg.sweep, halo: lg.halo, L: lg.L });
  ok('[long] the mascot\'s walk reads it (the walk\'s floor, Find it\'s walk to the found point) and so does the found ring', lg.walkFloor === lg.L && lg.findWalk === '1.1s, 1.1s' && lg.found === '1.1s', { walkFloor: lg.walkFloor, findWalk: lg.findWalk, found: lg.found });
  ok('[long] the demo finger reads it (a swipe the token, a drag half again, a tap a quarter longer, its ripple at the press)', lg.swipe === lg.L && lg.drag === Math.round(lg.L * 1.5) && lg.tap === Math.round(lg.L * 1.25) && lg.ripple && lg.ripple[0] === 500 && lg.ripple[1] === Math.round(lg.tap / 2),
    { swipe: lg.swipe, drag: lg.drag, tap: lg.tap, ripple: lg.ripple });

  // [motion] the changed values on the phone equal their tokens
  await R(reset);
  const mv = await J('var o={},t=function(n){return themeVar(n)},E=function(n){return THEME_EASE[n]},C=function(cls,html){var d=document.createElement("div");d.className=cls+" __t";if(html)d.innerHTML=html;ph.appendChild(d);return getComputedStyle(d)},Ci=function(cls){var d=document.createElement("div");d.className=cls+" __t";d.innerHTML="<i></i>";ph.appendChild(d);return getComputedStyle(d.querySelector("i"))};' +
    'var s=C("gdbub gd-in");o.tip=[s.animationDuration,s.animationTimingFunction];s=C("gdbub gd-out");o.tipOut=s.transitionDuration;s=C("gdring gd-pulse");o.ring=s.animationDuration;s=Ci("gdseek");o.seek=s.animationDuration;' +
    's=C("gdbeat bt-in");o.beat=[s.animationDuration,s.animationTimingFunction];s=C("tl-pip tl-new");o.pip=[s.animationDuration,s.animationTimingFunction];' +
    'var m=document.createElement("div");m.className="mascot gd-onbeat __t";ph.appendChild(m);o.onbeat=getComputedStyle(m).transitionDuration;' +
    'o.want={base:t("--ts-duration"),fade:t("--ts-duration-fade"),slow:t("--ts-duration-slow"),pulse:t("--ts-duration-pulse"),out:getComputedStyle(ph).getPropertyValue("--ts-ease").trim(),emph:getComputedStyle(ph).getPropertyValue("--ts-ease-emphasis").trim()};' +
    'ph.querySelectorAll(".__t").forEach(function(x){x.remove()});var b=document.createElement("div");b.className="gdbub __t";ph.appendChild(b);gdDemoSwipe();o.swipe=getComputedStyle(b).transitionDuration;JSON.stringify(o)');
  const sec = v => parseFloat(v), eq = (a, w) => Math.abs(sec(a) - sec(w)) < 0.001;
  const cb = v => String(v).replace(/\s/g, '').replace(/([,(])0\./g, '$1.');
  const motionBad = [];
  if (!(eq(mv.tip[0], mv.want.base) && cb(mv.tip[1]) === cb('cubic-bezier(0.33,1,0.68,1)'))) motionBad.push('tip ' + mv.tip);
  if (!mv.tipOut.split(',').every(x => eq(x, mv.want.fade))) motionBad.push('tip out ' + mv.tipOut);
  if (!eq(mv.ring, sec(mv.want.pulse) / 2)) motionBad.push('ring ' + mv.ring);
  if (!eq(mv.seek, mv.want.pulse)) motionBad.push('seek ' + mv.seek);
  if (!eq(mv.beat[0], mv.want.base)) motionBad.push('beat ' + mv.beat);
  if (!(eq(mv.pip[0], mv.want.slow) && cb(mv.pip[1]) === cb(mv.want.emph))) motionBad.push('pip ' + mv.pip);
  if (!eq(mv.onbeat, mv.want.slow)) motionBad.push('Azu on the beat ' + mv.onbeat);
  if (!mv.swipe.split(',').every(x => eq(x, mv.want.slow))) motionBad.push('demo swipe ' + mv.swipe);
  // the page opening and closing, by a real tap on the Story's preview and the page's Back
  await R(reset); await R('scr.scrollTop=0;var g=scr.querySelector(\'[data-go="story"]\');if(g)g.scrollIntoView({block:"center"});""'); await W(400);
  await p.locator('#scr [data-go="story"]').first().click(); await W(120);
  const po = await J('var a=PO.anims&&PO.anims[0];JSON.stringify({view:ui.view,ms:a?a.effect.getTiming().duration:-1,ease:a?a.effect.getTiming().easing:"",want:motionMs("page-open"),wantEase:motionEase("out")})');
  await W(700); await p.locator('#ph [data-go="main"]').first().click(); await W(120);
  const pc2 = await J('var a=PO.anims&&PO.anims[0];JSON.stringify({view:ui.view,ms:a?a.effect.getTiming().duration:-1,ease:a?a.effect.getTiming().easing:"",want:motionMs("page-close"),wantEase:motionEase("inout")})');
  if (!(po.view === 'story' && po.ms === po.want && po.ms === 420 && cb(po.ease) === cb(po.wantEase))) motionBad.push('page opening ' + JSON.stringify(po));
  if (!(pc2.view === 'main' && pc2.ms === pc2.want && pc2.ms === 300 && cb(pc2.ease) === cb(pc2.wantEase))) motionBad.push('page closing ' + JSON.stringify(pc2));
  ok('[motion] the changed values on the phone equal their tokens (the tip in and out, the marker\'s ring, the seek ring on the pulse, the beat card, the pip, Azu on the beat, the demo swipe, the page\'s opening 420 and closing 300 by a real tap)', motionBad.length === 0, { bad: motionBad, mv, po, pc2 });

  // [focus]: a real Tab from the See it as label onto its first chip
  const focusRead = async () => {
    await R('ui.stop="full";renderAll(true);var c=scr.querySelector(".ts-chip");if(c)c.scrollIntoView({block:"center"});""'); await W(300);
    const box = await p.evaluate(() => { const r = ph.getBoundingClientRect(); const e = [...scr.querySelectorAll('button.ts-chip')].filter(x => { const q = x.getBoundingClientRect(); return q.width && q.top > r.top + 60 && q.bottom < r.bottom - 120 })[0];
      if (!e) return null; e.dataset.tfocus = '1'; const q = e.getBoundingClientRect(); return { x: q.left + q.width / 2, y: q.top - 14 } });
    if (!box) return { err: 'no button in view' };
    await p.mouse.click(box.x, box.y); await W(150);
    let st = null;
    for (let i = 0; i < 6; i++) { await p.keyboard.press('Tab'); await W(120);
      st = await J('var a=document.activeElement,s=a?getComputedStyle(a):null;JSON.stringify({inPh:!!(a&&ph.contains(a)),tag:a?a.tagName:"",fv:!!(a&&a.matches(":focus-visible")),col:s?s.outlineColor:"",w:s?s.outlineWidth:"",st:s?s.outlineStyle:"",sh:s?s.boxShadow:"",ring:themeVar("--ts-accent-ring")||themeVar("--ts-accent"),fw:themeVar("--ts-focus-width"),fg:themeVar("--ts-focus-gap"),accent:themeVar("--ts-accent"),tint:themeVar("--ts-tint-focus"),halo:themeVar("--ts-tint-focus-halo")})');
      if (st.inPh && st.tag === 'BUTTON') break }
    return st;
  };
  const rgb = v => { if (!v) return null; const m = /color\(srgb ([\d.e-]+) ([\d.e-]+) ([\d.e-]+)(?: \/ ([\d.]+))?\)/.exec(v); if (m) return [m[1] * 255, m[2] * 255, m[3] * 255, m[4] === undefined ? 1 : +m[4]];
    const n = /rgba?\(([\d.]+),\s*([\d.]+),\s*([\d.]+)(?:,\s*([\d.]+))?\)/.exec(v); if (n) return [+n[1], +n[2], +n[3], n[4] === undefined ? 1 : +n[4]];
    const h = /^#([0-9a-f]{6})$/i.exec(v.trim()); if (h) { const k = parseInt(h[1], 16); return [k >> 16 & 255, k >> 8 & 255, k & 255, 1] } return null };
  const near = (a, b2, alpha) => a && b2 && [0, 1, 2].every(i => Math.abs(a[i] - b2[i]) <= 1.01) && Math.abs(a[3] - alpha) < 0.02;
  await R(reset);
  const f1 = await focusRead();
  /* V7g1: since V7d3 the ring is drawn by the part as two box-shadows (the sheet's colour for the gap, then --ts-accent-ring for the width: components/*.css), never an outline */
  const ringOf = f => { if (!f || !f.sh) return null; const m = [...f.sh.matchAll(/(rgba?\([^)]*\)|color\([^)]*\))\s+0px\s+0px\s+0px\s+([\d.]+)px/g)].map(x => ({ c: rgb(x[1]), spread: +x[2] })); return m.length >= 2 ? m[m.length - 1] : null };
  const r1 = ringOf(f1);
  ok('[focus] a real Tab onto a phone button: its ring (the part\'s two shadows: the gap, then the width, V7d3) is the look\'s accent ring colour', f1 && f1.inPh && f1.fv && f1.st === 'none' && r1 && near(r1.c, rgb(f1.ring), 1) && Math.abs(r1.spread - (parseFloat(f1.fg) + parseFloat(f1.fw))) < 0.5, { f1, r1 });
  await R('ui.tab="app";ui.level=1;ui.stylesPane="effects";ui.stylesTab="";ui.op={"n:1.5":true,"pol:access":true,"n:1.2":true,"n:1.2.5":true,"ap:motion":true};renderEditor();""'); await W(250);
  await tap('#ed [data-set="@D.app.theme.focus"][data-v="halo"]');
  const f2 = await focusRead();
  ok('[focus] after a real click on App › 1.2 › Focus ring = Halo, the ring stays the full accent (--ts-tint-focus 100) and the halo\'s tint is the cue\'s (60 %)', f2 && f2.inPh && f2.fv && +f2.tint === 100 && (f2.halo === 'var(--ts-tint-cue)' || +f2.halo === 60), f2);
  ok('[focus] ...its colour is the accent ring at 1 (the outer shadow)', f2 && ringOf(f2) && near(ringOf(f2).c, rgb(f2.ring), 1), f2);
  await tap('#ed [data-set="@D.app.theme.focus"][data-v="accent"]');
  const ct = await J('var G4=[["glass","light"],["glass","dark"],["balloons","light"],["balloons","dark"]],GR=["--ts-bg","--ts-surface","--ts-surface-2","--ts-sheet-open","--ts-panel","--ts-tonal","--ts-bar"],out={};' +
    'G4.forEach(function(lm){var look=themeOption("style",lm[0]),pk=Object.assign({style:lm[0]},look.picks||{}),t=themeResolve(lm[1],pk),a=themeRgba(t["--ts-accent-ring"]||t["--ts-accent"]),r={};' +
    'GR.forEach(function(g){var c=themeRgba(t[g]);if(!c)return;var base=c[3]<1?themeOver(c,themeRgba(t["--ts-bg"])):c;r[g]=[+themeContrast(a,base).toFixed(2)]});out[lm.join(" ")]=r});JSON.stringify(out)');
  const accentFail = [];
  Object.entries(ct).forEach(([k, r]) => Object.entries(r).forEach(([g, v]) => { if (v[0] < 3) accentFail.push(k + ' ' + g + ' ' + v[0]) }));
  ok('[focus] the accent holds 3:1 on every ground the phone\'s controls sit on, in Premium and Playful, light and dark (linear light)', accentFail.length === 0, { accentFail, ratios: ct });

  // [floating]
  const beat = 'D.guide.look="ink";startTour({id:"g3"});ui.dockH="mini";renderGuide();stopSpeech();gdBeatDraw({label:"Q",said:"Before we go on, a quick question!"});gdBeatBody(\'<div class="bt-chips">\'+gdBeatChip("goon","Go on","pri",8)+gdBeatChip("qfirst","A question first","",0)+\'</div>\',"");""';
  await R(reset); await R(beat); await W(600);
  const fl = await J('var c=ph.querySelector(".gdbeat"),s=getComputedStyle(c),pr=document.createElement("div");pr.className="__t";pr.style.boxShadow="var(--ts-shadow-overlay)";ph.appendChild(pr);' +
    'var bad=[];[].forEach.call(document.styleSheets,function(sh){var rs;try{rs=sh.cssRules}catch(e){return}[].forEach.call(rs,function(r){if(!r.selectorText||!/gdbeat|\\.bt-/.test(r.selectorText))return;var m=false;try{m=c.matches(r.selectorText)}catch(e){}' +
    'if(m&&["padding","padding-top","padding-left","gap","row-gap","box-shadow"].some(function(k){return r.style.getPropertyValue(k)}))bad.push(r.selectorText)})});' +
    'JSON.stringify({cls:c.className,pt:s.paddingTop,pl:s.paddingLeft,gap:s.rowGap,sh:s.boxShadow,want:{s4:themeVar("--ts-space-4"),s3:themeVar("--ts-space-3"),sh:getComputedStyle(pr).boxShadow},sign:!!c.querySelector(".ts-bubble__sign"),signText:(c.querySelector(".ts-bubble__sign")||{}).textContent,bad:bad})');
  ok('[floating] the beat card is the Bubble with its Floating form: padding space-4, gap space-3, the overlay shadow, the ✦ eyebrow', /ts-bubble--form-floating/.test(fl.cls) && fl.pt === fl.want.s4 && fl.pl === fl.want.s4 && fl.gap === fl.want.s3 && fl.sh === fl.want.sh && fl.sh !== 'none' && fl.sign, fl);
  ok('[floating] no guide rule sets the beat card\'s padding, gap or shadow (the Ink look)', fl.bad.length === 0, fl.bad);
  await R('ui.tab="app";ui.level=1;ui.stylesPane="style";ui.stylesTab="";ui.op={"n:1.2":true,"n:1.2.4":true,"ap:comp":true,"ap:c:bubble":true};renderEditor();""'); await W(250);
  await tap('#ed [data-set="@D.app.components.bubble.form"][data-v="floating"]');
  const kitF = await J('var h=compHtml("bubble",{text:"x"});JSON.stringify({kit:/form-floating/.test(h)})');
  await tap('#ed [data-set="@D.app.components.bubble.form"][data-v="speech"]');
  await R(reset); await R(beat); await W(500);
  const kitS = await J('var h=compHtml("bubble",{text:"x"});JSON.stringify({kit:/form-speech/.test(h),beat:/form-floating/.test(ph.querySelector(".gdbeat").className),opt:D.app.components.bubble.form})');
  ok('[floating] 1.2\'s Form row (real clicks) moves the other bubbles (Floating, then Speech) and never the beat card (its use picks Floating)', kitF.kit && kitS.kit && kitS.beat && kitS.opt === 'speech', { kitF, kitS });

  // [darkpanels]
  const dpRead = async () => { await R(reset); await pf('mode', 'dark');
    await R('D.guide.tourWords="tele";startTour({id:"g2"});ui.dockH="mini";renderGuide();stopSpeech();""'); await W(500);
    const a = await J('var d=ph.querySelector(".gdock"),t=ph.querySelector(".gtele");JSON.stringify({dock:d?(d.className.match(/sk-\\w+/)||[""])[0]:"missing",tele:t?(t.className.match(/sk-\\w+/)||[""])[0]:"missing",glow:t&&t.querySelector(".tl-glow")?getComputedStyle(t.querySelector(".tl-glow")).backgroundImage.slice(0,15):"none",dockLight:d?getComputedStyle(d,"::before").backgroundImage.slice(0,15):""})');
    await R('stopTour();G.te.poi=svPoi();G.te.open="open";teDraw();""'); await W(400);
    const e = await J('var e=ph.querySelector(".tepanel");JSON.stringify({cls:e?(e.className.match(/ts-panel--light-\\w+/)||[""])[0]:"missing",before:e?getComputedStyle(e,"::before").content:"missing"})');
    await pf('mode', 'light'); return Object.assign(a, { other: e }) };
  const gone = await J('JSON.stringify({gone:D.guide.darkPanels===undefined,def:D.app.materials.glass.aurora})');
  ok('[darkpanels] D.guide.darkPanels is gone; the panel\'s Dark panels\' light defaults to Aurora (the guide as before)', gone.gone && gone.def === 'on', gone);
  const d1 = await dpRead();
  ok('[darkpanels] in dark mode the guide\'s panel and teleprompter show Aurora, and the tour end\'s panel None', d1.dock === 'sk-aurora' && d1.tele === 'sk-aurora' && /gradient/.test(d1.glow) && /gradient/.test(d1.dockLight) && d1.other.cls === 'ts-panel--light-none' && d1.other.before === 'none', d1);
  const optClick = async v => { await R('ui.tab="app";ui.level=1;ui.stylesPane="materials";ui.stylesTab="";ui.op={"n:1.2":true,"ap:mat":true,"ap:mat:glass":true};renderEditor();""'); await W(250); await tap(`#ed [data-set="@D.app.materials.glass.aurora"][data-v="${v === 'none' ? 'off' : 'on'}"]`) };
  await optClick('none'); const d2 = await dpRead();
  await optClick('aurora'); const d3 = await dpRead();
  ok('[darkpanels] a real click on 1.2 › Materials › Glass › Aurora = Off changes the guide\'s panels only (the panel alone, the old Ink glass); Aurora puts them back; the tour end stays None',
    d2.dock === 'sk-dark' && d2.tele === 'sk-dark' && d2.other.cls === 'ts-panel--light-none' && d3.dock === 'sk-aurora' && d3.other.cls === 'ts-panel--light-none', { none: d2, aurora: d3 });
  /* the reference sits where the row was: Guide › 7.1 The mascot › Speech on screen › The panels (the index lists "in dark" under 7.2) */
  await R('ui.tab="guide";ui.op={};ui.op.s7mascot=true;ui.op["gt:speech"]=true;ui.level=9;renderEditor();""'); await W(400);
  const refs = await J('var F=ed.querySelector("[data-fo=\\"gt:speech\\"]"),hit=F&&[].filter.call(F.querySelectorAll(".row.ref"),function(r){var l=r.querySelector("label");return l&&l.textContent==="The panels in dark mode"})[0];' +
    'var real=F?[].filter.call(F.querySelectorAll(".row:not(.ref) label"),function(l){return l.textContent==="The panels in dark mode"}).length:-1;JSON.stringify({ref:!!hit,go:hit?hit.querySelector("[data-gonode]").dataset.gonode:"",real:real})');
  let wentTo = null;
  if (refs.ref) { await tap('#ed [data-fo="gt:speech"] .row.ref [data-gonode="1.2.10|ap:mat"]'); wentTo = await J('JSON.stringify({tab:ui.tab,open:!!(ui.op&&ui.op["ap:mat"])})') }
  ok('[darkpanels] the Guide tab (7.1 › Speech on screen, where the row was) shows the panels in dark mode as a reference to 1.2 (no row of its own), and its button opens App › 1.2.10 Materials (V7d3: Aurora is the Glass material\'s option)', refs.ref && refs.real === 0 && refs.go === '1.2.10|ap:mat' && wentTo && wentTo.tab === 'app' && wentTo.open, { refs, wentTo });

  // [shadows] in dark mode the strip's word card has no shadow (the elevation colours are clear), in light it has the raised one
  const strip = async mode => { await R(reset); await pf('mode', mode);
    await R('startTour({id:"g3"});ui.dockH="mini";renderGuide();stopSpeech();G.gd.ds={on:true,word:"Palace",caught:2};gdTailDraw();""'); await W(400);
    return J('var w=ph.querySelector(".tl-word"),pr=document.createElement("div");pr.className="__t";pr.style.boxShadow="var(--ts-shadow-raised)";ph.appendChild(pr);JSON.stringify({sh:w?getComputedStyle(w).boxShadow:"missing",want:getComputedStyle(pr).boxShadow})') };
  const sl = await strip('light'), sd = await strip('dark'); await pf('mode', 'light');
  const clear = v => /rgba\(0, 0, 0, 0\)/.test(v) || v === 'none';
  ok('[shadows] the strip\'s word card has the raised shadow in light mode and none in dark mode (the elevation colours are clear there, as the rest of the app)', sl.sh === sl.want && !clear(sl.sh) && clear(sd.sh), { light: sl, dark: sd });

  // [clicks] from a fresh tab: the clicks to each new or changed row
  // a fresh tab: a new page, as the developer opens the Lab
  const clicks = async (tab, label, opens) => { const q = await b.newPage({ viewport: { width: 1500, height: 1000 } }); await q.goto(url, { timeout: 120000 });
    await q.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await q.waitForTimeout(600);
    const Rq = s => q.evaluate(x => LAB.run(x), s), tq = async sel => { await q.locator(sel).first().scrollIntoViewIfNeeded(); await q.locator(sel).first().click(); await q.waitForTimeout(250) };
    let n = 0; await tq(`.utabs [data-tab="${tab}"]`); n++;
    for (const fo of opens) { const vis = await Rq(`(function(){var r=[].filter.call(ed.querySelectorAll(".row label"),function(l){return l.textContent.indexOf(${JSON.stringify(label)})>=0&&l.checkVisibility()&&l.getBoundingClientRect().height>0})[0];return r?"1":""})()`);
      if (vis) break; await tq(/^tab:/.test(fo) ? `#ed [data-edtab="${fo.slice(4)}"]` : `#ed details[data-fo="${fo}"] > summary`); n++ }
    const vis = await Rq(`(function(){var r=[].filter.call(ed.querySelectorAll(".row label"),function(l){return l.textContent.indexOf(${JSON.stringify(label)})>=0&&l.checkVisibility()&&l.getBoundingClientRect().height>0})[0];return r?"1":""})()`);
    await q.close(); return vis ? n : -1 };
  const cFocus = await clicks('app', 'Focus ring', ['n:1.5', 'pol:access']), cPanel = await clicks('app', 'Aurora', ['n:1.2', 'tab:pane:materials', 'ap:mat', 'ap:mat:glass']);
  console.log('CLICKS Focus ring ' + cFocus + ', Aurora ' + cPanel);
  ok('[clicks] from a fresh tab: Focus ring in 3 clicks (App, Effects, Accessibility and motion: V7d3 moved it to 1.5), Aurora in 5 (App, 1.2, Materials, Materials\' fold, Glass: V7d3 made it the Glass material\'s option)', cFocus === 3 && cPanel > 0 && cPanel <= 5, { cFocus, cPanel });

  await R(reset);
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log('time ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? fails + ' FAILED' : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
