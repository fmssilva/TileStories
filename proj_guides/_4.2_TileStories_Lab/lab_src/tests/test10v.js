// test10v (Playwright + the installed Edge): node tests/test10v.js -> PASS/FAIL per check. Merge round P3.2: the component registry
// (src/components/, COMPONENT_MAP §5 P3.2) by real clicks.
// [registry] the 20 components, each with its Unity home, its options' defaults in D.app.components and its section on the kit page;
// [editor] App › Design system › Components: every component's foldout opened by a click, every value of every option clicked: it writes
//   its path (one Undo step), the row's demo opens the kit page at the part, the part carries the option's class and draws differently;
//   each row's label is pressable (its ▸ demo); Undo puts it back;
// [kit] the parts work by real clicks and drags: a filter chip, the speed chip's value, the segmented, a switch, the slider's drag, the
//   done button (F2), the selected icon button, the sheet's grabber through its stops, the dialog, the toast, the quiz's pick, result and
//   reset (F25), the countdown;
// [sizes] measured on the phone: the buttons 40 / 48 / 56, the icon buttons 36 / 44 / 52 in a 48 target (D1-D3), the switch 52 x 32 and
//   its knob 24 (D4-D6), the slider's knob 28 (D7), the chip 32 in a 48 target, the bubble's tail 12 (D8), the rows 56 / 72, the grabber
//   36 x 5 (E4), the dot 8, the bar 6; the layers (D9): the dialog over the sheet;
// [theme] the options that vary by theme take the look's pick (Playful: Fill chips and segments, pastel answers, Solid icon buttons, sentence-case
//   eyebrows; the Editor row says so), Premium the author's; Playful draws its 9-slice frames from assets/playful/ (each file served).
// [faces] the chip's 500 draws with Unity's Medium face (embedded and loaded; its words measured between the 400's and the 600's).
// MUTATE=1: the option classes are dropped, the switch is 51 px wide, Playful's frames are not laid, Atkinson's 500 face is taken out:
//   [editor], [sizes], [theme] and [faces] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  if (process.env.MUTATE) {
    await R('compOptCls=function(){return""};D.theme.shared.lengths.filter(function(t){return t.name==="--ts-switch-width"})[0].value="51px";applyTokens();' +
      'var st=document.createElement("style");st.textContent=".ts-style-balloons{--kb-chip-up:none;--kb-chip-on-up:none;--kb-btn-up:none;--kb-btn2-up:none}";document.head.appendChild(st);' +
      '[].forEach.call(document.styleSheets,function(s){try{for(var i=s.cssRules.length-1;i>=0;i--){var r=s.cssRules[i];if(r instanceof CSSFontFaceRule&&/Atkinson/.test(r.style.fontFamily)&&r.style.fontWeight==="500")s.deleteRule(i)}}catch(e){}});""');
    console.log('MUTATION: the option classes dropped, the switch 51 px wide, Playful\'s frames not laid, Atkinson\'s 500 face taken out');
  }
  const base = 'ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();closeOverlays();D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.rowDemo=true;' +
    'P.profile.lang="en";P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";P.profile.theme="premium";P.profile.mode="light";' +
    'ui.kit.toast=true;ui.kit.dialog=true;ui.kit.sheet="";ui.kit.choice=1;ui.kit.result=false;ui.kit.all=true;goScreen("kit",{reset:true});ui.tab="app";ui.level=1;ui.op={"n:1.2":true,"n:1.2.4":true,"n:1.2.7":true,"ap:comp":true,"ap:panels":true};renderAll(false);""';
  await R(base); await W(500);

  // ---------- [registry] ----------
  const reg = JSON.parse(await R('JSON.stringify(COMP_ORDER.map(function(id){var sp=COMPONENTS[id];return{id:id,unity:!!sp.unity,opts:(sp.options||[]).length,defs:(sp.options||[]).every(function(o){var d=o.def!==null&&typeof o.def==="object"?o.def[profileNow().style]:o.def;return pv("D.app.components."+id+"."+o.key)===d&&o.values.indexOf(d)>=0}),props:(sp.props||[]).length,home:!!sp.home,sec:!!scr.querySelector(\'.ts-kit__comp[data-comp="\'+id+\'"]\')}}))'));
  const IDS = ['button', 'iconButton', 'chip', 'chipRow', 'segmented', 'switch', 'slider', 'field', 'list', 'tile', 'stamp', 'panel', 'card', 'sheet', 'topBar', 'dialog', 'message', 'badge', 'recon', 'progress', 'bubble', 'choice', 'type', 'states', 'media', 'navBar', 'pointer', 'locatePin', 'openRow', 'sectionOpener', 'blockFrame', 'pageFoot', 'nextUp'];
  // P3.3a's card parts have no app option: their variants are the card's declared properties, edited at their home (4.2 / 4.6)
  ok(`[registry] the ${IDS.length} components (P3.2's list, P3.3a's card parts, P5.3's Reconstruction label and P6.4's Stamp), each with its Unity home, at least one option with its default (a card part: its home in Detail Card), its declared properties and its section on the kit page`,
    JSON.stringify(reg.map(x => x.id)) === JSON.stringify(IDS) && reg.every(x => x.unity && (x.opts >= 1 || x.home) && x.defs && x.props >= 1 && x.sec), reg.filter(x => !(x.unity && (x.opts || x.home) && x.defs && x.props && x.sec)));

  // ---------- [editor] every option's every value, by real clicks ----------
  // a part's drawing: every element's look and the pseudo parts (the words of its options line left out)
  const sig = id => R(`(function(){var s=scr.querySelector('.ts-kit__comp[data-comp="${id}"]');if(!s)return"none";var out=[];[].forEach.call(s.querySelectorAll("*"),function(e){if(e.closest(".ts-kit__name"))return;var c=getComputedStyle(e),a=getComputedStyle(e,"::after"),bf=getComputedStyle(e,"::before");
    out.push([e.tagName,c.backgroundColor,c.color,c.borderTopLeftRadius,c.fontWeight,c.fontSize,c.animationName,c.textTransform,c.letterSpacing,c.boxShadow,c.display,c.opacity,c.borderImageSource,c.flexDirection,c.backdropFilter,c.top,c.borderTopWidth,c.borderTopColor,a.content,a.backgroundImage,bf.backgroundImage,e.childElementCount].join("|"))});return out.join("~")})()`);
  const opts = JSON.parse(await R('JSON.stringify(COMP_ORDER.map(function(id){return{id:id,cls:COMPONENTS[id].cls,o:COMPONENTS[id].options.map(function(o){return{key:o.key,src:!!o.source,values:o.values,def:o.def!==null&&typeof o.def==="object"?o.def[profileNow().style]:o.def}})}}))'));
  const bad = []; let clicks = 0;
  for (const c of opts) {
    /* the component's own foldout sits inside its group's (V7e): the groups opened first, then a real click on its line */
    await R(`for(var q=ed.querySelector('[data-fo="ap:c:${c.id}"]').parentElement.closest("details");q;q=q.parentElement.closest("details"))q.open=true;""`); await W(100);
    await p.click(`#ed [data-fo="ap:c:${c.id}"] > summary`); await W(150);
    for (const o of c.o) {
      // round L3f: the lip draws only on a look that has one (Premium has none): its values are clicked with the bar on Playful
      const lip = o.key === 'lip'; if (lip) { await bar(p, 'theme', 'playful'); await W(300); await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300); o.def = 'under'; }
      const path = `@D.app.components.${c.id}.${o.key}`;
      const rd = await R(`(function(){var x=ed.querySelector('[data-set="${path}"],[data-sel="${path}"]'),r=x&&x.closest(".row");return!!(r&&r.querySelector("label.rd"))})()`);
      if (!rd) bad.push(c.id + '.' + o.key + ': no ▸ demo on its label');
      for (const v of o.values.filter(x => x !== o.def).concat([o.def])) {
        await R(`ui.kit.all=true;goScreen("kit");renderPhone(false);""`); const before = await sig(c.id), steps = await R('undoPast.length');
        /* a pick (V7b: op.source) is a dropdown of the level below: picked by a real select */
        if (o.src) { await p.locator(`#ed select[data-sel="${path}"]`).first().scrollIntoViewIfNeeded(); await p.selectOption(`#ed select[data-sel="${path}"]`, v); }
        else { await p.locator(`#ed [data-set="${path}"][data-v="${v}"]`).first().scrollIntoViewIfNeeded(); await p.click(`#ed [data-set="${path}"][data-v="${v}"]`); }
        await W(260); clicks++;
        const st = JSON.parse(await R(`JSON.stringify({v:pv("D.app.components.${c.id}.${o.key}"),steps:undoPast.length,view:ui.view,cls:!!scr.querySelector('.ts-kit__comp[data-comp="${c.id}"] .${c.cls}--${o.key}-${v}'),ring:document.body.dataset.rowdemo||""})`));
        const after = await sig(c.id);
        if (st.v !== v || st.steps !== steps + 1 || !/^kit/.test(st.view) || !st.cls || (after === before && !/^(press|enter|exit|attention|highlight)/.test(o.key)) || st.ring.indexOf(`data-comp="${c.id}"`) < 0 && st.ring.indexOf('|found|') < 0)
          bad.push({ at: c.id + '.' + o.key + '=' + v, st, same: after === before });
      }
      if (lip) { await bar(p, 'theme', 'premium'); await W(300); await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300); }
    }
  }
  ok(`[editor] every value of every component option (${clicks} clicks): its path, one Undo step, the kit page at the part, the option's class, a different drawing (an effect pick, a press, an entrance or the brush highlight, shows only in motion, V7e: its class and demo only), a ▸ demo`, bad.length === 0 && clicks >= 40, bad.slice(0, 6));
  const u0 = await R('D.app.components.button.shape'); await p.click('#ed [data-set="@D.app.components.button.shape"][data-v="rounded"]'); await W(200); await p.click('#undo'); await W(250);
  ok('[editor] Undo (the top bar) puts an option back', u0 === 'pill' && (await R('D.app.components.button.shape')) === 'pill', [u0, await R('D.app.components.button.shape')]);

  // ---------- [kit] the parts by real clicks ----------
  await R('ui.kit.dialog=false;ui.kit.toast=false;ui.kit.choice=-1;ui.kit.result=false;ui.kit.sheet="";ui.kit.all=true;goScreen("kit");renderPhone(false);""'); await W(300);
  const sec = id => `#scr .ts-kit__comp[data-comp="${id}"]`;
  const tapK = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().click(); await W(220) };
  const kit = {};
  await tapK(`${sec('chip')} [data-kit="chip:f1"]`); kit.chip = await R(`document.querySelector('${sec('chip')} [data-kit="chip:f1"]').getAttribute("aria-checked")`);
  await tapK(`${sec('chip')} [data-kit="chip:speed"]`); kit.speed = await R(`document.querySelector('${sec('chip')} [data-kit="chip:speed"] .ts-chip__value').textContent`);
  await tapK(`${sec('segmented')} [data-kit="segmented:0"]`); kit.seg = await R(`document.querySelector('${sec('segmented')} [data-kit="segmented:0"]').getAttribute("aria-checked")`);
  const sw0 = await R(`document.querySelector('${sec('switch')} [data-kit="switch:1"]').getAttribute("aria-checked")`); await tapK(`${sec('switch')} [data-kit="switch:1"]`);
  kit.sw = [sw0, await R(`document.querySelector('${sec('switch')} [data-kit="switch:1"]').getAttribute("aria-checked")`)];
  const tr = p.locator(`${sec('slider')} [data-kitdrag]`).first(); await tr.scrollIntoViewIfNeeded(); const bx = await tr.boundingBox();
  await p.mouse.move(bx.x + bx.width * 0.1, bx.y + bx.height / 2); await p.mouse.down(); await p.mouse.move(bx.x + bx.width * 0.5, bx.y + bx.height / 2, { steps: 5 }); await p.mouse.move(bx.x + bx.width * 0.8, bx.y + bx.height / 2, { steps: 5 }); await p.mouse.up(); await W(200);
  kit.slide = await R(`[Math.round(ui.kit.slide*100),document.querySelector('${sec('slider')} [data-kitdrag]').getAttribute("aria-valuenow")]`);
  await tapK(`${sec('button')} [data-kit="button:done"]`); kit.done = await R(`[!!document.querySelector('${sec('button')} .ts-btn--done'),!!document.querySelector('${sec('button')} .ts-btn--done .ts-btn__mark svg')]`);
  await tapK(`${sec('iconButton')} [data-kit="iconButton:fav"]`); kit.fav = await R(`document.querySelector('${sec('iconButton')} [data-kit="iconButton:fav"]').getAttribute("aria-pressed")`);
  const hs = []; for (let i = 0; i < 3; i++) { hs.push(await R(`[document.querySelector('${sec('sheet')} .ts-sheet').className.match(/ts-sheet--(peek|half|full)/)[1],Math.round(document.querySelector('${sec('sheet')} .ts-sheet').getBoundingClientRect().height)]`)); await tapK(`${sec('sheet')} [data-kit="sheet:next"]`); await W(450) }
  kit.sheet = hs;
  await tapK(`${sec('dialog')} [data-kit="button:dialog"]`); const dOpen = await R(`!!document.querySelector('${sec('dialog')} .ts-dialog:not(.ts-dialog--inline)')`);   /* V7b: the section also draws its variants inline */
  await tapK(`${sec('dialog')} .ts-dialog [data-kit="button:dialog"]`); kit.dialog = [dOpen, await R(`!!document.querySelector('${sec('dialog')} .ts-dialog:not(.ts-dialog--inline)')`)];
  await tapK(`${sec('message')} [data-kit="button:toast"]`); kit.toast = await R(`!!document.querySelector('${sec('message')} .ts-message--toast')`);
  await tapK(`${sec('choice')} [data-kit="choice:q.1"]`); const c1 = await R(`!!document.querySelector('${sec('choice')} [data-kit="choice:q.1"].ts-choice__opt--on')`);
  await tapK(`${sec('choice')} [data-kit="choice:q.1"]`); const c2 = await R(`[!!document.querySelector('${sec('choice')} .ts-choice__opt--wrong .ts-choice__mark--wrong'),!!document.querySelector('${sec('choice')} .ts-choice__opt--correct .ts-choice__mark--correct'),(document.querySelector('${sec('choice')} .ts-choice__line')||{}).textContent||""]`);
  await tapK(`${sec('choice')} [data-kit="choice:q.0"]`); const c3 = await R(`!document.querySelector('${sec('choice')} [data-kit^="choice:q"].ts-choice__opt--on,${sec('choice')} [data-kit^="choice:q"].ts-choice__opt--wrong')`);
  kit.choice = [c1, c2, c3];
  await tapK(`${sec('progress')} [data-kit="button:count"]`); const k1 = await R(`document.querySelector('${sec('progress')} .ts-progress__secs').textContent`); await W(1300);
  kit.count = [k1, await R(`document.querySelector('${sec('progress')} .ts-progress__secs').textContent`)];
  ok('[kit] the parts by real clicks: a filter chip, the speed chip, the segmented, a switch, the slider\'s drag, the done button, the selected icon button, the sheet\'s stops, the dialog, the toast, the quiz, the countdown',
    kit.chip === 'true' && kit.speed === '1.25×' && kit.seg === 'true' && kit.sw[0] === 'false' && kit.sw[1] === 'true' && kit.slide[0] >= 75 && kit.slide[0] <= 85 && kit.slide[1] === String(kit.slide[0]) &&
    kit.done[0] && kit.done[1] && kit.fav === 'true' && hs.map(h => h[0]).join() === 'half,full,peek' && hs[1][1] > hs[0][1] && hs[0][1] > hs[2][1] && kit.dialog[0] && !kit.dialog[1] && kit.toast &&
    c1 && c2[0] && c2[1] && /Manuel I/.test(c2[2]) && c3 && kit.count[0] === '5 s' && kit.count[1] === '4 s', kit);

  // ---------- [sizes] measured ----------
  await R('ui.kit.dialog=true;ui.kit.sheet="full";ui.kit.all=true;goScreen("kit");renderPhone(false);""'); await W(400);
  const sz = JSON.parse(await R(`(function(){var q=function(s){return scr.querySelector(s)},r=function(s){var e=q(s);if(!e)return null;var b=e.getBoundingClientRect();return[Math.round(b.width),Math.round(b.height)]};
    var btn=[].map.call(scr.querySelectorAll('${sec('button')} .ts-btn'),function(e){return Math.round(e.getBoundingClientRect().height)});
    var discs=["s","m","l"].map(function(k){var e=q('${sec('iconButton')} .ts-ibtn'+(k==="m"?":not(.ts-ibtn--s):not(.ts-ibtn--l)":".ts-ibtn--"+k)+' .ts-ibtn__disc');return Math.round(e.getBoundingClientRect().width)});
    var tail=getComputedStyle(q('${sec('bubble')} .ts-bubble--tail-down'),"::after");var chip=q('${sec('chip')} .ts-chip');
    var rows=[].map.call(scr.querySelectorAll('${sec('list')} .ts-row'),function(e){return Math.round(e.getBoundingClientRect().height)});
    return JSON.stringify({btn:[Math.min.apply(null,btn),Math.max.apply(null,btn)],m:r('${sec('button')} .ts-btn:not(.ts-btn--s):not(.ts-btn--l):not(.ts-btn--text):not(.ts-btn--soft)'),discs:discs,hit:r('${sec('iconButton')} .ts-ibtn--s'),
      sw:r('${sec('switch')} .ts-switch'),knob:r('${sec('switch')} .ts-switch__knob'),thumb:r('${sec('slider')} .ts-slider__thumb'),chip:r('${sec('chip')} .ts-chip'),chipHit:Math.round(parseFloat(getComputedStyle(chip,"::before").height)),
      tail:parseFloat(tail.borderLeftWidth),rows:[Math.min.apply(null,rows),Math.max.apply(null,rows)],grab:r('${sec('sheet')} .ts-sheet__grab i'),dot:r('${sec('progress')} .ts-progress__dots i'),bar:r('${sec('progress')} .ts-progress__track'),
      z:[+getComputedStyle(q('${sec('sheet')} .ts-sheet')).zIndex,+getComputedStyle(q('${sec('dialog')} .ts-dialog')).zIndex]})})()`));
  ok('[sizes] measured: buttons S 40 / M 48 / L 56; icon buttons 36 / 44 / 52 in a 48 target (D1-D3); the switch 52 x 32, its knob 24 (D4-D6); the slider\'s knob 28 (D7); the chip 32 in a 48 target; the tail 12 (D8); rows 56 / 72; the grabber 36 x 5 (E4); the dot 8; the bar 6; the dialog over the sheet (D9)',
    sz.btn[0] === 40 && sz.btn[1] === 56 && sz.m[1] === 48 && sz.discs.join() === '36,44,52' && sz.hit[0] >= 48 && sz.hit[1] >= 48 && sz.sw.join() === '52,32' && sz.knob.join() === '24,24' && sz.thumb.join() === '28,28' &&
    sz.chip[1] === 32 && sz.chipHit === 48 && sz.tail === 12 && sz.rows[0] >= 56 && sz.rows[1] >= 72 && sz.grab.join() === '36,5' && sz.dot[1] === 8 && sz.bar[1] === 6 && sz.z[1] > sz.z[0], sz);

  // ---------- [theme] the look's picks and Playful's frames ----------
  await R('ui.kit.choice=1;ui.kit.result=false;ui.kit.dialog=false;ui.kit.sheet="";ui.op={"n:1.2":true,"n:1.2.4":true,"ap:comp":true,"ap:c:chip":true};renderAll(false);""');
  const picks = () => R(`JSON.stringify({chip:!!scr.querySelector(".ts-chip.ts-chip--selected-fill"),seg:!!scr.querySelector(".ts-seg.ts-seg--selected-fill"),choice:!!scr.querySelector(".ts-choice.ts-choice--selected-pastel"),ibtn:!!scr.querySelector(".ts-ibtn.ts-ibtn--material-solid"),eyebrow:!!scr.querySelector(".ts-type--eyebrow-sentence"),
    note:!!ed.querySelector('[data-fo="ap:c:chip"] [data-set="@D.app.components.chip.selected"][data-v="fill"][aria-pressed="true"]'),frame:getComputedStyle(scr.querySelector(".ts-chip:not(.ts-chip--suggestion):not(.ts-chip--on)")).borderImageSource,frameOn:getComputedStyle(scr.querySelector(".ts-chip--on")).borderImageSource})`).then(JSON.parse);
  await bar(p, 'theme', 'premium'); await W(300); await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300); const prem = await picks();
  await bar(p, 'theme', 'playful'); await W(300); await R('ui.kit.all=true;goScreen("kit");renderAll(false);""'); await W(300); const play = await picks();
  await bar(p, 'mode', 'dark'); await W(300); await R('ui.kit.all=true;goScreen("kit");renderPhone(false);""'); await W(200); const playD = await picks();
  const files = (play.frame + play.frameOn + playD.frame).match(/assets\/playful\/[\w-]+\.svg/g) || [];
  const served = await R(`Promise.all(${JSON.stringify(files)}.map(function(f){return fetch(f).then(function(r){return r.status})}))`);
  ok('[theme] the options that vary take the style\'s own cell (Playful: Fill chips and segments, pastel answers, Solid icon buttons, sentence-case eyebrows; the Editor row shows Playful\'s Fill pressed with the bar on Playful); Premium shows its own',
    !prem.chip && !prem.seg && !prem.choice && !prem.ibtn && !prem.eyebrow && !prem.note && play.chip && play.seg && play.choice && play.ibtn && play.eyebrow && play.note, { prem, play });
  ok('[theme] Playful draws its 9-slice frames (V7d: generated from the tokens, a data: SVG each; the chip and the selected chip, light and dark); Premium lays none',
    prem.frame === 'none' && [play.frame, play.frameOn, playD.frame].every(f => /data:image\/svg/.test(f)), { prem: prem.frame, play: [play.frame, play.frameOn, playD.frame].map(x => x.slice(-40)), served });
  await bar(p, 'theme', 'premium'); await bar(p, 'mode', 'light'); await W(200);

  // ---------- [faces] the chip's 500 draws with Unity's Medium face ----------
  /* a 500 with no face of its own falls back to the 400 (CSS font matching): the words' canvas widths at 400 / 500 / 600 in the chip's
     own size and family tell the faces apart; the page's fonts settled first (document.fonts.ready) */
  await R('ui.kit.all=true;goScreen("kit");renderPhone(false);""'); await p.evaluate(() => document.fonts.ready.then(() => 0)); await W(200);
  const fc = await R('var ch=scr.querySelector(".ts-chip:not(.ts-chip--on)"),c=getComputedStyle(ch),t=ch.textContent.trim(),x=document.createElement("canvas").getContext("2d"),w=function(k){x.font=k+" "+c.fontSize+" "+c.fontFamily;return Math.round(x.measureText(t).width*100)/100};' +
    '[c.fontWeight,c.fontFamily.split(",")[0],t,w(400),w(500),w(600),Array.from(document.fonts).filter(function(f){return/Atkinson/.test(f.family)&&f.status==="loaded"}).map(function(f){return f.weight}).sort().join()]');
  ok('[faces] the chip\'s words (Atkinson 500, _4.1.7 §3.1) draw with the Medium face: Unity\'s AtkinsonHyperlegibleNext-Medium embedded and loaded beside the 400, 600 and 700, its words wider than the 400\'s and narrower than the 600\'s (no fall back to the 400)',
    fc[0] === '500' && /Atkinson/.test(fc[1]) && fc[6] === '400,500,600,700' && fc[4] > fc[3] && fc[4] < fc[5], fc);
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
