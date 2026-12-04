/* The guide as a person: the introduction, a quiz's wait, pause and resume, the step placed above the panel; the phone takes the window's height. */
D.guide.intro="first";D.guide.insist=2;D.guide.insistAfter=5;D.guide.onScroll="follow";
/* the demo point's words after the visitor's action (a Request done, the quiz answered): what was just revealed */
(function(){var a={g6:T("That's it: the palace before 1755, and the open square that took its place.","É isso: o palácio antes de 1755 e a praça aberta que ficou no seu lugar."),g9:T("It was Manuel the First, around 1500.","Foi D. Manuel I, por volta de 1500.")};
  D.tour.guideSteps.forEach(function(s){if(a[s.id])s.after=a[s.id]})})();
function pointName(){var h=document.querySelector("#scr .hero h2");return h?h.textContent:""}

/* ----- the page: nothing above or below the phone (its frame is scaled to the window: screen/device.js) ----- */

/* ----- pause and resume: the tour stops and goes on; its voice is the voice service's (services/voice.js: an audio pauses and plays on,
   the device voice stops at its word and speaks on from it). pauseTour and resumeTour: a feature may answer for them (the latest first) ----- */
function pauseTour(){if(firstAnswer("pauseTour.answer")===undefined)pauseNow()}
/* round V1e: outside a tour the same pause holds the guide's line said now (an answer, a remark: services/voice.js voiceTalking) */
on("say.before",function(){if(!G.on)G.paused=false});
function pauseNow(){if(!G.on){if(!voiceTalking())return;G.paused=true;voicePause();emit("guide.paused",true);return}G.paused=true;voicePause();renderGuide()}
function resumeTour(){if(firstAnswer("resumeTour.answer")!==undefined)return;if(!G.on){if(!G.paused)return;G.paused=false;voiceResume();emit("guide.paused",false);return}G.paused=false;G.askOpen=false;
  if(voiceResume()){renderGuide();return}
  if(!G.utter&&!G.timer&&!G.waiting)runStep();renderGuide()}

/* ----- the introduction: on the first tour (or every tour), Azu walks in and says who it is and how to ask ----- */
on("runStep.before",function(){if(G.introPending&&G.i===0){G.introPending=false;D.tour.guideSteps.splice(0,0,introStep());G.introNow=true}
  G.quizDone=false;clearTimeout(G.quizT)});
on("runStep.after",function(){
  var st=D.tour.guideSteps[G.i];if(st&&st.act==="intro"){var m=ph.querySelector(".mascot");if(m&&motionOf("mascot")==="play"){m.classList.add("enter");setTimeout(function(){m.classList.remove("enter")},1400)}}
  G.placedStep=-1;G.stepAt=performance.now();placeStep(st)});
on("startTour.before",function(from){G.introPending=!from&&!ui.howSaved&&(D.guide.intro==="every"||(D.guide.intro==="first"&&!P.introSeen));if(G.introPending)P.introSeen=true});

/* ----- the block being told, placed where the guide panel never covers it: a short block at a third of the free height, a tall one near the top ----- */
/* round 16b (the Architect: at Mini the panel covered the hero's line and its Start button while the teaser played): at the hero (the
   teaser, the end) the words told are the hero's own, its eyebrow, title and line (heroWords); the card scrolls just enough to put them
   12 px above the panel and the bubble (the picture moves up with them; back to the top when there is room), never under the notch. While
   a tour plays the hero's Start button and Listen hide (#ph.touring, person.css): the tour is already playing and the panel holds its
   controls, so one focal point, the guide; moved, it would be a second Start beside the panel's Pause. Unity: the same offset on the
   card's ScrollView (the hero is its first child), the hero's action row hidden while the tour plays */
