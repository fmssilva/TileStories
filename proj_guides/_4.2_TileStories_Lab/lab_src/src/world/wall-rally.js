/* The quiz rally: places as answers (round P10.7, call 140; study _4.5 G6, §5.1 "The game", §5.4; EDITOR_INDEX 6.0, 6.2, 3.1 › Questions).
   Unity (PROPOSED): QuizRally (a MonoBehaviour over the Main screen: the card, the ring, the clock) over GuideQuestion assets, with
   RallyPlan and NearMissRule (plain C#, world/game-plan.js's rules); a WallGame asset of kind Rally.
   - Its questions: the wall's bank (Places › The wall › Questions, world/wall-questions.js) first, then the places' own banks (Places ›
     the POI › Guide script, 3.3.8: read in place, never copied; answered by choosing). Quick asks 3, Normal 5, Deep 8 (6.2's own counts).
   - Answered three ways: the ring held on a place 1.2 s (the hunt's ring and its rule, once the phone has moved), a tap on the place on the
     wall (or on its photo in the rest view), or a choice (the buttons name the places). The choices glow on the wall while it is asked.
   - A near miss counts (the ring or the finger close to the right place, nothing else under it: rallyJudge); the hints climb the mascot's
     ladder (Remind, Come closer with the way, Knock for a Lively mascot, I'll show you: Azu hops beside the answer).
   - Expert keeps its score (one try; its best on the phone, as the tour's quiz keeps its own); Fun gets stars, Try again (a second try)
     and, exploring together with the roles on, the team's stars and Pass the phone! between questions (world/game-family.js).
   - Along a route (6.2's Along a route): a question at a stop (route.afterStop, at most the planner's games rhythm: 2 / 3 / 5 a route),
     or one finale at the route's end; on its own door it plays its whole count.
   - It pauses for Ask about the view, a Solemn scene and any screen over the wall; its still form in the rest view: the photo, tapped,
     and the choices.
   - Ways in: Expert's Play on the wall's welcome (the rally first, the hunt beside it), Explore's Games, the ✦ menu, 6.2's Try.
   State: D.wall.games (the rally: its places, its counts, along a route, Shown), ui.rally (playing: the questions, the one asked, the
   tries, the answers, the clock and the rung). */
D.wall.games.push({id:"rally",kind:"rally",name:T("The quiz rally","O rali de perguntas"),shown:"all",route:"stops",n:{quick:RALLY_RULES.n.quick,classic:RALLY_RULES.n.classic,deep:RALLY_RULES.n.deep},
  places:(function(){var o={};D.wall.pois.forEach(function(p){if(!p.soon)o[p.id]=true});return o})()});
