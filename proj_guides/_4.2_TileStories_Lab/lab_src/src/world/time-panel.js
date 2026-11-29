/* The visitor's time (round P10.7d, calls 141 c, 143 a, f-h, j; study _4.6.1 V1, V5-V7, §6.5; Unity, all PROPOSED: VisitDepthPanelView (a
   RadioButtonGroup of three buttons, two labels each), ContentDepthSlider (a SliderInt over the notch indexes), RouteStopToggleBar (a
   ScrollView of Toggles), RoutePlanner.Refill / OverNotice, the same fixtures in EditMode tests).
   - The panel (vtPanelHtml), one for every host: Explore's route rows (each row's clock opens the route's sheet: the panel, Go and Make it
     mine), My list's sheet (world/route-mine.js: its rows are the place bar), the start balloon's Change the time and the Mini's Stops (the
     time left, during a tour). Its three parts:
     - the levels: Quick · Normal · Deep, each with its REAL time (the fill's references for the places that are in, the frame and the
       walks); a tap sets the time to that reference; between two, the lower one reads "Normal, and a little more"; below Quick, "Shorter
       than Quick";
     - the time control, block by block (the fill's notches, V5): Expert's slider (its ticks Quick, Normal and Deep, − and +, the time and
       the finish time, the parts it keeps), Fun's two big buttons A bit less / A bit more (about a minute each, at least one block);
       below the minimum it stops and Azu says how to go shorter (leave a place for another day);
     - the place bar (V6): the route's places in the planned order, solid when in, transparent and dashed when out (a tap takes a place out
       or puts it back; at least one stays); the three times update and the time picked stays, refilled over the places that are in.
   - Before a tour the pick is the visitor's per route (P.routeTime[id]: {target (s), out}), read by the runner through route.want.
   - During a tour (V7): the time left is the visitor's: the same panel over the places still to come (in the order they play), refilled
     with routeRefill; the place playing now finishes as planned; nothing is cut for them. Past the time they picked, once a place, at a
     place's end, Azu says so (routeOverNotice) with one chip, Change the time. The finish times show on the panel, the start balloon and
     the Mini's Stops.
   - Azu's words: the panel's are balloons in the sheet (§6.5); the tour's (less time, more time, the notice) are said and registered.
   State: P.routeTime (the visitor's), ui.vt (the sheet open: its route and mode, Azu's last word), ui.route.left (the time left picked,
   its places out). The Editor: 6.0 › Routes' passive line; the panel's words in place (owner exp:time). */
P.routeTime={};
ui.vt={sheet:null,said:""};
COMP["exp:time"]=["Experiences","The visitor's time"];
["vt_title","vt_level_more","vt_level_under","vt_time","vt_time_fun","vt_keeps","vt_keeps_min","vt_keeps_all","vt_parts","vt_less","vt_more","vt_slider","vt_shorter","vt_longer","vt_bar","vt_out_row",
 "vt_left","vt_done","vt_places","vt_say_open","vt_say_quick","vt_say_classic","vt_say_deep","vt_say_less","vt_say_min","vt_say_under","vt_say_more","vt_say_out","vt_say_back","vt_say_last",
 "vt_left_less","vt_left_more","vt_over"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});

/* ----- the visitor's pick, read by the runner ----- */
function vtPick(id){return P.routeTime[id]||(P.routeTime[id]={target:null,out:[]})}
on("route.want",function(w,id){var t=P.routeTime[id];if(!t)return w;var o=Object.assign({},w);if(t.target!=null){delete o.level;o.target=t.target}if(t.out&&t.out.length)o.out=t.out.slice();return o});
/* a time of day for a finish ("16:45"), at the visitor's language */
function vtClock(ms){try{return new Date(ms).toLocaleTimeString(langLocale(),{hour:"2-digit",minute:"2-digit"})}catch(e){var d=new Date(ms);return d.getHours()+":"+("0"+d.getMinutes()).slice(-2)}}
function vtMin(s){return rtMin(s)}

