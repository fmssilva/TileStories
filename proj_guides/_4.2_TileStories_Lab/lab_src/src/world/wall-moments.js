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
   - The earthquake v0 (D1, D2, D3's words): the rumble (the wall's own copy shaken a few mm, feathered, decaying; dust from the
     rooflines; haptics), the cracks along the tile grid, the quiet (the wall in ash grey, one line in the balloon), then the rebuilding
     line. Its scope: the whole wall, or the place's region on tier 0-1 phones and for a Quick visit (D2, fixed rule). A version per
     visit length (Quick 20 s, Classic 40 s, Deep 60 s); Fun's gentle version (a smaller shake, tiles falling like cards, no fire, Azu
     steady); Calm four stills cross-faded with the sound low; Reduce Motion the same stills with cuts or 0.2 s fades, no haptics unless
     chosen. The fire, the river and the palace's fall wait for P9.2; the gaiola's model for the developer's go (call 14).
   Unity: WorldMomentRule (plain C#, EditMode-tested) over GuideStep.worldUse {useId, at: Start | End | Word, wordIndex}; a WallScene is
   a Timeline (PlayableDirector) in the wall's World Content prefab with a WallSceneDefinition (scope, lengths, notice, minimum age, its
   parts and their forms), run by WallSceneRunner; WallSceneRule (plain C#) is scenePlan. */

/* the wall's scenes (Places › The wall › On the wall, a scene foldout each): the earthquake of 1755, told at the Ribeira Palace. Its
   parts are its tracks, each with its forms (full, Fun's, Calm, Reduce Motion, still) in words, the Editor's lines; flash_hz is each
   part's light changes a second (WCAG 2.3.1: under 3). Its words: the offer, the notice, the quiet line, the rebuilding line (core/words.js,
   owner ws:<id>). Its record (Library): the Reconstruction label and How we know */
D.wall.scenes=[{id:"quake1755",name:"The earthquake of 1755",place:"ribeira_palace",scope:"wall",len:{quick:20,classic:40,deep:60},minAge:6,
  solemn:true,record:"scene_quake1755",cost:"heavy",haptics:{rm:false},cross_s:1.5,
  words:{offer:"ws_quake_offer",notice:"ws_quake_notice",quiet:"ws_quake_quiet",rebuild:"ws_quake_rebuild"},
  versions:{expert:{shake_mm:4,dust:true,falling:false},fun:{shake_mm:2,dust:false,falling:true}},
  stills:["before","cracks","ash","rebuilt"],
  parts:[{key:"rumble",name:"The rumble",at:[0,0.4],flash_hz:0,
      full:"the wall's own copy shakes 4 mm, decaying (never the camera), dust from the rooflines, a haptic pulse a beat",
      fun:"a smaller shake (2 mm), tiles falling like cards, no fire, Azu steady on the ledge",
      calm:"still 1: the wall before, the sound low",reduced:"still 1 (a cut or a 0.2 s fade), no haptics unless chosen",still:"the wall before"},
    {key:"cracks",name:"The cracks",at:[0.2,0.6],flash_hz:0,
      full:"cracks run along the tile grid from the rooflines down",fun:"fewer cracks, the falling tiles leave their gaps",
      calm:"still 2: the cracks",reduced:"still 2",still:"the cracks drawn"},
    {key:"quiet",name:"The quiet",at:[0.6,1],flash_hz:0,
      full:"the wall in ash grey and one line in the balloon",fun:"ash grey, then the rebuilding line at once",
      calm:"still 3: ash grey; still 4: the rebuilding",reduced:"stills 3 and 4",still:"the wall in ash grey"}]}];
/* the parts every scene's forms are named by */
var SCENE_FORMS=["full","fun","calm","reduced","still"];
/* the visit lengths a scene has a length for, shortest first */
var SCENE_LENGTHS=["quick","classic","deep"];

/* a step's moment from its field (as expression.js's gestureAt): {at: "start" | "end" | "word", word: N (-1 but at a word)} */
function worldAtOf(v){var a=String(v||"start"),m=/^word:(\d+)$/.exec(a);return m?{at:"word",word:+m[1]}:{at:a==="end"?"end":"start",word:-1}}
/* the step's pick: its own (st.onWall: a use's or a scene's id; "none" None), else (absent or "auto") its block's use at the start (uses:
   the place's world uses that may play at a step, each {id, placement}; blockId: the step's block). Returns {id, at, word, from: "step" |
   "block" | "none"} */
function stepWorldPick(st,uses,blockId){if(st&&st.onWall&&st.onWall!=="auto"){if(st.onWall==="none")return{id:"",at:"start",word:-1,from:"none"};var a=worldAtOf(st.onWallAt);return{id:st.onWall,at:a.at,word:a.word,from:"step"}}
  var u=blockId?(uses||[]).filter(function(x){return x&&x.placement&&x.placement.block===blockId})[0]:null;
  return u?{id:u.id,at:"start",word:-1,from:"block"}:{id:"",at:"start",word:-1,from:"none"}}
/* whether a use plays for this visitor, and in which form. use {points}; ctx {aud, form (the gate's: full | calm | reduced | still)} */
function worldUsePlays(use,ctx){if(!use)return{play:false,form:"",why:"no such use on this place"};var f=ctx.form||"full";
  if(ctx.aud!=="fun"&&!use.points)return{play:false,form:f,why:"only the uses that point at the content play for this audience"};
  return{play:true,form:f,why:f==="calm"?"its Calm form":f==="reduced"?"its Reduced form":f==="still"?"its still":""}}

/* ----- a scene for a visitor (WallSceneRule) -----
   ctx {aud, len (quick | classic | deep), reduce, calm, tier (0-3), ageMin (the youngest age of the visitor's audience), haptics (the
   phone's haptics on), rmHaptics (chosen under Reduce Motion), fade_s (Reduce Motion's fade: 0.2, or 0 for a cut), cross_s (Calm's
   cross-fade)}. Returns {offer, why, scope, len_s, version, form, parts [{key, t0, t1}], stills [{key, t0, t1}], fade_s, haptics,
   shake_mm, dust, falling, quietAt, notice} */
function scenePlan(sc,ctx){var out={offer:true,why:"",scope:sc.scope,len_s:0,version:ctx.aud==="fun"?"fun":"expert",form:ctx.reduce?"reduced":ctx.calm?"calm":"full",parts:[],stills:[],fade_s:0,haptics:false,shake_mm:0,dust:false,falling:false,quietAt:0,notice:!!(sc.words&&sc.words.notice)};
  if(ctx.ageMin!=null&&+ctx.ageMin<+sc.minAge){out.offer=false;out.why="its minimum age is "+sc.minAge+"; this audience starts at "+ctx.ageMin}
  // D2: the place's region only on tier 0-1 phones and for a Quick visit (less overdraw, a shorter scene)
  if(ctx.len==="quick"||+ctx.tier<=1)out.scope="region";
  var L=+(sc.len&&sc.len[ctx.len])||+(sc.len&&sc.len.classic)||40;out.len_s=L;
  var v=(sc.versions||{})[out.version]||{};out.shake_mm=out.form==="full"?+v.shake_mm||0:0;out.dust=out.form==="full"&&!!v.dust;out.falling=out.form==="full"&&!!v.falling;
  out.parts=(sc.parts||[]).map(function(p){return{key:p.key,t0:p.at[0]*L,t1:p.at[1]*L}});
  var q=out.parts.filter(function(p){return p.key==="quiet"})[0];out.quietAt=q?q.t0+Math.min(2,(q.t1-q.t0)*0.2):L*0.6;
  if(out.form!=="full"){var n=(sc.stills||[]).length||1;out.stills=(sc.stills||[]).map(function(k,i){return{key:k,t0:L*i/n,t1:L*(i+1)/n}});
    out.fade_s=out.form==="calm"?+ctx.cross_s||0:+ctx.fade_s||0}
  // the rumble is felt where the phone's haptics are on; never in Calm's stills; under Reduce Motion only when chosen
  out.haptics=!!ctx.haptics&&out.form!=="calm"&&(!ctx.reduce||!!ctx.rmHaptics||!!(sc.haptics&&sc.haptics.rm));
  return out}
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
  if((s.stills||[]).length!==4)out.push(n+": Calm needs four stills (it has "+(s.stills||[]).length+")");
  if(!(s.parts||[]).length)out.push(n+": no parts");
  (s.parts||[]).forEach(function(p){SCENE_FORMS.forEach(function(f){if(!p[f]||typeof p[f]!=="string")out.push(n+" › "+(p.name||p.key)+": no "+f+" form")});
    if(!(+p.flash_hz<3))out.push(n+" › "+(p.name||p.key)+": "+p.flash_hz+" flashes a second (under 3)")});
  if(!(s.cost in (costs||{})))out.push(n+": no cost class");else if(budget!=null&&costs[s.cost]>budget)out.push(n+": costs "+costs[s.cost]+", over the wall's budget of "+budget)});
  return out}
