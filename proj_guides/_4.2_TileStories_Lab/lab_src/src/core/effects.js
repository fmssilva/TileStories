/* The effects foundation (merge P4.0, call 18; research/EFFECTS_ORGANISATION.md §1, §5, §7, §8): five layers, one resolver.
   - Look (EffectDefinition): a named look of one kind: its declared knobs (the kind's list), a Calm form, a Reduced form and a still,
     a cost class and a default cue. A form is "same" (the knobs as they are), "still" (it does not move: the still shows), or the
     knobs it changes ({dur:"fade"}: Under Reduce Motion's fade, or 0 under Cuts). A look lives at its home's data (EDITOR_INDEX §4):
     the card's motions and effects in D.blocks (4.4), every other look in D.effects.looks, its kind naming its Editor node.
   - Media here (EffectUse): {look, intensity, placement, cue}: only the pick, an intensity (Soft / Normal / Strong, on the wall only,
     §8.4), where it sits and when it plays. Another look is a new named look, never a value of the look overridden here.
   - Cue (EffectCue): EFFECT_CUES, the one list.
   - App policy: D.app.effectPolicy (one showcase at a time, at most 3 loops in view) and each wall's budget (D.wall.budget, 3.1).
   - The visitor gate (EffectGateRule): Reduce Motion, Calm, the look and the audience can only pick a quieter form (services/motion.js
     resolves the visitor's, the phone's and the wall's level, a look's or an audience's pick included; MOTION_KINDS says what each kind
     does at that level). effectGate is the only place a played effect's form is decided.
   effectResolve(use, ctx) (EffectResolver) is the only place a played effect's values come from (check_structure.js counts the reads
   outside it: 0). Unity: EffectDefinition, EffectLibrary (EFFECT_KINDS and the looks), EffectUse, EffectCue, EffectResolver,
   EffectGateRule (static, pure), EffectDirector (the policy at run time, P4). */

/* ----- the cues: when a use plays (one list, §1 and §8.2; W's Wall Life triggers map onto them: reveal, loop and every -> in view,
   focus and unfocus -> focus, lapse -> time and date). Unity: EffectCue ----- */
var EFFECT_CUES=[{id:"found",name:"Wall found"},{id:"view",name:"In view"},{id:"focus",name:"Focus"},{id:"tap",name:"Tap"},
  {id:"card",name:"Card open"},{id:"step",name:"Tour step"},{id:"line",name:"Guide line"},{id:"time",name:"Time and date"},{id:"button",name:"Button"},
  /* round P10.8 (_4.5 E2): a use that plays only when a moment fires it (Experiences › 6.3): never in the ambient, so the wall's budget
     counts it with its moment, alone (as a scene counts) */
  {id:"moment",name:"In a moment"}];
/* the forms, loudest first: the gate only ever moves right */
var EFFECT_FORMS=["full","calm","reduced","still"];
/* the cost classes and their points against a wall's budget (PROPOSED values, call 18 §5.14) */
var EFFECT_COSTS={none:0,light:1,medium:2,heavy:4};
/* a use's intensity scales the look's strength knobs, on the wall only (PROPOSED values) */
var EFFECT_INTENSITY={soft:0.6,normal:1,strong:1.4};

/* ----- the kinds (the EffectLibrary's shelves): each kind's home node (EDITOR_INDEX §4), the surface it plays on, its motion kind
   (services/motion.js MOTION_KINDS: a look may name its own, look.motion; none = it never moves), its declared knobs, where they sit
   (at "o": look.o; else on the look itself), its duration knob (the Reduced form's "fade"), its strength knobs (intensity) and its
   looks. Unity: EffectLibrary's kinds ----- */
function effectBlocks(list,f){return function(){return(D.blocks[list]||[]).filter(f)}}
function effectLib(kind){return function(){return((D.effects&&D.effects.looks)||[]).filter(function(l){return l.kind===kind})}}
var EFFECT_KINDS={
  "entrance":      {name:"Card motions · Entrance",home:"4.4",surface:"card",motion:"entrance",knobs:["from","dist","dur","ease","stagger","pieces","rot"],dur:"dur",looks:effectBlocks("motions",function(m){return m.type==="entrance"})},
  "transition":    {name:"Card motions · Transition",home:"4.4",surface:"card",motion:"transition",knobs:["style","dur","ease"],dur:"dur",looks:effectBlocks("motions",function(m){return m.type==="transition"})},
  "scroll":        {name:"Card motions · With the scroll",home:"4.4",surface:"card",motion:"scroll effect",knobs:["style","factor"],looks:effectBlocks("motions",function(m){return m.type==="scroll"})},
  "emphasis":      {name:"Card motions · Emphasis",home:"4.4",surface:"card",motion:"ambient loop",knobs:["style","dur"],looks:effectBlocks("motions",function(m){return m.type==="emphasis"})},
  "self":          {name:"Card motions · By itself",home:"4.4",surface:"card",motion:"ambient loop",knobs:["style","dur"],looks:effectBlocks("motions",function(m){return m.type==="self"})},
  "imported":      {name:"Card motions · Imported animation",home:"4.4",surface:"card",motion:"entrance",knobs:["source","trigger","file"],looks:effectBlocks("motions",function(m){return m.type==="imported"})},
  "edge":          {name:"Card effects · Edges",home:"4.4",surface:"card",motion:null,knobs:["h","colour"],at:"o",looks:effectBlocks("effects",function(f){return f.grp==="edge"})},
  "line":          {name:"Card effects · Line dividers",home:"4.4",surface:"card",motion:null,knobs:["colour"],at:"o",looks:effectBlocks("effects",function(f){return f.grp==="line"})},
  "light":         {name:"Card effects · Light",home:"4.4",surface:"card",motion:null,knobs:["h","spread"],at:"o",looks:effectBlocks("effects",function(f){return f.grp==="light"})},
  "moving":        {name:"Card effects · Moving",home:"4.4",surface:"card",motion:"ambient loop",knobs:["speed"],at:"o",looks:effectBlocks("effects",function(f){return f.grp==="moving"})},
  "point":         {name:"Marker looks · Point",home:"2.4",surface:"wall",motion:"entrance",knobs:["shape","size_pt","fill","cat","icon","icon_ratio","icon_stroke","rim_pt","rim","shadow","label","label_style","label_pt","label_face","label_pos","status","status_gap_pt","badge","badge_ratio","effect","effect_strength","intro"],at:"o",strength:["effect_strength"],looks:effectLib("point")},
  "region":        {name:"Marker looks · Region",home:"2.4",surface:"wall",motion:"entrance",knobs:["line","vertices","fill","motion"],at:"o",looks:effectLib("region")},
  "marker effect": {name:"Marker looks · Marker effects",home:"2.4",surface:"wall",motion:"ambient loop",knobs:["period","strength","count","spread","dur","style"],at:"o",dur:"dur",strength:["strength"],looks:effectLib("marker effect")},
  "on tap":        {name:"On-tap looks",home:"1.3",surface:"screen",motion:"feedback",knobs:["focus","tag","place","actions","sheet","ask","on_wall","depth_cm","gap"],at:"o",looks:effectLib("on tap")},
  /* round L2b: an opened panel's idle loop (On tap's Idle motion: Bob, Sway), one of the loops in view; Calm halves it (motion kind idle) */
  "idle":          {name:"Idle motions",home:"1.3",surface:"wall",motion:"idle",knobs:["style","amp_pt","tilt_deg","period_s"],at:"o",strength:["amp_pt","tilt_deg"],looks:effectLib("idle")},
  "model on wall": {name:"3D on the wall",home:"5.2",surface:"wall",motion:"transition",knobs:["rotate","zoom","rise","rise_s"],at:"o",looks:effectLib("model on wall")},
  /* round B2 (_4.10 §5.2): today's city on the painting, drawn from the baked layers (world/map-layers.js; Unity MapLayerView): its kind
     of layer (streets, shore, spots), the line's width and glow on the screen (constant: never the city's true width), the painting's dim
     under it (the one look rule: at most 30 %, Calm 15 %), how many names, the reveal along the river and its time, the leaders to a spot */
  "map layer":     {name:"Map layer looks",home:"5.2",surface:"wall",motion:"transition",knobs:["layer","width_pt","casing_pt","glow_pt","band_pt","ring_pt","dim","labels","reveal","reveal_s","leaders","chalk"],at:"o",dur:"reveal_s",looks:effectLib("map layer")},
  "wall life":     {name:"Wall Life looks",home:"5.2",surface:"wall",motion:"ambient loop",knobs:["part","sprite","count","speed_cm_s","size_cm","every_min_s","every_max_s","delay_s","edge","stay_s","hide_on_card","look","reveal","wipe_s","feather_cm","strength","subject","color","amp_cm","speed","cover","angle_deg","dur_s","interior","close_on_unfocus","grout","palette_lock","cross_s","field","period_s","flow_cm","vol"],at:"o",strength:["strength","amp_cm","flow_cm"],looks:effectLib("wall life")},
  /* round 80 → 100 % · The wall and Time (_4.11 §9 q9, call 208 (4)): the day's looks are a kind of the one library: each a grade on the
     wall's copy (its blend, tint and strength), a floor (Night: the painting's own darkest blue, never below it), and its painted parts
     (the windows' glows, Dawn's mist, Night's stars and its painted patch). Picked by a stop of the Day axis (Places › The wall's time ›
     The day › a stop's Its look); edited here in the Library, Unity a URP Volume profile on the wall copy's material (DayLookVolume).
     Its motion kind: none (a grade never moves; the light changes by the Day axis's glide, dayGlidePlan, Reduce Motion a cut) */
  "time of day":   {name:"Time of day looks",home:"5.2",surface:"wall",motion:null,knobs:["grade","floor","glows","mist","stars","patch"],at:"o",looks:effectLib("time of day")},
  /* the mascot's gestures (P8.0, _3.9 §4): its looks are the Guide domain's library, D.guide.gestures (mascot/gestures.js), played only
     through the director (mascot/director.js); its motion kind "mascot" (play, play, still) */
  "gesture":       {name:"Mascot gestures",home:"7.1",surface:"mascot",motion:"mascot",knobs:["does","clip","bone","yaw_deg","pitch_deg","lean_deg","ease_s","travel","scale","sound","haptic","dur_s","still_t","weight","root_yaw_deg","tilt_deg","face_deg","in_view","arm","lift_px","crouch","bend_deg","look_s","tap1","tap2","drop"],at:"o",
    looks:function(){return(D.guide&&D.guide.gestures)||[]}}};
