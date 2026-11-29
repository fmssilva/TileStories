/* A route's pure rules (round P10.0, call 118; study _4.5 §4 T1, T2, T4, §5.1-5.2; pure, Node-testable, no page; Unity, all PROPOSED:
   WallRoute (a ScriptableObject: who leads, the Depth levels it plays at, its stops), RouteStop, WallRouteBuilder.FromPlaces,
   RouteTimeEstimator, ImportanceRule, RouteLink).
   - One route record for tours and circuits (call 118 a): who leads (Azu; You, in order; You, open), its stops (a place and its card,
     each with a budget, an entry and an exit), the visit lengths it plays at. All three lead (round P10.3: world/route-lead.js).
   - The automatic route "A tour of the wall" (T2): the places with a card, one stop per card (a card's own place first, else the first
     along the wall), left to right along the wall, since that is how people walk. A new place with a card joins it by itself.
   - The visit's time (round P10.7t, calls 143, 145; study _4.6.1 V4, §6.2-§6.4): every block has an importance (1-10) and every place a
     rank (its hierarchy level's Priority). The Depth levels are references, never targets: Quick is the blocks of importance 1-3, Normal
     1-6, Deep all, each with its REAL time. The visitor sets the time and the code fills it block by block: every place's 1s first (the
     minimum), then the 2s of the place that ranks highest, then the next place's, and so on, then the 3s; to cut, the exact reverse. A
     place always plays its kept blocks in the author's order. No floor, no automatic cut, no sentence cut, no budget. */
var ROUTE_WHO=[{key:"azu",name:"Azu",plays:true},{key:"ordered",name:"You, in order",plays:true},{key:"open",name:"You, open",plays:true}];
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
/* ----- the visit's time: units, the fill order, the notches (round P10.7t; Unity, PROPOSED: ImportanceRule.FillOrder, RoutePlanner.TellAt,
   RouteTimeEstimator.LevelTimes, plain C# with the same fixtures in EditMode tests) ----- */
/* the Depth levels' thresholds when the caller gives none (core/scope.js DEPTH_LEVELS holds the page's) */
var ROUTE_LEVELS={quick:3,classic:6,deep:10};
/* a stop's units, in the author's order: each told step [{id, act, imp, secs (its line), ask, after (s: its after-gesture line or a flipped
   card's back), scene ({quick, classic, deep} s, or null), more ({imp, secs}: its Tell me more, or null)}]; the frame's steps (teaser, end)
   are the route's, never units. stop: the place's id; i: its place in the route. Returns [{stop, i, id, imp, t, scene, a, of}] (a Tell me
   more right after its step, of its step's id) */
function routeUnits(steps,stop,i){var out=[];(steps||[]).forEach(function(s,a){if(/^(teaser|end|intro|recap)$/.test(s.act))return;var imp=Math.max(1,Math.min(10,Math.round(+s.imp||1)));
    out.push({stop:stop,i:i,id:s.id,imp:imp,t:(+s.secs||0)+(s.ask?ROUTE_ASK_S:0)+(+s.after||0),scene:s.scene||null,a:a});
    if(s.more&&+s.more.secs>0)out.push({stop:stop,i:i,id:s.id+"+more",of:s.id,imp:Math.max(1,Math.min(10,Math.round(+s.more.imp||8))),t:+s.more.secs,scene:null,a:a+0.5})});return out}
/* the fill order (study V4): importance, then the place's rank (its level's Priority, 1 first), then its worth (vals[stop].value: an
   interest, never seen), then the route's order, then the author's order. vals {stop: {rank, value}} */
function routeFillOrder(units,vals){vals=vals||{};var v=function(u){return vals[u.stop]||{}};
  return(units||[]).slice().sort(function(x,y){return x.imp-y.imp||(+v(x).rank||99)-(+v(y).rank||99)||(+v(y).value||0)-(+v(x).value||0)||x.i-y.i||x.a-y.a})}
