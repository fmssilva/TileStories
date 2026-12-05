// test9se (Playwright + the installed Edge): node test9se.js -> PASS/FAIL per check. Guidance round 15b: the developer's answers on round
// 15's design pass (2026-11-11) and one old defect, measured with round 15's rules (tests/g15lib.js, installed as window.G15).
// [mascot off] Mascot Off is the ✦ alone: no Azu picture beside the ✦ on the card (past the hero) and on the wall, Guide button = Azu only
//   showing the ✦ then; the plain bubble at its target signed by a small ✦ (present, inside the bubble, 0 px over its words, not a tap
//   target), a tip and a remark, light and dark, the round 15 rules on it (44 px, 4.5:1, inside the phone, one focal point); any bubble with
//   no Azu beside it is signed (Guide button = ✦ only with the mascot on, 2026-11-12); the mascot on with Azu beside the ✦: nothing changes.
// [article] a point's name mid-sentence takes a lower-case article (nameIn, core/words.js): EN and PT, a slot mid-sentence lower-cased, a
//   slot at the start kept, after a colon lower-cased, a name with no article as written; on the page a remark about the Torreão on the
//   wall, the marker's label unchanged; Azu's lines (the introduction, Ask about the view's What am I looking at? and the hunt).
// [azu] (Azu 0 px over the words after a quick step jump) is in test9sf.js since guidance round 16 (test9se ran 324-340 s): the same
//   checks and its mutation.
// MUTATE=1: Azu beside the ✦ whatever Mascot says and the bubble unsigned; every name as written in its slot (and Azu never placed again
//   after its step's start, test9sf's): the checks named [mascot off] and [article] turn red. CAP=<dir> saves the changes at 390 px.
const { chromium, labUrl } = require('./pw');
const fs = require('fs'), path = require('path');
const url = labUrl('#probe');
const CAP = process.env.CAP || '', REPS = +process.env.REPS || 6;
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1400, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src); const W = ms => p.waitForTimeout(ms);
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const shot = async name => { if (!CAP) return; fs.mkdirSync(CAP, { recursive: true }); const r = await p.locator('#ph').boundingBox(); await p.screenshot({ path: path.join(CAP, name + '.png'), clip: { x: r.x, y: r.y, width: r.width, height: r.height } }); };
  await R(require('./g15lib.js'));
  await R('window.__g0=JSON.stringify(D.guidance)');
  if (process.env.MUTATE) {
    await R('gbAzu=function(){return D.guide.gbtn!=="star"};gbOn=function(){return D.guide.gbtn!=="azu"};gdSign=function(){return""};nameMid=function(n){return String(n==null?"":n)};azuPlace=function(m){return parseFloat(m.style.top)||0}');
    console.log('MUTATION: Azu beside the ✦ whatever Mascot says, the bubble unsigned; every name as written in its slot; Azu never placed again after its step\'s start');
  }
  /* the state every check starts from (test9s.js's): a 390 px phone, the device voice muted, the guidance quiet */
  const base = (o) => `ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();if(G.moment)azMomentEnd(false);ph.querySelectorAll(".azbub").forEach(function(x){x.remove()});gdBeatClose();gdStop("test");D.guidance=JSON.parse(window.__g0);
    D.card.hints.on=false;LAB.previewBar=false;P.profile.lang="${o.lang || 'en'}";P.guide.mute=true;P.introSeen=true;P.profile.motion="phone";P.profile.mode="${(o.theme === 'dark') ? 'dark' : 'phone'}";D.app.theme.mode="${o.theme === 'dark' ? 'dark' : 'light'}";
    D.guide.voice.set="device";D.guide.panel="dock";D.guide.dockStart="mini";D.guide.captions=true;D.guide.music=false;P.guide.music=null;LAB.rowDemo=false;LAB.gdSR=false;D.poi.solemn=false;P.profile.audience="expert";D.guide.life="lively";
    D.guide.gbtn="${o.gbtn || 'both'}";D.guide.mascot=${o.mascot !== false};D.guide.look="ink";D.guide.voice.answers.spoken=false;
    G.gd.demo=false;gdChip(null);G.cam={open:false,answer:"",busy:false,lit:[],route:[],hunt:null};setOverlay("settings",false);setOverlay("menu",false);G.askOpen=false;
    D.guidance.on=true;D.guidance.kinds.forEach(function(k){k.on=false});G.gd.manual=true;gdResetVisitor();G.gd.movedAt=null;G.gd.touchAt=null;`;
  const wall = 'setWall("ribeira");ui.camZoom=1;ui.view="main";ui.stop="closed";renderAll(false);';
  const card = 'ui.view="main";ui.stop="full";renderAll(false);scr.scrollTop=900;scr.dispatchEvent(new Event("scroll"));';
  const show = (id) => `gdStart(gdItemNow("${id}"),"test",{pull:true,ms:60000});`;
  const LT = ['light', 'dark'];

  // ---------- 1. Mascot Off: the ✦ alone, the bubble signed ----------
  const btn = 'var w=ph.querySelector(".gbtn-wrap:not(.intour)");JSON.stringify({star:!!(w&&w.querySelector(".gbtn")&&G15.targets().some(function(t){return/gbtn/.test(t.el)})),azu:!!ph.querySelector(".azfab"),kids:w?[].map.call(w.children,function(c){return c.className.split(" ")[0]}):null})';
  const off = {}, on = {};
  for (const theme of LT) {
    await R(base({ theme, mascot: false }) + card); await until('!!ph.querySelector(".gbtn-wrap .gbtn")', 3000); await W(300);
    off[theme + ' card'] = JSON.parse(await R(btn)); await shot(`mascotoff_card_${theme}`);
    await R(base({ theme, mascot: false }) + wall); await until('!!ph.querySelector(".gbtn-wrap .gbtn")', 3000); await W(300);
    off[theme + ' wall'] = JSON.parse(await R(btn));
    await R(base({ theme, mascot: false, gbtn: 'azu' }) + wall); await until('!!ph.querySelector(".gbtn-wrap .gbtn")', 3000); await W(200);
    off[theme + ' wall, Azu only'] = JSON.parse(await R(btn));
    await R(base({ theme }) + card); await until('!!ph.querySelector(".gbtn-wrap .gbtn")', 3000); await W(200); on[theme + ' card'] = JSON.parse(await R(btn));
    await R(base({ theme }) + wall); await until('!!ph.querySelector(".azfab")', 3000); await W(200); on[theme + ' wall'] = JSON.parse(await R(btn));
  }
  ok('[mascot off] Mascot Off: the ✦ alone on the card (past the hero) and on the wall, light and dark: no Azu picture beside it (Guide button = Azu only: the ✦ then)', Object.values(off).every(x => x.star && !x.azu && x.kids.join() === 'gbtn'), off);
  ok('...the mascot on: the ✦ on the card and the wall, Azu beside it on the wall only (L3d: on the card he yields, its Start the guide carries him)', Object.entries(on).every(([k, x]) => x.star && x.azu === /wall/.test(k)), on);
  const bub = {};
  for (const theme of LT) for (const [id, kind] of [['tapmarker', 'app'], ['inview', 'content']]) {
    await R(base({ theme, mascot: false }) + wall + `D.guidance.kinds.forEach(function(k){k.on=k.id==="${kind}"});` + show(id)); await until('!!ph.querySelector(".gdbub:not(.gd-out)")', 3000); await W(700);
    const a = await R('var a=G15.audit();JSON.stringify({sign:G15.sign(),small:a.targets.filter(function(t){return!t.ok}).length,bad:a.targets.filter(function(t){return!t.ok}).map(function(t){return t.el+" "+t.w+"x"+t.h+" "+t.hit}),low:a.text.filter(function(t){return t.cr<4.5}).length,out:a.inside.length,focal:a.focal.length,lines:Math.round(ph.querySelector(".gdbub:not(.gd-out) [data-gdbub]").getBoundingClientRect().height)})');
    bub[theme + ' ' + id] = JSON.parse(a); await shot(`mascotoff_${id}_${theme}`);
  }
  const sg = Object.values(bub);
  ok('[mascot off] the plain bubble is signed: a ✦ mark in each bubble (a tip and a remark, light and dark)', sg.every(x => x.sign && x.sign.has && x.sign.plain), bub);
  ok('[mascot off] ...the mark inside the bubble, 0 px over its words, not a tap target (a tap at its centre reaches the bubble, never the mark; aria-hidden)', sg.every(x => x.sign && x.sign.inside && x.sign.over === 0 && !x.sign.tap && x.sign.pe === 'none' && x.sign.aria === 'true'), bub);
  ok('...the signed bubble keeps round 15\'s rules: 44 px, 4.5:1, inside the phone, one focal point', sg.every(x => x.small === 0 && x.low === 0 && x.out === 0 && x.focal <= 1), bub);
  await R(base({}) + wall + 'D.guidance.kinds.forEach(function(k){k.on=k.id==="app"});' + show('tapmarker')); await until('!!ph.querySelector(".gdbub:not(.gd-out)")', 3000); await W(400);
  const onB = JSON.parse(await R('JSON.stringify(G15.sign())'));
  ok('...the mascot on: the bubble beside Azu carries no mark (nothing changes)', onB && !onB.has && !onB.plain, onB);
  /* the developer (2026-11-12): any guide bubble with no Azu beside it is signed: Guide button = ✦ only, the mascot on, light and dark */
  const star = {};
  for (const theme of LT) { await R(base({ theme, gbtn: 'star' }) + wall + 'D.guidance.kinds.forEach(function(k){k.on=k.id==="app"});' + show('tapmarker')); await until('!!ph.querySelector(".gdbub:not(.gd-out)")', 3000); await W(500);
    star[theme] = JSON.parse(await R('JSON.stringify({sign:G15.sign(),azu:!!ph.querySelector(".azfab")})')); await shot(`staronly_tapmarker_${theme}`); }
  ok('[mascot off] Guide button = ✦ only with the mascot on: no Azu beside the ✦, so the bubble is signed too (inside, 0 px over its words, not a tap target), light and dark', Object.values(star).every(x => !x.azu && x.sign && x.sign.has && x.sign.inside && x.sign.over === 0 && !x.sign.tap), star);
  tsec('mascot off');

  // ---------- 2. a point's name mid-sentence: a lower-case article ----------
  const L1 = (lang, key, slots) => `(function(){P.profile.lang="${lang}";var it=Object.assign({},D.guidance.items.inview,{says:["${key}"],saysBack:""});return gdLine(it,false,${slots})})()`;
  const en = await R(`[${L1('en', 'fab_comment_2', '{point:"The Torreão",n:0}')},${L1('en', 'gd_tourof', '{point:"The Torreão",min:3,n:0}')},${L1('en', 'fab_comment_1', '{point:"The Torreão",n:0}')},${L1('en', 'fab_comment_2', '{point:"Ribeira Palace",n:0}')},${L1('en', 'gd_hunt', '{thing:"The Tagus and its ships",n:0}')}]`);
  const pt = await R(`[${L1('pt', 'fab_comment_2', '{point:"O Torreão",n:0}')},${L1('pt', 'gd_tourof', '{point:"O Torreão",min:3,n:0}')},${L1('pt', 'fab_comment_1', '{point:"A ermida no alto",n:0}')},${L1('pt', 'fab_comment_2', '{point:"Os Jerónimos",n:0}')},${L1('pt', 'gd_tourof', '{point:"As arcadas",min:2,n:0}')}]`);
  await R('P.profile.lang="en"');
  ok('[article] EN: a name mid-sentence takes "the" ("That\'s the Torreão right there"; after a colon too; the hunt\'s "Find the Tagus…"), at the start kept ("The Torreão has a story"), a name with no article as written',
    en[0] === "That's the Torreão right there. Want the story? Tap me." && en[1] === 'The Torreão has a story. A tour of 3 minutes?' && en[2] === 'In the middle: the Torreão. Tap to hear more.' && en[3] === "That's Ribeira Palace right there. Want the story? Tap me." && en[4] === 'Want a treasure hunt? Find the Tagus and its ships on the wall.', en);
  ok('[article] PT: O / A / Os / As become o / a / os / as mid-sentence ("Ali está o Torreão"), at the start kept ("O Torreão tem uma história", "As arcadas…")',
    pt[0] === 'Ali está o Torreão. Queres a história? Toca-me.' && pt[1] === 'O Torreão tem uma história. Uma visita de 3 minutos?' && pt[2] === 'Ao centro: a ermida no alto. Toca para saber mais.' && pt[3] === 'Ali estão os Jerónimos. Queres a história? Toca-me.' && /^As arcadas têm uma história/.test(pt[4]), pt);
  // on the page: Azu's remark about the Torreão on the wall (the Torreão in the middle), the marker's label as written
  const pg = {};
  for (const lang of ['en', 'pt']) {
    await R(base({ lang }) + 'D.wall.camCfg.names="all";' + wall + 'gdSimAim("torreao");renderPhone(false);D.guidance.kinds.forEach(function(k){k.on=k.id==="content"});var it=gdItemNow("inview:torreao");gdStart(it,"test",{pull:true,ms:60000})');
    await until('!!ph.querySelector(".gdbub:not(.gd-out)")', 3000); await W(500);
    pg[lang] = await R('[(ph.querySelector(".gdbub:not(.gd-out) [data-gdbub]")||{}).textContent,(ph.querySelector(\'[data-cpin="torreao"] b\')||ph.querySelector(\'#wall .mk[data-mk="torreao"] b\')||{}).textContent,L(D.wall.wallPois.filter(function(p){return p.id==="torreao"})[0].name)]');
    if (lang === 'en') await shot('article_remark_light');
  }
  await R('P.profile.lang="en"');
  ok('[article] on the page: Azu\'s remark about the Torreão on the wall says "the Torreão" / "o Torreão" mid-sentence; the point\'s label still "The Torreão" / "O Torreão" (the stored name unchanged)',
    /(: |está )(the|o) Torreão/.test(pg.en[0]) && !/The Torreão/.test(pg.en[0]) && /(: |está )o Torreão/.test(pg.pt[0]) && pg.en[1] === 'The Torreão' && pg.en[2] === 'The Torreão' && pg.pt[1] === 'O Torreão' && pg.pt[2] === 'O Torreão', pg);
  // Azu's lines: the introduction (EN, PT), What am I looking at? and the hunt on the Ribeira wall
  await R(base({}) + 'D.wall.camCfg.names="all";' + wall + 'gdSimAim("torreao");renderPhone(false)');
  const az = await R('var w=camOffline("what");gdSimAim("river");renderPhone(false);var k=camOffline("kids");G.cam.hunt=null;G.cam.lit=[];[nameIn(D.words.tx.guide_intro.en,"{0}","The Torreão","en"),nameIn(D.words.tx.guide_intro.pt,"{0}","O Torreão","pt"),w,k,nameIn(TXT("cam_story_none"),"{0}","The Torreão")]');
  ok('[article] Azu\'s lines: the introduction (round 19: it names the mascot, never a point, so no article to fix), What am I looking at? names "the Torreão" after its place, the hunt "Find the Tagus…", a line that starts with the name keeps "The"',
    !/Torre/.test(az[0]) && !/Torre/.test(az[1]) && /: the Torreão\./.test(az[2]) && !/[^.] The /.test(az[2]) && /Find the Tagus and its ships/.test(az[3]) && /^The Torreão: /.test(az[4]), az);
  tsec('article');

  await R('if(G.on)stopTour();gdStop("test");ui.device="phone_p";DEVICES.phone_p.h=844;P.profile.mode="phone";D.app.theme.mode="light";P.profile.lang="en";D.guide.mascot=true;D.guide.gbtn="both";D.guidance=JSON.parse(window.__g0);renderAll(false)');
  ok('No page error', errs.length === 0, errs.slice(0, 5));
  tsec('end');
  console.log(fails ? `FAILED ${fails}` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
