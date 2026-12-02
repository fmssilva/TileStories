/* Azu's attention (P8.3, _3.9_Azu_Alive_Study.md §3.2-§3.3 and §5.3; call 89 b-c): the Request step and the insistence ladder.
   - A Request (Places › the POI › Guide script, a step's Kind): Azu asks the visitor to do one thing on the told block. The author
     picks only the action (tap, drag, turn, swipe: the actions the guide's hand knows, guide/demo-hand.js) and the element it is done on
     (the whole block, or its flip card, before and after, 3D model, panorama or gallery strip), and the rung lines (`asks`, each optional);
     the step's own Says is the Ask. The step's fields: kind ("" | "request"), request {act, on}, asks {remind, closer, knock, show}.
   - The step waits for the visitor's own action (a real touch: isTrusted, never the guide's hand): a tap on the element, or a drag of
     20 px or more on it (drag, turn, swipe). Done: celebrate (P8.2), what was revealed (its After words, else a flip card's back read in
     place), then the tour goes on. A touch elsewhere (or the visitor's own scroll) pauses the ladder: its clock counts only the time with
     no touch (ATTN_QUIET_S after the last one) and the rung in play ends; the tour's own controls (pause, next, stop) do their own thing.
   - The ladder: one record per audience, D.guide.ladder (its fields declared by Audience: one cell each, set with the scope bar's
     audience; Guide › The mascot › Asking the visitor, editor/guide-ladder.js). Its rungs, each a gesture of the library's Attention
     family played through the director (mascot/director.js) with its line: 0 Ask (the line; the tour's own point), 1 Remind (remind_s),
     2 Come closer (closer_s), 3 Knock (knock_s; only for a Lively mascot: Fun), then I'll show you (show_s). `stop` is the last rung
     before giving up (Fun: knock; Expert: remind). Under Reduce Motion each rung is its record's still form (a pose: no travel, no
     growth; the knock's haptic stays, its ripple does not grow).
   - I'll show you: the ladder gives up with its line, then the guide's hand does the asked action on the same element through the
     element's own events (dhDo: never while a finger is on the screen; Reduce Motion with no glide; the hand Off, the action alone), and
     the tour goes on: the visitor never loses the content.
   - The knock (Fun only): the knock clip (rig_meshy.py's add_clips, every model), the figure grown toward the glass (the record's scale,
     at most 1.25), at each of its two knocks (tap1, tap2) a soft ripple on the glass at the hand (.azknock: a ring scaled and faded,
     tokens only) and once the haptic of App › Sound and haptics' event "The mascot knocks" (phone/feedback.js). The Lab's sounds have no
     knock: its sound is None (a knock sound is missing; none is generated). Named apart from azFall (a long press knocks Azu over).
   The rung lines: the step's own (asks), else the ladder's default for the audience, words guide_req_remind ({0}: the action, words
   guide_req_tap / _drag / _turn / _swipe), guide_req_closer, guide_req_knock, guide_req_show (Language · Audience, EN and PT). Their
   voice: say()'s one path (services/voice.js): a voice set's recording found by its words, else the phone's voice.
   Unity: GuideStep.kind (Normal | Request) with a RequestAction {action: Tap | Drag | Turn | Swipe, target: Block | FlipCard | BeforeAfter
   | Model3D | Panorama | Strip} and its rung lines (LocalizedString each); AzuLadder ScriptableObjects (one per audience: the rungs'
   seconds and the stop); RequestRunner (a MonoBehaviour: the clock, the touches from the Input System, the hand through DemoHand) over
   a pure LadderPlan (EditMode-tested); the ripple an Image scaled and faded; the haptic the platform's. */
var ATTN_QUIET_S=1.5,ATTN_MOVE_PX=20;
var ATTN_RUNGS=[{id:"ask",n:0,name:"Ask",does:"says the line and points at the thing"},{id:"remind",n:1,name:"Remind",does:"looks at the visitor, points again"},
  {id:"closer",n:2,name:"Come closer",does:"leans to the glass, grows a little"},{id:"knock",n:3,name:"Knock",does:"knocks on the glass: a ripple, a haptic (Fun only)"},
  {id:"show",n:4,name:"I'll show you",does:"the guide's hand does it, then the tour goes on"}];