ui.rally=null;
COMP["exp:rally"]=["Experiences","Games › The quiz rally"];
["rally_offer","rally_start"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
function rallyGame(){return D.wall.games.filter(function(g){return g.kind==="rally"})[0]||null}
/* the place ids it may ask about (6.2 › Its places) */
function rallyPlaces(g){g=g||rallyGame();return Object.keys(g&&g.places||{}).filter(function(id){return g.places[id]===true||g.places[id]==="true"})}
/* its questions as rallyPick reads them: the wall's bank, then the place's own bank (the point with the tour's questions; each reviewed in
   the visitor's language) */
function rallyPool(){var pp=pointPlace("painting"),l=langNow().lang,bank=pipe("rally.bank",(D.wall.questions||[]).slice());
  if(pp)Object.keys(D.tour.tourQ||{}).forEach(function(k){if(gdQOk(D.tour.tourQ[k],l))bank.push({id:"pb:"+k,shown:"all",ok:[pp.id],choices:[],bank:k})});return bank}
/* a question as it plays: its words, its explanation, its right answers, its choices (each named; on the wall: its box) */
function rallyItem(id){var m=/^pb:(.+)$/.exec(id);if(m){var t=D.tour.tourQ[m[1]];return{id:id,src:"place",q:L(t.q),why:L(t.why),ok:[String(t.ok)],wall:false,
    choices:t.a.map(function(a,i){return{id:String(i),label:L(a)}}),cands:[]}}
  var q=wqById(id);return{id:id,src:"wall",kind:q.kind||"",q:L(q.q),why:L(q.why),ok:q.ok.slice(),wall:true,choices:q.choices.filter(Boolean).map(function(c){return{id:c,label:wqAnsName(c)}}),
    cands:q.choices.filter(Boolean).map(function(c){return{id:c,box:wqAnsBox(c)}}).filter(function(c){return c.box})}}
function rallyPick0(o){var g=rallyGame();return rallyPick(rallyPool(),Object.assign({aud:audienceNow(),places:rallyPlaces(g)},o||{}))}
/* a game's line said, then: once said, or after its time at the voice's speed with a margin when the speech is cut short (another line,
   a muted phone): the game never waits on a callback that does not come (as the route's own lines, world/route-choices.js rtSay) */
function gameSay(line,then){stopSpeech();var done=false,go=function(){if(done)return;done=true;if(then)then()};say(line,function(){},go);if(then)setTimeout(go,rtSecs(line)*1000+1500)}
function rallyCount(len){var g=rallyGame();return Math.max(1,+(g&&g.n&&g.n[len||P.profile.length])||RALLY_RULES.n.classic)}
function rallyPlayable(){var g=rallyGame();return LAB.wall==="lisbon"&&!!g&&huntShownFor(g,audienceNow())&&rallyPick0({n:1}).length>0}
function rallyOn(){return!!ui.rally}
function rallyCur(){var R=ui.rally;return R?R.it:null}

/* ----- start: o {route: the route playing (a stop's question or its finale), at: the stop's place, n, places: the ones it may ask
   about} ----- */
function rallyStart(why,o){o=o||{};if(!rallyPlayable())return false;var g=rallyGame(),R0=o.route||null,n=o.n||rallyCount(R0?R0.len:null),
    ids=rallyPick0({n:n,at:o.at,used:R0?R0.rlUsed||[]:[],places:o.places||rallyPlaces(g)});if(!ids.length)return false;
  if(ui.hunt)huntEnd("the rally",true);if(ui.quest)questEnd("the rally",true);if(ui.puzzle)puzzleEnd("the rally",true);if(typeof sortEnd==="function"&&ui.sort)sortEnd("the rally",true);
  if(!R0){if(G.on)stopTour();if(typeof rtEndRoute==="function"&&ui.route)rtEndRoute("the rally")}tapClose();if(ui.wl&&ui.wl.phase)wlClose("the rally");ph.querySelectorAll(".rl-offer,.rl-end").forEach(function(x){x.remove()});
  if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});
  /* Lab-only (as the hunt's): the camera comes nearer so a place can sit in the ring; a route's stop keeps the view it has */
  if(!R0&&ui.camZoom<HUNT_LAB_ZOOM){ui.camZoom=camZoomClamp(HUNT_LAB_ZOOM);camPaint()}renderPhone(false);
  ui.rally={g:g,ids:ids,k:-1,n:ids.length,right:0,stars:[],log:[],phase:"intro",o:o,why:why||"",t0:Date.now()};var X=ui.rally;
  if(R0&&!o.finale)(R0.rlUsed=R0.rlUsed||[]).push(ids[0]);
  if(typeof gdLog==="function")gdLog("event","the quiz rally starts ("+(why||"")+"): "+ids.length+" questions ("+ids.join(", ")+")");emit("rally.started",why||"",ids.length);
  var line=R0?TXT(o.finale?"rally_finale":"rally_stop"):fmt(TXT("rally_start"),fmtNum(ids.length)),first=function(){if(ui.rally===X)rallyAsk(0)};
  gameSay(line,function(){if(ui.rally!==X)return;if(!R0&&audienceNow()!=="expert"&&firstAnswer("game.roles",first)===true)return;first()});return true}
/* question k: its words said, its choices glowing on the wall, the ring (with the camera) */
function rallyAsk(k){var X=ui.rally;if(!X)return;X.k=k;X.it=rallyItem(X.ids[k]);X.tries=0;X.phase="ask";X.clock=0;X.tick=performance.now();X.movedAt=performance.now();X.aimed=false;X.inSince=0;X.rung="ask";X.shown=false;X.hint="";X.verdict=null;X.tried={};
  ph.querySelectorAll(".gdfound").forEach(function(x){x.remove()});if(typeof azWallOff==="function")azWallOff();rallyPaint();worldKick();emit("rally.question",k,X.it.id);
  stopSpeech();say(X.it.q,function(){},function(){emit("rally.said",X.it.id)})}
/* the Reader's psst (exploring together, roles on): the ladder's way to the answer, whispered once a question is said */
on("rally.said",function(){var X=ui.rally;if(!X||X.phase!=="ask"||!X.it.wall||typeof familyOn!=="function"||!familyOn())return;var p=familyPsst(true,"",TXT("hunt_closer_"+rallyDir()));if(p)familyPsstShow(p)});

