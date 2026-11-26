/* Azu's expression, placed by the author or asked by the visitor's own action (P8.2, _3.9_Azu_Alive_Study.md §5 1, 2 and 4; call 89 a):
   the one home of where an Expression gesture of the library (mascot/gestures.js) is used, each played through the director
   (mascot/director.js), which may skip it (Mascot Off, one moving thing at a time, the reading rule, the budget; Calm and Reduce
   Motion give its form). The Editor's rows carry a passive mark, the same sentence the director would give (expMarks), with no click.
   - A tour step's Gesture row (Places › the POI › Guide script, a step, beside its mood): the step's own fields `gesture` (a gesture's
     id, "" none) and `gestureAt` ("start" | "end" | "word:N", N the line's word as the voice splits it: /\S+/), at the step's start, at
     its end (its line heard: tourStep.ended) or at the word N (the read-along's markWord); the word is picked by tapping it in the line,
     in place. Nothing else is set there: the rest is the library record's.
   - A tip's gesture (Guide › The mascot speaks up, an item's Show group): the item's own field `azGesture`, played as the tip lands
     (gdTip.placed); the tips keep their own triggers.
   - The visitor's own action: celebrate after a right answer or a find (azCelebrate: the quiz, Guess the year's close guess, Find it,
     the treasure), shrug for an answer Azu has not got or nothing in view (azShrug: Ask's "not found", Ask about the view's "none").
   - The Secret line (a step's field `line`: "" a normal line, "secret"): at most one a place (the first Secret step of the place's
     script; another plays as a normal line, and its row says so); Azu whispers (the whisper clip, held while the line is said) with a
     small "psst" bubble beside its head, "Psst… Just between us…" (the bubble component's declared property `secret`,
     components/talk.js), while the line's own words stay where the visitor reads every line, the guide's panel and its read-along
     (one place for the words, nothing covered but a corner by the head). Its voice is the line's
     own (its recording, else the phone's voice): no whisper is recorded until the developer approves a render.
   An author's gesture comes before the tour's own point (the director's ctx.author); one that arrives with its words (a step's start,
   a tip, an answer, the visitor's action's result) plays before they are read (ctx.arrive).
   Unity: GuideTour's GuideStep.gesture / gestureAt (StepGesture {gestureId, at: Start | End | Word, wordIndex}) and lineKind (Normal |
   Secret), GuidanceItem.azuGesture, played by MascotService through AzuDirector; the psst bubble a BubbleView with its secret USS class. */

/* the gestures an author may place: the Expression family but whisper, the Secret line's own */
function expPickable(){return D.guide.gestures.filter(function(g){return g.family==="expression"&&g.id!=="whisper"})}
/* a step's moment from its field: {at: "start" | "end" | "word", word: N (-1 but at a word)} */
/* the step's gesture moment for the line's version heard now (world/wall-moments.js stepMomentOf: the word per version, call 113 b) */
function expAt(st){return stepMomentOf(st&&st.gestureAt,st&&st.gestureWord,stepVersion())}
/* the line's words as the voice splits them (services/voice.js: /\S+/), in the phone's language */
function expWords(st){return String(stepText(st)||"").match(/\S+/g)||[]}
/* a placed gesture played through the director (the author's: before the tour's own point) */
function expPlay(id,why,arrive){if(!id||!gestureOf(id))return null;return gesturePlay(id,{author:true,arrive:!!arrive,why:why})}

