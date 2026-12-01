// test13r (about 60 s): node tests/test13r.js -> PASS/FAIL per check. Round P10.7w (call 153 a-e): the long Lab wall, the phone fitted to
// the column, the keyboard's stand-in, and P10.7t's answers, by real clicks where the developer clicks. It opens the long wall (labUrl's
// { wall: "long" }).
// [scene]    the console's lw_walk passes (a walk by drags, c a s on the keyboard's stand-in, the loupe on the strip at a place four
//            sections along, the six chapters, the preview bar's Long wall to the short wall and back);
// [column]   at the default width the phone stands at exactly scale 1; a real drag of the column's edge 200 px wider grows the phone with
//            it (its width the column's); dragged back, scale 1 again; the column scrolls when the phone is taller than the window;
// [keyboard] a real click in Main AR's field shows the keyboard's stand-in at the phone's foot (the study's 336 pt) with the search
//            map just above it; a real click on a key types its letter; a click outside the phone takes the focus and the block goes;
// [depth]    (a copy one level below its source since P10.7d) at Quick the prepared level's places (Detail) stay on the wall as quieter markers with no name, the Depth's own places
//            keep theirs; at Normal every place keeps its name; picking Quick on the start's Depth says its line aloud;
// [more]     the palace's card at Quick: More about this place opens more blocks on each real tap, until the card shows every block
//            it has and More is gone;
// [levels]   Marker Config › 2.2: + Add a level (a real click) adds a fourth level, its foldout open with its Name, one Undo step;
//            Remove on Landmark moves its places to the last level, one Undo step, and Undo brings it back.
// MUTATE=1 (or a list: column, keyboard, prepared, say, more, levels): the column's width ignored; no keyboard; prepared places drawn
// as the others; no Depth line said; More opens once only; Remove leaves its places on no level. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['column', 'keyboard', 'prepared', 'say', 'more', 'levels'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', { wall: 'long' })); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13r")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.wall.routeRules.ambient.on=false;D.app.welcome.on=false;setProfile("length","classic","settings");goScreen("main",{stop:"closed"});renderAll(true);""');
  if (MUT.includes('column')) await R('labColScale=function(){return 1};deviceFrame();""');
  if (MUT.includes('keyboard')) await R('labKbPaint=function(){};""');
  if (MUT.includes('prepared')) await R('depthPlacePrepared=function(){return false};""');
  if (MUT.includes('say')) await R('say=(function(f){return function(t,a,b,o){if(o&&o.owner==="screen/choose")return;return f(t,a,b,o)}})(say);""');
  if (MUT.includes('more')) await R('cardMoreNext=(function(f){return function(c){return ui.cardMore[cardMoreKey()]?null:f(c)}})(cardMoreNext);""');
  if (MUT.includes('levels')) await R('levelRemove=function(i){D.wall.levels.splice(i,1);return true};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  await W(600);

  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="lw_walk"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 60000))]);
  ok('[scene] the console\'s lw_walk passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  await R('findReset();goScreen("main",{stop:"closed"});renderAll(true);""'); await W(400);

  // ---------- [column] ----------
  const fitW = () => J('(function(){var f=document.getElementById("fit"),st=document.querySelector(".grid.lab-col .stagebg");return{k:+((f.style.transform.match(/scale\\(([\\d.]+)\\)/)||[0,0])[1]),w:Math.round(ph.getBoundingClientRect().width),col:Math.round(document.querySelector(".grid.lab-col > .view").getBoundingClientRect().width),sh:st.scrollHeight,ch:st.clientHeight}})()');
  const c0 = await fitW();
  const grip = await p.$('.lab-colgrip'), gb = grip && await grip.boundingBox();
  if (gb) { await p.mouse.move(gb.x + gb.width / 2, gb.y + 200); await p.mouse.down(); await p.mouse.move(gb.x + gb.width / 2 + 100, gb.y + 200, { steps: 5 }); await p.mouse.move(gb.x + gb.width / 2 + 200, gb.y + 200, { steps: 5 }); await p.mouse.up(); await W(500) }
  const c1 = await fitW();
  ok('[column] the default width holds the phone at exactly scale 1 (' + c0.col + ' px, the phone ' + c0.w + ' px); a real drag of the column\'s edge 200 px wider grows the phone with it (scale ' + c1.k.toFixed(2) + ', ' + c1.w + ' px)',
    c0.col === 416 && c0.k === 1 && c0.w === 390 && c1.col >= 600 && c1.k > 1.4 && Math.abs(c1.w - (c1.col - 26)) <= 16, { c0, c1 });
  const st = await p.$('.grid.lab-col .stagebg'), sb = await st.boundingBox();
  await p.mouse.move(sb.x + 4, sb.y + sb.height / 2); await p.mouse.wheel(0, 400); await W(400);
  const scr = await J('document.querySelector(".grid.lab-col .stagebg").scrollTop');
  ok('[column] the column scrolls when the phone is taller than the window (' + c1.sh + ' px in ' + c1.ch + '): the wheel beside the phone scrolled it ' + scr + ' px', c1.sh > c1.ch && scr > 0, { c1, scr });
  if (gb) { const g2 = await (await p.$('.lab-colgrip')).boundingBox(); await p.mouse.move(g2.x + g2.width / 2, g2.y + 200); await p.mouse.down(); await p.mouse.move(g2.x + g2.width / 2 - 200, g2.y + 200, { steps: 8 }); await p.mouse.up(); await W(500) }
  const c2 = await fitW();
  ok('[column] dragged back to the default width, the phone is at scale 1 again (' + c2.col + ' px)', c2.col === 416 && c2.k === 1 && c2.w === 390, c2);
  await R('document.querySelector(".grid.lab-col .stagebg").scrollTop=0;""'); await W(200);

  // ---------- [keyboard] ----------
  await p.click('.fd--main .fd-q'); await W(500);
  const k1 = await J('(function(){var kb=ph.querySelector(".lab-kb"),m=ph.querySelector(".fdmap"),pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight;if(!kb)return null;var r=kb.getBoundingClientRect();return{h:Math.round(r.height/q),foot:Math.round((pr.bottom-r.bottom)/q),gap:m?Math.round((r.top-m.getBoundingClientRect().bottom)/q):null,keys:kb.querySelectorAll("[data-labkey]").length}})()');
  ok('[keyboard] a real click in the search field shows the keyboard\'s stand-in at the phone\'s foot, the study\'s 336 pt tall, with ' + (k1 && k1.keys) + ' keys, the search map ' + (k1 && k1.gap) + ' pt above it',
    !!k1 && k1.h === 336 && Math.abs(k1.foot) <= 1 && k1.keys >= 3 && k1.keys <= 4 && k1.gap >= 0 && k1.gap <= 12, k1);
  await p.click('[data-labkey="a"]'); await W(400);
  const k2 = await J('[(ph.querySelector(".fd-q")||{}).value,document.activeElement===ph.querySelector(".fd-q"),ph.querySelectorAll(".fd-row").length]');
  ok('[keyboard] a real click on its "a" types the letter into the field, the field keeping the focus and the search showing rows', k2[0] === 'a' && k2[1] && k2[2] > 0, k2);
  await p.mouse.click(1200, 300); await W(500);
  const k3 = await J('!!ph.querySelector(".lab-kb")');
  ok('[keyboard] a click outside the phone takes the focus and the stand-in goes', k3 === false, k3);

  // ---------- [depth] ----------
  const labels = async len => { await R(`findReset();setProfile("length","${len}","settings");goScreen("main",{stop:"closed"});var g=placeById("arched_gate"),pl=D.wall.plane;mainLookAt(g.pos.x/pl.w,g.pos.y/pl.h);renderAll(true);worldKick();""`); await W(1600);
    return J('(function(){var ids=(WORLD.placed||[]).map(function(x){return x.id});return{ids:ids,gate:scopeShown(placeById("arched_gate"),scopeNow()),prep:depthPlacePrepared(placeById("arched_gate")),domed:depthPlacePrepared(placeById("domed_church_w")),twin:depthPlacePrepared(placeById("twin_tower_church_w")),lv:["twin_tower_church","twin_tower_church_w","twin_tower_church_e","domed_church","domed_church_w"].map(function(id){return placeById(id).level}).join()}})()') };
  const dq = await labels('quick'), dn = await labels('classic');
  // round P10.7d (call 156): a copy sits one hierarchy level below its source, so the Domed church (west) is a Detail now (it was a
  // Landmark beside the gate) and the Twin-tower church's copies Landmarks under their Hub
  ok('[depth] at Quick the prepared level\'s places in view (the Arched gate and the Domed church (west), Details) stay on the wall as quieter markers with no name; a copy sits one level below its source (the Twin-tower church\'s copies Landmarks, not prepared) (' + dq.ids.join(', ') + ')',
    dq.gate && dq.prep && dq.domed && !dq.twin && dq.lv === 'level_1,level_2,level_2,level_2,level_3' && dq.ids.indexOf('arched_gate') < 0 && dq.ids.indexOf('domed_church_w') < 0, dq);
  ok('[depth] at Normal it is no longer prepared and keeps its name (' + dn.ids.join(', ') + ')', dn.gate && !dn.prep && dn.ids.indexOf('arched_gate') >= 0, dn);
  // call 145 a: How long is asked in the tour by default; App › Onboarding › How long · Where to ask at At the start puts the Depth on Choose
  await R('window.__said=[];on("say.after",function(t){window.__said.push(t)});window.__askLen=D.app.onboarding.askLength;D.app.onboarding.askLength="start";D.app.onboarding.layout="one";gdLaunch("first");var go=ph.querySelector(\'[data-start="go"]\');if(go)gsTouch(go);""'); await W(800);
  for (let i = 0; i < 5; i++) { if (await R('!!ph.querySelector(\'[data-chs="length|deep"]\')')) break; await R('var n=ph.querySelector(\'.gdpages [data-gdpg="next"]\');if(n)gsTouch(n);""'); await W(700) }
  const dp = await p.$('[data-chs="length|deep"]'); if (dp) { await dp.scrollIntoViewIfNeeded(); await dp.click(); await W(500) }
  const sd = await J('[P.profile.length,(window.__said||[]).slice(-1)[0]||"",TXT("depth_pick_deep")]');
  ok('[depth] a real click on Deep at the start sets the Depth and Azu says its line aloud (“' + sd[1] + '”)', !!dp && sd[0] === 'deep' && sd[1] === sd[2], sd);
  await R('var sk=ph.querySelector(\'[data-gdpg="skip"]\');if(sk)gsTouch(sk);if(G.gd.pages)gdPagesEnd("t13r");D.app.onboarding.askLength=window.__askLen;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();""'); await W(400);

  // ---------- [more] ----------
  // App › 1.1's Prepared beyond at +1 importance (the developer's row): the first tap opens one importance, each further tap one more
  await R('VTSC.extra=D.app.depth.extraImp;D.app.depth.extraImp=1;setProfile("length","quick","settings");ui.cardMore={};pointOpen("painting");goScreen("main",{stop:"full"});renderAll(true);""'); await W(600);
  const shown = () => J('[].filter.call(scr.querySelectorAll(\'[data-ref^="b:"]\'),function(e){return!e.classList.contains("tagout")}).length');
  const seq = [await shown()];
  for (let i = 0; i < 8; i++) { const m = p.locator('[data-cardmore]').first(); if (!(await m.count())) break; await m.scrollIntoViewIfNeeded(); await m.click(); await W(450); seq.push(await shown()) }
  const left = await J('[].filter.call(scr.querySelectorAll(\'[data-ref^="b:"].tagout\'),function(e){return scopeShown(tagItem(e.dataset.ref),scopeNow(),{noImp:true})}).length'), gone = await J('!ph.querySelector("[data-cardmore]")');
  ok('[more] at Quick (Prepared beyond +1) each real tap on More about this place opens more of the palace\'s card (' + seq.join(' -> ') + '), to its end (no block of its audience left out) and More is gone',
    seq.length >= 3 && seq.every((v, i) => !i || v > seq[i - 1]) && left === 0 && gone, { seq, left, gone });
  await R('D.app.depth.extraImp=VTSC.extra;ui.cardMore={};setProfile("length","classic","settings");goScreen("main",{stop:"closed"});renderAll(true);""');

  // ---------- [levels] ----------
  await R('ui.tab="global";ui.level=1;ui.op=Object.assign(ui.op||{},{"lv:looks":true,"lv:level_2":true});renderAll(true);""'); await W(500);
  const u0 = await J('undoPast.length');
  await p.locator('[data-lvl="add"]').first().scrollIntoViewIfNeeded(); await p.locator('[data-lvl="add"]').first().click(); await W(400);
  const a1 = await J('(function(){var n=D.wall.levels.length,l=D.wall.levels[n-1],fo=ed.querySelector(\'[data-fo="lv:\'+l.key+\'"]\');return{n:n,key:l.key,pr:l.priority,open:!!(fo&&fo.open),name:!!(fo&&fo.querySelector(\'[data-kw]\')),u:undoPast.length}})()');
  ok('[levels] + Add a level (a real click) adds a fourth level last (' + a1.key + ', Priority ' + a1.pr + '), its foldout open with its Name, one Undo step', a1.n === 4 && a1.pr === 4 && a1.open && a1.name && a1.u === u0 + 1, a1);
  const lm = await J('D.wall.pois.filter(function(p){return p.level==="level_2"}).map(function(p){return p.id})');
  await p.locator('[data-lvl="del|1"]').first().scrollIntoViewIfNeeded(); await p.locator('[data-lvl="del|1"]').first().click(); await W(400);
  const r1 = await J('(function(){var last=D.wall.levels[D.wall.levels.length-1].key;return{n:D.wall.levels.length,keys:D.wall.levels.map(function(l){return l.key}).join(),last:last,moved:' + JSON.stringify(lm) + '.every(function(id){return placeById(id).level===last}),u:undoPast.length}})()');
  ok('[levels] Remove on Landmark (a real click): ' + lm.length + ' places move to the last level (' + r1.last + '), one Undo step', lm.length > 0 && r1.n === 3 && r1.keys.indexOf('level_2') < 0 && r1.moved && r1.u === a1.u + 1, r1);
  await R('undo();renderAll(true);""'); await W(300);
  const r2 = await J('[D.wall.levels.map(function(l){return l.key}).join(),' + JSON.stringify(lm) + '.every(function(id){return placeById(id).level==="level_2"})]');
  ok('[levels] Undo brings Landmark and its places back', r2[0] === 'level_1,level_2,level_3,' + a1.key && r2[1], r2);

  ok('[errors] no page error', errs.length === 0, errs.slice(0, 3));
  } catch (e) { fails++; console.log('FAIL [crash] ' + String(e && e.stack || e).slice(0, 600)) } finally { await b.close() }
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
