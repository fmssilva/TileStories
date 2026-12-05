/* The Effects library (round V7e; App › 1.2 Styles › Effects 1.2.5 and each style's Effect defaults 1.2.9): one shared library
   D.app.effects {motion, sound, haptic} for every style; a style only picks its default per role (D.theme.styles[i].effects); a part picks
   "From the style", a preset or + New… (its component option, source "effect:<role>"); a page template names its effects by role.
   - motion: every preset once (the UI's enter, exit, press, attention, page, carousel and parallax presets and the card's 4.4 looks, merged:
     one record a name). A record holds Unity's fields (family, motionKind: its motion kind in services/motion.js MOTION_KINDS, which decides its
     Reduce Motion form; keyframes in token terms; durationToken, easeToken, distanceToken...; provisional) and, when the card's engine plays
     it (card/motion.js, media/gallery.js), the card's knobs (type, from, dist, dur, ease...). cls: the Lab's keyframe class (services/motion.css).
   - sound: the named UI sounds (Lab: a draft file in sfx/ui/, else Web Audio; Unity: ui_<id>.ogg); haptic: the named patterns (ms on, off...).
   Unity: EffectLibrary (Services/Runtime/Records/EffectLibraryRecords.cs), EffectLibraryDefaults (its keys follow this export:
   _6.13 kit's effects.json), EffectRoles, EffectRoleRule (a part's pick -> its preset). */
