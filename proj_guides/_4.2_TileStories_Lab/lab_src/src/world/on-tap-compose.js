/* On tap's composer (round L2b; R3 On tap §0, §6; the developer, 2026-12-01: "the R3 defaults, every good option composable"): the float a
   tap opens is built from independent parts, each picked from its own registry, and a Recipe sets every part in one tap.
   - TAP_PARTS: one registry per part (Layers, Body, Picture, Buttons place, Button look, Line, Line route, Marker with a model or region,
     Sub-buttons open, Facing, Entrance, Idle motion); each option a Def {key, name, unity (its Unity path), cost (EFFECT_COSTS), needs,
     fallback}. needs are data: {part, in | not} on a part resolved before it, or {env, min} on the phone (its width in pt).
   - TAP_RECIPES: twelve records, each a full set of parts and its focus on the place (ring, spotlight, pulse, none); a new recipe is one
     record. Premium's default Plaque, Playful's Balloon bunch. W's six On-tap looks merged in (round L2c, addendum 2): Minimal, Sheet with
     tiles and Card only became recipes (the last two on two new Body options, Sheet and Card only); Radial is Panel + ring (the buttons
     round the marker), Floating panels is Fan-out (plates at depths), the Immersive card is the composer itself (every recipe).
   - tapComposeResolve(recipe, over, env) (pure; Unity OnTapComposeRule): the parts in TAP_PART_ORDER, each the override, else the
     recipe's; a pick whose needs fail falls back along its Def's fallback (then the part's first option that passes) and the warning
     names it ("Arc round the marker needs a marker: using Small dot"). Never a throw, never a silent change.
   - Data: D.app.onTap.recipe (a design cell per Style x Mode) and D.app.onTap.compose.<part> (a design cell each: "recipe", or an
     option: an overridden part); a level's and a place's own recipe (Marker Config › 2.2 › a level's On tap, Places › the place: l.tap,
     p.world.tap, "" = the app's), the place's over its level's over the app's; a place's Marker with a model (p.world.tapMarker).
   - TAP_DECL: the code declarations the Editor shows as passive rows (the hinge, the line's widths, the ring and the joint, the idle's caps).
   The drawing (tcp*: the bodies, pictures, buttons, layers, sub-buttons, the line and its route, the arc) is world/on-tap.js tapPaint's,
   for every recipe: Sheet draws the docked card with the buttons as tiles, Card only opens the card at Half (no float).
   Unity (M3, _6.9): OnTapComposeRule + the registries (plain C#, EditMode-tested exhaustively), OnTapView (World Space UI Toolkit),
   OnTapLine (LineRenderer: halo, core, the x-ray pass), OnTapArcRule, OnTapFacingRule (the hinge), the idle through EffectDirector. */

/* ----- the code declarations (R3 §2-§3; passive rows on 1.3.5): pt on the phone at the default zoom ----- */
var TAP_DECL={hinge_deg:30,line_pt:{straight:3,string:3,spring:2.5,rod:4,post:11,pencil:3},halo_pt:2,ring_pt:24,ring_show_pt:54,ring_dot_pt:6,joint_pt:9,
  xray_dash_pt:5,xray_alpha:0.75,elbow_pt:16,idle_max_pt:4,idle_max_deg:3,idle_hold_s:1};

