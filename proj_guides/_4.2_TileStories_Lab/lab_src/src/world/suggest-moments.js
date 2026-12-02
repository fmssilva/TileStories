/* The suggestions offered to the visitor (round P10.7g, calls 145, 164, 166; study _4.7 v1 §4.5-§4.9, §5 W1 W3 W4 W5 H1 H5 A1-A3 F1 L1
   X1, §6.2-§6.4): the visit's memory (P.suggest, in memory only; this module is its one writer), what each moment offers
   (suggestFor over world/suggest-plan.js's ranker and the graph of world/suggest.js), and the moments, each still owned by its domain
   and asking here through a named point:
   - W1, a stop's end (world/route-choices.js): "another stop first" is the most related stop ahead (route.jumpTo); a place not on the
     route offers "Add X? · about N min" (route.suggest), at most every other stop; Add inserts it (routeReduce insert) and Azu says the
     honest minutes; Quick's Go on by itself shows nothing (no choices);
   - W3, a look (world/route-ambient.js amb.woke): a place already heard and held 12 s offers its best linked place (Take me there · Keep
     it · Not now and ⋯ Not this kind · Not interested; Fun one chip and Maybe later!), paced with the ambient offer and the asks;
   - W4, What next? (guide/tour-end.js te.top): For you at its top (Expert up to 3, Fun one big card);
   - W5, the search's empty field (world/find.js find.forYou): For you before Highlights once the visit has signals.
   Every suggestion says its reason (H5). The pace (F1) is the one unprompted manager's offer pace (services/unprompted-plan.js)'s; the in-tour asks are world/tour-asks.js. The author's switches:
   Experiences › 6.0 › Suggestions (D.wall.suggest) and › Azu's offers (D.wall.offers); the visitor's: Settings › The guide › Suggestions
   (P.prefs.suggest: From this visit · From what I look at only · Off). Unity (PROPOSED): SuggestionMomentRule over SuggestionRanker and
   SessionTasteProfile; RouteChoices and RoutePlanner.Insert; AmbientPivotRule's Suggest branch. */