function heroWords(){var h=scr.querySelector(".hero"),r=null;if(!h)return null;h.querySelectorAll(".w > small,.w h2,.w > p").forEach(function(e){if(!e.getClientRects().length||!/\S/.test(e.textContent))return;var q=e.getBoundingClientRect();r=r?{top:Math.min(r.top,q.top),bottom:Math.max(r.bottom,q.bottom),height:0}:{top:q.top,bottom:q.bottom,height:0}});if(r)r.height=r.bottom-r.top;return r}
on("renderGuide.after",function(){ph.classList.toggle("touring",!!G.on)});
function placeStep(st){if(G.keepScroll||!st||st.act==="intro")return;var el=stepEl(st);if(!el)return;setTimeout(function(){if(!el.isConnected||!G.on)return;var f=freeHeight(),r=el.getBoundingClientRect();G.placedTop=null;var avail=f.bottom-f.top,q=ph.getBoundingClientRect().height/ph.offsetHeight;
    var want=r.height<=avail*.45?f.top+(avail-r.height)/3:f.top+16,dy=(r.top-want);
    if(st.ref==="hero"){var hw=heroWords();dy=hw?Math.min(hw.bottom-(f.bottom-12*q),hw.top-(f.top+56*q)):-scr.scrollTop*q;dy=Math.max(dy,-scr.scrollTop*q);/* round 19: while a game's card shows at the hero (its chips come and go), the hero's words only ever rise: no back and forth */if(ph.querySelector(".gdbeat:not(.bt-away)"))dy=Math.max(dy,0)}
    if(Math.abs(dy)>4){G.autoScrollTill=performance.now()+900;tourScroll(scr.scrollTop+dy/q)}},60)}
/* round 15: the block stays clear when it ends up under the guide mid-step: the panel opened to Open, Azu's bubble with its next line or
   an ask, the ✦ growing into the panel as a tour starts or resumes at a step (placed during the growth), the card's layout settling after
   the placing; round 15b: a tour's block (in the card's scroll, the card at Full, playing; not How to use the card's marks) wholly off the screen while the visitor has not scrolled since the step began (the guide's own
   smooth scroll cut short, by a redraw of the phone in place, before it landed: Azu then pointed at nothing, from where words were).
   Placed again (at most 3 times a step) only while the scroll is where the guide put it: once the visitor scrolls, their
   scroll rules (Keeps going / Pauses) and nothing here; never at Full (the panel is then the whole text). Asked by guide/dock.js's 150 ms loop. Unity: the same check on the panel's and the
   bubble's geometryChanged, then the ScrollView's scrollOffset tween */
function keepStepClear(){if(!G.on||G.keepScroll||ui.dockH==="full"||performance.now()<(G.autoScrollTill||0))return;var st=D.tour.guideSteps[G.i],el=st&&st.act!=="intro"&&stepEl(st);if(!el)return;
  var top=Math.round(scr.scrollTop);if(G.placedStep!==G.i){G.placedStep=G.i;G.placeTries=0;G.placedTop=null}if(G.placedTop==null)G.placedTop=top;if(top!==G.placedTop)return;
  var f=freeHeight(),r=st.ref==="hero"&&heroWords()||el.getBoundingClientRect(),sb=scr.getBoundingClientRect(),gone=!ui.howSaved&&!G.paused&&ui.stop==="full"&&scr.contains(el)&&(r.top>=sb.bottom||r.bottom<=sb.top)&&!(G.userScrollAt>(G.stepAt||0));
  if((r.bottom>f.bottom+1&&r.top<sb.bottom||gone)&&G.placeTries<3){G.placeTries++;G.placedTop=null;placeStep(st)}}

/* ----- a scroll by the visitor: the guide keeps talking; if its block leaves the screen, it moves on to the block now in view
   (with none in view it pauses the line where it is, whatever voice speaks it, and Resume plays on) ----- */
ph.addEventListener("wheel",function(){G.userScrollAt=performance.now()},{capture:true,passive:true});
ph.addEventListener("touchmove",function(){G.userScrollAt=performance.now()},{capture:true,passive:true});
on("pauseTour.answer",function(){if(D.guide.onScroll==="follow"&&G.userScrollAt&&performance.now()-G.userScrollAt<60&&!G.explicitPause)return true});
setInterval(function(){if(!G.on||G.paused||G.askOpen||G.moment||D.guide.onScroll!=="follow")return;var st=D.tour.guideSteps[G.i];if(!st||st.act==="intro"||st.act==="end")return;
  if(!G.userScrollAt||performance.now()-G.userScrollAt>1500||performance.now()<(G.autoScrollTill||0))return;
  var el=stepEl(st);if(!el)return;var f=freeHeight(),r=el.getBoundingClientRect();if(r.bottom>f.top+8&&r.top<f.bottom-8){G.goneSince=0;return}
  if(!G.goneSince){G.goneSince=performance.now();return}if(performance.now()-G.goneSince<700)return;G.goneSince=0;
  /* the step whose block is now most in view */
  var best=-1,bv=0;D.tour.guideSteps.forEach(function(s,j){if(j===G.i||s.act==="intro"||s.act==="end"||s.view!==ui.view)return;var e=stepEl(s);if(!e)return;var q=e.getBoundingClientRect(),v=Math.max(0,Math.min(q.bottom,f.bottom)-Math.max(q.top,f.top));if(v>bv){bv=v;best=j}});
  if(best<0&&!G.waiting){pauseNow();return}
  stopSpeech();G.waiting=false;clearTimeout(G.quizT);
  if(best<0){pauseNow();return}
  G.i=best;var t=TXT("guide_moving_on");renderGuide(t);say(t,function(k){markWord(k,null)},function(){if(G.on&&!G.paused){G.noPlace=true;runStepNoScroll()}})},300);
