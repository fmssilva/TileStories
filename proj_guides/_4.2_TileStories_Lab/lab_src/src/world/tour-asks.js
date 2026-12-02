/* The in-tour asks (round P10.7g, call 145 a; study _4.7 v1 §5 T1, §6.7: configure during the tour, a principle for every domain): every
   setting starts on its default, and Azu asks one setting at a moment the visitor already pauses at, when its use is in front of them
   ("Sorry to interrupt: shall we do a little quiz now and then, to keep us sharp?"); the answer is the setting itself, saved where Settings
   saves it. Each ask is declared beside its config (TOUR_ASKS), so a new domain adds its ask by declaring one row:
   - interests (App › 1.3 › Onboarding › Where to ask: In the tour): the end of the first place heard to its end, from the visit's 3rd minute;
   - the quiz along the tour (Experiences › 6.2 › the rally › Ask in the tour): the second stop's end of the visit's first route, while
     the rally may play along it (the author's Along a route is the most the visitor may turn on; P.prefs.rallyAlong is Off until asked);
   - exploring together (App › 1.3 › Onboarding › Where to ask): the first game's start (prompted by the visitor's own action: not
     paced, not counted); the family roles' offer follows a Yes;
   - captions (Guide › the voice's Captions › Ask when the sound is off): after a voiced line while the phone's sound is off (the Lab's
     stand-in: the preview bar's Sound off).
   The unprompted asks share the one pace of Azu's offers (world/suggest-plan.js offerPace: one every 4 minutes, never two at once, an
   ask first, at most three a visit, nothing near a Solemn scene); each comes once a visit; Not now or silence (the toast folds after 8 s)
   keeps the default; an answer is never asked again (P.asksDone, cleared by Settings › The guide › Show me tips and questions again).
   Unity (PROPOSED): InTourAskRule over AskRule declarations, writing the visitor's own setting in VisitorProfile like Settings. */
