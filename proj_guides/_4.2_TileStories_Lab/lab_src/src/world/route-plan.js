/* A route's pure rules (round P10.0, call 118; study _4.5 §4 T1, T2, T4, §5.1-5.2; pure, Node-testable, no page; Unity, all PROPOSED:
   WallRoute (a ScriptableObject: who leads, the visit lengths it plays at, its stops), RouteStop, WallRouteBuilder.FromPlaces,
   VisitPlanner, StopTrimRule, RouteLink).
   - One route record for tours and circuits (call 118 a): who leads (Azu; You, in order; You, open), its stops (a place and its card,
     each with a budget, an entry and an exit), the visit lengths it plays at. All three lead (round P10.3: world/route-lead.js).
   - The automatic route "A tour of the wall" (T2): the places with a card, one stop per card (a card's own place first, else the first
     along the wall), left to right along the wall, since that is how people walk. A new place with a card joins it by itself.
   - The planner (call 118 e, Q3: a place's tour shrinks automatically inside a route): for Quick and Classic, each stop's budget (a
     stop's telling at most, study §5.2's starting values) and what plays in it: the visit length's tags first (the caller's), then the
     budget: the entry and the exit always (their words are the route's), the stop's show always (the step the wall acts), then the
     steps in their order while they fit, the first that does not fit cut at a sentence end (never a step that asks), the rest left out. */
var ROUTE_WHO=[{key:"azu",name:"Azu",plays:true},{key:"ordered",name:"You, in order",plays:true},{key:"open",name:"You, open",plays:true}];
/* each visit length's pace (seconds): a stop's telling at most and a link's walk (the phone may come down). The telling's defaults; the
   author's own values are App › 1.1's visit length rows (D.app.times.<len>.stopS, passed in as o.pace; round P10.2, call 121 f) */
var ROUTE_PACE={quick:{stop:60,walk:12},classic:{stop:120,walk:20},deep:{stop:180,walk:25}};
/* the visit lengths, shortest first (a stop shrinks one length at a time: Deep, Classic, Quick) */
var ROUTE_LENS=["quick","classic","deep"];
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
function routeStopTrim(steps,budget,o){o=o||{};var keep={},cut={},secs=+o.entry||0,show=null,deep=[];
  var own=function(s){return s.act==="teaser"||s.act==="end"},cost=function(s){return(+s.secs||0)+(s.ask?ROUTE_ASK_S:0)};
  steps.forEach(function(s){if(own(s))keep[s.id]=true});
  steps.forEach(function(s){if(!show&&s.show&&!own(s)){show=s;keep[s.id]=true;secs+=cost(s)}});
  var full=false;steps.forEach(function(s){if(keep[s.id]||full)return;var c=cost(s);
    if(secs+c<=budget){keep[s.id]=true;secs+=c;return}
    // the first that does not fit: cut at a sentence end, its first sentences that still fit (a step that asks is never cut)
    var cs=s.cuts||[],k=0;if(!s.ask&&cs.length>1)while(k<cs.length-1&&secs+cs[k]<=budget)k++;
    if(k>0){keep[s.id]=true;cut[s.id]=k;secs+=cs[k-1]}full=true});
  // round P10.2 (call 121 f): Classic and Deep fill the stop with the card's deeper parts (each kept whole step's Tell me more), in order,
  // while they fit; Quick never (o.deep false)
  if(o.deep)steps.forEach(function(s){if(!keep[s.id]||cut[s.id]!=null||own(s)||!(+s.deep>0))return;if(secs+(+s.deep)<=budget){deep.push(s.id);secs+=+s.deep}});
  return{keep:steps.filter(function(s){return keep[s.id]}).map(function(s){return s.id}),cut:cut,deep:deep,secs:secs,over:!!show&&(+o.entry||0)+cost(show)>budget}}
