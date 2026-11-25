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
   The placement records (P8.1: edge, sit, hop) carry their own knobs: the edge lean's side-on turn (its back to the edge, facing in),
   the lean into the edge, where the face looks (face_deg from the front, toward the screen's middle) and the share of the
   figure kept in the phone (in_view); the sit's front arm and its clip (sit: leaned on the edge, the arms over it); the hop's lift
   over what lies between (lift_px), its crouch (a share of the height) and bend. A clip's record may carry still_t (the share of the
   clip held as its Reduce Motion pose: celebrate's landed pose, arms up; 0 = its first frame) and weight (how much of the clip plays
   over the rest pose: 1 whole, its Calm form smaller). A knob ending in _deg or _px, and weight, is a size the liveliness' gain scales
   (mascot/director.js).
   The audience's gain is the liveliness (guideLife(): Lively plays the record as it is; Calm by D.guide.gestureGain: smaller and rarer),
   never a copy per audience.
   Unity: AzuGesture ScriptableObjects in a GestureLibrary asset (the guide-config asset's list), read by AzuDirector (mascot/director.js);
   the clips are Animator triggers on an override layer with an upper-body mask, the poses LateUpdate bone rotations or Animation
   Rigging's Multi-Aim Constraint, clamped, on an additive layer. */
var GESTURE_FAMILIES=[{id:"placement",name:"Placement",who:"automatic: the placers pick it, never the author"},
  {id:"expression",name:"Expression",who:"the author (a step's Gesture row, a tip's gesture, a Secret line), the tour and Ask, and the visitor's own action (celebrate, shrug)"},
  {id:"attention",name:"Attention",who:"the insistence ladder: a Request step's rungs, at the audience's times (mascot/attention.js), never placed one by one"},
  {id:"idle",name:"Idle",who:"automatic: the director plays one now and then, Fun only, never while the visitor reads (mascot/idle.js)"}];
D.guide.gestures=[
  {id:"look",name:"Look at",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"The head turns toward what is told (the block the figure points at), a tip's target, or a thing the visitor taps (1.5 s); else it faces the visitor.",
   o:{does:"pose",clip:"",bone:"head",yaw_deg:30,pitch_deg:25,lean_deg:0,ease_s:0.18,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:{yaw_deg:20,pitch_deg:15},reduced:"still",still:"the head set toward the target at once and kept until the target changes: no easing, no follow",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"",ik:"Multi-Aim Constraint on the head bone (Animation Rigging), or its rotation in LateUpdate, clamped",layer:"Additive (look)"},
   used:[["Guide › The tour: the part being told","7.2"],["Guide › The mascot speaks up: a tip's target","7.4"]]},
  {id:"lean",name:"Lean",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"The body leans toward the same target as the head, a little (where the 3D does not draw, the still keeps its 2D lean beside a tip's target).",
   o:{does:"pose",clip:"",bone:"body",yaw_deg:0,pitch_deg:0,lean_deg:12,ease_s:0.25,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:{lean_deg:8},reduced:"still",still:"the body set at its lean at once and kept until the target changes",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"",ik:"the spine's rotation in LateUpdate (or a Multi-Aim on the spine at a low weight), clamped",layer:"Additive (look)"},
   used:[["Guide › The tour: the part being told","7.2"],["Guide › The mascot speaks up: a tip's target","7.4"]]},
  /* P8.1, the placers' own (never the author's): a new place each, chosen by cost by both placers (mascot/placement.js) */
  {id:"edge",name:"Lean on the edge",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"A place at each side of the phone: the figure partly past the screen's edge (its head and face in view), side on, its back to the edge, its bubble opening inward. Chosen where the places beside the target cover words or a marker, or leave the bubble no side.",
   o:{does:"pose",clip:"",bone:"root",root_yaw_deg:40,tilt_deg:10,lean_deg:6,face_deg:20,in_view:0.65,ease_s:0.3,travel:"edge",scale:1,sound:"",haptic:"",dur_s:0},
   calm:{tilt_deg:6,lean_deg:4},reduced:"still",still:"at the edge at once (no hop), the pose set at once, no easing",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"",ik:"the root's yaw and the spine's rotation in LateUpdate (AzuStance), the figure's RawImage placed partly past the screen, clipped by the screen's RectMask",layer:"Additive (stance)"},
   used:[["Guide › The mascot speaks up: a tip with no side free beside its target","7.4"],["Guide › The tour: no free height beside the told words","7.2"]]},
  {id:"sit",name:"Sit on a block's edge",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"A place on the top edge of the block being told: the body behind the block, the head and shoulders over its edge, the front arm in front of it; only at a point where the figure covers no words. The peek rises from the same place.",
   o:{does:"pose",clip:"sit",bone:"root",arm:"front",ease_s:0.25,travel:"sit",scale:1,sound:"",haptic:"",dur_s:0},
   calm:"same",reduced:"still",still:"shown on the edge at once: no rise",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"Sit (the clip: leaned on the edge, the arms over it)",ik:"two cameras with the same transform, culling masks MascotBack and MascotFront, two RenderTextures: the back one in an overflow-hidden element whose bottom is the block's visible surface, the front arm's after the card",layer:"Base (the two render layers)"},
   used:[["Guide › The tour: the told block's top edge","7.2"],["Guide › The mascot's moments: the peek","7.1"]]},
  {id:"hop",name:"Hop over a block",kind:"gesture",family:"placement",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"A change of side or place arcs over what lies between (the block, its words, its picture, a marker) instead of crossing it: crouch, air, land.",
   o:{does:"pose",clip:"",bone:"body",lift_px:18,crouch:0.07,bend_deg:16,lean_deg:8,ease_s:0.05,travel:"hop over",scale:1,sound:"",haptic:"",dur_s:0.7},
   calm:{lift_px:6,bend_deg:10},reduced:"still",still:"a fade out and in at the new place: no arc, no crouch",
   budget:{place:0,cooldown_s:0,reading:true},
   unity:{trigger:"Hop (the Animator's crouch, air and land states)",ik:"the arc from code (a DOTween path or a coroutine on the mascot's element), its apex over what lies between",layer:"Base (locomotion)"},
   used:[["Guide › The tour: a change of side","7.2"],["Guide › The mascot speaks up: to its place beside a target","7.4"]]},
  {id:"point",name:"Point",kind:"gesture",family:"expression",rank:2,motion:"mascot",cue:"step",cost:"light",
   what:"Points at the part being told while it is told (the 3D model's point clip).",
   o:{does:"clip",clip:"point",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"none",scale:1,sound:"",haptic:"",dur_s:0},
   calm:"same",reduced:"still",still:"the 3D model stands still at the clip's first pose",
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
   used:[["Guide › Ask the mascot: while the answer comes","7.5"]]},
  /* P8.2, the new clips (keyed by proj_guides/mascote/3d/rig_meshy.py's add_clips, every model): asked after the visitor's own action
     (celebrate), with an answer Azu has not got (shrug), with a Secret line (whisper); an author may also place celebrate and shrug in a
     step's Gesture row or on a tip (mascot/expression.js) */
  {id:"celebrate",name:"Celebrate",kind:"gesture",family:"expression",rank:4,motion:"mascot",cue:"step",cost:"light",
   what:"One short hop with its arm up (both arms on the models whose arms are free of the coat but the soldier's halberd arm), 1.5 s, only after the visitor's own right answer or find.",
   o:{does:"clip",clip:"celebrate",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"hop",scale:1,sound:"",haptic:"",dur_s:1.5,still_t:0.7,weight:1},
   calm:{weight:0.6},reduced:"still",still:"the landed pose held, its arm up: no hop",
   budget:{place:0,cooldown_s:4,reading:false},
   unity:{trigger:"Celebrate",ik:"",layer:"Gestures (override, full body: its hop is the root's)"},
   used:[["Guide › The tour: the quiz, a right answer","7.3"],["Guide › The tour: Guess the year, a close guess","7.3"],["Guide › The tour: Find it, found","7.3"],["Guide › Ask the mascot: the treasure found","7.5"]]},
  {id:"shrug",name:"Shrug",kind:"gesture",family:"expression",rank:4,motion:"mascot",cue:"line",cost:"light",
   what:"Its arm out and its head tilted, 1.25 s: an answer it has not got, or nothing of what was asked here.",
   o:{does:"clip",clip:"shrug",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"none",scale:1,sound:"",haptic:"",dur_s:1.25,still_t:0.5,weight:1},
   calm:{weight:0.6},reduced:"still",still:"the shrug's middle pose held: no motion",
   budget:{place:0,cooldown_s:6,reading:false},
   unity:{trigger:"Shrug",ik:"",layer:"Gestures (override, upper-body mask)"},
   used:[["Guide › Ask the mascot: an answer not found","7.5"],["Guide › Ask the mascot: Ask about the view, nothing in view","7.5"]]},
  {id:"whisper",name:"Whisper",kind:"gesture",family:"expression",rank:4,motion:"mascot",cue:"line",cost:"light",
   what:"Leans in with its hand by its mouth while a Secret line is said (the Guide script's line kind: one a place).",
   o:{does:"clip",clip:"whisper",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0,travel:"none",scale:1,sound:"",haptic:"",dur_s:0,still_t:0.25,weight:1},
   calm:"same",reduced:"still",still:"leaned in, the hand by the mouth, held still",
   budget:{place:1,cooldown_s:0,reading:false},
   unity:{trigger:"Whisper",ik:"",layer:"Gestures (override, upper-body mask)"},
   used:[["Places › the POI › Guide script: a Secret line","3.3.8"]]},
  /* P8.3, the Attention family: the insistence ladder's rungs (mascot/attention.js plays them at the audience's times: D.guide.ladder),
     above every other gesture while the step waits (rank 5); each arrives with its own line, so it plays before the line is read */
  {id:"remind",name:"Remind",kind:"gesture",family:"attention",rank:5,motion:"mascot",cue:"step",cost:"light",
   what:"A Request's rung 1: the head turns to the visitor for a moment (look_s), then the arm points at the asked thing again.",
   o:{does:"clip",clip:"point",bone:"head",look_s:0.9,yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0.18,travel:"none",scale:1,sound:"",haptic:"",dur_s:2.4,still_t:1,weight:1},
   calm:"same",reduced:"still",still:"the head toward the visitor, then the point's pose, each set at once: no turn, no swing",
   budget:{place:0,cooldown_s:0,reading:false},
   unity:{trigger:"Point (again, after the look)",ik:"the head's Multi-Aim weight on the camera for look_s, then back to the asked thing",layer:"Gestures (override, upper-body mask) + Additive (look)"},
   used:[["Places › the POI › Guide script: a Request step's rung 1","3.3.8"],["Guide › The mascot › Asking the visitor: Remind","7.1"]]},
  {id:"closer",name:"Come closer",kind:"gesture",family:"attention",rank:5,motion:"mascot",cue:"step",cost:"light",
   what:"A Request's rung 2: leans toward the glass (the body bent toward the visitor) and grows a little (scale, at most 1.25), held until the next rung or a touch.",
   o:{does:"pose",clip:"",bone:"body",bend_deg:14,yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0.35,travel:"none",scale:1.2,sound:"",haptic:"",dur_s:0},
   calm:{bend_deg:8,scale:1.1},reduced:"still",still:"leaned to the glass at once: no growth",
   budget:{place:0,cooldown_s:0,reading:false},
   unity:{trigger:"",ik:"the spine's forward rotation in LateUpdate (AzuStance) and the figure's RawImage scale, both eased",layer:"Additive (stance)"},
   used:[["Places › the POI › Guide script: a Request step's rung 2","3.3.8"],["Guide › The mascot › Asking the visitor: Come closer","7.1"]]},
  {id:"knock",name:"Knock on the glass",kind:"gesture",family:"attention",rank:5,motion:"mascot",cue:"step",cost:"light",
   what:"A Request's rung 3, Fun only: comes to the glass (grows, at most 1.25) and knocks twice with its hand: a soft ripple on the glass at the hand and the haptic of App › Sound and haptics › The mascot knocks. Not the long press that knocks the mascot over (Tap on the mascot's fall, azFall).",
   o:{does:"clip",clip:"knock",bone:"",yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0.3,travel:"none",scale:1.2,sound:"",haptic:"knock",tap1:0.42,tap2:0.62,dur_s:1.6,still_t:0.42,weight:1},
   calm:{weight:0.6,scale:1.1},reduced:"still",still:"the hand on the glass held, and the haptic: no growth, no ripple's growth",
   budget:{place:0,cooldown_s:0,reading:false},
   unity:{trigger:"Knock",ik:"the figure's RawImage scale, eased; the ripple an Image scaled and faded at the hand; the haptic the platform's",layer:"Gestures (override, upper-body mask)"},
   used:[["Places › the POI › Guide script: a Request step's rung 3 (Fun)","3.3.8"],["Guide › The mascot › Asking the visitor: Knock","7.1"]]},
  /* P8.3, the Idle family (mascot/idle.js): rare and small, Fun only, never while the visitor reads or the voice plays, never in a
     place's first seconds; procedural (the root and the head, as the look-at is); the lowest rank: anything else replaces it */
  {id:"shift",name:"Weight shift",kind:"gesture",family:"idle",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"Now and then, Fun only: shifts its weight onto one foot and back (the root tips a little and dips, then settles).",
   o:{does:"pose",clip:"",bone:"root",tilt_deg:5,drop:0.012,yaw_deg:0,pitch_deg:0,lean_deg:0,ease_s:0.4,travel:"none",scale:1,sound:"",haptic:"",dur_s:2.4},
   calm:"same",reduced:"still",still:"none: no idle variety under Reduce Motion",
   budget:{place:2,cooldown_s:45,reading:false},
   unity:{trigger:"",ik:"the root's roll and dip in LateUpdate (AzuStance), eased in and out",layer:"Additive (stance)"},
   used:[["Guide › The mascot: the idle variety (automatic)","7.1"]]},
  {id:"around",name:"Look around",kind:"gesture",family:"idle",rank:0,motion:"mascot",cue:"step",cost:"none",
   what:"Now and then, Fun only: looks to one side, then the other, then back at the visitor.",
   o:{does:"pose",clip:"",bone:"head",yaw_deg:32,pitch_deg:6,lean_deg:0,ease_s:0.45,travel:"none",scale:1,sound:"",haptic:"",dur_s:3},
   calm:"same",reduced:"still",still:"none: no idle variety under Reduce Motion",
   budget:{place:2,cooldown_s:45,reading:false},
   unity:{trigger:"",ik:"the head's Multi-Aim target moved left, right and back (or its LateUpdate rotation), clamped",layer:"Additive (look)"},
   used:[["Guide › The mascot: the idle variety (automatic)","7.1"]]}];
