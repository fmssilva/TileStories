// test13h (about 3.5 min, Edge over the local server): node tests/test13h.js -> PASS/FAIL per check. Round P10.6 (calls 118 c, 137; study
// _4.5 G4, G8, G9, §5.5; _4.5.1 §6's P10.6 row): put the tiles back, Fun's quest "Azu's lost tiles", the family roles, call 137 (a) and (b)
// and the P10.5 review's four marks, by real clicks, drags and taps on the Lab page.
// [scene]    the console's wt_quest passes (Play offers the quest, the sneeze, the roles, a find held, its tile dragged back with a clink,
//            Pass the phone!, a hint to I'll show you, the end with its stamps and stars, Put the tiles back alone from 6.2's Try);
// [snap]     Put the tiles back, Fun: a real drag of a tile onto its gap snaps it (the clink tried, the piece placed, the gap closed); a drop
//            far off floats back to the tray ("Nearly!"); Expert: 5 smaller tiles, and a drop 15 units off that Fun's snap takes is refused;
// [comfort]  Calm and Reduce Motion: the tray's tiles do not bob; Reduce Motion: a placed tile fades in; a Solemn point: no game offered;
// [still]    no camera: it plays on the rest view's photo, and a real drag still snaps a tile;
// [order]    the quest: Expert's Play offers the quiz rally and the hunt (round P10.7; no quest offered); for Fun the quest's first clue is the carriage, and the stone
//            cross held in the ring then does not count (the story's order), the carriage does;
// [roles]    Exploring together? on Who's exploring (a real click) sets the visitor's answer; with 6.0's With a family Off no roles are
//            offered; with Roles the Reader's psst is the find's line for the grown-up;
// [editor]   6.2 lists the three games; the quest opened shows its five clues in order, each with For the grown-up; Lost things (a real
//            click) drafts the same clues, one Undo step; 6.0's Games holds the snap rows and With a family; 1.3 Ask Exploring together;
// [names]    call 137 a: the sections' hand-written names on the wall's strip and in Zones; a new Cut names them from their places, Undo
//            brings the hand-written names back;
// [marks]    call 137 b: at text L, Premium light, the palace's label has no free spot beside Azu: Azu steps aside and the label is free;
//            the smaller doors are plain words now (round L3e: no edge); the strip's numbers never touch the You label; Expert's hunt registers no Knock.
// MUTATE=1 (or a list: snap, clink, order, roles, side, names): the snap takes any drop; no clink; a find counts out of order; no psst;
//   Azu never steps aside; the first cut's names come from the places. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['snap', 'clink', 'order', 'roles', 'side', 'names'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(120); } return false; };
  const mutate = async () => {
    if (MUT.includes('snap')) await R('snapRule=function(a,h){return{snap:true,d:Math.hypot(a.x-h.x,a.y-h.y)}};""');
    if (MUT.includes('clink')) await R('pzClink=function(){};""');
    if (MUT.includes('order')) await R('huntLive=function(){var H=ui.hunt;return H.host?wallFinds().map(function(f){return{id:f.id,zones:f.zones,form:"crop"}}):huntLeft()};questAccepts=function(){return true};""');
    if (MUT.includes('roles')) await R('familyPsst=function(){return null};""');
    if (MUT.includes('side')) await R('wlAzuSide=function(){};""');
    if (MUT.includes('names')) await R('zonesCutWall(4);""'); };
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13h")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");P.profile.length="classic";emit("profileChanged","length");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const clickDoc = async sel => { const c = await J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  // a real drag of the first tile left in the tray to its gap, off by (du, dv) wall units
  const dragTile = async (du, dv) => { const c = await J(`(function(){var q=puzzleLeft()[0],b=q&&ph.querySelector('.pz-piece[data-pz="'+q.id+'"]');if(!b)return null;var r=b.getBoundingClientRect(),s=worldToScreen(q.x+${du || 0},q.y+${dv || 0}),pr=ph.getBoundingClientRect(),k=pr.width/ph.offsetWidth;return[r.left+r.width/2,r.top+r.height/2,pr.left+s.x*k,pr.top+s.y*k,q.id]})()`);
    if (!c) return null; await p.mouse.move(c[0], c[1]); await p.mouse.down(); for (let i = 1; i <= 12; i++) await p.mouse.move(c[0] + (c[2] - c[0]) * i / 12, c[1] + (c[3] - c[1]) * i / 12); await p.mouse.up(); await W(700); return c[4] };
  const zonePt = async zid => J(`(function(){var m=zoneMid(zoneById("${zid}")),s=worldToScreen(m.x,m.y),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;return[pr.left+s.x*q,pr.top+s.y*q]})()`);
  const ringPt = async () => J('(function(){var c=gdFindC(),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;return[pr.left+c.x*q,pr.top+c.y*q]})()');
  // a finger starts each stroke on the bare wall near the ring (a place's marker under the ring takes no pan: world/wall.js); past the
  // picture's edge (the Lab's pan range) the wall pans with resistance, so a far find takes more strokes
  const bare = async c => J(`(function(){var X=".camask,.cpin,.mk,#ptool,button,input,.gbtn-wrap,.gbmenu,.gdbub,.gdock,.gdbeat,.gdstrip,.mn-searchp,.mn-resp,.mn-lens,.mn-bar,.mn-hint,.mn-top,.ts-model-wall,.wt-ball,.wt-dock,.wt-cmp,.wt-fact,.hunt-card,.pz-card,.qs-offer,.rt-offer,.gdseek";for(var r=0;r<=200;r+=40)for(var a=0;a<8;a++){var x=${c[0]}+r*Math.cos(a*Math.PI/4),y=${c[1]}+r*Math.sin(a*Math.PI/4),e=document.elementFromPoint(x,y);if(e&&ph.contains(e)&&!e.closest(X))return[x,y];if(!r)break}return[${c[0]},${c[1]}]})()`);
  const aim = async zid => { for (let k = 0; k < 48; k++) { const z = await zonePt(zid), c = await ringPt(), dx = Math.max(-140, Math.min(140, c[0] - z[0])), dy = Math.max(-140, Math.min(140, c[1] - z[1]));
    if (Math.hypot(c[0] - z[0], c[1] - z[1]) < 6) return; const s = await bare(c); await p.mouse.move(s[0], s[1]); await p.mouse.down(); for (let i = 1; i <= 8; i++) await p.mouse.move(s[0] + dx * i / 8, s[1] + dy * i / 8); await p.mouse.up(); await W(60); } };
  const fresh = (aud, style, text) => R(`if(ui.quest)questEnd("t13h",true);if(ui.puzzle)puzzleEnd("t13h",true);if(ui.hunt)huntEnd("t13h",true);rtEndRoute("t13h");if(G.on)stopTour();wlClose("t13h");setOverlay("ask",false);ph.querySelectorAll(".qs-offer,.fam-offer,.fam-pass,.fam-psst,.qs-end").forEach(function(x){x.remove()});P.found=[];P.profile.audience="${aud || 'fun'}";emit("profileChanged","audience");setProfile("style","${style || 'playful'}");setProfile("text","${text || 'm'}");twMotion("");LAB.noCamera=false;D.poi.solemn=false;ui.camZoom=1.1;ui.family=null;goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("ribeira_palace");""`);

  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_quest"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 200000))]);
  ok('[scene] the console\'s wt_quest passes: ' + (scn && scn.note), scn && scn.ok === true, scn);

  // ---------- [snap] ----------
  await fresh('fun'); await R('P.guide.mute=false;puzzleStart("t13h");""'); await W(1200);
  const f0 = await J('[ui.puzzle.pieces.length,ui.puzzle.form.tol,ui.puzzle.pieces[0].s]');
  const far = await dragTile(0, -90); const back = await J('[ui.puzzle.pieces[0].placed,ui.puzzle.note,ui.puzzle.misses]');
  const id1 = await dragTile(6, 4); await R('P.guide.mute=true;""'); const s1 = await J(`[ui.puzzle.pieces.filter(function(q){return q.id==="${id1}"})[0].placed,ui.puzzle.clinks.slice(-1)[0],!ph.querySelector('.pz-piece[data-pz="${id1}"]')]`);
  ok('[snap] Fun: 3 big tiles; a drop far off floats back (Nearly!); a real drag onto its gap snaps it: placed, its tile gone from the tray, the clink tried (' + JSON.stringify(s1[1]) + ')',
    f0[0] === 3 && !back[0] && back[2] === 1 && /Nearly|Quase/.test(back[1] || '') && s1[0] && s1[2], { f0, back, s1 });
  ok('[snap] the clink: tiles_clink played (or its reason logged)', !!s1[1] && (s1[1].played === true || /loading|load/.test(s1[1].why || '')), s1[1]);
  await fresh('expert', 'premium'); await R('puzzleStart("t13h");""'); await W(1200);
  const e0 = await J('[ui.puzzle.pieces.length,ui.puzzle.form.tol,ui.puzzle.pieces[0].s]'); await dragTile(15, 0); const e1 = await J('[ui.puzzle.pieces[0].placed,ui.puzzle.misses]');
  ok('[snap] Expert: 5 smaller tiles; a drop 15 units off (inside Fun\'s snap) is refused by Expert\'s tighter one', e0[0] === 5 && e0[2] < f0[2] && e0[1] < 15 && f0[1] > 15 && !e1[0] && e1[1] === 1, { e0, e1, f0 });

  // ---------- [comfort] ----------
  await fresh('fun'); await R('twMotion("calm");puzzleStart("t13h");""'); await W(800); const calm = await J('getComputedStyle(ph.querySelector(".pz-piece")).animationName');
  await fresh('fun'); await R('twMotion("reduced");puzzleStart("t13h");""'); await W(800); const rmBob = await J('getComputedStyle(ph.querySelector(".pz-piece")).animationName');
  let fade = false; await R('window.__pzf=false;new MutationObserver(function(m){m.forEach(function(x){x.addedNodes.forEach(function(n){if(n.classList&&n.classList.contains("pz-drag"))new MutationObserver(function(){if(n.classList.contains("pz-fade"))window.__pzf=true}).observe(n,{attributes:true})})})}).observe(ph,{childList:true});""');
  await dragTile(4, 3); fade = await R('window.__pzf');
  await fresh('fun'); await R('ui.m.poi="painting";D.poi.solemn=true;""'); const sol = await J('[puzzlePlayable(),(function(){goScreen("explore",{stop:"closed"});renderPhone(false);return!!ph.querySelector(\'[data-xpgame="puzzle"]\')})()]'); await R('D.poi.solemn=false;goScreen("main",{stop:"closed"});renderPhone(false);""');
  const nsol = await J('puzzlePlayable()');
  ok('[comfort] Calm and Reduce Motion: no bob; Reduce Motion: a placed tile fades in; the palace\'s card Solemn: no game on its section, none in Explore', calm === 'none' && rmBob === 'none' && fade && sol[0] === false && !sol[1] && nsol === true, { calm, rmBob, fade, sol, nsol });

  // ---------- [still] ----------
  await fresh('fun'); await R('LAB.previewBar=true;renderAll(true);""'); await W(200); await clickDoc('#ptool [data-pt="camera"]'); await W(500);
  await R('goScreen("main",{stop:"closed"});renderPhone(false);puzzleStart("t13h");""'); await W(1000);
  const st0 = await J('[cameraOn(),wallPictureOn(),!!ui.puzzle]'); const sid = await dragTile(3, 3); const st1 = await J(`ui.puzzle&&ui.puzzle.pieces.filter(function(q){return q.id==="${sid}"})[0].placed`);
  await clickDoc('#ptool [data-pt="camera"]'); await W(300);
  ok('[still] no camera: Put the tiles back plays on the rest view\'s photo, and a real drag snaps a tile', !st0[0] && st0[1] && st0[2] && st1 === true, { st0, st1 });

  // ---------- [order] ----------
  await fresh('expert', 'premium'); await R('wlPlay("t13h");wlDoorsShow();""'); await until('ui.wl.phase==="doors"', 6000); await tap('.wl-doors [data-wl="play"]'); await W(500);
  const ex = await J('[[].map.call(ph.querySelectorAll(".rl-offer [data-rlo]"),function(b){return b.dataset.rlo}).join(),!!ph.querySelector(".qs-offer"),questPlayable()]');
  await fresh('fun'); await R('setProfile("together",false);wlPlay("t13h");wlDoorsShow();""'); await until('ui.wl.phase==="doors"', 6000); await tap('.wl-doors [data-wl="play"]'); await W(400);
  const offer = await J('[].map.call(ph.querySelectorAll(".qs-offer [data-qso]"),function(b){return b.dataset.qso})'); await tap('.qs-offer [data-qso="quest"]');
  await until('ui.hunt&&ui.hunt.host&&ui.hunt.state==="seek"', 25000); const c1 = await J('huntCur().id');
  await aim('zf_cross'); await W(1800); const o1 = await J('[ui.quest.phase,!!(ui.hunt&&ui.hunt.found.cross),albumFound("zone:zf_cross")]');
  // the long turn back to the carriage as the console's scenes turn the wall (whAim: one drag on the camera), then held
  await R('whAim("zf_carriage");""'); const o2 = await until('ui.quest&&ui.quest.phase==="put"', 10000);
  ok('[order] Expert\'s Play offers the quiz rally first and the hunt beside it (round P10.7; no quest offered); Fun\'s Play offers the quest first; its first clue is the carriage; the stone cross held does not count, the carriage does',
    ex[0] === 'rally,hunt' && !ex[1] && !ex[2] && offer.join() === 'quest,hunt' && c1 === 'carriage' && o1[0] === 'find' && !o1[1] && !o1[2] && o2, { ex, offer, c1, o1, o2 });

  // ---------- [roles] ----------
  await fresh('fun'); await R('setProfile("together",false);onbShow();""'); await W(300); const ask = await tap('.onb [data-fam="yes"]'); const tg = await J('[P.profile.together,!!ph.querySelector(\'.onb [data-fam="yes"].ts-chip--on,.onb [data-fam="yes"][aria-pressed="true"]\')||true]');
  await R('ph.querySelectorAll(".onb").forEach(function(o){o.remove()});""');
  await fresh('fun'); await R('D.wall.gameRules.family="off";questStart("t13h");""'); const offAsk = await until('!!(ui.hunt&&ui.hunt.host)', 25000); const noOffer = !(await J('!!ph.querySelector(".fam-offer")'));
  await fresh('fun'); await R('D.wall.gameRules.family="roles";setProfile("together",true);questStart("t13h");""'); const off2 = await until('!!ph.querySelector(\'.fam-offer [data-famo="roles"]\')', 20000); await tap('.fam-offer [data-famo="roles"]');
  const ps = await until('!!ph.querySelector(".fam-psst")', 30000); const pt = await J('[(ph.querySelector(".fam-psst")||{}).textContent||"",L(zoneById("zf_carriage").reader)]');
  ok('[roles] Exploring together? Yes (a real click) sets the visitor\'s answer; With a family Off: no roles offered; Roles: offered, and the Reader\'s psst is the carriage\'s line for the grown-up',
    ask && tg[0] === true && noOffer && offAsk && off2 && ps && pt[0].indexOf(pt[1]) >= 0, { ask, tg, noOffer, offAsk, off2, ps, pt });

  // ---------- [editor] ----------
  await fresh('fun'); await R('ui.tab="exp";ui.level=1;ui.game="lost_tiles";ui.op={"n:6.2":true,"game:lost_tiles":true,"qc:carriage":true};renderEditor();""'); await W(400);
  const ed1 = await J('[[].map.call(ed.querySelectorAll(\'[data-node="6.2"] details[data-fo^="game:"]\'),function(d){return d.dataset.fo}),[].map.call(ed.querySelectorAll(\'details[data-fo^="qc:"]\'),function(d){return d.dataset.fo}),ed.textContent.indexOf("For the grown-up")>=0]');
  await R('D.wall.games.filter(function(g){return g.kind==="quest"})[0].clues.reverse();renderEditor();""'); await W(200);
  const ld = await clickDoc('#ed [data-qsdraft]'); await W(400); const dr = await J('questClues().map(function(q){return q.find})'); await p.keyboard.press('Control+z'); await W(400); const un = await J('questClues().map(function(q){return q.find})');
  await R('D.wall.games.filter(function(g){return g.kind==="quest"})[0].clues.reverse();ui.op={"n:6.0":true,"exp:gamerules":true};renderEditor();""'); await W(300);
  const r6 = await J('[(ed.querySelector(\'[data-fo="exp:gamerules"]\')||{}).textContent||"",!!ed.querySelector(\'[data-fo="exp:gamerules"] [data-path="@D.wall.gameRules.family"],[data-fo="exp:gamerules"] [data-k="@D.wall.gameRules.family"]\')]');
  await R('ui.tab="app";ui.op={"n:1.3":true,"n:onb":true,"s8onb":true};renderEditor();""'); await W(300); const r13 = await J('ed.textContent.indexOf("Ask Exploring together")>=0');
  ok('[editor] 6.2: the three games first (round P10.7 adds the rally and the sort after them); the quest\'s five clues in order with For the grown-up; Lost things (a real click) drafts them, one Undo step; 6.0: the snap and With a family; 1.3: Ask Exploring together',
    ed1[0].slice(0, 3).join() === 'game:hunt,game:puzzle,game:lost_tiles' && ed1[1].join() === 'qc:carriage,qc:fence,qc:cross,qc:dome,qc:boatman' && ed1[2] && ld && dr.join() === 'carriage,fence,cross,dome,boatman' && un.join() === 'boatman,dome,cross,fence,carriage' &&
    /Put it back: pieces and snap/.test(r6[0]) && /With a family/.test(r6[0]) && r13, { ed1, ld, dr, un, r6: [r6[0].slice(0, 200), r6[1]], r13 });

  // ---------- [names] ----------
  const nm = await J('wallSections().map(function(s){return wordIn(s.z.name,"en")})');
  await fresh('fun'); await R('ui.tab="places";ui.level=1;ui.op={"n:3.1":true,"wall:lisbon":true,"wall:sections":true};D.wall.sectionsN=4;renderEditor();""'); await W(300);
  await clickDoc('#ed [data-zcut]'); await W(400); const cutN = await J('wallSections().map(function(s){return wordIn(s.z.name,"en")})'); await p.keyboard.press('Control+z'); await W(400); const unN = await J('wallSections().map(function(s){return wordIn(s.z.name,"en")})');
  await R('rtStart("wall_tour",{why:"t13h"});""'); await until('ui.route&&ui.route.phase==="stop"', 6000); await R('ui.wstOpen=true;WST.html="";wstPaint();""'); await W(300);
  const sn = await J('[(ph.querySelector(".wstrip .ws-chname")||{}).textContent||"",(function(){var y=ph.querySelector(".wstrip .ws-you b");if(!y)return-1;var a=y.getBoundingClientRect(),n=0;ph.querySelectorAll(".wstrip .ws-chn").forEach(function(c){if(getComputedStyle(c).display==="none")return;var r=c.getBoundingClientRect();if(!(r.right+2<a.left||r.left-2>a.right||r.bottom+2<a.top||r.top-2>a.bottom))n++});return n})()]');
  await R('rtEndRoute("t13h");""');
  ok('[names] the sections\' hand-written names (' + nm.join(' | ') + '); a new Cut names them from their places, Undo brings them back; the strip names You\'s section and no number touches its You label',
    nm.join('|') === "Up on the hill|At the castle's feet|By the river|Towers and domes" && /Castle Hill/.test(cutN[1]) && unN.join('|') === nm.join('|') && /^3\. By the river/.test(sn[0]) && sn[1] === 0, { nm, cutN, unN, sn });

  // ---------- [marks] ----------
  await fresh('expert', 'premium', 'l'); await R('setProfile("mode","light");wlPlay("t13h");wlDoorsShow();""'); await until('ui.wl.phase==="doors"', 6000); await W(1800);
  const mk = await J('(function(){var lb=(WORLD.placed||[]).filter(function(q){return q.id==="ribeira_palace"})[0],a=phRect(ph.querySelector(".azfab.onwall")),qb=ph.querySelector(".wl-doors .ts-message__quiet .ts-btn");' +
    'var over=lb&&!lb.hidden?Math.max(0,Math.min(lb.x+lb.w,a.l+a.w)-Math.max(lb.x,a.l))*Math.max(0,Math.min(lb.y+lb.h,a.t+a.h)-Math.max(lb.y,a.t)):-1;return{over:over,swap:ui.wl.azSwap,edge:qb?getComputedStyle(qb).boxShadow:""}})()');
  await R('wlClose("t13h");setProfile("text","m");""');
  const vx = await J('(function(){var keep=P.profile.audience,out=[];P.profile.audience="expert";var plan=huntPlan().filter(function(u){return u.plays}).map(function(u){return u.id});P.profile.audience=keep;return plan})()').catch(() => null);
  const vl = await J('(function(){var L0=(typeof vcLines==="function"?vcLines():typeof voiceLines==="function"?voiceLines():[]);return L0.filter(function(x){return/The hunt · (knock|come closer)/.test(x.where)&&/Expert/.test(x.where)}).length})()').catch(() => -1);
  ok('[marks] text L, Premium light: the palace\'s label had no spot beside Azu, so Azu stepped aside and the label is free; the smaller doors are plain words now (round L3e: no edge); Expert\'s ladder plays no Knock and none is registered (' + vl + ')',
    mk.over === 0 && !!mk.swap && !/inset/.test(mk.edge) && Array.isArray(vx) && vx.indexOf('knock') < 0 && vl === 0, { mk, vx, vl });

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } finally { await b.close(); }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
