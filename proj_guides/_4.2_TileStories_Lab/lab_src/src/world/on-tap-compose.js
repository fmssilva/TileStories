/* On tap's composer (round L2b; R3 On tap §0, §6; the developer, 2026-12-01: "the R3 defaults, every good option composable"): the float a
   tap opens is built from independent parts, each picked from its own registry, and a Recipe sets every part in one tap.
   - TAP_PARTS: one registry per part (Body, Layers, Body colour, Picture, Buttons place, Button look, Line, Line route, Marker with a
     model or region, Sub-buttons open, Lift, Facing, Entrance, Idle motion); each option a Def {key, name, unity (its Unity path), cost
     (EFFECT_COSTS), needs, uses (a body: the parts it draws)}. needs are data on the dependent option: {part, in | not} on a part resolved
     before it, {any: [needs]}, {env, min} (the phone's width: it yields) or {env, eq} (the look: it greys); Body is first and has none.
   - TAP_RECIPES: twelve records, each a full set of parts and its focus on the place (ring, spotlight, pulse, none); a new recipe is one
     record. Premium's default Fan-out (round L3c: one piece, the picture bleeding to its edges, the words on a ramp of the picture's own
     tone, the row on the same surface), Playful's Balloon bunch (round L3c: held like a bunch under the main balloon, Media's kinds blooming
     round the Media balloon). W's six On-tap looks merged in (round L2c, addendum 2): Minimal, Sheet with
     tiles and Card only became recipes (the last two on two new Body options, Sheet and Card only); Radial is Panel + ring (the buttons
     round the marker), Floating panels is Fan-out (plates at depths), the Immersive card is the composer itself (every recipe).
   - tapComposeResolve(recipe, over, env) (pure; Unity OnTapComposeRule): the parts in TAP_PART_ORDER, Body first, each the override,
     else the recipe's. An option whose needs fail is greyed in the Editor with its reason (tapOptionWhy) and never picked; only a Body or
     Recipe change moves other parts (tapCascade, the changes named); data from outside a pick (the phone's width, a place's marker) yields
     in the dependent part, named. Never a throw, never a silent change.
   - Data: D.app.onTap.recipe (a design cell per Style x Mode) and D.app.onTap.compose.<part> (a design cell each: "recipe", or an
     option: an overridden part); a level's and a place's own recipe (Marker Config › 2.2 › a level's On tap, Places › the place: l.tap,
     p.world.tap, "" = the app's), the place's over its level's over the app's; a place's Marker with a model (p.world.tapMarker).
   - TAP_DECL: the code declarations the Editor shows as passive rows (the hinge, the line's widths, the ring and the joint, the idle's caps).
   The drawing (tcp*: the bodies, pictures, buttons, layers, sub-buttons, the line and its route, the arc) is world/on-tap.js tapPaint's,
   for every recipe: Sheet draws the docked card with the buttons as tiles, Card only opens the card at Half (no float).
   Unity (M3, _6.9): OnTapComposeRule + the registries (plain C#, EditMode-tested exhaustively), OnTapView (World Space UI Toolkit),
   OnTapLine (LineRenderer: halo, core, the x-ray pass), OnTapArcRule, OnTapFacingRule (the hinge), the idle through EffectDirector. */

/* ----- the code declarations (R3 §2-§3; passive rows on 2.7): pt on the phone at the default zoom ----- */
var TAP_DECL={hinge_deg:30,line_pt:{straight:3,string:3,spring:2.5,rod:4,post:11,pencil:3},halo_pt:2,ring_pt:24,ring_show_pt:54,ring_dot_pt:6,joint_pt:9,
  xray_dash_pt:5,xray_alpha:0.75,elbow_pt:16,idle_max_pt:4,idle_max_deg:3,idle_hold_s:1,
  /* the bunch (round L3b): a small balloon's gap to the body, its seeded sizes (a share of --ts-ontap-mini, one per slot, stable), where
     each tie meets the main string (pt from the body's tie), the free arcs either side of a balloon's main string (deg, 0 = right, 90 = down), the picture balloon's angle (a panel's hang in a row under it) */
  /* the Lift part: lifted this far (cm on the real wall, capped), a layered piece at its share of it (the picture, the words, the buttons) */
  lift_cm:10,lift_max_cm:12,layer_k:{pic:0.35,words:0.65,btns:1},
  /* round V2: a balloon's words stay above this share of its height (its outline narrows under it; Unity: the 9-slice's safe rect) */
  balloon_band:0.79,
  scrim:{min:0.2,max:0.9,step:0.05,target:4.8},
  /* round L3c: the bleed's ramp per Mode (light: a paper tone of the picture under dark words; dark: the picture's own deep tone under light
     words), each tone's luminance (the picture's lightest / darkest quarter under the words, brought to it), the ramp's start (a share of
     the clear picture above the words), what it adds under the words to the foot, and its eased steps */
  ramp:{light:"paper",dark:"deep",paper_lum:0.82,deep_lum:0.022,start:0.42,foot:0.12,steps:8,min_clear_pt:40},
  /* round L3c, a balloon's bunch held like a bunch: every small balloon's string meets the main string at one point, hand_pt under the
     balloon's tie (tie_h its height); the small balloons fan up from it, step_deg apart (never wider than spread_deg either side), the
     inner ones len_pt[0] from it and the outer len_pt[1], so they sit under the main balloon, tucked behind its foot; the picture balloon
     behind its shoulder (pic_at: shares of the balloon's box). Media's kinds bloom from the Media balloon on an arc of r_pt onto the free
     side (from_deg to to_deg, 0 = outward, 90 = down), the first lowest */
  bunch:{gap_pt:6,sizes:[1.12,0.96,1.04,0.94,1],tie_pt:[16,26,34,22,30],tie_h:9,hand_pt:98,step_deg:40,spread_deg:60,len_pt:[78,96],pic_at:[0.93,0.04],kinds:{r_pt:104,from_deg:-45,to_deg:76},
    /* round L3e: on a landscape band the bunch is held beside the balloon (hand_pt times land_k) and its kinds bloom farther out, on the
       free side (land_r_k, land_from / land_to), past the column */
    land_k:0.6,land_r_k:1.3,land_from_deg:-85,land_to_deg:10,
    /* round L3e: at text L and XL (larger balloons) the kinds bloom up and out (big_from / big_to), clear of the marker and its name */
    big_from_deg:-105,big_to_deg:15},
  /* round L3e: a band shorter than this (pt) is a landscape band: Fan-out lays its picture left of its words, the bunch stands beside its
     marker (Unity: OnTapSpotRule's band, ScreenFormatRule's landscape) */
  land_pt:330};
/* the bunch's reach on this band: shorter on a landscape band */
function tcpBunchK(){return ui.tap&&ui.tap.land?TAP_DECL.bunch.land_k:1}

/* ----- the registries: one per part, in the order they resolve (a part's needs read only the parts before it). Body is first and has
   no needs: a dependent option that cannot work with the parts before it is greyed with its reason (the Editor) and never picked; the
   body never yields (round L3b, the developer's review 2026-12-02). A body names the parts it draws (uses); the others are not used ----- */