/* the route planned for a visit length: stops [{place, card}]; o.steps(stop, i) the stop's steps (as routeStopTrim takes them), o.entry(i)
   the entry line's seconds at stop i, o.link(i) the link line's seconds from stop i to the next. Returns {len, pace, stops: [{place,
   card, budget, trim, secs}], links: [{from, to, secs}], secs, min}; a length with no pace yet (Deep): {len, later: true} */
function routePlan(stops,len,o){var pace=o.pace||ROUTE_PACE[len];if(!pace)return{len:len,later:true};var total=0,links=[];
  var out=stops.map(function(st,i){var tr=routeStopTrim(o.steps(st,i),pace.stop,{entry:o.entry?o.entry(i):0,deep:len!=="quick"});total+=tr.secs;return{place:st.place,card:st.card,budget:pace.stop,trim:tr,secs:tr.secs}});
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
var ROUTE_FLEX={pace:0.5,story:2,near:1,exact:12,done:0.7,fresh:0.2,offer_s:8,kept_s:120,pause_s:120,walkoff_s:120,sentence_s:120,pivot_s:12,past_m:1.5,section_m:2.8,real_m:22.5,
  blocked_s:180,pace_min:0.25,pace_max:1.5,walk_min_m:1,wake_s:1.2,late_share:0.5};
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
  // round P10.2 (C6): a stop blocked until later (a crowd in front) moves to the end of the plan, before a finale; the rest is ordered
  // without it. A story (kept) keeps its order: it offers the picture or a wait instead
  var bl=routeBlockedOf(left,ctx);if(bl.length&&bl.length<left.length&&ctx.kind!=="kept"){var rest=routeOrder(left.filter(function(s){return bl.indexOf(s)<0}),Object.assign({},ctx,{blocked:null})),
      lastId=rest.order[rest.order.length-1],fin=left.filter(function(s){return s.id===lastId&&s.role==="finale"})[0],ids=rest.order.slice(0,fin?-1:rest.order.length).concat(bl.map(function(s){return s.id}),fin?[fin.id]:[]),
      seq=ids.map(function(id){return left.filter(function(s){return s.id===id})[0]}),rc=routeCost(seq,ctx,[]);
    return{order:ids,cost:rc.c,backs:rc.b,walkM:rc.m,secsWalk:rc.m/(ctx.pace||ROUTE_FLEX.pace),why:"blocked later"}}
  var pins=[],byIdx=left.slice().sort(function(a,b){return a.idx-b.idx}),out=function(seq,why){var r=routeCost(seq,ctx,pins);return{order:seq.map(function(s){return s.id}),cost:r.c,backs:r.b,walkM:r.m,secsWalk:r.m/(ctx.pace||ROUTE_FLEX.pace),why:why}};
  if(!left.length)return out([],"in order");
  var force=ctx.force?left.filter(function(s){return s.id===ctx.force})[0]:null;
  // kept (a story) or no position: the author's order, no search (a jump still goes first)
  if(ctx.kind==="kept"||ctx.here==null&&!force){var q=force?[force].concat(byIdx.filter(function(s){return s!==force})):byIdx;return out(q,force?"your choice":"in order")}
  // the pins: a stop that opens comes first (unless the visitor chose another), a finale last
  var opens=force||byIdx.filter(function(s){return s.role==="opens"||s.role==="both"})[0]||null,fin=byIdx.filter(function(s){return s.role==="finale"&&s!==opens}).pop()||null;
  pins=[opens,fin].filter(Boolean);var mid=left.filter(function(s){return s!==opens&&s!==fin}),c2=Object.assign({},ctx);if(force){c2.here=force.m}
  // round P10.3 (C4): You, open goes to the nearest place not yet seen, then the nearest from there (the pointer's next is always the
  // nearest unseen); the pins still hold
  var free=ctx.kind==="free",body=free?routeNearest(mid,opens?opens.m:c2.here):mid.length<=ROUTE_FLEX.exact?routeExact(mid,opens,fin,c2):routeSweep(mid,opens,fin,c2),seq=(opens?[opens]:[]).concat(body,fin?[fin]:[]);
  var r=out(seq,"");if(force){r.why="your choice";return r}if(free){r.why="nearest first";return r}
  var inOrder=seq.every(function(s,i){return!i||s.idx>seq[i-1].idx}),pre=fin&&seq.length>1?seq[seq.length-2]:null;
  r.why=inOrder?"in order":fin&&pre&&Math.abs(pre.m-fin.m)>ROUTE_FLEX.section_m?"back for the finale":opens&&opens.role!==""?"opens first":r.backs>0?"nearer end first":"from here";return r}
