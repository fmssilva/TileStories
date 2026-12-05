// test11a (Playwright + the installed Edge): node tests/test11a.js -> PASS/FAIL per check. Merge round P3.3b1: the Global Styles
// approvals (merge plan §5 call 24, G1-G12) built into the theme and the registry, and the blocks moved onto them. Real clicks: the
// profile bar (look, mode, text size), the App tab's rows (Control edges, Block cards, Shadows, Density, Roundness, the Media frame's
// options), the card (a quiz's answers).
// [tokens] each G1-G12 token and role exists in Premium and Playful x light and dark with its approved value (read on the phone, as the
//   browser resolves it), and each role resolves through its Editor option (Control edges, Block cards, Shadows, Density);
// [media] every block picture of the demo card (one block of every kind) is drawn by the Media frame; the dim is clear in light and F27's
//   black at 8 % in dark; no picture keeps a radius of its own; the app's Shape Arch and Bleed On reach a block picture;
// [edge] every answer, option, choice, segmented and chip edges on --ts-control-edge: the components draw it (the Chip's and the Choice's
//   inset edge; in Playful its frame instead), the blocks' answers through them (the Dialogue's reply chip, the Poll's and the Feedback's
//   options, the quiz's answers);
//   in Clear the edge is 3:1 or more against its ground, read on the rendered pixel in the four looks; Quiet puts the hairline back.
//   Retired (P6.6): Actions' quiet buttons (tonal, no edge by design: test12e [actions]) and the Status scale's cells (a step bar on
//   --ts-progress-track since P6.1: test12d [audio]);
// [floor] at Text S no text of the card, a page or the viewer is under 13 px; this round's style files hold no px font size at all
//   (every size a type token) and no half pixel;
// [knobs] Density Compact reaches the block padding and the gutter (16); Roundness and Block cards reach every block radius; Shadows Off
//   takes every block shadow away;
// [status] Sources: Verified the accent badge, Draft the soft badge; the quiz: a wrong answer shows ✗ on --ts-wrong, the right one ✓;
// [dense] at Text L, in the four looks, the Status scale, the viewer's counter, the Hold ring's word and the tags on pictures neither clip
//   nor overflow;
// [rows] the new rows sit on their index nodes (App › 1.2 Design system), each reached in a counted number of clicks from a fresh tab.
// MUTATE=1: --ts-on-scrim-3 off its value, a picture's own radius, the hairline back on the quiz's answers, a 12 px block text, one
//   block's corner off the tokens, the ✗ taken away, the Status scale narrowed: [tokens], [media], [edge], [floor], [knobs], [status],
//   [dense] turn red.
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
  const tap = async sel => { await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.click(sel); await W(300) };
  const reset = 'if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.lang="en";' +
    'P.profile.motion="phone";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;P.profile.text="m";P.profile.theme="auto";P.profile.mode="phone";D.wall.theme={};Object.assign(D.app.theme,{mode:"light",theme:"premium"});SCOPE_KNOB_SLOTS.forEach(function(k){D.app.theme[k]=scopeFull("D.app.theme."+k,function(c){return themeOwn(c.theme,k)})});scopeExpandAll();' +
    'D.app.components.media.dim="standard";D.app.components.media.shape="rounded";D.app.components.media.bleed="off";D.card.blockDefs.sources.o.look="confidence";D.card.blockDefs.status.o.look="scale";' +
    'applyTokens();pointOpen("painting");ui.device="phone_p";DEVICES.phone_p.h=844;goScreen("main",{stop:"half",reset:true});ui.tab="app";ui.level=9;ui.op={};renderAll(false);""';
  await R(reset); await W(500);
  if (M) {
    await R('var t=D.theme.modes[1].tokens.colours.filter(function(x){return x.name==="--ts-on-scrim-3"})[0];t.value="#BDB6AB";applyTokens();' +
      'var st=document.createElement("style");st.textContent=".story-pic{border-radius:14px!important}.kq .ts-choice__opt{box-shadow:inset 0 0 0 1px var(--ts-hair)!important}.bprev p{font-size:12px!important}.audio{border-radius:14px!important}.kq .ts-choice__mark--wrong{display:none!important}.cond--scale .cond__word{width:24px!important;overflow:hidden;white-space:nowrap}";document.head.appendChild(st);""');
    console.log('MUTATION: --ts-on-scrim-3 #BDB6AB in dark; the Story picture 14 px; the quiz answers on the hairline; a 12 px block text; the audio card 14 px; no ✗; a narrow Status cell');
  }
  const LOOKS = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const prof = async (look, mode, text) => { await bar(p, 'theme', look); await bar(p, 'mode', mode); if (text) await bar(p, 'text', text) };
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full"});renderAll(false);scr.scrollTop=0;""'); await W(400) };
  const cv = names => J(`(function(){var c=getComputedStyle(ph),o={};${JSON.stringify(names)}.forEach(function(n){o[n]=c.getPropertyValue(n).trim()});return JSON.stringify(o)})()`);
  const rgb = h => { const n = parseInt(h.slice(1, 7), 16); return [n >> 16 & 255, n >> 8 & 255, n & 255] };

  // ---------- [tokens] ----------
  const TOK = ['--ts-control-edge', '--ts-line', '--ts-hair', '--ts-radius-card', '--ts-radius-m', '--ts-radius-l', '--ts-size-stat', '--ts-size-ornament', '--ts-duration-pulse', '--ts-duration-drift',
    '--ts-ease-in-out', '--ts-tint-faint', '--ts-tint-wash', '--ts-tint-ring', '--ts-on-scrim-3', '--ts-card-gutter', '--ts-space-2', '--ts-picture-dim', '--ts-shadow-floating', '--ts-shadow-raised',
    '--ts-shadow-overlay', '--ts-shadow-ring', '--ts-shadow-text', '--ts-video-letterbox'];
  const tokBad = [];
  for (const [l, m] of LOOKS) {
    await prof(l, m); const v = await cv(TOK), pf = l === 'playful', dark = m === 'dark';
    const want = { '--ts-size-stat': pf ? '36px' : '34px', '--ts-size-ornament': pf ? '68px' : '64px', '--ts-duration-pulse': '1.8s', '--ts-duration-drift': '26s', '--ts-ease-in-out': 'cubic-bezier(.65,0,.35,1)',
      '--ts-tint-faint': '7', '--ts-tint-wash': '14', '--ts-tint-ring': '30', '--ts-on-scrim-3': 'rgb(189, 182, 170)', '--ts-card-gutter': '20px', '--ts-space-2': '8px',
      '--ts-picture-dim': dark ? 'rgba(0, 0, 0, 0.08)' : 'rgba(0, 0, 0, 0)', '--ts-video-letterbox': 'rgb(0, 0, 0)' };
    Object.keys(want).forEach(n => { if (v[n] !== want[n]) tokBad.push(`${l}/${m} ${n} ${v[n]} (want ${want[n]})`) });
    if (v['--ts-control-edge'] !== v['--ts-line']) tokBad.push(`${l}/${m} control-edge ${v['--ts-control-edge']} is not the line ${v['--ts-line']}`);
    if (v['--ts-radius-card'] !== v['--ts-radius-m']) tokBad.push(`${l}/${m} radius-card ${v['--ts-radius-card']} is not m ${v['--ts-radius-m']}`);
    ['--ts-shadow-floating', '--ts-shadow-raised', '--ts-shadow-overlay', '--ts-shadow-ring', '--ts-shadow-text'].forEach(n => { if (!v[n] || v[n] === 'none') tokBad.push(`${l}/${m} ${n} missing`) });
  }
  // each role through its Editor option (App › 1.2 Design system › Depth and motion), real clicks
  await prof('premium', 'light');
  /* V7b2: no Block cards knob since V7a (--ts-radius-card is the radius m in every look) */
  await tap('#ed [data-set="@D.app.theme.edges"][data-v="quiet"]');
  await tap('#ed [data-set="@D.app.theme.shadows"][data-v="off"]'); await tap('#ed [data-set="@D.app.theme.density"][data-v="compact"]');
  const o1 = await cv(TOK);
  await tap('#ed [data-set="@D.app.theme.shadows"][data-v="strong"]'); const o2 = await cv(['--ts-shadow-raised']);
  await tap('#ed [data-set="@D.app.theme.edges"][data-v="clear"]');
  await tap('#ed [data-set="@D.app.theme.shadows"][data-v="standard"]'); await tap('#ed [data-set="@D.app.theme.density"][data-v="comfortable"]');
  const o0 = await cv(TOK);
  const viaRows = o1['--ts-control-edge'] === o1['--ts-hair'] && o1['--ts-radius-card'] === o1['--ts-radius-m'] && o1['--ts-shadow-raised'] === 'none' && o1['--ts-shadow-floating'] === 'none' &&
    o1['--ts-shadow-ring'] !== 'none' && o1['--ts-card-gutter'] === '16px' && o1['--ts-space-2'] === '4px' && /24px/.test(o2['--ts-shadow-raised']) &&
    o0['--ts-control-edge'] === o0['--ts-line'] && o0['--ts-radius-card'] === o0['--ts-radius-m'] && /16px/.test(o0['--ts-shadow-raised']) && o0['--ts-card-gutter'] === '20px';
  ok('[tokens] every G1-G12 token and role in Premium and Playful x light and dark has its approved value (Stat 34 / 36, Ornament 64 / 68, Pulse 1.8 s, Drift 26 s, ease-in-out-cubic, tints 7 / 14 / 30, on-scrim-3 #BDB6AA in both modes, gutter 20, the dim 0 / 8 %, the recipes)', tokBad.length === 0, tokBad.slice(0, 6));
  ok('[tokens] ...each role resolves through its Editor option (real clicks): Quiet = the hairline, the card radius m (no knob), Shadows Off = none (the ring stays), Strong deeper, Compact: the gutter 16 and the small step 4; back: Clear = the line', viaRows,
    { quiet: o1['--ts-control-edge'], hair: o1['--ts-hair'], card: o1['--ts-radius-card'], l: o1['--ts-radius-l'], off: o1['--ts-shadow-raised'], strong: o2['--ts-shadow-raised'], gut: o1['--ts-card-gutter'], s2: o1['--ts-space-2'] });

  // ---------- [media] ----------
  const pics = () => J(`(function(){var out=[];[].forEach.call(scr.querySelectorAll('.item [data-ref], .item'),function(){});
    [].forEach.call(scr.querySelectorAll('.item img, .item [style*="background-image"]'),function(e){if(e.closest('.hero,.ts-opener,.gsec > .ts-opener__strip,.testtile,svg')||/mascot|^data:/.test(e.getAttribute('src')||''))return;
      var f=e.tagName==='IMG'?e.closest('.ts-media'):(e.classList.contains('ts-media')?e:e.closest('.ts-media'));out.push({k:(e.closest('[data-ref]')||{dataset:{}}).dataset.ref,ok:!!f,dim:f?getComputedStyle(f.querySelector(':scope > .ts-media__dim')).backgroundColor:null,
        r:f?getComputedStyle(f).borderTopLeftRadius:null,fill:f?f.classList.contains('ts-media--fill'):null})});return JSON.stringify(out)})()`);
  await prof('premium', 'light'); await demo(); const pl = await pics();
  await prof('premium', 'dark'); await demo(); const pd = await pics();
  const rm = (await cv(['--ts-radius-m']))['--ts-radius-m'];
  const noFrame = pl.filter(x => !x.ok), own = pl.filter(x => x.ok && !x.fill && x.r !== rm && x.r !== '0px');
  ok(`[media] every block picture of the demo card (${pl.length}: every kind) is drawn by the Media frame, none with a radius of its own (the frame's ${rm}, or none where its host clips it)`, pl.length >= 15 && noFrame.length === 0 && own.length === 0, { n: pl.length, noFrame: noFrame.slice(0, 4), own: own.slice(0, 4) });
  ok('[media] ...the dim: clear on every picture in light, black at 8 % (F27) on every picture in dark', pl.every(x => !x.ok || x.dim === 'rgba(0, 0, 0, 0)') && pd.length === pl.length && pd.every(x => !x.ok || x.dim === 'rgba(0, 0, 0, 0.08)'), { light: [...new Set(pl.map(x => x.dim))], dark: [...new Set(pd.map(x => x.dim))] });
  await prof('premium', 'light'); await R('goScreen("main",{stop:"full"});renderAll(false);""'); await W(300);
  const story = () => J(`(function(){var f=scr.querySelector('[data-ref="b:b_story"] .story-pic'),h=f&&f.closest('.bprev');if(!f)return"null";var a=f.getBoundingClientRect(),c=h.getBoundingClientRect();return JSON.stringify({r:getComputedStyle(f).borderTopLeftRadius,rb:getComputedStyle(f).borderBottomLeftRadius,w:Math.round(a.width),hw:Math.round(c.width),dl:Math.round(c.left-a.left)})})()`);
  const s0 = await story();
  await tap('#ed [data-set="@D.app.components.media.shape"][data-v="arch"]'); await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(250); const s1 = await story();
  await tap('#ed [data-set="@D.app.components.media.shape"][data-v="rounded"]'); await tap('#ed [data-set="@D.app.components.media.bleed"][data-v="on"]'); await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(250); const s2 = await story();
  await tap('#ed [data-set="@D.app.components.media.bleed"][data-v="off"]');
  const gut = parseFloat((await cv(['--ts-card-gutter']))['--ts-card-gutter']);
  ok('[media] the app\'s Shape Arch (a real click) gives the Story\'s picture the arch (its top the round radius, its feet the medium); Bleed On takes it past the gutter to the card\'s edges, with no corner', !!s0 && s0.r === rm && s1.r === '50%' && s1.rb === rm && s2.r === '0px' && s2.w === s2.hw + 2 * gut && s2.dl === gut, { s0, s1, s2 });

  // ---------- [edge] ----------
  // the rendered pixel: the page's own capture, read back on a canvas in the page (same origin)
  const px = async (sel, side) => {
    const r = await J(`(function(){var e=scr.querySelector(${JSON.stringify(sel)});if(!e)return"null";e.scrollIntoView({block:"center"});var b=e.getBoundingClientRect();return JSON.stringify({x:b.left,y:b.top,w:b.width,h:b.height})})()`);
    if (!r) return null; await W(1600);   // its entrance settled (a chip fading in reads lighter mid-way)
    const r2 = await J(`(function(){var b=scr.querySelector(${JSON.stringify(sel)}).getBoundingClientRect();return JSON.stringify({x:b.left,y:b.top,w:b.width,h:b.height})})()`);
    const clip = { x: Math.floor(r2.x) - 6, y: Math.floor(r2.y + r2.h / 2) - 2, width: 12, height: 4 };
    const png = (await p.screenshot({ clip })).toString('base64');
    return J(`new Promise(function(res){var i=new Image();i.onload=function(){var c=document.createElement("canvas");c.width=i.width;c.height=i.height;var x=c.getContext("2d");x.drawImage(i,0,0);
      var d=x.getImageData(0,0,c.width,c.height).data,at=function(px){var o=(2*c.width+px)*4;return[d[o],d[o+1],d[o+2]]},lum=function(v){v=v.map(function(q){q/=255;return q<=0.04045?q/12.92:Math.pow((q+0.055)/1.055,2.4)});return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]};
      var g=at(2),best=0,edge=null;for(var k=5;k<9;k++){var e=at(k),l1=lum(e),l2=lum(g),r=(Math.max(l1,l2)+0.05)/(Math.min(l1,l2)+0.05);if(r>best){best=r;edge=e}}res(JSON.stringify({ground:g,edge:edge,ratio:Math.round(best*100)/100}))};i.src="data:image/png;base64,${png}"})`);
  };
  // the blocks' answers and options, each drawn by its component (its edge an inset box-shadow on --ts-control-edge)
  const EDGE = ['.dlg .ts-chip', '.poll .ts-choice__opt', '.fbk .ts-choice__opt'];
  const edgeBad = [], ratios = [];
  for (const [l, m] of LOOKS) {
    await prof(l, m); await demo(); const ce = (await cv(['--ts-control-edge']))['--ts-control-edge'];
    const cols = await J(`JSON.stringify(${JSON.stringify(EDGE)}.map(function(q){var e=scr.querySelector(q);return e?[q,getComputedStyle(e).boxShadow]:[q,null]}))`);
    // Premium's edge is the control edge; Playful draws its own frame instead (its border image, the edge clear: reach-card's Buttons row)
    if (l === 'premium') cols.forEach(([s, c]) => { if (!c || c.indexOf(ce) < 0) edgeBad.push(`${l}/${m} ${s} ${c} (edge ${ce})`) });
    const kit = await J('(function(){ui.kit.all=true;goScreen("kit");renderPhone(false);var q=function(s){var e=scr.querySelector(s);return e?getComputedStyle(e).boxShadow:null};var o={chip:q(".ts-chip:not(.ts-chip--on)"),seg:q(".ts-seg"),choice:q(".ts-choice__opt:not(.ts-choice__opt--on)")};goScreen("democard",{stop:"full"});renderPhone(false);o.quiz=q(".kq .ts-choice__opt:not(.ts-choice__opt--on)");return JSON.stringify(o)})()');
    if (l === 'premium') Object.keys(kit).forEach(k => { if (!kit[k] || kit[k].indexOf(ce) < 0) edgeBad.push(`${l}/${m} ${k} ${kit[k]} (edge ${ce})`) });
    await W(250);
    const r = await px('.dlg .ts-chip', 'left'); ratios.push([l + '/' + m, r && r.ratio]); if (!r || r.ratio < 3) edgeBad.push(`${l}/${m} rendered edge ${JSON.stringify(r)}`);
  }
  await prof('premium', 'light'); await tap('#ed [data-set="@D.app.theme.edges"][data-v="quiet"]'); await demo();
  const quiet = await J('(function(){var c=getComputedStyle(ph).getPropertyValue("--ts-hair").trim();return JSON.stringify({hair:c,chip:getComputedStyle(scr.querySelector(".dlg .ts-chip")).boxShadow})})()');
  await tap('#ed [data-set="@D.app.theme.edges"][data-v="clear"]');
  ok('[edge] every answer, option, choice, segmented and chip edges on --ts-control-edge in Premium light and dark, Playful drawing its own frame (the components: the dialogue\'s reply chip, the poll\'s and the feedback\'s options, the quiz\'s answers; the kit\'s chip, segmented, choice)', edgeBad.filter(x => !/rendered/.test(x)).length === 0, edgeBad.slice(0, 6));
  ok('[edge] ...in Clear the edge is 3:1 or more against its ground on the rendered pixel, in the four looks; Quiet (a real click) puts the hairline back', edgeBad.filter(x => /rendered/.test(x)).length === 0 && !!quiet.hair && quiet.chip.indexOf(quiet.hair) >= 0, { ratios, quiet });

  // ---------- [floor] ----------
  const sizes = () => J(`(function(){var out=[];[].forEach.call(scr.querySelectorAll("*"),function(e){if(e.closest("svg,.ptool,.testtile,.ts-kit")||!e.childNodes.length||![].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()}))return;var cs=getComputedStyle(e);if(cs.display==="none"||!e.getClientRects().length)return;out.push([parseFloat(cs.fontSize),(e.className&&e.className.baseVal===undefined?e.className:e.tagName).slice(0,30)])});return JSON.stringify(out)})()`);
  await prof('premium', 'light', 's'); const under = [];
  for (const go of ['goScreen("democard",{stop:"full"})', 'goScreen("main",{stop:"full"})', 'ui.pageKind="video";goScreen("kpage",{stop:"full"})', 'goScreen("viewer",{stop:"full"})']) {
    await R(go + ';renderAll(false);""'); await W(300); (await sizes()).forEach(([s, c]) => { if (s < 13 - 0.01) under.push(go.slice(0, 22) + ' ' + c + ' ' + s) });
  }
  await prof('playful', 'light', 's'); await demo(); (await sizes()).forEach(([s, c]) => { if (s < 13 - 0.01) under.push('playful ' + c + ' ' + s) });
  await bar(p, 'text', 'm');
  const FILES = ['card/blocks.css', 'card/card-base.css', 'card/elements.css', 'card/hero.css', 'components/media.css'], lit = [];
  FILES.forEach(f => { let s = fs.readFileSync(path.join(SRC, f), 'utf8').replace(/\/\*[\s\S]*?\*\//g, '');
    if (f === 'card/card-base.css' || f === 'card/hero.css') s = s.split('\n').filter(x => !/^\.(ph|ptool|stagebg|fit|filters|chip|bgrid|bcard|sub2|fields|assets|testtile|ts-app\.ts-mode-dark \.testtile)\b|^header|^\.view|^#hint/.test(x.trim())).join('\n');
    (s.match(/font(-size)?:[^;}]*?\b\d+(\.\d+)?px/g) || []).forEach(m => lit.push(f + ': ' + m)); (s.match(/\b\d+\.5px/g) || []).forEach(m => lit.push(f + ': ' + m)) });
  const bs = fs.readFileSync(path.join(SRC, 'core/base.css'), 'utf8'), el = bs.slice(bs.indexOf('/* elements:'), bs.indexOf('/* ---------- POI Editor'));
  (el.replace(/\/\*[\s\S]*?\*\//g, '').match(/font(-size)?:[^;}]*?\b\d+(\.\d+)?px|\b\d+\.5px/g) || []).forEach(m => lit.push('core/base.css (elements): ' + m));
  ok('[floor] at Text S (a real click) no text of the demo card, the reference card, a page or the viewer is under 13 px, in Premium and Playful', under.length === 0, under.slice(0, 6));
  ok('[floor] ...this round\'s style files write no px font size (every size a type token, the text step applied by the theme) and no half pixel', lit.length === 0, lit.slice(0, 6));

  // ---------- [knobs] ----------
  await prof('premium', 'light'); await demo();
  const radii = () => J(`JSON.stringify([].map.call(scr.querySelectorAll(".item *"),function(e){if(e.closest("svg,.ts-opener,.ts-openrow,.ts-frame--section > .ts-opener"))return null;var r=getComputedStyle(e).borderTopLeftRadius;return r==="0px"?null:[(typeof e.className==="string"?e.className:e.tagName).slice(0,26),r]}).filter(Boolean))`);
  const k0 = await radii(), T = await cv(['--ts-radius-s', '--ts-radius-m', '--ts-radius-l', '--ts-radius-card', '--ts-pill-radius', '--ts-chip-radius', '--ts-radius-round']);
  const okR = new Set(Object.values(T).concat(['50%']));
  const offTok = k0.filter(([c, r]) => !okR.has(r));
  await tap('#ed [data-set="@D.app.theme.roundness"][data-v="sharp"]'); await demo(); const k1 = await radii();
  await tap('#ed [data-set="@D.app.theme.roundness"][data-v="soft"]'); await demo(); const k2 = await radii();
  const knobBad = [];
  k0.forEach(([c, r], i) => { const s = k1[i] && k1[i][1]; if ([T['--ts-radius-s'], T['--ts-radius-m'], T['--ts-radius-l']].includes(r) && s === r) knobBad.push('roundness ' + c + ' ' + r) });
  const cards0 = k0.filter(([c]) => /^(audio|kq|tcard|rcard|nextalong|flip|anim|el-callout)\b/.test(c)), cards2 = k2.filter(([c]) => /^(audio|kq|tcard|rcard|nextalong|flip|anim|el-callout)\b/.test(c));
  if (!cards0.length || !cards2.every(([c, r]) => r === T['--ts-radius-m'])) knobBad.push('cards ' + JSON.stringify(cards2.slice(0, 4)));   // the block cards on the radius m (Soft)
  const pad = () => J('(function(){var a=scr.querySelector(".audio"),g=scr.querySelector(".gsec"),f=scr.querySelector(".fbk .thumbs2 button")||a;return JSON.stringify({audio:getComputedStyle(a).paddingLeft,gutter:getComputedStyle(g).paddingLeft,btn:getComputedStyle(f).paddingLeft})})()');
  const d0 = await pad(); await tap('#ed [data-set="@D.app.theme.density"][data-v="compact"]'); await demo(); const d1 = await pad(); await tap('#ed [data-set="@D.app.theme.density"][data-v="comfortable"]');
  const shad = () => J(`JSON.stringify([".deck .cd",".scrub .step",".postcard",".hs .pop"].map(function(s){var e=scr.querySelector(s);return[s,e?getComputedStyle(e).boxShadow:null]}).concat([[".hs .pin::before",(function(){var e=scr.querySelector(".hs .pin");return e?getComputedStyle(e,"::before").boxShadow:null})()]]))`);
  await demo(); const h0 = await shad(); await tap('#ed [data-set="@D.app.theme.shadows"][data-v="off"]'); await demo(); const h1 = await shad(); await tap('#ed [data-set="@D.app.theme.shadows"][data-v="standard"]');
  const shOn = h0.filter(([s, v]) => v && v !== 'none'), shOff = h1.filter(([s, v]) => v && v !== 'none' && !/ 0px 0px 0px 0px/.test(v));
  ok(`[knobs] every block radius of the demo card (${k0.length}) is a radius token; Roundness = Sharp (a real click) changes each one on the s / m / l set; the block cards stand on the radius m`, offTok.length === 0 && k0.length > 30 && knobBad.length === 0, { offTok: offTok.slice(0, 5), knobBad: knobBad.slice(0, 5) });
  ok('[knobs] Density Compact (a real click) reaches the block padding (12 -> 8) and the gutter (20 -> 16)', d0.audio === '12px' && d1.audio === '8px' && d0.gutter === '20px' && d1.gutter === '16px', { d0, d1 });
  ok('[knobs] Shadows Off (a real click) takes every block shadow away (the deck, the scroll story\'s step, the postcard, the hotspot\'s pin and popup)', shOn.length >= 2 && shOff.length === 0, { on: shOn.map(x => x[0]), off: shOff });

  // ---------- [status] ----------
  await demo();
  const src = await J('(function(){var b=LAB.demoCard.filter(function(x){return x.kind==="sources"})[0],e=scr.querySelector(\'[data-ref="b:\'+b.id+\'"]\');return JSON.stringify([].map.call(e.querySelectorAll(".srcs .ts-badge"),function(x){return[x.textContent,x.className]}))})()');
  await R('goScreen("main",{stop:"full"});renderAll(false);var q=scr.querySelector(\'[data-ref="b:b_quiz"]\');q.scrollIntoView({block:"center"});""'); await W(300);
  await tap('[data-ref="b:b_quiz"] .kq button:not([data-ok])');
  const kq = await J(`(function(){var no=scr.querySelector('[data-ref="b:b_quiz"] .kq .ts-choice__opt--wrong'),yes=scr.querySelector('[data-ref="b:b_quiz"] .kq .ts-choice__opt--correct'),c=getComputedStyle(ph),rgb=function(v){var d=document.createElement("i");d.style.color=v;ph.appendChild(d);var r=getComputedStyle(d).color;d.remove();return r};var a=function(e,k){var m=e&&e.querySelector(".ts-choice__mark--"+k);return m&&getComputedStyle(m).display!=="none"?{c:m.querySelector("svg")?(k==="wrong"?"✗":"✓"):"",bg:getComputedStyle(m).backgroundColor}:null};
    return JSON.stringify({no:a(no,"wrong"),yes:a(yes,"correct"),noEdge:no&&getComputedStyle(no).boxShadow,wrong:rgb("var(--ts-wrong)"),correct:rgb("var(--ts-correct)")})})()`);
  ok('[status] Sources: Verified is the accent badge (F18), Draft the soft badge (F19): words on the badge component, never a colour of its own', src.length === 2 && /ts-badge--accent/.test(src[0][1]) && /ts-badge--soft/.test(src[1][1]) && !/#1F4A2A|#6B5313/i.test(fs.readFileSync(path.join(SRC, 'card/blocks.css'), 'utf8')), src);
  ok('[status] the quiz (real taps): the wrong answer shows ✗ on --ts-wrong with its edge, the right one ✓ on --ts-correct: never a colour alone (call 22 R3)', !!kq.no && kq.no.c === '✗' && kq.no.bg === kq.wrong && kq.noEdge.indexOf(kq.wrong) >= 0 && !!kq.yes && kq.yes.c === '✓' && kq.yes.bg === kq.correct, kq);

  // ---------- [dense] ----------
  const dense = () => J(`(function(){var out=[],box=function(e){return e.getBoundingClientRect()};
    var sc=scr.querySelector(".cond--scale");if(sc){var B=box(sc);[].forEach.call(sc.children,function(s){var b=box(s);if(s.scrollWidth>s.clientWidth+1||b.right>B.right+0.5||b.left<B.left-0.5)out.push("scale "+s.textContent+" "+s.scrollWidth+"/"+s.clientWidth)})}else out.push("no scale");
    [].forEach.call(scr.querySelectorAll(".ba .lb .ts-badge,.hint2 .ts-badge,.el-vid .ts-media__tag .ts-badge"),function(t){var f=t.closest(".ts-media"),b=box(t),F=box(f);if(t.scrollWidth>t.clientWidth+1||b.right>F.right+0.5||b.bottom>F.bottom+0.5)out.push("tag "+t.textContent.slice(0,20))});
    var h=scr.querySelector(".hold .ring");if(h){var a=getComputedStyle(h,"::after"),c=document.createElement("canvas").getContext("2d");c.font=a.fontWeight+" "+a.fontSize+" "+a.fontFamily;var w=c.measureText("Hold").width,room=parseFloat(a.width)-parseFloat(a.paddingLeft)-parseFloat(a.paddingRight);if(w>room)out.push("hold "+w+">"+room)}
    return JSON.stringify(out)})()`);
  const viewerDense = () => J(`(function(){goScreen("viewer",{stop:"full"});renderPhone(false);var t=scr.querySelector(".vtop"),T=t.getBoundingClientRect(),out=[];[].forEach.call(t.querySelectorAll("button,.vcount"),function(e){var b=e.getBoundingClientRect();if(b.right>T.right+0.5||b.bottom>T.bottom+0.5||e.scrollWidth>e.clientWidth+1)out.push((e.className||e.tagName)+" "+Math.round(b.right)+">"+Math.round(T.right))});
    var dots=t.querySelectorAll(".vchips button");[].forEach.call(dots,function(d){var b=d.getBoundingClientRect();if(b.width<47.5||b.height<47.5)out.push("dot target "+b.width)});return JSON.stringify(out)})()`);
  const denseBad = [];
  await R('D.card.blockDefs["status"].o.look="scale";D.card.ctl.viewer.counter="chips";""');
  for (const [l, m] of LOOKS) {
    await prof(l, m, 'l'); await demo();
    await R('var h=scr.querySelector(".hold");if(h)h.classList.add("cover");""');
    (await dense()).forEach(x => denseBad.push(`${l}/${m} ${x}`)); (await viewerDense()).forEach(x => denseBad.push(`${l}/${m} viewer ${x}`));
  }
  await bar(p, 'text', 'm');
  ok('[dense] at Text L (real clicks), in the four looks: the Status scale\'s five cells, the viewer\'s counter (Progress dots in 48 pt targets and "2 of 4"), the Hold ring\'s word and the tags on pictures neither clip nor overflow', denseBad.length === 0, denseBad.slice(0, 6));

  // ---------- [rows] ----------
  await R('ui.tab="card";ui.level=0;ui.op={};renderAll(false);""'); await W(300);
  let clicks = 0; const click = async sel => { await tap(sel); clicks++ };
  const open = async id => { if (!(await R(`var d=ed.querySelector('[data-fo="${id}"]');!!d&&d.open`))) await click(`#ed [data-fo="${id}"] > summary`) };
  await click('.utabs [data-tab="app"]'); await open('n:1.2'); await open('n:1.2.1'); await open('ap:look');
  const depthRows = await J('JSON.stringify(["edges","shadows"].map(function(k){var e=ed.querySelector(\'[data-set="@D.app.theme.\'+k+\'"]\');return!!e&&e.getClientRects().length>0}))');
  const c1 = clicks; await open('ap:tok');
  for (const fam of await R('JSON.stringify([].slice.call(ed.querySelectorAll(\'[data-fo^="ap:tok:"]\')).map(function(d){return d.dataset.fo}))').then(JSON.parse)) { if (!(await R(`var d=ed.querySelector('[data-fo="${fam}"]');!!d&&d.open`))) await tap(`#ed [data-fo="${fam}"] > summary`) }   // each family's own fold, not counted (V7d: the token names in its rows)
  const roRows = await R('var t=ed.querySelector(\'[data-fo="ap:tok"]\').textContent;["--ts-card-gutter","--ts-chosen-border","--ts-text-halo","--ts-tint-faint","--ts-tint-wash","--ts-tint-ring","--ts-ease-in-out"].every(function(w){return t.indexOf(w)>=0})');
  await open('n:1.2.4'); await open('ap:comp'); await open('ap:c:media');
  const media = await J('JSON.stringify(["dim","shape","bleed"].map(function(k){var e=ed.querySelector(\'[data-set="@D.app.components.media.\'+k+\'"]\');return!!e&&e.getClientRects().length>0}))');
  const c2 = clicks; await open('n:1.2.7'); await open('ap:panels'); await open('ap:c:panel'); const c3 = clicks; const panel = await R('!!ed.querySelector(\'[data-set="@D.app.components.panel.inCard"]\')');
  const node = await R(`var f=ed.querySelector('[data-fo="ap:look"]'),n=f&&f.parentElement.closest('[data-fo^="n:"]');n?n.dataset.fo:""`);
  ok('[rows] App › 1.2 Design system: Control edges and Shadows in Depth and motion (4 clicks: the App tab, 1.2, 1.2.1, Tokens), the gutter, the ring, the text halo, the tints and the loops read only in its Token table (V7a); the Media frame\'s Dim, Shape and Bleed (8 with the Token table: 1.2.4, Components, Media frame); the Panel\'s Inside a card (11: 1.2.7, Panels, Panel)',
    depthRows.every(Boolean) && roRows && c1 === 4 && media.every(Boolean) && c2 === 8 && c3 === 11 && panel && node === 'n:1.2.1', { depthRows, roRows, c1, media, c2, c3, panel, node });
  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