var FX_K=function(at,o){return Object.assign({at:at,opacity:1,x:0,y:0,scaleX:1,scaleY:null,rotateDeg:0},o||{})};
var FX_CARD_RED={from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},FX_TURN_RED={style:"fade",dur:"fade"};
D.app.effects={
 motion:[
  /* the shared enter and exit presets (round L1b, final) merged with the card's looks of the same name (Rise, Pop, Fade): one value each,
     the card's knobs on the same tokens (dist = --ts-space-3, dur = the duration token's ms) */
  {id:"rise",name:"Rise",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,y:1}),FX_K(1)],durationToken:"--ts-duration-slow",easeToken:"--ts-ease",distanceToken:"--ts-space-3",cls:"rise",uses:"a page's blocks, a card's lines",
   type:"entrance",from:"below",dist:12,dur:360,ease:"out",stagger:70,pieces:"whole",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"pop",name:"Pop",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,scaleX:0.92}),FX_K(1)],durationToken:"--ts-duration-pop",easeToken:"--ts-ease-emphasis",staggerToken:"--ts-stagger",cls:"pop",uses:"a button row (staggered), a badge, the mascot's bubble from its tail",
   type:"entrance",from:"scale",dist:0,dur:280,ease:"overshoot",stagger:50,pieces:"whole",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"fade",name:"Fade",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0}),FX_K(1)],durationToken:"--ts-duration",easeToken:"--ts-ease",cls:"fade",uses:"an overlay's scrim, a caption",
   type:"entrance",from:"none",dist:0,dur:220,ease:"out",stagger:0,pieces:"whole",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"grow",name:"Grow from its anchor",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,scaleX:0.6}),FX_K(1)],durationToken:"--ts-duration-slow",easeToken:"--ts-ease-emphasis",atAnchor:true,cls:"grow",uses:"On tap from its marker, a bubble from its tail"},
  {id:"reveal",name:"Reveal",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,y:1}),FX_K(1)],durationToken:"--ts-duration-reveal",easeToken:"--ts-ease-emphasis-out",unit:"element",cls:"reveal",uses:"On tap's picture through its arch, an entry picture"},
  {id:"drop",name:"Drop in",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,y:-1}),FX_K(1)],durationToken:"--ts-duration-slower",easeToken:"--ts-ease-land",distanceToken:"--ts-space-6",cls:"drop",uses:"the mascot stepping out on Hello"},
  {id:"slide",name:"Slide from its edge",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,y:-1}),FX_K(1)],durationToken:"--ts-duration",easeToken:"--ts-ease",distanceToken:"--ts-space-3",cls:"slide",uses:"a system notice, a toast"},
  {id:"side",name:"Alternate sides",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,x:-1,rotateDeg:-1}),FX_K(1)],durationToken:"--ts-duration-slow",easeToken:"--ts-ease-emphasis-out",distanceToken:"--ts-space-6",tiltToken:"--ts-tilt",alternates:true,cls:"side",uses:"Playful's cards in a list (every other one from the right)"},
  {id:"bounce_in",name:"Bounce in",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,scaleX:0.6}),FX_K(0.25,{scaleX:0.7}),FX_K(0.7,{scaleX:1.07}),FX_K(1)],durationToken:"--ts-duration-reveal",easeToken:"--ts-ease",cls:"bounce-in",provisional:true,uses:"Balloons' content"},
  {id:"bounce_anchor",name:"Bounce from its anchor",family:"enter",motionKind:"entrance",keyframes:[FX_K(0,{opacity:0,scaleX:0.6}),FX_K(0.25,{scaleX:0.7}),FX_K(0.7,{scaleX:1.07}),FX_K(1)],durationToken:"--ts-duration-reveal",easeToken:"--ts-ease",atAnchor:true,cls:"bounce-anchor",provisional:true,uses:"Balloons' panels from their button"},
  {id:"exit_fade",name:"Exit fade",family:"exit",motionKind:"entrance",keyframes:[FX_K(0),FX_K(1,{opacity:0})],durationToken:"--ts-duration-exit",easeToken:"--ts-ease-exit",cls:"fade",uses:"every exit (about 60 % of its entrance)"},
  {id:"shrink_away",name:"Shrink away",family:"exit",motionKind:"entrance",keyframes:[FX_K(0),FX_K(1,{opacity:0,scaleX:0.9})],durationToken:"--ts-duration-exit",easeToken:"--ts-ease-exit",cls:"shrink-away",provisional:true,uses:"Balloons' exits"},
  /* press: the motion only (the press shade and the lip's look stay the component's USS) */
  {id:"dim_shrink",name:"Dim and shrink",family:"press",motionKind:"feedback",keyframes:[FX_K(0),FX_K(0.3,{scaleX:0.97}),FX_K(1)],durationToken:"--ts-duration-release",easeToken:"--ts-ease",cls:"dim",provisional:true,uses:"Glass' buttons: 3 % smaller under the press shade"},
  {id:"lip_down",name:"Lip down",family:"press",motionKind:"feedback",keyframes:[FX_K(0),FX_K(0.3,{y:1}),FX_K(1)],durationToken:"--ts-duration-release",easeToken:"--ts-ease",distanceToken:"--ts-lip-m",cls:"lip",provisional:true,uses:"Balloons' buttons sink into their lip"},
  {id:"squash",name:"Squash",family:"press",motionKind:"feedback",keyframes:[FX_K(0),FX_K(0.3,{scaleX:1.04,scaleY:0.94}),FX_K(1)],durationToken:"--ts-duration-release",easeToken:"--ts-ease",cls:"squash",provisional:true,uses:"an option for a playful press"},
  /* attention: Shine merged with the card's emphasis look of that name */
  {id:"shine",name:"Shine",family:"attention",motionKind:"cue",keyframes:[FX_K(0),FX_K(0.5,{scaleX:1.03}),FX_K(1)],durationToken:"--ts-duration-pulse",easeToken:"--ts-ease-in-out",cls:"shine",uses:"a new thing to look at, once",
   type:"emphasis",style:"shine",dur:1800,calm:"still",reduced:"still",still:"the part at rest",cost:"light",cue:"view"},
  {id:"wiggle",name:"Wiggle",family:"attention",motionKind:"cue",keyframes:[FX_K(0),FX_K(0.2,{rotateDeg:3}),FX_K(0.4,{rotateDeg:-3}),FX_K(0.6,{rotateDeg:3}),FX_K(0.8,{rotateDeg:-3}),FX_K(1)],durationToken:"--ts-duration-slower",easeToken:"--ts-ease-in-out",cls:"wiggle",provisional:true,uses:"Balloons' nudge, once"},
  /* page: card/page-open.js plays them (open on --ts-duration-page-open, close on --ts-duration-page-close); factor = the overshoot */
  {id:"zoom_preview",name:"Zoom from its preview",family:"page",motionKind:"transition",keyframes:[],durationToken:"--ts-duration-page-open",easeToken:"--ts-ease",factor:0,uses:"a page out of its preview and back"},
  {id:"pop_page",name:"Pop page",family:"page",motionKind:"transition",keyframes:[],durationToken:"--ts-duration-page-open",easeToken:"--ts-ease",factor:0.03,provisional:true,uses:"Balloons' pages: the zoom lands 3 % past and settles"},
  /* the card's 4.4 looks: entrances, carousel turns (media/gallery.js), scroll effects, emphasis, by itself, imported */
  {id:"slide_in",name:"Slide In",family:"enter",motionKind:"entrance",type:"entrance",from:"left",dist:40,dur:450,ease:"out",stagger:70,pieces:"whole",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"tilt",name:"Tilt In",family:"enter",motionKind:"entrance",type:"entrance",from:"below",dist:24,dur:520,ease:"spring",stagger:80,pieces:"whole",rot:-4,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"wipe",name:"Wipe",family:"enter",motionKind:"entrance",type:"entrance",from:"wipe",dist:0,dur:700,ease:"out",stagger:120,pieces:"whole",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"words",name:"Build by Words",family:"enter",motionKind:"entrance",type:"entrance",from:"below",dist:10,dur:380,ease:"out",stagger:45,pieces:"words",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"letters",name:"Build by Letters",family:"enter",motionKind:"entrance",type:"entrance",from:"below",dist:8,dur:300,ease:"overshoot",stagger:18,pieces:"letters",rot:0,calm:"same",reduced:FX_CARD_RED,still:"the part in its place",cost:"light",cue:"view"},
  {id:"swipe",name:"Swipe",family:"carousel",motionKind:"transition",durationToken:"--ts-duration-slow",easeToken:"--ts-ease",type:"transition",style:"slide",dur:450,ease:"out",calm:"same",reduced:FX_TURN_RED,still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"cube",name:"Cube",family:"carousel",motionKind:"transition",type:"transition",style:"cube",dur:650,ease:"inout",calm:"same",reduced:FX_TURN_RED,still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"card_deck",name:"Card Deck",family:"carousel",motionKind:"transition",durationToken:"--ts-duration-slow",easeToken:"--ts-ease",type:"transition",style:"deck",dur:600,ease:"out",calm:"same",reduced:FX_TURN_RED,still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"flip",name:"Flip",family:"carousel",motionKind:"transition",type:"transition",style:"flip",dur:650,ease:"inout",calm:"same",reduced:FX_TURN_RED,still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"cross_fade",name:"Cross-fade",family:"carousel",motionKind:"transition",durationToken:"--ts-duration",easeToken:"--ts-ease",type:"transition",style:"fade",dur:500,ease:"inout",calm:"same",reduced:FX_TURN_RED,still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"zoom_through",name:"Zoom Through",family:"carousel",motionKind:"transition",type:"transition",style:"zoom",dur:550,ease:"out",calm:"same",reduced:FX_TURN_RED,still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"parallax",name:"Parallax",family:"parallax",motionKind:"scroll effect",factor:0.18,type:"scroll",style:"parallax",calm:"same",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},
  {id:"parallax_soft",name:"Parallax soft",family:"parallax",motionKind:"scroll effect",factor:0.1,type:"scroll",style:"parallax",calm:"same",reduced:"still",still:"the picture at rest",cost:"light",cue:"view",provisional:true},
  {id:"zoom",name:"Zoom with the scroll",motionKind:"scroll effect",type:"scroll",style:"zoom",factor:0.08,calm:"same",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},
  {id:"scalein",name:"Grow In",motionKind:"scroll effect",type:"scroll",style:"scalein",factor:0.12,calm:"same",reduced:"still",still:"the part in its place",cost:"light",cue:"view"},
  {id:"self_zoom",name:"Slow Zoom",motionKind:"ambient loop",type:"self",style:"zoom",dur:28000,calm:"still",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},
  {id:"self_pan",name:"Pan",motionKind:"ambient loop",type:"self",style:"pan",dur:26000,calm:"still",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},
  {id:"pulse",name:"Pulse",family:"attention",motionKind:"ambient loop",type:"emphasis",style:"pulse",dur:1800,calm:"still",reduced:"still",still:"the part at rest",cost:"light",cue:"view"},
  {id:"float",name:"Float",family:"attention",motionKind:"ambient loop",type:"emphasis",style:"float",dur:2600,calm:"still",reduced:"still",still:"the part at rest",cost:"light",cue:"view"},
  {id:"im_tile",name:"Azulejo Draws Itself",motionKind:"entrance",type:"imported",source:"lottie",trigger:"enter",file:"azulejo_draw.json",calm:"same",reduced:"still",still:"its last frame",cost:"medium",cue:"view"},
  {id:"im_ship",name:"Caravel Sails In",motionKind:"scroll effect",type:"imported",source:"rive",trigger:"scrub",file:"caravel.riv",motion:"scroll effect",calm:"same",reduced:"still",still:"its first frame",cost:"medium",cue:"view"},
  {id:"im_dust",name:"Gold Dust",motionKind:"ambient loop",type:"imported",source:"video",trigger:"loop",file:"gold_dust.webm",motion:"ambient loop",calm:"still",reduced:"still",still:"one still frame",cost:"medium",cue:"view"},
  {id:"im_door",name:"Palace Door Opens",motionKind:"transition",type:"imported",source:"unity",trigger:"tap",file:"PalaceDoor.prefab",motion:"transition",calm:"same",reduced:"still",still:"the door shown open",cost:"medium",cue:"tap"}],
 /* the named UI sounds (each a look asset, its own volume under the app's; Pop and Boop: drafts of tools/cue_wavs.py) */
 sound:[{id:"tick",name:"Tick",vol:1,file:"ui/tick.wav"},{id:"pop",name:"Pop",vol:1,file:"ui/pop.wav",provisional:true},{id:"open",name:"Open",vol:1,file:"ui/open.wav"},{id:"boop",name:"Boop",vol:1,file:"ui/boop.wav",provisional:true},
  {id:"found",name:"Found",vol:1,file:"ui/found.wav"},{id:"reward",name:"Reward chime",vol:1,file:"ui/reward.wav"},{id:"hmm",name:"Hmm (soft oops)",vol:1,file:"ui/hmm.wav"},{id:"page",name:"Page turn",vol:1,file:"ui/page.wav"},
  {id:"whoosh",name:"Whoosh",vol:1},{id:"chime",name:"Chime",vol:1},{id:"buzz",name:"Soft buzz",vol:1},{id:"stamp",name:"Stamp",vol:1},{id:"ping",name:"Ping",vol:1},{id:"knock",name:"Knock on the glass",vol:1},
  {id:"rumble",name:"Low rumble",vol:1},{id:"listen_up",name:"Mic opens (a rising note)",vol:1},{id:"listen_down",name:"Mic closes (a falling note)",vol:1},{id:"rise_tick",name:"Rise tick",vol:1}],
 /* the named haptics: each a pattern in ms (on, off, on...); Unity: HapticKind (Android VibrationEffect.createWaveform, iOS UIImpactFeedbackGenerator) */
 haptic:[{id:"none",name:"None",ms:[]},{id:"selection",name:"Selection tick",ms:[8]},{id:"light",name:"Light",ms:[12]},{id:"medium",name:"Medium",ms:[22]},{id:"heavy",name:"Heavy",ms:[40]},
  {id:"success",name:"Success",ms:[14,60,22]},{id:"reward",name:"Reward (success twice)",ms:[14,60,22,90,14,60,22]},{id:"warning",name:"Warning",ms:[30,50,30]},{id:"double",name:"Double knock",ms:[14,90,14]},{id:"rumble",name:"Rumble",ms:[36,40,24]}]};

