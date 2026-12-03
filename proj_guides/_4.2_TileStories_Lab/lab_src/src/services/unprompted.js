/* The one manager of everything unprompted (round L2e; Unity: Services UnpromptedRegistry, filled by each domain's Registrations, and
   the slot's host in AppShell; the rules: services/unprompted-plan.js). Each owner registers its records here (unpromptedDef, at its
   module's end): {cls (safety, notice, answer, ask, offer, remark, tip), kind (an offer's: ask, ambient, look, show), priority (higher
   first in its class), pace (offer, tips, state, own, once: once a visit, the one field), el (its element on the phone: it holds the slot while drawn), name (the
   Editor's), owner (its module), node (its Editor node), unity (its Unity owner)}.
   - A system notice enters and leaves through the dock (components/messages.js sysNotice): unpromptedNotice(id, on, mark); a mark (a
     compact one) never holds the slot.
   - Everything else asks unpromptedMayNow(id) and tells unpromptedAfter(id, outcome): shown (it takes the slot), taken, notnow, ignored,
     ended (it leaves it), played (a show or a scene played: the pace's 10 minutes). Each outcome is one study event (unprompted.<outcome>,
     services/study.js) for "features found unprompted".
   - The pace's state is the visit's (ui.unp.offer, reset when the visit changes); the visit's start and a Solemn scene's end come from
     their owner (firstAnswer "unprompted.visit": {t0, solemnEnd}).
   - The app is busy for every slot client while the first pages run, the guide speaks, the welcome plays or On tap is open.
   Editor: App > 1.5 Policy > What plays at once > Unprompted things: the registry read only, each record linked to its owner's node. */
var UNPROMPTED={};
ui.unp={notices:[],marks:[],showing:null,shownAt:0,visit:null,offer:{},done:{},last:null};
// Register one unprompted thing (its owner calls it once)
function unpromptedDef(id,rec){if(UNPROMPTED[id])throw new Error("Unprompted "+id+" registered twice");if(UNPROMPTED_CLASSES.indexOf(rec.cls)<0||(rec.pace&&UNPROMPTED_PACES.indexOf(rec.pace)<0))throw new Error("Unprompted "+id+": class or pace unknown");
  rec.id=id;UNPROMPTED[id]=rec;return rec}
// The records, in the manager's order
function unpromptedList(){return Object.keys(UNPROMPTED).map(function(k){return UNPROMPTED[k]}).sort(function(a,b){return unpromptedRank(a)-unpromptedRank(b)})}
// The time the pace counts in (the Lab's visit clock when the routes run it, else the page's)
function unpromptedNow(){return typeof rtNow==="function"?rtNow():Date.now()}
// Why the app is busy for any slot client now ("" when free)
function unpromptedBusy(){if(G.gd&&G.gd.pages)return"the first pages run";if(G.utter)return"never over a sentence: the guide is speaking";
  if(typeof wlOn==="function"&&wlOn())return"the welcome plays";if(ui.tap)return"On tap is open";return firstAnswer("unprompted.busy")||""}
// The one slot's client now: the record shown last while its element is drawn (a record with no element: until it folds), a guidance tip
function unpromptedShowing(){var U=ui.unp,r=U.showing&&UNPROMPTED[U.showing],el=r&&r.el?ph.querySelector(r.el):null;
  /* drawn = present and laid out (a hidden container left in the page holds nothing) */
  if(r&&(r.el?el&&el.offsetWidth*el.offsetHeight>0:unpromptedNow()-U.shownAt<UNPROMPTED_PACE.offer.fold_s*1000))return r.id;
  U.showing=null;return G.gd&&G.gd.cur?"guidance.tip":null}
// The slot now: the system notices showing, the one slot's client, the visitor's own answer, why the app is busy
function unpromptedSlot(){var U=ui.unp;return{notices:U.notices.slice(),safety:U.notices.some(function(n){return UNPROMPTED[n]&&UNPROMPTED[n].cls==="safety"}),
  showing:unpromptedShowing(),answer:typeof answerOpen==="function"&&answerOpen(),busy:unpromptedBusy()}}
// The pace's state of this visit (a new visit starts it again)
function unpromptedState(){var U=ui.unp,v=firstAnswer("unprompted.visit")||{};if(U.visit!==G.svVisit){U.visit=G.svVisit;U.offer={};U.done={}}
  return{offer:Object.assign({},U.offer,{often:D.wall.offers.often||"sometimes",t0:v.t0,solemn:firstAnswer("solemn.now")===true,solemnEnd:v.solemnEnd||0}),done:U.done}}
