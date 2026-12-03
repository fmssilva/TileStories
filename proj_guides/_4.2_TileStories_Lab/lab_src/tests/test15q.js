// test15q (about 2-3 min, Edge over the local server): node tests/test15q.js -> PASS/FAIL per check. Round L2e: the app shell, M2 ready.
// [formats]     the shell in the four formats (phone and tablet, portrait and landscape: core/theme.js formatOf, screen/formats.css): each
//               state (Start, the first pages, the camera refused, the wall's chrome, Explore, You, Settings, Help and about, the
//               consent, the card at Half, a notice, the Mini player) carries its format's class; no word outside the screen or clipped
//               by its box; every control at least 44 px both ways; no control or word under the device's safe area.
// [entry]       the entry's look (round L2f; screen/start.js, feedback/feedback.js, guidance/present.js): Start's words in the mode's own ink
//               on a band of the page's ground (light: dark words; dark: light words), the picture clear over at least a third of the
//               screen; the consent a page of its own covering the screen, on the entry's backdrop, Yes and No the same width and every
//               button on the screen in the four formats; its four lines short (under 100 characters, EN and PT); Hello, the camera's
//               page, Choose and Who's exploring on the backdrop; Choose's Let's go on the screen with every question asked.
// [unprompted]  the one manager (services/unprompted-plan.js, services/unprompted.js): the registry holds J section 9's things, each
//               with its class, pacing, owner node and Unity owner; a system notice holds every offer back, a safety notice beats it,
//               one at a time, the visitor's own answer holds them; the burst's order (notice, ask, look, time offer); the dock orders
//               its notices by class and priority; OFFER_PACE, sgPace and SYS_ORDER are gone.
// [instruments] the study (services/study-plan.js, services/study.js, feedback/feedback.js): without consent nothing is written and every
//               feature works; a child's path (the guardian's consent, then the child's assent) by real taps; the readable session id
//               and the version in Help and about; one event of each declared M2a kind read back from the session's file; Adaptive Off
//               recorded at the session's start and the profile held in Settings; the remote copy carries no profile outside study
//               mode; Export sessions gives the file's lines.
// [publish]     tab 9 Publish: each node 9.1-9.7 lists exactly the index's rows whose check names it (a link to each home); + New wall by
//               real clicks, one test a button: Create wall (disabled until the name is new, then adds the wall to the picker),
//               Cancel, its X and Esc (nothing added, closed), Enter (Create wall).
// MUTATE=1: [unprompted] the manager ignores the system notices; [instruments] fbLog writes no line to the session's file;
//           [formats] the format classes are never put on (every format draws the phone's portrait); [entry] no backdrop is drawn, Start's
//           title is forced white and the consent's foot is pushed off the screen.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1600) : '')) };
  const MUT = !!process.env.MUTATE;
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1600, height: 1100 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  const base = 'if(G.on)stopTour();if(G.gd){G.gd.manual=true;if(G.gd.pages)gdPagesEnd("t15q",false);if(G.gd.cur)gdStop("t15q")}if(ui.mini)ui.mini=null;closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;' +
    'var ob=ph.querySelector(".onb");if(ob)ob.remove();ui.fbx.consent=false;fbConsentDraw();ui.fbx.privacy=false;fbPrivacyDraw();D.app.welcome.on=false;LAB.noCamera=false;LAB.phone.net=null;G.gd.camPerm="allowed";setWall("lisbon");if(ui.tap)tapClose();' +
    'ui.camX=.5;ui.camY=.5;ui.camZoom=1;ui.camYaw=0;ui.camPitch=0;P.profile.motion="reduced";goScreen("main",{stop:"closed",reset:true});pointOpen("painting");renderPhone(false);';
  if (MUT) await R('formatClasses=function(){return""};unpromptedMay=(function(f){return function(r,s,st,n){s=Object.assign({},s,{notices:[]});return f(r,s,st,n)}})(unpromptedMay);fbLog=(function(f){return function(){var w=studyWrite;studyWrite=function(){return false};try{return f.apply(null,arguments)}finally{studyWrite=w}}})(fbLog);""');
  if (MUT) console.log('MUTATION: no format classes; notices ignored by the manager; no line written to the session file');

  // ---------- [formats] ----------
  const STATES = {
    start: 'startShow(null,true);',
    pages: 'gdPagesPreview("pg_hello");',
    camera_off: 'gdPagesPreview("pg_camera");gdCamAsk();gdCamAnswer(false);',
    wall: '',
    explore: 'LAB.noCamera=true;goScreen("explore",{stop:"closed",reset:true});',
    you: 'goScreen("you",{stop:"closed"});',
    settings: 'openOverlay("settings");',
    help: 'openOverlay("settings");renderPhone(true);var v=ph.querySelector(".vset"),h=v&&v.querySelector("[data-varea=help]");if(v&&h)v.scrollTop=h.offsetTop-12;',
    consent: 'P.fb.consent=null;fbConsentShow();',
    card_half: 'goScreen("main",{stop:"half"});',
    notice: 'netDemo();LAB.phone.net="offline";netFollow();netPaint();',
    mini: 'miniDemo();' };
  /* the measures, in the device's own px (offsetLeft/Top chains up to the phone: the Lab scales the frame, the layout is the device's) */
  const MEASURE = `(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,d=dev(),S=d.safe,W=d.w,H=d.h,out={fmt:[].filter.call(ph.classList,function(c){return/^ts-fmt-/.test(c)}),small:[],off:[],clip:[],unsafe:[]};
    var vis=function(e){var cs=getComputedStyle(e);if(cs.visibility==="hidden"||cs.display==="none"||+cs.opacity===0)return false;var q=e.getBoundingClientRect();return q.width>0&&q.height>0};
    var box=function(e){var q=e.getBoundingClientRect();return{l:(q.left-r.left)/k,t:(q.top-r.top)/k,r:(q.right-r.left)/k,b:(q.bottom-r.top)/k,w:q.width/k,h:q.height/k}};
    var name=function(e){return(e.className&&e.className.baseVal===undefined?String(e.className):e.tagName).slice(0,90)+":"+(e.textContent||e.getAttribute("aria-label")||"").trim().slice(0,24)};
    /* the hit area: the control's box, or its unseen hit box when the component grows one (a ::before / ::after of at least the touch target, components/buttons.css) */
    var hit=function(e,q){var w=q.w,h=q.h;["::before","::after"].forEach(function(p){var cs=getComputedStyle(e,p);if(cs.content==="none"||cs.position!=="absolute"||cs.pointerEvents==="none")return;var pw=parseFloat(cs.width),pH=parseFloat(cs.height);if(pw>0&&pH>0){w=Math.max(w,pw);h=Math.max(h,pH)}});return[w,h]};
    var covered=function(e){var q=e.getBoundingClientRect(),x=q.left+q.width/2,y=q.top+q.height/2,t=document.elementFromPoint(x,y);return!(t&&(t===e||e.contains(t)||t.contains(e)))};
    /* clipped by a scroller (a chip row that scrolls sideways, a sheet scrolled down): out of its box is out of view, never off the screen */
    var scrolledAway=function(e,q){for(var a=e.parentElement;a&&a!==ph;a=a.parentElement){var cs=getComputedStyle(a);if(/(auto|scroll|hidden)/.test(cs.overflowX+cs.overflowY+cs.overflow)){var b=a.getBoundingClientRect();if(q.right<=b.left+1||q.left>=b.right-1||q.bottom<=b.top+1||q.top>=b.bottom-1)return true;
      if(/(auto|scroll)/.test(cs.overflowX)&&(q.left<b.left-1||q.right>b.right+1))return true;if(/(auto|scroll)/.test(cs.overflowY)&&(q.top<b.top-1||q.bottom>b.bottom+1))return true}}return false};
    ph.querySelectorAll("button,a[href],input,select,[role=button],[role=switch],[role=tab]").forEach(function(e){if(!vis(e)||e.disabled||e.closest(".ts-sysdock__item[aria-hidden=true]"))return;var q=box(e);
      if(q.r<0||q.b<0||q.l>W||q.t>H)return;if(covered(e)||scrolledAway(e,e.getBoundingClientRect()))return;var hb=hit(e,q);if(Math.min(hb[0],hb[1])<44-0.5)out.small.push([name(e),Math.round(hb[0]),Math.round(hb[1])]);
      if(q.l<S.left-0.5||q.t<S.top-0.5||q.r>W-S.right+0.5||q.b>H-S.bottom+0.5)out.unsafe.push([name(e),Math.round(q.l),Math.round(q.t)])});
    var tw=document.createTreeWalker(ph,NodeFilter.SHOW_TEXT,null);var n;while(n=tw.nextNode()){var t=n.textContent.trim();if(!t)continue;var e=n.parentElement;if(!e||!vis(e)||e.closest(".mn-ptr,.hint,#world,svg"))continue;
      var rg=document.createRange();rg.selectNodeContents(n);var q=rg.getBoundingClientRect();if(!q.width)continue;var b2={l:(q.left-r.left)/k,t:(q.top-r.top)/k,r:(q.right-r.left)/k,b:(q.bottom-r.top)/k};
      var sc=e.closest(".scr,.vset,.gdpages .gdpg-mid,.fb-consent,.onb-in,.ts-sysdock");if(sc){var sr=sc.getBoundingClientRect();if(q.bottom<sr.top||q.top>sr.bottom)continue}
      if(covered(e)||scrolledAway(e,q))continue;
      if(b2.r>W+1||b2.l<-1)out.off.push([name(e),Math.round(b2.l),Math.round(b2.r)]);
      var cs=getComputedStyle(e);if((cs.overflowX==="hidden"||cs.overflow==="hidden")&&e.scrollWidth>e.clientWidth+1&&cs.textOverflow!=="ellipsis")out.clip.push([name(e),e.scrollWidth,e.clientWidth]);
      if(b2.t<S.top-0.5&&b2.b>0||b2.l<S.left-0.5&&b2.r>0)out.unsafe.push(["text "+name(e),Math.round(b2.l),Math.round(b2.t)])}
    return out})()`;
  const FMT = { phone_p: 'phone-p', phone_l: 'phone-l', tablet_p: 'tablet-p', tablet_l: 'tablet-l' };
  const rep = {};
  const light = 'if(G.gd&&G.gd.pages)gdPagesEnd("t15q",false);if(ui.mini)ui.mini=null;closeOverlays();ui.fbx.consent=false;fbConsentDraw();LAB.noCamera=false;LAB.phone.net=null;netFollow();ui.net.shown=null;netPaint();G.gd.camPerm="allowed";if(ui.tap)tapClose();goScreen("main",{stop:"closed",reset:true});';
  for (const dv of Object.keys(FMT)) {
    await R(base + 'deviceTo("' + dv + '");renderPhone(false);""');
    for (const st of Object.keys(STATES)) {
      await R(light + STATES[st] + 'renderPhone(true);""'); await W(st === 'pages' || st === 'camera_off' || st === 'start' || st === 'mini' ? 300 : 120);
      const m = await J(MEASURE); rep[dv + '/' + st] = m;
    }
  }
  /* what the components draw in every format (phone portrait too) is theirs, named here with the reason (a component round fixes it): the
     format layer adds none. ITEM: [class prefix, why]. Round L2f: the small controls (chip, segmented, switch, the small, text and icon
     buttons, the Reconstruction label) grow their hit area in the component layer, so none is listed */
  const KNOWN = [
    ['ts-type--eyebrow', 'the card\'s eyebrow at its sheet\'s top edge (text, under the status bar only while the side sheet is scrolled to its top)'],
    ['vtry', 'Settings\' Things to try link: drawn above the sheet\'s scroll top']];
  const known = x => KNOWN.some(k => k[0] instanceof RegExp ? k[0].test(x[0]) : String(x[0]).indexOf(k[0]) >= 0);
  Object.keys(rep).forEach(k => { const m = rep[k]; m.known = m.small.filter(known).length; m.small = m.small.filter(x => !known(x)); m.unsafe = m.unsafe.filter(x => !known(x)) });
  const cls = Object.keys(rep).filter(k => rep[k].fmt.indexOf('ts-fmt-' + FMT[k.split('/')[0]]) < 0);
  ok('[formats] every state in every format carries its format\'s class (ts-fmt-phone-p, -phone-l, -tablet-p, -tablet-l)', cls.length === 0, cls.slice(0, 8));
  const off = Object.keys(rep).filter(k => rep[k].off.length || rep[k].clip.length).map(k => [k, rep[k].off.slice(0, 3), rep[k].clip.slice(0, 3)]);
  ok('[formats] no word outside the screen or clipped by its box, in the 4 formats', off.length === 0, off.slice(0, 6));
  const sm = Object.keys(rep).filter(k => rep[k].small.length).map(k => [k, rep[k].small.slice(0, 4)]);
  ok('[formats] every control at least 44 px both ways, in the 4 formats', sm.length === 0, sm.slice(0, 6));
  const us = Object.keys(rep).filter(k => rep[k].unsafe.length).map(k => [k, rep[k].unsafe.slice(0, 4)]);
  ok('[formats] no control or word under the device\'s safe area (the status bar, a landscape phone\'s cut-out side)', us.length === 0, us.slice(0, 6));
  const fm = await J('D.theme.formats.map(function(f){return f.format+":"+[formatOf(844,390),formatOf(820,1180),formatOf(1180,820),formatOf(390,844)].map(function(x){return x.format}).join("/")})[0]');
  ok('[formats] the rule as data: 844x390 a landscape phone, 820x1180 a tablet, 1180x820 a landscape tablet, 390x844 a phone', /phone-l\/tablet-p\/tablet-l\/phone-p$/.test(fm), fm);
  await R(base + 'deviceTo("phone_p");renderPhone(false);""');
  tsec('formats');

  // ---------- [entry] (round L2f) ----------
  if (MUT) await R('entryBgHtml=function(){return""};var ms=document.createElement("style");ms.textContent=".st .st-t{color:rgb(255,255,255)!important}.fb-page__foot{translate:0 600px}";document.head.appendChild(ms);""');
  const lum = c => { const m = /(\d+)[, ]+(\d+)[, ]+(\d+)/.exec(c) || [0, 0, 0, 0]; return (0.2126 * m[1] + 0.7152 * m[2] + 0.0722 * m[3]) / 255 };
  const ent = {};
  for (const dv of Object.keys(FMT)) for (const mode of ['light', 'dark']) {
    await R(base + 'deviceTo("' + dv + '");setProfile("mode","' + mode + '","settings");renderPhone(false);startShow(null,true);renderPhone(true);""'); await W(250);
    const st = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,t=ph.querySelector(".st .st-t"),band=ph.querySelector(".st-in"),w=ph.querySelector(".st-words"),go=ph.querySelector(".st [data-start]");if(!t||!band||!w||!go)return null;var q=function(e){var b=e.getBoundingClientRect();return{t:(b.top-r.top)/k,b:(b.bottom-r.top)/k,l:(b.left-r.left)/k,r:(b.right-r.left)/k}};' +
      'return{ink:getComputedStyle(t).color,H:dev().h,W:dev().w,words:q(w),title:q(t),go:q(go),shade:!!ph.querySelector(".st-shade")}})()');
    await R(light + 'P.fb.consent=null;fbConsentShow();renderPhone(true);""'); await W(250);
    const co = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,c=ph.querySelector(".fb-consent");if(!c)return null;var b=c.getBoundingClientRect(),bs=[].map.call(c.querySelectorAll("button"),function(x){var q=x.getBoundingClientRect();return{w:Math.round(q.width/k),b:Math.round((q.bottom-r.top)/k),r:Math.round((q.right-r.left)/k),k:x.dataset.fbconsent||x.dataset.fbprivacy}});' +
      'return{cover:Math.abs(b.width-r.width)<2&&Math.abs(b.height-r.height)<2,bg:!!c.querySelector(".ent-pic"),bs:bs,H:dev().h,W:dev().w,panel:c.classList.contains("ts-panel")}})()');
    await R('ui.fbx.consent=false;fbConsentDraw();""');
    ent[dv + '/' + mode] = { st, co };
  }
  const inkBad = Object.keys(ent).filter(k => { const s = ent[k].st; return !s || s.shade || (/light$/.test(k) ? lum(s.ink) > 0.35 : lum(s.ink) < 0.65) });
  ok('[entry] Start: its title in the mode\'s own ink (light: dark words on the page\'s ground; dark: light words), no black shade element, in the 4 formats', inkBad.length === 0, inkBad.map(k => [k, ent[k].st && ent[k].st.ink]));
  const picBad = Object.keys(ent).filter(k => { const s = ent[k].st; return !s || s.words.t < s.H / 3 || s.title.r > s.W + 1 || s.title.l < -1 || s.go.b > s.H + 1 });
  ok('[entry] Start: the picture clear over at least the top third (the words start below it), the title and Start inside the screen, in the 4 formats', picBad.length === 0, picBad.map(k => [k, ent[k].st && [ent[k].st.words, ent[k].st.title, ent[k].st.go]]));
  const coBad = Object.keys(ent).filter(k => { const c = ent[k].co; if (!c || !c.cover || !c.bg || c.panel || c.bs.length !== 4) return true; const y = c.bs.filter(x => x.k === 'yes')[0], n = c.bs.filter(x => x.k === 'no')[0]; return !y || !n || Math.abs(y.w - n.w) > 1 || c.bs.some(x => x.b > c.H + 1 || x.r > c.W + 1) });
  ok('[entry] the consent: a page of its own covering the screen, on the entry\'s backdrop; Yes and No the same width; its 4 buttons on the screen, in the 4 formats', coBad.length === 0, coBad.map(k => [k, ent[k].co]));
  const entLines = await J('["en","pt"].map(function(l){return fbConsentKeys().map(function(k){return String((D.words.tx[k]||{})[l]||"").replace("{name}","Azu").length})})');
  ok('[entry] the consent\'s lines: 4, each under 100 characters, EN and PT', entLines.length === 2 && entLines.every(a => a.length === 4 && a.every(n => n > 0 && n < 100)), entLines);
  await R(base + 'deviceTo("phone_p");renderPhone(false);""');
  const bgs = {};
  for (const [k, code] of [['hello', 'gdPagesPreview("pg_hello");'], ['camera', 'gdPagesPreview("pg_camera");'], ['choose', 'gdPagesPreview("pg_choose");'], ['who', 'D.app.onboarding.askAudience="card";P.profile.asked=false;goScreen("main",{stop:"half"});renderPhone(false);']]) {
    await R(light + code + 'renderPhone(true);""'); await W(250);
    bgs[k] = await J('(function(){var h=ph.querySelector(".gdpages,.onb");if(!h)return null;var pc=h.querySelector(".ent-pic");return!!pc&&getComputedStyle(pc).display!=="none"&&/url\\(/.test(pc.style.backgroundImage)})()');
    await R('var ob=ph.querySelector(".onb");if(ob)ob.remove();P.profile.asked=true;""');
  }
  ok('[entry] Hello, the camera\'s page, Choose and Who\'s exploring stand on the entry\'s backdrop (the wall\'s picture)', Object.keys(bgs).every(k => bgs[k] === true), bgs);
  const chs = {};
  for (const dv of Object.keys(FMT)) {
    await R(base + 'deviceTo("' + dv + '");renderPhone(false);var O=D.app.onboarding;O.askAudience="start";O.askLength="start";O.askInterests="start";P.profile.asked=false;gdPagesPreview("pg_choose");renderPhone(true);""'); await W(250);
    chs[dv] = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,g=ph.querySelector(\'.gdpages [data-gdpg="next"]\'),c=ph.querySelector(".chs");if(!g||!c)return null;var q=g.getBoundingClientRect();return{b:Math.round((q.bottom-r.top)/k),H:dev().h,qs:c.querySelectorAll("[data-chsq]").length,scroll:c.scrollHeight>c.clientHeight+1}})()');
    await R('var O=D.app.onboarding;O.askAudience="card";O.askLength="tour";O.askInterests="tour";P.profile.asked=true;gdPagesEnd("t15q",false);""');
  }
  const chBad = Object.keys(chs).filter(k => !chs[k] || chs[k].b > chs[k].H + 1 || chs[k].qs < 4);
  ok('[entry] Choose with its four questions: Let\'s go stays on the screen (the questions scroll above it), in the 4 formats', chBad.length === 0, chs);
  await R(base + 'deviceTo("phone_p");setProfile("mode","light","settings");renderPhone(false);""');
  tsec('entry');

  // ---------- [unprompted] ----------
  const reg = await J('unpromptedList().map(function(r){return[r.id,r.cls,r.pace,r.node,r.unity,!!r.name]})');
  const bad = reg.filter(r => !r[1] || !r[2] || !r[3] || !r[4] || !r[5]);
  ok('[unprompted] the registry: at least 34 things (J section 9), each with its class, pacing, owner node, Unity owner and name', reg.length >= 34 && bad.length === 0, { n: reg.length, bad });
  const pure = await J(`(function(){var o={id:"x.offer",cls:"offer",kind:"look",pace:"offer"},a={id:"x.ask",cls:"ask",kind:"ask",pace:"offer"},n={id:"x.note",cls:"notice"},s={id:"x.safe",cls:"safety"},st={offer:{often:"sometimes",t0:-1e9}},t=0;
    return{free:unpromptedMay(o,{},st,t).ok,notice:unpromptedMay(o,{notices:["net.notice"]},st,t),safetyOverNotice:unpromptedMay(n,{safety:true},st,t).ok,safety:unpromptedMay(s,{safety:true,notices:["x"]},st,t).ok,
      one:unpromptedMay(o,{showing:"x.ask"},st,t),answer:unpromptedMay(o,{answer:true},st,t),noticeAlways:unpromptedMay(n,{showing:"x.ask",answer:true},st,t).ok,
      next:(unpromptedNext([o,n,a],{},st,t)||{}).id,nextHeld:(unpromptedNext([o,a],{notices:["n"]},st,t)||{id:null}).id}})()`);
  ok('[unprompted] the rules: a system notice holds every offer back, a safety notice beats a notice, one at a time, the visitor\'s answer holds them, a notice never waits; the order notice > ask > offer',
    pure.free && !pure.notice.ok && /system notice/.test(pure.notice.why) && !pure.safetyOverNotice && pure.safety && !pure.one.ok && !pure.answer.ok && pure.noticeAlways && pure.next === 'x.note' && pure.nextHeld === null, pure);
  // on the page: the network banner holds the ask; gone, the ask may; a look shown holds the ask (one at a time)
  await R(light + 'if(typeof tdOfferHide==="function")tdOfferHide();ph.querySelectorAll(".rt-offer").forEach(function(e){e.remove()});if(G.utter)stopSpeech();ui.unp.showing=null;ui.unp.offer={};ui.unp.visit=G.svVisit;P.suggest=sgMemNew();P.suggest.t0=rtNow()-20*60000;""');
  const pg = await J('(function(){var a0=unpromptedMayNow("guide.ask");LAB.phone.net="offline";netFollow();ui.net.shown="banner";netPaint();var a1=unpromptedMayNow("guide.ask");var mark=unpromptedSlot().notices.slice();LAB.phone.net=null;netFollow();ui.net.shown=null;netPaint();var a2=unpromptedMayNow("guide.ask");' +
    'var el=document.createElement("div");el.className="rt-offer sg-look";el.style.cssText="position:absolute;left:10px;top:10px;width:40px;height:40px";ph.appendChild(el);unpromptedAfter("suggest.look","shown");var a3=unpromptedMayNow("guide.ask");el.remove();var a4=unpromptedMayNow("guide.ask");return{a0:a0,a1:a1,mark:mark,a2:a2,a3:a3,a4:a4}})()');
  ok('[unprompted] on the phone: the network banner holds the in-tour ask back (system notices first); gone, it may; a look suggestion shown holds it (one at a time); gone, the slot is free and only the offers\' one gap holds it',
    pg.a0.ok && !pg.a1.ok && pg.mark.indexOf('net.notice') >= 0 && pg.a2.ok && !pg.a3.ok && /one at a time/.test(pg.a3.why) && (pg.a4.ok || pg.a4.why === 'the gap'), pg);
  // the guide's offline line comes and goes by itself (its timer clears its own record)
  const say0 = await J('(function(){netSay("t15q");return!!ph.querySelector("[data-sysown=\\"net.say\\"]")&&unpromptedSlot().notices.indexOf("net.say")>=0})()');
  await W(await J('netSlowMs()/2+300'));
  const say1 = await J('({el:!!ph.querySelector("[data-sysown=\\"net.say\\"]"),slot:unpromptedSlot().notices.indexOf("net.say")>=0})');
  ok('[unprompted] the guide\'s offline line (net.say) shows, then clears itself after its time', say0 && !say1.el && !say1.slot, { say0, say1 });
  const burst = await J('unpromptedBurst()');
  ok('[unprompted] fire several at once (the console\'s burst): the notice first, then the ask, the look, the time offer', burst.order.join() === 'net.notice,guide.ask,suggest.look,time.offer', burst);
  const dock = await J('(function(){sysNotice("pack.offer","top",compHtml("message",{form:"system",tone:"info",text:"p"}));sysNotice("net.notice","top",compHtml("message",{form:"system",tone:"warn",text:"n"}));sysNotice("main.hint","top",compHtml("message",{form:"system",tone:"info",text:"m"}));' +
    'var o=[].map.call(ph.querySelectorAll(".ts-sysdock--top > [data-sysown]"),function(x){return x.dataset.sysown});["pack.offer","net.notice","main.hint"].forEach(function(k){sysNotice(k,"top","")});return o})()');
  ok('[unprompted] the dock orders by class and priority: the network notice, the wall-out-of-view hint, then the pack offer', dock.join() === 'net.notice,main.hint,pack.offer', dock);
  const gone = await J('[typeof OFFER_PACE,typeof sgPace,typeof sgPaced,typeof SYS_ORDER,typeof offerPace,UNPROMPTED_PACE.offer.gap_min.sometimes]');
  ok('[unprompted] one pacer: OFFER_PACE, sgPace and SYS_ORDER are gone; the offer pace is the manager\'s', gone.slice(0, 4).every(t => t === 'undefined') && gone[4] === 'function' && gone[5] === 4, gone);
  tsec('unprompted');

  // ---------- [instruments] ----------
  // without consent: nothing written, every feature on
  await R(base + 'forgetVisitor();D.app.feedback.metrics=true;D.app.feedback.study=false;LAB.study.adapt=true;LAB.study.lock=false;LAB.study.cond="";P.fb.consent=null;fbConsentShow();renderPhone(true);""'); await W(300);
  await p.click('#ph .fb-consent [data-fbconsent="no"]'); await W(300);
  await R('doAction("card","painting","t15q");""'); await W(400);
  const no = await J('({c:P.fb.consent,s:P.fb.session,file:studyFile().length,card:ui.stop!=="closed",ask:(openOverlay("ask"),overlayOn("ask")),line:(closeOverlay("ask"),studySessionLine())})');
  ok('[instruments] without consent: nothing is written (no session, no file line), the card and Ask still open, Help says there is no session',
    no.c === 'no' && !no.s && no.file === 0 && no.card && no.ask && /No session|Sem sess/.test(no.line), no);
  // a child: the guardian's consent, then the child's assent, by real taps; Adaptive Off recorded
  await R(light + 'forgetVisitor();LAB.study.adapt=true;studyAdapt(false);P.fb.consent=null;fbConsentShow();renderPhone(true);""'); await W(300);
  await p.click('#ph .fb-consent [data-fbconsent="child"]'); await W(250);
  const g1 = await J('(ph.querySelector(".fb-consent")||{dataset:{}}).dataset.fbstep');
  await p.click('#ph .fb-consent [data-fbconsent="guardian"]'); await W(250);
  const g2 = await J('(ph.querySelector(".fb-consent")||{dataset:{}}).dataset.fbstep');
  await p.click('#ph .fb-consent [data-fbconsent="assent"]'); await W(400);
  const ch = await J('({c:P.fb.consent,who:P.fb.who,id:P.fb.session,okid:studyIdOk(P.fb.session),ev:studyEvents().map(function(e){return e.feature+"."+e.ev+":"+(e.what||"")+":"+(e.adapt||"")})})');
  ok('[instruments] a child: A child, with a grown-up -> the guardian\'s consent -> the child\'s assent -> yes, as "guardian + assent"; a readable session id (AAA-AAA)',
    g1 === 'guardian' && g2 === 'assent' && ch.c === 'yes' && ch.who === 'guardian + assent' && ch.okid, { g1, g2, ch });
  ok('[instruments] the session\'s start in its file: the consent, then the profile with Adaptive Off and the condition',
    /^app\.consent:yes · guardian \+ assent/.test(ch.ev[0] || '') && /^session\.start:.*:off$/.test(ch.ev[1] || ''), ch.ev.slice(0, 3));
  await R('openOverlay("settings");renderPhone(true);""'); await W(300);
  const held = await J('({style:!!ph.querySelector(".vset .vstyle [disabled], .vset .vstyle .is-disabled, .vset .vstyle[aria-disabled=true]"),line:(ph.querySelector(".vset .vsession")||{}).textContent||""})');
  ok('[instruments] Help and about shows the session id and the version; Adaptive Off holds the style in Settings', held.line.indexOf(ch.id) >= 0 && held.line.indexOf('0.99') >= 0 && held.style, held);
  await R('studyAdapt(true);closeOverlays();renderPhone(true);""');
  // one event of each declared M2a kind
  await R('setProfile("mode","dark","settings");doAction("card","painting","t15q");""'); await W(300);
  await R('sheetTo("closed");renderPhone(false);""'); await W(200);
  await R('sheetTo("full");renderPhone(false);startTour();""'); await W(1500); await R('stopTour();""'); await W(200);
  await R('setTime("years",1650,TIME_RULES.by.filter(function(b){return b!=="editor"})[0]);emit("find.filter");LAB.noCamera=true;""'); await W(1300);
  await R('LAB.noCamera=false;studyFrameFlush();unpromptedAfter("suggest.look","shown");unpromptedAfter("suggest.look","notnow");window.dispatchEvent(new ErrorEvent("error",{message:"t15q"}));""'); await W(1000);
  await R('LAB.previewBar=true;renderPhone(true);""'); await W(200);
  const markBtn = p.locator('#ptool button[data-pt="studyMark"]');
  if (await markBtn.count()) { await markBtn.first().scrollIntoViewIfNeeded().catch(() => {}); await markBtn.first().click({ force: true }) } else await R('LAB.study.marks++;fbLog("mark","study",String(LAB.study.marks));""');
  await W(300); await R('studyEnd("t15q");""');
  const got = await J('studyEvents().map(function(e){return e.feature+"."+e.ev})');
  const NEED = ['session.start', 'app.consent', 'profile.change', 'card.open', 'card.close', 'tour.start', 'tour.step', 'tour.stop', 'time.change', 'search.use', 'ar.state', 'frame.perf', 'study.mark', 'unprompted.shown', 'unprompted.notnow', 'app.error', 'session.end'];
  const miss = NEED.filter(k => got.indexOf(k) < 0);
  ok('[instruments] one event of each declared M2a kind read back from the session\'s file (session, consent, profile, card open / close, tour, time, search, AR state, frame time, mark, unprompted, error)', miss.length === 0, { miss, got });
  const cl = await J('studyEvents().filter(function(e){return e.feature==="card"&&e.ev==="close"})[0]||null');
  ok('[instruments] a card\'s close carries its dwell (ms) and the blocks reached (n)', !!cl && cl.ms >= 100 && cl.n != null, cl);
  const rem = await J('(function(){var e=LAB.outbox.filter(function(r){return r.kind==="event"}).pop();return e?{aud:e.body.aud,look:e.body.look,sess:e.body.session}:null})()');
  ok('[instruments] the remote copy carries no profile field outside study mode (the session file keeps them)', !!rem && rem.aud === undefined && rem.look === undefined && !!rem.sess, rem);
  const ex = await J('(function(){var a=URL.createObjectURL;URL.createObjectURL=function(){return"blob:t15q"};var t=studyExport();URL.createObjectURL=a;return{lines:(t||"").trim().split("\\n").length,file:studyFile().length}})()');
  ok('[instruments] Export sessions gives the session\'s file, one JSON line an event', ex.lines === ex.file && ex.file >= NEED.length, ex);
  tsec('instruments');

  // ---------- [publish] ----------
  await R(base + 'LAB.newWalls=[];ui.tab="publish";ui.q="";PUB_NODES.forEach(function(n){ui.op["pub:"+n]=true});renderAll(true);""'); await W(500);
  const pub = await J('PUB_NODES.map(function(n){var want=ED_INDEX.checks.filter(function(c){return c.group===n}).length,f=ed.querySelector(\'[data-fo="pub:\'+n+\'"]\'),got=f?f.querySelectorAll("[data-gonode]").length:-1;return[n,want,got]})');
  const total = pub.reduce((s, x) => s + x[1], 0);
  ok('[publish] tab 9: each node lists exactly the rows whose check names it, each with a link to its home (' + total + ' lines)', total >= 15 && pub.every(x => x[1] === x[2]), pub);
  const openNew = async () => { await p.click('#newwall'); await W(200) };
  await openNew();
  const dis0 = await J('(function(){var b=document.querySelector(\'#kpop [data-kpop="create"]\');return!!b&&b.disabled})()');
  await p.fill('#kpop [data-nw="name"]', 'Lisbon'); await W(100);
  const disDup = await J('document.querySelector(\'#kpop [data-kpop="create"]\').disabled');
  await p.fill('#kpop [data-nw="name"]', 'Chafariz'); await W(100);
  await p.click('#kpop [data-kpop="create"]'); await W(250);
  const c1 = await J('({n:LAB.newWalls.length,w:LAB.newWalls[0],pop:!!document.getElementById("kpop"),opt:!!document.querySelector(\'#edwall option[data-newwall="Chafariz"]\')})');
  ok('[publish] + New wall > Create wall: disabled while the name is empty or a wall\'s, then adds Chafariz (English and Portuguese, Empty) to the picker and closes', dis0 && disDup && c1.n === 1 && c1.w.name === 'Chafariz' && c1.w.langs.join() === 'en,pt' && c1.w.from === 'empty' && !c1.pop && c1.opt, { dis0, disDup, c1 });
  await openNew(); await p.fill('#kpop [data-nw="name"]', 'Mural'); await p.click('#kpop [data-kpop="cancel"]'); await W(200);
  const c2 = await J('({n:LAB.newWalls.length,pop:!!document.getElementById("kpop")})');
  ok('[publish] + New wall > Cancel: nothing added, closed', c2.n === 1 && !c2.pop, c2);
  await openNew(); await p.fill('#kpop [data-nw="name"]', 'Mural'); await p.click('#kpop .kpop__x'); await W(200);
  const c3 = await J('({n:LAB.newWalls.length,pop:!!document.getElementById("kpop")})');
  ok('[publish] + New wall > its X: Cancel, nothing added, closed', c3.n === 1 && !c3.pop, c3);
  await openNew(); await p.fill('#kpop [data-nw="name"]', 'Mural'); await p.press('#kpop [data-nw="name"]', 'Escape'); await W(200);
  const c4 = await J('({n:LAB.newWalls.length,pop:!!document.getElementById("kpop")})');
  ok('[publish] + New wall > Esc: Cancel, nothing added, closed', c4.n === 1 && !c4.pop, c4);
  await openNew(); await p.fill('#kpop [data-nw="name"]', 'Panorama'); await p.click('#kpop [data-nwlang="pt"]'); await p.selectOption('#kpop [data-nw="from"]', 'copy'); await p.press('#kpop [data-nw="name"]', 'Enter'); await W(250);
  const c5 = await J('({n:LAB.newWalls.length,w:LAB.newWalls[1],pop:!!document.getElementById("kpop")})');
  ok('[publish] + New wall > Enter: Create wall (Panorama, English only, a copy of the open wall)', c5.n === 2 && c5.w.name === 'Panorama' && c5.w.langs.join() === 'en' && c5.w.from === 'copy' && !!c5.w.copyOf && !c5.pop, c5);
  await R('LAB.newWalls=[];edWallBar();ui.tab="app";renderAll(true);""');
  tsec('publish');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the run finished: ' + e.message) }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
