// test12e (Playwright + the installed Edge): node tests/test12e.js -> PASS/FAIL per check. Merge round P6.2: the About blocks designed
// anew (Header, Inline, Story, Quick Facts, Actions), each block's measurable promises on the real card and the demo card, by real input
// wherever there is a screen (a wheel over the phone, a click on a block, a click on an Editor control).
// [header]   the Header (the card's hero): the title on the hero size (Title: Large) and the display size (Regular, its control); the
//            eyebrow's digits on the numerals face; its slow drift plays with motion on and is still under Calm and under Reduce Motion
//            (the shared looks' forms, effectResolve); a real wheel lifts the words away (they rise and fade) with motion on, never under
//            Reduce Motion nor with Scroll depth Off (its control); the demo card draws no empty item under it.
// [inline]   the Fun Fact: its cue on the front (the turn icon and fun_fact_hint, 4.5:1 on its plate), the back on its own plate; a real
//            click turns it by scale X (below 0.3 at the middle, never a 3D matrix, no perspective), the faces swapped at the middle,
//            aria-pressed; a second click turns it back; Cross-fade (its control on the Flip Card style) fades the faces, no scale; under
//            Reduce Motion it fades too.
// [story]    the Story: one row, the Button "Continue reading · N min left" (EN and PT), no Open Row while it shows; a real click on it
//            opens the story; "beira-rio" never breaks (PT, text L, the four looks); Continue reading Off (its control) brings the Open Row back.
// [facts]    Quick Facts' Rows (the default): PT at text L in the four looks, every value on one line ("1 de novembro de 1755"), the
//            values' ends and the labels' starts lined up, in the display face; Grid (its control) still draws its two columns.
// [actions]  Actions: one main button across the block, the quiet ones (tonal) side by side on one row, each on one line ("Share"
//            never alone), EN and PT at text L in the four looks, every one the Button component; Circles (its control) the Icon button.
// [names]    the ride-alongs: on PT no English place name in Compare (Scale and Ring), Related (Strip and Next along the wall), the Wall
//            Locator's Neighbours and the Compare page; Compare in Playful dark, motion on, at full strength once its entrance has played.
// [ratchet]  the block check: Actions, Inline and Story have 0 literals and 0 re-implemented parts, and the json names none of them.
// MUTATE=1 (or a list: header, inline, story, facts, actions, names): the drift ignores its look's form; the turn never scales; the Story
// keeps its Open Row and loses its pill; Rows drawn as the old grid; the actions stacked one a row; the places' PT names in English.
// Each turns its section red.
const { chromium, labUrl } = require('./pw');
const path = require('path'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 1200) : '')); };
  const ALL = ['header', 'inline', 'story', 'facts', 'actions', 'names'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [ratchet] the block check, in Node ----------
  const bc = spawnSync('node', [path.join(LAB, 'tools', 'block_check.js'), '--list'], { cwd: LAB, encoding: 'utf8' });
  const rj = JSON.parse(require('fs').readFileSync(path.join(LAB, 'tools', 'block_ratchet.json'), 'utf8'));
  const named = bc.stdout.split('\n').filter(l => /^\s+(literal|reuse): (actions|inline|story) /.test(l));
  ok('[ratchet] Actions, Inline and Story: 0 literals and 0 re-implemented parts (the block check passes, its json names none of them)',
    bc.status === 0 && named.length === 0 && ['actions', 'inline', 'story'].every(k => !(k in rj.literal) && !(k in rj.reuse)), { status: bc.status, named, rj });

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  if (MUT.includes('header')) { await R('heroMotion=function(){return kopt("header","motion")};""'); console.log('MUTATION: the drift ignores its look\'s form') }
  if (MUT.includes('inline')) { await R('var _mi=document.createElement("style");_mi.textContent="#ph .flip .in2{animation:none!important}";document.head.appendChild(_mi);""'); console.log('MUTATION: the turn never scales') }
  if (MUT.includes('story')) { await R('storyResumes=function(){return false};""'); console.log('MUTATION: the Story keeps its Open Row, no pill') }
  if (MUT.includes('facts')) { await R('var _qf=KPREV.quick_facts;KPREV.quick_facts=function(b){return _qf(b).replace(/qf qf--rows/,"qf").replace(/ class="qf__row"/g,"")};""'); console.log('MUTATION: Rows drawn as the old grid') }
  if (MUT.includes('actions')) { await R('var _ma=document.createElement("style");_ma.textContent="#ph .apills{display:flex!important;flex-direction:column}";document.head.appendChild(_ma);""'); console.log('MUTATION: the actions stacked one a row') }
  if (MUT.includes('names')) { await R('placeById("domed_church").name.pt="Domed church";placeById("ribeira_palace").name.pt="The Ribeira Palace";KWORDS.related.hand=[T("Lisbon Cathedral","Lisbon Cathedral"),T("St George\'s Castle","St George\'s Castle")];""'); console.log('MUTATION: the places\' PT names in English') }
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};ui.chosen={};D.wall.theme={};';
  const prof = (style, mode, lang, text, motion) => R(base + `P.profile.style="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text}";P.profile.motion="${motion || 'reduced'}";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const card = async () => { await R('closeOverlays();goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=0;""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async (kind, sub) => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(250); return `[data-ref="b:${id}"]` + (sub ? ' ' + sub : '') };
  const box = async sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e)return null;var k=ph.getBoundingClientRect().width/ph.offsetWidth,r=e.getBoundingClientRect();return{x:r.left,y:r.top,w:r.width,h:r.height,pw:r.width/k,ph:r.height/k}})()`);
  const click = async sel => { const bb = await box(sel); if (!bb) return false; await p.mouse.click(bb.x + bb.w / 2, bb.y + bb.h / 2); await W(400); return true };
  const openEd = async folds => { await R(`ui.tab="card";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});renderEditor();""`); await W(500) };
  const edit = async (kind, key, v) => { await openEd(['n:4.3', 's3', 's3b', 'bd:' + kind]);
    const l = p.locator(`#ed [data-set="@D.card.blockDefs.${kind}.o.${key}"][data-v="${v}"]`).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(500); return true };
  // a token's value as the phone resolves it, for one property: measured on a probe inside the phone's app root
  const tok = (name, prop) => R(`(function(){var t=document.createElement("div");t.style.position="absolute";t.style.${prop}="var(${name})";scr.appendChild(t);var v=getComputedStyle(t)[${JSON.stringify(prop)}];t.remove();return v})()`);
  const fam = f => String(f || '').split(',')[0].replace(/["']/g, '').trim().toLowerCase();
  // a computed colour as [r, g, b, a] (0-255, a 0-1): rgb(), rgba() and color(srgb r g b / a); a translucent one composited over its ground
  const rgba = c => { const m = String(c).match(/[\d.]+/g).map(Number); return /^color\(/.test(c) ? [m[0] * 255, m[1] * 255, m[2] * 255, m.length > 3 ? m[3] : 1] : [m[0], m[1], m[2], m.length > 3 ? m[3] : 1] };
  const over = (c, bg) => { const a = rgba(c), g = rgba(bg); return 'rgb(' + [0, 1, 2].map(i => a[i] * a[3] + g[i] * (1 - a[3])).join(',') + ')' };
  const lum = c => { const m = rgba(c); return m.slice(0, 3).map(v => { v /= 255; return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4) }).reduce((a, v, i) => a + v * [0.2126, 0.7152, 0.0722][i], 0) };
  const cr = (a, bg) => { const x = lum(a), y = lum(bg); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05) };
  const LOOKS = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];

  // ---------- [header] ----------
  const hdr = {};
  await prof('premium', 'light', 'pt', 'l', 'phone'); await card();
  hdr.large = await J('(function(){var h=scr.querySelector(".hero .w h2"),n=scr.querySelector(".hero .hero__num");return{h2:getComputedStyle(h).fontSize,num:n?getComputedStyle(n).fontFamily:"",nums:scr.querySelectorAll(".hero .hero__eyebrow .hero__num").length,eyebrow:(scr.querySelector(".hero .w small")||{}).className||""}})()');
  hdr.tokLarge = await tok('--ts-size-hero-narrow', 'fontSize'); hdr.tokNum = await tok('--ts-font-numerals', 'fontFamily');
  hdr.drift = await J('(function(){var h=scr.querySelector(".hero"),s=getComputedStyle(h);return{name:s.animationName,iter:s.animationIterationCount,still:h.classList.contains("fx-still")}})()');
  // a real wheel over the phone: the words lift (rise past the scroll) and fade
  const w0 = await J('(function(){var w=scr.querySelector(".hero .w");return{top:w.getBoundingClientRect().top,sc:scr.scrollTop}})()');
  const phb = await (await p.$('#ph')).boundingBox(); phb.w = phb.width; phb.h = phb.height; await p.mouse.move(phb.x + phb.w / 2, phb.y + phb.h / 2); await p.mouse.wheel(0, 220); await W(700);
  hdr.lift = await J(`(function(){var w=scr.querySelector(".hero .w"),r=w.getBoundingClientRect();return{rose:${w0.top}-r.top,sc:scr.scrollTop-${w0.sc},op:+getComputedStyle(w).opacity,tf:getComputedStyle(w).transform}})()`);
  // Calm (the author's motion level) and Reduce Motion (the visitor's): the drift still, the words still under Reduced
  await R('scopeSet("D.app.theme.motion","calm",{at:scopeBarAt()});emit("profileChanged","test");""'); await card();
  hdr.calm = await J('(function(){var h=scr.querySelector(".hero"),s=getComputedStyle(h);return{name:s.animationName,still:h.classList.contains("fx-still"),cls:/ts-motion-calm/.test(ph.className+" "+(ph.closest(".ts-app")||ph).className)}})()');
  await R('scopeSet("D.app.theme.motion","follow",{at:scopeBarAt()});""');
  await prof('premium', 'light', 'pt', 'l', 'reduced'); await card();
  hdr.reduced = await J('(function(){var h=scr.querySelector(".hero"),s=getComputedStyle(h);return{name:s.animationName,still:h.classList.contains("fx-still")}})()');
  await p.mouse.move(phb.x + phb.w / 2, phb.y + phb.h / 2); await p.mouse.wheel(0, 220); await W(700);
  hdr.reducedLift = await J('(function(){var w=scr.querySelector(".hero .w");return{sc:scr.scrollTop,tf:getComputedStyle(w).transform,op:+getComputedStyle(w).opacity}})()');
  // the options by their controls: Title Regular, Scroll depth Off
  await prof('premium', 'light', 'pt', 'l', 'phone');
  hdr.eReg = await edit('header', 'title', 'regular'); await card();
  hdr.regular = await J('getComputedStyle(scr.querySelector(".hero .w h2")).fontSize'); hdr.tokDisplay = await tok('--ts-size-display', 'fontSize');
  hdr.eOff = await edit('header', 'depth', 'none'); await card();
  await p.mouse.move(phb.x + phb.w / 2, phb.y + phb.h / 2); await p.mouse.wheel(0, 220); await W(700);
  hdr.off = await J('(function(){var w=scr.querySelector(".hero .w");return{sc:scr.scrollTop,tf:getComputedStyle(w).transform,op:+getComputedStyle(w).opacity}})()');
  await R('D.card.blockDefs.header.o.title="large";D.card.blockDefs.header.o.depth="lift";""');
  // the demo card: no item for the Header under the hero
  await demo(); hdr.item = await J(`!!scr.querySelector('[data-ref="b:${await bid('header')}"]')`);
  ok('[header] the title on the hero size (Large) and the display size (Regular, its control); the eyebrow\'s digits on the numerals face; the drift plays with motion on, still under Calm and Reduce Motion; a real wheel lifts the words away (they rise and fade), never under Reduce Motion nor with Scroll depth Off (its control); no empty item on the demo card',
    hdr.large.h2 === hdr.tokLarge && hdr.large.nums >= 2 && fam(hdr.large.num) === fam(hdr.tokNum) && /ts-type--eyebrow/.test(hdr.large.eyebrow) &&
    /^hero(pan|zoom)$/.test(hdr.drift.name) && hdr.drift.iter === 'infinite' && !hdr.drift.still &&
    hdr.lift.sc > 100 && hdr.lift.rose > hdr.lift.sc + 10 && hdr.lift.op < 0.95 && /matrix/.test(hdr.lift.tf) &&
    hdr.calm.cls && hdr.calm.still && hdr.calm.name === 'none' && hdr.reduced.still && hdr.reduced.name === 'none' &&
    hdr.reducedLift.sc > 100 && hdr.reducedLift.tf === 'none' && hdr.reducedLift.op === 1 &&
    hdr.eReg && hdr.regular === hdr.tokDisplay && hdr.regular !== hdr.tokLarge && hdr.eOff && hdr.off.sc > 100 && hdr.off.tf === 'none' && hdr.off.op === 1 && !hdr.item, hdr);
  tsec('header');

  // ---------- [inline] ----------
  const inl = {};
  // samples the flip over its turn (in the page, each frame): its .in2's scale X, a 3D matrix seen, and when the back became visible
  const sampleTurn = sel => p.evaluate(s => new Promise(res => { const f = document.querySelector(s), t0 = performance.now(), out = { minX: 9, m3d: false, swapAt: -1, minAt: -1, bcOp: [] };
    (function tick() { const t = performance.now() - t0, tf = getComputedStyle(f.querySelector('.in2')).transform, bc = getComputedStyle(f.querySelector('.bc'));
      if (/matrix3d/.test(tf)) out.m3d = true; const m = tf.match(/matrix\(([^,]+)/); const sx = m ? Math.abs(+m[1]) : 1; if (sx < out.minX) { out.minX = sx; out.minAt = Math.round(t) }
      if (out.swapAt < 0 && bc.visibility === 'visible' && +bc.opacity > 0.5) out.swapAt = Math.round(t); out.bcOp.push(+(+bc.opacity).toFixed(2));
      if (t < 1400) requestAnimationFrame(tick); else { out.bcOp = [...new Set(out.bcOp)].slice(0, 12); res(out) } })() }), sel);
  await prof('premium', 'light', 'pt', 'l', 'phone'); await demo(); const fl = await at('inline', '.flip');
  inl.front = await J(`(function(){var f=ph.querySelector('${fl}'),c=f.querySelector(".fc .flip__cue"),fc=f.querySelector(".fc"),bc=f.querySelector(".bc");return{cue:c?c.textContent.trim():"",icon:!!(c&&c.querySelector("svg.ts-icon")),want:TXT("fun_fact_hint"),ink:c?getComputedStyle(c).color:"",plate:getComputedStyle(fc).backgroundColor,ground:getComputedStyle(scr).backgroundColor,back:getComputedStyle(bc).backgroundColor,backEdge:getComputedStyle(bc).borderTopWidth,persp:getComputedStyle(f).perspective,pressed:f.getAttribute("aria-pressed"),cls:f.className}})()`);
  let s1 = sampleTurn('#ph ' + fl); await click(fl); inl.turn = await s1;
  // the faces swap at the turn's middle: their visibility's delay is half the turn (read from the styles: the frames' timing varies)
  inl.mid = await J(`(function(){var f=ph.querySelector('${fl}'),ms=function(v){return parseFloat(v)*(/ms$/.test(v)?1:1000)};f.classList.remove("on");f.classList.add("on");var a=getComputedStyle(f.querySelector(".in2")),b=getComputedStyle(f.querySelector(".bc"));return{dur:ms(a.animationDuration),delay:ms(b.transitionDelay),name:a.animationName}})()`);
  inl.after = await J(`(function(){var f=ph.querySelector('${fl}');return{pressed:f.getAttribute("aria-pressed"),fc:getComputedStyle(f.querySelector(".fc")).visibility,bc:getComputedStyle(f.querySelector(".bc")).visibility}})()`);
  s1 = sampleTurn('#ph ' + fl); await click(fl); inl.back = await s1;
  inl.again = await J(`(function(){var f=ph.querySelector('${fl}');return{pressed:f.getAttribute("aria-pressed"),fc:getComputedStyle(f.querySelector(".fc")).visibility}})()`);
  // Cross-fade: its control on the Flip Card style (the style picked by a real click on its thumbnail)
  await openEd(['n:4.3', 's3', 's3e', 'eg:Text', 'el:callout']);
  const thumb = p.locator('#ed [data-fo="el:callout"] :text("Flip Card")').first(); inl.picked = !!(await thumb.count()); if (inl.picked) { await thumb.scrollIntoViewIfNeeded(); await thumb.click(); await W(500) }
  const fade = p.locator('#ed [data-fo="el:callout"] [data-set$="turn"][data-v="fade"]').first(); inl.eFade = !!(await fade.count()); if (inl.eFade) { await fade.scrollIntoViewIfNeeded(); await fade.click(); await W(500) }
  await demo(); const fl2 = await at('inline', '.flip'); inl.fadeCls = await R(`ph.querySelector('${fl2}').className`);
  s1 = sampleTurn('#ph ' + fl2); await click(fl2); inl.fade = await s1;
  await R('D.blocks.styles.callout.forEach(function(s){s.o.turn="scale"});""');
  // Reduce Motion: the faces fade, nothing scales
  await prof('premium', 'light', 'pt', 'l', 'reduced'); await demo(); const fl3 = await at('inline', '.flip');
  s1 = sampleTurn('#ph ' + fl3); await click(fl3); inl.reduced = await s1;
  ok('[inline] the Fun Fact: the cue on the front (the turn icon and its hint, 4.5:1 on its plate), the back on its own plate; a real click turns it by scale X (below 0.3 at the middle, no 3D, no perspective), the faces swapped at the middle, aria-pressed; it turns back; Cross-fade (its control) and Reduce Motion fade the faces, nothing scales',
    inl.front.cue === inl.front.want && inl.front.icon && cr(inl.front.ink, over(inl.front.plate, inl.front.ground)) >= 4.5 && inl.front.back !== inl.front.plate && inl.front.backEdge !== '0px' && inl.front.persp === 'none' && inl.front.pressed === 'false' && /flip--scale/.test(inl.front.cls) &&
    inl.turn.minX < 0.3 && !inl.turn.m3d && inl.turn.swapAt > 0 && inl.turn.swapAt >= inl.turn.minAt - 50 && inl.mid.name === 'flipturn' && inl.mid.dur > 0 && Math.abs(inl.mid.delay * 2 - inl.mid.dur) <= 1 && inl.after.pressed === 'true' && inl.after.fc === 'hidden' && inl.after.bc === 'visible' &&
    inl.back.minX < 0.3 && !inl.back.m3d && inl.again.pressed === 'false' && inl.again.fc === 'visible' &&
    inl.picked && inl.eFade && /flip--fade/.test(inl.fadeCls) && inl.fade.minX > 0.95 && inl.fade.bcOp.some(o => o > 0.05 && o < 0.95) && inl.fade.swapAt > 0 &&
    inl.reduced.minX > 0.95 && !inl.reduced.m3d && inl.reduced.swapAt >= 0, inl);
  tsec('inline');

  // ---------- [story] ----------
  // the visitor left the story half read (P6.5: Continue reading shows for a story left half read; test12i [story] reads it by real scrolls)
  const sto = {}; const half = () => R('P.storyRead={};P.storyRead[ui.m&&ui.m.poi||"painting"]=0.5;""');
  for (const lang of ['en', 'pt']) {
    await prof('premium', 'light', lang, 'l'); await half(); await demo(); const s = await at('story');
    sto[lang] = await J(`(function(){var e=ph.querySelector('${s}'),bp=e.querySelector(".bprev"),btn=bp.querySelectorAll(":scope > .resume .ts-btn");return{n:btn.length,words:btn[0]?btn[0].textContent.trim():"",want:TXT("story_resume")+" · "+fmt(TXT("story_resume_left"),storyMinsLeft(LAB.demoCard.filter(function(x){return x.kind==="story"})[0])),orow:bp.querySelectorAll(":scope > .ts-openrow").length,go:btn[0]?btn[0].getAttribute("data-go"):""}})()`);
  }
  sto.nobr = [];
  for (const [st, md] of LOOKS) { await prof(st, md, 'pt', 'l'); await half(); await demo(); const s = await at('story');
    sto.nobr.push(await J(`(function(){var n=ph.querySelector('${s} h3 .ts-type--nobr');return n?{t:n.textContent,lines:n.getClientRects().length}:null})()`)) }
  await prof('premium', 'light', 'pt', 'l'); await half(); await demo(); const s2 = await at('story');
  sto.open = await click(`${s2} .resume .ts-btn`); sto.view = await R('ui.view');
  sto.eOff = await edit('story', 'resume', 'false'); await demo(); const s3 = await at('story');
  sto.off = await J(`(function(){var bp=ph.querySelector('${s3} .bprev');return{pill:bp.querySelectorAll(".resume .ts-btn").length,orow:bp.querySelectorAll(":scope > .ts-openrow").length}})()`);
  await R('D.card.blockDefs.story.o.resume="true";""');
  ok('[story] one row: the Button "Continue reading · N min left" (EN and PT), no Open Row while it shows; a real click opens the story; "beira-rio" on one line in the four looks (PT, text L); Continue reading Off (its control) brings the Open Row back',
    ['en', 'pt'].every(l => sto[l].n === 1 && sto[l].words === sto[l].want && sto[l].orow === 0 && sto[l].go === 'story') && /min left$/.test(sto.en.words) && /^Continuar a ler · faltam \d+ min$/.test(sto.pt.words) &&
    sto.nobr.every(x => x && /beira.rio/.test(x.t) && x.lines === 1) && sto.open && sto.view === 'story' && sto.eOff && sto.off.pill === 0 && sto.off.orow === 1, sto);
  tsec('story');

  // ---------- [facts] ----------
  const fct = [];
  for (const [st, md] of LOOKS) { await prof(st, md, 'pt', 'l'); await demo(); const s = await at('quick_facts');
    fct.push(Object.assign({ look: st + '_' + md }, await J(`(function(){var q=ph.querySelector('${s} .qf'),vs=[].slice.call(q.querySelectorAll("b")),ls=[].slice.call(q.querySelectorAll("small"));
      return{rows:q.classList.contains("qf--rows"),vals:vs.map(function(v){var lh=parseFloat(getComputedStyle(v).lineHeight)||parseFloat(getComputedStyle(v).fontSize)*1.3;return{t:v.textContent,lines:Math.round(v.getBoundingClientRect().height/lh)}}),
        ends:vs.map(function(v){return Math.round(v.getBoundingClientRect().right)}),starts:ls.map(function(l){return Math.round(l.getBoundingClientRect().left)}),face:getComputedStyle(vs[0]).fontFamily}})()`))) }
  const tokDisp = await tok('--ts-font-display', 'fontFamily');
  const eGrid = await edit('quick_facts', 'look', 'grid'); await demo(); const sg = await at('quick_facts');
  const grid = await J(`(function(){var q=ph.querySelector('${sg} .qf');return{rows:q.classList.contains("qf--rows"),cols:getComputedStyle(q).gridTemplateColumns.split(" ").length}})()`);
  await R('D.card.blockDefs.quick_facts.o.look="rows";""');
  ok('[facts] Rows (the default), PT at text L in the four looks: every value on one line ("1 de novembro de 1755"), the values\' ends and the labels\' starts lined up, in the display face; Grid (its control) draws two columns',
    fct.every(f => f.rows && f.vals.length >= 2 && f.vals.every(v => v.lines === 1) && f.vals.some(v => /1 de novembro de 1755/.test(v.t)) && Math.max(...f.ends) - Math.min(...f.ends) <= 1 && Math.max(...f.starts) - Math.min(...f.starts) <= 1) &&
    fam(fct[fct.length - 1].face) === fam(tokDisp) && eGrid && !grid.rows && grid.cols === 2, { fct, grid, tokDisp });
  tsec('facts');

  // ---------- [actions] ----------
  const act = [];
  for (const lang of ['en', 'pt']) for (const [st, md] of LOOKS) { await prof(st, md, lang, 'l'); await demo(); const s = await at('actions');
    act.push(Object.assign({ look: lang + '_' + st + '_' + md }, await J(`(function(){var a=ph.querySelector('${s} .apills'),bs=[].slice.call(a.children),aw=a.getBoundingClientRect().width;
      return{n:bs.length,comp:bs.every(function(x){return x.classList.contains("ts-btn")}),main:bs[0].classList.contains("ts-btn--main"),quiet:bs.slice(1).every(function(x){return x.classList.contains("ts-btn--tonal")}),
        mainW:Math.round(bs[0].getBoundingClientRect().width/aw*100),tops:bs.map(function(x){return Math.round(x.getBoundingClientRect().top)}),
        oneLine:bs.map(function(x){var w=x.querySelector("span:last-child"),fs=parseFloat(getComputedStyle(w).fontSize);return w.getBoundingClientRect().height<fs*1.6}),words:bs.map(function(x){return x.textContent.trim()})}})()`))) }
  const eCirc = await edit('actions', 'look', 'circles'); await demo(); const sc = await at('actions');
  const circ = await J(`(function(){var a=ph.querySelector('${sc} .acirc'),bs=a?a.querySelectorAll(".ts-ibtn"):[];return{n:bs.length,labels:[].filter.call(bs,function(x){return!!x.querySelector(".ts-ibtn__label")}).length,main:bs[0]?bs[0].classList.contains("ts-ibtn--main"):false}})()`);
  await R('D.card.blockDefs.actions.o.look="pills";""');
  ok('[actions] one main button across the block, the quiet ones (tonal) side by side on one row, each on one line ("Share" never alone), EN and PT at text L in the four looks, all the Button component; Circles (its control) the Icon button with its words',
    act.every(a => a.n === 3 && a.comp && a.main && a.quiet && a.mainW >= 99 && a.tops[1] === a.tops[2] && a.tops[1] > a.tops[0] && a.oneLine.every(Boolean)) &&
    act.some(a => a.words[2] === 'Share') && act.some(a => a.words[2] === 'Partilhar') && eCirc && circ.n === 3 && circ.labels === 3 && circ.main, { act, circ });
  tsec('actions');

  // ---------- [names] the ride-alongs ----------
  const EN = ['Ribeira Palace', 'Lisbon Cathedral', "St George's Castle", 'Ajuda Palace', 'Necessidades Palace', 'The Camera'];
  const nm = {};
  await prof('premium', 'light', 'pt', 'l');
  for (const [k, s] of Object.entries({ scale: 'D.card.blockDefs.compare_points.o.look="scale";', ring: 'D.card.blockDefs.compare_points.o.look="ring";', next: 'D.card.blockDefs.related.o.look="next";', neighbours: 'D.card.blockDefs.wall_locator.o.look="neighbours";' })) {
    await R(s + '""'); await demo(); const txt = await R('scr.innerText'); nm[k] = EN.filter(w => txt.indexOf(w) >= 0);
    // Compare reads world/places.js (P6.5): the palace and the domed church, by their PT names
    const want = { scale: 'Paço da Ribeira', ring: 'Igreja da cúpula', next: '', neighbours: '' }[k]; if (want) nm[k + 'Pt'] = txt.indexOf(want) >= 0;
  }
  await R('D.card.blockDefs.compare_points.o.look="scale";D.card.blockDefs.related.o.look="strip";D.card.blockDefs.wall_locator.o.look="strip";""');
  await demo(); const sr = await at('related'); nm.strip = EN.filter(w => 0); nm.stripTxt = await R(`ph.querySelector('${sr}').innerText`); nm.strip = EN.filter(w => nm.stripTxt.indexOf(w) >= 0);
  await R('ui.pageKind="compare_points";goScreen("kpage");renderPhone(false);""'); await W(300); const pg = await R('scr.innerText'); nm.page = EN.filter(w => pg.indexOf(w) >= 0);
  // Compare in Playful dark, motion on: at full strength once its entrance has played
  await prof('playful', 'dark', 'pt', 'l', 'phone'); await demo(); const scp = await at('compare_points'); await W(1600);
  nm.strength = await J(`(function(){var e=ph.querySelector('${scp} .cond__name'),o=1;for(var x=e;x&&x!==scr;x=x.parentElement)o*=+getComputedStyle(x).opacity;return{op:o,ink:getComputedStyle(e).color,bg:getComputedStyle(scr).backgroundColor}})()`);
  ok('[names] PT: no English place name in Compare (Scale, Ring), Related (Strip, Next along the wall), the Wall Locator\'s Neighbours and the Compare page; Compare in Playful dark, motion on, at full strength once its entrance has played',
    ['scale', 'ring', 'next', 'neighbours', 'strip', 'page'].every(k => nm[k].length === 0) && nm.scalePt && nm.ringPt && /Igreja das duas torres|Colina do castelo/.test(nm.stripTxt) && nm.strength.op === 1, nm);
  tsec('names');

  ok('no page error', errs.length === 0, errs.slice(0, 4));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
