/* The wall games' pure rules (round P10.6, call 118 c; study _4.5 G4, G8, G9, §5.5): put the tiles back's pieces and its snap, the quest's
   clues and their order, the family roles' lines. No drawing, no state: world/wall-puzzle.js, world/wall-quest.js and world/game-family.js
   call them, tests/test13g runs them in Node. Unity (PROPOSED): PuzzlePlan and SnapRule (G4), QuestPlan (G8), FamilyRoles (G9), plain C#
   classes EditMode-tested; the pieces are quads under the wall root, a drop is a raycast on the wall plane, in the wall's units.
   - Put the tiles back (G4): a section shows gaps and the pieces float beside the wall; Fun gets 3 big pieces with a magnetic snap, Expert
     5 smaller ones with a tighter snap (PUZZLE_FORMS: a code declaration, shown on Experiences › 6.0). A piece is a square tile of the wall
     round a spot: the section's finds first (their middles, in wall order), then tiles spread evenly over the section, never two pieces
     on each other, never past the wall's edge.
   - The quest (G8): its clues in order, each a find (G1, by looking) then its tile put back (G4); a find only counts as the clue shown
     (the order is the story's); "Lost things" drafts the clues from the hunt's finds: one a section first, then the rest, in wall order.
   - Family roles (G9): the Reader's "psst" line is the find's own line for the grown-up, else the hint; "Pass the phone!" between finds
     (never after the last); the team's stars, one a find the family found together.
   - The quiz rally (G6, round P10.7): which questions a rally asks (per visit length, at a stop), an answer judged on the wall (right, a
     near miss that counts, wrong, nothing), what follows it (Fun's Try again). The timeline sort (G5): a date's era, the deck (one card a
     stop, Expert's 1755 and Pombaline years), a try judged by eras, its tries. The medals (round P10.7f): one rule each, a facet, a value and a count.
     world/wall-rally.js, world/wall-sort.js and screen/album.js call them. */
var PUZZLE_FORMS={fun:{n:3,size:56,tol:24,magnet:true},expert:{n:5,size:36,tol:8,magnet:false}};
/* the form an audience plays (an audience with none plays Fun's) */
function puzzleFormOf(aud){return PUZZLE_FORMS[aud]||PUZZLE_FORMS.fun}
/* the pieces of a section: sec {x0, x1}, finds [{id, x, y}] (the section's find zones' middles), n pieces of size s (wall units) on a wall
   W x H. Returns [{id, x, y, s}] (the piece's middle), at most n: the finds first in wall order, then spread tiles ("t1"...), none
   overlapping another or the wall's edge */
function puzzlePieces(sec,finds,n,s,W,H){var out=[],h=s/2,fit=function(x,y){return x-h>=Math.max(0,sec.x0)&&x+h<=Math.min(W,sec.x1)&&y-h>=0&&y+h<=H&&out.every(function(p){return Math.abs(p.x-x)>=s||Math.abs(p.y-y)>=s})};
  (finds||[]).slice().sort(function(a,b){return a.x-b.x}).forEach(function(f){if(out.length<n){var x=Math.max(sec.x0+h,Math.min(sec.x1-h,f.x)),y=Math.max(h,Math.min(H-h,f.y));if(fit(x,y))out.push({id:f.id,x:x,y:y,s:s})}});
  // the rest: tiles over the section, three rows (the painted city's middle band), columns a piece apart, the middle column first
  var cols=Math.max(1,Math.floor((sec.x1-sec.x0)/s)),rows=[0.45,0.65,0.3],k=0;
  for(var r=0;r<rows.length&&out.length<n;r++)for(var c=0;c<cols&&out.length<n;c++){var x=sec.x0+(c+0.5)*(sec.x1-sec.x0)/cols,y=H*rows[r];if(fit(x,y))out.push({id:"t"+(++k),x:x,y:y,s:s})}
  return out}