/* ----- the card: the eyebrow, the question, a hint, the verdict and the explanation, the choices, the buttons ----- */
function rallyEye(X){var o=X.o||{};return o.route&&!o.finale?TXT("rally_eye_stop"):fmt(TXT("rally_eye"),fmtNum(X.k+1),fmtNum(X.n))}
function rallyCardHtml(){var X=ui.rally,it=X&&X.it;if(!it)return"";var big=["l","xl"].indexOf(profileNow().text)>=0,done=X.phase==="done",v=X.verdict;
  // compact while it asks (the ring in the phone's middle stays clear above it): the eyebrow with A hint and close, the question, the
  // choices in one row (text L: one a line); answered: the verdict with the explanation, and Next
  var chs='<div class="rl-choices" role="group" aria-label="'+TXH(it.wall?"rally_or":"rally_pick")+'"><small class="rl-or">'+TXH(it.wall?"rally_or":"rally_pick")+'</small>'+it.choices.map(function(c){var ok=it.ok.indexOf(c.id)>=0,cls="rl-ch"+(done&&ok?" ok":"")+(X.tried[c.id]&&!ok?" no":"");
    return'<button type="button" class="'+cls+'" data-rl="pick" data-rlid="'+esc(c.id)+'"'+(done||X.tried[c.id]?" disabled":"")+' aria-pressed="'+(!!X.tried[c.id])+'">'+esc(c.label)+'</button>'}).join("")+'</div>';
  return compHtml("panel",{kind:"solid",hook:"rl-card rt-offer"+(big?" rl-card--l":""),attrs:' role="dialog" aria-label="'+esc(L(X.g.name))+'"',html:
    '<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(rallyEye(X))+'</small><span class="rl-tools">'+(!done&&it.wall?compHtml("iconButton",{icon:"spark",size:"s",kind:"plain",aria:TXT("hunt_hint"),attrs:' data-rl="hint"'}):"")+
      compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("pz_stop"),attrs:' data-rl="stop"'})+'</span></div>'+
    '<p class="hunt-q">'+esc(it.q)+'</p>'+(!done&&X.hint?'<p class="hunt-hint" role="status">'+esc(X.hint)+'</p>':"")+
    (!done&&it.kind==="where_today"&&audienceNow()==="expert"?'<div class="rl-drag">'+compHtml("button",{label:TXT("wq_drag"),icon:"pin",kind:"soft",size:"s",attrs:' data-rldrag="1" style="touch-action:none"'})+'</div>':"")+
    (v?'<p class="rl-verdict '+(v.ok?"ok":"no")+'" aria-live="polite"><b>'+esc(v.line)+'</b> '+esc(it.why)+'</p>':"")+chs+
    (done?'<div class="hunt-acts">'+compHtml("button",{label:TXT(X.k<X.n-1?"rally_next":"rally_go_on"),kind:"main",size:"s",attrs:' data-rl="next"'})+'</div>':"")})}
function rallyPaint(){ph.querySelectorAll(".rl-card").forEach(function(x){x.remove()});var X=ui.rally;ph.classList.toggle("rl-on",!!X);if(!X||ui.view!=="main"||!X.it||X.phase==="end"||X.phase==="intro")return;
  var w=document.createElement("div");w.innerHTML=rallyCardHtml();var d=w.firstChild;if(!d)return;ph.appendChild(d);placeStopUi(d);
  if(!huntStill()&&X.phase==="ask"&&X.it.wall)gdFindRing();else ph.querySelectorAll(".gdseek").forEach(function(x){x.remove()})}
on("renderPhone.after",function(){if(ui.rally)rallyPaint()});on("profileChanged",function(){if(ui.rally)rallyPaint()});on("screenChanged",function(){if(ui.rally)rallyPaint()});

/* ----- an answer: the ring's middle or a tap as a wall point, judged on the question's choices ----- */
function rallyJudgeAt(w,r,how){var X=ui.rally,it=X.it;return rallyJudge(w,it.cands.filter(function(c){return!X.tried[c.id]}),it.ok,{pad:how==="hold"?0:RALLY_RULES.tap_pad,r:r||0,near:RALLY_RULES.near})}
/* the ring in wall units: its middle and its radius */
function rallyRing(){var c=gdFindC(),R=gdFindR(),a=worldFromScreen(c.x,c.y),b=worldFromScreen(c.x+R,c.y);return{w:a,r:Math.abs(b.x-a.x)}}
/* the answer given (res from rallyJudge, or a choice: {how, id}), how ("hold" | "tap" | "photo" | "choice") */
function rallyAnswer(res,how){var X=ui.rally;if(!X||X.phase!=="ask")return false;var it=X.it,form=rallyFormOf(audienceNow());
  // (M16) a Where today miss: warmer or colder by the distance to today's spot (Expert: the metres off); else "point at a glowing place"
  if(res.how==="none"){stopSpeech();var wm=it.kind==="where_today"&&X.lastW?wqTodayOffM(it.ok[0],X.lastW):null,wr=wm!=null?wqWarm(wm,X.warmM,audienceNow()):null;if(wr){X.warmM=wm;X.warm=wr;X.hint=wr.words;rallyPaint()}
    say(wr?wr.words:TXT("rally_none"),function(){},function(){});emit("rally.none",how,wr);return false}
  X.tries++;var step=rallyStep(res.how,X.tries,form);X.log.push({id:it.id,how:res.how,by:how,pick:res.id,tryNo:X.tries,shown:X.shown});emit("rally.answer",res.how,res.id,how);
  if(typeof gdLog==="function")gdLog("event","the rally: "+it.id+" "+res.how+" ("+how+(res.id?", "+res.id:"")+", try "+X.tries+")");
  if(step==="again"){X.tried[res.id]=true;X.hint="";rallyPaint();worldKick();azReact("r-blush",700,"big");stopSpeech();say(TXT("rally_again"),function(){},function(){});return true}
  var right=step==="right",okId=it.ok[0],line;X.phase="done";ph.querySelectorAll(".gdseek").forEach(function(x){x.remove()});
  if(right){if(!X.shown){X.right++;X.stars.push(it.id)}line=res.how==="near"?TXT("rally_near"):TXT("rally_right_"+(1+(X.k+X.right)%3));azCelebrate("the rally: a right answer");haptic()}
  else{line=rtFill(TXT("rally_wrong"),[it.wall?wqAnsName(okId):(it.choices[+okId]||{}).label||""]);azReact("r-blush",900,"big")}
  if(it.wall){var b=wqAnsBox(okId);if(b){var s=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2);huntGlint(s)}}
  X.verdict={ok:right,line:line,how:res.how};rallyPaint();worldKick();emit("rally.answered",right,res.how);var t0=Date.now();
  gameSay(line+" "+it.why,function(){if(ui.rally!==X||X.phase!=="done")return;X.autoT=setTimeout(function(){if(ui.rally===X&&X.phase==="done")rallyNext()},Math.max(1400,2600-(Date.now()-t0)))});return true}
