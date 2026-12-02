/* Stories everywhere, the pure rules (round 80 % Stories, calls 178, 196; study _4.9 P4, P6, P7, P8, F10, §5.4, §5.5, §5.8): Node-testable
   (tests/test14p runs this file as the page runs it). No drawing; the page's side is world/story-shelf.js and world/story-weave.js.
   - The visit's story memory: the stories heard (Heard ✓, never offered twice), how each ended (never two asks in a row), the stories
     offered and when; kept across visits only when the visitor's memory is kept (Remember across visits On) and the visitor lets the
     suggestions remember the visit (Settings › The guide › Suggestions: From this visit).
   - The shelf (P6): every story once, grouped by the wall's sections (its first place's section, in the wall's order), each its kind, its
     length at this visit and Heard ✓; "n of m heard". A finite list: nothing plays the next story by itself (§5.8 rule 1).
   - The spine of a route (P4, §5.5): the hook (the finale's story: its tease at the start, its gist at the end), at most two teasers a
     route (Fun one, Quick none), each said on a link and paid off at the very next stop, the callback at the end (the first teaser's story),
     and once a tour a cameo (the first stop with a story's cameo).
   - The ambient story offer (P7): a story is offered when its first place is held in view; never one heard or already offered; at most one
     unprompted story offer every 4 minutes (on top of the one pace, the one unprompted manager's offer pace (services/unprompted-plan.js), which the caller asks first).
   Unity PROPOSED: StoryMemory (the visit's, plain C#), StoryShelfRule, RouteSpineRule, StoryOfferRule, StoryEndRule (EditMode-tested). */

/* the rules (code, not settings): the teasers a route (Fun one, Expert two, Quick none), the minutes between two unprompted story offers,
   the stories the card's Stories section shows before "More stories ›" (call 199 (2)) */
var SHELF_RULES={teasers:{fun:1,expert:2,quick:0},offer_gap_min:4,card:3};

/* ----- the visit's memory ----- */
function storyMemNew(){return{heard:[],ends:[],offered:[],offerAt:null,kept:[]}}
/* a story heard to its end (Look up): heard once, how it ended (its plan's end kind) */
function storyHeardAdd(mem,id,endKind){var m=Object.assign(storyMemNew(),mem||{});m.heard=m.heard.slice();m.ends=m.ends.slice();if(m.heard.indexOf(id)<0)m.heard.push(id);m.ends.push({id:id,kind:endKind||"none"});return m}
/* heard this visit, or in an earlier visit that was kept */
function storyIsHeard(mem,id){var m=mem||{};return(m.heard||[]).indexOf(id)>=0||(m.kept||[]).indexOf(id)>=0}
/* the visit's last story ended on an ask (a question, myth or fact): the next story's ask is told instead (§5.8 rule 9) */
function storyLastAsk(mem){var e=((mem||{}).ends||[]).slice(-1)[0];return!!e&&STORY_RULES.asks.indexOf(e.kind)>=0}
/* the memory a new visit starts with: the stories heard so far kept when allowed (o {remember: the author's Remember across visits,
   pref: the visitor's Suggestions, returning: the same visitor back}), else none */
function storyMemNext(mem,o){o=o||{};var m=mem||storyMemNew(),keep=!!o.returning&&o.remember!==false&&(o.pref||"visit")==="visit",kept=keep?(m.kept||[]).slice():[];
  if(keep)(m.heard||[]).forEach(function(id){if(kept.indexOf(id)<0)kept.push(id)});return Object.assign(storyMemNew(),{kept:kept})}

/* ----- the shelf ----- */
/* stories: [{id, name, kind, x (its first place along the wall), len_s, places (names)}]; sections: [{id, name, x0, x1}] in the wall's
   order; mem: the memory. -> {groups: [{id, name, rows: [{id, name, kind, len_s, places, heard}]}], n, heard} (each story once) */
