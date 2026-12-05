/* The state's four roots (STATE_MAP.md, one row per old key):
   D   what the author sets: the Editor writes it and Undo / Redo steps through it (core/undo.js). Each part is named after the
       Unity asset or class that will hold it; the modules fill their parts.
   P   the visitor's profile and choices: Settings, the onboarding, the tour's own buttons. It never writes D; Forget clears it.
   ui  what is happening now: the phone's view and stop, the Editor's tab, selection and foldouts, timers.
   LAB the Lab's own tools, never ported: Test, the preview bar, the self-test, the probe.
   Set here: the Block Library's motions, interactions, effects, element styles and patterns, and the roots' first values. */
var uid=200;function nid(p){return p+(++uid)}
/* the guide's default voice set, by its id (the developer: the voice the Ribeira Palace's tour is told in) */
var VOICE_DEFAULT="azure-ryan-duarte";
var D={
 guide:{       /* new: the guide-config asset (GuideConfig): guide/tour.js and the guide's modules */
  /* the voice (GuideConfig.voice, a GuideVoiceSettings; services/voice.js resolves it, VOICE_MAP.md §2):
     set     a VoiceSet id, or "device" (the phone's voice for every line and answer)
     live    the live voice: provider "set" (the set's provider and voices) | "azure" | "eleven" | "device"; ids per language when
             the provider is not the set's; the ElevenLabs model
     device  the device voice per language, "" = the best for the accent
     noRec   a line the set has not recorded: "voice" (live when its key is here, else the device) | "silent" (the words on screen)
     speed   the author's speed; speeds: the AudioSpeedRule preset (narration | wide | off) the chip and Settings offer
     answers spoken: the answers read aloud */
  voice:{set:VOICE_DEFAULT,live:{provider:"set",ids:{},model:"eleven_flash_v2_5"},device:{en:"",pt:""},noRec:"voice",speed:1,speeds:"wide",answers:{spoken:true}}},
 agent:{},     /* new: the guide-config asset, its Ask part: agent/agent.js */
 tour:{},      /* new: the tour per marker (GuideTour): the script, the tours, the games' words, the jokes, Ask's suggestions */
 guidance:{},  /* new: the GuidanceCatalog asset: guidance/catalog.js */
 card:{},      /* config.json card_settings (CardConfigData.CardSettings: sections, components, locate): card/sections.js and others */
 poi:{},       /* config.json POIData / POICardData, the open point's: core/content.js, card/hero.js */
 wall:{},      /* config.json WallConfigData: the points, the languages, the terms, the audiences */
 words:{},     /* CardStrings.asset (the CardStringTable): core/words.js */
 app:{        /* config.json app settings (W's App tab): the audiences, the times, the onboarding (core/profile.js) */
  /* what the visitor may change in Settings (W's D.app.settings; each switched in its element, App › 1.3 Settings shows them): guide = the guide's choices in Settings › The guide,
     each offered or not; language = Settings › Language (shown with 2 languages or more) */
  settings:{areas:[{section:"visit"},{section:"look"},{section:"wall"},{section:"sound"},{section:"downloads"},{section:"guide"},{section:"help"}],wall:true,sound:true,help:true,guide:{voice:true,speed:true,captions:true,music:true,mascot:false},language:true,downloads:true,ambience:true}},
 blocks:{family:"rise",replay:"every",   /* config.json card_settings: the Block Library */
 motions:[
  {id:"rise",name:"Rise",type:"entrance",from:"below",dist:18,dur:420,ease:"out",stagger:70,pieces:"whole",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"slide",name:"Slide In",type:"entrance",from:"left",dist:40,dur:450,ease:"out",stagger:70,pieces:"whole",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"pop",name:"Pop",type:"entrance",from:"scale",dist:0,dur:420,ease:"overshoot",stagger:50,pieces:"whole",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"fade",name:"Fade",type:"entrance",from:"none",dist:0,dur:500,ease:"out",stagger:0,pieces:"whole",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"tilt",name:"Tilt In",type:"entrance",from:"below",dist:24,dur:520,ease:"spring",stagger:80,pieces:"whole",rot:-4,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"wipe",name:"Wipe",type:"entrance",from:"wipe",dist:0,dur:700,ease:"out",stagger:120,pieces:"whole",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"words",name:"Build by Words",type:"entrance",from:"below",dist:10,dur:380,ease:"out",stagger:45,pieces:"words",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"letters",name:"Build by Letters",type:"entrance",from:"below",dist:8,dur:300,ease:"overshoot",stagger:18,pieces:"letters",rot:0,calm:"same",reduced:{from:"none",dist:0,rot:0,stagger:0,pieces:"whole",dur:"fade"},still:"the part in its place",cost:"light",cue:"view"},
  {id:"t_slide",name:"Swipe",type:"transition",style:"slide",dur:450,ease:"out",calm:"same",reduced:{style:"fade",dur:"fade"},still:"the next picture, shown at once",cost:"light",cue:"tap"},{id:"t_cube",name:"Cube",type:"transition",style:"cube",dur:650,ease:"inout",calm:"same",reduced:{style:"fade",dur:"fade"},still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"t_deck",name:"Card Deck",type:"transition",style:"deck",dur:600,ease:"out",calm:"same",reduced:{style:"fade",dur:"fade"},still:"the next picture, shown at once",cost:"light",cue:"tap"},{id:"t_flip",name:"Flip",type:"transition",style:"flip",dur:650,ease:"inout",calm:"same",reduced:{style:"fade",dur:"fade"},still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"t_fade",name:"Cross-fade",type:"transition",style:"fade",dur:500,ease:"inout",calm:"same",reduced:{style:"fade",dur:"fade"},still:"the next picture, shown at once",cost:"light",cue:"tap"},{id:"t_zoom",name:"Zoom Through",type:"transition",style:"zoom",dur:550,ease:"out",calm:"same",reduced:{style:"fade",dur:"fade"},still:"the next picture, shown at once",cost:"light",cue:"tap"},
  {id:"parallax",name:"Parallax",type:"scroll",style:"parallax",factor:0.18,calm:"same",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},{id:"zoom",name:"Zoom with the scroll",type:"scroll",style:"zoom",factor:0.08,calm:"same",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},{id:"scalein",name:"Grow In",type:"scroll",style:"scalein",factor:0.12,calm:"same",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},
  {id:"self_zoom",name:"Slow Zoom",type:"self",style:"zoom",dur:28000,calm:"still",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},{id:"self_pan",name:"Pan",type:"self",style:"pan",dur:26000,calm:"still",reduced:"still",still:"the picture at rest",cost:"light",cue:"view"},
  {id:"shine",name:"Shine",type:"emphasis",style:"shine",dur:2400,calm:"still",reduced:"still",still:"the part at rest",cost:"light",cue:"view"},{id:"pulse",name:"Pulse",type:"emphasis",style:"pulse",dur:1800,calm:"still",reduced:"still",still:"the part at rest",cost:"light",cue:"view"},{id:"float",name:"Float",type:"emphasis",style:"float",dur:2600,calm:"still",reduced:"still",still:"the part at rest",cost:"light",cue:"view"},
  {id:"im_tile",name:"Azulejo Draws Itself",type:"imported",source:"lottie",trigger:"enter",file:"azulejo_draw.json",calm:"same",reduced:"still",still:"its last frame",cost:"medium",cue:"view"},
  {id:"im_ship",name:"Caravel Sails In",type:"imported",source:"rive",trigger:"scrub",file:"caravel.riv",motion:"scroll effect",calm:"same",reduced:"still",still:"its first frame",cost:"medium",cue:"view"},
  {id:"im_dust",name:"Gold Dust",type:"imported",source:"video",trigger:"loop",file:"gold_dust.webm",motion:"ambient loop",calm:"still",reduced:"still",still:"one still frame",cost:"medium",cue:"view"},
  {id:"im_door",name:"Palace Door Opens",type:"imported",source:"unity",trigger:"tap",file:"PalaceDoor.prefab",motion:"transition",calm:"same",reduced:"still",still:"the door shown open",cost:"medium",cue:"tap"}],
 inter:[
  {id:"flip",name:"Tap to Flip",o:{dur:600},h:"A card turns to show its second side."},
  {id:"hold",name:"Hold to Reveal",o:{hold:900},h:"Press and hold: a ring fills, then the picture appears (a small game of patience)."},
  {id:"compare",name:"Drag to Compare",o:{start:50},h:"A slider uncovers one picture over another."},
  {id:"deck",name:"Swipe Deck",o:{throwd:120},h:"Throw the top card aside to see the next."},
  {id:"scrub",name:"Scroll Scrub",o:{steps:3},h:"The picture stays pinned while words scroll past it and change it (scrollytelling)."},
  {id:"tiltlook",name:"Tilt to Look",o:{strength:12},h:"The picture moves with the phone's tilt (here: with the pointer)."},
  {id:"choice",name:"Choice Point",o:{},h:"The visitor picks which thread to follow."},
  {id:"hotspots",name:"Tap Hotspots",o:{},h:"Pins on a picture open short notes."}],
 effects:[
  {id:"e_wave",grp:"edge",name:"Wave",o:{h:30,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},{id:"e_multiwave",grp:"edge",name:"Multi Wave",o:{h:40,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},
  {id:"e_torn",grp:"edge",name:"Torn Paper",o:{h:22,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},{id:"e_arches",grp:"edge",name:"Arcade Arches",o:{h:34,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},
  {id:"e_skyline",grp:"edge",name:"Lisbon Skyline",o:{h:46,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},{id:"e_diamonds",grp:"edge",name:"Diamond Frame",o:{h:30,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},
  {id:"e_calcada",grp:"edge",name:"Calçada Waves",o:{h:30,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},{id:"e_tiles",grp:"edge",name:"Tile Row",o:{h:24,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},{id:"e_mosaic",grp:"edge",name:"Mosaic Strip",o:{h:28,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},
  {id:"l_hair",grp:"line",name:"Hairline",o:{colour:"neutral"},calm:"same",reduced:"same",still:"the line itself (it never moves)",cost:"none",cue:"card"},{id:"l_tile",grp:"line",name:"Tile Ornament",o:{colour:"family"},calm:"same",reduced:"same",still:"the line itself (it never moves)",cost:"none",cue:"card"},{id:"l_fleur",grp:"line",name:"Fleur",o:{colour:"family"},calm:"same",reduced:"same",still:"the line itself (it never moves)",cost:"none",cue:"card"},
  {id:"l_diamond",grp:"line",name:"Diamond",o:{colour:"family"},calm:"same",reduced:"same",still:"the line itself (it never moves)",cost:"none",cue:"card"},{id:"l_scroll",grp:"line",name:"Scroll Ends",o:{colour:"family"},calm:"same",reduced:"same",still:"the line itself (it never moves)",cost:"none",cue:"card"},{id:"l_dots",grp:"line",name:"Dots and Star",o:{colour:"family"},calm:"same",reduced:"same",still:"the line itself (it never moves)",cost:"none",cue:"card"},
  {id:"x_fade",grp:"light",name:"Fade",o:{h:60},calm:"same",reduced:"same",still:"the light itself (it never moves)",cost:"none",cue:"card"},{id:"x_tone",grp:"light",name:"Tone",o:{spread:1},calm:"same",reduced:"same",still:"the light itself (it never moves)",cost:"none",cue:"card"},
  {id:"x_reveal",grp:"moving",name:"Reveal",o:{},motion:"entrance",calm:"same",reduced:"still",still:"every tile shown",cost:"light",cue:"view"},{id:"x_drift",grp:"moving",name:"Drift",o:{speed:10},calm:"still",reduced:"still",still:"the strip at rest",cost:"light",cue:"view"},
  {id:"e_own",grp:"edge",name:"Own strip picture",o:{h:24,colour:"family"},calm:"same",reduced:"same",still:"the strip itself (it never moves)",cost:"none",cue:"card"},{id:"x_glass",grp:"light",name:"Living glass",o:{},calm:"same",reduced:"same",still:"the light itself (it never moves)",cost:"none",cue:"card"},{id:"x_rim",grp:"light",name:"Rim light",o:{},calm:"same",reduced:"same",still:"the light itself (it never moves)",cost:"none",cue:"card"}],
 styles:{
  title:[{id:"st1",name:"Display",o:{tone:"neutral",size:"m",align:"start"},enter:"family",def:true},{id:"st2",name:"Display Centred",o:{tone:"neutral",size:"l",align:"centre"},enter:"letters"}],
  eyebrow:[{id:"st3",name:"Tracked Caps",o:{tone:"family",align:"start"},enter:"family",def:true},{id:"st4",name:"Accent Caps",o:{tone:"accent",align:"start"},enter:"wipe"}],
  heading:[{id:"st5",name:"Section",o:{tone:"neutral",size:"m",rule:"off"},enter:"family",def:true},{id:"st6",name:"Chapter",o:{tone:"neutral",size:"l",rule:"on"},enter:"words"}],
  lede:[{id:"st7",name:"Lede",o:{size:"m",align:"start"},enter:"family",def:true}],
  paragraph:[{id:"st8",name:"Body",o:{dropcap:"off"},enter:"family",def:true},{id:"st9",name:"Opening",o:{dropcap:"on"},enter:"fade"}],
  callout:[{id:"st10",name:"Family Box",o:{tone:"family",size:"m",calltap:"none"},enter:"pop",def:true},{id:"st11",name:"Quiet Note",o:{tone:"neutral",size:"s",calltap:"none"},enter:"family"},{id:"st28",name:"Flip Card",o:{tone:"family",size:"m",calltap:"flip"},enter:"pop"}],
  pull_quote:[{id:"st12",name:"Serif Large",o:{variant:"serif"},enter:"words",def:true},{id:"st13",name:"Minimal",o:{variant:"minimal"},enter:"slide"}],
  list:[{id:"st14",name:"Bullets",o:{marker:"bullets"},enter:"family",def:true},{id:"st15",name:"Numbered",o:{marker:"numbers"},enter:"tilt"}],
  picture:[{id:"st16",name:"Inset",o:{width:"inset",frame:"rect",pictap:"none"},enter:"family",scroll:"none",def:true},{id:"st17",name:"Full Bleed",o:{width:"bleed",frame:"rect",pictap:"none"},enter:"fade",scroll:"parallax"},
   {id:"st18",name:"Arch Window",o:{width:"inset",frame:"arch",pictap:"none"},enter:"pop",scroll:"zoom"},{id:"st29",name:"Hidden Treasure",o:{width:"inset",frame:"rect",pictap:"hold"},enter:"fade",scroll:"none"},{id:"st30",name:"Window Tilt",o:{width:"inset",frame:"rect",pictap:"tilt"},enter:"family",scroll:"none"}],
  picture_pair:[{id:"st19",name:"Side by Side",o:{width:"inset"},enter:"family",scroll:"none",def:true}],
  carousel:[{id:"st20",name:"Peek Strip",o:{layout:"peek"},enter:"slide",def:true},{id:"st27",name:"Story Cube",o:{layout:"one"},enter:"fade",turn:"t_cube"},{id:"st31",name:"Card Deck",o:{layout:"one"},enter:"pop",turn:"t_deck"}],
  video:[{id:"st21",name:"Teaser",o:{width:"inset"},enter:"family",scroll:"none",def:true},{id:"st22",name:"Cinema",o:{width:"bleed"},enter:"fade",scroll:"scalein"}],
  audio:[{id:"st32",name:"Player Bar",o:{alook:"bar"},enter:"family",def:true}],
  animation:[{id:"st33",name:"Drawn Tile",o:{source:"lottie",trigger:"enter"},enter:"fade",def:true},{id:"st34",name:"Scrubbed",o:{source:"rive",trigger:"scrub"},enter:"none"}],
  before_after:[{id:"st35",name:"Slider",o:{start:"50"},enter:"family",def:true}],
  hotspot:[{id:"st36",name:"Pulsing Pins",o:{pulse:"pulse"},enter:"family",def:true}],
  model_3d:[{id:"st37",name:"Turntable",o:{spin:"on"},enter:"pop",def:true}],
  panorama:[{id:"st38",name:"Look Around",o:{gyro:"off"},enter:"fade",def:true}],
  scrolly:[{id:"st39",name:"Pinned Picture",o:{},enter:"none",def:true}],
  map:[{id:"st40",name:"Paper Map",o:{mlook:"paper"},enter:"family",def:true}],
  timeline:[{id:"st41",name:"Dots",o:{tdot:"dots"},enter:"tilt",def:true}],
  swatches:[{id:"st42",name:"Tile Colours",o:{swsize:"m"},enter:"words",def:true}],
  divider:[{id:"st23",name:"Hairline",o:{uses:"l_hair"},enter:"wipe",def:true},{id:"st24",name:"Tile Ornament",o:{uses:"l_tile"},enter:"pop"},{id:"st43",name:"Fleur",o:{uses:"l_fleur"},enter:"wipe"},{id:"st44",name:"Arcade Edge",o:{uses:"e_arches"},enter:"fade"},{id:"st45",name:"Skyline Edge",o:{uses:"e_skyline"},enter:"wipe"}],
  spacer:[{id:"st25",name:"Medium",o:{space:"m"},enter:"none",def:true},{id:"st26",name:"Large",o:{space:"l"},enter:"none"}]},
 patterns:[
  {id:"pt1",name:"Chapter Opener",cat:"Text",rows:[{kind:"picture",style:"st17"},{kind:"eyebrow",style:"st3"},{kind:"title",style:"st1"},{kind:"lede",style:"st7"}]},
  {id:"pt2",name:"Quote Moment",cat:"Text",rows:[{kind:"divider",style:"st24"},{kind:"pull_quote",style:"st12"},{kind:"divider",style:"st23"}]},
  {id:"pt3",name:"Fact Box",cat:"Text",rows:[{kind:"heading",style:"st5"},{kind:"callout",style:"st10"}]},
  {id:"pt6",name:"Fun Fact",cat:"Interactive",rows:[{kind:"callout",style:"st28"}]},
  {id:"pt4",name:"Person",cat:"Text",rows:[{kind:"picture",style:"st18"},{kind:"heading",style:"st5"},{kind:"eyebrow",style:"st4"},{kind:"paragraph",style:"st8"}]},
  {id:"pt5",name:"Steps",cat:"Text",rows:[{kind:"heading",style:"st5"},{kind:"list",style:"st15"}]},
  {id:"pt7",name:"Then and Now",cat:"Interactive",rows:[{kind:"heading",style:"st6"},{kind:"before_after",style:"st35"},{kind:"paragraph",style:"st8"}]},
  {id:"pt8",name:"Scrollytelling",cat:"Interactive",rows:[{kind:"scrolly",style:"st39"}]},
  /* a layout a block holds (host: the kind it is for; call 68): a row may be an element, a component or another block, one level deep */
  {id:"pt9",name:"Story close: a quiz",cat:"Interactive",host:"story",rows:[{row:"block",kind:"knowledge_check"}]}]
 }};
/* P.guide: the visitor's guide choices over the author's (where D.app.settings.guide offers them): voice (a set id or "device"), speed,
   captions, music (a track id or "off"), musicVol (0-100), mute (the dock's sound button); Forget clears them all */
var P={guide:{}};
var ui={tab:"card",step:1,view:"demo",single:false,level:0,q:"",cat:"All",op:{},
 sel:{layer:"motion",kind:"callout",style:"st10",motion:"rise",inter:"flip",effect:"e_arches",pattern:"pt1",block:"story",row:"r1",cblock:"b_story",picker:null}};
var LAB={screen:"phone",focusOn:true,focusRef:null,test:{on:false,poi:"painting"}};
/* the whole state as one JSON (the self-test's base and its restore: every root's keys put back as they were) */
function stateJson(){return JSON.stringify({D:D,P:P,ui:ui,LAB:LAB})}
function stateRestore(json){var o=JSON.parse(json),roots={D:D,P:P,ui:ui,LAB:LAB};Object.keys(o).forEach(function(r){Object.keys(o[r]).forEach(function(k){roots[r][k]=o[r][k]})})}
