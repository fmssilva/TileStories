/* The suggestions' engine (round P10.7g, calls 145, 164, 166; study _4.7 v1 §4.5, §4.8, §4.9, §5 F1 A3 X1 T1, §6.1-§6.3): pure, no page
   state. Over the graph (world/suggest-graph.js): the ranker (the anchor 60 %, the visit's memory 40 %, the place's rank as a small prior,
   then MMR), each suggestion's reason, the gates before any score, the visit's memory (weighted events halved every 10 minutes), and the
   one pace of every unprompted offer (the ambient offer, a look suggestion, an in-tour ask). The page's glue: world/suggest-moments.js
   (the moments, the memory's one writer) and world/tour-asks.js (the asks). Unity (PROPOSED): SuggestionRanker, SessionTasteProfile,
   OfferPace (plain C#, these fixtures in EditMode tests). */
/* the ranker's rules (code declarations, shown passively on Experiences › 6.0 › Suggestions): m the anchor's share once the visit has a
   memory (1 without one), lambda MMR's, prior the level rank's weight, offer the score a suggestion needs (Expert, Fun: X1), half_min the
   memory's half-life, notnow_min how long Not now and an offer keep a place away, far_m how far a suggestion may be (but at the end and in
   the search), notkind Not this kind's factor, k how many a moment shows (Expert up to 2, What next? 3; Fun 1) */
var SUGGEST_RANK={m:0.6,lambda:0.7,prior:0.1,offer:{expert:0.40,fun:0.45},half_min:10,notnow_min:10,far_m:10,notkind:0.3,
  k:{expert:{stop:1,look:1,end:3,search:2},fun:{stop:1,look:1,end:1,search:1}}};
/* the weights of the visit's signals (§4.8): a look held 12 s (1, plus 0.5 per extra 12 s, at most 2), a card opened, a tour heard to its
   end, Tell me more, a story page read, a heart (My list), a find (to its motif), a game's answer (right, wrong: curiosity), Skip Later */
var SUGGEST_W={look:1,look_more:0.5,look_max:2,card:0.5,heard:2,more:1,read:1,kept:3,find:1,right:0.5,wrong:1,later:0.5};
/* ----- the visit's memory: [{id | motif, kind, w, t}], in memory only, for this visit ----- */
function memoryAdd(mem,ev){var out={events:((mem&&mem.events)||[]).slice()};if(ev&&(ev.id||ev.motif)&&+ev.w>0)out.events.push({id:ev.id||"",motif:ev.motif||"",kind:ev.kind||"",w:+ev.w,t:+ev.t||0});return out}
/* the memory's weights now: {places: {id: w}, motifs: {motif: w}}, each event halved every half_min minutes */
function memoryAt(mem,now){var out={places:{},motifs:{}},h=SUGGEST_RANK.half_min*60000;((mem&&mem.events)||[]).forEach(function(e){var w=e.w*Math.pow(0.5,Math.max(0,(now-e.t))/h);
  if(e.id)out.places[e.id]=(out.places[e.id]||0)+w;else if(e.motif)out.motifs[e.motif]=(out.motifs[e.motif]||0)+w});return out}
/* ----- the gates (§4.9): why a place is never suggested now, or "" ----- */
/* c: {id, soon}; g: {anchor, done, ahead, kept, never, dismissed (ids), notNow ({id: until}), offered ({id: t}), far ({id: metres}),
   farOk (the route's end, the search), edge (the anchor's edge to c)} */
function suggestGate(c,g,now){g=g||{};var has=function(l){return(l||[]).indexOf(c.id)>=0},quiet=SUGGEST_RANK.notnow_min*60000;
  if(c.id===g.anchor)return"anchor";if(c.soon)return"soon";if(has(g.done))return"done";if(has(g.ahead))return"ahead";if(has(g.kept))return"kept";if(has(g.never))return"never";
  if(g.edge&&g.edge.hidden)return"hidden";if(has(g.dismissed))return"dismissed";if((g.notNow||{})[c.id]>now)return"not now";
  if((g.offered||{})[c.id]!=null&&now-g.offered[c.id]<quiet)return"offered";if(!g.farOk&&g.far&&g.far[c.id]>SUGGEST_RANK.far_m)return"far";return""}