/* ----- the roles: what a style picks a default for (1.2.9), a part picks for itself, a template names (Unity: EffectRoles) ----- */
var FX_ROLES=[["enter_content","Content enters","motion","enter"],["enter_panel","A panel enters","motion","enter"],["enter_list","A list enters","motion","enter"],
  ["exit","Something leaves","motion","exit"],["press","A press","motion","press"],["attention","Attention","motion","attention"],["page","A page opens","motion","page"],
  ["carousel_turn","A carousel turns","motion","carousel"],["parallax","Parallax","motion","parallax"],["tap_sound","Tap sound","sound"],["open_sound","Open sound","sound"],
  ["success_sound","Success sound","sound"],["press_haptic","Press haptic","haptic"],["success_haptic","Success haptic","haptic"]];
var FX_FAMILY_NAME={enter:"Enter",exit:"Exit",press:"Press",attention:"Attention",page:"Page open",carousel:"Carousel turn",parallax:"Parallax"};
/* each style's defaults (1.2.9): Glass calm (no overshoot), Balloons bouncy; a new style copies its base's with the rest of the record */
var FX_STYLE_DEFAULTS={
  glass:{enter_content:"rise",enter_panel:"grow",enter_list:"rise",exit:"exit_fade",press:"dim_shrink",attention:"shine",page:"zoom_preview",carousel_turn:"swipe",parallax:"parallax",
    tap_sound:"tick",open_sound:"open",success_sound:"found",press_haptic:"selection",success_haptic:"success"},
  balloons:{enter_content:"bounce_in",enter_panel:"bounce_anchor",enter_list:"side",exit:"shrink_away",press:"lip_down",attention:"wiggle",page:"pop_page",carousel_turn:"card_deck",parallax:"parallax_soft",
    tap_sound:"pop",open_sound:"boop",success_sound:"reward",press_haptic:"light",success_haptic:"reward"}};