/* ----- the passive mark: what the director would do with a placed gesture, in the scope bar's options, with no click ----- */
/* at: "start" | "end" | "word" | "tip" | "secret"; [{k: its mark, t: its sentence}], [] when it plays as it is */
function expMarks(id,at,o){o=o||{};var g=gestureOf(id),out=[];if(!g)return out;var m=motionNow(),life=guideLife(),gain=gestureGainFor(life),b=gestureBudgetFor(g,gain),
    who=AUDN[P.profile.audience]||P.profile.audience,
    r=gestureRule(g,{cur:null,count:0,lastAt:-1e9,now:0,reading:{on:false,why:""},mascotOn:guideSetting("mascot")!==false,demo:false,author:true,gain:gain});
  if(!r.ok)out.push({k:"not played",t:"For "+who+": not played ("+r.why+")."});
  if(m.reduce)out.push({k:"Reduce Motion: still",t:"Under Reduce Motion: a still pose ("+g.still+")."});
  else if(m.calm&&g.calm!=="same")out.push({k:"Motion level Calm",t:"At the motion level Calm: smaller ("+looksForm(g.calm)+")."});
  if(life!=="lively")out.push({k:who+" (Calm)",t:"For "+who+" (Calm): smaller (× "+gain.size+")"+(b.cooldown_s?", at most every "+Math.round(b.cooldown_s)+" s":"")+(b.place?", "+b.place+" a place":"")+"."});
  if((at==="end"||at==="word")&&!b.reading)out.push({k:"not while read",t:"With the voice off the visitor reads the words: not played "+(at==="end"?"at the end":"at its word")+" (nothing moves while the visitor reads)."});
  if(at==="word"&&o.word!=null&&o.words!=null&&o.word>=o.words)out.push({k:"no such word",t:"Its word is not in this line (in this language): not played."});
  if(at==="tip"&&o.noAzu)out.push({k:"no mascot",t:"This audience's tips show no mascot (The mascot speaks up › Azu the mascot): not played."});
  return out}
/* the marks drawn under a row: each sentence, the mark's word as its badge */
function expMarksHtml(ms){return ms.map(function(s){return'<div class="uses expmark" data-expmark="'+esc(s.k)+'">'+badge("warn",esc(s.k))+" "+esc(s.t)+'</div>'}).join("")}

/* ----- the tour: a step's gesture and its Secret line ----- */
G.stg=null;
/* the place's one Secret line: the first step of its script whose line is Secret (another one plays as a normal line) */
function expSecretFirst(){var all=ui.fullSteps||D.tour.guideSteps;for(var i=0;i<all.length;i++)if(all[i].line==="secret")return all[i];return null}
function expSecretOn(st){return!!st&&st.line==="secret"&&expSecretFirst()===st}
/* its voice recipe (services/voice.js VOICE_RECIPES.secret: EN whispering, PT soft and slower): the line said with it, the registry lists
   it so (a step of another point's tour: its own first Secret) */
on("stepLine.recipe",function(st){if(st&&st.line==="secret"&&(G.on&&D.tour.guideSteps[G.i]===st?expSecretOn(st):true))return"secret"});
/* the step's run begins before its line is said (a line with no voice may run its words, even its end, before runStep returns) */
on("runStep.before",function(){var st=G.on&&D.tour.guideSteps[G.i];expSecretEnd();G.stg=st?{id:st.id,fired:false}:null;if(!st)return;
  if(expSecretOn(st))expSecretStart(st);
  if(st.gesture&&expAt(st).at==="start"){G.stg.fired=true;expPlay(st.gesture,"step "+(G.i+1)+": at its start",true)}});
on("markWord.after",function(k){var st=G.on&&D.tour.guideSteps[G.i],s=G.stg;if(!st||!s||s.id!==st.id||s.fired||!st.gesture||G.askOpen)return;var a=expAt(st);
  if(a.at==="word"&&k>=a.word){s.fired=true;expPlay(st.gesture,"step "+(G.i+1)+": at the word “"+((G.words[a.word]||{}).w||"")+"”",false)}});
on("tourStep.ended",function(st){var s=G.stg;if(!st||!s||s.id!==st.id)return;expSecretEnd();if(st.gesture&&!s.fired&&expAt(st).at==="end"){s.fired=true;expPlay(st.gesture,"step "+(G.i+1)+": at its end",false)}});
on("stopTour.before",function(){expSecretEnd();G.stg=null});
/* the Secret line starts: the whisper (held while it is said) and the psst bubble beside Azu's head, which follows the figure */
function expSecretStart(st){var d=gesturePlay("whisper",{author:true,arrive:true,why:"step "+(G.i+1)+": its Secret line"}),b=document.createElement("div");
  b.className="azpsst";b.setAttribute("aria-hidden","true");b.innerHTML=compHtml("bubble",{text:TXT("guide_psst_line"),tail:"right",secret:true,who:TXT("guide_psst")});ph.appendChild(b);
  G.psst={el:b,step:st.id,whisper:!!(d&&d.ok)};expPsstPlace();G.psst.t=setInterval(expPsstPlace,150)}