/* the units every notch keeps first: the minimum (importance 1: every place's heart) */
function routeMinCount(order){var n=0;(order||[]).forEach(function(u){if(u.imp<=1)n++});return n}
/* the Depth level a kept set sits in: the highest reference it keeps whole (below Normal reads Quick); th the thresholds */
function routeLevelOf(kept,order,th){th=th||ROUTE_LEVELS;var whole=function(t){return order.every(function(u){return u.imp>t||kept[u.stop+"|"+u.id]})};return whole(th.deep)?"deep":whole(th.classic)?"classic":"quick"}
/* what notch k keeps (k from 0, the minimum, to the last unit): {kept {stop|id: true}, n (units kept), level, k} */
function routeTellAt(order,k,th){var n1=routeMinCount(order),last=order.length-n1,kk=Math.max(0,Math.min(last,Math.round(+k||0))),kept={};for(var i=0;i<n1+kk;i++)kept[order[i].stop+"|"+order[i].id]=true;
  return{kept:kept,n:n1+kk,k:kk,level:routeLevelOf(kept,order,th)}}
/* the seconds a kept set takes: its units, each scene at the level the set sits in, and the frame (fr: the frame's lines and the walks, s) */
function routeSecsOf(tell,order,fr){var t=+fr||0;order.forEach(function(u){if(!tell.kept[u.stop+"|"+u.id])return;t+=u.t+(u.scene?+(u.scene[tell.level]||u.scene.classic||0):0)});return t}
/* every notch's seconds, from the minimum (0) to Deep */
function routeNotches(order,fr,th){var n1=routeMinCount(order),out=[];for(var k=0;k<=order.length-n1;k++)out.push(routeSecsOf(routeTellAt(order,k,th),order,fr));return out}
/* the notch nearest a time (s): when two are equally near, the shorter; below the minimum, the minimum (under: true) */
function routeNotchFor(order,secs,fr,th){var ns=routeNotches(order,fr,th),best=0;for(var k=1;k<ns.length;k++)if(Math.abs(ns[k]-secs)<Math.abs(ns[best]-secs)-1e-9)best=k;return{k:best,secs:ns[best],under:secs<ns[0]-1e-9}}
/* a reference's notch: every unit of importance up to its threshold kept */
function routeLevelNotch(order,len,th){th=th||ROUTE_LEVELS;var t=th[len]||10,n=0;order.forEach(function(u){if(u.imp<=t)n++});return Math.max(0,n-routeMinCount(order))}
/* the three references' real times and the minimum (s), their notches and how many notches there are */
function routeLevelTimes(order,fr,th){var ns=routeNotches(order,fr,th),k={quick:routeLevelNotch(order,"quick",th),classic:routeLevelNotch(order,"classic",th),deep:routeLevelNotch(order,"deep",th)};
  return{min:ns[0],quick:ns[k.quick],classic:ns[k.classic],deep:ns[k.deep],notch:k,n:ns.length}}
/* the route planned for what the visitor wants (want: {level} a reference, {target} s, or {notch}): stops [{place, card}]; o.steps(stop, i)
   the stop's told steps (routeUnits' shape), o.vals {place: {rank, value}}, o.entry(i) the entry line's seconds at stop i, o.link(i) the
   link line's seconds from stop i to the next, o.walk(i) the walk's seconds (null: the token, ROUTE_FLEX.walk_s), o.th the thresholds.
   Returns {want, notch, level, levels (routeLevelTimes), stops: [{place, card, keep [step ids, the author's order], more [step ids whose
   Tell me more is kept], secs}], links: [{from, to, secs, walk}], secs, min} */