var TAP_PART_ORDER=["body","layers","tint","picture","place","look","line","route","marker","sub","lift","facing","entrance","idle"];
var TAP_FLOATS=["plaque","bubble","card","lectern","balloon","signpost","note"];
var TAP_PLATES={part:"body",in:["plaque","bubble","card"],why:"needs a Plaque, Bubble or Card body (flat plates)"};
var TAP_NOT_BALLOON={part:"body",not:["balloon"],why:"a balloon holds only its words"};
var TAP_HAS_BODY={part:"body",not:["none"],why:"needs a body"};
var TAP_ALL_USES=TAP_PART_ORDER.filter(function(k){return k!=="body"});
var TAP_PARTS={
  body:{name:"Body",help:"What holds the words and the buttons. The first row: every other part follows it, never the other way round.",opts:[
    {key:"plaque",name:"Plaque (shadow box)",unity:"PanelView solid + a gold hairline; the picture a quad 1.6 cm behind its window",cost:"light",uses:TAP_ALL_USES},
    {key:"bubble",name:"Bubble",unity:"RoughFrame (Playful) or PanelView's large radius, its tail toward the marker",cost:"light",uses:TAP_ALL_USES},
    {key:"card",name:"Card",unity:"CardView (layout tag)",cost:"light",uses:TAP_ALL_USES},
    {key:"lectern",name:"Lectern",unity:"PanelView on a brass rod, leaning 9 deg toward the phone",cost:"light",uses:TAP_ALL_USES},
    {key:"balloon",name:"Balloon",unity:"a balloon sprite (tinted, its highlight), the words in its widest band",cost:"medium",uses:TAP_ALL_USES},
    {key:"signpost",name:"Signpost",unity:"a plank sprite (9-slice) with two nails, on its post",cost:"light",uses:TAP_ALL_USES},
    {key:"note",name:"Pinned note",unity:"a paper sprite and two tape sprites (dark: a chalk slate in a frame)",cost:"light",uses:TAP_ALL_USES},
    {key:"none",name:"None (buttons only)",unity:"no panel: the buttons alone round the marker",cost:"none",uses:["place","look","marker","sub"],unused:"the buttons stand alone round the marker"},
    {key:"sheet",name:"Sheet with tiles",unity:"the docked card at the screen's foot (CardView summary), the buttons as tiles under it (W's Sheet with tiles)",cost:"light",uses:[],unused:"the sheet draws its own card and tiles at the foot"},
    {key:"cardonly",name:"Card only",unity:"no float: the tap opens the place's card at Half (W's Card only)",cost:"none",uses:[],unused:"the tap opens the card itself"}]},
  layers:{name:"Layers",help:"How many planes the panel is: one; Fan-out, one piece on three planes (the picture, the words, the row of buttons on the same surface in front) that arrive one after another from the marker; or four plates floating at depths (Constellation: only where the screen is 600 pt wide).",opts:[
    {key:"single",name:"Single",unity:"one World Space UIDocument (OnTapView)",cost:"light"},
    {key:"fan",name:"Fan-out",unity:"one piece on three World Space UIDocuments (the picture, the words, the row on the card's foot) at 1, 3.4 and 5.8 cm, arriving from the marker one after another",cost:"medium",needs:[TAP_PLATES]},
    {key:"constellation",name:"Constellation",unity:"four UIDocuments at depths, laid out for the screen's width",cost:"heavy",needs:[TAP_PLATES,{env:"width",min:600,why:"needs a tablet or a turned phone, 600 pt wide"}]}]},
  tint:{name:"Body colour",help:"The body's ground: the look's own, or a role's colour (the kit's role tokens: Story sky, Guide sun, Save coral, Media mint, Play grape), its words in the role's ink (4.5:1). Only where the look tells the roles apart (Button colours: Soft by role).",opts:[
    {key:"look",name:"The look's",unity:"the body's own face token (--ts-ontap-face, the balloon's)",cost:"none"}].concat(["story","guide","save","media","play"].map(function(r){return{key:r,name:{story:"Story (sky)",guide:"Guide (sun)",save:"Save (coral)",media:"Media (mint)",play:"Play (grape)"}[r],
      unity:"the body's tint the role's token --ts-role-"+r+" (its ink --ts-role-"+r+"-ink): a USS class on OnTapView / the balloon sprite's tint",cost:"none",
      needs:[{part:"body",in:["balloon","bubble","card"],why:"only a Balloon, Bubble or Card takes a colour"},{env:"roles",eq:true,why:"the look draws every role alike (Button colours: Accent)"}]}}))},
  picture:{name:"Picture",help:"The place's picture: on the body, or as a piece of its own beside it. It always covers its frame (cover, centred on the place).",opts:[
    {key:"arch",name:"Arch window (recessed)",unity:"TsMaskedImage (_Motif arch) on a quad 1.6 cm behind the panel: it shifts as the phone moves",cost:"light",needs:[TAP_NOT_BALLOON]},
    {key:"bleed",name:"Bleed with scrim",unity:"TsMaskedImage under the words (_ScrimStart, _ScrimAlpha, _ScrimTint), its ramp a 1 x 64 texture in the picture's own tone (OnTapScrimRule at import: paper under dark words in the light Mode, deep under light words in the dark)",cost:"light",needs:[{part:"body",in:["plaque","bubble","card","lectern"],why:"the picture bleeds only under a panel (Plaque, Bubble, Card, Lectern)"}]},
    {key:"round",name:"Round portrait",unity:"TsMaskedImage, a circle with its outline",cost:"light",needs:[TAP_NOT_BALLOON]},
    {key:"strip",name:"Top strip",unity:"TsMaskedImage, a band at the panel's top",cost:"light",needs:[TAP_NOT_BALLOON]},
    {key:"piece",name:"Picture piece",unity:"a piece of its own: on a balloon one more balloon (TsMaskedImage circle) tied onto the main string, beside a panel a floating plate (OnTapView piece)",cost:"light"},
    {key:"none",name:"None",unity:"no picture: the words alone",cost:"none"}]},
  place:{name:"Buttons place",help:"Where the buttons stand.",opts:[
    {key:"inbody",name:"In the body (one row)",unity:"the row inside OnTapView",cost:"light",needs:[TAP_HAS_BODY]},
    {key:"arc",name:"Arc round the marker",unity:"OnTapArcRule: discs on an arc round the marker, facing the phone",cost:"light"},
    {key:"beside",name:"Floating beside the body",unity:"a column UIDocument beside the panel",cost:"light",needs:[TAP_HAS_BODY]},
    {key:"strings",name:"On strings (balloons)",unity:"each button a small UIDocument tied by a LineRenderer to the main string (OnTapBunchRule)",cost:"medium",needs:[TAP_HAS_BODY]}]},
  look:{name:"Button look",help:"How each button is drawn.",opts:[
    {key:"pill",name:"Pill + glass discs",unity:"ButtonView (the main pill) + IconButtonView discs",cost:"light"},
    {key:"roles",name:"Role discs with lips",unity:"IconButtonView in its role's colour, with its lip",cost:"light"},
    {key:"minis",name:"Mini balloons",unity:"balloon sprites in the role colours, a label pill under each",cost:"light",needs:[{part:"place",not:["inbody"],why:"mini balloons need room to float (not in the body)"}]},
    {key:"chips",name:"Chips",unity:"ChipView rows, 44 pt tall",cost:"light",needs:[{part:"place",not:["arc"],why:"the arc round the marker draws discs"},{part:"place",not:["strings"],why:"chips are too wide to hang on strings"}]}]},
  line:{name:"Line",help:"What ties the panel to its marker.",opts:[
    {key:"straight",name:"Straight",unity:"LineRenderer, a three-band texture (halo, core, halo), alignment TransformZ",cost:"light"},
    {key:"string",name:"String",unity:"LineRenderer of 24 points: a soft S-curve",cost:"light"},
    {key:"spring",name:"Spring",unity:"LineRenderer coil (about 100 points, rebuilt on a change only)",cost:"light"},
    {key:"rod",name:"Rod (brass)",unity:"LineRenderer with the brass ramp",cost:"light"},
    {key:"post",name:"Post (wood)",unity:"LineRenderer 11 pt wide, the wood ramp",cost:"light"},
    {key:"pencil",name:"Pencil",unity:"LineRenderer with a tiled dash texture",cost:"light"},
    {key:"none",name:"None",unity:"no line",cost:"none",needs:[{part:"place",not:["strings"],why:"the buttons on strings tie onto the line"}]}]},
  route:{name:"Line route",help:"How the line passes a model standing on the place.",opts:[
    {key:"around",name:"Around the model",unity:"OnTapRouteRule: an elbow (16 pt) or an S-curve on the free side",cost:"light",needs:[{part:"line",not:["none"],why:"no line to route"},{part:"line",not:["rod","post"],why:"a rod or a post runs straight"}]},
    {key:"direct",name:"Direct (x-ray)",unity:"the line's ZTest LEqual pass hidden by the model, a ZTest Greater pass of dashes",cost:"light",needs:[{part:"line",not:["none"],why:"no line to route"}]}]},
  marker:{name:"Marker with a model or region",help:"The place's marker while On tap is open, when the place has a model or a region (the model or region itself is then the tap target). Shown, it takes its selected state.",opts:[
    {key:"show",name:"Show",unity:"the marker in its selected state",cost:"light"},
    {key:"dot",name:"Small dot",unity:"a 14 pt dot inside the line's 24 pt ring",cost:"none"},
    {key:"hide",name:"Hide",unity:"only the line's ring while On tap is open",cost:"none",needs:[{part:"place",not:["arc"],why:"the arc stands round the marker"}]}]},
  sub:{name:"Sub-buttons open",help:"How Media opens its kinds (Then & now, Gallery, 3D, 360).",opts:[
    {key:"inline",name:"Inline swap",unity:"the body's line and row become a 2 x 2 grid and Back, in place",cost:"light",needs:[TAP_HAS_BODY,{part:"body",not:["balloon"],why:"a balloon holds only its words (no grid in it)"}]},
    {key:"arcfan",name:"Arc fan",unity:"four small cards fanned out of Media",cost:"light",needs:[TAP_HAS_BODY]},
    {key:"ringturn",name:"Ring turn",unity:"the kinds take the arc's slots, the close on the marker",cost:"light",needs:[{part:"place",in:["arc"],why:"needs the buttons round the marker (Arc)"}]},
    {key:"floatup",name:"Float up",unity:"four small balloons rise over the body; with the buttons on strings they bloom round the Media balloon on an arc over free wall (OnTapBunchRule)",cost:"light",needs:[TAP_HAS_BODY]}]},
  lift:{name:"Lift",help:"How far the panel stands off the wall: flat on it; lifted in front (TAP_DECL.lift_cm, capped); or layered, each piece its own plane at its own depth (the picture behind, the words, the buttons in front), so they part as the phone moves (real parallax: the camera's own projection).",opts:[
    {key:"flat",name:"Flat on the wall",unity:"the panel's plane at z 0",cost:"none"},
    {key:"lifted",name:"Lifted in front",unity:"the panel's World Space UIDocument at z = TAP_DECL.lift_cm (capped), a ContactShadow quad at z 0, the line's end at the panel's z",cost:"light"},
    {key:"layered",name:"Layered pieces",unity:"each piece its own World Space UIDocument at its depth (TAP_DECL.layer_k of the lift), the AR camera's parallax; the line a world-space LineRenderer to the piece it meets",cost:"medium",
      needs:[{any:[{part:"layers",not:["single"]},{part:"place",in:["beside","strings"]},{part:"picture",in:["piece"]}],why:"needs pieces apart: Fan-out or Constellation, buttons beside or on strings, or a picture piece"}]}]},
  facing:{name:"Facing",help:"Wall: the panel lies on the wall beside the place and stays there as the phone moves; past 30 deg it hinges on its near edge toward the phone. Phone: it always faces the screen.",opts:[
    {key:"wall",name:"Wall (sticky, hinge past 30 deg)",unity:"OnTapFacingRule: on the wall's plane; past the hinge angle it turns on its near edge",cost:"light"},
    {key:"phone",name:"Phone",unity:"the panel's transform turned to the camera",cost:"light"}]},
  entrance:{name:"Entrance",help:"How the panel arrives, after the line draws (Reduce Motion: a fade).",opts:[
    {key:"grow",name:"Grow from the line's end",unity:"UiMotion Grow at the joint's pivot",cost:"light"},
    {key:"inflate",name:"Inflate",unity:"scale 0.08 to 1 with an overshoot, from its knot",cost:"light"},
    {key:"pop",name:"Pop",unity:"UiMotion Pop",cost:"light"},
    {key:"swing",name:"Swing",unity:"rotate -14 deg to 0, elastic, from its top",cost:"light"},
    {key:"slap",name:"Slap",unity:"scale 1.25 to 1 and rotate -9 deg to 0",cost:"light"},
    {key:"fly",name:"Fly from the marker",unity:"translate from the marker, scale 0.3 to 1",cost:"light"}]},
  idle:{name:"Idle motion",help:"A small loop while the panel is open, through the effects (one of the at most 3 loops in view): every point moves at most 4 pt and 3 deg; Calm halves it, Reduce Motion keeps it still; it pauses while a finger is down and 1 s after.",opts:[
    {key:"none",name:"None",unity:"no loop",cost:"none"},
    {key:"bob",name:"Bob",unity:"EffectDirector loop (look idle_bob): a translate of at most 4 pt",cost:"light"},
    {key:"sway",name:"Sway",unity:"EffectDirector loop (look idle_sway): a turn about its centre, every point at most 4 pt",cost:"light"}]}};

