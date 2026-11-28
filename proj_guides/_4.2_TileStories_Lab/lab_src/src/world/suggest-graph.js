/* The suggestions' graph (round P10.7f, call 145 e; study _4.7 v1 §4.1-§4.3, §6.1): pure, no page state. The places' facets propose the
   edges between them: each edge has a strength (a noisy-or over the facets the pair shares, each the specificity of its best shared value
   times the facet's confidence), a reason (the facet that weighs most) and its review tier. Only the author's decisions are stored, as
   links on a place (an own link with its why, a confirmed proposal, a hidden pair, a hidden facet of a pair); the edges are computed,
   never stored, and made again at load and after every edit (world/suggest.js). Unity (PROPOSED): SuggestGraph.Build(places, terms),
   PlaceLink, SuggestRules (plain C#, these fixtures in EditMode tests).
   A place here: {id, m (its metres along the wall), soon, vals: {facet: [values]}}; a link: {a, b (place ids), why, state: "own" |
   "confirmed" | "hidden", facet (a hidden facet, or the reason a confirm kept)}. */
/* each facet's confidence, Expert then Fun (§4.1; Fun reads the near and the motifs higher, people and styles lower): code declarations,
   shown passively in the Editor. story is the author's own link, near the distance along the wall */
var SUGGEST_C={story:[0.8,0.8],people:[0.55,0.2],style:[0.45,0.15],era:[0.35,0.1],fate:[0.35,0.3],today:[0.2,0.1],fn:[0.3,0.2],category:[0.3,0.25],
  interest:[0.3,0.2],motif:[0.2,0.45],section:[0.15,0.3],near:[0.3,0.5]};
/* how much an edge resting on a facet needs the author's eye (§4.1, §4.6): own (the author wrote it), skip (a computed fact or one set for
   its own sake: no review), glance (a true fact that may make a weak story: "to glance at" until confirmed) */
var SUGGEST_TIER={story:"own",people:"glance",style:"glance",era:"skip",fate:"skip",today:"skip",fn:"glance",category:"skip",interest:"glance",
  motif:"skip",section:"skip",near:"skip"};
/* the facets read from a place's values, in the reason's tie order (near and story are not values) */
var SUGGEST_FACETS=["people","style","era","fate","today","fn","category","interest","motif","section"];
/* propose: an edge is proposed at this strength; top: the rows a place's accordion opens; near_m: the distance at which nearness falls to
   1/e (one section of the real wall); near_min: below it nearness is not evidence; dots: the strength mark's three steps */
var SUGGEST_RULES={propose:0.40,top:3,near_m:2.8,near_min:0.05,dots:[0.40,0.60,0.80]};
/* a value's specificity, per facet: 1 when two places share it, less when more do, 0 when one place alone holds it (nothing to share):
   ln(N / n) / ln(N / 2), clipped to 0-1 (on 7 places: 2 -> 1.00, 3 -> 0.68, 4 -> 0.45). {facet: {value: spec}} */
function facetSpec(places){var N=(places||[]).length,T={};
  SUGGEST_FACETS.forEach(function(f){var n={};places.forEach(function(p){suggestUniq((p.vals||{})[f]).forEach(function(v){n[v]=(n[v]||0)+1})});
    var t=T[f]={};Object.keys(n).forEach(function(v){t[v]=n[v]<2?0:N<=2?1:Math.max(0,Math.min(1,Math.log(N/n[v])/Math.log(N/2)))})});return T}
function suggestUniq(list){var out=[];(list||[]).forEach(function(v){if(v!==""&&v!=null&&out.indexOf(v)<0)out.push(v)});return out}
/* the links that concern one pair (either way round) */
function suggestPairLinks(links,a,b){return(links||[]).filter(function(l){return l.a===a&&l.b===b||l.a===b&&l.b===a})}
/* one pair's edge: {a, b, s (strength), ms: [{f, v, m (its match 0-1), e (its evidence)}] strongest first, why (the reason's facet), tier,
   own, confirmed, hidden, link (the own or deciding link, for its why and its owner)}. A hidden facet's evidence is left out; a hidden
   pair keeps its strength (the author still sees it, struck through) and is never proposed */
