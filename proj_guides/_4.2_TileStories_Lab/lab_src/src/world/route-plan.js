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
  for(var i=0;i<stops.length;i++){var ls=(o.link?o.link(i):0)+(i<stops.length-1?pace.walk:0);links.push({from:stops[i].place,to:i<stops.length-1?stops[i+1].place:null,secs:ls});total+=ls}
  return{len:len,pace:pace,stops:out,links:links,secs:total,min:Math.max(1,Math.round(total/60))}}