function storyShelf(stories,sections,mem){var secs=sections||[],seen={},groups=secs.map(function(s){return{id:s.id,name:s.name,rows:[]}}),last=groups[groups.length-1],nh=0,n=0;
  (stories||[]).slice().sort(function(a,b){return(a.x==null?1e9:a.x)-(b.x==null?1e9:b.x)}).forEach(function(st){if(!st||seen[st.id])return;seen[st.id]=1;
    var k=secs.map(function(s){return st.x!=null&&st.x>=s.x0&&st.x<s.x1}).indexOf(true),g=k>=0?groups[k]:last;if(!g)return;var h=storyIsHeard(mem,st.id);
    g.rows.push({id:st.id,name:st.name,kind:st.kind,len_s:st.len_s,places:st.places||[],heard:h});n++;if(h)nh++});
  return{groups:groups.filter(function(g){return g.rows.length}),n:n,heard:nh}}

/* the card's Stories section (call 199 (2)): the few nearest the place, then "More stories ›". stories: [{id, own (the place's own: its
   card's story or a story starting there), dx (wall units from the place to the story's nearest place), heard}]; n (SHELF_RULES.card).
   The place's own first, then the ones passing through; inside each, unheard before heard, then the nearest; -> {ids, more (how many
   are left for More stories ›)} */
function storyCardPick(stories,n){var L0=(stories||[]).slice(),k=n==null?SHELF_RULES.card:n;
  L0.sort(function(a,b){return(a.own?0:1)-(b.own?0:1)||(a.heard?1:0)-(b.heard?1:0)||(+a.dx||0)-(+b.dx||0)});
  return{ids:L0.slice(0,k).map(function(x){return x.id}),more:Math.max(0,L0.length-k)}}

/* ----- the spine of a route (P4) ----- */
/* stops: the route's places in order; stories: [{id, first (its first place), tease, gist, callback (bools: its words exist), finale (it is
   reached from the route's finale), cameo (the place of its cameo beat, or ""), route (a story route's own story)}]; mem; ctx {aud, len}.
   -> {hook: id | null, teasers: [{from, to, place, story}], callback: id | null, cameo: {stop, place, story} | null} */
function routeSpine(stops,stories,mem,ctx){ctx=ctx||{};var SL=stories||[],quick=ctx.len==="quick",max=quick?SHELF_RULES.teasers.quick:SHELF_RULES.teasers[ctx.aud==="fun"?"fun":"expert"],
    hook=SL.filter(function(s){return s.finale&&s.tease&&s.gist})[0]||null,used={},out={hook:hook?hook.id:null,teasers:[],callback:null,cameo:null};if(hook)used[hook.id]=1;
  (stops||[]).forEach(function(pl,i){if(!i||out.teasers.length>=max)return;var t=routeTeaser(SL,pl,mem,used);if(t){used[t.id]=1;out.teasers.push({from:i-1,to:i,place:pl,story:t.id})}});
  if(!quick&&out.teasers.length){var c=SL.filter(function(s){return s.id===out.teasers[0].story&&s.callback})[0];out.callback=c?c.id:null}
  if(!quick)(stops||[]).some(function(pl,i){var c=SL.filter(function(s){return s.cameo===pl&&!s.route})[0];if(c){out.cameo={stop:i,place:pl,story:c.id};return true}return false});
  return out}
/* the teaser for the link into a place: a story whose first place it is, with its tease and its gist (so it can be paid off there), not
   heard, not used on this route yet */
function routeTeaser(stories,place,mem,used){return(stories||[]).filter(function(s){return s.first===place&&s.tease&&s.gist&&!s.route&&!(used||{})[s.id]&&!storyIsHeard(mem,s.id)})[0]||null}

/* ----- the ambient story offer (P7) ----- */
/* a story offered for the place held in view (its first place there), unheard and never offered; at most one unprompted story offer every
   SHELF_RULES.offer_gap_min. stories: [{id, first}]; now in ms. -> {id, why} (id null when none) */
function storyOfferDue(stories,place,mem,now){var m=mem||{},gap=SHELF_RULES.offer_gap_min*60000;
  var c=(stories||[]).filter(function(s){return s.first===place&&!storyIsHeard(m,s.id)&&(m.offered||[]).indexOf(s.id)<0})[0];if(!c)return{id:null,why:"no story starts here that is new to the visitor"};
  if(m.offerAt!=null&&now-m.offerAt<gap)return{id:null,why:"a story was offered less than "+SHELF_RULES.offer_gap_min+" min ago",at:m.offerAt+gap};return{id:c.id,why:""}}
function storyOffered(mem,id,now){var m=Object.assign(storyMemNew(),mem||{});m.offered=m.offered.concat([id]);m.offerAt=now;return m}
