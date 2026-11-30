// test14z (Playwright + the installed Edge, about 3 min): node tests/test14z.js -> PASS/FAIL per check. Round 80 → 100 % · The wall and
// Time (calls 178, 207, 208; _4.11 §8.1, §8.2, §9 q9): the wall's time made safe and whole, through the developer's controls.
// [ids]    the wall at 1758, Places › The wall's time › Automatic › Accept (a real click) adds a stop before it: the wall stays at 1758 (its
//          stop's index one on); Undo (a real click) takes the stop away: still 1758, never home (G.time holds stop ids);
// [rules]  3.1 › Rules › Home after a pause (a real pick, 10 min): an 11-minute pause, then a real tap on the phone: the wall home; Never:
//          it stays; one control on screen: the control's Today's city (a real click) closes the control, Through time from the ✦ menu
//          (a real tap) closes the city bar;
// [looks]  one look system: Library › 5.2 › Looks by kind lists Time of day looks (3), Dusk's Strength typed (a real key) reaches the wall's
//          look through the resolver, one Undo puts it back; Dusk warm (a mid grey's red over its blue by 40+), never darker; a second
//          Day axis is a build problem (one dial a wall);
// [dial]   Fun: the dial a lever (its handle and hub); the arrows (real keys) to night: the guide yawns (its line, the open mouth); Expert:
//          no lever, no yawn;
// [ruler]  Fun's ruler: every tick's words inside the control (the first one too) and clear of the next one's, each tick its picture, the guide on the thumb;
//          Expert's: the eras above the track, True spacing (a real click) puts the ticks by their years (c. 1700 at 63 %);
// [card]   the palace's card at 1758: In 1758 and "In 1758: in ruins"; a block whose When is 1758 comes first in its section away from
//          home, in its place at home; the Timeline's Now and the Header's Split read their pictures from the data;
// [wall]   a lost place's tag: Short "–1755" at rest, "until 1755" in focus, Full always; the camera at 0.3: no page error.
// MUTATE=1 (or a list: ids, pause, one, cond, eras, lever, ends): the clock by index; no pause rule; both controls; no condition line;
//   no eras; no lever; the first tick centred on the track's end. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['ids', 'pause', 'one', 'cond', 'eras', 'lever', 'ends'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t14z")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="expert";P.profile.motion="phone";P.profile.text="m";P.profile.length="classic";emit("profileChanged","audience");if(ui.tc)tcHide();if(ui.city&&ui.city.on)mlClose();timeGlideStop();timeHome("home");goScreen("main",{stop:"closed"});renderPhone(false);""';
  await R(base); await W(500);
  if (MUT.includes('ids')) await R('timePos=function(A,v){return{id:A.stops[0].id,k:+v,y:null}};G.time=null;""');
  if (MUT.includes('pause')) await R('timePauseHome=function(){return false};""');
  if (MUT.includes('one')) await R('timeRules=function(){return{home_min:30,oneControl:false}};""');
  if (MUT.includes('cond')) await R('tcdCondHtml=function(){return""};""');
  if (MUT.includes('eras')) await R('tcEras=function(){return[]};""');
  if (MUT.includes('lever')) await R('tdLever=function(){return""};""');
  if (MUT.includes('ends')) await p.addStyleTag({ content: '.ts-slider__tick--start em,.ts-slider__tick--end em{left:50%!important;right:auto!important;translate:-50% 0!important}' });
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const openNode = async ops => { await R('ui.tab="places";ui.level=9;' + ops.map(o => 'ui.op["' + o + '"]=true;').join('') + 'renderAll(false);""'); await W(400); };

  // ---------- [ids] ----------
  await R('setTime("years",stopIndex("years","rebuild"),"visitor");""');
  await openNode(['wall:time', 'tm:years']);
  const a0 = await J('{v:timeState().years,id:timeState().pos.years.id,n:axisOf("years").stops.length,first:(tmProposals()[0]||{}).date}');
  await p.locator('#ed [data-tmacc="0"]').first().scrollIntoViewIfNeeded(); await p.locator('#ed [data-tmacc="0"]').first().click(); await W(500);
  const a1 = await J('{v:timeState().years,id:axisOf("years").stops[timeStop("years",timeState().years)].id,n:axisOf("years").stops.length,year:timeYear("years",timeState().years)}');
  await p.locator('#undo').first().click(); await W(500);
  const a2 = await J('{v:timeState().years,id:axisOf("years").stops[timeStop("years",timeState().years)].id,n:axisOf("years").stops.length,year:timeYear("years",timeState().years),away:timeAway()}');
  ok('[ids] the wall at 1758: Accept (a real click, ' + a0.first + ') adds a stop before it, the wall stays at 1758 (its index one on); Undo (a real click) takes it away: still 1758, never home',
    a0.id === 'rebuild' && a1.n === a0.n + 1 && a1.id === 'rebuild' && a1.year === 1758 && a1.v === a0.v + 1 && a2.n === a0.n && a2.id === 'rebuild' && a2.year === 1758 && a2.away, { a0, a1, a2 });

  // ---------- [rules] ----------
  await R(base); await openNode(['wall:time', 'tm:rules']);
  const sel = '#ed [data-sel$="D.wall.time.rules.home_min"]';
  await p.locator(sel).first().scrollIntoViewIfNeeded(); await p.locator(sel).first().selectOption('10'); await W(300);
  await R('goScreen("main",{stop:"closed"});setTime("years",stopIndex("years","rebuild"),"visitor");TM_PAUSE.last=Date.now()-11*60000;renderPhone(false);""'); await W(300);
  const box = await p.locator('#ph').boundingBox();
  await p.mouse.click(box.x + box.width / 2, box.y + box.height * 0.3); await W(500);
  const r1 = await J('{rule:D.wall.time.rules.home_min,away:timeAway(),y:timeYear("years",timeState().years)}');
  await p.locator(sel).first().selectOption('0'); await W(300);
  await R('goScreen("main",{stop:"closed"});tapClose();setTime("years",stopIndex("years","rebuild"),"visitor");TM_PAUSE.last=Date.now()-120*60000;renderPhone(false);""'); await W(300);
  await p.mouse.click(box.x + box.width / 2, box.y + box.height * 0.3); await W(500);
  const r2 = await J('{rule:D.wall.time.rules.home_min,away:timeAway()}');
  ok('[rules] Home after a pause, 10 min (a real pick): 11 minutes paused, a real tap: the wall home; Never: two hours paused, it stays at 1758', +r1.rule === 10 && r1.away === false && +r2.rule === 0 && r2.away === true, { r1, r2 });
  await R(base + ';D.wall.time.rules.home_min=30;tcShow({host:"menu"});setTime("years",stopIndex("years","today"),"visitor");tcDraw();""'); await W(600);
  const hasSee = await R('!!ph.querySelector(\'.tc [data-ml="see"]\')');
  if (hasSee) { await p.locator('#ph .tc [data-ml="see"]').first().click(); await W(1200); }
  const o1 = await J('{tc:!!ui.tc,city:!!(ui.city&&ui.city.on),bar:!!ph.querySelector(".ml-bar")}');
  await R('gbMenu(true);""'); await W(400); const hasTime = await R(`!!ph.querySelector('[data-gbgo="time"]')`);
  if (hasTime) { await p.locator('#ph [data-gbgo="time"]').first().click(); await W(800); } else await R('gbMenu(false);""');
  const o2 = await J('{tc:!!ui.tc,city:!!(ui.city&&ui.city.on)}');
  ok('[rules] one control on screen: the control\'s Today\'s city (a real click) closes the control (the bar alone); Through time from the ✦ menu (a real tap) closes the city bar',
    hasSee && !o1.tc && o1.city && hasTime && !o2.city && o2.tc, { hasSee, o1, hasTime, o2 });

  // ---------- [looks] ----------
  await R(base + ';ui.tab="library";ui.level=9;ui.op={};ui.op["lk:looks"]=true;ui.op["lk:k:time-of-day"]=true;ui.op["lk:l:tod_dusk"]=true;renderAll(false);""'); await W(500);
  const kind = await R('(ed.querySelector(\'[data-fo="lk:k:time-of-day"] > summary\')||{}).textContent||""');
  const di = await R('D.effects.looks.findIndex(function(l){return l.id==="tod_dusk"})');
  const num = '#ed input.u[data-num="@D.effects.looks.' + di + '.o.grade.k"]';
  const k0 = await R('dayLookOf("tod_dusk").grade.k');
  const hasNum = await p.locator(num).count();
  if (hasNum) { await p.locator(num).first().scrollIntoViewIfNeeded(); await p.locator(num).first().fill('0.3'); await p.locator(num).first().press('Enter'); await W(400); }
  const k1 = await J('[D.effects.looks[' + di + '].o.grade.k,dayLookOf("tod_dusk").grade.k]');
  await p.locator('#undo').first().click(); await W(400);
  const k2 = await R('dayLookOf("tod_dusk").grade.k');
  const warm = await J('(function(){var d=dayLookOf("tod_dusk"),q=dayPixel([160,160,160],d,1),w=0;for(var v=0;v<=255;v+=15){var x=dayPixel([v,v,v],d,1);if(x[0]<v||x[1]<v||x[2]<v)w++}return{q:q,darker:w,kind:d.fx&&d.fx.form}})()');
  const two = await J('(function(){var A=JSON.parse(JSON.stringify(axisOf("day")));A.id="day2";D.wall.time.axes.push(A);var pr=timeProblems({});D.wall.time.axes.pop();return pr.filter(function(x){return/one day, one dial/.test(x)}).length})()');
  ok('[looks] Library › 5.2 › Looks by kind: "' + kind.trim() + '"; Dusk\'s Strength typed 0.3 (a real key) reaches the wall\'s look through the resolver; one Undo puts back ' + k0,
    /^Time of day looks · 3 looks$/.test(kind.trim()) && hasNum && k1[0] === 0.3 && k1[1] === 0.3 && k2 === k0, { kind, hasNum, k0, k1, k2 });
  // the P10.13 print's dusk (a screen of [247, 186, 110] at 0.42) lifted a mid grey's red over its blue by 21: faint on the phone; now twice that
  ok('[looks] Dusk reads warm (a mid grey pixel: its red over its blue by 40+, twice the faint dusk of the P10.13 print), never darker than the painting; a second Day axis is a build problem (one dial a wall)', warm.q[0] - warm.q[2] >= 40 && warm.darker === 0 && two === 1, { warm, two });

  // ---------- [dial] ----------
  await R(base + ';setProfile("audience","fun");tcShow({host:"menu"});""'); await W(500);
  const lev = await J('{lever:!!ph.querySelector(".tc-day--lever .tc-day__lever"),hub:!!ph.querySelector(".tc-day__hub")}');
  await p.locator('#ph .tc [data-tcday]').first().focus();
  for (let i = 0; i < 2; i++) { await p.keyboard.press('ArrowRight'); await W(1400); }
  const y1 = await J('{day:timeState().day,night:stopIndex("day","night"),yawn:!!ui.yawnT,mood:azMood(),said:!!TD.said.yawn}');
  await R(base + ';tcShow({host:"menu"});""'); await W(400);
  await p.locator('#ph .tc [data-tcday]').first().focus();
  for (let i = 0; i < 2; i++) { await p.keyboard.press('ArrowRight'); await W(1400); }
  const y2 = await J('{day:timeState().day,yawn:!!TD.said.yawn,lever:!!ph.querySelector(".tc-day__lever")}');
  ok('[dial] Fun: the dial a lever (its handle, its hub); two arrows (real keys) to night: the guide yawns (the open mouth); Expert: no lever, no yawn',
    lev.lever && lev.hub && y1.day === y1.night && y1.said && y1.mood === 'surprised' && y2.day === y1.night && !y2.yawn && !y2.lever, { lev, y1, y2 });

  // ---------- [ruler] ----------
  await R(base + ';setProfile("audience","fun");tcShow({host:"menu"});""'); await W(600);
  const fr = await J('(function(){var t=ph.querySelector(".tc"),r=t.getBoundingClientRect(),ems=[].slice.call(t.querySelectorAll(\'[data-tc="v"] .ts-slider__tick em\'));return{ticks:ems.map(function(e){var q=e.getBoundingClientRect();return[e.textContent,Math.round(q.left-r.left),Math.round(r.right-q.right),Math.round(q.left),Math.round(q.right)]}),pics:t.querySelectorAll(\'[data-tc="v"] .ts-slider__tick em svg\').length,guide:!!t.querySelector(".ts-slider__thumb .tc__guide img")}})()');
  ok('[ruler] Fun\'s ruler: every tick\'s words inside the control (the first, ' + (fr.ticks[0] || [])[0] + ', too) and clear of the next one\'s, each tick its picture, the guide on the thumb',
    fr.ticks.length >= 4 && fr.ticks.every(t => t[1] >= 0 && t[2] >= 0) && fr.ticks.every((t, i) => i === 0 || !t[0] || !fr.ticks[i - 1][0] || t[3] >= fr.ticks[i - 1][4]) && fr.pics === fr.ticks.length && fr.guide, fr);
  await R(base + ';tcShow({host:"menu"});""'); await W(600);
  const er = await J('{eras:[].map.call(ph.querySelectorAll(".tc .ts-slider__era"),function(e){return e.getAttribute("title")}),at:(ph.querySelectorAll(\'.tc [data-tc="v"] .ts-slider__tick\')[3]||{style:{}}).style.left}');
  await p.locator('#ph .tc [data-tc="spacing"]').first().click(); await W(500);
  const tr = await J('{on:!!ph.querySelector(\'.tc [data-tc="v"][data-spacing="true"]\'),at:(ph.querySelectorAll(\'.tc [data-tc="v"] .ts-slider__tick\')[3]||{style:{}}).style.left,want:Math.round((1700-1147)/(TIME_NOW_Y-1147)*1000)/10}');
  ok('[ruler] Expert\'s ruler: the eras above the track (' + er.eras.length + ', each its years and length); True spacing (a real click): c. 1700\'s tick by its year (' + tr.at + ', ' + tr.want + '% wanted), not the 4th of 7 equal steps (' + er.at + ')',
    er.eras.length >= 4 && er.eras.every(t => /years$/.test(t)) && tr.on && Math.abs(parseFloat(tr.at) - tr.want) < 0.6 && er.at === '50%', { er, tr });

  // ---------- [card] ----------
  await R(base + ';pointOpen("painting");setTime("years",stopIndex("years","rebuild"),"visitor");goScreen("main",{stop:"full"});renderPhone(false);""'); await W(900);
  const cd = await J('{chip:(ph.querySelector("[data-tmchip]")||{}).textContent||"",cond:(ph.querySelector(".tm-cond")||{}).textContent||""}');
  const re = await J('(function(){var runs=cardRuns(),r=runs.filter(function(x){return x.blocks.length>1})[0],last=r.blocks[r.blocks.length-1];last.when={axis:"years",from:"1758",to:"1758"};var away=cardRuns().filter(function(x){return x.sec.id===r.sec.id})[0].blocks.map(function(b){return b.id});timeHome("home");var home=cardRuns().filter(function(x){return x.sec.id===r.sec.id})[0].blocks.map(function(b){return b.id});delete last.when;return{id:last.id,away:away,home:home}})()');
  const pics = await J('(function(){var tw=kindWords(D.poi.card.filter(function(b){return b.kind==="timeline"})[0]||{kind:"timeline"},"timeline");return{now:tw.nowPic||"",then:D.poi.hero.then,now2:D.poi.hero.pic2}})()');
  ok('[card] the palace\'s card at 1758: "' + cd.chip.trim() + '" and "' + cd.cond + '"; a block whose When is 1758 comes first in its section away from home, in its place at home; the Timeline\'s Now and the Split\'s pictures from the data',
    /1758/.test(cd.chip) && cd.cond === 'In 1758: in ruins' && re.away[0] === re.id && re.home[re.home.length - 1] === re.id && pics.now === 'media:h7_act4_today' && pics.then === 'media:paco_before_1755' && !!pics.now2, { cd, re, pics });

  // ---------- [wall] ----------
  await R(base + ';setTime("years",stopIndex("years","today"),"visitor");""'); await W(300);
  const tg = await J('(function(){var p=D.wall.pois.filter(function(x){return x.id==="ribeira_palace"})[0],o={};["short","full","focus"].forEach(function(k){D.wall.timeMarkers.tag=k;var t=twlPlace(p,performance.now()/1000);o[k]=[t.tag,t.tagFocus]});D.wall.timeMarkers.tag="short";return o})()');
  await R('ui.camZoom=0.3;renderPhone(false);worldKick();""'); await W(1500);
  const z = await J('{w:worldCanvas().width,errs:0}'); await R('ui.camZoom=1;timeHome("home");renderPhone(false);""');
  ok('[wall] a lost place\'s tag: Short "' + tg.short[0] + '" at rest and "' + tg.short[1] + '" in focus; Full always; On focus none at rest; the camera at 0.3 draws with no page error',
    tg.short[0] === '–1755' && tg.short[1] === 'until 1755' && tg.full[0] === 'until 1755' && tg.focus[0] === '' && tg.focus[1] === 'until 1755' && z.w > 0 && errs.length === 0, { tg, z, errs: errs.slice(0, 3) });
  } catch (e) { fails++; console.log('FAIL crashed: ' + e.message) }
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
