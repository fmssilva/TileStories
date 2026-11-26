/* What the wall plays for a step, and its scenes (round P9.1, calls 110-111; study _4.3 §4 c C2, d D0-D3): pure, Node-testable
   (tests/test12q's [rules] runs this file as the page runs it; tools/effects_check.js runs sceneProblems in the build).
   - A step's world use (C2: Places › the POI › Guide script, a step's On the wall row, the Gesture row's pattern): the step picks one of
     its place's world uses (or a wall scene) and when it plays: at its start, at its end, or at a word of its line (st.onWall,
     st.onWallAt: "start" | "end" | "word:N"). No pick of its own (the field absent, or "auto"): a use whose placement names the step's
     block plays at the step's start (the automatic tour's default); "none" is None. Who sees it: Fun every one, every other audience only the uses
     marked "points at the content" (the look-and-point rule: motion that refers helps, decoration does not, _3.9 §2); Calm and Reduce
     Motion play the use's own Calm or Reduced form (core/effects.js's gate gives it; here it is passed in).
   - A scene (D0): a showcase longer than a wall moment, with an entrance, a body and an exit, on the place's region or the whole wall.
     Every scene's frame: offered, never forced (an offer with its length, Show me / Just tell me); it can be lowered (it goes on in the
     rest view) and skipped; its Calm, Reduce Motion and still forms declared part by part (this file's sceneProblems, a build check);
     it takes the wall (ambient life suspended) and counts in the wall's budget while it plays (its cost alone, since nothing else
     runs); sensitive content: a one-line notice, a minimum age, the Solemn mood (no jokes, no celebrate), under 3 flashes a second, the
     Reconstruction label and How we know (its record in the Library); the rebuilding always follows a loss.
   - The earthquake v1 (D1, D2, D3's words; call 113): six parts, each where it happens on the wall: the rumble (the wall's own copy
     shaken a few mm, feathered, decaying; dust from the rooflines; haptics), the cracks (dark with a light edge, spreading out from the
     palace along the tile grid), the fall (the palace's roofline drops behind its cover patch with a dust cloud; Fun: tiles falling like
     cards), the river (the water draws back from the quay, then rises over it: the wall's River part), the fire (a slow glow over the
     city at 1.5 Hz, Expert only), the quiet (the wall in ash grey, one line in the balloon); then the rebuilding line. Each part is
     timed per visit length in seconds (Quick 20 s, Classic 40 s, Deep 60 s): a part with no time at a length, or one shorter than its
     shortest (min_s), is dropped, never sped up. Its scope: the whole wall, or the place's region on tier 0-1 phones and for a Quick
     visit, where the water and fire layers are dropped (D2, fixed rule). Fun's gentle version: a smaller shake, tiles falling like
     cards, no river, no fire, Azu steady, the rebuilding at once. Calm: four or five stills cross-faded (before, the cracks and the
     fall, the river where it plays, ash grey, rebuilt), the sound low; Reduce Motion: the same stills with cuts or 0.2 s fades, the
     sound kept, no haptics unless chosen. Five sounds, each cued at its part from where it happens (sc.sounds). The gaiola's model
     waits for the developer's go (call 14).
   Unity: WorldMomentRule (plain C#, EditMode-tested) over GuideStep.worldUse {useId, at: Start | End | Word, wordIndex}; a WallScene is
   a Timeline (PlayableDirector) in the wall's World Content prefab with a WallSceneDefinition (scope, lengths, notice, minimum age, its
   parts and their forms), run by WallSceneRunner; WallSceneRule (plain C#) is scenePlan. */

