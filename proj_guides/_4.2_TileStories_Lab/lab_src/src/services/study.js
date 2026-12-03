/* The study's instruments (round L2e; Unity M2a: Services' session, SessionFileSink, StudySwitches; the rules: services/study-plan.js).
   - The session: a readable id (feedback/feedback.js fbStart, at the consent's yes), in Help and about, on the Preview strip, in every event.
   - The session's file: every event of the session as one JSON line (studyWrite), kept on the phone (the Lab: the browser store
     tilestories.session.<id>, the save slice "study", kept by New visitor: the study's data leaves with Export sessions, erased by id on
     request with M13); Export sessions downloads it (Unity: Android's share sheet). Without consent nothing is written, no feature off.
   - The event list v1 emitted here from the domains' own events: session start / end, a profile change, a card's close and dwell, the
     tour, the time, search used, the AR state and the frame time (Lab stand-ins), the researcher's mark, the unprompted things.
   - The researcher's tools on the Preview strip (LAB.study; Unity: the dev panel behind a gesture, developer builds only, registered in
     DevFeatureBuildGuard): Adaptive On / Off (Off: one fixed profile for all, the visitor defaults, held in Settings), the condition, Mark,
     Lock (the participant cannot change the profile or the condition), Export sessions. Recorded at the session's start. */
LAB.study={adapt:true,cond:"",lock:false,marks:0,mem:{}};
var STUDY_STORE="tilestories.session.";
var STUDY_CONDS=["","A","B"];
// The browser store, or null (blocked: the session's lines stay in memory)
function studyStore(){try{return window.localStorage}catch(e){return null}}
// The session's file: its lines (JSON)
function studyFile(id){id=id||P.fb.session;if(!id)return[];var s=studyStore(),t=null;try{t=s&&s.getItem(STUDY_STORE+id)}catch(e){}return t!=null?t.split("\n").filter(Boolean):(LAB.study.mem[id]||[])}
// Write one event as one line of the session's file
function studyWrite(e){var id=e&&e.session;if(!id)return false;var L0=studyFile(id).concat([studyLine(e)]),s=studyStore();LAB.study.mem[id]=L0;
  try{if(s)s.setItem(STUDY_STORE+id,L0.join("\n"))}catch(x){}emit("study.written",e);return true}
// The session's file as its events
function studyEvents(id){return studyFile(id).map(function(l){return JSON.parse(l)})}
// Is this profile field held (the study's lock, or Adaptive Off's fixed profile)?
function studyHeld(k){return!!LAB.study.lock||!LAB.study.adapt&&["audience","length","style"].indexOf(k)>=0}
// Adaptive On / Off: Off sets the visitor defaults and holds them
function studyAdapt(on){LAB.study.adapt=!!on;if(!on){var d=profileDefaults();["audience","length","style"].forEach(function(k){setProfile(k,d[k],"study")})}renderAll(true)}
// Export sessions: this session's file as JSON lines
function studyExport(){var id=P.fb.session;if(!id)return null;var txt=studyFile(id).join("\n")+"\n",u=URL.createObjectURL(new Blob([txt],{type:"application/x-ndjson"})),a=document.createElement("a");
  a.href=u;a.download="tilestories-session-"+id+".jsonl";document.body.appendChild(a);a.click();a.remove();setTimeout(function(){URL.revokeObjectURL(u)},4000);return txt}
// The session's start: the profile, the adaptation switch and the condition
/* (what: the profile in short; the adaptation switch and the condition ride every event's own fields, adapt and cond) */
function studyStartLog(){var r=profileNow();fbLog("start","session",[audienceNow(),r.length,r.style,langNow().lang].join("/"))}
// The session's end (New visitor, the page left): its minutes
function studyEnd(why){if(!P.fb.session||P.fb.consent!=="yes")return;var E=studyEvents(),t0=E.length?Date.parse(E[0].t):Date.now();fbLog("end","session",why||"",Date.now()-t0)}
// Help and about's line: the session and the version
function studySessionLine(){return P.fb.session&&P.fb.consent==="yes"?fmt(TXT("settings_session"),P.fb.session,studyVersion()):fmt(TXT("settings_session_none"),studyVersion())}
on("settingsSlot.help",function(h){return h+'<p class="vsession" data-session="'+esc(P.fb.session||"")+'">'+esc(studySessionLine())+'</p>'});

/* ----- the events from the domains' own ----- */
on("profileChanged",function(k,src){if(typeof k==="string"&&P.profile&&k in P.profile&&src!=="study"&&src!=="experiment")fbLog("change","profile",k+"="+P.profile[k]+(src?" ("+src+")":""))});
var STUDY_CARD={open:0,place:"",deep:0};
on("card.opened",function(why,place){STUDY_CARD.open=Date.now();STUDY_CARD.place=String(place&&place.id||svPoi()||"");STUDY_CARD.deep=0});
scr.addEventListener("scroll",function(){if(STUDY_CARD.open)STUDY_CARD.deep=Math.max(STUDY_CARD.deep,scr.scrollTop+scr.clientHeight)},{passive:true});
// The blocks reached: those whose top the deepest scroll passed
function studyBlocksReached(){var n=0;scr.querySelectorAll('.item[data-ref^="b:"]').forEach(function(b){if(b.offsetTop<STUDY_CARD.deep)n++});return n}
on("screenChanged",function(d){if(!STUDY_CARD.open||!d)return;var closed=d.kind==="stop"&&d.stop==="closed"||d.kind==="screen"&&d.from==="main";if(!closed)return;
  fbLog("close","card",STUDY_CARD.place,Date.now()-STUDY_CARD.open,studyBlocksReached());STUDY_CARD.open=0});
