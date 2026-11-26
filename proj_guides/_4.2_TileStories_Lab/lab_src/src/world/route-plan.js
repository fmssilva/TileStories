/* A route's pure rules (round P10.0, call 118; study _4.5 §4 T1, T2, T4, §5.1-5.2; pure, Node-testable, no page; Unity, all PROPOSED:
   WallRoute (a ScriptableObject: who leads, the visit lengths it plays at, its stops), RouteStop, WallRouteBuilder.FromPlaces,
   VisitPlanner, StopTrimRule, RouteLink).
   - One route record for tours and circuits (call 118 a): who leads (Azu; You, in order; You, open), its stops (a place and its card,
     each with a budget, an entry and an exit), the visit lengths it plays at. Only Azu leads in this round; the other two are declared.
   - The automatic route "A tour of the wall" (T2): the places with a card, one stop per card (a card's own place first, else the first
     along the wall), left to right along the wall, since that is how people walk. A new place with a card joins it by itself.
   - The planner (call 118 e, Q3: a place's tour shrinks automatically inside a route): for Quick and Classic, each stop's budget (a
     stop's telling at most, study §5.2's starting values) and what plays in it: the visit length's tags first (the caller's), then the
     budget: the entry and the exit always (their words are the route's), the stop's show always (the step the wall acts), then the
     steps in their order while they fit, the first that does not fit cut at a sentence end (never a step that asks), the rest left out. */
var ROUTE_WHO=[{key:"azu",name:"Azu",plays:true},{key:"ordered",name:"You, in order",plays:false},{key:"open",name:"You, open",plays:false}];
/* each visit length's pace (seconds): a stop's telling at most and a link's walk (the phone may come down); Deep comes with the full
   planner (P10.2, App › 1.1's length rows) */
var ROUTE_PACE={quick:{stop:60,walk:12},classic:{stop:120,walk:20}};
/* a step that asks the visitor (a Request, a Quiz) is given this much more for the answer */
var ROUTE_ASK_S=8;
/* the automatic route's stops: places [{id, card, point, soon, pos}], known(card) whether the card exists. Returns [{place, card}] */
function routeFromPlaces(places,known){var by={},order=[];
  (places||[]).forEach(function(p){if(!p||!p.card||p.soon||known&&!known(p.card))return;var c=p.card,cur=by[c];
    // the card's own place (its point names the card) wins; else the first along the wall
    if(!cur){by[c]=p;order.push(c)}else if(cur.point!==c&&(p.point===c||p.pos.x<cur.pos.x))by[c]=p});
  return order.map(function(c){return by[c]}).sort(function(a,b){return a.pos.x-b.pos.x||a.pos.y-b.pos.y}).map(function(p){return{place:p.id,card:p.card}})}
/* the way from one place to the next along the wall: right or left, or up or down when the climb is larger than the walk */
function routeLinkDir(a,b){var dx=b.pos.x-a.pos.x,dy=b.pos.y-a.pos.y;if(Math.abs(dy)>Math.abs(dx))return dy<0?"up":"down";return dx<0?"left":"right"}
/* a stop's steps trimmed to its budget (s). steps: [{id, act, secs, cuts (the seconds of its first 1, 2, … sentences), show, ask}] in the
   tour's order, after the visit length's tags; o.entry the entry line's seconds. Returns {keep: [ids in order], cut: {id: sentences kept},
   secs (the stop's telling as planned), over (the show alone passes the budget)} */
function routeStopTrim(steps,budget,o){o=o||{};var keep={},cut={},secs=+o.entry||0,show=null;
  var own=function(s){return s.act==="teaser"||s.act==="end"},cost=function(s){return(+s.secs||0)+(s.ask?ROUTE_ASK_S:0)};
  steps.forEach(function(s){if(own(s))keep[s.id]=true});
  steps.forEach(function(s){if(!show&&s.show&&!own(s)){show=s;keep[s.id]=true;secs+=cost(s)}});
  var full=false;steps.forEach(function(s){if(keep[s.id]||full)return;var c=cost(s);
    if(secs+c<=budget){keep[s.id]=true;secs+=c;return}
    // the first that does not fit: cut at a sentence end, its first sentences that still fit (a step that asks is never cut)
    var cs=s.cuts||[],k=0;if(!s.ask&&cs.length>1)while(k<cs.length-1&&secs+cs[k]<=budget)k++;
    if(k>0){keep[s.id]=true;cut[s.id]=k;secs+=cs[k-1]}full=true});
  return{keep:steps.filter(function(s){return keep[s.id]}).map(function(s){return s.id}),cut:cut,secs:secs,over:!!show&&(+o.entry||0)+cost(show)>budget}}