// The slot is free (no system notice, nothing in the slot, no answer of the visitor's open, the app not busy): an owner's own free moment builds on it
function unpromptedFree(){var s=unpromptedSlot();return!s.notices.length&&!s.safety&&!s.showing&&!s.answer&&!s.busy}
// What holds this client back for the slot (a system notice, another client), by name; null when nothing does (guidance's gate reads it)
function unpromptedHolds(id){var s=unpromptedSlot(),n=s.notices[0],o=s.showing;if(n)return(UNPROMPTED[n]||{}).name||n;if(o&&o!==id)return(UNPROMPTED[o]||{}).name||o;return null}
// May this one show now? {ok, why, at}
function unpromptedMayNow(id){return unpromptedMay(UNPROMPTED[id],unpromptedSlot(),unpromptedState(),unpromptedNow())}
// What happened to it: shown / taken / notnow / ignored / ended / played (kind: the pace kind it counts as, when not its own)
function unpromptedAfter(id,outcome,kind){var r=UNPROMPTED[id],U=ui.unp;if(!r)throw new Error("Unprompted "+id+" (unpromptedDef)");unpromptedState();var now=unpromptedNow();
  if(r.pace==="offer"||kind)U.offer=paceAfter(U.offer,kind||r.kind,outcome,now);
  if(outcome==="shown"){U.done[id]=true;if(!unpromptedSystem(r)){U.showing=id;U.shownAt=now}}else if(U.showing===id&&outcome!=="played")U.showing=null;
  U.last={id:id,outcome:outcome,at:now};emit("unprompted",id,outcome,r)}
/* a system notice in or out of its dock (components/messages.js sysNotice): mark = a compact one, never holding the slot */
function unpromptedNotice(id,on,mark){var U=ui.unp,was=U.notices.indexOf(id)>=0||U.marks.indexOf(id)>=0;U.notices=U.notices.filter(function(x){return x!==id});U.marks=U.marks.filter(function(x){return x!==id});
  if(on)(mark?U.marks:U.notices).push(id);if(on&&!was)emit("unprompted",id,"shown",UNPROMPTED[id]||null);else if(!on&&was)emit("unprompted",id,"ended",UNPROMPTED[id]||null)}
// The dock's order of two notices (smaller first): their class and priority
function unpromptedDockOrder(a,b){var ra=UNPROMPTED[a]||{cls:"notice"},rb=UNPROMPTED[b]||{cls:"notice"};return unpromptedRank(ra)-unpromptedRank(rb)}
/* a new visitor starts with nothing shown (services/slices.js forgetVisitor emits visitor.forgotten) */
on("visitor.forgotten",function(){ui.unp.visit=null;ui.unp.showing=null});

/* ----- the Editor: App > 1.5 Policy > Unprompted things (read only: each record, its class, its pacing, its owner's node) ----- */
var UNP_CLASS_NAMES={safety:"Safety",notice:"System notice",answer:"The visitor's answer",ask:"Ask",offer:"Offer",remark:"Remark",tip:"Tip"};
var UNP_PACE_NAMES={offer:"the offer pace (How often, 7.4)",tips:"Talkativeness (7.4)",state:"while its state holds",own:"its own ladder or timer",once:"once a visit"};
edPart("pol:unprompted",function(){var L0=unpromptedList();return fo("pol:unprompted",'Unprompted things <span class="sub">\u00b7 '+L0.length+' things, one manager: system notices first, then one at a time</span>',null,function(){
  return note("Everything the app shows without the visitor asking, in the manager's order: safety, system notices (they never wait), then the visitor's own answer, asks, offers, remarks and tips, one at a time and never over a notice. Each one is edited where it lives (its node); here only its class and pacing.")+
    L0.map(function(r){return rowRo((r.planned?"(planned, "+r.planned+") ":"")+r.name,UNP_CLASS_NAMES[r.cls]+" \u00b7 "+(UNP_PACE_NAMES[r.pace]||r.pace)+" \u00b7 node "+r.node,"Its owner: "+r.unity+". "+(unpromptedSystem(r)?"A system notice: it shows at once, in the dock by its class and priority.":"It waits for the one slot: no notice, nothing else showing, the visitor's own answer closed."))}).join("")+
    row("Several at once",'<button class="ubtn sm" type="button" data-unpburst="1">Fire several at once</button>'+labOnlyTag(),"Lab only: a network banner, an ask, a look suggestion and a time offer due together; the notice shows, then one offer at a time (the console's scene unprompted_burst).")},2)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-unpburst]");if(!t)return;e.preventDefault();e.stopPropagation();unpromptedBurst()},true);
/* the burst (the console's scene and the Editor's button): due together, the dock and the slot decide; returns what each asked */
function unpromptedBurst(){var ids=["net.notice","guide.ask","suggest.look","time.offer"],slot0=unpromptedSlot();var due=ids.map(function(i){return UNPROMPTED[i]}),first=unpromptedNext(due,{notices:[],showing:null},unpromptedState(),unpromptedNow());
  return{order:due.slice().sort(function(a,b){return unpromptedRank(a)-unpromptedRank(b)}).map(function(r){return r.id}),first:first&&first.id,slot:slot0}}