/* ----- the model: the plan over the places that are in, its notches, the place bar's order ----- */
/* the route playing now, for its time left (or null) */
function vtRunning(id){var R=ui.route;return R&&R.id===id&&R.state?R:null}
/* the places still to come, in the order they play (the place playing now is not one of them), and the ones taken out */
function vtComing(R){var cur=R.phase==="stop"&&R.i>=0?R.stops[R.i].place:null;return R.state.order.filter(function(id){return id!==cur})}
/* the panel's model for a route: before a tour its whole plan (mode "plan"); during it the places to come (mode "left"); made once for what it
   is made from (the balloon and the list ask it often) */
var VT_MEMO={k:"",v:null};
function vtModel(id){var R0=vtRunning(id),key;try{key=JSON.stringify([id,P.routeTime[id],P.myRoute,P.favourites,audienceNow(),langNow().lang,rtHere(),R0?[R0.state.order,R0.state.out,R0.state.done,R0.left,R0.phase,R0.i,R0.plan.min]:0,D.wall.scaleOk,LAB.realLength,cameraOn()])}catch(e){key=""}
  if(key&&VT_MEMO.k===key&&VT_MEMO.v)return VT_MEMO.v;var v=vtModelMake(id);VT_MEMO={k:key,v:v};return v}
function vtModelMake(id){var r=rtRoute(id);if(!r)return null;var R=vtRunning(id),fun=audienceNow()==="fun";
  if(!R){var want=rtWant(id),pl=rtPlan(r,want),all=rtStops(r),out=want.out||[],ord=routeOrder(rtPS(r,all),{kind:routeKind(r),here:rtHere(),pace:rtPaceNow()}).order;
    return{id:id,mode:"plan",r:r,plan:pl,ns:routeNotches(pl.order,pl.frame,DEPTH_LEVELS),k:pl.notch,out:out.slice(),bar:ord,fun:fun,stopsAt:pl.stops}}
  var coming=vtComing(R),outs=(R.state.out||[]).slice(),done=R.state.done.filter(function(id){return coming.indexOf(id)<0}),cur=R.phase==="stop"&&R.i>=0?[R.stops[R.i].place]:[];
  var head=done.concat(cur.filter(function(id){return done.indexOf(id)<0})),seq=head.concat(coming,outs).map(function(id){return R.stops[rtIdx(R,id)]}),from=head.length,o=rtPlanOpts(r,seq,outs,R.plan.min);
  var p0=routeRefill(seq,{notch:0},from,o),T=R.left&&R.left.target!=null?R.left.target:vtLeftNow(R,coming,p0),pl=routeRefill(seq,T,from,o);
  return{id:id,mode:"left",r:r,R:R,plan:pl,ns:routeNotches(pl.order,pl.frame,DEPTH_LEVELS),k:pl.notch,out:outs,bar:coming.concat(outs),fun:fun,seq:seq,from:from,opts:o,stopsAt:pl.stops,coming:coming}}
/* what the places to come hold in the plan now (s): their seconds and the links between them (the refill's frame) */
function vtLeftNow(R,coming,p0){var t=0;coming.forEach(function(id){var s=R.plan.stops[rtIdx(R,id)];if(s)t+=s.secs});(p0.links||[]).forEach(function(l,i){if(i<coming.length)t+=l.secs});return t}
/* the time left now (s): the places to come at the time picked, and what is left of the place playing now */
function vtLeftSecs(M){return M.plan.secs+vtLeftExtra(M)}
/* what the time left adds to the places to come: the rest of the place playing now and the way from it to the next */
function vtLeftExtra(M){var R=M.R,t=0;if(R.phase==="stop"&&R.i>=0&&R.plan.stops[R.i]){var run=rtStopNow()?rtRun(R):null,k=run&&run.kept>0?Math.min(1,run.heard/run.kept):0;t+=R.plan.stops[R.i].secs*(1-k);
  if(M.coming[0])t+=rtSecs(rtLinkLine(R.stops[R.i].place,M.coming[0]))+ROUTE_FLEX.walk_s}return t}