/* You, open (round P10.3, C4): the stops from the metres fromM, each time the nearest one left (ties: the author's order) */
function routeNearest(mid,fromM){var rest=mid.slice(),seq=[],at=fromM==null?0:fromM,E=1e-9;
  while(rest.length){var b=null;rest.forEach(function(s){var d=Math.abs(s.m-at),bd=b?Math.abs(b.m-at):Infinity;if(d<bd-E||Math.abs(d-bd)<=E&&b&&s.idx<b.idx)b=s});seq.push(b);rest.splice(rest.indexOf(b),1);at=b.m}return seq}
/* the stops blocked now (ctx.blocked {id: until ms}, ctx.now), in the author's order; a stop the visitor chose is never held back */
function routeBlockedOf(left,ctx){var b=ctx.blocked||{},now=ctx.now||0;return left.filter(function(s){return b[s.id]&&b[s.id]>now&&s.id!==ctx.force}).sort(function(a,c){return a.idx-c.idx})}
/* ----- Fitting the time left (round P10.2, call 121 c; study _4.5.1 §4.2 rule 6; Unity, PROPOSED: RoutePlanner.Fit) ----- */
/* a stop's worth for the drop (the study's value): its level (1: 3, 2: 2, 3: 1), +1 for one of the visitor's interests, +0.5 if never
   seen on an earlier visit */
function routeValue(level,interest,seenBefore){return({1:3,2:2,3:1}[level]||1)+(interest?1:0)+(seenBefore?0:0.5)}
function routeById(stops){var o={};(stops||[]).forEach(function(s){o[s.id]=s});return o}
/* a plan's seconds: each stop's telling at its budget's length, each link's line, the walks (metres at the pace from where the visitor
   stands, or the length's token when the scale is not verified) */
function routeFitSecs(ids,budget,ctx){var by=routeById(ctx.stops),t=0,pace=ctx.pace||ROUTE_FLEX.pace;ids.forEach(function(id,i){var s=by[id],sec=s.secs||{};t+=+(sec[budget[id]]!=null?sec[budget[id]]:sec[ctx.len])||0;
    if(i)t+=(+ctx.linkS||0)+(ctx.walkTok!=null?+ctx.walkTok:Math.abs(by[ids[i-1]].m-s.m)/pace);else if(ctx.here!=null&&ctx.walkTok==null)t+=Math.abs(ctx.here-s.m)/pace});return t}
/* the plan made to fit the time left (ctx.left, s, or null: no limit) and the visit length's cap (ctx.cap, stops at most, or null).
   ctx {stops (the planner's stops: id, idx, m, role, secs {quick, classic, deep}, value), len, left, cap, kind, here, pace, linkS (a link
   line's seconds), walkTok (a link's walk when the scale is not verified, else null), noDrop (the visitor kept every stop), and
   routeOrder's own}. (a) it fits: nothing changes. (b) shrink first: the stop of lowest value lowers its telling one length (Deep, then
   Classic, then Quick), then the next, until it fits. (c) then drop, for list and open routes only: the stop not pinned with the lowest
   value per second (its telling plus the walk its removal saves) leaves, the order is solved again, until it fits; the stops dropped are
   OFFERED by the runner ("For next time: ..."), never silent. (d) a story never drops: over says by how much. The cap drops first (no
   shrink helps it). The floor (call 126 b): however late the visitor is, the time left is never taken below ctx.floor (s: the visit's
   Quick plan), so a short, whole route is always offered; the last stop is never dropped either way.
   Returns {order, budget {id: length}, dropped [ids], over (s), secs} */