function expSecretEnd(){var p=G.psst;if(!p)return;G.psst=null;clearInterval(p.t);p.el.remove();gestureEnd("whisper","its Secret line was said")}
/* the psst bubble beside the head: left of the figure, its tail on the head; where the left has no room, above the figure */
function expPsstPlace(){var p=G.psst;if(!p||!p.el.isConnected)return;var h=az3dHost()||ph.querySelector(".mascot");if(!h||!h.getClientRects().length){p.el.style.visibility="hidden";return}
  var F=gdFigure(h)||gdPR(h),b=p.el.firstChild,bw=b.offsetWidth,bh=b.offsetHeight,W=ph.offsetWidth,gut=GD_GUT,head=F.t+(F.b-F.t)*.3,l=F.l-bw-2,t=head-bh*.35;
  if(l<gut){l=Math.max(gut,Math.min(W-gut-bw,(F.l+F.r)/2-bw/2));t=F.t-bh-4;b.classList.remove("ts-bubble--tail-right");b.classList.add("ts-bubble--tail-down")}
  else{b.classList.remove("ts-bubble--tail-down");b.classList.add("ts-bubble--tail-right")}
  p.el.style.visibility="";p.el.style.left=Math.round(l)+"px";p.el.style.top=Math.round(Math.max(44,t))+"px"}

/* ----- a tip's gesture: played as the tip lands ----- */
function expTipGesture(it){var d=it&&(D.guidance.items[it.base||it.id]||it);return d&&d.azGesture||""}
on("gdTip.placed",function(c){var id=expTipGesture(c&&c.item);if(id&&gdMascot())expPlay(id,"the tip “"+c.item.label+"”",true)});

/* ----- call 102: where an Expression gesture is seen, and its size ----- */
/* (a) with the guide's panel at Full (guide/dock.js's azuUnderPanel) the panel covers the tour's figure: an Expression gesture plays on
   the panel's avatar (its small Azu in the panel's head), the one live canvas moved there while it plays (mascot/azu3d.js's az3dHost),
   its still back after it. The tour's point is left out: it points at the part told, which the panel covers, and lasts the whole step.
   At the avatar's size (about 40-44 px) the live canvas reads (the shrug's arm and head, celebrate's hop and arm) where a still pose
   swap would show one frozen frame: motion is what tells a gesture from the avatar at rest. Unity: the same RenderTexture in the
   avatar's element while it plays */
function expAvatar(){var a=ph.querySelector(".gdock.h-full .gd-av");return a&&a.getClientRects().length?a:null}
function expAvatarActs(){var c=gestureNow(),g=c&&gestureOf(c.id);return!!g&&g.family==="expression"&&c.id!=="point"&&azuUnderPanel()&&!!expAvatar()}
/* (b) the size while an Expression gesture plays (D.guide.gestureGrow, the family's knob in 7.1 › Gestures): the figure grows to its
   scale (1.25: 64 to 80 px) about its feet, eased in over the gesture's start and back after its end; Calm (the motion level Calm, or the
   mascot Calm for the audience) to calm (1.1); never under Reduce Motion (its still form); never the tour's point (held the whole step)
   nor in the avatar (its round box). The placers keep the grown figure clear of words: where the grown box would cover a word (the
   card's, a bubble's, a marker's name) it does not grow. Decided once a gesture a host, kept in G.gs.grows. Returns {k, why} */