function attnRung(id){return ATTN_RUNGS.filter(function(r){return r.id===id})[0]||null}
/* ----- the ladder, one record per audience (each field declared by Audience: Fun's and Expert's cells) ----- */
D.guide.ladder={remind_s:8,closer_s:15,knock_s:25,show_s:35,stop:"knock"};
var ATTN_LADDER_KEYS=["remind_s","closer_s","knock_s","show_s","stop"],ATTN_EXPERT={show_s:20,stop:"remind"};
ATTN_LADDER_KEYS.forEach(function(k){var p="D.guide.ladder."+k,v=D.guide.ladder[k];scopeDeclare(p,["audience"]);
  D.guide.ladder[k]=scopeFull(p,function(c){return c.audience==="expert"&&ATTN_EXPERT[k]!=null?ATTN_EXPERT[k]:v})});
/* the ladder for the phone's audience (or another's): {remind_s, closer_s, knock_s, show_s, stop} */
function attnLadder(aud){var c=scopeNow();if(aud)c.audience=aud;var L={};ATTN_LADDER_KEYS.forEach(function(k){var v=pv("D.guide.ladder."+k,c);L[k]=k==="stop"?v:+v});return L}
/* the plan (pure: tests/test12n): each rung with its time (s, of the ladder's clock) and whether it plays and why not; I'll show you at
   least 1 s after the last rung that plays. o = {life} */
function attnPlan(L,o){var order=["remind","closer","knock"],stop=Math.max(0,order.indexOf(L.stop)),out=[{id:"ask",n:0,at:0,plays:true,why:""}],prev=0;
  order.forEach(function(id,i){var at=+L[id+"_s"]||0,why="";
    if(i>stop)why="the ladder stops at "+attnRung(order[stop]).name+", then shows";
    else if(id==="knock"&&o.life!=="lively")why="the knock is a Lively mascot's (Fun) only";
    else if(at<=prev)why="its time ("+at+" s) is not after the rung before ("+prev+" s)";
    out.push({id:id,n:i+1,at:at,plays:!why,why:why});if(!why)prev=at});
  out.push({id:"show",n:4,at:Math.max(+L.show_s||0,prev+1),plays:true,why:""});return out}

/* ----- a Request step: its element and action ----- */
var REQ_ON={block:{sel:"",name:"the whole block",act:"tap"},flip:{sel:"[data-flip]",name:"the flip card",act:"tap"},compare:{sel:"[data-compare]",name:"the before and after",act:"drag"},
  model:{sel:'[data-m3d="inline"]',name:"the 3D model",act:"turn"},pano:{sel:"[data-pano]",name:"the panorama",act:"turn"},strip:{sel:".el-car",name:"the gallery's strip",act:"swipe"}};
var REQ_ACTS=[["tap","Tap"],["drag","Drag"],["turn","Turn"],["swipe","Swipe"]];
function attnIsReq(st){return!!st&&st.kind==="request"}
/* the parts of the told block a Request can be done on, the whole block first */
function attnOnsOf(st){var el=stepEl(st);return Object.keys(REQ_ON).filter(function(k){return k==="block"||!!(el&&(el.matches(REQ_ON[k].sel)||el.querySelector(REQ_ON[k].sel)))})}
/* the step's request as it plays: its own fields, else the block's first interactive part and that part's action */
function attnReqOf(st){var q=st.request||{},ons=attnOnsOf(st),on=q.on&&REQ_ON[q.on]?q.on:ons[1]||"block";return{on:on,act:q.act||REQ_ON[on].act,missing:on!=="block"&&ons.indexOf(on)<0}}
/* the element the action is done on (the whole block when its part is not there) */
function attnTarget(st){var el=stepEl(st),q=attnReqOf(st),s=REQ_ON[q.on].sel;if(!el||!s)return el;return el.matches(s)?el:el.querySelector(s)||el}
/* a rung's line: the step's own, else the ladder's default for the audience (the action in it) */
function attnLine(st,id){if(id==="ask")return stepText(st);var w=firstAnswer("stepAsk.answer",st,id);if(w!==undefined)return w;var own=st.asks&&st.asks[id]&&L(st.asks[id]);if(own)return own;
  return id==="remind"?fmt(TXT("guide_req_remind"),TXT("guide_req_"+attnReqOf(st).act)):TXT("guide_req_"+id)}