/* the next question (with the family's roles: Pass the phone! first), else the end */
function rallyNext(){var X=ui.rally;if(!X||X.phase!=="done")return;clearTimeout(X.autoT);X.phase="between";var k=X.k+1;if(k>=X.n){rallyFinish();return}
  var go=function(){if(ui.rally===X)rallyAsk(k)};if(firstAnswer("game.between",X.k,X.n,go)!==true)go()}
/* the end: on its own, the end card (Expert: the score and the best; Fun: the stars, or the team's); a stop's question goes back to the
   route at once; a finale says the score's line, then the route goes on to its end */
function rallyEndLine(r,n){return TXT(r===n?"rally_end_all":r===0?"rally_end_none":r*2>n?"rally_end_most":"rally_end_some")}
function rallyFinish(){var X=ui.rally,o=X.o||{},R0=o.route,r=X.right,n=X.n,ex=audienceNow()==="expert";X.phase="end";ph.querySelectorAll(".gdfound").forEach(function(x){x.remove()});if(typeof azWallOff==="function")azWallOff();emit("rally.done",r,n);if(typeof gdLog==="function")gdLog("event","the rally: "+r+" of "+n);
  if(ex&&!(R0&&!o.finale))X.best=gdQuizKeep("wall:rally",r,n);
  if(R0){var back=function(){if(ui.route!==R0)return;if(!rtAfterStop(R0))rtTourEnd()};rallyEnd("done",true);if(!o.finale){back();return}gameSay(rallyEndLine(r,n),back);return}
  ph.querySelectorAll(".rl-card,.gdseek").forEach(function(x){x.remove()});rallyEndCard();stopSpeech();say(rallyEndLine(r,n),function(){},function(){})}
function rallyEndCard(){var X=ui.rally,ex=audienceNow()==="expert",r=X.right,n=X.n;ph.querySelectorAll(".rl-end").forEach(function(x){x.remove()});
  var team=!ex?firstAnswer("game.stars",X.stars):"",stars=ex?"":team||'<p class="rl-stars" aria-label="'+esc(fmt(TXT("rally_stars"),fmtNum(X.stars.length)))+'">'+X.stars.map(function(){return uiIcon("sparkle","fill")}).join("")+' <b>'+esc(fmt(TXT("rally_stars"),fmtNum(X.stars.length)))+'</b></p>';
  var w=document.createElement("div");w.innerHTML=compHtml("panel",{kind:"solid",hook:"rl-end rt-offer",attrs:' role="dialog" aria-label="'+esc(L(X.g.name))+'"',html:
    '<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(L(X.g.name))+'</small>'+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("pz_stop"),attrs:' data-rle="done"'})+'</div>'+
    (ex?'<div class="rl-score"><b>'+fmtNum(r)+'<small>/'+fmtNum(n)+'</small></b><span>'+esc(fmt(TXT("rally_best"),fmtNum((X.best||{right:r}).right),fmtNum((X.best||{n:n}).n)))+'</span></div>':stars)+
    '<p class="hunt-q">'+esc(rallyEndLine(r,n))+'</p><div class="hunt-acts">'+compHtml("button",{label:TXT("pz_again"),kind:"tonal",size:"s",attrs:' data-rle="again"'})+compHtml("button",{label:TXT("pz_done"),kind:"main",size:"s",attrs:' data-rle="done"'})+'</div>'});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
function rallyEnd(why,quiet){var X=ui.rally;if(!X)return;clearTimeout(X.autoT);ui.rally=null;ph.classList.remove("rl-on","rl-paused");ph.querySelectorAll(".rl-card,.gdseek,.gdfound,.fam-psst").forEach(function(x){x.remove()});if(typeof azWallOff==="function")azWallOff();
  if(!quiet)stopSpeech();emit("rally.ended",why||"");worldKick()}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-rle]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");ph.querySelectorAll(".rl-end").forEach(function(x){x.remove()});
  var keep=ui.rally&&ui.rally.why;rallyEnd("the end card",true);if(b.dataset.rle==="again")rallyStart(keep||"Play again")},true);
on("renderPhone.after",function(){var X=ui.rally;if(X&&X.phase==="end"&&!ph.querySelector(".rl-end")&&ui.view==="main"&&!(X.o&&X.o.route))rallyEndCard()});