G.gs.grows=[];
function expGrowOf(c,host){var g=c&&gestureOf(c.id);if(!g||g.family!=="expression"||c.id==="point"||!host)return{k:1,why:""};
  if(c.grow&&c.grow.host===host)return c.grow;
  var o=D.guide.gestureGrow,calm=c.form==="calm"||guideLife()!=="lively",k=c.form==="still"?1:Math.min(1.25,calm?o.calm:o.scale),why=c.form==="still"?"Reduce Motion: no growth":"";
  if(host.matches(".gd-av")){k=1;why="in the panel's avatar"}
  if(k>1){var F=gdFigure(host)||gdPR(host),fx=(F.l+F.r)/2,Gb={l:fx-(fx-F.l)*k,r:fx+(F.r-fx)*k,t:F.b-(F.b-F.t)*k,b:F.b},hit=expWordRects().filter(function(w){return gdOver(Gb,w)>0.5}).length;
    if(hit){k=1;why="the grown figure would cover "+hit+" word box"+(hit>1?"es":"")}}
  c.grow={host:host,k:k,why:why};G.gs.grows.push({id:c.id,k:k,why:why,host:host.className.split(" ")[0],step:G.on?G.i:-1,at:Math.round(performance.now())});if(G.gs.grows.length>60)G.gs.grows.shift();return c.grow}
/* the words on the phone the grown figure must leave clear: the card's (guide/dock.js's wordBoxes), the guide's bubbles' and the wall's
   names (guidance/scenes.js's obstacles) */
function expWordRects(){var out=[],pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,rg=document.createRange(),st=G.on&&D.tour.guideSteps[G.i];
  if(scr.getClientRects().length&&ui.stop!=="closed")out=out.concat(wordBoxes(st?stepEl(st):null));
  ph.querySelectorAll(".gbubble,.gdbub:not(.gd-out),.azpsst").forEach(function(b){var w=document.createTreeWalker(b,NodeFilter.SHOW_TEXT),n;while((n=w.nextNode())){if(!/\S/.test(n.nodeValue))continue;rg.selectNodeContents(n);
    Array.prototype.forEach.call(rg.getClientRects(),function(r){if(r.width&&r.height)out.push({l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q})})}});
  if(ui.stop==="closed"&&typeof gdObstacles==="function")gdObstacles().forEach(function(o){if(o.text)out.push(o.b)});return out}
/* its row's marks (passive, the scope bar's options): what the growth does now and why */
function expGrowMarks(){var m=motionNow(),life=guideLife(),who=AUDN[P.profile.audience]||P.profile.audience,o=D.guide.gestureGrow,out=[],last=G.gs.grows[G.gs.grows.length-1];
  if(m.reduce)out.push({k:"Reduce Motion: no growth",t:"Under Reduce Motion: no growth (a still pose)."});
  else if(m.calm)out.push({k:"Motion level Calm",t:"At the motion level Calm: grows to "+o.calm+"."});
  else if(life!=="lively")out.push({k:who+" (Calm)",t:"For "+who+" (Calm): grows to "+o.calm+"."});
  if(last&&/cover/.test(last.why))out.push({k:"would cover words",t:"Last time ("+(gestureOf(last.id)||{}).name+"): not grown, "+last.why+"."});
  return out}
/* its demo: the shrug on the paused tour's figure, grown */
rowDemos({"D.guide.gestureGrow.scale":{tour:"g1",act:function(){pauseTour();gsDemo("shrug")},ringAfter:300,ring:".mascot"},"D.guide.gestureGrow.calm":{tour:"g1",act:function(){pauseTour();gsDemo("shrug")},ringAfter:300,ring:".mascot"}});

/* ----- the visitor's own action ----- */
/* celebrate a right answer or a find (only after the visitor's own action); where the 3D does not draw, the still's jump */
function azCelebrate(why){var d=gesturePlay("celebrate",{arrive:true,why:why});if(!Azu3D.canvas())azReact("r-jump",800,"big");return d}
/* shrug: an answer Azu has not got, or nothing of it here */
function azShrug(why){return gesturePlay("shrug",{arrive:true,why:why})}
on("ask.after",function(t){if(String(t).indexOf(TXT("guide_not_found"))>=0)azShrug("Ask: nothing on the card answers it")});
on("hunt.found",function(id){azCelebrate("the treasure found")});
on("camSay.after",function(t){if(t===TXT("cam_none"))azShrug("Ask about the view: nothing in view")});

