/* The profile model (merge P1b.2, THEME_MAP.md §3): one model for who is visiting and how they read the app.
   P.profile: the visitor's choices, the ONE profile (merge P3.5b2a, call 32 D1): the Editor's scope bar and the phone's Settings show
   and write the same fields (Who's exploring too; Forget puts back the defaults). The five dimensions (call 33 d), then the two
   preview-only options:
     theme     premium | playful                     (the Themes, D.app.themes: each picks a style of D.theme.styles)
     mode      light | dark | phone (a follow pick: the phone's own light or dark)
     lang      a wall language's code | phone (a follow pick: the phone's language) | "" (no pick: the wall's Opens in decides)
     audience  expert | fun                          (the age band is derived: Fun 7-11, Expert 12+; call 38: Expert · Fun)
     length    quick | classic | deep                (the visit length)
     text      phone | s | m | l | xl                (phone = the phone's own size: the Lab previews it as m)
     motion    phone | reduced                       (the phone's Reduce Motion, or still; services/motion.js resolves it with the
                                                     wall's level follow | calm | reduced: reduceMotionFor)
     asked     the visitor answered Who's exploring (or skipped it)
   profileDefaults() is the start: each dimension's default option for the visitor (call 33 e: App › 1.1 Profiles › The visitor's
   defaults), plain values, nothing special stored (no base, no "All"). The dimensions are independent (call 36 c): each one resolves
   from the visitor's pick, else its own visitor default; an audience never sets the style nor the visit length.
   D.app: the author's definitions (config.json app settings, guess: AudienceSettings, TimeSettings): D.app.audiences.<a> holds
   its content choices only (the mascot's liveliness: the audience changes no design, call 37 a; how much the guide speaks is the
   guidance's Talkativeness, cells by Audience × Visit length, merge P3.5b7c; design varies only
   by Style and Mode, in cells; what each audience is shown is the content's tags, core/scope.js scopeShown, merge P3.5b6),
   D.app.times.<k> (the visit lengths, in order: an item tagged From Normal shows on Normal and every later one), D.app.onboarding.askAudience.
   profileOptions() resolves the visitor's options (the dimensions core/scope.js keys its cells by) and profileResolve() the whole
   profile, pure (tests/test10i runs them in Node): base -> style -> mode -> knobs -> text step. The
   phone applies it once per profileChanged (core/theme.js swaps one class per dimension on every marked root).
   Unity: the visitor's profile (PlayerPrefs, guess) and a plain C# ProfileResolver over AudienceSettings / TimeSettings. */
var PROFILE_AUDIENCES=["expert","fun"],PROFILE_LENGTHS=["quick","classic","deep"],PROFILE_MODES=["phone","light","dark"],
  PROFILE_TEXTS=["phone","s","m","l","xl"],PROFILE_MOTIONS=["phone","reduced"];
/* the text steps, one multiplier each over every text, precomputed into the sizes (no calc() in USS) */
var TEXT_STEPS={s:0.9,m:1,l:1.2,xl:1.36};
/* each audience's content choices: the mascot's liveliness ("" = the guide's own: Guide › the mascot › Liveliness decides). Never a design value (call 37 a), the style nor the visit length (dimensions of their own, call 36 c), nor what it is shown
   (the content's own tags, call 34) */
/* its traits (round L2c, App › 1.1 › The audiences › each one's Traits): declared content choices behaviour reads instead of the
   audience's name (audTrait), so a third audience needs no code: playFirst (games and play offers first: Explore's order, the play on the
   wall), plainTime (time told in plain words: no eras, a stop's own fun name, no exact clock), distance (metres or steps), rewards
   (score or stamps at the end). Content only, never a look (call 37 a). Unity: AudienceSettings' Traits record (PROPOSED), read by rules */
D.app.audiences={
  expert:{mascotLife:"",traits:{playFirst:false,plainTime:false,distance:"metres",rewards:"score"}},
  fun:{mascotLife:"lively",traits:{playFirst:true,plainTime:true,distance:"steps",rewards:"stamps"}}};