/* ----- the registries: one per part, in the order they resolve (a part's needs read only the parts before it) ----- */
var TAP_PART_ORDER=["layers","body","picture","place","look","line","route","marker","sub","facing","entrance","idle"];
var TAP_ONE_LAYER={part:"layers",in:["single"]};
var TAP_PARTS={
  layers:{name:"Layers",help:"How many planes the panel is: one, three cards fanned out of the marker, or four plates floating at depths (Constellation: only where the screen is 600 pt wide).",opts:[
    {key:"single",name:"Single",unity:"one World Space UIDocument (OnTapView)",cost:"light"},
    {key:"fan",name:"Fan-out",unity:"three UIDocuments at 1, 3.4 and 5.8 cm, fanned in from the marker",cost:"medium"},
    {key:"constellation",name:"Constellation",unity:"four UIDocuments at depths, laid out for the screen's width",cost:"heavy",needs:[{env:"width",min:600,why:"Constellation needs a tablet or a turned phone (600 pt wide)"}],fallback:"single"}]},
  body:{name:"Body",help:"What holds the words and the buttons.",opts:[
    {key:"plaque",name:"Plaque (shadow box)",unity:"PanelView solid + a gold hairline; the picture a quad 1.6 cm behind its window",cost:"light"},
    {key:"bubble",name:"Bubble",unity:"RoughFrame (Playful) or PanelView's large radius, its tail toward the marker",cost:"light"},
    {key:"card",name:"Card",unity:"CardView (layout tag)",cost:"light"},
    {key:"lectern",name:"Lectern",unity:"PanelView on a brass rod, leaning 9 deg toward the phone",cost:"light",needs:[Object.assign({why:"A lectern stands as one plate"},TAP_ONE_LAYER)],fallback:"card"},
    {key:"balloon",name:"Balloon",unity:"a balloon sprite (tinted, its highlight), the words in its widest band",cost:"medium",needs:[Object.assign({why:"Fan-out and Constellation lay flat plates, not a balloon"},TAP_ONE_LAYER)],fallback:"bubble"},
    {key:"signpost",name:"Signpost",unity:"a plank sprite (9-slice) with two nails, on its post",cost:"light",needs:[Object.assign({why:"A signpost stands as one plank"},TAP_ONE_LAYER)],fallback:"card"},
    {key:"note",name:"Pinned note",unity:"a paper sprite and two tape sprites (dark: a chalk slate in a frame)",cost:"light",needs:[Object.assign({why:"A pinned note is one sheet"},TAP_ONE_LAYER)],fallback:"card"},
    {key:"none",name:"None (buttons only)",unity:"no panel: the buttons alone round the marker",cost:"none",needs:[Object.assign({why:"Buttons alone have no plates to lay out"},TAP_ONE_LAYER)],fallback:"card"},
    {key:"sheet",name:"Sheet with tiles",unity:"the docked card at the screen's foot (CardView summary), the buttons as tiles under it (W's Sheet with tiles)",cost:"light",needs:[Object.assign({why:"The sheet is one card at the foot"},TAP_ONE_LAYER)],fallback:"card"},
    {key:"cardonly",name:"Card only",unity:"no float: the tap opens the place's card at Half (W's Card only)",cost:"none",needs:[Object.assign({why:"Card only opens the card, no plates"},TAP_ONE_LAYER)],fallback:"card"}]},
  picture:{name:"Picture",help:"The place's picture on the body.",opts:[
    {key:"arch",name:"Arch window (recessed)",unity:"TsMaskedImage (_Motif arch) on a quad 1.6 cm behind the panel: it shifts as the phone moves",cost:"light",needs:[{part:"body",not:["none"],why:"Buttons alone show no picture"},{part:"body",not:["balloon"],why:"A balloon has no window"}],fallback:"round"},
    {key:"bleed",name:"Bleed with scrim",unity:"TsMaskedImage under the words (_ScrimStart, _ScrimAlpha, _ScrimTint)",cost:"light",needs:[{part:"body",not:["none"],why:"Buttons alone show no picture"},{part:"body",in:["plaque","bubble","card","lectern"],why:"The picture bleeds only under a panel"}],fallback:"round"},
    {key:"round",name:"Round portrait",unity:"TsMaskedImage, a circle with its outline",cost:"light",needs:[{part:"body",not:["none"],why:"Buttons alone show no picture"}],fallback:"none"},
    {key:"strip",name:"Top strip",unity:"TsMaskedImage, a band at the panel's top",cost:"light",needs:[{part:"body",not:["none"],why:"Buttons alone show no picture"},{part:"body",not:["balloon"],why:"A balloon has no top edge"}],fallback:"round"},
    {key:"none",name:"None",unity:"no picture: the words alone",cost:"none"}]},
  place:{name:"Buttons place",help:"Where the buttons stand.",opts:[
    {key:"inbody",name:"In the body (one row)",unity:"the row inside OnTapView",cost:"light",needs:[{part:"body",not:["none"],why:"Buttons alone have no body to sit in"}],fallback:"arc"},
    {key:"arc",name:"Arc round the marker",unity:"OnTapArcRule: discs on an arc round the marker, facing the phone",cost:"light"},
    {key:"beside",name:"Floating beside the body",unity:"a column UIDocument beside the panel",cost:"light",needs:[{part:"body",not:["none"],why:"Floating beside needs a body"}],fallback:"arc"},
    {key:"strings",name:"On strings (balloons)",unity:"each button a small UIDocument tied by a LineRenderer string to one knot",cost:"medium",needs:[{part:"body",not:["none"],why:"Strings hang under a body"}],fallback:"arc"}]},
  look:{name:"Button look",help:"How each button is drawn.",opts:[
    {key:"pill",name:"Pill + glass discs",unity:"ButtonView (the main pill) + IconButtonView discs",cost:"light"},
    {key:"roles",name:"Role discs with lips",unity:"IconButtonView in its role's colour, with its lip",cost:"light"},
    {key:"minis",name:"Mini balloons",unity:"balloon sprites in the role colours, a label pill under each",cost:"light",needs:[{part:"place",not:["inbody"],why:"Mini balloons need room to float"}],fallback:"roles"},
    {key:"chips",name:"Chips",unity:"ChipView rows, 44 pt tall",cost:"light"}]},
  line:{name:"Line",help:"What ties the panel to its marker.",opts:[
    {key:"straight",name:"Straight",unity:"LineRenderer, a three-band texture (halo, core, halo), alignment TransformZ",cost:"light"},
    {key:"string",name:"String",unity:"LineRenderer of 24 points: a soft S-curve",cost:"light"},
    {key:"spring",name:"Spring",unity:"LineRenderer coil (about 100 points, rebuilt on a change only)",cost:"light"},
    {key:"rod",name:"Rod (brass)",unity:"LineRenderer with the brass ramp",cost:"light"},
    {key:"post",name:"Post (wood)",unity:"LineRenderer 11 pt wide, the wood ramp",cost:"light"},
    {key:"pencil",name:"Pencil",unity:"LineRenderer with a tiled dash texture",cost:"light"},
    {key:"none",name:"None",unity:"no line",cost:"none",needs:[{part:"place",not:["strings"],why:"On strings needs a line"}],fallback:"string"}]},
  route:{name:"Line route",help:"How the line passes a model standing on the place.",opts:[
    {key:"around",name:"Around the model",unity:"OnTapRouteRule: an elbow (16 pt) or an S-curve on the free side",cost:"light",needs:[{part:"line",not:["rod","post"],why:"A rod or a post runs straight"}],fallback:"direct"},
    {key:"direct",name:"Direct (x-ray)",unity:"the line's ZTest LEqual pass hidden by the model, a ZTest Greater pass of dashes",cost:"light"}]},
  marker:{name:"Marker with a model or region",help:"The place's marker while On tap is open, when the place has a model or a region (the model or region itself is then the tap target).",opts:[
    {key:"show",name:"Show",unity:"the marker as it is",cost:"light"},
    {key:"dot",name:"Small dot",unity:"a 14 pt dot inside the line's 24 pt ring",cost:"none"},
    {key:"hide",name:"Hide",unity:"only the line's ring while On tap is open",cost:"none",needs:[{part:"place",not:["arc"],why:"Arc round the marker needs a marker"}],fallback:"dot"}]},
  sub:{name:"Sub-buttons open",help:"How Media opens its kinds (Then & now, Gallery, 3D, 360).",opts:[
    {key:"inline",name:"Inline swap",unity:"the body's line and row become a 2 x 2 grid and Back, in place",cost:"light",needs:[{part:"body",not:["none"],why:"Inline swap needs a body"}],fallback:"arcfan"},
    {key:"arcfan",name:"Arc fan",unity:"four small cards fanned out of Media",cost:"light",needs:[{part:"body",not:["none"],why:"Arc fan opens over a body"}],fallback:"floatup"},
    {key:"ringturn",name:"Ring turn",unity:"the kinds take the arc's slots, the close on the marker",cost:"light",needs:[{part:"place",in:["arc"],why:"Ring turn needs the buttons round the marker"}],fallback:"inline"},
    {key:"floatup",name:"Float up",unity:"four small balloons rise over the body",cost:"light",needs:[{part:"body",not:["none"],why:"Float up rises over a body"}],fallback:"ringturn"}]},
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
  {key:"plaque",name:"Plaque",focus:"spotlight",parts:{layers:"single",body:"plaque",picture:"arch",place:"inbody",look:"pill",line:"straight",route:"around",marker:"dot",sub:"inline",facing:"wall",entrance:"grow",idle:"none"}},
  {key:"balloon",name:"Balloon bunch",focus:"none",parts:{layers:"single",body:"balloon",picture:"round",place:"strings",look:"minis",line:"string",route:"around",marker:"dot",sub:"floatup",facing:"wall",entrance:"inflate",idle:"bob"}},
  {key:"bubble",name:"Bubble",focus:"ring",parts:{layers:"single",body:"bubble",picture:"none",place:"inbody",look:"roles",line:"string",route:"around",marker:"dot",sub:"inline",facing:"wall",entrance:"pop",idle:"none"}},
  {key:"fan",name:"Fan-out (Floating panels)",focus:"pulse",parts:{layers:"fan",body:"card",picture:"strip",place:"inbody",look:"pill",line:"straight",route:"around",marker:"dot",sub:"arcfan",facing:"wall",entrance:"fly",idle:"none"}},
  {key:"ring",name:"Panel + ring (Radial)",focus:"ring",parts:{layers:"single",body:"card",picture:"round",place:"arc",look:"roles",line:"straight",route:"around",marker:"dot",sub:"ringturn",facing:"wall",entrance:"pop",idle:"none"}},
  {key:"constellation",name:"Constellation",focus:"pulse",parts:{layers:"constellation",body:"card",picture:"strip",place:"inbody",look:"chips",line:"straight",route:"around",marker:"dot",sub:"inline",facing:"wall",entrance:"fly",idle:"none"}},
  {key:"signpost",name:"Signpost",focus:"none",parts:{layers:"single",body:"signpost",picture:"none",place:"inbody",look:"roles",line:"post",route:"direct",marker:"dot",sub:"inline",facing:"wall",entrance:"swing",idle:"sway"}},
  {key:"note",name:"Pinned note",focus:"none",parts:{layers:"single",body:"note",picture:"none",place:"inbody",look:"roles",line:"pencil",route:"around",marker:"dot",sub:"inline",facing:"wall",entrance:"slap",idle:"none"}},
  {key:"lectern",name:"Lectern",focus:"none",parts:{layers:"single",body:"lectern",picture:"strip",place:"inbody",look:"pill",line:"rod",route:"direct",marker:"dot",sub:"inline",facing:"wall",entrance:"grow",idle:"none"}},
  /* W's looks, merged (round L2c): Minimal (a small card, chips), Sheet with tiles, Card only */
  {key:"minimal",name:"Minimal",focus:"ring",parts:{layers:"single",body:"card",picture:"none",place:"inbody",look:"chips",line:"straight",route:"around",marker:"dot",sub:"inline",facing:"wall",entrance:"pop",idle:"none"}},
  {key:"sheet",name:"Sheet with tiles",focus:"ring",parts:{layers:"single",body:"sheet",picture:"strip",place:"inbody",look:"roles",line:"none",route:"direct",marker:"show",sub:"inline",facing:"phone",entrance:"pop",idle:"none"}},
  {key:"cardonly",name:"Card only",focus:"ring",parts:{layers:"single",body:"cardonly",picture:"none",place:"inbody",look:"pill",line:"none",route:"direct",marker:"show",sub:"inline",facing:"phone",entrance:"pop",idle:"none"}}];