/* the wall's scenes (Places › The wall › On the wall, a scene foldout each): the earthquake of 1755, told at the Ribeira Palace. Its
   parts are its tracks, each with its time per visit length (at: {quick, classic, deep}: [start, end] in seconds; no entry: dropped at
   that length), its shortest (min_s: shorter, it is dropped, never sped up), the versions it plays in, its layer (water and fire:
   dropped on the region scope) and its forms (full, Fun's, Calm, Reduce Motion, still) in words, the Editor's lines; flash_hz is each
   part's light changes a second (WCAG 2.3.1: under 3). Its stills (Calm and Reduce Motion), each naming the part it shows (a still whose
   part does not play is left out). Its sounds (Library records, sfx/quake/): each cued at a part's start or end (the rebuilding: at the
   rebuilding line), from where it happens (a named part of the place, or the wall's middle), at its volume. Its words: the offer, the
   notice, the quiet line, the rebuilding line (core/words.js, owner ws:<id>). Its record (Library): the Reconstruction label and How we
   know. The fall's file (round P9.4, call 117 a): H2's GLB by default (40 shards out of the wall, with depth as the phone turns; Unity
   glTFast), H2's stacked video the other choice, the code fall the twin */
D.wall.scenes=[{id:"quake1755",name:"The earthquake of 1755",place:"ribeira_palace",scope:"wall",len:{quick:20,classic:40,deep:60},minAge:6,
  solemn:true,record:"scene_quake1755",cost:"heavy",haptics:{rm:false},cross_s:1.5,
  words:{offer:"ws_quake_offer",notice:"ws_quake_notice",quiet:"ws_quake_quiet",rebuild:"ws_quake_rebuild"},
  versions:{expert:{shake_mm:4,dust:true,falling:false},fun:{shake_mm:2,dust:false,falling:true}},
  stills:[{key:"before",part:""},{key:"cracks",part:"cracks"},{key:"river",part:"river"},{key:"ash",part:""},{key:"rebuilt",part:""}],
  parts:[{key:"rumble",name:"The rumble",at:{quick:[0,5],classic:[0,8],deep:[0,10]},min_s:4,flash_hz:0,
      full:"the wall's own copy shakes 4 mm, decaying (never the camera), dust from the rooflines, a haptic pulse a beat",
      fun:"a smaller shake (2 mm), Azu steady on the ledge",
      calm:"still 1: the wall before, the sound low",reduced:"still 1 (a cut or a 0.2 s fade), no haptics unless chosen",still:"the wall before"},
    {key:"cracks",name:"The cracks",at:{quick:[1.5,9],classic:[2,14],deep:[2,18]},min_s:6,flash_hz:0,media:"media:h2c_cracks",
      full:"thin cracks with a light edge spread out from the palace along the tile joints and across the glaze (the crack mask revealed; its code twin hairlines)",fun:"the palace's part of the cracks only, the falling tiles leave their gaps",
      calm:"still 2: the cracks and the fall",reduced:"still 2",still:"the cracks drawn"},
    {key:"fall",name:"The palace falls",at:{quick:[4,10],classic:[6,14],deep:[8,18]},min_s:5,flash_hz:0,part:"roofline",media:"media:h2_fall_glb",
      full:"the palace's roofline drops behind its cover patch (a repaint of the gap), a dust cloud",fun:"tiles fall from the roofline like cards",
      calm:"still 2: the roofline gone, its cover patch",reduced:"still 2",still:"the roofline gone, its cover patch"},
    {key:"river",name:"The river",at:{classic:[12,26],deep:[16,36]},min_s:12,flash_hz:0,part:"river",layer:"water",versions:["expert"],
      full:"the water draws back from the quay, then rises over it (a sheet over the River part, its ripples scrolling)",fun:"left out (Fun's gentle version)",
      calm:"still 3: the water over the quay",reduced:"still 3",still:"the water over the quay"},
    {key:"fire",name:"The fire",at:{classic:[18,32],deep:[24,46]},min_s:10,flash_hz:1.5,layer:"fire",versions:["expert"],
      full:"a slow orange glow over the city, rising and sinking at 1.5 Hz (Expert only)",fun:"none (never Fun)",
      calm:"none (no glow in the stills)",reduced:"none",still:"none"},
    {key:"quiet",name:"The quiet",at:{quick:[12,20],classic:[30,40],deep:[44,60]},min_s:6,flash_hz:0,
      full:"the wall in ash grey and one line in the balloon",fun:"ash grey, then the rebuilding line at once",
      calm:"still 4: ash grey; still 5: the rebuilding",reduced:"stills 4 and 5",still:"the wall in ash grey"}],
  sounds:[{key:"rumble",name:"The rumble",clip:"media:sfx_quake_rumble",part:"rumble",at:"start",from:"palace",vol:100},
    {key:"cracks",name:"The cracks",clip:"media:sfx_tiles_clink",part:"cracks",at:"start",from:"palace",vol:55},
    {key:"tiles",name:"The falling tiles",clip:"media:sfx_tiles_clink",part:"fall",at:"start",from:"roofline",vol:80},
    {key:"dust",name:"The dust settles",clip:"media:sfx_dust_settle",part:"fall",at:"end",from:"roofline",vol:70},
    {key:"bell",name:"The quiet's bell",clip:"media:sfx_bell_distant",part:"quiet",at:"start",from:"wall",vol:60},
    {key:"rebuild",name:"The rebuilding",clip:"media:sfx_rebuild_chord",part:"rebuild",at:"start",from:"wall",vol:70}]}];
