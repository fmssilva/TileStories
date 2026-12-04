/* The motion service (merge P2.3b, LANG_MOTION_MAP.md §3.2): the one home of what "Reduce Motion" and "Calm" mean. No module decides
   by itself what "reduced" means: it names its motion kind and asks motionOf(kind) what that kind does now (play, fade, cut, still,
   off); a scroll asks scrollBehavior(). The switch stays where THEME_MAP §3 put it: the visitor's pick P.profile.motion (phone /
   reduced) and the author's level wallTheme().motion (App › 1.2, a wall may override it in Places › 3.1) (the theme's motion knob: follow / calm / reduced, a look or an audience may pick
   it), resolved once by profileResolve (core/profile.js) through reduceMotionFor below. The phone and every Editor preview carry the
   resolved class ts-motion-<follow|calm|reduced> (core/theme.js's themeClasses): a style that moves keys its quieter form on it.
   Unity: ReduceMotionRule.Reduced(visitorChoice, level, phoneReduce) (static, pure, ThemeModeRule.Shown's shape), MotionService (plain
   C#: resolves once per change, sets BlockBindContext.ReduceMotion and the root's class); the kinds map onto the family rules that exist
   (ElementMotionRule, HeroMotionRule, NavScrollRule, LocateFabRule, OpenRowMotionRule). */

/* what Reduce Motion does to a transition (App › 1.2 Styles › Effects › Under Reduce Motion): "fade" (a 0.2 s dissolve: Apple's guidance
   for Reduce Motion swaps slides and zooms for dissolves) | "cut" (instant). The theme's duration tokens follow it (core/theme.js:
   the motion knob's Reduced option and its cut set). Unity: a field of the motion knob's option (guess) */
D.app.motion={reduced:"fade"};
/* the levels, in the order of the class and of each kind's row: Follow (the phone's Reduce Motion decides), Calm (no loop the visitor
   did not start; the transitions stay: Unity's CardContainerSettings.reduce_motion today), Reduced (nothing travels) */
var MOTION_LEVELS=["follow","calm","reduced"];
/* the motion kinds (LANG_MOTION_MAP §2.2's families; P4.0's effect resolver reads the same names, merge plan call 18) and what each does
   at each level: play | fade | cut | still | hold (a cue: still at full strength for its reading time, then a fade) | off; "reduced" = the author's Under Reduce Motion (fade or cut). The visitor's gate only
   ever picks a quieter form: no cell is louder than the one before it. */
var MOTION_KINDS={
  "entrance":         {does:"a block or a page coming in (Rise, Slide In, Pop, by words, the tile-in, the onboarding pages)",level:["play","play","reduced"]},
  "transition":       {does:"one view becoming another (a carousel's turn, the page opening, the dock's morph, the teleprompter's lines)",level:["play","play","reduced"]},
  "travel":           {does:"a thing moving to a place (the sheet's stop, the Locate pin, a tip's hop and pointer, the mascot's walk, the focus zoom)",level:["play","play","reduced"]},
  "scroll to":        {does:"a scroll the app makes (a jump, Contents, the tour's own scroll, Show me)",level:["play","play","cut"]},
  "scroll effect":    {does:"motion with the scroll (Parallax, Zoom with the scroll, Grow In)",level:["play","play","off"]},
  "ambient loop":     {does:"a loop the visitor did not start (a picture's slow zoom and pan, the pulses, the floating pins, the mascot's idle, the typing dots)",level:["play","off","off"]},
  "video":            {does:"a video playing by itself (its poster instead)",level:["play","still","still"]},
  "3D auto-spin":     {does:"a 3D model turning by itself (orbit by hand stays)",level:["play","off","off"]},
  "follow the voice": {does:"the read-along's comet and the highlight gliding with the words (they step word by word)",level:["play","play","cut"]},
  "follow the finger":{does:"a picture tilting under the finger",level:["play","play","off"]},
  "hand":             {does:"the guide's hand showing a tap, a drag or a swipe (the action happens, the caption says it)",level:["play","play","off"]},
  "cue":              {does:"the card's cues, the guide's focus ring and told bar, the guidance's seek ring: under Reduced a cue holds (call 25 G17: still at full strength for its reading time, then it fades out; never a loop, never a 0.2 s flash; a cue marked Skip is skipped)",level:["play","play","hold"]},
  "feedback":         {does:"a flash that answers the visitor (found, the haptic ring, a glint): a dissolve in place, of the fade's duration",level:["play","play","reduced"]},
  "progress":         {does:"a bar that tells time (the breather, a game's pip): kept, it is not decoration",level:["play","play","play"]},
  "mascot":           {does:"the mascot's moods, lip shapes, entrance and reactions (a still pose)",level:["play","play","still"]},
  "idle":             {does:"a small loop on what the visitor opened (On tap's Bob and Sway, round L2b): Calm halves it, Reduced keeps it still",level:["play","play","still"]}};