/* the liveliness' gain (guideLife(): Fun is Lively, Expert follows the guide's own; _3.9 §6): Lively plays each record as it is; Calm
   scales its angles by size and its budget by often (fewer a place, a longer cooldown). Unity: the GuideConfig's gesture gain */
D.guide.gestureGain={size:0.6,often:0.5};
/* the Expression family's size while one plays (call 102 b; mascot/expression.js's expGrowOf): the figure grows to scale (1.25: 64 to
   80 px) over the gesture's start (ease_s) and back after its end, about its feet; Calm (the motion level Calm or the mascot Calm for the
   audience) to calm; never under Reduce Motion; not where the grown figure would cover words. Unity: GuideConfig.expressionGrow */
D.guide.gestureGrow={scale:1.25,calm:1.1,ease_s:0.3};
/* a gesture's record by its id, or null */
function gestureOf(id){var a=D.guide.gestures;for(var i=0;i<a.length;i++)if(a[i].id===id)return a[i];return null}
/* a family's record by its id */
function gestureFamily(id){return GESTURE_FAMILIES.filter(function(f){return f.id===id})[0]||null}
/* the gain for a liveliness: {size, often}, 1 and 1 for Lively */
function gestureGainFor(life){return life==="lively"?{size:1,often:1}:{size:D.guide.gestureGain.size,often:D.guide.gestureGain.often}}
/* a budget scaled by a gain: the most a place (0 stays no limit; at least 1) and the cooldown (divided by often) */
function gestureBudgetFor(g,gain){var b=g.budget;return{place:b.place?Math.max(1,Math.round(b.place*gain.often)):0,cooldown_s:gain.often?b.cooldown_s/gain.often:b.cooldown_s,reading:b.reading}}