/* ----- the clock: the ring held (the phone moved since the question, then still), the ladder; every 120 ms ----- */
setInterval(function(){var X=ui.rally;if(!X)return;var now=performance.now(),dt=now-(X.tick||now);X.tick=now;if(X.phase!=="ask")return;var p=huntPaused();ph.classList.toggle("rl-paused",p);if(p)return;
  if(X.it.wall&&!huntStill()){var g=rallyRing(),res=X.aimed?rallyJudgeAt(g.w,g.r,"hold"):{how:"none"},ring=ph.querySelector(".gdseek");if(ring)ring.classList.toggle("near",res.how!=="none");
    if(res.how!=="none"){X.inSince=X.inSince||now;if(huntSettled(true,now-Math.max(X.movedAt,X.inSince),RALLY_RULES.hold_s)){X.inSince=0;rallyAnswer(res,"hold");return}}else X.inSince=0}
  if(X.shown||!X.it.wall)return;X.clock+=dt;var r=huntRung(huntPlan(),HUNT_RULES.pace,X.clock/1000);if(r!==X.rung)rallyRung(r)},120);
on("phone.moved",function(){var X=ui.rally;if(X&&X.phase==="ask"){X.movedAt=performance.now();X.inSince=0;X.aimed=true}});
/* ----- the ladder: Remind, Come closer (the way to the answer), Knock, I'll show you (Azu beside it, it glints; answered then it counts,
   with no point) ----- */
function rallyDir(){var X=ui.rally,b=X&&wqAnsBox(X.it.ok[0]);if(!b)return"left";var c=gdFindC(),s=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2),dx=s.x-c.x,dy=s.y-c.y;return Math.abs(dx)>=Math.abs(dy)?(dx<0?"left":"right"):(dy<0?"up":"down")}
function rallyRung(r){var X=ui.rally;X.rung=r;emit("rally.rung",r);if(r==="show"){rallyShowMe();return}if(typeof gesturePlay==="function")gesturePlay(r,{arrive:true,why:"the rally's ladder: "+r});
  X.hint=TXT(r==="closer"?"hunt_closer_"+rallyDir():"hunt_"+r);rallyPaint();stopSpeech();say(X.hint,function(){},function(){})}
function rallyHint(){var X=ui.rally;if(!X||X.phase!=="ask"||X.shown||!X.it.wall)return;var plan=huntPlan().filter(function(u){return u.plays&&u.id!=="ask"}),ids=plan.map(function(u){return u.id}),nx=plan[ids.indexOf(X.rung)+1];
  if(!nx)return;X.clock=Math.max(X.clock,nx.at*HUNT_RULES.pace*1000);rallyRung(nx.id)}
function rallyShowMe(){var X=ui.rally;X.shown=true;rallyShowPlace(true);X.hint=TXT("hunt_show");rallyPaint();stopSpeech();say(X.hint,function(){},function(){})}
function rallyShowPlace(hop){var X=ui.rally;if(!X||!X.shown||X.phase!=="ask")return;var b=wqAnsBox(X.it.ok[0]);if(!b)return;var s=huntGlint(worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2)),W=ph.offsetWidth,x=s.x+44<W-24?s.x+44:s.x-44;
  if(typeof azWallStand==="function")azWallStand({x:x,y:s.y+24},64,!!hop)}
on("camPaint.after",function(){if(ui.rally&&ui.rally.shown)rallyShowPlace(false)});
/* ----- a tap: on the wall (or its photo) a place answers; the card's buttons ----- */
var RALLY_DOWN=null;
ph.addEventListener("pointerdown",function(e){RALLY_DOWN=ui.rally?{x:e.clientX,y:e.clientY}:null},true);
ph.addEventListener("click",function(e){var X=ui.rally;if(!X)return;var b=e.target.closest&&e.target.closest("[data-rl]");
  if(b){e.stopPropagation();e.preventDefault();feedback("tap");var k=b.dataset.rl;if(k==="stop"){var R0=X.o&&X.o.route;rallyEnd("the visitor stopped it");if(R0&&ui.route===R0&&!rtAfterStop(R0))rtTourEnd();return}
    if(k==="hint")rallyHint();else if(k==="next")rallyNext();else if(k==="pick"&&X.phase==="ask"){var id=b.dataset.rlid;rallyAnswer({how:X.it.ok.indexOf(id)>=0?"right":"wrong",id:id},"choice")}return}
  if(X.phase!=="ask"||!X.it.wall||huntPaused()||e.target.closest("button,.rl-card,.mn-bar,.gbtn-wrap,.gdock,.wstrip,.mainc .mn-top,.wt-ball,.wt-dock"))return;
  if(RALLY_DOWN&&Math.hypot(e.clientX-RALLY_DOWN.x,e.clientY-RALLY_DOWN.y)>8)return;var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,w=worldFromScreen((e.clientX-pr.left)/q,(e.clientY-pr.top)/q);
  e.stopPropagation();e.preventDefault();X.lastW=w;rallyAnswer(rallyJudgeAt(w,0,"tap"),huntStill()?"photo":"tap")},true);
/* (80 → 100 % · The map, part 2, M16) Expert's drag: a Where today question's card holds today's pin; dragged onto the painting and let go,
   it answers there (as a tap); the pin follows the finger meanwhile */