/* the share of a scene's sounds' volume at the motion level Calm ("the sound low") */
var SCENE_CALM_SOUND=0.4;
/* the parts every scene's forms are named by */
var SCENE_FORMS=["full","fun","calm","reduced","still"];
/* the visit lengths a scene has a length for, shortest first */
var SCENE_LENGTHS=["quick","classic","deep"];

/* ----- a step's moment: at its start, at its end, or at a word of its line tapped in place, the word PER VERSION of the line (call 113 b) -----
   The Gesture row (mascot/expression.js: st.gestureAt, st.gestureWord) and the On the wall row (world/step-onwall.js: st.onWallAt,
   st.onWallWord) store the same shape: at = "start" | "end" | "word", and the word of each version of the line, {"<version>": N}, the
   version the line's own cell key (its language and audience, "en|expert": guide/tour.js stepVersion), so the shape grows with the
   line's versions. A version with no word of its own is not set: it plays at the step's start (the Editor's row says so).
   Unity: StepMoment {at: Start | End | Word, words: a version key -> word index}, in GuideStep.gesture and GuideStep.worldUse.
   Returns {at: "start" | "end" | "word", word: N (-1 but at a word), unset: true when at a word with none for this version} */
function stepMomentOf(at,words,ver){var a=String(at||"start");
  if(a==="word"){var n=words&&Object.prototype.hasOwnProperty.call(words,ver)?+words[ver]:-1;return n>=0?{at:"word",word:n,unset:false}:{at:"start",word:-1,unset:true}}
  return{at:a==="end"?"end":"start",word:-1,unset:false}}
/* the migration (on load: core/scope.js): a stored single position ("word:N") becomes the word of the version it was tapped in when known
   (ver), else of Expert EN's version (def); returns whether it changed */
function stepMomentMigrate(st,atK,wordK,ver,def){var m=st&&/^word:(\d+)$/.exec(String(st[atK]||""));if(!m)return false;var w=st[wordK]&&typeof st[wordK]==="object"?st[wordK]:{},k=ver||def;
  if(!Object.prototype.hasOwnProperty.call(w,k))w[k]=+m[1];st[atK]="word";st[wordK]=w;return true}
/* the step's pick: its own (st.onWall: a use's or a scene's id; "none" None), else (absent or "auto") its block's use at the start (uses:
   the place's world uses that may play at a step, each {id, placement}; blockId: the step's block; ver: the line's version now). Returns
   {id, at, word, unset, from: "step" | "block" | "none"} */