/* the snap: a piece dropped at drop {x, y} (its middle, wall units) goes home {x, y} when within tol; d its distance */
function snapRule(drop,home,tol){var d=Math.hypot(drop.x-home.x,drop.y-home.y);return{snap:d<=tol,d:d}}
/* the magnet (Fun): while dragged within twice the tolerance, its gap glows (the pull to come) */
function snapNear(drop,home,tol){return Math.hypot(drop.x-home.x,drop.y-home.y)<=2*tol}
/* ----- the quest (G8) ----- */
/* "Lost things": the quest's draft clues from the hunt's finds [{id, x (its home zone's middle)}] and the sections [{x0, x1}]: the first find
   of each section (wall order), then the other finds in the hunt's order, n in all; returned in wall order (the story walks the wall) */
function questDraft(finds,sections,n){var pick=[],has=function(f){return pick.indexOf(f)>=0};
  (sections||[]).forEach(function(s){var f=(finds||[]).filter(function(q){return q.x>=s.x0&&q.x<s.x1+(s===sections[sections.length-1]?1e-9:0)}).sort(function(a,b){return a.x-b.x})[0];if(f&&pick.length<n)pick.push(f)});
  (finds||[]).forEach(function(f){if(pick.length<n&&!has(f))pick.push(f)});
  return pick.sort(function(a,b){return a.x-b.x}).map(function(f){return f.id})}
/* the clue now: the first clue not done, in order (-1: all done); done {find id: true} */
function questNext(clues,done){for(var i=0;i<(clues||[]).length;i++)if(!(done||{})[clues[i].find])return i;return-1}
/* a find counts only as the clue shown (the story's order): clues[i].find */
function questAccepts(clues,i,findId){return i>=0&&!!clues[i]&&clues[i].find===findId}
/* ----- family roles (G9) ----- */
/* the Reader's psst for a find: its line for the grown-up when written, else the hint (the ladder's direction); none without roles */
function familyPsst(on,reader,hint){if(!on)return null;var r=String(reader||"").trim(),h=String(hint||"").trim();return r?{kind:"reader",text:r}:h?{kind:"hint",text:h}:null}
/* "Pass the phone!" after find k of n (0-based) is put back: between finds, never after the last, only with roles */
function familyPass(on,k,n){return!!on&&k>=0&&k<n-1}
/* the team's stars: one a find the family found (co-op: nobody loses one) */
function familyStars(found){return(found||[]).length}
/* ----- the quiz rally (G6, round P10.7; Unity PROPOSED: RallyPlan, NearMissRule) ----- */
/* the rally's rules (code declarations, shown on Experiences › 6.0 › Games): found as the hunt's (the ring held hold_s, a tap on the place's
   box grown by tap_pad units); a near miss (within near units of the right place's box, nothing else under the finger or the ring) counts
   as right; each place answers on a box of box[0] x box[1] units round its point; how many questions each visit length asks on its own
   (n) and along a route at most (route_cap: the planner's games rhythm, at most 2 / 3 / 5 a route); Fun: two tries (Try again), stars;
   Expert: one try, the score kept (its best on the phone) */
var RALLY_RULES={hold_s:1.2,tap_pad:6,near:24,box:[44,36],n:{quick:3,classic:5,deep:8},route_cap:{quick:2,classic:3,deep:5},
  fun:{tries:2,reward:"stars"},expert:{tries:1,reward:"score"}};
/* the form an audience plays (an audience with none plays Fun's) */
function rallyFormOf(aud){return aud==="expert"?RALLY_RULES.expert:RALLY_RULES.fun}
/* the questions a rally asks: bank [{id, shown, ok: [ids], choices: [ids]}] (a place's id, or a zone's "zone:<id>"), o {aud, n, places (the
   place ids it may ask about; null: all), used (ids asked already), at (a stop's place: only the questions about it, its place the
   right answer first, then among the choices)} -> ids, at most n, in the bank's order */
function rallyPick(bank,o){o=o||{};var used=o.used||[],ids=function(q){return(q.ok||[]).concat(q.choices||[])},
    fits=function(q){var s=q.shown||"all";return(s==="all"||s===o.aud)&&used.indexOf(q.id)<0&&(q.ok||[]).length>0&&(!o.places||ids(q).every(function(id){return/:/.test(id)||o.places.indexOf(id)>=0}))},
    qs=(bank||[]).filter(fits);
  if(o.at){var rank=function(q){return(q.ok||[]).indexOf(o.at)>=0?0:(q.choices||[]).indexOf(o.at)>=0?1:2};qs=qs.map(function(q,i){return{q:q,i:i,r:rank(q)}}).filter(function(x){return x.r<2}).sort(function(a,b){return a.r-b.r||a.i-b.i}).map(function(x){return x.q})}
  return qs.slice(0,o.n==null?qs.length:Math.max(0,o.n)).map(function(q){return q.id})}