var RL_DRAG=null;
ph.addEventListener("pointerdown",function(e){var b=e.target.closest&&e.target.closest("[data-rldrag]");if(!b||!ui.rally||ui.rally.phase!=="ask")return;e.preventDefault();e.stopPropagation();
  var g=document.createElement("div");g.className="rl-drag-pin";g.innerHTML=uiIcon("pin");ph.appendChild(g);RL_DRAG={g:g,id:e.pointerId};rlDragMove(e);try{b.setPointerCapture(e.pointerId)}catch(x){}},true);
function rlDragMove(e){if(!RL_DRAG)return;var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;RL_DRAG.x=(e.clientX-pr.left)/q;RL_DRAG.y=(e.clientY-pr.top)/q;RL_DRAG.g.style.left=RL_DRAG.x+"px";RL_DRAG.g.style.top=RL_DRAG.y+"px"}
ph.addEventListener("pointermove",function(e){if(RL_DRAG)rlDragMove(e)},true);
ph.addEventListener("pointerup",function(e){if(!RL_DRAG)return;rlDragMove(e);var D0=RL_DRAG,X=ui.rally;RL_DRAG=null;D0.g.remove();RALLY_DOWN=null;if(!X||X.phase!=="ask")return;
  // let go over the card itself: no answer (the pin goes back)
  var over=document.elementFromPoint(e.clientX,e.clientY);if(over&&over.closest&&over.closest(".rl-card"))return;var w=worldFromScreen(D0.x,D0.y);X.lastW=w;emit("rally.drag",w);rallyAnswer(rallyJudgeAt(w,0,"tap"),"drag")},true);
on("cam.panRange",function(){if(ui.rally)return HUNT_LAB_PAN});
on("wall.picture",function(){return ui.rally?true:undefined});
/* ----- the wall: the question's choices glow (a place: a soft halo round its point; a section: its band); answered, the right one stays
   marked. Reduce Motion and Calm: no pulse ----- */
on("world.drawOver",function(e){var X=ui.rally;if(!X||!X.it||!X.it.wall||LAB.wall!=="lisbon"||X.phase==="end"||X.phase==="intro")return;var x=e.ctx,u=1/e.sc,col=themeVar("--ts-wall-mark"),pl=e.pl,t=performance.now()/1000,
    calm=motionOf("cue")!=="play"||motionCalm(),pulse=calm?0:0.5+0.5*Math.sin(t*3);x.save();
  X.it.cands.forEach(function(c){var b=c.box,ok=X.it.ok.indexOf(c.id)>=0,done=X.phase==="done",dim=X.tried[c.id]||done&&!ok;x.globalAlpha=dim?0.25:1;x.strokeStyle=col;x.fillStyle=col;
    if(/^zone:/.test(c.id)){x.globalAlpha=dim?0.04:0.1+0.06*pulse;x.fillRect(b.x0,0,b.x1-b.x0,pl.h);x.globalAlpha=dim?0.25:1;x.lineWidth=3*u;x.setLineDash([8*u,5*u]);x.strokeRect(b.x0+2*u,2*u,b.x1-b.x0-4*u,pl.h-4*u);x.setLineDash([]);return}
    var mx=(b.x0+b.x1)/2,my=(b.y0+b.y1)/2,rr=Math.max(b.x1-b.x0,b.y1-b.y0)/2;x.beginPath();x.arc(mx,my,rr,0,Math.PI*2);x.globalAlpha=dim?0.05:0.12+0.08*pulse;x.fill();x.globalAlpha=dim?0.25:1;
    x.lineWidth=(done&&ok?5:3)*u;x.setLineDash(done&&ok?[]:[6*u,4*u]);x.stroke();x.setLineDash([])});x.restore();if(!calm)WORLD.busy=true});

/* ----- along a route: a question at a stop (the planner's rhythm: at most route_cap a route; never at the first stop), or one finale at
   its end (the places of the stops played) ----- */
/* what the rally asks after this stop: "stop" (a question about its place), "finale" (the route's end), or null; it asks nothing twice at
   a stop. The timeline sort at a route's end waits for it (world/wall-sort.js) */
function rallyWants(R,nx){var g=rallyGame(),rt=rallyRouteNow(g);if(!g||rt==="off"||ui.rally||!R||R.i<0||!rallyPlayable())return null;var place=R.stops[R.i].place;
  if(rt==="stops")return R.rlAt!==place&&R.i>0&&(R.rlUsed||[]).length<(RALLY_RULES.route_cap[R.len]||3)&&rallyPick0({n:1,at:place,used:R.rlUsed||[]}).length?"stop":null;
  return rt==="finale"&&!nx&&!R.rlFinale?"finale":null}
/* the rally along this visitor's route (round P10.7g, call 145 a): the author's Along a route is the most the visitor may turn on; the
   visitor's own (P.prefs.rallyAlong) is Off until Azu asks (world/tour-asks.js) or Settings › The guide › Quiz along the tour turns it on */
function rallyRouteNow(g){return!g||P.prefs.rallyAlong!=="stops"?"off":g.route}
on("route.afterStop",function(R,nx){var w=rallyWants(R,nx),g=rallyGame(),place=R.stops[R.i]&&R.stops[R.i].place;if(!w)return;
  if(w==="stop"){R.rlAt=place;return rallyStart("a stop",{route:R,at:place,n:1})?true:undefined}
  R.rlFinale=true;var seen=R.stops.map(function(s){return s.place});return rallyStart("the route's finale",{route:R,finale:true,places:seen.filter(function(id){return rallyPlaces(g).indexOf(id)>=0}),n:rallyCount(R.len)})?true:undefined});

