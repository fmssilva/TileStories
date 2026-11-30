// test15a (Playwright + the installed Edge, about 1.5 min): node tests/test15a.js -> PASS/FAIL per check. Round 80 → 100 % · Time, part 2
// (calls 178, 208, 210, 211; _4.11 §8.2): the review's notes and the zoom and the day, through the developer's controls.
// [eras]   Expert's eras over the ruler at text M and L: each era's words whole in its bracket (its name, its short form or its initial),
//          none under a highlight's name; a real tap on the narrow Philippine era shows its full title (its years, how long), again hides it;
// [label]  the model's Reconstruction label never over an open control: the time control, the loupe, the city bar; back when it closes;
// [lead]   a tour step that moves time says it first: Expert "Let's move forward in time. We're in the 1580s." (the date left out when the
//          step's words say its year), Fun the lever, EN and PT; a step that moves no time says none;
// [zoom]   the zoom's own picture: the day after shows Le Bas's engraving with its caption and credit, the ground shaking none; a real pick on
//          the 09:30 stop's picture row (3.1 › Time › Highlights) shows it there, one Undo (a real click) takes it away; a use tagged to a
//          zoom hour fits only while the zoom shows that moment;
// [lit]    Lit like now: Lisbon's sunset (30 Nov about 17:17, 21 June about 21:05), the museum open 10:00-18:00; Expert's offer says the
//          sunset's minute and the hours, Fun's says neither;
// [date]   the year's sounds: 13 June the fireworks, 25 December the bells, another day none; the walk's tick plays the date's bed;
// [stops]  Before and After's Two stops: a Now stop with no picture of its own (the 1580s) shows the place's tiles, Today its picture.
// [short]  (round Time, part 3, item 214) an era's own Short name: Manueline's "Manu." at text M, the rule's "Man." at L (the ladder: name,
//          its own short, the rule's cut, the initial); typed in Languages & Terms › Eras › Medieval › Short name (real keys) the ruler
//          reads it, emptied the rule's "Med." again.
// MUTATE=1 (or a list: eras, label, lead, zpic, stops, short): no fit pass; no control check; no lead-in; no zoom picture; Now's old
// fallback; the author's short name ignored.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['eras', 'label', 'lead', 'zpic', 'stops', 'short'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15a")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");if(ui.tc)tcHide();if(ui.tl)tlClose();if(ui.city&&ui.city.on)mlClose();timeGlideStop();timeHome("home");LAB.gdToday="";LAB.clockPick=null;goScreen("main",{stop:"closed"});renderPhone(false);""';
  await R(base); await W(500);
  if (MUT.includes('eras')) await R('tcErasFit=function(){};""');
  if (MUT.includes('label')) await R('whControlsUnder=function(){return[]};""');
  if (MUT.includes('lead')) await R('sowLead=function(){return""};""');
  if (MUT.includes('zpic')) await R('tcZoomPic=function(){return""};""');
  if (MUT.includes('stops')) await R('compareNow=function(cfg){return\'<img class="ts-compare__now" alt="" src="\'+mediaSrc(cfg.after||compareStopPic("today"))+\'">\'};""');
  if (MUT.includes('short')) await R('eraShortOf=function(e){return eraShort(L(e&&e.name))};""');
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const box = 'function bx(e){var r=e.getBoundingClientRect();return{l:r.left,t:r.top,r:r.right,b:r.bottom}}function meet(a,c){return a.l<c.r-0.5&&a.r>c.l+0.5&&a.t<c.b-0.5&&a.b>c.t+0.5}';

  // ---------- [eras] ----------
  for (const t of ['m', 'l']) {
    await R(base + ';P.profile.text="' + t + '";emit("profileChanged","text");renderPhone(false);tcShow({host:"menu"});""'); await W(500);
    const e = await J('(function(){' + box + ';var hl=[].map.call(ph.querySelectorAll(".tc .ts-slider__band em"),bx);return[].map.call(ph.querySelectorAll(".tc .ts-slider__era"),function(r){var m=r.querySelector("em");return{id:r.dataset.era,w:m?m.textContent:"",form:r.dataset.form,cut:m?m.scrollWidth>m.clientWidth+0.5:true,hTall:m?m.getBoundingClientRect().height<=r.getBoundingClientRect().height+0.5:false,under:hl.some(function(h){return meet(bx(r),h)})}})})()');
    ok('[eras] text ' + t.toUpperCase() + ': five eras, each its words whole in its bracket (name, short form or initial), the bracket as tall as its words, none under a highlight\'s name: ' + e.map(x => x.w).join(' '),
      e.length === 5 && e.every(x => x.w && !x.cut && x.hTall && !x.under) && e.some(x => x.form === 'full') && e.some(x => x.form !== 'full'), e);
  }
  await R(base + ';tcShow({host:"menu"});""'); await W(400);
  await p.locator('#ph .tc [data-era="er_philippine"]').click(); await W(300);
  const t1 = await J('{cap:(ph.querySelector(".tc__era")||{}).textContent||"",pressed:(ph.querySelector(\'.tc [data-era="er_philippine"]\')||{getAttribute:function(){return""}}).getAttribute("aria-pressed"),years:timeState().years}');
  await p.locator('#ph .tc [data-era="er_philippine"]').click(); await W(300);
  const t2 = await J('{cap:!!ph.querySelector(".tc__era")}');
  ok('[eras] a real tap on the narrow Philippine era shows its full title (' + t1.cap + '), pressed, the wall\'s time unmoved; a second tap hides it',
    /^Philippine · 1580-1640 · 60 years$/.test(t1.cap) && t1.pressed === 'true' && !t2.cap, { t1, t2 });

  // ---------- [short] (round Time, part 3, item 214: an era's own Short name, the rule its fallback) ----------
  const eraW = () => J('[].map.call(ph.querySelectorAll(".tc .ts-slider__era"),function(r){var m=r.querySelector("em");return{id:r.dataset.era,w:m.textContent,form:r.dataset.form,cut:m.scrollWidth>m.clientWidth+0.5}})');
  const pick = (a, id) => a.filter(x => x.id === id)[0] || {};
  await R(base + ';tcShow({host:"menu"});""'); await W(500); const sm = await eraW();
  await R(base + ';P.profile.text="l";emit("profileChanged","text");renderPhone(false);tcShow({host:"menu"});""'); await W(500); const sl = await eraW();
  ok('[short] the Manueline era\'s own Short name "Manu." at text M (' + pick(sm, 'er_manueline').w + '); at text L, where it does not fit, the rule\'s cut "Man." (' + pick(sl, 'er_manueline').w + '), never the initial first',
    pick(sm, 'er_manueline').w === 'Manu.' && pick(sm, 'er_manueline').form === 'short' && pick(sl, 'er_manueline').w === 'Man.' && pick(sl, 'er_manueline').form === 'cut' && !pick(sl, 'er_manueline').cut, { sm, sl });
  await R(base + ';ui.tab="words";ui.level=9;ui.op["w2"]=true;ui.op["fterm:er_medieval"]=true;renderAll(false);""'); await W(600);
  const fMed = p.locator('#ed input[data-ftshort$="|en"][aria-label*="er_medieval"]').first();
  const ph0 = await fMed.getAttribute('placeholder');
  await fMed.scrollIntoViewIfNeeded(); await fMed.click(); await fMed.pressSequentially('Mdv.', { delay: 30 }); await W(900); const sTyped = await eraW();
  await fMed.fill(''); await fMed.dispatchEvent('input'); await W(900); const sClear = await eraW();
  ok('[short] Languages & Terms › Eras › Medieval › Short name (placeholder "' + ph0 + '"): typed "Mdv." the open ruler reads it (' + pick(sTyped, 'er_medieval').w + '); emptied, the rule\'s "Med." again (' + pick(sClear, 'er_medieval').w + ')',
    ph0 === 'Med. (by the rule)' && pick(sTyped, 'er_medieval').w === 'Mdv.' && pick(sClear, 'er_medieval').w === 'Med.', { ph0, sTyped, sClear });
  await R(base); await W(300);

  // ---------- [label] ----------
  const lab = async () => J('(function(){' + box + ';var L=ph.querySelector(".ts-model-wall__label .ts-recon,.wh-label .ts-recon");if(!L)return{none:true};var vis=getComputedStyle(L).visibility!=="hidden"&&getComputedStyle(L.parentElement).visibility!=="hidden";' +
    'var c=[".tc",".tlp",".ml-bar"].map(function(q){var e=ph.querySelector(q);return e?bx(e):null}).filter(Boolean);return{vis:vis,over:vis&&c.some(function(x){return meet(bx(L),x)}),n:c.length}})()');
  await R(base); await W(800); const l0 = await lab();
  await R('tcShow({host:"menu"});""'); await W(800); const l1 = await lab();
  await R('tcHide();""'); await W(800); const l2 = await lab();
  await R('tlOpen({x:ph.offsetWidth*0.3,y:ph.offsetHeight*0.62});""'); await W(800); const l3 = await lab();
  await R('tlClose();mlOpen();""'); await W(1200); const l4 = await lab(); await R('mlClose();""');
  ok('[label] the model\'s Reconstruction label: shown at rest; never over the open time control, the loupe or the city bar; back when the control closes',
    l0.vis && !l1.over && l1.n === 1 && l2.vis && !l3.over && !(l4.over), { l0, l1, l2, l3, l4 });

  // ---------- [lead] ----------
  await R(base);
  const ld = await J('(function(){var out={};["expert","fun"].forEach(function(a){P.profile.audience=a;emit("profileChanged","audience");var st=atSteps("painting");out[a]=st.filter(function(s){return s.ref==="r:r2"||s.ref==="r:r4"||s.ref==="r:r1"}).map(function(s){return{ref:s.ref,en:String(s.text.en).slice(0,64),pt:String(s.text.pt).slice(0,64),lead:!!(s.at&&s.at.timeLead)}})});P.profile.audience="expert";emit("profileChanged","audience");return out})()');
  const ex = ld.expert, fu = ld.fun, g = (a, r) => a.filter(s => s.ref === r)[0] || {};
  ok('[lead] Expert: the 1580s step says "Let\'s move forward in time. We\'re in the 1580s." first (PT "Avancemos no tempo. Estamos na década de 1580."); c. 1500\'s step, whose words say its year, only "Let\'s step back in time."; a step that moves no time none',
    /^Let's move forward in time\. We're in the 1580s\. /.test(g(ex, 'r:r4').en) && /^Avancemos no tempo\. Estamos na década de 1580\. /.test(g(ex, 'r:r4').pt) &&
    /^Let's step back in time\. (?!We're)/.test(g(ex, 'r:r2').en) && /^Recuemos no tempo\. (?!Estamos)/.test(g(ex, 'r:r2').pt) && g(ex, 'r:r1').ref && !g(ex, 'r:r1').lead, ld);
  ok('[lead] Fun: the guide pulls the lever, back then forward ("Hold on tight: I\'m pulling the time lever, and back we go!", "One more pull of the time lever, and forward we go!"), EN and PT',
    /^Hold on tight: I'm pulling the time lever, and back we go! /.test(g(fu, 'r:r2').en) && /^Segura-te bem: vou puxar a alavanca do tempo/.test(g(fu, 'r:r2').pt) &&
    (!g(fu, 'r:r4').ref || /^One more pull of the time lever, and forward we go! /.test(g(fu, 'r:r4').en)), ld);

  // ---------- [zoom] ----------
  const zp = async () => J('(function(){var f=ph.querySelector(".tc__zpic");return f?{id:f.dataset.zpic,cap:f.textContent,w:f.querySelector("img").naturalWidth}:null})()');
  await R(base + ';tcShow({host:"menu"});var h=axisHighlights("years")[0];setTime("years",hlSpanV("years",h).v0,"visitor");setZoom(h.id,4,"visitor");""'); await W(1200);
  const z4 = await zp();
  await R('setZoom(axisHighlights("years")[0].id,1,"visitor");""'); await W(400); const z1 = await zp();
  ok('[zoom] the day after shows Le Bas\'s engraving under the zoom\'s ruler, its caption and credit (' + (z4 && z4.cap) + '); the ground shaking none',
    !!z4 && z4.id === 'lebas_patriarchal_square' && z4.w > 300 && /Le Bas, 1757/.test(z4.cap) && /in ruins/.test(z4.cap) && z1 === null, { z4, z1 });
  await R('ui.tab="places";ui.level=9;["wall:time","tm:years","tmh:years","tmhl:hl_quake"].forEach(function(k){ui.op[k]=true});renderAll(false);""'); await W(500);
  const sel = p.locator('#ed select[data-sel$=".highlights.0.zoom.stops.0.pic"]').first();
  await sel.scrollIntoViewIfNeeded(); await sel.selectOption('media:lebas_patriarchal_tower'); await W(400);
  await R('setZoom(axisHighlights("years")[0].id,0,"visitor");""'); await W(500); const z0 = await zp();
  await p.locator('#undo').first().click(); await W(500); await R('if(!ui.tc)tcShow({host:"menu"});setZoom(axisHighlights("years")[0].id,0,"visitor");tcDraw();""'); await W(400); const z0u = await zp();
  ok('[zoom] a real pick on 09:30 · its picture (3.1 › Time › Highlights) shows the tower\'s engraving at 09:30; one Undo (a real click) takes it away',
    !!z0 && z0.id === 'lebas_patriarchal_tower' && z0u === null, { z0, z0u });
  const uz = await J('(function(){var u={cue:"time",when:{axis:"years",to:"1755"}};twlWhenPut(u,"zoom",{zoom:"hl_quake",stops:["z_fire"]});var H=axisHighlights("years")[0],a=whenFits(u.when);setZoom(H.id,3,"visitor");var b=whenFits(u.when);twlWhenPut(u,"zoom",null);return{when:u.when,a:a,b:b}})()');
  ok('[zoom] a use tagged to Noon of the quake\'s zoom (its years kept beside it) fits only while the zoom shows Noon; untagged, its years alone stay',
    uz.a === false && uz.b === true && uz.when && uz.when.axis === 'years' && uz.when.to === '1755', uz);

  // ---------- [lit] ----------
  const sun = await J('(function(){var L0=SUN_RULES.lisbon,d1=new Date(Date.UTC(2026,10,30,12)),d2=new Date(Date.UTC(2026,5,21,12));return{nov:hhmm(sunsetMin(d1,L0[0],L0[1],tdLisbonOffset(d1))),jun:hhmm(sunsetMin(d2,L0[0],L0[1],tdLisbonOffset(d2))),o:[venueOpen(599,{open:"10:00",close:"18:00"}),venueOpen(600,{open:"10:00",close:"18:00"}),venueOpen(1079,{open:"10:00",close:"18:00"}),venueOpen(1080,{open:"10:00",close:"18:00"})]}})()');
  const mins = s => +s.slice(0, 2) * 60 + +s.slice(3);
  ok('[lit] Lisbon\'s sunset: 30 November ' + sun.nov + ' (the almanac 17:17), 21 June ' + sun.jun + ' (21:05); the museum open from 10:00 until 18:00',
    Math.abs(mins(sun.nov) - mins('17:17')) <= 4 && Math.abs(mins(sun.jun) - mins('21:05')) <= 4 && sun.o.join() === 'false,true,true,false', sun);
  const offer = async a => { await R(base + ';P.profile.audience="' + a + '";emit("profileChanged","audience");LAB.gdToday="2026-11-30";LAB.clockPick="dusk";tdOfferShow({kind:"hour",stop:"dusk",line:"tm_offer_dusk"});""'); await W(400);
    return J('(ph.querySelector(".td-offer .ts-message__sub")||{}).textContent||""'); };
  const oe = await offer('expert'), of = await offer('fun'); await R('tdOfferHide();""');
  ok('[lit] Expert\'s offer at dusk says the sunset\'s minute and the museum\'s hours ("' + oe + '"); Fun\'s neither',
    /^Sunset in Lisbon today: 17:1\d · The museum is open until 18:00$/.test(oe) && of === '', { oe, of });

  // ---------- [date] ----------
  const dt = await J('(function(){var o={};["2026-06-13","2026-12-25","2026-11-30"].forEach(function(d){LAB.gdToday=d;var s=swDateSound();o[d.slice(5)]=s?s.clip:""});LAB.gdToday="2026-06-13";ui.camX=ui.camX||0;swTick();var n=soundWalkNow()||{};o.tick={date:n.date,g:n.g&&n.g.date,why:n.why};LAB.gdToday="";return o})()');
  ok('[date] the year\'s sounds: 13 June the distant fireworks, 25 December the bells, 30 November none; the walk\'s tick on 13 June hears the date (its gain, or the walk\'s reason to be silent)',
    dt['06-13'] === 'media:sfx_june13_fireworks' && dt['12-25'] === 'media:sfx_christmas_bells' && dt['11-30'] === '' && dt.tick.date === '06-13' && (dt.tick.g > 0 || !!dt.tick.why), dt);

  // ---------- [stops] ----------
  const cs = await J('(function(){var a=compareStopsCfg({source:"stops",bstop:"c1700",astop:"y1580"},"painting"),b=compareStopsCfg({source:"stops",bstop:"c1700",astop:"today"},"painting"),d=document.createElement("div");d.innerHTML=compareHtml(a,{},"inline");var e=document.createElement("div");e.innerHTML=compareHtml(b,{},"inline");' +
    'return{a:{tiles:a.nowTiles,now:(d.querySelector(".ts-compare__now")||{}).tagName,lab:(d.querySelector(".ts-compare__label--now")||{}).textContent},b:{tiles:b.nowTiles,now:(e.querySelector(".ts-compare__now")||{}).tagName,src:(e.querySelector("img.ts-compare__now")||{}).getAttribute?e.querySelector("img.ts-compare__now").getAttribute("src"):""}}})()');
  ok('[stops] Two stops: Now on the 1580s (no picture of its own) shows the place\'s tiles under its own label (' + cs.a.lab + '); Now on Today its picture',
    cs.a.tiles === true && cs.a.now === 'SPAN' && /1580s/.test(cs.a.lab) && cs.b.tiles === false && cs.b.now === 'IMG' && !!cs.b.src, cs);

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL crashed: ' + (e && e.stack || e)); }
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