/* ----- Editor: a step's rows (beside its mood; its line's kind after Says) and a tip's row (its Show group) ----- */
/* a step's path for the Editor's controls: the steps at rest (a tour plays a filtered copy of them: ui.fullSteps holds them then) */
function expStepPath(j){return(ui.fullSteps?"ui.fullSteps":"D.tour.guideSteps")+"."+j}
on("gstep.first",function(h,st,j){var p=expStepPath(j),a=expAt(st),ws=expWords(st),opts=[["","None"]].concat(expPickable().map(function(g){return[g.id,g.name]})),
    body=psel(p+".gesture",opts);
  if(st.gesture){body+=stepMomentHtml(p,st,"gestureAt","gestureWord");
    body+=expMarksHtml(stepMomentMarks(st,"gestureAt","gestureWord",ws.length).concat(expMarks(st.gesture,a.at,{word:a.word,words:ws.length})).concat(expSecretOn(st)?[{k:"Secret line",t:"This step's Secret line whispers while it is said: its gesture does not play (one moving thing at a time)."}]:[]))}
  return h+row("The mascot's gesture",body,"A gesture of the library (Guide › The mascot › Gestures) and when it plays: at the step's start, at its end (once its line is heard), or at a word of the line (tap the word). The word is kept for each version of the line (its language and audience: the scope bar's): tap it in each version; a version with none plays at the step's start. Everything else is the gesture's own. It plays through the director, which may hold it back: the mark under it says when and why. An author's gesture comes before the tour's own point.")});
on("gstep.words",function(h,st,j){var p=expStepPath(j),sec=st.line==="secret",first=expSecretOn(st),
    marks=sec&&!first?[{k:"second Secret",t:"A second Secret line at this place: it plays as a normal line (one a place; the first is step "+((ui.fullSteps||D.tour.guideSteps).indexOf(expSecretFirst())+1)+")."}]:sec?expMarks("whisper","secret"):[];
  return h+row("The line",pseg(p+".line",["","secret"],["Normal","Secret"])+(sec?'<div class="uses">Its voice: the Secret recipe (EN whispering, PT soft and slower) once rendered; until then the line\'s own recording, else the phone\'s voice.</div>':"")+expMarksHtml(marks),
    "Secret: the mascot leans in with its hand by its mouth and a small “Psst… Just between us…” bubble shows beside its head while the line is said (its words read in the guide's panel, as every line). At most one a place: a second plays as a normal line. Its voice recipe (call 98): in English the voice whispers, in Portuguese it speaks soft and slower; until such a recording is approved and rendered, its normal recording plays, and Speaking now says so.")});
on("gstep.line",function(h,st){var g=st.gesture&&gestureOf(st.gesture),a=expAt(st),ws=g&&a.at==="word"?expWords(st):null;
  return h+(g?' <span class="uses">· '+esc(g.name)+" "+esc(a.at==="word"?"at “"+(ws[a.word]||"?")+"”":a.at==="end"?"at the end":"at the start")+'</span>':"")+(st.line==="secret"?" "+badge("",expSecretOn(st)?"SECRET":"SECRET (2nd)"):"")});
/* the tip's row: in its Show group (guidance/editor.js's gdTipForm asks it) */
function expTipRow(it,p){var id=expTipGesture(it),opts=[["","None"]].concat(expPickable().map(function(g){return[g.id,g.name]}));
  return row("The mascot's gesture",psel(p+"azGesture",opts)+(id?expMarksHtml(expMarks(id,"tip",{noAzu:!gdMascot()&&!G.gd.cur})):""),"A gesture of the library the mascot plays as the tip shows (its own triggers unchanged), through the director: the mark under it says when it will not play and why.")}
/* the self-test: a gesture changes how Azu moves, not the still phone it compares */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.tour\\.guideSteps\\.\\d+\\.(gesture|gestureAt|line)|D\\.guidance\\.items\\.[^.]+\\.azGesture|"));
/* each row's demo: the step played from its start (its gesture, its Secret line); a tip shown */
rowDemos(function(key){var m=/^(?:D\.tour\.guideSteps|ui\.fullSteps)\.(\d+)\.(gesture|gestureAt|line)$/.exec(key);
  if(m){var st=(ui.fullSteps||D.tour.guideSteps)[+m[1]];return st?{tour:st.id,ringAfter:900,ring:m[2]==="line"?".azpsst|.mascot":".mascot|.azpeek"}:null}
  var t=/^D\.guidance\.items\.([^.]+)\.azGesture$/.exec(key);if(t)return{wall:true,wait:0,act:function(){gdDemoItem(t[1],"on")},ringAfter:600,ring:".azfab|.gdbub"}});