/* the words of the time on the panel's headline: before a tour the time picked; during it the time left (at notch k's seconds s) */
function vtHeadText(M,s){return M.mode==="left"?fmt(TXT("vt_left"),fmtNum(vtMin(s+vtLeftExtra(M))),vtClock(rtNow()+(s+vtLeftExtra(M))*1000)):vtTimeText(M,s)}

/* ----- the panel ----- */
/* the levels' words: each reference's real time; the one the time sits on is chosen; between two, the lower one "and a little more" */
function vtLevelsHtml(M){var lv=M.plan.levels,ks=lv.notch,lens=["quick","classic","deep"],sel=lens.indexOf(lens.filter(function(l){return ks[l]===M.k})[0]);
  var items=lens.map(function(l){return{text:TXT("length_"+l),line:fmt(TXT("length_minutes"),fmtNum(vtMin(lv[l]))),icon:M.fun?{quick:"eye",classic:"bookOpen",deep:"water"}[l]:"",attrs:' data-vt="lvl|'+l+'"'}});
  var below=lens.filter(function(l){return ks[l]<M.k}).pop(),cap=sel>=0?"":M.k<ks.quick?fmt(TXT("vt_level_under"),TXT("length_quick")):below?fmt(TXT("vt_level_more"),TXT("length_"+below)):"";
  return'<div class="vt-levels" data-vtlevel="'+(sel>=0?lens[sel]:below||"under")+'">'+compHtml("choice",{layout:"grid",items:items,sel:sel})+(cap?'<small class="vt-cap '+compCls("type",["caption"])+'">'+esc(cap)+'</small>':"")+'</div>'}
/* the time's words: "about 5 min · until 16:45" (Fun: "about 5 minutes") */
function vtTimeText(M,secs){var mn=fmtNum(vtMin(secs));if(M.fun)return fmt(TXT("vt_time_fun"),mn);return fmt(TXT("vt_time"),mn,vtClock(rtNow()+secs*1000))}
/* what the notch keeps, in words: the hearts and how many extras (Expert: the parts of all) */
function vtKeepsText(M){var n=M.ns.length-1,n1=routeMinCount(M.plan.order),nIn=M.bar.length-M.out.length;if(!M.fun&&M.plan.order.length)return fmt(TXT("vt_places"),fmtNum(nIn),fmt(TXT("vt_parts"),fmtNum(n1+M.k),fmtNum(M.plan.order.length)));return M.k<=0?TXT("vt_keeps_min"):M.k>=n?TXT("vt_keeps_all"):fmt(TXT("vt_keeps"),fmtNum(M.k))}
/* the time control: Expert's slider over the notches, its ticks the three references, − and +; Fun's two big buttons */
function vtControlHtml(M){var n=M.ns.length,secs=M.ns[M.k]||0,lv=M.plan.levels,at=function(k){return n>1?k/(n-1):0};
  if(M.fun)return'<div class="vt-fun"><b class="vt-funt '+compCls("type",["title"])+'">'+esc(vtTimeText(M,secs))+'</b><div class="vt-funb">'+
    compHtml("button",{label:TXT("vt_less"),kind:"soft",width:"full",icon:"minus",attrs:' data-vt="less"'+(M.k<=0?' aria-disabled="true"':"")})+compHtml("button",{label:TXT("vt_more"),kind:"main",width:"full",icon:"add",attrs:' data-vt="more"'+(M.k>=n-1?' aria-disabled="true"':"")})+'</div></div>';
  var tx=vtTimeText(M,secs),keeps=vtKeepsText(M);
  // the headline's time: the time picked (before a tour) or, during it, the sheet's own head says the time left
  return(M.mode==="left"?"":'<b class="vt-time '+compCls("type",["title"])+'" data-vttime>'+esc(tx)+'</b>')+'<div class="vt-ctl">'+compHtml("iconButton",{icon:"minus",size:"s",aria:TXT("vt_shorter"),attrs:' data-vt="dn"'})+
    compHtml("slider",{v:at(M.k),label:TXT("vt_slider"),valueText:tx,ticks:["quick","classic","deep"].map(function(l){return{at:at(lv.notch[l]),label:TXT("length_"+l)}}),
      aria:{min:0,max:n-1,now:M.k,text:tx+": "+keeps},attrs:' data-vtslide="'+esc(M.id)+'" data-vtn="'+n+'"'})+
    compHtml("iconButton",{icon:"add",size:"s",aria:TXT("vt_longer"),attrs:' data-vt="up"'})+'</div><small class="vt-keeps '+compCls("type",["caption"])+'">'+esc(keeps)+'</small>'}