function stepWorldPick(st,uses,blockId,ver){if(st&&st.onWall&&st.onWall!=="auto"){if(st.onWall==="none")return{id:"",at:"start",word:-1,from:"none"};var a=stepMomentOf(st.onWallAt,st.onWallWord,ver);return{id:st.onWall,at:a.at,word:a.word,unset:a.unset,from:"step"}}
  var u=blockId?(uses||[]).filter(function(x){return x&&x.placement&&x.placement.block===blockId})[0]:null;
  return u?{id:u.id,at:"start",word:-1,from:"block"}:{id:"",at:"start",word:-1,from:"none"}}
/* whether a use plays for this visitor, and in which form. use {points}; ctx {aud, form (the gate's: full | calm | reduced | still)} */
function worldUsePlays(use,ctx){if(!use)return{play:false,form:"",why:"no such use on this place"};var f=ctx.form||"full";
  if(ctx.aud!=="fun"&&!use.points)return{play:false,form:f,why:"only the uses that point at the content play for this audience"};
  return{play:true,form:f,why:f==="calm"?"its Calm form":f==="reduced"?"its Reduced form":f==="still"?"its still":""}}

/* ----- a scene for a visitor (WallSceneRule) -----
   ctx {aud, len (quick | classic | deep), reduce, calm, tier (0-3), ageMin (the youngest age of the visitor's audience), haptics (the
   phone's haptics on), rmHaptics (chosen under Reduce Motion), fade_s (Reduce Motion's fade: 0.2, or 0 for a cut), cross_s (Calm's
   cross-fade)}. Returns {offer, why, scope, len_s, version, form, parts [{key, t0, t1, part}], dropped [{key, why}], stills
   [{key, t0, t1}], fade_s, haptics, shake_mm, dust, falling, quietAt, notice, sounds [{key, clip, t (s, or -1: at the rebuilding
   line), from, vol (0..1, Calm's share in)}]} */