/* ----- the recipes: one pick sets every part (data: a new recipe is one record) ----- */
var TAP_RECIPES=[
  {key:"plaque",name:"Plaque",focus:"spotlight",parts:{layers:"single",body:"plaque",picture:"arch",place:"inbody",look:"pill",line:"straight",route:"around",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"grow",idle:"none"}},
  {key:"balloon",name:"Balloon bunch",focus:"none",parts:{layers:"single",body:"balloon",picture:"piece",place:"strings",look:"minis",line:"string",route:"around",tint:"look",marker:"show",sub:"floatup",lift:"flat",facing:"wall",entrance:"inflate",idle:"bob"}},
  {key:"bubble",name:"Bubble",focus:"ring",parts:{layers:"single",body:"bubble",picture:"none",place:"inbody",look:"roles",line:"string",route:"around",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"pop",idle:"none"}},
  {key:"fan",name:"Fan-out (Floating panels)",focus:"pulse",parts:{layers:"fan",body:"card",picture:"bleed",place:"inbody",look:"pill",line:"string",route:"around",tint:"look",marker:"show",sub:"inline",lift:"layered",facing:"wall",entrance:"fly",idle:"none"}},
  {key:"ring",name:"Panel + ring (Radial)",focus:"ring",parts:{layers:"single",body:"card",picture:"round",place:"arc",look:"roles",line:"straight",route:"around",tint:"look",marker:"show",sub:"ringturn",lift:"flat",facing:"wall",entrance:"pop",idle:"none"}},
  {key:"constellation",name:"Constellation",focus:"pulse",parts:{layers:"constellation",body:"card",picture:"strip",place:"inbody",look:"chips",line:"straight",route:"around",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"fly",idle:"none"}},
  {key:"signpost",name:"Signpost",focus:"none",parts:{layers:"single",body:"signpost",picture:"none",place:"inbody",look:"roles",line:"post",route:"direct",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"swing",idle:"sway"}},
  {key:"note",name:"Pinned note",focus:"none",parts:{layers:"single",body:"note",picture:"none",place:"inbody",look:"roles",line:"pencil",route:"around",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"slap",idle:"none"}},
  {key:"lectern",name:"Lectern",focus:"none",parts:{layers:"single",body:"lectern",picture:"strip",place:"inbody",look:"pill",line:"rod",route:"direct",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"grow",idle:"none"}},
  /* W's looks, merged (round L2c): Minimal (a small card, chips), Sheet with tiles, Card only */
  {key:"minimal",name:"Minimal",focus:"ring",parts:{layers:"single",body:"card",picture:"none",place:"inbody",look:"chips",line:"straight",route:"around",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"wall",entrance:"pop",idle:"none"}},
  {key:"sheet",name:"Sheet with tiles",focus:"ring",parts:{layers:"single",body:"sheet",picture:"strip",place:"inbody",look:"roles",line:"none",route:"direct",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"phone",entrance:"pop",idle:"none"}},
  {key:"cardonly",name:"Card only",focus:"ring",parts:{layers:"single",body:"cardonly",picture:"none",place:"inbody",look:"pill",line:"none",route:"direct",tint:"look",marker:"show",sub:"inline",lift:"flat",facing:"phone",entrance:"pop",idle:"none"}}];
/* each Style's default recipe (R3 §0; round L3b: Premium opens Fan-out, Plaque stays a recipe) */
var TAP_STYLE_RECIPE={glass:"fan",balloons:"balloon"};

/* ----- the resolver (pure; Unity OnTapComposeRule) ----- */
function tapRecipe(key){return TAP_RECIPES.filter(function(r){return r.key===key})[0]||null}
function tapDef(part,key){var P=TAP_PARTS[part];return P&&P.opts.filter(function(o){return o.key===key})[0]||null}
// One need met on the plan so far and the phone ({part, in | not}, {env, min} or {any: [needs]})
function tapNeedOk(n,plan,env){if(n.any)return n.any.some(function(m){return tapNeedOk(m,plan,env)});if(n.env){if(n.eq!=null)return env[n.env]==null||env[n.env]===n.eq;return n.min==null||+env[n.env]>=n.min}
  var v=plan[n.part];return!(n.not&&n.not.indexOf(v)>=0||n.in&&n.in.indexOf(v)<0)}
// The first need of a Def that fails (null: every need met); noEnv: the phone's width ignored (a pick's own check: it yields on its own)
function tapNeedFail(d,plan,env,noEnv){var ns=d&&d.needs||[];for(var i=0;i<ns.length;i++){var n=ns[i];if(noEnv&&n.env&&n.min!=null)continue;if(!tapNeedOk(n,plan,env||{}))return n}return null}
// Does the plan's body draw this part
function tapUses(plan,part){if(part==="body")return true;var b=tapDef("body",plan.body);return!b||!b.uses||b.uses.indexOf(part)>=0}
// The plan: recipe (a key; unknown: the first), over {part: key}, env {width}. Each part the override, else the recipe's; a part the body
// does not draw keeps the recipe's and is listed unused; a part none of whose options can work is unused too. A value whose needs fail
// (data from outside a pick: the phone's width, a place's or a level's marker) yields: the recipe's when it works, else the part's first
// that works, and the warning names it. Returns {recipe, plan, warns: [{part, want, got, text}], unused: [part]}
function tapComposeResolve(recipe,over,env){var R=tapRecipe(recipe)||TAP_RECIPES[0],plan={},warns=[],unused=[];over=over||{};env=env||{};
  TAP_PART_ORDER.forEach(function(part){var P=TAP_PARTS[part],want=over[part]&&over[part]!=="recipe"?over[part]:R.parts[part];
    if(!tapDef(part,want)){warns.push({part:part,want:want,got:R.parts[part],text:P.name+": no option "+want+": using the recipe's "+tapDef(part,R.parts[part]).name});want=R.parts[part]}
    if(!tapUses(plan,part)){plan[part]=R.parts[part];unused.push(part);return}
    var f=tapNeedFail(tapDef(part,want),plan,env);if(!f){plan[part]=want;return}
    var ok=P.opts.filter(function(o){return!tapNeedFail(o,plan,env)});if(!ok.length){plan[part]=want;unused.push(part);return}
    var got=!tapNeedFail(tapDef(part,R.parts[part]),plan,env)?R.parts[part]:ok[0].key;plan[part]=got;
    warns.push({part:part,want:want,got:got,text:tapDef(part,want).name+" ("+f.why+"): using "+tapDef(part,got).name})});
  return{recipe:R.key,plan:plan,warns:warns,unused:unused}}
// Why an option cannot be picked on a plan (its first failed need's reason, the phone's needs ignored: they yield on their own), "" when it can
function tapOptionWhy(part,key,plan,env){var f=tapNeedFail(tapDef(part,key),plan,env||{},true);return f?f.why:""}
// The body or the recipe changed (the only picks that may change other parts): each override that no longer works goes back to the
// recipe's (or to the part's first option that works when the recipe's does not). Returns {over, changes: [{part, from, to}]}
function tapCascade(recipe,over,env){var R=tapRecipe(recipe)||TAP_RECIPES[0],plan={},o2={},ch=[];over=over||{};env=env||{};
  TAP_PART_ORDER.forEach(function(part){var P=TAP_PARTS[part],own=over[part]&&over[part]!=="recipe"&&tapDef(part,over[part])?over[part]:null,want=own||R.parts[part];if(own)o2[part]=own;
    if(!tapUses(plan,part)||!tapNeedFail(tapDef(part,want),plan,env,true)){plan[part]=want;return}
    var ok=P.opts.filter(function(o){return!tapNeedFail(o,plan,env,true)});if(!ok.length){plan[part]=want;return}
    var rOk=!tapNeedFail(tapDef(part,R.parts[part]),plan,env,true),to=rOk?R.parts[part]:ok[0].key;plan[part]=to;
    if(rOk)delete o2[part];else o2[part]=to;ch.push({part:part,from:want,to:to})});
  return{over:o2,changes:ch}}

/* ----- the data: the recipe and each part's override, design cells per Style x Mode ----- */
scopeDeclare("D.app.onTap.recipe","design",function(c){return TAP_STYLE_RECIPE[themeStyleOf(c.theme)]||"plaque"});
D.app.onTap.recipe=scopeFull("D.app.onTap.recipe",function(c){return TAP_STYLE_RECIPE[themeStyleOf(c.theme)]||"plaque"});
D.app.onTap.compose={};
TAP_PART_ORDER.forEach(function(k){scopeDeclare("D.app.onTap.compose."+k,"design","recipe");D.app.onTap.compose[k]=scopeFull("D.app.onTap.compose."+k,"recipe")});
// A place's model on the wall (flat px box) and its region, the two that make the Marker part apply
function tapModelBox(p){var m=modelWallBoxes().filter(function(x){return x.id==="m3d:"+p.id})[0];return m?tapFlatBox({x0:m.box.x,y0:m.box.y,x1:m.box.x+m.box.w,y1:m.box.y+m.box.h}):null}
function tapHasRegion(p){return placePresence(p)!=="point"&&!!placeBox(p)}
// The overrides now (ctx: the options; the place's own marker pick wins over the wall's cell)
function tapOver(p,ctx){var o={};TAP_PART_ORDER.forEach(function(k){var v=pv("D.app.onTap.compose."+k,ctx);if(v&&v!=="recipe")o[k]=v});var m=p&&p.world&&p.world.tapMarker;if(m)o.marker=m;return o}
// A place's recipe: its own pick, else its level's, else the app's cell (Style x Mode)
function tapRecipeOf(p,ctx){var own=p&&p.world&&p.world.tap,lv=(p&&placeLevel(p)||{}).tap;return tapRecipe(own)?own:tapRecipe(lv)?lv:pv("D.app.onTap.recipe",ctx)}
// The plan for a place on this phone now
function tapPlanFor(p,ctx){return tapComposeResolve(tapRecipeOf(p,ctx),tapOver(p,ctx),tapEnv())}
// The phone now: its width (pt) and whether its look draws the roles apart (Button colours: Soft by role)
function tapEnv(){return{width:ph.offsetWidth,roles:themeVar("--ts-role-story")!==themeVar("--ts-role-guide")}}

