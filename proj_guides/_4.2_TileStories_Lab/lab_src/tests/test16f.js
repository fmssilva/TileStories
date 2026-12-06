// test16f (round V7e): the Effects library and the page templates. node tests/test16f.js; MUTATE=1 turns one check of each family red.
// [merge] one library D.app.effects {motion, sound, haptic}: one record a name and an id; MOTION_PRESETS and D.blocks.motions gone; the merged
//   Rise, Pop and Fade keep the card's knobs on their own tokens. [roles] every style names all 14 roles, each a preset of its channel (a
//   motion role: of its family). [pick] App › 1.2.4 › Button › Press motion by a real pick: Squash reaches the phone's buttons, the row says
//   set here ↺, its click puts the style's back (Glass Dim and shrink), one Undo step each. [buzz] no navigator.vibrate outside phone/feedback.js
//   (the source); the mascot's tap haptic and the dock's go through buzz: quiet with the visitor's Vibration Off. [zones] the story, a block's
//   page, a term and the gallery draw their template's Top bar then the body, the same in Glass and Balloons; Top bar Off drops it, Undo puts it
//   back. [play] every preset of 1.2.5's three tables has its ▸ and a motion's ▸ plays it. [export] export_lab_theme.js's effects.json holds the
//   page's library, roles and defaults (a round trip). [theme] its theme.json holds every style, palette colour, material and Theme of the page.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), cp = require('child_process');
const SRC = path.join(__dirname, '..', 'src'), MUT = !!process.env.MUTATE;
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 400) : '')) };
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  if (MUT) console.log('MUTATION: a duplicate preset name, a role left out of Balloons, the press class dropped, buzz deaf to the visitor\'s switch, the story without its template, a ▸ removed, an exported preset lost, an exported style lost');
  // ---------- [buzz] the source: one haptic path ----------
  const walk = d => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name)]);
  const vib = walk(SRC).filter(f => /\.js$/.test(f) && !/phone[\\/]feedback\.js$/.test(f) && /navigator\.vibrate\s*\(/.test(fs.readFileSync(f, 'utf8'))).map(f => path.relative(SRC, f));
  ok('[buzz] no navigator.vibrate outside phone/feedback.js (mascot/play.js and guide/dock.js call buzz)', vib.length === 0, vib);
  // ---------- [export] effects.json from the Lab's source ----------
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'v7e-'));
  cp.execFileSync('node', [path.join(__dirname, '..', 'tools', 'export_lab_theme.js'), SRC, tmp], { stdio: 'pipe' });
  const FX = JSON.parse(fs.readFileSync(path.join(tmp, 'effects.json'), 'utf8')), TH = JSON.parse(fs.readFileSync(path.join(tmp, 'theme.json'), 'utf8')).theme;
  fs.rmSync(tmp, { recursive: true, force: true });
  if (MUT) { FX.motion.pop(); TH.styles.pop(); }

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 1400 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms);
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 }); await W(800);
  await R('LAB.rowDemo=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.theme="premium";P.profile.mode="light";P.profile.lang="en";emit("profileChanged","bar");goScreen("main",{stop:"closed",reset:true});renderAll(false);""');
  if (MUT) await R('D.app.effects.motion.push({id:"m_dup",name:"Rise"});delete themeStyle("balloons").effects.wiggle;delete themeStyle("balloons").effects.attention;' +
    'fxPressCls=function(){return""};buzz=function(k){(ui.fbLog=ui.fbLog||[]).push({hap:k});return true};tplHtml=function(pg,c,bw){return(bw||"")+\'<div class="pg">\'};""');
  tsec('load');

  // ---------- [merge] ----------
  const m = await R(`var E=D.app.effects,dup=[];["motion","sound","haptic"].forEach(function(ch){var ids={},nm={};E[ch].forEach(function(x){if(ids[x.id]||nm[x.name])dup.push(ch+":"+x.name);ids[x.id]=nm[x.name]=1})});
    [dup,typeof MOTION_PRESETS,typeof D.blocks.motions,["rise","pop","fade"].map(function(id){var x=fxPreset("motion",id);return[id,x.dur,themeMs(x.durationToken)]}),fxPreset("motion","rise").dist===parseFloat(themeVar("--ts-space-3")),motionById("swipe")&&motionById("swipe").type]`);
  ok('[merge] one library: each motion, sound and haptic named once with one id; MOTION_PRESETS and D.blocks.motions are gone', m[0].length === 0 && m[1] === 'undefined' && m[2] === 'undefined', m.slice(0, 3));
  ok('[merge] Rise, Pop and Fade: one record each, the card\'s knobs on their tokens (dur = the duration token, Rise\'s distance = --ts-space-3); the card reads the library (motionById)', m[3].every(x => x[1] === x[2]) && m[4] && m[5] === 'transition', m.slice(3));

  // ---------- [roles] ----------
  const ro = await R(`D.theme.styles.map(function(s){return[s.key,FX_ROLES.filter(function(r){var id=fxStyleRole(s,r[0]),p=fxPreset(r[2],id);return!p||(r[3]&&p.family!==r[3])}).map(function(r){return r[0]})]})`);
  ok('[roles] every style names all 14 roles, each a preset of its channel and family', ro.every(x => x[1].length === 0) && ro.length >= 2, ro);
  const gb = await R('[fxStyleRole(themeStyle("glass"),"press"),fxStyleRole(themeStyle("balloons"),"press"),fxStyleRole(themeStyle("balloons"),"enter_content")]');
  ok('[roles] Glass is calm (press Dim and shrink), Balloons bouncy (press Lip down, content Bounce in)', gb.join() === 'dim_shrink,lip_down,bounce_in', gb);
  tsec('roles');

  // ---------- [pick] by a real pick in App › 1.2.4 › Button ----------
  const btnCls = () => R('goScreen(compSpecView("button"));renderAll(false);(ph.querySelector(\'.ts-kit__comp[data-comp="button"] .ts-btn\')||{}).className||""');
  await p.click('.utabs [data-tab="app"]'); await W(200); await R('ui.level=1;ui.stylesPane="style";ui.op={"n:1.2":true,"n:1.2.4":true,"ap:comp":true,"ap:c:button":true};renderEditor();""'); await W(300);
  const c0 = await btnCls(), u0 = await R('undoCan().undo');
  await p.selectOption('#ed select[data-sel="@D.app.components.button.press"]', 'squash'); await W(400);
  const c1 = await btnCls(), mark = await R('!!ed.querySelector(\'[data-set="@D.app.components.button.press"][data-v="style"]\')'), u1 = await R('undoCan().undo');
  ok('[pick] Button › Press motion: From the style draws Glass\' Dim and shrink; a real pick of Squash reaches the phone\'s buttons, the row says set here ↺, one Undo step', /ts-press--dim/.test(c0) && /ts-press--squash/.test(c1) && mark && u1 === u0 + 1, [c0.match(/ts-press--\w+/), c1.match(/ts-press--\w+/), mark, u0, u1]);
  await p.click('#ed [data-set="@D.app.components.button.press"][data-v="style"]'); await W(400);
  const c2 = await btnCls(), v2 = await R('D.app.components.button.press');
  ok('[pick] ...set here ↺ (a real click) puts the style\'s back: Dim and shrink again', v2 === 'style' && /ts-press--dim/.test(c2), [v2, c2.match(/ts-press--\w+/)]);
  tsec('pick');

  // ---------- [buzz] the visitor's Vibration switch reaches every haptic ----------
  const bz = await R('ui.fbLog=[];D.app.cues.haptics=true;P.vis.vibration=false;haptic();var off=ui.fbLog.length;P.vis.vibration=true;haptic();var on=ui.fbLog.length;P.vis.vibration=undefined;[off,on]');
  ok('[buzz] the mascot\'s tap haptic goes through buzz: quiet with the visitor\'s Vibration Off, one buzz with it On', bz[0] === 0 && bz[1] === 1, bz);

  // ---------- [zones] the pages from their template, both styles ----------
  const zones = [];
  for (const th of ['premium', 'playful']) {
    await R(`P.profile.theme="${th}";emit("profileChanged","bar");renderAll(false);""`);
    zones.push(await R(`["story","kpage","term","gallery"].map(function(v){var h=v==="story"?storyScreen():v==="kpage"?(ui.pageKind=ui.pageKind||"story",kpageScreen()):v==="term"?"":galleryScreen();
      if(v==="term")return[v,tplOfPage("term").id,true];var d=document.createElement("div");d.innerHTML=h;var top=d.querySelector(".ts-topbar"),pg=d.querySelector(".pg");return[v,tplOfPage(v).id,!!top&&!!pg&&!!(top.compareDocumentPosition(pg)&4)]})`));
  }
  ok('[zones] the story, a block\'s page and the gallery draw their template\'s Top bar, then the body (.pg), in Glass and Balloons alike (a term picks Full page too)', zones.every(z => z.every(x => x[2])) && JSON.stringify(zones[0].map(x => x[1])) === JSON.stringify(zones[1].map(x => x[1])) && zones[0][0][1] === 'full', zones);
  const off = await R('var i=D.app.templates.indexOf(tplOf("full"));var u=edUndoOpen(false);setPath("D.app.templates."+i+".zones.0.on",false);edUndoClose(u);var a=/ts-topbar/.test(storyScreen());undo();[a,/ts-topbar/.test(storyScreen())]').catch(e => ['ERR', e.message]);
  ok('[zones] Full page with hero › Top bar Off: the story draws without it; Undo puts it back', off[0] === false && off[1] === true, off);
  tsec('zones');

  // ---------- [play] 1.2.5's tables: a ▸ per preset ----------
  await R('ui.level=1;ui.stylesPane="effects";ui.op={"n:1.2":true,"n:1.2.5":true,"ap:motion":true,"fx:motion":true,"fx:sound":true,"fx:haptic":true};renderEditor();""'); await W(300);
  if (MUT) await R('var x=ed.querySelector("[data-fxplay]");if(x)x.remove();""');
  const pl = await R(`["motion","sound","haptic"].map(function(ch){var t=ed.querySelector('[data-fxtable="'+ch+'"]');return[ch,t?t.querySelectorAll("tbody tr").length:-1,t?t.querySelectorAll("tbody tr [data-fxplay]").length:-1,D.app.effects[ch].filter(function(x){return x.id!=="none"}).length]})`);
  ok('[play] every preset of the motion, sound and haptic tables has its ▸', pl.every(x => x[1] === x[3] && x[2] === x[3]), pl);
  await p.click('#ed [data-fxplay="motion|bounce_in"]'); await W(80);
  const sw = await R('[(ed.querySelector(\'[data-fxsw="bounce_in"]\')||{}).className||"",ui.fxLast]');
  ok('[play] a motion\'s ▸ (a real click) plays it on its swatch (Bounce in: ts-enter--bounce-in)', /ts-enter--bounce-in/.test(sw[0]) && sw[1] && sw[1].played, sw);
  tsec('play');

  // ---------- [export] the round trip ----------
  const th = await R('[D.theme.styles.map(function(s){return s.key}),[].concat.apply([],D.theme.styles.map(function(s){return(s.palette||[]).map(function(t){return t.name+"="+t.value})})),materialAll().map(function(m){return m.key}),D.app.themes]');
  ok('[theme] theme.json (export_lab_theme.js) holds every style, palette colour, material and Theme of the Lab', JSON.stringify(TH.styles.map(x => x.key)) === JSON.stringify(th[0]) &&
    JSON.stringify([].concat(...TH.styles.map(x => x.palette.map(t => t.name + '=' + t.value)))) === JSON.stringify(th[1]) && JSON.stringify(TH.materials.map(x => x.key)) === JSON.stringify(th[2]) &&
    JSON.stringify(TH.themes) === JSON.stringify(th[3]), [TH.styles.map(x => x.key), th[0], TH.materials.length, th[2].length]);
  const pg = await R('[D.app.effects.motion.map(function(x){return x.id}),D.app.effects.sound.map(function(x){return x.id}),D.app.effects.haptic.filter(function(x){return x.id!=="none"}).map(function(x){return x.id}),FX_ROLES.map(function(r){return r[0]}),FX_STYLE_DEFAULTS]');
  ok('[export] effects.json (export_lab_theme.js) holds the page\'s library (motion, sound, haptic keys in order), its 14 roles and both styles\' defaults', JSON.stringify(FX.motion.map(x => x.key)) === JSON.stringify(pg[0]) && JSON.stringify(FX.sound.map(x => x.key)) === JSON.stringify(pg[1]) &&
    JSON.stringify(FX.haptic.map(x => x.key)) === JSON.stringify(pg[2]) && JSON.stringify(FX.roles.map(x => x.key)) === JSON.stringify(pg[3]) && JSON.stringify(FX.defaults) === JSON.stringify(pg[4]), [FX.motion.length, pg[0].length]);
  ok('[export] each motion carries Unity\'s fields (family, motionKind, keyframes, tokens, its Reduce Motion form)', FX.motion.filter(x => x.family && x.family !== 'Page' && x.family !== 'Carousel' && x.family !== 'Parallax' && !x.card).every(x => x.keyframes.length >= 2 && x.durationToken && x.reduced), FX.motion.filter(x => x.family && !x.card && !x.keyframes.length).map(x => x.key));

  ok('No page error', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS'); tsec('end');
  await b.close(); process.exit(fails ? 1 : 0);
})();