["guide_req_remind","guide_req_closer","guide_req_knock","guide_req_show","guide_req_tap","guide_req_drag","guide_req_turn","guide_req_swipe"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
scopeDeclare("D.tour.guideSteps.*.asks.*","words");scopeDeclare("D.tour.tours.*.written.*.asks.*","words");

/* ----- the run: G.req while a Request step plays ----- */
G.req=null;
function attnLog(r,id,act,why){var e={rung:id,act:act,why:why||"",at:Math.round(performance.now()),clock:Math.round(r.clock)};r.log.push(e);emit("request.rung",e)}
on("runStep.before",function(){attnEnd("the step changed")});
on("stopTour.before",function(){attnEnd("the tour stopped")});
on("runStep.after",function(){var st=G.on&&D.tour.guideSteps[G.i];if(!attnIsReq(st))return;
  G.req={st:st,i:G.i,run:G.run,clock:0,t0:0,at:0,played:{ask:true},lastTouch:-1e9,down:null,done:"",saying:false,g:"",showing:null,speed:1,log:[]};attnLog(G.req,"ask","play","the step's line")});
/* the step's line said: the ladder's clock starts (the step held: the tour waits for the visitor); done during the line, it is
   already going on */
on("tourStep.hold",function(st){var r=G.req;if(!r||r.st!==st)return;if(r.done)return true;G.waiting=true;r.t0=r.at=performance.now();renderGuide(stepText(st));return true});
function attnEnd(why){var r=G.req;if(!r)return;G.req=null;if(r.g)gestureEnd(r.g,why);if(r.showing&&DH.job&&DH.job.kind==="show")dhKill()}
/* the clock and the rungs (10 times a second): the clock runs while the tour plays, no rung line is being said and no touch came in the
   last ATTN_QUIET_S; each rung plays when the clock reaches its time, one a tick */
setInterval(attnTick,100);
function attnTick(){var r=G.req,now=performance.now();if(!r||!r.t0||r.done)return;
  if(!G.on||G.i!==r.i||D.tour.guideSteps[G.i]!==r.st){attnEnd("the step changed");return}
  var dt=now-r.at;r.at=now;var quiet=now-r.lastTouch>ATTN_QUIET_S*1000&&!DH.touching;
  if(r.showing){if(!r.showing.going&&quiet&&!G.paused)attnHand(r);return}
  if(!G.paused&&!G.askOpen&&!r.saying&&quiet)r.clock+=dt*r.speed;
  var plan=attnPlan(attnLadder(),{life:guideLife()});
  for(var i=0;i<plan.length;i++){var u=plan[i];if(r.played[u.id])continue;if(r.clock<u.at*1000)return;r.played[u.id]=true;
    if(!u.plays){attnLog(r,u.id,"skip",u.why);continue}attnPlay(r,u);return}}
/* a rung: its gesture through the director (it arrives with its line, so it plays before the line is read) and its line */
function attnPlay(r,u){if(r.g){gestureEnd(r.g,"the next rung");r.g=""}var line=attnLine(r.st,u.id);
  if(u.id==="show"){attnLog(r,"show","play","the ladder gives up");attnSay(r,line,function(){r.showing={going:false};attnHand(r)});return}
  var d=gesturePlay(u.id,{arrive:true,why:"a Request's rung "+u.n+": "+attnRung(u.id).name});if(d.ok)r.g=u.id;
  attnLog(r,u.id,d.ok?"play":"skip",d.ok?d.form:d.why);if(d.ok&&u.id==="knock")attnKnock(r,d);attnSay(r,line)}
function attnSay(r,line,then){r.saying=true;renderGuide(line);say(line,function(k){markWord(k,null)},function(){if(G.req!==r)return;r.saying=false;if(then)then()})}
/* I'll show you: the guide's hand does the asked action (it waits while a finger is on the screen); a visitor's touch that takes the hand
   away leaves it to try again once the phone is quiet */
function attnHand(r){var el=attnTarget(r.st);if(!el||!el.isConnected){attnDone(r,"none");return}r.showing.going=true;
  dhDo(attnReqOf(r.st).act,el,function(ok){if(G.req!==r||r.done)return;if(ok)attnDone(r,"hand");else r.showing.going=false})}
/* the step done: by the visitor (celebrate), by the hand, or with nothing to do; then what was revealed, then the tour goes on (done
   while the Ask line is still said: the line stops and it reacts, as a quiz does) */
function attnDone(r,by){if(r.done)return;r.done=by;G.waiting=false;if(r.saying||!r.t0){r.saying=false;stopSpeech()}if(r.g){gestureEnd(r.g,"the step is done");r.g=""}
  attnLog(r,"done",by,by==="visitor"?"the visitor did it":by==="hand"?"the guide's hand did it":"nothing to do it on");
  if(by==="visitor"){feedback("right");azCelebrate("a Request: the visitor did it")}
  var go=function(){if(G.req===r&&G.on)tourNextLater(700)};
  setTimeout(function(){if(G.req!==r||!G.on)return;attnAfter(r,go)},by==="visitor"?650:350)}
/* what was revealed: the step's After words, else a flip card's back read in place (its words lit) */
function attnAfter(r,go){var st=r.st,el=attnTarget(st),t=st.after&&L(st.after);
  if(t){renderGuide(t);say(t,function(k){markWord(k,null)},go);return}
  var back=attnReqOf(st).on==="flip"&&el?el.querySelector(".bc p")||el.querySelector(".bc"):null;
  if(back){var bt=back.textContent.trim();wrapWords(back);renderGuide(bt);say(bt,function(k){markWord(k,back)},go);return}go()}

/* ----- the visitor's own touches (real ones only: the guide's hand fires untrusted events) ----- */
function attnHere(e){var r=G.req;if(!r||r.done||!e.isTrusted)return null;var el=attnTarget(r.st);return{r:r,el:el,on:!!el&&el.contains(e.target)}}
ph.addEventListener("pointerdown",function(e){var h=attnHere(e);if(!h)return;var now=performance.now();
  if(h.on){h.r.down={x:e.clientX,y:e.clientY,at:now};return}
  if(e.target.closest("[data-g]"))return;
  h.r.lastTouch=now;if(h.r.g){gestureEnd(h.r.g,"a touch elsewhere: the ladder pauses");h.r.g=""}attnLog(h.r,"touch","pause","a touch elsewhere")},true);
ph.addEventListener("pointermove",function(e){var h=attnHere(e);if(!h||!h.r.down||!e.buttons)return;var q=attnReqOf(h.r.st);
  if(q.act!=="tap"&&Math.hypot(e.clientX-h.r.down.x,e.clientY-h.r.down.y)>=ATTN_MOVE_PX)attnDone(h.r,"visitor")},true);
ph.addEventListener("click",function(e){var h=attnHere(e);if(h&&h.on&&attnReqOf(h.r.st).act==="tap")attnDone(h.r,"visitor")},true);
ph.addEventListener("pointerup",function(e){var r=G.req;if(r&&e.isTrusted)r.down=null},true);
ph.addEventListener("wheel",function(e){var r=G.req;if(r&&!r.done&&e.isTrusted)r.lastTouch=performance.now()},{capture:true,passive:true});

/* ----- the knock: the ripple on the glass at the hand and the haptic ----- */
function attnKnock(r,d){attnKnockFx(d,function(){return G.req===r&&gestureIn("knock")})}
/* the knock's effects at its two knocks (the clip's shares tap1, tap2; under Reduce Motion 450 ms apart): the ripple each time, the
   haptic once (its event's pattern knocks twice), while alive() holds; the Editor's ▶ too. G.knocks keeps each ripple */
G.knocks=[];
function attnKnockFx(d,alive){var o=d.o,ms=(o.dur_s||1.6)*1000,still=d.form==="still";
  [o.tap1,o.tap2].forEach(function(f,i){setTimeout(function(){if(!alive())return;attnRipple(still);if(i===0&&o.haptic)feedback(o.haptic)},still?i*450:(f||0)*ms)})}
/* the hand's point on the phone (Azu3D.handAt: the front arm as drawn), else the figure's side toward the screen's middle */
function attnHandPt(){var h=az3dHost();if(!h)return null;var cv=Azu3D.canvas(),f=Azu3D.frontFig();
  if(f&&cv&&cv.isConnected&&cv.parentNode===h){var R=gdPR(cv);return{x:R.l+(R.r-R.l)*(f.l+f.r)/2,y:R.t+(R.b-R.t)*(f.t+(f.b-f.t)*.6)}}var F=gdFigure(h)||gdPR(h),mid=ph.offsetWidth/2;
  return{x:(F.l+F.r)/2<mid?F.r-6:F.l+6,y:F.t+(F.b-F.t)*.55}}
function attnRipple(still){var p=attnHandPt();if(!p)return;var e=document.createElement("i");e.className="azknock"+(still?" still":"");e.setAttribute("aria-hidden","true");
  e.style.left=Math.round(p.x)+"px";e.style.top=Math.round(p.y)+"px";ph.appendChild(e);G.knocks.push({x:Math.round(p.x),y:Math.round(p.y),still:still,at:Math.round(performance.now())});if(G.knocks.length>20)G.knocks.shift();
  setTimeout(function(){e.remove()},themeMs("--ts-duration-slow")+120)}

/* ----- the voice registry (services/voice-coverage.js): the ladder's default lines for each audience and action, and each Request's own ----- */
on("voice.lines",function(R){R.auds(function(a){var who=AUDN[a]||a;REQ_ACTS.forEach(function(x){R.add("mascot/attention","Asking the visitor · Remind · "+x[0]+" ("+who+")",fmt(R.tx("guide_req_remind"),R.tx("guide_req_"+x[0])))});
    ["closer","knock","show"].forEach(function(id){R.add("mascot/attention","Asking the visitor · "+attnRung(id).name+" ("+who+")",R.tx("guide_req_"+id))})});
  R.tours(function(T){T.steps.forEach(function(st,j){if(!attnIsReq(st)||!st.asks)return;["remind","closer","knock","show"].forEach(function(id){var w=st.asks[id];if(w&&wordIn(w,R.lang))R.add("mascot/attention",T.label+" · step "+(j+1)+T.an+" · "+attnRung(id).name,T.aud?L(w):wordIn(w,R.lang))})})})});

/* ----- the passive marks: what the ladder does for the scope bar's audience and motion, with no click ----- */
function attnMarks(st){var out=[],L=attnLadder(),life=guideLife(),who=(AUDN[P.profile.audience]||P.profile.audience)+(life!=="lively"?" (Calm)":""),plan=attnPlan(L,{life:life}),m=motionNow(),q=attnReqOf(st),show=plan[plan.length-1].at;
  var last=plan.filter(function(u){return u.plays&&u.id!=="show"}).pop();
  if(last.id!=="knock")out.push({k:"stops at "+attnRung(last.id).name,t:"For "+who+": stops at "+attnRung(last.id).name+", then shows (I'll show you at "+show+" s)."});
  plan.forEach(function(u){if(!u.plays&&u.id==="knock"&&L.stop==="knock")out.push({k:"no knock",t:"For "+who+": no knock ("+u.why+")."})});
  if(m.reduce)out.push({k:"Reduce Motion: poses only",t:"Under Reduce Motion: poses only (no growth, no swing; the knock's haptic, its ripple not growing)."});
  else if(m.calm)out.push({k:"Motion level Calm",t:"At the motion level Calm: smaller (Come closer grows to "+gestureOf("closer").calm.scale+")."});
  if(guideSetting("mascot")===false)out.push({k:"Mascot Off",t:"Mascot Off: the lines only, then the hand shows it."});
  if(!dhShown())out.push({k:"hand Off",t:"The visitor's hand is Off (The tour's movement): I'll show you does the action with no hand."});
  if(q.missing)out.push({k:"not on this block",t:"No "+REQ_ON[(st.request||{}).on].name+" on this block: the hand does it on the whole block."});
  return out}

/* ----- Editor: a step's rows (Places › the POI › Guide script, 3.3.8): Kind first; a Request's action, its element, its marks; its rung
   lines after Says ----- */
function attnStepPath(j){return(ui.fullSteps?"ui.fullSteps":"D.tour.guideSteps")+"."+j}
on("gstep.first",function(h,st,j){var p=attnStepPath(j),req=attnIsReq(st),el=stepEl(st),quiz=st.kind==="quiz"||!!(el&&el.querySelector("[data-kq]")),
    out=row("Kind",pseg(p+".kind",quiz?["","request","quiz"]:["","request"],quiz?["Normal","Request","Quiz"]:["Normal","Request"]),"The one way a step asks the visitor. Request: the mascot asks the visitor to do one thing here (tap the flip card, drag the before and after, turn the 3D model, swipe the gallery). Its Says is the ask; then it waits for the visitor's own touch, with the audience's insistence ladder (Guide › The mascot › Asking the visitor): remind, come closer, knock (Fun), then “I'll show you” and the guide's hand does it, so the visitor never misses what it shows. Done by the visitor: the mascot celebrates."+(quiz?" Quiz (a block with a quiz): its Says is the question; the guide waits for the visitor's own answer, with A quiz's wait (Guide › The tour): its hint and its reminders, then it goes on. The guide's hand never answers it: the quiz is the visitor's. A right answer: the mascot celebrates.":"")+" Normal: the step says its line and goes on.");
  if(req){var q=attnReqOf(st),ons=attnOnsOf(st);
    out+=row("Asks the visitor to",segOf(REQ_ACTS.map(function(a){return{attrs:'data-set="@'+p+'.request.act" data-v="'+a[0]+'"',label:a[1],on:q.act===a[0]}})),"The action the visitor does, one the guide's hand can show: a tap, a drag (across a before and after), a turn (a 3D model, a panorama), a swipe (a gallery). The ladder's default lines name it.");
    out+=row("On",segOf(ons.map(function(k){return{attrs:'data-set="@'+p+'.request.on" data-v="'+k+'"',label:esc(REQ_ON[k].name.replace(/^the /,"")),on:q.on===k}})),"Where the action counts: the whole block, or one of its interactive parts. A touch anywhere else pauses the ladder and does not count.");
    out+=expMarksHtml(attnMarks(st))}
  return out+h});
on("gstep.words",function(h,st,j){if(!attnIsReq(st))return h;var rows=["remind","closer","knock","show"].map(function(id){var w=(st.asks||{})[id]||{};
    return row(attnRung(id).name+" says",kWords(w,function(l){return'data-gask="'+st.id+'|'+id+'|'+l+'" placeholder="'+esc(attnLine(Object.assign({},st,{asks:{}}),id))+'"'},{rows:1,kind:"optional"}),"Rung "+attnRung(id).n+" ("+attnRung(id).does+"): the line the mascot says then. Empty: the ladder's own line for the audience (the grey words).")}).join("");
  return h+rows});
on("gstep.line",function(h,st){if(!attnIsReq(st))return h;var q=attnReqOf(st);return h+" "+badge("","REQUEST")+' <span class="uses">· '+esc(q.act+" "+REQ_ON[q.on].name)+'</span>'});
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.gask)return;e.stopImmediatePropagation();var q=t.dataset.gask.split("|"),st=byId(ui.fullSteps||D.tour.guideSteps,q[0]);if(!st)return;
  st.asks=st.asks||{};st.asks[q[1]]=st.asks[q[1]]||{};kWordSet(st.asks[q[1]],q[2],t.value)},true);