/* ----- the drawing's pieces (world/on-tap.js tapPaint places them) ----- */
// The float's classes for a plan (its body, picture, place, look, layers, entrance; open: Media's kinds showing)
function tcpClass(plan,open){return(ui.tap&&ui.tap.land?" tcp--land":"")+" tcp tcp--b-"+plan.body+" tcp--t-"+plan.tint+" tcp--lift-"+plan.lift+" tcp--p-"+plan.picture+" tcp--pl-"+plan.place+" tcp--lk-"+plan.look+" tcp--ly-"+plan.layers+" tcp--e-"+plan.entrance+" tcp--sub-"+plan.sub+(plan.picture==="bleed"?" tcp--ramp-"+tcpRamp():"")+(open?" tcp--open":"")}
// The bleed's ramp now: paper (dark words on the picture's light tone) or deep (light words on its dark tone), by the Mode (TAP_DECL.ramp)
function tcpRamp(){return TAP_DECL.ramp[themeMode()]||"deep"}
// One button in the plan's look (b {a, icon, word, slot, media}; i its place; over: on a picture; small: a sub-button)
function tcpBtn(p,b,i,plan,o){o=o||{};var sv=b.a==="save",on=sv&&favOn(p.id),w=on?"tap_saved":b.word,md=b.a==="media"&&b.media,open=md&&ui.tap&&ui.tap.media,
    at=' data-tapact="'+b.a+'"'+(sv?' aria-pressed="'+on+'"':"")+(md?' aria-expanded="'+!!open+'"':""),role=actionRole(b.a)||"story",ic=open&&plan.sub!=="inline"?"close":b.icon,lk=o.look||plan.look,h;
  /* open (round L3b): Media while its sub-buttons show, in every Button look (the kit's open state; the minis and kinds On tap's own) */
  if(lk==="minis")h='<button type="button" class="tcp-mini tcp-mini--'+role+(o.small?" tcp-mini--s":"")+(b.a==="card"?" tcp-mini--main":"")+(open?" tcp-mini--open":"")+' tap-b"'+at+' aria-label="'+esc(TXT(w))+'"><span class="tcp-mini__ball">'+uiIcon(ic)+'</span><span class="tcp-mini__word">'+esc(TXT(w))+'</span></button>';
  else if(lk==="chips")h=compHtml("chip",{label:TXT(w),icon:ic,open:!!open,attrs:at,hook:"tcp-chip tap-b"});
  else if(lk==="card")h='<button type="button" class="tcp-kind'+(open?" tcp-kind--open":"")+' tap-b"'+at+'>'+uiIcon(ic)+'<span>'+esc(TXT(w))+'</span></button>';
  else if(lk==="pill"&&i===0&&b.a==="card"&&!o.disc)h=compHtml("button",{label:TXT(w),icon:b.icon,kind:"main",over:!!o.over,attrs:at,hook:"tap-b tap-b--pill"});
  else h=compHtml("iconButton",{icon:ic,fill:on,kind:b.a==="card"?"main":"",state:open?"open":"",over:!!o.over,role:lk==="roles"&&b.a!=="card"?actionRole(b.a):"",label:TXT(w),aria:TXT(w),attrs:at,hook:"tap-b"+(on?" tap-b--on":"")+(lk==="pill"?" tcp-glass":"")});
  return'<span class="tcp-hit'+(o.bunch?" tcp-bunch__item":"")+(o.cls||"")+'" style="--i:'+i+(o.bunch?";--k:"+o.bunch:"")+(o.style||"")+'">'+h+'</span>'}
// The place's words: eyebrow, title, line (the line steps aside while Media's kinds show inline)
function tcpWords(p,plan,ent,noLede){var c=wallCat(p),cat=L(c.name),sum=p.soon?TXT("tap_soon_line"):L(p.summary),rs=ent?" "+uiEnterCls("rise"):"";
  return'<span class="tap-words tcp-words">'+(cat?'<small class="tap-cat tcp-eye'+rs+'" style="--i:1">'+uiIcon(c.symbol)+esc(cat)+'</small>':"")+'<b class="tap-name tcp-title'+rs+'" style="--i:2">'+esc(L(p.name))+'</b>'+
    (p.soon?'<span class="tap-soon">'+esc(TXT("tap_soon"))+'</span>':"")+(sum&&!noLede?'<span class="tap-sum tcp-lede'+rs+'" style="--i:3">'+esc(sum)+'</span>':"")+'</span>'}
// The picture in its shape (bleed: under the whole body, its scrim; the rest a part of the body's flow)
function tcpPic(p,plan,ent){var k=plan.picture,st=tapPicture(p);if(k==="none"||k==="piece")return"";
  if(k==="bleed")return'<span class="tap-bleed"><span class="tap-bleed__pic'+(ent?" "+uiEnterCls("reveal"):"")+'" style="'+st+'"></span></span>';
  return'<span class="tcp-pic tcp-pic--'+k+'"><span class="tap-pic tcp-pic__img'+(ent?" "+uiEnterCls("reveal"):"")+'" style="'+st+'"></span></span>'}
// Media's kinds in the sub mode: inline (a 2 x 2 grid and Back), arc fan (cards), float up (small balloons); ring turn is the arc's
function tcpSub(p,plan,btns){var m=btns.filter(function(b){return b.a==="media"&&b.media})[0];if(!m||!ui.tap||!ui.tap.media)return"";var k=m.media;
  if(plan.sub==="inline")return'<div class="tcp-inline" role="group" aria-label="'+esc(TXT("tap_media"))+'"><button type="button" class="tcp-back tap-b" data-tapact="media" aria-expanded="true">'+uiIcon("back")+'<span>'+esc(TXT("tap_media"))+'</span></button>'+
    '<div class="tcp-grid">'+k.map(function(x,i){return tcpBtn(p,x,i,plan,{look:"chips"})}).join("")+'</div></div>';
  if(plan.sub==="arcfan")return'<div class="tcp-over tcp-over--fan" role="group" aria-label="'+esc(TXT("tap_media"))+'">'+k.map(function(x,i){var n=k.length,a=(i-(n-1)/2)*4;
    return tcpBtn(p,x,i,plan,{look:"card",style:";--r:"+a.toFixed(1)+"deg;--y:"+(Math.abs(i-(n-1)/2)*8).toFixed(0)+"px"})}).join("")+'</div>';
  if(plan.sub==="floatup")return'<div class="tcp-over tcp-over--up" role="group" aria-label="'+esc(TXT("tap_media"))+'">'+k.map(function(x,i){return tcpBtn(p,x,i,plan,{look:"minis",small:true,style:";--y:"+(i%2?18:0)+"px"})}).join("")+'</div>';
  return""}
// The bunch (round L3b): the buttons as small balloons close round the body, laid out after layout (tcpFit), each tied onto the one main
// string from the marker to the body (tcpLineSvg); the picture piece one more balloon among them. Each its seeded size (TAP_DECL.bunch)
// round L3c: with Media open on a bunch (bloom) its kinds are small balloons of the bunch too, round the Media balloon (tcpBunchFit)
function tcpBunchItems(p,plan,btns,pic,bloom){var Z=TAP_DECL.bunch.sizes,h=btns.slice(0,TAP_ROW_MAX).map(function(b,i){return tcpBtn(p,b,i,plan,{bunch:Z[i%Z.length],disc:true})}).join(""),m=btns.filter(function(b){return b.a==="media"&&b.media})[0];
  if(pic)h+='<span class="tcp-hit tcp-bunch__item tcp-bunch__item--pic" aria-hidden="true"><span class="tcp-piece tcp-piece--ball"><span class="tap-pic tcp-pic__img" style="'+tapPicture(p)+'"></span></span></span>';
  return{items:h,kinds:bloom&&m?m.media.map(function(x,i){return tcpBtn(p,x,i,plan,{look:"minis",small:true,bunch:1,cls:" tcp-bunch__item--kind"})}).join(""):""}}
// The picture piece with a body (not in a bunch): a floating plate (a balloon body: a balloon) over the body's top corner, under it (the
// float grows in height, never past the screen's width)
function tcpPieceHtml(p,plan){return'<span class="tcp-piece tcp-piece--'+(plan.body==="balloon"?"ball":"plate")+'" aria-hidden="true"><span class="tap-pic tcp-pic__img" style="'+tapPicture(p)+'"></span></span>'}
// The row in the body (one row, never wrapping; chips two by two)
function tcpRow(p,plan,btns,over){return'<div class="tap-row tcp-row">'+btns.map(function(b,i){return tcpBtn(p,b,i,plan,{over:over})}).join("")+'</div>'}
// The body: a Card of the kit (components/surfaces.js) with its picture, its words and, in the body, the row or Media's kinds inline
function tcpBody(p,plan,btns,ent,cls,inner){var open=ui.tap&&ui.tap.media,inl=open&&plan.sub==="inline",bleed=plan.picture==="bleed",row=plan.place==="inbody"&&btns.length?tcpRow(p,plan,btns,bleed&&tcpRamp()==="deep"):"",
    drawn=ph.classList.contains("ts-style-balloons")&&(plan.body==="plaque"||plan.body==="bubble"||plan.body==="card")&&!bleed;
  /* round L3c: a bleeding picture keeps its own rounded frame (the look's motif at its top cut the picture's own content) */
  return compHtml("card",{layout:"tag",kind:"solid",hook:"tcp-body tap-tagp"+(drawn?" ts-drawn":"")+(cls?" "+cls:""),attrs:' data-family="content" data-seed="1"'+(p.soon?' data-tapact="soon"':p.card?' data-tapact="card"':"")+' role="group" aria-label="'+esc(L(p.name))+'"',
    thumbHtml:inner?"":tcpPic(p,plan,ent),wordsHtml:inner||tcpWords(p,plan,ent,inl),actions:(inl?tcpSub(p,plan,btns):row)})}