/* each knob's word label, declared with the knobs (the Editor never shows a knob's code name: Library › 5.2, the forms, 2.4, 1.3); a nested
   knob by its path ("line.width_cm"). Unity: the knob's [Tooltip] / display name on EffectDefinition */
var EFFECT_LABELS={from:"Comes from",dist:"Distance",dur:"Duration",ease:"Easing",stagger:"Stagger",pieces:"Pieces",rot:"Turn",style:"Style",factor:"Factor",source:"Source",
  trigger:"Starts",file:"File",h:"Height",colour:"Colour",spread:"Spread",speed:"Speed",
  grade:"Grade","grade.blend":"Grade","grade.tint":"Its tint","grade.k":"Strength",floor:"Its floor",glows:"The windows' glows",mist:"Mist on the river",stars:"Stars",patch:"Its painted part","patch.media":"Its painted part","patch.place":"On the place","patch.part":"On its part",
  shape:"Shape",size_pt:"Size (pt)",fill:"Fill",cat:"Category shows as",icon:"Icon",icon_ratio:"Icon size",icon_stroke:"Icon line (px)",rim_pt:"Rim (pt)",rim:"Rim colour",shadow:"Shadow",
  label:"Label",label_style:"Label style",label_pt:"Label size (pt)",label_face:"Label face",label_pos:"Label position",status:"Condition ring",status_gap_pt:"Ring gap (pt)",badge:"Badge",
  badge_ratio:"Badge size",effect:"Effect",effect_strength:"Effect strength",intro:"Appears",
  line:"Line",vertices:"Vertex marks",motion:"Motion","line.width_cm":"Line width (cm)","line.opacity":"Line opacity","line.pattern":"Line style","line.smooth":"Corner smoothing",
  "line.offset_cm":"Line offset (cm)","line.glow":"Glow","line.glow_width_cm":"Glow width (cm)","line.glow_intensity":"Glow strength","line.color_mode":"Line colour","line.double":"Double line",
  "vertices.show_at":"Marks at","vertices.mark":"Mark","fill.mode":"Fill","fill.opacity":"Fill opacity","fill.feather_cm":"Fill feather (cm)","fill.color_mode":"Fill colour","fill.dim":"Dims the rest",
  "motion.intro.preset":"Intro","motion.intro.duration_s":"Intro (s)","motion.idle.preset":"Idle","motion.idle.period_s":"Idle period (s)","motion.idle.intensity":"Idle strength",
  "motion.focus.preset":"On focus","motion.focus.amount":"Focus amount","motion.focus.duration_s":"Focus (s)",
  period:"Period",strength:"Strength",count:"How many",
  focus:"Focus",tag:"Tag",place:"Tag place",actions:"Buttons",sheet:"Screen card",ask:"Ask field",on_wall:"Glued to the wall",depth_cm:"Depth (cm)",gap:"Gap",
  part:"Template",sprite:"Sprite",speed_cm_s:"Speed (cm/s)",size_cm:"Size (cm)",every_min_s:"Every, from (s)",every_max_s:"Every, to (s)",delay_s:"Delay (s)",edge:"Screen edge",stay_s:"Stays (s)",
  hide_on_card:"Hides on a card",look:"Look",reveal:"Reveal",wipe_s:"Wipe (s)",feather_cm:"Feather (cm)",subject:"Subject",color:"Colour",amp_cm:"Sway (cm)",cover:"Covers the panel",
  angle_deg:"Angle (°)",dur_s:"Duration (s)",interior:"Shows the inside",close_on_unfocus:"Closes with the card",
  layer:"Layer",width_pt:"Line width (pt)",casing_pt:"Dark casing (pt)",glow_pt:"Glow (pt)",band_pt:"Water band (pt)",ring_pt:"Spot ring (pt)",dim:"Dims the painting",labels:"Names at most",reveal_s:"Reveal (s)",leaders:"Leaders to the spot",chalk:"Chalk lines",
  grout:"Grout re-laid",palette_lock:"Palette lock",cross_s:"Grows from the wall (s)",field:"Flow",period_s:"Flow cycle (s)",flow_cm:"Flow reach (cm)",vol:"Volume (%)",
  rotate:"Visitor may turn it",zoom:"Visitor may zoom",rise:"Appears",rise_s:"Rise (s)",
  does:"Does",clip:"Clip",bone:"Bone",yaw_deg:"Turn left or right (°)",pitch_deg:"Turn up or down (°)",lean_deg:"Lean (°)",tilt_deg:"Tips (°)",lift_px:"Lift over (px)",bend_deg:"Bend (°)",weight:"How much of the clip",ease_s:"Eases in (s)",travel:"Travel",scale:"Scale",
  sound:"Sound",haptic:"Haptic",amp_pt:"Travel (pt)",tilt_deg:"Turn (°)",period_s:"Period (s)"};