D.wall.games.forEach(function(g){if(g.kind==="rally")g.askTour=true});
D.guide.askCaptions=true;
P.asksDone={};
LAB.soundOff=false;
["ask_interests","ask_surprise","ask_quiz","ask_quiz_yes","ask_quiz_no","ask_together","ask_captions","ask_captions_yes","ask_captions_no"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.askCaptions|D\\.wall\\.games\\.\\d+\\.askTour|"));
/* the asks: id, name, the setting it writes (config), when it comes (moment, in words for the Editor), its line, its answers ([value, word];
   the interests' are the wall's), may (the author lets it ask, and the visitor has not set it), set (the answer written), prompted (not
   paced) */
var TOUR_ASKS=[
  {id:"interests",name:"Interests",config:"P.profile.interests",node:"App › 1.3 › Onboarding",moment:"heard:1",when:"the end of the first place heard, from the visit's 3rd minute",line:"ask_interests",
    answers:function(){return askTopInterests().map(function(t){return[t.id,null,L(t.name)]}).concat([["surprise","ask_surprise"]])},
    may:function(){return D.app.onboarding.askInterests==="tour"&&wallInterests().length>0&&!(P.profile.interests||[]).length},
    set:function(v){if(v!=="surprise")setProfile("interests",[v],"settings")}},
  {id:"quiz",name:"The quiz along the tour",config:"P.prefs.rallyAlong",node:"Experiences › 6.2 › the rally › Along a route",moment:"stopEnd:2",when:"the second stop's end of the visit's first route",line:"ask_quiz",
    answers:function(){return[["stops","ask_quiz_yes"],["off","ask_quiz_no"]]},
    may:function(){var g=rallyGame();return!!g&&g.route!=="off"&&g.askTour!==false&&rallyPlayable()&&!P.prefs.rallyAlong},
    /* the question starts at the next stop, never the one just asked at */
    set:function(v){P.prefs.rallyAlong=v;var R=ui.route;if(R&&R.i>=0&&R.stops[R.i])R.rlAt=R.stops[R.i].place;emit("profileChanged","prefs")}},
  {id:"together",name:"Exploring together",config:"P.profile.together",node:"App › 1.3 › Onboarding",moment:"gameStart",when:"the first game's start (with the visitor's own action: not counted)",line:"ask_together",prompted:true,
    answers:function(){return[["yes","fam_yes"],["no","fam_no"]]},
    may:function(){return D.app.onboarding.askTogether==="tour"&&P.profile.together==null},
    set:function(v){P.profile.together=v==="yes";emit("profileChanged","together")}},
  {id:"captions",name:"Captions",config:"P.guide.captions",node:"Guide › the voice › Captions",moment:"soundOff",when:"after a voiced line with the sound off",line:"ask_captions",
    answers:function(){return[["on","ask_captions_yes"],["off","ask_captions_no"]]},
    may:function(){return D.guide.askCaptions!==false&&!guideSetting("captions")},
    set:function(v){P.guide.captions=v==="on";emit("profileChanged","guide")}}];
function askById(id){return TOUR_ASKS.filter(function(a){return a.id===id})[0]||null}
/* the interests the wall's places carry most (their roll-ups), at most 4 (§6.7) */
function askTopInterests(){var n={};D.wall.pois.forEach(function(p){if(p.soon||!p.card)return;placeInterests(p).forEach(function(i){n[i]=(n[i]||0)+1})});
  return wallInterests().filter(function(t){return n[t.id]}).sort(function(a,b){return n[b.id]-n[a.id]}).slice(0,4)}
/* may this ask come now: the author's and the visitor's, not yet answered, not yet asked this visit */
function askMay(a){var Sm=sgMem();return!!a&&!P.asksDone[a.id]&&!Sm.asked[a.id]&&a.may()}
/* the asks due now, the pace's order: the unprompted ones due (their moment passed) */
function asksDue(){var Sm=sgMem();return TOUR_ASKS.filter(function(a){return!a.prompted&&Sm.due[a.id]&&askMay(a)})}
/* ----- the moments: each makes its ask due; the ask comes at a pause, when the pace lets it ----- */
on("tour.ending",function(){if(askMay(askById("interests")))sgMem().due.interests=true});
on("route.started",function(){sgMem().routeN++});
on("say.after",function(){if(LAB.soundOff&&askMay(askById("captions")))sgMem().due.captions=true});
/* a route's stop has ended: before any choice, an ask due (the quiz from the second stop of the visit's first route) */
on("route.ask",function(R,nx){var Sm=sgMem();if(R.state.done.length>=2&&Sm.routeN<=1&&askMay(askById("quiz")))Sm.due.quiz=true;var a=asksDue()[0];if(!a||!unpromptedMayNow("guide.ask").ok)return;
  return askShow(a,function(){if(ui.route===R&&!rtAfterStop(R))rtTourEnd()})?true:undefined});
/* a place held 12 s (the ambient offer's moment): two due at once, the ask first */
on("ask.pause",function(){var a=asksDue()[0];if(!a||!unpromptedMayNow("guide.ask").ok)return;return askShow(a)?true:undefined});
/* a free moment on the wall (nothing playing, said, open or offered): an ask due waits for one, then comes when the pace lets it */
/* the wall's own conditions over the one manager's free slot (services/unprompted.js unpromptedFree: no notice, nothing showing, no answer open, no sentence, no first pages, no welcome, no On tap) */
function askFree(){return LAB.wall==="lisbon"&&ui.view==="main"&&ui.stop==="closed"&&!ui.route&&!G.on&&!ui.wt&&!ph.querySelector(".rt-offer,.onb")&&!ui.rally&&!ui.hunt&&!ui.quest&&unpromptedFree()}
setInterval(function(){if(!askFree())return;var a=asksDue()[0];if(a&&unpromptedMayNow("guide.ask").ok)askShow(a)},1000);
/* the first game's start: exploring together (prompted), then the roles' offer (world/game-family.js) */
on("game.roles",function(go){var a=askById("together");if(!askMay(a))return;return askShow(a,function(){if(firstAnswer("game.roles",go)!==true)go()})?true:undefined});
/* ----- the ask: Azu's line and its answers on a toast (Fun its words, Expert its own); 8 s of silence keep the default ----- */
function askShow(a,then){var Sm=sgMem(),fun=audienceNow()==="fun";Sm.asked[a.id]=rtNow();delete Sm.due[a.id];if(!a.prompted)unpromptedAfter("guide.ask","shown");askHide();
  var line=TXT(a.line),ans=a.answers().map(function(x,i){return{label:x[2]||TXT(x[1]),kind:i?"soft":"main",size:"s",attrs:' data-ask="'+esc(String(x[0]))+'"'}});
  var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"dialog",hook:"rt-offer ta-ask"+(fun?" ta-ask--fun":""),attrs:' data-taid="'+a.id+'" aria-label="'+esc(line)+'"',actions:ans,
    quiet:a.id==="interests"?null:[{label:TXT("rt_not_now"),kind:"soft",size:"s",attrs:' data-ask="notnow"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);stopSpeech();say(line,function(){},function(){},{owner:"world/tour-asks"});ui.ask={id:a.id,then:then||null};clearTimeout(ui.askT);
  ui.askT=setTimeout(function(){if(ui.ask&&ui.ask.id===a.id)askAnswer(a,null)},UNPROMPTED_PACE.offer.fold_s*1000+(rtSecs(line)*1000));
  if(typeof gdLog==="function")gdLog("guide","in-tour ask · "+a.name);emit("ask.shown",a.id);return true}
function askHide(){clearTimeout(ui.askT);ph.querySelectorAll(".ta-ask").forEach(function(x){x.remove()})}
/* an answer (or silence: pick null): the setting written, the ask never again; the pace told; then the moment goes on */
function askAnswer(a,pick){var r=askOutcome({answers:a.answers()},pick),then=ui.ask&&ui.ask.then;ui.ask=null;askHide();stopSpeech();
  if(r.set){a.set(r.value);P.asksDone[a.id]=true}if(!a.prompted)unpromptedAfter("guide.ask",r.outcome);if(typeof gdLog==="function")gdLog("guide","in-tour ask · "+a.name+" · "+(r.set?r.value:r.outcome));
  emit("ask.answered",a.id,r.set?r.value:null);renderAll(true);if(then)then()}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-ask]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var t=b.closest("[data-taid]"),a=t&&askById(t.dataset.taid);if(a)askAnswer(a,b.dataset.ask)},true);
