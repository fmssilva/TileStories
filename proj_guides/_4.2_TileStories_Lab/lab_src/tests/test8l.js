// v8l checks (Playwright + the installed Edge): node test8l.js -> PASS/FAIL per check
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1400, height: 900 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url); await p.waitForFunction(() => window.LAB, null, { timeout: 20000 }); await p.waitForTimeout(400);
  const R = src => p.evaluate(s => LAB.run(s), src);
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  await R('D.card.hints.on=false;LAB.previewBar=true;P.profile.lang="en";P.guide.mute=true;ui.view="story";ui.stop="full";renderAll(false)');
  const r2 = () => R('scr.querySelector(\'[data-ref="r:r2"]\').textContent');
  // 1. each audience reads its own cell of a word (merge P3.5b5: a content word is a Language · Audience cell table): Expert, the default,
  //    its words (call 33 d); Fun its own where written, the same text where Fun's cell holds it; an empty cell shows nothing (call 41 a)
  const def = await r2();
  await R('P.profile.audience="fun";renderAll(false)'); const fam = await r2();
  await R('P.profile.audience="expert";renderAll(false)'); const exp = await r2();
  ok('The same paragraph: the default (Expert\'s words, the texts themselves), Fun\'s words', /trade arrived/.test(def) && /too small/.test(fam) && exp === def, [def.slice(0, 30), fam.slice(0, 30), exp.slice(0, 30)]);
  ok('A field Fun has not rewritten reads the same text (its Fun cell holds it)', await R('P.profile.audience="fun";renderAll(false);scr.querySelector(\'[data-ref="r:r3"]\').textContent') === await R('P.profile.audience="expert";renderAll(false);scr.querySelector(\'[data-ref="r:r3"]\').textContent'));
  await R('P.profile.lang="pt";P.profile.audience="fun";renderAll(false)');
  ok('...in Portuguese too', /pequeno demais/.test(await r2()));
  const pt2 = await R('byId(D.poi.story,"r2").c.text["pt|fun"]');
  await R('byId(D.poi.story,"r2").c.text["pt|fun"]="";renderAll(false)');
  ok('An empty Fun · PT cell shows nothing (never Expert\'s Portuguese, never Fun\'s English)', (await r2()).trim() === '', (await r2()).slice(0, 40));
  await R('byId(D.poi.story,"r2").c.text["pt|fun"]=' + JSON.stringify(pt2) + ';P.profile.lang="en";renderAll(false)');
  // 2. an AI draft is a passive mark on its cell's box (Editor): the phone shows the cell like any other
  await R('ui.view="story";renderAll(false)');
  const r9 = () => R('scr.querySelector(\'[data-ref="r:r9"]\').textContent');
  const r9w = await R('JSON.stringify(byId(D.poi.story,"r9").c.text)');
  await R('var w=byId(D.poi.story,"r9").c.text;w["en|fun"]="Then one morning in 1755 a huge earthquake shook Lisbon, and the palace was lost.";w.ai={"en|fun":{flags:[]}};renderAll(false)');
  ok('Fun: a cell drafted with AI shows on the phone (the mark is the Editor\'s, on the box)', /huge earthquake shook/.test(await r9()));
  await R('P.profile.audience="expert";renderAll(false)');
  ok('...Expert keeps its own cell', !/huge earthquake shook/.test(await r9()));
  await R('Object.assign(byId(D.poi.story,"r9").c.text,' + r9w + ');delete byId(D.poi.story,"r9").c.text.ai;P.profile.audience="fun";renderAll(false)');
  // 3. an audience changes no design (call 37 a): Fun looks as Expert does; neither hides a block (Expert's hidden quiz did not carry, call 33 d)
  const look = 'JSON.stringify([themePicks(),ph.className,getComputedStyle(scr.querySelector(".ts-opener__eyebrow"),"::before").backgroundImage,!!scr.querySelector(".secdiv")&&getComputedStyle(scr.querySelector(".secdiv")).display])';
  await R('P.profile.audience="expert";ui.view="main";renderAll(false)'); const lookEx = await R(look);
  await R('P.profile.audience="fun";renderAll(false)'); const lookFa = await R(look);
  ok('Fun: no design of its own: the style, the corners, the classes and the eyebrows as Expert\'s (Premium, Soft, no sticker)', lookFa === lookEx && JSON.parse(lookFa)[0].style === 'premium' && JSON.parse(lookFa)[0].roundness === 'soft' && !/radial-gradient/.test(JSON.parse(lookFa)[2]), [lookEx, lookFa]);
  await R('P.profile.audience="expert";renderAll(false)'); const lookXp = await R(look);
  ok('Expert and Fun: the quiz is shown for both (Explorer\'s and Family\'s value); the look the same', await R('getComputedStyle(scr.querySelector(\'[data-ref="b:b_quiz"]\')).display!=="none"') && await R('P.profile.audience="fun";renderAll(false);getComputedStyle(scr.querySelector(\'[data-ref="b:b_quiz"]\')).display!=="none"') && lookXp === lookEx, lookXp);
  // 4. the guide: length per audience, Azu's liveliness per audience
  await R('P.profile.audience="fun";P.profile.length="quick";renderAll(false);startTour()');
  // round 19 (21.10): the tour opens with the mascot's own introduction (its intro step, 1 · The mascot › Who); Fun's welcome is the
  // tour's first step after it (g0)
  const fs = await R('var g0=D.tour.guideSteps.filter(function(s){return s.id==="g0"})[0];[D.tour.guideSteps.map(function(s){return s.id}).join(","),guideLife(),g0?L(g0.text).slice(0,20):""]');
  ok('Fun on the visitor\'s Quick (no g5, g8, no deep step), Azu Lively, its own welcome', !/g5|g8|g7x/.test(fs[0]) && fs[1] === 'lively' && /Hi! I'm Azu/.test(fs[2]), fs);
  await R('stopTour();P.profile.audience="expert";P.profile.length="deep";renderAll(false);startTour()');
  const es = await R('[D.tour.guideSteps.map(function(s){return s.id}).join(","),guideLife(),D.guide.life,(G.gd.plan&&G.gd.plan.skip||[]).map(function(x){return x.id}).join()]');
  /* the card's quiz step (g9) is the tour's, or Azu's quiz replaces it when Games on the tour plans the quiz's pair (the plan's skip) */
  ok('Expert on the visitor\'s Deep (the extra step on what was lost), the quiz step too (or Azu\'s quiz in its place), Azu the guide\'s own liveliness (Explorer\'s values: no Calm of its own)', /g7x/.test(es[0]) && (/g9/.test(es[0]) || es[3] === 'g9') && es[1] === es[2], es);
  await R('stopTour()');
  ok('After the tour the script is whole again (for the Editor)', await R('D.tour.guideSteps.length') === 12);
  // 5. the visitor's Settings: Audience and Length
  await R('P.profile.audience="expert";P.profile.length="classic";ui.view="main";setOverlay("settings",true);renderAll(false)'); await p.waitForTimeout(300);
  ok('Settings: Who\'s exploring and Time, with their words', await R('var v=ph.querySelector(".vset");!!v&&v.textContent.indexOf(TXT("settings_aud"))>=0&&v.textContent.indexOf(TXT("settings_length"))>=0&&!!v.querySelector(\'[data-prof="audience|fun"]\')'));
  await p.locator('#ph [data-prof="audience|fun"]').first().click(); await p.waitForTimeout(300);
  ok('...a tap on Fun changes the audience, not the design (the corners stay the style\'s)', await R('P.profile.audience==="fun"&&themePicks().roundness==="soft"'));
  await p.locator('#ph [data-prof="length|deep"]').first().click(); await p.waitForTimeout(300);
  ok('...and the visit length is its own pick', await R('lengthNow()') === 'deep');
  await R('setOverlay("settings",false);P.profile.audience="expert";P.profile.length="classic";renderAll(false)');
  // 6. the first card: one screen, two choices, Skip = the default (Expert)
  await R('P.profile.asked=false;ui.view="main";ui.stop="half";renderPhone(false)'); await p.waitForTimeout(500);
  ok('The first card asks: one screen, two choices and Skip', await R('var o=ph.querySelector(".onb");!!o&&o.querySelectorAll("[data-onb]").length===3&&o.textContent.indexOf(TXT("aud_title"))>=0'));
  await p.locator('#ph [data-onb="fun"]').click(); await p.waitForTimeout(300);
  ok('...a tap on Fun: the card as Fun, and never asked again', await R('P.profile.audience==="fun"&&P.profile.asked&&!ph.querySelector(".onb")'));
  await R('renderPhone(false)'); ok('...(not after a redraw either)', await R('!ph.querySelector(".onb")'));
  await R('P.profile.asked=false;renderPhone(false)'); await p.waitForTimeout(400); await p.locator('#ph [data-onb="skip"]').click(); await p.waitForTimeout(200);
  ok('Skip: the default, Expert', await R('P.profile.audience==="expert"&&P.profile.asked'));
  // the first card's words: 4.5:1 or more, light and dark
  for (const dark of [false, true]) {
    await R(`P.profile.mode="${(dark) ? 'dark' : 'phone'}";P.profile.asked=false;renderAll(false)`); await p.waitForTimeout(500);
    const c = await R('var px=function(c){var m=c.match(/[\\d.]+/g).map(Number),k=c.indexOf("color(")===0?255:1;return{r:m[0]*k,g:m[1]*k,b:m[2]*k,a:m.length>3?m[3]:1}},lum=function(c){return[c.r,c.g,c.b].map(function(v){v/=255;return v<=.03928?v/12.92:Math.pow((v+.055)/1.055,2.4)}).reduce(function(a,v,i){return a+v*[.2126,.7152,.0722][i]},0)},over=function(f,b){return{r:f.r*f.a+b.r*(1-f.a),g:f.g*f.a+b.g*(1-f.a),b:f.b*f.a+b.b*(1-f.a),a:1}},bg=function(el){var st=[];while(el){var c=px(getComputedStyle(el).backgroundColor);if(c.a>0)st.push(c);if(c.a>=1)break;el=el.parentElement}var b={r:255,g:255,b:255,a:1};for(var i=st.length-1;i>=0;i--)b=over(st[i],b);return b},min=99;ph.querySelectorAll(".onb b,.onb strong,.onb small,.onb-skip").forEach(function(e){var a=lum(px(getComputedStyle(e).color)),z=lum(bg(e)),r=(Math.max(a,z)+.05)/(Math.min(a,z)+.05);if(r<min)min=r});Math.round(min*100)/100');
    ok(`${dark ? 'dark' : 'light'}: the first card's words at 4.5:1 or more`, c >= 4.5, c);
  }
  await R('P.profile.mode="phone";P.profile.asked=true;renderAll(false)');
  // 7. the scope bar: Audience
  await bar(p, 'audience', 'fun'); await p.waitForTimeout(300);
  ok('The scope bar: one tap previews as Fun', await R('P.profile.audience') === 'fun');
  await R('P.profile.audience="expert";renderAll(false)');
  // 8. the Editor: App › 1.1 Profiles, 1.3 Screens' Who's exploring
  // (Audience in Settings owns 9 words: P3.5b2b retired style_auto and length_locked, call 36 c)
  // Who's exploring's words: 7 since the two audiences Expert · Fun (merge P3.5b3b, ce9123a, call 33 d): the title, each audience's name and line, Skip, the note
  ok('Editor: App › 1.1 Profiles holds the audiences\' definitions, 1.3 Screens Who\'s exploring (its words) and Audience in Settings; Detail Card › 6 · See it as after Card Controls', await R('ui.tab="app";ui.level=9;ui.op={};renderEditor();var a=ed.querySelector(\'[data-fo="ap:prof"]\'),sc=ed.querySelector(\'[data-fo="n:1.3"]\'),ok1=!!a&&!!sc&&!!sc.querySelector(\'[data-fo="s8onb"]\')&&!!sc.querySelector(\'[data-fo="s8set"]\')&&!!a.querySelector(\'[data-fo="s8look"]\');ui.tab="card";ui.level=1;renderEditor();var s=ed.querySelector(\'[data-fo="s8"]\');ok1&&!!s&&ed.querySelector(\'[data-fo="s5"]\').nextElementSibling===s&&/See it as/.test(s.textContent)&&(TXO.s8onb||[]).length===7&&(TXO.s8set||[]).length===9'));
  // 8b. the words per audience are the word's cells, edited with the bar (test11r); 3.3.9's grid is gone (merge P3.5b5): its Draft with AI
  //     is the Texts check's (8.3, a content row of one audience), its review the box's mark; what each audience is shown is each block's
  //     own tags (merge P3.5b6: its Shown in its slot of 3.3.7, no table)
  const gone = await R('ui.tab="places";ui.level=9;ui.op={};ui.sel.cblock="b_quiz";renderEditor();JSON.stringify([!!ed.querySelector("[data-ovc]"),!!ed.querySelector("[data-ovt]"),!!ed.querySelector(\'[data-fo="m4"]\'),!!ed.querySelector(\'[data-fo="mcard"] .ktags[data-tags="b:b_quiz"]\')])').then(JSON.parse);
  ok('3.3.9\'s words grid and 3.3.7\'s Shown to each audience table are gone; the block shows its own Shown (its tags) in its slot of 3.3.7', !gone[0] && !gone[1] && !gone[2] && gone[3], gone);
  await R('sampleFn=function(){return Promise.resolve({text:\'{"en":"In 1580 Vasco built a tower.","pt":"Em 1580 o Vasco construiu uma torre."}\'})};ui.tab="words";ui.level=1;ui.op={w3:true};ui.txf="content";ui.txq="Two centuries";renderEditor()');
  await p.locator('[data-locai="story:r3:c:text|fun"]').first().click(); await p.waitForTimeout(500);
  const fl = await R('var w=byId(D.poi.story,"r3").c.text;JSON.stringify([w["en|fun"],w["pt|fun"],w["en|expert"],w.ai&&w.ai["en|fun"]&&w.ai["en|fun"].flags])').then(JSON.parse);
  ok('Draft with AI (8.3, the Fun row): Fun\'s cells take the draft in each language, Expert\'s untouched, its new names and numbers flagged', fl[0] === 'In 1580 Vasco built a tower.' && /Vasco/.test(fl[1]) && fl[2] !== fl[0] && fl[3] && fl[3].indexOf('1580') >= 0 && fl[3].indexOf('Vasco') >= 0 && fl[3].indexOf('In') < 0, fl);
  await R('P.profile.audience="fun";emit("profileChanged","bar");goLoc("story:r3");""'); await p.waitForTimeout(300);
  const mk = await R('var x=ed.querySelector(\'[data-field="r3.c|text|en"]\'),m=x&&x.closest(".kwords").querySelector("[data-kwdraft]");m?m.textContent:""');
  ok('...the draft is marked on its box (Fun · EN): "AI draft · to review", its flags', /AI draft · to review/.test(mk) && /Vasco/.test(mk), mk);
  await p.locator('#ed [data-kwok]').first().click(); await p.waitForTimeout(300);
  ok('...Still right: the mark of that cell cleared, PT’s kept until reviewed on PT, the words kept', await R('var w=byId(D.poi.story,"r3").c.text;!w.ai["en|fun"]&&!!w.ai["pt|fun"]&&w["en|fun"]==="In 1580 Vasco built a tower."'));
  await R('ui.txq="";P.profile.audience="expert";emit("profileChanged","bar");ui.tab="places";ui.level=9;ui.op={};renderAll(false)');
  // what shows (merge P3.5b6): the block's own tags (3.3.7 › The blocks › its Shown) and a step's (3.3.8 › its Shown), by real clicks
  await R('ui.sel.cblock="b_quiz";ui.op.mcard=true;renderEditor()'); await p.locator('[data-tag="b:b_quiz|aud|fun"]').click(); await p.waitForTimeout(200);
  ok('A tap on Fun in the block\'s Shown leaves Fun out (the block tagged Expert only)', await R('JSON.stringify(byId(D.poi.card,"b_quiz").tags||null)') === '{"aud":["expert"]}');
  await p.locator('[data-tag="b:b_quiz|aud|fun"]').click(); await p.waitForTimeout(200);
  ok('...a second tap brings Fun back (no tags: everyone)', await R('!byId(D.poi.card,"b_quiz").tags'));
  await R('ui.sel.gstep="g5";ui.op.m3=true;renderEditor()'); await p.locator('[data-tag="g:g5|len|deep"]').click(); await p.waitForTimeout(200);
  ok('Guide script: a step\'s Shown, Deep only', await R('JSON.stringify(byId(D.tour.guideSteps,"g5").tags)') === '{"len":"deep"}');
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close();
})();
