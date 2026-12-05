/* The tour's Stop and Previous: Stop with its Undo toast (or Ask first) and the resume point (the step and the sentence); Previous replays the sentence being said.
   Round 17b (the developer, 2026-11-12): the toast offers the one way back into a stopped tour (guide/saved-place.js's svOffer): "Continue the
   tour (step 5 of 13)", back to the step and the sentence, and "Start again", the same words as the ✦ menu, the hero and the invitation. */
/* round V7f1 (the V1f4 mockup): Ask first is the default; the Undo toast an option */
D.guide.stopUndo="ask";G.resumeAt=null;G.stopFrom=null;
/* ----- the resume point: where the visitor's Stop left the tour, the step and the first word of the sentence being said, for its point. It
   is kept after the toast is gone (the ✦ menu, the hero and the invitation offer Continue the tour) until the tour is continued, reaches
   its end or starts again from its start ----- */
function keepResume(){var st=D.tour.guideSteps[G.i];if(!G.on||!st||st.act==="end"){G.resumeAt=null;return null}var intro=st.act==="intro"||st.act==="recap",nx=intro?D.tour.guideSteps[G.i+1]:st;
  return G.resumeAt={id:(nx||st).id,k:intro||!(G.hl&&G.hl.k>=0)?0:sentenceStart(G.hl.k),title:stepTitle(nx||st),poi:ui.m&&ui.m.poi||"painting"}}
function resumeTourAt(pt){pt=pt||G.resumeAt;if(!pt)return;G.resumeAt=null;hideStopUi();if(G.on)stopTour();G.startWord=pt.k||0;startTour({id:pt.id})}
/* the step's line, said again from the kept sentence (services/voice.js's voiceSeek: an audio seeks, the device voice speaks from the word) */
on("say.after",function(){if(!G.startWord)return;var k=G.startWord;G.startWord=0;voiceSeek(k)});
on("runStep.after",function(){var st=D.tour.guideSteps[G.i];if(st&&st.act==="end")G.resumeAt=null});
/* ----- Stop: no question by default; the tour stops and a toast offers Continue the tour (step N of M) and Start again for 5 s (round 17b:
   the one offer's words). Ask first: the tour pauses and asks ----- */
/* P3.4a2: both are the Message (components/messages.js): the question a toast with its two answers (role alertdialog); the stopped toast its
   words, Continue the main button the full row under them, then one quiet line (Start again · What next?) */
/* round V7f1: the question is a small sheet over the Mini (or the panel's foot): Continue the visit · Stop, the visit going on first */
function stopUiHtml(kind){if(kind==="ask")return compHtml("message",{form:"toast",text:TXT("guide_stop_ask"),role:"alertdialog",hook:"gstopask",attrs:' aria-label="'+TXH("guide_stop_ask")+'"',
    actions:[{label:TXT("guide_stop_no"),kind:"tonal",size:"s",attrs:' data-gstop="no"'},{label:TXT("guide_stop_yes"),kind:"main",size:"s",attrs:' data-gstop="yes"'}]});
  /* a route's stop stopped (round P10.1): the route's own offer, "Continue the tour (stop 2 of 4)" (stopToast.offer: world/route-resume.js) */
  var ro=firstAnswer("stopToast.offer"),of=ro||svOffer()||{n:G.i+1,of:Math.max(1,svTour().length)};
  /* round 17c (the developer): under the gold Continue, one quiet line: Start again and What next? (the tour's end panel, paused: guide/tour-end.js) */
  return compHtml("message",{form:"toast",stack:true,text:TXT("guide_stopped"),role:"status",hook:"gtoast gtsv",attrs:' aria-label="'+TXH("guide_stopped")+'"',
    actions:[{label:ro?ro.label:svLabel(of),kind:"main",size:"s",width:"full",hook:"gtcont",attrs:' data-gstop="resume"'}],
    quiet:[{label:TXT("sv_again"),kind:"soft",size:"s",hook:"gtagain",attrs:' data-gstop="again"'}].concat(typeof teOpenPaused==="function"&&D.guide.teOn?[{label:TXT("te_title"),kind:"soft",size:"s",hook:"gtnext",attrs:' data-gstop="next"'}]:[])})}