/* each audience's name in the Editor (English, the Editor's language; the phone's own words are aud_<id>, core/words.js) */
var AUDN={expert:"Expert",fun:"Fun"};
/* the Depth levels (the dimension's options, the shortest first; the key classic is Normal). What each tells is the items' importance
   (core/scope.js DEPTH_LEVELS), its time the real sum (round P10.7t: no minutes, stops or budgets here). places: the highest hierarchy
   rank its places go to (0 = every level); D.app.depth: what every level prepares beyond it (call 147 a: +1 level of places shown, +2
   importances one tap away on a card). App › 1.1. Unity: DepthSettings (PROPOSED) */
/* each Depth level's traits (round L2c, App › 1.1 › Depth › each level's Traits; depthTrait): asides (a story's callbacks and its end's
   question, the links' teasers beyond the first: Quick tells none) and scenes (a wall scene on the whole wall, or on its place's region
   only: Quick's). Unity: DepthSettings' Traits (PROPOSED) */
D.app.times={quick:{places:2,traits:{asides:false,scenes:"region"}},classic:{places:0,traits:{asides:true,scenes:"wall"}},deep:{places:0,traits:{asides:true,scenes:"wall"}}};
D.app.depth={extraLevels:1,extraImp:2};
/* where Who's exploring is asked (at the app's start: the first pages' Choose; on the first card; never) and what else Choose asks:
   D.app.onboarding, screen/choose.js */
/* the visitor's defaults that have no other home (App › 1.1 Profiles › The visitor's defaults; the style and the mode are the wall's
   theme picks D.app.theme.theme / .mode with the wall's override, the language its Opens in, D.wall.langs.opensIn) */
D.app.defaultAudience="expert";D.app.defaultLength="classic";
// The visitor's profile as a new visitor has it (Forget puts it back): each dimension's default option.
// d: the author's data to read them from (D when omitted; Undo reads the D it replaced)
function profileDefaults(d){d=d||D;var t=function(k){return d.wall.theme&&d.wall.theme[k]!==undefined?d.wall.theme[k]:d.app.theme[k]},l=d.wall.langs||{},m=t("mode");
  return{theme:t("theme"),mode:m==="follow"?"phone":m,lang:l.opensIn==="fallback"?l.fallback:"phone",audience:d.app.defaultAudience,length:d.app.defaultLength,
    text:"phone",motion:"phone",asked:false,interests:[]}}
P.profile=profileDefaults();P.profile.asked=true;   /* the Lab's visitor has answered: Try (App › Profiles) asks again */

// One dimension's option: the pick when it is one of the options, else the default, else the first
function profileOne(list,pick,def){return list.indexOf(pick)>=0?pick:list.indexOf(def)>=0?def:list[0]}
// The audience of a profile: the pick, else the visitor's default (every word's cell reads it: services/language.js wordFor)
function profileAudience(prof,app){return profileOne(PROFILE_AUDIENCES,prof.audience,app.defaultAudience)}
// The visitor's options resolved, in Unity's order (the dimensions only, never a value of a field): the audience, its age band, the
// visit length, the Theme and its style, the mode, the text step. Each dimension on its own (call 36 c): the visitor's pick, else that dimension's
// visitor default (App › 1.1). Pure: every input is an argument. wall = the wall's own defaults (wallThemeAt(null): its Theme and its Default Mode)
function profileOptions(prof,app,wall,env){var r={},one=profileOne;
  r.audience=profileAudience(prof,app);
  r.ageBand=r.audience==="fun"?"7-11":"12+";
  r.length=one(PROFILE_LENGTHS,prof.length,app.defaultLength);
  r.theme=one(Object.keys(env.themes),prof.theme,wall.theme);/* r.style: the style the code branches on, a copied style's root (its base, V7b: until V7d moves the style selectors into tokens);
     r.styleKey: the style itself (its class and its tokens) */
  r.styleKey=env.themes[r.theme]||"";r.style=typeof themeStyleRoot==="function"?themeStyleRoot(r.styleKey):r.styleKey;
  /* the mode (ThemeModeRule.Shown): the visitor's, Phone = the phone's own; no pick: the wall's Default Mode (follow = the phone's), then the theme's */
  var wm=wall.mode==="follow"?env.phoneMode:wall.mode,picks=[prof.mode==="phone"?env.phoneMode:prof.mode,wm,env.themeMode];r.mode=env.modes[0];
  for(var i=0;i<picks.length;i++)if(env.modes.indexOf(picks[i])>=0){r.mode=picks[i];break}
  r.text=prof.text==="phone"||!TEXT_STEPS[prof.text]?"m":prof.text;r.step=TEXT_STEPS[r.text];
  return r}