// The float's inside for a plan: the body (one plate, or Fan-out's three, or Constellation's four), beside it a column or under it the
// strings; Media's kinds over it (arc fan, float up). Returns "" when there is no body (buttons only: the arc is drawn by tapPaint)
function tcpFloatHtml(p,plan,btns,ent){if(plan.body==="none")return"";var bleed=plan.picture==="bleed",h="",open=ui.tap&&ui.tap.media,bloom=!!open&&plan.sub==="floatup"&&plan.place==="strings"&&btns.length>0,sub=open&&!bloom&&(plan.sub==="arcfan"||plan.sub==="floatup")?tcpSub(p,plan,btns):"",dim=sub?" tcp-dim":"";
  if(plan.layers==="single")h=tcpBody(p,plan,btns,ent,dim);
  else{var fanBleed=plan.layers==="fan"&&bleed,pic=plan.picture==="none"||fanBleed?"":'<div class="tcp-plate tcp-plate--pic'+dim+'">'+tcpPic(p,Object.assign({},plan,{picture:bleed||plan.picture==="piece"?"strip":plan.picture}),ent)+'</div>',
      words=tcpBody(p,Object.assign({},plan,{picture:fanBleed?"bleed":"none",place:plan.layers==="fan"?"none":plan.place}),btns,ent,"tcp-plate tcp-plate--words"+dim),
      row=plan.place==="inbody"&&btns.length?'<div class="tcp-plate tcp-plate--btns'+(plan.layers==="fan"?" tcp-plate--on":"")+dim+'">'+(open&&plan.sub==="inline"?tcpSub(p,plan,btns):tcpRow(p,plan,btns,fanBleed&&tcpRamp()==="deep"))+'</div>':"";
    /* round L3c: Fan-out is one piece: the words' card (the picture bleeding under them: the picture and the words one card) holds the
       row on its own surface at its foot (its own plane in front: Lift layered), Media's kinds inline inside the card */
    if(plan.layers==="fan"&&open&&plan.sub==="inline")row="";
    if(plan.layers==="constellation"){words=tcpBody(p,Object.assign({},plan,{picture:"none",place:"none"}),btns,ent,"tcp-plate tcp-plate--title"+dim,tcpWords(p,plan,ent,true));
      var sum=L(p.summary),about=sum?'<div class="tcp-plate tcp-plate--about'+dim+'"><span class="tap-sum tcp-lede">'+esc(sum)+'</span></div>':"";h=words+pic+about+row}
    else h=pic+words+row}
  /* beside: Media's kinds stay over the body, never over the column */
  if(plan.place==="beside"&&btns.length){h='<div class="tcp-main">'+h+sub+'</div><div class="tcp-side">'+btns.map(function(b,i){return tcpBtn(p,b,i,plan,{disc:true})}).join("")+'</div>';sub=""}
  var piece=plan.picture==="piece"&&plan.layers==="single";
  /* a balloon's small balloons under it in the tree: the main balloon on top of them (Unity: the sibling order) */
  if(plan.place==="strings"&&btns.length){var bi=tcpBunchItems(p,plan,btns,piece,bloom),ball=plan.body==="balloon";h='<div class="tcp-bunch'+(bloom?" tcp-bunch--open":"")+'">'+(ball?bi.items:"")+'<div class="tcp-bunch__core">'+h+'</div>'+(ball?"":bi.items)+bi.kinds+'</div>';piece=false}
  if(piece)h='<div class="tcp-withpiece">'+tcpPieceHtml(p,plan)+'<div class="tcp-withpiece__body">'+h+'</div></div>';
  return'<div class="tcp-in"><div class="tcp-idle">'+h+sub+'</div></div>'}
// After it is in the page: the balloon's shape round its words, the Playful frames (RoughFrame), Media's open button kept clear
function tcpFit(f,plan){
  if(plan.body==="balloon"){var b=f.querySelector(".tcp-body");if(b){var tw=b.querySelector(".tcp-words");b.style.paddingBottom="";
    /* round V2: the words end above balloon_band of the balloon's height (a long name or PT used to put the lede on the narrowing foot) */
    if(tw){var tb=tw.offsetHeight,e=tw;while(e&&e!==b){tb+=e.offsetTop;e=e.offsetParent}   /* layout units: the float's scale and 3D never count */
      var pb=parseFloat(getComputedStyle(b).paddingBottom)||0,need=Math.ceil(tb*(1/TAP_DECL.balloon_band-1));if(e===b&&need>pb)b.style.paddingBottom=need+"px"}
    var w=b.offsetWidth,h=b.offsetHeight,old=b.querySelector(".tcp-balloon");if(old)old.remove();
    /* not an icon: the balloon's outline round its words (Unity: the balloon sprite, 9-sliced across its middle) */
    var d="M"+w/2+",0 C"+w*.8+",0 "+w+","+h*.2+" "+w+","+h*.46+" C"+w+","+h*.74+" "+w*.7+","+h*.94+" "+w*.54+","+h*.985+" L"+w/2+","+h+" L"+w*.46+","+h*.985+" C"+w*.3+","+h*.94+" 0,"+h*.74+" 0,"+h*.46+" C0,"+h*.2+" "+w*.2+",0 "+w/2+",0Z";
    b.insertAdjacentHTML("afterbegin",'<svg class="tcp-balloon" aria-hidden="true" width="'+w+'" height="'+(h+10)+'" viewBox="0 0 '+w+" "+(h+10)+'"><path class="tcp-balloon__shade" d="'+d+'"/><path class="tcp-balloon__face" d="'+d+'"/><path class="tcp-balloon__tie" d="M'+(w/2-5)+","+h+" L"+(w/2+5)+","+h+" L"+(w/2+3)+","+(h+9)+" L"+(w/2-3)+","+(h+9)+'Z"/></svg>')}}
  /* round L3c, the piece's row never passes its edge: too wide (a long word, a larger text), the pill drops its icon; still too wide, the
     pill takes a line of its own over the discs (Unity: OnTapRowRule, the same two steps) */
  var rw=f.querySelector(".tcp-plate--on .tcp-row");if(rw){rw.classList.remove("tcp-row--tight","tcp-row--wrap");if(rw.scrollWidth>rw.clientWidth+1){rw.classList.add("tcp-row--tight");if(rw.scrollWidth>rw.clientWidth+1)rw.classList.add("tcp-row--wrap")}}
  var onr=f.querySelector(".tcp-plate--on"),pc=f.querySelector(".tcp-plate--words");if(pc)pc.style.paddingBottom=onr?onr.offsetHeight+"px":"";
  /* a piece taller than the screen's band gives up clear picture first (never under TAP_DECL.ramp.min_clear_pt), before it is drawn smaller */
  var pw=pc&&f.classList.contains("tcp--p-bleed")&&!f.classList.contains("tcp--land")&&pc.querySelector(".tcp-words");if(pw){pw.style.marginTop="";var bd0=tapBand(),ov=f.offsetHeight-(bd0.y1-bd0.y0)/TAP_SCALE.fit;
    if(ov>0)pw.style.marginTop=Math.max(TAP_DECL.ramp.min_clear_pt,parseFloat(getComputedStyle(pw).marginTop)-ov).toFixed(0)+"px"}
  tcpBunchFit(f,plan);tcpPicturesFit(f);tcpScrimFit(f);
  /* Media's kinds over the body (arc fan, float up) stand just above the row, so they never cover its buttons */
  /* a bunch: over the body's lower words (dimmed), inside the bunch */
  var ov=f.querySelector(".tcp-over");if(ov){var core=f.querySelector(".tcp-bunch__core"),cb=core&&tcpIn(f,core),rw=f.querySelector(".tcp-row"),top=cb?cb.y+cb.h*0.9:rw?(tcpIn(f,rw)||{y:f.offsetHeight}).y:f.offsetHeight;
    ov.style.top="auto";ov.style.bottom=(f.offsetHeight-top+(cb?0:parseFloat(themeVar("--ts-space-2"))||8)).toFixed(0)+"px";
    /* taller than the room over the body: the float grows by the rest at its top, so the spot keeps the kinds on the screen too */
    var oi=tcpIn(f,ov);if(oi&&oi.y<0)f.style.paddingTop=(-oi.y).toFixed(0)+"px"}
  /* a drawn frame (Playful) takes its room after it is fitted: the bunch laid out again round the body's final box */
  if(typeof shapesFit==="function"){shapesFit(f);if(f.querySelector(".tcp-bunch .ts-drawn"))tcpBunchFit(f,plan)}}