/* the place bar: the route's places in the planned order, in (solid, ✓) or out (transparent, dashed); Expert: each one's minutes now */
function vtBarHtml(M){var nIn=M.bar.length-M.out.length,by={};(M.stopsAt||[]).forEach(function(s){by[s.place]=s});
  return'<div class="vt-bar" role="group" aria-label="'+TXH("vt_bar")+'">'+M.bar.map(function(id){var on=M.out.indexOf(id)<0,s=by[id],last=on&&nIn<=1;
    return compHtml("chip",{label:rtName(id),on:on,value:!M.fun&&on&&s?fmt(TXT("guide_duration"),fmtNum(vtMin(s.secs))):"",hook:"vt-place"+(on?"":" vt-place--out"),attrs:' data-vt="place|'+esc(id)+'"'+(last?' aria-disabled="true"':"")})}).join("")+'</div>'}
/* the whole panel for a route (ctx: {id, bar (false: the host's rows are the place bar), host}) */
function vtPanelHtml(ctx){var M=vtModel(ctx.id);if(!M)return"";return'<div class="vt-panel" data-vtid="'+esc(ctx.id)+'" data-vtmode="'+M.mode+'">'+vtLevelsHtml(M)+vtControlHtml(M)+(ctx.bar===false?"":vtBarHtml(M))+'</div>'}

/* ----- the sheet: a route's (Explore's row: the panel, Go, Make it mine) or the time left (during the tour) ----- */
function vtSaidHtml(){return ui.vt.said?'<div class="fd-azu vt-said">'+(gbAzu()?mascotStill():uiIcon("spark"))+'<p>'+esc(ui.vt.said)+'</p></div>':""}
function vtSheetHtml(id){var r=rtRoute(id),R=vtRunning(id),M=vtModel(id);if(!M)return"";
  var head=R?'<b class="vt-lefttime '+compCls("type",["title"])+'" data-vttime>'+esc(vtHeadText(M,M.plan.secs))+'</b>':"",
    mine=!R&&r.type!=="story"&&!/^(mine|take)$/.test(id);
  var acts=R?compHtml("button",{label:TXT("vt_done"),kind:"main",width:"full",attrs:' data-vt="done"'}):compHtml("button",{label:TXT("mine_go"),kind:"main",width:"full",icon:"route",attrs:' data-vt="go"'})+(mine?compHtml("button",{label:TXT("mine_makeit"),kind:"soft",size:"s",width:"full",icon:"heart",attrs:' data-vt="mine"'}):"");
  return compHtml("panel",{kind:"solid",bare:true,hook:"vt-sheet",attrs:' role="dialog" aria-label="'+esc(R?TXT("vt_title"):L(r.name))+'"',html:'<div class="rt-lh"><b class="'+compCls("type",["title"])+'">'+esc(R?TXT("vt_title"):L(r.name))+'</b>'+
    compHtml("iconButton",{icon:"close",kind:"plain",aria:TXT("close"),attrs:' data-vt="close"'})+'</div><div class="vt-body">'+vtSaidHtml()+head+vtPanelHtml({id:id})+'<div class="vt-acts">'+acts+'</div></div>'})}