/* a choice knob's values in words, declared with the knobs (call 53 d: Library › 5.2's Wall Life looks read "Particles", never "particles") */
var EFFECT_VALUES={blend:{screen:"Lighter",multiply:"Darker"},does:{pose:"A pose from code",clip:"A clip"},bone:{head:"The head",body:"The body"},travel:{none:"None"},part:{repaint:"Repaint",flat:"Flat animation",hinged:"Hinged panel",agent:"A figure passing",particles:"Particles",guest:"Screen guest",video:"Living panel",layers:"Depth layers",flow:"Flow (code)",sound:"A sound on a region"},
  sprite:{birds:"Birds",tram:"Tram",ship:"Ship",carriage:"Carriage"},field:{clouds:"Clouds drifting",water:"Water flowing"},rise:{none:"Stands there",rise:"Rises from the tiles",fade:"Fades in"},subject:{curtain:"Curtain"},look:{night:"Night"},reveal:{brush:"Brush stroke"},edge:{right:"Right",left:"Left"},chalk:{off:"Off",fun:"For Fun",always:"Always"}};
/* a knob's word label (its path for a nested one) */
function effectLabel(path){return EFFECT_LABELS[path]||EFFECT_LABELS[path.split(".").pop()]||path}
/* a knob's value in words (its declared word, else the value as it is: a number, a colour) */
function effectValueWord(path,v){var m=EFFECT_VALUES[path]||EFFECT_VALUES[String(path).split(".").pop()];return m&&m[v]!=null?m[v]:String(v)}
/* every look of a kind, or of every kind */
function effectLooks(kind){if(kind)return EFFECT_KINDS[kind].looks();var out=[];Object.keys(EFFECT_KINDS).forEach(function(k){out=out.concat(EFFECT_KINDS[k].looks())});return out}
/* a look by its id (the library: every kind's looks), or null */
/* (80 → 100 %) the looks of a kind by id and name only, for a pick list outside the resolver's readers (a world module's Editor row):
   never their values */
function effectNamesOf(kind){return EFFECT_KINDS[kind]?EFFECT_KINDS[kind].looks().map(function(l){return[l.id,l.name]}):[]}
function effectLook(id){var a=effectLooks();for(var i=0;i<a.length;i++)if(a[i].id===id)return a[i];return null}
/* a look's kind: a card motion's is its type, a card effect's its group, every other look's its own kind */
function effectKindOf(look){return look.kind||(look.type&&EFFECT_KINDS[look.type]?look.type:look.grp)}
/* the knobs a look declares, as one object: {name: value} */
function effectKnobs(look){var k=EFFECT_KINDS[effectKindOf(look)],src=k.at?look[k.at]||{}:look,o={};Object.keys(src).forEach(function(n){if(k.at||k.knobs.indexOf(n)>=0)o[n]=src[n]});return o}
/* a deep merge of plain objects: a form's change to a nested knob keeps the rest (W's region looks: motion.idle.preset alone) */
function effectMerge(a,b){var o=JSON.parse(JSON.stringify(a||{}));Object.keys(b||{}).forEach(function(n){var v=b[n];o[n]=v&&typeof v==="object"&&!Array.isArray(v)&&o[n]&&typeof o[n]==="object"&&!Array.isArray(o[n])?effectMerge(o[n],v):JSON.parse(JSON.stringify(v))});return o}

/* ----- the visitor gate (EffectGateRule): pure, every input an argument (tests/test11v runs it in Node).
   ctx = {motion: {reduce, calm} (profileResolve's, services/motion.js), reduced: "fade" | "cut" (Under Reduce Motion), floor: a form
   the look or the audience asks for at least (optional)}. The motion kind's cell at the level: play -> the level's form (full, calm or
   reduced: a look that keeps playing, a progress bar or a still edge, takes its form of that level), fade / cut / hold -> reduced,
   still / off -> still; a look's form declared "still" is the still; a floor moves it right,
   never left. Returns {form, how: the cell (play, fade, cut, hold, still, off)} ----- */
function effectGate(look,ctx){var kd=effectKindOf(look),k=EFFECT_KINDS[kd],mk=look.motion||k.motion,m=ctx.motion||{},gf=ctx.guard?effectGuardForm(kd,ctx.guard):null;
  if(gf&&(!ctx.floor||EFFECT_FORMS.indexOf(gf)>EFFECT_FORMS.indexOf(ctx.floor)))ctx=Object.assign({},ctx,{floor:gf});var
    how=mk?motionOfFor(mk,m,ctx.reduced):"play",form=how==="play"?(m.reduce?"reduced":m.calm?"calm":"full"):how==="still"||how==="off"?"still":"reduced";
  if(ctx.floor&&EFFECT_FORMS.indexOf(ctx.floor)>EFFECT_FORMS.indexOf(form)){form=ctx.floor;if(how==="play")how=form==="still"?"still":form==="reduced"?(ctx.reduced==="cut"?"cut":"fade"):"play"}
  if(form!=="full"&&look[form]==="still")form="still";
  return{form:form,how:how}}

/* ----- the resolver (EffectResolver): the one place a played effect's values come from.
   use = a Media here {look, intensity, placement, cue} (a card's pick is {look}); ctx as the gate's, plus fadeMs (Under Reduce Motion's
   fade in ms, or a function that gives it). Returns a copy of the look with its knobs resolved (where the look keeps them, so a drawing
   reads them as before) and fx = {form, how, cue, intensity, placement}; null for a look the library lacks ----- */
function effectResolve(use,ctx){ctx=ctx||effectCtxNow();var look=use&&effectLook(use.look);if(!look)return null;
  var kind=effectKindOf(look),k=EFFECT_KINDS[kind],g=effectGate(look,ctx),f=g.form==="calm"||g.form==="reduced"?look[g.form]:null,
    v=effectMerge(effectKnobs(look),f&&typeof f==="object"?f:{}),inten=k.surface==="wall"&&use.intensity?use.intensity:"normal";
  (k.strength||[]).forEach(function(n){if(typeof v[n]==="number")v[n]=Math.round(v[n]*EFFECT_INTENSITY[inten]*100)/100});
  if(k.dur&&v[k.dur]==="fade")v[k.dur]=g.how==="cut"?0:typeof ctx.fadeMs==="function"?ctx.fadeMs():ctx.fadeMs||0;
  var out=JSON.parse(JSON.stringify(look));if(k.at)out[k.at]=v;else Object.assign(out,v);
  out.fx={form:g.form,how:g.how,cue:use.cue||look.cue,intensity:inten,placement:use.placement||null};return out}
/* the page's context: the motion as resolved now (services/motion.js), Under Reduce Motion and its fade */
function effectCtxNow(){return{motion:motionNow(),reduced:D.app.motion.reduced,fadeMs:function(){return motionMs("fade")},guard:EFFECT_GUARD.steps}}

/* ----- the build's checks (tools/effects_check.js runs them in Node; tests/test11v too): pure -----
   every look declares its Calm and Reduced forms, a still and a cost class of EFFECT_COSTS, and a cue of EFFECT_CUES; a wall's uses
   (its Media here on the wall) stay within its budget. Returns the problems, one line each ([] = good) */