/* each Style's default recipe (R3 §0) */
var TAP_STYLE_RECIPE={premium:"plaque",playful:"balloon"};

/* ----- the resolver (pure; Unity OnTapComposeRule) ----- */
function tapRecipe(key){return TAP_RECIPES.filter(function(r){return r.key===key})[0]||null}
function tapDef(part,key){var P=TAP_PARTS[part];return P&&P.opts.filter(function(o){return o.key===key})[0]||null}
// The first need of a Def that fails on the plan so far and the phone (null: every need met)
function tapNeedFail(d,plan,env){var ns=d.needs||[];for(var i=0;i<ns.length;i++){var n=ns[i];
    if(n.env){if(n.min!=null&&!(+env[n.env]>=n.min))return n}
    else{var v=plan[n.part];if(n.not&&n.not.indexOf(v)>=0||n.in&&n.in.indexOf(v)<0)return n}}
  return null}
// The plan: recipe (a key; unknown: the first), over {part: key} (an unknown key is named and the recipe's taken), env {width}.
// Returns {recipe, plan: {part: key}, warns: [{part, want, got, text}]}
function tapComposeResolve(recipe,over,env){var R=tapRecipe(recipe)||TAP_RECIPES[0],plan={},warns=[];over=over||{};env=env||{};
  TAP_PART_ORDER.forEach(function(part){var P=TAP_PARTS[part],want=over[part]&&over[part]!=="recipe"?over[part]:R.parts[part],k=want,seen={},first=null;
    if(!tapDef(part,k)){warns.push({part:part,want:want,got:R.parts[part],text:P.name+": no option "+want+": using the recipe's "+tapDef(part,R.parts[part]).name});k=want=R.parts[part]}
    for(var guard=0;guard<=P.opts.length;guard++){var d=tapDef(part,k),f=tapNeedFail(d,plan,env);if(!f)break;first=first||f;seen[k]=1;
      var nx=d.fallback&&!seen[d.fallback]?d.fallback:(P.opts.filter(function(o){return!seen[o.key]})[0]||{}).key;if(!nx)break;k=nx}
    plan[part]=k;if(k!==want)warns.push({part:part,want:want,got:k,text:first.why+": using "+tapDef(part,k).name})});
  return{recipe:R.key,plan:plan,warns:warns}}

