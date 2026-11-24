/* The gesture library (P8.0, _3.9_Azu_Alive_Study.md §4, call 89 a): one record per gesture Azu plays, the Guide domain's own data
   (D.guide.gestures: the guide-config asset), one library for every audience. Each record is a look of the effects library's "gesture"
   kind (core/effects.js EFFECT_KINDS.gesture), with the same fields every look has, so the one visitor gate gives its form:
   - o, its knobs (what it does): does (a "clip" of the model, or a "pose" set from code after the clips), clip, bone, the clamps
     (yaw_deg, pitch_deg, lean_deg), ease_s, travel (none, a hop, a hop over, a walk: P8.1), scale (at most 1.25), sound, haptic, dur_s (0 =
     held while its cause lasts: the part told, the answer coming);
   - calm (its form at the motion level Calm: "same" or the knobs it changes), reduced ("still": the mascot kind's Reduced cell is a
     still pose, never travel nor scale), still (that pose in words), cost, cue, motion "mascot" (services/motion.js MOTION_KINDS);
   and its own:
   - family (GESTURE_FAMILIES: Placement is automatic, Expression the author's), rank (one moving thing at a time: a higher rank replaces
     a lower one in play, today's order: think over point over wave), budget {place: most per place (0 = no limit), cooldown_s,
     reading: may play while the visitor reads (only Placement and pointing)}, unity {trigger, ik, layer}, used (the parts that ask for it).
   The audience's gain is the liveliness (guideLife(): Lively plays the record as it is; Calm by D.guide.gestureGain: smaller and rarer),
   never a copy per audience. Only the gestures that play today are here; the others come with their rounds (P8.1-P8.3).
   Unity: AzuGesture ScriptableObjects in a GestureLibrary asset (the guide-config asset's list), read by AzuDirector (mascot/director.js);
   the clips are Animator triggers on an override layer with an upper-body mask, the poses LateUpdate bone rotations or Animation
   Rigging's Multi-Aim Constraint, clamped, on an additive layer. */
var GESTURE_FAMILIES=[{id:"placement",name:"Placement",who:"automatic: the placers pick it, never the author"},
  {id:"expression",name:"Expression",who:"the author (a step's Gesture row, a tip: P8.2); today the tour and Ask"}];
D.guide.gestures=[
  {id:"look",name:"Look at",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"The head turns toward what is told (the block the figure points at), a tip's target, or a thing the visitor taps (1.5 s); else it faces the visitor.",
   o:{does:"pose",clip:"",bone:"head",yaw_deg:30,pitch_deg:25,lean_deg:0,ease_s:0.18,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:{yaw_deg:20,pitch_deg:15},reduced:"still",still:"the head set toward the target at once and kept until the target changes: no easing, no follow",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"",ik:"Multi-Aim Constraint on the head bone (Animation Rigging), or its rotation in LateUpdate, clamped",layer:"Additive (look)"},
   used:[["Guide › The tour: the part being told","7.2"],["Guide › The mascot speaks up: a tip's target","7.4"]]},
  {id:"lean",name:"Lean",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"The body leans toward the same target as the head, a little (the Tile of light and the 2.5D tile keep their 2D lean beside a tip's target).",
   o:{does:"pose",clip:"",bone:"body",yaw_deg:0,pitch_deg:0,lean_deg:12,ease_s:0.25,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:{lean_deg:8},reduced:"still",still:"the body set at its lean at once and kept until the target changes",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"",ik:"the spine's rotation in LateUpdate (or a Multi-Aim on the spine at a low weight), clamped",layer:"Additive (look)"},
   used:[["Guide › The tour: the part being told","7.2"],["Guide › The mascot speaks up: a tip's target","7.4"]]},
  {id:"point",name:"Point",kind:"gesture",family:"expression",rank:2,motion:"mascot",cue:"step",cost:"light",
   what:"Points at the part being told while it is told (the 3D model's point clip; the drawn tile's arm).",
   o:{does:"clip",clip:"point",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:"same",reduced:"still",still:"the 3D model stands still at the clip's first pose; the drawn tile's arm turns to the target with no swing",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"Point",ik:"",layer:"Gestures (override, upper-body mask)"},
   used:[["Guide › The tour: the part being told","7.2"]]},
  {id:"wave",name:"Wave",kind:"gesture",family:"expression",rank:1,motion:"mascot",cue:"step",cost:"light",
   what:"Waves hello as the tour starts (the 3D model's wave clip).",
   o:{does:"clip",clip:"wave",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"none",scale:1,sound:"",haptic:"",dur_s:2.6},
   calm:"same",reduced:"still",still:"the 3D model stands still: no wave",
   budget:{place:2,cooldown_s:20,reading:false},
   unity:{trigger:"Wave",ik:"",layer:"Gestures (override, upper-body mask)"},
   used:[["Guide › The tour: its start","7.2"]]},
  {id:"think",name:"Think",kind:"gesture",family:"expression",rank:3,motion:"mascot",cue:"line",cost:"light",
   what:"Thinks while an answer comes (the 3D model's think clip).",
   o:{does:"clip",clip:"think",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:"same",reduced:"still",still:"the 3D model stands still at the clip's first pose",
   budget:{place:0,cooldown_s:0,reading:false},
   unity:{trigger:"Think",ik:"",layer:"Gestures (override, upper-body mask)"},
   used:[["Guide › Ask the mascot: while the answer comes","7.5"]]}];
/* the liveliness' gain (guideLife(): Fun is Lively, Expert follows the guide's own; _3.9 §6): Lively plays each record as it is; Calm
   scales its angles by size and its budget by often (fewer a place, a longer cooldown). Unity: the GuideConfig's gesture gain */
D.guide.gestureGain={size:0.6,often:0.5};
/* a gesture's record by its id, or null */
function gestureOf(id){var a=D.guide.gestures;for(var i=0;i<a.length;i++)if(a[i].id===id)return a[i];return null}
/* a family's record by its id */
function gestureFamily(id){return GESTURE_FAMILIES.filter(function(f){return f.id===id})[0]||null}
/* the gain for a liveliness: {size, often}, 1 and 1 for Lively */
function gestureGainFor(life){return life==="lively"?{size:1,often:1}:{size:D.guide.gestureGain.size,often:D.guide.gestureGain.often}}
/* a budget scaled by a gain: the most a place (0 stays no limit; at least 1) and the cooldown (divided by often) */
function gestureBudgetFor(g,gain){var b=g.budget;return{place:b.place?Math.max(1,Math.round(b.place*gain.often)):0,cooldown_s:gain.often?b.cooldown_s/gain.often:b.cooldown_s,reading:b.reading}}