((D.theme&&D.theme.styles)||[]).forEach(function(s){if(!s.effects&&FX_STYLE_DEFAULTS[s.key])s.effects=Object.assign({},FX_STYLE_DEFAULTS[s.key])});

// One role's entry [id, name, channel, family]
function fxRole(r){return FX_ROLES.filter(function(x){return x[0]===r})[0]}
// One preset of a channel by id
function fxPreset(ch,id){return byId(D.app.effects[ch],id)}
// The card's looks of one 4.4 type (its engine's records), in the library's order
function fxCardLooks(type){return D.app.effects.motion.filter(function(m){return m.type===type})}
// The presets a role may pick: its channel's (a motion role: its family's presets the UI can play: a keyframe class, or the page, carousel or parallax engine)
function fxChoices(r){var x=fxRole(r);if(x[2]!=="motion")return D.app.effects[x[2]].filter(function(p){return p.id!=="none"});
  return D.app.effects.motion.filter(function(m){return m.family===x[3]&&(m.cls||x[3]==="page"||x[3]==="carousel"||x[3]==="parallax")})}
// The style the phone shows now (the scope bar's Theme's style, else the visitor's)
function fxStyleNow(){var t=profileDims(typeof scopeBarProfile==="function"?scopeBarProfile():P.profile).theme;return themeStyle(themeStyleOf(t))||D.theme.styles[0]}
// A style's default for one role (a style without its own: its base's)
function fxStyleRole(s,r){var n=0;while(s&&!(s.effects&&s.effects[r])&&s.base&&n++<8)s=themeStyle(s.base);return s&&s.effects?s.effects[r]:""}
// A pick resolved: "style" (or empty) -> the style's default for the role, else the preset itself (EffectRoleRule)
function fxResolve(r,pick,s){return!pick||pick==="style"?fxStyleRole(s||fxStyleNow(),r):pick}
// A component's pick for one role, resolved for the phone now
function fxOfPart(id,key,r){var v=COMPONENTS[id]&&compOption(id,key)?compOpt(id,key):"style";return fxResolve(r,v)}
/* a component's effect pick (its option, source "effect:<role>"): From the style (the default), a preset of the role's, or + New… */
function fxPickOption(key,role,label,help){return{key:key,label:label,source:"effect:"+role,role:role,def:"style",
  help:(help||"The part's "+label.toLowerCase()+".")+" From the style: the style's Effect defaults (1.2.9); a preset here shows set here ↺. + New… copies the preset into 1.2.5. Unity: EffectRoleRule."}}