function hideStopUi(){clearTimeout(G.toastT);ph.classList.remove("stop-asking");ph.querySelectorAll(".gtoast,.gstopask").forEach(function(x){x.remove()})}
/* above whatever is at the foot of the phone: the dock, the guide's button, the Navigation Bar */
/* the message's Place option (Toasts appear: at the bottom, at the top): at the top it sits under the card's top bar (F17) */
function placeStopUi(d){var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,top=ph.offsetHeight-12;
  if(compOpt("message","place")==="top"){var sb=scr.getBoundingClientRect();d.style.bottom="auto";d.style.top=Math.round((sb.top-pr.top)/q)+"px";d.classList.add("gt-top");return}
  /* only what stands under the message lifts it (round V1: a landscape phone's ✦ sits in the rail at the trailing edge, beside the message, and
     lifted it over the notices under the search) */
  var dr=d.getBoundingClientRect();
  /* round V7f1: the Mini too (the question sits just above it; it stays until answered) */
  [ph.querySelector(".gdock"),ph.querySelector(".gbtn-wrap"),ph.querySelector(".gbubble"),ph.querySelector(".cmini"),document.getElementById("navbar")].forEach(function(e){if(!e||getComputedStyle(e).display==="none")return;var r=e.getBoundingClientRect();if(r.height&&r.top>pr.top+pr.height/2&&r.left<dr.right&&r.right>dr.left)top=Math.min(top,(r.top-pr.top)/q)});
  d.style.bottom=Math.round(ph.offsetHeight-top+10)+"px"}
function stopUi(kind){hideStopUi();var w=document.createElement("div");w.innerHTML=stopUiHtml(kind);var d=w.firstChild;ph.appendChild(d);placeStopUi(d);if(kind!=="ask")G.toastT=setTimeout(hideStopUi,5000);
  else{ph.classList.add("stop-asking");fxPlay(d,fxResolve("enter_panel"))}return d}
/* round V7f1: X on the Mini while the tour plays: Ask first pauses and asks (the Mini stays until it is answered); the toast stops at once */
on("miniClose.answer",function(){if(!G.on||D.guide.stopUndo!=="ask")return;G.stopFrom="mini";G.explicitPause=true;pauseTour();G.explicitPause=false;stopUi("ask");return true});
/* Stop answered from the Mini: the card goes with the tour (closed, or off the wall) */
function stopFromMini(){if(G.stopFrom!=="mini")return;G.stopFrom=null;if(typeof mpopHide==="function")mpopHide();if(typeof cwOn==="function"&&cwOn())cwOff();sheetTo("closed");renderPhone(false)}
on("stopTap.answer",function(){if(!G.on)return;if(D.guide.stopUndo==="ask"){G.explicitPause=true;pauseTour();G.explicitPause=false;stopUi("ask");return true}
  keepResume();stopTour();stopUi("toast");return true});
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gstop]");if(!t)return;e.stopPropagation();var k=t.dataset.gstop;
  if(k==="resume"){if(firstAnswer("stopToast.continue")===true){hideStopUi();return}svContinue();return}if(k==="again"){hideStopUi();if(firstAnswer("stopToast.again")===true)return;startTour();return}if(k==="next"){hideStopUi();teOpenPaused();return}hideStopUi();if(k==="yes"){keepResume();stopTour();stopFromMini()}else if(k==="no"){G.stopFrom=null;resumeTour();if(typeof miniPaint==="function")miniPaint()}},true);
/* a start from the start (not a demo's tour) is Start again: this visit's place goes (round 17b; the next visit's: guide/saved-place.js) */
on("startTour.before",function(from){hideStopUi();if(!from&&!(G.demoTour||G.atForce||ui.howSaved))G.resumeAt=null});
/* ----- Previous: mid-sentence it says the sentence again from its first word; a second tap within 2 s goes to the step before ----- */
function replaySentence(k){var s=sentenceStart(k);G.paused=false;G.askOpen=false;if(!voiceSeek(s))return false;
  if(G.recAudio){G.recAudio.muted=!!P.guide.mute;G.recAudio.play().catch(function(){})}renderGuide();return true}
on("prevTap.answer",function(){if(!G.on)return;var now=performance.now(),k=G.hl&&G.hl.k,speaking=G.utter||G.timer||G.recAudio||(G.paused&&voiceHeld());
  if(!speaking||!(k>=0)||!(G.words||[]).length||now-(G.prevAt||0)<2000){G.prevAt=0;return}
  G.prevAt=now;if(replaySentence(k))return true;G.prevAt=0});
/* the stop's look reaches the phone's signature (the toast or the question) */
on("modelSig.sig",function(h){return sigWant(/D\.guide\.stopUndo/)?h+"#stop:"+stopUiHtml(D.guide.stopUndo):h});

