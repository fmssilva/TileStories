// test10z (Playwright + the installed Edge): node tests/test10z.js -> PASS/FAIL per check. Merge round P3.3a: the card's chrome on the
// components (COMPONENT_MAP §5's P3.3 row, the chrome half; components/surfaces.js, components/card.js; card/*, phone/sheet.js).
// [chrome] in Premium and Playful x light and dark (real clicks on the scope bar), each chrome part of the card is drawn by its
//   registry component (its root class is the component's: the sheet, the grabber, the peek row and the next card's peek, the pinned
//   pair, the top band and a page's top bar, the Navigation Bar (no inline style left on it or its items), the sticky action, the
//   Locate pin, the Open Row, the section opener, the block frame (Cards), the page foot, the page chips, Next up and Contents), and
//   every colour, font size, corner and padding it paints is a resolved theme value (no literal of its own); the old classes are gone.
// [rows] every part's foldout sits on its index node (4.1, 4.2, 4.6 of the Detail Card tab, EDITOR_INDEX v2.3.1) and, opened by a real
//   click from the outline, shows its part on the phone, ringed (the focus map); 1.2 › Components holds each card part with a reference
//   to its 4.6 / 4.2 home; the TODO lines this round built are gone.
// [targets] the page's back button, the page chips, the card's close and settings: a 48 pt hit area each (a real click 22 pt from the
//   centre still lands on it), the visible back disc 36 (call 22 N1's S size; I14).
// [clear] at Half and Full, at every scroll, nothing floating (the ✦, the mascot, the Locate pin, the sticky action) covers the card's
//   words above the bar (I6): the words visible are those above the foot band.
// [labels] the nav bar's labels never closer than --ts-navbar-gap (tight where they cannot keep it) when the hero shows the bar
//   (calls 91 a, 93 a; card/hero.js barAfterHero fits it, P8.6), Premium and Playful x EN / PT x text M / L.
// [dev-only] the "Test · not in the app" tile (I7) is absent in the visitor's view (a fresh page; another tab) and present in the Editor's
//   (Detail Card › 4.0 Test › Tile on every card On, by a real click).
// MUTATE=1: the bar paints a literal ground, the Section opener's foldout moves to 4.2 and the Block frame's loses its demo, the icon
//   buttons lose their 48 pt target, the foot band is gone, the tile ignores the tab, and the hero shows the bar without fitting it: every
//   check turns red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1100 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 }); await p.evaluate(() => window.LAB.run('setWall("ribeira");""')); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const M = !!process.env.MUTATE;

  // ---------- [dev-only] first: a fresh page is the visitor's view ----------
  const tileNow = () => R('goScreen("main",{stop:"full"});renderPhone(false);scr.scrollTop=0;!!scr.querySelector(".testtile")');
  const fresh = await tileNow();
  if (M) { await R('testTileShown=function(){return!!LAB.test.on};""'); console.log('MUTATION: the tile ignores the tab'); }
  await p.click('.utabs [data-tab="card"]'); await W(300);
  // the Editor opened where the row lives (its foldouts), then the developer's real click on On
  await R('var b=ed.querySelector(\'[data-set$="LAB.test.on"][data-v="true"]\');for(var d=b&&b.closest("details");d;d=d.parentElement.closest("details")){d.open=true;if(d.dataset.fo)ui.op[d.dataset.fo]=true}""'); await W(300);
  const tb = p.locator('#ed [data-set$="LAB.test.on"][data-v="true"]:visible').first(); await tb.scrollIntoViewIfNeeded(); await tb.click(); await W(400);
  const inEd = await tileNow(), tag = await R('var t=scr.querySelector(".testtile b");t?t.textContent:""');
  await p.click('.utabs [data-tab="app"]'); await W(400);
  const otherTab = await tileNow();
  ok('[dev-only] the "Test · not in the app" tile: absent in the visitor\'s view (a fresh page; the App tab open), present in the Editor\'s (Detail Card, Tile on every card On by a real click)',
    !fresh && inEd && /test/i.test(tag) && !otherTab, { fresh, inEd, tag, otherTab });
  await p.click('.utabs [data-tab="card"]'); await W(300); await R('LAB.test.on=false;renderAll(false);""');

  // ---------- [chrome] ----------
  if (M) { await R('var st=document.createElement("style");st.textContent=".ts-navbar{background:#E0E0E0!important}";document.head.appendChild(st);""'); console.log('MUTATION: the bar paints a literal ground'); }
  await R('LAB.rowDemo=false;D.card.hints.on=false;D.guidance.on=false;LAB.previewBar=false;P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";ui.device="phone_p";pointOpen("painting");""');
  const PARTS = [
    ['sheet', 'sheet', 'goScreen("main",{stop:"half"});renderPhone(false);', '#scr.ts-sheet.ts-sheet--placed', 1],
    ['grabber', 'sheet', 'goScreen("main",{stop:"half"});renderPhone(false);', '#grab.ts-sheet__grab'],
    ['peek row', 'sheet', 'goScreen("main",{stop:"peek"});renderPhone(false);', '.ts-sheet__head--peek'],
    ['next card peek', 'chip', 'D.card.cardCfg.peekNext=true;goScreen("main",{stop:"peek"});renderPhone(false);', '.ts-peeknext .ts-chip'],
    ['close and settings over the hero', 'topBar', 'D.card.cardCfg.peekNext=false;goScreen("main",{stop:"half"});renderPhone(false);', '#scr > .ts-topbar--over-media'],
    ['top band', 'topBar', 'goScreen("main",{stop:"full"});renderPhone(false);scr.scrollTop=900;topBand();', '#topband > .ts-topbar'],
    ['Navigation Bar', 'navBar', 'goScreen("main",{stop:"full"});renderPhone(false);scr.scrollTop=900;barAfterHero();', '#navbar.ts-navbar'],
    ['sticky action', 'button', 'D.card.ctl.sticky="shown";goScreen("main",{stop:"half"});renderPhone(false);', '.card-sticky > .ts-btn'],
    ['Locate pin', 'locatePin', 'D.card.ctl.sticky="auto";goScreen("main",{stop:"half"});renderPhone(false);scr.scrollTop=700;', '.ts-locate'],
    ['Open Row', 'openRow', 'goScreen("main",{stop:"full"});renderPhone(false);', '#scr .ts-openrow'],
    ['section opener', 'sectionOpener', 'goScreen("main",{stop:"full"});renderPhone(false);', '#scr .gsec > .ts-opener'],
    ['Next up', 'nextUp', 'goScreen("main",{stop:"full"});renderPhone(false);', '#scr .ts-nextup'],
    ['block frame (Cards)', 'blockFrame', 'D.card.secCfg.look="cards";goScreen("main",{stop:"full"});renderPhone(false);', '#scr .gsec.ts-frame--section', 1],
    ['page top bar', 'topBar', 'D.card.secCfg.look="open";goScreen("story");renderPhone(false);', '#scr > .ts-topbar'],
    ['page chips', 'chipRow', 'goScreen("story");renderPhone(false);', '.card-pagechips > .ts-chiprow'],
    ['page foot', 'pageFoot', 'goScreen("story");renderPhone(false);', '#scr .ts-pagefoot'],
    ['Contents', 'sheet', 'goScreen("main",{stop:"full"});setOverlay("contents",true);renderPhone(false);', '.card-contents.ts-sheet'],
  ];
  const tokens = () => R(`(function(){var v=themeResolve(themeMode(),Object.assign({},themePicks(),{text:profileNow().text})),c={},l={};Object.keys(v).forEach(function(n){var x=String(v[n]);if(themeRgba(x))c[themeCss(x,"colours").replace(/\\s+/g,"")]=n;else if(/^-?[0-9.]+(px|%)$/.test(x))l[x]=n});return JSON.stringify({c:c,l:l})})()`).then(JSON.parse);
  const readPart = (sel, rootOnly) => R(`(function(){var root=document.querySelector('${sel}');if(!root)return"null";var out=[];[root].concat(${rootOnly ? 1 : 0}?[]:[].slice.call(root.querySelectorAll("*"))).forEach(function(e){var cn=typeof e.className==="string"?e.className:"";
    if(e.closest("svg")&&e.tagName!=="svg"||/(^|\\s)(bprev|testtile|hero|el-|kq|tl|blk|pg)/.test(cn)&&e!==root||e!==root&&e.closest(".bprev,.hero,.blk,.pg"))return;var cs=getComputedStyle(e);if(cs.display==="none"||cs.visibility==="hidden")return;
    var add=function(k,v){v=String(v).replace(/\\s+/g,"");if(!v||/rgba\\(\\d+,\\d+,\\d+,0\\)/.test(v)||v==="transparent")return;out.push({k:k,v:v,el:(cn||e.tagName).slice(0,40)})};
    if(e.childNodes&&[].some.call(e.childNodes,function(n){return n.nodeType===3&&n.textContent.trim()})){add("color",cs.color);out.push({k:"font",v:cs.fontSize,el:(cn||e.tagName).slice(0,40)})}
    add("background",cs.backgroundColor);if(cs.borderImageSource==="none"&&cs.borderTopLeftRadius!=="0px"&&!/%/.test(cs.borderTopLeftRadius))out.push({k:"radius",v:cs.borderTopLeftRadius,el:(cn||e.tagName).slice(0,40)});
    ["paddingTop","paddingLeft"].forEach(function(q){if(cs[q]!=="0px")out.push({k:"pad",v:cs[q],el:(cn||e.tagName).slice(0,40)})})});return JSON.stringify(out)})()`).then(JSON.parse);
  const LOOKS = [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']];
  const missing = [], strays = [];
  for (const [look, mode] of LOOKS) {
    await bar(p, 'style', look); await bar(p, 'mode', mode); await W(250);
    const tok = await tokens();
    for (const [name, comp, show, sel, rootOnly] of PARTS) {
      await R('closeOverlays();' + show + '""'); await W(150);
      const cls = await R(`var e=document.querySelector('${sel}'),c=COMPONENTS["${comp}"].cls;e?(e.className.indexOf(c)>=0||!!e.querySelector("."+c)?"ok":"class "+e.className):"none"`);
      if (cls !== 'ok') { missing.push(`${look}/${mode} ${name}: ${cls}`); continue }
      (await readPart(sel, rootOnly) || []).forEach(x => { const isC = x.k === 'color' || x.k === 'background'; if (isC ? !tok.c[x.v] : !tok.l[x.v]) strays.push(`${look}/${mode} ${name} ${x.el} ${x.k} ${x.v}`) });
    }
  }
  await R('closeOverlays();goScreen("main",{stop:"full"});renderPhone(false);scr.scrollTop=900;barAfterHero();""'); await W(200);
  const inline = await R('var nb=document.getElementById("navbar");[nb.querySelectorAll("[style]").length,nb.style.top,nb.style.bottom,nb.style.alignItems,nb.style.paddingBottom].join("|")');
  const old = await R('[".chrome",".topband",".topbar",".locpin",".loclab",".sticky",".peekrow",".peeknext",".csheet",".pfoot",".pchips",".lt-tabs",".lt-pages",".pgedge",".nextup",".sstart",".glasslit",".rimlit",".navbar"].filter(function(s){return!!document.querySelector("#ph "+s)}).join(",")');
  ok(`[chrome] the ${PARTS.length} chrome parts, each drawn by its registry component, in Premium and Playful x light and dark (real clicks on the scope bar)`, missing.length === 0, missing.slice(0, 8));
  ok('[chrome] ...every colour, font size, corner and padding they paint is a resolved theme value: no part keeps a literal of its own', strays.length === 0, { n: strays.length, first: [...new Set(strays.map(x => x.replace(/^\S+ /, '')))].slice(0, 14) });
  ok('[chrome] ...the Navigation Bar keeps no inline style (its items, its place), and no old class of the chrome is left on the phone', inline === '0||||' && old === '', { inline, old });
  await bar(p, 'style', 'premium'); await bar(p, 'mode', 'light'); await W(200);
  console.log('TIME chrome ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [rows] ----------
  if (M) { await R('ED_PLAN["4.2"].push({fo:"s5opener"});delete FOCUS.s5frame;""'); console.log('MUTATION: the Section opener\'s foldout moved to 4.2, the Block frame\'s demo gone'); }
  const HOME = { s1a: '4.1', s1b: '4.1', s1peek: '4.1', s2start: '4.2', s2next: '4.2', s5top: '4.6', s5bar: '4.6', s5contents: '4.6', s5pager: '4.6', s5openrow: '4.6', s5expand: '4.6', s5back: '4.6',
    s5crumb: '4.6', s5pagechrome: '4.6', s5prevnext: '4.6', s5opener: '4.6', s5frame: '4.6', s5loc: '4.6', s5sticky: '4.6' };
  const rowsBad = [];
  for (const [fo, node] of Object.entries(HOME)) {
    await R('ui.tab="card";ui.level=1;ui.op={};renderEditor();closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);document.body.dataset.lastfocus="";""'); await W(120);
    const at = await R(`var f=ed.querySelector('[data-fo="${fo}"]'),n=f&&f.parentElement.closest("[data-node]");f?[n?n.dataset.node:"",!!f.querySelector(":scope > .inner .row, :scope > .inner .note")]:null`);
    if (!at) { rowsBad.push(fo + ': not drawn'); continue }
    if (at[0] !== node) { rowsBad.push(`${fo}: on ${at[0]}, its home ${node}`); continue }
    await p.locator(`#ed [data-fo="${fo}"] > summary`).first().scrollIntoViewIfNeeded(); await p.click(`#ed [data-fo="${fo}"] > summary`); await W(450);
    const rung = await R(`var s=document.body.dataset.lastfocus||"",sel=s.split("|found|")[0],e=sel&&(ph.querySelector(sel)||document.querySelector(sel));[s.indexOf("|found|")>0,!!e&&ph.contains(e),${JSON.stringify(fo)}]`);
    if (!rung[0] || !rung[1]) rowsBad.push(`${fo}: no demo ringing its part (${JSON.stringify(rung)})`);
  }
  ok(`[rows] each of the ${Object.keys(HOME).length} parts' foldouts sits on its index node (4.1 Card, 4.2 Sections, 4.6 Card Controls) and, opened by a real click, rings its part on the phone`, rowsBad.length === 0, rowsBad.slice(0, 8));
  const ap = await R('ui.tab="app";ui.level=9;renderEditor();var ids=COMP_ORDER.filter(function(id){return COMPONENTS[id].home});[ids.length,ids.filter(function(id){var f=ed.querySelector(\'[data-fo="ap:c:\'+id+\'"]\'),n=f&&f.parentElement.closest("[data-node]");return f&&n&&n.dataset.node==="1.2"&&!!f.querySelector(\'[data-gonode^="\'+COMPONENTS[id].home.node+"|"+COMPONENTS[id].home.fo+\'"]\')}).length]');
  const todo = await R('ui.tab="card";ui.level=1;ui.op={};renderEditor();[].map.call(ed.querySelectorAll(\'[data-node="4.1"] .todo,[data-node="4.6"] .todo\'),function(t){return t.textContent}).join(" / ")');
  ok('[rows] ...1.2 › Components holds each card part with a reference row to its home; 4.1\'s "Next card peek" and 4.6\'s "Page chrome, page foot, section opener, block frame" TODO lines are gone', ap[0] === 7 && ap[1] === 7 && !/Next card peek|section opener/.test(todo), { ap, todo });
  console.log('TIME rows ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [targets] ----------
  if (M) { await R('var st=document.createElement("style");st.textContent=".ts-ibtn{min-width:0!important;min-height:0!important}.ts-chip::before{display:none!important}";document.head.appendChild(st);""'); console.log('MUTATION: the icon buttons and chips lose their 48 pt target'); }
  const hit = async (sel, show) => { await R('closeOverlays();' + show + '""'); await W(300);
    const r = await R(`var e=document.querySelector('${sel}');if(!e)null;else{e.scrollIntoView({block:"center"});var b=e.getBoundingClientRect(),k=ph.getBoundingClientRect().height/ph.offsetHeight,cx=b.left+b.width/2,cy=b.top+b.height/2,d=22*k,
      on=function(x,y){var t=document.elementFromPoint(x,y);return!!t&&(t===e||e.contains(t))};[Math.round(b.width/k),Math.round(b.height/k),on(cx,cy-d)&&on(cx,cy+d),e.querySelector(".ts-ibtn__disc")?Math.round(e.querySelector(".ts-ibtn__disc").getBoundingClientRect().height/k):0]}`);
    return r };
  const T = {
    back: await hit('#scr > .ts-topbar [data-go="main"]', 'goScreen("story");renderPhone(false);'),
    chip: await hit('.card-pagechips .ts-chip', 'goScreen("story");renderPhone(false);'),
    close: await hit('#scr [data-act="cardclose"]', 'goScreen("main",{stop:"half"});renderPhone(false);'),
    settings: await hit('#scr [data-act="cardmin"]', 'goScreen("main",{stop:"half"});renderPhone(false);'),  // round V1b: the card's ⌄ took the gear's place
  };
  // the back button by a real click 20 pt below its centre: back to the card
  await R('closeOverlays();goScreen("story");renderPhone(false);""'); await W(300);
  const bb = await p.locator('#scr > .ts-topbar [data-go="main"]').first().boundingBox(); await p.mouse.click(bb.x + bb.width / 2, bb.y + bb.height / 2 + bb.height * 0.4); await W(700);
  const backTo = await R('ui.view');
  const tOk = t => t && t[2] && t[1] >= 48 - 0.5;
  ok('[targets] the back button, the page chips, the card\'s close and settings: a 48 pt hit area each (a point 22 pt from the centre lands on the part), the back disc 36 (I14), a real click near the back button\'s edge goes back',
    tOk(T.back) && tOk(T.close) && tOk(T.settings) && T.chip && T.chip[2] && T.back[3] === 36 && backTo === 'main', { T, backTo });

  // ---------- [clear] ----------
  if (M) { await R('cardFoot=function(){var f=ph.querySelector(".ts-sheet__foot");if(f)f.remove();scr.style.paddingBottom=""};""'); console.log('MUTATION: the foot band is gone'); }
  const over = [];
  for (const stop of ['half', 'full']) for (const y of [0, 300, 700, 1200, 1700, 2400, 99999]) {
    await R(`closeOverlays();goScreen("main",{stop:"${stop}"});renderPhone(false);""`); await W(200); await R(`scr.scrollTop=${y};""`); await W(700);
    const r = await R(`var FL=".gbtn-wrap:not(.intour) > *, .ts-locate, .card-sticky",out=[],texts=[],tw=document.createTreeWalker(scr,NodeFilter.SHOW_TEXT),n;
      while(n=tw.nextNode()){if(!n.textContent.trim())continue;var rg=document.createRange();rg.selectNodeContents(n);[].forEach.call(rg.getClientRects(),function(r){if(r.width&&r.height)texts.push({r:r,t:n.textContent.trim().slice(0,24)})})}
      var ft=ph.querySelector(".ts-sheet__foot"),fb=ft?ft.getBoundingClientRect().top:1e9,s=scr.getBoundingClientRect(),hero=scr.querySelector(".hero");
      ph.querySelectorAll(FL).forEach(function(f){if(!f.getClientRects().length||getComputedStyle(f).visibility==="hidden")return;var a=f.getBoundingClientRect();
        texts.forEach(function(x){var r=x.r;if(hero&&hero.contains&&false)return;if(r.right>a.left&&r.left<a.right&&r.bottom>a.top&&r.top<a.bottom){var cy=(Math.max(r.top,a.top)+Math.min(r.bottom,a.bottom))/2;if(cy>s.top&&cy<Math.min(s.bottom,fb))out.push((f.className||f.tagName).split(" ")[0]+" over '"+x.t+"'")}})});
      JSON.stringify(out.slice(0,3))`);
    const o = JSON.parse(r); if (o.length) over.push(`${stop}@${y}: ${o.join('; ')}`);
  }
  ok('[clear] at Half and Full, at every scroll (7 each), nothing floating (the ✦, the mascot, the Locate pin, the sticky action) covers the card\'s words above the bar (I6)', over.length === 0, over.slice(0, 6));

  // ---------- [labels] ----------
  /* the nav bar's labels never touch (calls 91 a, 93 a): wherever the bar comes into view it is fitted; here the hero shows it
     (card/hero.js barAfterHero, as #pshot's captures do and a landscape hero's redraw: the card past the hero before any scroll event),
     Playful and Premium x EN / PT x text M / L */
  if (M) { await R(`barAfterHero=function(){var nb=document.getElementById("navbar"),hero=scr.querySelector(".hero");if(nb&&hero&&scr.scrollTop>hero.offsetHeight-140)nb.style.display=""};""`); console.log('MUTATION: the hero shows the bar without fitting it'); }
  const lab = [];
  for (const st of ['premium', 'playful']) for (const lg of ['en', 'pt']) for (const tx of ['m', 'l']) {
    const r = JSON.parse(await R(`closeOverlays();var pf=P.profile;pf.style="${st}";pf.lang="${lg}";pf.text="${tx}";emit("profileChanged","test");goScreen("main",{stop:"full"});scr.scrollTop=0;renderPhone(false);
      scr.scrollTop=900;barAfterHero();var nb=document.getElementById("navbar"),L=[].filter.call(nb.querySelectorAll(".ts-navbar__label"),function(e){return e.getClientRects().length}),m=1e9;
      for(var i=1;i<L.length;i++)m=Math.min(m,L[i].getBoundingClientRect().left-L[i-1].getBoundingClientRect().right);
      JSON.stringify({k:"${st}|${lg}|${tx}",shown:!!nb.getClientRects().length,gap:Math.round(m*10)/10,want:parseFloat(getComputedStyle(nb).columnGap)||0,tight:nb.classList.contains("ts-navbar--tight"),fs:L[0]?getComputedStyle(L[0]).fontSize:""})`));
    lab.push(r);
  }
  await R('var pf=P.profile;pf.style="premium";pf.lang="en";pf.text="phone";emit("profileChanged","test");scr.scrollTop=0;renderPhone(false);""');
  const bad = lab.filter(x => !x.shown || x.gap < x.want - 0.5);
  ok('[labels] the nav bar shown by the hero (barAfterHero) keeps --ts-navbar-gap between its labels (tight, labels at the 13 px floor, where they cannot: PT at L, Playful PT at M), Premium and Playful x EN / PT x text M / L (calls 91 a, 93 a)',
    bad.length === 0 && lab.filter(x => x.tight).map(x => x.k).join(',') === 'premium|pt|l,playful|pt|m,playful|pt|l', { bad, tight: lab.filter(x => x.tight).map(x => x.k + ' ' + x.fs + ' ' + x.gap) });

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