/* the route planned for a visit length: stops [{place, card}]; o.steps(stop, i) the stop's steps (as routeStopTrim takes them), o.entry(i)
   the entry line's seconds at stop i, o.link(i) the link line's seconds from stop i to the next. Returns {len, pace, stops: [{place,
   card, budget, trim, secs}], links: [{from, to, secs}], secs, min}; a length with no pace yet (Deep): {len, later: true} */
function routePlan(stops,len,o){var pace=ROUTE_PACE[len];if(!pace)return{len:len,later:true};var total=0,links=[];
  var out=stops.map(function(st,i){var tr=routeStopTrim(o.steps(st,i),pace.stop,{entry:o.entry?o.entry(i):0});total+=tr.secs;return{place:st.place,card:st.card,budget:pace.stop,trim:tr,secs:tr.secs}});
  // the walk: the measured metres at the visitor's pace once the wall's scale is verified (o.walk, round P10.1), else the length's token
  for(var i=0;i<stops.length;i++){var wk=i<stops.length-1?(o.walk&&o.walk(i)!=null?o.walk(i):pace.walk):0,ls=(o.link?o.link(i):0)+wk;links.push({from:stops[i].place,to:i<stops.length-1?stops[i+1].place:null,secs:ls,walk:wk});total+=ls}
  return{len:len,pace:pace,stops:out,links:links,secs:total,min:Math.max(1,Math.round(total/60))}}

/* ----- The flexible route (round P10.1, call 121; study _4.5.1 §4.1-§4.3; pure, Node-testable; Unity, all PROPOSED: RoutePlanner, plain
   C# with the same fixtures in EditMode tests, and RouteState). One planner and one rule: each time it plans, it orders the stops left
   by a cost, the walking, plus a small extra for each link against the author's order, plus a long first walk counted double. Starting
   anywhere falls out of it: on a long wall the nearest stop, the nearer end, then the other end; on a short wall the author's order.
   It plans only at clear moments (the start, a stop's end, a jump, a skip, a detour's end, a walk past the next stop, a long dwell on
   another stop), never in the middle of a stop, and it never says "recalculating": the line and the pointer simply change.
   A planner stop: {id (its place), idx (the author's order), m (metres along the wall), role: "" | "opens" | "finale" | "both"}. */
/* the tokens, set once (the values live here; 6.1 shows them as a passive line): the pace (m/s), the story weight (s a link against the
   author's order: about 1 m of walking, it only breaks near-ties), the first walk's weight (+1: counted double, a silent wait), the
   exact search's size, the cut stop's thresholds (done at its show and 70 % heard, fresh under 20 %), the offer after a detour, the route
   kept visible, a pause and a walk-off becoming Stopped, the sentence's resume, the ambient pivot's dwell, a walk past the next stop, a
   section and the Lab's real length (C5) */
var ROUTE_FLEX={pace:0.5,story:2,near:1,exact:12,done:0.7,fresh:0.2,offer_s:8,kept_s:120,pause_s:120,walkoff_s:120,sentence_s:120,pivot_s:12,past_m:1.5,section_m:2.8,real_m:22.5};
/* a wall point's metres along the wall: wall {plane, lengthM} */
function routeMetres(pos,wall){return pos.x/wall.plane.w*wall.lengthM}
/* the walk (s) for some metres at the pace */
function routeWalkSecs(m,pace){return Math.abs(m)/(pace||ROUTE_FLEX.pace)}
/* the order kind, derived, never stored as a choice: kept (Type: Story), free (You, open), flexible (otherwise) */
function routeKind(route){return route&&route.type==="story"?"kept":route&&route.who==="open"?"free":"flexible"}
/* the story weight a kind gives a link against the author's order */
function routeStoryW(kind){return kind==="kept"?Infinity:kind==="free"?0:ROUTE_FLEX.story}
/* the work plan's names, derived and read-only (the report and the analytics) */
function routeTaxonomy(route){var k=routeKind(route);return{circuit_type:"gauntlet",entry_point_strategy:k==="kept"?"ordered_strict":"nearest_flexible",traversal_rule:"bidirectional",completion_rule:k==="kept"?"visit_in_order":"visit_all"}}
/* the stops still to play: not done and not skipped (a partial stop is left) */
function routeLeft(stops,st){var d=(st&&st.done)||[],sk=(st&&st.skipped)||[];return stops.filter(function(s){return d.indexOf(s.id)<0&&sk.indexOf(s.id)<0})}
/* a link's cost (s): a the stop it leaves, or null for the first walk from ctx.here (counted 1 + near times: a long first walk with
   nothing told is waiting); b the stop it reaches; untold the stops still to tell (the pins left out: a finale is passed on purpose).
   The same waiting rule on every later link: walking past a stop still to tell counts 1 + near times from that stop on (the sweep's
   "tell the stops as you pass them"; it is time walked with nothing told while a place was right there) */