// The whole profile resolved, in Unity's order: base -> style -> mode -> knobs -> text step. Pure: every input is an argument.
// prof = P.profile, app = D.app, wallAt(options) = the theme's picks for those options (wallThemeAt: the app's default, the wall's
// override over it, each knob the cell of the options; wallAt(null) = the wall's own defaults only), env = {themes: {theme: style key}
// (D.app.themes), modes: [keys], themeMode, phoneMode, phoneReduce}
function profileResolve(prof,app,wallAt,env){var r=profileOptions(prof,app,wallAt(null),env),W=wallAt({theme:r.theme,mode:r.mode});
  /* the knobs: the cell of the visitor's Theme and mode, and nothing over it (call 33 h: its style's own option is its cells' value; call
     37 a: the audience changes no design) */
  r.picks={};SCOPE_KNOB_SLOTS.forEach(function(k){r.picks[k]=W[k]});r.picks.style=r.styleKey;
  /* the motion: the rule's home is the motion service (reduceMotionFor): {reduce, calm, why} */
  r.motion=reduceMotionFor(prof.motion,r.picks.motion,!!env.phoneReduce);
  /* round L3e (the M2 kit's PowerSaveRule): the phone's battery saver is a Calm floor (never above Calm; Reduced stays Reduced) */
  if(env.saver&&!r.motion.reduce&&!r.motion.calm){r.motion.calm=true;r.motion.why="the battery saver"}
  return r}
// The environment the browser gives the resolver: the theme's looks and modes, the phone's appearance and Reduce Motion (the preview
// bar's stand-in first, LAB.phone.reduce: null = this computer's own)
function profileEnv(){var W=typeof window!=="undefined"?window:{};
  var mm=function(q){return!!(W.matchMedia&&W.matchMedia(q).matches)};
  return{themes:D.app.themes,modes:D.theme.modes.map(function(m){return m.key}),themeMode:D.theme.defaultMode,phoneMode:mm("(prefers-color-scheme: dark)")?"dark":"light",phoneReduce:LAB.phone&&LAB.phone.reduce!=null?!!LAB.phone.reduce:mm("(prefers-reduced-motion: reduce)"),saver:!!(LAB.phone&&LAB.phone.saver)}}
// The profile the phone shows now (cheap: about 6 ms for 1000 calls, measured in the page)
function profileNow(){return profileResolve(P.profile,D.app,wallThemeAt,profileEnv())}
// The audience now, its definition, the visit length now (Reduce Motion as resolved: services/motion.js, motionNow)
function audienceNow(){return profileAudience(P.profile,D.app)}
// One trait of an audience (the visitor's now when a is omitted): what behaviour reads, never the audience's name (round L2c)
function audTrait(k,a){var d=D.app.audiences[a||audienceNow()]||{};return(d.traits||{})[k]}
// One trait of a Depth level (the visitor's now when len is omitted)
function depthTrait(k,len){var d=D.app.times[len||lengthNow()]||{};return(d.traits||{})[k]}
function audienceDef(){return D.app.audiences[audienceNow()]}
function lengthNow(){return profileNow().length}
// The mascot's liveliness: the audience's named pick, else the guide's own (Guide › the mascot)
function guideLife(){return audienceDef().mascotLife||D.guide.life}
// One visitor choice (the bar, Settings, Who's exploring): written to P.profile, then one profileChanged. src "settings": a pick in the
// phone's Settings (the Editor's bar may hold its own options then: editor/kit.js, profileChanging). One dimension changes alone
function setProfile(k,v,src){emit("profileChanging",k,v,src);P.profile[k]=v;emit("profileChanged",k,src)}
// The options of a profile on the five dimensions (the bar's tabs): the resolved Theme, mode, language, audience and visit length
function profileDims(prof){var o=profileOptions(prof,D.app,wallThemeAt(null),profileEnv());return{theme:o.theme,mode:o.mode,lang:langResolve(prof.lang,D.wall.langs,langEnv()).lang,audience:o.audience,length:o.length}}
// Forget: every field of the visitor's profile back to a new visitor's (the visitor's defaults), and nothing in D
function profileForget(){P.profile=profileDefaults();emit("profileChanged","forget")}