/* ----- Ask Azu's test console (P8.4; memory "tests run in the prototype, by hand"): celebrate and shrug in their real cases, by Set up
   and Set up and ask (Run all scenes): a right answer to the tour's quiz, a question Ask cannot answer. Each puts back what it changed ----- */
AGSCENES.push({id:"az_celebrate",where:"card",label:"Mascot · celebrates the visitor's right answer: the tour's quiz",
  q:T("nothing: the tour at the quiz (Games on the tour off, so the card's quiz is told); taps the right answer","nada: a visita no quiz (Jogos na visita desligados, para o quiz do cartão ser contado); toca na resposta certa"),
  expect:T("The guide stops asking; the mascot celebrates (one short hop, an arm up) and says what the answer reveals, then the tour goes on.","O guia deixa de perguntar; a mascote celebra (um pequeno salto, um braço no ar) e diz o que a resposta revela; depois a visita continua."),
  setup:function(){G.azSc={games:gdPrefs().games};gdPrefs().games="off";ui.kq={};gsTour("g9","mini")},
  act:function(){var k=G.azSc||{},t0=0,put=function(r){if(G.on)stopTour();if(k.games!=null)gdPrefs().games=k.games;ui.kq={};G.azSc=null;renderPhone(false);return r};
    return gsWait(1400).then(function(){t0=performance.now();var a=ph.querySelector('.gfocus .kq [data-kqa][data-ok]');if(!a)return put([false,"no quiz on the screen","the step: "+((D.tour.guideSteps[G.i]||{}).id||"none")]);gsTouch(a);
      return gsWait(1300).then(function(){var d=azScDecided("celebrate",t0).pop(),st=D.tour.guideSteps[G.i],ans="The right answer tapped: celebrate "+(d?d.act+(d.why?" ("+d.why+")":""):"not decided")+"; the guide says “"+String(G.tpText||"").slice(0,60)+"”.";
        return put(d&&d.act==="play"&&G.quizDone&&st&&st.kind==="quiz"?[true,"the mascot celebrates the visitor's own right answer",ans]:[false,"no celebration after the right answer",ans])})})}});
AGSCENES.push({id:"az_shrug",where:"card",label:"Mascot · shrugs when Ask has no answer",
  q:T("nothing: the tour at the facts, the panel at Full; asks “Is there a zebra on the roof?” (Ask the guide: Search)","nada: a visita nos factos, o painel em Cheio; pergunta “Há uma zebra no telhado?” (Perguntar ao guia: Pesquisa)"),
  expect:T("Nothing on the card answers it: the mascot shrugs and says it has not got that one.","Nada no cartão responde: a mascote encolhe os ombros e diz que não sabe essa."),
  setup:function(){G.azSc={ask:D.guide.ask};D.guide.ask="search";gsTour("g1","full")},
  act:function(){var k=G.azSc||{},t0=0,put=function(r){if(G.on)stopTour();G.askOpen=false;G.answer="";if(k.ask)D.guide.ask=k.ask;G.azSc=null;return r};
    return gsWait(900).then(function(){var f=ph.querySelector(".gd-form"),i=f&&f.querySelector("#gq");if(!i)return put([false,"no question box in the panel",""]);t0=performance.now();i.value=L(T("Is there a zebra on the roof?","Há uma zebra no telhado?"));
      if(f.requestSubmit)f.requestSubmit();else f.dispatchEvent(new Event("submit",{bubbles:true,cancelable:true}));
      return gdScWait(function(){return azScDecided("shrug",t0).length>0},4000).then(function(){var d=azScDecided("shrug",t0).pop(),ans="Asked; the answer: “"+String(G.answer||"").slice(0,70)+"”; shrug "+(d?d.act+(d.why?" ("+d.why+")":""):"not decided")+".";
        return put(d&&d.act==="play"?[true,"the mascot shrugs at a question the card cannot answer",ans]:[false,"no shrug",ans])})})}});
