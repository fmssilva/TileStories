// test15k (Playwright + the installed Edge, about 2 min): node tests/test15k.js -> PASS/FAIL per check. Round L1b, the design direction
// on the first flow. The console scenes (components/ds-scenes.js: ds_components, ds_flow) are pressed as the developer presses them.
// [families] ds_components: in Premium / Playful x light / dark, app chrome (the search), content on the wall (On tap's tag, a place's
//            name) and system notices (offline) each read from what the phone draws (ground, face, shape); every two families differ in
//            at least 2 of the 3; no notice is glass, serif or drawn; no chrome takes the motif; the content is serif (Premium) or drawn
//            (Playful). Scores printed as FAMILIES lines for the report.
// [presets]  the Effects library's nine enter and exit presets (services/fx-library.js D.app.effects.motion): each preset's class plays its own keyframe on its duration and easing tokens (no literal);
//            under Reduce Motion every preset is the 0.2 s fade; Still (fx-still) none.
// [roles]    On tap in Playful (Button colours Soft by role): its row's discs take at least 3 role colours, exactly one saturated fill (the
//            main: Marigold since V7d); in Premium (Accent) every disc keeps the action ground and the first action is the white pill on the picture.
// [flow]     ds_flow in Premium light: Start, Hello, Who's exploring, the consent, the labels, On tap, the card, never two filled buttons.
// Round L1c (the kit finished on the flow):
// [tilt]     Playful: Choose's cards (words) rest at most 1 degree, their pictograms 1.6-2.6, a collected stamp (a sticker) 1.6-2.6: one token per kind.
// [panel]    On tap's immersive card (Premium): the picture bleeds under the whole card (>= 45 % of it, no inset), its clear top the token's;
//            the title 1.6 x the body in the four looks; Playful's main disc the --ts-icon-button-main token (56), inside its target.
// [tail]     Playful: RoughFrame draws the bubble's tail (data-tail), its tip within 4 pt of the line's end, the entrance's pivot on the tip.
// [morph]    Story on On tap: at 50 % one picture (the card's own waits hidden), the title mid-path; at the end the layer gone; Reduced a cross-fade.
// [cues]     ds_cues: each UI cue plays its sound and its haptic (Soft oops none); a kit button's press plays Tap once; Off keeps a cue quiet.
// [focus]    a kit button, a row and a slider reached by the keyboard show the one ring (--ts-focus-width, the accent).
// [sun]      ds_sun: Bright light turns on past its threshold and its class reaches the phone.
// MUTATE=1 (or a list: families, presets, roles, tilt, panel, tail, morph, cues, focus): the notice's plate back to glass; Pop's keyframe
//   literal; the role classes dropped; the card tilt token 2.6; the title the body's size; the tail dropped; the hero not hidden; the
//   kit press silent; the ring removed.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['families', 'presets', 'roles', 'tilt', 'panel', 'tail', 'morph', 'cues', 'focus'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15k")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;P.profile.motion="reduced";emit("profileChanged","t15k");try{storyList().forEach(function(x){stMemPut(storyOffered(stMem(),x.id,rtNow()))})}catch(e){};""');
    const scene = id => J(`Promise.resolve((function(){var s=AGSCENES.filter(function(x){return x.id==="${id}"})[0];s.setup();return s.act()})()).then(function(r){return r})`);
    if (MUT.includes('families')) await R('(function(){var st=document.createElement("style");st.textContent=".ts-app .ts-message--system{background:var(--ts-app-glass)!important;backdrop-filter:blur(8px)!important}";document.head.appendChild(st)})();""');
    if (MUT.includes('presets')) await R('(function(){var st=document.createElement("style");st.textContent=".ts-enter--pop{animation-duration:280ms!important}";document.head.appendChild(st)})();""');
    if (MUT.includes('roles')) await R('actionRole=function(){return""};""');
    const css = c => R('(function(){var st=document.createElement("style");st.textContent=' + JSON.stringify(c) + ';document.head.appendChild(st)})();""');
    if (MUT.includes('tilt')) await css('.ts-app{--ts-tilt:2.6!important}');
    if (MUT.includes('panel')) await css('.tapc .tap-name{font-size:var(--ts-size-body)!important}');
    if (MUT.includes('tail')) await R('tapDrawnTail=function(f,b,E){return E};""');
    if (MUT.includes('morph')) await css('.tap-morph-wait{visibility:visible!important}');
    if (MUT.includes('cues')) await R('(function(){var f=feedback;feedback=function(id){if(id==="tap")return;return f(id)}})();""');
    if (MUT.includes('focus')) await css('.ts-app *:focus-visible{outline:none!important;box-shadow:none!important}');

    // ---------- [families] ----------
    const fam = await scene('ds_components');
    Object.keys(fam[2]).forEach(k => console.log('FAMILIES ' + k + ' ' + JSON.stringify(fam[2][k].scores) + ' chrome ' + JSON.stringify(fam[2][k].chrome) + ' content ' + JSON.stringify(fam[2][k].content) + ' system ' + JSON.stringify(fam[2][k].system)));
    ok('[families] every two families differ in at least 2 of ground, face and shape, in the four looks', fam[0], fam[1]);
    const looks = Object.values(fam[2]);
    ok('[families] no system notice is glass, serif or drawn; no chrome takes the motif', looks.every(o => o.system && o.system.ground !== 'glass' && o.system.face !== 'serif' && o.system.shape !== 'drawn' && o.chrome && ['arch', 'scallop', 'cartouche', 'drawn'].indexOf(o.chrome.shape) < 0), looks.map(o => [o.chrome, o.system]));
    ok('[families] content is serif on its bleeding picture (Premium: one piece, no motif cut) or drawn (Playful); a place\'s name on the wall is the content plate', fam[2]['premium light'].content.face === 'serif' && fam[2]['premium light'].content.ground === 'picture' && fam[2]['playful light'].content.shape === 'drawn' && looks.every(o => o.label && o.label.family === 'content' && o.label.face === 'display'), [fam[2]['premium light'].content, fam[2]['playful light'].content, looks.map(o => o.label)]);
    tsec('families');

    // ---------- [presets] ----------
    const pre = await J(`(function(){P.profile.motion="phone";emit("profileChanged","t15k");renderAll(false);var host=document.createElement("div");ph.appendChild(host);var out={};var PRE=["rise","pop","fade","grow","reveal","drop","slide","side","exit_fade"].map(function(k){var m=fxPreset("motion",k);return{key:k==="exit_fade"?"exit":k,dur:m.durationToken}});
      PRE.forEach(function(x){var e=document.createElement("div");host.appendChild(e);if(x.key==="exit")e.className="ts-exit--fade";else uiEnter(e,x.key,2);var c=getComputedStyle(e);out[x.key]={name:c.animationName,dur:c.animationDuration,ease:c.animationTimingFunction,
        want:themeVar(x.dur),delay:c.animationDelay}});
      P.profile.motion="reduced";emit("profileChanged","t15k");var red={};[].forEach.call(host.children,function(e,i){var c=getComputedStyle(e);red[PRE[i].key]=c.animationName+" "+c.animationDuration});
      host.classList.add("fx-still");var still=[].map.call(host.children,function(e){return getComputedStyle(e).animationName});host.remove();return{full:out,red:red,still:still}})()`);
    const keyOf = { rise: 'tsRise', pop: 'tsPop', fade: 'tsFade', grow: 'tsGrow', reveal: 'tsReveal', drop: 'tsDrop', slide: 'tsSlide', side: 'tsSide', exit: 'tsOut' };
    const badFull = Object.keys(pre.full).filter(k => pre.full[k].name !== keyOf[k] || parseFloat(pre.full[k].dur) !== parseFloat(pre.full[k].want));
    ok('[presets] each preset plays its own keyframe on its duration token (' + Object.keys(pre.full).length + ')', badFull.length === 0 && Object.keys(pre.full).length === 9, badFull.map(k => [k, pre.full[k]]));
    ok('[presets] a staggered item waits its place x --ts-stagger (item 2: 0.08 s)', Math.abs(parseFloat(pre.full.rise.delay) - 0.08) < 0.005, pre.full.rise);
    const badRed = Object.keys(pre.red).filter(k => k !== 'exit' && !/^tsFade 0\.2s$/.test(pre.red[k]));
    ok('[presets] under Reduce Motion every entrance preset is the 0.2 s fade', badRed.length === 0, pre.red);
    ok('[presets] Still: no preset plays', pre.still.every(n => n === 'none'), pre.still);
    tsec('presets');

    // ---------- [roles] ----------
    const roles = await J(`(function(){var o={};[["playful","light"],["premium","light"]].forEach(function(l){P.profile.theme=l[0];P.profile.mode=l[1];emit("profileChanged","t15k");renderAll(false);appTapDemo(0)});return 1})()`);
    const rd = async (look, mode) => { await R(`P.profile.theme="${look}";P.profile.mode="${mode || 'light'}";emit("profileChanged","t15k");otsCell("D.app.onTap.recipe",P.profile.theme==="premium"?"plaque":"bubble");TAP_PART_ORDER.forEach(function(k){otsCell("D.app.onTap.compose."+k,"recipe")});if(P.profile.theme==="premium")otsCell("D.app.onTap.compose.picture","bleed");ui.camZoom=1;renderAll(false);appTapDemo(0);""`); await W(900);
      return J(`(function(){var bs=[].slice.call(ph.querySelectorAll(".tapc .tap-row .tap-b"));return bs.map(function(b){var d=b.querySelector(".ts-ibtn__disc")||b,c=getComputedStyle(d),v=themeRgbaCss(c.backgroundColor);
        var mx=Math.max(v[0],v[1],v[2]),mn=Math.min(v[0],v[1],v[2]);return{a:b.dataset.tapact,bg:c.backgroundColor,sat:mx?(mx-mn)/mx:0,light:themeLum(v),pill:b.classList.contains("ts-btn")}})})()`) };
    const pl = await rd('playful'), pm = await rd('premium');
    const plBg = new Set(pl.map(x => x.bg)), saturated = pl.filter(x => x.sat > 0.55);
    ok('[roles] Playful: On tap\'s discs take at least 3 role colours, exactly one saturated fill (the main: Marigold, V7d)', pl.length >= 4 && plBg.size >= 4 && saturated.length === 1 && saturated[0].a === 'card', pl);
    // round L3c: the bleed's ramp follows the Mode: paper under dark words in light (the pill the accent), deep under light words in dark (the pill white)
    const pmd = await rd('premium', 'dark'); await R('P.profile.mode="light";emit("profileChanged","t15k");""');
    ok('[roles] Premium: the first action is the one filled pill on the picture (the accent on the paper ramp in light, white on the deep ramp in dark), the others keep one ground', pm.length >= 4 && pm[0].pill && pm[0].light < 0.2 && new Set(pm.slice(1).map(x => x.bg)).size === 1 &&
      pmd.length >= 4 && pmd[0].pill && pmd[0].light > 0.9 && new Set(pmd.slice(1).map(x => x.bg)).size === 1, [pm, pmd]);
    tsec('roles');

    // ---------- [flow] ----------
    await R('P.profile.theme="premium";P.profile.mode="light";P.profile.motion="reduced";emit("profileChanged","t15k");LAB.dsHold=700;D.app.feedback.metrics=true;P.fb.consent=null;renderAll(false);""');
    const fl = await scene('ds_flow');
    ok('[flow] ds_flow steps Start, Hello, Who\'s exploring, consent, labels, On tap and the card, never two filled buttons', fl[0] && fl[2].length === 7, fl);
    tsec('flow');

    // ---------- [tilt] (decision 1: words at most 1 degree; pictures, badges, stickers 1.6-2.6) ----------
    const rot = sel => 'Array.prototype.map.call(ph.querySelectorAll(' + JSON.stringify(sel) + '),function(e){var r=getComputedStyle(e).rotate;return r==="none"?0:Math.abs(parseFloat(r))})';
    await R('P.profile.theme="playful";P.profile.mode="light";P.profile.motion="reduced";emit("profileChanged","t15k");D.app.onboarding.askAudience="start";P.profile.asked=false;gdPagesPreview("pg_choose");""'); await W(900);
    const tl = await J('({cards:' + rot('.chs .ts-choice__opt') + ',pics:' + rot('.chs .ts-choice__icon') + '})');
    await R('if(G.gd.pages)gdPagesEnd("t15k",false);ui.kit.all=true;goScreen("kit",{stop:"full"});renderPhone(false);""'); await W(600);
    const st = await J('(function(){var e=document.createElement("span");e.className="ts-stamp ts-stamp--s ts-stamp--got";ph.appendChild(e);var r=getComputedStyle(e).rotate;e.remove();return r==="none"?0:Math.abs(parseFloat(r))})()');
    ok('[tilt] Playful: the cards with words rest at most 1 degree, their pictograms 1.6-2.6, a collected stamp 1.6-2.6 (' + tl.cards.length + ' cards)', tl.cards.length >= 2 && tl.cards.every(x => x <= 1.0001) && tl.cards.some(x => x > 0) && tl.pics.length >= 2 && tl.pics.every(x => x >= 1.6 && x <= 2.6) && st >= 1.6 && st <= 2.6, { tl, st });
    tsec('tilt');

    // ---------- [panel] (R1 checks 5, 6; R2 check 14) ----------
    // round L2b: the immersive card's checks on the parts they check (Premium: Plaque with its picture Bleed; Playful: the Bubble recipe)
    const tapIn = async (look, mode) => { await R(`P.profile.theme="${look}";P.profile.mode="${mode}";P.profile.motion="reduced";emit("profileChanged","t15k");otsCell("D.app.onTap.recipe",P.profile.theme==="premium"?"plaque":"bubble");TAP_PART_ORDER.forEach(function(k){otsCell("D.app.onTap.compose."+k,"recipe")});if(P.profile.theme==="premium")otsCell("D.app.onTap.compose.picture","bleed");ui.camZoom=1;goScreen("main",{stop:"closed"});renderAll(false);appTapDemo(0);""`); await W(1100); };
    const pn = {};
    for (const [look, mode] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
      await tapIn(look, mode);
      pn[look + ' ' + mode] = await J(`(function(){var t=ph.querySelector(".tapc .tap-tagp"),b=t&&t.querySelector(".tap-bleed"),n=t&&t.querySelector(".tap-name"),s=t&&t.querySelector(".tap-sum"),d=ph.querySelector(".tapc .tap-row .ts-ibtn--main .ts-ibtn__disc"),db=d&&d.closest(".ts-ibtn");
        if(!t||!n||!s)return null;var tr=t.getBoundingClientRect(),br=b&&b.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth;
        return{share:br?br.width*br.height/(tr.width*tr.height):0,inset:br?Math.max(Math.abs(br.left-tr.left),Math.abs(br.right-tr.right),Math.abs(br.top-tr.top),Math.abs(br.bottom-tr.bottom))/q:null,
          clear:br?parseFloat(themeVar("--ts-tap-picture"))/(tr.height/q):0,ratio:parseFloat(getComputedStyle(n).fontSize)/parseFloat(getComputedStyle(s).fontSize),
          disc:d?d.offsetWidth:null,want:parseFloat(themeVar("--ts-icon-button-main")),target:db?Math.min(db.offsetWidth,db.offsetHeight):null}})()`);
    }
    console.log('PANEL ' + JSON.stringify(pn));
    const pnl = pn['premium light'];
    ok('[panel] Premium: the picture bleeds under the whole card (>= 45 %, no inset; its clear top ' + Math.round((pnl && pnl.clear || 0) * 100) + ' % of it)', !!pnl && pnl.share >= 0.45 && pnl.inset <= 1 && pnl.clear > 0.3, pnl);
    ok('[panel] the title is at least 1.6 x the body in the four looks', Object.values(pn).every(x => x && x.ratio >= 1.6 - 1e-6), pn);
    ok('[panel] Playful: the main disc is --ts-icon-button-main (56) inside its target', ['playful light', 'playful dark'].every(k => pn[k] && pn[k].want === 56 && Math.abs(pn[k].disc - 56) <= 0.5 && pn[k].target >= 56), [pn['playful light'], pn['playful dark']]);
    tsec('panel');

    // ---------- [tail] (R2 check 6) ----------
    await tapIn('playful', 'light');
    const tail = await J(`(function(){var t=ph.querySelector(".tapc .tap-float--drawn .tap-tagp"),f=t&&t.closest(".tap-float"),ink=ph.querySelector(".tapc .tap-line__ink");if(!t||!ink)return null;
      var q=ph.getBoundingClientRect().width/ph.offsetWidth,tip=(t.dataset.tailTip||"").split(" ").map(parseFloat),r=t.getBoundingClientRect(),cs=getComputedStyle(f),
        L=ink.getTotalLength(),e=ink.getPointAtLength(L).matrixTransform(ink.getScreenCTM());
      var k=r.width/t.offsetWidth;
      return{tail:t.dataset.tail||"",drawn:t.classList.contains("ts-drawn--on"),tip:tip.length===2?{x:r.left+tip[0]*k,y:r.top+tip[1]*k}:null,end:{x:e.x,y:e.y},k:k,h:t.offsetHeight,
        pivot:[parseFloat(cs.getPropertyValue("--ox")),parseFloat(cs.getPropertyValue("--oy"))],tipPx:tip,q:q}})()`);
    const dTip = tail && tail.tip ? Math.hypot(tail.tip.x - tail.end.x, tail.tip.y - tail.end.y) / tail.q : 99;
    ok('[tail] Playful: RoughFrame draws the tail in its outline, its tip ' + dTip.toFixed(1) + ' pt from the line\'s end (<= 4), the entrance grows from it', !!tail && tail.drawn && /^[lrtb]:/.test(tail.tail) && dTip <= 4 && Math.abs(tail.pivot[0] - tail.tipPx[0]) <= 1.5 && Math.abs(tail.pivot[1] - tail.tipPx[1]) <= 1.5, { tail, dTip });
    tsec('tail');

    // ---------- [morph] (R1 check 9) ----------
    const morphAt = async (look, motion, at) => {
      await R(`P.profile.theme="${look}";P.profile.mode="light";P.profile.motion="${motion}";emit("profileChanged","t15k");goScreen("main",{stop:"closed"});renderAll(false);appTapDemo(0);""`); await W(1400);
      await R(`window._from=tapMorphFrom();tapAct("card");setTimeout(function(){document.getAnimations().forEach(function(a){a.pause();a.currentTime=${at}});clearTimeout(ui.tapMorphT)},20);""`); await W(250);
      return J(`(function(){var m=ui.tapMorph,lay=ph.querySelector(".tap-morph"),nm=lay&&lay.querySelector(".tap-morph__name"),r=function(e){var x=e.getBoundingClientRect(),p=ph.getBoundingClientRect();return{x:x.left-p.left,y:x.top-p.top}};
        var waits=[].filter.call(ph.querySelectorAll(".tap-morph-wait"),function(e){return getComputedStyle(e).visibility==="hidden"}).length;
        return{on:!!m,red:m&&m.red,pics:lay?lay.querySelectorAll(".tap-morph__pic").length:0,floats:ph.querySelectorAll(".tapc .tap-float").length,waits:waits,fade:lay?lay.querySelectorAll(".tap-morph__float").length:0,
          from:window._from&&window._from.name.r,end:m&&m.end.name,now:nm?r(nm):null}})()`);
    };
    const mm = await morphAt('premium', 'phone', 250);
    const prog = mm.now && mm.from && mm.end ? (mm.now.y - mm.from.y) / (mm.end.y - mm.from.y) : -1;
    ok('[morph] at 50 %: one picture travelling (the card\'s own hidden, the float gone), the title mid-path (' + prog.toFixed(2) + ' of the way)', mm.on && !mm.red && mm.pics === 1 && mm.floats === 0 && mm.waits >= 1 && prog > 0.3 && prog < 0.7, { mm, prog });
    await R('tapMorphEnd();""');
    const md = await J('({lay:ph.querySelectorAll(".tap-morph").length,waits:ph.querySelectorAll(".tap-morph-wait").length,view:ui.view,stop:ui.stop})');
    ok('[morph] at the end: the layer gone, the card\'s own picture and title shown, the card open', md.lay === 0 && md.waits === 0 && md.stop !== 'closed', md);
    const mr = await morphAt('premium', 'reduced', 100);
    ok('[morph] Reduced: a cross-fade (the float fading where it stood, nothing travels)', mr.on && mr.red && mr.fade === 1 && mr.pics === 0, mr);
    await R('tapMorphEnd();goScreen("main",{stop:"closed"});renderAll(false);""');
    tsec('morph');

    // ---------- [cues] ----------
    const cs = await scene('ds_cues');
    console.log('CUES ' + JSON.stringify(cs[2]));
    const press = await J('(function(){D.app.cues.haptics=true;ui.fbLast=null;ui.fbLastAt=0;var b=document.createElement("button");b.className="ts-btn";ph.appendChild(b);b.click();b.remove();return ui.fbLast})()');
    const off = await J('(function(){var e=cueOf("found"),k=e.on;e.on=false;ui.fbLastAt=0;feedback("found");var r=ui.fbLast;e.on=k;return r})()');
    ok('[cues] ds_cues: tap, open, found, reward, soft oops and page turn each play their sound and haptic (the soft oops none); a kit button\'s press plays Tap; Off keeps a cue quiet',
      cs[0] && cs[2].length === 6 && cs[2].filter(x => x.cue === 'wrong')[0].hap === null && press && press.cue === 'tap' && off && off.off && !off.snd && !off.hap, { cs: cs.slice(0, 2), press, off });
    tsec('cues');

    // ---------- [focus] ----------
    await R('P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","t15k");ui.kit.all=true;goScreen("kit",{stop:"full"});renderPhone(false);""'); await W(700);
    await p.keyboard.press('Tab');
    const fr = await J(`(function(){var out={},want=parseFloat(themeVar("--ts-focus-width"));[["button",".ts-kit .ts-btn"],["row",".ts-kit [tabindex='0']"],["slider",".ts-kit [role='slider']"]].forEach(function(k){var e=ph.querySelector(k[1]);if(!e)return;e.focus();var c=getComputedStyle(e);
        out[k[0]]={fv:e.matches(":focus-visible"),outline:parseFloat(c.outlineWidth)||0,style:c.outlineStyle,shadow:c.boxShadow!=="none"}});return{want:want,parts:out}})()`);
    ok('[focus] a kit button, a row and a slider reached by the keyboard show the one ring (' + fr.want + ' px)', Object.keys(fr.parts).length === 3 && Object.values(fr.parts).every(x => x.fv && (x.outline >= fr.want - 0.01 && x.style !== 'none' || x.shadow)), fr);
    tsec('focus');

    // ---------- [sun] (the developer's addendum C) ----------
    const sn = await scene('ds_sun');
    ok('[sun] ds_sun: Bright light turns on past its threshold and its class reaches the phone', sn[0] && sn[2].some(x => x.state === 'bright' && x.cls) && sn[2].some(x => x.state === 'normal' && !x.cls), sn);
    tsec('sun');
  } catch (e) { fails++; console.log('FAIL exception ' + (e && e.stack || e)) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  process.exit(fails ? 1 : 0);
})();