D.wall.suggest={on:true,learn:true};
D.wall.offers={often:"sometimes"};
var SG_SUGGEST_PREFS=[["visit","settings_sg_visit"],["look","settings_sg_look"],["off","settings_off"]];
var SG_OFTEN=[["rarely","Rarely · every 8 min"],["sometimes","Sometimes · every 4 min"],["off","Off"]];
["sg_look","sg_because","sg_add","sg_add_said","sg_add_after","sg_foryou","sg_go","sg_r_interest","sg_r_from"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.(suggest|offers)\\.|"));
/* ----- the visit's memory (§6.2): one per visit, cleared by the visit's end and by Forget; never saved ----- */
function sgMemNew(){return{visit:G.svVisit,t0:null,mem:{events:[]},heard:[],dismissed:{places:[],facets:{}},notNow:{},offered:{},pace:{},asked:{},due:{},routeN:0,addAt:-9}}
P.suggest=sgMemNew();
function sgMem(){if(!P.suggest||P.suggest.visit!==G.svVisit)P.suggest=sgMemNew();var Sm=P.suggest;if(Sm.t0==null)Sm.t0=ui.rtVisitT0||rtNow();return Sm}
/* the visitor's setting and the author's switches */
function sgPref(){var v=P.prefs&&P.prefs.suggest;return v==="look"||v==="off"?v:"visit"}
function sgOn(){return D.wall.suggest.on!==false&&sgPref()!=="off"}
function sgLearn(){return D.wall.suggest.learn!==false&&sgPref()==="visit"}
/* a signal of §4.8 (dwell, a card, a tour heard, a heart, a find, an answer): one weighted event */
function sgSignal(ev){var Sm=sgMem();if(!sgLearn())return;Sm.mem=memoryAdd(Sm.mem,Object.assign({t:rtNow()},ev))}
/* ----- what a moment offers ----- */
function sgAud(){return audienceNow()==="fun"?"fun":"expert"}
/* moment: stop, look, end, search; anchor: the place the visitor is with (or null); o: {ahead, k, pool (ids to choose among)} */
function suggestFor(moment,anchor,o){o=o||{};if(!sgOn()||LAB.wall!=="lisbon")return[];var Sm=sgMem(),aud=sgAud(),pl=sgPlaces(),R=ui.route,here=null,far={};
  pl.forEach(function(p){if(p.id===anchor)here=p.m});if(here!=null)pl.forEach(function(p){far[p.id]=Math.abs(p.m-here)});
  var pool=pl.filter(function(p){var q=placeById(p.id);return!o.pool||o.pool.indexOf(p.id)>=0}).map(function(p){var q=placeById(p.id);return{id:p.id,rank:levelRank(q),soon:p.soon||!q.card,motifs:p.vals.motif||[]}});
  var gate={done:Sm.heard.slice(),ahead:o.ahead||(R&&R.state&&!o.pool?R.state.order.slice():[]),kept:(P.favourites||[]).slice(),dismissed:Sm.dismissed.places.slice(),notNow:Sm.notNow,offered:o.pool?{}:Sm.offered,far:far,farOk:moment==="end"||moment==="search"};
  return suggestRank(anchor,sgLearn()?Sm.mem:null,pool,{graph:sgGraph(aud),aud:aud,k:o.k||(SUGGEST_RANK.k[aud]||{})[moment]||1,now:rtNow(),gate:gate,notKind:Sm.dismissed.facets,learn:sgLearn()})}
/* the edge a suggestion's line reads: the anchor's, or the remembered place's it came from */
function sgEdgeFor(c,anchor){var w=suggestWhy(c),from=w.from&&w.from!=="find"?w.from:anchor;return from?{e:suggestEdge(sgGraph(sgAud()),from,c.id),from:from}:null}
/* Azu's line for a suggestion (H1): the edge's reason's template; from the visit's memory, "Because you liked …" first (§4.7) */
function sgLineFor(c,anchor,lang){lang=lang||langNow().lang;var aud=sgAud(),x=sgEdgeFor(c,anchor),w=suggestWhy(c);if(!x||!x.e)return"";var s=suggestLine(x.e,x.from,aud,lang);
  if(w.from&&w.from!=="find"&&w.from!==anchor)s=nameIn(wordIn(D.words.tx.sg_because,lang,aud),"{0}",wordIn(placeById(w.from).name,lang),lang)+" "+s;return s}
/* the reason in a few words, for the visitor (H5: Expert's small second line, the rows' line) */
function sgReasonWords(c,anchor){var w=suggestWhy(c),f=w.f,v=w.v,lang=langNow().lang,tn=function(id){return sgTermName(id,lang)},k="sg_r_"+f,arg="";
  if(w.from==="find")return fmt(TXT("sg_r_motif"),tn(v));if(f==="people"){var x=sgEdgeFor(c,anchor);k=x&&x.e&&sgPeopleRole(x.e,v)==="built"?"sg_r_people_built":"sg_r_people";arg=tn(v)}
  else if(f==="fate")k=v==="fate_lost"?"sg_r_fate_lost":v==="fate_survived"?"sg_r_fate_intact":"sg_r_fate_damaged";else if(f==="category")arg=L(wallCat({category:v}).name);
  else if(f==="style"||f==="fn"||f==="interest"||f==="motif"||f==="era")arg=tn(v);
  var s=D.words.tx[k]?fmt(TXT(k),arg):"";if(w.from&&w.from!=="find"&&w.from!==anchor)s=fmt(TXT("sg_r_from"),nameMid(L(placeById(w.from).name),lang))+(s?" · "+s:"");return s}
/* a place's honest minutes as a stop of this route at its Depth level (a one-stop plan: its kept blocks, its entry and its exit) */
function sgStopMin(R,id){var p=placeById(id),r=rtRoute(R.id),st=[{place:id,card:p.card}];try{return Math.max(1,Math.round(routePlan(st,{level:R.len},rtPlanOpts(r,st,[],1)).min||1))}catch(e){return 1}}
/* ----- W1: a stop's end ----- */
/* the jump's target: the most related stop still ahead (not the next one), else the plan's second */
on("route.jumpTo",function(R){var nx=routeNext(R.state),cur=R.stops[R.i]&&R.stops[R.i].place,ahead=R.state.order.filter(function(id){return id!==nx});if(!ahead.length||!cur)return;
  var c=suggestFor("stop",cur,{pool:ahead,ahead:[],k:1})[0];if(c)return c.id});
/* a place not on the route to add: scored over the threshold, within 10 m, not at two stops in a row */
on("route.suggest",function(R){if(!R||R.i<0)return;var Sm=sgMem(),on=R.stops.map(function(s){return s.place}),cur=R.stops[R.i].place;if(Sm.addAt===R.state.done.length-1)return;
  var c=suggestFor("stop",cur,{ahead:on,k:1})[0];if(!c)return;Sm.addAt=R.state.done.length;Sm.offered[c.id]=rtNow();
  return{id:c.id,min:sgStopMin(R,c.id),line:sgLineFor(c,cur),reason:sgReasonWords(c,cur)}});
/* Add: the planner takes the place in at its best position (nothing else is cut) and Azu says the honest change */
function sgAddToRoute(R,add){var p=placeById(add.id),r=rtRoute(R.id);if(!p||!r)return null;if(rtIdx(R,add.id)<0)R.stops.push({place:add.id,card:p.card});
  R.plan=rtPlan(r,R.want,R.stops);R.state=routeReduce(R.state,{type:"insert",id:add.id},rtCtx(R,rtHere()));rtSave(R);sgSignal({id:add.id,kind:"added",w:SUGGEST_W.kept});
  var o=R.state.order,i=o.indexOf(add.id),line=i<=0?fmt(TXT("sg_add_said"),fmtNum(add.min)):rtFill(TXT("sg_add_after"),[rtName(o[i-1])],{1:fmtNum(add.min)});
  if(typeof gdLog==="function")gdLog("route","suggestion added · "+rtName(add.id)+" · about "+add.min+" min");return line}
/* ----- W3: a look at a place already heard; the ambient offer and the asks share the pace ----- */
/* the pace is the one unprompted manager's (services/unprompted.js, round L2e); the visit's memory answers its visit: the start and a
   Solemn scene's end */
on("unprompted.visit",function(){var Sm=sgMem();return{t0:Sm.t0,solemnEnd:Sm.solemnEnd||0}});
/* a place held 12 s (world/route-ambient.js): an ask due goes first; a place already heard offers its best linked place; else the ambient
   offer, if the pace lets it speak. true: handled here (shown or held back) */
on("amb.woke",function(id){var Sm=sgMem(),heard=Sm.heard.indexOf(id)>=0,kind=heard?"look":"ambient";sgSignal({id:id,kind:"look",w:SUGGEST_W.look});
  if(firstAnswer("ask.pause","look")===true)return true;if(!unpromptedMayNow(heard?"suggest.look":"route.ambient").ok)return true;if(!heard)return;
  var c=suggestFor("look",id,{k:1})[0];if(!c)return true;sgLook(id,c);return true});
on("route.ambient",function(){unpromptedAfter("route.ambient","shown")});
function sgLook(anchor,c){var fun=sgAud()==="fun",line=nameIn(TXT("sg_look"),"{0}",L(placeById(anchor).name))+" "+sgLineFor(c,anchor),Sm=sgMem();Sm.offered[c.id]=rtNow();unpromptedAfter("suggest.look","shown");ambHide();sgLookHide();
  var acts=[{label:TXT("sg_go"),kind:"main",size:"s",width:"full",attrs:' data-sglook="go"'}];if(!fun)acts.push({label:TXT("sg_keep"),kind:"soft",size:"s",attrs:' data-sglook="keep"'});
  var quiet=fun?[{label:TXT("sg_later_fun"),kind:"soft",size:"s",attrs:' data-sglook="notnow"'}]:[{label:TXT("rt_not_now"),kind:"soft",size:"s",attrs:' data-sglook="notnow"'},{label:"⋯",kind:"soft",size:"s",attrs:' data-sglook="more" aria-label="'+TXH("sg_more")+'"'}];
  var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,sub:fun?"":sgReasonWords(c,anchor),role:"status",hook:"rt-offer sg-look",attrs:' data-sgid="'+esc(c.id)+'" data-sgfrom="'+esc(anchor)+'" data-sgwhy="'+esc(suggestWhy(c).f)+'"',actions:acts,quiet:quiet});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);stopSpeech();say(line,function(){},function(){},{owner:"world/suggest-moments"});clearTimeout(Sm.lookT);
  Sm.lookT=setTimeout(function(){if(ph.querySelector(".sg-look")){unpromptedAfter("suggest.look","ignored");sgLookHide()}},UNPROMPTED_PACE.offer.fold_s*1000);if(typeof gdLog==="function")gdLog("route","look suggestion · "+rtName(anchor)+" → "+rtName(c.id));emit("suggest.offered","look",c.id)}
