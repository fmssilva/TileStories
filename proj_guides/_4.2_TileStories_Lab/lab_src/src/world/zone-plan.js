/* The zones' pure rules (round P10.5, call 118 b and e, Q6 a, Q11 a; study _4.5 C5, G1, G7): the wall's sections cut automatically, the
   album's sets from them, the hunt from the finds and the stamps (a detail only by looking). No drawing, no state: world/zones.js,
   world/wall-hunt.js and screen/album.js call them, tests/test13e runs them in Node. Unity (PROPOSED): WallSectionCutter, HuntPlan,
   FindRule and StampRule, plain C# classes EditMode-tested.
   - A zone is a shape with no card (EDITOR_INDEX 3.2): kind "section" (a band of the wall, x0 to x1 in the wall's units, with its standing
     spot and its name) or kind "find" (a detail: its box, and its find tag: the zones sharing a tag are one find, found at any of them).
   - Sections: C5's arithmetic says how many a wall takes (the real 22.5 m wall at about 2.8 m a phone frame: 8); the cut makes N equal
     bands, each named from its places (the ones with a card first, left to right, at most two; else its soon places), its standing spot
     in its middle. The author refines: a name, an edge, a spot. */
var ZONE_CUT={names_max:2,edge_min:20};
/* C5: how many sections a wall of realM metres takes, one phone frame (sectionM) each */
function sectionsForLength(realM,sectionM){return Math.max(1,Math.round(realM/sectionM))}
/* the cut: n equal bands over a wall W units wide; places [{id, x, card, soon}] name each band. Returns [{id, kind, x1, spot:{x}, from}]
   (a band's x0 is the band before's x1: zoneSections), from: the place ids its name comes from */
function zonesCut(n,W,places){n=Math.max(1,Math.floor(n)||1);var out=[];
  for(var k=0;k<n;k++){var x0=W*k/n,x1=k===n-1?W:W*(k+1)/n,inB=(places||[]).filter(function(p){return p.x>=x0&&(p.x<x1||k===n-1&&p.x<=x1)}).sort(function(a,b){return a.x-b.x}),
      card=inB.filter(function(p){return p.card&&!p.soon}),from=(card.length?card:inB).slice(0,ZONE_CUT.names_max).map(function(p){return p.id});
    out.push({id:"sec_"+(k+1),kind:"section",x1:Math.round(x1*10)/10,spot:{x:Math.round((x0+x1)/2*10)/10},from:from})}
  return out}
/* a section's name (call 137 a): the author's own (a hand-written name, as the Lab wall ships with: "Up on the hill") when it has one,
   else the cut's name from its places (fromName: their names joined), else the fallback ("Section k"). own, fromName: a word or null */
/* round P10.8 (_4.5 E5, the sound walk; Unity PROPOSED SoundWalkRule): each section's share of the sound where the visitor stands, x
   along the wall (its units): a box of fade units around x laid over the sections, so a section is 1 in its middle and two sections
   cross 0.5 / 0.5 at their edge, the shares always summing to 1 (the gains are their square roots: an equal-power crossfade). secs
   [{id, x0, x1}] in order. Returns {id: share} */
function walkWeights(secs,x,fade){var f=Math.max(0.001,+fade||0),a=x-f/2,b=x+f/2,out={},tot=0;(secs||[]).forEach(function(s){var o=Math.max(0,Math.min(b,s.x1)-Math.max(a,s.x0))/f;out[s.id]=o;tot+=o});
  // past the wall's ends the nearest section takes the rest
  if(secs&&secs.length&&tot<1){var e=x<secs[0].x0+f?secs[0]:secs[secs.length-1];out[e.id]+=1-tot}
  Object.keys(out).forEach(function(k){out[k]=Math.round(out[k]*1000)/1000});return out}
/* the gain of a share (an equal-power crossfade: the loudness holds through the edge) */
function walkGain(w){return Math.sqrt(Math.max(0,Math.min(1,+w||0)))}
function zoneSectionName(own,fromName,fallback){return own||fromName||fallback}
/* the sections in wall order, each with its x0 (the band before's x1) and x1; zones: every zone */
function zoneSections(zones){var ss=(zones||[]).filter(function(z){return z.kind==="section"}).slice().sort(function(a,b){return a.x1-b.x1}),prev=0;
  return ss.map(function(s){var o={id:s.id,x0:prev,x1:s.x1,z:s};prev=s.x1;return o})}
