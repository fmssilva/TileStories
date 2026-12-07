// test10w (Playwright + the installed Edge): node tests/test10w.js -> PASS/FAIL per check. Merge round P3.2: the reach test's first half
// (COMPONENT_MAP §4: every registry component; P3.3 and P3.4 add the card's chrome and the guide). Real clicks on the scope bar switch
// the look (Premium / Playful), the mode (light / dark) and the text size; every part of every component on the kit page is read back
// from the computed style.
// [list] every registered component is in the test (its section on the kit page); a component class in components/*.css that no
//   component registers fails (a new part must join the registry);
// [reach] in Premium and Playful x light and dark, every colour a part paints (words, grounds, borders) is a resolved theme value for
//   that profile, and every font size, corner and padding is a resolved length token: no part keeps a value of its own;
// [follows] each component's colours change with the mode (Premium and Playful) and with the look (light and dark);
// [text] Text L (the scope bar) multiplies every part's font size by the step (1.2): the type reaches every part;
// [static] components/*.css hold no literal colour, size or duration (only var(--ts-*), 0, unitless factors; frames.css's sprite
//   metadata and the kit page's LAB frame named).
// MUTATE=1: the chip paints a literal ground, the button a literal radius, the kit forgets the tile: [reach], [list] and [static] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe'), SRC = path.join(__dirname, '..', 'src', 'components');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const css = {}; fs.readdirSync(SRC).filter(f => f.endsWith('.css')).forEach(f => { css[f] = fs.readFileSync(path.join(SRC, f), 'utf8') });
  if (process.env.MUTATE) {
    css['chips.css'] += '\n.ts-chip{background:#E0E0E0}';
    await R('var st=document.createElement("style");st.textContent=".ts-chip{background:#E0E0E0!important}.ts-btn{border-radius:7px!important}";document.head.appendChild(st);var k=COMPONENTS.tile.kit;COMPONENTS.tile.kit=function(){return""};kitSection=function(id){return id==="tile"?"":\'<section class="ts-kit__comp" data-comp="\'+id+\'"><div class="ts-kit__name"><b></b></div>\'+COMPONENTS[id].kit()+"</section>"};""');
    console.log('MUTATION: a literal chip ground and button radius; the tile left off the kit page');
  }
  await R('ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();closeOverlays();D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=true;' +
    'P.profile.motion="reduced";P.profile.text="m";ui.kit.toast=true;ui.kit.dialog=true;ui.kit.choice=1;ui.kit.result=false;D.app.materials.glass.aurora="on";ui.kit.all=true;goScreen("kit",{reset:true});renderAll(false);""');
  await W(500);
  const ids = JSON.parse(await R('JSON.stringify(COMP_ORDER)'));

  // ---------- [list] ----------
  const onKit = JSON.parse(await R('JSON.stringify([].map.call(scr.querySelectorAll(".ts-kit__comp[data-comp]"),function(s){return s.dataset.comp}))'));
  const clsOf = JSON.parse(await R('JSON.stringify([].concat.apply([],COMP_ORDER.map(function(id){return[COMPONENTS[id].cls].concat(COMPONENTS[id].parts||[])})))'));
  const roots = new Set(); Object.keys(css).forEach(f => (css[f].match(/\.ts-[a-z0-9]+(?=[\s.:,{>+~\[)_-]|--)/g) || []).forEach(c => roots.add(c.slice(1).replace(/(__|--).*$/, ''))));
  const KNOWN = ['ts-kit', 'ts-icon', 'ts-style', 'ts-mode', 'ts-motion', 'ts-app', 'ts-mat',   /* ts-mat: the materials registry's classes (V7a) */
    'ts-buttons', 'ts-voice',     /* the Buttons and Voice knobs' classes on the phone's root, as ts-style (core/theme.js) */
    'ts-shape', 'ts-drawn',       /* the shape primitives (components/shapes.js, 1.2.3 Primitives): a motif's clip, Playful's drawn frame */
    'ts-frames', 'ts-hill', 'ts-glass',   /* V7d / V7d3: Balloons' generated 9-slice frames, the entry's hill shape (components/shapes.css), the Glass material's own classes: parts of no component */
    'ts-sysdock', 'ts-touch', 'ts-hand'];                /* the system notices' docks (components/messages.js sysNotice): where a Toast stands, no part of its own */
  const stray = [...roots].filter(c => !clsOf.includes(c) && !KNOWN.some(k => c === k || c.indexOf(k + '-') === 0));
  ok(`[list] every one of the ${ids.length} registered components is on the kit page and in this test; every component class in components/*.css belongs to one`, ids.length === 34 && ids.every(i => onKit.includes(i)) && stray.length === 0, { missing: ids.filter(i => !onKit.includes(i)), stray });

  // ---------- [reach] [follows] ----------
  const qa = v => String(v).replace(/rgba\((\d+),(\d+),(\d+),([0-9.]+)\)/, (m, r, g, b, a) => 'rgba(' + r + ',' + g + ',' + b + ',' + Math.round(Math.round(+a * 255) / 255 * 1000) / 1000 + ')');
  const tokens = () => R(`(function(){var v=themeResolve(themeMode(),Object.assign({},themePicks(),{text:profileNow().text})),c={},l={};Object.keys(v).forEach(function(n){var x=String(v[n]);if(themeRgba(x))c[themeCss(x,"colours").replace(/\\s+/g,"")]=n;else if(/^-?[0-9.]+(px|%)$/.test(x))l[x]=n});return JSON.stringify({c:c,l:l})})()`).then(JSON.parse).then(t => { const c = {}; Object.keys(t.c).forEach(k => { c[qa(k)] = t.c[k] }); t.c = c; return t });
  const read = id => R(`(function(){var s=scr.querySelector('.ts-kit__comp[data-comp="${id}"]');if(!s)return"null";var out=[];
    [].forEach.call(s.querySelectorAll("*"),function(e){var cn=typeof e.className==="string"?e.className:"";if(e.closest(".ts-kit__name")||/(^|\\s)ts-kit__/.test(cn)||e.closest("svg")&&e.tagName!=="svg")return;var cs=getComputedStyle(e);if(cs.display==="none"||cs.visibility==="hidden")return;
      var add=function(k,v){v=String(v).replace(/\\s+/g,"");if(!v||/rgba\\(\\d+,\\d+,\\d+,0\\)/.test(v)||v==="transparent")return;out.push({k:k,v:v,el:(cn||e.tagName).slice(0,36)})};
      if(e.childNodes&&[].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()})){add("color",cs.color);out.push({k:"font",v:cs.fontSize,el:(cn||e.tagName).slice(0,36)})}
      add("background",cs.backgroundColor);if(parseFloat(cs.borderTopWidth)>0&&cs.borderTopStyle!=="none"&&cs.borderImageSource==="none")add("border",cs.borderTopColor);
      if(cs.borderImageSource==="none"&&cs.borderTopLeftRadius!=="0px")out.push({k:"radius",v:cs.borderTopLeftRadius,el:(cn||e.tagName).slice(0,36)});
      ["paddingTop","paddingLeft"].forEach(function(q){if(cs[q]!=="0px")out.push({k:"pad",v:cs[q],el:(cn||e.tagName).slice(0,36)})})});return JSON.stringify(out)})()`).then(JSON.parse);
  const PROFILES = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const strays = [], seen = {};
  for (const [look, mode] of PROFILES) {
    await bar(p, 'theme', look); await bar(p, 'mode', mode); await W(250); await R('ui.kit.all=true;goScreen("kit");renderPhone(false);""'); await W(300);
    const tok = await tokens(), prof = look + '/' + mode;
    for (const id of ids) {
      const got = await read(id); if (!got) { strays.push(prof + ' ' + id + ': not drawn'); continue }
      got.forEach(x => {
        const isC = x.k === 'color' || x.k === 'background' || x.k === 'border';
        if (isC ? !tok.c[qa(x.v)] : !tok.l[x.v]) strays.push(prof + ' ' + id + ' ' + x.el + ' ' + x.k + ' ' + x.v);
      });
      seen[id] = seen[id] || {}; seen[id][prof] = got.filter(x => x.k === 'color' || x.k === 'background').map(x => x.v).sort().join(',');
    }
  }
  ok(`[reach] every colour, font size, corner and padding of the ${ids.length} components, in Premium and Playful x light and dark (real clicks on the scope bar), is a resolved theme value`, strays.length === 0, { n: strays.length, first: strays.slice(0, 10) });
  const still = [];
  // drawn over a picture: the over-media tokens, the same in every look and mode (a fixed rule, F29: words on a photo keep the scrim's contrast)
  const OVER_MEDIA = ['recon'];
  ids.filter(id => OVER_MEDIA.indexOf(id) < 0).forEach(id => { const s = seen[id] || {}; [['premium/light', 'premium/dark'], ['playful/light', 'playful/dark'], ['premium/light', 'playful/light'], ['premium/dark', 'playful/dark']].forEach(([a, c]) => { if (!s[a] || s[a] === s[c]) still.push(id + ': ' + a + ' = ' + c) }) });
  ok('[follows] each component\'s colours change with the mode (Premium, Playful) and with the look (light, dark): the profile reaches it through the tokens', still.length === 0, still.slice(0, 8));

  // ---------- [text] ----------
  await bar(p, 'theme', 'premium'); await bar(p, 'mode', 'light'); await W(200);
  const fonts = () => R('ui.kit.all=true;goScreen("kit");renderPhone(false);JSON.stringify([].map.call(scr.querySelectorAll(".ts-kit__comp[data-comp] *"),function(e){return e.closest(".ts-kit__name,.ts-kit__label,.ts-kit__state small")||!e.childNodes.length||![].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()})?null:parseFloat(getComputedStyle(e).fontSize)}).filter(function(x){return x}))').then(JSON.parse);
  const fM = await fonts(); await bar(p, 'text', 'l'); await W(300); const fL = await fonts(); await bar(p, 'text', 'm'); await W(200);
  const offT = fM.map((v, i) => [v, fL[i]]).filter(([m, l]) => Math.abs(l - Math.round(m * 1.2 * 10) / 10) > 0.11);
  ok(`[text] Text L multiplies every one of the components' ${fM.length} text sizes by 1.2 (the precomputed step), none under 13 px at M`, fM.length > 150 && fM.length === fL.length && offT.length === 0 && Math.min.apply(null, fM) >= 13, { n: fM.length, off: offT.slice(0, 6), min: Math.min.apply(null, fM) });

  // ---------- [static] ----------
  const lit = [];
  Object.keys(css).forEach(f => {
    let s = css[f].replace(/\/\*[\s\S]*?\*\//g, '');
    if (f === 'frames.css') s = s.replace(/\.ts-style-balloons\{\s*--kb-[\s\S]*?\}/, '');   // the sprites' slice metadata (Unity: their import settings)
    if (f === 'kit.css') s = s.replace(/height:320px/, '');                                // LAB: the kit's frame
    s = s.replace(/var\(--ts-app-glass-blur\) \* 1px/g, '');                            // the blur token is a number (Unity: the shader's radius)
    s = s.replace(/var\(--ts-navbar-(height|disc-raised)\) \* 1px/g, '');               // CardTokens.uss's unitless nav bar numbers (NavBarView reads them in C#)
    (s.match(/#[0-9a-fA-F]{3,8}\b|\brgba?\(|\b\d*\.?\d+(px|ms|s|pt|em|rem|vh|vw)\b/g) || []).forEach(m => lit.push(f + ': ' + m));
  });
  ok('[static] components/*.css hold no literal colour, size or duration: only var(--ts-*), 0 and unitless factors (frames.css\'s sprite metadata and the kit\'s LAB frame named)', lit.length === 0, lit.slice(0, 8));
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