function routeFit(order,ctx){var by=routeById(ctx.stops),ids=order.slice(),budget={},dropped=[],kept=ctx.kind==="kept",cap=ctx.cap!=null&&ctx.cap>0?ctx.cap:null,left=ctx.left!=null?Math.max(0,ctx.left,+ctx.floor||0):null;
  ids.forEach(function(id){budget[id]=ctx.len});var secs=function(){return routeFitSecs(ids,budget,ctx)},timeOk=function(){return left==null||secs()<=left+1e-6},capOk=function(){return cap==null||ids.length<=cap};
  var pinned=function(id){var r=(by[id]||{}).role;return r==="opens"||r==="finale"||r==="both"};
  // never the last stop: a route that keeps nothing is no route (the visitor still has the stop in front of them)
  var drop=function(){if(ids.length<2)return false;var best=null,bs=Infinity,all=secs();ids.forEach(function(id){if(pinned(id))return;var s=by[id],rest=ids.filter(function(x){return x!==id}),
      saved=Math.max(0,all-routeFitSecs(rest,budget,ctx)),sc=(+s.value||1)/Math.max(1,saved);if(sc<bs-1e-9||Math.abs(sc-bs)<=1e-9&&best&&s.idx>by[best].idx){bs=sc;best=id}});
    if(!best)return false;dropped.push(best);var r=routeOrder(ids.filter(function(x){return x!==best}).map(function(x){return by[x]}),ctx);ids=r.order;return true};
  // the cap first: a long route at a short length keeps its most valuable stops
  while(!kept&&!ctx.noDrop&&!capOk())if(!drop())break;
  // shrink: the lowest value first, the later stop first on a tie, one length at a time
  while(!timeOk()){var c=ids.filter(function(id){return ROUTE_LENS.indexOf(budget[id])>0}).sort(function(a,b){return(+by[a].value||1)-(+by[b].value||1)||by[b].idx-by[a].idx})[0];if(!c)break;budget[c]=ROUTE_LENS[ROUTE_LENS.indexOf(budget[c])-1]}
  while(!kept&&!ctx.noDrop&&!timeOk())if(!drop())break;
  var t=secs();return{order:ids,budget:budget,dropped:dropped,over:left==null?0:Math.max(0,t-left),secs:t}}
/* ----- The measured pace (round P10.2; study _4.5.1 §5: never a setting) ----- */
/* the visitor's walking pace (m/s) from their real walks between stops [{m, s}] (a walk under 1 m or with no time is not counted): the
   metres over the seconds, kept between 0.25 and 1.5 m/s; 0.5 m/s until one walk is measured */
function routePace(walks){var m=0,t=0;(walks||[]).forEach(function(w){if(Math.abs(+w.m)>=ROUTE_FLEX.walk_min_m&&+w.s>0){m+=Math.abs(+w.m);t+=+w.s}});
  return t>0?Math.max(ROUTE_FLEX.pace_min,Math.min(ROUTE_FLEX.pace_max,m/t)):ROUTE_FLEX.pace}
/* ----- Skip, Later (round P10.2; study _4.5.1 §4.2 Skip) ----- */
/* a stop skipped with Later that the route now passes: within one section of where the visitor stands and not offered on the way yet */
function routeLaterNear(st,stops,here,sectionM){if(here==null)return null;var by=routeById(stops),off=st.laterOffered||[],best=null,bd=Infinity;
  (st.skipped||[]).forEach(function(id){var s=by[id];if(!s||off.indexOf(id)>=0)return;var d=Math.abs(s.m-here);if(d<=(sectionM||ROUTE_FLEX.section_m)&&d<bd){bd=d;best=id}});return best}
/* the next stop: the plan's first (the pointer, the line's lit stretch and the link all read it) */
function routeNext(st){return st&&st.order&&st.order.length?st.order[0]:null}
/* ----- You lead (round P10.3, call 126 c; study _4.5.1 §4.1, _4.5 C4; Unity, PROPOSED: RouteLeadRule, OpenCircuitRule) ----- */
/* the places that may wake now: You, in order (and a story) only the plan's next; You, open any stop not yet seen (one kept for Later
   included: the visitor walked back to it) */