function routePlan(stops,want,o){want=want||{level:"classic"};var units=[],fr=0,links=[];
  stops.forEach(function(st,i){units=units.concat(routeUnits(o.steps(st,i),st.place,i));fr+=o.entry?+o.entry(i)||0:0});
  for(var i=0;i<stops.length;i++){var wk=i<stops.length-1?(o.walk&&o.walk(i)!=null?+o.walk(i):ROUTE_FLEX.walk_s):0,ls=(o.link?+o.link(i)||0:0)+wk;links.push({from:stops[i].place,to:i<stops.length-1?stops[i+1].place:null,secs:ls,walk:wk});fr+=ls}
  var order=routeFillOrder(units,o.vals),lv=routeLevelTimes(order,fr,o.th),
    k=want.notch!=null?+want.notch:want.target!=null?routeNotchFor(order,+want.target,fr,o.th).k:lv.notch[want.level]!=null?lv.notch[want.level]:lv.notch.classic,tell=routeTellAt(order,k,o.th),secs=routeSecsOf(tell,order,fr);
  var out=stops.map(function(st,i){var mine=units.filter(function(u){return u.i===i}),keep=[],more=[],t=0;
    mine.forEach(function(u){if(!tell.kept[u.stop+"|"+u.id])return;t+=u.t+(u.scene?+(u.scene[tell.level]||u.scene.classic||0):0);if(u.of)more.push(u.of);else keep.push(u.id)});
    return{place:st.place,card:st.card,keep:keep,more:more,secs:t+(o.entry?+o.entry(i)||0:0)}});
  return{want:want,notch:tell.k,level:tell.level,levels:lv,order:order,frame:fr,stops:out,links:links,secs:secs,min:Math.max(1,Math.round(secs/60))}}
/* the time left changed during a tour (study V7): the places still to come (from index `from` of stops, given in the order they play)
   refilled to the new target (s; or a want: {notch}, {level}); the place playing now and the ones before keep their plan. Returns the new
   plan of the places to come (routePlan's shape) */
function routeRefill(stops,target,from,o){var rest=stops.slice(from);return routePlan(rest,typeof target==="object"?target:{target:target},Object.assign({},o,{steps:function(st,i){return o.steps(st,i+from)},entry:o.entry?function(i){return o.entry(i+from)}:null,
  link:o.link?function(i){return o.link(i+from)}:null,walk:o.walk?function(i){return o.walk(i+from)}:null}))}
/* past the target (study V7: information only, never a cut): st {t0 (ms, the route's start), planned (s: the plan's seconds through the place
   just finished), at (that place), told [places already noticed]}. The minutes past, once a place; null when on time (under a minute past) */
function routeOverNotice(st,now){if(!st||!st.t0)return null;var past=(now-st.t0)/1000-(+st.planned||0);if(past<60||(st.told||[]).indexOf(st.at)>=0)return null;return{min:Math.round(past/60),at:st.at}}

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
   section and the Lab's real length (C5), how many stops nearest the show's spot the planner tries as the last (call 177 c) */
var ROUTE_FLEX={pace:0.5,story:2,near:1,exact:12,done:0.7,fresh:0.2,offer_s:8,kept_s:120,pause_s:120,walkoff_s:120,sentence_s:120,pivot_s:12,past_m:1.5,section_m:2.8,real_m:22.5,
  blocked_s:180,pace_min:0.25,pace_max:1.5,walk_min_m:1,wake_s:1.2,walk_s:12,wake_band:1/3,spot_tries:3,stack_max:3,theme_min:3,welcome_max:3};
/* round P10.11 (_4.5 T3, _4.5.1 §4.1 Parallel Tracks; Unity PROPOSED: WallRouteBuilder's topic filter, RouteStack): the code's tokens above
   end with the paused routes kept on the stack (stack_max), the places a topic needs to be a route (theme_min) and the routes the wall's
   welcome offers at most (welcome_max) */
/* the topic routes: each topic of the places with a card that gathers at least min of them (one stop per card, as the automatic route,
   left to right); topicsOf(place) its topics (world/visit-time.js placeInterests). Returns [{topic, stops}] */