/* Editor: Guide tab > Guide panel gets Stop */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7dock",row("Stop",pseg("D.guide.stopUndo",["ask","toast"],["Ask first","Undo toast"]),"Ask first (the default): X on the Mini, or Stop, pauses the guide and a small sheet asks “Stop the visit?” (Continue the visit / Stop); the Mini stays until it is answered; with the guide silent X closes at once. Undo toast: Stop ends the tour at once, with no question, and a toast says “Tour stopped” with “Continue the tour (step 5 of 13)” and “Start again” for 5 s; Continue goes back to the step and the sentence it stopped at. The place is kept after the toast is gone: the ✦ menu, the hero and the invitation offer the same (Ways in › Continue the tour). Previous, mid-sentence, says the sentence again; a second tap within 2 s goes to the step before."),"The mascot's own words");
  return d.innerHTML});
/* the row's demo: Stop pressed mid-sentence at Mini: the toast, or the question */
rowDemos({"D.guide.stopUndo":{tour:"g5",dock:"mini",act:function(){var b=ph.querySelector('.gd-mini [data-g="stop"]')||ph.querySelector('.gd-ctl [data-g="stop"]');if(b)b.click()},ring:".gtoast|.gstopask"}});

/* ----- the speed chip, the visitor's own: the speeds of the author's AudioSpeedRule preset in turn (services/voice.js: Wide 0.5× ·
   0.75× · 1× · 1.25× · 1.5× · 2×; the same list as Settings), its first value the author's Speed; the voice follows at once (voiceSpeed:
   an audio's playbackRate, the device voice spoken again from its word). Unity: AudioSpeedRule.Next, AudioSource.pitch ----- */
function setGuideSpeed(v){P.guide.speed=v;emit("profileChanged","guide.speed");voiceSpeed(v);
  ph.querySelectorAll(".gd-speed").forEach(function(b){b.textContent=spd(v)+"×";b.setAttribute("aria-label",fmt(TXT("dock_speed"),spd(v)))});dkTick()}
ph.addEventListener("click",function(e){var b=e.target.closest('[data-g="speed"]');if(!b)return;e.stopPropagation();setGuideSpeed(speedNext(voiceSpeeds(),guideSpeed()))},true);
/* ----- round 21 (the developer, 2026-11-13: "back 10 seconds and forward 10 seconds buttons, both in the minimal panel and in the big
   one; in the minimal one maybe only the back 10 seconds"): 10 s back or on along the tour's own timeline (the steps' lengths summed,
   guide/dock.js's dkTimes), across steps. Within the step said now the voice goes to the word at that time (a recorded line by its word
   times; the device voice speaks again from that word); paused, it lands there and stays paused. In another step, that step starts from
   that word (as a seek on the bar does). The time shows where it landed. Unity: the seek on the tour timeline (the sum of the steps'
   clip lengths), AudioSource.time set to the word's start, the device TTS spoken from the word ----- */
var SKIP_S=10;
/* the step and the word at a time of the tour (s from its start) */
function seekLand(sec){var T=dkTimes(),t=Math.max(0,Math.min(T.tot-.05,sec)),j=0;for(var i=0;i<T.stops.length;i++)if(T.stops[i].at<=t+1e-6)j=i;
  var c=T.stops[j],o=Math.max(0,t-c.at),text=stepText(D.tour.guideSteps[j]),n=(text.match(/\S+/g)||[]).length,sp=guideSpeed(),r=typeof recFile==="function"?recFile(text):null,w=r&&r.file&&r.file.words,k=0;
  if(w&&w.length){for(var q=0;q<w.length;q++)if(w[q][0]/sp<=o)k=q}else k=Math.floor(o/(60/(170*sp)));
  return{j:j,k:Math.max(0,Math.min(Math.max(0,n-1),k)),t:t}}
function seekBy(d){if(!G.on)return null;var T=dkTimes(),from=dkElapsed(T),L=seekLand(from+d),st=D.tour.guideSteps[G.i];G.seekedTo={j:L.j,k:L.k,by:d,t:L.t,from:from};
  var here=L.j===G.i&&st&&voiceSaying(stepText(st))&&!!(G.recAudio||G.utter||G.timer||voiceHeld()||G.voiceWait||G.paused);
  if(here&&G.paused){if(G.recAudio&&G.recWords){var w=G.recWords[L.k];G.recAudio.currentTime=w?w[0]:0}else voiceHeldAt(L.k);if(G.hl){G.hl.k=L.k;G.hl.p=L.k;G.hl.at=performance.now()}}
  else if(here){hideStopUi();if(!voiceSeek(L.k))here=false;else if(G.hl&&!G.recAudio){G.hl.k=L.k;G.hl.p=L.k}}
  if(!here){hideStopUi();stopSpeech();G.paused=false;G.waiting=false;G.askOpen=false;G.startWord=L.k;if(ui.dockH==="full")ui.dockH="peek";G.i=L.j;runStep()}
  dkTick();return L}
