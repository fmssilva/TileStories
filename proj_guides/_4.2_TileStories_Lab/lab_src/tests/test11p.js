// test11p (Playwright + the installed Edge): node tests/test11p.js -> PASS/FAIL per check. Merge round P3.5b3b (calls 33 d-e, 38, 39 a):
// the three audiences become two, Expert · Fun (core/profile.js's PROFILE_AUDIENCES, D.app.audiences, AUDN; core/words.js's aud_* words;
// audiences/audiences.js's words and Who's exploring; core/scope.js's SCOPE_RENAMED and scopeRekey), and the page loads with one Editor
// redraw (editor/shell.js's renderEditorLater). Real clicks on the bar, the Editor and the phone.
// [names]  the bar's Audience tab, App › 1.1 (the audience table, the visitor's defaults), the phone's Settings (Who's exploring?) and
//   onboarding's question show Expert · Fun (EN) and Especialista · Diversão (PT), the onboarding with each one's line; the default is
//   Expert (marked on the bar and 1.1, Skip opens on it);
// [words]  every field's words (the story, the guide's steps, the guidance lines) for Fun equal Family's at HEAD and for Expert equal
//   Expert's at HEAD, EN and PT, against tests/test11p_base.json (recorded on HEAD's copy with its own data): Fun's raw text exactly,
//   Expert's as read (the one difference in the raw text is the glossary's mark on "corner tower"); since P3.5b5 each audience's words
//   are its own cells of the word (Expert's the text's, Fun's its own where written: r2, r4, g0), no override store;
// [values] the non-word values: Fun = Family's at HEAD (Lively, the Family preset, the quiz shown as Family's was, every guidance item
//   as Family's, the treasure hunt), Expert = Explorer's (the guide's liveliness, First visit, the quiz shown, Don't say it! on); on
//   the phone at Full (real clicks on the bar) the quiz block is shown for both;
// [rekey]  an older config's cells keyed explorer / family / expert are re-keyed on load (scopeExpandAll -> scopeRekey): Expert takes
//   Explorer's cell, Fun Family's, the old Expert's is dropped; a table already on Expert · Fun is left as it is;
// [load]   from navigation to the load event the Editor is drawn at most twice (renderEditor's #ed), the late arrivals (the voice sets',
//   the music's scripts, the browser's voices, the Claude connection) fold into one draw after it, and every tab still draws (a real
//   click on each);
// [none]   no family or explorer audience in src/ (the one migration rule, SCOPE_RENAMED, apart), nor in the page's audience lists.
// MUTATE=1: Fun falls back to Expert's words, Expert keeps its hidden quiz, each late arrival redraws on its own: [words], [values]
//   and [load] turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barGroup, barDefaults } = require('./bar');
const fs = require('fs'), path = require('path');
const BASE = JSON.parse(fs.readFileSync(path.join(__dirname, 'test11p_base.json'), 'utf8'));
const EDGE = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
// counts each draw of #ed (renderEditor's ed.innerHTML), from the first byte of the page; the load event's count kept
const COUNT = `window.__edDraws=[];new MutationObserver(function(rs){rs.forEach(function(r){if(r.target&&r.target.id==="ed"&&r.addedNodes.length)window.__edDraws.push(Math.round(performance.now()))})}).observe(document,{childList:true,subtree:true});
window.addEventListener("load",function(){window.__drawsAtLoad=window.__edDraws.length;window.__loadAt=Math.round(performance.now())});`;
(async () => {
  const b = await chromium.launch({ executablePath: EDGE });
  const p = await b.newPage({ viewport: { width: 1500, height: 1250 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const MUT = !!process.env.MUTATE;
  /* MUTATE's late arrivals: the page as served, its helper drawing at once (each arrival its own draw) */
  if (MUT) await p.route(/tilestories-lab\.html/, async r => { const res = await r.fetch(); const s = (await res.text()).replace('function renderEditorLater(){', 'function renderEditorLater(){renderEditor();return;'); r.fulfill({ response: res, body: s }) });
  await p.addInitScript(COUNT);
  const T0 = Date.now();
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 120000 });
  const loadMs = Date.now() - T0; await p.waitForTimeout(1500);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded(); await l.click(); await W(350) };

  // ---------- [load] (first: the page as it loaded) ----------
  await p.waitForFunction(() => window.__edDraws && window.__edDraws.length && window.__edDraws[window.__edDraws.length - 1] > window.__loadAt, null, { timeout: 30000 }).catch(() => {});
  await W(2500);
  const ld = await p.evaluate(() => ({ atLoad: window.__drawsAtLoad, all: window.__edDraws.slice(), loadAt: window.__loadAt, sets: (window.VOICESETS || []).length, tracks: (window.MUSICTRACKS || []).length }));
  ok('[load] from navigation to the load event the Editor is drawn at most twice (' + ld.atLoad + '; load at ' + ld.loadAt + ' ms, the page ready in ' + loadMs + ' ms)', ld.atLoad >= 1 && ld.atLoad <= 2, ld);
  ok('[load] ...the late arrivals (voice sets, music, voices, Claude) fold into one draw after the load event', ld.all.filter(t => t > ld.loadAt).length === 1 && ld.sets > 0 && ld.tracks > 0, ld);
  if (MUT) await p.unroute(/tilestories-lab\.html/);
  if (MUT) {
    await R('var _wc=scopeWordCell;scopeWordCell=function(w,c){return _wc(w,{lang:c.lang,audience:"expert"})};byId(D.poi.card,"b_quiz").tags={aud:["fun"]};emit("profileChanged","test");""');
    console.log('MUTATION: Fun falls back to Expert\'s words; Expert keeps its hidden quiz; each late arrival redraws on its own');
  }
  const tabs = await R('JSON.stringify(ED_TABS.map(function(t){return t.id}))').then(JSON.parse), drawn = [];
  for (const t of tabs) { await tap('.utab[data-tab="' + t + '"]'); drawn.push([t, await R('ui.tab+"|"+(ed.innerHTML.length>2000)')]) }
  ok('[load] every tab still draws (a real click on each of the ' + tabs.length + ' tabs)', tabs.length >= 8 && drawn.every(d => d[1] === d[0] + '|true'), drawn.filter(d => d[1] !== d[0] + '|true'));

  const reset = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");closeOverlays();LAB.previewBar=false;LAB.noCamera=false;LAB.phone.lang=null;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;' +
    'D.wall.theme={};D.wall.langs.opensIn="phone";P.profile=profileDefaults();P.profile.asked=true;P.profile.motion="reduced";ui.scopeHold=null;ui.scopeSettings="move";' +
    'pointOpen("painting");goScreen("main",{stop:"half",reset:true});ui.tab="app";ui.level=1;ui.op={};emit("profileChanged","test");renderAll(false);""';
  await R(reset); await W(400);
  const openSettings = async () => { await R('var c=[].filter.call(ph.querySelectorAll("[data-act=cardsettings]"),function(i){return i.getClientRects().length&&getComputedStyle(i.closest(".ts-topbar")).visibility!=="hidden"})[0];c&&c.setAttribute("data-t11p","set");""'); await tap('#ph [data-t11p="set"]') };
  const NAMES = { en: { expert: ['Expert', 'Dates, sources and the details'], fun: ['Fun', 'Short stories, games and a playful guide'] },
    pt: { expert: ['Especialista', 'Datas, fontes e os pormenores'], fun: ['Diversão', 'Histórias curtas, jogos e um guia brincalhão'] } };

  // ---------- [names] ----------
  const g = await barGroup(p, 'audience');
  const barNames = await R('JSON.stringify([].map.call(document.querySelectorAll(\'#pbar [data-pgrp="audience"] button\'),function(b){return b.textContent.trim()}))').then(JSON.parse);
  ok('[names] the bar\'s Audience tab: Expert · Fun, Expert the default (marked)', JSON.stringify(g.opts.map(o => o.v)) === '["expert","fun"]' && g.opts.filter(o => o.def).map(o => o.v).join() === 'expert' &&
    barNames.length === 2 && /^Expert/.test(barNames[0]) && /^Fun/.test(barNames[1]) && (await barDefaults(p)).indexOf('audience|expert') >= 0, { g, barNames });
  await R('ui.tab="app";ui.level=0;ui.op={"n:1.1":true,"ap:prof":true,"ap:defaults":true,"s8look":true};renderEditor();""'); await W(400);
  // merge P6.3 (call 75 d, edit in place): 1.1's Audience is one foldout per audience, its line the audience's name, Expert's "· the default"
  const t11 = await R('var t=ed.querySelector(\'[data-fo="s8look"]\'),d=ed.querySelector(\'[data-set="@D.app.defaultAudience"]\'),r=d&&d.closest(".row");' +
    'JSON.stringify([t?[].map.call(t.querySelectorAll(\'[data-fo^="aud:"] > summary\'),function(h){var b=h.querySelector("b");return (b?b.textContent:"")+(/the default/.test(h.textContent)?" (default)":"")}):[],r?[].map.call(r.querySelectorAll("[data-set]"),function(x){return x.textContent.trim()+(x.getAttribute("aria-pressed")==="true"?"*":"")}):[],' +
    'ed.querySelector(\'[data-fo="s8look"] summary\').textContent])').then(JSON.parse);
  ok('[names] 1.1\'s Audience: two foldouts, Expert (the default) and Fun; its title names Expert, Fun', JSON.stringify(t11[0]) === '["Expert (default)","Fun"]' && /Expert, Fun/.test(t11[2]), t11);
  ok('[names] 1.1\'s visitor\'s defaults: Audience = Expert (pressed) · Fun', JSON.stringify(t11[1]) === '["Expert*","Fun"]', t11[1]);
  for (const lang of ['en', 'pt']) {
    await bar(p, 'lang', lang);
    await openSettings();
    const st = await R('JSON.stringify([ph.querySelector(".vset .vaud [role=radiogroup]")?ph.querySelector(".vset .vaud [role=radiogroup]").getAttribute("aria-label"):"",[].map.call(ph.querySelectorAll(\'.vset [data-prof^="audience|"]\'),function(b){return b.dataset.prof.split("|")[1]+"="+b.textContent.trim()+(b.getAttribute("aria-pressed")==="true"||b.getAttribute("aria-checked")==="true"?"*":"")})])').then(JSON.parse);
    const N = NAMES[lang];
    ok('[names] Settings (' + lang.toUpperCase() + '): ' + (lang === 'en' ? 'Who\'s exploring?' : 'Quem explora?') + ' ' + N.expert[0] + ' · ' + N.fun[0] + ', ' + N.expert[0] + ' chosen',
      st[0].indexOf(lang === 'en' ? 'Who\'s exploring?' : 'Quem explora?') >= 0 && JSON.stringify(st[1]) === JSON.stringify(['expert=' + N.expert[0] + '*', 'fun=' + N.fun[0]]), st);
    await R('closeOverlays();D.app.onboarding.askAudience="card";ui.tab="app";ui.level=0;ui.op={"n:1.3":true,"n:onb":true,"s8onb":true};renderAll(true);""'); await W(300);
    await tap('#ed [data-onbtry]');
    const ob = await R('JSON.stringify([ph.querySelector(".onb .onb-t")?ph.querySelector(".onb .onb-t").textContent:"",[].map.call(ph.querySelectorAll(\'.onb [data-onb]:not([data-onb="skip"])\'),function(b){return b.dataset.onb+"="+b.textContent.replace(/\\s+/g," ").trim()+(b.getAttribute("aria-checked")==="true"?"*":"")})])').then(JSON.parse);
    ok('[names] onboarding (' + lang.toUpperCase() + '): the question, ' + N.expert[0] + ' (chosen: the default) and ' + N.fun[0] + ', each with its line',
      ob[0] === (lang === 'en' ? 'Who\'s exploring?' : 'Quem explora?') && ob[1].length === 2 && ob[1][0].indexOf('expert=') === 0 && ob[1][0].indexOf(N.expert[0]) > 0 && ob[1][0].indexOf(N.expert[1]) > 0 && /\*$/.test(ob[1][0]) &&
      ob[1][1].indexOf('fun=') === 0 && ob[1][1].indexOf(N.fun[0]) > 0 && ob[1][1].indexOf(N.fun[1]) > 0, ob);
    if (lang === 'en') {
      await R('P.profile.audience="fun";emit("profileChanged","test");""'); await tap('#ph .onb [data-onb="skip"]');
      ok('[names] Skip (a real tap) opens on the default, Expert', (await R('P.profile.audience+"|"+audienceNow()+"|"+D.app.defaultAudience+"|"+profileDefaults().audience')) === 'expert|expert|expert|expert');
    } else await R('var o=ph.querySelector(".onb");if(o)o.remove();P.profile.asked=true;""');
  }
  await R(reset); await bar(p, 'lang', 'en');

  // ---------- [words] ----------
  const dump = JSON.parse(await R(`(function(){var keep=JSON.stringify(P.profile),r={};
    PROFILE_AUDIENCES.forEach(function(a){r[a]={};["en","pt"].forEach(function(l){P.profile.audience=a;P.profile.lang=l;var o={};
      D.poi.story.forEach(function(x){if(x.c&&x.c.text&&typeof x.c.text==="object")o["r:"+x.id]=L(x.c.text)});D.tour.guideSteps.forEach(function(st){if(st.text)o["g:"+st.id]=L(st.text)});
      Object.keys(D.guidance.items).forEach(function(id){var it=D.guidance.items[id];if(!it||!it.says)return;try{var k=gdLineKey(it,false,{aud:a,today:"06-15",n:0});o["gd:"+id]=k?TXT(k):""}catch(e){o["gd:"+id]="(error)"}});
      r[a][l]=o})});P.profile=JSON.parse(keep);return JSON.stringify(r)})()`));
  const read = s => String(s).replace(/\[\[([^\[\]]+?)\]\]/g, '$1');
  for (const a of ['fun', 'expert']) for (const l of ['en', 'pt']) {
    const want = BASE[a][l], got = (dump[a] || {})[l] || {}, keys = Object.keys(want);
    const bad = keys.filter(k => (a === 'fun' ? got[k] : read(got[k])) !== (a === 'fun' ? want[k] : read(want[k])));
    ok('[words] ' + (a === 'fun' ? 'Fun reads Family\'s' : 'Expert reads Expert\'s') + ' words at HEAD, field by field (' + l.toUpperCase() + ', ' + keys.length + ' fields' + (a === 'fun' ? ', the raw text' : ', as read') + ')',
      keys.length >= 40 && Object.keys(got).length === keys.length && bad.length === 0, bad.slice(0, 4).map(k => [k, String(got[k]).slice(0, 70), String(want[k]).slice(0, 70)]));
    if (a === 'expert') {
      const raw = keys.filter(k => got[k] !== want[k]);
      ok('[words] ...Expert\'s raw text differs only by the glossary\'s mark on its second paragraph (' + l.toUpperCase() + ')', raw.join() === 'r:r4' && /\[\[(corner tower|torreão)\]\]/.test(got['r:r4']), raw);
    }
  }
  const ex = await R('(function(){var own=[];D.poi.story.forEach(function(x){var t=x.c&&x.c.text;if(t&&t["en|fun"]!==undefined&&t["en|fun"]!==t["en|expert"])own.push("r:"+x.id)});D.tour.guideSteps.forEach(function(st){var t=st.text;if(t&&t["en|fun"]!==undefined&&t["en|fun"]!==t["en|expert"])own.push("g:"+st.id)});return JSON.stringify([byId(D.poi.story,"r2").c.text["en|expert"].slice(0,25),own.sort(),typeof D.words.ov])})()').then(JSON.parse);
  ok('[words] Expert\'s cells hold the texts, Fun\'s cells its own words where written (r2, r4, g0); no override store (D.words.ov) left', ex[0] === 'Around 1500 Manuel I move' && ex[1].join() === 'g:g0,r:r2,r:r4' && ex[2] === 'undefined', ex);

  // ---------- [values] ----------
  const vals = JSON.parse(await R(`(function(){var keep=JSON.stringify(P.profile),r={};
    PROFILE_AUDIENCES.forEach(function(a){P.profile.audience=a;emit("profileChanged","t");var auds={};
      /* since P3.5b7 the items' tags answer (a beat's audiences, an item's Only if audience) */
      Object.keys(D.guidance.items).forEach(function(id){var it=D.guidance.items[id],on=scopeShown(it,{audience:a,length:"classic"});if(it.form==="beat")auds[id]=on;else if(it.tags&&it.tags.aud)auds[id+".aud"]=on});
      r[a]={def:D.app.audiences[a],life:guideLife(),quizHidden:!scopeShown(byId(D.poi.card,"b_quiz")),items:auds}});
    P.profile=JSON.parse(keep);emit("profileChanged","t");return JSON.stringify(r)})()`));
  /* the base's audience definitions held the blocks each hid (empty for both); since P3.5b6 what shows is the content's tags, so the
     definitions are compared without that store and the quiz's tags answer quizHidden */
  ['expert', 'fun'].forEach(a => { delete BASE.values[a].def.hidden });
  /* merge P3.5b7c: no audience holds a Guidance level (how much the guide speaks is Talkativeness's cells by Audience × Visit length) */
  ['expert', 'fun'].forEach(a => { delete BASE.values[a].preset; delete BASE.values[a].def.guidancePreset });
  const same = (x, y) => JSON.stringify(x) === JSON.stringify(y);
  ok('[values] Fun = Family\'s at HEAD: Lively, the quiz as Family\'s (shown), every guidance item as Family\'s (the treasure hunt its own)', same(vals.fun, BASE.values.fun) && vals.fun.items['hunt.aud'] === true, { now: vals.fun, head: BASE.values.fun });
  ok('[values] Expert = Explorer\'s at HEAD: the guide\'s liveliness, the quiz shown, Don\'t say it! on (Expert\'s Calm, Expert preset and hidden quiz dropped)', same(vals.expert, BASE.values.expert) && vals.expert.quizHidden === false && vals.expert.def.mascotLife === '', { now: vals.expert, head: BASE.values.expert });
  const quiz = {};
  for (const a of ['expert', 'fun']) {
    await bar(p, 'audience', a); await R('goScreen("main",{stop:"full",reset:true});renderPhone(false);""'); await W(400);
    quiz[a] = await R('var q=scr.querySelector(\'[data-ref="b:b_quiz"]\');q?(q.classList.contains("tagout")?"hidden":"shown"):"none"');
  }
  ok('[values] on the phone at Full (real clicks on the bar): the quiz block shown for Expert and for Fun', quiz.expert === 'shown' && quiz.fun === 'shown', quiz);
  const sims = await R('JSON.stringify(GD_SIM_SCRIPTS.filter(function(s){return s.id==="solemn"||s.id==="expert"}).map(function(s){return s.id+":"+s.name+":"+(s.aud||"")}))');
  ok('[values] the guidance\'s scripted visitors: "Fun on a Solemn wall" (aud fun); the returning "Expert" visitor stays a visitor', sims === JSON.stringify(['expert:Expert:', 'solemn:Fun on a Solemn wall:fun']), sims);
  await R(reset); await W(300);

  // ---------- [rekey] ----------
  const rk = JSON.parse(await R(`(function(){var keepS=JSON.stringify(D.guide.azuStyle),keepB=JSON.stringify(D.card.cardCfg.topBand),r=[];
    D.guide.azuStyle={"audience:family":"tile","audience:explorer":"light","audience:expert":"glb"};
    D.card.cardCfg.topBand={"style:premium|audience:family":"glass","style:premium|audience:explorer":"fade","style:premium|audience:expert":"none","style:playful|audience:family":"none","style:playful|audience:explorer":"glass","style:playful|audience:expert":"fade"};
    scopeExpandAll();r.push(D.guide.azuStyle,D.card.cardCfg.topBand);
    D.guide.azuStyle={"audience:expert":"tile","audience:fun":"light"};var n=scopeExpandAll();r.push(D.guide.azuStyle,n);
    D.guide.azuStyle=JSON.parse(keepS);D.card.cardCfg.topBand=JSON.parse(keepB);return JSON.stringify(r)})()`));
  ok('[rekey] an older config\'s mascot cells (Family Tile, Explorer Light, Expert 3D) re-key on load: Expert takes Explorer\'s (Light), Fun Family\'s (Tile), the old Expert\'s dropped',
    same(rk[0], { 'audience:expert': 'light', 'audience:fun': 'tile' }), rk[0]);
  ok('[rekey] ...a Style · Audience table with the three audiences (an older card look) re-keys to Style · Mode with Explorer\'s value of each style',
    same(rk[1], { 'style:premium|mode:light': 'fade', 'style:premium|mode:dark': 'fade', 'style:playful|mode:light': 'glass', 'style:playful|mode:dark': 'glass' }), rk[1]);
  ok('[rekey] ...a table already on Expert · Fun is left as it is (nothing re-keyed)', same(rk[2], { 'audience:expert': 'tile', 'audience:fun': 'light' }) && rk[3] === 0, rk.slice(2));

  // ---------- [none] ----------
  const SRC = path.join(__dirname, '..', 'src'), files = [];
  (function walk(d) { fs.readdirSync(d).forEach(f => { const q = path.join(d, f); if (fs.statSync(q).isDirectory()) walk(q); else if (/\.(js|css|html)$/.test(f)) files.push(q) }) })(SRC);
  /* an audience id read or written: a profile's or a cell's audience, Who's exploring's answer, a guidance item's audiences, the words */
  const pats = [/\b(audience|aud|a)\s*(===?|!==?|=|:)\s*["'](family|explorer)["']/, /\baudience:(family|explorer)\b/, /data-onb="(family|explorer)"/, /\bauds?\.(family|explorer)\b/,
    /\b(family|explorer)\s*:\s*(true|false|\{mascotLife)/, /\bexplorer\s*:\s*["']Explorer["']/, /["']aud_(family|explorer)/, /\[\s*["']explorer["']\s*,\s*["']Explorer["']\s*\]/, /["']family["']\s*,\s*["']explorer["']/,
    /PROFILE_AUDIENCES\s*=\s*\[[^\]]*(family|explorer)/],
    hits = [];
  files.forEach(f => fs.readFileSync(f, 'utf8').split('\n').forEach((line, i) => { if (/SCOPE_RENAMED\s*=/.test(line)) return; pats.forEach(r => { if (r.test(line)) hits.push(path.relative(SRC, f) + ':' + (i + 1) + ' ' + r) }) }));
  ok('[none] no family or explorer audience in src/ (the one migration rule SCOPE_RENAMED apart)', hits.length === 0, hits.slice(0, 6));
  const live = await R('JSON.stringify([PROFILE_AUDIENCES,Object.keys(D.app.audiences),Object.keys(AUDN),Object.keys(AUDICON),GD_AUDS.map(function(x){return x[0]}),scopeOptions("audience"),' +
    'Object.keys(D.guidance.items).reduce(function(s,id){var it=D.guidance.items[id];(it.tags&&it.tags.aud||[]).forEach(function(k){if(s.indexOf(k)<0&&PROFILE_AUDIENCES.indexOf(k)<0)s.push(k)});return s},[]).sort(),' +
    'Object.keys(D.words.tx).filter(function(k){return/^aud_(family|explorer)/.test(k)}),Object.keys(byId(D.poi.story,"r2").c.text).map(function(k){return k.split("|")[1]}).filter(function(a){return PROFILE_AUDIENCES.indexOf(a)<0}),' +
    'Object.keys(D.guide.azuStyle).concat(Object.keys(D.guide.azuModel)).filter(function(k){return!/^audience:(expert|fun)$/.test(k)}),D.app.defaultAudience])');
  ok('[none] the page\'s audience lists are Expert · Fun only (the profile, the definitions, the names, the icons, the guidance, the words, the cells), the default Expert',
    live === JSON.stringify([['expert', 'fun'], ['expert', 'fun'], ['expert', 'fun'], ['expert', 'fun'], ['expert', 'fun'], ['expert', 'fun'], [], [], [], [], 'expert']), live);

  ok('no page error', errs.length === 0, errs.slice(0, 3));
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + '  (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