function sgLookHide(){ph.querySelectorAll(".sg-look").forEach(function(x){x.remove()})}
on("route.started",sgLookHide);on("screenChanged",sgLookHide);
/* the look's answers (A1-A3): Take me there (the camera to it and its On tap), Keep it (♥), Not now (10 min), Not this kind (its reason's
   facet x0.3 for the visit), Not interested (out for the visit); Fun's one chip and Maybe later! */
function sgTakeMeThere(id){var p=placeById(id);if(!p)return;if(ui.wt&&ui.wt.end)wtEnd();if(G.te&&G.te.open)teSet(false);goScreen("main",{stop:"closed"});renderPhone(false);if(cameraOn())rtPoseAt(id);tapOpen(id);sgSignal({id:id,kind:"card",w:SUGGEST_W.card})}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-sglook]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var t=b.closest("[data-sgid]"),id=t.dataset.sgid,k=b.dataset.sglook,Sm=sgMem();
  if(k==="more"){var q=t.querySelector(".ts-message__quiet");if(q)q.innerHTML=[["notkind","sg_not_kind"],["notint","sg_not_int"]].map(function(x){return compHtml("button",{label:TXT(x[1]),kind:"soft",size:"s",attrs:' data-sglook="'+x[0]+'"'})}).join('<i class="ts-message__dot" aria-hidden="true"></i>');return}
  clearTimeout(Sm.lookT);sgLookHide();stopSpeech();
  if(k==="go"){unpromptedAfter("suggest.look","taken");sgTakeMeThere(id)}else if(k==="keep"){unpromptedAfter("suggest.look","taken");if(!favOn(id))favToggle(id)}
  else if(k==="notnow"){unpromptedAfter("suggest.look","notnow");Sm.notNow[id]=rtNow()+SUGGEST_RANK.notnow_min*60000}
  else if(k==="notkind"){unpromptedAfter("suggest.look","notnow");if(t.dataset.sgwhy)Sm.dismissed.facets[t.dataset.sgwhy]=true}
  else if(k==="notint"){unpromptedAfter("suggest.look","notnow");if(Sm.dismissed.places.indexOf(id)<0)Sm.dismissed.places.push(id)}
  emit("suggest.answered",k,id)},true);