function routeLinkCost(a,b,ctx,untold){var pace=ctx.pace||ROUTE_FLEX.pace,near=ctx.near!=null?ctx.near:ROUTE_FLEX.near;
  if(!a)return ctx.here==null?0:Math.abs(ctx.here-b.m)/pace*(1+near);
  var lo=Math.min(a.m,b.m),hi=Math.max(a.m,b.m),E=1e-9,past=null;(untold||[]).forEach(function(u){if(u===a||u===b||u.m<=lo+E||u.m>=hi-E)return;if(!past||Math.abs(u.m-a.m)<Math.abs(past.m-a.m))past=u});
  var back=b.idx<a.idx;return Math.abs(a.m-b.m)/pace+(past?Math.abs(b.m-past.m)/pace*near:0)+(back?(ctx.story!=null?ctx.story:ROUTE_FLEX.story):0)}
/* a whole order's cost, its backward links and metres (the first walk from ctx.here; the end's walk back to the hub when one opens and
   ends); pins the stops the waiting rule leaves out */
function routeCost(seq,ctx,pins){var c=0,b=0,m=0,pace=ctx.pace||ROUTE_FLEX.pace,pn=pins||[];for(var i=0;i<seq.length;i++){var a=i?seq[i-1]:null,ut=seq.slice(i+1).filter(function(x){return pn.indexOf(x)<0});c+=routeLinkCost(a,seq[i],ctx,ut);if(a){m+=Math.abs(a.m-seq[i].m);if(seq[i].idx<a.idx)b++}else if(ctx.here!=null)m+=Math.abs(ctx.here-seq[i].m)}
  if(ctx.hubM!=null&&seq.length){var e=Math.abs(seq[seq.length-1].m-ctx.hubM);c+=e/pace;m+=e}return{c:c,b:b,m:m}}
/* the tie-break: the lower cost, then fewer backward links, then the author's order (the sequence of idx, compared in turn) */
function routeBetter(x,y){var E=1e-6;if(!y)return true;if(x.c<y.c-E)return true;if(x.c>y.c+E)return false;if(x.b!==y.b)return x.b<y.b;
  for(var i=0;i<x.seq.length;i++){if(x.seq[i].idx!==y.seq[i].idx)return x.seq[i].idx<y.seq[i].idx}return false}
/* the exact search (Held-Karp over the free stops): from `from` (a stop already placed first, or null: the visitor's place), ending
   before `to` (a pinned last stop, or null). The cost adds up link by link, so the dynamic programme over subsets is exact, the ties
   included (equal prefixes keep the same suffixes) */
function routeExact(mid,from,to,ctx){var n=mid.length,N=1<<n,dp=new Array(N),i,j,mask;if(!n)return[];
  for(mask=0;mask<N;mask++)dp[mask]=new Array(n);
  var untold=function(mk){return mid.filter(function(x,q){return!(mk&(1<<q))})};
  for(j=0;j<n;j++){var c0=routeLinkCost(from,mid[j],ctx,untold(1<<j));dp[1<<j][j]={c:c0,b:from&&mid[j].idx<from.idx?1:0,seq:[mid[j]]}}
  for(mask=1;mask<N;mask++)for(j=0;j<n;j++){var cur=dp[mask][j];if(!cur)continue;for(i=0;i<n;i++){if(mask&(1<<i))continue;var nm=mask|(1<<i),
      cand={c:cur.c+routeLinkCost(mid[j],mid[i],ctx,untold(nm)),b:cur.b+(mid[i].idx<mid[j].idx?1:0),seq:cur.seq.concat([mid[i]])};if(routeBetter(cand,dp[nm][i]))dp[nm][i]=cand}}
  var best=null;for(j=0;j<n;j++){var d=dp[N-1][j];if(!d)continue;var end=to?{c:d.c+routeLinkCost(mid[j],to,ctx),b:d.b+(to.idx<mid[j].idx?1:0),seq:d.seq.concat([to])}:d;
    if(ctx.hubM!=null){var last=end.seq[end.seq.length-1];end={c:end.c+Math.abs(last.m-ctx.hubM)/(ctx.pace||ROUTE_FLEX.pace),b:end.b,seq:end.seq}}if(routeBetter(end,best))best=end}
  return to?best.seq.slice(0,-1):best.seq}