// An element's layout box inside the float (offsets, untransformed: the float may be turned on the wall), in px of the float
function tcpIn(f,el){var x=0,y=0,e=el;while(e&&e!==f){x+=e.offsetLeft;y+=e.offsetTop;e=e.offsetParent}return e===f?{x:x,y:y,w:el.offsetWidth,h:el.offsetHeight}:null}
// The bunch's layout (round L3c). A balloon: held like a bunch: the small balloons fan up from the one point where their strings meet the
// main string (TAP_DECL.bunch.hand_pt under the tie), close together under the main balloon, the outer ones a little lower and farther, the
// picture balloon behind its shoulder. A panel: its small balloons in a row hanging under it, its picture balloon over its top corner.
// Media's kinds (bloom) on an arc round the Media balloon, on its outer side: free wall, never the words. The bunch's box grows round
// them all, so the spot solver sees the whole bunch
function tcpBunchFit(f,plan){var bu=f.querySelector(".tcp-bunch");if(!bu)return;var core=bu.querySelector(".tcp-bunch__core"),its=[].slice.call(bu.querySelectorAll(":scope > .tcp-bunch__item"));
  core.style.position="relative";core.style.left=core.style.top="0px";var cw=core.offsetWidth,ch=core.offsetHeight,B=TAP_DECL.bunch,gap=B.gap_pt,ball=plan.body==="balloon",rad=Math.PI/180,
    is=function(e,c){return e.classList.contains("tcp-bunch__item--"+c)},btn=its.filter(function(e){return!is(e,"pic")&&!is(e,"kind")}),pic=its.filter(function(e){return is(e,"pic")})[0],kinds=its.filter(function(e){return is(e,"kind")}),
    n=btn.length,T={x:cw/2,y:ch+B.tie_h},step=n>1?Math.min(B.step_deg,2*B.spread_deg/(n-1)):0,cen=[],ballOf=function(e){return e.querySelector(".tcp-mini__ball,.tcp-piece,.ts-ibtn__disc,.ts-chip")||e};
  /* round L3e: on a landscape band a balloon's bunch is held beside it: its small balloons a staggered pair of columns at its side (every
     other one a ball and a bit out, so their words never meet), from its shoulder down, their strings meeting the main string under the tie; the picture balloon at the other
     shoulder. The bunch is no taller than the balloon and its string */
  var held=ball&&ui.tap&&ui.tap.land,y0c=ch*0.08,hMax=Math.max.apply(null,btn.map(function(e){return e.offsetHeight}).concat([0])),stc=n>1?Math.max((ch+B.tie_h-y0c)/(n-1)*0.7,hMax*0.62):0;
  btn.forEach(function(e,i){var u=n>1?(i-(n-1)/2)/((n-1)/2):0;
    if(held){var rb=Math.max(ballOf(e).offsetWidth,ballOf(e).offsetHeight)/2;cen.push({e:e,x:cw+gap+rb+(i%2?rb*2.3:0),y:y0c+i*stc})}
    else if(ball){var th=(i-(n-1)/2)*step*rad,bk=tcpBunchK(),L=(B.len_pt[0]+(B.len_pt[1]-B.len_pt[0])*Math.abs(u))*bk;cen.push({e:e,x:T.x+L*Math.sin(th),y:T.y+B.hand_pt*bk-L*Math.cos(th)})}
    else{var bl=ballOf(e),r=Math.max(bl.offsetWidth,bl.offsetHeight)/2+gap;cen.push({e:e,x:cw*(i+0.5)/n,y:ch+r+(i%2?gap:0)})}});
  if(pic){var pb=ballOf(pic);cen.push(held?{e:pic,x:cw*(1-B.pic_at[0]),y:ch*B.pic_at[1]}:ball?{e:pic,x:cw*B.pic_at[0],y:ch*B.pic_at[1]}:{e:pic,x:cw-pb.offsetWidth/2,y:-pb.offsetHeight/2+gap})}
  if(kinds.length){var hub=cen.filter(function(q){return q.e.querySelector('[data-tapact="media"]')})[0]||cen[cen.length-1]||{x:T.x,y:T.y},side=hub.x>=T.x?1:-1,m=kinds.length,KD=B.kinds,kr=KD.r_pt*(ui.tap&&ui.tap.land?B.land_r_k:1),lnd=!!(ui.tap&&ui.tap.land),big=(TEXT_STEPS[profileNow().text]||1)>1.1,k0=lnd?B.land_from_deg:big?B.big_from_deg:KD.from_deg,k1=lnd?B.land_to_deg:big?B.big_to_deg:KD.to_deg;
    cen.forEach(function(q){q.e.classList.add(q===hub?"tcp-bunch__item--hub":"tcp-bunch__dim")});
    /* round L3e: at text L / XL on a portrait band the bunch has no room to grow: the kinds take the other small balloons' places (those give
       way while Media is open), the rest bloom beside the Media balloon */
    var spots=big&&!lnd&&ball?cen.filter(function(q){return q!==hub&&q.e!==pic}):[],rest=Math.max(0,m-spots.length);
    spots.slice(0,m).forEach(function(q){q.e.classList.add("tcp-bunch__gone")});
    kinds.forEach(function(e,j){if(j<spots.length){cen.push({e:e,x:spots[j].x,y:spots[j].y});return}var jj=j-spots.length,mm=spots.length?rest:m,a=(mm>1?k1+(k0-k1)*jj/(mm-1):(k0+k1)/2)*rad;cen.push({e:e,x:hub.x+side*kr*Math.cos(a),y:hub.y+kr*Math.sin(a)})})}
  var pts=cen.map(function(q){var bl=ballOf(q.e),bo=tcpIn(q.e,bl)||{x:0,y:0};return{e:q.e,x:q.x-bo.x-bl.offsetWidth/2,y:q.y-bo.y-bl.offsetHeight/2,w:q.e.offsetWidth,h:q.e.offsetHeight}});
  var x0=0,y0=0,x1=cw,y1=ch;pts.forEach(function(q){x0=Math.min(x0,q.x);y0=Math.min(y0,q.y);x1=Math.max(x1,q.x+q.w);y1=Math.max(y1,q.y+q.h)});
  bu.style.width=(x1-x0).toFixed(1)+"px";bu.style.height=(Math.max(y1,ch+(ball?10:0))-y0).toFixed(1)+"px";core.style.position="absolute";core.style.left=(-x0).toFixed(1)+"px";core.style.top=(-y0).toFixed(1)+"px";
  pts.forEach(function(q){q.e.style.left=(q.x-x0).toFixed(1)+"px";q.e.style.top=(q.y-y0).toFixed(1)+"px"})}
// Every picture of the float covers its frame: the wall's crop matched to the frame's shape, centred on the place (tapPictureCover)
function tcpPicturesFit(f){var p=ui.tap&&placeById(ui.tap.id);if(!p)return;f.querySelectorAll(".tcp-pic__img,.tap-bleed__pic").forEach(function(el){var w=el.offsetWidth,h=el.offsetHeight;if(w&&h)el.setAttribute("style",tapPictureCover(p,w,h))})}
// round L3b (the developer: "a much softer scrim, just enough for 4.5:1 on the words"): a bleed's scrim alpha from the picture's own
// pixels under its words: the least alpha (TAP_DECL.scrim: from min to max by step) whose scrim over the worst pixel keeps the words at
// target:1 (a margin over 4.5 for the browser's sRGB mix). The wall's picture read once on a small canvas; until it has loaded the
// token's alpha holds. Unity: OnTapScrimRule baked per picture at import (the texture's small mip), TsMaskedImage _ScrimAlpha
var TCP_SCRIM={img:null,data:null,w:0,h:0,cache:{}};
function tcpScrimPixels(){var S2=TCP_SCRIM;if(S2.data)return S2;if(S2.img)return null;var im=new Image();S2.img=im;im.onload=function(){try{var cv=document.createElement("canvas"),k=Math.min(1,600/im.naturalWidth);cv.width=Math.round(im.naturalWidth*k);cv.height=Math.round(im.naturalHeight*k);
    var x=cv.getContext("2d");x.drawImage(im,0,0,cv.width,cv.height);S2.data=x.getImageData(0,0,cv.width,cv.height).data;S2.w=cv.width;S2.h=cv.height;if(ui.tap)tapPaint()}catch(e){S2.data=null}};im.src=WALLS.lisbon.img();return null}
// round L3c: the ramp is part of the picture: its tone taken from the picture's own pixels under the words (deep: their darkest quarter,
// paper: their lightest, each brought to TAP_DECL.ramp's luminance), its alpha the least that keeps every ink of the words at target:1 on
// the worst pixel, rising eased from the clear picture to the words' top (no band), a little more to the foot.
// Unity: OnTapScrimRule at import (MediaRecord.scrimTint, scrimPaper, scrimAlpha), the ramp a 1 x 64 texture on TsMaskedImage
function tcpRampTone(smp,kind){var K=TAP_DECL.ramp,by=smp.map(function(q){return[themeLum(q),q]}).sort(function(x,y){return x[0]-y[0]}),n=Math.max(1,Math.round(by.length/4)),part=kind==="paper"?by.slice(-n):by.slice(0,n),c=[0,0,0];
  part.forEach(function(x){for(var i=0;i<3;i++)c[i]+=themeLin(x[1][i])/n});var l=0.2126*c[0]+0.7152*c[1]+0.0722*c[2],want=kind==="paper"?K.paper_lum:K.deep_lum;
  /* paper: mixed toward white until it is light enough; deep: scaled down until it is dark enough (the hue kept) */
  if(kind==="paper"){var t=l>=want?0:(want-l)/(1-l);c=c.map(function(v){return v+(1-v)*t})}else{var k=l<=want?1:want/l;c=c.map(function(v){return v*k})}
  return c.map(function(v){return Math.round(themeGamma(v))})}