/* an answer at a wall point p {x, y} (the ring's middle with r its radius in wall units; a tap: r 0): cands [{id, box}] (the choices on the
   wall), ok [ids], o {pad, near} -> {how: "right" | "near" | "wrong" | "none", id}: the candidate under it (its box grown by pad, or its
   middle within r), the nearest first; with none under it, the right one within near (+ r) of its box is a near miss, and it counts */
function rallyJudge(p,cands,ok,o){o=o||{};var pad=o.pad||0,r=o.r||0,near=o.near||0,best=null,bd=1e9,okk=ok||[],
    mid=function(b){return{x:(b.x0+b.x1)/2,y:(b.y0+b.y1)/2}},gap=function(b){return Math.hypot(Math.max(b.x0-p.x,0,p.x-b.x1),Math.max(b.y0-p.y,0,p.y-b.y1))};
  (cands||[]).forEach(function(c){var m=mid(c.box),d=Math.hypot(p.x-m.x,p.y-m.y);if((gap(c.box)<=pad||d<=r)&&d<bd){bd=d;best=c}});
  if(best)return{how:okk.indexOf(best.id)>=0?"right":"wrong",id:best.id};
  var nb=null,nd=1e9;(cands||[]).forEach(function(c){if(okk.indexOf(c.id)<0)return;var g=gap(c.box);if(g<=near+r&&g<nd){nd=g;nb=c}});
  return nb?{how:"near",id:nb.id}:{how:"none",id:null}}
/* what follows an answer (tryNo: the tries used, this one included): right (a near miss too), Try again (Fun's tries left), the answer
   shown (no tries left); "wait" when nothing was answered (a tap on the bare wall costs nothing) */
function rallyStep(how,tryNo,form){if(how==="right"||how==="near")return"right";if(how!=="wrong")return"wait";return tryNo<(form||RALLY_RULES.fun).tries?"again":"answer"}
/* ----- the timeline sort (G5, round P10.7; Unity PROPOSED: SortPlan) ----- */
/* its rules (code declarations, shown on 6.0 › Games): 3 tries, then the answer; Fun 4 cards, each with its picture; Expert 6, with 1755
   and the Pombaline years (1756 to 1777) always among them; an approximate date ("c. 1500") spans approx years either side */
var SORT_RULES={tries:3,approx:25,fun:{n:4,pics:true},expert:{n:6,pics:false,must:[[1755,1755],[1756,1777]]}};
function sortFormOf(aud){return aud==="expert"?SORT_RULES.expert:SORT_RULES.fun}
/* a Timeline event's date as a span of years (its era): "1755" -> 1755 to 1755; "1580s" -> 1580 to 1589; "c. 1500" -> 1475 to 1525; null
   with no year in it. Uncertain dates make a span, so two cards whose spans meet are one era: either order is right */
function sortEra(date){var s=String(date||""),m=/(\d{3,4})(s?)/.exec(s);if(!m)return null;var y=+m[1];if(m[2])return{lo:y,hi:y+9,y:y+4.5,approx:true};
  if(/^\s*(c\.|ca\.|circa|about)/i.test(s))return{lo:y-SORT_RULES.approx,hi:y+SORT_RULES.approx,y:y,approx:true};return{lo:y,hi:y,y:y,approx:false}}
function sortSameEra(a,b){return!!a&&!!b&&a.lo<=b.hi&&b.lo<=a.hi}
/* the deck: stops [[{id, date, text, pic}]] (each stop's place's Timeline events, in the stops' order), o {n, pics (only events with a
   picture), must ([[from, to]]: an era the deck always holds)} -> the cards (each its era and its stop k) in time order. One card a stop
   (its first event of an era no earlier stop gave: the card the visitor got there); an era of must no stop card holds is added from any
   place (kept before the stop cards when the deck is full); then the rest of the events tops it up; never two of one era, at most n */
