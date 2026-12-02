/* The weave: the story spine of a route (round 80 % Stories, calls 178, 196; study _4.9 P4, §5.5; the rules: world/story-shelf-plan.js
   routeSpine, routeTeaser). On a route of places (the wall tour, a topic route; a story route is a story already), the guide threads the
   visit's stories through its stops, with no second script:
   - the hook: the first stop's opening line ends on the finale's story's tease ("Why isn't the great palace there anymore? By the end,
     you'll know"), and the route's end line pays it off (its gist);
   - the teasers: on a link, at most two a route (Fun one, Quick none), the next stop's story teased ("Keep an eye on the river ahead…"),
     paid off at the very next stop's opening (its gist); a teaser is said only when its stop is the one walked to next (committed on
     route.link), so none is left open;
   - the callback: the end line recalls the first teaser's story ("Remember the two ravens on the river?…");
   - once a tour, a cameo: at the first stop of a story with a cameo (S1: Pombal at the palace), after its stop the guide wears the prop
     and the cameo speaks in the cameo voice ("as he might have said"), then the guide's own line, then the link goes on.
   Experiences › 6.0 › Stories › The thread (On / Off) switches it. Unity PROPOSED: RouteSpineRule (plain C#) read by RouteRunner at the
   same moments (a stop's start and end, a link). */
D.wall.storyRules={thread:true};
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.storyRules\\.|"));
/* the thread for a route: On (6.0), a route of places (not a story route) */
function swvOn(R){var r=R&&rtRoute(R.id),T=D.wall.storyRules||{};return!!r&&r.type!=="story"&&T.thread!==false&&T.thread!=="false"}
/* the stories as the spine reads them (their words present, their first place, the finale's, their cameo's place, a story route's) */
function swvStories(){return(D.wall.stories||[]).map(function(x){var sto=storyOf(x.id),cam=(x.beats||[]).filter(function(b){return b.teller&&b.teller.who})[0],w=cam?storyBeatWhere(cam,sto):null;
  return{id:x.id,first:storyPlaces(sto)[0]||"",tease:!!x.tease,gist:!!x.gist,callback:!!x.callback,finale:storyReach(sto).some(function(r){return r.kind==="finale"}),cameo:w?w.place:"",
    route:(D.wall.routes||[]).some(function(r){return r.story===x.id})}})}
function swvCtx(R){return{aud:audienceNow()==="fun"?"fun":"expert",len:R.len,lang:langNow().lang}}
function swvWord(id,k,R){var x=storyOf(id);return x?storyWord(x[k],swvCtx(R)):""}
/* the route's weave, made at its first stop: the hook and the cameo planned; the teasers chosen link by link */
function swvOf(R){if(!R.weave){var sp=routeSpine(R.stops.map(function(s){return s.place}),swvStories(),stMem(),swvCtx(R));R.weave={hook:sp.hook,cameo:sp.cameo,teased:{},paid:{},order:[],pending:null,cameoDone:false,said:[]}}return R.weave}
function swvSaid(R,k,t){if(t)R.weave.said.push(k+": "+t)}
/* a stop starts (after wall-route.js has made its entry and exit): the hook at the first stop, a teaser's payoff, the end's payoff and callback */
on("route.entryLine",function(line,R,pl){if(!R||!R.starting||!swvOn(R)||!pl)return line;var W=swvOf(R);
  if(!W.hookSaid&&W.hook){var h=swvWord(W.hook,"tease",R);if(h){line=(line?line+" ":"")+h;W.hookSaid=true;swvSaid(R,"hook",h)}}
  var t=W.teased[pl];if(t&&!W.paid[pl]){var g=swvWord(t,"gist",R);if(g){line=(line?line+" ":"")+g;W.paid[pl]=t;swvSaid(R,"payoff",g)}}return line});
on("route.exitLine",function(line,R){if(!R||!R.starting||!swvOn(R)||!R.weave||R.exitKind!=="end")return line;var W=R.weave,end=[];if(W.hook&&W.hookSaid)end.push(swvWord(W.hook,"gist",R));
  var cb=W.order[0]&&depthTrait("asides",R.len)?swvWord(W.order[0],"callback",R):"";if(cb)end.push(cb);end=end.filter(Boolean);if(!end.length)return line;swvSaid(R,"end",end.join(" "));return(line?line+" ":"")+end.join(" ")});
/* a stop ends: once a tour the cameo (held here, then the route goes on); else the teaser for the stop walked to next, said on the link */
on("route.afterStop",function(R,nx){if(!swvOn(R)||!R.weave)return;var W=R.weave,cur=R.stops[R.i]&&R.stops[R.i].place;
  if(W.cameo&&!W.cameoDone&&W.cameo.place===cur){W.cameoDone=true;swvCameo(R,W.cameo.story);return true}
  if(!nx||W.pending&&W.pending.place===nx&&R.linkLine===W.pending.line)return;var max=R.len==="quick"?SHELF_RULES.teasers.quick:SHELF_RULES.teasers[swvCtx(R).aud];if(W.order.length>=max)return;
  var used={};W.order.forEach(function(id){used[id]=1});if(W.hook)used[W.hook]=1;var t=routeTeaser(swvStories(),nx,stMem(),used);if(!t)return;var tz=swvWord(t.id,"tease",R);if(!tz)return;
  var base=R.linkLine||(R.exitKind!=="link"||nx!==R.saidNext?rtLinkLine(cur,nx):"");R.linkLine=(base?base+" ":"")+tz;W.pending={place:nx,story:t.id,line:R.linkLine,tease:tz}});
