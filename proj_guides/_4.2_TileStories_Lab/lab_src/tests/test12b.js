// Merge P5.3: the Media Library v0 (core/media.js, media/library.js, tools/media_check.js), On tap's second row (world/on-tap.js) and the
// gallery's focus point (media/gallery.js).
// [records] every use names a record by media:<id> and every one resolves (mediaRefs: the card's blocks, story, hero, gallery, every
//          point's card, the wall's terms, the demo samples, the walls' photos); no module reads a file name (no IMG / ASSETS, no "assets/"
//          path outside the records and the look assets); every picture the phone draws on the card is a record's file.
// [label]  every reconstruction on the card shows its Reconstruction label (Before and After's Then picture, the gallery's, the 3D
//          model's frame) and the wall's standing model shows its own, in Premium and Playful, light and dark, each tappable (44 px);
//          a real tap opens How we know with the record's evidence, How sure are we on demand (a real tap), Close (a real tap) closes it;
//          round P10.0: the standing model's label sits centred over its top when that is clear, else takes the wall labels' spot rule
//          (a spot round its box that covers no place's name nor marker), never over the Twin-tower church's name as the phone pans along the palace, and hidden while the model is off the
//          screen.
// [ready]  an unapproved record in a pack shows on Library › 5.1's Ready for visitors line; a real click on its Review › Approved takes
//          it off (one Undo step puts it back); tools/media_check.js warns in the Lab (exit 0) and fails a published build (exit 1),
//          naming the record; the tree's published build refuses exactly the records made for the prototype only (call 117 b: the
//          CC BY-SA photos' records, each named), and with them taken out (a copy) it passes; the copies that prove a rule start from
//          that clean copy, so each fails for its own reason only.
// [still]  a moving record (the model) without a still fails the published build and shows on the Ready line.
// [ontap]  On tap on the Ribeira Palace (round M2): one row of 4 (Guide, About, Media, Save; round V2c), never wrapping, every button inside the
//          phone and 44 px or more, no sideways scroll; Media's chooser (its 4 media) the same.
// [focus]  a real click on a picture on Places › 3.3.7 › the Gallery's foldout (its pictures, since P6.5) sets its focus point (the record's); One at a time crops the picture with
//          that point in view (the portrait print in a landscape frame: the point's place in the frame measured).
// MUTATE=1 (or a list: records, label, ready, still, ontap, focus, spot): a block names a file; the label pass never runs; the check
//   ignores the review state; the check ignores the still; the media flattened into the row; the crop ignores the focus point; the model's label is
//   centred over its top again. Each turns its section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['records', 'label', 'ready', 'still', 'ontap', 'focus', 'spot'] : process.env.MUTATE.split(',')) : [];

  // ---------- [ready] and [still], in Node: the build's own check, on the tree and on copies ----------
  const check = (src, stage) => spawnSync('node', [path.join(LAB, 'tools', 'media_check.js')], { env: Object.assign({}, process.env, { MEDIA_SRC: src, MEDIA_STAGE: stage || '' }), encoding: 'utf8' });
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p53-')), copy = (name, mut) => { fs.mkdirSync(path.join(tmp, name, 'core'), { recursive: true });
    ['state.js', 'media.js'].forEach(f => { let s = fs.readFileSync(path.join(LAB, 'src', 'core', f), 'utf8'); if (f === 'media.js') { if (MUT.includes('ready')) s = s.replace('if(r.review!=="approved")', 'if(false)'); if (MUT.includes('still')) s = s.replace('if(r.moves&&!mediaRec(r.still))', 'if(false)'); if (mut) s = mut(s) } fs.writeFileSync(path.join(tmp, name, 'core', f), s) });
    return path.join(tmp, name) };
  // call 117 b: the tree's published build refuses the records made for the prototype only that a pack holds (the page's own rule,
  // mediaProtoOnly; a record in no pack is never a problem), each named, and nothing else; taken out (a copy), it passes. The other copies start from that clean copy (the check is proven on a copy
  // where the test sets the stand-in model In review itself)
  const vm = require('vm'), cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ph: null, ed: null }; vm.createContext(cx);
  ['state.js', 'media.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(LAB, 'src', 'core', f), 'utf8'), cx));
  // round L1b (the L1 diagnosis): a draft (review "draft") is a prototype-only record too: the published build refuses it by its name
  const proto = vm.runInContext('D.media.filter(function(r){return r.tier!=="none"&&(mediaProtoOnly(r)||r.review==="draft")}).map(function(r){return r.name})', cx);
  const tree = check(path.join(LAB, 'src'), 'published'), fails0 = tree.stdout.split('\n').filter(l => /^FAIL media: /.test(l) && !/ not ready for visitors/.test(l));
  ok('[ready] the tree: the published build refuses the records made for the prototype only (exit 1), each named, and nothing else (call 117 b)',
    tree.status === 1 && proto.length > 0 && proto.every(n => fails0.some(l => l.indexOf('FAIL media: ' + n + ': ') === 0)) &&
    fails0.every(l => proto.some(n => l.indexOf('FAIL media: ' + n + ': ') === 0)), { status: tree.status, missing: proto.filter(n => !fails0.some(l => l.indexOf('FAIL media: ' + n + ': ') === 0)), extra: fails0.filter(l => !proto.some(n => l.indexOf('FAIL media: ' + n + ': ') === 0)) });
  const NOPROTO = '\nD.media=D.media.filter(function(r){return!mediaProtoOnly(r)&&r.review!=="draft"});';
  const clean = check(copy('noproto', s => s + NOPROTO), 'published');
  ok('[ready] with them taken out (a copy) the published build passes (exit 0, "0 not ready")', clean.status === 0 && / 0 not ready for visitors/.test(clean.stdout), clean.stdout.trim());
  const unap = copy('unapproved', s => s.replace('tier:"showcase",review:"approved",moves:true', 'tier:"showcase",review:"review",moves:true') + NOPROTO), lab = check(unap, ''), pub = check(unap, 'published');
  ok('[ready] the stand-in model set In review (a copy): the Lab warns (exit 0), a published build fails (exit 1), naming the record not approved',
    lab.status === 0 && /^warn media: Azulejo arch \(a stand-in\): In review, not approved/m.test(lab.stdout) && pub.status === 1 && /^FAIL media: Azulejo arch \(a stand-in\): In review, not approved/m.test(pub.stdout), [lab.status, pub.status, pub.stdout.trim().split('\n')]);
  const noStill = check(copy('nostill', s => s.replace('moves:true,still:"media:azulejo_arch_still"', 'moves:true,still:""') + NOPROTO), 'published');
  ok('[still] a moving record without a still (the model, every record approved) fails the published build, named', noStill.status === 1 && /FAIL media: Azulejo arch \(a stand-in\): it moves, and has no still/.test(noStill.stdout), noStill.stdout.trim().split('\n')[0]);
  fs.rmSync(tmp, { recursive: true, force: true });

  // ---------- [records], static: no module reads a file name ----------
  const LOOK_ASSETS = ['core/media.js', 'mascot/models.js', 'mascot/azu3d.js', 'components/frames.css', 'media/stage.js'];
  const offenders = []; const walk = d => fs.readdirSync(d).forEach(f => { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) return walk(p); if (!/\.(js|css)$/.test(f)) return;
    const rel = path.relative(path.join(LAB, 'src'), p).replace(/\\/g, '/'), s = fs.readFileSync(p, 'utf8').replace(/\/\*[\s\S]*?\*\//g, '');
    if (/\bIMG\s*[.[]|\bASSETS\b/.test(s)) offenders.push(rel + ': IMG/ASSETS'); if (!LOOK_ASSETS.includes(rel) && /["'(]assets\/[^"')]+\.(jpg|png|glb|webp)/.test(s)) offenders.push(rel + ': ' + s.match(/["'(]assets\/[^"')]+/)[0]) });
  walk(path.join(LAB, 'src'));
  ok('[records] no module reads a file name: no IMG or ASSETS, no "assets/…" picture or model path outside the records (core/media.js) and the look assets (the mascot, Playful\'s frames)', offenders.length === 0, offenders);

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse), T0 = Date.now();
  if (MUT.includes('records')) { await R('var _bb=D.poi.card.filter(function(x){return x.id==="b_ba"})[0];_bb.c.before="assets/paco_before_1755.jpg";""'); console.log('MUTATION: a block names a file') }
  if (MUT.includes('label')) { await R('mediaLabelPass=function(){};""'); console.log('MUTATION: the label pass never runs') }
  if (MUT.includes('ready')) { await R('var _mp=mediaProblems;mediaProblems=function(r){return _mp(r).filter(function(x){return x.what!=="approval"})};""'); console.log('MUTATION: the check ignores the review state') }
  if (MUT.includes('still')) { await R('var _ms=mediaProblems;mediaProblems=function(r){return _ms(r).filter(function(x){return x.what!=="still"})};""'); console.log('MUTATION: the check ignores the still') }
  if (MUT.includes('ontap')) { await R('tapButtons=function(p){return tapItems(D.app.onTap.buttons.filter(function(x){return x.action!==\"media\"}).concat(D.app.onTap.media),p)};""'); console.log('MUTATION: the media flattened into the row') }
  if (MUT.includes('focus')) { await R('mediaFocus=function(){return"50% 50%"};""'); console.log('MUTATION: the crop ignores the focus point') }
  await R('P.gdVisitor&&(P.gdVisitor.prefs.tips="off");if(typeof gdStop==="function")gdStop("test");D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";""');
  const look = async (style, mode) => { await R(`setProfile("theme","${style}","test");setProfile("mode","${mode}","test");renderAll(false);""`); await W(500) };
  const card = async () => { await R('if(ui.tap)tapClose();goScreen("main",{stop:"full"});renderPhone(false);""'); await W(1500) };
  const to = async id => { await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop+=e.getBoundingClientRect().top-ph.getBoundingClientRect().top-200;""`); await W(1200) };
  // a part on top where the visitor taps it: its middle is the part itself
  const onTop = sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e)return null;var b=e.getBoundingClientRect(),t=document.elementFromPoint(b.left+b.width/2,b.top+b.height/2);return{top:!!t&&e.contains(t),w:b.width,h:b.height}})()`);

  // ---------- [records], on the page ----------
  const refs = await J('(function(){var r=mediaRefs();return{n:r.length,bad:r.filter(function(u){if(u.ref===""&&/^D\\.wall\\.pois\\.\\d+\\.world\\.onWall\\.\\d+\\.media$/.test(u.path))return false;/* round L1b (the L1 diagnosis): the name of a still and an icon key are names, not files; an event with no picture names none */if(u.ref&&!/^media:/.test(u.ref)&&!/[\\/.]/.test(u.ref))return false;if(!u.ref&&/\\.events\\.\\d+\\.2$/.test(u.path))return false;return!/^media:[a-z0-9_]+$/.test(u.ref||"")||!mediaRec(u.ref)}).map(function(u){return u.path+"="+u.ref})}})()');
  // P9.3 (calls 114-115): a wall host of Make media with no approved take yet (the river's Living panel, media "") names no record:
  // it plays its code twin until a take is approved; every other use names one
  ok('[records] every use names a record by media:<id> and it resolves, a wall host with no approved take yet (media "", P9.3) aside (' + refs.n + ' uses: the cards, the story, the hero, the gallery, the terms, the samples, the walls)', refs.n > 30 && refs.bad.length === 0, refs);
  await card();
  const pics = await J('(function(){var out=[];[].forEach.call(scr.querySelectorAll("img[src]"),function(i){if(!mediaByFile(i.getAttribute("src")))out.push(i.getAttribute("src"))});return{n:scr.querySelectorAll("img[src]").length,orphans:out}})()');
  ok('[records] every picture the card draws (' + pics.n + ') is a record\'s file', pics.n > 5 && pics.orphans.length === 0, pics);

  // ---------- [label] ----------
  const labels = {};
  for (const [style, mode] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await look(style, mode); await card(); const got = {};
    for (const blk of ['b_ba', 'b_gal', 'b_3d']) { await to(blk); got[blk] = await J(`(function(){var l=ph.querySelector('[data-ref="b:${blk}"] .ts-recon');if(!l)return null;var b=l.getBoundingClientRect(),t=document.elementFromPoint(b.left+b.width/2,b.top+b.height/2),bf=getComputedStyle(l,"::before");return[l.dataset.howknow||"inert",!!t&&l.contains(t),Math.max(b.height,parseFloat(bf.height)||0)>=44,l.textContent]})()`) }
    labels[style + '_' + mode] = got }
  const lbOk = Object.keys(labels).every(k => { const g = labels[k]; return g.b_ba && g.b_ba[0] === 'paco_before_1755' && g.b_ba[1] && g.b_ba[2] && /Reconstruction/.test(g.b_ba[3]) && g.b_gal && g.b_gal[0] === 'paco_before_1755' && g.b_3d && g.b_3d[0] === 'azulejo_arch' && g.b_3d[1] });
  ok('[label] every reconstruction on the card shows its label (Then picture, the gallery\'s, the 3D model), on top and 44 px to tap, in Premium and Playful, light and dark', lbOk, labels);
  const notRecon = await J('[].filter.call(scr.querySelectorAll(".ts-recon"),function(l){var r=mediaRec("media:"+l.dataset.howknow);return!mediaIsRecon(r)}).length');
  ok('[label] no label on a record that is no reconstruction', notRecon === 0, notRecon);
  await look('premium', 'light'); await card(); await to('b_ba');
  await p.locator('[data-ref="b:b_ba"] .ts-recon').first().click(); await W(700);
  const hk1 = await J('[ui.howKnow,!!ph.querySelector(".ts-howknow"),(ph.querySelector(".ts-howknow__how")||{}).textContent,!!ph.querySelector(".ts-howknow__sure")]');
  await p.locator('.ts-howknow [data-howsure]').first().click(); await W(500);
  const hk2 = await J('[(ph.querySelector(".ts-howknow__sure")||{}).textContent||"",(ph.querySelector(".ts-howknow__src")||{}).textContent||""]');
  await p.locator('.ts-howknow__panel [data-howknow-close]').first().click(); await W(500);
  const hk3 = await J('[ui.howKnow,!!ph.querySelector(".ts-howknow"),overlayOn("howknow")]');
  ok('[label] a real tap on the label opens How we know with the record\'s evidence; How sure are we on demand (a real tap): Fairly sure; its source; Close (a real tap) closes it',
    hk1[0] === 'paco_before_1755' && hk1[1] && /anonymous view of the square/.test(hk1[2]) && !hk1[3] && /How sure are we\? Fairly sure/.test(hk2[0]) && /Public domain/.test(hk2[1]) && hk3[0] === null && !hk3[1] && !hk3[2], { hk1, hk2, hk3 });
  await R('goScreen("main",{stop:"closed"});if(LAB.wall!=="lisbon")setWall("lisbon");sheetTo("closed");var _p=D.wall.pois.filter(function(q){return q.id==="ribeira_palace"})[0];ui.camZoom=1.5;var _g=camGeom(),_pl=D.wall.plane;ui.camX=Math.max(0,Math.min(1,(_g.W/2-_p.pos.x/_pl.w*_g.dw)/(_g.W-_g.dw)));ui.camY=Math.max(0,Math.min(1,(_g.H*0.55-_p.pos.y/_pl.h*_g.dh)/(_g.H-_g.dh)));renderPhone(false);modelWallReplay();""'); await W(1800);
  const wl = await onTop('[data-m3dlabel="ribeira_palace"] .ts-recon');
  await p.locator('[data-m3dlabel="ribeira_palace"] .ts-recon').first().click(); await W(600);
  const wl2 = await R('ui.howKnow'); await R('howKnowClose();""'); await W(300);
  // the labels keep clear of the standing model: no placed wall label over its box (its label band included)
  // (the labels drawn on the world canvas, in phone px, and the edge pointers, against the model's canvas and its label)
  const clear = await J('(function(){if(!modelWallBoxes()[0])return null;var cv=ph.querySelector("[data-m3dwall]"),r=cv.getBoundingClientRect(),P=ph.getBoundingClientRect(),q=P.height/ph.offsetHeight,lb=ph.querySelector("[data-m3dlabel] .ts-recon").getBoundingClientRect(),T=Math.min(r.top,lb.top);' +
    'var hit=function(x,y,w,h){return x<(r.right-P.left)/q&&x+w>(r.left-P.left)/q&&y<(r.bottom-P.top)/q&&y+h>(T-P.top)/q};' +
    'return WORLD.placed.filter(function(l){return!l.hidden&&!l.off&&hit(l.x,l.y,l.w,l.h)}).map(function(l){return l.text}).concat([].filter.call(ph.querySelectorAll(".mn-ptr:not([hidden])"),function(e){var b=e.getBoundingClientRect();return b.width&&b.left<r.right&&b.right>r.left&&b.top<r.bottom&&b.bottom>T}).map(function(e){return"pointer: "+e.textContent}))})()');
  ok('[label] the wall\'s standing model (a reconstruction) shows its label, on top; a real tap opens How we know on the model\'s record', wl && wl.top && wl2 === 'azulejo_arch', { wl, wl2 });
  ok('[label] the wall\'s labels and edge pointers keep clear of the standing model and its label (2.5: its box joins the placement)', Array.isArray(clear) && clear.length === 0, clear);
  // round P10.0: the model's label by the wall labels' spot rule, as the phone pans along the palace (a route's framing, zoom 1.1)
  if (MUT.includes('spot')) { await R('modelLabelSpot=function(id,el,box){var P=worldToScreen((box.x0+box.x1)/2,box.y0),w=120;el.style.left=Math.max(16,Math.min(ph.offsetWidth-16-w,P.x-w/2)).toFixed(0)+"px";el.style.top=P.y.toFixed(0)+"px"};if(WH.labelAt)delete WH.labelAt["m3d:ribeira_palace"];""'); console.log('MUTATION: the model\'s label centred over its top again'); }
  const spot = [];
  for (const x of [0.55, 0.6, 0.65, 0.7, 0.75, 0.8]) {
    await R('ui.camZoom=1.1;ui.camX=' + x + ';var _p=placeById("ribeira_palace"),_g=camGeom();ui.camY=Math.max(0,Math.min(1,(_p.pos.y/D.wall.plane.h*_g.dh-_g.H*0.42)/(_g.dh-_g.H)));camTurn(0,0,0);renderPhone(false);""'); await W(500);
    spot.push(await J('(function(){var a=WH.labelAt&&WH.labelAt["m3d:ribeira_palace"],l=ph.querySelector("[data-m3dlabel] .ts-recon"),cv=ph.querySelector("[data-m3dwall]");if(!l||!cv)return null;var r=phRect(l),c=phRect(cv),tw=(WORLD.placed||[]).filter(function(q){return q.id==="twin_tower_church"&&!q.hidden})[0],' +
      'over=!!tw&&r.l<tw.x+tw.w&&tw.x<r.l+r.w&&r.t<tw.y+tw.h&&tw.y<r.t+r.h,on=c.l+c.w>0&&c.l<ph.offsetWidth;return{x:' + x + ',at:a?a.at:null,hits:a?a.hits:null,over:over,shown:getComputedStyle(l.parentNode).visibility!=="hidden",on:on}})()'));
  }
  ok('[label] round P10.0: the model\'s label takes the spot rule at every framing along the palace (a spot round its box, no place\'s name nor marker under it when one is clear), never over the Twin-tower church\'s name; shown only while the model is on the screen',
    spot.every(s => s && (!s.on || (s.at && Array.isArray(s.hits) && !s.over && s.shown)) && (s.on || !s.shown)) && spot.some(s => s && s.on), spot);

  // ---------- [ready], on the page: the Library's line, a real click on Review › Approved, Undo ----------
  const ri = await R('D.media.findIndex(function(r){return r.id==="azulejo_arch"})');
  await R('ui.tab="library";ui.level=1;ui.op={"n:5.1":true,"ml:all":true,"ml:r:azulejo_arch":true};renderEditor();""'); await W(800);
  /* the counts from the records (P9.3-P9.4 added the heroes to the packs; call 117: H2's stacked-alpha video stays a Draft, not approved):
     n in a pack, k of them approved before the test sets the stand-in In review */
  const [pn, pk] = await J('[D.media.filter(function(r){return r.tier!=="none"}).length,D.media.filter(function(r){return r.tier!=="none"&&r.review==="approved"}).length]');
  await R('D.media[' + ri + '].review="review";renderEditor();""'); await W(400);  // the test sets the record unapproved itself (every record is approved, call 64 a)
  const line1 = await R('(ed.querySelector("[data-mlready]")||{}).textContent||""');
  await p.locator(`#ed [data-set="@D.media.${ri}.review"][data-v="approved"]`).first().click(); await W(600);
  const line2 = await R('(ed.querySelector("[data-mlready]")||{}).textContent||""');
  await p.keyboard.press('Control+z'); await W(500); await R('renderEditor();""'); await W(400);
  const line3 = await J('[(ed.querySelector("[data-mlready]")||{}).textContent||"",D.media[' + ri + '].review]');
  ok('[ready] Library › 5.1\'s Ready for visitors line counts what a pack holds that is not approved (the stand-in model In review); a real click on its Approved takes it off; Undo puts it back',
    pn > 0 && line1.indexOf(' ' + (pk - 1) + ' of ' + pn + ' approved') > 0 && /Azulejo arch \(a stand-in\): In review, not approved/.test(line1) && line2.indexOf(' ' + pk + ' of ' + pn + ' approved') > 0 && !/Azulejo arch/.test(line2) && line3[1] === 'review' && line3[0].indexOf(' ' + (pk - 1) + ' of ' + pn + ' approved') > 0, { pn, pk, line1, line2, line3 });
  await R('D.media[' + ri + '].review="approved";renderEditor();""');
  await R('D.media[' + ri + '].still="";renderEditor();""'); await W(300);
  const line4 = await R('(ed.querySelector("[data-mlready]")||{}).textContent||""'); await R('D.media[' + ri + '].still="media:azulejo_arch_still";renderEditor();""');
  ok('[still] the model without a still shows on the Ready line', /Azulejo arch \(a stand-in\): it moves, and has no still/.test(line4), line4);
  const meter = await J('[].map.call(ed.querySelectorAll("[data-mlpack]"),function(m){return m.dataset.mlpack})');
  await R('ui.op={"n:5.5":true,"ml:packs":true};renderEditor();""'); await W(400);
  const packs = await J('[mediaPacks(),[].map.call(ed.querySelectorAll("[data-mlpack]"),function(m){return[m.dataset.mlpack,+m.getAttribute("aria-valuenow"),m.parentElement.textContent]})]');
  const sum = D => ['essential', 'full', 'showcase'].reduce((a, k) => a + D[k].size, 0);
  ok('[ready] 5.5\'s pack meter sums each tier\'s records (Essential, Full, Showcase), its bars in proportion', packs[1].length === 3 && sum(packs[0]) > 0 && packs[1].every(x => Math.abs(x[1] - Math.round(packs[0][x[0]].size / sum(packs[0]) * 100)) <= 1) && packs[0].showcase.n === 2, packs);

  // ---------- [ontap] ----------
  await R('ui.tab="card";renderEditor();goScreen("main",{stop:"closed"});if(LAB.wall!=="lisbon")setWall("lisbon");sheetTo("closed");ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;renderPhone(false);tapOpen("ribeira_palace");""'); await W(1200);
  const tapRow = sel => J('(function(){var P=ph.getBoundingClientRect(),c=ph.querySelector("' + sel + '");if(!c)return null;return{sw:c.scrollWidth,cw:c.clientWidth,b:[].map.call(c.querySelectorAll("[data-tapact]"),function(b){var r=b.getBoundingClientRect(),h=getComputedStyle(b,"::before");return[b.dataset.tapact,Math.round(r.top),Math.round(Math.max(r.width,parseFloat(h.width)||0)),Math.round(Math.max(r.height,parseFloat(h.height)||0)),r.left>=P.left&&r.right<=P.right&&r.top>=P.top&&r.bottom<=P.bottom]})}})()');
  const whole = (r, wrap) => !!r && r.b.every(x => x[4] && x[2] >= 44 && x[3] >= 44 && (wrap || x[1] === r.b[0][1])) && r.sw <= r.cw + 1;
  // the settled layout: the entrance's animations run to their end first (a phone scrolled off the window may hold them at their start)
  await R('document.getAnimations().forEach(function(a){if(a.effect&&a.effect.getComputedTiming().endTime!==Infinity)a.finish()});""'); await W(100);
  const rows = await tapRow('.tapc .tap-row');
  await R('tapAct("media");""'); await W(900); const ch = await tapRow('.tapc .tcp-sub .ts-subrow__subs'); const over = await J('!!ph.querySelector(".tapc .tcp-sub.ts-subrow--over")'); await R('tapClose();""');
  ok('[ontap] one row of 4 (Guide, About, Media, Save; round V2c), never wrapping, every button inside the phone and 44 px or more (its hit area), no sideways scroll; Media\'s Sub-row (4 media) on one line, 44 px or more, scrolling with its mist when it does not fit',
    rows && rows.b.map(x => x[0]).join() === 'guide,card,media,save' && whole(rows) && ch && ch.b.length === 4 && ch.b.every(x => x[2] >= 44 && x[3] >= 44 && x[1] === ch.b[0][1]) && (ch.sw <= ch.cw + 1 || over), { rows, ch, over });

  // ---------- [focus] ----------
  await R('(D.blocks.styles.carousel||[]).forEach(function(s){if(s.o)s.o.layout="one"});D.poi.galleryImgs=["media:paco_gallery_3","media:paco_gallery_1"];ui.tab="places";ui.level=1;ui.m.poi="painting";ui.op={"n:3.3":true,"poi:painting":true,"n:3.3.7":true,"mcard":true,"cb:b_gal":true,"pl:gal":true};renderEditor();""'); await W(700);
  await p.locator('#ed [data-mlfocus="media:paco_gallery_3"]').first().scrollIntoViewIfNeeded(); await W(200);
  const fb = await p.locator('#ed [data-mlfocus="media:paco_gallery_3"]').first().boundingBox();
  await p.mouse.click(fb.x + fb.width * 0.5, fb.y + fb.height * 0.8); await W(500);
  const fc = await J('mediaRec("media:paco_gallery_3").focus');
  await card(); await to('b_gal');
  const crop = await J('(function(){var i=ph.querySelector(\'[data-ref="b:b_gal"] .trv .sl img\');if(!i||!i.naturalWidth)return null;var f=mediaRec("media:paco_gallery_3").focus,c=getComputedStyle(i),b=i.getBoundingClientRect(),s=Math.max(b.width/i.naturalWidth,b.height/i.naturalHeight),dh=i.naturalHeight*s,py=parseFloat(c.objectPosition.split(" ")[1])/100,y=(b.height-dh)*py+f[1]/100*dh;return{pos:c.objectPosition,fit:c.objectFit,y:Math.round(y),h:Math.round(b.height),src:i.getAttribute("src")}})()');
  ok('[focus] a real click on the picture in the Gallery\'s foldout, Places › 3.3.7 sets its focus point (the record\'s: 50 %, 80 %)', fc && Math.abs(fc[0] - 50) <= 2 && Math.abs(fc[1] - 80) <= 2, fc);
  ok('[focus] One at a time crops the portrait print with its focus point in view (the point\'s place in the landscape frame)', crop && crop.fit === 'cover' && /gallery_3/.test(crop.src) && crop.y >= 0 && crop.y <= crop.h, crop);
  await R('undo();undo();""');

  ok('No page error', errs.length === 0, errs.slice(0, 5));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