function runStepNoScroll(){var k=G.keepScroll;G.keepScroll=true;try{runStep()}finally{G.keepScroll=k}}
/* the explicit pause button is always a pause */
ph.addEventListener("click",function(e){var b=e.target.closest('[data-g="pause"]');if(b){G.explicitPause=true;setTimeout(function(){G.explicitPause=false},0)}},true);

/* ----- a quiz's wait (call 100 d: one way to ask the visitor is a step's Kind; the quiz stays the visitor's own). A step of Kind Quiz
   (Places › the POI › Guide script) says the block's own question and waits for the visitor's own answer: the guide's hand never answers
   it (guide/demo-hand.js shows no quiz in use) and no Request ladder plays. While it waits: the hint chip at the quiz (Quiz hint), "Your
   turn…" under the captions, and Insists times a new line (Waits seconds apart), then "No problem. Let's keep going." and the tour goes
   on: it never blocks. Answered at any moment, even while the guide still asks: the guide stops, celebrates a right answer
   (mascot/expression.js azCelebrate) and says the step's After words, else "Nicely done.". The state: the tour's G.waiting, G.quizDone,
   G.quizT (the next ask). Unity: GuideStep.kind Quiz; a QuizWait coroutine on the tour runner, its hint a UI Toolkit label ----- */
function quizStep(st){return!!st&&st.kind==="quiz"}
var quizN={};
/* the hint chip under the quiz's top (Quiz hint: D.guide.coach) */
function quizHint(el){var c=document.createElement("div");c.className="gcoach";c.innerHTML="&#9758; "+TXH("guide_coach_answer");
  var r=el.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;c.style.top=((r.top-p.top)/k+30)+"px";ph.appendChild(c)}
on("runStep.after",function(){var st=G.on&&D.tour.guideSteps[G.i],el=st&&stepEl(st);if(quizStep(st)&&D.guide.coach&&el)quizHint(el)});
/* the question said: the step waits for the answer (answered during the line, it is already going on) */
on("tourStep.hold",function(st){if(!quizStep(st))return;if(G.quizDone)return true;G.waiting=true;quizN[st.id]=0;renderGuide(stepText(st));quizAskLater(st);return true});
function quizAskLater(st){clearTimeout(G.quizT);G.quizT=setTimeout(function(){if(!G.on||!G.waiting||G.quizDone||D.tour.guideSteps[G.i]!==st)return;if(G.paused){quizAskLater(st);return}
  var n=quizN[st.id]=(quizN[st.id]||0)+1,last=n>D.guide.insist,t=last?TXT("guide_try_moveon"):TXT("guide_nudge_answer_"+Math.min(2,n));renderGuide(t);
  var m=ph.querySelector(".mascot");if(m&&!last){m.classList.remove("r-jump");void m.offsetWidth;m.classList.add("r-jump");setTimeout(function(){m.classList.remove("r-jump")},700)}
  say(t,function(k){markWord(k,null)},function(){if(!G.on||!G.waiting||G.quizDone||D.tour.guideSteps[G.i]!==st)return;if(last){G.waiting=false;tourNextLater(500)}else quizAskLater(st)})},D.guide.insistAfter*1000)}
/* the visitor's own answer (a real tap: the guide's hand never answers a quiz); the block's own handler marks it (card/blocks.js) */
ph.addEventListener("click",function(e){var a=e.target.closest&&e.target.closest(".kq [data-kqa]");if(!a||!G.on||G.handAct||G.quizDone)return;var st=D.tour.guideSteps[G.i];if(!quizStep(st)||!stepEl(st)||!stepEl(st).contains(a))return;
  G.quizDone=true;clearTimeout(G.quizT);var right=!!a.dataset.ok;stopSpeech();G.waiting=false;setTimeout(function(){quizAfter(st,right)},350)},true);