function routeThemes(places,topicsOf,known,min){var by={};(places||[]).forEach(function(p){if(!p||!p.card||p.soon||known&&!known(p.card))return;(topicsOf(p)||[]).forEach(function(t){(by[t]=by[t]||[]).push(p)})});
  return Object.keys(by).sort().map(function(t){return{topic:t,stops:routeFromPlaces(by[t],known)}}).filter(function(x){return x.stops.length>=(min||ROUTE_FLEX.theme_min)})}
/* their order for a visitor: one of the visitor's interests first (onboarding), then more stops, then the topic's key */
function routeThemesRank(list,interests){var ints=interests||[];return(list||[]).slice().sort(function(a,b){var ia=ints.indexOf(a.topic)>=0?0:1,ib=ints.indexOf(b.topic)>=0?0:1;return ia-ib||b.stops.length-a.stops.length||(a.topic<b.topic?-1:a.topic>b.topic?1:0)})}
/* Parallel Tracks: the stack of paused routes, the most recent last; a route is on it once; the oldest leaves past max */
function routeStackPush(stack,rec,max){var out=(stack||[]).filter(function(x){return x.id!==rec.id});out.push(rec);while(max&&out.length>max)out.shift();return out}
/* take a route off the stack: {rec (null when it is not there), rest} */
function routeStackTake(stack,id){var rec=null,rest=(stack||[]).filter(function(x){if(!rec&&x.id===id){rec=x;return false}return true});return{rec:rec,rest:rest}}
function routeStackFind(stack,id){return(stack||[]).filter(function(x){return x.id===id})[0]||null}
/* the place that may wake now (P10.7d's Q4, call 159): held anywhere in the view's central vertical band (wake_band of its width, at any
   height: a place high or low on the long wall wakes too), the one nearest the band's centre line. cands [{id, x, y, on}] (screen px; on:
   in front of the camera), W and H the view's size. Returns the id, or null */
function routeBandPick(cands,W,H,band){var b=(band||ROUTE_FLEX.wake_band)*W/2,best=null,bd=Infinity;
  (cands||[]).forEach(function(c){if(!c.on||c.y<0||c.y>H)return;var d=Math.abs(c.x-W/2);if(d<=b&&d<bd){bd=d;best=c.id}});return best}
/* a wall point's metres along the wall: wall {plane, lengthM} */
function routeMetres(pos,wall){return pos.x/wall.plane.w*wall.lengthM}
/* the walk (s) for some metres at the pace */
function routeWalkSecs(m,pace){return Math.abs(m)/(pace||ROUTE_FLEX.pace)}
/* the order kind, derived, never stored as a choice: kept (Type: Story), free (You, open), kept again for a visitor's own route they
   reordered (round P10.7d: its order "mine"; exploring it themselves stays free), flexible (otherwise) */