function tcpScrimFit(f){var bl=f.querySelector(".tap-bleed"),p=ui.tap&&placeById(ui.tap.id);if(!bl||!p)return;var pic=bl.querySelector(".tap-bleed__pic"),wd=bl.parentElement.querySelector(".tcp-words");if(!pic||!wd)return;
  var w=pic.offsetWidth,h=pic.offsetHeight,land=f.classList.contains("tcp--land")&&f.classList.contains("tcp--ly-fan"),y0=land?wd.offsetLeft:wd.offsetTop,ramp=tcpRamp(),key=p.id+"|"+w+"|"+h+"|"+y0+"|"+(land?"x":"y")+"|"+themeMode()+"|"+P.profile.theme+"|"+ramp,c0=TCP_SCRIM.cache[key],K=TAP_DECL.scrim,RK=TAP_DECL.ramp;
  if(c0==null){var px=tcpScrimPixels();if(!px)return;var c=tapPictureCrop(p,w,h),pl=D.wall.plane,inks=[].map.call(wd.querySelectorAll(".tcp-title,.tcp-lede,.tcp-eye"),function(e){return themeRgbaCss(getComputedStyle(e).color)}),smp=[];
    for(var j=0;j<10;j++)for(var i=0;i<20;i++){var X=land?c.x0+(y0+(i+0.5)/20*(w-y0))/c.sc:c.x0+(i+0.5)/20*w/c.sc,Y=land?c.y0+(j+0.5)/10*h/c.sc:c.y0+(y0+(j+0.5)/10*(h-y0))/c.sc,ix=Math.min(px.w-1,Math.max(0,Math.floor(X/pl.w*px.w))),iy=Math.min(px.h-1,Math.max(0,Math.floor(Y/pl.h*px.h))),o=(iy*px.w+ix)*4;smp.push([px.data[o],px.data[o+1],px.data[o+2],1])}
    var tint=tcpRampTone(smp,ramp),a=K.max,worst=function(t){var m=1e9,g=null;smp.forEach(function(q){var u=themeOver([tint[0],tint[1],tint[2],t],q);inks.forEach(function(ink){var k=themeContrast(ink,u);if(k<m){m=k;g=u}})});return{k:m,g:g}},wr=worst(a);
    for(var t=K.min;t<=K.max+1e-6;t+=K.step){var r=worst(t);if(r.k>=K.target){a=t;wr=r;break}}
    c0=TCP_SCRIM.cache[key]={a:a,tint:tint,ground:wr.g}}
  /* the tone and the worst ground as the theme writes a colour (themeCss), each step a share of the tone */
  var hx=function(c){return themeCss("#"+c.slice(0,3).map(function(v){return(256+Math.round(v)).toString(16).slice(1)}).join(""),"colours")},n=RK.steps,ya=y0*RK.start,
    mix=function(al){return"color-mix(in srgb,var(--tcp-scrim-tint) "+(al*100).toFixed(1)+"%,transparent)"},st=[mix(0)+" "+ya.toFixed(0)+"px"];
  for(var s2=1;s2<=n;s2++){var u2=s2/n,e=u2*u2*(3-2*u2);st.push(mix(c0.a*e)+" "+(ya+(y0-ya)*u2).toFixed(0)+"px")}
  st.push(mix(Math.min(0.97,c0.a+RK.foot))+" 100%");
  /* Lab: the ramp as a CSS gradient of its steps; unity: ramp (the 1 x 64 ramp texture of TsMaskedImage) */
  f.style.setProperty("--tcp-ramp","linear-gradient("+(land?"to right,":"to bottom,")+st.join(",")+")");f.style.setProperty("--tcp-scrim-tint",hx(c0.tint));f.style.setProperty("--tcp-ground",hx(c0.ground));
  f.style.setProperty("--tcp-scrim-a",c0.a.toFixed(2));f.dataset.scrim=c0.a.toFixed(2);f.dataset.ramp=ramp}
// Where the line meets the float (px of its layer; b the float's box there, s its scale): a balloon's tie, else the nearest point of the
// body (a bunch's core) to the marker
function tcpJoint(f,b,A,s){var ball=f.querySelector(".tcp--b-balloon .tcp-body"),core=f.querySelector(".tcp-bunch__core")||ball,c=core&&tcpIn(f,core);if(!c)return tapNear(b,A.x,A.y);
  var bx={x:b.x+c.x*s,y:b.y+c.y*s,w:c.w*s,h:c.h*s};if(ball&&ball.querySelector(".tcp-balloon")){var t=tcpIn(f,ball);return{x:b.x+(t.x+t.w/2)*s,y:b.y+(t.y+t.h+9)*s}}return tapNear(bx,A.x,A.y)}
// The bunch's ties, drawn in the bunch itself (they turn with it, under the balloons): from each small balloon's foot to its point on the
// main string (TAP_DECL.bunch.tie_pt along it from the body's end); pts the main string's points and org the float's corner, px of the
// line's layer, s the float's scale. The main string keeps its shape (Unity: a LineRenderer each, OnTapBunchRule's tie points)
function tcpTiesDraw(f,pts,org,s,plan){var bu=f.querySelector(".tcp-bunch"),bo=bu&&tcpIn(f,bu);if(!bo||!pts||pts.length<2)return;var B=TAP_DECL.bunch,T=B.tie_pt,ball=plan.body==="balloon",w=(TAP_DECL.line_pt[plan.line]||3)*0.8,hw=w+2*TAP_DECL.halo_pt*0.8,h="",i=0,
    ballOf=function(e){return e.querySelector(".tcp-mini__ball,.tcp-piece,.ts-ibtn__disc,.ts-chip")||e},hub=bu.querySelector(":scope > .tcp-bunch__item--hub"),hr=hub&&tcpIn(f,ballOf(hub)),
    seg=function(c,d){return'<path class="tcp-ties__'+c+'halo" d="'+d+'" style="stroke-width:'+hw.toFixed(1)+'px"/><path class="tcp-ties__'+c+'core" d="'+d+'" style="stroke-width:'+w.toFixed(1)+'px"/>'};
  [].forEach.call(bu.querySelectorAll(":scope > .tcp-bunch__item:not(.tcp-bunch__gone)"),function(e){var r=tcpIn(f,ballOf(e));if(!r)return;
    /* a kind of Media: its short string to the Media balloon it bloomed from */
    if(e.classList.contains("tcp-bunch__item--kind")){if(hr)h+=seg("k","M"+(r.x+r.w/2-bo.x).toFixed(1)+" "+(r.y+r.h/2-bo.y).toFixed(1)+" L"+(hr.x+hr.w/2-bo.x).toFixed(1)+" "+(hr.y+hr.h/2-bo.y).toFixed(1));return}
    var at=tcpTieAt(pts,(ball?B.hand_pt*tcpBunchK():T[i%T.length])*s),x0=r.x+r.w/2-bo.x,y0=r.y+r.h-bo.y,x1=(at.x-org.x)/s-bo.x,y1=(at.y-org.y)/s-bo.y;i++;h+=seg("","M"+x0.toFixed(1)+" "+y0.toFixed(1)+" L"+x1.toFixed(1)+" "+y1.toFixed(1))});
  var old=bu.querySelector(":scope > .tcp-ties");if(old)old.remove();
  /* not an icon: the ties' own drawing */
  bu.insertAdjacentHTML("afterbegin",'<svg class="tcp-ties" aria-hidden="true" data-n="'+bu.querySelectorAll(":scope > .tcp-bunch__item").length+'">'+h+'</svg>')}
// A point d px along the main string from its end at the body (pts from the marker to the body)
function tcpTieAt(pts,d){for(var i=pts.length-1,acc=0;i>0;i--){var a=pts[i],b=pts[i-1],l=Math.hypot(a.x-b.x,a.y-b.y);if(acc+l>=d){var t=(d-acc)/(l||1);return{x:a.x+(b.x-a.x)*t,y:a.y+(b.y-a.y)*t}}acc+=l}return pts[0]}

/* ----- the line: its path from the marker's ring to the joint, routed round the model (or straight through it, x-rayed) ----- */
// Does the segment a-b cross the box (sampled)
function tcpCrosses(a,b,m){for(var i=1;i<24;i++){var x=a.x+(b.x-a.x)*i/24,y=a.y+(b.y-a.y)*i/24;if(x>m.x&&x<m.x+m.w&&y>m.y&&y<m.y+m.h)return true}return false}
// The base points from A (the marker) to E (the joint): around the model on the free side, or direct
function tcpRoute(A,E,kind,route,m,s){var direct=route==="direct"||!m||!tcpCrosses(A,E,m);
  if(direct){if(kind==="string"||kind==="pencil")return tcpBez([A,{x:A.x+(E.x-A.x)*.2+22*s,y:A.y+(E.y-A.y)*.35},{x:E.x-18*s,y:E.y+(A.y-E.y)*.3},E],18);return[A,E]}
  var side=E.x>=m.x+m.w/2?1:-1,cx=side>0?m.x+m.w+20*s:m.x-20*s;
  if(kind==="string"||kind==="pencil"||kind==="spring")return tcpBez([A,{x:cx+side*60*s,y:A.y+6*s},{x:cx+side*24*s,y:E.y+80*s},E],24);
  var r=TAP_DECL.elbow_pt*s,dy=E.y<A.y?-1:1,out=[A,{x:cx-side*r,y:A.y}];for(var i=1;i<=4;i++){var t=i/4*Math.PI/2;out.push({x:cx-side*r*Math.cos(t),y:A.y+dy*r*Math.sin(t)})}
  out.push({x:cx,y:E.y-dy*r});for(i=1;i<=4;i++){t=i/4*Math.PI/2;out.push({x:cx+(E.x-cx>=0?1:-1)*r*(1-Math.cos(t)),y:E.y-dy*r*(1-Math.sin(t))})}if(Math.abs(E.x-cx)>r+1)out.push(E);return out}
function tcpBez(P,n){var o=[];for(var i=0;i<=n;i++){var t=i/n,u=1-t;o.push({x:u*u*u*P[0].x+3*u*u*t*P[1].x+3*u*t*t*P[2].x+t*t*t*P[3].x,y:u*u*u*P[0].y+3*u*u*t*P[1].y+3*u*t*t*P[2].y+t*t*t*P[3].y})}return o}
// The spring's coil along the base points
function tcpCoil(pts,s){var out=[],tot=0,L=[];for(var i=1;i<pts.length;i++){L.push(Math.hypot(pts[i].x-pts[i-1].x,pts[i].y-pts[i-1].y));tot+=L[i-1]}
  var per=11*s,amp=5*s,acc=0;for(i=0;i<pts.length-1;i++){var a=pts[i],b=pts[i+1],l=L[i]||0.001,n=Math.max(1,Math.round(l/(2*s))),tx=(b.x-a.x)/l,ty=(b.y-a.y)/l;
    for(var k=0;k<n;k++){var f=k/n,ss=acc+l*f,ph=ss/per*2*Math.PI,env=Math.min(1,ss/(14*s),(tot-ss)/(14*s));out.push({x:a.x+(b.x-a.x)*f-ty*amp*Math.sin(ph)*env,y:a.y+(b.y-a.y)*f+tx*amp*Math.sin(ph)*env})}acc+=l}
  out.push(pts[pts.length-1]);return out}