/* ----- the rule: pure, every input an argument (tests/test10r runs it in Node) -----
   pick = the visitor's P.profile.motion (phone | reduced), level = the motion knob's pick (the wall's, or a look's or an audience's:
   follow | calm | reduced), phoneReduce = the phone asks for Reduce Motion. Returns {reduce, calm, why}: why "the wall" | "the visitor" |
   "the phone" | "" (calm alone: "the wall") */
function reduceMotionFor(pick,level,phoneReduce){
  var why=level==="reduced"?"the wall":pick==="reduced"?"the visitor":pick==="phone"&&phoneReduce?"the phone":"";
  return{reduce:!!why,calm:level==="calm",why:why||(level==="calm"?"the wall":"")}}
// The level a resolved motion shows: reduced over calm over follow (the class ts-motion-<level>)
function motionLevelOf(m){return m.reduce?"reduced":m.calm?"calm":"follow"}
// What a kind does under a resolved motion and the author's Under Reduce Motion; a kind the table lacks is an error (the Node test
// lists every kind a module asks for)
function motionOfFor(kind,m,reduced){var k=MOTION_KINDS[kind];if(!k)throw new Error("motionOf: no motion kind \""+kind+"\" (services/motion.js MOTION_KINDS)");
  var v=k.level[MOTION_LEVELS.indexOf(motionLevelOf(m))];return v==="reduced"?(reduced==="cut"?"cut":"fade"):v}

/* ----- the page's side ----- */
// The motion now: {reduce, calm, why} (profileResolve's, once per change)
function motionNow(){return profileNow().motion}
// Reduce Motion as resolved (the visitor's Reduced, the phone's setting, or the wall's level Reduced for everyone)
function reduceMotion(){return motionNow().reduce}
// The level Calm, and nothing reduced: only the loops the visitor did not start stop
function motionCalm(){var m=motionNow();return m.calm&&!m.reduce}
// What a motion kind does now: "play" | "fade" | "cut" | "still" | "hold" | "off"
function motionOf(kind){return motionOfFor(kind,motionNow(),D.app.motion.reduced)}
// A scroll the app makes: smooth when it plays, else instant
function scrollBehavior(){return motionOf("scroll to")==="play"?"smooth":"auto"}
// A duration token as ms, as the phone has it now: "base" (--ts-duration), "fast", "slow", "slower", "fade" (Reduce Motion's dissolve),
// "pulse", "long" (call 26: a one-shot that leads the eye);
// under Reduced the knob's Reduced option (every duration the fade's), with Cuts its cut set (0)
function motionMs(name){var n="--ts-duration"+(name&&name!=="base"?"-"+name:""),m=motionNow(),v=themeResolve(themeMode(),Object.assign({},themePicks(),{motion:motionLevelOf(m)}))[n];
  if(m.reduce&&D.app.motion.reduced==="cut")motionCutSet().forEach(function(t){if(t.name===n)v=t.value});
  return Math.round(parseFloat(v)*1000)||0}
/* an easing by its name (Unity's EasingMode: out-cubic, in-out-cubic, out-back, linear; the motions catalogue's out, inout, overshoot,
   spring map onto them: UI Toolkit has no spring, so overshoot and spring are both out-back) -> its CSS curve (core/theme.js THEME_EASE) */