function effectProblems(looks,uses,budget){var out=[],cues=EFFECT_CUES.map(function(c){return c.id}),seen={};
  looks.forEach(function(l){var n=(l.name||l.id)+" ("+effectKindOf(l)+")";if(seen[l.id])out.push(n+": its id "+l.id+" is taken");seen[l.id]=1;
    ["calm","reduced"].forEach(function(f){var v=l[f];if(v!=="same"&&v!=="still"&&!(v&&typeof v==="object"))out.push(n+": no "+(f==="calm"?"Calm":"Reduced")+" form")});
    if(!l.still||typeof l.still!=="string")out.push(n+": no still");
    if(!(l.cost in EFFECT_COSTS))out.push(n+": no cost class");
    if(cues.indexOf(l.cue)<0)out.push(n+": no cue")});
  // a use cued In a moment plays only inside its moment, which counts it alone (world/moment-plan.js momentProblems)
  var pts=0;(uses||[]).forEach(function(u){var l=looks.filter(function(x){return x.id===u.look})[0];if(!l)out.push("a use picks "+u.look+", which no look has");else if(u.cue!=="moment"&&!effectAlone(u,l))pts+=EFFECT_COSTS[l.cost]||0});
  if(budget!=null&&pts>budget)out.push("the wall's uses cost "+pts+", over its budget of "+budget);
  return out}
/* every use on the wall: the wall's own (D.wall.onWall) and each place's (its world.onWall, world/places.js), what the budget counts */
function effectWallUses(){var out=(D.wall.onWall||[]).slice();(D.wall.pois||[]).forEach(function(p){out=out.concat((p.world&&p.world.onWall)||[])});return out}
/* the points a list of uses costs in the wall's ambient (a use cued In a moment counts with its moment, alone) */
function effectCost(uses){return(uses||[]).reduce(function(n,u){var l=effectLook(u.look);return n+(l&&u.cue!=="moment"&&!effectAlone(u,l)?EFFECT_COSTS[l.cost]||0:0)},0)}
/* a use's When (round B2): its look's (a Map layer belongs to Today), else its own (a use cued Time and date); null: always */
function effectWhen(u){var l=u&&effectLook(u.look);return l&&l.when||u&&u.when||null}
/* a use that counts alone, never in the ambient sum (round B2): a map layer cued Button plays as one group while the visitor has it on */
/* (round Time 80 %, W4) a use cued Time and date whose When does not fit the wall at home (the lanterns: dusk and night) plays only once
   the visitor moves the wall's time, so it counts alone, as a moment does, never in the wall's resting budget */
function effectAlone(u,l){return!!l&&(l.kind==="map layer"&&u.cue==="button"||u.cue==="time"&&!!u.when&&typeof whenFitsHome==="function"&&!whenFitsHome(u.when))}

/* ----- every use of a look (Used by N, a link each): {where, node, ref} (the words name the place; node the Editor node it opens;
   ref the part's data-ref there, when it has one) ----- */
function effectUsesOf(id){var out=[],add=function(where,node,ref){out.push({where:where,node:node,ref:ref||null})};
  Object.keys(D.blocks.styles||{}).forEach(function(k){D.blocks.styles[k].forEach(function(s){
    ["enter","scroll","turn","self"].forEach(function(f){if(s[f]===id)add("Detail Card › Blocks › "+(KIND[k]?KIND[k].n:k)+" › "+s.name,"4.3","st:"+s.id)});
    if(s.o&&s.o.uses===id)add("Detail Card › Blocks › "+(KIND[k]?KIND[k].n:k)+" › "+s.name,"4.3","st:"+s.id)})});
  if(D.blocks.family===id)add("Detail Card › Motion and card effects › Motion family","4.4");
  ((D.poi&&D.poi.card)||[]).forEach(function(b){if(b.enter===id)add("Places › the POI › Card › "+b.kind,"3.3.7","cb:"+b.id)});
  var sc=D.card&&D.card.secCfg;if(sc&&typeof pv==="function"){["divider","divSec","start"].forEach(function(f){var v=pv("D.card.secCfg."+f);if((f==="start"?startLook(v):v)===id)add("Detail Card › Sections › "+({divider:"Between blocks",divSec:"Between sections",start:"Section start"})[f],"4.2")});
    (D.card.sections||[]).forEach(function(s,i){if(startLook(pv("D.card.sections."+i+".start"))===id)add("Detail Card › Sections › "+L(s.name)+" › Start","4.2")})}
  var picks=(D.effects&&D.effects.picks)||{};Object.keys(picks).forEach(function(k){if(picks[k]===id)add("Default pick · "+EFFECT_KINDS[k].name,EFFECT_KINDS[k].home)});
  ((D.wall&&D.wall.onWall)||[]).forEach(function(u){if(u.look===id)add("Places › The wall › On the wall › "+u.name,"3.1")});
  /* a time of day's uses: the Day axis's stops that pick it (Places › The wall's time › The day › a stop's Its look) */
  (((D.wall&&D.wall.time)||{}).axes||[]).forEach(function(a){(a.stops||[]).forEach(function(s){if(s.look===id)add("Places › The wall's time › "+L(a.name)+" › "+L(s.name),"3.1","tms:"+a.id+":"+s.id)})});
  ((D.wall&&D.wall.pois)||[]).forEach(function(p){var w=p.world||{},n=L(p.name);((w.onWall)||[]).forEach(function(u){if(u.look===id)add("Places › "+n+" › On the wall › "+u.name,"3.3.5","pl:"+p.id)});
    if(w.point===id)add("Places › "+n+" › Marker look › Point","3.3.3","pl:"+p.id);if(w.region===id)add("Places › "+n+" › Marker look › Region","3.3.3","pl:"+p.id);if(w.tap===id)add("Places › "+n+" › Marker look › On tap","3.3.3","pl:"+p.id);
    (w.shapes||[]).forEach(function(sh){if(sh.look===id)add("Places › "+n+" › Marker look › "+sh.name,"3.3.3","pl:"+p.id)})});
  ((D.wall&&D.wall.levels)||[]).forEach(function(l){var n=L(l.name);if(l.point===id)add("Marker Config › Hierarchy Levels › "+n+" › Point look","2.2");if(l.region===id)add("Marker Config › Hierarchy Levels › "+n+" › Region look","2.2");if(l.tap===id)add("Marker Config › Hierarchy Levels › "+n+" › On-tap look","2.2")});
  /* a gesture's uses are the parts that ask the director for it (its record's used: [where, node]) */
  ((D.guide&&D.guide.gestures)||[]).forEach(function(g){if(g.id===id)(g.used||[]).forEach(function(u){add(u[0],u[1])})});
  return out}

/* ----- the looks with no older home (D.effects.looks): W's region, point and On tap styles and its Wall Life rows (read from the
   frozen World Lab, _archive/_4.1.2_Prototype/lab_src/js: 01_data.js, 33_markers.js, 30_tap.js), and the markers' two effects the phone draws
   (the pin's ring and Locate's found ring, world/markers.js). The world layer draws them (world/world.js, world/wall-life.js,
   world/on-tap.js). A colour of the art is a Color32 ([r, g, b]), never a UI colour. ----- */
var EFFECT_REGION_BASE={line:{width_cm:0.4,min_px:1.2,max_px:4,color_mode:"accent",color:[255,255,255],opacity:0.95,pattern:"solid",dash_cm:3,gap_cm:2,smooth:0.5,placement:"edge",offset_cm:0,glow:true,glow_width_cm:2,glow_intensity:0.7,double:false,double_gap_cm:1.5},
  vertices:{show_at:"none",mark:"dot",size_cm:1.6,color_mode:"line",color:[255,255,255]},
  fill:{mode:"none",color_mode:"accent",color:[255,255,255],opacity:0.18,feather_cm:2,dim:0.3,blend:"normal",grad:"radial",angle_deg:90,alpha_from:0.3,alpha_to:0,pattern:"azulejo",scale_cm:6,fit:"cover",media_play:"loop"},
  motion:{intro:{preset:"draw_on",duration_s:0.9,segment_delay_s:0.12,direction:"cw"},idle:{preset:"breathe",period_s:4,count:1,intensity:0.35},focus:{preset:"spotlight",amount:0.55,duration_s:0.36}}};