/* ----- W4: What next?'s For you (the route's end and a tour's end) ----- */
on("te.top",function(h,poi){var anchor=sgAnchorNow(poi),list=anchor?suggestFor("end",anchor):[];if(!list.length)return h;var fun=sgAud()==="fun";
  // the eyebrow sits above the row (a flex item of the scroller it was squeezed into its first card's place)
  return h+'<div class="sg-foryou"><small class="sg-foryou__eye '+compCls("type",["eyebrow"])+'">'+TXH(fun?"sg_foryou_fun":"sg_foryou")+'</small><div class="te-near te-sc" role="list" aria-label="'+TXH("sg_foryou")+'">'+
    list.map(function(c,i){var p=placeById(c.id);return'<button type="button" role="listitem" class="te-card" data-sgfor="'+esc(c.id)+'" style="--i:'+i+'"><i class="te-th" style="'+sgThumb(p)+'"></i><span class="te-ct"><b>'+esc(L(p.name))+'</b><small>'+esc(fun?sgLineFor(c,anchor):sgReasonWords(c,anchor))+'</small></span></button>'}).join("")+'</div></div>'});
/* the place the end is about: the route's last stop, else the place the card's point stands on */
function sgAnchorNow(poi){var R=ui.route;if(R&&R.i>=0&&R.stops[R.i])return R.stops[R.i].place;if(ui.wt&&ui.wt.place&&placeById(ui.wt.place))return ui.wt.place;var Sm=sgMem();if(Sm.lastHeard&&placeById(Sm.lastHeard))return Sm.lastHeard;var p=pointPlace(poi);return p?p.id:null}
/* a place's picture for its row: its card's hero */
function sgThumb(p){var h=p&&p.card&&POINTS[p.card]?pointOf(p.card).hero:null;return h&&h.pic&&mediaSrc(h.pic)?"background-image:url("+mediaSrc(h.pic)+");background-size:cover;background-position:"+(h.fx!=null?h.fx:50)+"% "+(h.fy!=null?h.fy:50)+"%":""}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-sgfor]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var id=b.dataset.sgfor;sgMem().offered[id]=rtNow();
  if(ui.route)rtEndRoute("For you");sgTakeMeThere(id);emit("suggest.answered","foryou",id)},true);
/* ----- W5: the search's empty field: For you before Highlights, once the visit has signals (not while a filter narrows the search: the
   visitor is choosing by it) ----- */