function tcpPathD(pts){return"M"+pts.map(function(q){return q.x.toFixed(1)+" "+q.y.toFixed(1)}).join(" L")}
// The line as an SVG in its layer's px: halo, core (drawn from the marker as it enters), the x-ray dashes where it passes behind the
// model, the anchor ring (24 pt; 54 round a shown marker; a 6 pt dot inside when the marker is small or hidden) and the joint's dot
// proj (the Lift part): each point and its share along the line (0 at the marker, 1 at the panel) to the screen: the line rises off the
// wall to the lifted panel (camProject with its z), drawn on the screen's layer
function tcpLineSvg(A,E,plan,m,s,proj){var kind=plan.line;if(kind==="none"||!E)return"";var R=(plan.marker==="show"?TAP_DECL.ring_show_pt:TAP_DECL.ring_pt)/2*s,dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy)||1;
  var A0={x:A.x+dx/len*R,y:A.y+dy/len*R},base=tcpRoute(A0,E,kind,plan.route,m,s),ptsF=kind==="spring"?tcpCoil(base,s):base,pts=proj?ptsF.map(function(q,i){return proj(q,i/Math.max(1,ptsF.length-1))}):ptsF,d=tcpPathD(pts),w=(TAP_DECL.line_pt[kind]||3)*s,hw=w+2*TAP_DECL.halo_pt*s,xr="";
  if(m&&plan.route==="direct"){var segs=[],cur=null;ptsF.forEach(function(q,i){var inn=q.x>m.x&&q.x<m.x+m.w&&q.y>m.y&&q.y<m.y+m.h,o=pts[i];if(inn){if(!cur){cur=[o];segs.push(cur)}else cur.push(o)}else cur=null});
    segs.forEach(function(sg){if(sg.length>1)xr+='<path class="tcp-line__xray" d="'+tcpPathD(sg)+'" stroke-width="'+Math.max(1.5,w-0.5).toFixed(1)+'" stroke-dasharray="'+(TAP_DECL.xray_dash_pt*s).toFixed(1)+'"/>'})}
  if(proj){A=proj(A,0);E=proj(E,1)}
  /* not an icon: the line's own drawing (Unity: OnTapLine's LineRenderer, its three bands and the x-ray pass) */
  return'<svg class="tap-line tcp-line tcp-line--'+kind+(m&&plan.route==="direct"?" tcp-line--xray":"")+'" aria-hidden="true">'+
    '<path class="tap-line__halo tcp-line__halo" d="'+d+'" style="stroke-width:'+hw.toFixed(1)+'px"/><path class="tap-line__ink tcp-line__core" d="'+d+'" pathLength="1" style="stroke-width:'+w.toFixed(1)+'px"/>'+
    (kind==="post"||kind==="rod"?'<path class="tcp-line__shine" d="'+d+'" stroke-width="'+(w*0.35).toFixed(1)+'"/>':"")+xr+
    '<circle class="tcp-ring__halo" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+R.toFixed(1)+'" style="stroke-width:'+((2.5+2*TAP_DECL.halo_pt)*s).toFixed(1)+'px"/><circle class="tcp-ring" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+R.toFixed(1)+'" style="stroke-width:'+(2.5*s).toFixed(1)+'px"/>'+(plan.marker==="show"?"":'<circle class="tcp-ring__dot" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+(TAP_DECL.ring_dot_pt/2*s).toFixed(1)+'"/>')+
    '<circle class="tcp-joint" cx="'+E.x.toFixed(1)+'" cy="'+E.y.toFixed(1)+'" r="'+(TAP_DECL.joint_pt/2*s).toFixed(1)+'"/></svg>'}
// A box made of the line's points (the x-ray test, the route check of test15n)
function tcpLinePts(A,E,plan,m,s){var R=(plan.marker==="show"?TAP_DECL.ring_show_pt:TAP_DECL.ring_pt)/2*s,dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy)||1;return tcpRoute({x:A.x+dx/len*R,y:A.y+dy/len*R},E,plan.line,plan.route,m,s)}

/* ----- Arc round the marker: the buttons on an arc under it (over it when the foot of the screen is near); ring turn: Media's kinds in
   the slots and the close on the marker ----- */
function tcpArc(p,plan,btns,A,band,s,off){off=off||{x:0,y:0};var open=ui.tap&&ui.tap.media&&plan.sub==="ringturn",m=btns.filter(function(b){return b.media})[0],items=open&&m?m.media:btns.slice(0,TAP_ROW_MAX),n=items.length;if(!n)return null;
  var R=(parseFloat(themeVar("--ts-ontap-arc"))||104)*s,disc=56*s,lab=24*s,down=A.y+R+disc/2+lab<=band.y1,mid=down?Math.PI/2:-Math.PI/2,span=Math.min(Math.PI*0.95,0.72*(n-1)),h="",x0=1e9,y0=1e9,x1=-1e9,y1=-1e9;
  items.forEach(function(b,i){var an=mid+(n>1?(i/(n-1)-0.5)*span:0)*(down?-1:1),x=A.x+Math.cos(an)*R,y=A.y+Math.sin(an)*R;x0=Math.min(x0,x-disc/2-8*s);x1=Math.max(x1,x+disc/2+8*s);y0=Math.min(y0,y-disc/2);y1=Math.max(y1,y+disc/2+lab);
    h+='<div class="tap-rad tcp-arcb" style="left:'+(x+off.x).toFixed(1)+'px;top:'+(y+off.y).toFixed(1)+'px">'+tcpBtn(p,b,i,plan,{look:plan.look==="minis"?"minis":plan.look==="chips"?"roles":plan.look})+'</div>'});
  if(open)h+='<div class="tap-rad tcp-arcb tcp-arcb--close" style="left:'+(A.x+off.x).toFixed(1)+'px;top:'+(A.y+off.y).toFixed(1)+'px">'+compHtml("iconButton",{icon:"close",kind:"main",aria:TXT("tap_close"),attrs:' data-tapact="media" aria-expanded="true"',hook:"tap-b"})+'</div>';
  return{html:h,box:{x:x0,y:y0,w:x1-x0,h:y1-y0},down:down}}

/* ----- the marker while On tap is open on a place with a model or a region (world/world.js asks) ----- */
on("world.placeMarker",function(p){if(!ui.tap||ui.tap.id!==p.id||ui.tap.docked||!ui.tap.plan)return;if(!(tapModelBox(p)||tapHasRegion(p)))return;var k=ui.tap.plan.marker;return k==="show"?undefined:k});
/* the open place's marker takes its selected state (world/world.js drawWallPoint; every recipe, a docked card too) */
on("world.placeSelected",function(p){if(ui.tap&&ui.tap.id===p.id)return true});

/* ----- the idle motion: a look of the effects (core/effects.js kind "idle"), gated like every loop (Calm halves it, Reduce Motion and the
   frame guard still it); every point of the float moves at most TAP_DECL.idle_max_pt, so a tap at a button's rest centre lands on it at
   every phase; a finger down pauses it, and TAP_DECL.idle_hold_s after ----- */
function tcpIdle(plan,f){if(plan.idle==="none")return null;var r=effectResolve({look:"idle_"+plan.idle});
  if(!r||r.fx.form==="still"||r.fx.form==="reduced")return{form:r?r.fx.form:"still"};var o=r.o,half=Math.hypot(f.offsetWidth,f.offsetHeight)/2||1,
    amp=Math.min(TAP_DECL.idle_max_pt,o.amp_pt),tilt=Math.min(TAP_DECL.idle_max_deg,o.tilt_deg,Math.asin(Math.min(1,TAP_DECL.idle_max_pt/half))*180/Math.PI);
  return{form:r.fx.form,amp:plan.idle==="sway"?0:amp,tilt:plan.idle==="sway"?tilt:0,period:o.period_s}}
// Apply it to a drawn float: its loop's values, its phase kept across repaints, paused while held
function tcpIdleApply(f,plan){var el=f.querySelector(".tcp-idle"),I=tcpIdle(plan,f);ui.tap.idle=I;if(!el||!I||!I.period)return;var now=performance.now()/1000;if(ui.tap.idleT0==null)ui.tap.idleT0=now;
  f.classList.add("tcp--idle-"+plan.idle);el.style.setProperty("--tcp-amp",I.amp.toFixed(2)+"px");el.style.setProperty("--tcp-tilt",I.tilt.toFixed(2)+"deg");
  el.style.animationDuration=(I.period/2)+"s";el.style.animationDelay=(-((now-ui.tap.idleT0)%I.period)).toFixed(3)+"s";if(tcpHeld())f.classList.add("tcp--held")}
function tcpHeld(){return!!ui.tap&&(ui.tap.down||ui.tap.upAt!=null&&performance.now()-ui.tap.upAt<TAP_DECL.idle_hold_s*1000)}
ph.addEventListener("pointerdown",function(e){if(!ui.tap||!e.target.closest||!e.target.closest(".tcp"))return;ui.tap.down=true;ph.querySelectorAll(".tcp").forEach(function(x){x.classList.add("tcp--held")})},true);
document.addEventListener("pointerup",function(){if(!ui.tap||!ui.tap.down)return;ui.tap.down=false;ui.tap.upAt=performance.now();var t=ui.tap;
  setTimeout(function(){if(ui.tap===t&&!tcpHeld())ph.querySelectorAll(".tcp").forEach(function(x){x.classList.remove("tcp--held")})},TAP_DECL.idle_hold_s*1000+20)},true);
// One loop of the "at most 3 in view" (D.app.effectPolicy.loops): an open panel's idle takes its slot first (world/wall-life.js asks)
// The frame guard moved a step (core/effects.js): the open panel's idle takes its new form
on("effects.guard",function(){if(ui.tap)tapPaint()});
on("effects.loopsTaken",function(n){return(n||0)+(ui.tap&&ui.tap.idle&&ui.tap.idle.period?1:0)});