function routeKind(route){return route&&route.type==="story"?"kept":route&&route.who==="open"?"free":route&&route.order==="mine"?"kept":"flexible"}
/* the story weight a kind gives a link against the author's order */
function routeStoryW(kind){return kind==="kept"?Infinity:kind==="free"?0:ROUTE_FLEX.story}
/* the work plan's names, derived and read-only (the report and the analytics) */
function routeTaxonomy(route){var k=routeKind(route);return{circuit_type:"gauntlet",entry_point_strategy:k==="kept"?"ordered_strict":"nearest_flexible",traversal_rule:"bidirectional",completion_rule:k==="kept"?"visit_in_order":"visit_all"}}
/* the stops still to play: not done, not skipped and not taken out by the visitor (state.out, the place bar; a partial stop is left) */
function routeLeft(stops,st){var d=(st&&st.done)||[],sk=(st&&st.skipped)||[],ot=(st&&st.out)||[];return stops.filter(function(s){return d.indexOf(s.id)<0&&sk.indexOf(s.id)<0&&ot.indexOf(s.id)<0})}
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
  // call 177 c: the tour ends at the show's spot, a soft rule: when the finale is a show the author marked a spot to watch it from
  // (ctx.spot, its metres along the wall) and no stop is pinned last, the walk from the last stop to the spot counts too, so the order
  // that ends by the spot is taken (the stops nearest it tried as the last); a finale, a story's order and a jump still win (above)
  if(ctx.spot!=null&&!fin&&mid.length>1){var pace=ctx.pace||ROUTE_FLEX.pace,toSpot=function(e){return Math.abs(e.m-ctx.spot)/pace},last=seq[seq.length-1],best={q:seq,rc:{c:r.cost,b:r.backs,m:r.walkM},all:r.cost+toSpot(last)};
    mid.slice().sort(function(a,b){return Math.abs(a.m-ctx.spot)-Math.abs(b.m-ctx.spot)}).slice(0,ROUTE_FLEX.spot_tries).forEach(function(e){if(e===last)return;var rest=mid.filter(function(s){return s!==e}),
      b2=rest.length<=ROUTE_FLEX.exact?routeExact(rest,opens,e,c2):routeSweep(rest,opens,e,c2),q2=(opens?[opens]:[]).concat(b2,[e]),rc=routeCost(q2,ctx,[opens].filter(Boolean)),all=rc.c+toSpot(e);
      if(all<best.all-1e-9)best={q:q2,rc:rc,all:all}});
    if(best.q!==seq)return{order:best.q.map(function(s){return s.id}),cost:best.rc.c,backs:best.rc.b,walkM:best.rc.m,secsWalk:best.rc.m/pace,why:"ends by the show's spot",spotWalkS:Math.round(toSpot(best.q[best.q.length-1]))};
    r.spotWalkS=Math.round(toSpot(last))}
  var inOrder=seq.every(function(s,i){return!i||s.idx>seq[i-1].idx}),pre=fin&&seq.length>1?seq[seq.length-2]:null;
  r.why=inOrder?"in order":fin&&pre&&Math.abs(pre.m-fin.m)>ROUTE_FLEX.section_m?"back for the finale":opens&&opens.role!==""?"opens first":r.backs>0?"nearer end first":"from here";return r}
/* ----- the visitor's own route (round P10.7d, call 141 a; study _4.6 S5-S7, §5.5; Unity, PROPOSED: VisitorRoute, WallRouteBuilder.CopyStops) ----- */
/* the walking (m) the visitor's own order adds over the planner's: left the stops in the visitor's order (their idx), ctx {here, pace}.
   Returns {mine, plan, extra} (metres; extra never below 0) */
function routeOrderExtraM(left,ctx){var a=routeOrder(left,Object.assign({},ctx,{kind:"kept"})),b=routeOrder(left,Object.assign({},ctx,{kind:"flexible"}));return{mine:a.walkM,plan:b.walkM,extra:Math.max(0,a.walkM-b.walkM)}}
/* a route's stops copied as the visitor's (Make it mine) or the author's: [{place, role}] in the route's order, each place once, its Role
   kept (a finale stays last until the visitor reorders) */
function routeCopyStops(route,stops){var seen={},roles=(route&&route.roles)||{};return(stops||[]).filter(function(s){if(seen[s.place])return false;seen[s.place]=true;return true}).map(function(s){var r=roles[s.place];return{place:s.place,role:r==="opens"||r==="finale"||r==="both"?r:""}})}
/* Fun's two buttons (study V5): the notch nearest one minute (dS seconds) away from notch k, at least one notch; ns the notches' seconds
   (routeNotches). Returns the new notch (the ends hold) */
function routeNotchBy(ns,k,dS){var n=ns.length;if(!n)return 0;k=Math.max(0,Math.min(n-1,+k||0));var want=ns[k]+dS,best=null;
  for(var j=0;j<n;j++){if(dS<0?j>=k:j<=k)continue;if(best==null||Math.abs(ns[j]-want)<Math.abs(ns[best]-want)-1e-9)best=j}return best==null?k:best}