// The entrance class a part plays for its resolved enter pick (uiEnterCls's preset: its keyframe class; "none" when it has none)
function fxEnterCls(id,key,r){var m=fxPreset("motion",fxOfPart(id,key,r));return m&&m.cls?m.cls:"none"}
// The press class a part wears for its resolved press preset (services/motion.css ts-press--<cls>)
function fxPressCls(id){var m=fxPreset("motion",fxOfPart(id,"press","press"));return m&&m.cls?"ts-press--"+m.cls:""}
// The Reduce Motion form of a motion preset: its motion kind's under Reduced (services/motion.js), said in words
function fxReducedOf(m){if(m.family==="press")return"Still (the shade stays)";var k=MOTION_KINDS[m.motionKind]||MOTION_KINDS.entrance,v=k.level[2];return v==="reduced"?(D.app.motion.reduced==="cut"?"Cut":"0.2 s fade"):v==="off"?"Off":v==="still"?"Still":v==="cut"?"Cut":v==="hold"?"Hold, then fade":"Plays"}
// The styles that take a preset of one channel by default, by name ("" when none)
function fxDefaultIn(id,ch){var out=[];D.theme.styles.forEach(function(s){FX_ROLES.forEach(function(r){if(r[2]===ch&&s.effects&&s.effects[r[0]]===id&&out.indexOf(s.name)<0)out.push(s.name)})});return out.join(", ")}
// Play one motion preset on an element (its keyframe class, once; a press preset presses it): the Editor's ▸ and the demos
function fxPlay(el,id){var m=fxPreset("motion",id);if(!el||!m)return false;
  var cls=m.family==="press"?["ts-press--"+m.cls,"ts-btn--pressed"]:m.family==="exit"?["ts-exit--"+m.cls]:m.family==="attention"?["ts-attn--"+m.cls]:m.cls?["ts-enter","ts-enter--"+m.cls]:[];
  if(!cls.length)return false;el.classList.remove.apply(el.classList,cls);void el.offsetWidth;el.classList.add.apply(el.classList,cls);
  setTimeout(function(){el.classList.remove.apply(el.classList,m.family==="press"?["ts-btn--pressed"]:cls)},Math.max(400,themeMs(m.durationToken||"--ts-duration")+200));return true}
// Play any preset of a channel (sound: through the Editor's preview; haptic: through buzz, the visitor's switches kept)
function fxTry(ch,id,el){if(ch==="sound"){ui.fbLast={id:"fx",snd:playSound(id,true)?id:null};return!!ui.fbLast.snd}if(ch==="haptic")return buzz(id);return fxPlay(el,id)}
/* the kit's press (round L1c; V7e: by role): every button and icon button of the phone answers with the Tap cue, its sound the part's
   Press sound pick (the style's Tap sound) and its haptic the part's Press haptic pick (the style's Press haptic) */
function fxPressFeedback(b){feedback("tap",{snd:fxOfPart("button","pressSound","tap_sound"),hap:fxOfPart("button","pressHaptic","press_haptic")})}