function routeWakeable(st,kind,stops){if(kind!=="free"){var n=routeNext(st);return n?[n]:[]}var d=(st&&st.done)||[];return(stops||[]).filter(function(s){return d.indexOf(s.id)<0}).map(function(s){return s.id})}
/* a stop wakes on arrival (Find it's aim rule): its place held in the middle of the view for wake_s (1.2 s). w {id, t}: the place held
   and since when (ms); id the place in the middle now that may wake (null: none); s the seconds it takes (the wake's 1.2 s by default;
   the ambient pivot's 12 s). Returns {id, t, woke: the place, or null} */
function routeWake(w,id,now,s){w=w||{};if(!id)return{id:null,t:0,woke:null};if(w.id!==id)return{id:id,t:now,woke:null};return{id:id,t:w.t,woke:now-w.t>=(s||ROUTE_FLEX.wake_s)*1000?id:null}}
/* rule 8: a story (kept order) starts at its first stop left. Away from it (more than half a section, sectionM): {walkTo, m (signed
   metres from where the visitor stands)} for the two chips, Walk there and Start here on the picture; null when the visitor stands at it
   or has no position (the rest view plays it in order). It never starts mid-story */
function routeKeptStart(left,here,sectionM){if(here==null||!left||!left.length)return null;var f=left.slice().sort(function(a,b){return a.idx-b.idx})[0],d=f.m-here;
  return Math.abs(d)<=(sectionM||ROUTE_FLEX.section_m)/2?null:{walkTo:f.id,m:d}}
/* the stop that was cut: run {show (its show played; true when it has none), heard (s), kept (s planned), entryOnly}. Done at its show and
   70 % heard (it ticks, never replayed); fresh under 20 % or only its entry line (from its teaser again); partial otherwise (its step and
   sentence kept: within 2 min at the sentence, later after "Where we were: …") */
function routeCutState(run){var k=run.kept>0?run.heard/run.kept:0;if(run.show&&k>=ROUTE_FLEX.done)return"done";if(run.entryOnly||k<ROUTE_FLEX.fresh)return"fresh";return"partial"}
/* a copy of a route's state (rs: a route's state, never a guide step's) */
function routeCopy(rs){rs=rs||{};return{id:rs.id,ver:rs.ver,len:rs.len,done:(rs.done||[]).slice(),skipped:(rs.skipped||[]).slice(),partial:Object.assign({},rs.partial||{}),at:rs.at||null,
  phase:rs.phase||"stop",order:(rs.order||[]).slice(),paused:rs.paused||null,held:rs.held||null,t0:rs.t0||0,t:rs.t||0,why:rs.why||"",plans:rs.plans||0,cut:rs.cut||null,last:rs.last||null,
  blocked:Object.assign({},rs.blocked||{}),dropped:(rs.dropped||[]).slice(),budget:Object.assign({},rs.budget||{}),keepAll:!!rs.keepAll,laterOffered:(rs.laterOffered||[]).slice(),over:rs.over||0,secs:rs.secs||0}}
/* the one state machine (rule 9): st the state, ev {type, id, run, here, s, how, kind}, ctx {stops (the planner's, all), kind, here,
   now, pace, hubM}. It plans only on start, stopEnded, stopCut, jump, skip, detourEnded, continue, a walk past the next stop (moved) and
   a long dwell on another stop of the route; never on pause, resume, detour, walk-off or stopped; round P10.2: also on blocked, unblocked (a crowd in front, C6) and keepAll (the visitor
   kept the stops the time would drop); with ctx.fit the plan is made to fit the time left (routeFit) */