/* the link starts (the event, its stop's index; route.link is also wall-route.js's first answer, called with the route: not ours): the teaser
   said is committed to the stop it walks to (paid off there) */
on("route.link",function(k){if(typeof k!=="number")return;var R=ui.route,W=R&&R.weave;if(!W||!W.pending)return;var to=R.stops[k]&&R.stops[k].place;if(to===W.pending.place){W.teased[to]=W.pending.story;W.order.push(W.pending.story);swvSaid(R,"teaser",W.pending.tease)}W.pending=null});
/* the cameo (F6, once a tour): the guide wears the prop, the cameo's line in the cameo voice (its card: who, as he might have said), the
   guide's own line after it; then the route goes on (rtAfterStop) */
function swvCameo(R,id){var sto=storyOf(id),b=(sto.beats||[]).filter(function(x){return x.teller&&x.teller.who})[0],c=swvCtx(R);if(!b){if(!rtAfterStop(R))rtTourEnd();return}
  var who=storyWord(b.teller.who,c),line=storyBeatLine(b,c),after=storyWord(b.after,c),rc=storyCameoRecipe(b.teller),done=false,
    back=function(){if(done)return;done=true;if(G.azProp&&G.azProp.by==="route")azPropOff();if(ui.route===R&&!rtAfterStop(R))rtTourEnd()},
    show=function(t){stopSpeech();G.tpText=t;renderGuide(t)};
  R.weave.cameoAt={story:id,beat:b.id,who:who};swvSaid(R,"cameo",who+": "+line);if(b.teller.prop)azPropWear(b.teller.prop,"route");emit("weave.cameo",R.weave.cameoAt);
  show(who+" ("+TXT("st_as_said")+"): “"+line+"”");say(line,function(i){markWord(i,null)},function(){if(ui.route!==R){back();return}if(G.azProp&&G.azProp.by==="route")azPropOff();
    if(!after){back();return}show(after);say(after,function(i){markWord(i,null)},back);setTimeout(back,rtSecs(after)*1000+2500)},rc?{recipe:rc}:undefined);
  setTimeout(back,(rtSecs(line)+rtSecs(after))*1000+6000)}
/* the voice registry: the weave's words are each story's (world/story-show.js registers its tease, gist and callback) */

/* ----- the Editor: Experiences › 6.0 Shared rules › Stories (_4.9 §5.6) ----- */
function swvLine(){var r=rtRoute("wall_tour");if(!r)return"";var sp=routeSpine(rtStops(r).map(function(s){return s.place}),swvStories(),storyMemNew(),{aud:audienceNow()==="fun"?"fun":"expert",len:lengthNow()}),nm=function(id){var x=storyOf(id);return x?storyWord(x.name,stCtx()):id};
  return"A tour of the wall: the hook "+(sp.hook?nm(sp.hook):"none")+" · teasers "+(sp.teasers.length?sp.teasers.map(function(t){return nm(t.story)+" before "+rtName(t.place)}).join(", "):"none")+" · the callback "+(sp.callback?nm(sp.callback):"none")+" · the cameo "+(sp.cameo?nm(sp.cameo.story)+" at "+rtName(sp.cameo.place):"none")}
edPart("exp:storyrules",function(){return fo("exp:storyrules",'Stories <span class="sub">· the rules every story keeps, and the thread through a route</span>',null,function(){
  return rowRo("The reel's limits","≤ 280 characters on screen a beat (text L 140) · ≤ 8 beats at Normal · never plays the next story by itself · ends on Look up","Code declarations (_4.9 §5.8): the same for every wall, so none is a setting.")+
    row("The thread",pseg("D.wall.storyRules.thread",["true","false"],["On","Off"]),"On a route of places (A tour of the wall, a topic route): the first stop ends on a question the finale answers (the finale's story), at most two teasers each paid off at the very next stop (Fun one, Quick none), the end recalls the first one, and once a tour a cameo. The words are each story's own (its tease, its payoff, its callback: 6.4). Off: the route tells its places only. Unity: RouteSpineRule (PROPOSED).")+
    rowRo("The thread now",swvLine(),"Passive, for the scope bar's visitor: what the wall tour would weave (stories already heard this visit are never teased).")+
    rowRo("The end's pace","Never two stories in a row ending on an ask (a question, myth or fact): the second one's answer is told, not asked","A fixed rule (§5.8 rule 9): the planner checks it from the visit's memory.")+
    rowRo("The story offer","A story's first place held in view 12 s (6.0 › Routes › The ambient offer's Look for) · at most one story offer every 4 minutes · never a story heard or already offered · through the one pace (6.0 › Offers)","Passive: one owner of the unprompted offers; the story is offered before the place's own tour when its first place is the one looked at.")},2)});
COMP["exp:storyrules"]=["Experiences","Shared rules › Stories"];
/* each row's demo: A tour of the wall on the preview phone (its first stop's opening ends on the hook) */
rowDemos({"D.wall.storyRules.thread":{wall:true,wait:0,act:function(){if(G.story)storyEnd("the Editor's demo");if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);rtPoseAt("arched_gate");rtStart("wall_tour",{why:"the Editor's demo"})},ring:".wt-ball|.mainc"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("story.teaser",{cls:"offer",priority:12,pace:"own",name:"Story weave teasers (up to 2) and their callback",node:"6.2",unity:"StoryWeaveRule"});
