/* The end's keepsakes, the pure rules (round P10.10, calls 118 Q9, 177; study _4.5 §4 (E) E6, E7; Node-testable: tests/test14d). No DOM,
   no state of its own: the page (screen/capture.js, screen/visit-card.js) asks them and draws.
   - The path as walked (visitPath): the route state's walked log (world/route-plan.js routeReduce's "arrived" and "detour"), never the
     plan: a stop the visitor skipped is not in it, a detour's place is drawn and flagged, a stop walked to again is a revisit; the same
     place twice in a row is one visit.
   - The visit card's rows (visitCardModel): the time ("Tour complete · 28 min"), the wall strip with the path, the places seen (n of m,
     the first names), Fun's stamps or Expert's quiz score (only when a quiz was played), the photo when one was taken; each row the
     author's On / Off (App › 1.3 › Capture and share › The visit card); text L lists fewer names.
   - The offer (captureOfferDue): at the route's end (after the finale), once a visit, when the visitor walked at least one stop; What
     next?'s keepsakes row is always there while Capture and share is on.
   - The frame (captureFrameOf): the look's frame (Premium a clean tile frame, Playful the sticker frame: the author's pick per style),
     Fun's stickers and find count on any frame, and the credit line ALWAYS (a fixed rule: the artwork's rights, Library › 5.6).
   - What is kept (CAPTURE_KEEPS, captureKeep): the visitor's own photo only, in the visit's memory; no upload, no face processing.
   Unity (PROPOSED): VisitPathRule, VisitCardModel, CaptureOfferRule, CaptureFrameRule (plain C#, EditMode-tested on the same cases). */
var CAPTURE_RULES={names_max:6,names_max_l:3,stamps_max:8,stories_max:3,stories_max_l:2,city_max:3,city_max_l:2,rows:["time","strip","places","stories","city","stamps","score","photo"]};
var CAPTURE_KEEPS=["photo"];
/* the path as walked. walked [{id, how: "stop" | "detour"}] (the route state's log, in order); known {id: {x}} (the places with a position on
   the wall, plane units). Returns [{id, how: "stop" | "detour" | "revisit", n (1, 2, ...), x}] */
function visitPath(walked,known){var out=[],stopped={},K=known||{};
  (walked||[]).forEach(function(w){if(!w||!w.id||!K[w.id])return;var last=out[out.length-1];if(last&&last.id===w.id)return;
    var how=w.how==="detour"?"detour":stopped[w.id]?"revisit":"stop";if(how!=="detour")stopped[w.id]=1;out.push({id:w.id,how:how,n:out.length+1,x:+K[w.id].x})});
  return out}
/* the places seen on that path, each once, in the order first walked */
function visitPlacesSeen(path){var seen={},out=[];(path||[]).forEach(function(p){if(!seen[p.id]){seen[p.id]=1;out.push(p.id)}});return out}
/* the visit card's model. ctx {walked, known, of (the wall's places shown to this visitor), aud ("fun" | "expert"), stamps [{entry, kind}]
   (Fun: the album's stamps got this visit), quiz {right, n} | null (Expert: the visit's quizzes), minutes, photo (bool), rows {key: bool}
   (the author's), textL (bool), stories [{id, name}] (round 80 % Stories, P8: the stories heard this visit), storiesOf (the wall's
   stories), city [{id, name}] (round 80 % · The map, M11: the places saved for later, To see in the city)}. Returns {rows [keys in order], path, seen [ids], names [ids, the first], more (the rest's count), of, stories (the first
   names), storiesN, storiesOf,
   minutes, stamps, quiz} */
function visitCardModel(ctx){var c=ctx||{},R=c.rows||{},on=function(k){return R[k]!==false},path=visitPath(c.walked,c.known),seen=visitPlacesSeen(path),
    max=c.textL?CAPTURE_RULES.names_max_l:CAPTURE_RULES.names_max,fun=c.aud==="fun",stamps=fun?(c.stamps||[]).slice(0,CAPTURE_RULES.stamps_max):[],
    quiz=!fun&&c.quiz&&+c.quiz.n>0?{right:+c.quiz.right||0,n:+c.quiz.n}:null,rows=[];
  CAPTURE_RULES.rows.forEach(function(k){if(!on(k))return;
    if(k==="strip"&&!path.length||k==="places"&&!seen.length||k==="stories"&&!(c.stories||[]).length||k==="city"&&!(c.city||[]).length||k==="stamps"&&!stamps.length||k==="score"&&!quiz||k==="photo"&&!c.photo)return;rows.push(k)});
  var sts=c.stories||[],smax=c.textL?CAPTURE_RULES.stories_max_l:CAPTURE_RULES.stories_max;
  return{rows:rows,path:path,seen:seen,names:seen.slice(0,max),more:Math.max(0,seen.length-max),of:+c.of||seen.length,minutes:Math.max(1,Math.round(+c.minutes||0)),stamps:stamps,quiz:quiz,
    stories:sts.slice(0,smax),storiesN:sts.length,storiesOf:Math.max(sts.length,+c.storiesOf||0),city:(c.city||[]).slice(0,c.textL?CAPTURE_RULES.city_max_l:CAPTURE_RULES.city_max),cityN:(c.city||[]).length}}
/* the photo's offer. mem (the visit's memory: capOffered), ctx {at: "end" | "next", on (Capture and share on), offer ("end" | "next" |
   "off": where it is offered), walked (stops arrived at this route)}. Returns {ok, why} */
function captureOfferDue(mem,ctx){var c=ctx||{},m=mem||{};if(!c.on||c.offer==="off")return{ok:false,why:"off"};
  if(c.at==="next")return{ok:true,why:"What next?"};
  if(c.offer!=="end")return{ok:false,why:"only in What next?"};if(!(+c.walked>0))return{ok:false,why:"no stop walked"};
  if(m.capOffered)return{ok:false,why:"once a visit"};return{ok:true,why:"the route's end"}}
function captureOffered(mem){mem.capOffered=true;return mem}
/* the frame of a picture for a look. cfg {frame ("tiles" | "stickers": the author's pick for the visitor's style), funStickers (bool)},
   look {aud}. Returns {kind, stickers, count (the find count), credit (always true), name (the wall's name)} */
function captureFrameOf(cfg,look){var c=cfg||{},fun=(look||{}).aud==="fun",kind=c.frame==="stickers"?"stickers":"tiles";
  return{kind:kind,stickers:kind==="stickers"||fun&&c.funStickers!==false,count:fun,credit:true,name:true}}
/* what the visit keeps: only CAPTURE_KEEPS (the visitor's own photo); anything else is refused (false) and never stored */
function captureKeep(store,key,v){if(CAPTURE_KEEPS.indexOf(key)<0)return false;store[key]=v;return true}