/* ----- the ways in: Expert's Play on the welcome (the rally first, the hunt beside it), Explore's Games, the ✦ menu ----- */
on("welcome.play",function(){if(audienceNow()!=="expert"||!rallyPlayable())return;wlClose("play");rallyOffer();return true});
function rallyOffer(){ph.querySelectorAll(".rl-offer").forEach(function(x){x.remove()});var acts=[{label:L(rallyGame().name),kind:"main",size:"s",width:"full",attrs:' data-rlo="rally"'}];
  if(huntPlayable())acts.push({label:TXT("hunt_row"),kind:"soft",size:"s",attrs:' data-rlo="hunt"'});
  var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:TXT("rally_offer"),role:"dialog",hook:"rt-offer rl-offer",attrs:' aria-label="'+TXH("hunt_games")+'"',actions:acts});var d=w.firstChild;ph.appendChild(d);placeStopUi(d);
  emit("rally.offered");stopSpeech();say(TXT("rally_offer"),function(){},function(){})}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-rlo]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");ph.querySelectorAll(".rl-offer").forEach(function(x){x.remove()});
  if(b.dataset.rlo==="rally")rallyStart("the welcome's Play");else huntStart("the welcome's Play")},true);
function rallyRow(){return{lead:{icon:"chat"},title:L(rallyGame().name),line:fmt(TXT("rally_row_line"),fmtNum(rallyCount())),trail:{chev:1},attrs:' data-xpgame="rally" tabindex="0"'}}
on("explore.games",function(rows){if(!rallyPlayable())return rows;return audienceNow()==="expert"?[rallyRow()].concat(rows):rows.concat([rallyRow()])});
on("game.go",function(k,why){if(k==="rally")return rallyStart(why)});
on("gb.items",function(out){if(ui.stop!=="closed"||!rallyPlayable()||ui.rally||G.on)return out;return audienceNow()==="expert"?["rally"].concat(out):out.concat(["rally"])});
on("gb.item",function(k){if(k==="rally")return{title:L(rallyGame().name),line:fmt(TXT("rally_row_line"),fmtNum(rallyCount())),icon:"chat"}});
on("gb.go",function(k){if(k==="rally"){rallyStart("the ✦ menu");return true}});

/* ----- the voice registry: the offer, the start (each visit length's count), a stop's and the finale's openings, each question and its
   explanation and its "not quite" (the right answer named), right, near, Try again (Fun), nothing there, the end lines ----- */
on("voice.lines",function(V){var O="world/wall-rally",g=rallyGame();if(!g)return;V.auds(function(a){if(!huntShownFor(g,a))return;var who=" ("+(AUDN[a]||a)+")",ns=[];
  ["quick","classic","deep"].forEach(function(len){var n=Math.min(rallyCount(len),rallyPick(rallyPool(),{aud:a,places:rallyPlaces(g)}).length);if(ns.indexOf(n)<0)ns.push(n)});
  if(a==="expert")V.add(O,"The rally · Play's offer"+who,TXT("rally_offer"));ns.forEach(function(n){V.add(O,"The rally · the start, "+n+" questions"+who,fmt(TXT("rally_start"),fmtNum(n)))});
  V.add(O,"The rally · a stop's question"+who,TXT("rally_stop"));V.add(O,"The rally · the finale"+who,TXT("rally_finale"));
  // (M16) a Where today miss: warm, cold, warmer, colder (Expert's metres off are screen words with the line)
  if((D.wall.questions||[]).some(function(q){return q.kind==="where_today"&&(q.shown==="all"||q.shown===a)}))["wq_warm","wq_cold","wq_warmer","wq_colder"].forEach(function(k){V.add(O,"The rally · Where today · "+k.slice(3)+who,V.tx(k))});
  (D.wall.questions||[]).forEach(function(q){if(!(q.shown==="all"||q.shown===a)||q.kind==="year")return;V.add(O,"The rally · "+q.id+": the question"+who,L(q.q));V.add(O,"The rally · "+q.id+": the explanation"+who,L(q.why));
    V.add(O,"The rally · "+q.id+": not quite"+who,rtFill(TXT("rally_wrong"),[wqAnsName(q.ok[0])]))});
  [1,2,3].forEach(function(k){V.add(O,"The rally · right "+k+who,TXT("rally_right_"+k))});["near","none"].concat(rallyFormOf(a).tries>1?["again"]:[]).forEach(function(k){V.add(O,"The rally · "+k+who,TXT("rally_"+k))});
  ["all","most","some","none"].forEach(function(k){V.add(O,"The rally · the end, "+k+who,TXT("rally_end_"+k))})})});