function sortDeck(stops,o){o=o||{};var n=o.n||4,out=[],all=[],given=[],musts=[],inAny=function(L,e){return L.some(function(c){return sortSameEra(c.era,e.era)})},has=function(e){return inAny(out,e)},
    spans=function(e,sp){return e.era.lo<=sp[1]&&sp[0]<=e.era.hi};
  (stops||[]).forEach(function(evs,k){(evs||[]).forEach(function(e){var x=Object.assign({},e,{era:sortEra(e.date),stop:k});if(x.era&&(!o.pics||x.pic))all.push(x)})});
  (stops||[]).forEach(function(evs,k){var e=all.filter(function(x){return x.stop===k&&!inAny(given,x)})[0];if(e)given.push(e)});
  (o.must||[]).forEach(function(sp){var L=given.concat(musts);if(L.some(function(c){return spans(c,sp)}))return;var e=all.filter(function(x){return spans(x,sp)&&!inAny(L,x)})[0];if(e)musts.push(e)});
  musts.concat(given).forEach(function(e){if(out.length<n&&!has(e))out.push(e)});
  all.forEach(function(e){if(out.length<n&&!has(e))out.push(e)});
  return out.sort(function(a,b){return a.era.y-b.era.y})}
/* a try: the cards as placed -> {ok, right: [a card in a right place]}: a card is in place when no card before it is of a later era and
   none after it of an earlier one (one era's cards in either order) */
function sortJudge(order){var later=function(a,b){return!sortSameEra(a.era,b.era)&&a.era.lo>b.era.hi},o=order||[],right=o.map(function(c,i){return o.slice(0,i).every(function(a){return!later(a,c)})&&o.slice(i+1).every(function(b){return!later(c,b)})});
  return{ok:right.every(Boolean),right:right}}
/* the strip's first order: never already sorted (every second card first, the rest turned round; its first two swapped if still sorted) */
function sortShuffle(deck){var d=(deck||[]).slice(),o=d.filter(function(c,i){return i%2}).concat(d.filter(function(c,i){return!(i%2)}).reverse());if(o.length>1&&sortJudge(o).ok){var t=o[0];o[0]=o[1];o[1]=t}return o}
/* after a try (tryNo: the tries used): right, again, or the answer shown (SORT_RULES.tries used) */
function sortNext(ok,tryNo){return ok?"right":tryNo>=SORT_RULES.tries?"answer":"again"}
/* ----- the medals (round P10.7f, call 145 b, 147 Q4; study _4.7 §6.8; Unity PROPOSED: MedalRule.Earned(entry, found, places)) ----- */
/* every medal is one rule, "a facet, a value and a count", over the same facets the suggestions and the filters read: a medal {id, of:
   "places" | "finds" | "routes", facet, value (none: any place), count (a number, or "all": every place with a card holding the value)}.
   places [{id, soon, vals: {facet: [values]}}] (world/suggest.js placeFacetVals); a place Coming soon never counts */
function medalAvail(m,places){if(!m||m.of!=="places")return[];return(places||[]).filter(function(p){return!p.soon&&(!m.facet||((p.vals||{})[m.facet]||[]).indexOf(m.value)>=0)}).map(function(p){return p.id})}
/* how many a medal needs: its count, or every place that can give it (All) */
function medalNeed(m,places){return m.count==="all"?medalAvail(m,places).length:Math.max(1,+m.count||1)}
/* how far a visitor is: {have, need}; got {places: [ids seen: a card opened], finds: [find ids found], routes: [route ids completed]} */
function medalProgress(m,got,places){got=got||{};var need=medalNeed(m,places),have=0;
  if(m.of==="places"){var av=medalAvail(m,places);have=(got.places||[]).filter(function(id,i,a){return a.indexOf(id)===i&&av.indexOf(id)>=0}).length}
  else have=(got[m.of]||[]).length;return{have:have,need:need}}
/* the medals a visitor holds now -> ids (a medal no place can give is never earned) */
function medalsEarned(medals,got,places){return(medals||[]).filter(function(m){var p=medalProgress(m,got,places);return p.need>0&&p.have>=p.need&&(m.of!=="places"||medalAvail(m,places).length>0)}).map(function(m){return m.id})}