/* You, open (round P10.3, C4): the stops from the metres fromM, each time the nearest one left (ties: the author's order) */
function routeNearest(mid,fromM){var rest=mid.slice(),seq=[],at=fromM==null?0:fromM,E=1e-9;
  while(rest.length){var b=null;rest.forEach(function(s){var d=Math.abs(s.m-at),bd=b?Math.abs(b.m-at):Infinity;if(d<bd-E||Math.abs(d-bd)<=E&&b&&s.idx<b.idx)b=s});seq.push(b);rest.splice(rest.indexOf(b),1);at=b.m}return seq}
/* the stops blocked now (ctx.blocked {id: until ms}, ctx.now), in the author's order; a stop the visitor chose is never held back */
function routeBlockedOf(left,ctx){var b=ctx.blocked||{},now=ctx.now||0;return left.filter(function(s){return b[s.id]&&b[s.id]>now&&s.id!==ctx.force}).sort(function(a,c){return a.idx-c.idx})}
/* ----- a place's worth inside one importance number (round P10.7t; study _4.6.1 V3, _4.7 §6.6): its level's rank sorts first (the fill
   reads it apart); then one of the visitor's interests (+1: the place's interests, the roll-up of its blocks'), then never seen (+0.5) ----- */
function routeValue(rank,interest,seenBefore){return(interest?1:0)+(seenBefore?0:0.5)}
function routeById(stops){var o={};(stops||[]).forEach(function(s){o[s.id]=s});return o}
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
  blocked:Object.assign({},rs.blocked||{}),out:(rs.out||[]).slice(),laterOffered:(rs.laterOffered||[]).slice(),walked:(rs.walked||[]).map(function(w){return{id:w.id,how:w.how}})}}
/* the one state machine (rule 9): st the state, ev {type, id, run, here, s, how, kind}, ctx {stops (the planner's, all), kind, here,
   now, pace, hubM}. It plans only on start, stopEnded, stopCut, jump, skip, detourEnded, continue, a walk past the next stop (moved) and
   a long dwell on another stop of the route; never on pause, resume, detour, walk-off or stopped; round P10.2: also on blocked and unblocked
   (a crowd in front, C6). Round P10.7t: nothing is ever cut or dropped for time (the visitor's time is theirs) */