/* a Request's demo: the step played, its ladder four times as fast */
rowDemos(function(key){var m=/^(?:D\.tour\.guideSteps|ui\.fullSteps)\.(\d+)\.(kind|request|asks)/.exec(key);if(!m)return;var st=(ui.fullSteps||D.tour.guideSteps)[+m[1]];
  return st?{tour:st.id,act:function(){var t0=performance.now();(function w(){if(G.req){G.req.speed=4;return}if(performance.now()-t0<8000)setTimeout(w,100)})()},ringAfter:900,ring:".mascot|.gfocus"}:null});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.tour\\.guideSteps\\.\\d+\\.(kind|request|asks)|D\\.guide\\.ladder\\.|"));

/* ----- Ask Azu's test console: the Request on the Ribeira Palace's flip card, its ladder a third of its times ----- */
function attnScene(aud){var keep={};return{
  setup:function(){keep.st=JSON.parse(JSON.stringify(D.tour.guideSteps[2]));keep.aud=P.profile.audience;P.profile.audience=aud;var st=D.tour.guideSteps[2];st.kind="request";st.request={act:"tap",on:"flip"};st.act="show";
    if(!G.on)gsTour("g2","mini");else{stopSpeech();G.i=2;runStep()}var t0=performance.now();(function w(){if(G.req){G.req.speed=3;return}if(performance.now()-t0<9000)setTimeout(w,80)})()},
  act:function(){var t0=performance.now();return new Promise(function(res){(function w(){var r=G.req;if(r&&r.done||performance.now()-t0>30000){var log=r?r.log.map(function(e){return e.rung+":"+e.act}).join(", "):"no Request";
      var ok=!!r&&r.done==="hand"&&(aud==="fun"?/knock:play/.test(log):!/closer:play|knock:play/.test(log))&&/remind:play/.test(log)&&/show:play/.test(log),ans="The ladder: "+log+".";
      Object.assign(D.tour.guideSteps[2],keep.st);["kind","request"].forEach(function(k){if(!(k in keep.st))delete D.tour.guideSteps[2][k]});P.profile.audience=keep.aud;
      res(ok?[true,aud==="fun"?"Fun: remind, come closer, knock, then the hand flips the card":"Expert: remind, then the hand flips the card",ans]:[false,"the ladder did not play its rungs in order, or the hand did not do it",ans]);return}setTimeout(w,150)})()})}}}
[["fun","Fun"],["expert","Expert"]].forEach(function(a){var s=attnScene(a[0]);AGSCENES.push({id:"az_req_"+a[0],where:"card",label:"Guide · a Request on the flip card ("+a[1]+"): the ladder, then I'll show you",
  q:T("nothing: plays the flip card's step as a Request, the ladder at a third of its times, and waits","nada: toca o passo do cartão como um Pedido, a escada a um terço dos tempos, e espera"),
  expect:a[0]==="fun"?T("Ask, Remind, Come closer, Knock (a ripple on the glass), then “I'll show you” and the hand flips the card.","Pedir, Lembrar, Aproximar-se, Bater no vidro (uma onda no vidro), depois “eu mostro” e a mão vira o cartão."):
    T("Ask, Remind, then “Let me show you” and the hand flips the card: no Come closer, no knock.","Pedir, Lembrar, depois “deixe-me mostrar” e a mão vira o cartão: sem aproximar-se, sem bater."),setup:s.setup,act:s.act})});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("mascot.request",{cls:"remark",priority:15,pace:"own",name:"A Request step's insistence ladder (remind, closer, knock)",node:"7.1",unity:"AttentionLadderRule"});