/* W's Reduce Motion for a region: the intro a 0.3 s fade, no idle, the focus at once; Calm: no idle */
var EFFECT_REGION_REDUCED={motion:{intro:{preset:"fade",duration_s:0.3},idle:{preset:"none"},focus:{duration_s:0}}},EFFECT_REGION_CALM={motion:{idle:{preset:"none"}}};
function effectRegion(id,name,o,cost){var k=effectMerge(EFFECT_REGION_BASE,o),idle=k.motion.idle.preset!=="none";
  return{id:id,name:name,kind:"region",o:k,calm:idle?EFFECT_REGION_CALM:"same",reduced:EFFECT_REGION_REDUCED,still:"the region drawn at rest, its intro done",cost:cost,cue:"view"}}
var EFFECT_POINT_BASE={shape:"disc",size_pt:32,fill:"glass",cat:"icon",icon:"line",icon_ratio:0.56,icon_stroke:1.6,rim_pt:1,rim:"light",shadow:0.5,label:"always",label_style:"plate",label_pt:14,label_face:"display",label_pos:"right",status:"ring",status_gap_pt:3,badge:false,badge_ratio:0.36,effect:"none",effect_strength:0.6,intro:"pop"};
function effectPoint(id,name,o){var k=effectMerge(EFFECT_POINT_BASE,o),loop=k.effect!=="none";
  return{id:id,name:name,kind:"point",o:k,calm:loop?{effect:"none"}:"same",reduced:{intro:"fade",effect:"none"},still:"the marker at rest",cost:loop?"light":"none",cue:"view"}}
function effectTap(id,name,o){var loop=o.focus==="pulse";
  return{id:id,name:name,kind:"on tap",o:effectMerge({place:"auto",ask:"off",on_wall:{focus:false,tag:false,actions:false},depth_cm:8,gap:0},o),calm:loop?{focus:"ring"}:"same",reduced:loop?{focus:"ring"}:"same",still:"the layout shown at once",cost:"light",cue:"tap"}}
