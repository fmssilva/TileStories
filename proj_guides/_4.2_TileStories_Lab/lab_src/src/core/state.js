/* The state's four roots (STATE_MAP.md, one row per old key):
   D   what the author sets: the Editor writes it and Undo / Redo steps through it (core/undo.js). Each part is named after the
       Unity asset or class that will hold it; the modules fill their parts.
   P   the visitor's profile and choices: Settings, the onboarding, the tour's own buttons. It never writes D; Forget clears it.
   ui  what is happening now: the phone's view and stop, the Editor's tab, selection and foldouts, timers.
   LAB the Lab's own tools, never ported: Preview & Test, the preview bar, the self-test, the probe.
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
  /* what the visitor may change in Settings (W's D.app.settings; App › Settings): guide = the guide's choices in Settings › The guide,
     each offered or not; language = Settings › Language (shown with 2 languages or more) */
  settings:{guide:{voice:true,speed:true,captions:true,music:true,mascot:false},language:true}},
 blocks:{family:"rise",replay:"every",   /* config.json card_settings: the Block Library */
 motions:[
  {id:"rise",name:"Rise",type:"entrance",from:"below",dist:18,dur:420,ease:"out",stagger:70,pieces:"whole",rot:0},
  {id:"slide",name:"Slide In",type:"entrance",from:"left",dist:40,dur:450,ease:"out",stagger:70,pieces:"whole",rot:0},
  {id:"pop",name:"Pop",type:"entrance",from:"scale",dist:0,dur:420,ease:"overshoot",stagger:50,pieces:"whole",rot:0},
  {id:"fade",name:"Fade",type:"entrance",from:"none",dist:0,dur:500,ease:"out",stagger:0,pieces:"whole",rot:0},
  {id:"tilt",name:"Tilt In",type:"entrance",from:"below",dist:24,dur:520,ease:"spring",stagger:80,pieces:"whole",rot:-4},
  {id:"wipe",name:"Wipe",type:"entrance",from:"wipe",dist:0,dur:700,ease:"out",stagger:120,pieces:"whole",rot:0},
  {id:"words",name:"Build by Words",type:"entrance",from:"below",dist:10,dur:380,ease:"out",stagger:45,pieces:"words",rot:0},
  {id:"letters",name:"Build by Letters",type:"entrance",from:"below",dist:8,dur:300,ease:"overshoot",stagger:18,pieces:"letters",rot:0},
  {id:"t_slide",name:"Swipe",type:"transition",style:"slide",dur:450,ease:"out"},{id:"t_cube",name:"Cube",type:"transition",style:"cube",dur:650,ease:"inout"},
  {id:"t_deck",name:"Card Deck",type:"transition",style:"deck",dur:600,ease:"out"},{id:"t_flip",name:"Flip",type:"transition",style:"flip",dur:650,ease:"inout"},
  {id:"t_fade",name:"Cross-fade",type:"transition",style:"fade",dur:500,ease:"inout"},{id:"t_zoom",name:"Zoom Through",type:"transition",style:"zoom",dur:550,ease:"out"},
  {id:"parallax",name:"Parallax",type:"scroll",style:"parallax",factor:0.18},{id:"zoom",name:"Slow Zoom",type:"scroll",style:"zoom",factor:0.08},{id:"scalein",name:"Grow In",type:"scroll",style:"scalein",factor:0.12},
  {id:"shine",name:"Shine",type:"emphasis",style:"shine",dur:2400},{id:"pulse",name:"Pulse",type:"emphasis",style:"pulse",dur:1800},{id:"float",name:"Float",type:"emphasis",style:"float",dur:2600},
  {id:"im_tile",name:"Azulejo Draws Itself",type:"imported",source:"lottie",trigger:"enter",file:"azulejo_draw.json"},
  {id:"im_ship",name:"Caravel Sails In",type:"imported",source:"rive",trigger:"scrub",file:"caravel.riv"},
  {id:"im_dust",name:"Gold Dust",type:"imported",source:"video",trigger:"loop",file:"gold_dust.webm"},
  {id:"im_door",name:"Palace Door Opens",type:"imported",source:"unity",trigger:"tap",file:"PalaceDoor.prefab"}],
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
  {id:"e_wave",grp:"edge",name:"Wave",o:{h:30,colour:"family"}},{id:"e_multiwave",grp:"edge",name:"Multi Wave",o:{h:40,colour:"family"}},
  {id:"e_torn",grp:"edge",name:"Torn Paper",o:{h:22,colour:"family"}},{id:"e_arches",grp:"edge",name:"Arcade Arches",o:{h:34,colour:"family"}},
  {id:"e_skyline",grp:"edge",name:"Lisbon Skyline",o:{h:46,colour:"family"}},{id:"e_diamonds",grp:"edge",name:"Diamond Frame",o:{h:30,colour:"family"}},
  {id:"e_calcada",grp:"edge",name:"Calçada Waves",o:{h:30,colour:"family"}},{id:"e_tiles",grp:"edge",name:"Tile Row",o:{h:24,colour:"family"}},{id:"e_mosaic",grp:"edge",name:"Mosaic Strip",o:{h:28,colour:"family"}},
  {id:"l_hair",grp:"line",name:"Hairline",o:{colour:"neutral"}},{id:"l_tile",grp:"line",name:"Tile Ornament",o:{colour:"family"}},{id:"l_fleur",grp:"line",name:"Fleur",o:{colour:"family"}},
  {id:"l_diamond",grp:"line",name:"Diamond",o:{colour:"family"}},{id:"l_scroll",grp:"line",name:"Scroll Ends",o:{colour:"family"}},{id:"l_dots",grp:"line",name:"Dots and Star",o:{colour:"family"}},
  {id:"x_fade",grp:"light",name:"Fade",o:{h:60}},{id:"x_tone",grp:"light",name:"Tone",o:{spread:1}},
  {id:"x_reveal",grp:"moving",name:"Reveal",o:{}},{id:"x_drift",grp:"moving",name:"Drift",o:{speed:10}}],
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
  panorama:[{id:"st38",name:"Look Around",o:{gyro:"on"},enter:"fade",def:true}],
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
  {id:"pt8",name:"Scrollytelling",cat:"Interactive",rows:[{kind:"scrolly",style:"st39"}]}]
 }};
/* P.guide: the visitor's guide choices over the author's (where D.app.settings.guide offers them): voice (a set id or "device"), speed,
   captions, music (a track id or "off"), musicVol (0-100), mute (the dock's sound button); Forget clears them all */
var P={guide:{}};
var ui={tab:"card",step:1,view:"demo",single:false,level:1,q:"",cat:"All",op:{},
 sel:{layer:"motion",kind:"callout",style:"st10",motion:"rise",inter:"flip",effect:"e_arches",pattern:"pt1",block:"Story",row:"r1",cblock:"b_story",picker:null}};
var LAB={screen:"phone",focusOn:true,focusRef:null,test:{on:true,poi:"painting"}};
/* the whole state as one JSON (the self-test's base and its restore: every root's keys put back as they were) */
function stateJson(){return JSON.stringify({D:D,P:P,ui:ui,LAB:LAB})}
function stateRestore(json){var o=JSON.parse(json),roots={D:D,P:P,ui:ui,LAB:LAB};Object.keys(o).forEach(function(r){Object.keys(o[r]).forEach(function(k){roots[r][k]=o[r][k]})})}
