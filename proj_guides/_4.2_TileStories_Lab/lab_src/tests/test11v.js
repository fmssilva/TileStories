// test11v (Playwright + the installed Edge, and Node for the build): node tests/test11v.js -> PASS/FAIL per check. Merge round P4.0: the
// effects foundation (core/effects.js: the looks, the uses, the cues, the policy, the visitor gate and the one resolver), the Library's
// looks (editor/looks.js, Library › 5.2), and the round's ride-alongs (call 49: P, Show less).
// [resolve] a use's values come from its look and the intensity (a card use takes no intensity; a wall use's Strong scales the look's
//   strength knobs); the gate only ever lowers: over every look x every level (follow, calm, reduced) x Under Reduce Motion (Fades,
//   Cuts) x every floor, the form is never louder than the floor nor than the level before it; Reduced gives an entrance no travel and the
//   fade's duration (Cuts: 0); a real click on the preview bar's Phone motion (Reduce) puts the card's entrances in their Reduced form
//   and stills the wall's pin, and back.
// [library] Library › 5.2 › Looks by kind, by real clicks: every kind with its looks counted; Wall Life's Birds over the roofs "Used by
//   1"; its How many typed (a real key) reaches its look and the wall's use (the resolver), one Undo step puts it back; a kind homed
//   elsewhere links to its home; a use's Go to opens its node.
// [build] tools/effects_check.js passes on the tree; on a copy where a look (Rise) lacks its Calm form it fails and names it; a wall over
//   its budget fails.
// [less] the "Tap here." tip and a long tip in each Show less look (Checkbox "Fewer tips", the default; Small button; Link): the control
//   is at the end of the words' last line, smaller than the words, its text 4.5:1 or more on the bubble, its tap area the touch target or more; a real tap on each word's middle
//   never opens the Tips levels, a real tap on the control does; a tip the visitor asked for shows none (On help the visitor asked for:
//   Off), and shows it when On.
// [p] the PROPOSED tag is one letter, P, with its tooltip; on App › 1.2 › Roundness (a tight row) P is what hides and "varies" sits after
//   the words, the ▶ and the control shown; Glass keeps its P; no row on any tab needs the dot with the shipped defaults.
// MUTATE=1 (or a list: resolve, library, build, less, p): the gate ignores the level and the floor; the resolver reads a copy of each look
//   taken at load; the check no longer asks for Calm; Show less's tap area the old 44 x 44 centred on it; P never hides. Each turns its
//   section red.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['resolve', 'library', 'build', 'less', 'p'] : process.env.MUTATE.split(',')) : [];

  // ---------- [build] (Node: the build's own check, on the tree and on a copy) ----------
  const check = src => spawnSync('node', [path.join(LAB, 'tools', 'effects_check.js')], { env: Object.assign({}, process.env, src ? { EFFECTS_SRC: src } : {}), encoding: 'utf8' });
  /* the copy is the whole src/ (80 → 100 % · The wall and Time: the check reads more modules with each round, the media, the content, the
     moments, the time, the map and the stories since P9.1-B3, so a copy of a few files crashed it: stale since B1), then the two core files
     with the mutation */
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p40-')), copy = (from, mut) => { fs.cpSync(path.join(LAB, 'src'), path.join(tmp, from), { recursive: true });
    ['state.js', 'effects.js'].forEach(f => { let s = fs.readFileSync(path.join(LAB, 'src', 'core', f), 'utf8'); if (mut) s = mut(f, s); fs.writeFileSync(path.join(tmp, from, 'core', f), s) });
    return path.join(tmp, from) };
  const unmut = (f, s) => MUT.includes('build') && f === 'effects.js' ? s.replace('["calm","reduced"].forEach', '["reduced"].forEach') : s;
  const r0 = check(copy('tree', unmut));
  ok('[build] tools/effects_check.js passes on the tree (every look declares Calm, Reduced, a still and a cost; the wall within its budget)', r0.status === 0 && /0 problems/.test(r0.stdout), r0.stdout.trim());
  const r1 = check(copy('nocalm', (f, s) => unmut(f, f === 'state.js' ? s.replace('{id:"rise",name:"Rise",type:"entrance",from:"below",dist:18,dur:420,ease:"out",stagger:70,pieces:"whole",rot:0,calm:"same",', '{id:"rise",name:"Rise",type:"entrance",from:"below",dist:18,dur:420,ease:"out",stagger:70,pieces:"whole",rot:0,') : s)));
  ok('[build] a look without Calm (Rise) fails the check, named', r1.status === 1 && /Rise \(entrance\): no Calm form/.test(r1.stdout), r1.stdout.trim().split('\n')[0]);
  // the mutation lowers the declared budget, whatever its number (13, call 62 a): it must find the one declaration, or the check fails
  let budgetDecl = null; const r2 = check(copy('budget', (f, s) => unmut(f, f === 'effects.js' ? s.replace(/D\.wall\.budget=(\d+);/, (m, n) => { budgetDecl = +n; return 'D.wall.budget=2;' }) : s)));
  ok('[build] a wall over its budget fails the check (the declared budget ' + budgetDecl + ' lowered to 2: every use on the wall, the places included, over it)', budgetDecl > 2 && r2.status === 1 && /over its budget of 2/.test(r2.stdout), r2.stdout.trim().split('\n')[0]);
  fs.rmSync(tmp, { recursive: true, force: true });

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  const J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  if (MUT.includes('resolve')) { await R('effectGate=function(look,ctx){return{form:"full",how:"play"}};""'); console.log('MUTATION: the gate ignores the level and the floor') }
  if (MUT.includes('library')) { await R('var effMutC={},effMutO=effectLook;effectLook=function(id){if(!(id in effMutC)){var l=effMutO(id);effMutC[id]=l&&JSON.parse(JSON.stringify(l))}return effMutC[id]};effectLooks().forEach(function(l){effectLook(l.id)});""'); console.log('MUTATION: the resolver reads a copy of each look taken at load') }
  if (MUT.includes('less')) { await R('document.head.insertAdjacentHTML("beforeend","<style>.gdbub button.gdless::before{left:50%!important;top:50%!important;right:auto!important;bottom:auto!important;width:max(100%,44px)!important;height:44px!important;translate:-50% -50%}</style>");""'); console.log('MUTATION: Show less\'s tap area the old 44 x 44 centred on it') }
  if (MUT.includes('p')) { await R('document.head.insertAdjacentHTML("beforeend","<style>.prop.prop--hid{display:inline!important}</style>");""'); console.log('MUTATION: P never hides') }
  const reset = 'if(G.on)stopTour();if(G.gd.cur)gdStop("test");closeOverlays();LAB.phone.lang=null;LAB.phone.reduce=null;D.guidance.on=false;P.guide.mute=true;P.introSeen=true;LAB.rowDemo=false;' +
    'P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="phone";P.profile.lang="en";pointOpen("painting");goScreen("main",{stop:"closed",reset:true});ui.level=1;emit("profileChanged","test");renderAll(true);""';
  await R(reset); await W(500);

  // ---------- [resolve] ----------
  const res = await J(`(function(){var F=EFFECT_FORMS,lv={follow:{reduce:false,calm:false},calm:{reduce:false,calm:true},reduced:{reduce:true,calm:false}},bad=[],n=0;
    effectLooks().forEach(function(l){["fade","cut"].forEach(function(red){[null,"full","calm","reduced","still"].forEach(function(fl){var prev=-1;["follow","calm","reduced"].forEach(function(k){
      var g=effectGate(l,{motion:lv[k],reduced:red,floor:fl}),i=F.indexOf(g.form);n++;if(i<0||i<prev||(fl&&i<F.indexOf(fl)))bad.push([l.id,k,red,fl,g.form]);prev=Math.max(prev,i)})})})});
    var red=effectResolve({look:"rise"},{motion:lv.reduced,reduced:"fade",fadeMs:200}),cut=effectResolve({look:"rise"},{motion:lv.reduced,reduced:"cut",fadeMs:200}),full=effectResolve({look:"rise"},{motion:lv.follow,reduced:"fade",fadeMs:200}),
      calm=effectResolve({look:"self_zoom"},{motion:lv.calm,reduced:"fade"}),wallS=effectResolve({look:"pt_medallion",intensity:"strong"},{motion:lv.follow,reduced:"fade"}),
      cardS=effectResolve({look:"rise",intensity:"strong"},{motion:lv.follow,reduced:"fade"}),edge=effectResolve({look:"e_wave"},{motion:lv.reduced,reduced:"cut"});
    return{n:n,bad:bad.slice(0,6),full:[full.dist,full.dur,full.fx.form],red:[red.from,red.dist,red.dur,red.stagger,red.fx.form,red.fx.how],cut:[cut.dur,cut.fx.how],calm:calm.fx.form,
      wall:[wallS.o.effect_strength,wallS.fx.intensity],card:[cardS.dist,cardS.fx.intensity],edge:[edge.o.h,edge.fx.form],none:effectResolve({look:"zz"})}})()`);
  ok('[resolve] the gate only lowers: every look x level x Fades / Cuts x floor (' + res.n + ' cases): never louder than its floor nor than the level before', res.n > 1000 && !res.bad.length, res.bad);
  ok('[resolve] a card use\'s values are its look\'s (Rise: 18 px, 420 ms, full); Reduced: no travel, no stagger, the fade\'s 200 ms (Cuts: 0, cut); Calm stills a loop (Slow Zoom)',
    JSON.stringify(res.full) === '[18,420,"full"]' && JSON.stringify(res.red) === '["none",0,200,0,"reduced","fade"]' && JSON.stringify(res.cut) === '[0,"cut"]' && res.calm === 'still', res);
  ok('[resolve] the intensity scales a wall use\'s strength knob (Medallion 0.8 x Strong 1.4 = 1.12) and never a card use\'s (Rise stays 18, Normal); an edge that never moves keeps its values in its Reduced form; no look, null',
    JSON.stringify(res.wall) === '[1.12,"strong"]' && JSON.stringify(res.card) === '[18,"normal"]' && JSON.stringify(res.edge) === '[30,"reduced"]' && res.none === null, res);
  // the phone, by a real click on the preview bar's Phone motion (the phone asks for Reduce Motion)
  await R('LAB.previewBar=true;sheetTo("full");renderAll(true);""'); await W(500);
  const phoneState = () => J('({mv:ph.querySelectorAll(".mv").length,red:ph.querySelectorAll(".mv.fx-reduced").length,reduce:LAB.phone.reduce})');
  const s0 = await phoneState();
  let clicks = 0; while ((await R('LAB.phone.reduce')) !== true && clicks < 3) { await p.locator('[data-pt="phoneReduce"]').first().click(); await W(400); clicks++ }
  await W(400); const s1 = await phoneState();
  await R('sheetTo("closed");renderAll(true);""'); await W(400);
  const pinR = await J('(function(){var m=ph.querySelector("#wall .mk");return m?[m.classList.contains("fx-still"),getComputedStyle(m.querySelector("span")).animationName]:null})()');
  while ((await R('LAB.phone.reduce')) !== null && clicks < 8) { await p.locator('[data-pt="phoneReduce"]').first().click(); await W(400); clicks++ }
  const pin0 = await J('(function(){var m=ph.querySelector("#wall .mk");return m?[m.classList.contains("fx-still"),getComputedStyle(m.querySelector("span")).animationName]:null})()');
  ok('[resolve] a real click on Phone motion (Reduce): every entrance on the card in its Reduced form (.fx-reduced), none before; the wall\'s pin still, its ring back after',
    s0.mv > 5 && s0.red === 0 && s1.reduce === true && s1.mv > 5 && s1.red === s1.mv && pinR && pinR[0] === true && pinR[1] === 'none' && pin0 && pin0[0] === false && pin0[1] === 'pinp', { s0, s1, pinR, pin0 });
  await R(reset); await W(300);

  // ---------- [library] ----------
  await p.locator('[data-tab="library"]').first().click(); await W(500);
  // the Editor's outline levels (call 23): a look's foldout sits at level 4, so the walk reads the tab at its deepest level (the reset's
  // level 1 hid it: the crash of the P10.13 full tier, stale)
  await R('ui.level=9;renderEditor();""'); await W(400);
  const fold = async id => { const s = p.locator('#ed [data-fo="' + id + '"] > summary').first(); await s.scrollIntoViewIfNeeded(); if (!(await R('!!(ed.querySelector(\'[data-fo="' + id + '"]\')||{}).open'))) { await s.click(); await W(400) } };
  await fold('lk:looks');
  const kinds = await J('[].map.call(ed.querySelectorAll(\'[data-fo^="lk:k:"] > summary\'),function(s){return s.textContent})');
  ok('[library] Looks by kind lists every kind (' + kinds.length + '), each with its looks counted and, when it lives elsewhere, its home',
    /* nineteen kinds: the mascot's gestures joined the sixteen (call 92 a), at home in 7.1; the map layers (round B2, call 184); the time of
       day (80 → 100 % · The wall and Time, _4.11 §9 q9, call 208 (4): the day's looks folded into the one library), at home here in 5.2 */
    kinds.length === 19 && kinds.some(k => /^Time of day looks · 3 looks$/.test(k)) && kinds.some(k => /^Mascot gestures · \d+ looks · lives in 7\.1$/.test(k)) && /* Wall Life: the six of P4.0, the ships (P9.1, the quake's river) and the six file hosts of Make media (P9.3, calls 114-115: the carriage,
       the river's and the sky's flow, the layers, the Living panel, the sound) */
    /* + the lanterns (round Time 80 %, W4) and the later rounds' templates (People walking, In golden light, In colour, Window
       opens: test11w's "the list grew"): seventeen, stale since then */ kinds.some(k => new RegExp('Wall Life looks · ' + (6 + 1 + 6 + 4) + ' looks$').test(k)) && kinds.some(k => /3D on the wall · 2 looks$/.test(k)) && kinds.some(k => /Card motions · Entrance · 8 looks · lives in 4\.4/.test(k)) && kinds.some(k => /Marker effects · 6 looks · lives in 2\.4/.test(k)), kinds);
  await fold('lk:k:wall-life'); await fold('lk:l:wl_birds');
  const bi = await R('D.effects.looks.findIndex(function(l){return l.id==="wl_birds"})'), sel = '#ed input.u[data-num="@D.effects.looks.' + bi + '.o.count"]';
  const used = await R('(ed.querySelector(\'[data-fo="lk:l:wl_birds"] > summary\')||{}).textContent');
  const box = p.locator(sel).first(); await box.scrollIntoViewIfNeeded(); await box.fill('12'); await box.press('Enter'); await W(500);
  const after = await J('[D.effects.looks[' + bi + '].o.count,effectResolve(D.wall.onWall[0]).o.count,D.wall.onWall[0].look]');
  ok('[library] Birds over the roofs: "used by 1"; its How many typed 12 (a real key) reaches the look and the wall\'s use through the resolver',
    /used by 1/.test(used) && after[0] === 12 && after[1] === 12 && after[2] === 'wl_birds', { used, after });
  await p.locator('#undo').first().click(); await W(500);
  const undone = await J('[D.effects.looks[' + bi + '].o.count,effectResolve(D.wall.onWall[0]).o.count]');
  ok('[library] one Undo step puts the look and its use back (7)', undone[0] === 7 && undone[1] === 7, undone);
  await fold('lk:k:edge'); await fold('lk:l:e_tiles');
  const home = await R('(ed.querySelector(\'[data-fo="lk:l:e_tiles"] [data-gonode]\')||{}).textContent||""');
  ok('[library] a kind homed elsewhere (Card effects · Edges › Tile Row): no control here, "Edit in 4.4 Motion and card effects ›"', /Edit in 4\.4 Motion and card effects/.test(home) && !(await R('!!ed.querySelector(\'[data-fo="lk:l:e_tiles"] [data-num],[data-fo="lk:l:e_tiles"] [data-set]\')')), home);
  await p.locator('#ed [data-fo="lk:l:wl_birds"] [data-gonode="3.1"]').first().click(); await W(600);
  const went = await R('ui.tab+"|"+!!ed.querySelector(\'[data-node="3.1"]\')');
  ok('[library] a use\'s Go to (Birds over the roofs › Places › The wall) opens its node', went === 'places|true', went);
  await R(reset); await W(300);

  // ---------- [less] ----------
  const showTip = async (id, look, o) => { await R(reset + ';D.guidance.on=true;D.guidance.lessLook="' + look + '";goScreen("main",{stop:"closed"});renderAll(true);gdDemoShow(gdItemNow("' + id + '"),120000,' + JSON.stringify(o || {}) + ');""'); await W(900) };
  const geo = () => J(`(function(){var b=ph.querySelector(".gdbub:not(.gd-out)"),w=b&&b.querySelector("[data-gdbub]"),l=b&&b.querySelector("button.gdless");if(!l)return null;
    var words=[],tw=document.createTreeWalker(w,NodeFilter.SHOW_TEXT),t,rg=document.createRange();while((t=tw.nextNode())){if(t.parentElement.closest(".gdlessgap"))continue;var re=/\\S+/g,m;while((m=re.exec(t.textContent))){rg.setStart(t,m.index);rg.setEnd(t,m.index+m[0].length);var r=rg.getClientRects()[0];if(r)words.push({w:m[0],x:r.left+r.width/2,y:r.top+r.height/2,r:r.right,t:r.top,b:r.bottom})}}
    var L=l.getBoundingClientRect(),last=words.reduce(function(a,x){return x.t>a?x.t:a},-1e9),lastLine=words.filter(function(x){return Math.abs(x.t-last)<2}),ws=getComputedStyle(w),ls=getComputedStyle(l);
    function rgb(c){var m=c.match(/[\\d.]+/g).map(Number);return m}function lum(c){return c.slice(0,3).map(function(v){v/=255;return v<=0.03928?v/12.92:Math.pow((v+0.055)/1.055,2.4)}).reduce(function(a,v,i){return a+v*[0.2126,0.7152,0.0722][i]},0)}
    var bg=rgb(getComputedStyle(b).backgroundColor),fg=rgb(ls.color),bl=fg.length>3&&fg[3]<1?fg.slice(0,3).map(function(v,i){return v*fg[3]+bg[i]*(1-fg[3])}):fg,l1=lum(bl),l2=lum(bg),cr=(Math.max(l1,l2)+0.05)/(Math.min(l1,l2)+0.05);
    return{words:words,lastTop:last,lastRight:Math.max.apply(null,lastLine.map(function(x){return x.r})),ctl:{l:L.left,t:L.top,r:L.right,b:L.bottom,x:L.left+L.width/2,y:L.top+L.height/2},
      area:[Math.round(L.width+parseFloat(ls.getPropertyValue('--less-r'))),Math.round(L.height+parseFloat(ls.getPropertyValue('--less-u'))+parseFloat(ls.getPropertyValue('--less-d')))],tt:parseFloat(ls.getPropertyValue('--ts-touch-target')),ctlFs:parseFloat(ls.fontSize),wordFs:parseFloat(ws.fontSize),cr:Math.round(cr*100)/100,bgA:bg[3],box:!!l.querySelector(".gdless__box"),text:l.textContent}})()`);
  const asking = () => R('!!ph.querySelector(".gdbub .gdlessp")');
  const lessRows = [];
  for (const [id, look] of [['tapmarker', 'box'], ['tapmarker', 'button'], ['tapmarker', 'link'], ['opening', 'box']]) {
    await showTip(id, look); const g = await geo();
    if (!g) { lessRows.push({ id, look, none: true }); continue }
    let hitWord = [];
    for (const wd of g.words) { await showTip(id, look); await p.mouse.click(wd.x, wd.y); await W(250); if (await asking()) hitWord.push(wd.w) }
    await showTip(id, look); const g2 = await geo(); await p.mouse.click(g2.ctl.x, g2.ctl.y); await W(400); const opened = await asking();
    lessRows.push({ id, look, text: g.text, box: g.box, atEnd: Math.abs(g.ctl.t - g.lastTop) <= 3 && g.ctl.l >= g.lastRight - 0.5, smaller: g.ctlFs < g.wordFs, cr: g.cr, area: g.area, tt: g.tt, words: g.words.length, hitWord, opened });
  }
  const good = r => !r.none && r.atEnd && r.smaller && r.cr >= 4.5 && r.tt >= 44 && r.area[0] >= r.tt - 0.5 && r.area[1] >= r.tt - 0.5 && r.words > 0 && !r.hitWord.length && r.opened;
  ok('[less] "Tap here." in each look (Checkbox "Fewer tips", the default; Small button; Link) and a long tip: the control at the end of the last line, smaller than the words, 4.5:1 or more, its tap area the touch target or more; a real tap on each word\'s middle never opens the Tips levels, a real tap on the control does',
    lessRows.length === 4 && lessRows.every(good) && lessRows[0].box && /Fewer tips/.test(lessRows[0].text) && /Show less/.test(lessRows[1].text) && lessRows[3].words > 10, lessRows.map(r => good(r) ? r.id + '/' + r.look + ' ok ' + r.cr : r));
  await showTip('tapmarker', 'box', { asked: true }); const askedOff = await R('!!ph.querySelector(".gdbub button.gdless")');
  await R('D.guidance.lessOnAsked=true;""'); await showTip('tapmarker', 'box', { asked: true }); const askedOn = await R('!!ph.querySelector(".gdbub button.gdless")');
  await R('D.guidance.lessOnAsked=false;""');
  ok('[less] a tip the visitor asked for: no Show less (On help the visitor asked for: Off, the default); On: it shows', askedOff === false && askedOn === true, { askedOff, askedOn });
  await R(reset); await W(300);

  // ---------- [p] ----------
  await R('ui.tab="app";ui.level=9;renderEditor();""'); await W(800);
  const pr = await J(`(function(){var out={};["Roundness","Glass"].forEach(function(n){var l=[].filter.call(ed.querySelectorAll(".row > label"),function(x){return x.firstChild&&x.firstChild.textContent===n})[0];if(!l)return;var pp=l.querySelector(".prop"),v=l.querySelector(".rvaries"),r=l.parentNode,c=r.querySelector(":scope > div");
    out[n]={p:pp?[pp.textContent,pp.title,getComputedStyle(pp).display]:null,varies:v?[v.getAttribute("data-at"),getComputedStyle(v).display]:null,play:getComputedStyle(l,"::after").content!=="none",ctl:c&&c.getBoundingClientRect().width>0,h:r.getBoundingClientRect().height}});return out})()`);
  const dots = await J('(function(){var n=0,keep=ui.tab;ED_TABS.forEach(function(t){ui.tab=t.id;ui.level=9;renderEditor();n+=ed.querySelectorAll(".rvaries[data-at=dot]").length});ui.tab=keep;renderEditor();return n})()');
  ok('[p] the tag is one letter, P, its tooltip kept ("A proposal…")', pr.Glass && pr.Glass.p && pr.Glass.p[0] === 'P' && /proposal/i.test(pr.Glass.p[1]), pr.Glass);
  ok('[p] Roundness (a tight row): P hides first, "varies" after its words, the ▶ and the control shown; Glass keeps P beside "varies"',
    pr.Roundness && pr.Roundness.p && pr.Roundness.p[2] === 'none' && pr.Roundness.varies && pr.Roundness.varies[0] === 'after' && pr.Roundness.play && pr.Roundness.ctl && pr.Glass.p[2] !== 'none' && pr.Glass.varies && pr.Glass.varies[0] === 'after', pr);
  ok('[p] no row on any tab needs the dot with the shipped defaults', dots === 0, dots);

  ok('no page error', !errs.length, errs.slice(0, 3));
  console.log('time ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? fails + ' FAILED' : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL (error) ' + e.message); process.exit(1) });