function routeReduce(st,ev,ctx){var s=routeCopy(st),now=ctx.now||0,re=false,force=null,stops=ctx.stops||[],by=function(id){return stops.filter(function(x){return x.id===id})[0]||null};
  s.t=now;switch(ev.type){
    case"start":s.done=[];s.skipped=[];s.partial={};s.held=null;s.paused=null;s.cut=null;s.last=null;s.t0=now;s.phase="stop";s.blocked={};s.laterOffered=[];s.walked=[];re=true;break;
    // round P10.10 (E7): the path as walked, for the visit card: a stop the visitor arrived at, a place a detour took them to (never the plan)
    case"arrived":s.walked.push({id:ev.id,how:"stop"});break;
    case"stopEnded":if(s.done.indexOf(ev.id)<0)s.done.push(ev.id);delete s.partial[ev.id];s.last=ev.id;re=true;break;
    case"stopCut":var cs=routeCutState(ev.run||{});s.cut={id:ev.id,state:cs};s.last=ev.id;
      if(cs==="done"){if(s.done.indexOf(ev.id)<0)s.done.push(ev.id);delete s.partial[ev.id]}else if(cs==="partial")s.partial[ev.id]={step:(ev.run||{}).step||null,k:(ev.run||{}).k||0,t:now};else delete s.partial[ev.id];re=true;break;
    case"jump":s.done=s.done.filter(function(x){return x!==ev.id});s.skipped=s.skipped.filter(function(x){return x!==ev.id});force=ev.id;re=true;break;
    case"skip":if(ev.how==="seen"){if(s.done.indexOf(ev.id)<0)s.done.push(ev.id)}else if(s.skipped.indexOf(ev.id)<0)s.skipped.push(ev.id);delete s.partial[ev.id];re=true;break;
    case"detour":s.held={kind:"detour",why:ev.kind||"",t:now};if(ev.id)s.walked.push({id:ev.id,how:"detour"});break;
    case"detourEnded":if(s.held)s.held=Object.assign({},s.held,{offer:now});re=true;break;
    case"stopped":s.held={kind:"stopped",why:ev.kind||"",t:now};s.paused=null;break;
    case"walkoff":s.held={kind:"walkoff",why:"",t:now};s.paused=null;break;
    case"continue":s.held=null;s.paused=null;re=true;break;
    case"pause":s.paused={t:now};break;
    case"resume":s.paused=null;break;
    case"moved":var nx=by(routeNext(s)),pv=by(s.last);if(s.phase==="link"&&nx&&ctx.here!=null){var d=pv?Math.sign(nx.m-pv.m):0;if(d&&(ctx.here-nx.m)*d>ROUTE_FLEX.past_m)re=true}break;
    case"blocked":s.blocked[ev.id]=now+ROUTE_FLEX.blocked_s*1000;re=true;break;
    case"unblocked":delete s.blocked[ev.id];re=true;break;
    // _4.7 A1, call 170 a: a suggested place added (its stop already in ctx.stops) comes next: the visitor who taps Add wants to go
    // there now; the rest of the route is planned again after it (the honest minutes said)
    case"insert":force=ev.id;re=true;break;
    case"laterOffered":if(s.laterOffered.indexOf(ev.id)<0)s.laterOffered.push(ev.id);break;
    // round P10.7d (study V6, V7): the visitor took places out or put them back (the place bar): the plan again, the place playing now kept first
    case"out":s.out=(ev.out||[]).filter(function(id){return!(s.phase==="stop"&&id===s.at)});force=s.phase==="stop"?s.at:null;re=true;break;
    case"dwell":if((ev.s||0)>=ROUTE_FLEX.pivot_s&&ev.id!==routeNext(s)&&routeLeft(stops,s).some(function(x){return x.id===ev.id})){force=ev.id;re=true}break}
  if(!re)return s;
  // where the visitor stands: the camera's place, else the stop just played (no camera: the rest view)
  var here=ctx.here!=null?ctx.here:s.last&&by(s.last)?by(s.last).m:null,oc=Object.assign({},ctx,{here:here,force:force,blocked:s.blocked,now:now}),r=routeOrder(routeLeft(stops,s),oc);
  s.order=r.order;s.why=r.why;s.cost=r.cost;s.walkM=r.walkM;s.plans++;s.at=r.order[0]||null;
  if(ev.type==="start")s.phase=s.at?"stop":"end";else if(ev.type==="stopEnded"||ev.type==="jump"||ev.type==="continue"||ev.type==="stopCut"||ev.type==="detourEnded")s.phase=s.at?"link":"end";return s}

/* ----- round P10.4 (call 129 d; study _4.5 E1, §5.1, Q1 a): the welcome's doors and the visit's clock (pure; Unity, PROPOSED: WallWelcome,
   VisitClock). Round P10.7t: the late joiner retired (no visit minutes to be late against; the finish times inform instead) ----- */
/* the welcome's doors in their order: the recommended one first. o: {saved: {n, m} (a route kept: stop n of m) or null, play, watch (the
   author's doors; Off leaves them out), playReady (a game plays: else Play says a gentle "soon"), min (the tour's honest minutes)}.
   A route kept: Continue the tour (stop n of m) first, Start again beside it; else Take the tour. Then Play, Watch the wall, and Just look
   around, always last (it is the visit's free exploring) */
function welcomeDoors(o){o=o||{};var out=o.saved?[{k:"continue",n:o.saved.n,m:o.saved.m},{k:"again",beside:true}]:[{k:"tour",min:o.min||0}];
  if(o.play!==false)out.push({k:"play",soon:!o.playReady});if(o.watch!==false)out.push({k:"watch"});out.push({k:"look"});return out}
/* the visit's clock (ms): the welcome starts it (a new visit); a route starts it only when nothing has (a page opened mid-visit) */
function visitClock(t0,ev,now){return ev==="welcome"?now:t0||now}