function vtSheetOpen(id){var R=vtRunning(id);vtSheetClose(true);if(!R){findReset();tapClose();if(cameraOn()&&(ui.view!=="main"||ui.stop!=="closed"))goScreen("main",{stop:"closed"});renderPhone(false)}else{rtListClose(true);if(G.on&&!G.paused)pauseTour()}
  ui.vt.sheet={id:id};ui.vt.said=R?"":vtOpenLine(id);var d=document.createElement("div");d.innerHTML=vtSheetHtml(id);ph.appendChild(d.firstChild);vtSheetLift();emit("vt.sheet",id)}
/* the sheet's foot over the guide's dock during a tour (call 159: at text L the Mini grows taller than the sheet's token offset and its
   line hid under the sheet): the dock's top, measured on the phone, plus the small space */
function vtSheetLift(){var s=ph.querySelector(".vt-sheet"),dk=ph.querySelector(".gdock");if(!s||!dk||!dk.getClientRects().length)return;var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight||1,t=dk.getBoundingClientRect().top;
  if(t<pr.bottom)s.style.bottom=Math.max(0,(pr.bottom-t)/q+(parseFloat(themeVar("--ts-space-2"))||8)).toFixed(0)+"px"}
function vtSheetClose(quiet){var e=ph.querySelector(".vt-sheet");if(e)e.remove();var was=ui.vt.sheet;ui.vt.sheet=null;ui.vt.said="";if(was&&!quiet){var R=vtRunning(was.id);if(R&&G.on&&G.paused)resumeTour();emit("vt.sheet",null)}}
/* the panel's opening words: the three references' real times */
function vtOpenLine(id){var M=vtModel(id);if(!M)return"";var lv=M.plan.levels;return fmt(TXT("vt_say_open"),fmtNum(vtMin(lv.quick)),fmtNum(vtMin(lv.classic)),fmtNum(vtMin(lv.deep)))}
/* the panel drawn again where it is: the route's sheet, My list's sheet or You's My list */
function vtRepaint(id){var s=ph.querySelector(".vt-sheet");if(s&&ui.vt.sheet&&ui.vt.sheet.id===id){var d=document.createElement("div");d.innerHTML=vtSheetHtml(id);s.replaceWith(d.firstChild);vtSheetLift()}
  if(id==="mine"&&typeof minePaint==="function"){ui.mine.said=ui.vt.said;minePaint()}worldKick()}
on("route.started",function(){if(ui.vt.sheet&&!vtRunning(ui.vt.sheet.id))vtSheetClose(true)});on("route.ended",function(){if(ui.vt.sheet)vtSheetClose(true)});
on("screenChanged",function(){if(ui.vt.sheet&&ui.view!=="main")vtSheetClose()});

/* ----- what the visitor does ----- */
/* a new time (s) for a route: before a tour its pick; during it the time left of the places to come (refilled now) */
function vtSetTarget(id,secs,said){var R=vtRunning(id);if(R){vtLeftApply(R,{target:secs},said);return}vtPick(id).target=secs;ui.vt.said=said||"";emit("vt.changed",id);vtRepaint(id)}
/* a place in or out (at least one stays in): the time picked stays, refilled over the places that are in */
function vtToggle(id,place){var M=vtModel(id);if(!M)return;var out=M.out.slice(),i=out.indexOf(place),nIn=M.bar.length-out.length;
  if(i<0&&nIn<=1){ui.vt.said=TXT("vt_say_last");vtRepaint(id);return}if(i<0)out.push(place);else out.splice(i,1);var nm=rtName(place),said=rtFill(TXT(i<0?"vt_say_out":"vt_say_back"),[nm]),T=M.ns[M.k];
  var R=vtRunning(id);if(R){vtLeftApply(R,{out:out,target:T},said);return}var pk=vtPick(id);pk.out=out;if(pk.target==null)pk.target=T;ui.vt.said=said;emit("vt.changed",id);vtRepaint(id)}
/* move the time by notches (− / +, the slider's keys and drag), or to a reference; the words Azu says for it */
function vtNotch(id,k){var M=vtModel(id);if(!M)return;var n=M.ns.length;if(k<0){ui.vt.said=fmt(TXT("vt_say_under"),fmtNum(vtMin(M.ns[0])));vtRepaint(id);return}k=Math.min(n-1,k);if(k===M.k)return;
  vtSetTarget(id,M.ns[k],k===0?TXT("vt_say_min"):TXT(k<M.k?"vt_say_less":"vt_say_more"))}