on("find.forYou",function(h,place){var Sm=sgMem();if(!sgLearn()||!(Sm.mem.events||[]).length||findFilterOn())return h;var list=suggestFor("search",null);if(!list.length)return h;
  return h+findGroup(TXT("sg_foryou"),list.map(function(c){var r=place(placeById(c.id));r.line=sgReasonWords(c,null);r.lineIcon="";return r}))});
/* ----- the signals (§4.8) ----- */
on("card.opened",function(){var p=pointPlace();if(p&&!ui.route)sgSignal({id:p.id,kind:"card",w:SUGGEST_W.card})});
/* a tour heard to its end (guide/tour.js tour.ending): a route's stop, or a place's tour */
/* its place: the route's stop, else the place the tour on the wall plays at (a stand-in card's own place), else the card's point's */
on("tour.ending",function(){var R=ui.route,id=R&&R.i>=0&&R.stops[R.i]?R.stops[R.i].place:ui.wt&&ui.wt.place?ui.wt.place:(pointPlace()||{}).id;if(!id)return;var Sm=sgMem();if(Sm.heard.indexOf(id)<0)Sm.heard.push(id);Sm.lastHeard=id;sgSignal({id:id,kind:"heard",w:SUGGEST_W.heard})});
on("favourites.changed",function(id,on){if(on&&placeById(id))sgSignal({id:id,kind:"kept",w:SUGGEST_W.kept})});
on("hunt.found",function(f){var m=f&&f.home&&f.home.motif;if(m)sgSignal({motif:m,kind:"find",w:SUGGEST_W.find})});
on("route.skipped",function(id,how){if(how==="later")sgSignal({id:id,kind:"later",w:SUGGEST_W.later})});
/* a Solemn scene's end: nothing unprompted for 2 minutes (F1) */
/* (the scene's own events: while it is offered or plays it is G.scene; at its end G.scene is already gone, so the Solemn mood is noted
   on the way) */
on("scene.event",function(ev){var Sm=sgMem();if(G.scene&&G.scene.sc&&G.scene.sc.solemn)Sm.inSolemn=true;if(ev==="end"&&Sm.inSolemn){Sm.inSolemn=false;Sm.solemnEnd=rtNow()}});
/* ----- the Editor: Experiences › 6.0 Shared rules › Suggestions and › Azu's offers (study §6.4) ----- */
edPart("exp:suggest",function(){return fo("exp:suggest",'Suggestions <span class="sub">· what Azu offers next, and why</span>',null,function(){
  return row("Suggestions",pseg("D.wall.suggest.on",["true","false"],["On","Off"]),"Azu offers a related place at the moments the visitor already pauses at (a stop's end, a look at a place already heard, What next?, the search's empty field), always with its reason. Off: none (Linked places still feed the Related block). The visitor may turn them down in Settings › The guide › Suggestions. Unity: SuggestionMomentRule (PROPOSED).")+
    row("Learn from this visit",pseg("D.wall.suggest.learn",["true","false"],["On","Off"]),"What the visitor looked at, heard, kept and found in this visit weighs 40 % of each suggestion (60 % the place in front of them), for Fun and Expert alike (call 145 f). The memory is on the phone only, for this visit only: the visit's end and Forget clear it; nothing is saved or sent. Off: the place in front of them alone.")+
    rowRo("The ranker","the place in front "+Math.round(SUGGEST_RANK.m*100)+" % · the visit's memory "+Math.round((1-SUGGEST_RANK.m)*100)+" % (halved every "+SUGGEST_RANK.half_min+" min) · the level's rank "+SUGGEST_RANK.prior+" · MMR λ "+SUGGEST_RANK.lambda+" · offered at "+SUGGEST_RANK.offer.expert.toFixed(2)+" (Fun "+SUGGEST_RANK.offer.fun.toFixed(2)+") · within "+SUGGEST_RANK.far_m+" m (not at What next? nor in the search) · Expert "+SUGGEST_RANK.k.expert.end+" at What next?, Fun 1","Code declarations (SuggestRules, PROPOSED). The strength comes from Linked places (Places › a place › Identity).")+
    rowRo("Never suggested","the place in front, a place heard this visit, a stop still ahead, My list, Coming soon, a hidden pair, Not interested, Not now for "+SUGGEST_RANK.notnow_min+" min, a place offered in the last "+SUGGEST_RANK.notnow_min+" min","The gates (study §4.9), before any score.")+
    rowRo("The moments","a stop's end: another stop first and Add a place (Choices, 6.0 › Routes) · a look at a place already heard (the ambient offer's 12 s) · What next?'s For you · the search's For you","Each moment stays its domain's; Fun sees one suggestion, Expert up to two (three at What next?).")+ownbar("exp:suggest")+ownPanels("exp:suggest")},2)});