var MOTION_EASE_OF={out:"out-cubic",inout:"in-out-cubic",overshoot:"out-back",spring:"out-back"};
function motionEase(name){var u=MOTION_EASE_OF[name]||name||"out-cubic";return THEME_EASE[u==="linear"?"linear":"ease-"+u]||THEME_EASE["ease-out-cubic"]}
// The knob's Reduced option's cut set (core/theme.js: Under Reduce Motion = Cuts)
function motionCutSet(){var o=themeOption("motion","reduced");return o&&o.cut&&o.cut.durations||[]}
/* Cuts: the Reduced class's durations at 0 s, written with the table's rules (applyTokens' point); Fades keeps the option's own */
on("theme.rules",function(css,root){return D.app.motion.reduced==="cut"?css+themeRule(root+".ts-motion-reduced",{durations:motionCutSet()}):css});
/* the self-test: Under Reduce Motion changes what a Reduced phone gets (its durations), not the Follow phone it draws */
on("modelSig.sig",function(h){return sigWant(/D\.app\.motion/)?h+"#motion:"+JSON.stringify(D.app.motion.reduced==="cut"?motionCutSet():(themeOption("motion","reduced")||{}).shared):h});

/* ----- the shared enter and exit presets (round L1b; M2 briefing §6.4; App › 1.2.5 Motion › Enter and exit presets): each a keyframe of
   services/motion.css on the motion tokens, named by every surface that enters instead of a keyframe of its own. Fixed values of the design
   system (read only rows): what it moves from, its duration and easing tokens, where it is used. Unity: EnterExitPresetRule's Presets
   (_6.13 kit), UiMotion.Enter / Exit ----- */
var MOTION_PRESETS=[
  {key:"rise",name:"Rise",from:"opacity 0, down --ts-space-3",dur:"--ts-duration-slow",ease:"--ts-ease",uses:"a page's blocks, a card's lines"},
  {key:"pop",name:"Pop",from:"opacity 0, scale 0.92",dur:"--ts-duration-pop",ease:"--ts-ease-emphasis",uses:"a button row (staggered), a badge, Azu's bubble from its tail"},
  {key:"fade",name:"Fade",from:"opacity 0",dur:"--ts-duration",ease:"--ts-ease",uses:"an overlay's scrim, a caption"},
  {key:"grow",name:"Grow from its anchor",from:"opacity 0, scale 0.6 at the anchor",dur:"--ts-duration-slow",ease:"--ts-ease-emphasis",uses:"On tap from its marker, a bubble from its tail"},
  {key:"reveal",name:"Reveal",from:"the picture hidden, revealed upward through its frame",dur:"--ts-duration-reveal",ease:"--ts-ease-emphasis-out",uses:"On tap's picture through its arch, an entry picture"},
  {key:"drop",name:"Drop in",from:"opacity 0, up --ts-space-6",dur:"--ts-duration-slower",ease:"--ts-ease-land",uses:"Azu stepping out on Hello (a bounce in Playful only)"},
  {key:"slide",name:"Slide from its edge",from:"opacity 0, from its edge by --ts-space-3",dur:"--ts-duration",ease:"--ts-ease",uses:"a system notice, a toast"},
  {key:"side",name:"Alternate sides",from:"opacity 0, from the left or the right by --ts-space-6, tilted",dur:"--ts-duration-slow",ease:"--ts-ease-emphasis-out",uses:"Playful's cards in a list (every other one from the right)"},
  {key:"exit",name:"Exit fade",from:"to opacity 0",dur:"--ts-duration-exit",ease:"--ts-ease-exit",uses:"every exit (about 60 % of its entrance)"}];
// Start one preset on an element (i: its place in a staggered list); an exit fades it and calls done (Still and Cuts at once)
function uiEnter(el,preset,i){if(!el)return el;el.classList.add("ts-enter","ts-enter--"+(preset==="side"&&i%2?"side-r":preset));if(i!=null)el.style.setProperty("--i",i);return el}
function uiExit(el,done){if(!el)return;var ms=motionMs("exit");if(!ms){if(done)done();return}el.classList.add("ts-exit--fade");setTimeout(function(){if(done)done()},ms)}
// One preset's classes for a markup string (the same as uiEnter, for parts drawn as html)
function uiEnterCls(preset,i){return!preset||preset==="none"?"":"ts-enter ts-enter--"+(preset==="side"&&i%2?"side-r":preset)}
/* round L1c: a surface's entrance plays once, when it appears (the card opening, a first page turning), never on a later redraw: the host arms
   its moment and asks uiEntering while it draws (within --ts-duration-slow of the moment). Unity: UiMotion.Enter on the view's first attach */
var UI_ARMED={};
function uiEnterArm(k){UI_ARMED[k]=performance.now()}
function uiEntering(k){return performance.now()-(UI_ARMED[k]==null?-1e9:UI_ARMED[k])<Math.max(1,themeMs("--ts-duration-slow"))}