/* above the exact search's size: the sweep (the nearer end first, telling the stops on the way, then the other end), then 2-opt */
function routeSweep(mid,from,to,ctx){var h=from?from.m:ctx.here!=null?ctx.here:mid.reduce(function(a,s){return Math.min(a,s.m)},Infinity),L=Infinity,R=-Infinity;
  mid.forEach(function(s){L=Math.min(L,s.m);R=Math.max(R,s.m)});var leftFirst=h-L<=R-h,
    a=mid.filter(function(s){return leftFirst?s.m<=h:s.m>h}).sort(function(x,y){return leftFirst?y.m-x.m||x.idx-y.idx:x.m-y.m||x.idx-y.idx}),
    b=mid.filter(function(s){return leftFirst?s.m>h:s.m<=h}).sort(function(x,y){return leftFirst?x.m-y.m||x.idx-y.idx:y.m-x.m||x.idx-y.idx}),seq=a.concat(b);
  var full=function(q){return(from?[from]:[]).concat(q,to?[to]:[])},score=function(q){var f=full(q),r=routeCost(f,ctx,[from,to]);r.seq=f;return r},cur=score(seq),better=true;
  while(better){better=false;for(var i=0;i<seq.length-1;i++)for(var k=i+1;k<seq.length;k++){var t=seq.slice(0,i).concat(seq.slice(i,k+1).reverse(),seq.slice(k+1)),s2=score(t);if(routeBetter(s2,cur)){seq=t;cur=s2;better=true}}}
  return seq}
/* the order of least total cost for the stops left. ctx {kind, here (m, or null: no position), pace, story, near, hubM, force (a stop
   the visitor chose: it comes first)}. Returns {order: [ids], cost, backs, walkM, why: "in order" | "nearer end first" | "back for the
   finale" | "opens first" | "from here" | "your choice"} */
function routeOrder(left,ctx){ctx=Object.assign({kind:"flexible"},ctx||{});if(ctx.story==null)ctx.story=routeStoryW(ctx.kind);
  var pins=[],byIdx=left.slice().sort(function(a,b){return a.idx-b.idx}),out=function(seq,why){var r=routeCost(seq,ctx,pins);return{order:seq.map(function(s){return s.id}),cost:r.c,backs:r.b,walkM:r.m,secsWalk:r.m/(ctx.pace||ROUTE_FLEX.pace),why:why}};
  if(!left.length)return out([],"in order");
  var force=ctx.force?left.filter(function(s){return s.id===ctx.force})[0]:null;
  // kept (a story) or no position: the author's order, no search (a jump still goes first)
  if(ctx.kind==="kept"||ctx.here==null&&!force){var q=force?[force].concat(byIdx.filter(function(s){return s!==force})):byIdx;return out(q,force?"your choice":"in order")}
  // the pins: a stop that opens comes first (unless the visitor chose another), a finale last
  var opens=force||byIdx.filter(function(s){return s.role==="opens"||s.role==="both"})[0]||null,fin=byIdx.filter(function(s){return s.role==="finale"&&s!==opens}).pop()||null;
  pins=[opens,fin].filter(Boolean);var mid=left.filter(function(s){return s!==opens&&s!==fin}),c2=Object.assign({},ctx);if(force){c2.here=force.m}
  var body=mid.length<=ROUTE_FLEX.exact?routeExact(mid,opens,fin,c2):routeSweep(mid,opens,fin,c2),seq=(opens?[opens]:[]).concat(body,fin?[fin]:[]);
  var r=out(seq,"");if(force){r.why="your choice";return r}
  var inOrder=seq.every(function(s,i){return!i||s.idx>seq[i-1].idx}),pre=fin&&seq.length>1?seq[seq.length-2]:null;
  r.why=inOrder?"in order":fin&&pre&&Math.abs(pre.m-fin.m)>ROUTE_FLEX.section_m?"back for the finale":opens&&opens.role!==""?"opens first":r.backs>0?"nearer end first":"from here";return r}
/* the next stop: the plan's first (the pointer, the line's lit stretch and the link all read it) */
function routeNext(st){return st&&st.order&&st.order.length?st.order[0]:null}
/* the stop that was cut: run {show (its show played; true when it has none), heard (s), kept (s planned), entryOnly}. Done at its show and
   70 % heard (it ticks, never replayed); fresh under 20 % or only its entry line (from its teaser again); partial otherwise (its step and
   sentence kept: within 2 min at the sentence, later after "Where we were: …") */
