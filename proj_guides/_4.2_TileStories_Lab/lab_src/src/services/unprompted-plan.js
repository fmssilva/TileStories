/* The one manager of everything unprompted: its pure rules (round L2e; Unity: Services UnpromptedRule, plain C#, EditMode-tested).
   Everything the app shows without the visitor asking (J section 9's rows) is one record of the registry (services/unprompted.js):
   its class, its priority and its pacing. One order across the classes (UNPROMPTED_CLASSES): safety > notice > the visitor's own
   answer > ask > offer > remark > tip.
   - System notices (safety, notice) never wait: they stack in their dock by class and priority (a safety one first).
   - The rest share ONE slot: one at a time; never while a system notice (not a mark) or the visitor's own answer shows; never while the
     app is busy (the first pages, a sentence, the welcome, On tap); then the record's own pacing:
     - "offer" (kinds ask, ambient, look, show): UNPROMPTED_PACE.offer, offerPace / paceAfter / offerFirst (moved here whole from
       world/suggest-plan.js's OFFER_PACE): How often's gap (Rarely 8 min, Sometimes 4, Off never), nothing but the ambient offer in the
       visit's first 3 minutes, 2 minutes after a Solemn scene, three asks a visit, three Not nows end the suggestions, two ignored in a
       row double the gap, an offer folds after 8 s, one show a visit and 10 minutes from another show or a scene;
     - "tips": guidance's scheduler (guidance/scheduler.js gdPick) picks which tip and paces it by Talkativeness, after this gate;
     - "state": shown while its state holds, never queued (the wall out of view, a card's state);
     - "own": the owner's own ladder or timer, declared (a hunt's hints), still one at a time;
     - once: once a visit.
   unpromptedMay(rec, slot, st, now) -> {ok, why, at}; unpromptedNext(recs, slot, st, now) -> the record that speaks first;
   unpromptedRank(rec) the order's number (smaller first). */
var UNPROMPTED_CLASSES=["safety","notice","answer","ask","offer","remark","tip"];
var UNPROMPTED_PACES=["offer","tips","state","own","once"];
var UNPROMPTED_PACE={offer:{gap_min:{rarely:8,sometimes:4},first_min:3,solemn_min:2,asks_max:3,notnow_max:3,ignored:2,fold_s:8,order:["ask","ambient","look"],show_max:1,show_gap_min:10}};
// A system notice: it never waits for the slot
function unpromptedSystem(rec){return!!rec&&(rec.cls==="safety"||rec.cls==="notice")}
// The order's number of a record (its class, then its priority, higher first)
function unpromptedRank(rec){return UNPROMPTED_CLASSES.indexOf(rec.cls)*100-(+rec.priority||0)}
/* may this record show now? slot: {notices: ids of the system notices showing (marks left out), safety, showing (the one slot's id),
   answer (the visitor's own answer open), busy (why the app is busy, or "")}; st: {offer (offerPace's state), done (ids shown this
   visit)} */
function unpromptedMay(rec,slot,st,now){slot=slot||{};st=st||{};if(!rec)return{ok:false,why:"not registered"};
  if(rec.cls==="safety")return{ok:true,why:""};
  if(slot.safety)return{ok:false,why:"a safety notice shows"};
  if(rec.cls==="notice")return{ok:true,why:""};
  if((slot.notices||[]).length)return{ok:false,why:"a system notice shows first ("+slot.notices[0]+")"};
  if(slot.answer&&rec.cls!=="answer")return{ok:false,why:"the visitor's own answer is open"};
  if(slot.showing&&slot.showing!==rec.id)return{ok:false,why:"one at a time: "+slot.showing+" shows"};
  if(slot.busy)return{ok:false,why:slot.busy};
  if(rec.pace==="once"&&st.done&&st.done[rec.id])return{ok:false,why:"once a visit"};
  if(rec.pace==="offer")return offerPace(st.offer,now,rec.kind);
  return{ok:true,why:""}}
// Of the records due at once, the one that shows first (null: none may)
function unpromptedNext(recs,slot,st,now){return(recs||[]).slice().sort(function(a,b){return unpromptedRank(a)-unpromptedRank(b)}).filter(function(r){return unpromptedMay(r,slot,st,now).ok})[0]||null}
/* may an offer of this kind ("ask", "ambient", "look", "show") speak now? st: {often, t0 (the visit's start), last (the last unprompted
   offer), ignored, notNow, asks, solemn (a Solemn scene now), solemnEnd, busy, shows (the shows offered or played this visit), lastBig
   (when the last show or scene played), lastBigKind ("show" | "scene")}. Returns {ok, why, at (when it may, if known)} */
function offerPace(st,now,kind){st=st||{};var P=UNPROMPTED_PACE.offer,gap=P.gap_min[st.often||"sometimes"];
  if(gap==null&&kind!=="show")return{ok:false,why:"off"};if(st.busy)return{ok:false,why:"busy"};if(st.solemn)return{ok:false,why:"solemn"};
  if(st.solemnEnd&&now-st.solemnEnd<P.solemn_min*60000)return{ok:false,why:"after a solemn scene",at:st.solemnEnd+P.solemn_min*60000};
  if(kind==="show"){if((+st.shows||0)>=P.show_max)return{ok:false,why:"one show a visit"};if(st.lastBigKind==="show")return{ok:false,why:"never two shows in a row"};
    if(st.lastBig!=null&&now-st.lastBig<P.show_gap_min*60000)return{ok:false,why:"a show or a scene less than "+P.show_gap_min+" min ago",at:st.lastBig+P.show_gap_min*60000};return{ok:true,why:""}}
  if(kind==="ask"&&(+st.asks||0)>=P.asks_max)return{ok:false,why:"three asks"};
  if(kind!=="ask"&&(+st.notNow||0)>=P.notnow_max)return{ok:false,why:"three not nows"};
  if(kind!=="ambient"&&st.t0!=null&&now-st.t0<P.first_min*60000)return{ok:false,why:"the visit's first minutes",at:st.t0+P.first_min*60000};
  var g=gap*60000*((+st.ignored||0)>=P.ignored?2:1);if(st.last!=null&&now-st.last<g)return{ok:false,why:"the gap",at:st.last+g};return{ok:true,why:""}}
/* the pace's state after an offer: shown (it counts: the gap, an ask), taken (answered), ignored (it folded unanswered), notnow; a show
   or a scene that played (outcome "played": a show counts once a visit, and both start the 10 minutes) */
function paceAfter(st,kind,outcome,now){var s=Object.assign({},st||{});if(kind==="show"||kind==="scene"){if(outcome==="played"||outcome==="shown"){if(kind==="show"&&outcome==="shown")s.shows=(+s.shows||0)+1;if(outcome==="played"){s.lastBig=now;s.lastBigKind=kind}}return s}
  if(outcome==="shown"){s.last=now;if(kind==="ask")s.asks=(+s.asks||0)+1}
  else if(outcome==="ignored")s.ignored=(+s.ignored||0)+1;else if(outcome==="notnow"){s.notNow=(+s.notNow||0)+1;s.ignored=0}else if(outcome==="taken")s.ignored=0;return s}
// Of the offer kinds due at the same moment, the one that speaks first
function offerFirst(kinds){var o=UNPROMPTED_PACE.offer.order;return(kinds||[]).slice().sort(function(a,b){return o.indexOf(a)-o.indexOf(b)})[0]||null}