ph.addEventListener("click",function(e){var b=e.target.closest('[data-g="back10"],[data-g="fwd10"]');if(!b||!G.on)return;e.stopPropagation();seekBy(b.dataset.g==="back10"?-SKIP_S:SKIP_S)},true);
/* ----- round 11: the progress bar seeks. A drag (its hit area 44 px high) or a tap: the stop under the finger, and within it the sentence
   at that place (its share of the stop's words); the knob and the time follow the finger, the voice goes there on release. Keys: ← → the
   stop before / after. Unity: a PointerDown / Move / Up manipulator on the bar's element (CapturePointer), the same rule ----- */
function seekAt(sk,x){var best=null;sk.querySelectorAll("[data-gseg]").forEach(function(s){var r=s.getBoundingClientRect();if(!best||x>=r.left)best={j:+s.dataset.gseg,r:r}});if(!best)return{j:G.i,f:0};
  return{j:best.j,f:Math.max(0,Math.min(.999,(x-best.r.left)/Math.max(1,best.r.width)))}}
function seekShow(d){var sk=d.sk.isConnected?d.sk:ph.querySelector(".gd-seek");if(!sk)return;d.sk=sk;dkKnob(sk,d.j,d.f);var T=dkTimes(),c=T.stops[d.j],el=c?c.at+d.f*(c.len-.7):0;
  ph.querySelectorAll(".gdock .gd-time").forEach(function(t){var k=t.dataset.t;t.textContent=k==="both"?mmss(el)+" / "+mmss(T.tot):k==="el"?mmss(el):k==="rem"?"-"+mmss(T.tot-el):mmss(T.tot)})}
/* to stop j, at the first word of the sentence at share f of its words */
function seekTo(j,f){var st=D.tour.guideSteps[j];if(!st||!G.on)return;var ws=stepText(st).match(/\S+/g)||[],k=Math.min(ws.length-1,Math.floor(f*ws.length)),s=0;for(var i=0;i<k;i++)if(/[.!?…]["”»)]*$/.test(ws[i]))s=i+1;
  G.seekedTo={j:j,k:s};hideStopUi();stopSpeech();G.paused=false;G.waiting=false;G.askOpen=false;G.startWord=s;if(ui.dockH==="full")ui.dockH="peek";G.i=j;runStep()}
ph.addEventListener("pointerdown",function(e){var sk=e.target.closest(".gdock .gd-seek");if(!sk)return;e.preventDefault();e.stopPropagation();try{sk.setPointerCapture(e.pointerId)}catch(x){}
  G.seekDrag=Object.assign({id:e.pointerId,sk:sk},seekAt(sk,e.clientX));sk.classList.add("dragging");seekShow(G.seekDrag)},true);
ph.addEventListener("pointermove",function(e){var d=G.seekDrag;if(!d||e.pointerId!==d.id)return;e.stopPropagation();if(!d.sk.isConnected)d.sk=ph.querySelector(".gd-seek")||d.sk;Object.assign(d,seekAt(d.sk,e.clientX));seekShow(d)},true);
["pointerup","pointercancel"].forEach(function(t){ph.addEventListener(t,function(e){var d=G.seekDrag;if(!d||e.pointerId!==d.id)return;G.seekDrag=null;e.stopPropagation();d.sk.classList.remove("dragging");if(t==="pointerup")seekTo(d.j,d.f)},true)});
ph.addEventListener("keydown",function(e){var sk=e.target.closest&&e.target.closest(".gd-seek");if(!sk||!G.on)return;var j=e.key==="ArrowRight"?G.i+1:e.key==="ArrowLeft"?G.i-1:e.key==="Home"?0:e.key==="End"?D.tour.guideSteps.length-1:null;
  if(j==null||j<0||j>=D.tour.guideSteps.length)return;e.preventDefault();seekTo(j,0);setTimeout(function(){var n=ph.querySelector(".gd-seek");if(n)n.focus({preventScroll:true})},0)},true);