var STUDY_TOUR={done:false};
on("startTour.before",function(){STUDY_TOUR.done=false;fbLog("start","tour",String(svPoi()||""))});
on("runStep.before",function(){if(G.on&&G.i>0&&G.utter)fbLog("skip","tour","step "+G.i)});
on("runStep.after",function(){if(G.on)fbLog("step","tour","step "+(G.i+1))});
on("tour.ending",function(){STUDY_TOUR.done=true;fbLog("complete","tour",String(svPoi()||""))});
on("stopTour.after",function(){if(!STUDY_TOUR.done)fbLog("stop","tour","step "+(G.i+1))});
var STUDY_TIME={t:0};
on("timeChanged",function(d){if(!d||d.by==="editor")return;clearTimeout(STUDY_TIME.t);STUDY_TIME.t=setTimeout(function(){fbLog("change","time",d.axis+"="+d.v+(d.by?" ("+d.by+")":""))},800)});
on("find.heard",function(){fbLog("use","search","voice")});
on("find.filter",function(){fbLog("use","search","filter")});
var STUDY_Q={q:"",t:0};
on("find.painted",function(){var q=ui.find&&ui.find.q||"";if(q.length<2||q===STUDY_Q.q)return;clearTimeout(STUDY_Q.t);STUDY_Q.t=setTimeout(function(){STUDY_Q.q=q;fbLog("use","search","text")},1500)});
on("unprompted",function(id,outcome){if(["shown","taken","notnow","ignored"].indexOf(outcome)>=0)fbLog(outcome,"unprompted",id)});
/* the AR state (a Lab stand-in for AR Foundation's session states, M3) and the frame time's p95 a minute (the page's frames; Unity:
   FrameTiming + the thermal state) */
var STUDY_AR={last:"",dts:[],at:0,prev:0};
// The AR state now (the stand-in's four)
function studyArState(){return!cameraOn()?"no camera":!arOn()?"flat":typeof camAway==="function"&&camAway()?"away":"tracking"}
setInterval(function(){if(P.fb.consent!=="yes")return;var s=studyArState();if(s!==STUDY_AR.last){STUDY_AR.last=s;fbLog("state","ar",s)}},1000);
// The frame time's p95 so far, logged and started again (every minute; the tests flush it at once)
function studyFrameFlush(){var D0=STUDY_AR.dts.slice().sort(function(a,b){return a-b});STUDY_AR.dts=[];if(!D0.length)return null;var p=D0[Math.min(D0.length-1,Math.floor(D0.length*.95))];fbLog("perf","frame","nominal",p);return p}
(function tick(t){if(STUDY_AR.prev)STUDY_AR.dts.push(t-STUDY_AR.prev);STUDY_AR.prev=t;if(STUDY_AR.dts.length>4000)STUDY_AR.dts.shift();if(!STUDY_AR.at)STUDY_AR.at=t;
  if(t-STUDY_AR.at>=60000){STUDY_AR.at=t;if(P.fb.consent==="yes")studyFrameFlush();else STUDY_AR.dts=[]}requestAnimationFrame(tick)})(0);
/* round L3e (the M2 kit, decided): a kill or quit continues the session; only New visitor ends it (no session end on page close) */

/* ----- the researcher's tools on the Preview strip (also in Unity: the dev panel) ----- */
on("ptool.html",function(h){var S0=LAB.study;return h+'<span class="pv-study" data-pt="researcher" role="group" aria-label="'+TXH("pbar_tip_study")+'" title="'+TXH("pbar_tip_study")+'">'+
  '<button type="button" data-pt="studySess" aria-pressed="'+!!P.fb.session+'">'+esc(P.fb.session&&P.fb.consent==="yes"?fmt(TXT("pbar_study"),P.fb.session):TXT("pbar_study_none"))+'</button>'+
  '<button type="button" data-pt="studyAdapt" aria-pressed="'+!S0.adapt+'">'+esc(fmt(TXT("pbar_study_adapt"),TXT(S0.adapt?"settings_on":"settings_off")))+'</button>'+
  '<button type="button" data-pt="studyCond" aria-pressed="'+!!S0.cond+'">'+esc(fmt(TXT("pbar_study_cond"),S0.cond||"-"))+'</button>'+
  '<button type="button" data-pt="studyMark">'+esc(fmt(TXT("pbar_study_mark"),fmtNum(S0.marks)))+'</button>'+
  '<button type="button" data-pt="studyLock" aria-pressed="'+!!S0.lock+'">'+TXH(S0.lock?"pbar_study_locked":"pbar_study_lock")+'</button>'+
  '<button type="button" data-pt="studyExport">'+TXH("pbar_study_export")+'</button></span>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('#ptool button[data-pt^="study"]');if(!b)return;e.preventDefault();e.stopPropagation();var k=b.dataset.pt,S0=LAB.study;
  if(k==="studyAdapt"){if(S0.lock)return;studyAdapt(!S0.adapt);return}
  if(k==="studyCond"){if(S0.lock)return;S0.cond=STUDY_CONDS[(STUDY_CONDS.indexOf(S0.cond)+1)%STUDY_CONDS.length]}
  else if(k==="studyMark"){S0.marks++;fbLog("mark","study",String(S0.marks))}
  else if(k==="studyLock")S0.lock=!S0.lock;
  else if(k==="studyExport")studyExport();
  renderAll(true)},true);