/* ----- the data: the recipe and each part's override, design cells per Style x Mode ----- */
scopeDeclare("D.app.onTap.recipe","design",function(c){return TAP_STYLE_RECIPE[c.style]||"plaque"});
D.app.onTap.recipe=scopeFull("D.app.onTap.recipe",function(c){return TAP_STYLE_RECIPE[c.style]||"plaque"});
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
function tapPlanFor(p,ctx){return tapComposeResolve(tapRecipeOf(p,ctx),tapOver(p,ctx),{width:ph.offsetWidth})}

/* ----- the drawing's pieces (world/on-tap.js tapPaint places them) ----- */
var TCP_STRINGS={x:[[.5],[.3,.7],[.12,.5,.88],[.08,.3,.7,.92],[.06,.27,.5,.73,.94]],y:[[24],[16,16],[8,40,8],[6,42,42,6],[4,30,50,30,4]]};
// The float's classes for a plan (its body, picture, place, look, layers, entrance; open: Media's kinds showing)
function tcpClass(plan,open){return" tcp tcp--b-"+plan.body+" tcp--p-"+plan.picture+" tcp--pl-"+plan.place+" tcp--lk-"+plan.look+" tcp--ly-"+plan.layers+" tcp--e-"+plan.entrance+" tcp--sub-"+plan.sub+(open?" tcp--open":"")}
// One button in the plan's look (b {a, icon, word, slot, media}; i its place; over: on a picture; small: a sub-button)
function tcpBtn(p,b,i,plan,o){o=o||{};var sv=b.a==="save",on=sv&&favOn(p.id),w=on?"tap_saved":b.word,md=b.a==="media"&&b.media,open=md&&ui.tap&&ui.tap.media,
    at=' data-tapact="'+b.a+'"'+(sv?' aria-pressed="'+on+'"':"")+(md?' aria-expanded="'+!!open+'"':""),role=actionRole(b.a)||"story",ic=open&&plan.sub!=="inline"?"close":b.icon,lk=o.look||plan.look,h;
  if(lk==="minis")h='<button type="button" class="tcp-mini tcp-mini--'+role+(o.small?" tcp-mini--s":"")+(b.a==="card"?" tcp-mini--main":"")+' tap-b"'+at+' aria-label="'+esc(TXT(w))+'"><span class="tcp-mini__ball">'+uiIcon(ic)+'</span><span class="tcp-mini__word">'+esc(TXT(w))+'</span></button>';
  else if(lk==="chips")h=compHtml("chip",{label:TXT(w),icon:ic,attrs:at,hook:"tcp-chip tap-b"});
  else if(lk==="card")h='<button type="button" class="tcp-kind tap-b"'+at+'>'+uiIcon(ic)+'<span>'+esc(TXT(w))+'</span></button>';
  else if(lk==="pill"&&i===0&&b.a==="card")h=compHtml("button",{label:TXT(w),icon:b.icon,kind:"main",over:!!o.over,attrs:at,hook:"tap-b tap-b--pill"});
  else h=compHtml("iconButton",{icon:ic,fill:on,kind:b.a==="card"?"main":"",over:!!o.over,role:lk==="roles"&&b.a!=="card"?actionRole(b.a):"",label:TXT(w),aria:TXT(w),attrs:at,hook:"tap-b"+(on?" tap-b--on":"")+(lk==="pill"?" tcp-glass":"")});
  return'<span class="tcp-hit" style="--i:'+i+(o.style||"")+'">'+h+'</span>'}
