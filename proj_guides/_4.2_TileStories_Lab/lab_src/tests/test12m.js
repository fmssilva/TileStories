// test12m (Playwright + the installed Edge): node tests/test12m.js -> PASS/FAIL per check. Azu's expression (P8.2, _3.9_Azu_Alive_Study.md
// §5 1, 2 and 4; mascot/expression.js, mascot/director.js, mascot/gestures.js' celebrate / shrug / whisper, mascot/azu3d.js, the sit fixed
// in mascot/peek.js and mascot/placement.js), measured by this file's own arithmetic.
// [row]    a step's Gesture row: at its start, at its end (after its line is heard) and at a word (the read-along at that word or past it)
//          the director decides at that moment (one gesture.decided, the author's); muted, the word's gesture is skipped because the
//          visitor reads, as the row's mark says; under Reduce Motion it plays its still form and the figure holds still (two frames
//          the same), as the row's mark says.
// [tip]    a tip's gesture plays as the tip lands (its decision after gdTip.placed, naming the tip).
// [clips]  celebrate, shrug, whisper and sit in every model's GLB; celebrate only after the visitor's own action: none through a
//          whole quiz until a real tap on the right answer, then one; a wrong answer none; the page calls it at the four hooks only.
// [secret] a Secret line: the psst bubble (the bubble component's secret kind) beside the head and the whisper in play; a second
//          Secret line at the same place plays as a normal line (no bubble, no whisper) and its row's mark says so.
// [sit]    on the told block's visible surface (the first box that paints, this file's own walk): the sit box's bottom within 1 px; the
//          front arm drawn in front (its own canvas over the card, opaque pixels below the edge); no word or picture covered.
// [avatar] (call 102 a) with the guide's panel at Full: Ask's shrug (a real question the card cannot answer, submitted) and celebrate play
//          on the panel's avatar (the live canvas in its head, its still hidden; back on the tour's figure after it); the tour's change
//          of place there is a fade (an opacity animation, no glide), at Peek the glide as before.
// MUTATE=1 (or a list): the avatar left out of the hosts and the panel never counted as covering, the word ignored, the tip's gesture dropped, celebrate never asked, every Secret line played, the edge on the
// element's box and no front arm.
const { chromium, labUrl, tipPlaced, tourLanded } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['row', 'tip', 'clips', 'secret', 'sit', 'avatar'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const until = async (cond, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await R(cond)) return true; await W(100) } return false };
  const tap = async sel => { const r = await p.locator('#ph ' + sel).first().boundingBox(); if (!r) return false; await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); return true };
  // the steps as shipped (each section sets its own fields on them), the decisions this file hears
  await R('window.__S0=JSON.stringify(D.tour.guideSteps);window.__dec=[];on("gesture.decided",function(e){window.__dec.push({id:e.id,act:e.act,why:e.why,form:e.form,author:!!e.author,k:G.hl?G.hl.k:-1,ended:!!(G.hl&&G.hl.ended),placed:!!window.__placed})});on("tourStep.ended",function(){window.__ended=true});on("gdTip.placed",function(){window.__placed=true});""');
  const base = (o) => `ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();gdStop("test");azSitEnd(false);D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=${o && o.mute ? 'true' : 'false'};P.introSeen=true;P.profile.motion="${o && o.reduce ? 'reduced' : 'phone'}";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;D.app.theme.motion=scopeFull("D.app.theme.motion","follow");P.profile.audience="expert";D.guide.life="lively";D.guide.mascot=true;D.guide.gbtn="both";D.guide.panel="dock";D.guide.voice.set="device";D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");D.tour.guideSteps.forEach(function(s){delete s.gesture;delete s.gestureAt;delete s.line});emit("profileChanged","motion");gestureReset();window.__dec=[];window.__ended=false;window.__placed=false;`;
  await R(base() + 'goScreen("main");sheetTo("half");renderPhone(false);startTour();pauseTour();""');
  ok('[setup] the explorer drawn live', await until('Azu3D.state().ready&&!!Azu3D.canvas()', 60000));
  await R('stopTour();""');

  // ---------- [row] ----------
  if (MUT.includes('row')) await R('expAt=function(){return{at:"start",word:-1}};""');
  const step = async (at, o) => {
    await R('if(G.on)stopTour();""');
    await R(base(o) + `(function(){var a="${at}",m=/^word:(\\d+)$/.exec(a),st=D.tour.guideSteps[1];st.gesture="shrug";if(m){st.gestureAt="word";st.gestureWord={};st.gestureWord[stepVersion()]=+m[1]}else st.gestureAt=a})();setWall("ribeira");goScreen("main");sheetTo("full");renderPhone(false);window.__dec=[];window.__ended=false;startTour({id:"g1"});""`);
    await until('window.__dec.some(function(e){return e.id==="shrug"})||window.__ended&&G.i>1', 25000); await W(300);
    return J('{dec:window.__dec.filter(function(e){return e.id==="shrug"}),i:G.i}');
  };
  const rs = await step('start');
  ok('[row] at the start: the step\'s gesture decided as the step starts (played, the author\'s, before its line is heard)',
    rs.dec.length >= 1 && rs.dec[0].act === 'play' && rs.dec[0].author && rs.dec[0].k <= 0 && /at its start/.test(rs.dec[0].why), rs);
  // a word is kept per version of the line (call 113 b): "word:4" here is the word of the version heard (Expert · EN)
  const rw = await step('word:4');
  ok('[row] at a word (the 5th, “home”): decided when the read-along reaches it (its word index at or past 4), not before; played',
    rw.dec.length >= 1 && rw.dec[0].act === 'play' && rw.dec[0].k >= 4 && !rw.dec[0].ended && /“home”/.test(rw.dec[0].why), rw);
  const re = await step('end');
  ok('[row] at the end: decided once its line is heard (after tourStep.ended), played',
    re.dec.length >= 1 && re.dec[0].act === 'play' && re.dec[0].ended && /at its end/.test(re.dec[0].why), re);
  // muted: the visitor reads; the mark predicts the skip
  const rm = await step('word:4', { mute: true });
  const markMute = await R('pipe("gstep.first","",D.tour.guideSteps[1],1)');
  ok('[row] muted, at a word: skipped because the visitor reads, and the row\'s mark says it (with no click)',
    rm.dec.length >= 1 && rm.dec[0].act === 'skip' && /reads/.test(rm.dec[0].why) && /not while read/.test(markMute) && /not played at its word/.test(markMute), { dec: rm.dec, log: await J('G.gs.log.slice(-6).map(function(e){return e.id+":"+e.act+":"+e.why})'), st: await J('{ask:G.askOpen,stg:G.stg,i:G.i,k:G.hl&&G.hl.k,n:G.words.length,mute:P.guide.mute,on:G.on,paused:G.paused}') });
  // Reduce Motion: the still form, the figure held (two frames the same), the mark
  /* the two frames inside the shrug's own 1.25 s (since P8.5 the tour's wave is decided before the step: the shrug starts a little
     earlier, and a sample 1.05 s after it once fell on the point that follows it) */
  const rr = await step('start', { reduce: true });
  const still = await R('(function(){var c=Azu3D.canvas(),a=c.toDataURL();return new Promise(function(res){setTimeout(function(){res([a===c.toDataURL(),Azu3D.state().clip])},350)})})()');
  const markRed = await R('pipe("gstep.first","",D.tour.guideSteps[1],1)');
  ok('[row] under Reduce Motion: decided in its still form, the shrug\'s held pose (two frames 350 ms apart the same), and the row\'s mark says "a still pose"',
    rr.dec.length >= 1 && rr.dec[0].act === 'play' && rr.dec[0].form === 'still' && still[0] && still[1] === 'shrug' && /Under Reduce Motion: a still pose/.test(markRed), { dec: rr.dec, still });
  await R('stopTour();""');
  tsec('row');

  // ---------- [tip] ----------
  if (MUT.includes('tip')) await R('expTipGesture=function(){return""};""');
  await R(base() + 'D.guidance.items.tapmarker.azGesture="shrug";D.guidance.on=true;D.guidance.items.gbhint.on=false;gdGroupById("inview").on=false;D.guidance.pace=scopeFull("D.guidance.pace",5);G.gd.demo=false;gdChip(null);setOverlay("ask",false);setOverlay("menu",false);setWall("ribeira");ui.view="main";ui.stop="closed";renderPhone(false);G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.movedAt=null;G.gd.onWall=false;window.__dec=[];window.__placed=false;gdAdvance(250);var t0=gdNow();while(gdNow()-t0<40000){gdAdvance(250);if(G.gd.cur&&G.gd.cur.item.id==="tapmarker")break}""');
  await tipPlaced(p, 8000, 'tapmarker'); await W(300);
  const tp = await J('{dec:window.__dec.filter(function(e){return e.id==="shrug"}),cur:G.gd.cur&&G.gd.cur.item.id}');
  ok('[tip] the tip\'s gesture plays as the tip lands: its decision after gdTip.placed, the author\'s, naming the tip',
    tp.cur === 'tapmarker' && tp.dec.length >= 1 && tp.dec[0].act === 'play' && tp.dec[0].placed && tp.dec[0].author && /the tip/.test(tp.dec[0].why), tp);
  await R('gdStop("test");D.guidance.on=false;D.guidance.items.tapmarker.azGesture="";""');
  tsec('tip');

  // ---------- [clips] ----------
  if (MUT.includes('clips')) await R('azCelebrate=function(){};""');
  const models = await J('AZ3D_MODELS.map(function(m){return m.id})'), have = {};
  for (const m of models) {
    await R(`D.guide.azuModel=scopeFull("D.guide.azuModel","${m}");Azu3D.sync();""`);
    await until(`Azu3D.state().model==="${m}"&&!Azu3D.state().swapping`, 60000);
    have[m] = await J('Azu3D.state().info.clips');
  }
  await R('D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");Azu3D.sync();""'); await until('Azu3D.state().model==="explorer"&&!Azu3D.state().swapping', 60000);
  ok('[clips] celebrate, shrug, whisper and sit in every model\'s GLB (the seven clips kept)', models.length === 5 && models.every(m => ['celebrate', 'shrug', 'whisper', 'sit', 'idle', 'talk', 'listen', 'think', 'point', 'walk', 'wave'].every(c => have[m].includes(c))), have);
  // the quiz: none through the tour to the quiz, a wrong answer none, the right answer (a real tap) one
  const qbase = 'D.guidance.items.quizpromise.expert="same";D.guidance.on=true;gdKindById("app").on=false;gdKindById("content").on=false;gdGroupById("play").on=false;D.guidance.items.guessyear.on=false;if(G.on)stopTour();gdBeatClose();G.gd.owed=null;G.gd.plan=null;G.gd.askFirst=null;gdResetVisitor();ui.view="main";ui.stop="full";renderAll(false);';
  await R(base({ mute: true }) + qbase + 'startTour();G.gd.plan.quiz="on";gdPlanBeat("quizpromise").state="played";G.gd.heard={};""');
  await R('gd12Seam("g8")');
  const fin = await until('gd12Kind("finale")&&!!ph.querySelector(".gdbeat .bt-choice")', 20000);
  const q1 = await J('{ok:+gdQuizQ(G.gd.bt,G.gd.bt.k).ok,n:G.gd.bt.qs.length,cel:window.__dec.filter(function(e){return e.id==="celebrate"}).length}');
  await tap(`.gdbeat .bt-choice[data-i="${q1.ok}"]`); await until('!!ph.querySelector(".gdbeat .bt-verdict")', 4000); await W(200);
  const c1 = await J('window.__dec.filter(function(e){return e.id==="celebrate"})');
  await R('gdQuizNext();""'); await until('!!ph.querySelector(".gdbeat .bt-choice:not([disabled])")', 6000);
  const q2 = await J('{ok:+gdQuizQ(G.gd.bt,G.gd.bt.k).ok,n:G.gd.bt.qs.length}'); await R('window.__dec=[];""');
  const wrong = q2.ok === 0 ? 1 : 0;
  await tap(`.gdbeat .bt-choice[data-i="${wrong}"]`); await until('!!ph.querySelector(".gdbeat .bt-verdict")', 4000); await W(200);
  const c2 = await J('window.__dec.filter(function(e){return e.id==="celebrate"&&e.act==="play"})');
  ok('[clips] celebrate only after the visitor\'s own action: none through the tour to the quiz, one decision on a real tap on the right answer ("the quiz: a right answer"), none on a wrong one',
    fin && q1.cel === 0 && c1.length === 1 && c1[0].act === 'play' && /right answer/.test(c1[0].why) && c2.length === 0, { fin, q1, c1, c2 });
  const hooks = await R('(function(){var h=document.documentElement.outerHTML,re=/azCelebrate\\(/g,n=0;while(re.exec(h))n++;var s=0,re2=/azShrug\\(/g;while(re2.exec(h))s++;return[n,s]})()');
  ok('[clips] the page asks celebrate at its six hooks (the games\' quiz, Guess the year, Find it, the treasure, a Request done by the visitor, the tour\'s Quiz answered right) and shrug at its two (not found, nothing in view): no other caller (+1 each: its definition)', hooks[0] === 7 && hooks[1] === 3, hooks);
  await R('gdBeatClose();stopTour();D.guidance.on=false;""');
  tsec('clips');

  // ---------- [secret] ----------
  if (MUT.includes('secret')) await R('expSecretOn=function(st){return!!st&&st.line==="secret"};""');
  await R(base() + 'D.tour.guideSteps[1].line="secret";D.tour.guideSteps[3].line="secret";setWall("ribeira");goScreen("main");sheetTo("full");renderPhone(false);startTour();G.i=1;runStep();""');
  await until('!!ph.querySelector(".azpsst")', 5000); await W(700);
  const s1 = await J('(function(){var a=ph.querySelector(".azpsst"),b=a&&a.querySelector(".ts-bubble"),h=az3dHost(),F=gdFigure(h),B=b&&b.getBoundingClientRect(),P=ph.getBoundingClientRect(),q=P.height/ph.offsetHeight,head={t:F.t,b:F.t+(F.b-F.t)*.5,l:F.l};' +
    'return{kind:!!b&&b.classList.contains("ts-bubble--secret"),sign:b&&b.querySelector(".ts-bubble__sign").textContent,whisper:gestureIn("whisper"),clip:Azu3D.state().clip,gap:B?Math.round(Math.abs((head.l*q+P.left)-B.right)):999,level:B?(B.top+B.bottom)/2>=P.top+head.t*q-2&&(B.top+B.bottom)/2<=P.top+head.b*q+2:false}})()');
  ok('[secret] its Secret line: the psst bubble (the bubble component\'s secret kind, signed "Psst…") beside the head (its right edge within 12 px of the figure, level with the head), the whisper in play',
    s1.kind && /Psst/.test(s1.sign) && s1.whisper && s1.gap <= 12 && s1.level, s1);
  await R('window.__dec=[];G.i=3;runStep();""'); await W(1200);
  const s2 = await J('{psst:!!ph.querySelector(".azpsst"),wh:window.__dec.filter(function(e){return e.id==="whisper"&&e.act==="play"}).length}');
  const mark2 = await R('pipe("gstep.words","",D.tour.guideSteps[3],3)'), mark1 = await R('pipe("gstep.words","",D.tour.guideSteps[1],1)');
  ok('[secret] one a place: the second Secret line (step 4) plays as a normal line (no bubble, no whisper) and its row\'s mark says so; the first\'s row has no such mark',
    !s2.psst && s2.wh === 0 && /second Secret/.test(mark2) && !/second Secret/.test(mark1), { s2, m2: /second Secret/.test(mark2) });
  await R('stopTour();""');
  tsec('secret');

  // ---------- [sit] ----------
  if (MUT.includes('sit')) await R('azSurface=function(el){var r=gdPR(el);return{l:r.l,t:r.t,r:r.r,b:r.b}};azPeek=eval("("+azPeek.toString().replace("if(o.hold){front=","if(false){front=")+")");""');
  await R(base() + 'setWall("ribeira");goScreen("main");sheetTo("full");renderPhone(false);startTour();G.i=2;runStep();""'); await tourLanded(p, 8000).catch(() => {}); await R('pauseTour();""'); await W(600);
  await R('if(!G.azSit)azPeek(stepEl(D.tour.guideSteps[G.i]),{hold:true,key:"t"});""'); await W(1500);
  const st = await J('(function(){var el=stepEl(D.tour.guideSteps[G.i]),P=ph.getBoundingClientRect(),q=P.height/ph.offsetHeight,y=function(v){return(v-P.top)/q},top=null,' +
    // this file's own walk: the topmost box inside the block that paints (a background colour, rgba() or color() with its alpha, or a
    // border); the flip card's front paints with a color() tint (its step is a Request since call 100 d: the in-use hand no longer turns
    // it to its back, an rgba() colour, before the measure)
    'al=function(c){var k=/^color\\([^)]*\\/\\s*([\\d.]+)\\)/.exec(c);if(k)return+k[1]>0;if(/^color\\(/.test(c))return true;var m=/rgba?\\(([^)]+)\\)/.exec(c);if(!m)return false;var p=m[1].split(",");return p.length<4||+p[3]>0};' +
    '[el].concat([].slice.call(el.querySelectorAll("*"))).forEach(function(x){var cs=getComputedStyle(x);if(cs.display==="none"||cs.visibility==="hidden")return;var r=x.getBoundingClientRect();if(!r.width||!r.height)return;if(al(cs.backgroundColor)||parseFloat(cs.borderTopWidth)>0)top=top==null?y(r.top):Math.min(top,y(r.top))});' +
    'var box=ph.querySelector(".azpeek.azsit"),fr=ph.querySelector(".azsit-front canvas"),inn=ph.querySelector(".azsit .azpeek-in canvas");if(!box)return{box:false};var B=box.getBoundingClientRect(),edge=y(B.bottom),out={box:true,edge:edge,surface:top,elTop:y(el.getBoundingClientRect().top)};' +
    'if(fr){var R2=fr.getBoundingClientRect(),I=inn.getBoundingClientRect(),k=document.createElement("canvas");k.width=fr.width;k.height=fr.height;var x=k.getContext("2d");x.drawImage(fr,0,0);var d=x.getImageData(0,0,k.width,k.height).data,below=0,sy=R2.height/k.height;for(var j=0;j<k.height;j++)for(var i=0;i<k.width;i++)if(d[(j*k.width+i)*4+3]>40&&R2.top+j*sy>B.bottom)below++;out.front={below:below,at:Math.abs(R2.left-I.left)<1&&Math.abs(R2.top-I.top)<1}}' +
    // no word or picture under the figure's part above the edge (its opaque pixels in the box) nor the arm below it
    'var F=gdFigure(box.querySelector(".azpeek-in")),V={l:Math.max(F.l,B.left/q-P.left/q),r:F.r,t:F.t,b:Math.min(F.b,edge)},a=0,w=document.createTreeWalker(scr,NodeFilter.SHOW_TEXT),n,rg=document.createRange(),ov=function(A,C){var X=Math.min(A.r,C.r)-Math.max(A.l,C.l),Y=Math.min(A.b,C.b)-Math.max(A.t,C.t);return X>0&&Y>0?X*Y:0};' +
    'while((n=w.nextNode())){if(!/\\S/.test(n.nodeValue)||!n.parentElement||getComputedStyle(n.parentElement).visibility==="hidden")continue;rg.selectNodeContents(n);[].forEach.call(rg.getClientRects(),function(r){a+=ov(V,gdPR({getBoundingClientRect:function(){return r}}))})}' +
    'out.cover=Math.round(a);return out})()');
  ok('[sit] the clip line on the block\'s visible surface (the first box that paints, this file\'s own walk): the sit box\'s bottom within 1 px of it, below the element\'s own top',
    st.box && st.surface != null && Math.abs(st.edge - st.surface) <= 1 && st.surface > st.elTop + 4, st);
  ok('[sit] the front arm drawn in front of the block: its own canvas at the figure\'s place (1 px), opaque pixels below the edge; no word under the figure (0 px²)',
    st.box && !!st.front && st.front.at && st.front.below > 20 && st.cover === 0, st);
  await R('azSitEnd(false);stopTour();""');
  tsec('sit');

  // ---------- [avatar] (call 102 a) ----------
  if (MUT.includes('avatar')) await R('expAvatarActs=function(){return false};azuUnderPanel=function(){return false};""');
  const host = 'JSON.stringify((function(){var c=Azu3D.canvas(),p=c&&c.parentNode,av=ph.querySelector(".gdock.h-full .gd-av"),s=av&&av.querySelector(".azstill");return{inAv:!!p&&p.classList.contains("gd-av"),avStill:s?getComputedStyle(s).display:"none",dock:ui.dockH,cur:(gestureNow()||{}).id||"",w:p?Math.round(p.getBoundingClientRect().width):0}})())';
  await R(base() + 'D.guide.ask="search";gsTour("g1","full");""'); await until('!!ph.querySelector(".gd-form #gq")&&ui.dockH==="full"', 6000); await W(500);
  await R('var f=ph.querySelector(".gd-form");f.querySelector("#gq").value="Is there a zebra on the roof?";f.requestSubmit();""');
  await until('gestureIn("shrug")', 5000); await W(250);
  const av1 = await R(host).then(JSON.parse);
  await until('!gestureIn("shrug")', 4000); await W(400);
  const av2 = await R(host).then(JSON.parse), back = await R('!!Azu3D.canvas()&&Azu3D.canvas().parentNode.classList.contains("mascot")');
  await R('G.askOpen=false;G.answer="";gesturePlay("celebrate",{arrive:true,why:"the test"});""'); await W(300);
  const av3 = await R(host).then(JSON.parse);
  ok('[avatar] the panel at Full: Ask\'s shrug (a real question it cannot answer, submitted) plays on the panel\'s avatar (the live canvas in its head, its still hidden), and celebrate too; after the shrug the canvas is back on the tour\'s figure and the avatar shows its still',
    av1.cur === 'shrug' && av1.inAv && av1.avStill === 'none' && av1.w >= 32 && !av2.inAv && av2.avStill !== 'none' && back && av3.cur === 'celebrate' && av3.inAv, { av1, av2, back, av3 });
  await R('stopTour();D.guide.ask="search";""');
  /* the change of place at Full: the tour opened at g1 with the panel at Full, the figure's first move (from its resting height to its
     place) faded; at Peek the same move glides (its top's transition) */
  const moves = async h => { await R(base() + 'G.azFade=null;window.__mv=[];window.__mvT=setInterval(function(){var m=ph.querySelector(".mascot");if(!m)return;var a=m.getAnimations().filter(function(x){return x.effect&&x.effect.getKeyframes().some(function(f){return f.opacity!=null})}).length;window.__mv.push(a+"|"+m.style.top+"|"+m.offsetTop)},40);' + `gsTour("g1","${h}");""`); await W(3500);
    return J('(function(){clearInterval(window.__mvT);var tops={},offs={};window.__mv.forEach(function(x){var q=x.split("|");tops[q[1]]=1;offs[q[2]]=1});return{fade:!!G.azFade,anims:window.__mv.filter(function(x){return+x.split("|")[0]>0}).length,tops:Object.keys(tops),offs:Object.keys(offs).length,hop:(G.gs.log.filter(function(e){return e.id==="hop"&&e.act==="play"}).pop()||{}).why||""}})()') };
  const mf = await moves('full'), mp = await moves('peek');
  ok('[avatar] at Full the tour\'s change of place is a fade (an opacity animation on the figure; a change of side faded, no hop behind the panel); at Peek it glides as before (no fade)',
    mf.fade && mf.anims > 0 && (!mf.hop || /faded/.test(mf.hop)) && !mp.fade && mp.anims === 0, { mf, mp });
  await R('stopTour();""');
  tsec('avatar');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1) });