D.effects={looks:[
  effectPoint("pt_glass","Glass chip",{}),
  effectPoint("pt_dot","Pin dot",{shape:"dot",size_pt:16,fill:"category",cat:"fill",icon:"none",rim_pt:2,shadow:0.6,label_style:"halo",label_pt:13,status:"off"}),
  effectPoint("pt_medallion","Medallion",{size_pt:44,fill:"surface",cat:"icon",rim:"light",rim_pt:1.5,icon_ratio:0.52,shadow:0.7,label_pos:"below",label_face:"display",label_pt:15,effect:"halo",effect_strength:0.8}),
  effectPoint("pt_tile","Tile",{shape:"tile",size_pt:36,fill:"surface",cat:"icon",rim_pt:1,shadow:0.6}),
  effectPoint("pt_tiledisc","Tile disc (ages 7–11)",{shape:"disc",size_pt:40,fill:"tin",cat:"ring",icon:"line",icon_ratio:0.58,icon_stroke:2.4,rim:"cobalt",rim_pt:3,shadow:0.6,effect:"pulse",effect_strength:0.6,status:"off",badge:true,badge_ratio:0.34,label_style:"chip",label_pt:14}),
  effectRegion("rg_soft","Soft glow",{},"light"),
  effectRegion("rg_hairline","Hairline",{line:{width_cm:0.3,opacity:0.9,glow_width_cm:1.2,glow_intensity:0.4,smooth:0.6},fill:{mode:"none"},motion:{idle:{preset:"none"},focus:{preset:"brighten",amount:2}}},"none"),
  effectRegion("rg_brackets","Focus brackets",{line:{pattern:"brackets",width_cm:0.5,offset_cm:2,glow_intensity:0.6},fill:{opacity:0.08},motion:{intro:{preset:"fade",duration_s:0.5},idle:{preset:"none"},focus:{preset:"brighten",amount:2}}},"none"),
  effectRegion("rg_route","Route",{line:{width_cm:0.35,opacity:0.45,smooth:0.5,glow_intensity:0.5},fill:{mode:"none"},motion:{intro:{preset:"draw_on",duration_s:1.2},idle:{preset:"comet",period_s:3.2,count:2,intensity:0.8},focus:{preset:"brighten",amount:2}}},"medium"),
  effectRegion("rg_wash","Wash",{line:{opacity:0,glow:false},fill:{mode:"gradient",grad:"radial",color_mode:"fixed",color:[255,241,208],blend:"screen",alpha_from:0.5,alpha_to:0,feather_cm:3},motion:{intro:{preset:"fade",duration_s:0.6},idle:{preset:"sweep",period_s:8,intensity:0.35},focus:{preset:"brighten",amount:2}}},"medium"),
  effectRegion("rg_media","Media window",{line:{width_cm:0.3,opacity:0.25,glow_width_cm:3,glow_intensity:0.6,smooth:0.5},fill:{mode:"media",opacity:0.94,feather_cm:1,fit:"cover",media_play:"on_tap"},motion:{intro:{preset:"fade",duration_s:0.6},idle:{preset:"none"},focus:{preset:"brighten",amount:2}}},"heavy"),
  effectRegion("rg_quiet","Quiet (appears on tap)",{line:{width_cm:0.4,opacity:0,glow_width_cm:2,glow_intensity:0.6},vertices:{mark:"ring",size_cm:1.1},fill:{mode:"none"},motion:{intro:{preset:"fade",duration_s:0.5},idle:{preset:"none"},focus:{preset:"appear",amount:0.95,duration_s:0.36}}},"none"),
  effectRegion("rg_spotlight","Spotlight (one hero)",{line:{width_cm:0.3,opacity:0.6,glow_intensity:0.5},fill:{mode:"spotlight",dim:0.3,feather_cm:8},motion:{intro:{preset:"fade",duration_s:0.6},idle:{preset:"none"},focus:{preset:"brighten",amount:2}}},"medium"),
  effectRegion("rg_inner","Inner light",{line:{opacity:0,glow:false},fill:{mode:"tint",color_mode:"fixed",color:[244,183,64],blend:"normal",opacity:0.26,feather_cm:3},motion:{intro:{preset:"fade",duration_s:0.8},idle:{preset:"breathe",period_s:4,intensity:0.4},focus:{preset:"brighten",amount:2}}},"light"),
  /* the markers' effects: the phone's pin ring (a loop: phone/sheet.css's pinp) and Locate's found ring (twice; Reduced: one blink of
     the fade; Calm: as it is, a feedback the visitor asked for, services/motion.js "feedback"); W's four point effects, their periods
     from 33_markers.js */
  {id:"mk_pin",name:"Pin ring",kind:"marker effect",o:{period:"pulse",strength:1},calm:"still",reduced:"still",still:"the pin at rest",cost:"light",cue:"view"},
  {id:"mk_found",name:"Found ring",kind:"marker effect",motion:"feedback",o:{style:"ring",count:2,spread:"space-6",dur:"long"},calm:"same",reduced:{style:"blink",count:1,dur:"fade"},still:"the pin, unchanged",cost:"light",cue:"button"},
  {id:"mk_pulse",name:"Pulse",kind:"marker effect",o:{period:1.6,strength:0.6},calm:"still",reduced:"still",still:"the marker at rest",cost:"light",cue:"view"},
  {id:"mk_halo",name:"Halo",kind:"marker effect",o:{period:2,strength:0.8},calm:"still",reduced:"still",still:"the marker at rest",cost:"light",cue:"view"},
  {id:"mk_ripple",name:"Ripple",kind:"marker effect",o:{period:1.8,count:3,strength:0.6},calm:"still",reduced:"still",still:"the marker at rest",cost:"light",cue:"view"},
  {id:"mk_beacon",name:"Beacon",kind:"marker effect",o:{period:2.4,strength:0.6},calm:"still",reduced:"still",still:"the marker at rest",cost:"medium",cue:"view"},
  effectTap("tap_minimal","Minimal",{focus:"ring",tag:"tag_comp_2",actions:"act_comp_2",sheet:"none"}),
  effectTap("tap_radial","Radial",{focus:"ring",tag:"tag_comp_2",actions:"act_comp_1",sheet:"peek"}),
  effectTap("tap_immersive","Immersive card",{focus:"spotlight",tag:"tag_comp_4",actions:"act_comp_3",sheet:"none"}),
  effectTap("tap_floating","Floating panels",{focus:"pulse",tag:"tag_comp_5",place:"below",actions:"act_comp_3",sheet:"none",on_wall:{focus:true,tag:true,actions:true},depth_cm:10}),
  effectTap("tap_tiles","Sheet with tiles",{focus:"ring",tag:"tag_comp_1",actions:"act_comp_5",sheet:"peek",ask:"sheet"}),
  effectTap("tap_card","Card only",{focus:"ring",tag:"none",actions:"none",sheet:"half"}),
  /* round L2b: On tap's idle loops (world/on-tap-compose.js tcpIdle): every point at most 4 pt and 3 deg; Calm half; Reduce Motion still */
  {id:"idle_bob",name:"Bob",kind:"idle",o:{style:"bob",amp_pt:4,tilt_deg:0,period_s:2.4},calm:{amp_pt:2},reduced:"still",still:"the panel at rest",cost:"light",cue:"view"},
  {id:"idle_sway",name:"Sway",kind:"idle",o:{style:"sway",amp_pt:0,tilt_deg:3,period_s:3.2},calm:{tilt_deg:1.5},reduced:"still",still:"the panel at rest",cost:"light",cue:"view"},
  /* W's Wall Life: one look per kind of its template (01_data.js KINDS) and its two rows' own timings; Reduce Motion: a repeating row
     and a screen guest hide, a loop freezes, a reveal shows at once, a hinge snaps (08_wall_life.js) */
  {id:"wl_birds",name:"Birds over the roofs",kind:"wall life",o:{part:"particles",sprite:"birds",count:7,speed_cm_s:30,every_min_s:6,every_max_s:11},calm:"still",reduced:"still",still:"hidden (a repeating row always hides)",cost:"medium",cue:"view"},
  {id:"wl_guest",name:"Mascot peek",kind:"wall life",o:{part:"guest",edge:"right",stay_s:2.5,hide_on_card:true,every_min_s:14,every_max_s:22},calm:"still",reduced:"still",still:"hidden (a screen guest always hides)",cost:"light",cue:"view"},
  {id:"wl_tram",name:"Tram passes",kind:"wall life",o:{part:"agent",sprite:"tram",size_cm:6,speed_cm_s:22,every_min_s:6,every_max_s:12},calm:"still",reduced:"still",still:"hidden (a repeating row always hides)",cost:"medium",cue:"view"},
  /* a ship rocking at the quay, played only at a tour step's moment (its cue: the step's On the wall row, world/step-onwall.js) */
  {id:"wl_ships",name:"Ships at the quay",kind:"wall life",o:{part:"agent",sprite:"ship",size_cm:6,speed_cm_s:1,every_min_s:8,every_max_s:14},calm:{speed_cm_s:0.6},reduced:"still",still:"the ship standing at the quay",cost:"medium",cue:"step"},
  {id:"wl_curtain",name:"Curtain in the wind",kind:"wall life",o:{part:"flat",subject:"curtain",color:[243,230,200],amp_cm:1.2,speed:1,cover:true},calm:"still",reduced:"still",still:"a still frame",cost:"light",cue:"view"},
  {id:"wl_night",name:"Night repaint",kind:"wall life",motion:"transition",o:{part:"repaint",look:"night",reveal:"brush",wipe_s:2.4,feather_cm:2,strength:0.9,delay_s:0},calm:"same",reduced:{wipe_s:0},still:"the repainted panel, shown at once",cost:"heavy",cue:"view"},
  /* round P9.3 (calls 114-115, study _4.4 §4.1, §9.5): the templates that play a file (world/wall-hosts.js), each falling down the
     ladder to its code twin and its still (core/media.js mediaRung). The Living panel: a stacked-alpha video on a region (frame 0 the
     wall, feathered, the grout re-laid, the palette locked), its code twin a flow look; the flow looks (H1: the sky and the river
     breathing, a flow map on the wall's own picture that loops with no seam over 60 s; the code twin every video is judged against);
     the depth layers (each layer at its cm off the wall: true parallax as the phone moves; flat under Reduce Motion); a sound on a
     region (an HRTF panner at the region: not motion, kept under Reduce Motion, low at Calm); the carriage (a figure passing, its code
     sprite the twin of a sprite-sheet record) */
  {id:"wl_living",name:"Living panel",kind:"wall life",o:{part:"video",feather_cm:2,grout:true,palette_lock:0.6,cross_s:0.6},calm:"same",reduced:"still",still:"the panel as it is (frame 0 is the wall)",cost:"heavy",cue:"view"},
  {id:"wl_flow_sky",name:"The sky breathes",kind:"wall life",o:{part:"flow",field:"clouds",period_s:6,flow_cm:0.8,feather_cm:4,grout:true,palette_lock:0.15},calm:{flow_cm:0.4},reduced:"still",still:"the sky as it is",cost:"medium",cue:"view"},
  {id:"wl_flow_river",name:"The river flows",kind:"wall life",o:{part:"flow",field:"water",period_s:4,flow_cm:0.35,feather_cm:3,grout:true,palette_lock:0.15},calm:{flow_cm:0.18},reduced:"still",still:"the river as it is",cost:"medium",cue:"view"},
  {id:"wl_layers",name:"Depth layers",kind:"wall life",o:{part:"layers",feather_cm:1},calm:"same",reduced:"same",still:"the layers flat on the wall",cost:"medium",cue:"view"},
  {id:"wl_sound",name:"A sound on a region",kind:"wall life",o:{part:"sound",vol:70},calm:"same",reduced:"same",still:"the sound as it is (a sound is not motion)",cost:"light",cue:"view"},
  /* round Time 80 % (W4, L1): lanterns, warm points that glow while their use's When fits (the ships' lanterns at dusk and night); a slow
     flicker well under 3 light changes a second; Calm and Reduce Motion steady. Unity: emissive sprites on the wall copy, a Light2D each */
  {id:"wl_lanterns",name:"Lanterns",kind:"wall life",o:{part:"glow",size_cm:1.6,flicker_hz:0.4,flicker:0.18},calm:{flicker:0},reduced:{flicker:0},still:"the lanterns lit, steady",cost:"light",cue:"time"},
  {id:"wl_carriage",name:"A carriage crosses",kind:"wall life",o:{part:"agent",sprite:"carriage",size_cm:5,speed_cm_s:2,every_min_s:10,every_max_s:18},calm:{speed_cm_s:1.5},reduced:"still",still:"hidden (a repeating row always hides)",cost:"medium",cue:"view"},
  /* round P10.8 (_4.5 E2, a moment's uses, cue In a moment): people crossing a square (a figure passing, three small walkers; Unity a
     sprite on a Spline Animate path) and a place in golden light (a repaint: a warm light swept over the region, never darkening; Unity a
     Shader Graph screen tint on the region's repaint quad, revealed in the Timeline) */
  {id:"wl_walkers",name:"People walking",kind:"wall life",o:{part:"agent",sprite:"walkers",size_cm:3.5,speed_cm_s:2.5,every_min_s:12,every_max_s:20},calm:{speed_cm_s:1.8},reduced:"still",still:"the walkers standing on the square",cost:"medium",cue:"moment"},
  {id:"wl_golden",name:"In golden light",kind:"wall life",motion:"transition",o:{part:"repaint",look:"golden",reveal:"sweep",wipe_s:3,feather_cm:3,strength:0.85,delay_s:0},calm:"same",reduced:{wipe_s:0},still:"the region in its golden light, shown at once",cost:"heavy",cue:"moment"},
  /* round P10.9 (call 174 d): the palace in colour, a repaint revealed along the tile grid (its file H6's draft; its code twin a warm
     recolour of the wall's own picture); Unity a Shader Graph repaint quad with a per-cell threshold */
  {id:"wl_colour",name:"In colour",kind:"wall life",motion:"transition",o:{part:"repaint",look:"colour",reveal:"grid",wipe_s:3.2,feather_cm:2,strength:1,delay_s:0},calm:"same",reduced:{wipe_s:0},still:"the region in colour, shown at once",cost:"heavy",cue:"moment"},
  {id:"wl_window",name:"Window opens",kind:"wall life",motion:"transition",o:{part:"hinged",angle_deg:70,dur_s:0.9,interior:true,close_on_unfocus:true},calm:"same",reduced:{dur_s:0},still:"the window shown open",cost:"medium",cue:"focus"},
  /* 3D on the wall (merge P5.1, MEDIA_MAP §2.1, X13): the model of a place's 3D Model block standing at the place. It turns by a drag,
     yaw only and upright, and it stays at its place (fixed rules); Visitor may zoom (Off by default, call 14: the visitor walks closer)
     lets the wheel or a pinch grow it up to 3x where it stands. Stands: there when the
     wall shows it. The lost building rises: a clip rising through the model over rise_s, then it stands (a showcase's: one model, a clip
     in its shader, light); Calm: it fades in; Reduced: shown at once (the gate) */
  {id:"m3_stand",name:"Stands",kind:"model on wall",o:{rotate:true,zoom:false,rise:"none",rise_s:0},calm:"same",reduced:"same",still:"the model standing at its place",cost:"light",cue:"view"},
  {id:"m3_rise",name:"The lost building rises",kind:"model on wall",o:{rotate:true,zoom:false,rise:"rise",rise_s:1.6},calm:{rise:"fade"},reduced:"still",still:"the model standing at its place, risen",cost:"light",cue:"view"},
  /* round B2 (_4.10 M1-M3, §5.2): the Map layer looks, each with its When (the wall's time at Today: the layers belong to today) and its
     forms; Calm: lines only, no glow, a fade, the painting at 85 %; Reduce Motion: a fade */
  {id:"ml_streets",name:"Today's streets",kind:"map layer",o:{layer:"streets",width_pt:3.4,casing_pt:2.2,glow_pt:12,band_pt:0,ring_pt:0,dim:0.3,labels:5,reveal:"river",reveal_s:2.4,leaders:false,chalk:"fun"},calm:{glow_pt:0,dim:0.15,reveal:"fade"},reduced:{reveal:"fade",reveal_s:"fade"},still:"the streets standing, no reveal",cost:"light",cue:"button",when:{axis:"years",stops:["today"]}},
  {id:"ml_shore",name:"Today's shore",kind:"map layer",o:{layer:"shore",width_pt:3.6,casing_pt:2.2,glow_pt:12,band_pt:16,ring_pt:0,dim:0.3,labels:1,reveal:"river",reveal_s:2.4,leaders:false,chalk:"fun"},calm:{glow_pt:0,dim:0.15,reveal:"fade"},reduced:{reveal:"fade",reveal_s:"fade"},still:"the shoreline standing",cost:"light",cue:"button",when:{axis:"years",stops:["today"]}},
  {id:"ml_spots",name:"Where it stands today",kind:"map layer",o:{layer:"spots",width_pt:1.8,casing_pt:2.2,glow_pt:10,band_pt:0,ring_pt:8,dim:0.3,labels:5,reveal:"river",reveal_s:2.4,leaders:true},calm:{glow_pt:0,dim:0.15,reveal:"fade",leaders:false},reduced:{reveal:"fade",reveal_s:"fade"},still:"the spots standing, their leaders drawn",cost:"light",cue:"button",when:{axis:"years",stops:["today"]}},
  /* round 80 % · The map (_4.10 M6 a, M5): the city in 3D (Massing: its picture rises out of the tiles along the tile grid; Calm one slow
     rise, Reduce Motion a cross-fade; Full tier only) and the new grid (an act's part: today's streets drawn over the act's region) */
  /* (80 → 100 % · The map, part 3, _4.10 M8) an old plan draped: faint ink over the painting, its When Today (a switch of Today's city's
     group, Expert's: Fun never sees it); Calm and Reduce Motion a fade */
  {id:"ml_oldmap",name:"An old plan, draped (Drape)",kind:"map layer",o:{layer:"oldmap",width_pt:0,casing_pt:0,glow_pt:0,band_pt:0,ring_pt:0,dim:0.15,labels:1,opacity:0.85,reveal:"fade",reveal_s:1.2,leaders:false},calm:{reveal_s:2,opacity:0.7},reduced:{reveal_s:"fade"},still:"the old plan's ink over the painting",cost:"light",cue:"button",tier:"full",when:{axis:"years",stops:["today"]}},
  {id:"ml_city3d",name:"Today's city in 3D (Massing)",kind:"map layer",o:{layer:"city3d",width_pt:0,casing_pt:0,glow_pt:0,band_pt:0,ring_pt:0,dim:0.3,labels:0,reveal:"grid",reveal_s:4.5,leaders:false},calm:{reveal_s:9,dim:0.15},reduced:{reveal:"fade",reveal_s:"fade"},still:"the city standing over the painting",cost:"heavy",cue:"button",tier:"full",when:{axis:"years",stops:["today"]}},
  /* the time of day (round Time 80 % L1; one look system since 80 → 100 %, q9): Dawn and Dusk lighter (a screen: never darker than
     the painting), Night darker (a multiply over its floor). The grade does not move, so Calm and Reduced keep it; the light changes
     between two stops by the Day axis's glide (world/time-plan.js dayGlidePlan: Reduce Motion a cut). Dusk's warmth tuned on the phone
     at 390 px (the P10.13 print read it faintly: a warmer, stronger tint, still a screen) */
  {id:"tod_dawn",name:"Dawn",kind:"time of day",o:{grade:{blend:"screen",tint:[176,196,236],k:0.46},mist:0.7,glows:0},calm:"same",reduced:"same",still:"the wall graded cool and pale, the mist on the river",cost:"light",cue:"time",
    words:T("cool and pale, a mist on the river","fresco e pálido, uma névoa no rio")},
  {id:"tod_dusk",name:"Dusk",kind:"time of day",o:{grade:{blend:"screen",tint:[255,150,72],k:0.62},glows:0.9},calm:"same",reduced:"same",still:"the wall graded warm, the windows lit",cost:"light",cue:"time",
    words:T("warm, the windows lit one by one (the Dusk moment)","quente, as janelas acesas uma a uma (o momento Entardecer)")},
  {id:"tod_night",name:"Night",kind:"time of day",o:{grade:{blend:"multiply",tint:[58,78,140],k:0.82},floor:[24,44,104],glows:1,stars:true,patch:{place:"ribeira_palace",part:"palace_front",media:"media:t3_night"}},calm:"same",reduced:"same",still:"the painted night: the palace at night, the windows lit, a few stars",cost:"light",cue:"time",
    words:T("the painted night: the palace at night, lanterns, the windows lit, a few stars","a noite pintada: o paço à noite, lanternas, as janelas acesas, algumas estrelas")},
  {id:"ml_grid",name:"The new grid (an act's part)",kind:"map layer",o:{layer:"grid",width_pt:2.4,casing_pt:2.2,glow_pt:0,band_pt:0,ring_pt:0,dim:0,labels:0,reveal:"draw",reveal_s:3,leaders:false},calm:"same",reduced:{reveal:"fade",reveal_s:"fade"},still:"the grid drawn over the region",cost:"light",cue:"moment",when:{axis:"years",stops:["today"]}}],
  /* each kind's default look pick (Library › 5.2 for its own kinds; a marker kind's is 2.4's, the On-tap layout's 1.3's) */
  picks:{"point":"pt_glass","region":"rg_soft","marker effect":"mk_pin","on tap":"tap_immersive"}};