function quizAfter(st,right){if(!G.on||D.tour.guideSteps[G.i]!==st)return;if(right)azCelebrate("the tour's quiz: a right answer");
  var t=st.after&&L(st.after)?L(st.after):TXT("guide_after_answer");renderGuide(t);say(t,function(k){markWord(k,null)},function(){if(G.on&&!G.paused&&D.tour.guideSteps[G.i]===st)tourNextLater(700)})}
on("gstep.line",function(h,st){return quizStep(st)?h+" "+badge("","QUIZ")+' <span class="uses">· waits for the answer</span>':h});

/* Editor: A quiz's wait gets Quiz hint, Insists and Waits; the tour gets What a scroll does; the mascot gets the Introduction; the Guide
   script gets a Request's or a Quiz's After words */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7coach",row("Quiz hint",pseg("D.guide.coach",["true","false"],["Shown","Hidden"]),"At a step of Kind Quiz, a small chip at the quiz (“Tap an answer”) while the guide waits for the visitor's answer.")+
    row("Insists",pseg("D.guide.insist",["0","1","2"],["Never","Once","Twice"]),"At a step of Kind Quiz, when the visitor has not answered yet, the guide asks again, each time with new words, then says it is fine and moves on. It never blocks the tour, and the guide's hand never answers: the quiz is the visitor's own. Answered at any moment, even while the guide is still asking, it carries on at once (a right answer: the mascot celebrates) and says the step's After words.")+
    row("Waits",pslider("D.guide.insistAfter",3,12,1),"Seconds before each new ask.",true));
  addRows(d,"s7focus",row("When the visitor scrolls",pseg("D.guide.onScroll",["follow","pause"],["Keeps going","Pauses"]),"Keeps going: the guide talks on while its block is on the screen; when the block leaves it, the guide says “Moving on” and tells the block now in view (or pauses when none is). Pauses: any scroll pauses and offers Resume."),"Try");
  addRows(d,"s7mascot",row("Introduction",pseg("D.guide.intro",["first","every","off"],["First tour","Every tour","Off"]),"The mascot walks in and says who it is and how to ask, before the first step."));
  return d.innerHTML});
/* a Request's or a Quiz's After the gesture, in its foldout (Places › the POI › Guide script, guide/tour.js gstepFo) */
on("gstep.words",function(h,st){if(st.kind!=="request"&&st.kind!=="quiz")return h;var a=st.after||{},flip=st.kind==="request"&&(st.request||{}).on==="flip";
  return h+row("After the gesture",kWords(a,function(l){return'data-gafter="'+st.id+'|'+l+'" placeholder="'+(flip?"(reads the card’s back)":st.kind==="quiz"?esc(TXT("guide_after_answer")):"")+'"'},{rows:2,kind:"optional"}),"What the guide says once the visitor has done it (or the guide's hand has shown it): what was revealed. Empty: a flip card's back is read in place; a quiz says “"+esc(TXT("guide_after_answer"))+"”.")});
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.gafter)return;e.stopImmediatePropagation();var q=t.dataset.gafter.split("|"),st=byId(ui.fullSteps||D.tour.guideSteps,q[0]);st.after=st.after||{};kWordSet(st.after,q[1],t.value)},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(intro|insist|insistAfter|onScroll|"));
/* each row's demo: a quiz's wait at the tour's quiz; a scroll by the visitor; Azu's introduction */
rowDemos({"D.guide.insist":{tour:"g9",ring:".gcoach|.gfocus"},"D.guide.insistAfter":{tour:"g9",ring:".gcoach|.gfocus"},
  "D.guide.onScroll":{tour:"g1",act:function(){G.userScrollAt=performance.now();scr.dispatchEvent(new WheelEvent("wheel",{deltaY:300,bubbles:true}));scr.scrollTop+=360},ringAfter:1200,ring:".gdock|.gresume"},
  "D.guide.intro":{tour:true,intro:true,ring:".mascot"}});
/* the voice registry (services/voice-coverage.js): Moving on, and a quiz's asks and after-words */
on("voice.lines",function(R){R.add("guide/person","When the visitor scrolls · "+(TXP.guide_moving_on||"guide_moving_on"),R.tx("guide_moving_on"));["guide_nudge_answer_1","guide_nudge_answer_2","guide_try_moveon","guide_after_answer"].forEach(function(k){R.add("guide/person","A quiz's wait · "+(TXP[k]||k),R.tx(k))})});