on("screenChanged",function(){if(ui.ask&&!ui.ask.then){ui.ask=null;askHide()}});
/* Settings › The guide's "Show me tips and questions again": the answered asks may come again */
on("gd.tipsAgain",function(){P.asksDone={};var Sm=sgMem();Sm.asked={}});
/* ----- Settings: Your visit › Exploring together; The guide › Quiz along the tour, Suggestions ----- */
on("settingsSlot.visit",function(h){var t=P.profile.together;return h+settingsSeg(TXT("fam_ask"),"vtogether","vtog","together",[["yes",TXT("fam_yes")],["no",TXT("fam_no")]],t===true?"yes":t===false?"no":"")});
on("settingsSlot.guide",function(h){var g=rallyGame(),v=P.prefs.rallyAlong==="stops"?"stops":"off";
  return h+(g&&g.route!=="off"?settingsSeg(TXT("settings_quiz_along"),"vquiz","vpref","rallyAlong",[["stops",TXT("settings_quiz_stops")],["off",TXT("settings_off")]],v):"")+
    settingsSeg(TXT("settings_suggest"),"vsuggest","vpref","suggest",SG_SUGGEST_PREFS.map(function(x){return[x[0],TXT(x[1])]}),sgPref())+'<small class="vsub">'+TXH("settings_suggest_line")+'</small>'});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-vtog]");if(!t||!t.closest(".vset"))return;e.stopPropagation();var v=t.dataset.vtog.split("|")[1];P.profile.together=v==="yes";emit("profileChanged","together");renderAll(true)},true);
/* ----- the Editor: each ask beside its setting ----- */
/* Experiences › 6.2 › the rally › Along a route: Ask in the tour */
on("rally.alongRows",function(h,G0){return h+row("Ask in the tour",pseg(G0+".askTour",["true","false"],["On","Off"]),"The visitor's quiz along the tour is Off until Azu asks, at "+askById("quiz").when+": “"+TXT("ask_quiz")+"” (Yes, let's · No, thanks; its words: Experiences › 6.0 › Azu's offers). Along a route above is the most the visitor may turn on. Off: never asked (the visitor may still turn it on in Settings › The guide).",true)});
/* Guide › the voice: Captions › Ask when the sound is off */
on("captions.rows",function(h){return h+row("Ask when the sound is off",pseg("D.guide.askCaptions",["true","false"],["On","Off"]),"With captions off, Azu asks once, after a voiced line while the phone's sound is off: “"+TXT("ask_captions")+"” (the Lab's stand-in: the preview bar's Sound off). Unity reads the output volume.",true)});
/* App › 1.3 › Onboarding: Where to ask (At the start · In the tour · Never) for How long, Interests, Exploring together */
var ASK_WHERE=[["start","At the start"],["tour","In the tour"],["never","Never"]];
/* the asks' list for 6.0 › Azu's offers (world/suggest-moments.js) and its demo: the quiz's ask on the wall */
rowDemos(function(key){if(/^D\.wall\.games\.\d+\.askTour$/.test(key))return{wall:true,wait:0,act:function(){askDemo("quiz")},ring:".ta-ask|.mainc"};
  if(key==="D.guide.askCaptions")return{wall:true,wait:0,act:function(){askDemo("captions")},ring:".ta-ask|.mainc"}});
function askDemo(id){if(ui.route)rtEndRoute("the Editor's demo");if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);var a=askById(id);if(a)askShow(a)}
/* ----- the Lab's stand-in for the phone's sound at 0 (LAB ONLY: Unity reads the output volume) ----- */
on("ptool.html",function(h){return h+'<button type="button" data-pt="soundoff" aria-pressed="'+LAB.soundOff+'" title="Lab only: the phone\'s sound at 0 (the captions ask)">'+(LAB.soundOff?"Sound off":"Sound on")+'</button>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="soundoff"]');if(!b)return;e.stopPropagation();e.preventDefault();LAB.soundOff=!LAB.soundOff;b.setAttribute("aria-pressed",LAB.soundOff);b.textContent=LAB.soundOff?"Sound off":"Sound on"},true);
/* ----- the voice registry: each ask's line and its spoken answers' words are not said (the answers are chips) ----- */
on("voice.lines",function(V){var O="world/tour-asks";V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";TOUR_ASKS.forEach(function(k){V.add(O,"In-tour asks · "+k.name+who,TXT(k.line))})})});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("guide.ask",{cls:"ask",kind:"ask",priority:40,pace:"offer",el:".ta-ask",name:"In-tour asks: interests, quiz, together, captions",node:"7.4",unity:"TourAskRule"});