/* a time asked in words (Ask, round P10.7e: "a 20-minute route", "only 30 more minutes"): the notch nearest it (route-plan.js
   routeNotchFor over this route's plan, or its time left during a tour), never a cut; said: Azu's word. Returns {k, secs} */
function vtTargetNear(id,secs,said){var M=vtModel(id);if(!M)return null;var k=routeNotchFor(M.plan.order,secs,M.plan.frame,DEPTH_LEVELS).k;vtSetTarget(id,M.ns[k],said||"");return{k:k,secs:M.ns[k]}}
function vtLevel(id,l){var M=vtModel(id);if(!M)return;var k=M.plan.levels.notch[l];vtSetTarget(id,M.ns[k],TXT("vt_say_"+l))}
/* Fun's buttons: about a minute each, at least one block */
function vtFunStep(id,d){var M=vtModel(id);if(!M)return;if(d<0&&M.k<=0){vtNotch(id,-1);return}var k=routeNotchBy(M.ns,M.k,d*60);if(k===M.k)return;vtSetTarget(id,M.ns[k],k===0?TXT("vt_say_min"):TXT(d<0?"vt_say_less":"vt_say_more"))}

/* ----- the time left during a tour (V7): only the places to come change ----- */
/* apply a new time left or places out to the running route: the places to come refilled (their keep and Tell me more parts, read when each
   stop starts), the place playing now and the ones done untouched; Azu says it once (the tour's words) */
function vtLeftApply(R,ch,said){var id=R.id,M0=vtModel(id),was=vtLeftSecs(M0);R.left=Object.assign({target:null},R.left||{},ch.target!=null?{target:ch.target}:{});
  if(ch.out){var ctx=rtCtx(R,rtHere()),before=routeNext(R.state);R.state=routeReduce(R.state,{type:"out",out:ch.out},ctx);rtSave(R);
    var nx=routeNext(R.state);if(R.phase==="link"&&nx&&nx!==before)rtLinkStart(rtIdx(R,nx),rtLinkLine(R.stops[R.i].place,nx))}
  var M=vtModel(id);M.plan.stops.forEach(function(s){var k=rtIdx(R,s.place);if(k>=0)R.plan.stops[k]=Object.assign({},s,{ctx:R.plan.stops[k]&&R.plan.stops[k].ctx,i:k})});
  (R.state.out||[]).forEach(function(p){var k=rtIdx(R,p);if(k>=0)R.plan.stops[k]={place:p,card:R.stops[k].card,keep:[],more:[],secs:0,i:k}});
  var now=vtLeftSecs(M);R.plan.left=now;ui.vt.said=said||"";emit("route.refilled",id,M.coming.slice());rtLog("route_refilled",R,"about "+vtMin(now)+" min left");
  // the tour's words, said (a time changed; a place out or back keeps its balloon): less time or more time for the places to come
  if(!ch.out&&Math.abs(now-was)>1){var l2=TXT(now<was?"vt_left_less":"vt_left_more");stopSpeech();say(l2,function(){},function(){},{owner:"world/time-panel"});ui.vt.said=l2}
  vtRepaint(id)}

/* ----- the notice past the time picked (V7): once a place, at a place's end, information only ----- */
/* the plan's seconds through the places done (their stops and the links between them) */
function vtPlannedThrough(R){var d=R.state.done,t=0;d.forEach(function(id,i){var s=R.plan.stops[rtIdx(R,id)];if(s)t+=s.secs;if(i)t+=rtSecs(rtLinkLine(d[i-1],id))+ROUTE_FLEX.walk_s});return t}
on("route.afterStop",function(R){var at=R.state.last;if(!at)return;R.overTold=R.overTold||[];var n=routeOverNotice({t0:R.state.t0,planned:vtPlannedThrough(R),at:at,told:R.overTold},rtNow());if(!n)return;
  R.overTold.push(at);vtOverShow(n.min)});