function routeReduce(st,ev,ctx){var s=routeCopy(st),now=ctx.now||0,re=false,force=null,stops=ctx.stops||[],by=function(id){return stops.filter(function(x){return x.id===id})[0]||null};
  s.t=now;switch(ev.type){
    case"start":s.done=[];s.skipped=[];s.partial={};s.held=null;s.paused=null;s.cut=null;s.last=null;s.t0=now;s.phase="stop";s.blocked={};s.dropped=[];s.keepAll=false;s.laterOffered=[];re=true;break;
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
    case"blocked":s.blocked[ev.id]=now+ROUTE_FLEX.blocked_s*1000;re=true;break;
    case"unblocked":delete s.blocked[ev.id];re=true;break;
    case"keepAll":s.keepAll=true;re=true;break;
    case"laterOffered":if(s.laterOffered.indexOf(ev.id)<0)s.laterOffered.push(ev.id);break;
    case"dwell":if((ev.s||0)>=ROUTE_FLEX.pivot_s&&ev.id!==routeNext(s)&&routeLeft(stops,s).some(function(x){return x.id===ev.id})){force=ev.id;re=true}break}
  if(!re)return s;
  // where the visitor stands: the camera's place, else the stop just played (no camera: the rest view)
  var here=ctx.here!=null?ctx.here:s.last&&by(s.last)?by(s.last).m:null,oc=Object.assign({},ctx,{here:here,force:force,blocked:s.blocked,now:now}),r=routeOrder(routeLeft(stops,s),oc);
  s.order=r.order;s.why=r.why;s.cost=r.cost;s.walkM=r.walkM;s.plans++;s.at=r.order[0]||null;
  // round P10.2: the plan made to fit the time left and the length's cap (ctx.fit: rule 6); a stop the visitor chose is never dropped
  if(ctx.fit){var f=routeFit(r.order,Object.assign({},oc,ctx.fit,{stops:stops.map(function(x){return x.id===force?Object.assign({},x,{role:x.role||"opens"}):x}),noDrop:s.keepAll||ctx.fit.noDrop}));
    s.order=f.order;s.budget=f.budget;s.dropped=f.dropped;s.over=f.over;s.secs=f.secs;s.at=f.order[0]||null}
  if(ev.type==="start")s.phase=s.at?"stop":"end";else if(ev.type==="stopEnded"||ev.type==="jump"||ev.type==="continue"||ev.type==="stopCut"||ev.type==="detourEnded")s.phase=s.at?"link":"end";return s}

/* ----- round P10.4 (call 129 d; study _4.5 E1, §5.1, Q1 a; _4.5.1 §4.2 "Late joiner", §4.3 step 3): the welcome's doors, the late joiner
   and the visit's clock (pure; Unity, PROPOSED: WallWelcome, VisitClock) ----- */
/* the welcome's doors in their order: the recommended one first. o: {saved: {n, m} (a route kept: stop n of m) or null, play, watch (the
   author's doors; Off leaves them out), playReady (a game plays: else Play says a gentle "soon"), min (the tour's honest minutes)}.
   A route kept: Continue the tour (stop n of m) first, Start again beside it; else Take the tour. Then Play, Watch the wall, and Just look
   around, always last (it is the visit's free exploring) */
function welcomeDoors(o){o=o||{};var out=o.saved?[{k:"continue",n:o.saved.n,m:o.saved.m},{k:"again",beside:true}]:[{k:"tour",min:o.min||0}];
  if(o.play!==false)out.push({k:"play",soon:!o.playReady});if(o.watch!==false)out.push({k:"watch"});out.push({k:"look"});return out}
/* the late joiner: the visit's clock has run past its share (less than half the visit length's minutes left), so the start line says the
   time left honestly; null when not late or the time left is unknown */
function routeLate(left,minutes){if(left==null||!(minutes>0))return null;return left<minutes*60*ROUTE_FLEX.late_share?{min:Math.max(1,Math.round(left/60))}:null}
/* the visit's clock (ms): the welcome starts it (a new visit); a route starts it only when nothing has (a page opened mid-visit) */
function visitClock(t0,ev,now){return ev==="welcome"?now:t0||now}
