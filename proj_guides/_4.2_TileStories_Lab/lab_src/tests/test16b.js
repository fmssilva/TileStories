// test16b (Playwright + the installed Edge, about 2 min): node tests/test16b.js -> PASS/FAIL per check. Round V7c, the Glass style.
// [letter]   the rule per letter (components/ds-scenes.js dsLetterPass, 30 §3.5): 95 % of a letter's strokes at the threshold and none under
//            3:1 (icons and large words: 95 % at 3:1); the pure rule on four letters.
// [measure]  the measure on drawn grounds (dsInkMeasure with the capture with the ink): a white letter H on a dark ground with a white speck
//            in its counter fails the worst pixel and passes per letter; the same letter on a white ground fails both.
// [floor]    specimen e (the AR screen, App › 1.2.1 Tokens › Glass's ▸) in Premium dark: the readability floor measured on V6's walls
//            (glassFloorMeasure); the Glass opacity typed under it: the row's warning (the value kept); at the default (0.92): no warning.
// [onetoken] on specimen e every translucent ground over the camera is the one glass colour (glassLocalDensities: none of its own).
// [options]  1.2.10 Materials › Glass by real clicks: Volume Off takes the volume away (no ts-glass-vol, the AR panel's shadow changes);
//            Cloud On lays the cloud (its noise over the lower density), Cloud drift On moves it, Reduce Motion keeps it still; one Undo step each.
// [newmat]   + New material: Cancel makes nothing; Create material makes the copy (its options the base's), read only (no control) until a
//            style wears it; picked in Tokens › Glass › Glass material, the style wears it; Undo.
// MUTATE=letter: the rule without its 3:1 floor -> [letter] red. MUTATE=floor: the warning ignores the floor -> [floor] red.
//   MUTATE=density: the AR panel at an alpha of its own -> [onetoken] red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 2000) : '')); };
  const MUT = process.env.MUTATE || '';
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now();
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t16b")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.app.welcome.on=false;D.card.hints.on=false;emit("profileChanged","t16b");""');
    if (MUT === 'letter') { await R('dsLetterPass=function(rs,need){var ok=rs.filter(function(r){return r>=need}).length;return ok/rs.length>=0.95};""'); console.log('MUTATION: letter') }
    if (MUT === 'floor') { await R('var _gm=glassFloorMeasure;glassFloorMeasure=function(){return _gm().then(function(f){if(f)f.floor=0;return f})};""'); console.log('MUTATION: floor') }

    // ---------- [letter] ----------
    const lp = await J('(function(){var f=function(a,n,b,m){var r=[];for(var i=0;i<a;i++)r.push(n);for(i=0;i<b;i++)r.push(m);return r};return[dsLetterPass(f(20,5,0,0),4.5),dsLetterPass(f(19,5,1,3.2),4.5),dsLetterPass(f(18,5,2,4),4.5),dsLetterPass(f(19,5,1,2.9),4.5),dsLetterPass(f(19,4,1,2),3)]})()');
    ok('[letter] all strokes at 5:1 pass; 95 % with one at 3.2 pass; 90 % fail; 95 % with one at 2.9 fail (none under 3:1); an icon at 95 % of 3:1 passes', JSON.stringify(lp) === '[true,true,false,false,true]', lp);

    // ---------- [measure] ----------
    const ms = await J(`(function(){var pr=ph.getBoundingClientRect(),w=Math.round(pr.width),h=60,mk=function(ground,speck,ink){var cv=document.createElement("canvas");cv.width=w;cv.height=h;var x=cv.getContext("2d");x.fillStyle=ground;x.fillRect(0,0,w,h);
        if(speck){x.fillStyle="#fff";x.fillRect(29,10,3,3)}if(ink){x.font="700 40px Arial";x.fillStyle="#fff";x.textBaseline="top";x.fillText("H",14,8)}return cv.toDataURL("image/png").split(",")[1]},
      part=function(){return[{what:"H",kind:"text",ink:[255,255,255,1],box:{x:12,y:6,w:34,h:42},letters:[{x:12,y:6,w:34,h:42}]}]};
      return Promise.all([dsInkMeasure(mk("#202020",true,false),part(),mk("#202020",true,true)),dsInkMeasure(mk("#f2f2f2",false,false),part(),mk("#f2f2f2",false,true))])})()`);
    ok('[measure] a white H on dark with a white speck in its counter: the worst pixel fails (' + (ms[0].worst[0] || {}).ratio + ':1), per letter it passes', ms[0].parts === 1 && (ms[0].worst[0] || {}).ratio < 4.5 && ms[0].fails.length === 0 && ms[0].byLetter === 1, ms[0]);
    ok('[measure] the same H on a white ground: it fails per letter too', ms[1].fails.length === 1 && /failed/.test(ms[1].fails[0].letters || ''), ms[1]);

    // ---------- [floor] + [onetoken] ----------
    await R('P.profile.theme="premium";P.profile.mode="dark";emit("profileChanged","t16b");renderAll(false);""'); await W(300);
    if (MUT === 'density') { await R('var st=document.createElement("style");st.textContent="#ph .ar-panel{background:rgba(26,27,30,.5)!important}";document.head.appendChild(st);""'); console.log('MUTATION: density') }
    await R('kitSpecOpen("e");""'); await W(1500);
    const f = await J('glassFloorMeasure()');
    const loc = await J('glassLocalDensities()');
    ok('[onetoken] specimen e: every translucent ground over the camera is the glass colour (none of its own)', Array.isArray(loc) && loc.length === 0, loc);
    ok('[floor] specimen e, Premium dark: the floor measured on V6\'s walls (' + (f && Math.round(f.floor * 100)) + ' %, the ' + (f && f.wall) + ' wall, ' + (f && f.n) + ' letters)', !!f && f.n >= 20 && f.floor > 0.5 && f.floor <= 0.92 && !f.unreached, f);
    await R('ui.tab="app";ui.level=1;ui.stylesPane="style";ui.stylesTab="";ui.op=Object.assign(ui.op||{},{"n:1.2":true,"n:1.2.1":true,"ap:look":true});renderAll(false);""'); await W(500);
    const num = '#ed input[type="number"][data-num="@D.app.theme.glassOpacity"]';
    const typeOp = async v => { for (let k = 0; k < 3; k++) { try { await W(500); await p.locator(num).first().scrollIntoViewIfNeeded(); await p.locator(num).first().fill(String(Math.round(v * 100))); await p.locator(num).first().press('Enter'); await W(600); return } catch (e) { if (k === 2) throw e } } };   // the floor's measure redraws the Editor once
    const lowV = f ? Math.max(0.5, Math.round((f.floor - 0.1) * 100) / 100) : 0.5;
    await typeOp(lowV);
    const w1 = await J('{v:pv("D.app.theme.glassOpacity",{theme:"premium",mode:"dark"}),warn:!!ed.querySelector("[data-glass-warn=\\"dark\\"]"),css:themeGlassAt("glass","dark").css}');
    ok('[floor] typed under the floor (' + lowV + '): the warning under the row, the value kept', w1.warn && +w1.v === lowV, w1);
    await typeOp(0.92);
    const w2 = await J('{v:pv("D.app.theme.glassOpacity",{theme:"premium",mode:"dark"}),warn:!!ed.querySelector("[data-glass-warn]")}');
    ok('[floor] at the default (0.92): no warning', !w2.warn && +w2.v === 0.92, w2);
    const shown = await R(`(function(){var n=ed.querySelector('${num}');return n?n.value+'|'+(n.nextElementSibling?n.nextElementSibling.textContent:''):''})()`);
    ok('[floor] the field reads as a percentage like its Light / Dark label (V7d): 92 %', shown === '92|%', shown);

    // ---------- [options] ----------
    await R('ui.stylesPane="materials";ui.op=Object.assign(ui.op||{},{"ap:mat":true,"ap:mat:glass":true});renderAll(false);kitSpecOpen("e");""'); await W(1200);
    const sh0 = await J('getComputedStyle(ph.querySelector(".ar-panel")).boxShadow');
    const u0 = await J('undoPast.length');
    const seg = async (k, v) => { const s = `#ed [data-set="@D.app.materials.glass.${k}"][data-v="${v}"]`; for (let i = 0; i < 3; i++) { try { await W(400); await p.locator(s).first().scrollIntoViewIfNeeded(); await p.locator(s).first().click(); await W(600); return } catch (e) { if (i === 2) throw e } } };   // the floor's measure redraws the Editor once
    await seg('volume', 'off');
    const o1 = await J('{vol:ph.classList.contains("ts-glass-vol"),sh:getComputedStyle(ph.querySelector(".ar-panel")).boxShadow,u:undoPast.length}');
    ok('[options] Volume Off: no volume class, the AR panel\'s shadow changes, one Undo step', !o1.vol && o1.sh !== sh0 && o1.u === u0 + 1, [sh0, o1]);
    await seg('volume', 'on'); await seg('cloud', 'on');
    const o2 = await J('{cl:ph.classList.contains("ts-glass-cloud"),bg:getComputedStyle(ph.querySelector(".ar-panel")).backgroundImage.slice(0,20)}');
    ok('[options] Cloud On: the cloud class, its noise laid over the glass', o2.cl && /url\(/.test(o2.bg), o2);
    await seg('drift', 'on');
    const o3 = await J('{dr:ph.classList.contains("ts-glass-drift"),an:getComputedStyle(ph.querySelector(".ar-panel")).animationName}');
    await R('P.profile.motion="reduced";emit("profileChanged","t16b");renderAll(false);kitSpecOpen("e");""'); await W(1000);
    const o4 = await J('getComputedStyle(ph.querySelector(".ar-panel")).animationName');
    await R('P.profile.motion="follow";emit("profileChanged","t16b");""');
    ok('[options] Cloud drift On: the cloud moves; under Reduce Motion it stays still', o3.dr && o3.an === 'ts-glass-drift' && o4 === 'none', [o3, o4]);
    await R('D.app.materials.glass.cloud="off";D.app.materials.glass.drift="off";emit("configChanged");renderAll(false);""'); await W(300);

    // ---------- [newmat] ----------
    const n0 = await J('Object.keys(D.app.materials).length');
    await p.locator('#ed [data-matnew]').first().scrollIntoViewIfNeeded(); await p.locator('#ed [data-matnew]').first().click(); await W(300);
    await p.locator('#kpop .kpop__acts [data-kpop="cancel"]').click(); await W(300);
    const n1 = await J('Object.keys(D.app.materials).length');
    ok('[newmat] + New material, Cancel: nothing made, the popup gone', n1 === n0 && !(await J('!!document.getElementById("kpop")')), [n0, n1]);
    await p.locator('#ed [data-matnew]').first().click(); await W(300);
    await p.locator('#kpop [data-nm="name"]').fill('Frosted'); await W(100);
    const u1 = await J('undoPast.length');
    await p.locator('#kpop [data-kpop="create"]').click(); await W(500);
    const nm = await J('{m:D.app.materials.frosted||null,u:undoPast.length,ro:(function(){var f=ed.querySelector(\'[data-fo="ap:mat:frosted"]\');return f?{t:f.textContent.indexOf("no style yet")>=0,ctl:f.querySelectorAll("[data-set],input,select").length}:null})()}');
    ok('[newmat] Create material (Frosted): the copy of Glass with its options, read only (no control) until a style wears it, one Undo step', nm.m && nm.m.base === 'glass' && nm.m.volume === 'on' && nm.ro && nm.ro.t && nm.ro.ctl === 0 && nm.u === u1 + 1, nm);
    await R('ui.stylesPane="style";ui.op=Object.assign(ui.op||{},{"n:1.2.1":true,"ap:look":true});renderAll(false);""'); await W(400);
    const ms0 = '#ed select[data-sel="@D.theme.styles.0.material"]';
    await p.locator(ms0).first().scrollIntoViewIfNeeded(); await p.locator(ms0).first().selectOption('frosted'); await W(400);
    const pk = await J('{m:themeStyleMaterial("glass"),by:materialWornBy("frosted").map(function(s){return s.key})}');
    ok('[newmat] picked in Tokens › Glass › Glass material: Glass wears Frosted', pk.m === 'frosted' && pk.by.join() === 'glass', pk);
    await p.locator('#undo').click(); await W(300);
    ok('[newmat] Undo: Glass wears Glass again', (await J('themeStyleMaterial("glass")')) === 'glass');
  } catch (e) { fails++; console.log('FAIL exception ' + (e && e.stack || e)) }
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  process.exit(fails ? 1 : 0);
})();