function scenePlan(sc,ctx){var out={offer:true,why:"",scope:sc.scope,len_s:0,version:ctx.aud==="fun"?"fun":"expert",form:ctx.reduce?"reduced":ctx.calm?"calm":"full",parts:[],dropped:[],stills:[],fade_s:0,haptics:false,shake_mm:0,dust:false,falling:false,quietAt:0,notice:!!(sc.words&&sc.words.notice),sounds:[]};
  if(ctx.ageMin!=null&&+ctx.ageMin<+sc.minAge){out.offer=false;out.why="its minimum age is "+sc.minAge+"; this audience starts at "+ctx.ageMin}
  // D2: the place's region only on tier 0-1 phones and for a Quick visit (less overdraw, a shorter scene), without the water and fire layers
  if(ctx.len==="quick"||+ctx.tier<=1)out.scope="region";
  var lk=sc.len&&sc.len[ctx.len]?ctx.len:"classic",L=+(sc.len&&sc.len[lk])||40;out.len_s=L;
  var v=(sc.versions||{})[out.version]||{};out.shake_mm=out.form==="full"?+v.shake_mm||0:0;out.dust=out.form==="full"&&!!v.dust;out.falling=out.form==="full"&&!!v.falling;
  // each part at this length: its own times, never stretched or squeezed; one that does not fit is dropped, and why
  (sc.parts||[]).forEach(function(p){var a=(p.at||{})[lk],why="";
    if(p.versions&&p.versions.indexOf(out.version)<0)why="not in the "+out.version+" version";
    else if(p.layer&&out.scope==="region")why="its "+p.layer+" layer is not drawn on the region (a Quick visit or a tier 0-1 phone)";
    else if(!a)why="no time at a "+lk+" visit";
    else if(a[1]-a[0]<+p.min_s)why="its "+(a[1]-a[0])+" s are under its shortest ("+p.min_s+" s): dropped, never sped up";
    else if(a[0]>=L)why="it starts after the scene's "+L+" s";
    if(why){out.dropped.push({key:p.key,why:why});return}
    out.parts.push({key:p.key,t0:a[0],t1:p.key==="quiet"?L:Math.min(L,a[1]),part:p.part||""})});
  // the time a dropped part held (and no part kept plays in) is taken out: the parts after it come sooner and the scene is shorter (Fun
  // and the region turn to the quiet and the rebuilding at once); the offer says the length it has
  var cut=sceneGaps((sc.parts||[]).filter(function(p){return out.dropped.some(function(d){return d.key===p.key})&&(p.at||{})[lk]}).map(function(p){return[p.at[lk][0],Math.min(L,p.at[lk][1])]}),out.parts.map(function(p){return[p.t0,p.t1]})),
    shift=function(t){var d=0;cut.forEach(function(c){if(t>=c[1])d+=c[1]-c[0];else if(t>c[0])d+=t-c[0]});return t-d};
  if(cut.length){out.parts.forEach(function(p){p.t0=shift(p.t0);p.t1=shift(p.t1)});out.len_s=L=shift(L)}
  var has=function(k){return out.parts.some(function(p){return p.key===k})},partOf=function(k){return out.parts.filter(function(p){return p.key===k})[0]};
  var q=partOf("quiet");out.quietAt=q?q.t0+Math.min(2,(q.t1-q.t0)*0.2):L*0.6;
  if(out.form!=="full"){var St=(sc.stills||[]).filter(function(s){return!s.part||has(s.part)}),n=St.length||1;out.stills=St.map(function(s,i){return{key:s.key,t0:L*i/n,t1:L*(i+1)/n}});
    out.fade_s=out.form==="calm"?+ctx.cross_s||0:+ctx.fade_s||0}
  // the sounds: each at its part's start or end (its still's, in the stills' forms); a part dropped takes its sound with it
  var stillOfPart={rumble:"before",cracks:"cracks",fall:"cracks",river:"river",fire:"ash",quiet:"ash"},k=out.form==="calm"?SCENE_CALM_SOUND:1;
  (sc.sounds||[]).forEach(function(s){var t;if(s.part==="rebuild")t=-1;else{var p=partOf(s.part);if(!p)return;
      if(out.form==="full")t=s.at==="end"?p.t1:p.t0;else{var sk=stillOfPart[s.part],st=out.stills.filter(function(x){return x.key===sk})[0];if(!st)return;t=s.at==="end"?st.t0+(st.t1-st.t0)*0.6:st.t0}}
    out.sounds.push({key:s.key,clip:s.clip,t:t,from:s.from,vol:Math.max(0,Math.min(100,+s.vol||0))/100*k})});
  // the rumble is felt where the phone's haptics are on; never in Calm's stills; under Reduce Motion only when chosen
  out.haptics=!!ctx.haptics&&out.form!=="calm"&&(!ctx.reduce||!!ctx.rmHaptics||!!(sc.haptics&&sc.haptics.rm));
  return out}
/* the stretches of time [a, b] the dropped parts held that no kept part plays in (merged, in order) */
function sceneGaps(dropped,kept){var out=[];dropped.slice().sort(function(a,b){return a[0]-b[0]}).forEach(function(d){var l=out[out.length-1];if(l&&d[0]<=l[1])l[1]=Math.max(l[1],d[1]);else out.push([d[0],d[1]])});
  kept.forEach(function(k){var next=[];out.forEach(function(g){if(k[1]<=g[0]||k[0]>=g[1]){next.push(g);return}if(k[0]>g[0])next.push([g[0],k[0]]);if(k[1]<g[1])next.push([k[1],g[1]])});out=next});
  return out.filter(function(g){return g[1]-g[0]>0.01})}