/* ----- the ranker (§4.5, §6.1) ----- */
function suggestEdge(graph,a,b){if(!a||!b||a===b)return null;for(var i=0;i<graph.length;i++){var e=graph[i];if(e.a===a&&e.b===b||e.a===b&&e.b===a)return e}return null}
function suggestSim(graph,a,b){var e=suggestEdge(graph,a,b);return e&&!e.hidden?e.s:0}
/* the best suggestions for an anchor (a place id, or null: the visit's memory alone). pool: [{id, rank, soon, motifs}]; ctx: {graph, aud,
   k, now, gate (suggestGate's), notKind ({facet: true}: Not this kind), learn (false: the anchor alone), all (true: every candidate, under
   the threshold too)}. Returns [{id, score, why: {f, v, from}}], best first (MMR) */
function suggestRank(anchor,memory,pool,ctx){ctx=ctx||{};var G=ctx.graph||[],now=+ctx.now||0,R=pool.reduce(function(a,p){return Math.max(a,+p.rank||1)},1),fun=ctx.aud==="fun";
  var M=ctx.learn===false?{places:{},motifs:{}}:memoryAt(memory,now),ids=Object.keys(M.places),mots=Object.keys(M.motifs),has=ids.length||mots.length,m=has?(anchor?SUGGEST_RANK.m:0):1;
  var cMotif=SUGGEST_C.motif[fun?1:0],nk=ctx.notKind||{};
  var rel=function(c){var e=anchor?suggestEdge(G,anchor,c.id):null,a=e&&!e.hidden?e.s:0,why=e&&e.ms[0]?{f:e.ms[0].f,v:e.ms[0].v,from:""}:null;if(why&&nk[why.f])a*=SUGGEST_RANK.notkind;
    var r=a;if(has){var s=0,w=0,best=null;ids.forEach(function(q){var x=q===c.id?null:suggestEdge(G,q,c.id),xs=x&&!x.hidden?x.s:0;if(x&&x.ms[0]&&nk[x.ms[0].f])xs*=SUGGEST_RANK.notkind;s+=M.places[q]*xs;w+=M.places[q];
        if(x&&x.ms[0]&&xs>0&&(!best||M.places[q]*xs>best.k))best={k:M.places[q]*xs,why:{f:x.ms[0].f,v:x.ms[0].v,from:q}}});
      mots.forEach(function(mo){w+=M.motifs[mo];if((c.motifs||[]).indexOf(mo)>=0){s+=M.motifs[mo]*cMotif;if(!best||M.motifs[mo]*cMotif>best.k)best={k:M.motifs[mo]*cMotif,why:{f:"motif",v:mo,from:"find"}}}});
      var pr=w?s/w:0;r=m*a+(1-m)*pr;if((1-m)*pr>m*a&&best)why=best.why}
    return{id:c.id,score:r+SUGGEST_RANK.prior*(R-(+c.rank||R)+1)/R,why:why||{f:"",v:"",from:""}}};
  var cand=pool.filter(function(c){return!suggestGate(c,Object.assign({},ctx.gate||{},{anchor:anchor,edge:anchor?suggestEdge(G,anchor,c.id):null}),now)}).map(rel),out=[],k=ctx.k||3,lam=SUGGEST_RANK.lambda;
  while(out.length<k&&cand.length){var bi=0,bv=-1e9;cand.forEach(function(x,i){var red=out.length?Math.max.apply(null,out.map(function(y){return suggestSim(G,y.id,x.id)})):0,v=lam*x.score-(1-lam)*red;if(v>bv){bv=v;bi=i}});out.push(cand.splice(bi,1)[0])}
  if(ctx.all)return out;var th=SUGGEST_RANK.offer[fun?"fun":"expert"];return out.filter(function(x){return x.score>=th-1e-9})}
/* a suggestion's reason as Azu's line reads it: the facet and its value, and the place it comes from when the visit's memory gave it
   ("because you kept the Twin-tower church"); "" when it has none */
function suggestWhy(c){var w=c&&c.why||{};return{f:w.f||"",v:w.v==null?"":w.v,from:w.from||""}}
/* ----- the one pace of every unprompted offer (§5 F1, §6.7 rules 4-5) ----- */
/* gap_min: How often (Experiences › 6.0 › Azu's offers: Rarely every 8 min, Sometimes every 4, Off never); first_min: an ask or a look not
   before the visit's 3rd minute (the ambient offer answers the visitor's own lingering, so it may come at once); solemn_min: nothing for 2
   minutes after a Solemn scene; asks_max: at most three unprompted asks a visit; notnow_max: three Not nows end the suggestions (an ask
   still comes once); ignored: two ignored in a row double the gap; fold_s: an offer folds after 8 s (silence); order: when two are due at
   once, the ask first (it improves what follows), then the ambient offer, then a look. Round P10.8 (_4.5 §5.1, E2): a show (a moment of
   Experiences › 6.3, the route's finale) is offered once a visit (show_max), never within show_gap_min of another show or a scene
   (lastBig), and never two shows in a row (lastBigKind); How often and the first minutes do not hold it (the finale is the route's) */