function routeCutState(run){var k=run.kept>0?run.heard/run.kept:0;if(run.show&&k>=ROUTE_FLEX.done)return"done";if(run.entryOnly||k<ROUTE_FLEX.fresh)return"fresh";return"partial"}
/* a copy of a route's state */
function routeCopy(st){st=st||{};return{id:st.id,ver:st.ver,len:st.len,done:(st.done||[]).slice(),skipped:(st.skipped||[]).slice(),partial:Object.assign({},st.partial||{}),at:st.at||null,
  phase:st.phase||"stop",order:(st.order||[]).slice(),paused:st.paused||null,held:st.held||null,t0:st.t0||0,t:st.t||0,why:st.why||"",plans:st.plans||0,cut:st.cut||null,last:st.last||null}}
/* the one state machine (rule 9): st the state, ev {type, id, run, here, s, how, kind}, ctx {stops (the planner's, all), kind, here,
   now, pace, hubM}. It plans only on start, stopEnded, stopCut, jump, skip, detourEnded, continue, a walk past the next stop (moved) and
   a long dwell on another stop of the route; never on pause, resume, detour, walk-off or stopped (blocked comes in P10.2) */
function routeReduce(st,ev,ctx){var s=routeCopy(st),now=ctx.now||0,re=false,force=null,stops=ctx.stops||[],by=function(id){return stops.filter(function(x){return x.id===id})[0]||null};
  s.t=now;switch(ev.type){
    case"start":s.done=[];s.skipped=[];s.partial={};s.held=null;s.paused=null;s.cut=null;s.last=null;s.t0=now;s.phase="stop";re=true;break;
    case"stopEnded":if(s.done.indexOf(ev.id)<0)s.done.push(ev.id);delete s.partial[ev.id];s.last=ev.id;re=true;break;
    case"stopCut":var cs=routeCutState(ev.run||{});s.cut={id:ev.id,state:cs};s.last=ev.id;
      if(cs==="done"){if(s.done.indexOf(ev.id)<0)s.done.push(ev.id);delete s.partial[ev.id]}else if(cs==="partial")s.partial[ev.id]={step:(ev.run||{}).step||null,k:(ev.run||{}).k||0,t:now};else delete s.partial[ev.id];re=true;break;
    case"jump":s.done=s.done.filter(function(x){return x!==ev.id});s.skipped=s.skipped.filter(function(x){return x!==ev.id});force=ev.id;re=true;break;
    case"skip":if(ev.how==="seen"){if(s.done.indexOf(ev.id)<0)s.done.push(ev.id)}else if(s.skipped.indexOf(ev.id)<0)s.skipped.push(ev.id);delete s.partial[ev.id];re=true;break;
    case"detour":s.held={kind:"detour",why:ev.kind||"",t:now};break;
    case"detourEnded":if(s.held)s.held=Object.assign({},s.held,{offer:now});re=true;break;
    case"stopped":s.held={kind:"stopped",why:ev.kind||"",t:now};s.paused=null;break;
    case"walkoff":s.held={kind:"walkoff",why:"",t:now};s.paused=null;break;
    case"continue":s.held=null;s.paused=null;re=true;break;
    case"pause":s.paused={t:now};break;
    case"resume":s.paused=null;break;
    case"moved":var nx=by(routeNext(s)),pv=by(s.last);if(s.phase==="link"&&nx&&ctx.here!=null){var d=pv?Math.sign(nx.m-pv.m):0;if(d&&(ctx.here-nx.m)*d>ROUTE_FLEX.past_m)re=true}break;
    case"dwell":if((ev.s||0)>=ROUTE_FLEX.pivot_s&&ev.id!==routeNext(s)&&routeLeft(stops,s).some(function(x){return x.id===ev.id})){force=ev.id;re=true}break}
  if(!re)return s;
  // where the visitor stands: the camera's place, else the stop just played (no camera: the rest view)
  var here=ctx.here!=null?ctx.here:s.last&&by(s.last)?by(s.last).m:null,r=routeOrder(routeLeft(stops,s),Object.assign({},ctx,{here:here,force:force}));
  s.order=r.order;s.why=r.why;s.cost=r.cost;s.walkM=r.walkM;s.plans++;s.at=r.order[0]||null;
  if(ev.type==="start")s.phase=s.at?"stop":"end";else if(ev.type==="stopEnded"||ev.type==="jump"||ev.type==="continue"||ev.type==="stopCut"||ev.type==="detourEnded")s.phase=s.at?"link":"end";return s}
