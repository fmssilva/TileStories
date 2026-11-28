/* The visit's time and the experience's Depth (round P10.7t, calls 143, 145, 147 a; study _4.6.1 V1-V4, V8, V9, §6.2; _4.7 §6.6; Unity,
   PROPOSED: VisitDepth (the start's length as the experience's Depth), RouteTimeEstimator, InterestRollup, the POI Editor's passive times).
   - The Depth (Quick, Normal, Deep; the code key classic stays) the visitor picks at the start (Choose), in Settings or on the scope bar
     sets the whole experience, not only a tour: which places show (by their level's rank) and which blocks inside them (by importance).
     It always prepares more than asked (App › 1.1's declarations, D.app.depth): a card shows the blocks of its Depth and keeps the next
     importances (+2 by default) one tap away (More about this place); the places of the next hierarchy level (+1) show too.
   - A place's told steps in routeUnits' shape (vtSteps: every importance, the audience and Never applied), its three real times
     (vtPlaceTimes) and its interests (placeInterests: its blocks' interests rolled up by their seconds, world/places.js interestRollup).
   - The real times the start and Settings show: the wall tour's three references (vtLevelMins). */
/* a Depth level's places and blocks: th the importance it tells; imp the importance its cards keep one tap away; rank the hierarchy rank its
   places go to (99: all), with the extra level(s) prepared */
function depthOf(len){var t=(D.app.times||{})[len]||{},dp=D.app.depth||{},th=depthTh(len),r=+t.places>0?+t.places:LEVEL_RANK_NONE;
  return{th:th,imp:Math.min(10,th+Math.max(0,+dp.extraImp||0)),rank:r,rankPrep:r>=LEVEL_RANK_NONE?LEVEL_RANK_NONE:r+Math.max(0,+dp.extraLevels||0)}}
/* a place shown at a Depth: its level's rank within the Depth's places and the prepared level(s) (core/scope.js scopeTagsOff asks it) */
function depthPlaceOk(p,len){var d=depthOf(len);return levelRank(p)<=d.rankPrep}
/* a prepared place (call 153 d): shown at a Depth only as its prepared level (past the Depth's own places, within the prepared ones), so
   the wall draws it as a quieter marker (world/world.js: DEPTH_PREP's alpha and size, no name), never hidden; len: the visitor's Depth */
var DEPTH_PREP={alpha:0.5,size:0.75};
function depthPlacePrepared(p,len){var d=depthOf(len||scopeNow().length),r=levelRank(p);return r>d.rank&&r<=d.rankPrep}
/* ----- the card's More about this place (call 153 d): each tap opens the next importances, to the place's end (per card, for this
   visit). The first tap opens the prepared ones (the Depth's importance + App › 1.1's Prepared beyond); each further tap as many more
   importances again (at least the next importance a block has), until every block of the card shows. ui.cardMore[card]: the importance
   the card shows up to now (none: the Depth's own) ----- */
ui.cardMore={};
function cardMoreKey(){return ui.m&&ui.m.poi||"painting"}
/* the importance the open card shows up to at this Depth: More's own, else the Depth's */
function cardMoreUpTo(ctx){var d=depthOf(ctx.length),v=+ui.cardMore[cardMoreKey()]||0;return Math.max(d.th,v)}
/* the importances of the card's blocks still to open (past upTo, its audience and Never applied), lowest first */
function cardMoreLeft(ctx,upTo){return(D.poi.card||[]).filter(function(b){return scopeImp(b)>upTo&&scopeShown(b,ctx,{noImp:true})}).map(scopeImp).sort(function(a,b){return a-b})}
/* the importance the next tap opens to: the prepared importance first, then upTo + the Prepared beyond step, never short of the next
   importance a block has; null when nothing is left */
function cardMoreNext(ctx){var d=depthOf(ctx.length),up=cardMoreUpTo(ctx),left=cardMoreLeft(ctx,up);if(!left.length)return null;
  var step=up<d.imp?d.imp:Math.min(10,up+Math.max(1,d.imp-d.th));return Math.max(step,left[0])}
/* a card block or story row shown on the card now: its Depth's, or one More has opened */
function cardItemShown(it,ctx){if(scopeShown(it,ctx))return true;if(!it||!scopeShown(it,ctx,{noImp:true}))return false;return scopeImp(it)<=cardMoreUpTo(ctx)}
/* how many blocks the next tap opens (0: the card shows all it has) */
function cardMoreCount(ctx){var up=cardMoreUpTo(ctx),nx=cardMoreNext(ctx);return nx==null?0:cardMoreLeft(ctx,up).filter(function(n){return n<=nx}).length}
/* a tap on More: the card opens to the next importance */
function cardMoreOpen(ctx){var nx=cardMoreNext(ctx);if(nx!=null)ui.cardMore[cardMoreKey()]=nx;return nx}
/* ----- a place's told steps, its times, its interests ----- */
/* a card's told steps for the planner (world/wall-route.js rtInfos at Deep: every importance; its audience and Never) */
function vtSteps(card,place,ctx){return rtInfos(card,place,Object.assign({},ctx||scopeNow(),{length:"deep"}))}
/* a place's three references and its minimum (s), its own telling only (no frame): {min, quick, classic, deep, n} */
function vtPlaceTimes(card,place,ctx){var u=routeUnits(vtSteps(card,place,ctx),place.id,0),o=routeFillOrder(u,{});return routeLevelTimes(o,0,DEPTH_LEVELS)}
/* a place's interests (_4.7 §6.6, §4.10 note 4): the roll-up of its blocks' and steps' interests, by their seconds, then its own picks
   (Places › 3.3.1 Its facts: a place with no blocks yet, or a theme no block carries; each counts as one block). A stand-in place (its
   card is another point's: the Lab's castle shows the palace's card, the churches and the gate the square's, the Torreão's and the
   river's) rolls up nothing: only a place its card's point stands on really tells that card's blocks */