/* App policy (App › 1.5): one showcase at a time, at most 3 loops in view (EffectDirector applies them at run time, P4); during a tour
   on the wall the rest of the wall dimmed (the told place in the spotlight, its loops alone playing) or as is (round P9.1, call 110 a) */
D.app.effectPolicy={showcase:1,loops:3,tour:"dim",guard:{budget_ms:33,over_s:2,back_s:10}};
/* ----- the frame guard (round L2b; Unity EffectDirector, M3): the effects' live budget. While the frame time stays over budget_ms for
   over_s, the loops in view drop one form (Full -> Calm -> still), lowest priority first (EFFECT_GUARD_ORDER: Wall Life, then the markers'
   effects, then an opened panel's idle); after back_s under budget they all come back. Pure rule + one state; the Lab feeds it the
   console's fake frame time only (ds_frameguard: the Lab's own frame time is not the phone's); the Thursday device sessions set the real
   values. App › 1.2.5 › Frame guard ----- */
var EFFECT_GUARD_ORDER=["wall life","marker effect","idle"];
var EFFECT_GUARD={steps:0,over:0,under:0};
// One tick of the rule: st (steps, over, under: seconds), frameMs this frame's time, dt seconds since the last, cfg the policy's guard
function frameGuardStep(st,frameMs,dt,cfg){var n=EFFECT_GUARD_ORDER.length*2,o={steps:st.steps,over:st.over,under:st.under};
  if(frameMs>cfg.budget_ms){o.under=0;o.over+=dt;if(o.over>=cfg.over_s&&o.steps<n){o.steps++;o.over=0}}
  else{o.over=0;o.under+=dt;if(o.under>=cfg.back_s){o.steps=0;o.under=0}}return o}