/* a part's progress at t (s): 0 before it, 1 after it, null when the plan has no such part */
function sceneK(plan,key,t){var p=plan.parts.filter(function(q){return q.key===key})[0];if(!p)return null;return Math.max(0,Math.min(1,(t-p.t0)/Math.max(0.001,p.t1-p.t0)))}
/* the part playing at t (s) of a plan: its key, else "" */
function scenePartAt(plan,t){var on=plan.parts.filter(function(p){return t>=p.t0&&t<p.t1});return on.length?on[on.length-1].key:""}
/* the still showing at t (s) of a plan's Calm or Reduce Motion form, and the share of the next one over it (its cross-fade) */
function sceneStillAt(plan,t){var St=plan.stills;if(!St.length)return null;for(var i=0;i<St.length;i++)if(t<St[i].t1||i===St.length-1){var f=plan.fade_s,k=f>0&&i<St.length-1?Math.max(0,Math.min(1,(t-(St[i].t1-f))/f)):0;return{i:i,key:St[i].key,next:k}}return null}
/* a decaying shake (mm): strongest at the rumble's start, gone at its end; a few beats a second, never a flash */
function sceneShakeAt(plan,t){var r=plan.parts.filter(function(p){return p.key==="rumble"})[0];if(!r||!plan.shake_mm||t<r.t0||t>=r.t1)return{x:0,y:0,k:0};
  var u=(t-r.t0)/Math.max(0.001,r.t1-r.t0),k=Math.pow(1-u,1.6),w=t*Math.PI*2;return{x:plan.shake_mm*k*(0.7*Math.sin(w*3.1)+0.3*Math.sin(w*7.3)),y:plan.shake_mm*k*0.5*Math.sin(w*4.3+1),k:k}}

/* the build's check (tools/effects_check.js): each scene declares every part's forms and still, a notice, a minimum age, a length per
   visit length (each no shorter than the one before), Expert's and Fun's versions, Calm's four stills, under 3 flashes a second, and a
   cost within the wall's budget (it plays alone: ambient life is suspended). Returns the problems, one line each */
function sceneProblems(scenes,budget,costs){var out=[];(scenes||[]).forEach(function(s){var n=(s.name||s.id)+" (a scene)";
  if(!s.words||!s.words.notice)out.push(n+": no sensitive notice");if(!(+s.minAge>=0)||s.minAge==null)out.push(n+": no minimum age");
  var prev=0;SCENE_LENGTHS.forEach(function(k){var v=+(s.len||{})[k];if(!(v>0))out.push(n+": no length for "+k);else if(v<prev)out.push(n+": "+k+" is shorter than the visit before");else prev=v});
  ["expert","fun"].forEach(function(a){if(!(s.versions||{})[a])out.push(n+": no "+a+" version")});
  var ns=(s.stills||[]).length;if(ns<4||ns>5)out.push(n+": Calm needs four or five stills (it has "+ns+")");
  if(!(s.parts||[]).length)out.push(n+": no parts");
  (s.parts||[]).forEach(function(p){SCENE_FORMS.forEach(function(f){if(!p[f]||typeof p[f]!=="string")out.push(n+" › "+(p.name||p.key)+": no "+f+" form")});
    if(!(+p.flash_hz<3))out.push(n+" › "+(p.name||p.key)+": "+p.flash_hz+" flashes a second (under 3)");
    // each length's span at least the part's shortest and inside that length (a part is dropped, never sped up: an authored span too short is a mistake)
    SCENE_LENGTHS.forEach(function(k){var a=(p.at||{})[k];if(!a)return;if(a[1]-a[0]<+p.min_s)out.push(n+" › "+(p.name||p.key)+": "+(a[1]-a[0])+" s at "+k+", under its shortest ("+p.min_s+" s)");
      else if(+(s.len||{})[k]&&a[0]>=+s.len[k])out.push(n+" › "+(p.name||p.key)+": starts after the "+k+" length")})});
  (s.sounds||[]).forEach(function(q){if(q.part!=="rebuild"&&!(s.parts||[]).some(function(p){return p.key===q.part}))out.push(n+" › sound "+(q.name||q.key)+": no part "+q.part);
    if(!q.clip)out.push(n+" › sound "+(q.name||q.key)+": no clip")});
  if(!(s.cost in (costs||{})))out.push(n+": no cost class");else if(budget!=null&&costs[s.cost]>budget)out.push(n+": costs "+costs[s.cost]+", over the wall's budget of "+budget)});
  return out}