function edgeOf(a,b,spec,links,aud){var ci=aud==="fun"?1:0,ms=[],L=suggestPairLinks(links,a.id,b.id),off=function(f){return L.some(function(l){return l.state==="hidden"&&l.facet===f})};
  var own=L.filter(function(l){return l.state==="own"})[0]||null,hid=L.filter(function(l){return l.state==="hidden"&&!l.facet})[0]||null,conf=L.filter(function(l){return l.state==="confirmed"})[0]||null;
  if(own&&!off("story"))ms.push({f:"story",v:own.why||"",m:1,e:SUGGEST_C.story[ci]});
  SUGGEST_FACETS.forEach(function(f){if(off(f))return;var A=suggestUniq((a.vals||{})[f]),best=null;
    suggestUniq((b.vals||{})[f]).forEach(function(v){if(A.indexOf(v)<0)return;var m=(spec[f]||{})[v]||0;if(!best||m>best.m)best={f:f,v:v,m:m}});
    if(best&&best.m>0){best.e=SUGGEST_C[f][ci]*best.m;ms.push(best)}});
  if(!off("near")&&a.m!=null&&b.m!=null){var d=Math.abs(a.m-b.m),mn=Math.exp(-d/SUGGEST_RULES.near_m);if(mn>SUGGEST_RULES.near_min)ms.push({f:"near",v:Math.round(d*10)/10,m:mn,e:SUGGEST_C.near[ci]*mn})}
  ms.sort(function(x,y){return y.e-x.e||y.m-x.m});
  var s=1-ms.reduce(function(q,x){return q*(1-x.e)},1),why=ms.length?ms[0].f:"";
  return{a:a.id,b:b.id,s:s,ms:ms,why:why,tier:why?SUGGEST_TIER[why]:"",own:!!own,confirmed:!!conf,hidden:!!hid,soon:!!(a.soon||b.soon),link:own||hid||conf||null}}
/* the wall's graph: every pair that shares at least one facet (or that the author linked) */
function graphOf(places,links,aud){var spec=facetSpec(places),out=[];
  for(var i=0;i<places.length;i++)for(var j=i+1;j<places.length;j++){var e=edgeOf(places[i],places[j],spec,links,aud);if(e.ms.length||e.own||e.hidden)out.push(e)}return out}
/* an edge's state for the author: "hidden", "own", "confirmed", "glance" (a glance-tier proposal not confirmed yet: "to glance at"),
   "proposed" (working, nothing to review), or "" (not proposed: under the threshold) */
function linkState(e){return e.hidden?"hidden":e.own?"own":e.s<SUGGEST_RULES.propose?"":e.confirmed?"confirmed":e.tier==="glance"?"glance":"proposed"}
/* one place's Linked places: {top (the author's own links first, then the proposals by strength, at most k), more (the other proposals,
   weaker), hidden (its hidden pairs, struck through)}; an edge's other place is other(e, id) */
function topLinks(id,graph,k){k=k==null?SUGGEST_RULES.top:k;var mine=(graph||[]).filter(function(e){return e.a===id||e.b===id}),by=function(x,y){return y.s-x.s};
  var own=mine.filter(function(e){return e.own&&!e.hidden}).sort(by),prop=mine.filter(function(e){return!e.own&&!e.hidden&&e.s>=SUGGEST_RULES.propose}).sort(by),all=own.concat(prop);
  return{top:all.slice(0,k),more:all.slice(k),hidden:mine.filter(function(e){return e.hidden}).sort(by)}}
function linkOther(e,id){return e.a===id?e.b:e.a}
/* the strength's quiet mark: 1, 2 or 3 dots (0 under the threshold), never a number for the visitor */
function linkDots(s){return SUGGEST_RULES.dots.filter(function(t){return s>=t-1e-9}).length}