var OFFER_PACE={gap_min:{rarely:8,sometimes:4},first_min:3,solemn_min:2,asks_max:3,notnow_max:3,ignored:2,fold_s:8,order:["ask","ambient","look"],show_max:1,show_gap_min:10};
/* may an offer of this kind ("ask", "ambient", "look", "show") speak now? st: {often, t0 (the visit's start), last (the last unprompted
   offer), ignored, notNow, asks, solemn (a Solemn scene now), solemnEnd, busy (a game, a sentence, a card, a panel, the welcome, another
   offer), shows (the shows offered or played this visit), lastBig (when the last show or scene played), lastBigKind ("show" | "scene")}.
   Returns {ok, why, at (when it may, if known)} */
function offerPace(st,now,kind){st=st||{};var P=OFFER_PACE,gap=P.gap_min[st.often||"sometimes"];
  if(gap==null&&kind!=="show")return{ok:false,why:"off"};if(st.busy)return{ok:false,why:"busy"};if(st.solemn)return{ok:false,why:"solemn"};
  if(st.solemnEnd&&now-st.solemnEnd<P.solemn_min*60000)return{ok:false,why:"after a solemn scene",at:st.solemnEnd+P.solemn_min*60000};
  if(kind==="show"){if((+st.shows||0)>=P.show_max)return{ok:false,why:"one show a visit"};if(st.lastBigKind==="show")return{ok:false,why:"never two shows in a row"};
    if(st.lastBig!=null&&now-st.lastBig<P.show_gap_min*60000)return{ok:false,why:"a show or a scene less than "+P.show_gap_min+" min ago",at:st.lastBig+P.show_gap_min*60000};return{ok:true,why:""}}
  if(kind==="ask"&&(+st.asks||0)>=P.asks_max)return{ok:false,why:"three asks"};
  if(kind!=="ask"&&(+st.notNow||0)>=P.notnow_max)return{ok:false,why:"three not nows"};
  if(kind!=="ambient"&&st.t0!=null&&now-st.t0<P.first_min*60000)return{ok:false,why:"the visit's first minutes",at:st.t0+P.first_min*60000};
  var g=gap*60000*((+st.ignored||0)>=P.ignored?2:1);if(st.last!=null&&now-st.last<g)return{ok:false,why:"the gap",at:st.last+g};return{ok:true,why:""}}
/* the pace's state after an offer: shown (it counts: the gap, an ask), taken (answered), ignored (it folded unanswered), notnow; a show
   or a scene that played (outcome "played": a show counts once a visit, and both start the 10 minutes) */
function paceAfter(st,kind,outcome,now){var s=Object.assign({},st||{});if(kind==="show"||kind==="scene"){if(outcome==="played"||outcome==="shown"){if(kind==="show"&&outcome==="shown")s.shows=(+s.shows||0)+1;if(outcome==="played"){s.lastBig=now;s.lastBigKind=kind}}return s}
  if(outcome==="shown"){s.last=now;if(kind==="ask")s.asks=(+s.asks||0)+1}
  else if(outcome==="ignored")s.ignored=(+s.ignored||0)+1;else if(outcome==="notnow"){s.notNow=(+s.notNow||0)+1;s.ignored=0}else if(outcome==="taken")s.ignored=0;return s}
/* of the kinds due at the same moment, the one that speaks first */
function offerFirst(kinds){var o=OFFER_PACE.order;return(kinds||[]).slice().sort(function(a,b){return o.indexOf(a)-o.indexOf(b)})[0]||null}
/* an in-tour ask answered: the setting it writes, or none (Not now, or silence: the default stays, §6.7 rule 5). ask: {answers: [[value,
   word]]}; pick: an answer's value, "notnow", or null (folded unanswered) */
function askOutcome(ask,pick){if(pick==null)return{set:false,outcome:"ignored"};if(pick==="notnow")return{set:false,outcome:"notnow"};
  var a=(ask&&ask.answers||[]).filter(function(x){return String(x[0])===String(pick)})[0];return a?{set:true,value:a[0],outcome:"taken"}:{set:false,outcome:"ignored"}}
