// test15q (about 2-3 min, Edge over the local server): node tests/test15q.js -> PASS/FAIL per check. Round L2e: the app shell, M2 ready.
// [formats]     the shell in the four formats (phone and tablet, portrait and landscape: core/theme.js formatOf, screen/formats.css): each
//               state (Start, the first pages, the camera refused, the wall's chrome, Explore, You, Settings, Help and about, the
//               consent, the card at Half, a notice, the Mini player) carries its format's class; no word outside the screen or clipped
//               by its box; every control at least 44 px both ways; no control or word under the device's safe area.
// [entry]       the entry's look (round L2f; screen/start.js, feedback/feedback.js, guidance/present.js): Start's words in the mode's own ink
//               on a band of the page's ground (light: dark words; dark: light words), the picture clear over at least a third of the
//               screen; the consent a page of its own covering the screen, on the entry's backdrop, Yes and No the same width and every
//               button on the screen in the four formats; its lines short (under 100 characters, EN and PT); Hello, Choose and Who's
//               exploring on the backdrop, the camera's panel on the wall itself; Choose's Let's go on the screen with every question asked.
// [flow]        round L3g, the entry rethought, by real taps from Start the app: Start hands over by itself (no button) after its hold and
//               the launch's readiness; the consent first (the pages wait under it), its question, We collect / We never collect, No left
//               and Yes right the same width (Yes the positive kind), the language chip changing it at once; the look page (a preview, the
//               style, light or dark, the text size: each pick at once); the visit page (who's exploring, the language); Azu's welcome
//               (two ways in, his line and question registered as voice lines); the camera's panel over the wall's photo (no Skip);
//               Allow: finding the wall, then the lock; Guide me: the wall's tour starts after the welcome's wake; On my own: no doors;
//               Continue without camera: the flat wall with Turn on the camera, which opens the panel again; Skip on the look page goes to
//               Azu's welcome (not past it).
// [unprompted]  the one manager (services/unprompted-plan.js, services/unprompted.js): the registry holds J section 9's things, each
//               with its class, pacing, owner node and Unity owner; a system notice holds every offer back, a safety notice beats it,
//               one at a time, the visitor's own answer holds them; the burst's order (notice, ask, look, time offer); the dock orders
//               its notices by class and priority; OFFER_PACE, sgPace and SYS_ORDER are gone.
// [instruments] (round L3h: a child's visit: the guardian's why line, Playful and Fun preselected after the child's yes)
// [instruments] the study (services/study-plan.js, services/study.js, feedback/feedback.js): without consent nothing is written and every
//               feature works; a child's path (the guardian's consent, then the child's assent) by real taps; the readable session id
//               and the version in Help and about; one event of each declared M2a kind read back from the session's file; Adaptive Off
//               recorded at the session's start and the profile held in Settings; the remote copy carries no profile outside study
//               mode; Export sessions gives the file's lines.
// [publish]     tab 9 Publish: each node 9.1-9.7 lists exactly the index's rows whose check names it (a link to each home); + New wall by
//               real clicks, one test a button: Create wall (disabled until the name is new, then adds the wall to the picker),
//               Cancel, its X and Esc (nothing added, closed), Enter (Create wall).
// [path]        round L3d, the rest of the path: PT in tu and the wall's own words over the framework's (no city in the framework); Choose's title by
//               the audience; the camera page's demo in the four formats; the ✦ on the sheet's foot over nothing, Azu yielding; Explore's
//               Turn on the camera row and its tap; the pack offer's surface and its stepping away; a landscape phone's pointers clear of the rail.
// MUTATE=1: [unprompted] the manager ignores the system notices; [instruments] fbLog writes no line to the session's file;
//           [formats] the format classes are never put on (every format draws the phone's portrait); [entry] no backdrop is drawn, Start's
//           title is forced white and the consent's foot is pushed off the screen.
//           [flow] Start never hands over by itself, the consent's Yes is drawn on the left, Azu's answer is forgotten, Continue without
//           camera leaves no way back to the camera.
//           [path] the wall has no words of its own, the camera's demo is not drawn, the ✦ keeps its wall place over the card, Explore never offers the camera, the pack offer stays over Explore, the pointers are never fitted.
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
      /* round V1d: Azu at his home leans in from the edge, a quarter past the safe line by design (world/guide-button.js azHomeBox, V1b) */
      var lean=e.classList&&e.classList.contains("az-free")?q.w*(1-AZ_DRAG.inView)+0.5:0;
      if(q.l<S.left-0.5-lean||q.t<S.top-0.5||q.r>W-S.right+0.5+lean||q.b>H-S.bottom+0.5)out.unsafe.push([name(e),Math.round(q.l),Math.round(q.t)])});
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
    const st = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,t=ph.querySelector(".st .st-t"),band=ph.querySelector(".st-in"),w=ph.querySelector(".st-words"),go=ph.querySelector(".st .st-load"),btn=ph.querySelector(".st button");if(!t||!band||!w||!go)return null;var q=function(e){var b=e.getBoundingClientRect();return{t:(b.top-r.top)/k,b:(b.bottom-r.top)/k,l:(b.left-r.left)/k,r:(b.right-r.left)/k}};' +
      'return{ink:getComputedStyle(t).color,H:dev().h,W:dev().w,words:q(w),title:q(t),go:q(go),btn:!!btn,shade:!!ph.querySelector(".st-shade")}})()');
    await R(light + 'P.fb.consent=null;fbConsentShow();renderPhone(true);""'); await W(250);
    const co = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,c=ph.querySelector(".fb-consent");if(!c)return null;var b=c.getBoundingClientRect(),bs=[].map.call(c.querySelectorAll(".fb-page__foot button"),function(x){var q=x.getBoundingClientRect();return{w:Math.round(q.width/k),b:Math.round((q.bottom-r.top)/k),r:Math.round((q.right-r.left)/k),l:Math.round((q.left-r.left)/k),pos:x.classList.contains("ts-btn--positive"),k:x.dataset.fbconsent||x.dataset.fbprivacy}});' +
      'return{cover:Math.abs(b.width-r.width)<2&&Math.abs(b.height-r.height)<2,bg:!!c.querySelector(".ent-pic"),bs:bs,H:dev().h,W:dev().w,panel:c.classList.contains("ts-panel")}})()');
    await R('ui.fbx.consent=false;fbConsentDraw();""');
    ent[dv + '/' + mode] = { st, co };
  }
  const inkBad = Object.keys(ent).filter(k => { const s = ent[k].st; return !s || s.shade || (/light$/.test(k) ? lum(s.ink) > 0.35 : lum(s.ink) < 0.65) });
  ok('[entry] Start: its title in the mode\'s own ink (light: dark words on the page\'s ground; dark: light words), no black shade element, in the 4 formats', inkBad.length === 0, inkBad.map(k => [k, ent[k].st && ent[k].st.ink]));
  const picBad = Object.keys(ent).filter(k => { const s = ent[k].st; return !s || s.btn || s.words.t < s.H / 3 || s.title.r > s.W + 1 || s.title.l < -1 || s.go.b > s.H + 1 });
  ok('[entry] Start: the picture clear over at least the top third (the words start below it), the title and the loader inside the screen, no button, in the 4 formats', picBad.length === 0, picBad.map(k => [k, ent[k].st && [ent[k].st.words, ent[k].st.title, ent[k].st.go, ent[k].st.btn]]));
  const coBad = Object.keys(ent).filter(k => { const c = ent[k].co; if (!c || !c.cover || !c.bg || c.panel || c.bs.length !== 4) return true; const y = c.bs.filter(x => x.k === 'yes')[0], n = c.bs.filter(x => x.k === 'no')[0]; return !y || !n || !y.pos || n.pos || y.l <= n.l || Math.abs(y.w - n.w) > 1 || c.bs.some(x => x.b > c.H + 1 || x.r > c.W + 1) });
  ok('[entry] the consent: a page of its own covering the screen, on the entry\'s backdrop; No left, Yes right (the positive kind), the same width; its 4 buttons on the screen, in the 4 formats', coBad.length === 0, coBad.map(k => [k, ent[k].co]));
  const entLines = await J('["en","pt"].map(function(l){return fbConsentKeys().map(function(k){return String((D.words.tx[k]||{})[l]||"").replace("{name}","Azu").length})})');
  ok('[entry] the consent\'s lines: 3 collected, 3 never, the promise and the small print, each under 100 characters, EN and PT', entLines.length === 2 && entLines.every(a => a.length === 8 && a.every(n => n > 0 && n < 100)), entLines);
  await R(base + 'deviceTo("phone_p");renderPhone(false);""');
  const bgs = {};
  for (const [k, code] of [['hello', 'gdPagesPreview("pg_hello");'], ['camera', 'gdPagesPreview("pg_camera");'], ['choose', 'gdPagesPreview("pg_choose");'], ['who', 'D.app.onboarding.askAudience="card";P.profile.asked=false;goScreen("main",{stop:"half"});renderPhone(false);']]) {
    await R(light + code + 'renderPhone(true);""'); await W(250);
    bgs[k] = await J('(function(){var h=ph.querySelector(".gdpages,.onb");if(!h)return null;var pc=h.querySelector(".ent-pic");return!!pc&&getComputedStyle(pc).display!=="none"&&/url\\(/.test(pc.style.backgroundImage)})()');
    await R('var ob=ph.querySelector(".onb");if(ob)ob.remove();P.profile.asked=true;""');
  }
  ok('[entry] Hello, Choose and Who\'s exploring stand on the entry\'s backdrop (the wall\'s picture); the camera\'s panel on the wall itself', bgs.hello === true && bgs.choose === true && bgs.who === true && bgs.camera === false, bgs);
  const chs = {};
  for (const dv of Object.keys(FMT)) {
    await R(base + 'deviceTo("' + dv + '");renderPhone(false);var O=D.app.onboarding;O.layout="one";O.askAudience="start";O.askLength="start";O.askInterests="start";P.profile.asked=false;gdPagesPreview("pg_choose");renderPhone(true);""'); await W(250);
    chs[dv] = await J('(function(){var r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth,g=ph.querySelector(\'.gdpages [data-gdpg="next"]\'),c=ph.querySelector(".chs");if(!g||!c)return null;var q=g.getBoundingClientRect();return{b:Math.round((q.bottom-r.top)/k),H:dev().h,qs:c.querySelectorAll("[data-chsq]").length,scroll:c.scrollHeight>c.clientHeight+1}})()');
    await R('var O=D.app.onboarding;O.layout="two";O.askAudience="start";O.askLength="tour";O.askInterests="tour";P.profile.asked=true;gdPagesEnd("t15q",false);""');
  }
  const chBad = Object.keys(chs).filter(k => !chs[k] || chs[k].b > chs[k].H + 1 || chs[k].qs < 4);
  ok('[entry] Choose with its four questions: Let\'s go stays on the screen (the questions scroll above it), in the 4 formats', chBad.length === 0, chs);
  await R(base + 'deviceTo("phone_p");setProfile("mode","light","settings");renderPhone(false);""');
  tsec('entry');

  // ---------- [flow] round L3g: the entry rethought, by real taps from Start the app ----------
  if (MUT) await R('startMaybe=function(){};fbYesNo=function(no,yes,a){return\'<div class="fb-acts fb-acts--yn">\'+compHtml("button",{label:TXT(yes),kind:"positive",attrs:\' data-fbconsent="\'+a+\'"\'})+compHtml("button",{label:TXT(no),kind:"outline",attrs:\' data-fbconsent="no"\'})+\'</div>\'};gdPagesEntry=function(){gdPagesNext()};gdCamAgain=function(){return null};""');
  const FB = 'D.app.welcome.on=true;D.app.feedback.metrics=true;D.app.feedback.study=false;D.app.start.on=true;D.app.onboarding.layout="two";D.app.onboarding.askAudience="start";D.app.main.noCam="flat";P.profile.lang="en";P.profile.theme="premium";P.profile.mode="light";P.profile.text="phone";P.fb.consent=null;LAB.noAR=false;arSet("tracking");';
  const now = 'JSON.stringify(0)';
  const tap = async (sel) => { try { await p.click('#ph ' + sel, { timeout: 4000 }); return true } catch (e) { return false } };
  await R(base + FB + 'gdLaunch("first");""');
  const gF0 = await J('({view:ui.view,btn:!!ph.querySelector(".st button"),hold:D.app.start.hold})');
  await W(2600);
  const gF1 = await J('({view:ui.view,t:ui.startT,consent:!!ph.querySelector(".fb-consent:not(.fb-out)"),wait:!!(G.gd.pages&&G.gd.pages.wait),under:!!ph.querySelector(".gdpages .chs")})');
  ok('[flow] Start: no button; it hands over by itself after its hold and the launch\'s readiness (both timed), to the consent, the first page waiting under it', gF0.view === 'start' && !gF0.btn && gF1.view !== 'start' && gF1.t && gF1.t.ms >= gF0.hold * 1000 - 50 && gF1.t.ready != null && gF1.consent && gF1.wait && !gF1.under, [gF0, gF1]);
  await R('if(ui.view==="start")startGo();""'); await W(500);   // a mutation that holds Start: the rest of the flow still runs
  const gC1 = await J('(function(){var c=ph.querySelector(".fb-consent");if(!c)return null;var g=[].map.call(c.querySelectorAll(".fb-consent__g"),function(x){return x.querySelectorAll("li").length});var y=c.querySelector("[data-fbconsent=yes]").getBoundingClientRect(),n=c.querySelector("[data-fbconsent=no]").getBoundingClientRect();return{t:c.querySelector("h2").textContent,g:g,promise:!!c.querySelector(".fb-consent__promise"),ai:!!c.querySelector(".fb-consent__ai"),right:y.left>n.left,same:Math.abs(y.width-n.width)<1.5,pos:c.querySelector("[data-fbconsent=yes]").classList.contains("ts-btn--positive"),chip:!!c.querySelector("[data-entlang=pt]")}})()');
  await tap('.fb-consent [data-entlang="pt"]'); await W(400);
  const gC2 = await J('({t:(ph.querySelector(".fb-consent:not(.fb-out) h2")||{}).textContent,lang:langNow().lang})');
  ok('[flow] the consent: the question, We collect (3) and We never collect (3), the promise and the small print; No left and Yes right, the same width, Yes the positive kind; the language chip changes it at once', !!gC1 && /usage metrics/.test(gC1.t) && gC1.g.join() === '3,3' && gC1.promise && gC1.ai && gC1.right && gC1.same && gC1.pos && gC1.chip && /métricas de uso/.test(gC2.t) && gC2.lang === 'pt', [gC1, gC2]);
  await tap('.fb-consent [data-entlang="en"]'); await W(200); await tap('.fb-consent [data-fbconsent="yes"]'); await W(900);
  const gL1 = await J('({page:gdPageNow()&&gdPageNow().id,consent:P.fb.consent,pv:!!ph.querySelector(".gdpages .chs-pv"),qs:ph.querySelector(".gdpages").dataset.q,dots:ph.querySelectorAll(".gdpg-dots i").length})');
  await tap('[data-chs="theme|playful"]'); await W(250); await tap('[data-chs="mode|dark"]'); await W(250); await tap('[data-chs="text|xl"]'); await W(250);
  const gL2 = await J('({style:profileNow().style,mode:themeMode(),text:P.profile.text,cls:ph.className.indexOf("ts-style-balloons")>=0||document.querySelector(".ts-app.ts-style-balloons")!==null,page:gdPageNow()&&gdPageNow().id})');
  ok('[flow] after Yes the look page: its preview, the style, light or dark and the text size, three pages counted; each pick at once (Playful, Dark, XL) and the page stays', gL1.page === 'pg_choose:@look' && gL1.consent === 'yes' && gL1.pv && gL1.qs === 'style,mode,text' && gL1.dots === 3 && gL2.style === 'playful' && gL2.mode === 'dark' && gL2.text === 'xl' && gL2.page === 'pg_choose:@look', [gL1, gL2]);
  await R('setProfile("theme","premium","settings");setProfile("mode","light","settings");setProfile("text","phone","settings");renderAll(true);""');
  await tap('.gdpages [data-gdpg="next"]'); await W(800);
  const gV1 = await J('({page:gdPageNow()&&gdPageNow().id,qs:ph.querySelector(".gdpages").dataset.q,title:(ph.querySelector(".gdpages .ts-type--display")||{}).textContent})');
  await tap('[data-chs="audience|fun"]'); await W(300);
  await tap('.gdpages [data-gdpg="next"]'); await W(1500);
  const gH1 = await J('({page:gdPageNow()&&gdPageNow().id,aud:audienceNow(),asked:P.profile.asked,ways:[].map.call(ph.querySelectorAll(".gdpg-ways [data-gdpg]"),function(b){return b.dataset.gdpg}),skip:!!ph.querySelector(".gdpages [data-gdpg=skip]"),azu:!!ph.querySelector(".gdpg-art"),voice:voiceLines().filter(function(l){return/Azu.s welcome/.test(l.where)}).length})');
  ok('[flow] the visit page (who\'s exploring, the language), then Azu\'s welcome: Azu, two ways in (Guide me, On my own), no Skip; his line and question listed as voice lines', gV1.page === 'pg_choose:@visit' && /^aud,lang/.test(gV1.qs) && gH1.page === 'pg_hello' && gH1.aud === 'fun' && gH1.asked && gH1.ways.join() === 'guided,own' && !gH1.skip && gH1.azu && gH1.voice >= 2, [gV1, gH1]);
  await tap('.gdpg-ways [data-gdpg="guided"]'); await W(900);
  const gK1 = await J('({page:gdPageNow()&&gdPageNow().id,panel:ph.querySelector(".gdpages").classList.contains("gdpg-panel"),view:ui.view,ar:arNow(),flat:ph.classList.contains("flatwall"),btns:[].map.call(ph.querySelectorAll(".gdpg-foot [data-gdpg]"),function(b){return b.dataset.gdpg}),pic:!!ph.querySelector(".gdpages .ent-pic")})');
  ok('[flow] Guide me: the camera\'s panel over the wall\'s photo (the main screen, the flat wall, no backdrop), Turn on the camera and Continue without camera, no Skip', gK1.page === 'pg_camera' && gK1.panel && gK1.view === 'main' && gK1.ar === 'nocam' && gK1.flat && gK1.btns.join() === 'camera,later' && !gK1.pic, gK1);
  await tap('.gdpages [data-gdpg="camera"]'); await W(300); await tap('.gdpages [data-gdpg="sys:allow"]'); await W(500);
  const gA1 = await J('({pages:!!G.gd.pages,ar:arNow(),perm:G.gd.camPerm,entry:P.gdVisitor.pages&&P.gdVisitor.pages.entry})');
  await W(2200);
  const gA2 = await J('({ar:arNow()})');
  await p.waitForFunction(() => window.LAB && LAB.run('!!ui.route||ui.wl.phase==="doors"'), null, { timeout: 15000 }).catch(() => {});
  const gA3 = await J('({route:!!ui.route,wl:ui.wl.phase,doors:!!ph.querySelector(".wl-doors")})');
  ok('[flow] Allow: the pages end, finding the wall, then tracking; Guide me starts the wall\'s tour after the welcome\'s wake (no doors)', !gA1.pages && gA1.ar === 'finding' && gA1.perm === 'allowed' && gA1.entry === 'guided' && gA2.ar !== 'finding' && gA3.route && !gA3.doors, [gA1, gA2, gA3]);
  await R('if(ui.route&&typeof rtEndRoute==="function")rtEndRoute("t15q");if(G.on)stopTour();wlClose("t15q");""');
  // On my own, Continue without camera, the mark's Turn on, Skip on the look page
  await R(base + FB + 'P.fb.consent="no";gdLaunch("first");""'); await W(2400);
  const gS0 = await J('({page:gdPageNow()&&gdPageNow().id})');
  await tap('.gdpages [data-gdpg="skip"]'); await W(1200);
  const gS1 = await J('({page:gdPageNow()&&gdPageNow().id})');
  await tap('.gdpg-ways [data-gdpg="own"]'); await W(700); await tap('.gdpages [data-gdpg="later"]'); await W(600);
  const gO1 = await J('({pages:!!G.gd.pages,view:ui.view,ar:arNow(),mark:!!ph.querySelector(\'.ar-hint--nocam [data-ar="cam"]\'),entry:P.gdVisitor.pages&&P.gdVisitor.pages.entry})');
  ok('[flow] Skip on the look page goes to Azu\'s welcome (never past it); On my own; Continue without camera: the wall\'s photo with Turn on the camera', gS0.page === 'pg_choose:@look' && gS1.page === 'pg_hello' && !gO1.pages && gO1.view === 'main' && gO1.ar === 'nocam' && gO1.mark && gO1.entry === 'own', [gS0, gS1, gO1]);
  await p.waitForFunction(() => window.LAB && LAB.run('ui.wl.phase===null&&!ui.wl.due'), null, { timeout: 12000 }).catch(() => {});
  const gO2 = await J('({wl:ui.wl.phase,doors:!!ph.querySelector(".wl-doors"),route:!!ui.route})');
  await tap('.ar-hint--nocam [data-ar="cam"]'); await W(600);
  const gO3 = await J('({page:G.gd.pages&&gdPageNow().id,panel:!!ph.querySelector(".gdpages.gdpg-panel"),perm:G.gd.camPerm})');
  ok('[flow] On my own: the welcome asks nothing more (no doors, no tour); Turn on the camera opens the camera\'s panel again', !gO2.doors && !gO2.route && gO3.page === 'pg_camera' && gO3.panel && gO3.perm === 'ask', [gO2, gO3]);
  await R('if(G.gd.pages)gdPagesEnd("t15q",false);G.gd.camPerm="allowed";G.gd.camLater=false;D.app.welcome.on=false;""');
  tsec('flow');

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
  const why = await J('[(ph.querySelector(".fb-consent .fb-consent__why")||{}).textContent,langNow().lang,D.app.feedback.study,P.profile.theme,P.profile.audience]');
  await p.click('#ph .fb-consent [data-fbconsent="guardian"]'); await W(250);
  const g2 = await J('(ph.querySelector(".fb-consent")||{dataset:{}}).dataset.fbstep');
  await p.click('#ph .fb-consent [data-fbconsent="assent"]'); await W(400);
  const ch = await J('({c:P.fb.consent,who:P.fb.who,id:P.fb.session,okid:studyIdOk(P.fb.session),ev:studyEvents().map(function(e){return e.feature+"."+e.ev+":"+(e.what||"")+":"+(e.adapt||"")})})');
  ok('[instruments] a child: A child, with a grown-up -> the guardian\'s consent -> the child\'s assent -> yes, as "guardian + assent"; a readable session id (AAA-AAA)',
    g1 === 'guardian' && g2 === 'assent' && ch.c === 'yes' && ch.who === 'guardian + assent' && ch.okid, { g1, g2, ch });
  const kid = await J('[P.profile.theme,P.profile.audience]');
  ok('[instruments] a child\'s visit (round L3h): the guardian\'s page says why it is there (“Under 13, you decide.”, the age from App › Feedback); after the child\'s yes the look and the visit start on Playful and Fun (their defaults)',
    why[0] === 'Under 13, you decide.' && why[1] === 'en' && !why[2] && why[3] !== 'playful' && kid[0] === 'playful' && kid[1] === 'fun', { why, kid });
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

  // ----- [path] round L3d: the rest of the path (words, the camera's demo, the guide's place, Explore's camera row, the offer's surface, the pointers) -----
  const BASEP = 'if(G.gd.pages)gdPagesEnd("test",false);closeOverlays();tapClose();ui.device="phone_p";P.profile.lang="en";P.profile.theme="premium";P.profile.audience="expert";P.profile.asked=true;P.profile.motion="reduced";G.gd.camPerm="allowed";LAB.noCamera=false;ui.packOffer=false;emit("profileChanged","test");goScreen("main",{stop:"closed",reset:true});renderPhone(false);';
  if (MUT) await R('D.wall.words={};gdCamDemoPick=function(){return null};gbSpot=function(){return"wall"};exploreCamRefused=function(){return false};packOfferOnWall=function(){return!!ui.packOffer};pointersFit=function(){};""');
  await R(BASEP + '""'); await W(300);
  const w1 = await J('({pt:withLang("pt",function(){return[TXT("gd_pg_hello_t"),TXT("gd_pg_guided"),TXT("gd_pg_cam_t"),TXT("onb_style"),TXT("main_bar_you")]}),fw:[D.words.tx.gd_pg_hello.en,D.words.tx.start_eyebrow.en,D.words.tx.start_line.en,wordFor(D.words.tx.onb_title,"en","","fun"),D.words.tx.onb_eyebrow.en,D.words.tx.you_line.en].join(" | "),wall:TXT("start_eyebrow"),' +
    'aud:(function(){P.profile.theme="playful";P.profile.audience="expert";var a=TXT("onb_title");P.profile.theme="premium";P.profile.audience="fun";var b=TXT("onb_title");P.profile.audience="expert";return[a,b]})(),gone:["onb_title_fun","you_title_fun","you_hearts","you_stickers","you_saved_fun","you_h_fun","album_count_fun"].filter(function(k){return!!D.words.tx[k]})})');
  ok('[path] PT says tu on the entry (Olá! Sou o, Guia-me, Vê, Escolhe, Tu)', /^Olá! Sou o /.test(w1.pt[0]) && w1.pt[1] === 'Guia-me' && /^Vê as histórias/.test(w1.pt[2]) && /^Escolhe/.test(w1.pt[3]) && w1.pt[4] === 'Tu', w1.pt);
  ok('[path] the framework\'s words name no wall (no Lisbon, 1755, Panorama, earthquake), and the wall\'s own word shows on the phone', !/Lisbon|1755|Panorama|earthquake/.test(w1.fw) && w1.wall === 'Lisbon · before 1755', [w1.fw, w1.wall]);
  ok('[path] Choose\'s title follows the audience, never the style (Playful + Expert: Expert\'s; Premium + Fun: Fun\'s), and the style\'s keys are gone', w1.aud[0] === 'Make the visit yours' && w1.aud[1] === 'Ready to explore Lisbon?' && w1.gone.length === 0, w1);
  const boxOf = 'function(e){var r=e.getBoundingClientRect(),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;return{l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q}}';
  const camDemo = [];
  for (const dv of ['phone_p', 'phone_l', 'tablet_p', 'tablet_l']) { await R(BASEP + 'ui.device="' + dv + '";renderPhone(false);gdPagesPreview("pg_camera");""'); await W(500);
    camDemo.push(await J('(function(){var B=' + boxOf + ',v=ph.querySelector(".gdpg-view"),L=ph.querySelector(".gdpages");if(!v)return{dv:"' + dv + '",none:true};var vb=B(v),lb=B(L),pic=v.querySelector(".gdpg-view__pic"),bs=getComputedStyle(pic).backgroundSize.split(" ").map(parseFloat),' +
      'mk=[].map.call(v.querySelectorAll("[data-cdmk]"),function(m){var b=B(m),cx=(b.l+b.r)/2,cy=(b.t+b.b)/2;return cx>vb.l&&cx<vb.r&&cy>vb.t&&cy<vb.b&&m.querySelector("canvas").width>0}),tg=B(v.querySelector(".gdpg-view__tag")),t=ph.querySelector(".gdpg-t"),tb=B(t),bt=B(ph.querySelector("[data-gdpg=camera]"));' +
      'return{dv:"' + dv + '",in:vb.l>=lb.l&&vb.r<=lb.r&&vb.t>=lb.t&&vb.b<=lb.b,cover:bs[0]>=100&&bs[1]>=99.9,mk:mk,tag:tg.l>=vb.l-1&&tg.r<=vb.r+1,words:tb.t>=lb.t&&tb.b<=lb.b&&tb.r<=lb.r+1&&(tb.b<=vb.t+1||tb.l>=vb.r-1||tb.t>=vb.b-1),btn:bt.b<=lb.b&&bt.r<=lb.r}})()')); }
  ok('[path] the camera page shows what the app does in the four formats: a viewfinder on the screen, the wall\'s band covering it, three markers inside it, one\'s name open, the title clear of it, Allow on the screen',
    camDemo.every(c => !c.none && c.in && c.cover && c.mk.length === 3 && c.mk.every(Boolean) && c.tag && c.words && c.btn), camDemo);
  await R('gdPagesEnd("test",false);""');
  const gp = [];
  // round V1d: the ✦ comes on the card once the hero's Start is out of sight (the hero is the way in until then): scrolled past it first;
  // a row scrolled under the sheet's foot band is hidden by the band, not under the ✦ (card/chrome.js cardFoot)
  for (const dv of ['phone_p', 'phone_l', 'tablet_p']) { await R(BASEP + 'ui.device="' + dv + '";renderPhone(false);goScreen("main",{stop:"half"});renderPhone(false);scr.scrollTop=700;fabLayer();""'); await W(500);
    gp.push(await J('(function(){var B=' + boxOf + ',w=ph.querySelector(".gbtn-wrap:not(.intour)");if(!w)return{dv:"' + dv + '",none:true};var b=B(w.querySelector(".gbtn")||w),ft=ph.querySelector(".ts-sheet__foot"),fb=ft&&ft.getClientRects().length?B(ft):null,hit=[].filter.call(ph.querySelectorAll(".scr .ts-row,.scr a,.scr .ts-btn"),function(e){if(!e.getClientRects().length)return false;var rg=document.createRange();rg.selectNodeContents(e);var r=B(rg),rb=fb?Math.min(r.b,fb.t):r.b;return r.l<b.r-2&&r.r>b.l+2&&r.t<b.b-2&&rb>b.t+2}).length;' +
      'return{dv:"' + dv + '",place:w.dataset.gbplace,azu:!!w.querySelector(".azfab"),hit:hit,on:b.l>=0&&b.r<=ph.offsetWidth&&b.b<=ph.offsetHeight}})()')); }
  ok('[path] with the card open the ✦ stands on the sheet\'s foot, over no row, link or button, and Azu yields (phone both ways, tablet portrait)', gp.every(g => !g.none && g.place === 'foot' && !g.azu && g.hit === 0 && g.on), gp);
  await R(BASEP + 'D.app.main.noCam="explore";G.gd.camPerm="denied";goScreen("explore",{stop:"closed",reset:true});renderPhone(false);fabLayer();""'); await W(400);
  const xp = await J('(function(){var B=' + boxOf + ',w=ph.querySelector(".gbtn-wrap"),h=ph.querySelector(".xp-h"),row=ph.querySelector("[data-xpcam]"),s=ph.querySelector(".xp .fd,.xp .fd-q");return{inHead:!!(w&&h&&h.contains(w)),azu:!!(w&&w.querySelector(".azfab")),row:!!row,first:!!(row&&s&&B(row).b<=B(s).t+1),words:row?row.textContent:""}})()');
  ok('[path] the camera refused: Explore\'s first row is Turn on the camera (over the search), the ✦ in the head\'s corner, no Azu over the rows', xp.inHead && !xp.azu && xp.row && xp.first && /Turn on the camera/.test(xp.words), xp);
  if (xp.row) { await p.click('#ph [data-xpcam]'); await W(500); }
  const xp2 = await J('({pages:!!G.gd.pages,page:G.gd.pages&&G.gd.pages.run.join(),perm:G.gd.camPerm,demo:!!ph.querySelector(".gdpg-view,.gdpg-alert")})');
  ok('[path] a tap on it opens the camera\'s page again (the permission asked again)', xp2.pages && /^pg_camera/.test(xp2.page) && xp2.perm === 'ask' && xp2.demo, xp2);
  await R('gdPagesEnd("test",false);D.app.main.noCam="flat";""');
  await R(BASEP + 'P.packs={full:"none",offered:false};ui.fbx.consent=false;LAB.phone.net=null;ui.unp.visit=null;window.t15qPack={may:unpromptedMayNow("pack.offer"),shown:packOfferShow()};""'); await W(400);
  const po = await J('(function(){var o=ph.querySelector(".pk-offer"),m=o&&(o.matches(".ts-message")?o:o.querySelector(".ts-message"));var a={may:window.t15qPack,on:!!o,sys:!!(m&&m.classList.contains("ts-message--system")),btns:o?o.querySelectorAll(".ts-btn").length:0};goScreen("explore",{stop:"closed",reset:true});renderPhone(false);a.onExplore=!!ph.querySelector(".pk-offer");goScreen("main",{stop:"closed",reset:true});renderPhone(false);a.back=!!ph.querySelector(".pk-offer");ui.packOffer=false;packOfferPaint();return a})()');
  ok('[path] the pack offer is on the app\'s panel surface (never the system notices\' plate), with its two answers; it steps away over Explore and comes back with the wall', po.on && !po.sys && po.btns === 2 && !po.onExplore && po.back, po);
  // round L3e: the offer steps aside while On tap is open (the visitor's own tap is the one focal point) and while the phone is offline
  const pa = await J('(function(){ui.packOffer=true;packOfferPaint();var a={on:!!ph.querySelector(".pk-offer")};appTapDemo(0);a.tap=!!ph.querySelector(".pk-offer");tapClose(true);a.closed=!!ph.querySelector(".pk-offer");LAB.phone.net="offline";emit("net.changed","offline","wifi");a.off=!!ph.querySelector(".pk-offer");LAB.phone.net=null;emit("net.changed","wifi","offline");a.back=!!ph.querySelector(".pk-offer");ui.packOffer=false;packOfferPaint();return a})()');
  ok('[path] the pack offer steps aside while On tap is open and while offline, and comes back after each', pa.on && !pa.tap && pa.closed && !pa.off && pa.back, pa);
  await R(BASEP + 'ui.device="phone_l";ui.camX=.82;ui.camY=.5;ui.camZoom=1.1;renderPhone(false);""'); await W(500);
  const pt = await J('(function(){var B=' + boxOf + ',bar=ph.querySelector(".mn-bar"),bb=bar?B(bar):null,sl=parseFloat(themeVar("--ts-safe-left"))||0;return{bar:!!bb,n:ph.querySelectorAll(".mn-ptr").length,bad:[].filter.call(ph.querySelectorAll(".mn-ptr"),function(e){if(getComputedStyle(e).display==="none")return false;var r=B(e);return!e.classList.contains("placed")||r.l<sl||(bb&&r.r>bb.l)}).length}})()');
  ok('[path] a landscape phone: every pointer shown stands between the cut-out side and the rail (none under it, none unplaced)', pt.bar && pt.n > 0 && pt.bad === 0, pt);
  await R(BASEP + '""');
  tsec('path');

  // ---------- [fixes] round L3h, the kit worker's F18-F21: the camera's panel run again, by real taps ----------
  const fxTap = async sel => { const r = await p.click('#ph .gdpages:not(.gd-out) ' + sel, { timeout: 2500 }).then(() => true, () => false); await W(250); return r; };
  const fxAgain = (x) => R(light + 'D.app.start.on=false;D.app.main.noCam="flat";G.gd.camLater=false;LAB.ar.dev="tracking";' + (x || '') + 'G.gd.camPerm="ask";gdCamAgain("t15q");renderPhone(false);""');
  await fxAgain(); await fxTap('[data-gdpg="camera"]'); await fxTap('[data-gdpg="sys:deny"]'); await fxTap('[data-gdpg="settings"]'); await fxTap('[data-gdpg="switch"]'); const f18t = await fxTap('[data-gdpg="back"]');
  const f18 = await J('[!G.gd.pages,G.gd.camPerm,LAB.ar.dev]');
  ok('[fixes] F18: the camera allowed later in the phone\'s Settings (refused, Open Settings, the switch, Back): the AR session starts (finding the wall)', f18t && f18[0] && f18[1] === 'allowed' && f18[2] === 'finding', [f18t, f18]);
  await fxAgain('D.app.main.noCam="explore";'); const f19t = await fxTap('[data-gdpg="later"]'); await W(200);
  const f19 = await J('[!G.gd.pages,ui.view,G.gd.camLater]');
  ok('[fixes] F19: Continue without camera with App › 1.3.4 › Without the camera = Explore ends on Explore (as Continue with the photo)', f19t && f19[0] && f19[1] === 'explore' && f19[2] === true, [f19t, f19]);
  await fxAgain('P.gdVisitor.pages={at:gdNow(),visit:P.gdVisitor.visits,how:false,skipped:true,entry:"guided"};'); const f20t = await fxTap('[data-gdpg="later"]');
  const f20 = await J('[!G.gd.pages,(P.gdVisitor.pages||{}).entry,(P.gdVisitor.pages||{}).skipped,(P.gdVisitor.pages||{}).camLater]');
  ok('[fixes] F20: the camera\'s panel run again keeps the earlier answers (Azu\'s welcome\'s Guide me, Skip)', f20t && f20[0] && f20[1] === 'guided' && f20[2] === true, [f20t, f20]);
  await R('G.gd.camLater=false;gdLaunch("later");""'); await W(400);
  const f21 = await J('[G.gd.camLater,!G.gd.pages,G.gd.camPerm,arNow(),!!ph.querySelector(\'.ar-hint--nocam [data-ar="cam"]\')]');
  ok('[fixes] F21: Continue without camera is remembered with the visitor\'s pages: a later launch keeps the wall\'s photo and its Turn on the camera mark, no panel (a first run asks again)', f20[3] === true && f21[0] === true && f21[1] && f21[3] === 'nocam' && f21[4], [f20, f21]);
  await R(light + 'G.gd.camLater=false;if(P.gdVisitor.pages)P.gdVisitor.pages.camLater=false;LAB.ar.dev="tracking";renderPhone(false);""');
  ok('no page error', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the run finished: ' + e.message) }
  await b.close();
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