/* ----- the Editor: Experiences › 6.0 Shared rules › Games (the rally's rules, code declarations) ----- */
on("exp.gamerules",function(h){return h+rowRo("A rally is answered by","the ring held on a place "+RALLY_RULES.hold_s+" s (once the phone has moved), a tap on it ("+RALLY_RULES.box[0]+" x "+RALLY_RULES.box[1]+" units round its point and "+RALLY_RULES.tap_pad+" more), or a choice; a near miss within "+RALLY_RULES.near+" units of the right place counts","G6: the hunt's ring and rule, shared; aiming at a small place is hard, so a near miss counts and the ladder points (Remind, Come closer, I'll show you). A code declaration (RallyRules, PROPOSED).")+
  rowRo("A rally's scoring","Expert: one try, the score kept (its best on the phone); Fun: "+RALLY_RULES.fun.tries+" tries (Try again), a star a right answer, the team's stars exploring together; I'll show you gives none","Expert keeps its score as the tour's quiz does; a wrong answer costs nothing and the explanation follows any answer. A code declaration.")+
  rowRo("A rally along a route","a question at a stop (never the first), at most "+RALLY_RULES.route_cap.quick+" / "+RALLY_RULES.route_cap.classic+" / "+RALLY_RULES.route_cap.deep+" a route (Quick / Normal / Deep), or one finale","The planner's games rhythm (study §5.1, rule 4). Each rally picks Off, A question at each stop or One finale (6.2).")});

/* ----- the Editor: Experiences › 6.2 › the quiz rally (its questions read in place, its places, its counts, along a route, Shown, Try) ----- */
GAME_EDIT.rally={line:function(g){var n=rallyPick(rallyPool(),{aud:audienceNow(),places:rallyPlaces(g)}).length,rt={off:"on its own",stops:"a question at each stop",finale:"a route's finale"}[g.route]||g.route;return{sub:"Places as answers · "+n+" questions · "+rt,count:n+(n===1?" question":" questions")}},rows:function(g){
  var G0="D.wall.games."+D.wall.games.indexOf(g),ids=rallyPick(rallyPool(),{aud:audienceNow(),places:rallyPlaces(g)});
  var h=rowRo("Kind","A quiz rally (G6)","Questions across places: the visitor answers by holding the ring on a place, tapping it on the wall or choosing; a near miss counts. Unity: QuizRally over GuideQuestion assets (PROPOSED).")+
    refRow("Its questions",ids.length+" for the scope bar's audience: the wall's bank first (Places › The wall › Questions), then each place's own (Guide script, 3.3.8)",'data-rlgo="bank"',"Edit in Places › The wall › Questions ›","Read in place, never copied: a question about several places lives on the wall, one about one place in that place's bank.")+
    note("Its places: a question is asked only when every place it names is in.");
  D.wall.pois.filter(function(p){return!p.soon}).forEach(function(p){h+=row(esc(L(p.name)),pseg(G0+".places."+p.id,["true","false"],["Asked","Left out"]),"Left out: no question that names this place is asked.")});
  h+=["quick","classic","deep"].map(function(len){return row("How many · "+esc(TXT("length_"+len)),pslider(G0+".n."+len,1,10,1),"How many questions the rally asks on its own at this visit length (Quick 3, Normal 5, Deep 8 by default), at most as many as it has.")}).join("")+
    refRow("Scoring","from Shared rules (6.0 › Games): Expert's score kept, Fun's stars and Try again",'data-rlgo="rules"',"Open 6.0 ›","The rules every rally starts with.")+
    row("Along a route",pseg(G0+".route",["off","stops","finale"],["Off","A question at each stop","One finale"]),"Layered on the tour (study §5.1, The game): a question at a stop after its telling (never the first stop; at most the planner's rhythm), or a few questions at the route's end. The most the visitor may turn on (round P10.7g): the visitor's quiz along the tour is Off until asked (Ask in the tour, below) or turned on in Settings. Off: the rally plays only on its own door.")+pipe("rally.alongRows","",G0)+
    row("Shown",pseg(G0+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is offered it: Expert's Play on the welcome (first, the hunt beside it), Explore's Games, the ✦ menu. Fun plays its own form (stars, Try again).")+
    row("Try",'<button class="del" type="button" data-rltry="1">Play the rally</button>',"The rally on the phone now, for the scope bar's visitor.")+ownbar("exp:rally")+ownPanels("exp:rally");return h}};
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-rltry],[data-rlgo]");if(!b)return;e.stopPropagation();e.preventDefault();
  if(b.dataset.rlgo==="bank"){ui.tab="places";ui.op["n:3.1"]=true;ui.op["wall:lisbon"]=true;ui.op["wall:questions"]=true;renderEditor();return}
  if(b.dataset.rlgo==="rules"){ui.op["n:6.0"]=true;ui.op["exp:gamerules"]=true;renderEditor();return}
  if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.rally)rallyEnd("tried again",true);goScreen("main",{stop:"closed"});renderPhone(false);rallyStart("the Editor's Try")},true);
rowDemos(function(key){var g=gameOfKey(key);if(g&&g.kind==="rally"||/^D\.wall\.questions\./.test(key))return{wall:true,wait:0,act:function(){if(ui.rally)rallyEnd("demo",true);goScreen("main",{stop:"closed"});renderPhone(false);rallyStart("the Editor's demo")},ring:".rl-card|#camera"}});