/* the section a wall point x lies in (the last band holds the wall's right end), or null */
function zoneSectionOf(x,sections){for(var i=0;i<sections.length;i++){var s=sections[i];if(x>=s.x0&&(x<s.x1||i===sections.length-1&&x<=s.x1))return s}return null}
/* a find zone's middle (its box, else its point) */
function zoneMid(z){return z.box?{x:(z.box.x0+z.box.x1)/2,y:(z.box.y0+z.box.y1)/2}:z.at?{x:z.at.x,y:z.at.y}:null}
/* the finds: the find zones grouped by their tag, in the order the tags first come; [{id (the tag), zones: [zone ids], home: the first
   zone (its section is the find's set; its words are the find's)}] */
function zoneFinds(zones){var by={},out=[];(zones||[]).forEach(function(z){if(z.kind!=="find"||!z.find)return;if(!by[z.find]){by[z.find]={id:z.find,zones:[],home:z};out.push(by[z.find])}by[z.find].zones.push(z.id)});return out}
/* the find a zone belongs to (a find accepts any of its zones), or null */
function zoneFindOf(finds,zoneId){for(var i=0;i<finds.length;i++)if(finds[i].zones.indexOf(zoneId)>=0)return finds[i];return null}
/* the album's sets (G7, call 118 b): one a section, its items its places (by their x) and its finds (by their home zone's middle), in wall
   order; places [{id, x, soon}]. A soon place is an item that never blocks its set (the set counts the places ready to find) */
function zoneSetsOf(sections,places,finds){return sections.map(function(s){
  var ps=(places||[]).filter(function(p){return zoneSectionOf(p.x,sections)===s}).sort(function(a,b){return a.x-b.x}),
      fs=(finds||[]).filter(function(f){var m=zoneMid(f.home);return!!m&&zoneSectionOf(m.x,sections)===s}).sort(function(a,b){return zoneMid(a.home).x-zoneMid(b.home).x});
  return{id:s.id,places:ps.map(function(p){return p.id}),soon:ps.filter(function(p){return p.soon}).map(function(p){return p.id}),finds:fs.map(function(f){return f.id})}})}
/* a set's state for the visitor's found list (place ids and "zone:<id>" stamps): {got, all, done}; a find counts when any of its zones
   is stamped; soon places are left out of both counts */
function zoneSetState(set,found,finds){var has=function(x){return(found||[]).indexOf(x)>=0},got=0,all=0;
  set.places.forEach(function(id){if(set.soon.indexOf(id)>=0)return;all++;if(has(id))got++});
  set.finds.forEach(function(fid){var f=(finds||[]).filter(function(x){return x.id===fid})[0];all++;if(f&&f.zones.some(function(z){return has("zone:"+z)}))got++});
  return{got:got,all:all,done:all>0&&got===all}}
/* the stamp an event gives (two kinds, call 118 b): a place's stamp when its stop or card is done ({kind: "card" | "stop", place}), never
   for a soon place; a detail's stamp only when its find is found on the wall ({kind: "look", zone}: the hunt's hold or tap on the wall,
   or a tap on the wall's photo in the rest view: the visitor's own eyes found it). Anything else (a card that names a zone, Azu's I'll
   show you) gives none. Returns the found list's new entry, or null */
function stampOf(ev){if(!ev)return null;if((ev.kind==="card"||ev.kind==="stop")&&ev.place&&!ev.soon)return ev.place;if(ev.kind==="look"&&ev.zone)return"zone:"+ev.zone;return null}
/* ----- the hunt (G1) ----- */
/* the hunt's finds for a visit length (Quick plays the first `quick` of them, Fun 6 for Quick; Classic and Deep all), each with its form:
   the game's own pick (crop | riddle), else they alternate from a crop; a find whose home zone is a repeated pattern tile is never a crop
   (a crop of it would match many tiles). game {forms, quick}; finds from zoneFinds */
function huntFinds(game,finds,len){var n=len==="quick"?Math.min(finds.length,+(game&&game.quick)||6):finds.length,F=(game&&game.forms)||{};
  return finds.slice(0,n).map(function(f,i){var form=F[f.id]||(i%2?"riddle":"crop");if(f.home&&f.home.pattern)form="riddle";return{id:f.id,zones:f.zones,form:form}})}
/* Find it's rule (guidance/present.js gdFind*): found when the find's middle sits in the ring and the phone has been still for hold_s */
function huntSettled(inRing,stillMs,holdS){return!!inRing&&stillMs>=holdS*1000}
/* the hint ladder for the hunt: the mascot's ladder (mascot/attention.js attnPlan) at `pace` times its seconds; the rung due at clock_s
   (the last rung that plays and whose time has come), or "ask" */
function huntRung(plan,pace,clockS){var at="ask";(plan||[]).forEach(function(u){if(u.plays&&u.id!=="ask"&&clockS>=u.at*pace)at=u.id});return at}