function vtOverLine(min){return fmt(TXT("vt_over"),fmtNum(min))}
function vtOverShow(min){vtOverHide();var line=vtOverLine(min),w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"status",hook:"rt-offer vt-over",actions:[{label:TXT("vt_title"),kind:"soft",size:"s",width:"full",icon:"clock",attrs:' data-vt="left"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);emit("route.over",min);say(line,function(){},function(){},{owner:"world/time-panel"});ui.vt.overT=setTimeout(vtOverHide,ROUTE_FLEX.offer_s*2000)}
function vtOverHide(){clearTimeout(ui.vt.overT);ph.querySelectorAll(".vt-over").forEach(function(x){x.remove()})}
on("route.ended",vtOverHide);

/* ----- the hosts' doors: Explore's route rows, the start balloon, the Mini's Stops ----- */
on("route.rowTools",function(h,r){if(rtStoryOf(r))return h;return h+compHtml("iconButton",{icon:"clock",size:"s",kind:"plain",aria:TXT("vt_title"),attrs:' data-vtopen="'+esc(r.id)+'"'})});
/* the first stop's balloon: the finish time and Change the time (the late joiner's place: the visitor's own time) */
function vtBalloon(){var R=ui.route,w=ui.wt;if(!R||R.phase!=="stop"||R.state.done.length||!rtStopNow()||w&&w.link)return"";var M=vtModel(R.id);if(!M)return"";var s=vtLeftSecs(M);
  return'<small class="wt-ballfar vt-ballt">'+esc(fmt(TXT("vt_time"),fmtNum(vtMin(s)),vtClock(rtNow()+s*1000)))+'</small>'+compHtml("chip",{label:TXT("vt_title"),kind:"suggestion",icon:"clock",attrs:' data-vt="left"'})}
on("wt.balloon",function vtBallJoin(){var h=vtBalloon(),older=answerBelow("wt.balloon",vtBallJoin);if(!h)return older;return(older||"")+h});
/* the Mini's Stops: the time left and Change the time */
on("route.listHead",function(h,R){var M=vtModel(R.id);if(!M)return h;var s=vtLeftSecs(M);return h+'<div class="vt-lefthead"><b class="'+compCls("type",["caption"])+'">'+esc(fmt(TXT("vt_left"),fmtNum(vtMin(s)),vtClock(rtNow()+s*1000)))+'</b>'+
  compHtml("chip",{label:TXT("vt_title"),kind:"suggestion",icon:"clock",attrs:' data-vt="left"'})+'</div>'});

/* ----- the taps, the keys and the slider's drag ----- */
function vtIdOf(t){var p=t.closest(".vt-panel");return p?p.dataset.vtid:ui.vt.sheet?ui.vt.sheet.id:ui.route?ui.route.id:""}
ph.addEventListener("click",function(e){var o=e.target.closest&&e.target.closest("[data-vtopen]");if(o){e.stopPropagation();e.preventDefault();feedback("tap");vtSheetOpen(o.dataset.vtopen);return}
  var t=e.target.closest&&e.target.closest("[data-vt]");if(!t||!ph.contains(t))return;e.stopPropagation();e.preventDefault();var k=t.dataset.vt,id=vtIdOf(t),M;
  if(k==="left"){feedback("tap");vtOverHide();if(ui.route)vtSheetOpen(ui.route.id);return}if(k==="close"||k==="done"){feedback("tap");vtSheetClose();return}
  if(k==="go"){feedback("done");var gid=ui.vt.sheet&&ui.vt.sheet.id;vtSheetClose(true);if(gid)rtStart(gid,{why:"explore"});return}
  if(k==="mine"){feedback("done");var mid=ui.vt.sheet&&ui.vt.sheet.id;vtSheetClose(true);if(mid&&mineMakeIt(mid))mineSheetOpenSaid();return}
  if(t.getAttribute("aria-disabled")==="true"&&k.indexOf("place|")!==0){feedback("tap");if(k==="less")vtNotch(id,-1);return}
  feedback("tap");if(k.indexOf("lvl|")===0){vtLevel(id,k.slice(4));return}if(k.indexOf("place|")===0){vtToggle(id,k.slice(6));return}
  M=vtModel(id);if(!M)return;if(k==="dn")vtNotch(id,M.k-1);else if(k==="up")vtNotch(id,M.k+1);else if(k==="less")vtFunStep(id,-1);else if(k==="more")vtFunStep(id,1)},true);
/* My list's sheet after Make it mine, with Azu's word */
function mineSheetOpenSaid(){var s=ui.mine.said;mineSheetOpen();ui.mine.said=s;minePaint()}
/* the slider: a drag moves the thumb notch by notch (applied on release), the keys one notch (Home, End the ends) */
ph.addEventListener("pointerdown",function(e){var t=e.target.closest&&e.target.closest("[data-vtslide]");if(!t)return;e.preventDefault();e.stopPropagation();var id=t.dataset.vtslide,n=+t.dataset.vtn,r=t.getBoundingClientRect(),k=-1,
    th=t.querySelector(".ts-slider__thumb"),fill=t.querySelector(".ts-slider__fill"),put=function(x){k=Math.round(Math.max(0,Math.min(1,(x-r.left)/r.width))*(n-1));var pc=(n>1?k/(n-1)*100:0).toFixed(1)+"%";if(th)th.style.left=pc;if(fill)fill.style.width=pc;
      var M=vtModel(id),box=t.closest(".vt-sheet,.mine-body,.vt-panel"),v=box&&box.querySelector("[data-vttime]");if(M&&v)v.textContent=vtHeadText(M,M.ns[k]||0)};put(e.clientX);
  var mv=function(ev){put(ev.clientX)},up=function(){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up);if(k>=0)vtNotch(id,k)};
  document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)},true);
ph.addEventListener("keydown",function(e){var t=e.target.closest&&e.target.closest("[data-vtslide]");if(!t)return;var id=t.dataset.vtslide,M=vtModel(id);if(!M)return;var k=M.k,n=M.ns.length;
  var to=e.key==="ArrowLeft"||e.key==="ArrowDown"?k-1:e.key==="ArrowRight"||e.key==="ArrowUp"?k+1:e.key==="Home"?0:e.key==="End"?n-1:null;if(to==null)return;e.preventDefault();vtNotch(id,to);
  var s=ph.querySelector('[data-vtslide="'+id+'"]');if(s)s.focus()},true);

/* ----- the voice registry: the tour's words of the visitor's time (less and more time for the places to come; the notice past the time
   picked: Fun's with no number, Expert's at 1-10 minutes) ----- */
on("voice.lines",function(V){var O="world/time-panel";V.auds(function(a){var at=" ("+(AUDN[a]||a)+")";V.add(O,"The time left · less time"+at,TXT("vt_left_less"));V.add(O,"The time left · more time"+at,TXT("vt_left_more"));
  if(a==="fun")V.add(O,"The time left · past the time picked"+at,vtOverLine(5));else for(var m=1;m<=10;m++)V.add(O,"The time left · "+m+" min past the time picked"+at,vtOverLine(m))})});

/* ----- the Editor: 6.0 › Routes' passive line (the visitor's time) ----- */
on("expShared.rows",function(h){return h+vtRulesRow()});
function vtRulesRow(){return rowRo("The visitor's time","The visitor sets the time (Quick, Normal, Deep or any step between, block by block) and may take places out. Nothing is cut for them. During a tour only the places still to come change; past their time, Azu says it once a place, with Change the time.",
  "Fixed rules in code (call 143 h, j; study _4.6.1 V5-V7): no setting. The panel's words are edited in place (owner Experiences › The visitor's time). Unity: RoutePlanner.Refill, RoutePlanner.OverNotice (PROPOSED).")+ownbar("exp:time")+ownPanels("exp:time")}