edPart("exp:offers",function(){return fo("exp:offers",'Azu\'s offers <span class="sub">· one pace for everything Azu offers unasked</span>',null,function(){var asks=(typeof TOUR_ASKS!=="undefined"?TOUR_ASKS:[]);
  return row("How often",pseg("D.wall.offers.often",SG_OFTEN.map(function(x){return x[0]}),SG_OFTEN.map(function(x){return x[1]})),"One pace for every unprompted offer: the ambient offer, a look suggestion and the in-tour asks (study F1). At most one every 4 minutes (Rarely: 8); an ask or a look not before the visit's 3rd minute; two ignored in a row double the gap; three Not nows end the suggestions; never two at once (an ask first, then the ambient offer, then a look); nothing during a Solemn scene or for "+UNPROMPTED_PACE.offer.solemn_min+" minutes after it. Off: Azu offers nothing unasked. Unity: OfferPace (PROPOSED).")+
    rowRo("The in-tour asks",asks.map(function(a){return a.name+": "+a.when}).join(" · ")||"none","Each ask is declared beside its setting (TOUR_ASKS); at most "+UNPROMPTED_PACE.offer.asks_max+" unprompted asks a visit, each once; silence keeps the default; Settings has every one.")+
    rowRo("The pace","every "+UNPROMPTED_PACE.offer.gap_min.sometimes+" min (Rarely "+UNPROMPTED_PACE.offer.gap_min.rarely+") · the first ask or look after "+UNPROMPTED_PACE.offer.first_min+" min · an offer folds after "+UNPROMPTED_PACE.offer.fold_s+" s · "+UNPROMPTED_PACE.offer.asks_max+" asks a visit · "+UNPROMPTED_PACE.offer.notnow_max+" Not nows end the suggestions","Code declarations (the one unprompted manager's offer pace (services/unprompted-plan.js)).")+ownbar("exp:offers")+ownPanels("exp:offers")},2)});
rowDemos({"D.wall.suggest.on":{wall:true,wait:0,act:function(){ambDemo()},ring:".rt-amb|.sg-look|.mainc"},"D.wall.suggest.learn":{wall:true,wait:0,act:function(){ambDemo()},ring:".rt-amb|.sg-look|.mainc"},
  "D.wall.offers.often":{wall:true,wait:0,act:function(){ambDemo()},ring:".rt-amb|.mainc"}});
/* ----- the voice registry: the moments' own lines (Add's honest minutes; the look's opener per place; Fun's For you) ----- */
on("voice.lines",function(V){var O="world/suggest-moments";V.auds(function(a){var who=" ("+(AUDN[a]||a)+")",cards=D.wall.pois.filter(function(p){return p.card&&!p.soon});
  [1,2,3,4].forEach(function(n){V.add(O,"Suggestions · Add, "+n+" min, next"+who,fmt(TXT("sg_add_said"),fmtNum(n)));cards.forEach(function(p){V.add(O,"Suggestions · Add, "+n+" min, after "+wordIn(p.name,"en")+who,rtFill(TXT("sg_add_after"),[rtName(p.id)],{1:fmtNum(n)}))})});
  // the look (W3): its opener and the line of each of the place's Linked places with a card
  cards.forEach(function(p){placeLinks(p,a).top.forEach(function(e){var o=placeById(linkOther(e,p.id));if(!o||o.soon||!o.card)return;
    V.add(O,"Suggestions · the look at "+wordIn(p.name,"en")+": "+wordIn(o.name,"en")+who,nameIn(TXT("sg_look"),"{0}",L(p.name))+" "+suggestLine(e,p.id,a,V.lang))})})})});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("suggest.look",{cls:"offer",kind:"look",priority:20,pace:"offer",el:".sg-look",name:"A look suggestion: Take me there, Keep it, Not now, Not this kind",node:"7.4",unity:"SuggestionRule"});
unpromptedDef("route.addstop",{cls:"offer",priority:15,pace:"own",name:"Add a place? About N min (at a stop's end)",node:"6.1",unity:"SuggestionRule"});