// The place's words: eyebrow, title, line (the line steps aside while Media's kinds show inline)
function tcpWords(p,plan,ent,noLede){var c=wallCat(p),cat=L(c.name),sum=p.soon?TXT("tap_soon_line"):L(p.summary),rs=ent?" "+uiEnterCls("rise"):"";
  return'<span class="tap-words tcp-words">'+(cat?'<small class="tap-cat tcp-eye'+rs+'" style="--i:1">'+uiIcon(c.symbol)+esc(cat)+'</small>':"")+'<b class="tap-name tcp-title'+rs+'" style="--i:2">'+esc(L(p.name))+'</b>'+
    (p.soon?'<span class="tap-soon">'+esc(TXT("tap_soon"))+'</span>':"")+(sum&&!noLede?'<span class="tap-sum tcp-lede'+rs+'" style="--i:3">'+esc(sum)+'</span>':"")+'</span>'}
// The picture in its shape (bleed: under the whole body, its scrim; the rest a part of the body's flow)
function tcpPic(p,plan,ent){var k=plan.picture,st=tapPicture(p);if(k==="none")return"";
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
// The buttons on strings: each at its slot, its string to one knot at the bottom (its point: the line's end)
function tcpStrings(p,plan,btns,ent){var n=Math.min(5,btns.length);if(!n)return"";var W=parseFloat(themeVar("--ts-ontap-panel"))||290,mini=parseFloat(themeVar("--ts-ontap-mini"))||54,H=mini+90,
    X=TCP_STRINGS.x[n-1],Y=TCP_STRINGS.y[n-1],k={x:W/2,y:H},sv="",bs="";
  btns.slice(0,n).forEach(function(b,i){var x=X[i]*W,y=Y[i];var dd="M"+x.toFixed(1)+" "+(y+mini).toFixed(1)+" Q"+(x+(k.x-x)*0.15).toFixed(1)+" "+(y+mini+(H-y-mini)*0.8).toFixed(1)+" "+k.x.toFixed(1)+" "+k.y.toFixed(1);sv+='<path class="tcp-strings__halo" d="'+dd+'"/><path class="tcp-strings__core" d="'+dd+'"/>';
    bs+=tcpBtn(p,b,i,plan,{style:";left:"+x.toFixed(1)+"px;top:"+y.toFixed(1)+"px"})});
  /* not an icon: the strings, drawn from the slots (Unity: a LineRenderer each) */
  return'<div class="tcp-strings" style="width:'+W.toFixed(0)+'px;height:'+H.toFixed(0)+'px"><svg class="tcp-strings__svg" aria-hidden="true" width="'+W.toFixed(0)+'" height="'+H.toFixed(0)+'">'+sv+'</svg>'+bs+'<i class="tcp-knot" aria-hidden="true"></i></div>'}
// The row in the body (one row, never wrapping; chips two by two)
function tcpRow(p,plan,btns,over){return'<div class="tap-row tcp-row">'+btns.map(function(b,i){return tcpBtn(p,b,i,plan,{over:over})}).join("")+'</div>'}
// The body: a Card of the kit (components/surfaces.js) with its picture, its words and, in the body, the row or Media's kinds inline
function tcpBody(p,plan,btns,ent,cls,inner){var open=ui.tap&&ui.tap.media,inl=open&&plan.sub==="inline",bleed=plan.picture==="bleed",row=plan.place==="inbody"&&btns.length?tcpRow(p,plan,btns,bleed):"",
    drawn=ph.classList.contains("ts-style-playful")&&(plan.body==="plaque"||plan.body==="bubble"||plan.body==="card")&&!bleed;
  return compHtml("card",{layout:"tag",kind:"solid",hook:"tcp-body tap-tagp"+(drawn?" ts-drawn":"")+(cls?" "+cls:""),attrs:' data-family="content" data-seed="1"'+(p.soon?' data-tapact="soon"':p.card?' data-tapact="card"':"")+' role="group" aria-label="'+esc(L(p.name))+'"',
    thumbHtml:inner?"":tcpPic(p,plan,ent),wordsHtml:inner||tcpWords(p,plan,ent,inl),actions:(inl?tcpSub(p,plan,btns):row)})}
// The float's inside for a plan: the body (one plate, or Fan-out's three, or Constellation's four), beside it a column or under it the
// strings; Media's kinds over it (arc fan, float up). Returns "" when there is no body (buttons only: the arc is drawn by tapPaint)
function tcpFloatHtml(p,plan,btns,ent){if(plan.body==="none")return"";var bleed=plan.picture==="bleed",h="",open=ui.tap&&ui.tap.media,sub=open&&(plan.sub==="arcfan"||plan.sub==="floatup")?tcpSub(p,plan,btns):"",dim=sub?" tcp-dim":"";
  if(plan.layers==="single")h=tcpBody(p,plan,btns,ent,dim);
  else{var pic=plan.picture==="none"?"":'<div class="tcp-plate tcp-plate--pic'+dim+'">'+tcpPic(p,Object.assign({},plan,{picture:bleed?"strip":plan.picture}),ent)+'</div>',
      words=tcpBody(p,Object.assign({},plan,{picture:"none",place:plan.layers==="fan"?"none":plan.place}),btns,ent,"tcp-plate tcp-plate--words"+dim),
      row=plan.place==="inbody"&&btns.length?'<div class="tcp-plate tcp-plate--btns'+dim+'">'+(plan.layers==="constellation"?'<small class="tcp-list__hd">'+esc(TXT("tap_media"))+'</small>':"")+(open&&plan.sub==="inline"?tcpSub(p,plan,btns):tcpRow(p,plan,btns,false))+'</div>':"";
    if(plan.layers==="constellation"){words=tcpBody(p,Object.assign({},plan,{picture:"none",place:"none"}),btns,ent,"tcp-plate tcp-plate--title"+dim,tcpWords(p,plan,ent,true));
      var sum=L(p.summary),about=sum?'<div class="tcp-plate tcp-plate--about'+dim+'"><span class="tap-sum tcp-lede">'+esc(sum)+'</span></div>':"";h=words+pic+about+row}
    else h=pic+words+row}
  /* beside: Media's kinds stay over the body, never over the column */
  if(plan.place==="beside"&&btns.length){h='<div class="tcp-main">'+h+sub+'</div><div class="tcp-side">'+btns.map(function(b,i){return tcpBtn(p,b,i,plan,{})}).join("")+'</div>';sub=""}
  if(plan.place==="strings"&&btns.length)h+=tcpStrings(p,plan,btns,ent);
  return'<div class="tcp-in"><div class="tcp-idle">'+h+sub+'</div></div>'}
// After it is in the page: the balloon's shape round its words, the Playful frames (RoughFrame), Media's open button kept clear
function tcpFit(f,plan){
  if(plan.body==="balloon"){var b=f.querySelector(".tcp-body");if(b){var w=b.offsetWidth,h=b.offsetHeight,old=b.querySelector(".tcp-balloon");if(old)old.remove();
    /* not an icon: the balloon's outline round its words (Unity: the balloon sprite, 9-sliced across its middle) */
    var d="M"+w/2+",0 C"+w*.8+",0 "+w+","+h*.2+" "+w+","+h*.46+" C"+w+","+h*.74+" "+w*.7+","+h*.94+" "+w*.54+","+h*.985+" L"+w/2+","+h+" L"+w*.46+","+h*.985+" C"+w*.3+","+h*.94+" 0,"+h*.74+" 0,"+h*.46+" C0,"+h*.2+" "+w*.2+",0 "+w/2+",0Z";
    b.insertAdjacentHTML("afterbegin",'<svg class="tcp-balloon" aria-hidden="true" width="'+w+'" height="'+(h+10)+'" viewBox="0 0 '+w+" "+(h+10)+'"><path class="tcp-balloon__shade" d="'+d+'"/><path class="tcp-balloon__face" d="'+d+'"/><path class="tcp-balloon__tie" d="M'+(w/2-5)+","+h+" L"+(w/2+5)+","+h+" L"+(w/2+3)+","+(h+9)+" L"+(w/2-3)+","+(h+9)+'Z"/></svg>')}}
  /* Media's kinds over the body (arc fan, float up) stand just above the row, so they never cover its buttons */
  var ov=f.querySelector(".tcp-over");if(ov){var rw=f.querySelector(".tcp-row,.tcp-strings"),top=rw?rw.getBoundingClientRect().top-f.getBoundingClientRect().top:f.offsetHeight,q=ph.getBoundingClientRect().width/ph.offsetWidth||1;
    ov.style.top="auto";ov.style.bottom=(f.offsetHeight-top/q+(parseFloat(themeVar("--ts-space-2"))||8)).toFixed(0)+"px"}
  if(typeof shapesFit==="function")shapesFit(f)}
// Where the line meets the float: the strings' knot, else the nearest point of its box (phone px of its layer)
function tcpJoint(f,b,A,s){var k=f.querySelector(".tcp-knot");if(!k)return tapNear(b,A.x,A.y);var q=ph.getBoundingClientRect().width/ph.offsetWidth||1,fr=f.getBoundingClientRect(),kr=k.getBoundingClientRect();
  return{x:b.x+(kr.left+kr.width/2-fr.left)/q*s,y:b.y+(kr.top+kr.height/2-fr.top)/q*s}}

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
function tcpLineSvg(A,E,plan,m,s,knot){var kind=plan.line;if(kind==="none"||!E)return"";var R=(plan.marker==="show"?TAP_DECL.ring_show_pt:TAP_DECL.ring_pt)/2*s,dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy)||1;
  var A0={x:A.x+dx/len*R,y:A.y+dy/len*R},base=tcpRoute(A0,E,kind,plan.route,m,s),pts=kind==="spring"?tcpCoil(base,s):base,d=tcpPathD(pts),w=(TAP_DECL.line_pt[kind]||3)*s,hw=w+2*TAP_DECL.halo_pt*s,xr="";
  if(m&&plan.route==="direct"){var segs=[],cur=null;pts.forEach(function(q){var inn=q.x>m.x&&q.x<m.x+m.w&&q.y>m.y&&q.y<m.y+m.h;if(inn){if(!cur){cur=[q];segs.push(cur)}else cur.push(q)}else cur=null});
    segs.forEach(function(sg){if(sg.length>1)xr+='<path class="tcp-line__xray" d="'+tcpPathD(sg)+'" stroke-width="'+Math.max(1.5,w-0.5).toFixed(1)+'" stroke-dasharray="'+(TAP_DECL.xray_dash_pt*s).toFixed(1)+'"/>'})}
  /* not an icon: the line's own drawing (Unity: OnTapLine's LineRenderer, its three bands and the x-ray pass) */
  return'<svg class="tap-line tcp-line tcp-line--'+kind+(m&&plan.route==="direct"?" tcp-line--xray":"")+'" aria-hidden="true">'+
    '<path class="tap-line__halo tcp-line__halo" d="'+d+'" style="stroke-width:'+hw.toFixed(1)+'px"/><path class="tap-line__ink tcp-line__core" d="'+d+'" pathLength="1" style="stroke-width:'+w.toFixed(1)+'px"/>'+
    (kind==="post"||kind==="rod"?'<path class="tcp-line__shine" d="'+d+'" stroke-width="'+(w*0.35).toFixed(1)+'"/>':"")+xr+
    '<circle class="tcp-ring__halo" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+R.toFixed(1)+'" style="stroke-width:'+((2.5+2*TAP_DECL.halo_pt)*s).toFixed(1)+'px"/><circle class="tcp-ring" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+R.toFixed(1)+'" style="stroke-width:'+(2.5*s).toFixed(1)+'px"/>'+(plan.marker==="show"?"":'<circle class="tcp-ring__dot" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+(TAP_DECL.ring_dot_pt/2*s).toFixed(1)+'"/>')+
    '<circle class="tcp-joint'+(knot?" tcp-joint--knot":"")+'" cx="'+E.x.toFixed(1)+'" cy="'+E.y.toFixed(1)+'" r="'+(TAP_DECL.joint_pt/2*s).toFixed(1)+'"/></svg>'}
// A box made of the line's points (the x-ray test, the route check of test15n)
function tcpLinePts(A,E,plan,m,s){var R=TAP_DECL.ring_pt/2*s,dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy)||1;return tcpRoute({x:A.x+dx/len*R,y:A.y+dy/len*R},E,plan.line,plan.route,m,s)}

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
