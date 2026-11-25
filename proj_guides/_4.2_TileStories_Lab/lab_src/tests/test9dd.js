// test9dd (Playwright + the installed Edge): node test9dd.js -> PASS/FAIL per check. test9da's last two sections, split from it by
// its own sections when the live 3D Azu in the tips (P8.0) took it past 300 s (every check kept as it was): the contrast of the guide's
// controls, light and dark (the ✦ on its disc, its label, the button against the page, the menu's words, the Mini's icons, the hide
// chevron, the ring, Stop's toast: words 4.5:1, controls 3:1), and the seven guide scenes in Ask Azu's console, pressed as the developer
// does. No mutation of its own (test9da's MUTATE breaks the toast's Resume, which these sections do not check). The rest: test9da.
const { chromium, labUrl, tourLanded } = require('./pw');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
const OUT = path.join(__dirname, '..', '..', 'voicebench', 'out', 'azure-sonia-raquel');
const MP3 = fs.readFileSync(path.join(OUT, fs.readdirSync(OUT).filter(f => f.endsWith('.mp3')).sort()[0]));
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const el = { n: 0 };
  await p.route('**/api.elevenlabs.io/**', r => { const body = JSON.parse(r.request().postData() || '{}'), t = body.text || '', st = [], en = []; el.n++; for (let i = 0; i < t.length; i++) { st.push(i * .06); en.push(i * .06 + .05); }
    r.fulfill({ status: 200, contentType: 'application/json', headers: { 'access-control-allow-origin': '*' }, body: JSON.stringify({ audio_base64: MP3.toString('base64'), alignment: { characters: t.split(''), character_start_times_seconds: st, character_end_times_seconds: en } }) }); });
  const TL = Date.now(); await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 90000 }); await p.waitForTimeout(800);
  console.log('TIME the page loaded ' + Math.round((Date.now() - TL) / 1000) + ' s');
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  // a finger on the phone: a real click at the middle of an element, a real drag on it
  const box = async sel => p.locator('#ph ' + sel).first().boundingBox();
  const tap = async sel => { const r = await box(sel); if (!r) return false; await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); return true; };
  /* a drag waits for its element's box (a redraw can hold it for a frame or two: P7.0's core run once found the grabber there but not
     yet laid out), up to 3 s; with no box then, one named check fails and the file goes on */
  const drag = async (sel, dy) => { let r = null; const t0 = Date.now();
    while (!(r = await p.locator('#ph ' + sel).first().boundingBox({ timeout: 500 }).catch(() => null)) && Date.now() - t0 < 3000) await W(60);
    if (!r) { ok(`the drag on ${sel}: its element is on the phone to drag (its box waited for 3 s)`, false, { sel, dy }); return false; }
    await p.mouse.move(r.x + r.width / 2, r.y + r.height / 2); await p.mouse.down(); await p.mouse.move(r.x + r.width / 2, r.y + r.height / 2 + dy, { steps: 6 }); await p.mouse.up(); return true; };
  const size = async sel => { const r = await box(sel); return r ? [Math.round(r.width), Math.round(r.height)] : [0, 0]; };
  if (process.env.MUTATE) { await R('resumeTourAt=function(pt){pt=pt||G.resumeAt;if(!pt)return;G.resumeAt=null;hideStopUi();if(G.on)stopTour();startTour()}'); console.log('MUTATION: the toast\'s Resume starts the tour again from the start (no step, no sentence)'); }
  // the device voice, muted: its words go on by time (one every ~350 ms), the same on every run
  const base = 'D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="en";P.guide.mute=true;P.introSeen=true;P.profile.motion="phone";P.profile.mode="phone";D.guide.voice.set="device";D.guide.panel="dock";D.guide.dockStart="mini";D.guide.miniCtl="pausestop";D.guide.swipeCompact=true;D.guide.stopUndo="toast";D.guide.gbtn="both";D.guide.gbIcon="star";D.guide.gbSide="left";D.guide.gbFold=true;D.guide.azuTap="play";D.guide.life="lively";D.poi.solemn=false;D.guide.captions=true;G.resumeAt=null;hideStopUi();LAB.wall="ribeira";setOverlay("ask",false);setOverlay("settings",false);';
  const tourAt = async (id, h) => { await R(base + `if(G.on)stopTour();ui.view="main";ui.stop="full";renderAll(false);startTour();var j=D.tour.guideSteps.findIndex(function(s){return s.id==="${id}"});if(j>0){stopSpeech();G.i=j;runStep()}ui.dockH="${h || 'mini'}";renderGuide()`); await W(500); };
  const past = async () => { await R(base + 'if(G.on)stopTour();setOverlay("menu",false);ui.view="main";ui.stop="full";renderAll(false);scr.scrollTop=900;fabLayer()'); await W(400); };

  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  // ---------- contrast: words 4.5:1, controls 3:1, light and dark ----------
  const CR = 'var px=function(c){var m=c.match(/[\\d.]+/g).map(Number),k=c.indexOf("color(")===0?255:1;return{r:m[0]*k,g:m[1]*k,b:m[2]*k,a:m.length>3?m[3]:1}},lum=function(c){return[c.r,c.g,c.b].map(function(v){v/=255;return v<=.03928?v/12.92:Math.pow((v+.055)/1.055,2.4)}).reduce(function(a,v,i){return a+v*[.2126,.7152,.0722][i]},0)},over=function(f,b){return{r:f.r*f.a+b.r*(1-f.a),g:f.g*f.a+b.g*(1-f.a),b:f.b*f.a+b.b*(1-f.a),a:1}},cr=function(a,b){var x=lum(a),y=lum(b);return Math.round((Math.max(x,y)+.05)/(Math.min(x,y)+.05)*100)/100},cs=function(s){return getComputedStyle(ph.querySelector(s))},bgOf=function(s){var e=ph.querySelector(s);while(e){var c=px(getComputedStyle(e).backgroundColor);if(c.a>.5)return c;e=e.parentElement}return{r:255,g:255,b:255,a:1}};';
  for (const dark of [false, true]) {
    await past(); await R(`G.resumeAt={id:"g3",k:3,title:"Story"};P.profile.mode="${(dark) ? 'dark' : 'phone'}";renderAll(true);scr.scrollTop=900;fabLayer();setOverlay("menu",true);fabLayer()`); await W(300);
    for (let i = 0; i < 8 && !(await R('!!ph.querySelector(".gbtn .gb-ic svg")&&!!ph.querySelector(".gbmenu small")')); i++) { await R('ui.view="main";ui.stop="full";G.on&&stopTour();scr.scrollTop=900;setOverlay("menu",true);fabLayer()'); await W(300); }
    const a = await R(CR + 'var disc=px(cs(".gbtn").backgroundColor),card=bgOf("#scr .item")||px(getComputedStyle(scr).backgroundColor),rim=px(cs(".gbtn").borderTopColor),pg=bgOf("#scr");[cr(px(cs(".gb-ic svg").fill),disc),cr(px(cs(".gbtn").color),disc),Math.max(cr(disc,pg),cr(rim,pg)),cr(px(cs(".gbmenu button").color),px(cs(".gbmenu").backgroundColor)),cr(px(getComputedStyle(ph.querySelector(".gbmenu small")||ph.querySelector(".gbmenu button")).color),px(cs(".gbmenu").backgroundColor))]');
    await tourAt('g5', 'mini'); await R(`P.profile.mode="${(dark) ? 'dark' : 'phone'}";renderAll(true)`); await W(300);
    const dk = { r: 22, g: 24, b: 28, a: 1 };
    // round 21 (21.6): the Mini is no longer always dark (The panels' look follows the theme): its icons are measured on its own glass over
    // the worst backdrop (black and white), the hide chevron on its own tab
    const t = await R(CR + 'var sf=px(cs(".gdock").backgroundColor),bk=[{r:0,g:0,b:0,a:1},{r:255,g:255,b:255,a:1}].map(function(b){return over(sf,b)}),mc=function(b){return cr(px(cs(".gd-mc").color),over(px(cs(".gd-mc").backgroundColor),b))},tab=px(getComputedStyle(ph.querySelector(".gd-hide"),"::before").backgroundColor);[Math.min.apply(null,bk.map(mc)),cr(over(px(cs(".gd-hide").color),tab),tab)]');
    t.push(await R(CR + 'ui.dockH="compact";renderGuide();var r=cr(px(cs(".gb-ring .pg").stroke),px(cs(".gbtn.tour").backgroundColor));ui.dockH="mini";renderGuide();r')); // round 11: the ✦ and its ring show at Compact
    await R('ph.querySelector(\'.gd-mini [data-g="stop"]\').click()'); await W(200);
    const tt = await R(CR + 'var t=ph.querySelector(".gtoast");[cr(px(cs(".gtoast").color),px(cs(".gtoast").backgroundColor)),cr(px(cs(".gtoast button").color),px(cs(".gtoast button").backgroundColor))]');
    await R('hideStopUi()');
    const all = { '✦ on its disc': a[0], 'label': a[1], 'button vs the page': a[2], 'menu words': a[3], 'menu small words': a[4], 'Mini icons': t[0], 'hide chevron': t[1], 'ring vs disc': t[2], 'toast words': tt[0], 'toast button': tt[1] };
    const words = ['label', 'menu words', 'menu small words', 'toast words', 'toast button'];
    ok(`Contrast, ${dark ? 'dark' : 'light'}: the words at 4.5:1 or more, the controls (✦, icons, ring, the button's edge) at 3:1 or more`, Object.keys(all).every(k => all[k] >= (words.indexOf(k) >= 0 ? 4.5 : 3)), all);
  }
  await R('P.profile.mode="phone";setOverlay("menu",false);renderAll(false)');

  tsec('contrast');
  // ---------- the scenes in Ask Azu's console, pressed as the developer does ----------
  await R(base + 'ui.level=1;ui.tab="guide";ui.op={gt3:true,s7agent:true};renderEditor();var f=ed.querySelector(\'[data-fo="s7agent"]\');if(f)f.open=true');
  const scenes = await R('AGSCENES.map(function(s,i){return[i,s.id,s.label]}).filter(function(x){return/^g_/.test(x[1])})');
  ok('The console lists the guide\'s scenes (Tour at Mini, Compact, Stop and its toast, Previous, the ✦ menu, Azu\'s tap, the hint)', scenes.length === 7 && await R('var o=[].map.call(ed.querySelectorAll(".agscsel option"),function(o){return o.textContent}).join("|");/Guide · the tour at Mini/.test(o)&&/hidden \\(Compact\\)/.test(o)&&/Stop, its toast/.test(o)'), scenes.map(s => s[2]));
  for (const [i, id, label] of scenes) {
    await R(`var s=ed.querySelector(".agscsel");s.value="${i}";s.dispatchEvent(new Event("change",{bubbles:true}))`); await W(150);
    const does = await R('ed.querySelector(".agscenes").textContent');
    await p.locator('[data-agscrun]').click();
    await until(`!!AG.sceneRes["${id}"]`, 30000); const r = await R(`AG.sceneRes["${id}"]`);
    ok(`Scene "${label}": Set up and ask runs it, ✓`, /Does: nothing:/.test(does) && r && r.ok === true, r && [r.note, r.answer]);
    await R('if(G.on)stopTour();hideStopUi();setOverlay("settings",false);setOverlay("ask",false)');
  }
  tsec('scenes');
  // ---------- the mascot's gestures in their real cases (P8.4: every P8 gesture pressable in the prototype), pressed the same way ----------
  // (the Request's two scenes, az_req_fun and az_req_expert, run in test12n: their ladders take 20-30 s each)
  const az = await R('AGSCENES.map(function(s,i){return[i,s.id,s.label]}).filter(function(x){return/^az_/.test(x[1])&&!/^az_req_/.test(x[1])})');
  ok('The console lists the mascot\'s scenes (the edge lean with its hop, the sit, celebrate, shrug)', az.map(s => s[1]).join() === 'az_edge,az_sit,az_celebrate,az_shrug', az.map(s => s[1]));
  for (const [i, id, label] of az) {
    await R(`var s=ed.querySelector(".agscsel");s.value="${i}";s.dispatchEvent(new Event("change",{bubbles:true}))`); await W(150);
    const does = await R('ed.querySelector(".agscenes").textContent');
    await p.locator('[data-agscrun]').click();
    await until(`!!AG.sceneRes["${id}"]`, 30000); const r = await R(`AG.sceneRes["${id}"]`);
    ok(`Scene "${label}": Set up and ask runs it, ✓`, /Does: nothing:/.test(does) && r && r.ok === true, r && [r.note, r.answer]);
    await R('if(G.on)stopTour();hideStopUi();setOverlay("settings",false);setOverlay("ask",false)');
  }
  tsec('mascot scenes');
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