function placeInterests(p){if(!p)return[];var items=[],tells=!!(p.card&&POINTS[p.card]&&pointPlace(p.card)===p);
  if(tells){var pt=pointOf(p.card);rtStepsOf(p.card).forEach(function(st){var it=rtItem(st,pt),tg=(st.topics||[]).concat(it?D.wall.tags[(/^b:/.test(st.ref)?"b:":"r:")+it.id]||[]:[]);if(tg.length)items.push({interests:tg,secs:rtSecs(rtText(st,pt))})})}
  var out=interestRollup(items).map(function(x){return x.id});(p.ints||[]).forEach(function(i){if(out.indexOf(i)<0)out.push(i)});return out}
/* the wall tour's three references in minutes, for the start's question and Settings (about, at least 1) */
function vtLevelMins(){var r=D.wall.routes&&D.wall.routes[0];if(!r||LAB.wall!=="lisbon"&&!rtStops(r).length)return{quick:1,classic:1,deep:1};var lv=rtPlan(r,{level:"classic"}).levels;
  return{quick:rtMin(lv.quick),classic:rtMin(lv.classic),deep:rtMin(lv.deep)}}
/* ----- the Editor's passive times (round P10.7t, study V9): the open place's told steps at the scope bar's language and audience, made
   once a draw ----- */
var VT_ED=null;on("renderEditor.before",function(){VT_ED=null});
function vtEdSteps(){if(VT_ED)return VT_ED;var card=ui.m&&ui.m.poi||"painting",p=pointPlace(card)||{id:card},at=scopeBarAt(),inf=[];
  try{inf=vtSteps(card,p,{lang:at.lang,audience:at.audience,length:"deep"})}catch(e){inf=[]}var by={},ref={},pt=pointOf(card);
  inf.forEach(function(s){var st=byId(rtStepsOf(card),s.id),t=Math.round(s.secs+(s.ask?ROUTE_ASK_S:0)+(s.after||0));by[s.id]=t;if(st&&st.ref)ref[st.ref]=(ref[st.ref]||0)+t});
  return VT_ED={inf:inf,by:by,ref:ref,card:card,place:p}}
function vtRefSecsLabel(ref){var v=vtEdSteps().ref[ref];return v?v+" s":""}
function vtStepSecsLabel(id){var v=vtEdSteps().by[id];return v?v+" s":""}
function vtSecsMin(s){s=Math.round(s);return s<60?s+" s":Math.floor(s/60)+" min"+(s%60?" "+("0"+s%60).slice(-2):"")}
/* the Guide script's head: "This place tells: shortest 12 s · Quick 1 min 44 · Normal 2 min 27 · Deep 3 min", a thin bar of its blocks in
   their groups' colours, its level (its importance), its interests (the roll-up), and the passive checks */
function vtPlaceHead(){var E=vtEdSteps(),u=routeUnits(E.inf,E.place.id,0);if(!u.length)return"";var lv=routeLevelTimes(routeFillOrder(u,{}),0,DEPTH_LEVELS),tot=u.reduce(function(a,x){return a+x.t},0)||1,
    h1=u.filter(function(x){return x.imp===1&&!x.of}).length,pl=E.place&&E.place.level?E.place:null,ints=pl?placeInterests(pl):[],chk=[];
  if(!h1)chk.push("it has no 1: its shortest telling is only its entry line");else if(h1>2)chk.push("it has "+h1+" hearts (importance 1): its shortest telling is long");
  E.inf.forEach(function(s){var st=byId(rtStepsOf(E.card),s.id);if(st&&st.ans){var a=E.inf.filter(function(x){return x.id===st.ans})[0];if(a&&a.imp>s.imp)chk.push("the quiz ("+s.imp+") asks about a block at "+a.imp+": it would be kept without its answer")}});
  return'<div class="note vt-head"><b>This place tells:</b> shortest '+vtSecsMin(lv.min)+' · '+LENGTH_NAMES.quick+' '+vtSecsMin(lv.quick)+' · '+LENGTH_NAMES.classic+' '+vtSecsMin(lv.classic)+' · '+LENGTH_NAMES.deep+' '+vtSecsMin(lv.deep)+
    (pl?' · its level <span class="tagchip">'+levelRank(pl)+' · '+esc(L((placeLevel(pl)||{}).name||""))+'</span>':"")+
    '<span class="vt-bar" aria-hidden="true">'+u.map(function(x){return'<i class="kimp--'+depthLevelOf(x.imp)+'" style="flex:'+(x.t/tot).toFixed(3)+'"></i>'}).join("")+'</span>'+
    (ints.length?'<span class="sub">Interests: '+esc(ints.map(lensName).join(" · "))+'</span>':"")+(chk.length?'<span class="vt-chk">⚠ '+esc(chk.join(" · "))+'</span>':"")+'</div>'}