// The floor the guard puts on a kind of loop after steps drops (null: none), round-robin from the lowest priority
function effectGuardForm(kind,steps){var r=EFFECT_GUARD_ORDER.indexOf(kind),n=EFFECT_GUARD_ORDER.length;if(r<0||!steps)return null;var d=Math.floor(steps/n)+(r<steps%n?1:0);return d>=2?"still":d===1?"calm":null}
// The Lab's ticker: runs only while the console fakes a frame time (LAB.frameMs); a change of steps redraws what loops
function effectGuardTick(){var last=performance.now();(function t(){if(LAB.frameMs==null){EFFECT_GUARD={steps:0,over:0,under:0};emit("effects.guard",0);return}
  var now=performance.now(),k=EFFECT_GUARD.steps;EFFECT_GUARD=frameGuardStep(EFFECT_GUARD,LAB.frameMs,(now-last)/1000,D.app.effectPolicy.guard);last=now;
  if(EFFECT_GUARD.steps!==k)emit("effects.guard",EFFECT_GUARD.steps);requestAnimationFrame(t)})()}
/* the wall's own Media here on the wall (Places › The wall › On the wall, 3.1): W's two rows (each place's own: world/places.js); the
   wall's budget in cost points (3.1): every use on the wall counts, effectWallUses; a scene its own alone */
D.wall.onWall=[{id:"ow1",name:"Birds over the roofs",look:"wl_birds",intensity:"normal",placement:{anchor:"the roofs"},cue:"view"},
  {id:"ow2",name:"Mascot peek",look:"wl_guest",intensity:"normal",placement:{anchor:"the screen's right edge"},cue:"view"},
  /* round P9.3: H1's sky (the flow look on the sky row, study §6) and the carriage at the left (its sprite cycle, H3) */
  {id:"ow3",name:"The sky breathes",look:"wl_flow_sky",intensity:"normal",placement:{anchor:"the sky row",box:[0,0,640,115]},cue:"view"},
  {id:"ow4",name:"The carriage",look:"wl_carriage",intensity:"normal",media:"media:h3_carriage_cycle",placement:{anchor:"the quay at the left",box:[2,332,64,352],path:[[42.75,352],[2,352]]},cue:"view",
    /* round Time 80 % (W4): the carriage belongs to its time, before 1755 (its When on the Years axis) */
    when:{axis:"years",to:"1755"}},
  /* round Time 80 % (W4): the lanterns on the 1700 ships, cued Time and date: before 1755 and at dusk or night (both axes fit) */
  {id:"ow_lanterns",name:"Lanterns on the ships",look:"wl_lanterns",intensity:"normal",placement:{anchor:"the ships and the quay",box:[80,385,630,415],
    points:[[95,404],[150,396],[252,402],[342,409],[476,394],[561,398],[612,403]]},cue:"time",when:[{axis:"years",to:"1755"},{axis:"day",stops:["dusk","night"]}]},
  /* round B2 (_4.10 §5.2, §5.4): today's city, three uses cued Button (the ✦ menu's Today's city, the time control's offer at Today), each
     its baked record; the group counts alone while it is on, as a moment does (effectCost) */
  {id:"ow_streets",name:"Today's streets",look:"ml_streets",intensity:"normal",media:"media:geo_streets",placement:{anchor:"the whole wall"},cue:"button"},
  {id:"ow_shore",name:"Today's shore",look:"ml_shore",intensity:"normal",media:"media:geo_shore",placement:{anchor:"the whole wall"},cue:"button"},
  {id:"ow_spots",name:"Where each place stands today",look:"ml_spots",intensity:"normal",media:"media:geo_spots",placement:{anchor:"each place's spot"},cue:"button"},
  /* round 80 % · The map (M6 a): the city in 3D, its picture the H8 draft, one more switch of the group */
  {id:"ow_city3d",name:"Today's city in 3D",look:"ml_city3d",intensity:"normal",media:"media:h8_city3d",placement:{anchor:"the whole wall"},cue:"button"},
  /* (80 → 100 % · The map, part 3, M8) Tinoco's 1650 plan draped, one more switch of the group (Expert's) */
  {id:"ow_oldmap",name:"Tinoco's plan of 1650, draped",look:"ml_oldmap",intensity:"normal",media:"media:tinoco_1650",placement:{anchor:"the whole wall"},cue:"button"}];
/* 15 (the developer, call 113 d): W's six Wall Life uses (one per template) cost 12, the Ribeira Palace's 3D on the wall (light) 1 and
   its Ships at the quay (medium, played only at a tour step's moment) 2. A scene (world/wall-moments.js) counts its own cost alone, never
   added to the uses': it suspends the rest while it plays (tools/effects_check.js says each scene's cost). 25 (round P9.3; approved by the
   developer, call 117 c, for the demo wall: each wall's real budget is tuned later on phones): the hero tests' uses add 10: the sky (medium 2), the river's Living panel (heavy 4), the palace's depth
   layers (medium 2), the carriage (medium 2) */
D.wall.budget=25;
