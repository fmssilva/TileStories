// test11b (Playwright + the installed Edge): node tests/test11b.js -> PASS/FAIL per check. Merge round P3.3b2: the card's states, cues and
// panels on the registry and the global styles (call 24), and 1.2's look assets. Real input: the scope bar (look, mode, text, motion), the
// Editor's state rows and their Try buttons, the card's settings disc, a tap on an underlined word, the wall's Explore button, the App tab's rows.
// [states] each loading look (skeleton, tiles, spinner), the offline banner, the done toast, the done button and the mascot's bubble is drawn
//   by its registry part (states, message, button's done state, bubble) in Premium and Playful x light and dark, on its tokens;
// [cues] the tip is the message, the bar's ring the halo ring, the glow the ring tint, the sweep and the slide one pulse long on the swing
//   curve; under Reduce Motion the ring and the glow stand still, the tip fades, the sweep and the slide do not play; under Calm and Reduced
//   the states' loops stop;
// [terms] the term popup's and page's CSS lives outside editor/ (card/terms.css, which the ratchet reads); a real tap on a word opens the
//   anchored Panel on the tokens;
// [panels] Settings (the sheet, segmented, a switch), See it as (chip row, chips, the eyebrow), Who's exploring (the choice's option cards,
//   a text button) and Explore (the list, an icon button, the glass button) read their tokens; See it as's label is 13 or more at Text S;
// [assets] 1.2's Fonts and UI icons, each reached by real clicks from a fresh tab (counted); every icon of the grid is uiIcon()'s, this
//   round's icons among them; each Aa sample in its look's font token; no inline <svg> icon in this round's files; the TODO line gone.
// MUTATE=1: the banner's own word colour back, a literal duration on the ring, the popup's old radius and ground, a 12 px See it as label,
//   the frame icon taken out of UI_ICONS: [states], [cues], [terms], [panels], [assets] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe'), SRC = path.join(__dirname, '..', 'src'), M = !!process.env.MUTATE;
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), W = ms => p.waitForTimeout(ms), T0 = Date.now(), J = s => R(s).then(JSON.parse);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(300) };
  const reset = 'if(G.on)stopTour();closeOverlays();stateHide();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;P.profile.lang="en";' +
    'P.profile.motion="phone";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;P.profile.text="m";P.profile.style="auto";P.profile.mode="phone";P.profile.audience="expert";D.wall.theme={};' +
    'Object.assign(D.app.theme,{mode:"light",style:"premium"});SCOPE_KNOB_SLOTS.forEach(function(k){D.app.theme[k]=scopeFull("D.app.theme."+k,function(c){return themeStyleOwn(c.style,k)})});scopeExpandAll();' +
    'applyTokens();pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"half",reset:true});ui.tab="card";ui.level=9;ui.op={s5states:true};renderAll(false);""';
  await R(reset); await W(500);
  if (M) {
    await R('var st=document.createElement("style");st.textContent=".stv .ts-message--banner{color:#2B2B2B!important}.hintring{animation-duration:1.3s!important}.gpop{border-radius:14px!important;background:#FFFFFF!important}.lensbar .lbl{font-size:12px!important}";document.head.appendChild(st);delete UI_ICONS.frame;""');
    console.log('MUTATION: the banner words #2B2B2B; the ring 1.3 s; the popup 14 px on white; the See it as label 12 px; no frame icon');
  }
  const LOOKS = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  // a profile to look at and edit in: the Editor edits only on the visitor's defaults (P3.5b2a: off them it is view only), so each look
  // and mode is made the default (App › 1.1 › The visitor's defaults), the scope bar then on it
  const prof = async (look, mode, text) => { await R(`D.app.theme.style="${look}";D.app.theme.mode="${mode}";P.profile.style="${look}";P.profile.mode="${mode}";emit("profileChanged","test");renderAll(true);""`); await W(200); if (text) await bar(p, 'text', text) };
  // a token as the phone resolves it, read through the same property on a probe in the phone
  const tok = (prop, name) => R(`(function(){var e=document.createElement("div");e.style.setProperty(${JSON.stringify(prop)},"var(${name})");ph.appendChild(e);var v=getComputedStyle(e).getPropertyValue(${JSON.stringify(prop)});e.remove();return v})()`);
  const cs = (sel, prop, pseudo) => R(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});return e?getComputedStyle(e${pseudo ? ',' + JSON.stringify(pseudo) : ''}).getPropertyValue(${JSON.stringify(prop)}):"(none)"})()`);
  const has = sel => R(`!!ph.querySelector(${JSON.stringify(sel)})`);
  // a state through the Editor's row (a real click on its look) and its Try button
  const tryState = async (kind, look, wait) => {
    await R('stateHide();ui.tab="card";ui.level=9;ui.op={s5states:true};renderEditor();""');
    await tap(`#ed [data-set="@D.card.states.${kind}"][data-v="${look}"]`); await tap(`#ed [data-sttry="${kind}"]`); await W(wait || 700);
  };

  // ---------- [states] ----------
  const stBad = [];
  const STATES = [['loading', 'skeleton', '.stv .ts-state--loading.ts-state--card', null], ['loading', 'tiles', '.stv .ts-state--loading .ts-state__tiles', ['.stv .ts-state__label', 'font-size', '--ts-size-body']],
    ['loading', 'spinner', '.stv .ts-state--loading .ts-state__spin', ['.stv .ts-state__spin', 'border-top-color', '--ts-accent']],
    ['offline', 'banner', '.stv .ts-message--banner', ['.stv .ts-message--banner', 'color', '--ts-ink']], ['done', 'toast', '.stv .ts-message--toast', ['.stv .ts-message--toast', 'color', '--ts-ink']],
    ['done', 'button', '.stv .st-morph .ts-btn--done', ['.stv .ts-btn--done', 'color', '--ts-ink']], ['done', 'mascot', '.stv .st-bubble .ts-bubble', ['.stv .ts-bubble__text', 'font-size', '--ts-size-body']],
    ['empty', 'mascot', '.stv .ts-state--empty .ts-btn[data-stclose]', ['.stv .ts-state--empty b', 'font-size', '--ts-size-heading']], ['lost', 'frame', '.stv .st-card .ts-panel--solid', ['.stv .st-frame i', 'border-top-color', '--ts-on-scrim']]];
  for (const [l, m] of LOOKS) {
    await prof(l, m);
    for (const [kind, look, sel, link] of STATES) {
      await tryState(kind, look, kind === 'done' && look === 'button' ? 1500 : 800);
      if (!(await has(sel))) { stBad.push(`${l}/${m} ${kind}:${look} not drawn by its part (${sel})`); continue }
      if (link) { const v = await cs(link[0], link[1]), t = await tok(link[1], link[2]); if (v !== t) stBad.push(`${l}/${m} ${kind}:${look} ${link[1]} ${v} (token ${link[2]} ${t})`) }
    }
  }
  await R('stateHide();""');
  const stLit = ['card/states.css', 'card/states.js'].map(f => [f, fs.readFileSync(path.join(SRC, f), 'utf8').replace(/\/\*[\s\S]*?\*\//g, '').replace(/<th style="width:\d+(px|%)">/g, '')])
    .map(([f, s]) => [f, (s.match(/#[0-9a-fA-F]{3,8}\b|rgba?\(|\b\d+(\.\d+)?px\b|\b\d*\.?\d+m?s\b(?![-\w])|cubic-bezier|["'>]✓ /g) || []).filter(x => !/^\d{3}0s$/.test(x))]).filter(x => x[1].length);
  ok('[states] in Premium and Playful x light and dark (real clicks: the scope bar, the Editor\'s looks and Try), the loading skeleton, tiles and spinner are the states loader, the banner and the toast the message, the done button the button\'s done state, the mascot\'s words the bubble, the empty state the states empty with a button, the lost words a panel; each on its token',
    stBad.length === 0, stBad.slice(0, 6));
  ok('[states] ...card/states.css and states.js write no colour, px size, duration, curve or ✓ of their own', stLit.length === 0, stLit);

  // ---------- [cues] ----------
  await prof('premium', 'light');
  const cue = async () => {
    await R('stateHide();cuePlace("navbar");""'); await W(1000);
    await R('window.__tip=hintNavbar(document.getElementById("navbar"));""'); await W(120);
    const tip = await J('(function(){var t=ph.querySelector(".hinttip"),n=document.getElementById("navbar");return JSON.stringify({msg:!!(t&&t.querySelector(".ts-message--toast")),words:t&&t.textContent,tipAnim:t&&getComputedStyle(t).animationName,tipDur:t&&getComputedStyle(t).animationDuration,ring:getComputedStyle(n).animationName,ringDur:getComputedStyle(n).animationDuration,ringShadow:getComputedStyle(n).boxShadow})})()');
    await W(3400);
    await R('cuePlace("term");""'); await W(1000);
    const glow = await J('(function(){var g=scr.querySelector(".gterm");var d=hintTerm(g);var c=getComputedStyle(g);return JSON.stringify({anim:c.animationName,dur:c.animationDuration,ease:c.animationTimingFunction,bg:c.backgroundColor,hold:d})})()');
    await W(2400);
    const strip = await J('(function(){goScreen("main",{stop:"full"});renderPhone(false);var s=scr.querySelector(".el-car,.hstrip");if(!s){goScreen("story");renderPhone(false);s=scr.querySelector(".el-car,.hstrip")}if(!s)return"null";var r=hintStrip(s),a=s.getAnimations()[0],t=a&&a.effect.getTiming();return JSON.stringify({ret:r,dur:t&&t.duration,ease:t&&t.easing})})()');
    const sweep = await J('(function(){var b=scr.querySelector("[data-compare]");if(!b){goScreen("main",{stop:"full"});renderPhone(false);b=scr.querySelector("[data-compare]")}return JSON.stringify({ret:b?hintSweep(b):null,skipBa:D.guidance.items.ba.reduce==="skip"&&motionOf("cue")!=="play"?0:1,skipStrip:D.guidance.items.strip.reduce==="skip"&&motionOf("cue")!=="play"?0:1})})()');
    return { tip, glow, strip, sweep };
  };
  const pulseS = (await tok('animation-duration', '--ts-duration-pulse')), slowS = await tok('animation-duration', '--ts-duration-slow'), easeIO = await tok('animation-timing-function', '--ts-ease-in-out');
  const wash = await R('(function(){var e=document.createElement("div");e.style.background="color-mix(in srgb,var(--ts-accent) calc(var(--ts-tint-ring) * 1%),transparent)";ph.appendChild(e);var v=getComputedStyle(e).backgroundColor;e.remove();return v})()');
  const c0 = await cue(), pulseMs = parseFloat(pulseS) * 1000;
  const cueOk = c0.tip.msg && c0.tip.words === 'Jump to any part' && c0.tip.tipAnim === 'hintin' && c0.tip.tipDur === slowS && c0.tip.ring === 'hintring' && c0.tip.ringDur === pulseS &&
    c0.glow.anim === 'hintglow' && c0.glow.dur === pulseS && c0.glow.ease === easeIO && !!c0.strip && c0.strip.dur === pulseMs && c0.strip.ease === easeIO && c0.sweep.ret === pulseMs + 200;
  ok(`[cues] the tip is the message (a toast), rising in on --ts-duration-slow (${slowS}); the bar's ring the halo ring growing out over --ts-duration-pulse (${pulseS}); the glow the ring tint on the pulse and the swing curve; the strip's slide and the Before / After sweep one pulse long on the swing curve`,
    cueOk, { tip: c0.tip, glow: c0.glow, strip: c0.strip, sweep: c0.sweep.ret });
  await bar(p, 'motion', 'reduced');
  // call 25 G16-G17: under Reduced the ring holds at the cue tint (no longer the halo ring's 30 %)
  const ringTok = await R('(function(){var e=document.createElement("div");e.style.boxShadow="0 0 0 var(--ts-chosen-border) color-mix(in srgb,var(--ts-accent) calc(var(--ts-tint-cue) * 1%),transparent)";ph.appendChild(e);var v=getComputedStyle(e).boxShadow;e.remove();return v})()');
  const c1 = await cue();
  const redOk = c1.tip.tipAnim === 'hintfade' && c1.tip.ring === 'none' && c1.tip.ringShadow === ringTok && c1.glow.anim === 'none' && c1.glow.bg === wash && c1.glow.hold >= 2000 && c1.sweep.skipBa === 0 && c1.sweep.skipStrip === 0;
  ok('[cues] ...under Reduce Motion (a real click): the tip only fades, the ring holds still at the cue tint while the tip shows (call 25 G17), the glow stands as the ring tint for its 2 s, the sweep and the slide do not play', redOk,
    { tip: c1.tip.tipAnim, ring: c1.tip.ring, shadow: c1.tip.ringShadow, ringTok, glow: [c1.glow.anim, c1.glow.bg, wash, c1.glow.hold], skip: [c1.sweep.skipBa, c1.sweep.skipStrip] });
  // the states' loops: none run under Reduced, nor under Calm (the theme's motion level, a real click on its App row)
  const loops = async () => { await tryState('loading', 'scan', 900); const n = await R('[].filter.call(ph.querySelector(".stv").getAnimations({subtree:true}),function(a){return a.playState==="running"}).length'); await R('stateHide();""'); return n };
  const nRed = await loops(); await bar(p, 'motion', 'phone'); const nOn = await loops();
  await R('ui.tab="app";ui.level=9;ui.op={"n:1.2":true,"ap:depth":true};renderEditor();""'); await tap('#ed [data-set="@D.app.theme.motion"][data-v="calm"]'); const nCalm = await loops();
  await R('ui.tab="app";ui.level=9;ui.op={"n:1.2":true,"ap:depth":true};renderEditor();""'); await tap('#ed [data-set="@D.app.theme.motion"][data-v="follow"]');
  ok('[cues] ...the AR scan\'s loops (the line, the points) run with motion and stop under Reduced and under Calm', nOn > 0 && nRed === 0 && nCalm === 0, { on: nOn, reduced: nRed, calm: nCalm });

  // ---------- [terms] ----------
  const texts = fs.readFileSync(path.join(SRC, 'editor/texts.css'), 'utf8'), termsCss = fs.existsSync(path.join(SRC, 'card/terms.css')) ? fs.readFileSync(path.join(SRC, 'card/terms.css'), 'utf8') : '';
  const rat = fs.readFileSync(path.join(__dirname, '..', 'tools', 'theme_ratchet.py'), 'utf8'), skip = (rat.match(/SKIP_DIRS\s*=\s*\(([^)]*)\)/) || [])[1] || '';
  const build = fs.readFileSync(path.join(__dirname, '..', 'build.py'), 'utf8');
  ok('[terms] the term popup\'s and page\'s rules live in card/terms.css (joined by the build), none in editor/texts.css or card/controls.css; the ratchet skips only editor/, so it reads them; terms.css holds no literal',
    /\.gpop\b/.test(termsCss) && /\.gterm\b/.test(termsCss) && !/\.gpop\b|\.gterm\b/.test(texts) && !/\.gpop\b/.test(fs.readFileSync(path.join(SRC, 'card/controls.css'), 'utf8')) && /'src\/card\/terms\.css'/.test(build) &&
    /'editor'/.test(skip) && !/'card'/.test(skip) && !/#[0-9a-fA-F]{3,8}\b|rgba?\(|\b\d+(\.\d+)?px\b|\b\d*\.?\d+m?s\b/.test(termsCss.replace(/\/\*[\s\S]*?\*\//g, '')), { skip });
  const termBad = [];
  for (const [l, m] of LOOKS) {
    await prof(l, m); await R('closeOverlays();cuePlace("term");""'); await W(1000);
    await p.locator('#ph .gterm').first().click(); await W(300);
    const pop = await J('(function(){var g=ph.querySelector(".gpop");if(!g)return"null";var c=getComputedStyle(g),t=g.querySelector(".ts-panel__title"),b=g.querySelector(".ts-btn--text");return JSON.stringify({panel:g.classList.contains("ts-panel--solid")&&g.classList.contains("ts-panel--anchor"),bg:c.backgroundColor,r:c.borderTopLeftRadius,title:t&&getComputedStyle(t).fontSize,more:!!b})})()');
    if (!pop) { termBad.push(l + '/' + m + ' no popup'); continue }
    const want = { bg: l === 'playful' ? 'rgba(0, 0, 0, 0)' : await tok('background-color', '--ts-panel'), r: l === 'playful' ? '0px' : await tok('border-top-left-radius', '--ts-radius-l'), title: await tok('font-size', '--ts-size-heading') };
    if (!pop.panel || !pop.more || pop.bg !== want.bg || pop.r !== want.r || pop.title !== want.title) termBad.push(`${l}/${m} ${JSON.stringify(pop)} want ${JSON.stringify(want)}`);
    await R('ph.querySelectorAll(".gpop").forEach(function(x){x.remove()});""');
  }
  ok('[terms] a real tap on an underlined word opens the Panel (solid, anchored to the word, F15) on the tokens in the four looks: its ground --ts-panel and radius l (Playful: its frame), the title the heading size, Read more a text button', termBad.length === 0, termBad.slice(0, 4));

  // ---------- [panels] ----------
  const panBad = [];
  await prof('premium', 'light');
  await R('closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(400);
  await tap('#ph .mn-tbtns [data-maintop="settings"]');  // round V1b: Settings from the wall's gear
  const vs = await J('(function(){var v=ph.querySelector(".vset");if(!v)return"null";var c=getComputedStyle(v);return JSON.stringify({sheet:v.classList.contains("ts-sheet"),seg:v.querySelectorAll(".ts-seg").length,sw:v.querySelectorAll(".ts-switch").length,bg:c.backgroundColor,r:c.borderTopLeftRadius,head:!!v.querySelector(".ts-sheet__head [data-vset-close]")})})()');
  if (!vs || !vs.sheet || vs.seg < 6 || vs.sw < 1 || !vs.head || vs.bg !== await tok('background-color', '--ts-sheet-open') || vs.r !== await tok('border-top-left-radius', '--ts-radius-xl')) panBad.push('settings ' + JSON.stringify(vs));
  await tap('#ph .vset [data-prof="mode|dark"]');
  const dark = await J('JSON.stringify({checked:(ph.querySelector(\'.vset [data-prof="mode|dark"]\')||{getAttribute:function(){}}).getAttribute("aria-checked"),bg:getComputedStyle(ph.querySelector(".vset")).backgroundColor})');
  if (dark.checked !== 'true' || dark.bg !== await tok('background-color', '--ts-sheet-open')) panBad.push('settings dark ' + JSON.stringify(dark));
  await tap('#ph .vset [data-vset-close]'); await prof('premium', 'light', 's');
  await R('goScreen("main",{stop:"full"});renderAll(false);var h=scr.querySelector(".lensbar");if(h)h.scrollIntoView({block:"center"});""'); await W(300);
  const lens = await J('(function(){var l=scr.querySelector(".lensbar");if(!l)return"null";var b=l.querySelector(".lbl");return JSON.stringify({row:!!l.querySelector(".ts-chiprow .ts-chip[data-lens]"),chips:l.querySelectorAll(".ts-chip").length,lbl:parseFloat(getComputedStyle(b).fontSize),min:Math.min.apply(null,[].map.call(l.querySelectorAll("*"),function(e){return[].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()})?parseFloat(getComputedStyle(e).fontSize):99}))})})()');
  const eyeS = parseFloat(await tok('font-size', '--ts-size-eyebrow'));
  if (!lens || !lens.row || lens.chips < 4 || lens.lbl !== eyeS || lens.min < 13) panBad.push('see it as ' + JSON.stringify(lens) + ' eyebrow ' + eyeS);
  await bar(p, 'text', 'm');
  await R('ui.tab="app";ui.level=9;ui.op={"n:1.3":true,"n:onb":true,"s8onb":true};renderEditor();""'); await tap('#ed [data-onbtry]'); await W(400);
  const who = await J('(function(){var o=ph.querySelector(".onb");if(!o)return"null";return JSON.stringify({opts:o.querySelectorAll(".ts-choice__opt[data-onb] .ts-choice__icon svg.ts-icon").length,skip:!!o.querySelector(".ts-btn--text[data-onb=skip]"),title:getComputedStyle(o.querySelector(".onb-t")).fontSize,bg:getComputedStyle(o).backgroundColor})})()');
  if (!who || who.opts !== 2 || !who.skip || who.title !== await tok('font-size', '--ts-size-title') || who.bg !== await tok('background-color', '--ts-sheet-open')) panBad.push("who's exploring " + JSON.stringify(who));
  await p.locator('#ph .onb [data-onb="fun"]').click(); await W(400);
  /* a tap on Fun changes no design (call 37 a: the audience changes only content): no ornament, the opener's eyebrow and the phone's
     classes as Expert's */
  const eyeOf = async () => { await R('goScreen("main",{stop:"full"});renderAll(false);""'); await W(300); return J('(function(){var e=scr.querySelector(".ts-opener__eyebrow");return JSON.stringify({aud:audienceNow(),orn:ph.dataset.orn||"",cls:ph.className,bg:e?getComputedStyle(e,"::before").backgroundImage+" | "+getComputedStyle(e,"::before").backgroundColor:null})})()') };
  const ornFun = await eyeOf(); await R('setProfile("audience","expert");""'); const ornExp = await eyeOf();
  if (ornFun.aud !== 'fun' || ornExp.aud !== 'expert' || ornFun.orn || ornFun.bg === null || ornFun.bg !== ornExp.bg || ornFun.cls !== ornExp.cls) panBad.push('fun look ' + JSON.stringify([ornFun, ornExp]));
  await R('setProfile("audience","expert");renderAll(true);goScreen("main",{stop:"closed"});renderPhone(false);""'); await W(400);
  await tap('#ph .mn-bar [data-navsec="explore"]'); await W(300);
  const xp = await J('(function(){var x=scr.querySelector(".xp");if(!x)return"null";return JSON.stringify({rows:x.querySelectorAll(".ts-list .ts-row[data-xpplace]").length,pois:D.wall.pois.length,close:!!x.querySelector(".ts-ibtn[data-xpwall]"),bg:getComputedStyle(x).backgroundColor,title:getComputedStyle(x.querySelector(".xp-h b")).fontSize})})()');
  if (!xp || xp.rows !== xp.pois || !xp.close || xp.bg !== await tok('background-color', '--ts-bg') || xp.title !== await tok('font-size', '--ts-size-display')) panBad.push('explore ' + JSON.stringify(xp));
  ok('[panels] Settings (a real tap on the card\'s disc: the sheet at Full, its segmented groups and the feedback switch, the sheet\'s ground and radius; a tap on Dark checks it), See it as at Text S (the chip row and chips, its label the eyebrow role, nothing under 13), Who\'s exploring (the Try row: two option cards with their icons, Skip a text button, the title role; a tap on Fun changes no design: no ornament, the eyebrow and the classes as Expert\'s), Explore (a tap on the wall\'s button: one row per point in the list, the close an icon button, the page ground, the display title)',
    panBad.length === 0, panBad.slice(0, 5));

  // ---------- [assets] ----------
  await R('closeOverlays();goScreen("main",{stop:"half"});ui.tab="card";ui.level=0;ui.op={};renderAll(false);""'); await W(300);
  let clicks = 0; const click = async sel => { await tap(sel); clicks++ };
  await click('.utabs [data-tab="app"]');
  await click('#ed [data-fo="n:1.2"] > summary');
  await click('#ed [data-fo="ap:fonts"] > summary'); const cF = clicks;
  const aa = await J('JSON.stringify([].map.call(ed.querySelectorAll("[data-aa]"),function(e){return[e.dataset.aa,getComputedStyle(e).fontFamily]}))');
  const want = { premium: await R('THEME_FONTS[appFaceOf("premium")].css.split(",")[0]'), playful: await R('THEME_FONTS[appFaceOf("playful")].css.split(",")[0]'), body: await R('THEME_FONTS[D.theme.type.bodyFont].css.split(",")[0]') };
  const aaBad = aa.filter(([k, f]) => { const [l, , r] = k.split('|'); const q = x => String(x).replace(/["']/g, '').trim(); return q(f.split(',')[0]) !== q(r === 'body' ? want.body : want[l]) });
  const faces = await R('ed.querySelectorAll(\'[data-fo="ap:fonts"] [data-face]\').length'), nodeF = await R('var f=ed.querySelector(\'[data-fo="ap:fonts"]\'),n=f&&f.parentElement.closest(\'[data-fo^="n:"]\');n?n.dataset.fo:""');
  const ref = await R('!!ed.querySelector(\'[data-fo="ap:fonts"] [data-gonode^="2.4"]\')');
  await R('ui.tab="card";ui.level=0;ui.op={};renderAll(false);""'); await W(200); clicks = 0;
  await click('.utabs [data-tab="app"]');
  await click('#ed [data-fo="n:1.2"] > summary');
  await click('#ed [data-fo="ap:icons"] > summary'); const cI = clicks;
  const icons = await J('JSON.stringify([].map.call(ed.querySelectorAll(".apicon[data-icon]"),function(e){var s=e.querySelector("svg.ts-icon");var t=document.createElement("span");t.innerHTML=UI_ICONS[e.dataset.icon]?uiIcon(e.dataset.icon):"";var w=t.firstChild;return[e.dataset.icon,!!s&&!!w&&s.outerHTML===w.outerHTML&&s.getBoundingClientRect().width>0,e.textContent]}))');
  const ROUND = ['list', 'frame', 'people', 'compass', 'expert', 'check', 'close', 'cloud', 'sliders'];
  const names = icons.map(x => x[0]), iconBad = icons.filter(x => !x[1] || x[2] !== x[0]).concat(ROUND.filter(n => names.indexOf(n) < 0).map(n => [n, 'missing']));
  const RF = ['card/states.js', 'card/hints.js', 'card/terms.js', 'phone/settings.js', 'audiences/audiences.js', 'audiences/lenses.js', 'screen/explore.js'];
  const inline = RF.filter(f => /<svg/.test(fs.readFileSync(path.join(SRC, f), 'utf8')));
  const todo = /Fonts and UI icons/.test(fs.readFileSync(path.join(SRC, 'editor/tree.js'), 'utf8'));
  ok(`[assets] App › 1.2 Fonts (${cF} clicks from a fresh tab): the ${faces} faces with their roles and Unity keys, the display face per look, the marker labels a reference to 2.4; each Aa sample in its look's font token (display: Premium ${want.premium}, Playful ${want.playful}; body ${want.body})`,
    aa.length === 8 && aaBad.length === 0 && faces >= 5 && cF <= 3 && nodeF === 'n:1.2' && ref, { aaBad, cF, faces, nodeF, ref });
  ok(`[assets] App › 1.2 UI icons (${cI} clicks): every icon of UI_ICONS (${icons.length}) drawn by uiIcon() with its name, this round's icons among them; no inline <svg> icon in this round's files; 1.2's TODO line gone`,
    icons.length >= 25 && iconBad.length === 0 && cI <= 3 && inline.length === 0 && !todo, { iconBad: iconBad.slice(0, 5), cI, inline, todo });

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
